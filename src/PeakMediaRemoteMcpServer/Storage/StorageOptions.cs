namespace PeakMediaRemoteMcpServer.Storage;

/// <summary>The <c>Storage</c> section.</summary>
public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    /// <summary>
    /// SQLite file path; relative paths resolve against the content root (next to the binary). On
    /// PostgreSQL no database file is created; its directory still holds the default audio directory.
    /// </summary>
    public string DatabasePath { get; set; } = "data/peakmedia.db";

    /// <summary>
    /// Directory holding the cached WAV files. Empty means <c>audio/</c> beside the resolved database
    /// file; relative paths resolve against the content root.
    /// </summary>
    public string AudioDirectory { get; set; } = string.Empty;

    /// <summary>
    /// Upper bound of the audio cache in GiB (2^30 bytes). The eviction service removes
    /// least-recently-used clips until the cache fits. Must be greater than 0. Default 10.
    /// </summary>
    public double CacheMaxGb { get; set; } = 10;

    /// <summary>Minutes between eviction passes. Default 10.</summary>
    public int EvictionIntervalMinutes { get; set; } = 10;

    /// <summary>The <c>Storage:Database</c> section: which database holds the gateway's tables.</summary>
    public DatabaseOptions Database { get; set; } = new();
}

/// <summary>The <c>Storage:Database</c> section.</summary>
public sealed class DatabaseOptions
{
    /// <summary><c>Sqlite</c> (default) or <c>Postgres</c>, case-insensitive.</summary>
    public string Provider { get; set; } = string.Empty;

    /// <summary>The <c>Storage:Database:Postgres</c> section.</summary>
    public PostgresOptions Postgres { get; set; } = new();
}

/// <summary>
/// The <c>Storage:Database:Postgres</c> section. The connection string itself (host, port, database,
/// user and — without IAM — the password) comes only from <c>ConnectionStrings:PeakMedia</c>.
/// </summary>
public sealed class PostgresOptions
{
    /// <summary>Sign in with an AWS RDS IAM token, signed by the gateway's own AWS identity, in place of a password.</summary>
    public bool UseIamAuth { get; set; }

    /// <summary>The AWS region the RDS instance runs in (e.g. <c>us-east-1</c>); required with <see cref="UseIamAuth"/>.</summary>
    public string Region { get; set; } = string.Empty;
}

/// <summary>The database providers <c>Storage:Database:Provider</c> accepts.</summary>
public enum DatabaseProvider
{
    Sqlite,
    Postgres,
}

public static class DatabaseProviders
{
    /// <summary>The connection-string name read from <c>ConnectionStrings:PeakMedia</c> (env <c>ConnectionStrings__PeakMedia</c>).</summary>
    public const string ConnectionStringName = "PeakMedia";

    /// <summary>
    /// Parses the setting: empty means SQLite; only the provider names match, ignoring case; anything else
    /// (a number such as <c>1</c> included) is null.
    /// </summary>
    public static DatabaseProvider? Parse(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return DatabaseProvider.Sqlite;
        }

        var name = value.Trim();
        foreach (var provider in Enum.GetValues<DatabaseProvider>())
        {
            if (string.Equals(provider.ToString(), name, StringComparison.OrdinalIgnoreCase))
            {
                return provider;
            }
        }

        return null;
    }
}
