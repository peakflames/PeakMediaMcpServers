namespace PeakMediaRemoteMcpServer.Tests.Dashboard;

public class CacheStatsReaderTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 12, 10, 0, 0, TimeSpan.Zero);

    private static ClaimsPrincipal AdaSession()
    {
        return DashboardAuthSetup.SessionPrincipal("00uada-admin", "ada@example.com", isAdmin: true);
    }

    private static Task<NarrationClient> StartAsync()
    {
        return NarrationClient.StartAsync(now: Now, overrides: new Dictionary<string, string?> { ["Storage:CacheMaxGb"] = "20" });
    }

    private static Task<FluentResults.Result<CacheStats>> ReadAsync(NarrationClient client, ClaimsPrincipal? principal = null)
    {
        return client.Host.Services.GetRequiredService<CacheStatsReader>().GetAsync(principal ?? AdaSession(), CancellationToken.None);
    }

    // Convention check: Security Baseline
    // Access rule: the cache figures cover every user, so a person without the admin role is refused.
    [Fact]
    public async Task Non_admin_is_refused()
    {
        await using var client = await StartAsync();
        var pat = DashboardAuthSetup.SessionPrincipal("00upat", "pat@example.com", isAdmin: false);

        Assert.True((await ReadAsync(client, pat)).IsFailed);
        Assert.True((await ReadAsync(client, new ClaimsPrincipal())).IsFailed);
    }
}
