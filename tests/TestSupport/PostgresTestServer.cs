using Npgsql;
using Testcontainers.PostgreSql;

namespace PeakMediaTestSupport;

/// <summary>
/// The throwaway PostgreSQL server for the PostgreSQL suite run: one container per test run
/// (<c>postgres:17-alpine</c>), started on first use, with a fresh, uniquely named database per gateway
/// host. The run is chosen by <see cref="ModeVariable"/>: <c>postgres</c> runs the whole suite on
/// PostgreSQL; unset (or anything else) keeps SQLite. Needs Docker.
/// </summary>
public sealed class PostgresTestServer
{
    public const string ModeVariable = "PEAKMEDIA_TEST_DB";

    private static readonly Lazy<Task<PostgresTestServer>> Shared = new(StartAsync);

    private readonly PostgreSqlContainer _container;

    private PostgresTestServer(PostgreSqlContainer container)
    {
        _container = container;
        Host = container.Hostname;
        Port = container.GetMappedPublicPort(PostgreSqlBuilder.PostgreSqlPort);
    }

    /// <summary>True when this run is the PostgreSQL suite run.</summary>
    public static bool Enabled => string.Equals(Environment.GetEnvironmentVariable(ModeVariable), "postgres", StringComparison.OrdinalIgnoreCase);

    public string Host { get; }

    public int Port { get; }

    /// <summary>The shared server, started on first use.</summary>
    public static Task<PostgresTestServer> GetAsync()
    {
        return Shared.Value;
    }

    /// <summary>A connection string for <paramref name="database"/> as <paramref name="user"/>; no password when <paramref name="password"/> is null.</summary>
    public string ConnectionString(string database, string user = "postgres", string? password = "postgres")
    {
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = Host,
            Port = Port,
            Database = database,
            Username = user,
        };
        if (password is not null)
        {
            builder.Password = password;
        }

        return builder.ConnectionString;
    }

    /// <summary>Creates an empty database and returns its name.</summary>
    public async Task<string> CreateDatabaseAsync()
    {
        var name = $"t_{Guid.NewGuid():N}";
        await using var admin = await OpenAdminAsync("postgres");
        await ExecuteAsync(admin, $"CREATE DATABASE {name};");
        return name;
    }

    /// <summary>
    /// In the PostgreSQL suite run, points a gateway's settings at a fresh database — unless the test
    /// already chose a provider. <paramref name="separator"/> is <c>:</c> for configuration keys and
    /// <c>__</c> for environment variables.
    /// </summary>
    public static async Task ApplyToAsync(IDictionary<string, string?> settings, string separator = ":")
    {
        var providerKey = $"Storage{separator}Database{separator}Provider";
        if (!Enabled || settings.ContainsKey(providerKey))
        {
            return;
        }

        var server = await GetAsync();
        settings[providerKey] = "Postgres";
        settings[$"ConnectionStrings{separator}PeakMedia"] = server.ConnectionString(await server.CreateDatabaseAsync());
    }

    /// <summary>Creates an empty database and returns the admin connection string for it (for synchronous test setup).</summary>
    public static string CreateDatabaseConnectionString()
    {
        var server = GetAsync().GetAwaiter().GetResult();
        return server.ConnectionString(server.CreateDatabaseAsync().GetAwaiter().GetResult());
    }

    /// <summary>
    /// Creates a login role for <paramref name="database"/>. With <paramref name="canCreate"/> it may
    /// create tables in schema <c>public</c>; without it, it may only connect (PostgreSQL 15+ grants no
    /// CREATE on <c>public</c> to ordinary roles).
    /// </summary>
    public async Task CreateRoleAsync(string database, string role, string password, bool canCreate)
    {
        await using (var server = await OpenAdminAsync("postgres"))
        {
            await ExecuteAsync(server, $"CREATE ROLE {role} LOGIN PASSWORD '{password.Replace("'", "''", StringComparison.Ordinal)}';");
            await ExecuteAsync(server, $"GRANT CONNECT ON DATABASE {database} TO {role};");
        }

        await using var db = await OpenAdminAsync(database);
        await ExecuteAsync(db, $"REVOKE CREATE ON SCHEMA public FROM PUBLIC;");
        if (canCreate)
        {
            await ExecuteAsync(db, $"GRANT USAGE, CREATE ON SCHEMA public TO {role};");
        }
    }

    /// <summary>Sets <paramref name="role"/>'s password; new sign-ins need it from now on (open sessions stay signed in).</summary>
    public void SetPassword(string role, string password)
    {
        using var admin = new NpgsqlConnection(ConnectionString("postgres"));
        admin.Open();
        using var command = admin.CreateCommand();
        command.CommandText = $"ALTER ROLE {role} PASSWORD '{password.Replace("'", "''", StringComparison.Ordinal)}';";
        command.ExecuteNonQuery();
    }

    /// <summary>An open superuser connection to <paramref name="database"/>.</summary>
    public async Task<NpgsqlConnection> OpenAdminAsync(string database)
    {
        var connection = new NpgsqlConnection(ConnectionString(database));
        await connection.OpenAsync();
        return connection;
    }

    private static async Task ExecuteAsync(NpgsqlConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<PostgresTestServer> StartAsync()
    {
        var container = new PostgreSqlBuilder("postgres:17-alpine")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithDatabase("postgres")
            .WithCommand("-c", "max_connections=400")
            .Build();
        await container.StartAsync();
        return new PostgresTestServer(container);
    }
}
