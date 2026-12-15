namespace PeakMediaRemoteMcpServer.Storage;

/// <summary>Opens connections to the gateway's SQLite database (WAL mode, foreign keys on) — the default provider.</summary>
public sealed class SqliteDbConnectionFactory : DbConnectionFactory
{
    private readonly string _connectionString;

    public SqliteDbConnectionFactory(string databasePath, StorageFaultSwitch faultSwitch)
        : base(faultSwitch)
    {
        DatabasePath = databasePath;
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Shared,
        }.ToString();
    }

    public string DatabasePath { get; }

    public override ISqlDialect Dialect => SqliteDialect.Instance;

    public override string Description => $"SQLite database {DatabasePath}";

    protected override async Task<DbConnection> OpenCoreAsync(CancellationToken cancellationToken)
    {
        var connection = new SqliteConnection(_connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            await using var pragma = connection.CreateCommand();
            pragma.CommandText = "PRAGMA journal_mode=WAL; PRAGMA foreign_keys=ON;";
            await pragma.ExecuteNonQueryAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
