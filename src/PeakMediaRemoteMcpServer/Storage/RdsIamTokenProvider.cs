namespace PeakMediaRemoteMcpServer.Storage;

/// <summary>Generates an AWS RDS IAM authentication token (valid for 15 minutes from generation).</summary>
public interface IRdsAuthTokenGenerator
{
    string Generate(string region, string host, int port, string user);
}

/// <summary>
/// The production generator: signs the token with the AWS identity the gateway runs under (the standard
/// AWS credential chain — never configuration).
/// </summary>
public sealed class AwsRdsAuthTokenGenerator : IRdsAuthTokenGenerator
{
    public string Generate(string region, string host, int port, string user)
    {
        return Amazon.RDS.Util.RDSAuthTokenGenerator.GenerateAuthToken(Amazon.RegionEndpoint.GetBySystemName(region), host, port, user);
    }
}

/// <summary>
/// Test-only switch that replaces the AWS-signed token with a fixed one, so a process-level test can sign
/// the built gateway in to a test PostgreSQL server with "IAM" tokens. Read once from
/// <c>PEAKMEDIA_TEST_RDS_TOKEN</c>; ignored, with a warning, in the Production environment. The value is
/// never logged.
/// </summary>
public sealed class FixedRdsAuthTokenGenerator(string token) : IRdsAuthTokenGenerator
{
    public const string VariableName = "PEAKMEDIA_TEST_RDS_TOKEN";

    public string Generate(string region, string host, int port, string user)
    {
        return token;
    }

    /// <summary>The fixed generator when the switch is set outside Production; otherwise the AWS one.</summary>
    public static IRdsAuthTokenGenerator Select(string? value, bool isProduction, Microsoft.Extensions.Logging.ILogger logger)
    {
        if (string.IsNullOrEmpty(value))
        {
            return new AwsRdsAuthTokenGenerator();
        }

        if (isProduction)
        {
            logger.LogWarning("{Variable} is set but ignored in Production. Unset it on production hosts.", VariableName);
            return new AwsRdsAuthTokenGenerator();
        }

        logger.LogWarning("{Variable} is set: RDS IAM sign-in uses the fixed test token (test switch).", VariableName);
        return new FixedRdsAuthTokenGenerator(value);
    }
}

/// <summary>
/// Holds the current RDS IAM token for new PostgreSQL connections. It generates one at start and a new
/// one every <see cref="RefreshInterval"/> on the gateway's clock — well inside the token's 15-minute
/// lifetime. An open connection stays signed in after its token expires; only new connections need the
/// current token. The token is a secret: it is never logged.
/// </summary>
public sealed class RdsIamTokenRefresher : IDisposable
{
    public static readonly TimeSpan RefreshInterval = TimeSpan.FromMinutes(10);

    private readonly IRdsAuthTokenGenerator _generator;
    private readonly string _region;
    private readonly string _host;
    private readonly int _port;
    private readonly string _user;
    private readonly ITimer _timer;
    private string _current = string.Empty;

    public RdsIamTokenRefresher(IRdsAuthTokenGenerator generator, TimeProvider clock, string region, string host, int port, string user)
    {
        _generator = generator;
        _region = region;
        _host = host;
        _port = port;
        _user = user;
        Refresh();
        _timer = clock.CreateTimer(_ => Refresh(), null, RefreshInterval, RefreshInterval);
    }

    /// <summary>The token new connections sign in with.</summary>
    public string Current => Volatile.Read(ref _current);

    public void Dispose()
    {
        _timer.Dispose();
    }

    private void Refresh()
    {
        try
        {
            Volatile.Write(ref _current, _generator.Generate(_region, _host, _port, _user));
        }
        catch (Exception ex)
        {
            // Keep the previous token: open connections keep working, and the next pass tries again.
            Log.Error(
                "An RDS IAM token could not be generated ({Kind}). Check the AWS identity the gateway runs under and its rds-db:connect permission.",
                ex.GetType().Name);
        }
    }
}
