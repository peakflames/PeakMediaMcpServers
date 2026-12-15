namespace PeakMediaRemoteMcpServer.Tests;

/// <summary>The SQLite file bootstrap: pinned to the SQLite provider in both suite runs by design.</summary>
public class StorageBootstrapTests
{
    // Convention check: Important Reminders
    [Fact]
    public async Task Fresh_path_creates_database_with_schema_version_table()
    {
        using var directory = new TempDirectory();
        var path = Path.Combine(directory.Path, "nested", "peakmedia.db");
        var resolved = DatabasePathResolver.Resolve(path, directory.Path, new ListLogger());
        var factory = new SqliteDbConnectionFactory(resolved, StorageFaultSwitch.None);

        var migrated = await new SchemaMigrator(factory).MigrateAsync();

        Assert.True(migrated.IsSuccess);
        Assert.True(File.Exists(path));
        var opened = await factory.OpenAsync();
        await using var connection = opened.Value;
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM sqlite_master WHERE type = 'table' AND name = 'schema_version';";
        Assert.Equal("schema_version", await command.ExecuteScalarAsync());
    }

    // Convention check: Important Reminders
    [Fact]
    public void Relative_path_resolves_against_content_root()
    {
        using var directory = new TempDirectory();

        var resolved = DatabasePathResolver.Resolve("data/peakmedia.db", directory.Path, new ListLogger());

        // GetFullPath only evens out separators: Windows keeps the configured "/" after Path.Combine.
        Assert.Equal(Path.Combine(directory.Path, "data", "peakmedia.db"), Path.GetFullPath(resolved));
    }

    // Convention check: Important Reminders
    [Fact]
    public void Unwritable_path_falls_back_to_temp_with_warning()
    {
        var logger = new ListLogger();
        using var directory = new TempDirectory();
        // A directory under a regular file cannot be created on any OS.
        var blocker = directory.File("not-a-directory");
        File.WriteAllText(blocker, string.Empty);

        var resolved = DatabasePathResolver.Resolve(Path.Combine(blocker, "cannot", "peakmedia.db"), directory.Path, logger);

        Assert.Equal(DatabasePathResolver.FallbackPath, resolved);
        Assert.Contains(logger.Entries, e => e.Level == Microsoft.Extensions.Logging.LogLevel.Warning && e.Message.Contains("do not survive a restart", StringComparison.Ordinal));
    }

    // Convention check: Important Reminders
    [Fact]
    public async Task Gateway_host_creates_its_database_at_startup()
    {
        using var directory = new TempDirectory();
        var path = directory.File("gw.db");

        await using var host = await GatewayTestHost.StartAsync(new Dictionary<string, string?>
        {
            ["Storage:DatabasePath"] = path,
            ["Storage:Database:Provider"] = "Sqlite",
        });

        Assert.True(File.Exists(path));
    }
}
