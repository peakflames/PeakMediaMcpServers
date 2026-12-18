namespace PeakMediaRemoteMcpServer.Cache;

/// <summary>
/// <c>GET /clips/{token}</c>: the WAV behind a download link, with no sign-in (the unguessable token
/// is the credential). Unknown links answer 404 and expired links 410, as RFC 9457 problem details
/// naming the next action.
/// </summary>
public static class ClipEndpoints
{
    public const string PathPrefix = "/clips/";

    public const string NotFoundDetail = "No clip matches this download link. Call synthesize_narration again for a new link.";

    public const string ExpiredDetail = "This download link has expired. Call synthesize_narration again with the same request for a new link; cached clips are free.";

    public static IEndpointRouteBuilder MapClipEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/clips/{token}", DownloadAsync).AllowAnonymous();
        return endpoints;
    }

    private const string UnavailableDetail = "The gateway's audio cache is unavailable. Try the download again in a moment.";

    /// <summary>
    /// Streams the clip's bytes from the <see cref="IAudioStore"/> through the gateway — never a redirect,
    /// so an S3 bucket stays private.
    /// </summary>
    private static async Task<IResult> DownloadAsync(string token, DownloadTokens tokens, IAudioStore audio, CancellationToken cancellationToken)
    {
        var resolved = await tokens.ResolveAsync(token, cancellationToken);
        if (resolved.IsFailed)
        {
            return Unavailable();
        }

        var (lookup, cacheKey) = resolved.Value;
        if (lookup == DownloadLookup.Expired)
        {
            return Results.Problem(title: "Gone", statusCode: StatusCodes.Status410Gone, detail: ExpiredDetail);
        }

        if (lookup == DownloadLookup.Unknown || cacheKey is null)
        {
            return NotFound();
        }

        var opened = await audio.OpenReadAsync(cacheKey, cancellationToken);
        if (opened.IsFailed)
        {
            Log.Warning("A clip download could not be read from the audio store: {Problem}", opened.Errors[0].Message);
            return Unavailable();
        }

        return opened.Value is null ? NotFound() : Results.Stream(opened.Value, "audio/wav");
    }

    private static IResult NotFound()
    {
        return Results.Problem(title: "Not Found", statusCode: StatusCodes.Status404NotFound, detail: NotFoundDetail);
    }

    private static IResult Unavailable()
    {
        return Results.Problem(title: "Service Unavailable", statusCode: StatusCodes.Status503ServiceUnavailable, detail: UnavailableDetail);
    }
}
