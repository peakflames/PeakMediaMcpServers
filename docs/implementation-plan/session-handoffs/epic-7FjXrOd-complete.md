# Epic 7FjXrOd: Platform readiness — Complete

**Completed:** 2026-12-16
**Verified by:** Independent review via `/peak-workflow:wrapup-epic 7FjXrOd` (model: claude-opus-5-5, fresh session)

## Deferrals
Count: 0 (undisclosed: 0, waived: 0, fixed at wrapup: 0, amended: 0, pending: 0)

None

## What Was Built

The gateway answers platform probes without sign-in: `GET /healthz` for liveness and `GET /readyz` for database and audio-store readiness, where a `503` problem-details body names the failed dependency. Behind a TLS-terminating proxy, `ForwardedHeaders:Enabled` publishes sign-in metadata, redirect URIs, token issuer and audience on the forwarded public address; with the setting off the headers are ignored. `Logging:File:Enabled=false` logs to stderr only, so the published non-root container runs on a read-only root filesystem with PostgreSQL and S3. The dashboard holds its live connection over WebSockets only, shows a Connection lost banner while the gateway is down, and reloads the same screen by itself once the gateway answers.

## Key Files

| File | Purpose |
|------|---------|
| `src/PeakMediaRemoteMcpServer/Health/HealthEndpoints.cs` | `/healthz`, `/readyz`; 5 s per check; problem details name a dependency, never a value |
| `src/PeakMediaRemoteMcpServer/Cache/IAudioStore.cs` (+ `FileSystemAudioStore.cs`, `S3AudioStore.cs`) | `CheckAsync` readiness check |
| `src/PeakMediaRemoteMcpServer/Configuration/PublicOrigin.cs` | The published address G for every URL the gateway hands out |
| `src/PeakMediaRemoteMcpServer/Configuration/ForwardedHeadersSettings.cs` | `ForwardedHeaders:Enabled` (default off) |
| `src/PeakMediaRemoteMcpServer/Program.cs` | Probes, `UseForwardedHeaders` only when enabled, WebSocket-only hub |
| `src/PeakMediaRemoteMcpServer/Auth/McpAuthSetup.cs` | Per-request issuer and audience validation; resource metadata from G |
| `src/PeakMediaMcpTools/LoggingSetup.cs` | `Logging:File:Enabled` switch (default on) |
| `src/PeakMediaRemoteMcpServer/wwwroot/js/live-connection.js` | WebSocket-only Blazor start, reconnect, reload |
| `src/PeakMediaRemoteMcpServer/Components/Layout/MainLayout.razor`, `wwwroot/app.css` | Connection lost banner |
| `tests/PeakMediaRemoteMcpServer.E2E/ContainerTests.cs`, `ContainerImage.cs` | Published-image tests (non-root, read-only root) |

## Key Decisions

- `PublicOrigin` is the single place G is decided. With forwarding on it comes from the forwarded request; otherwise from `Broker:IssuerUri` / `McpAuth:Resource`. JWT issuer and audience are validated per request against it.
- With forwarding on, `KnownProxies` / `KnownIPNetworks` are cleared: the proxy must be the only thing that can reach the gateway (`docs/architecture.md`).
- The live-connection endpoint is the hub at `/_blazor` (its negotiate request and transports); `/_blazor/initializers` is a start-up asset fetch.
- The banner is a `BbAlert` inside a `role="status"` `#components-reconnect-modal`, shown by Blazor's reconnect classes; it takes no focus.
- The image runs as the SDK base image's non-root `app` user; no extra container setting is needed for a read-only root.

## Requirements Implemented

| TOR ID | Title | Feature File | Verdict | Test Reference |
|--------|-------|--------------|---------|----------------|
| TOR-12-kvBBscu | The gateway shall answer GET /healthz with 200 without sign-in while its process runs, even when its database does not answer | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/HealthEndpointTests.cs:13 |
| TOR-12-QbmNIBj | The gateway shall answer GET /readyz with 200 without sign-in when its database answers a query and its audio store is reachable | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/HealthEndpointTests.cs:26 |
| TOR-12-4BKrKne | The gateway shall answer GET /readyz with 503 and a problem-details body naming the database when its database does not answer | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/HealthEndpointTests.cs:38 |
| TOR-12-VSuQI20 | The gateway shall answer GET /readyz with 503 and a problem-details body naming the audio store when its audio store is not reachable | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/HealthEndpointTests.cs:56 |
| TOR-12-fdxB8Od | The gateway shall return no user data and no configuration values from GET /healthz and GET /readyz | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/HealthEndpointTests.cs:76 |
| TOR-12-SOZSEZR | The gateway shall publish its sign-in metadata with the public address from X-Forwarded-Proto and X-Forwarded-Host when ForwardedHeaders:Enabled is true | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/ForwardedHeadersTests.cs:26 |
| TOR-12-8f0G9NQ | The gateway shall send the identity provider a redirect URI on its public https address when ForwardedHeaders:Enabled is true | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/ForwardedHeadersTests.cs:61 |
| TOR-12-tIvnHhL | The gateway shall mark the dashboard session cookie Secure when the proxy forwards the request as https | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/ForwardedHeadersTests.cs:79 |
| TOR-12-NuUSRGn | The gateway shall ignore X-Forwarded-Proto and X-Forwarded-Host when ForwardedHeaders:Enabled is not set | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/ForwardedHeadersTests.cs:45 |
| TOR-12-9KjRa1v | The gateway shall write no log file and log only to standard error when Logging:File:Enabled is false | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/GatewayLoggingProcessTests.cs:115 |
| TOR-12-VVAkhXK | The dashboard shall hold its live connection over WebSockets only, so a load balancer needs no sticky sessions | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.E2E/LiveConnectionTests.cs:30 |
| TOR-12-p1FCR8c | The dashboard shall tell the user it is reconnecting when its live connection drops, and reload the page once the gateway answers again | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.E2E/LiveConnectionTests.cs:64 |
| TOR-12-hHVUImb | The gateway shall run with a read-only root filesystem when configured with PostgreSQL, S3 and the file log off | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.E2E/ContainerTests.cs:61 |
| TOR-12-6XgC6hQ | The published gateway container image shall run the gateway as a non-root user | `docs/requirements/12-platform-readiness.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.E2E/ContainerTests.cs:39 |
| TOR-01-hKj2s2e | The gateway shall write its log records to a daily rolling file under 'logs/' next to the binary as well as to standard error, unless Logging:File:Enabled is false | `docs/requirements/01-service-foundation.feature.md` | PASS | tests/PeakMediaRemoteMcpServer.Tests/GatewayLoggingProcessTests.cs:74 |

## Requirement Changes

None

## Verification Summary

### Counts
- TOR Requirements: 15/15 PASS, 0 FAIL, 0 CANNOT VERIFY (0 waived, 0 fixed at wrapup, 0 amended, 0 pending)
- Quality Gates: 10/10 PASS (Lint, Build, Tests, Tests on PostgreSQL, Live upstream, Run the tool, Visual, Console, UX Baseline, Access control); N/A: Removal, Task, Platform check, Deferred-value, Brand
- Tests: 225 passed, 22 skipped, 0 failed (`build.py test`); PostgreSQL run 228 passed, 0 failed, 1 skipped (live test)

### Highlights
- ✅ TOR-12-kvBBscu, QbmNIBj, 4BKrKne, VSuQI20, fdxB8Od — anonymous probes; `503` problem details name the dependency, never a value (HealthEndpointTests.cs:13-97, HealthEndpoints.cs:27-107)
- ✅ TOR-12-SOZSEZR, 8f0G9NQ, tIvnHhL, NuUSRGn — one `PublicOrigin`; forwarded headers read only when enabled (ForwardedHeadersTests.cs:26-100, PublicOrigin.cs:25, Program.cs:117)
- ✅ TOR-12-9KjRa1v, TOR-01-hKj2s2e — file log off only when the value parses false, checked from a fresh copy of the binary (GatewayLoggingProcessTests.cs:74,115, LoggingSetup.cs:39)
- ✅ TOR-12-VVAkhXK, p1FCR8c — E2E pass; playwright-cli confirmed no `/_blazor` HTTP requests, the banner while down, and a self-reload after restart
- ✅ TOR-12-6XgC6hQ, hHVUImb — published image non-root and read-only root with PostgreSQL, S3, file log off (ContainerTests.cs:39,61)

### Conclusion
Every TOR has a system-level test that mirrors its Given/When/Then and passed in this session, and inspection confirmed the code that realizes it. The four Docker-only TORs ran against real PostgreSQL, S3Mock and the published image; the UI TORs were also checked in a live browser.

### Manual verification performed: No

## Design choices the requirements didn't dictate

- Each readiness check gives up after 5 s — `src/PeakMediaRemoteMcpServer/Health/HealthEndpoints.cs:23` — serves TOR-12-4BKrKne, TOR-12-VSuQI20
- Database checked first; only the first failure is named — `src/PeakMediaRemoteMcpServer/Health/HealthEndpoints.cs:42` — serves TOR-12-4BKrKne, TOR-12-VSuQI20
- S3 readiness is a one-key `ListObjectsV2` under the prefix — `src/PeakMediaRemoteMcpServer/Cache/S3AudioStore.cs:112` — serves TOR-12-VSuQI20
- File log stays on unless the value parses as `false` — `src/PeakMediaMcpTools/LoggingSetup.cs:39` — serves TOR-01-hKj2s2e
- Forwarded headers trusted from any peer when enabled — `src/PeakMediaRemoteMcpServer/Program.cs:84` — serves TOR-12-SOZSEZR
- Without a current request, G falls back to `Broker:IssuerUri` — `src/PeakMediaRemoteMcpServer/Configuration/PublicOrigin.cs:28` — serves TOR-12-SOZSEZR
- Reconnect: 120 tries 1 s apart, then poll every 2 s and reload — `src/PeakMediaRemoteMcpServer/wwwroot/js/live-connection.js:9` — serves TOR-12-p1FCR8c

## Seen but not fixed

- `AdminNavTests.TOR_08_leBAXoJ_below_480px_the_header_collapses_into_a_sheet` (`tests/PeakMediaRemoteMcpServer.E2E/AdminNavTests.cs:58-60`) is intermittent: Escape did not close the sheet in 1 of 2 full PostgreSQL runs at wrapup (5/5 passes alone). Likely the sheet's Escape handler attaches late under suite load. Left as is by the owner.

## Known Issues / Follow-ups

- GATE DISCREPANCY: Tests on PostgreSQL — the implementer handoff reports PASS; the first wrapup run reproduced the TOR_08_leBAXoJ failure above, the rerun passed.
- Three nullable warnings (CS8602) in new E2E test code (`ContainerImage.cs:71`, `ContainerTests.cs:92`).
- Owner item: add `curl http://localhost:5108/healthz` to CLAUDE.md's "Run the tool" gate.
