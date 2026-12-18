namespace PeakMediaRemoteMcpServer.Tests.Storage;

public class AudioStoreTests
{
    // TOR-11-HEYuq1c: Storage:Audio:Provider is not set and Storage:DatabasePath is '<data>/peakmedia.db'.
    // A signed-in caller synthesizes a clip → a valid WAV for it exists in the audio directory next to the
    // database ('<data>/audio/<cacheKey>').
    [Fact]
    public async Task TOR_11_HEYuq1c_default_store_writes_the_wav_next_to_the_database()
    {
        using var root = new TempDirectory();
        var data = Path.Combine(root.Path, "data");
        Directory.CreateDirectory(data);
        var overrides = new Dictionary<string, string?> { ["Storage:DatabasePath"] = Path.Combine(data, "peakmedia.db") };
        await using var client = await NarrationClient.StartAsync(overrides: overrides);

        var result = await client.SynthesizeAsync([NarrationClient.Clip(1, "A clip kept next to the database.")]);
        var cacheKey = Assert.Single(NarrationClient.Entries(result.Text)).GetProperty("cacheKey").GetString()!;

        var file = Path.Combine(data, "audio", cacheKey);
        Assert.True(File.Exists(file), $"no WAV at {file}");
        Wav.AssertValid(await File.ReadAllBytesAsync(file));
    }
}
