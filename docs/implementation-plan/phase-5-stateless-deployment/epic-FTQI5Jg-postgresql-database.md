# Epic FTQI5Jg: PostgreSQL database

**Phase:** 5 — Stateless deployment
**Status:** Complete — 2026-12-15
**Dependencies:** —
**Planned by:** ebakkum
**Planned:** 2026-12-11
**Plan branch:** docs/stateless-platform-deploy

---

## Description

The first step of vision goal G9 and ConOps Scenario 9: an operator can point the gateway at a PostgreSQL database instead of the SQLite file, so the container keeps no data on its own disk. SQLite stays the default and an existing single-host gateway changes nothing. On PostgreSQL the gateway signs in either with a password in `ConnectionStrings:PeakMedia` or with an AWS RDS IAM token it signs with the AWS identity it runs under and refreshes before the token's 15-minute lifetime ends, so no database password needs to exist anywhere.

Every store keeps raw ADO.NET; the work is one connection-factory interface with a SQLite and an Npgsql implementation, a small SQL dialect seam for what really differs (identity DDL, the advisory lock, schema introspection in tests), and a rewrite of every query into SQL both databases accept (see CLAUDE.md → Important Reminders). Migrations keep one version list with per-dialect DDL; on PostgreSQL they run under a database lock so two gateways starting together migrate once, and a failed migration stops startup instead of only logging.

The whole existing suite must pass on both databases: the default run stays on SQLite, and the same suite runs with `PEAKMEDIA_TEST_DB=postgres` against a throwaway PostgreSQL container (Testcontainers). That second run is what proves every earlier requirement still holds on PostgreSQL. The RDS IAM token generator is faked in most tests; `TOR-10-6HqSl4M` checks the real AWS SDK signer offline, against a test AWS identity and a wire-protocol stub server (amended at wrapup, CR-OsbDCiT: replaces the operator-observed real-AWS round trip TOR-10-kcURh2X).

## Requirements Anchors

> The TOR requirement IDs listed below are the acceptance criteria and verification baseline for
> this epic. Each ID maps to a Gherkin scenario in the referenced feature file, which is the only
> place its title and text live.
> `/peak-workflow:start-epic` reads each TOR's Given/When/Then to drive implementation and tests.
> `/peak-workflow:wrapup-epic` independently verifies each TOR's Given/When/Then is satisfied.

| TOR ID | Feature File |
|--------|--------------|
| TOR-10-UkstK0F | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-ldqTcoX | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-aS1F4BS | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-1rEKrTK | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-pwbTDd3 | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-wpsmfCh | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-Ft2BC17 | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-AvgPOKq | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-Js32034 | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-2fD6FSA | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-z3L3Cen | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-6HqSl4M | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-3VuUPA8 | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-DGZtbRA | `docs/requirements/10-postgresql-database.feature.md` |
| TOR-10-R6FLRlp | `docs/requirements/10-postgresql-database.feature.md` |

## Key Components

### Backend
- `src/PeakMediaRemoteMcpServer/Storage/StorageOptions.cs` — `Storage:Database:Provider` (`Sqlite` default | `Postgres`), `Storage:Database:Postgres:UseIamAuth`, `:Region`; `Storage:DatabasePath` stays the SQLite path. Secret-bearing options stay `sealed class`.
- `src/PeakMediaRemoteMcpServer/Storage/SqliteConnectionFactory.cs` → an `IDbConnectionFactory` returning `Result<DbConnection>`, with `SqliteDbConnectionFactory` (keeps the WAL and foreign-key pragmas) and `NpgsqlDbConnectionFactory` (one pooled `NpgsqlDataSource`; with IAM on, a periodic password provider backed by `AWSSDK.RDS`'s token generator behind an injectable interface and the injected clock). `StorageFaultSwitch` moves to the shared base.
- New `src/PeakMediaRemoteMcpServer/Storage/ISqlDialect.cs` + SQLite / PostgreSQL implementations — identity DDL, advisory lock, schema introspection only.
- `src/PeakMediaRemoteMcpServer/Storage/SchemaMigrator.cs` — one version list, per-dialect DDL; PostgreSQL migrates under `pg_advisory_lock`; a failed migration on PostgreSQL ends startup with an Error record naming the migration and the next action.
- Portable SQL rewrite (`@name` parameters, explicit `id` in place of `rowid`, `lower()` in place of `COLLATE NOCASE`, `CAST(SUM(...) AS BIGINT)`, `catch (DbException)`) across `Broker/Storage/*`, `Usage/UsageStore.cs`, `Usage/QuotaStore.cs`, `Cache/ClipStore.cs`, `Cache/DownloadTokens.cs`, `Cache/CacheEvictor.cs`, `Cache/CacheStatsReader.cs`.
- `src/PeakMediaRemoteMcpServer/Configuration/GatewayStartupValidator.cs` — refuse an unknown provider, a missing connection string, and an unreachable database, each naming the setting and the next action.
- `src/PeakMediaRemoteMcpServer/Program.cs` — `AddStorage` picks the provider; `PrepareStorage` honors the PostgreSQL failure rule. Connection strings and IAM tokens are never logged.
- Packages: `Npgsql`, `AWSSDK.RDS` (token generator only).

### Tests
- `tests/TestSupport/` — a PostgreSQL Testcontainers fixture switched on by `PEAKMEDIA_TEST_DB=postgres`; a fake RDS token generator.
- Port the SQLite-only seams: `GatewayTestHost`, `E2E/DashboardHost`, `Usage/SchemaTests` (`pragma_table_info` → dialect introspection), `StorageBootstrapTests` (`sqlite_master`).
- `tests/PeakMediaRemoteMcpServer.Tests/Storage/RdsIamSigningTests.cs` — the real RDS IAM signer under a test AWS identity, its token checked by SigV4 against a wire-protocol stub (amended at wrapup, CR-OsbDCiT: replaces the operator checklist `tests/manual/TOR-10-kcURh2X.md`).

### Docs
- `docs/architecture.md` — the connection-factory and dialect pattern, and how to run the suite on PostgreSQL. CONTRIBUTING.md gains Docker as a prerequisite for the PostgreSQL run (owner follow-up if it touches CLAUDE.md).
