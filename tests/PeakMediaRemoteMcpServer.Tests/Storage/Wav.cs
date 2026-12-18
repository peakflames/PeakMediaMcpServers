namespace PeakMediaRemoteMcpServer.Tests.Storage;

/// <summary>The "valid WAV" check the stateless-runtime requirements share: a RIFF/WAVE header and a body.</summary>
internal static class Wav
{
    public static void AssertValid(byte[]? bytes)
    {
        Assert.NotNull(bytes);
        Assert.True(bytes!.Length > WavAudio.HeaderLength, $"a WAV of {bytes.Length} bytes has no audio");
        Assert.Equal("RIFF", Encoding.ASCII.GetString(bytes, 0, 4));
        Assert.Equal("WAVE", Encoding.ASCII.GetString(bytes, 8, 4));
    }
}
