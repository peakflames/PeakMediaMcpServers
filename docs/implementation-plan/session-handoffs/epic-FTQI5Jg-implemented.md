# Epic FTQI5Jg — PostgreSQL database — Implemented

**Implemented:** 2026-12-15
**Branch:** `feature/epic-FTQI5Jg-postgresql-database`
**By:** ebakkum

## What Was Built

PostgreSQL is a second database provider for the gateway: `Storage:Database:Provider=Postgres` keeps every
table in the database named by `ConnectionStrings:PeakMedia` and writes no database file; SQLite stays the
default and existing SQLite files migrate unchanged. Every store moved behind `IDbConnectionFactory` with
portable SQL and a small `ISqlDialect` seam; on PostgreSQL, migrations run under an advisory lock, an
unreachable database or a failed migration stops startup (exit 1), and the gateway can sign in with an AWS RDS
IAM token it refreshes every 10 minutes. The whole gateway suite now also runs on a throwaway PostgreSQL
container (`build.py test-postgres`).

## Deferrals

Count: 0

None

## Key Files

| File | Role |
|---|---|
| `src/PeakMediaRemoteMcpServer/Storage/IDbConnectionFactory.cs` | `IDbConnectionFactory` + `DbConnectionFactory` base (test fault switch, `DbException` → failed result) |
| `src/PeakMediaRemoteMcpServer/Storage/SqliteDbConnectionFactory.cs` | SQLite factory (renamed from `SqliteConnectionFactory`; WAL + foreign keys) |
| `src/PeakMediaRemoteMcpServer/Storage/NpgsqlDbConnectionFactory.cs` | Pooled `NpgsqlDataSource`; IAM password provider; loggable host/database description |
| `src/PeakMediaRemoteMcpServer/Storage/ISqlDialect.cs` | `{INT}`/`{ID}` DDL rendering, `pg_advisory_lock` migration lock, table/column introspection |
| `src/PeakMediaRemoteMcpServer/Storage/RdsIamTokenProvider.cs` | `IRdsAuthTokenGenerator` (AWS), `FixedRdsAuthTokenGenerator` (test switch `PEAKMEDIA_TEST_RDS_TOKEN`, ignored in Production), `RdsIamTokenRefresher` |
| `src/PeakMediaRemoteMcpServer/Storage/SchemaMigrator.cs` | One migration list for both databases, under the dialect lock; failures name the migration |
| `src/PeakMediaRemoteMcpServer/Storage/StorageOptions.cs` | `Storage:Database:Provider`, `:Postgres:UseIamAuth`, `:Postgres:Region`; provider parsing |
| `src/PeakMediaRemoteMcpServer/Storage/StorageStartupException.cs`, `DbCommandExtensions.cs` | Startup refusal; provider-neutral `AddParameter` |
| `src/PeakMediaRemoteMcpServer/Program.cs` | Provider selection, `PrepareStorage` refusals, `Main` exit 1 on `StorageStartupException` |
| `src/PeakMediaRemoteMcpServer/Configuration/GatewayStartupValidator.cs` | Unknown provider, missing `ConnectionStrings__PeakMedia`, IAM without region |
| `src/PeakMediaRemoteMcpServer/Broker/Storage/*.cs`, `Usage/UsageStore.cs`, `Usage/QuotaStore.cs`, `Cache/*.cs` | Portable SQL rewrite |
| `tests/TestSupport/PostgresTestServer.cs` | Throwaway `postgres:17-alpine` container (Testcontainers), fresh database per host, roles |
| `tests/PeakMediaRemoteMcpServer.Tests/Storage/*` | TOR-10 tests, `PostgresFactAttribute`, `PostgresDatabase` helper |
| `tests/PeakMediaRemoteMcpServer.Tests/GatewayStartupRefusalTests.cs`, `SecretsInLogTests.cs` | TOR-10 refusal and secrets tests |
| `tests/PeakMediaRemoteMcpServer.Tests/GatewayTestHost.cs`, `GatewayProcess.cs`, `E2E/DashboardHost.cs`, `Usage/UsageSeed.cs`, `Usage/SchemaTests.cs`, `Usage/RestartPersistenceTests.cs` | Ported to the seam; PostgreSQL suite run support |
| `tests/manual/TOR-10-kcURh2X.md` | Operator checklist for the real AWS RDS IAM round trip |
| `build.py` | `test-postgres` command (fails when a `[PostgresFact]` test is skipped) |
| `docs/architecture.md`, `CONTRIBUTING.md`, `CLAUDE.md`, `CHANGELOG.md` | Provider, IAM, migration lock, PostgreSQL suite run, Docker prerequisite |

## Spec Deviations

| TOR ID | As-Written | As-Implemented | Reason |
|---|---|---|---|

None.

## Key Decisions

- **`schema_version` is created inside the first migration's transaction**, not before it, so a database
  user without CREATE fails on "Schema migration 1 failed on PostgreSQL" (TOR-10-AvgPOKq names the migration).
  The rendered SQLite DDL is identical to the shipped DDL, so existing SQLite files are untouched.
- **The migration and unreachable-database refusals are PostgreSQL-only.** SQLite keeps its previous behavior
  (log the error and start).
- **IAM tokens reach Npgsql through `UsePasswordProvider`**: each new physical connection signs in with the
  refresher's current token; open pooled connections stay signed in (RDS checks the token only at login).
  A failed refresh logs an Error with the exception type only and keeps the previous token.
- **TOR-10-DGZtbRA runs process-level** through the test-only `PEAKMEDIA_TEST_RDS_TOKEN` switch (ignored in
  Production, value never logged), the plan's stated alternative, so stderr and `logs/` are the real sinks.
- **TOR-10-z3L3Cen models the 15-minute validity on the test server**: each generated token becomes the role's
  password, and the test makes the server refuse the latest token once it is 15 minutes old; the gateway clock
  advances a minute at a time (FakeTimeProvider fires a single large advance at its end time). The IAM tests
  turn pooling off so every operation is a new sign-in. A mutation check (refresh interval 30 min) made the
  test fail.
- **PostgreSQL suite run:** `GatewayTestHost`, `GatewayProcess` and `DashboardHost` take a fresh database per
  host unless the test chose a provider. Tests about the SQLite file pin `Sqlite` (`StorageBootstrapTests`,
  TOR-05-ryNGNXA, TOR-10-UkstK0F); `RestartPersistenceTests` shares one database across its two starts.
- No `appsettings.json` change: provider defaults live in code, so "Provider is not set" is literal.

## TOR Coverage (self-assessment)

Implementer's own assessment; `/peak-workflow:wrapup-epic` re-verifies independently.

| TOR ID | Verdict | Test | Implementation |
|---|---|---|---|
| TOR-10-UkstK0F | PASS | `Storage/DatabaseProviderTests.cs:10` | `Program.cs` `AddStorage` (default `SqliteDbConnectionFactory`) |
| TOR-10-ldqTcoX | PASS | `Storage/PostgresDataTests.cs:13` | `NpgsqlDbConnectionFactory.cs`, `Program.cs` `AddStorage` |
| TOR-10-aS1F4BS | PASS | `Storage/PostgresDataTests.cs:38` | `Broker/Storage/*.cs` on `IDbConnectionFactory` |
| TOR-10-1rEKrTK | PASS | `GatewayStartupRefusalTests.cs:56` | `GatewayStartupValidator.cs:38` |
| TOR-10-pwbTDd3 | PASS | `GatewayStartupRefusalTests.cs:76` | `GatewayStartupValidator.cs:100` |
| TOR-10-wpsmfCh | PASS | `Storage/PostgresMigrationTests.cs:11` | `SchemaMigrator.cs` |
| TOR-10-Ft2BC17 | PASS | `Storage/PostgresMigrationTests.cs:34` | `ISqlDialect.cs:94` (`pg_advisory_lock`), `SchemaMigrator.cs` |
| TOR-10-AvgPOKq | PASS | `Storage/PostgresMigrationTests.cs:67` | `Program.cs:242`, `SchemaMigrator.cs` |
| TOR-10-Js32034 | PASS | `GatewayStartupRefusalTests.cs:92` | `Program.cs:231` |
| TOR-10-2fD6FSA | PASS | `Storage/PostgresIamTests.cs:17` | `NpgsqlDbConnectionFactory.cs:63` |
| TOR-10-z3L3Cen | PASS | `Storage/PostgresIamTests.cs:38` | `RdsIamTokenProvider.cs:81` |
| TOR-10-kcURh2X | PASS (operator-observed pending) | `tests/manual/TOR-10-kcURh2X.md` | `AwsRdsAuthTokenGenerator` in `RdsIamTokenProvider.cs` |
| TOR-10-3VuUPA8 | PASS | `SecretsInLogTests.cs:49` | `NpgsqlDbConnectionFactory.Description`; Npgsql logging not wired |
| TOR-10-DGZtbRA | PASS | `SecretsInLogTests.cs:73` | `RdsIamTokenRefresher` (token never logged) |
| TOR-10-R6FLRlp | PASS | `Storage/PostgresDataTests.cs:57` | `UsageStore.RecordAsync` (no text column) |

Test paths are under `tests/PeakMediaRemoteMcpServer.Tests/`; implementation paths under `src/PeakMediaRemoteMcpServer/`.

## Verification Results (self-assessment)

| Gate | Result |
|---|---|
| Lint (`dotnet format --verify-no-changes`) | PASS |
| Build (`build.py build`) | PASS |
| Tests, SQLite (`build.py test`) | PASS — 210 passed; 10 `[PostgresFact]` + 1 live test skipped by design |
| Tests, PostgreSQL (`build.py test-postgres`) | PASS — 199 passed, 0 failed; only the live OpenRouter test skipped |
| Live upstream (`build.py test-live`) | CANNOT VERIFY — no OpenRouter key on this machine (no `.env`, no `PEAK_MEDIA_LIVE_OPENROUTER_API_KEY`); no upstream code changed in this epic |
| Smoke (`build.py smoke`) | PASS (run with a non-secret dummy `OpenRouter__ApiKey`; listing tools makes no OpenRouter call) |
| `/version` | PASS — `{"name":"PeakMediaRemoteMcpServer","version":"0.1.0"}` |
| Stdio `--version` | PASS — `PeakMediaMcpServer v0.1.0`, exit 0 |
| Manual: gateway on local PostgreSQL 18 | PASS — `build.py smoke` with `Provider=Postgres`: migrations 1–4 and all 12 tables created, 1 user and 1 client registration stored, password absent from output and logs |

Earlier runs in this session had one flaky E2E failure each (TOR-08-leBAXoJ on SQLite, TOR-09-upSE1xN on
PostgreSQL), both passing on rerun (3/3) and in the final full runs; both are timing races in the browser
tests, not storage behavior.
