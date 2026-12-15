namespace PeakMediaRemoteMcpServer.Tests.Storage;

/// <summary>
/// One fresh database on the throwaway PostgreSQL server for one test, with the settings that point a
/// gateway at it and an admin view of its tables for the requirement's "the database should hold" checks.
/// </summary>
internal sealed class PostgresDatabase
{
    private PostgresDatabase(PostgresTestServer server, string name)
    {
        Server = server;
        Name = name;
    }

    public PostgresTestServer Server { get; }

    public string Name { get; }

    /// <summary>The superuser connection string (carries the test server's password).</summary>
    public string ConnectionString => Server.ConnectionString(Name);

    public static async Task<PostgresDatabase> CreateAsync()
    {
        var server = await PostgresTestServer.GetAsync();
        return new PostgresDatabase(server, await server.CreateDatabaseAsync());
    }

    /// <summary>In-process gateway settings that select PostgreSQL with <paramref name="connectionString"/> (default: the superuser's).</summary>
    public Dictionary<string, string?> Settings(string? connectionString = null)
    {
        return new Dictionary<string, string?>
        {
            ["Storage:Database:Provider"] = "Postgres",
            ["ConnectionStrings:PeakMedia"] = connectionString ?? ConnectionString,
        };
    }

    /// <summary>A role unique to this test, with <paramref name="password"/>; see <see cref="PostgresTestServer.CreateRoleAsync"/>.</summary>
    public async Task<string> CreateRoleAsync(string password, bool canCreate)
    {
        var role = $"r_{Guid.NewGuid():N}"[..20];
        await Server.CreateRoleAsync(Name, role, password, canCreate);
        return role;
    }

    public async Task<long> CountAsync(string sql, params (string Name, object Value)[] parameters)
    {
        await using var connection = await Server.OpenAdminAsync(Name);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
        {
            command.AddParameter(name, value);
        }

        return Convert.ToInt64(await command.ExecuteScalarAsync(), CultureInfo.InvariantCulture);
    }

    /// <summary>The gateway's tables, through the PostgreSQL dialect's introspection.</summary>
    public async Task<IReadOnlyList<string>> TablesAsync()
    {
        await using var connection = await Server.OpenAdminAsync(Name);
        await using var command = connection.CreateCommand();
        command.CommandText = PostgresDialect.Instance.ListTablesSql;
        var tables = new List<string>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tables.Add(reader.GetString(0));
        }

        return tables;
    }

    /// <summary>Every row of every table, each row as its PostgreSQL text form, in a stable order.</summary>
    public async Task<IReadOnlyDictionary<string, IReadOnlyList<string>>> SnapshotAsync()
    {
        var snapshot = new Dictionary<string, IReadOnlyList<string>>();
        foreach (var table in await TablesAsync())
        {
            await using var connection = await Server.OpenAdminAsync(Name);
            await using var command = connection.CreateCommand();
            command.CommandText = $"SELECT r::text FROM \"{table}\" AS r ORDER BY 1;";
            var rows = new List<string>();
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                rows.Add(reader.GetString(0));
            }

            snapshot[table] = rows;
        }

        return snapshot;
    }
}
