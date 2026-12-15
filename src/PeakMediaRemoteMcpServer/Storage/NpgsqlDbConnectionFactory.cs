using Npgsql;

namespace PeakMediaRemoteMcpServer.Storage;

/// <summary>
/// Opens pooled connections to the PostgreSQL database named by <c>ConnectionStrings:PeakMedia</c>.
/// With RDS IAM authentication, each new physical connection signs in with the
/// <see cref="RdsIamTokenRefresher"/>'s current token in place of a password. The connection string,
/// its password and the token are never logged: <see cref="Description"/> names only host and database.
/// </summary>
public sealed class NpgsqlDbConnectionFactory : DbConnectionFactory, IAsyncDisposable, IDisposable
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly RdsIamTokenRefresher? _tokens;

    private NpgsqlDbConnectionFactory(NpgsqlDataSource dataSource, NpgsqlConnectionStringBuilder settings, RdsIamTokenRefresher? tokens, StorageFaultSwitch faultSwitch)
        : base(faultSwitch)
    {
        _dataSource = dataSource;
        _tokens = tokens;
        Host = settings.Host ?? "localhost";
        Port = settings.Port;
        Database = settings.Database ?? settings.Username ?? string.Empty;
        Username = settings.Username ?? string.Empty;
    }

    public string Host { get; }

    public int Port { get; }

    public string Database { get; }

    public string Username { get; }

    public override ISqlDialect Dialect => PostgresDialect.Instance;

    public override string Description => $"PostgreSQL database at {Host}/{Database}";

    /// <summary>
    /// Builds the factory. With <paramref name="iam"/> set, the gateway signs in with RDS IAM tokens from
    /// <paramref name="generator"/>, refreshed on <paramref name="clock"/>.
    /// </summary>
    public static NpgsqlDbConnectionFactory Create(
        string connectionString,
        PostgresOptions iam,
        IRdsAuthTokenGenerator generator,
        TimeProvider clock,
        StorageFaultSwitch faultSwitch)
    {
        var builder = new NpgsqlDataSourceBuilder(connectionString);
        var settings = builder.ConnectionStringBuilder;
        RdsIamTokenRefresher? tokens = null;
        if (iam.UseIamAuth)
        {
            tokens = new RdsIamTokenRefresher(
                generator,
                clock,
                iam.Region,
                settings.Host ?? "localhost",
                settings.Port,
                settings.Username ?? string.Empty);
            var refresher = tokens;
            builder.UsePasswordProvider(_ => refresher.Current, (_, _) => ValueTask.FromResult(refresher.Current));
        }

        return new NpgsqlDbConnectionFactory(builder.Build(), settings, tokens, faultSwitch);
    }

    protected override async Task<DbConnection> OpenCoreAsync(CancellationToken cancellationToken)
    {
        return await _dataSource.OpenConnectionAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        _tokens?.Dispose();
        await _dataSource.DisposeAsync();
    }

    public void Dispose()
    {
        _tokens?.Dispose();
        _dataSource.Dispose();
    }
}
