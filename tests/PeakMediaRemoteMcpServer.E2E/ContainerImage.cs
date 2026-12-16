using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;

namespace PeakMediaRemoteMcpServer.E2E;

/// <summary>
/// The published gateway container image, built once per test run exactly as the release publishes it
/// (<c>dotnet publish -t:PublishContainer</c>, linux-x64) into the local Docker daemon, tagged
/// <c>peakflames/peak-media-remote-mcp-server:&lt;Version&gt;</c>. Containers started from it reach the test's
/// doubles and throwaway servers on the host through <see cref="HostAlias"/>. Needs Docker.
/// </summary>
public static class ContainerImage
{
    public const string Repository = "peakflames/peak-media-remote-mcp-server";

    /// <summary>The host as a container sees it (mapped to the Docker host's gateway on every engine).</summary>
    public const string HostAlias = "host.docker.internal";

    /// <summary>The port the image's ASP.NET base listens on (<c>ASPNETCORE_HTTP_PORTS</c>).</summary>
    public const int ContainerPort = 8080;

    /// <summary>A small TCP forwarder for <see cref="StartLoopbackBridgeAsync"/>.</summary>
    public const string BridgeImage = "alpine/socat:1.8.0.3";

    private static readonly Lazy<Task<string>> Built = new(PublishAsync);

    /// <summary>The image tag, published on first use.</summary>
    public static Task<string> GetAsync()
    {
        return Built.Value;
    }

    /// <summary>
    /// A container from the image publishing <see cref="ContainerPort"/> on <paramref name="hostPort"/>, with
    /// <see cref="HostAlias"/> resolvable inside it; <paramref name="configure"/> adds settings. Started and ready
    /// (<c>GET /version</c> answers) when returned.
    /// </summary>
    public static async Task<IContainer> StartAsync(int hostPort, IReadOnlyDictionary<string, string> environment, Func<ContainerBuilder, ContainerBuilder>? configure = null)
    {
        var image = await GetAsync();
        var builder = new ContainerBuilder(image)
            .WithPortBinding(hostPort, ContainerPort)
            .WithExtraHost(HostAlias, "host-gateway")
            .WithEnvironment(environment.ToDictionary(e => e.Key, e => e.Value))
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(request => request.ForPort(ContainerPort).ForPath("/version")));
        var container = (configure?.Invoke(builder) ?? builder).Build();
        try
        {
            await container.StartAsync().WaitAsync(TimeSpan.FromMinutes(2));
        }
        catch
        {
            var (_, stderr) = await container.GetLogsAsync();
            await container.DisposeAsync();
            throw new InvalidOperationException($"the gateway container did not become ready. stderr:\n{stderr}");
        }

        return container;
    }

    /// <summary>
    /// Makes <c>127.0.0.1:<paramref name="port"/></c> inside <paramref name="gateway"/> lead to the same port on the
    /// host: a socat sidecar (<see cref="BridgeImage"/>) joins the gateway container's network namespace and forwards
    /// the port to <see cref="HostAlias"/>. The gateway accepts a plain-http sign-in provider only on a loopback
    /// address, and the stub OIDC issuer's loopback authority is then the same URL for the gateway, the test and
    /// the browser. The caller disposes the bridge.
    /// </summary>
    public static async Task<IContainer> StartLoopbackBridgeAsync(IContainer gateway, int port)
    {
        var bridge = new ContainerBuilder(BridgeImage)
            .WithCreateParameterModifier(parameters => parameters.HostConfig.NetworkMode = $"container:{gateway.Id}")
            .WithCommand($"TCP-LISTEN:{port},bind=127.0.0.1,fork,reuseaddr", $"TCP:{HostAlias}:{port}")
            .Build();
        await bridge.StartAsync().WaitAsync(TimeSpan.FromMinutes(2));
        return bridge;
    }

    /// <summary><paramref name="url"/> with its host replaced by <see cref="HostAlias"/> (a host-side server, as a container reaches it).</summary>
    public static string ViaHostAlias(string url)
    {
        return new UriBuilder(url) { Host = HostAlias }.Uri.ToString().TrimEnd('/');
    }

    private static async Task<string> PublishAsync()
    {
        var startInfo = new System.Diagnostics.ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            WorkingDirectory = RepoPaths.RepoRoot,
        };
        foreach (var argument in new[]
        {
            "publish", Path.Combine("src", "PeakMediaRemoteMcpServer"),
            "-c", "Release",
            "-t:PublishContainer",
            "--os", "linux",
            "--arch", "x64",
            // The Docker daemon, whatever other container runtime the machine has.
            "-p:LocalRegistry=Docker",
        })
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = System.Diagnostics.Process.Start(startInfo)!;
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        await process.WaitForExitAsync().WaitAsync(TimeSpan.FromMinutes(10));
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"dotnet publish -t:PublishContainer failed ({process.ExitCode}):\n{await stdout}\n{await stderr}");
        }

        return $"{Repository}:{Program.Identity.Version}";
    }
}
