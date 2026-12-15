namespace PeakMediaRemoteMcpServer.E2E;

/// <summary>
/// The real gateway — <see cref="Program.CreateBuilder"/> + <see cref="Program.BuildApp"/>, real Kestrel
/// on a free port, real SQLite in a temp directory (a fresh PostgreSQL database in the PostgreSQL suite run), Development environment — with the stub OIDC issuer
/// as the organization's provider. The usage clock is fixed (default 2026-11-12 10:00 UTC) so the TORs'
/// dated Givens hold; usage is seeded through the gateway's own <see cref="UsageStore"/> and
/// <see cref="QuotaStore"/>, or narrated through MCP against the fake OpenRouter (<see cref="NarrateAsync"/>).
/// People sign in through the real OIDC redirect flow in the browser.
/// </summary>
public sealed class DashboardHost : IAsyncDisposable
{
    public const string AdminGroup = "PeakMedia Admins";

    public static readonly DateTimeOffset DefaultNow = new(2026, 11, 12, 10, 0, 0, TimeSpan.Zero);

    private static readonly Caller SeedAdmin = new("00uadministrator-seed", "ada@example.com", IsAdmin: true);

    private readonly WebApplication _app;
    private readonly TempDirectory _data;
    private readonly FakeOpenRouter _openRouter;
    private readonly bool _ownsStub;
    private int _nextRpcId = 10;

    private DashboardHost(WebApplication app, TempDirectory data, FakeOpenRouter openRouter, StubOidcIssuer stub, bool ownsStub, FakeTimeProvider clock, string baseUrl)
    {
        _app = app;
        _data = data;
        _openRouter = openRouter;
        _ownsStub = ownsStub;
        Stub = stub;
        Clock = clock;
        BaseUrl = baseUrl;
    }

    public string BaseUrl { get; }

    public StubOidcIssuer Stub { get; }

    public FakeTimeProvider Clock { get; }

    public IServiceProvider Services => _app.Services;

    public static async Task<DashboardHost> StartAsync(DateTimeOffset? now = null, IDictionary<string, string?>? overrides = null)
    {
        return await StartAsync(await StubOidcIssuer.StartAsync(), ownsStub: true, now, overrides, port: null);
    }

    /// <summary>
    /// A host that signs in through <paramref name="sharedStub"/> (owned by the caller, not disposed with the
    /// host), with <paramref name="overrides"/> as given — the same database for two hosts when both get the
    /// same settings — on <paramref name="port"/> (a free one when null). Its temp directory is always fresh.
    /// </summary>
    public static Task<DashboardHost> StartSharedAsync(StubOidcIssuer sharedStub, IDictionary<string, string?> overrides, int? port = null)
    {
        return StartAsync(sharedStub, ownsStub: false, now: null, overrides, port);
    }

    private static async Task<DashboardHost> StartAsync(StubOidcIssuer stub, bool ownsStub, DateTimeOffset? now, IDictionary<string, string?>? overrides, int? port)
    {
        var openRouter = await FakeOpenRouter.StartAsync();
        var data = new TempDirectory();
        port ??= FreePort.Next();
        var baseUrl = $"http://127.0.0.1:{port}";
        var clock = new FakeTimeProvider(now ?? DefaultNow);

        var builder = Program.CreateBuilder(["--environment=Development"]);
        builder.WebHost.UseUrls(baseUrl);
        var settings = new Dictionary<string, string?>
        {
            ["McpAuth:Enabled"] = "true",
            ["McpAuth:Resource"] = $"{baseUrl}/mcp",
            ["Broker:IssuerUri"] = baseUrl,
            ["Broker:UpstreamAuthority"] = stub.Authority,
            ["Broker:UpstreamClientId"] = stub.ClientId,
            ["Broker:UpstreamClientSecret"] = stub.ClientSecret,
            ["Admin:Group"] = AdminGroup,
            ["OpenRouter:ApiKey"] = "test-key",
            ["OpenRouter:BaseUrl"] = "http://openrouter.test/api/v1",
            ["OpenRouter:CostLookupDelaysMs:0"] = "1",
            ["Storage:DatabasePath"] = data.File("peakmedia.db"),
        };
        foreach (var (key, value) in overrides ?? new Dictionary<string, string?>())
        {
            settings[key] = value;
        }

        // The PostgreSQL suite run: a fresh database per host, unless the test chose a provider.
        await PostgresTestServer.ApplyToAsync(settings);
        builder.Configuration.AddInMemoryCollection(settings);
        builder.Services.AddSingleton<TimeProvider>(clock);
        builder.Services.AddHttpClient(Program.OpenRouterHttpClientName)
            .ConfigurePrimaryHttpMessageHandler(openRouter.CreateHandler);
        var app = Program.BuildApp(builder);
        await app.StartAsync();
        return new DashboardHost(app, data, openRouter, stub, ownsStub, clock, baseUrl);
    }

    /// <summary>The test fault switch (<c>fail</c> / <c>delay:&lt;ms&gt;</c>); <see cref="StorageFaultSwitch.None"/> clears it.</summary>
    public void SetStorageFault(StorageFaultSwitch faultSwitch)
    {
        ((DbConnectionFactory)Services.GetRequiredService<IDbConnectionFactory>()).FaultSwitch = faultSwitch;
    }

    /// <summary>Opens <c>/</c> as <paramref name="user"/>: the browser goes to the stub provider and back, then lands on My Usage.</summary>
    public async Task SignInAsync(IPage page, StubUser user)
    {
        Stub.SetNextUser(user);
        await page.GotoAsync(BaseUrl + "/");
        await Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = "My usage", Level = 1 })).ToBeVisibleAsync();
    }

    /// <summary>Signs in "ada@example.com", a member of the Admin:Group, and lands on My Usage.</summary>
    public Task SignInAsAdminAsync(IPage page)
    {
        return SignInAsync(page, StubUser.For("ada@example.com", AdminGroup));
    }

    /// <summary>
    /// Puts <paramref name="clips"/> clips totalling <paramref name="totalBytes"/> into the shared cache's
    /// index (rows in the host's real temp database; no WAV files — the Cache screen reads the index).
    /// </summary>
    public async Task SeedCacheAsync(int clips, long totalBytes)
    {
        var opened = await Services.GetRequiredService<IDbConnectionFactory>().OpenAsync();
        await using var connection = opened.Value;
        await using var transaction = await connection.BeginTransactionAsync();
        var each = clips == 0 ? 0 : totalBytes / clips;
        for (var i = 0; i < clips; i++)
        {
            await using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "INSERT INTO audio_cache (cache_key, size_bytes, duration_ms, created_by_subject, created_utc, last_used_utc) VALUES (@key, @size, 1000, 'seed', 0, 0);";
            command.AddParameter("@key", $"seed-cache-{Guid.NewGuid():N}.wav");
            command.AddParameter("@size", i == clips - 1 ? totalBytes - (each * (clips - 1)) : each);
            await command.ExecuteNonQueryAsync();
        }

        await transaction.CommitAsync();
    }

    /// <summary>Records <paramref name="count"/> evicted clips at the host's clock.</summary>
    public async Task SeedEvictionsAsync(int count)
    {
        var opened = await Services.GetRequiredService<IDbConnectionFactory>().OpenAsync();
        await using var connection = opened.Value;
        for (var i = 0; i < count; i++)
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO cache_evictions (cache_key, created_by_subject, at_utc, size_bytes) VALUES (@key, 'seed', @at, 1);";
            command.AddParameter("@key", $"evicted-{i}.wav");
            command.AddParameter("@at", Clock.GetUtcNow().ToUnixTimeMilliseconds());
            await command.ExecuteNonQueryAsync();
        }
    }

    /// <summary>
    /// Waits until the interactive circuit is up and its event handlers are attached. The server prerender
    /// already shows the page's loading state, so that alone proves nothing; every dashboard page loads its
    /// data only over the live circuit, so a page whose load has finished is interactive.
    /// </summary>
    public static async Task WaitInteractiveAsync(IPage page)
    {
        await page.WaitForFunctionAsync(
            "() => window.Blazor !== undefined && document.querySelector('main [data-state]') !== null && document.querySelector(\"main [data-state='loading']\") === null");
    }

    /// <summary>
    /// Records <paramref name="clips"/> synthesized clips costing <paramref name="totalUsd"/> and
    /// <paramref name="cacheHits"/> cache hits for <paramref name="email"/>
    /// at the host's clock, through the gateway's usage store.
    /// </summary>
    public async Task SpendAsync(string email, decimal totalUsd, int clips = 1, int cacheHits = 0)
    {
        var subject = StubUser.For(email).Subject;
        var caller = new Caller(subject, email, IsAdmin: false);
        var store = Services.GetRequiredService<UsageStore>();
        var totalNano = NanoUsd.From(totalUsd);
        var eachNano = clips == 0 ? 0 : totalNano / clips;
        for (var i = 0; i < clips; i++)
        {
            var nano = i == clips - 1 ? totalNano - (eachNano * (clips - 1)) : eachNano;
            var recorded = await store.RecordAsync(caller, subject, new UsageEntry("google/gemini-3.8-flash-lite-tts", "Rasalgethi", 40, NanoUsd.ToUsd(nano), $"seed-{i}.wav", CacheHit: false), CancellationToken.None);
            Assert.True(recorded.IsSuccess, recorded.IsFailed ? recorded.Errors[0].Message : null);
        }

        for (var i = 0; i < cacheHits; i++)
        {
            var recorded = await store.RecordAsync(caller, subject, new UsageEntry("google/gemini-3.8-flash-lite-tts", "Rasalgethi", 40, 0m, $"seed-hit-{i}.wav", CacheHit: true), CancellationToken.None);
            Assert.True(recorded.IsSuccess, recorded.IsFailed ? recorded.Errors[0].Message : null);
        }
    }

    /// <summary>An administrator sets <paramref name="email"/>'s monthly quota; the person must have signed in once.</summary>
    public async Task SetQuotaAsync(string email, decimal monthlyUsd)
    {
        var set = await Services.GetRequiredService<QuotaStore>().SetOverrideAsync(SeedAdmin, StubUser.For(email).Subject, monthlyUsd);
        Assert.True(set.IsSuccess, set.IsFailed ? set.Errors[0].Message : null);
    }

    /// <summary>Records a sign-in for <paramref name="email"/> without a browser (another user who exists in the gateway).</summary>
    public async Task RegisterUserAsync(string email)
    {
        var recorded = await Services.GetRequiredService<UserStore>().UpsertSignInAsync(StubUser.For(email).Subject, email, false, DateTimeOffset.UtcNow);
        Assert.True(recorded.IsSuccess);
    }

    /// <summary>
    /// <paramref name="email"/> signs in through the broker as an MCP client does and calls synthesize_narration
    /// with one clip of <paramref name="text"/> (fake OpenRouter); the call must not end in an error.
    /// </summary>
    public async Task NarrateAsync(string email, string text)
    {
        using var gateway = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
        {
            BaseAddress = new Uri(BaseUrl),
        };
        var signedIn = await TestSignIn.SignInAsync(gateway, Stub, StubUser.For(email));
        var body = JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["jsonrpc"] = "2.0",
            ["id"] = Interlocked.Increment(ref _nextRpcId),
            ["method"] = "tools/call",
            ["params"] = new Dictionary<string, object>
            {
                ["name"] = "synthesize_narration",
                ["arguments"] = new Dictionary<string, object>
                {
                    ["clips"] = new[] { new Dictionary<string, object> { ["n"] = 1, ["text"] = text } },
                },
            },
        });
        using var request = new HttpRequestMessage(HttpMethod.Post, "/mcp")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        request.Headers.Accept.ParseAdd("application/json");
        request.Headers.Accept.ParseAdd("text/event-stream");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", signedIn.AccessToken);
        using var response = await gateway.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var message = await TestSignIn.ReadJsonRpcAsync(response);
        var result = message.RootElement.GetProperty("result");
        var resultText = string.Concat(result.GetProperty("content").EnumerateArray().Select(c => c.GetProperty("text").GetString()));
        Assert.False(result.TryGetProperty("isError", out var isError) && isError.GetBoolean(), resultText);
        Assert.DoesNotContain("ERROR:", resultText, StringComparison.Ordinal);
    }

    public async ValueTask DisposeAsync()
    {
        await _app.StopAsync();
        await _app.DisposeAsync();
        await _openRouter.DisposeAsync();
        if (_ownsStub)
        {
            await Stub.DisposeAsync();
        }

        _data.Dispose();
    }
}
