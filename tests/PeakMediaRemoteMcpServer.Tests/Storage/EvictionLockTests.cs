namespace PeakMediaRemoteMcpServer.Tests.Storage;

/// <summary>Two copies of the gateway sharing one PostgreSQL database and one bucket, each running its own eviction service.</summary>
public class EvictionLockTests
{
    private const int IntervalMinutes = 10;

    // Every test clip has 8 words; the fake answers 150 wpm → 3,200 ms of 24 kHz 16-bit mono PCM + a 44-byte header.
    private const long ClipBytes = (3200 * 48) + WavAudio.HeaderLength;

    private const int Rounds = 4;

    // TOR-11-Uj34lmU: gateways A and B share one test PostgreSQL database and one test bucket; CacheMaxGb
    // holds at most 3 test clips; the cache holds 5 clips. The eviction services of A and B run at the same
    // time → exactly the 2 least recently used clips were evicted, and the cache holds the other 3.
    // The race is run several rounds so that, without the lock, both copies would trim the cache at once.
    [PostgresFact]
    public async Task TOR_11_Uj34lmU_two_copies_evict_once()
    {
        var database = await PostgresDatabase.CreateAsync();
        var s3 = await S3TestServer.GetAsync();
        var bucket = await s3.CreateBucketAsync();
        var settings = database.Settings();
        foreach (var (key, value) in s3.Settings(bucket, "clips/"))
        {
            settings[key] = value;
        }

        settings["Storage:CacheMaxGb"] = (ClipBytes * 3.5 / (1024d * 1024 * 1024)).ToString("R", CultureInfo.InvariantCulture);
        settings["Storage:EvictionIntervalMinutes"] = IntervalMinutes.ToString(CultureInfo.InvariantCulture);

        await using var gatewayA = await NarrationClient.StartAsync(overrides: settings);
        await using var gatewayB = await NarrationClient.StartAsync(overrides: settings);

        var cached = new List<string>();
        var evictedSoFar = new List<string>();
        for (var round = 0; round < Rounds; round++)
        {
            // Fill the cache to 5 clips, each used a second after the one before (oldest first in `cached`).
            while (cached.Count < 5)
            {
                gatewayA.Clock.Advance(TimeSpan.FromSeconds(1));
                gatewayB.Clock.Advance(TimeSpan.FromSeconds(1));
                var text = $"Round {round} clip {cached.Count} says hello today.";
                var entry = Assert.Single(NarrationClient.Entries((await gatewayA.SynthesizeAsync([NarrationClient.Clip(1, text)])).Text));
                Assert.False(entry.GetProperty("cached").GetBoolean());
                cached.Add(entry.GetProperty("cacheKey").GetString()!);
            }

            var leastRecentlyUsed = cached.Take(2).ToList();

            // Both copies' eviction schedules come due together.
            await RaceAsync(gatewayA, gatewayB, database);

            evictedSoFar.AddRange(leastRecentlyUsed);
            cached.RemoveRange(0, 2);

            Assert.Equal(evictedSoFar.Order(StringComparer.Ordinal), await KeysAsync(database, "SELECT cache_key FROM cache_evictions;"));
            Assert.Equal(cached.Order(StringComparer.Ordinal), await KeysAsync(database, "SELECT cache_key FROM audio_cache;"));
            foreach (var key in cached)
            {
                Assert.NotNull(await s3.ReadObjectAsync(bucket, $"clips/{key}"));
            }
        }
    }

    /// <summary>
    /// Advances both copies' clocks by one eviction interval at the same moment, then waits until the cache
    /// is trimmed and both passes have had time to finish.
    /// </summary>
    private static async Task RaceAsync(NarrationClient a, NarrationClient b, PostgresDatabase database)
    {
        await Task.WhenAll(
            Task.Run(() => a.Clock.Advance(TimeSpan.FromMinutes(IntervalMinutes))),
            Task.Run(() => b.Clock.Advance(TimeSpan.FromMinutes(IntervalMinutes))));
        for (var poll = 0; poll < 250; poll++)
        {
            if (await database.CountAsync("SELECT COUNT(*) FROM audio_cache;") <= 3)
            {
                // The other copy's pass, if it got the lock after the first committed, finds nothing to trim.
                await Task.Delay(500);
                return;
            }

            await Task.Delay(20);
        }

        Assert.Fail("Neither copy's eviction service ran on its schedule.");
    }

    private static async Task<List<string>> KeysAsync(PostgresDatabase database, string sql)
    {
        await using var connection = await database.Server.OpenAdminAsync(database.Name);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        var keys = new List<string>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            keys.Add(reader.GetString(0));
        }

        keys.Sort(StringComparer.Ordinal);
        return keys;
    }
}
