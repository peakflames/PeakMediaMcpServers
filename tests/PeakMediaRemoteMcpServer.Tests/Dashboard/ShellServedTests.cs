namespace PeakMediaRemoteMcpServer.Tests.Dashboard;

// Regression for the dashboard wiring: the dashboard cookie can never authenticate /mcp.
public class ShellServedTests
{
    // Convention check: Security Baseline
    [Theory]
    [InlineData("/mcp", null, JwtBearerSchemeName)]
    [InlineData("/MCP/anything", null, JwtBearerSchemeName)]
    [InlineData("/", "Bearer abc", JwtBearerSchemeName)]
    [InlineData("/", null, DashboardAuthSetup.CookieScheme)]
    [InlineData("/admin/cache", null, DashboardAuthSetup.CookieScheme)]
    [InlineData("/_blazor", null, DashboardAuthSetup.CookieScheme)]
    public void Mcp_and_bearer_requests_never_read_the_dashboard_cookie(string path, string? authorization, string expected)
    {
        var context = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        context.Request.Path = path;
        if (authorization is not null)
        {
            context.Request.Headers.Authorization = authorization;
        }

        Assert.Equal(expected, DashboardAuthSetup.SelectScheme(context));
    }

    private const string JwtBearerSchemeName = "Bearer";
}
