namespace PeakMediaRemoteMcpServer.Tests.Storage;

/// <summary>The in-process gateway on a fresh test PostgreSQL database, with callers signed in through the real broker flow.</summary>
public class PostgresDataTests
{
    private const string Marker = "Zebra-quartz-lantern-7391";

    // TOR-10-ldqTcoX: Provider "Postgres", ConnectionStrings:PeakMedia names an empty test database and
    // carries its password, Storage:DatabasePath names directory D; a signed-in caller completes a
    // synthesize_narration call for 2 clips. my_usage shows that call's cost as spent this month, the
    // PostgreSQL database holds that call's usage (2 clip rows) for the caller, and D holds no database file.
    [PostgresFact]
    public async Task TOR_10_ldqTcoX_every_table_lives_in_postgres_and_no_database_file_is_written()
    {
        var database = await PostgresDatabase.CreateAsync();
        using var directory = new TempDirectory();
        var settings = database.Settings();
        settings["Storage:DatabasePath"] = directory.File("peakmedia.db");
        await using var client = await NarrationClient.StartAsync(overrides: settings);
        client.OpenRouter.CostFor = _ => 1.25m;

        var result = await client.SynthesizeAsync(NarrationClient.Clips(2));

        Assert.False(result.Text.StartsWith("ERROR:", StringComparison.Ordinal), result.Text);
        Assert.Equal("$2.50", NarrationClient.UsageTable((await client.MyUsageAsync()).Text)["spent"]);
        var subject = await UsageSeed.SubjectOfAsync(client.Host);
        Assert.Equal(2L, await database.CountAsync("SELECT COUNT(*) FROM usage_log WHERE subject = @subject;", ("@subject", subject)));
        Assert.Equal(2_500_000_000L, await database.CountAsync("SELECT CAST(SUM(cost_nanousd) AS BIGINT) FROM usage_log WHERE subject = @subject;", ("@subject", subject)));
        var databaseFiles = Directory.GetFiles(directory.Path, "*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".db", StringComparison.Ordinal) || f.EndsWith("-wal", StringComparison.Ordinal) || f.EndsWith("-shm", StringComparison.Ordinal));
        Assert.Empty(databaseFiles);
    }

    // TOR-10-aS1F4BS: Provider "Postgres" with an empty test database; an MCP client registers, signs in
    // through the test sign-in server and requests the tool list. The list holds synthesize_narration,
    // list_voices and my_usage, and the database holds that client's registration.
    [PostgresFact]
    public async Task TOR_10_aS1F4BS_broker_sign_in_completes_with_state_in_postgres()
    {
        var database = await PostgresDatabase.CreateAsync();
        await using var stub = await StubOidcIssuer.StartAsync();
        await using var host = await GatewayTestHost.StartAsync(stub, database.Settings());

        var signedIn = await TestSignIn.SignInAsync(host.Client, stub, StubUser.For("lee@example.com"));
        var tools = await ListToolNamesAsync(host, signedIn.AccessToken);

        Assert.Contains("synthesize_narration", tools);
        Assert.Contains("list_voices", tools);
        Assert.Contains("my_usage", tools);
        Assert.Equal(1L, await database.CountAsync("SELECT COUNT(*) FROM oauth_clients WHERE client_id = @id;", ("@id", signedIn.Client.ClientId)));
    }

    // TOR-10-R6FLRlp: Provider "Postgres" and a signed-in caller under quota; the caller synthesizes one
    // clip "Zebra-quartz-lantern-7391 is the marker sentence."; no column of any row of any table holds
    // the marker (each row is searched in its full text form, every column at once).
    [PostgresFact]
    public async Task TOR_10_R6FLRlp_narration_text_is_never_stored_in_postgres()
    {
        var database = await PostgresDatabase.CreateAsync();
        await using var client = await NarrationClient.StartAsync(overrides: database.Settings());

        var result = await client.SynthesizeAsync([NarrationClient.Clip(1, $"{Marker} is the marker sentence.")]);

        Assert.False(result.Text.StartsWith("ERROR:", StringComparison.Ordinal), result.Text);
        Assert.Equal($"{Marker} is the marker sentence.", Assert.Single(client.OpenRouter.Requests).Input);
        var tables = await database.TablesAsync();
        Assert.Contains("usage_log", tables);
        Assert.Equal(1L, await database.CountAsync("SELECT COUNT(*) FROM usage_log;"));
        foreach (var table in tables)
        {
            var hits = await database.CountAsync($"SELECT COUNT(*) FROM \"{table}\" AS r WHERE strpos(r::text, @marker) > 0;", ("@marker", Marker));
            Assert.True(hits == 0, $"{table} holds the narration text");
        }
    }

    private static async Task<IReadOnlyList<string>> ListToolNamesAsync(GatewayTestHost host, string accessToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/mcp")
        {
            Content = new StringContent("""{"jsonrpc":"2.0","id":3,"method":"tools/list","params":{}}""", Encoding.UTF8, "application/json"),
        };
        request.Headers.Accept.ParseAdd("application/json");
        request.Headers.Accept.ParseAdd("text/event-stream");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var response = await host.Client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = await TestSignIn.ReadJsonRpcAsync(response);
        return [.. document.RootElement.GetProperty("result").GetProperty("tools").EnumerateArray().Select(t => t.GetProperty("name").GetString()!)];
    }
}
