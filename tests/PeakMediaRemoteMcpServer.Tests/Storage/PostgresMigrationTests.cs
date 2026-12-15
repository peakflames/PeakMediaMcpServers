namespace PeakMediaRemoteMcpServer.Tests.Storage;

/// <summary>The built gateway as a real child process against a fresh test PostgreSQL database.</summary>
[Collection("GatewayProcess")]
public class PostgresMigrationTests
{
    // TOR-10-wpsmfCh: Provider "Postgres" with an empty test database; the gateway is started, stopped and
    // started again. Each start answers GET /version with 200, and after the second start every table
    // holds the same rows as after the first.
    [PostgresFact]
    public async Task TOR_10_wpsmfCh_first_start_creates_the_schema_and_a_later_start_changes_nothing()
    {
        var database = await PostgresDatabase.CreateAsync();
        using var data = new TempDirectory();

        await RunUntilReadyAsync(database, data);
        var first = await database.SnapshotAsync();
        await RunUntilReadyAsync(database, data);
        var second = await database.SnapshotAsync();

        Assert.Contains("usage_log", first.Keys);
        Assert.Contains("oauth_clients", first.Keys);
        Assert.Equal(4, first["schema_version"].Count);
        Assert.Equal(first.Keys.Order(), second.Keys.Order());
        foreach (var (table, rows) in first)
        {
            Assert.Equal(rows, second[table]);
        }
    }

    // TOR-10-Ft2BC17: two gateways configured with the same empty test database are started at the same
    // time. Both answer GET /version with 200, and schema_version lists each migration exactly once.
    [PostgresFact]
    public async Task TOR_10_Ft2BC17_two_gateways_starting_together_apply_each_migration_once()
    {
        var database = await PostgresDatabase.CreateAsync();
        using var dataA = new TempDirectory();
        using var dataB = new TempDirectory();
        var portA = FreePort.Next();
        var portB = FreePort.Next();

        using var gatewayA = GatewayProcess.Start(Environment(database.ConnectionString, portA, dataA));
        using var gatewayB = GatewayProcess.Start(Environment(database.ConnectionString, portB, dataB));
        try
        {
            using var clientA = GatewayProcess.ClientFor(portA);
            using var clientB = GatewayProcess.ClientFor(portB);
            await Task.WhenAll(GatewayProcess.WaitUntilReadyAsync(gatewayA, clientA), GatewayProcess.WaitUntilReadyAsync(gatewayB, clientB));
            Assert.Equal(HttpStatusCode.OK, (await clientA.GetAsync("/version")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await clientB.GetAsync("/version")).StatusCode);
        }
        finally
        {
            await gatewayA.StopAsync();
            await gatewayB.StopAsync();
        }

        Assert.Equal(4L, await database.CountAsync("SELECT COUNT(*) FROM schema_version;"));
        Assert.Equal(4L, await database.CountAsync("SELECT COUNT(DISTINCT version) FROM schema_version;"));
        Assert.Equal(10L, await database.CountAsync("SELECT CAST(SUM(version) AS BIGINT) FROM schema_version;"));
    }

    // TOR-10-AvgPOKq: Provider "Postgres" and a database user that may not create tables. The process exits
    // non-zero, standard error holds an Error record naming the migration that failed and the next action,
    // and no request to GET /version is answered.
    [PostgresFact]
    public async Task TOR_10_AvgPOKq_a_failed_migration_stops_startup()
    {
        var database = await PostgresDatabase.CreateAsync();
        var role = await database.CreateRoleAsync("no-create-pw", canCreate: false);
        using var data = new TempDirectory();
        var port = FreePort.Next();

        using var process = GatewayProcess.Start(Environment(database.Server.ConnectionString(database.Name, role, "no-create-pw"), port, data));
        await process.WaitForExitAsync(GatewayProcess.Timeout);

        Assert.True(process.HasExited);
        Assert.NotEqual(0, process.ExitCode);
        Assert.Contains(
            process.StderrLines,
            line => line.Contains("[ERR]", StringComparison.Ordinal)
                && line.Contains("Schema migration 1 failed on PostgreSQL", StringComparison.Ordinal)
                && line.Contains("Grant the database user permission to create tables", StringComparison.Ordinal)
                && line.Contains("restart", StringComparison.Ordinal));
        Assert.DoesNotContain("no-create-pw", process.Stderr, StringComparison.Ordinal);
        using var client = GatewayProcess.ClientFor(port);
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync("/version"));
    }

    private static Dictionary<string, string?> Environment(string connectionString, int port, TempDirectory data)
    {
        var environment = GatewayProcess.ValidEnvironment(port, data);
        environment["Storage__Database__Provider"] = "Postgres";
        environment["ConnectionStrings__PeakMedia"] = connectionString;
        return environment;
    }

    private static async Task RunUntilReadyAsync(PostgresDatabase database, TempDirectory data)
    {
        var port = FreePort.Next();
        using var process = GatewayProcess.Start(Environment(database.ConnectionString, port, data));
        try
        {
            using var client = GatewayProcess.ClientFor(port);
            await GatewayProcess.WaitUntilReadyAsync(process, client);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/version")).StatusCode);
        }
        finally
        {
            await process.StopAsync();
        }
    }
}
