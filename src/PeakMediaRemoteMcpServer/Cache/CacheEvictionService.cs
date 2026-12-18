namespace PeakMediaRemoteMcpServer.Cache;

/// <summary>
/// Runs <see cref="CacheEvictor"/> every <c>Storage:EvictionIntervalMinutes</c>, starting one interval after startup.
/// The schedule follows the gateway's <see cref="TimeProvider"/> (the system clock in production), so a test
/// drives the pass through its schedule by advancing its clock.
/// </summary>
public sealed class CacheEvictionService(CacheEvictor evictor, IOptions<StorageOptions> storage, TimeProvider clock) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromMinutes(Math.Max(1, storage.Value.EvictionIntervalMinutes));
        using var timer = new PeriodicTimer(interval, clock);
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                var report = await evictor.RunOnceAsync(stoppingToken);
                if (report.IsFailed)
                {
                    Log.Warning("Cache eviction did not run: {Problem}. It will be tried again in {Minutes} minutes.", report.Errors[0].Message, interval.TotalMinutes);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Shutting down.
        }
    }
}
