# Epic FTQI5Jg: PostgreSQL database — Complete

**Completed:** 2026-12-15
**Verified by:** Independent review via `/peak-workflow:wrapup-epic FTQI5Jg` (model: claude-opus-5-5, fresh session)

## Deferrals
Count: 1 (undisclosed: 0, waived: 0, fixed at wrapup: 0, amended: 1, pending: 0)

| TOR ID | Unmet | Disclosed | Implementer decision | Verifier finding | Waived by / Date / Reason |
|--------|-------|-----------|----------------------|------------------|---------------------------|
| TOR-10-kcURh2X | Needs a person with a real AWS RDS instance; none available to this public project | n/a (observation) — handoff reported "PASS (operator-observed pending)" | — | AMENDED AT WRAPUP — CR-OsbDCiT: TOR-10-kcURh2X → TOR-10-6HqSl4M; successor PASS | — |

## What Was Built

An operator can point the gateway at a PostgreSQL database (`Storage:Database:Provider` = `Postgres`) in place of the SQLite file, so the container keeps no data on its own disk; SQLite stays the default. On PostgreSQL the gateway signs in with a password from `ConnectionStrings:PeakMedia` or with an AWS RDS IAM token signed by the AWS identity it runs under and refreshed before its 15-minute lifetime ends. Migrations run under an advisory lock so concurrent gateways migrate once, and an unreachable database or a failed migration stops startup with a message naming the next action.

## Key Files

| File | Purpose |
|------|---------|
| `src/PeakMediaRemoteMcpServer/Storage/IDbConnectionFactory.cs` | Provider-neutral connection seam with the test fault switch |
| `src/PeakMediaRemoteMcpServer/Storage/SqliteDbConnectionFactory.cs` | SQLite factory (WAL and foreign-key pragmas) |
| `src/PeakMediaRemoteMcpServer/Storage/NpgsqlDbConnectionFactory.cs` | Pooled `NpgsqlDataSource`, IAM token through a password provider |
| `src/PeakMediaRemoteMcpServer/Storage/RdsIamTokenProvider.cs` | AWS SDK token generator, test switch, 10-minute refresher |
| `src/PeakMediaRemoteMcpServer/Storage/ISqlDialect.cs` | Dialect seam: identity DDL, advisory lock, schema introspection |
| `src/PeakMediaRemoteMcpServer/Storage/SchemaMigrator.cs` | One migration list, per-dialect DDL, lock, named failures |
| `src/PeakMediaRemoteMcpServer/Program.cs` | Provider selection and PostgreSQL startup refusal rules |
| `tests/TestSupport/PostgresTestServer.cs` | Testcontainers PostgreSQL server for `PEAKMEDIA_TEST_DB=postgres` |
| `tests/PeakMediaRemoteMcpServer.Tests/Storage/RdsIamSigningTests.cs` | Real AWS SDK signer under a test identity, verified by SigV4 against a wire-protocol stub (added at wrapup) |

## Key Decisions

- `schema_version` is created inside the first migration's transaction, so a user without CREATE fails on a numbered migration.
- The unreachable-database and failed-migration refusals apply to PostgreSQL only; SQLite keeps logging and starting.
- IAM tokens reach Npgsql through `UsePasswordProvider`; open pooled connections stay signed in after their token expires.
- At wrapup, the operator-observed real-AWS check TOR-10-kcURh2X was superseded by TOR-10-6HqSl4M (CR-OsbDCiT): an RDS IAM token is a presigned URL signed locally, so an automated test proves the real signer uses the AWS identity from the standard credential chain without an AWS account. `tests/manual/TOR-10-kcURh2X.md` was removed.

## Requirements Implemented

| TOR ID | Title | Feature File | Verdict | Test Reference |
|--------|-------|--------------|---------|----------------|
| TOR-10-UkstK0F | The gateway shall keep its data in the SQLite file at Storage:DatabasePath when Storage:Database:Provider is not set | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/DatabaseProviderTests.cs:10 |
| TOR-10-ldqTcoX | The gateway shall keep every table in the PostgreSQL database named by ConnectionStrings:PeakMedia when Storage:Database:Provider is "Postgres" | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/PostgresDataTests.cs:13 |
| TOR-10-aS1F4BS | The gateway shall complete the broker sign-in with its broker state kept in PostgreSQL | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/PostgresDataTests.cs:38 |
| TOR-10-1rEKrTK | The gateway shall refuse to start when Storage:Database:Provider is "Postgres" and ConnectionStrings:PeakMedia is not set | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/GatewayStartupRefusalTests.cs:56 |
| TOR-10-pwbTDd3 | The gateway shall refuse to start when Storage:Database:Provider is neither "Sqlite" nor "Postgres" | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/GatewayStartupRefusalTests.cs:76 |
| TOR-10-wpsmfCh | The gateway shall create its full schema in an empty PostgreSQL database on first start and change nothing on a later start | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/PostgresMigrationTests.cs:11 |
| TOR-10-Ft2BC17 | The gateway shall apply each schema migration exactly once when two gateways start at the same time against one PostgreSQL database | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/PostgresMigrationTests.cs:34 |
| TOR-10-AvgPOKq | The gateway shall stop starting up when a schema migration fails on PostgreSQL | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/PostgresMigrationTests.cs:67 |
| TOR-10-Js32034 | The gateway shall refuse to start, naming the database and the next action, when its PostgreSQL database cannot be reached | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/GatewayStartupRefusalTests.cs:92 |
| TOR-10-2fD6FSA | The gateway shall sign in to PostgreSQL with an RDS IAM token in place of a password when Storage:Database:Postgres:UseIamAuth is true | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/PostgresIamTests.cs:16 |
| TOR-10-z3L3Cen | The gateway shall get a new RDS IAM token before the current token's 15-minute lifetime ends, so database work keeps succeeding after it | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/PostgresIamTests.cs:38 |
| TOR-10-6HqSl4M | The gateway shall sign in to PostgreSQL with an RDS IAM token signed by the AWS identity it runs under | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/RdsIamSigningTests.cs:25 |
| TOR-10-kcURh2X | The gateway shall connect to an AWS RDS for PostgreSQL database with an RDS IAM token signed by the AWS identity it runs under | `docs/requirements/10-postgresql-database.feature.md` | SUPERSEDED → TOR-10-6HqSl4M (CR-OsbDCiT) | — |
| TOR-10-3VuUPA8 | The gateway shall never write the PostgreSQL password to its log | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/SecretsInLogTests.cs:49 |
| TOR-10-DGZtbRA | The gateway shall never write an RDS IAM token to its log | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/SecretsInLogTests.cs:72 |
| TOR-10-R6FLRlp | The gateway shall never store narration text in its PostgreSQL database | `docs/requirements/10-postgresql-database.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/PostgresDataTests.cs:116 |

## Requirement Changes

- CR-OsbDCiT supersede — TOR-10-kcURh2X → TOR-10-6HqSl4M — RDS IAM signing is proven offline by an automated test, not by an operator run on real AWS (approved via wrapup, by ebakkum)

## Verification Summary

### Counts
- TOR Requirements: 15/15 PASS, 0 FAIL, 0 CANNOT VERIFY (0 waived, 0 fixed at wrapup, 1 amended, 0 pending)
- Quality Gates: 7/7 PASS (lint, build, tests on SQLite, tests on PostgreSQL, live upstream, smoke, `/version` + stdio `--version`); N/A: UX Baseline (no screen changed); access-control check found no new table or route and no sign-in bypass
- Tests: SQLite 211 passed, 12 skipped (10 PostgreSQL-only, 1 live, 1 stdio), 0 failed; PostgreSQL 199 passed, 1 skipped (live), 0 failed; live OpenRouter 1 passed

### Highlights
- ✅ TOR-10-2fD6FSA, TOR-10-z3L3Cen, TOR-10-DGZtbRA — IAM sign-in, token refresh, and token-never-logged pass against a real throwaway PostgreSQL container (PostgresIamTests.cs:16, :38; SecretsInLogTests.cs:72)
- ✅ TOR-10-Ft2BC17 — two gateways starting together apply each migration exactly once (PostgresMigrationTests.cs:34, ISqlDialect.cs `pg_advisory_lock`)
- ✅ TOR-10-R6FLRlp — narration text never stored; every row of every table searched for a marker (PostgresDataTests.cs:116)
- 🔧 TOR-10-6HqSl4M — amended at wrapup (CR-OsbDCiT): the real AWS SDK signer, under a test AWS identity, produces a token whose SigV4 signature verifies with that identity's key and not with another; the manual checklist for TOR-10-kcURh2X was removed

### Conclusion
Every requirement is proven by a system-level test run here on both SQLite and PostgreSQL, and the source realizes each Given/When/Then. The one requirement that only a person with real AWS could check was replaced, with the owner's approval, by one an automated test proves offline, so no requirement rests on an unrun observation.

### Manual verification performed: No

## Design choices the requirements didn't dictate

- Token refresh every 10 minutes; a failed refresh keeps the previous token — `src/PeakMediaRemoteMcpServer/Storage/RdsIamTokenProvider.cs:63`, `:98` — serves TOR-10-z3L3Cen
- Pooled connections stay signed in past their token's expiry; only new connections use the new token — `src/PeakMediaRemoteMcpServer/Storage/NpgsqlDbConnectionFactory.cs:169` — serves TOR-10-z3L3Cen
- Unreachable database and failed migration stop startup on PostgreSQL only; SQLite logs and starts — `src/PeakMediaRemoteMcpServer/Program.cs` `PrepareStorage` — serves TOR-10-AvgPOKq, TOR-10-Js32034
- Fixed advisory-lock key for migrations — `src/PeakMediaRemoteMcpServer/Storage/ISqlDialect.cs` `MigrationLockKey` — serves TOR-10-Ft2BC17

## Seen but not fixed

None

## Known Issues / Follow-ups

- `DatabaseProviders.Parse` uses `Enum.TryParse`, so the numeric value `"1"` is read as Postgres; accept names only.
- `SchemaMigrator.MigrateAsync` takes the migration lock outside its `try`, so a database error there reaches the generic "stopped unexpectedly" path instead of the named one (`SchemaMigrator.cs:168`).
- The `PEAKMEDIA_TEST_RDS_TOKEN` test switch lives in product code, honored outside Production (ignored with a warning in Production), like the storage fault switch.
- The TOR-10-2fD6FSA test still asserts the region, host, port, and user given to the token generator, a detail CR-9VvqXJx removed from the requirement.
