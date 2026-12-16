namespace PeakMediaRemoteMcpServer.E2E;

/// <summary>
/// The dashboard's live connection as a browser holds it: WebSockets only (no negotiation, no fallback
/// transport), and the Connection lost banner plus a reload when the gateway restarts. The live-connection
/// endpoint is the hub at <c>/_blazor</c> — its negotiate request and its transports. <c>/_blazor/initializers</c>
/// is a start-up asset fetch, not a connection, and is not counted.
/// </summary>
[Collection(DashboardCollection.Name)]
public sealed class LiveConnectionTests(BrowserFixture browser)
{
    private const string PatEmail = "pat@example.com";

    /// <summary>Settings two hosts share: one PostgreSQL database (in the PostgreSQL suite run), else one SQLite file.</summary>
    private static async Task<Dictionary<string, string?>> SharedDatabaseAsync(TempDirectory sqlite)
    {
        var settings = new Dictionary<string, string?>();
        await PostgresTestServer.ApplyToAsync(settings);
        if (!settings.ContainsKey("Storage:Database:Provider"))
        {
            settings["Storage:DatabasePath"] = sqlite.File("peakmedia.db");
        }

        return settings;
    }

    // TOR-12-VVAkhXK: a user is signed in to the dashboard and opens My Usage (S-01) → the page's live connection
    // to the gateway is made over WebSockets, and the browser makes no other request to the live-connection endpoint.
    [Fact]
    public async Task TOR_12_VVAkhXK_live_connection_is_websocket_only()
    {
        await using var host = await DashboardHost.StartAsync();
        var signedIn = await browser.NewPageAsync();
        await host.SignInAsync(signedIn, StubUser.For(PatEmail));

        // A fresh tab of the signed-in browser, watched from its first request.
        var page = await signedIn.Context.NewPageAsync();
        var sockets = new List<string>();
        var hubRequests = new List<string>();
        page.WebSocket += (_, socket) => sockets.Add(socket.Url);
        page.Request += (_, request) =>
        {
            var path = new Uri(request.Url).AbsolutePath;
            if (path.StartsWith("/_blazor", StringComparison.Ordinal) && path != "/_blazor/initializers")
            {
                hubRequests.Add($"{request.Method} {request.Url}");
            }
        };

        await page.GotoAsync(host.BaseUrl + "/");
        await Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = "My usage", Level = 1 })).ToBeVisibleAsync();
        await DashboardHost.WaitInteractiveAsync(page);

        var socket = Assert.Single(sockets);
        Assert.StartsWith(host.BaseUrl.Replace("http://", "ws://", StringComparison.Ordinal) + "/_blazor", socket, StringComparison.Ordinal);
        Assert.Empty(hubRequests);
        await signedIn.Context.CloseAsync();
    }

    // TOR-12-p1FCR8c: an admin has User Detail (S-03) for "pat@example.com" open; the gateway is stopped and
    // started again → while it is down the page shows that it is reconnecting to the gateway, and once it answers
    // again the page reloads User Detail (S-03) for "pat@example.com" without the admin acting.
    [Fact]
    public async Task TOR_12_p1FCR8c_reconnects_and_reloads_user_detail()
    {
        await using var stub = await StubOidcIssuer.StartAsync();
        using var sqlite = new TempDirectory();
        var settings = await SharedDatabaseAsync(sqlite);
        var port = FreePort.Next();
        var page = await browser.NewPageAsync();
        var patHeading = page.GetByRole(AriaRole.Heading, new() { Name = PatEmail, Level = 1 });
        var banner = page.GetByRole(AriaRole.Status).Filter(new() { HasText = "Reconnecting to the gateway" });

        var before = await DashboardHost.StartSharedAsync(stub, settings, port);
        try
        {
            await before.SignInAsAdminAsync(page);
            await before.RegisterUserAsync(PatEmail);
            await page.GotoAsync($"{before.BaseUrl}/admin/users/{Uri.EscapeDataString(PatEmail)}");
            await Assertions.Expect(patHeading).ToBeVisibleAsync();
            await DashboardHost.WaitInteractiveAsync(page);
            await Assertions.Expect(banner).ToBeHiddenAsync();
            // Gone only if the page loads again.
            await page.EvaluateAsync("() => { window.__beforeRestart = true; }");
        }
        finally
        {
            await before.DisposeAsync();
        }

        await Assertions.Expect(banner).ToBeVisibleAsync();
        await Assertions.Expect(banner).ToHaveTextAsync("Reconnecting to the gateway…");
        Assert.True(await page.EvaluateAsync<bool>("() => window.__beforeRestart === true"), "the page reloaded before the gateway came back");

        await using var after = await DashboardHost.StartSharedAsync(stub, settings, port);

        await page.WaitForFunctionAsync("() => window.__beforeRestart === undefined", null, new() { Timeout = 30_000 });
        await Assertions.Expect(page).ToHaveURLAsync($"{after.BaseUrl}/admin/users/{Uri.EscapeDataString(PatEmail)}");
        await Assertions.Expect(patHeading).ToBeVisibleAsync();
        await Assertions.Expect(banner).ToBeHiddenAsync();
        await page.Context.CloseAsync();
    }
}
