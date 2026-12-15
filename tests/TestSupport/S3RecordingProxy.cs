using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace PeakMediaTestSupport;

/// <summary>One request the gateway sent to the S3-compatible server, as the proxy saw it.</summary>
public sealed record S3ProxiedRequest(string Method, string PathAndQuery, string? Authorization);

/// <summary>
/// A pass-through HTTP proxy in front of <see cref="S3TestServer"/> that records each request's method,
/// path and <c>Authorization</c> header, then forwards it unchanged and returns the server's answer. The
/// S3-compatible server does not check signatures, so this is where a test sees what the gateway signed with.
/// </summary>
public sealed class S3RecordingProxy : IAsyncDisposable
{
    private static readonly HashSet<string> HopHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Host", "Connection", "Transfer-Encoding", "Keep-Alive", "Proxy-Connection", "Upgrade",
    };

    private readonly WebApplication _app;
    private readonly HttpClient _upstream;
    private readonly ConcurrentQueue<S3ProxiedRequest> _requests = new();

    private S3RecordingProxy(WebApplication app, HttpClient upstream)
    {
        _app = app;
        _upstream = upstream;
    }

    /// <summary>The proxy's endpoint, as <c>Storage:Audio:ServiceUrl</c> takes it.</summary>
    public string ServiceUrl { get; private set; } = string.Empty;

    /// <summary>Every request forwarded so far, in arrival order.</summary>
    public IReadOnlyList<S3ProxiedRequest> Requests => _requests.ToArray();

    public static async Task<S3RecordingProxy> StartAsync(string upstreamServiceUrl)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        var app = builder.Build();
        var upstream = new HttpClient(new SocketsHttpHandler { AllowAutoRedirect = false, AutomaticDecompression = DecompressionMethods.None })
        {
            BaseAddress = new Uri(upstreamServiceUrl),
        };
        var proxy = new S3RecordingProxy(app, upstream);
        app.Run(proxy.ForwardAsync);
        await app.StartAsync();
        proxy.ServiceUrl = app.Urls.First().TrimEnd('/');
        return proxy;
    }

    public async ValueTask DisposeAsync()
    {
        await _app.StopAsync();
        await _app.DisposeAsync();
        _upstream.Dispose();
    }

    private async Task ForwardAsync(HttpContext context)
    {
        var incoming = context.Request;
        var pathAndQuery = incoming.Path + incoming.QueryString;
        _requests.Enqueue(new S3ProxiedRequest(incoming.Method, pathAndQuery, incoming.Headers.Authorization.ToString() is { Length: > 0 } a ? a : null));

        using var body = new MemoryStream();
        await incoming.Body.CopyToAsync(body, context.RequestAborted);
        using var outgoing = new HttpRequestMessage(new HttpMethod(incoming.Method), pathAndQuery);
        if (body.Length > 0 || incoming.ContentLength is not null)
        {
            outgoing.Content = new ByteArrayContent(body.ToArray());
        }

        foreach (var (name, values) in incoming.Headers)
        {
            if (HopHeaders.Contains(name))
            {
                continue;
            }

            if (!outgoing.Headers.TryAddWithoutValidation(name, values.ToArray()))
            {
                outgoing.Content?.Headers.TryAddWithoutValidation(name, values.ToArray());
            }
        }

        using var answer = await _upstream.SendAsync(outgoing, HttpCompletionOption.ResponseHeadersRead, context.RequestAborted);
        context.Response.StatusCode = (int)answer.StatusCode;
        foreach (var (name, values) in answer.Headers.Concat(answer.Content.Headers))
        {
            if (!HopHeaders.Contains(name))
            {
                context.Response.Headers[name] = values.ToArray();
            }
        }

        await answer.Content.CopyToAsync(context.Response.Body, context.RequestAborted);
    }
}
