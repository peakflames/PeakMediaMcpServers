namespace PeakMediaRemoteMcpServer.Storage;

/// <summary>
/// Brings the database schema up to date at startup: creates <c>schema_version</c> and applies each
/// migration in <see cref="Migrations"/> whose number is above the recorded version. Later epics
/// append migrations (usage log, quotas, audio cache); every table that holds a caller's records
/// carries the caller's Okta subject as its owner column.
/// </summary>
public sealed class SchemaMigrator
{
    /// <summary>
    /// Ordered migrations: (version, DDL). Append only; never edit a shipped entry. One list serves both
    /// databases: <c>{INT}</c> is the 64-bit integer type (SQLite <c>INTEGER</c>, PostgreSQL
    /// <c>BIGINT</c>) and <c>{ID}</c> the auto-numbered key, rendered by <see cref="ISqlDialect.RenderDdl"/> —
    /// on SQLite the rendered text is exactly the DDL shipped before PostgreSQL existed.
    /// </summary>
    private static readonly IReadOnlyList<(int Version, string Sql)> Migrations =
    [
        // 1 — sign-in (Epic 7BASFbp): key/value metadata (the token-signing key), the users table whose
        // subject is the owner key every later table carries, and the broker's OAuth state. Times are
        // Unix seconds (UTC). Secrets the gateway only verifies are stored as SHA-256 hashes.
        (1, """
            CREATE TABLE app_meta (
                key   TEXT PRIMARY KEY,
                value TEXT NOT NULL
            );
            CREATE TABLE users (
                subject        TEXT PRIMARY KEY,
                email          TEXT NOT NULL,
                is_admin       {INT} NOT NULL DEFAULT 0,
                first_seen_utc {INT} NOT NULL,
                last_seen_utc  {INT} NOT NULL
            );
            CREATE TABLE oauth_clients (
                client_id          TEXT PRIMARY KEY,
                client_secret_hash TEXT NOT NULL,
                redirect_uris_json TEXT NOT NULL,
                client_name        TEXT,
                created_utc        {INT} NOT NULL
            );
            CREATE TABLE oauth_transactions (
                txn_id                 TEXT PRIMARY KEY,
                client_id              TEXT NOT NULL,
                client_redirect_uri    TEXT NOT NULL,
                client_state           TEXT NOT NULL,
                client_code_challenge  TEXT NOT NULL,
                upstream_code_verifier TEXT NOT NULL,
                nonce                  TEXT NOT NULL,
                consent_token_hash     TEXT NOT NULL,
                created_utc            {INT} NOT NULL,
                expires_utc            {INT} NOT NULL
            );
            CREATE TABLE oauth_codes (
                code_hash             TEXT PRIMARY KEY,
                subject               TEXT NOT NULL REFERENCES users(subject) ON DELETE CASCADE,
                client_id             TEXT NOT NULL,
                client_redirect_uri   TEXT NOT NULL,
                client_code_challenge TEXT NOT NULL,
                expires_utc           {INT} NOT NULL
            );
            CREATE TABLE oauth_refresh_tokens (
                token_hash  TEXT PRIMARY KEY,
                subject     TEXT NOT NULL REFERENCES users(subject) ON DELETE CASCADE,
                client_id   TEXT NOT NULL,
                expires_utc {INT} NOT NULL
            );
            CREATE INDEX ix_oauth_codes_subject ON oauth_codes(subject);
            CREATE INDEX ix_oauth_refresh_tokens_subject ON oauth_refresh_tokens(subject);
            """),

        // 2 — narration (Epic 8po1tRg): the shared audio cache index (the WAV files live in
        // Storage:AudioDirectory) and short-lived download tokens. The cache is shared by design, so
        // it is read by key and records the subject who created each clip; a download token is owned
        // by the caller it was issued to and is stored only as its SHA-256 hash.
        (2, """
            CREATE TABLE audio_cache (
                cache_key          TEXT PRIMARY KEY,
                size_bytes         {INT} NOT NULL,
                duration_ms        {INT} NOT NULL,
                created_by_subject TEXT NOT NULL,
                created_utc        {INT} NOT NULL,
                last_used_utc      {INT} NOT NULL
            );
            CREATE TABLE clip_downloads (
                token_hash  TEXT PRIMARY KEY,
                cache_key   TEXT NOT NULL REFERENCES audio_cache(cache_key) ON DELETE CASCADE,
                subject     TEXT NOT NULL,
                created_utc {INT} NOT NULL,
                expires_utc {INT} NOT NULL
            );
            CREATE INDEX ix_audio_cache_created_by_subject ON audio_cache(created_by_subject);
            CREATE INDEX ix_clip_downloads_subject ON clip_downloads(subject);
            CREATE INDEX ix_clip_downloads_expires ON clip_downloads(expires_utc);
            """),

        // 3 — quotas and usage (Epic EYGrros): one usage_log row per clip of a call (a synthesized clip
        // at its cost, a cache hit at 0) and per-user monthly quota overrides. Both are owned by
        // `subject` and read or written only through AccessRule (the caller's own rows, or an admin).
        // Money is integer nano-dollars so sums are exact; times are Unix milliseconds (UTC). The
        // usage log never holds narration text — only its character count and cache key.
        (3, """
            CREATE TABLE usage_log (
                id             {ID},
                subject        TEXT NOT NULL,
                at_utc         {INT} NOT NULL,
                model          TEXT NOT NULL,
                voice          TEXT NOT NULL,
                characters     {INT} NOT NULL,
                cost_nanousd   {INT} NOT NULL,
                cache_key      TEXT NOT NULL,
                cache_hit      {INT} NOT NULL
            );
            CREATE INDEX ix_usage_log_subject_at ON usage_log(subject, at_utc);
            CREATE TABLE quota_overrides (
                subject         TEXT PRIMARY KEY,
                monthly_nanousd {INT} NOT NULL,
                set_by_subject  TEXT NOT NULL,
                set_at_utc      {INT} NOT NULL
            );
            """),

        // 4 — cache overview (Epic G8jMzOz): one row per clip the eviction pass removed, so the admin
        // Cache screen can count "evicted this month". Each row is owned by `created_by_subject` —
        // copied from the evicted clip's audio_cache row, the subject who created it — and is read
        // only through the admin-gated CacheStatsReader. Times are Unix milliseconds (UTC); counting
        // starts when this migration is applied.
        (4, """
            CREATE TABLE cache_evictions (
                id                 {ID},
                cache_key          TEXT NOT NULL,
                created_by_subject TEXT NOT NULL,
                at_utc             {INT} NOT NULL,
                size_bytes         {INT} NOT NULL
            );
            CREATE INDEX ix_cache_evictions_at ON cache_evictions(at_utc);
            CREATE INDEX ix_cache_evictions_created_by_subject ON cache_evictions(created_by_subject);
            """),

        // 5 — stateless runtime (Epic wGiLy2L): the ASP.NET Data Protection key ring, so every copy of the
        // gateway, and the same copy after a restart on a fresh filesystem, reads the dashboard session
        // and sign-in cookies with the same keys. Gateway-owned, like app_meta and the oauth_* tables: no
        // caller owns a key and no route reads this table, so it has no owner column. Each row is one key
        // element's XML, named by its friendly name; times are Unix milliseconds (UTC).
        (5, """
            CREATE TABLE data_protection_keys (
                id            {ID},
                friendly_name TEXT NOT NULL UNIQUE,
                xml           TEXT NOT NULL,
                created_utc   {INT} NOT NULL
            );
            """),
    ];

    /// <summary>
    /// The record of applied migrations, created in the same transaction as the first migration that
    /// needs it, so a database user who may not create tables fails on that numbered migration.
    /// </summary>
    private const string VersionTableDdl = "CREATE TABLE IF NOT EXISTS schema_version (version {INT} NOT NULL, applied_utc TEXT NOT NULL);\n";

    private readonly IDbConnectionFactory _connections;

    public SchemaMigrator(IDbConnectionFactory connections)
    {
        _connections = connections;
    }

    /// <summary>
    /// Applies every pending migration, each in its own transaction. Under the dialect's migration lock
    /// (a PostgreSQL advisory lock), so gateways starting together apply each migration once: the
    /// version is read again inside the lock. A failed migration returns a failure naming its number.
    /// </summary>
    public async Task<Result<int>> MigrateAsync(CancellationToken cancellationToken = default)
    {
        var opened = await _connections.OpenAsync(cancellationToken);
        if (opened.IsFailed)
        {
            return opened.ToResult<int>();
        }

        var dialect = _connections.Dialect;
        await using var connection = opened.Value;
        await dialect.AcquireMigrationLockAsync(connection, cancellationToken);
        try
        {
            var current = await ReadVersionAsync(connection, dialect, cancellationToken);
            foreach (var (version, sql) in Migrations.Where(m => m.Version > current).OrderBy(m => m.Version))
            {
                try
                {
                    await ApplyAsync(connection, version, dialect.RenderDdl(VersionTableDdl + sql), cancellationToken);
                }
                catch (DbException ex)
                {
                    return Result.Fail<int>(new Error($"schema migration {version} failed on {dialect.Name}").CausedBy(ex));
                }

                current = version;
            }

            return Result.Ok(current);
        }
        catch (DbException ex)
        {
            return Result.Fail<int>(new Error($"the schema could not be read on {dialect.Name}").CausedBy(ex));
        }
        finally
        {
            try
            {
                await dialect.ReleaseMigrationLockAsync(connection, CancellationToken.None);
            }
            catch (DbException)
            {
                // Closing the connection releases a session lock anyway.
            }
        }
    }

    private static async Task ApplyAsync(DbConnection connection, int version, string sql, CancellationToken cancellationToken)
    {
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);
        await using (var migrate = connection.CreateCommand())
        {
            migrate.Transaction = transaction;
            migrate.CommandText = sql;
            await migrate.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var record = connection.CreateCommand())
        {
            record.Transaction = transaction;
            record.CommandText = "INSERT INTO schema_version (version, applied_utc) VALUES (@version, @applied);";
            record.AddParameter("@version", (long)version);
            record.AddParameter("@applied", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            await record.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private static async Task<int> ReadVersionAsync(DbConnection connection, ISqlDialect dialect, CancellationToken cancellationToken)
    {
        await using (var tables = connection.CreateCommand())
        {
            tables.CommandText = dialect.ListTablesSql;
            await using var reader = await tables.ExecuteReaderAsync(cancellationToken);
            var exists = false;
            while (await reader.ReadAsync(cancellationToken))
            {
                exists |= reader.GetString(0) == "schema_version";
            }

            if (!exists)
            {
                return 0;
            }
        }

        await using var read = connection.CreateCommand();
        read.CommandText = "SELECT COALESCE(MAX(version), 0) FROM schema_version;";
        var value = await read.ExecuteScalarAsync(cancellationToken);
        return Convert.ToInt32(value, CultureInfo.InvariantCulture);
    }
}
