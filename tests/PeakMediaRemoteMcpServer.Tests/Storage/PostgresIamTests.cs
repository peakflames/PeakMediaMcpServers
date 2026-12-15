namespace PeakMediaRemoteMcpServer.Tests.Storage;

/// <summary>
/// RDS IAM sign-in against the test PostgreSQL server. The RDS token generator is the one boundary
/// replaced: <see cref="RecordingTokenGenerator"/> makes each token it hands out the database user's
/// password at that moment, so the server accepts a token until the next one replaces it, or until it
/// is 15 minutes old (<see cref="RecordingTokenGenerator.ExpireAt"/>), whichever comes first. The connection string carries no password and turns pooling
/// off, so every database operation signs in anew with the gateway's current token.
/// </summary>
public class PostgresIamTests
{
    // TOR-10-2fD6FSA: Provider "Postgres", UseIamAuth true, Region "us-east-1"; the connection string names
    // the test server's host, port, database and user with no password; the test generator returns
    // "iam-token-1", which the server accepts as that user's password. A signed-in caller's my_usage does
    // not start with "ERROR:", and the generator was asked for that region, host, port and user.
    [PostgresFact]
    public async Task TOR_10_2fD6FSA_signs_in_with_an_rds_iam_token_in_place_of_a_password()
    {
        var database = await PostgresDatabase.CreateAsync();
        var role = await database.CreateRoleAsync("iam-token-1", canCreate: true);
        var tokens = new RecordingTokenGenerator(database.Server, role, _ => "iam-token-1");

        await using var client = await StartAsync(database, role, tokens);
        var result = await client.MyUsageAsync();

        Assert.False(result.Text.StartsWith("ERROR:", StringComparison.Ordinal), result.Text);
        var call = tokens.Calls[0];
        Assert.Equal("us-east-1", call.Region);
        Assert.Equal(database.Server.Host, call.Host);
        Assert.Equal(database.Server.Port, call.Port);
        Assert.Equal(role, call.User);
    }

    // TOR-10-z3L3Cen: the gateway signs in with tokens from the test generator, each accepted only until
    // the next one (well inside 15 minutes). 20 minutes of gateway time pass; a signed-in caller's my_usage
    // then does not start with "ERROR:", and the generator was called again before 15 minutes had passed.
    [PostgresFact]
    public async Task TOR_10_z3L3Cen_gets_a_new_token_before_the_15_minute_lifetime_ends()
    {
        var database = await PostgresDatabase.CreateAsync();
        var role = await database.CreateRoleAsync("iam-token-0", canCreate: true);
        var tokens = new RecordingTokenGenerator(database.Server, role, n => $"iam-token-{n}");
        await using var client = await StartAsync(database, role, tokens);
        var before = await client.MyUsageAsync();
        Assert.False(before.Text.StartsWith("ERROR:", StringComparison.Ordinal), before.Text);
        var firstToken = tokens.Calls[0].At;

        // 20 minutes pass a minute at a time, so each refresh happens (and is recorded) at its own time;
        // the server stops accepting the latest token once it is 15 minutes old.
        for (var minute = 0; minute < 20; minute++)
        {
            client.Clock.Advance(TimeSpan.FromMinutes(1));
            tokens.ExpireAt(client.Clock.GetUtcNow(), TimeSpan.FromMinutes(15));
        }

        var result = await client.MyUsageAsync();

        Assert.False(result.Text.StartsWith("ERROR:", StringComparison.Ordinal), result.Text);
        Assert.True(tokens.Calls.Count >= 2, $"the generator was called {tokens.Calls.Count} time(s)");
        Assert.True(tokens.Calls[1].At - firstToken < TimeSpan.FromMinutes(15), $"second token after {tokens.Calls[1].At - firstToken}");
    }

    private static async Task<NarrationClient> StartAsync(PostgresDatabase database, string role, RecordingTokenGenerator tokens)
    {
        var settings = database.Settings(database.Server.ConnectionString(database.Name, role, password: null) + ";Pooling=false");
        settings["Storage:Database:Postgres:UseIamAuth"] = "true";
        settings["Storage:Database:Postgres:Region"] = "us-east-1";
        return await NarrationClient.StartAsync(
            overrides: settings,
            configureServices: services => services.AddSingleton<IRdsAuthTokenGenerator>(sp =>
            {
                tokens.Clock = sp.GetRequiredService<TimeProvider>();
                return tokens;
            }));
    }

    /// <summary>The test RDS token generator: records each call at gateway time and makes its token the role's password.</summary>
    private sealed class RecordingTokenGenerator(PostgresTestServer server, string role, Func<int, string> tokenFor) : IRdsAuthTokenGenerator
    {
        private readonly List<TokenCall> _calls = [];

        public TimeProvider Clock { get; set; } = TimeProvider.System;

        public IReadOnlyList<TokenCall> Calls
        {
            get
            {
                lock (_calls)
                {
                    return [.. _calls];
                }
            }
        }

        /// <summary>Makes the server refuse the latest token once it is <paramref name="lifetime"/> old at <paramref name="now"/>.</summary>
        public void ExpireAt(DateTimeOffset now, TimeSpan lifetime)
        {
            lock (_calls)
            {
                if (_calls.Count > 0 && now - _calls[^1].At >= lifetime)
                {
                    server.SetPassword(role, $"expired-{Guid.NewGuid():N}");
                }
            }
        }

        public string Generate(string region, string host, int port, string user)
        {
            lock (_calls)
            {
                var token = tokenFor(_calls.Count + 1);
                server.SetPassword(role, token);
                _calls.Add(new TokenCall(region, host, port, user, Clock.GetUtcNow()));
                return token;
            }
        }
    }

    private sealed record TokenCall(string Region, string Host, int Port, string User, DateTimeOffset At);
}
