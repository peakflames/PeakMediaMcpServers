namespace PeakMediaRemoteMcpServer.Tests.Storage;

public class DatabaseProviderTests
{
    // TOR-10-UkstK0F: Storage:Database:Provider is not set and Storage:DatabasePath is 'data/peakmedia.db';
    // a signed-in caller completes one synthesize_narration call; the SQLite file at 'data/peakmedia.db'
    // (resolved against the content root, next to the binary) holds that call's usage row. Runs in both
    // suite runs: the provider setting is removed, so the PostgreSQL run's default does not apply.
    [Fact]
    public async Task TOR_10_UkstK0F_default_provider_keeps_usage_in_sqlite_file()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "data", "peakmedia.db");
        DeleteDatabaseFiles(path);
        try
        {
            var overrides = new Dictionary<string, string?>
            {
                ["Storage:DatabasePath"] = "data/peakmedia.db",
                ["Storage:Database:Provider"] = null,
            };
            string subject;
            await using (var client = await NarrationClient.StartAsync(overrides: overrides))
            {
                var result = await client.SynthesizeAsync([NarrationClient.Clip(1, "One clip for the default database.")]);
                Assert.False(result.Text.StartsWith("ERROR:", StringComparison.Ordinal), result.Text);
                Assert.IsType<SqliteDbConnectionFactory>(client.Host.Services.GetRequiredService<IDbConnectionFactory>());
                subject = await UsageSeed.SubjectOfAsync(client.Host);
            }

            Assert.True(File.Exists(path));
            await using var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString());
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM usage_log WHERE subject = @subject;";
            command.AddParameter("@subject", subject);
            Assert.Equal(1L, (long)(await command.ExecuteScalarAsync())!);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            DeleteDatabaseFiles(path);
        }
    }

    private static void DeleteDatabaseFiles(string path)
    {
        foreach (var file in new[] { path, path + "-wal", path + "-shm" })
        {
            try
            {
                File.Delete(file);
            }
            catch (IOException)
            {
                // A pooled handle may linger briefly; the next run deletes it first.
            }
        }
    }
}
