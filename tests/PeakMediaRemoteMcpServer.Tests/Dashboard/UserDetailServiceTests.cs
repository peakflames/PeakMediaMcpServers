namespace PeakMediaRemoteMcpServer.Tests.Dashboard;

/// <summary>User Detail (S-03)'s data and quota actions, through the real stores and the real sign-in.</summary>
public class UserDetailServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 12, 10, 0, 0, TimeSpan.Zero);

    private const string Marker = "Zebra-quartz-lantern-7391 is the marker sentence.";

    private static ClaimsPrincipal AdaSession()
    {
        return DashboardAuthSetup.SessionPrincipal("00uada-admin", "ada@example.com", isAdmin: true);
    }

    private static UserDetailService Service(NarrationClient client)
    {
        return client.Host.Services.GetRequiredService<UserDetailService>();
    }

    private static async Task<UserDetailReport> ReadAsync(NarrationClient client, string month = "2026-11")
    {
        var subject = await UsageSeed.SubjectOfAsync(client.Host);
        var report = await Service(client).GetAsync(AdaSession(), subject, month, CancellationToken.None);
        Assert.True(report.IsSuccess, report.IsFailed ? report.Errors[0].Message : null);
        return report.Value;
    }

    private static async Task<string> QuotaShownByMyUsageAsync(NarrationClient client)
    {
        return NarrationClient.UsageTable((await client.MyUsageAsync()).Text)["quota"];
    }

    // TOR-08-JeFRxDI: a clip with the marker text, then the same clip again as a cache hit → newest first
    // (cached $0.00, then synthesized), and no field of the report holds the narration text.
    [Fact]
    public async Task TOR_08_JeFRxDI_one_row_per_clip_newest_first_without_text()
    {
        await using var client = await NarrationClient.StartAsync(now: Now);
        var first = await client.SynthesizeAsync([NarrationClient.Clip(1, Marker)]);
        Assert.DoesNotContain("ERROR", first.Text);
        client.Clock.Advance(TimeSpan.FromMinutes(1));
        var second = await client.SynthesizeAsync([NarrationClient.Clip(1, Marker)]);
        Assert.DoesNotContain("ERROR", second.Text);

        var report = await ReadAsync(client);

        Assert.Equal(2, report.Rows.Count);
        Assert.True(report.Rows[0].CacheHit);
        Assert.Equal(0m, report.Rows[0].Cost);
        Assert.False(report.Rows[1].CacheHit);
        Assert.DoesNotContain("Zebra-quartz-lantern-7391", JsonSerializer.Serialize(report), StringComparison.Ordinal);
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
