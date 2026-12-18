using System.Net.Sockets;

namespace PeakMediaRemoteMcpServer.Tests.Storage;

/// <summary>
/// The built gateway as a real child process with its real RDS IAM token generator (the AWS SDK's), running
/// under a test AWS identity taken from the standard AWS credential chain (environment variables). The
/// "test PostgreSQL server" is a wire-protocol stub that asks for a cleartext password, so the token the
/// gateway signs in with can be read and its AWS Signature Version 4 checked with the test identity's key.
/// No network call reaches AWS: an RDS IAM token is a presigned URL, signed locally.
/// </summary>
[Collection("GatewayProcess")]
public class RdsIamSigningTests
{
    private const string AccessKeyId = "AKIATESTIDENTITY0001";
    private const string SecretAccessKey = "test-identity-secret-access-key-0001";
    private const string Region = "us-east-1";
    private const string DatabaseUser = "gateway_iam";

    // TOR-10-6HqSl4M: Provider "Postgres", UseIamAuth true, Region "us-east-1"; the connection string names
    // the test server and a user with no password; the gateway runs under a test AWS identity from the
    // standard credential chain. When it starts, the password the test server receives is an RDS IAM token
    // for that server and user in us-east-1 whose signature verifies with the test identity's secret key.
    [Fact]
    public async Task TOR_10_6HqSl4M_signs_the_rds_iam_token_with_the_aws_identity_it_runs_under()
    {
        await using var server = PasswordCapturingPostgresStub.Start();
        using var data = new TempDirectory();
        var port = FreePort.Next();
        var environment = GatewayProcess.ValidEnvironment(port, data);
        environment["Storage__Database__Provider"] = "Postgres";
        environment["Storage__Database__Postgres__UseIamAuth"] = "true";
        environment["Storage__Database__Postgres__Region"] = Region;
        environment["ConnectionStrings__PeakMedia"] = $"Host=127.0.0.1;Port={server.Port};Database=peakmedia;Username={DatabaseUser};SSL Mode=Disable;Timeout=5";
        environment[FixedRdsAuthTokenGenerator.VariableName] = null;
        environment["AWS_ACCESS_KEY_ID"] = AccessKeyId;
        environment["AWS_SECRET_ACCESS_KEY"] = SecretAccessKey;
        environment["AWS_SESSION_TOKEN"] = null;
        environment["AWS_PROFILE"] = null;
        environment["AWS_DEFAULT_PROFILE"] = null;
        environment["AWS_SHARED_CREDENTIALS_FILE"] = data.File("no-credentials");
        environment["AWS_CONFIG_FILE"] = data.File("no-config");
        environment["AWS_EC2_METADATA_DISABLED"] = "true";

        using var process = GatewayProcess.Start(environment);
        var password = await server.Password.WaitAsync(GatewayProcess.Timeout);
        await process.WaitForExitAsync(GatewayProcess.Timeout);

        var token = RdsIamToken.Parse(password);
        Assert.Equal($"127.0.0.1:{server.Port}", token.HostAndPort);
        Assert.Equal("connect", token.Query["Action"]);
        Assert.Equal(DatabaseUser, token.Query["DBUser"]);
        Assert.Equal("AWS4-HMAC-SHA256", token.Query["X-Amz-Algorithm"]);
        var scope = token.Query["X-Amz-Credential"].Split('/');
        Assert.Equal(AccessKeyId, scope[0]);
        Assert.Equal(Region, scope[2]);
        Assert.Equal("rds-db", scope[3]);
        Assert.Equal(token.ExpectedSignature(SecretAccessKey), token.Query["X-Amz-Signature"]);
        Assert.NotEqual(token.ExpectedSignature("a-different-secret-key"), token.Query["X-Amz-Signature"]);
    }

    /// <summary>An RDS IAM token: <c>host:port/?Action=connect&amp;DBUser=…&amp;X-Amz-…</c>, a SigV4-presigned URL.</summary>
    private sealed record RdsIamToken(string HostAndPort, IReadOnlyDictionary<string, string> Query)
    {
        public static RdsIamToken Parse(string token)
        {
            var separator = token.IndexOf("/?", StringComparison.Ordinal);
            Assert.True(separator > 0, "the password is not an RDS IAM token");
            var query = token[(separator + 2)..]
                .Split('&')
                .Select(pair => pair.Split('=', 2))
                .ToDictionary(p => Uri.UnescapeDataString(p[0]), p => Uri.UnescapeDataString(p.Length > 1 ? p[1] : string.Empty), StringComparer.Ordinal);
            return new RdsIamToken(token[..separator], query);
        }

        /// <summary>The AWS Signature Version 4 a presigned GET on <c>/</c> with this query gets under <paramref name="secretKey"/>.</summary>
        public string ExpectedSignature(string secretKey)
        {
            var canonicalQuery = string.Join('&', Query
                .Where(p => p.Key != "X-Amz-Signature")
                .OrderBy(p => p.Key, StringComparer.Ordinal)
                .Select(p => $"{Encode(p.Key)}={Encode(p.Value)}"));
            var canonicalRequest = $"GET\n/\n{canonicalQuery}\nhost:{HostAndPort}\n\nhost\n{Hex(SHA256.HashData([]))}";
            var amzDate = Query["X-Amz-Date"];
            var scope = string.Join('/', Query["X-Amz-Credential"].Split('/')[1..]);
            var stringToSign = $"AWS4-HMAC-SHA256\n{amzDate}\n{scope}\n{Hex(SHA256.HashData(Encoding.UTF8.GetBytes(canonicalRequest)))}";
            var parts = scope.Split('/');
            var key = Encoding.UTF8.GetBytes("AWS4" + secretKey);
            foreach (var part in parts)
            {
                key = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(part));
            }

            return Hex(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(stringToSign)));
        }

        private static string Encode(string value)
        {
            var builder = new StringBuilder();
            foreach (var b in Encoding.UTF8.GetBytes(value))
            {
                var c = (char)b;
                if (char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.' or '~')
                {
                    builder.Append(c);
                }
                else
                {
                    builder.Append(CultureInfo.InvariantCulture, $"%{b:X2}");
                }
            }

            return builder.ToString();
        }

        private static string Hex(byte[] bytes)
        {
            return Convert.ToHexStringLower(bytes);
        }
    }

    /// <summary>
    /// A PostgreSQL wire-protocol stub: declines SSL and GSS encryption, asks each client for a cleartext
    /// password, records the first one, and refuses the sign-in.
    /// </summary>
    private sealed class PasswordCapturingPostgresStub : IAsyncDisposable
    {
        private const int SslRequestCode = 80877103;
        private const int GssEncRequestCode = 80877104;

        private readonly TcpListener _listener;
        private readonly CancellationTokenSource _stop = new();
        private readonly TaskCompletionSource<string> _password = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly Task _loop;

        private PasswordCapturingPostgresStub()
        {
            _listener = new TcpListener(IPAddress.Loopback, 0);
            _listener.Start();
            _loop = AcceptAsync();
        }

        public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

        public Task<string> Password => _password.Task;

        public static PasswordCapturingPostgresStub Start()
        {
            return new PasswordCapturingPostgresStub();
        }

        public async ValueTask DisposeAsync()
        {
            await _stop.CancelAsync();
            _listener.Stop();
            try
            {
                await _loop;
            }
            catch (Exception ex) when (ex is OperationCanceledException or SocketException or ObjectDisposedException)
            {
                // Stopped.
            }

            _stop.Dispose();
        }

        private async Task AcceptAsync()
        {
            while (!_stop.IsCancellationRequested)
            {
                var client = await _listener.AcceptTcpClientAsync(_stop.Token);
                _ = Task.Run(() => ServeAsync(client));
            }
        }

        private async Task ServeAsync(TcpClient client)
        {
            using var _ = client;
            try
            {
                var stream = client.GetStream();
                while (true)
                {
                    var length = await ReadInt32Async(stream);
                    var body = await ReadExactlyAsync(stream, length - 4);
                    var code = System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(body);
                    if (code is SslRequestCode or GssEncRequestCode)
                    {
                        await stream.WriteAsync("N"u8.ToArray());
                        continue;
                    }

                    break;
                }

                // AuthenticationCleartextPassword.
                await stream.WriteAsync(new byte[] { (byte)'R', 0, 0, 0, 8, 0, 0, 0, 3 });
                var type = await ReadExactlyAsync(stream, 1);
                if (type[0] != (byte)'p')
                {
                    return;
                }

                var messageLength = await ReadInt32Async(stream);
                var password = Encoding.UTF8.GetString(await ReadExactlyAsync(stream, messageLength - 4)).TrimEnd('\0');
                _password.TrySetResult(password);

                var fields = Encoding.UTF8.GetBytes("SFATAL\0VFATAL\0C28P01\0Mpassword authentication failed (test stub)\0\0");
                var error = new byte[5 + fields.Length];
                error[0] = (byte)'E';
                System.Buffers.Binary.BinaryPrimitives.WriteInt32BigEndian(error.AsSpan(1), 4 + fields.Length);
                fields.CopyTo(error, 5);
                await stream.WriteAsync(error);
            }
            catch (Exception ex) when (ex is IOException or SocketException or EndOfStreamException)
            {
                // The client went away.
            }
        }

        private static async Task<int> ReadInt32Async(NetworkStream stream)
        {
            return System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(await ReadExactlyAsync(stream, 4));
        }

        private static async Task<byte[]> ReadExactlyAsync(NetworkStream stream, int count)
        {
            var buffer = new byte[count];
            await stream.ReadExactlyAsync(buffer);
            return buffer;
        }
    }
}
