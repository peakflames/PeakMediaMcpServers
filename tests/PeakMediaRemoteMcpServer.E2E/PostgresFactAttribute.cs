namespace PeakMediaRemoteMcpServer.E2E;

/// <summary>
/// A browser fact that needs the throwaway PostgreSQL server (two gateway copies sharing one database).
/// It runs only in the PostgreSQL suite run (<c>PEAKMEDIA_TEST_DB=postgres</c>, through
/// <c>build.py test-postgres</c>, which fails when one is skipped); otherwise the runner reports it as Skipped.
/// </summary>
public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (!PostgresTestServer.Enabled)
        {
            Skip = "Runs in the PostgreSQL suite: set PEAKMEDIA_TEST_DB=postgres (needs Docker)";
        }
    }
}
