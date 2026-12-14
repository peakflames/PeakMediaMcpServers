namespace PeakMediaMcpServer.Tests.SoloNarration;

[Collection("StdioProcess")]
public class SoloToolSetTests
{
    // TOR-06-emXCHe2: the stdio server offers exactly synthesize_narration and list_voices (no my_usage).
    [Fact]
    public async Task TOR_06_emXCHe2_offers_exactly_synthesize_narration_and_list_voices()
    {
        await using var fake = await FakeOpenRouter.StartListeningAsync();
        using var client = await StdioClient.StartAsync(fake.BaseUrl!);

        var tools = await client.ListToolsAsync();

        Assert.Equal(["list_voices", "synthesize_narration"], tools.Select(t => t.GetProperty("name").GetString()).Order());
    }

    // TOR-06-FXNq0Rx: list_voices names the four gateway models and fake/tone.
    [Fact]
    public async Task TOR_06_FXNq0Rx_list_voices_includes_gateway_models_and_fake_tone()
    {
        await using var fake = await FakeOpenRouter.StartListeningAsync();
        using var client = await StdioClient.StartAsync(fake.BaseUrl!);

        var result = await client.CallToolAsync("list_voices", new Dictionary<string, object>());

        string[] models = ["google/gemini-3.8-flash-lite-tts", "google/gemini-3.8-flash-tts", "microsoft/mai-voice-2.1-flash", "microsoft/mai-voice-2.1", "fake/tone"];
        Assert.All(models, model => Assert.Contains($"### {model}\n", result.Text.ReplaceLineEndings("\n"), StringComparison.Ordinal));
    }
}
