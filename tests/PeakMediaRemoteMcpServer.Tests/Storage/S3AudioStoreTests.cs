namespace PeakMediaRemoteMcpServer.Tests.Storage;

/// <summary>
/// The S3 audio store as a signed-in caller and the bucket's owner see it: the in-process gateway with
/// <c>Storage:Audio:Provider</c> "S3" against the throwaway S3-compatible server.
/// </summary>
public class S3AudioStoreTests
{
    private const int IntervalMinutes = 10;

    // Every test clip has 8 words; the fake answers 150 wpm → 3,200 ms of 24 kHz 16-bit mono PCM + a 44-byte header.
    private const long ClipBytes = (3200 * 48) + WavAudio.HeaderLength;

    private static async Task<(NarrationClient Client, S3TestServer S3, string Bucket)> StartAsync(
        string? bucket = null,
        string prefix = "clips/",
        IDictionary<string, string?>? extra = null)
    {
        var s3 = await S3TestServer.GetAsync();
        var name = await s3.CreateBucketAsync(bucket);
        var overrides = s3.Settings(name, prefix);
        foreach (var (key, value) in extra ?? new Dictionary<string, string?>())
        {
            overrides[key] = value;
        }

        return (await NarrationClient.StartAsync(overrides: overrides), s3, name);
    }

    private static async Task<JsonElement> SynthesizeOneAsync(NarrationClient client, string text)
    {
        client.Clock.Advance(TimeSpan.FromSeconds(1));
        return Assert.Single(NarrationClient.Entries((await client.SynthesizeAsync([NarrationClient.Clip(1, text)])).Text));
    }

    // TOR-11-LQ2vBxp: Provider "S3", Bucket "peakmedia-test", Prefix "clips/" on the test S3-compatible
    // server. A signed-in caller synthesizes a clip with cacheKey K → the bucket holds "clips/K", a valid WAV.
    [S3Fact]
    public async Task TOR_11_LQ2vBxp_clip_is_stored_as_prefix_plus_cache_key()
    {
        var (client, s3, bucket) = await StartAsync("peakmedia-test", "clips/");
        await using var _ = client;

        var entry = await SynthesizeOneAsync(client, $"A clip kept in the bucket {Guid.NewGuid():N}.");
        var cacheKey = entry.GetProperty("cacheKey").GetString()!;

        Assert.Equal("peakmedia-test", bucket);
        Wav.AssertValid(await s3.ReadObjectAsync("peakmedia-test", $"clips/{cacheKey}"));
    }

    // TOR-11-XcDjHW7: Provider "S3"; a signed-in caller holds the url synthesize_narration returned for K.
    // GET that url → 200, Content-Type "audio/wav", the body equals the object's bytes, and no redirect to the bucket.
    [S3Fact]
    public async Task TOR_11_XcDjHW7_download_url_streams_the_s3_object_without_redirect()
    {
        var (client, s3, bucket) = await StartAsync();
        await using var _ = client;
        var entry = await SynthesizeOneAsync(client, "A clip served through the gateway itself.");
        var url = entry.GetProperty("url").GetString()!;
        var objectBytes = await s3.ReadObjectAsync(bucket, $"clips/{entry.GetProperty("cacheKey").GetString()}");

        // The test client never follows redirects, so a redirect would show here as a 3xx.
        using var response = await client.DownloadAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("audio/wav", response.Content.Headers.ContentType?.MediaType);
        Assert.Null(response.Headers.Location);
        Assert.Equal(objectBytes, await response.Content.ReadAsByteArrayAsync());
    }

    // TOR-11-jea2qMm: Provider "S3", Prefix "clips/"; the cache lists K but "clips/K" was deleted from the
    // bucket. synthesize_narration for that clip → "cached": false, and the bucket holds "clips/K" again.
    [S3Fact]
    public async Task TOR_11_jea2qMm_missing_object_is_a_cache_miss()
    {
        var (client, s3, bucket) = await StartAsync();
        await using var _ = client;
        const string text = "A clip whose object goes missing from the bucket.";
        var cacheKey = (await SynthesizeOneAsync(client, text)).GetProperty("cacheKey").GetString()!;
        await s3.DeleteObjectAsync(bucket, $"clips/{cacheKey}");
        Assert.Equal(1L, await client.Host.CountRowsAsync("audio_cache"));

        var again = await SynthesizeOneAsync(client, text);

        Assert.Equal(cacheKey, again.GetProperty("cacheKey").GetString());
        Assert.False(again.GetProperty("cached").GetBoolean());
        Wav.AssertValid(await s3.ReadObjectAsync(bucket, $"clips/{cacheKey}"));
    }

    // TOR-11-o6zO2mU: Provider "S3"; Storage:CacheMaxGb holds at most 3 test clips; the cache holds A, B
    // and C with A least recently used. A caller synthesizes D and the eviction service has run → the
    // bucket no longer holds A's object.
    [S3Fact]
    public async Task TOR_11_o6zO2mU_eviction_deletes_the_evicted_clip_object()
    {
        var maxGb = ClipBytes * 3.5 / (1024d * 1024 * 1024);
        var (client, s3, bucket) = await StartAsync(extra: new Dictionary<string, string?>
        {
            ["Storage:CacheMaxGb"] = maxGb.ToString("R", CultureInfo.InvariantCulture),
            ["Storage:EvictionIntervalMinutes"] = IntervalMinutes.ToString(CultureInfo.InvariantCulture),
        });
        await using var _ = client;
        var keys = new Dictionary<string, string>();
        foreach (var name in new[] { "A", "B", "C", "D" })
        {
            var entry = await SynthesizeOneAsync(client, $"Clip {name} says hello to everyone listening today.");
            keys[name] = entry.GetProperty("cacheKey").GetString()!;
        }

        Assert.NotNull(await s3.ReadObjectAsync(bucket, $"clips/{keys["A"]}"));

        // The eviction service runs on its own schedule: advance the gateway's clock until the pass has run.
        var evicted = false;
        for (var attempt = 0; attempt < 50 && !evicted; attempt++)
        {
            client.Clock.Advance(TimeSpan.FromMinutes(IntervalMinutes));
            for (var poll = 0; poll < 10 && !evicted; poll++)
            {
                evicted = await s3.ReadObjectAsync(bucket, $"clips/{keys["A"]}") is null;
                if (!evicted)
                {
                    await Task.Delay(20);
                }
            }
        }

        Assert.True(evicted, "the bucket still holds clip A's object after the eviction service ran");
        foreach (var name in new[] { "B", "C", "D" })
        {
            Assert.NotNull(await s3.ReadObjectAsync(bucket, $"clips/{keys[name]}"));
        }
    }
}
