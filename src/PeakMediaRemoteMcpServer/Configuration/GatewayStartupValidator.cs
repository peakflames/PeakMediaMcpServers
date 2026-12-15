namespace PeakMediaRemoteMcpServer.Configuration;

/// <summary>
/// Checks, before Kestrel binds, that the gateway is safe to open: sign-in is on, the sign-in
/// provider is fully configured, the shared OpenRouter key is present and the token audience matches
/// the gateway's public URL, and the database provider is known with its connection string set. Any failure means the gateway refuses to start — an open or
/// misconfigured gateway would spend the shared OpenRouter credit for anyone, or lock everyone out.
/// </summary>
public static class GatewayStartupValidator
{
    private const string McpAuthDisabledMessage =
        "McpAuth:Enabled is false. The gateway has no anonymous mode: set McpAuth:Enabled to true and configure the Broker settings, then restart.";

    private const string BrokerSecretMissingMessage =
        "Broker__UpstreamClientSecret is not set. Set the OIDC client secret of the organization's sign-in app in the environment and restart.";

    private const string OpenRouterKeyMissingMessage =
        "OpenRouter__ApiKey is not set. Set the organization's OpenRouter key in the environment and restart.";

    private const string UpstreamAuthorityMissingMessage =
        "Broker:UpstreamAuthority is not set. Set it to the OIDC provider's issuer URL (e.g. https://<org>.okta.com) and restart.";

    private const string UpstreamAuthorityInvalidMessage =
        "Broker:UpstreamAuthority must be an absolute https URL (plain http is allowed only for localhost). Correct it and restart.";

    private const string UpstreamClientIdMissingMessage =
        "Broker:UpstreamClientId is not set. Set the client ID of the organization's OIDC sign-in app and restart.";

    private const string IssuerUriInvalidMessage =
        "Broker:IssuerUri must be the gateway's absolute public URL (e.g. https://media.example.com). Correct it and restart.";

    private const string ResourceMismatchMessage =
        "McpAuth:Resource must equal Broker:IssuerUri followed by /mcp. Set both to the gateway's public URL and restart.";

    private const string CacheMaxGbInvalidMessage =
        "Storage:CacheMaxGb must be greater than 0. Set it to the most disk space, in GB, the audio cache may use (e.g. 10) and restart.";

    private const string ConnectionStringMissingMessage =
        "ConnectionStrings__PeakMedia is not set. Set it in the environment to the PostgreSQL connection string and restart.";

    private const string IamRegionMissingMessage =
        "Storage:Database:Postgres:Region is not set. Set it to the AWS region of the RDS database (e.g. us-east-1) when Storage:Database:Postgres:UseIamAuth is true, then restart.";

    private const string AudioBucketMissingMessage =
        "Storage:Audio:Bucket is not set. Set Storage__Audio__Bucket to the bucket name (Storage:Audio:Provider is S3) and restart.";

    public static Result Validate(IConfiguration configuration)
    {
        var mcpAuth = configuration.GetSection(McpAuthOptions.SectionName).Get<McpAuthOptions>() ?? new McpAuthOptions();
        if (!mcpAuth.Enabled)
        {
            return Result.Fail(McpAuthDisabledMessage);
        }

        var broker = configuration.GetSection(BrokerOptions.SectionName).Get<BrokerOptions>() ?? new BrokerOptions();
        if (string.IsNullOrWhiteSpace(broker.UpstreamClientSecret))
        {
            return Result.Fail(BrokerSecretMissingMessage);
        }

        var openRouter = configuration.GetSection(OpenRouterOptions.SectionName).Get<OpenRouterOptions>() ?? new OpenRouterOptions();
        if (string.IsNullOrWhiteSpace(openRouter.ApiKey))
        {
            return Result.Fail(OpenRouterKeyMissingMessage);
        }

        if (string.IsNullOrWhiteSpace(broker.UpstreamAuthority))
        {
            return Result.Fail(UpstreamAuthorityMissingMessage);
        }

        if (!IsSecureOrLoopback(broker.UpstreamAuthority))
        {
            return Result.Fail(UpstreamAuthorityInvalidMessage);
        }

        if (string.IsNullOrWhiteSpace(broker.UpstreamClientId))
        {
            return Result.Fail(UpstreamClientIdMissingMessage);
        }

        if (!Uri.TryCreate(broker.IssuerUri, UriKind.Absolute, out var issuer)
            || (issuer.Scheme != Uri.UriSchemeHttp && issuer.Scheme != Uri.UriSchemeHttps))
        {
            return Result.Fail(IssuerUriInvalidMessage);
        }

        if (!string.Equals(mcpAuth.Resource.TrimEnd('/'), $"{broker.NormalizedIssuerUri}/mcp", StringComparison.Ordinal))
        {
            return Result.Fail(ResourceMismatchMessage);
        }

        var storage = configuration.GetSection(StorageOptions.SectionName).Get<StorageOptions>() ?? new StorageOptions();
        if (!(storage.CacheMaxGb > 0) || double.IsInfinity(storage.CacheMaxGb))
        {
            return Result.Fail(CacheMaxGbInvalidMessage);
        }

        var provider = DatabaseProviders.Parse(storage.Database.Provider);
        if (provider is null)
        {
            return Result.Fail(
                $"Storage:Database:Provider \"{storage.Database.Provider}\" is not supported. Set it to \"Sqlite\" or \"Postgres\" and restart.");
        }

        if (provider == DatabaseProvider.Postgres)
        {
            if (string.IsNullOrWhiteSpace(configuration.GetConnectionString(DatabaseProviders.ConnectionStringName)))
            {
                return Result.Fail(ConnectionStringMissingMessage);
            }

            if (storage.Database.Postgres.UseIamAuth && string.IsNullOrWhiteSpace(storage.Database.Postgres.Region))
            {
                return Result.Fail(IamRegionMissingMessage);
            }
        }

        var audioProvider = AudioProviders.Parse(storage.Audio.Provider);
        if (audioProvider is null)
        {
            return Result.Fail(
                $"Storage:Audio:Provider \"{storage.Audio.Provider}\" is not supported. Set it to \"FileSystem\" or \"S3\" and restart.");
        }

        if (audioProvider == AudioProvider.S3 && string.IsNullOrWhiteSpace(storage.Audio.Bucket))
        {
            return Result.Fail(AudioBucketMissingMessage);
        }

        return Result.Ok();
    }

    /// <summary>True for an absolute https URL, or an http URL whose host is loopback.</summary>
    private static bool IsSecureOrLoopback(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return false;
        }

        return uri.Scheme == Uri.UriSchemeHttps || (uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback);
    }
}
