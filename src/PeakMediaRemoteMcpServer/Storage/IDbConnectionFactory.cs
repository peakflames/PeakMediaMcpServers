namespace PeakMediaRemoteMcpServer.Storage;

/// <summary>
/// Opens connections to the gateway's database, whichever provider <c>Storage:Database:Provider</c>
/// names. Every store reads and writes through this seam with portable SQL (<c>@name</c> parameters);
/// what really differs between the databases lives in <see cref="Dialect"/>.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>The provider's SQL differences (identity DDL, migration lock, schema introspection).</summary>
    ISqlDialect Dialect { get; }

    /// <summary>Where the data lives, safe to log: the provider and file or host/database — never a password or token.</summary>
    string Description { get; }

    /// <summary>The test fault switch the factory honors on every open.</summary>
    StorageFaultSwitch FaultSwitch { get; }

    Task<Result<DbConnection>> OpenAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// The shared part of both factories: honors the test fault switch, then opens through the provider and
/// turns a database error into a failed result.
/// </summary>
public abstract class DbConnectionFactory : IDbConnectionFactory
{
    protected DbConnectionFactory(StorageFaultSwitch faultSwitch)
    {
        FaultSwitch = faultSwitch;
    }

    public abstract ISqlDialect Dialect { get; }

    public abstract string Description { get; }

    /// <summary>
    /// The test fault switch. Set once from the environment at startup; in-process end-to-end tests
    /// replace it (internal, never reachable from a request) to clear a fault while the page is open.
    /// </summary>
    public StorageFaultSwitch FaultSwitch { get; internal set; }

    public async Task<Result<DbConnection>> OpenAsync(CancellationToken cancellationToken = default)
    {
        var faultSwitch = FaultSwitch;
        if (faultSwitch.Delay > TimeSpan.Zero)
        {
            // Honors cancellation, so a dashboard load the person cancels stops waiting at once.
            await Task.Delay(faultSwitch.Delay, cancellationToken);
        }

        if (faultSwitch.Fail)
        {
            return Result.Fail<DbConnection>("storage is unavailable (test fault switch)");
        }

        try
        {
            return Result.Ok(await OpenCoreAsync(cancellationToken));
        }
        catch (DbException ex)
        {
            return Result.Fail<DbConnection>(new Error("storage could not be opened").CausedBy(ex));
        }
        catch (Exception ex) when (ex is TimeoutException or System.Net.Sockets.SocketException or IOException or InvalidOperationException)
        {
            return Result.Fail<DbConnection>(new Error("storage could not be opened").CausedBy(ex));
        }
    }

    /// <summary>Opens and prepares one connection; throws <see cref="DbException"/> on failure.</summary>
    protected abstract Task<DbConnection> OpenCoreAsync(CancellationToken cancellationToken);
}
