namespace PeakMediaRemoteMcpServer.Tests;

[Collection("GatewayProcess")]
public class GatewayStartupRefusalTests
{
    // TOR-01-2lmaDWE: McpAuth:Enabled false → non-zero exit, the stated message on stderr, and GET /version
    // is never answered.
    [Fact]
    public async Task Refuses_when_McpAuth_disabled()
    {
        var process = await RunRefusedAsync(env => env["McpAuth__Enabled"] = "false", out var port);

        Assert.NotEqual(0, process.ExitCode);
        Assert.Contains(
            "McpAuth:Enabled is false. The gateway has no anonymous mode: set McpAuth:Enabled to true and configure the Broker settings, then restart.",
            process.Stderr);
        using var client = GatewayProcess.ClientFor(port);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync("/version"));
        process.Dispose();
    }

    // TOR-01-EzMqmjt: McpAuth on, Broker__UpstreamClientSecret unset, OpenRouter key set → refuses.
    [Fact]
    public async Task Refuses_when_broker_secret_unset()
    {
        var process = await RunRefusedAsync(env => env["Broker__UpstreamClientSecret"] = null, out var port);

        Assert.NotEqual(0, process.ExitCode);
        Assert.Contains(
            "Broker__UpstreamClientSecret is not set. Set the OIDC client secret of the organization's sign-in app in the environment and restart.",
            process.Stderr);
        using var client = GatewayProcess.ClientFor(port);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync("/version"));
        process.Dispose();
    }

    // TOR-01-a1AeUH3: McpAuth on with the Broker settings present, OpenRouter__ApiKey unset → refuses.
    [Fact]
    public async Task Refuses_when_openrouter_key_unset()
    {
        var process = await RunRefusedAsync(env => env["OpenRouter__ApiKey"] = null, out var port);

        Assert.NotEqual(0, process.ExitCode);
        Assert.Contains(
            "OpenRouter__ApiKey is not set. Set the organization's OpenRouter key in the environment and restart.",
            process.Stderr);
        using var client = GatewayProcess.ClientFor(port);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync("/version"));
        process.Dispose();
    }

    // TOR-10-1rEKrTK: Storage:Database:Provider is "Postgres", ConnectionStrings:PeakMedia is not set, the
    // sign-in settings and OpenRouter key are set → non-zero exit; stderr names ConnectionStrings__PeakMedia
    // as the missing setting and says how to set it.
    [Fact]
    public async Task TOR_10_1rEKrTK_refuses_postgres_without_connection_string()
    {
        var process = await RunRefusedAsync(
            env =>
            {
                env["Storage__Database__Provider"] = "Postgres";
                env["ConnectionStrings__PeakMedia"] = null;
            },
            out _);

        Assert.NotEqual(0, process.ExitCode);
        Assert.Contains(
            "ConnectionStrings__PeakMedia is not set. Set it in the environment to the PostgreSQL connection string and restart.",
            process.Stderr);
        process.Dispose();
    }

    // TOR-10-pwbTDd3: Storage:Database:Provider is "Oracle" → non-zero exit; stderr names the value "Oracle"
    // and the allowed values "Sqlite" and "Postgres".
    [Fact]
    public async Task TOR_10_pwbTDd3_refuses_unknown_database_provider()
    {
        var process = await RunRefusedAsync(env => env["Storage__Database__Provider"] = "Oracle", out _);

        Assert.NotEqual(0, process.ExitCode);
        var refusal = Assert.Single(process.StderrLines, line => line.Contains("Storage:Database:Provider", StringComparison.Ordinal));
        Assert.Contains("\"Oracle\"", refusal, StringComparison.Ordinal);
        Assert.Contains("\"Sqlite\"", refusal, StringComparison.Ordinal);
        Assert.Contains("\"Postgres\"", refusal, StringComparison.Ordinal);
        process.Dispose();
    }

    // TOR-10-Js32034: ConnectionStrings:PeakMedia names a host and port where no database answers → non-zero
    // exit; stderr says the PostgreSQL database could not be reached and names the next action, and never
    // the connection string's password.
    [Fact]
    public async Task TOR_10_Js32034_refuses_when_postgres_cannot_be_reached()
    {
        var deadPort = FreePort.Next();
        var process = await RunRefusedAsync(
            env =>
            {
                env["Storage__Database__Provider"] = "Postgres";
                env["ConnectionStrings__PeakMedia"] = $"Host=127.0.0.1;Port={deadPort};Database=peakmedia;Username=gateway;Password=unreachable-pw-555;Timeout=3";
            },
            out var port);

        Assert.NotEqual(0, process.ExitCode);
        Assert.Contains(
            "The PostgreSQL database at 127.0.0.1/peakmedia could not be reached. Check ConnectionStrings__PeakMedia and that the database accepts connections, then restart.",
            process.Stderr);
        Assert.DoesNotContain("unreachable-pw-555", process.Stderr, StringComparison.Ordinal);
        using var client = GatewayProcess.ClientFor(port);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync("/version"));
        process.Dispose();
    }

    // TOR-11-QhDwkwJ: Storage:Audio:Provider is "S3", Storage:Audio:Bucket is not set, and the sign-in
    // settings and OpenRouter__ApiKey are set → non-zero exit; stderr names Storage:Audio:Bucket as the
    // missing setting and says how to set it.
    [Fact]
    public async Task TOR_11_QhDwkwJ_refuses_s3_without_bucket()
    {
        var process = await RunRefusedAsync(
            env =>
            {
                env["Storage__Audio__Provider"] = "S3";
                env["Storage__Audio__Bucket"] = null;
            },
            out var port);

        Assert.NotEqual(0, process.ExitCode);
        var refusal = Assert.Single(process.StderrLines, line => line.Contains("Storage:Audio:Bucket is not set", StringComparison.Ordinal));
        Assert.Contains("Set Storage__Audio__Bucket to the bucket name", refusal, StringComparison.Ordinal);
        using var client = GatewayProcess.ClientFor(port);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync("/version"));
        process.Dispose();
    }

    private static Task<ServerProcess> RunRefusedAsync(Action<Dictionary<string, string?>> configure, out int port)
    {
        port = FreePort.Next();
        return RunAsync(configure, port);
    }

    private static async Task<ServerProcess> RunAsync(Action<Dictionary<string, string?>> configure, int port)
    {
        using var data = new TempDirectory();
        var environment = GatewayProcess.ValidEnvironment(port, data);
        configure(environment);
        var process = GatewayProcess.Start(environment);
        await process.WaitForExitAsync(GatewayProcess.Timeout);
        return process;
    }
}
