namespace PeakMediaRemoteMcpServer.Tests;

/// <summary>
/// The platform probes as a container platform calls them: the in-process gateway with its real database
/// (SQLite, or PostgreSQL in the PostgreSQL suite run) and, where the Given names S3, the throwaway
/// S3-compatible server. Requests carry no Authorization header and no session cookie.
/// </summary>
public class HealthEndpointTests
{
    // TOR-12-kvBBscu: the gateway runs, its database has stopped answering, no Authorization and no
    // session cookie → GET /healthz is 200.
    [Fact]
    public async Task TOR_12_kvBBscu_healthz_200_while_database_down()
    {
        await using var host = await GatewayTestHost.StartAsync();
        host.SetStorageFault(new StorageFaultSwitch(true, TimeSpan.Zero));

        using var response = await host.Client.GetAsync("/healthz");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // TOR-12-QbmNIBj: the database answers and the audio store is reachable, no Authorization and no
    // session cookie → GET /readyz is 200. (The PostgreSQL suite run repeats this on PostgreSQL.)
    [Fact]
    public async Task TOR_12_QbmNIBj_readyz_200_when_dependencies_answer()
    {
        await using var host = await GatewayTestHost.StartAsync();

        using var response = await host.Client.GetAsync("/readyz");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // TOR-12-4BKrKne: the database has stopped answering → GET /readyz is 503, application/problem+json,
    // and "detail" names the database and the next action.
    [Fact]
    public async Task TOR_12_4BKrKne_readyz_503_names_database()
    {
        await using var host = await GatewayTestHost.StartAsync();
        host.SetStorageFault(new StorageFaultSwitch(true, TimeSpan.Zero));

        using var response = await host.Client.GetAsync("/readyz");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var detail = await DetailAsync(response);
        Assert.Contains("database", detail, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Check", detail, StringComparison.Ordinal);
    }

    // TOR-12-VSuQI20: Storage:Audio:Provider "S3" and the configured bucket does not exist on the test
    // S3-compatible server → GET /readyz is 503, application/problem+json, and "detail" names the audio
    // store and the next action.
    [S3Fact]
    public async Task TOR_12_VSuQI20_readyz_503_names_audio_store()
    {
        var s3 = await S3TestServer.GetAsync();
        var missingBucket = $"never-created-{Guid.NewGuid():N}";
        await using var host = await GatewayTestHost.StartAsync(s3.Settings(missingBucket));

        using var response = await host.Client.GetAsync("/readyz");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var detail = await DetailAsync(response);
        Assert.Contains("audio store", detail, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Check", detail, StringComparison.Ordinal);
    }

    // TOR-12-fdxB8Od: "pat@example.com" has used the gateway; ConnectionStrings:PeakMedia names the host
    // "db.example.com"; Storage:Audio:Bucket is "peakmedia-test", which does not exist on the test
    // S3-compatible server → neither the /healthz nor the /readyz body contains "pat@example.com",
    // "db.example.com" or "peakmedia-test".
    [S3Fact]
    public async Task TOR_12_fdxB8Od_probes_return_no_user_data_or_config()
    {
        var s3 = await S3TestServer.GetAsync();
        await s3.DeleteBucketAsync("peakmedia-test");
        var overrides = s3.Settings("peakmedia-test");
        // The connection string is configured (and names its host) while the provider stays SQLite.
        overrides["Storage:Database:Provider"] = "Sqlite";
        overrides["ConnectionStrings:PeakMedia"] = "Host=db.example.com;Database=peakmedia;Username=peakmedia";
        await using var host = await GatewayTestHost.StartAsync(overrides);
        await UsedTheGatewayAsync(host, "pat@example.com");

        using var healthz = await host.Client.GetAsync("/healthz");
        using var readyz = await host.Client.GetAsync("/readyz");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, readyz.StatusCode);
        foreach (var body in new[] { await healthz.Content.ReadAsStringAsync(), await readyz.Content.ReadAsStringAsync() })
        {
            Assert.DoesNotContain("pat@example.com", body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("db.example.com", body, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("peakmedia-test", body, StringComparison.OrdinalIgnoreCase);
        }
    }

    private static async Task<string> DetailAsync(HttpResponseMessage response)
    {
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("detail").GetString() ?? string.Empty;
    }

    /// <summary>The person signed in once and has a recorded usage row, through the gateway's own stores.</summary>
    private static async Task UsedTheGatewayAsync(GatewayTestHost host, string email)
    {
        var subject = $"00u-{Guid.NewGuid():N}";
        var signedIn = await host.Services.GetRequiredService<UserStore>().UpsertSignInAsync(subject, email, false, DateTimeOffset.UtcNow);
        Assert.True(signedIn.IsSuccess);
        var caller = new Caller(subject, email, IsAdmin: false);
        var recorded = await host.Services.GetRequiredService<UsageStore>().RecordAsync(
            caller,
            subject,
            new UsageEntry(UsageSeed.Model, "Rasalgethi", 40, 0.01m, "seed-health.wav", CacheHit: false),
            CancellationToken.None);
        Assert.True(recorded.IsSuccess, recorded.IsFailed ? recorded.Errors[0].Message : null);
    }
}
