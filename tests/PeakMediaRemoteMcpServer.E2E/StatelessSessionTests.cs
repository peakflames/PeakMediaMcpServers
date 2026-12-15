namespace PeakMediaRemoteMcpServer.E2E;

/// <summary>
/// Dashboard sessions that outlive one gateway process: the keys that protect the session and sign-in
/// cookies live in the gateway's database, so a restarted gateway, or another copy sharing the database,
/// reads the cookies the first one issued. Every host gets a fresh temp directory.
/// </summary>
[Collection(DashboardCollection.Name)]
public sealed class StatelessSessionTests(BrowserFixture browser)
{
    private static readonly StubUser Pat = StubUser.For("pat@example.com");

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

    /// <summary>Records every browser request to the stub provider's authorization endpoint.</summary>
    private static List<string> WatchSignInRedirects(IPage page, StubOidcIssuer stub)
    {
        var requests = new List<string>();
        page.Request += (_, request) =>
        {
            if (request.Url.StartsWith(stub.AuthorizationEndpoint, StringComparison.Ordinal))
            {
                requests.Add(request.Url);
            }
        };
        return requests;
    }

    private static async Task ExpectMyUsageAsync(IPage page, string email)
    {
        await Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = "My usage", Level = 1 })).ToBeVisibleAsync();
        await Assertions.Expect(page.Locator("header[data-app-header]")).ToContainTextAsync(email);
    }

    private static async Task<long> KeyRowsAsync(DashboardHost host)
    {
        var opened = await host.Services.GetRequiredService<IDbConnectionFactory>().OpenAsync();
        await using var connection = opened.Value;
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM data_protection_keys;";
        return Convert.ToInt64(await command.ExecuteScalarAsync(), CultureInfo.InvariantCulture);
    }

    // TOR-11-VWDO8qv: a user is signed in to the dashboard and the browser holds the session cookie. The
    // gateway is stopped and started again with the same database on a fresh filesystem → the next GET /
    // with that cookie shows My Usage (S-01) for that user without sending the browser to sign in.
    [Fact]
    public async Task TOR_11_VWDO8qv_dashboard_session_survives_a_restart()
    {
        await using var stub = await StubOidcIssuer.StartAsync();
        using var sqlite = new TempDirectory();
        var settings = await SharedDatabaseAsync(sqlite);
        var port = FreePort.Next();
        var page = await browser.NewPageAsync();

        await using (var before = await DashboardHost.StartSharedAsync(stub, settings, port))
        {
            await before.SignInAsync(page, Pat);
            // The keys that protect the cookie are in the database, not in a key folder on this machine.
            Assert.True(await KeyRowsAsync(before) >= 1, "data_protection_keys holds no key after sign-in");
        }

        await using var after = await DashboardHost.StartSharedAsync(stub, settings, port);
        var signInRedirects = WatchSignInRedirects(page, stub);

        await page.GotoAsync(after.BaseUrl + "/");

        await ExpectMyUsageAsync(page, "pat@example.com");
        await Assertions.Expect(page).ToHaveURLAsync(after.BaseUrl + "/");
        Assert.Empty(signInRedirects);
        await page.Context.CloseAsync();
    }

    // TOR-11-uPFMduM: gateways A and B share one test PostgreSQL database; a user signed in to the dashboard
    // on A and the browser holds A's session cookie. GET / with that cookie on B → B shows My Usage (S-01)
    // for that user without sending the browser to sign in.
    [PostgresFact]
    public async Task TOR_11_uPFMduM_session_cookie_from_copy_a_works_on_copy_b()
    {
        await using var stub = await StubOidcIssuer.StartAsync();
        using var sqlite = new TempDirectory();
        var settings = await SharedDatabaseAsync(sqlite);
        await using var gatewayA = await DashboardHost.StartSharedAsync(stub, settings);
        await using var gatewayB = await DashboardHost.StartSharedAsync(stub, settings);
        var page = await browser.NewPageAsync();
        await gatewayA.SignInAsync(page, Pat);
        var signInRedirects = WatchSignInRedirects(page, stub);

        // Both copies listen on 127.0.0.1; cookies are not port-scoped, so the browser sends A's cookie to B.
        await page.GotoAsync(gatewayB.BaseUrl + "/");

        await ExpectMyUsageAsync(page, "pat@example.com");
        await Assertions.Expect(page).ToHaveURLAsync(gatewayB.BaseUrl + "/");
        Assert.Empty(signInRedirects);
        await page.Context.CloseAsync();
    }

    // TOR-11-WAgsQHB: gateways A and B share one test PostgreSQL database; a browser started the dashboard
    // sign-in on A. The test sign-in server's callback for that sign-in reaches B → B completes the sign-in
    // and shows My Usage (S-01).
    [PostgresFact]
    public async Task TOR_11_WAgsQHB_sign_in_callback_completes_on_the_other_copy()
    {
        await using var stub = await StubOidcIssuer.StartAsync();
        using var sqlite = new TempDirectory();
        var settings = await SharedDatabaseAsync(sqlite);
        await using var gatewayA = await DashboardHost.StartSharedAsync(stub, settings);
        await using var gatewayB = await DashboardHost.StartSharedAsync(stub, settings);
        var page = await browser.NewPageAsync();

        // The browser's own request client shares its cookie jar, so the sign-in cookies A sets (correlation,
        // nonce) are the browser's. Each redirect is followed by hand so the last one can be sent elsewhere.
        var browserRequests = page.Context.APIRequest;
        stub.SetNextUser(Pat);
        var startOnA = await browserRequests.GetAsync(gatewayA.BaseUrl + "/", new() { MaxRedirects = 0 });
        var toProvider = startOnA.Headers["location"];
        Assert.StartsWith(stub.AuthorizationEndpoint + "?", toProvider, StringComparison.Ordinal);
        var providerAnswer = await browserRequests.GetAsync(toProvider, new() { MaxRedirects = 0 });
        var callbackOnA = new Uri(providerAnswer.Headers["location"]);
        Assert.Equal(gatewayA.BaseUrl + "/signin-oidc", callbackOnA.GetLeftPart(UriPartial.Path));

        // A load balancer in miniature: the provider's callback for A's sign-in reaches B.
        await page.GotoAsync(gatewayB.BaseUrl + callbackOnA.PathAndQuery);

        await ExpectMyUsageAsync(page, "pat@example.com");
        await Assertions.Expect(page).ToHaveURLAsync(gatewayB.BaseUrl + "/");
        await page.Context.CloseAsync();
    }
}
