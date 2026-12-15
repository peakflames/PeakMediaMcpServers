using PeakMediaRemoteMcpServer.Tests.Storage;

namespace PeakMediaRemoteMcpServer.Tests.Usage;

/// <summary>
/// A gateway with PostgreSQL and S3 and no writable volume, stopped and started again: each start gets a
/// fresh temporary directory (a fresh filesystem — nothing the first start wrote to disk is there) and the
/// same database and bucket.
/// </summary>
public class StatelessRestartTests
{
    private static async Task<Dictionary<string, string?>> PostgresAndS3Async()
    {
        var database = await PostgresDatabase.CreateAsync();
        var s3 = await S3TestServer.GetAsync();
        var settings = database.Settings();
        foreach (var (key, value) in s3.Settings(await s3.CreateBucketAsync(), "clips/"))
        {
            settings[key] = value;
        }

        return settings;
    }

    // TOR-11-jjlP1YR: Provider "Postgres" and Audio:Provider "S3"; the caller spent $0.52 this month, an
    // administrator set their quota to $60.00, and clip K is cached. After a restart on a fresh filesystem
    // with the same database and bucket, my_usage shows "$0.52" / "$60.00" and K reports "cached": true.
    [PostgresFact]
    public async Task TOR_11_jjlP1YR_usage_quota_and_cache_survive_restart_on_postgres_and_s3()
    {
        var settings = await PostgresAndS3Async();
        var clipK = new[] { NarrationClient.Clip(1, "The clip with cache key K, kept in the bucket.") };
        string cacheKey;

        await using (var first = await NarrationClient.StartAsync(overrides: settings))
        {
            first.OpenRouter.CostFor = _ => 0.52m;
            var entry = Assert.Single(NarrationClient.Entries((await first.SynthesizeAsync(clipK)).Text));
            Assert.False(entry.GetProperty("cached").GetBoolean());
            cacheKey = entry.GetProperty("cacheKey").GetString()!;
            await UsageSeed.SetQuotaAsync(first.Host, 60m);
            var usage = NarrationClient.UsageTable((await first.MyUsageAsync()).Text);
            Assert.Equal("$0.52", usage["spent"]);
            Assert.Equal("$60.00", usage["quota"]);
        }

        await using var second = await NarrationClient.StartAsync(overrides: settings);

        var after = NarrationClient.UsageTable((await second.MyUsageAsync()).Text);
        Assert.Equal("$0.52", after["spent"]);
        Assert.Equal("$60.00", after["quota"]);
        var again = Assert.Single(NarrationClient.Entries((await second.SynthesizeAsync(clipK)).Text));
        Assert.Equal(cacheKey, again.GetProperty("cacheKey").GetString());
        Assert.True(again.GetProperty("cached").GetBoolean());
        Assert.Empty(second.OpenRouter.Requests);
    }

    // TOR-11-U1BIteO: Provider "Postgres" and Audio:Provider "S3"; a caller holds a gateway access token
    // and a clip download url issued 2 minutes earlier. After a restart on a fresh filesystem with the same
    // database and bucket, a tool call with that token succeeds and GET on that url returns 200 with the WAV.
    [PostgresFact]
    public async Task TOR_11_U1BIteO_tokens_and_download_links_survive_restart()
    {
        var settings = await PostgresAndS3Async();
        string accessToken;
        string url;
        byte[] wav;
        DateTimeOffset issuedAt;

        await using (var first = await NarrationClient.StartAsync(overrides: settings))
        {
            accessToken = first.AccessToken;
            issuedAt = first.Clock.GetUtcNow();
            var entry = Assert.Single(NarrationClient.Entries((await first.SynthesizeAsync([NarrationClient.Clip(1, "A link that outlives the gateway process.")])).Text));
            url = entry.GetProperty("url").GetString()!;
            using var download = await first.DownloadAsync(url);
            Assert.Equal(HttpStatusCode.OK, download.StatusCode);
            wav = await download.Content.ReadAsByteArrayAsync();
        }

        // The gateway comes back 2 minutes after it issued the token and the link.
        await using var second = await NarrationClient.StartAsync(overrides: settings, now: issuedAt + TimeSpan.FromMinutes(2));

        var usage = await second.MyUsageAsync(accessToken);
        Assert.DoesNotContain("ERROR:", usage.Text, StringComparison.Ordinal);
        Assert.Contains("spent", usage.Text, StringComparison.Ordinal);

        using var response = await second.DownloadAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("audio/wav", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsByteArrayAsync();
        Wav.AssertValid(body);
        Assert.Equal(wav, body);
    }
}
