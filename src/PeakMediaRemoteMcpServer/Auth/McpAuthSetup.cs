namespace PeakMediaRemoteMcpServer.Auth;

/// <summary>
/// The resource-server gate on <c>/mcp</c>. Requests authenticate with JwtBearer against the
/// gateway's own signing key; challenges go to the MCP scheme, so a 401 carries
/// <c>WWW-Authenticate: Bearer resource_metadata="G/.well-known/oauth-protected-resource"</c>, and
/// the MCP scheme serves that metadata document. Identity comes only from a validated gateway access
/// token — no header, query parameter or cookie can assert who the caller is, and there is no
/// anonymous fallback or development login.
/// </summary>
public static class McpAuthSetup
{
    public const string AdminPolicy = "admin";

    /// <summary>Dashboard pages: a signed-in dashboard session (cookie); no session → OIDC sign-in.</summary>
    public const string DashboardPolicy = "dashboard";

    public const string ProtectedResourceMetadataPath = "/.well-known/oauth-protected-resource";

    public static IServiceCollection AddCallerAuthentication(this IServiceCollection services)
    {
        services.AddSingleton<IConfigureOptions<JwtBearerOptions>, ConfigureJwtBearerOptions>();
        services.AddSingleton<IConfigureOptions<McpAuthenticationOptions>, ConfigureMcpAuthenticationOptions>();

        services
            .AddAuthentication(options =>
            {
                // JwtBearer for /mcp and bearer requests; the dashboard cookie for the dashboard's pages.
                options.DefaultAuthenticateScheme = DashboardAuthSetup.SelectorScheme;
                options.DefaultChallengeScheme = McpAuthenticationDefaults.AuthenticationScheme;
            })
            .AddJwtBearer()
            .AddMcp(_ => { })
            .AddDashboardAuthentication();

        services.AddAuthorizationBuilder()
            .AddPolicy(AdminPolicy, policy => policy
                .RequireAuthenticatedUser()
                .RequireAssertion(context => AccessRule.IsAdmin(context.User)))
            .AddPolicy(DashboardPolicy, policy => policy
                .AddAuthenticationSchemes(DashboardAuthSetup.CookieScheme)
                .RequireAuthenticatedUser());
        return services;
    }
}

/// <summary>
/// JwtBearer validation for the gateway's own tokens: issuer = G and audience = G/mcp, as
/// <see cref="PublicOrigin"/> decides them for the current request (<c>Broker:IssuerUri</c> and
/// <c>McpAuth:Resource</c> unless <c>ForwardedHeaders:Enabled</c>), the in-process signing key, RS256 only,
/// 30 s clock skew, raw claim names. Named options, because JwtBearer reads its options under the scheme name.
/// </summary>
public sealed class ConfigureJwtBearerOptions(
    PublicOrigin publicOrigin,
    SigningKeyProvider signingKey) : IConfigureNamedOptions<JwtBearerOptions>
{
    public void Configure(string? name, JwtBearerOptions options)
    {
        if (string.Equals(name, JwtBearerDefaults.AuthenticationScheme, StringComparison.Ordinal))
        {
            Configure(options);
        }
    }

    public void Configure(JwtBearerOptions options)
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            // Resolved per request: behind a proxy G is the forwarded public address.
            IssuerValidator = (issuer, _, _) =>
            {
                var expected = publicOrigin.Issuer();
                return string.Equals(issuer, expected, StringComparison.Ordinal)
                    ? issuer
                    : throw new SecurityTokenInvalidIssuerException("The token was issued for another address.") { InvalidIssuer = issuer };
            },
            ValidateAudience = true,
            AudienceValidator = (audiences, _, _) => audiences.Contains(publicOrigin.Resource(), StringComparer.Ordinal),
            ValidateLifetime = true,
            RequireExpirationTime = true,
            ValidateIssuerSigningKey = true,
            RequireSignedTokens = true,
            // Resolved per request so the key is loaded from storage lazily, never at startup.
            IssuerSigningKeyResolver = (_, _, _, _) => [signingKey.Key],
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = "email",
            RoleClaimType = JwtIssuer.RoleClaim,
        };
    }
}

/// <summary>
/// Protected-resource metadata (RFC 9728): resource = G/mcp, authorization server = G (the gateway itself),
/// served at exactly <c>G/.well-known/oauth-protected-resource</c>. G comes from <see cref="PublicOrigin"/>
/// for each request. With <c>ForwardedHeaders:Enabled</c> the metadata URI is relative, so the
/// <c>WWW-Authenticate</c> challenge carries the forwarded scheme and host and the endpoint answers on any host.
/// </summary>
public sealed class ConfigureMcpAuthenticationOptions(
    IOptions<BrokerOptions> brokerOptions,
    IOptions<McpAuthOptions> mcpAuthOptions,
    IOptions<ForwardedHeadersSettings> forwarded,
    PublicOrigin publicOrigin) : IConfigureNamedOptions<McpAuthenticationOptions>
{
    public void Configure(string? name, McpAuthenticationOptions options)
    {
        if (string.Equals(name, McpAuthenticationDefaults.AuthenticationScheme, StringComparison.Ordinal))
        {
            Configure(options);
        }
    }

    public void Configure(McpAuthenticationOptions options)
    {
        options.ResourceMetadataUri = forwarded.Value.Enabled
            ? new Uri(McpAuthSetup.ProtectedResourceMetadataPath, UriKind.Relative)
            : new Uri($"{brokerOptions.Value.NormalizedIssuerUri}{McpAuthSetup.ProtectedResourceMetadataPath}");
        // The configured fallback; the event below answers each request with its own G.
        options.ResourceMetadata = new ProtectedResourceMetadata
        {
            Resource = mcpAuthOptions.Value.Resource,
            AuthorizationServers = [brokerOptions.Value.NormalizedIssuerUri],
            BearerMethodsSupported = ["header"],
        };
        options.Events.OnResourceMetadataRequest = context =>
        {
            context.ResourceMetadata = new ProtectedResourceMetadata
            {
                Resource = publicOrigin.Resource(),
                AuthorizationServers = [publicOrigin.Issuer()],
                BearerMethodsSupported = ["header"],
            };
            return Task.CompletedTask;
        };
    }
}
