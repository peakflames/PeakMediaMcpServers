namespace PeakMediaRemoteMcpServer.Tests;

[Collection("GatewayProcess")]
public class GatewayStartupLogTests
{
    // TOR-01-0wIkgxQ: the first stderr record is the startup line, and so is the first record of the
    // day's log file under logs/.
    [Fact]
    public async Task First_record_on_stderr_and_in_log_file_is_startup_line()
    {
        using var data = new TempDirectory();
        var port = FreePort.Next();
        using var process = GatewayProcess.Start(GatewayProcess.ValidEnvironment(port, data));
        using var client = GatewayProcess.ClientFor(port);
        await GatewayProcess.WaitUntilReadyAsync(process, client);

        var firstStderr = process.StderrLines.First(line => line.Length > 0);
        Assert.Matches(LogPatterns.GatewayStartup, firstStderr);

        var logFile = Path.Combine(
            RepoPaths.LogDirectory(GatewayProcess.Project),
            $"PeakMediaRemoteMcpServer_{DateTime.UtcNow:yyyyMMdd}.log");
        await process.StopAsync();
        var firstFileRecord = ReadLinesShared(logFile).First(line => line.Length > 0);
        Assert.Matches(LogPatterns.GatewayStartup, firstFileRecord);
    }

    internal static List<string> ReadLinesShared(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        var lines = new List<string>();
        while (reader.ReadLine() is { } line)
        {
            lines.Add(line);
        }

        return lines;
    }
}

[Collection("GatewayProcess")]
public class GatewayLogFormatTests
{
    // TOR-01-VoM1MJ7: after GET /version, every stderr record matches the plain-text format.
    [Fact]
    public async Task Every_stderr_record_matches_format()
    {
        using var data = new TempDirectory();
        var port = FreePort.Next();
        using var process = GatewayProcess.Start(GatewayProcess.ValidEnvironment(port, data));
        using var client = GatewayProcess.ClientFor(port);
        await GatewayProcess.WaitUntilReadyAsync(process, client);

        using var response = await client.GetAsync("/version");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await process.StopAsync();

        var records = process.StderrLines.Where(line => line.Length > 0).ToList();
        Assert.NotEmpty(records);
        Assert.All(records, record => Assert.Matches(LogPatterns.Record, record));
    }
}

[Collection("GatewayProcess")]
public class GatewayLogFileTests
{
    // Cites TOR-01-hKj2s2e: with Logging:File:Enabled not set (scrubbed from the environment, absent from the test's
    // settings; appsettings.json keeps it true), GET /version → a file under logs/ next to the binary is named with
    // the UTC date and holds the startup record. The run's actual UTC date stands in for the Given's 2026-11-12: a
    // child process's clock cannot be set. Run in UTC+14 so the local date differs from the UTC date for most of the
    // day. Windows ignores TZ, so there the process runs in the machine's own zone and the check uses that zone instead.
    [Fact]
    public async Task Daily_file_named_with_utc_date_contains_startup_line()
    {
        using var data = new TempDirectory();
        var port = FreePort.Next();
        var environment = GatewayProcess.ValidEnvironment(port, data);
        environment["TZ"] = "Pacific/Kiritimati";
        var zone = OperatingSystem.IsWindows() ? TimeZoneInfo.Local : TimeZoneInfo.FindSystemTimeZoneById("Pacific/Kiritimati");
        var started = DateTime.UtcNow;
        var utcOffset = zone.GetUtcOffset(started);
        var offset = (utcOffset < TimeSpan.Zero ? "-" : "+") + utcOffset.ToString(@"hh\:mm", CultureInfo.InvariantCulture);

        using var process = GatewayProcess.Start(environment);
        using var client = GatewayProcess.ClientFor(port);
        await GatewayProcess.WaitUntilReadyAsync(process, client);
        using var response = await client.GetAsync("/version");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await process.StopAsync();

        // The startup line on stderr carries the zone's offset (+14:00 for Kiritimati), proving the zone the process ran in.
        Assert.Contains($"{offset} [INF] PeakMediaRemoteMcpServer v", process.StderrLines.First(line => line.Length > 0));

        var utcDate = started.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        var logDirectory = RepoPaths.LogDirectory(GatewayProcess.Project);
        var file = Directory.GetFiles(logDirectory).SingleOrDefault(f => Path.GetFileName(f).Contains(utcDate, StringComparison.Ordinal));
        Assert.NotNull(file);
        Assert.Contains(GatewayStartupLogTests.ReadLinesShared(file), line => LogPatterns.GatewayStartup.IsMatch(line) && line.Contains(offset, StringComparison.Ordinal));

        var localDate = TimeZoneInfo.ConvertTimeFromUtc(started, zone).ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        if (localDate != utcDate)
        {
            var localNamed = Path.Combine(logDirectory, $"PeakMediaRemoteMcpServer_{localDate}.log");
            Assert.False(
                File.Exists(localNamed) && File.GetLastWriteTimeUtc(localNamed) >= started,
                $"this run wrote a file named with the local ({offset}) date: {localNamed}");
        }
    }

    // TOR-12-9KjRa1v: Logging:File:Enabled is false; the gateway is started and GET /version is sent → no file
    // exists under the logs/ directory next to the gateway binary, and standard error holds the startup record.
    // The gateway runs from a fresh copy of its build output, so logs/ next to that binary starts out absent.
    [Fact]
    public async Task TOR_12_9KjRa1v_no_log_file_when_file_log_disabled()
    {
        using var data = new TempDirectory();
        using var bin = new TempDirectory();
        ServerProcess.CopyBuildOutput(GatewayProcess.Project, bin.Path);
        var port = FreePort.Next();
        var environment = GatewayProcess.ValidEnvironment(port, data);
        environment["Logging__File__Enabled"] = "false";

        using var process = ServerProcess.StartFromDirectory(bin.Path, $"{GatewayProcess.Project}.dll", [], environment);
        using var client = GatewayProcess.ClientFor(port);
        await GatewayProcess.WaitUntilReadyAsync(process, client);
        using var response = await client.GetAsync("/version");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        await process.StopAsync();

        var logDirectory = Path.Combine(bin.Path, "logs");
        Assert.False(
            Directory.Exists(logDirectory) && Directory.EnumerateFileSystemEntries(logDirectory, "*", SearchOption.AllDirectories).Any(),
            $"the gateway wrote under {logDirectory}");
        Assert.Contains(process.StderrLines, line => LogPatterns.GatewayStartup.IsMatch(line));
    }
}

[Collection("GatewayProcess")]
public class GatewayStdoutTests
{
    // TOR-01-9QIaBsB: after GET /version and an unauthenticated GET /mcp, stdout is empty and stderr
    // holds the startup record.
    [Fact]
    public async Task Stdout_is_empty_after_version_and_unauthenticated_mcp()
    {
        using var data = new TempDirectory();
        var port = FreePort.Next();
        using var process = GatewayProcess.Start(GatewayProcess.ValidEnvironment(port, data));
        using var client = GatewayProcess.ClientFor(port);
        await GatewayProcess.WaitUntilReadyAsync(process, client);

        using var version = await client.GetAsync("/version");
        Assert.Equal(HttpStatusCode.OK, version.StatusCode);
        using var mcp = await client.GetAsync("/mcp");
        Assert.Equal(HttpStatusCode.Unauthorized, mcp.StatusCode);
        await process.StopAsync();

        Assert.Empty(process.StdoutLines);
        Assert.Contains(process.StderrLines, line => LogPatterns.GatewayStartup.IsMatch(line));
    }
}
