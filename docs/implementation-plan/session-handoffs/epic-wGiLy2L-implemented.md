# Epic wGiLy2L — Stateless runtime — Implemented

**Implemented:** 2026-12-15
**Branch:** `feature/epic-wGiLy2L-stateless-runtime`
**By:** ebakkum

## What Was Built

An `IAudioStore` seam keeps clip bytes either in the audio directory (`FileSystem`, default) or in a private
S3 bucket (`Storage:Audio:Provider=S3`, object `<Prefix><cacheKey>`, credentials only from the process's AWS
identity), always downloaded through `/clips/{token}` with no redirect. ASP.NET Data Protection keys now live
in the database (migration 5, `data_protection_keys`), so dashboard sessions and sign-ins survive a restart on a
fresh filesystem and work across copies sharing a database. Cache eviction runs as one transaction under a
PostgreSQL advisory lock, so copies sharing a database never trim the cache twice; store objects are deleted
after commit.

## Deferrals

Count: 0

None

## Key Files

| File | Change |
|------|--------|
| `src/PeakMediaRemoteMcpServer/Cache/IAudioStore.cs` | New: audio store seam (Put / Exists / OpenRead / Delete, safe-to-log Description) |
| `src/PeakMediaRemoteMcpServer/Cache/FileSystemAudioStore.cs` | New: default store over `AudioDirectory` (temp file + move) |
| `src/PeakMediaRemoteMcpServer/Cache/S3AudioStore.cs` | New: `AWSSDK.S3` store; no configured credentials; S3-compatible endpoint support |
| `src/PeakMediaRemoteMcpServer/Cache/ClipStore.cs` | Existence check and write through `IAudioStore` |
| `src/PeakMediaRemoteMcpServer/Cache/ClipEndpoints.cs` | Streams from `IAudioStore` (`Results.Stream`, never a redirect); 503 when the store cannot be read |
| `src/PeakMediaRemoteMcpServer/Cache/CacheEvictor.cs` | One transaction under the dialect's eviction lock; store deletes after commit; skipped pass reported |
| `src/PeakMediaRemoteMcpServer/Storage/ISqlDialect.cs` | `TryAcquireEvictionLockAsync` (PostgreSQL `pg_try_advisory_xact_lock(EvictionLockKey)`; SQLite true) |
| `src/PeakMediaRemoteMcpServer/Storage/SchemaMigrator.cs` | Migration 5: `data_protection_keys` |
| `src/PeakMediaRemoteMcpServer/Storage/DatabaseXmlRepository.cs` | New: Data Protection `IXmlRepository` over the gateway database |
| `src/PeakMediaRemoteMcpServer/Storage/StorageOptions.cs` | `Storage:Audio` options (sealed, no secrets) and `AudioProviders.Parse` |
| `src/PeakMediaRemoteMcpServer/Configuration/GatewayStartupValidator.cs` | Refuses `S3` without a bucket and an unknown audio provider |
| `src/PeakMediaRemoteMcpServer/Program.cs`, `GlobalUsings.cs`, `.csproj` | Store selection, Data Protection registration, `Audio store:` startup log, `AWSSDK.S3` |
| `tests/TestSupport/S3TestServer.cs`, `PeakMediaTestSupport.csproj` | New: throwaway Adobe S3Mock container per run, bucket per test, admin client |
| `tests/PeakMediaRemoteMcpServer.Tests/Storage/{AudioStoreTests,S3AudioStoreTests,EvictionLockTests,S3FactAttribute,Wav}.cs` | New tests and helpers |
| `tests/PeakMediaRemoteMcpServer.Tests/Usage/StatelessRestartTests.cs` | New: restart on PostgreSQL + S3 |
| `tests/PeakMediaRemoteMcpServer.Tests/GatewayStartupRefusalTests.cs` | TOR-11-QhDwkwJ test |
| `tests/PeakMediaRemoteMcpServer.Tests/Storage/PostgresMigrationTests.cs`, `Usage/SchemaTests.cs` | Migration count 4 → 5 |
| `tests/PeakMediaRemoteMcpServer.E2E/{StatelessSessionTests,PostgresFactAttribute}.cs`, `DashboardHost.cs` | New E2E tests; hosts can share a stub issuer, settings and a port |
| `tests/manual/TOR-11-1RFLvkB.md` | New operator checklist (real AWS S3 bucket) |
| `docs/architecture.md`, `CHANGELOG.md`, `CONTRIBUTING.md`, `CLAUDE.md` | Audio store, schema v5, eviction lock, S3Mock in the PostgreSQL suite run |

## Spec Deviations

| TOR ID | As-Written | As-Implemented | Reason |
|--------|------------|----------------|--------|
| — | — | — | No Then clause adjusted. Test tooling only: the plan named MinIO as the S3-compatible test server; its images no longer pull (Docker Hub "repository does not exist", quay.io 401). The owner chose Adobe S3Mock (`adobe/s3mock:5.2.3`) at a gate on 2026-12-15. |

## Key Decisions

- **S3-compatible test server = Adobe S3Mock** (owner's choice). It accepts any credentials, so the
  automated tests do not exercise AWS credential validation; the real AWS identity is the operator
  checklist TOR-11-1RFLvkB. The test process sets dummy `AWS_ACCESS_KEY_ID` / `AWS_SECRET_ACCESS_KEY` so the
  gateway's standard credential chain finds keys; `RdsIamSigningTests` sets its own only on a child process.
  `[S3Fact]` tests run only in `build.py test-postgres` and carry the "Runs in the PostgreSQL suite" skip reason.
- **Unknown `Storage:Audio:Provider` is refused at startup** in the same style as TOR-10-pwbTDd3 (names the
  value and the allowed `FileSystem` / `S3`). Design choice; no TOR names it.
- **`data_protection_keys` has no owner column**: gateway-owned like `app_meta` and `oauth_*`; no caller owns a
  key and no route reads the table.
- **Eviction**: the in-process semaphore stays (SQLite has no cross-process lock; one process owns the file).
  On PostgreSQL a copy that does not get the advisory lock skips that pass (Debug log). A mutation check
  (lock forced to "always granted") made `TOR_11_Uj34lmU_two_copies_evict_once` fail, so the test detects a
  missing lock.
- **`/readyz` store probe** is left to Epic 7FjXrOd (platform readiness), which owns that endpoint.
- **TOR-11-WAgsQHB test shape**: Playwright does not route redirect hops, so the test follows A's redirect and
  the provider's redirect with the browser context's own request client (same cookie jar), then opens the
  provider's callback URL on B in the page.
- Download responses from the file-system store keep `Content-Length` (seekable stream); S3 responses stream
  without range support. No test or contract relied on ranges.

## TOR Coverage (self-assessment)

Implementer's own assessment; `/peak-workflow:wrapup-epic` re-verifies independently.

| TOR ID | Verdict | Test | Implementation |
|--------|---------|------|----------------|
| TOR-11-HEYuq1c | PASS | `tests/PeakMediaRemoteMcpServer.Tests/Storage/AudioStoreTests.cs:9` | `Cache/FileSystemAudioStore.cs:8`, `Program.cs` store selection |
| TOR-01-2TwWK8P | PASS | `tests/PeakMediaRemoteMcpServer.Tests/Usage/RestartPersistenceTests.cs:9` (unchanged) | `Cache/ClipStore.cs:48` |
| TOR-11-LQ2vBxp | PASS | `tests/PeakMediaRemoteMcpServer.Tests/Storage/S3AudioStoreTests.cs:39` | `Cache/S3AudioStore.cs:15` |
| TOR-11-XcDjHW7 | PASS | `tests/PeakMediaRemoteMcpServer.Tests/Storage/S3AudioStoreTests.cs:54` | `Cache/ClipEndpoints.cs:54` |
| TOR-11-jea2qMm | PASS | `tests/PeakMediaRemoteMcpServer.Tests/Storage/S3AudioStoreTests.cs:74` | `Cache/ClipStore.cs:48` |
| TOR-11-o6zO2mU | PASS | `tests/PeakMediaRemoteMcpServer.Tests/Storage/S3AudioStoreTests.cs:94` | `Cache/CacheEvictor.cs:104` (deletes after commit) |
| TOR-11-QhDwkwJ | PASS | `tests/PeakMediaRemoteMcpServer.Tests/GatewayStartupRefusalTests.cs:117` | `Configuration/GatewayStartupValidator.cs:44` |
| TOR-11-VWDO8qv | PASS | `tests/PeakMediaRemoteMcpServer.E2E/StatelessSessionTests.cs:59` (SQLite and PostgreSQL) | `Storage/DatabaseXmlRepository.cs`, `Program.cs:182`, `Storage/SchemaMigrator.cs:145` |
| TOR-11-uPFMduM | PASS | `tests/PeakMediaRemoteMcpServer.E2E/StatelessSessionTests.cs:89` | as above |
| TOR-11-WAgsQHB | PASS | `tests/PeakMediaRemoteMcpServer.E2E/StatelessSessionTests.cs:113` | as above |
| TOR-11-Uj34lmU | PASS | `tests/PeakMediaRemoteMcpServer.Tests/Storage/EvictionLockTests.cs:18` | `Storage/ISqlDialect.cs:122`, `Cache/CacheEvictor.cs` |
| TOR-11-jjlP1YR | PASS | `tests/PeakMediaRemoteMcpServer.Tests/Usage/StatelessRestartTests.cs:29` | audio store + database (no new code needed) |
| TOR-11-U1BIteO | PASS | `tests/PeakMediaRemoteMcpServer.Tests/Usage/StatelessRestartTests.cs:62` | signing key in `app_meta`, tokens in `clip_downloads`, S3 store |
| TOR-11-1RFLvkB | PASS (operator-observed pending) | `tests/manual/TOR-11-1RFLvkB.md` | `Cache/S3AudioStore.cs` (no configured credentials) |

## Verification Results (self-assessment)

| Gate | Result |
|------|--------|
| `dotnet format PeakMediaMcpServers.sln --verify-no-changes` | PASS |
| `build.py build` | PASS |
| `build.py test` (SQLite) | PASS — 21 + 134 + 59 passed. A first run had one E2E failure, `TOR_08_leBAXoJ_below_480px_the_header_collapses_into_a_sheet` (menu-sheet close animation timing under load; no UI changed in this epic); it passed 3/3 in isolation and in the full re-run. |
| `build.py test-postgres` (PostgreSQL + S3Mock) | PASS — 212 passed, 0 failed, 1 skipped (not a PostgreSQL-suite skip) |
| `build.py test-live` | PASS — 1 passed, 0 skipped |
| `build.py smoke` | PASS |
| `build.py start` + `curl /version` + `stop` | PASS — `{"name":"PeakMediaRemoteMcpServer","version":"0.1.0"}`; log shows `Audio store: file system at …`. This machine's `.env` holds only `OpenRouter__ApiKey`, so `start` ran with non-secret dummy sign-in settings exported in the shell (authority `http://127.0.0.1:9`). |
| `dotnet run --project src/PeakMediaMcpServer -- --version` | PASS — `PeakMediaMcpServer v0.1.0`, exit 0 |
| `ClientIntegrationDocTests` | PASS (inside `build.py test`; no tool contract change) |
