# Epic wGiLy2L: Stateless runtime

**Phase:** 5 — Stateless deployment
**Status:** Complete — 2026-12-15
**Dependencies:** Epic FTQI5Jg (PostgreSQL database — shared database for cross-copy keys, locks and restart)
**Planned by:** ebakkum
**Planned:** 2026-12-11
**Plan branch:** docs/stateless-platform-deploy

---

## Description

Vision goal G9 and ConOps Scenario 10: with PostgreSQL and S3, the gateway keeps nothing on its own disk or in process memory that another copy or a restart would need. Cached audio moves behind an `IAudioStore` with the existing file-system store (the default) and a new S3 store (S3-compatible endpoints accepted); clips still download through `/clips/{token}`, so the bucket stays private, and a missing object is an ordinary cache miss. The ASP.NET Core Data Protection keys — which protect the dashboard cookie and the sign-in correlation — move into a database table, so a session survives a restart and works on any copy. Cache eviction takes a database-wide lock on PostgreSQL in place of the process-local semaphore, so two copies never trim the cache twice, and each eviction's deletes run in one transaction.

The gateway is replica-safe by construction, verified with two gateways sharing one database in tests; the verified deployment remains one replica. This epic also owns `TOR-01-2TwWK8P`, the successor of `TOR-01-65SaYiJ` (CR-wEg6ak9): restart persistence on the default SQLite + file-system storage. The code likely already satisfies it; retarget the test comments that still cite the old ID (`tests/PeakMediaRemoteMcpServer.Tests/Usage/RestartPersistenceTests.cs:5`, `tests/PeakMediaRemoteMcpServer.Tests/Usage/SchemaTests.cs:5`). S3 tests run against a throwaway MinIO container; S3 signing with the gateway's own AWS identity is `TOR-11-yXbR1Lr` (successor of the operator-observed `TOR-11-1RFLvkB`, CR-UaUUBc3).

## Requirements Anchors

> The TOR requirement IDs listed below are the acceptance criteria and verification baseline for
> this epic. Each ID maps to a Gherkin scenario in the referenced feature file, which is the only
> place its title and text live.
> `/peak-workflow:start-epic` reads each TOR's Given/When/Then to drive implementation and tests.
> `/peak-workflow:wrapup-epic` independently verifies each TOR's Given/When/Then is satisfied.

| TOR ID | Feature File |
|--------|--------------|
| TOR-11-HEYuq1c | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-LQ2vBxp | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-XcDjHW7 | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-jea2qMm | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-o6zO2mU | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-QhDwkwJ | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-VWDO8qv | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-uPFMduM | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-WAgsQHB | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-Uj34lmU | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-jjlP1YR | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-U1BIteO | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-11-yXbR1Lr | `docs/requirements/11-stateless-runtime.feature.md` |
| TOR-01-2TwWK8P | `docs/requirements/01-service-foundation.feature.md` |

## Key Components

### Backend
- New `src/PeakMediaRemoteMcpServer/Cache/IAudioStore.cs` with `FileSystemAudioStore` (today's behavior, from `Cache/AudioDirectory.cs`) and `S3AudioStore` (`AWSSDK.S3`; `Storage:Audio:Provider`, `:Bucket`, `:Prefix`, `:Region`, optional service URL for S3-compatible stores). AWS credentials come only from the standard credential chain.
- `src/PeakMediaRemoteMcpServer/Cache/ClipStore.cs`, `Cache/ClipEndpoints.cs`, `Cache/CacheEvictor.cs` — read, write, stream and delete through `IAudioStore`; a missing object is a cache miss; downloads stream from the store, never redirect.
- `src/PeakMediaRemoteMcpServer/Cache/CacheEvictor.cs` — replace the process-local `SemaphoreSlim` with the dialect's try-lock (PostgreSQL `pg_try_advisory_lock`; SQLite keeps the semaphore); each eviction's deletes in one transaction.
- New `src/PeakMediaRemoteMcpServer/Storage/DatabaseXmlRepository.cs` — `IXmlRepository` over a new `data_protection_keys` table (a new migration in both dialects); `Program.cs` adds `AddDataProtection().SetApplicationName(...)` with it.
- `src/PeakMediaRemoteMcpServer/Configuration/GatewayStartupValidator.cs` — refuse `S3` without `Storage:Audio:Bucket`.
- `BrokerJanitor` and `SigningKeyProvider` are expected to be replica-safe already; tests confirm it.
- Package: `AWSSDK.S3`.

### Tests
- `tests/TestSupport/` — a MinIO Testcontainers fixture; a two-gateways-one-database host for the cross-copy cookie, sign-in callback and eviction-lock requirements.
- Retarget `RestartPersistenceTests.cs` and `SchemaTests.cs` from `TOR-01-65SaYiJ` to `TOR-01-2TwWK8P`.
- An automated S3 signing test for `TOR-11-yXbR1Lr` (a recording proxy in front of the S3-compatible test server; it replaced the operator checklist for `TOR-11-1RFLvkB`, CR-UaUUBc3).

### Docs
- `docs/architecture.md` — the audio-store seam, the Data Protection key table, and the eviction lock.
