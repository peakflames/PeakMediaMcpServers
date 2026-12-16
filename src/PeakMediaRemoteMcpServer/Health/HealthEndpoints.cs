namespace PeakMediaRemoteMcpServer.Health;

/// <summary>
/// Platform probes, reachable without sign-in: <c>GET /healthz</c> (liveness — the process answers; no
/// dependency is checked) and <c>GET /readyz</c> (readiness — the database answers <c>SELECT 1</c> and the
/// audio store is reachable). A failed readiness check is a <c>503</c> problem-details body naming the
/// dependency and the next action. Neither body carries user data or a configuration value: a setting may
/// be named, never its value, and no exception text is echoed.
/// </summary>
public static class HealthEndpoints
{
    public const string LivenessPath = "/healthz";

    public const string ReadinessPath = "/readyz";

    public const string DatabaseFailedDetail =
        "The database did not answer. Check that the database is running and reachable from the gateway, then try again.";

    public const string AudioStoreFailedDetail =
        "The audio store is not reachable. Check that the audio directory is writable, or that the bucket set in Storage:Audio:Bucket exists and that the gateway may read it, then try again.";

    /// <summary>Each dependency check gives up after this long, so a hung dependency never hangs the probe.</summary>
    private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(5);

    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet(LivenessPath, () => Results.Json(new { status = "ok" }))
            .AllowAnonymous();
        endpoints.MapGet(ReadinessPath, ReadyAsync)
            .AllowAnonymous();
        return endpoints;
    }

    private static async Task<IResult> ReadyAsync(
        IDbConnectionFactory connections,
        IAudioStore audio,
        ILoggerFactory loggers,
        CancellationToken requestAborted)
    {
        var logger = loggers.CreateLogger("PeakMediaRemoteMcpServer.Health");

        var database = await CheckDatabaseAsync(connections, requestAborted);
        if (database.IsFailed)
        {
            logger.LogWarning("Readiness: the database did not answer ({Problem}).", database.Errors[0].Message);
            return NotReady(DatabaseFailedDetail);
        }

        var store = await CheckAudioStoreAsync(audio, requestAborted);
        if (store.IsFailed)
        {
            logger.LogWarning("Readiness: the audio store is not reachable ({Problem}).", store.Errors[0].Message);
            return NotReady(AudioStoreFailedDetail);
        }

        return Results.Json(new { status = "ready" });
    }

    private static async Task<Result> CheckDatabaseAsync(IDbConnectionFactory connections, CancellationToken requestAborted)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(requestAborted);
        timeout.CancelAfter(CheckTimeout);
        try
        {
            var opened = await connections.OpenAsync(timeout.Token);
            if (opened.IsFailed)
            {
                return opened.ToResult();
            }

            await using var connection = opened.Value;
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT 1;";
            await command.ExecuteScalarAsync(timeout.Token);
            return Result.Ok();
        }
        catch (DbException)
        {
            return Result.Fail("the database refused the query");
        }
        catch (OperationCanceledException)
        {
            return Result.Fail("the database did not answer in time");
        }
    }

    private static async Task<Result> CheckAudioStoreAsync(IAudioStore audio, CancellationToken requestAborted)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(requestAborted);
        timeout.CancelAfter(CheckTimeout);
        try
        {
            return await audio.CheckAsync(timeout.Token);
        }
        catch (OperationCanceledException)
        {
            return Result.Fail("the audio store did not answer in time");
        }
    }

    private static IResult NotReady(string detail)
    {
        return Results.Problem(
            title: "Service Unavailable",
            detail: detail,
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}
