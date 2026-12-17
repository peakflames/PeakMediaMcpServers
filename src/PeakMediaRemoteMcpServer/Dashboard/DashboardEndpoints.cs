namespace PeakMediaRemoteMcpServer.Dashboard;

/// <summary>
/// The dashboard's non-page endpoints. <c>POST /signout</c> (antiforgery-checked) clears the dashboard
/// cookie and, when the session holds an ID token and the provider advertises an
/// <c>end_session_endpoint</c>, also ends the provider session (RP-initiated logout with
/// <c>id_token_hint</c>; the provider returns through <c>/signout-callback-oidc</c>). Otherwise only the
/// browser session ends. Both paths land on Signed Out (S-06). Gateway access tokens held by MCP
/// clients are not touched.
/// </summary>
public static class DashboardEndpoints
{
    public const string SignOutPath = "/signout";

    public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost(SignOutPath, SignOutAsync).AllowAnonymous().DisableAntiforgery();
        return endpoints;
    }

    private static async Task<IResult> SignOutAsync(
        HttpContext context,
        IAntiforgery antiforgery,
        IOptionsMonitor<OpenIdConnectOptions> oidcOptions,
        ILoggerFactory loggers)
    {
        if (!await antiforgery.IsRequestValidAsync(context))
        {
            return Results.Problem(
                title: "Bad Request",
                statusCode: StatusCodes.Status400BadRequest,
                detail: "The sign-out form expired. Reload the page and use Sign out again.");
        }

        var logger = loggers.CreateLogger("PeakMediaRemoteMcpServer.Dashboard");

        // Read the ID token before the cookie that holds it is cleared.
        var idToken = await context.GetTokenAsync(DashboardAuthSetup.CookieScheme, OpenIdConnectParameterNames.IdToken);
        var localOnlyReason = string.IsNullOrEmpty(idToken)
            ? "the session holds no ID token"
            : await EndSessionUnavailableReasonAsync(oidcOptions.Get(DashboardAuthSetup.OidcScheme), context.RequestAborted);

        await context.SignOutAsync(DashboardAuthSetup.CookieScheme);

        if (localOnlyReason is not null)
        {
            logger.LogInformation("Dashboard sign-out ended the browser session only: {Reason}.", localOnlyReason);
            return Results.Redirect(DashboardAuthSetup.SignedOutPath);
        }

        // The OIDC handler redirects to the provider's end-session endpoint; the provider returns
        // through the signed-out callback, which redirects to Signed Out.
        var properties = new AuthenticationProperties { RedirectUri = DashboardAuthSetup.SignedOutPath };
        properties.Items[DashboardAuthSetup.IdTokenHintItem] = idToken;
        logger.LogInformation("Dashboard sign-out is ending the provider session as well.");
        return Results.SignOut(properties, [DashboardAuthSetup.OidcScheme]);
    }

    /// <summary>Null when the provider advertises an end-session endpoint; otherwise why it cannot be used.</summary>
    private static async Task<string?> EndSessionUnavailableReasonAsync(OpenIdConnectOptions options, CancellationToken cancellationToken)
    {
        if (options.ConfigurationManager is null)
        {
            return "the provider's discovery document is not configured";
        }

        OpenIdConnectConfiguration configuration;
        try
        {
            configuration = await options.ConfigurationManager.GetConfigurationAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return "the provider's discovery document could not be read";
        }

        return string.IsNullOrEmpty(configuration.EndSessionEndpoint)
            ? "the provider advertises no end-session endpoint"
            : null;
    }
}
