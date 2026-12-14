namespace PeakMediaRemoteMcpServer.Tests.Dashboard;

public class DashboardUsageServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 12, 10, 0, 0, TimeSpan.Zero);

    private static async Task<ClaimsPrincipal> PatSessionAsync(GatewayTestHost host)
    {
        var subject = await UsageSeed.SubjectOfAsync(host);
        return DashboardAuthSetup.SessionPrincipal(subject, "pat@example.com", isAdmin: false);
    }

    // Convention check: Security Baseline
    // The month comes from the list shown; anything else is refused. The caller comes from the session only.
    [Fact]
    public async Task Unlisted_month_and_signed_out_principal_are_refused()
    {
        await using var client = await NarrationClient.StartAsync(now: Now);
        var service = client.Host.Services.GetRequiredService<DashboardUsageService>();

        Assert.True((await service.GetAsync(await PatSessionAsync(client.Host), "2027-01", CancellationToken.None)).IsFailed);
        Assert.True((await service.GetAsync(new ClaimsPrincipal(), "2026-11", CancellationToken.None)).IsFailed);
    }
}
