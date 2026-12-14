namespace PeakMediaRemoteMcpServer.Tests.Narration;

/// <summary>
/// Cache eviction as it runs in the gateway: the eviction service's own schedule
/// (<c>Storage:EvictionIntervalMinutes</c>) on the gateway's clock, observed through synthesize_narration.
/// </summary>
public class ScheduledEvictionTests
{
    private const int IntervalMinutes = 10;

    // Every test clip has 8 words; the fake answers 150 wpm → 3,200 ms of 24 kHz 16-bit mono PCM + a 44-byte header.
    private const long ClipBytes = (3200 * 48) + WavAudio.HeaderLength;

    private static Task<NarrationClient> StartWithRoomForThreeClipsAsync()
    {
        var maxGb = ClipBytes * 3.5 / (1024d * 1024 * 1024);
        return NarrationClient.StartAsync(overrides: new Dictionary<string, string?>
        {
            ["Storage:CacheMaxGb"] = maxGb.ToString("R", CultureInfo.InvariantCulture),
            ["Storage:EvictionIntervalMinutes"] = IntervalMinutes.ToString(CultureInfo.InvariantCulture),
        });
    }

    private static object Clip(int n, string name)
    {
        return NarrationClient.Clip(n, $"Clip {name} says hello to everyone listening today.");
    }

    /// <summary>Synthesizes the named clips in one call, a second after the previous call; returns each clip's "cached".</summary>
    private static async Task<IReadOnlyList<bool>> SynthesizeAsync(NarrationClient client, params string[] names)
    {
        client.Clock.Advance(TimeSpan.FromSeconds(1));
        var result = await client.SynthesizeAsync([.. names.Select((name, i) => Clip(i + 1, name))]);
        var entries = CachedFlags(result.Text);
        Assert.Equal(names.Length, entries.Count);
        return entries;
    }

    /// <summary>
    /// The "cached" field of every clip entry in the result's fenced JSON block. Accepts CRLF as well as LF
    /// line ends, so the check holds on Windows too.
    /// </summary>
    private static IReadOnlyList<bool> CachedFlags(string text)
    {
        var block = Assert.Single(Regex.Matches(text, "```json\\r?\\n(.*?)\\r?\\n```", RegexOptions.Singleline));
        using var document = JsonDocument.Parse(block.Groups[1].Value);
        return [.. document.RootElement.EnumerateArray().Select(entry => entry.GetProperty("cached").GetBoolean())];
    }

    /// <summary>
    /// Lets the eviction service's schedule come due by advancing the gateway's clock one interval at a time,
    /// until the pass has evicted a clip (it runs in the background; the cache index shows when it has).
    /// </summary>
    private static async Task LetTheEvictionServiceRunAsync(NarrationClient client)
    {
        for (var attempt = 0; attempt < 50; attempt++)
        {
            client.Clock.Advance(TimeSpan.FromMinutes(IntervalMinutes));
            for (var poll = 0; poll < 10; poll++)
            {
                if (await client.Host.CountRowsAsync("audio_cache") <= 3)
                {
                    return;
                }

                await Task.Delay(20);
            }
        }

        Assert.Fail("The eviction service did not run on its schedule.");
    }

    // TOR-04-SGh52Vj
    [Fact]
    public async Task TOR_04_SGh52Vj_scheduled_pass_evicts_the_least_recently_used_clip_over_the_cap()
    {
        await using var client = await StartWithRoomForThreeClipsAsync();
        Assert.Equal([false], await SynthesizeAsync(client, "A"));
        Assert.Equal([false], await SynthesizeAsync(client, "B"));
        Assert.Equal([false], await SynthesizeAsync(client, "C"));
        Assert.Equal([false], await SynthesizeAsync(client, "D"));

        await LetTheEvictionServiceRunAsync(client);

        Assert.Equal([true, true, true], await SynthesizeAsync(client, "B", "C", "D"));
        Assert.Equal([false], await SynthesizeAsync(client, "A"));
    }

    // TOR-04-rYFhU7O
    [Fact]
    public async Task TOR_04_rYFhU7O_cache_hit_keeps_a_clip_through_the_scheduled_pass()
    {
        await using var client = await StartWithRoomForThreeClipsAsync();
        await SynthesizeAsync(client, "A");
        await SynthesizeAsync(client, "B");
        await SynthesizeAsync(client, "C");
        Assert.Equal([true], await SynthesizeAsync(client, "A"));
        await SynthesizeAsync(client, "D");

        await LetTheEvictionServiceRunAsync(client);

        Assert.Equal([true], await SynthesizeAsync(client, "A"));
        Assert.Equal([false], await SynthesizeAsync(client, "B"));
    }
}
