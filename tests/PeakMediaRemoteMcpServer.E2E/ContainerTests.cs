using DotNet.Testcontainers.Containers;
using Npgsql;

namespace PeakMediaRemoteMcpServer.E2E;

/// <summary>
/// The published container image run as a managed container platform runs it. The gateway in the container
/// reaches the fake OpenRouter and the throwaway PostgreSQL and S3-compatible servers on the host through
/// <c>host.docker.internal</c>, and the stub OIDC issuer at its loopback authority through a loopback bridge
/// (<see cref="ContainerImage.StartLoopbackBridgeAsync"/>); the test's own clients reach the gateway on 127.0.0.1. These run
/// in the PostgreSQL suite run (<c>build.py test-postgres</c>, which needs Docker and fails on a skip).
/// </summary>
[Collection(DashboardCollection.Name)]
public sealed class ContainerTests(BrowserFixture browser)
{
    private const string AdminGroup = "PeakMedia Admins";

    /// <summary>The settings every gateway container needs: sign-in through <paramref name="stub"/>, the shared key, and its own address.</summary>
    private static Dictionary<string, string> BaseEnvironment(StubOidcIssuer stub, int hostPort)
    {
        var address = $"http://127.0.0.1:{hostPort}";
        return new Dictionary<string, string>
        {
            ["McpAuth__Enabled"] = "true",
            ["McpAuth__Resource"] = $"{address}/mcp",
            ["Broker__IssuerUri"] = address,
            ["Broker__UpstreamAuthority"] = stub.Authority,
            ["Broker__UpstreamClientId"] = stub.ClientId,
            ["Broker__UpstreamClientSecret"] = stub.ClientSecret,
            ["Admin__Group"] = AdminGroup,
            ["OpenRouter__ApiKey"] = "test-key",
        };
    }

    // TOR-12-6XgC6hQ: the container image peakflames/peak-media-remote-mcp-server built from this version; the
    // gateway is started in a container from that image with no user override → the gateway process runs with a
    // user ID other than 0.
    [PostgresFact]
    public async Task TOR_12_6XgC6hQ_image_runs_gateway_as_non_root()
    {
        await using var stub = await StubOidcIssuer.StartAsync();
        var hostPort = FreePort.Next();
        var environment = BaseEnvironment(stub, hostPort);
        await using var container = await ContainerImage.StartAsync(hostPort, environment);

        Assert.Equal($"{ContainerImage.Repository}:{Program.Identity.Version}", container.Image.FullName);
        var status = await container.ExecAsync(["cat", "/proc/1/status"]);
        Assert.Equal(0, status.ExitCode);
        var uidLine = status.Stdout.Split('\n').Single(line => line.StartsWith("Uid:", StringComparison.Ordinal));
        var realUid = int.Parse(uidLine.Split(['\t', ' '], StringSplitOptions.RemoveEmptyEntries)[1], CultureInfo.InvariantCulture);
        Assert.NotEqual(0, realUid);
        var command = await container.ExecAsync(["cat", "/proc/1/cmdline"]);
        Assert.Contains("PeakMediaRemoteMcpServer", command.Stdout, StringComparison.Ordinal);
    }

    // TOR-12-hHVUImb: the gateway container runs with a read-only root filesystem and no volume;
    // Storage:Database:Provider is "Postgres", Storage:Audio:Provider is "S3" and Logging:File:Enabled is false.
    // A signed-in caller completes one synthesize_narration call and an admin opens Usage (S-02) → the call
    // succeeds, Usage (S-02) shows that caller's spend, and the container's standard error holds no Error record.
    [PostgresFact]
    public async Task TOR_12_hHVUImb_read_only_root_with_postgres_s3_and_file_log_off()
    {
        await using var stub = await StubOidcIssuer.StartAsync(listenOnAllInterfaces: true);
        await using var openRouter = await FakeOpenRouter.StartListeningAsync(ContainerImage.HostAlias);
        openRouter.CostFor = _ => 1.25m;
        var postgres = await PostgresTestServer.GetAsync();
        var database = new NpgsqlConnectionStringBuilder(postgres.ConnectionString(await postgres.CreateDatabaseAsync()))
        {
            Host = ContainerImage.HostAlias,
        };
        var s3 = await S3TestServer.GetAsync();
        var bucket = await s3.CreateBucketAsync();
        var hostPort = FreePort.Next();
        var environment = BaseEnvironment(stub, hostPort);
        environment["Storage__Database__Provider"] = "Postgres";
        environment["ConnectionStrings__PeakMedia"] = database.ConnectionString;
        environment["Storage__Audio__Provider"] = "S3";
        environment["Storage__Audio__Bucket"] = bucket;
        environment["Storage__Audio__Region"] = S3TestServer.Region;
        environment["Storage__Audio__ServiceUrl"] = ContainerImage.ViaHostAlias(s3.ServiceUrl);
        environment["Storage__Audio__ForcePathStyle"] = "true";
        // The test S3 identity, found through the standard AWS credential chain (S3TestServer set it in this process).
        environment["AWS_ACCESS_KEY_ID"] = Environment.GetEnvironmentVariable("AWS_ACCESS_KEY_ID")!;
        environment["AWS_SECRET_ACCESS_KEY"] = Environment.GetEnvironmentVariable("AWS_SECRET_ACCESS_KEY")!;
        environment["Logging__File__Enabled"] = "false";
        environment["OpenRouter__BaseUrl"] = openRouter.BaseUrl!;
        environment["OpenRouter__CostLookupDelaysMs__0"] = "1";

        await using var container = await ContainerImage.StartAsync(
            hostPort,
            environment,
            builder => builder.WithCreateParameterModifier(parameters => parameters.HostConfig.ReadonlyRootfs = true));
        var inspected = await ReadOnlyRootAsync(container);
        Assert.True(inspected, "the container's root filesystem is writable");
        await using var signInBridge = await ContainerImage.StartLoopbackBridgeAsync(container, new Uri(stub.Authority).Port);

        // A signed-in caller completes one synthesize_narration call.
        using var gateway = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false })
        {
            BaseAddress = new Uri($"http://127.0.0.1:{hostPort}"),
            Timeout = TimeSpan.FromSeconds(30),
        };
        var signedIn = await TestSignIn.SignInAsync(gateway, stub, StubUser.For("pat@example.com"));
        var resultText = await SynthesizeOneClipAsync(gateway, signedIn.AccessToken);
        Assert.DoesNotContain("ERROR:", resultText, StringComparison.Ordinal);

        // An admin opens Usage (S-02).
        var page = await browser.NewPageAsync();
        var context = page.Context;
        stub.SetNextUser(StubUser.For("ada@example.com", AdminGroup));
        await page.GotoAsync($"http://127.0.0.1:{hostPort}/admin");
        await Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Usage", Exact = true, Level = 1 })).ToBeVisibleAsync();
        var patRow = page.Locator("main [data-users-table] tbody tr[data-user='pat@example.com']");
        await Assertions.Expect(patRow).ToContainTextAsync("$1.25");
        await context.CloseAsync();

        var (_, stderr) = await container.GetLogsAsync();
        Assert.Contains(stderr.Split('\n'), line => LogPatterns.GatewayStartup.IsMatch(line.TrimEnd('\r')));
        Assert.DoesNotContain("[ERR]", stderr, StringComparison.Ordinal);
        Assert.DoesNotContain("[FTL]", stderr, StringComparison.Ordinal);
    }

    /// <summary>True when the container cannot write to its root filesystem (a write under /app is refused).</summary>
    private static async Task<bool> ReadOnlyRootAsync(IContainer container)
    {
        var write = await container.ExecAsync(["sh", "-c", "touch /app/probe 2>&1; echo exit=$?"]);
        return write.Stdout.Contains("Read-only file system", StringComparison.Ordinal);
    }

    /// <summary>One synthesize_narration call with one clip; returns the tool result's text.</summary>
    private static async Task<string> SynthesizeOneClipAsync(HttpClient gateway, string accessToken)
    {
        var body = JsonSerializer.Serialize(new Dictionary<string, object>
        {
            ["jsonrpc"] = "2.0",
            ["id"] = 2,
            ["method"] = "tools/call",
            ["params"] = new Dictionary<string, object>
            {
                ["name"] = "synthesize_narration",
                ["arguments"] = new Dictionary<string, object>
                {
                    ["clips"] = new[] { new Dictionary<string, object> { ["n"] = 1, ["text"] = "A clip narrated by a gateway on a read-only root filesystem." } },
                },
            },
        });
        using var request = new HttpRequestMessage(HttpMethod.Post, "/mcp")
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        request.Headers.Accept.ParseAdd("application/json");
        request.Headers.Accept.ParseAdd("text/event-stream");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var response = await gateway.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var message = await TestSignIn.ReadJsonRpcAsync(response);
        var result = message.RootElement.GetProperty("result");
        var text = string.Concat(result.GetProperty("content").EnumerateArray().Select(c => c.GetProperty("text").GetString()));
        Assert.False(result.TryGetProperty("isError", out var isError) && isError.GetBoolean(), text);
        return text;
    }
}
