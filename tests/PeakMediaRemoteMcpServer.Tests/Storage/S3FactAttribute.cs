namespace PeakMediaRemoteMcpServer.Tests.Storage;

/// <summary>
/// A fact that needs the throwaway S3-compatible server (<see cref="S3TestServer"/>). It runs in the
/// PostgreSQL suite run (<c>PEAKMEDIA_TEST_DB=postgres</c>, through <c>build.py test-postgres</c>, which
/// starts Docker containers and fails when one is skipped); otherwise the runner reports it as Skipped.
/// </summary>
public sealed class S3FactAttribute : FactAttribute
{
    public S3FactAttribute()
    {
        if (!PostgresTestServer.Enabled)
        {
            Skip = "Runs in the PostgreSQL suite with the S3 test server: set PEAKMEDIA_TEST_DB=postgres (needs Docker)";
        }
    }
}
