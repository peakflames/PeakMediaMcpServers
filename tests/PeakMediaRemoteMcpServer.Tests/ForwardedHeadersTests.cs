namespace PeakMediaRemoteMcpServer.Tests;

/// <summary>
/// The gateway behind a TLS-terminating proxy: requests reach it over plain HTTP carrying the
/// <c>X-Forwarded-Proto</c> / <c>X-Forwarded-Host</c> headers a proxy adds. <c>Broker:IssuerUri</c> stays the
/// local <c>http://localhost</c>, so every <c>https://gateway.example.com</c> in an answer came from the
/// forwarded request. The browser is played by hand: no redirect is followed and cookies are carried
/// explicitly (a cookie marked Secure would not be sent over plain HTTP by a real cookie jar).
/// </summary>
public class ForwardedHeadersTests
{
    private const string PublicHost = "gateway.example.com";

    private static readonly Dictionary<string, string?> Enabled = new() { ["ForwardedHeaders:Enabled"] = "true" };

    private static Dictionary<string, string> ProxyHeaders(string host) => new()
    {
        ["X-Forwarded-Proto"] = "https",
        ["X-Forwarded-Host"] = host,
    };

    // TOR-12-SOZSEZR: ForwardedHeaders:Enabled is true; GET /.well-known/oauth-protected-resource over plain
    // HTTP with X-Forwarded-Proto "https" and X-Forwarded-Host "gateway.example.com" → "resource" starts with
    // "https://gateway.example.com/" and every "authorization_servers" value starts with "https://gateway.example.com".
    [Fact]
    public async Task TOR_12_SOZSEZR_metadata_uses_forwarded_public_address()
    {
        await using var host = await GatewayTestHost.StartAsync(Enabled);
        using var proxy = host.CreateClientWithHeaders(ProxyHeaders(PublicHost));

        using var response = await proxy.GetAsync(McpAuthSetup.ProtectedResourceMetadataPath);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.StartsWith($"https://{PublicHost}/", document.RootElement.GetProperty("resource").GetString(), StringComparison.Ordinal);
        var servers = document.RootElement.GetProperty("authorization_servers").EnumerateArray().Select(e => e.GetString()).ToList();
        Assert.NotEmpty(servers);
        Assert.All(servers, server => Assert.StartsWith($"https://{PublicHost}", server, StringComparison.Ordinal));
    }

    // TOR-12-NuUSRGn: ForwardedHeaders:Enabled is not set; GET /.well-known/oauth-protected-resource with
    // X-Forwarded-Proto "https" and X-Forwarded-Host "attacker.example.com" → "resource" does not contain
    // "attacker.example.com".
    [Fact]
    public async Task TOR_12_NuUSRGn_forwarded_headers_ignored_when_not_set()
    {
        await using var host = await GatewayTestHost.StartAsync();
        using var proxy = host.CreateClientWithHeaders(ProxyHeaders("attacker.example.com"));

        using var response = await proxy.GetAsync(McpAuthSetup.ProtectedResourceMetadataPath);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.DoesNotContain("attacker.example.com", document.RootElement.GetProperty("resource").GetString(), StringComparison.OrdinalIgnoreCase);
    }

    // TOR-12-8f0G9NQ: ForwardedHeaders:Enabled is true; a browser starts the dashboard sign-in over plain HTTP
    // with X-Forwarded-Proto "https" and X-Forwarded-Host "gateway.example.com" → the redirect to the test
    // sign-in server carries a redirect_uri that starts with "https://gateway.example.com/".
    [Fact]
    public async Task TOR_12_8f0G9NQ_dashboard_redirect_uri_is_public_https()
    {
        await using var stub = await StubOidcIssuer.StartAsync();
        await using var host = await GatewayTestHost.StartAsync(stub, Enabled);
        using var browser = host.CreateClientWithHeaders(ProxyHeaders(PublicHost));

        using var response = await browser.GetAsync("/");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var location = response.Headers.Location!;
        Assert.StartsWith(stub.AuthorizationEndpoint, location.GetLeftPart(UriPartial.Path), StringComparison.Ordinal);
        Assert.StartsWith($"https://{PublicHost}/", TestSignIn.Query(location)["redirect_uri"], StringComparison.Ordinal);
    }

    // TOR-12-tIvnHhL: ForwardedHeaders:Enabled is true; a browser completes the dashboard sign-in through
    // requests carrying X-Forwarded-Proto "https" and X-Forwarded-Host "gateway.example.com" → the gateway's
    // session cookie carries the Secure attribute.
    [Fact]
    public async Task TOR_12_tIvnHhL_session_cookie_secure_behind_https_proxy()
    {
        await using var stub = await StubOidcIssuer.StartAsync();
        await using var host = await GatewayTestHost.StartAsync(stub, Enabled);
        using var browser = host.CreateClientWithHeaders(ProxyHeaders(PublicHost));
        stub.SetNextUser(StubUser.For("pat@example.com"));

        using var start = await browser.GetAsync("/");
        Assert.Equal(HttpStatusCode.Redirect, start.StatusCode);
        var signInCookies = CookiePairs(start);
        var callback = await TestSignIn.FollowProviderAsync(start.Headers.Location!);
        Assert.StartsWith($"https://{PublicHost}/", callback.ToString(), StringComparison.Ordinal);

        using var request = new HttpRequestMessage(HttpMethod.Get, callback.PathAndQuery);
        request.Headers.Add("Cookie", string.Join("; ", signInCookies));
        using var completed = await browser.SendAsync(request);

        Assert.Equal(HttpStatusCode.Redirect, completed.StatusCode);
        var session = SetCookies(completed).Where(c => c.StartsWith(DashboardAuthSetup.CookieScheme, StringComparison.Ordinal)).ToList();
        Assert.NotEmpty(session);
        Assert.All(session, cookie => Assert.Contains("; secure", cookie, StringComparison.OrdinalIgnoreCase));
    }

    // TOR-12-SOZSEZR (regression): with forwarding on, a caller signs in through the broker at the forwarded
    // public address and /mcp accepts the token it gets — the issuer, audience and validation all agree on G.
    [Fact]
    public async Task TOR_12_SOZSEZR_broker_token_from_public_address_is_accepted()
    {
        await using var stub = await StubOidcIssuer.StartAsync();
        await using var host = await GatewayTestHost.StartAsync(stub, Enabled);
        using var proxy = host.CreateClientWithHeaders(ProxyHeaders(PublicHost));

        var signedIn = await TestSignIn.SignInAsync(proxy, stub, StubUser.For("pat@example.com"));
        using var response = await TestSignIn.InitializeAsync(proxy, signedIn.AccessToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static IEnumerable<string> SetCookies(HttpResponseMessage response)
    {
        return response.Headers.TryGetValues("Set-Cookie", out var values) ? values : [];
    }

    /// <summary>The name=value pairs the response set, as a browser would send them back.</summary>
    private static List<string> CookiePairs(HttpResponseMessage response)
    {
        return SetCookies(response).Select(c => c.Split(';')[0]).ToList();
    }
}
