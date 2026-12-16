namespace PeakMediaRemoteMcpServer.Configuration;

/// <summary>
/// The gateway's published address G, decided in one place for every URL it hands out (sign-in metadata,
/// token issuer and audience, the identity provider's redirect URI, download links). With
/// <c>ForwardedHeaders:Enabled</c> true and a current request, G is the forwarded request's
/// <c>scheme://host/pathbase</c> — <c>UseForwardedHeaders</c> has already applied <c>X-Forwarded-Proto</c>
/// and <c>X-Forwarded-Host</c>. Otherwise (the setting off, or no request, e.g. a background job) G is
/// <c>Broker:IssuerUri</c> and the resource is <c>McpAuth:Resource</c>.
/// </summary>
public sealed class PublicOrigin(
    IHttpContextAccessor httpContext,
    IOptions<ForwardedHeadersSettings> forwarded,
    IOptions<BrokerOptions> broker,
    IOptions<McpAuthOptions> mcpAuth)
{
    public const string ResourcePath = "/mcp";

    public const string CallbackPath = "/oauth/callback";

    /// <summary>True when the address comes from the forwarded request rather than configuration.</summary>
    public bool FromRequest => forwarded.Value.Enabled && httpContext.HttpContext is not null;

    /// <summary>G, with no trailing slash: the token issuer and the base of every broker endpoint.</summary>
    public string Issuer()
    {
        var context = httpContext.HttpContext;
        if (forwarded.Value.Enabled && context is not null)
        {
            var request = context.Request;
            return $"{request.Scheme}://{request.Host.ToUriComponent()}{request.PathBase.ToUriComponent()}".TrimEnd('/');
        }

        return broker.Value.NormalizedIssuerUri;
    }

    /// <summary>The protected resource (token audience): <c>G/mcp</c>.</summary>
    public string Resource()
    {
        return FromRequest ? Issuer() + ResourcePath : mcpAuth.Value.Resource;
    }

    /// <summary>The redirect URI the identity provider sends the broker's sign-in back to.</summary>
    public string CallbackUri()
    {
        return Issuer() + CallbackPath;
    }
}
