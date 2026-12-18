namespace PeakMediaRemoteMcpServer.Cache;

/// <summary>What one eviction pass removed. <see cref="Skipped"/> is true when another copy of the gateway held the eviction lock.</summary>
public sealed record EvictionReport(int ClipsEvicted, long BytesFreed, long BytesRemaining, int DownloadLinksRemoved, bool Skipped = false);

/// <summary>
/// Keeps the shared audio cache within <c>Storage:CacheMaxGb</c>: removes the least-recently-used clips
/// (oldest <c>last_used_utc</c> first; a cache hit refreshes it) until the total size fits. Download
/// links of an evicted clip go with it (<c>ON DELETE CASCADE</c>). Download links that expired more than
/// <see cref="ExpiredLinkRetention"/> ago are removed in the same pass — they are kept that long so an
/// expired link still answers 410 rather than 404.
/// <para>
/// One pass is one database transaction under the dialect's eviction lock (a PostgreSQL advisory lock,
/// so when several copies of the gateway share a database only one trims the cache at a time; a copy
/// that does not get the lock skips the pass). The clips' bytes leave the <see cref="IAudioStore"/> only
/// after the transaction commits, so a rolled-back pass never deletes a clip the index still lists.
/// </para>
/// </summary>
public sealed class CacheEvictor(
    IDbConnectionFactory connections,
    IAudioStore audio,
    IOptions<StorageOptions> storage,
    TimeProvider clock)
{
    public static readonly TimeSpan ExpiredLinkRetention = TimeSpan.FromHours(24);

    private const double BytesPerGb = 1024d * 1024 * 1024;

    // One process: passes never overlap inside it. Across copies the database lock decides.
    private readonly SemaphoreSlim _gate = new(1, 1);

    /// <summary>The cache limit in bytes.</summary>
    public long MaxBytes => (long)Math.Min(long.MaxValue, storage.Value.CacheMaxGb * BytesPerGb);

    public async Task<Result<EvictionReport>> RunOnceAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            var opened = await connections.OpenAsync(cancellationToken);
            if (opened.IsFailed)
            {
                return Result.Fail<EvictionReport>(opened.Errors);
            }

            await using var connection = opened.Value;
            await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
            if (!await connections.Dialect.TryAcquireEvictionLockAsync(connection, transaction, cancellationToken))
            {
                await transaction.RollbackAsync(cancellationToken);
                Log.Debug("Cache eviction skipped: another copy of the gateway is evicting now");
                return Result.Ok(new EvictionReport(0, 0, 0, 0, Skipped: true));
            }

            var linksRemoved = await RemoveExpiredLinksAsync(connection, transaction, cancellationToken);

            var rows = new List<(string Key, long Size, string Owner)>();
            await using (var select = connection.CreateCommand())
            {
                select.Transaction = transaction;
                select.CommandText = "SELECT cache_key, size_bytes, created_by_subject FROM audio_cache ORDER BY last_used_utc, created_utc, cache_key;";
                await using var reader = await select.ExecuteReaderAsync(cancellationToken);
                while (await reader.ReadAsync(cancellationToken))
                {
                    rows.Add((reader.GetString(0), reader.GetInt64(1), reader.GetString(2)));
                }
            }

            var total = rows.Sum(r => r.Size);
            var limit = MaxBytes;
            var evictedKeys = new List<string>();
            long freed = 0;
            foreach (var (key, size, owner) in rows)
            {
                if (total <= limit)
                {
                    break;
                }

                await using (var delete = connection.CreateCommand())
                {
                    delete.Transaction = transaction;
                    delete.CommandText = "DELETE FROM audio_cache WHERE cache_key = @key;";
                    delete.AddParameter("@key", key);
                    await delete.ExecuteNonQueryAsync(cancellationToken);
                }

                await using (var record = connection.CreateCommand())
                {
                    record.Transaction = transaction;
                    record.CommandText = "INSERT INTO cache_evictions (cache_key, created_by_subject, at_utc, size_bytes) VALUES (@key, @owner, @at, @size);";
                    record.AddParameter("@key", key);
                    record.AddParameter("@owner", owner);
                    record.AddParameter("@at", clock.GetUtcNow().ToUnixTimeMilliseconds());
                    record.AddParameter("@size", size);
                    await record.ExecuteNonQueryAsync(cancellationToken);
                }

                evictedKeys.Add(key);
                total -= size;
                freed += size;
            }

            await transaction.CommitAsync(cancellationToken);

            foreach (var key in evictedKeys)
            {
                var deleted = await audio.DeleteAsync(key, cancellationToken);
                if (deleted.IsFailed)
                {
                    Log.Warning("An evicted clip's audio could not be deleted from the audio store: {Problem}", deleted.Errors[0].Message);
                }
            }

            if (evictedKeys.Count > 0)
            {
                Log.Information(
                    "Cache eviction removed {Clips} least-recently-used clips ({Freed} bytes); {Remaining} bytes remain (limit {Limit})",
                    evictedKeys.Count, freed, total, limit);
            }

            return Result.Ok(new EvictionReport(evictedKeys.Count, freed, total, linksRemoved));
        }
        catch (DbException ex)
        {
            return Result.Fail<EvictionReport>(new Error("cache eviction failed").CausedBy(ex));
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<int> RemoveExpiredLinksAsync(DbConnection connection, DbTransaction transaction, CancellationToken cancellationToken)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "DELETE FROM clip_downloads WHERE expires_utc < @cutoff;";
        command.AddParameter("@cutoff", (clock.GetUtcNow() - ExpiredLinkRetention).ToUnixTimeMilliseconds());
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
