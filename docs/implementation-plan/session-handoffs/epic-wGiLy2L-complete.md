# Epic wGiLy2L: Stateless runtime — Complete

**Completed:** 2026-12-15
**Verified by:** Independent review via `/peak-workflow:wrapup-epic wGiLy2L` (model: claude-opus-5-5, fresh session)

## Deferrals
Count: 1 (undisclosed: 0, waived: 0, fixed at wrapup: 1, amended: 1, pending: 0)

| TOR ID | Unmet | Disclosed | Implementer decision | Verifier finding | Waived by / Date / Reason |
|--------|-------|-----------|----------------------|------------------|---------------------------|
| TOR-11-1RFLvkB | needs a person with a real AWS S3 bucket; none available | n/a (observation) | PASS (operator-observed pending), `tests/manual/TOR-11-1RFLvkB.md` | AMENDED AT WRAPUP — CR-UaUUBc3: TOR-11-1RFLvkB → TOR-11-yXbR1Lr; successor PASS after FIXED DURING WRAPUP — added `tests/PeakMediaRemoteMcpServer.Tests/Storage/S3SigningTests.cs` and `tests/TestSupport/S3RecordingProxy.cs`, removed the operator checklist | — |

## What Was Built

The gateway can now run stateless: cached clips live behind an `IAudioStore` seam, either in the audio directory next to the database (default) or in a private S3 bucket (`Storage:Audio:Provider=S3`), and always download through `/clips/{token}`. The ASP.NET Data Protection keys live in the database (`data_protection_keys`, migration 5), so dashboard sessions survive a restart on a fresh filesystem and work on any copy sharing the database. Cache eviction is one transaction under a PostgreSQL advisory lock, so copies sharing a database never trim the cache twice.

## Key Files

| File | Purpose |
|------|---------|
| `src/PeakMediaRemoteMcpServer/Cache/IAudioStore.cs` | Audio store seam (Put / Exists / OpenRead / Delete) |
| `src/PeakMediaRemoteMcpServer/Cache/FileSystemAudioStore.cs` | Default store over the audio directory |
| `src/PeakMediaRemoteMcpServer/Cache/S3AudioStore.cs` | S3 store; signs with the standard AWS credential chain, no configured credentials |
| `src/PeakMediaRemoteMcpServer/Cache/CacheEvictor.cs` | One transaction under the dialect's eviction lock; store deletes after commit |
| `src/PeakMediaRemoteMcpServer/Storage/ISqlDialect.cs` | `TryAcquireEvictionLockAsync` (`pg_try_advisory_xact_lock`; SQLite always true) |
| `src/PeakMediaRemoteMcpServer/Storage/DatabaseXmlRepository.cs` | Data Protection `IXmlRepository` over `data_protection_keys` |
| `src/PeakMediaRemoteMcpServer/Configuration/GatewayStartupValidator.cs` | Refuses `S3` without a bucket and an unknown audio provider |
| `tests/TestSupport/S3TestServer.cs`, `tests/TestSupport/S3RecordingProxy.cs` | Throwaway Adobe S3Mock container; recording proxy that shows what the gateway signs with |

## Key Decisions

- S3-compatible test server is Adobe S3Mock (MinIO images no longer pull). It accepts any credentials, so signing is checked by `S3RecordingProxy` in front of it.
- The real AWS S3 round trip is no longer a requirement: CR-UaUUBc3 replaced it with an automated signing check, as CR-OsbDCiT did for RDS IAM.
- `data_protection_keys` has no owner column: gateway key material like `app_meta` and `oauth_*`; no caller owns a row and no route reads it.
- On PostgreSQL a copy that does not get the eviction lock skips the pass; the in-process semaphore stays.
- `/readyz` audio-store probe is left to Epic 7FjXrOd, which owns that endpoint.

## Requirements Implemented

| TOR ID | Title | Feature File | Verdict | Test Reference |
|--------|-------|--------------|---------|----------------|
| TOR-11-HEYuq1c | The gateway shall store cached clips in the audio directory next to its database when Storage:Audio:Provider is not set | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/AudioStoreTests.cs:9 |
| TOR-11-LQ2vBxp | The gateway shall store each synthesized clip as the object "<prefix><cacheKey>" in the configured bucket when Storage:Audio:Provider is "S3" | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/S3AudioStoreTests.cs:39 |
| TOR-11-XcDjHW7 | The gateway shall serve a clip kept in S3 through its own /clips/{token} address, so the bucket stays private | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/S3AudioStoreTests.cs:54 |
| TOR-11-jea2qMm | The gateway shall treat a cached clip whose S3 object is missing as a cache miss and synthesize it again | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/S3AudioStoreTests.cs:74 |
| TOR-11-o6zO2mU | The gateway shall delete an evicted clip's object from the S3 bucket | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/S3AudioStoreTests.cs:94 |
| TOR-11-QhDwkwJ | The gateway shall refuse to start when Storage:Audio:Provider is "S3" and Storage:Audio:Bucket is not set | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/GatewayStartupRefusalTests.cs:117 |
| TOR-11-VWDO8qv | The gateway shall keep the keys that protect dashboard cookies in its database, so a dashboard session survives a restart | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.E2E/StatelessSessionTests.cs:59 |
| TOR-11-uPFMduM | The gateway shall accept a dashboard session cookie issued by another copy of the gateway that shares its database | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.E2E/StatelessSessionTests.cs:89 |
| TOR-11-WAgsQHB | The gateway shall complete a dashboard sign-in whose callback reaches a different copy of the gateway from the one that started it | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.E2E/StatelessSessionTests.cs:113 |
| TOR-11-Uj34lmU | The gateway shall let only one copy run a cache eviction at a time when several share one PostgreSQL database, so the cache is never trimmed twice | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/EvictionLockTests.cs:18 |
| TOR-11-jjlP1YR | The gateway shall keep usage records, quota overrides and cached audio across a restart when it runs with PostgreSQL and S3 and no writable volume | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Usage/StatelessRestartTests.cs:29 |
| TOR-11-U1BIteO | The gateway shall honor access tokens and clip download links it issued before a restart | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Usage/StatelessRestartTests.cs:62 |
| TOR-11-yXbR1Lr | The gateway shall sign its S3 requests with the AWS identity it runs under | `docs/requirements/11-stateless-runtime.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Storage/S3SigningTests.cs:16 |
| TOR-11-1RFLvkB | (superseded in CR-UaUUBc3 (2026-12-15) by TOR-11-yXbR1Lr) | `docs/requirements/11-stateless-runtime.feature.md` | SUPERSEDED → TOR-11-yXbR1Lr (CR-UaUUBc3) | — |
| TOR-01-2TwWK8P | The gateway shall keep its usage records, quota overrides and cached audio under the configured data directory when it runs with the default SQLite database and file-system audio store, so that a restart on the same volume preserves them | `docs/requirements/01-service-foundation.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/Usage/RestartPersistenceTests.cs:9 |

## Requirement Changes

- CR-UaUUBc3 supersede — TOR-11-1RFLvkB → TOR-11-yXbR1Lr — S3 signing with the gateway's own AWS identity is proven by an automated test, not by an operator run on real AWS (approved via wrapup, by ebakkum)

## Verification Summary

### Counts
- TOR Requirements: 14/14 PASS, 0 FAIL, 0 CANNOT VERIFY (0 waived, 1 fixed at wrapup, 1 amended, 0 pending)
- Quality Gates: 7/7 PASS (N/A: UX Baseline — no screen changed; live upstream — no upstream code changed)
- Tests: SQLite run 214 passed, 22 skipped, 0 failed; PostgreSQL + S3 run 213 passed, 1 skipped, 0 failed

### Highlights
- ✅ TOR-11-Uj34lmU — two gateways race their eviction services over 4 rounds on one PostgreSQL database; exactly the 2 least-recently-used clips go each round (EvictionLockTests.cs:18, ISqlDialect.cs:117)
- ✅ TOR-11-VWDO8qv / TOR-11-uPFMduM / TOR-11-WAgsQHB — dashboard session survives a restart and works across copies, checked in a real browser (StatelessSessionTests.cs, DatabaseXmlRepository.cs)
- ✅ TOR-11-XcDjHW7 — downloads stream through /clips/{token}, no redirect, bytes equal to the object (S3AudioStoreTests.cs:54, ClipEndpoints.cs)
- 🔧 TOR-11-1RFLvkB → TOR-11-yXbR1Lr — amended during wrapup (CR-UaUUBc3): the real-AWS operator check became an automated check that every S3 request is signed with the test AWS identity from the credential chain (S3SigningTests.cs:16, S3AudioStore.cs:59)

### Conclusion
Every requirement has a system-level test that mirrors its Given/When/Then and passes against real PostgreSQL and S3-compatible containers, and the implementation was read for each. The only coverage given up is a live round trip against real AWS, replaced with the owner's approval by an automated signing check, the same trade as CR-OsbDCiT.

### Manual verification performed: No

## Design choices the requirements didn't dictate

- A copy that cannot take the eviction lock skips the pass rather than waiting — src/PeakMediaRemoteMcpServer/Cache/CacheEvictor.cs:48 — serves TOR-11-Uj34lmU
- Store objects are deleted only after the index transaction commits — src/PeakMediaRemoteMcpServer/Cache/CacheEvictor.cs:104 — serves TOR-11-o6zO2mU
- An S3 read failure is a tool error; only a missing object is a cache miss — src/PeakMediaRemoteMcpServer/Cache/ClipStore.cs:43 — serves TOR-11-jea2qMm
- Region defaults to us-east-1 with a custom ServiceUrl and no region — src/PeakMediaRemoteMcpServer/Cache/S3AudioStore.cs:52 — serves TOR-11-LQ2vBxp
- Racing Data Protection key writes keep both keys (ON CONFLICT DO NOTHING on the name) — src/PeakMediaRemoteMcpServer/Storage/DatabaseXmlRepository.cs:49 — serves TOR-11-uPFMduM
- An unknown Storage:Audio:Provider refuses startup — src/PeakMediaRemoteMcpServer/Configuration/GatewayStartupValidator.cs:119 — serves TOR-11-QhDwkwJ

## Seen but not fixed

- This machine's `.env` holds only `OpenRouter__ApiKey`, so `build.py start` refuses without the Okta settings; the `/version` gate ran with placeholder sign-in values (machine setup, not this epic).

## Known Issues / Follow-ups

- Data Protection keys are stored in the database without an XML encryptor (`Program.cs:180`): read access to `data_protection_keys` allows forging dashboard cookies. Same posture as the ASP.NET default on Linux containers.
- An evicted clip's S3 object whose delete fails after commit stays in the bucket (logged as a warning, `CacheEvictor.cs:108`).
- S3 downloads carry no `Content-Length` and no range support.
- Pre-existing analyzer warning BL0012 in `Components/Pages/AdminUserDetail.razor:362`.
