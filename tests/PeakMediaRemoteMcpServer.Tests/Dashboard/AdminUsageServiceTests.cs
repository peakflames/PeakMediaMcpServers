namespace PeakMediaRemoteMcpServer.Tests.Dashboard;

public class AdminUsageServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 12, 10, 0, 0, TimeSpan.Zero);

    private static ClaimsPrincipal AdaSession()
    {
        return DashboardAuthSetup.SessionPrincipal("00uada-admin", "ada@example.com", isAdmin: true);
    }

    private static async Task<NarrationClient> StartWithUsersAsync(params string[] others)
    {
        var client = await NarrationClient.StartAsync(now: Now);
        foreach (var email in others)
        {
            await client.SignInAnotherAsync(email);
        }

        return client;
    }

    private static Task<FluentResults.Result<AdminUsageReport>> ReadAsync(NarrationClient client, string month = "2026-11", ClaimsPrincipal? principal = null)
    {
        return client.Host.Services.GetRequiredService<AdminUsageService>().GetAsync(principal ?? AdaSession(), month, CancellationToken.None);
    }

    // Convention check: Security Baseline
    // Access rule: a signed-in person without the admin role gets no rows, only a failure.
    [Fact]
    public async Task Non_admin_is_refused_and_sees_no_data()
    {
        await using var client = await StartWithUsersAsync();
        await UsageSeed.SpendAsync(client.Host, 1.00m);
        var pat = DashboardAuthSetup.SessionPrincipal(await UsageSeed.SubjectOfAsync(client.Host), "pat@example.com", isAdmin: false);

        var report = await ReadAsync(client, principal: pat);

        Assert.True(report.IsFailed);
        Assert.True((await ReadAsync(client, principal: new ClaimsPrincipal())).IsFailed);
        Assert.True((await ReadAsync(client, "2027-01")).IsFailed);
    }
}
