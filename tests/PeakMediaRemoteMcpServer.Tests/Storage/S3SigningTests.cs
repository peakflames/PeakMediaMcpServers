namespace PeakMediaRemoteMcpServer.Tests.Storage;

/// <summary>
/// Which AWS identity the gateway signs its S3 requests with: the in-process gateway reaches the
/// S3-compatible test server through <see cref="S3RecordingProxy"/>, which records every request's
/// <c>Authorization</c> header.
/// </summary>
public class S3SigningTests
{
    // TOR-11-yXbR1Lr: Provider "S3" on the test S3-compatible server; no AWS access key in the gateway's
    // configuration; the gateway runs under a test AWS identity from the standard credential chain. A
    // signed-in caller synthesizes a clip and downloads its url → every request the server receives from
    // the gateway carries a SigV4 signature naming the test identity's access key, and the download
    // returns the clip's WAV.
    [S3Fact]
    public async Task TOR_11_yXbR1Lr_s3_requests_are_signed_with_the_identity_the_gateway_runs_under()
    {
        var s3 = await S3TestServer.GetAsync();
        var bucket = await s3.CreateBucketAsync();
        await using var proxy = await S3RecordingProxy.StartAsync(s3.ServiceUrl);
        var settings = s3.Settings(bucket, "clips/");
        settings["Storage:Audio:ServiceUrl"] = proxy.ServiceUrl;
        await using var client = await NarrationClient.StartAsync(overrides: settings);

        // No AWS access key in the gateway's configuration: the Storage section carries none.
        var storage = client.Host.Services.GetRequiredService<IConfiguration>().GetSection("Storage");
        foreach (var setting in storage.AsEnumerable())
        {
            Assert.DoesNotContain(S3TestServer.AccessKeyId, setting.Value ?? string.Empty, StringComparison.Ordinal);
        }

        var entry = Assert.Single(NarrationClient.Entries((await client.SynthesizeAsync([NarrationClient.Clip(1, $"A clip signed by the gateway's own identity {Guid.NewGuid():N}.")])).Text));
        using var download = await client.DownloadAsync(entry.GetProperty("url").GetString()!);

        Assert.NotEmpty(proxy.Requests);
        Assert.Contains(proxy.Requests, r => r.Method == "PUT");
        Assert.Contains(proxy.Requests, r => r.Method == "GET");
        foreach (var request in proxy.Requests)
        {
            Assert.NotNull(request.Authorization);
            Assert.StartsWith("AWS4-HMAC-SHA256 ", request.Authorization, StringComparison.Ordinal);
            Assert.Contains($"Credential={S3TestServer.AccessKeyId}/", request.Authorization, StringComparison.Ordinal);
        }

        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("audio/wav", download.Content.Headers.ContentType?.MediaType);
        Wav.AssertValid(await download.Content.ReadAsByteArrayAsync());
    }
}
