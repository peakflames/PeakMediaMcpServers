namespace PeakMediaRemoteMcpServer;

/// <summary>
/// The HTTP gateway. Startup order: configure logging → write the startup record → refuse to start
/// on unsafe configuration (before Kestrel binds) → build and run. Nothing is ever written to
/// standard output; logs go to standard error and, unless <c>Logging:File:Enabled</c> is false, the daily
/// file under <c>logs/</c>.
/// </summary>
public partial class Program
{
    public const string ServerName = "PeakMediaRemoteMcpServer";

    /// <summary>The named <see cref="HttpClient"/> that carries the shared OpenRouter key.</summary>
    public const string OpenRouterHttpClientName = "openrouter";

    public static ServerIdentity Identity { get; } = ServerIdentity.From(typeof(Program).Assembly, ServerName);

    public static int Main(string[] args)
    {
        var builder = CreateBuilder(args);

        Log.Logger = LoggingSetup.CreateLogger(ServerName, builder.Configuration);
        try
        {
            Log.Information(Identity.StartingMessage);

            var validation = GatewayStartupValidator.Validate(builder.Configuration);
            if (validation.IsFailed)
            {
                Log.Fatal(validation.Errors[0].Message);
                return 1;
            }

            var app = BuildApp(builder);
            app.Run();
            return 0;
        }
        catch (StorageStartupException ex)
        {
            Log.Error(ex.Message);
            return 1;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "{Server} stopped unexpectedly. Check the log (standard error, and logs/ when the file log is on) and restart.", ServerName);
            return 1;
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }

    /// <summary>Creates the builder with the content root next to the binary, whatever the working directory.</summary>
    public static WebApplicationBuilder CreateBuilder(string[] args)
    {
        return WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            ApplicationName = typeof(Program).Assembly.GetName().Name,
            ContentRootPath = AppContext.BaseDirectory,
        });
    }

    /// <summary>Registers services and maps endpoints. Tests call this directly with a test server.</summary>
    public static WebApplication BuildApp(WebApplicationBuilder builder)
    {
        // The default console logger writes to stdout; the gateway never writes to stdout.
        builder.Logging.ClearProviders();
        builder.Services.AddSerilog();

        builder.Services.Configure<McpAuthOptions>(builder.Configuration.GetSection(McpAuthOptions.SectionName));
        builder.Services.Configure<BrokerOptions>(builder.Configuration.GetSection(BrokerOptions.SectionName));
        builder.Services.Configure<AdminOptions>(builder.Configuration.GetSection(AdminOptions.SectionName));
        builder.Services.Configure<OpenRouterOptions>(builder.Configuration.GetSection(OpenRouterOptions.SectionName));
        builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection(StorageOptions.SectionName));
        builder.Services.Configure<QuotaOptions>(builder.Configuration.GetSection(QuotaOptions.SectionName));
        builder.Services.Configure<ForwardedHeadersSettings>(builder.Configuration.GetSection(ForwardedHeadersSettings.SectionName));
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddSingleton<PublicOrigin>();
        var forwardedHeaders = builder.Configuration.GetSection(ForwardedHeadersSettings.SectionName).Get<ForwardedHeadersSettings>() ?? new ForwardedHeadersSettings();
        if (forwardedHeaders.Enabled)
        {
            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
                // The platform's proxy addresses are not known in advance: trust the headers from any peer.
                // Safe only when the proxy is the one thing that can reach the gateway (docs/architecture.md).
                options.KnownIPNetworks.Clear();
                options.KnownProxies.Clear();
            });
        }

        builder.Services.Configure<TtsOptions>(builder.Configuration.GetSection(TtsOptions.SectionName));

        AddStorage(builder.Services);
        AddNarration(builder.Services);
        builder.Services.AddBroker();
        builder.Services.AddCallerAuthentication();
        AddDashboard(builder.Services);

        builder.Services
            .AddMcpServer(options =>
            {
                options.ServerInfo = new ModelContextProtocol.Protocol.Implementation { Name = Identity.Name, Version = Identity.Version };
                // Answer tools/list even before the first tool exists.
                options.ToolCollection ??= [];
            })
            .WithHttpTransport(options => options.Stateless = true)
            .WithToolsFromAssembly(typeof(ToolErrorFormatter).Assembly)
            .WithTools<TtsTools>()
            .WithTools<TtsUsageTools>();

        var app = builder.Build();
        PrepareStorage(app);

        // Behind a TLS-terminating proxy: apply X-Forwarded-* before anything reads the scheme or host.
        // With the setting off the headers are never read, so a client cannot spoof the published address.
        if (forwardedHeaders.Enabled)
        {
            app.UseForwardedHeaders();
        }

        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();

        app.MapGet("/version", () => Results.Json(new { name = Identity.Name, version = Identity.Version }))
            .AllowAnonymous();
        app.MapHealthEndpoints();
        app.MapBrokerEndpoints();
        app.MapClipEndpoints();
        app.MapMcp("/mcp").RequireAuthorization();
        // Stateless Streamable HTTP serves POST only. Map the other methods behind the same gate so an
        // unauthenticated caller always gets 401 (never a 405 that reveals routing before sign-in);
        // a signed-in caller gets 405, as the transport specifies for servers without a GET stream.
        app.MapMethods("/mcp", [HttpMethods.Get, HttpMethods.Delete], () => Results.StatusCode(StatusCodes.Status405MethodNotAllowed))
            .RequireAuthorization();

        app.MapDashboardEndpoints();
        app.MapStaticAssets();
        // The live connection is WebSockets only (the client skips negotiation, js/live-connection.js): one
        // long-lived socket per page, so a load balancer needs no sticky sessions. The hub refuses other transports.
        app.MapRazorComponents<PeakMediaRemoteMcpServer.Components.App>()
            .AddInteractiveServerRenderMode(options =>
                options.ConfigureConnection = connection => connection.Transports = Microsoft.AspNetCore.Http.Connections.HttpTransportType.WebSockets);

        return app;
    }

    /// <summary>The usage dashboard: Blazor (Interactive Server) with Blazor Blueprint UI.</summary>
    private static void AddDashboard(IServiceCollection services)
    {
        services.AddRazorComponents().AddInteractiveServerComponents();
        services.AddCascadingAuthenticationState();
        BlazorBlueprint.Components.ServiceCollectionExtensions.AddBlazorBlueprintComponents(services);
    }

    /// <summary>
    /// The database named by <c>Storage:Database:Provider</c>: the SQLite file at
    /// <c>Storage:DatabasePath</c> (default), or the PostgreSQL database in <c>ConnectionStrings:PeakMedia</c>,
    /// signed in to with a password or an RDS IAM token. <see cref="GatewayStartupValidator"/> has
    /// already refused an unknown provider or a missing connection string.
    /// </summary>
    private static void AddStorage(IServiceCollection services)
    {
        services.TryAddSingleton(sp => FixedRdsAuthTokenGenerator.Select(
            Environment.GetEnvironmentVariable(FixedRdsAuthTokenGenerator.VariableName),
            sp.GetRequiredService<IHostEnvironment>().IsProduction(),
            sp.GetRequiredService<ILoggerFactory>().CreateLogger("PeakMediaRemoteMcpServer.Storage")));
        services.AddSingleton(sp =>
        {
            var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("PeakMediaRemoteMcpServer.Storage");
            var environment = sp.GetRequiredService<IHostEnvironment>();
            var storage = sp.GetRequiredService<IOptions<StorageOptions>>().Value;
            return new ResolvedDatabasePath(DatabasePathResolver.Resolve(storage.DatabasePath, environment.ContentRootPath, logger));
        });
        services.AddSingleton<IDbConnectionFactory>(sp =>
        {
            var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("PeakMediaRemoteMcpServer.Storage");
            var environment = sp.GetRequiredService<IHostEnvironment>();
            var storage = sp.GetRequiredService<IOptions<StorageOptions>>().Value;
            var faultSwitch = StorageFaultSwitch.FromEnvironment(
                Environment.GetEnvironmentVariable(StorageFaultSwitch.VariableName),
                environment.IsProduction(),
                logger);
            if (DatabaseProviders.Parse(storage.Database.Provider) == DatabaseProvider.Postgres)
            {
                var connectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString(DatabaseProviders.ConnectionStringName) ?? string.Empty;
                return NpgsqlDbConnectionFactory.Create(
                    connectionString,
                    storage.Database.Postgres,
                    sp.GetRequiredService<IRdsAuthTokenGenerator>(),
                    sp.GetRequiredService<TimeProvider>(),
                    faultSwitch);
            }

            return new SqliteDbConnectionFactory(sp.GetRequiredService<ResolvedDatabasePath>().Path, faultSwitch);
        });
        services.AddSingleton<SchemaMigrator>();

        // The Data Protection key ring lives in the database (data_protection_keys), never in the machine's
        // key folder: a restart on a fresh filesystem, and every copy sharing the database, read the same
        // dashboard session and sign-in cookies.
        services.AddSingleton<DatabaseXmlRepository>();
        services.AddDataProtection().SetApplicationName(ServerName);
        services.AddOptions<KeyManagementOptions>()
            .Configure<DatabaseXmlRepository>((options, repository) => options.XmlRepository = repository);
    }

    /// <summary>
    /// The narration tools' services: the configured catalogue, the shared clip cache, download links,
    /// the usage log and quotas, and the OpenRouter client carrying the server-held key (set on the client, never logged).
    /// </summary>
    private static void AddNarration(IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();
        services.AddSingleton(sp => new TtsCatalog(sp.GetRequiredService<IOptions<TtsOptions>>().Value));
        // Storage:Audio:Provider: the audio directory (default) or an S3 bucket. GatewayStartupValidator has
        // already refused an unknown provider or S3 without a bucket.
        services.AddSingleton<IAudioStore>(sp =>
        {
            var storage = sp.GetRequiredService<IOptions<StorageOptions>>().Value;
            if (AudioProviders.Parse(storage.Audio.Provider) == AudioProvider.S3)
            {
                return new S3AudioStore(storage.Audio);
            }

            return new FileSystemAudioStore(AudioDirectory.Resolve(
                storage,
                sp.GetRequiredService<ResolvedDatabasePath>().Path,
                sp.GetRequiredService<IHostEnvironment>().ContentRootPath));
        });
        services.AddSingleton<DownloadTokens>();
        services.AddSingleton<IClipStore, ClipStore>();
        services.AddSingleton(sp => CostLookupSchedule.FromMilliseconds(
            sp.GetRequiredService<IOptions<OpenRouterOptions>>().Value.CostLookupDelaysMs));
        services.AddSingleton(sp => SpeechRetryPolicy.FromMilliseconds(
            sp.GetRequiredService<IOptions<OpenRouterOptions>>().Value.RetryDelayMs));
        services.AddHttpClient<OpenRouterSpeechClient>(OpenRouterHttpClientName, (sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<OpenRouterOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", options.ApiKey);
            client.Timeout = options.ClipTimeout;
        });
        services.AddSingleton<UsageStore>();
        services.AddSingleton<QuotaStore>();
        services.AddSingleton<UsageStatusReader>();
        services.AddSingleton<DashboardUsageService>();
        services.AddSingleton<AdminUsageService>();
        services.AddSingleton<UserDetailService>();
        services.AddSingleton<CacheStatsReader>();
        services.AddSingleton<IUsageLedger, UsageLedger>();
        services.AddTransient<ISpeechClient>(sp => sp.GetRequiredService<OpenRouterSpeechClient>());
        services.AddTransient<NarrationService>();
        services.AddSingleton<CacheEvictor>();
        services.AddHostedService<CacheEvictionService>();
    }

    /// <summary>
    /// Opens the database and applies pending migrations before Kestrel binds. On PostgreSQL a database
    /// that cannot be reached or a failed migration stops startup (<see cref="StorageStartupException"/>,
    /// exit 1): a gateway without its schema must not answer. SQLite keeps logging the problem and starting.
    /// </summary>
    private static void PrepareStorage(WebApplication app)
    {
        var connections = app.Services.GetRequiredService<IDbConnectionFactory>();
        app.Logger.LogInformation("Storage: {Database}", connections.Description);
        app.Logger.LogInformation("Audio store: {Audio}", app.Services.GetRequiredService<IAudioStore>().Description);
        if (connections is NpgsqlDbConnectionFactory postgres)
        {
            var probe = connections.OpenAsync().GetAwaiter().GetResult();
            if (probe.IsFailed)
            {
                throw new StorageStartupException(
                    $"The PostgreSQL database at {postgres.Host}/{postgres.Database} could not be reached. Check ConnectionStrings__PeakMedia and that the database accepts connections, then restart.");
            }

            probe.Value.Dispose();
        }

        var migrated = app.Services.GetRequiredService<SchemaMigrator>().MigrateAsync().GetAwaiter().GetResult();
        if (migrated.IsFailed && connections is NpgsqlDbConnectionFactory)
        {
            var problem = migrated.Errors[0].Message;
            throw new StorageStartupException(
                $"{char.ToUpperInvariant(problem[0])}{problem[1..]}. Grant the database user permission to create tables in its schema (or apply the migration by hand), then restart.");
        }

        if (migrated.IsFailed)
        {
            app.Logger.LogError("Storage could not be prepared: {Problem}. Check Storage:DatabasePath and restart.", migrated.Errors[0].Message);
        }
    }
}
