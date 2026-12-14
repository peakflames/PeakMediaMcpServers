namespace PeakMediaRemoteMcpServer.Tests.Dashboard;

/// <summary>User Detail (S-03)'s quota actions, through the real stores and the real sign-in.</summary>
public class UserDetailServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 12, 10, 0, 0, TimeSpan.Zero);

    private static UserDetailService Service(NarrationClient client)
    {
        return client.Host.Services.GetRequiredService<UserDetailService>();
    }

    private static async Task<string> QuotaShownByMyUsageAsync(NarrationClient client)
    {
        return NarrationClient.UsageTable((await client.MyUsageAsync()).Text)["quota"];
    }

    // Convention check: Security Baseline
    // TOR-08-QNNE1fW: a non-admin session cannot change anyone's quota.
    [Fact]
    public async Task TOR_08_QNNE1fW_non_admin_cannot_save_or_reset()
    {
        await using var client = await NarrationClient.StartAsync(now: Now);
        var subject = await UsageSeed.SubjectOfAsync(client.Host);
        var patSession = DashboardAuthSetup.SessionPrincipal(subject, "pat@example.com", isAdmin: false);

        Assert.Equal(QuotaChangeOutcome.SaveFailed, (await Service(client).SaveQuotaAsync(patSession, subject, "pat@example.com", "1000", CancellationToken.None)).Outcome);
        Assert.Equal(QuotaChangeOutcome.SaveFailed, (await Service(client).ResetQuotaAsync(patSession, subject, CancellationToken.None)).Outcome);
        Assert.Equal("$25.00", await QuotaShownByMyUsageAsync(client));
    }
}
