# Epic 7FjXrOd: Platform readiness — Session Handoff (Implemented)

**Implemented:** 2026-12-16

## What Was Built

The gateway now answers platform probes (`GET /healthz` liveness, `GET /readyz` database + audio store readiness) without sign-in. Behind a TLS-terminating proxy it publishes its sign-in metadata, redirect URIs, and token issuer on the forwarded public address, but only when `ForwardedHeaders:Enabled` is set. The daily file log stays on by default and can be turned off for a read-only root filesystem. The dashboard holds its live connection over WebSockets only, shows a Connection lost banner while the gateway is down, and reloads the same screen by itself once the gateway answers. The published container runs non-root and runs read-only with PostgreSQL, S3, and the file log off.

## Deferrals

Count: 0

None

## Key Files

| File | Change |
|---|---|
| `src/PeakMediaRemoteMcpServer/Health/HealthEndpoints.cs` | New: `/healthz`, `/readyz`; 5 s per check; problem details name the dependency and a setting key, never a value |
| `src/PeakMediaRemoteMcpServer/Cache/IAudioStore.cs`, `FileSystemAudioStore.cs`, `S3AudioStore.cs`, `ClipStore.cs` | `CheckAsync` readiness check (S3: `ListObjectsV2`, `MaxKeys=1`) |
| `src/PeakMediaRemoteMcpServer/Configuration/PublicOrigin.cs`, `ForwardedHeadersSettings.cs` | New: public origin from forwarded headers when enabled, otherwise configured issuer/resource |
| `src/PeakMediaRemoteMcpServer/Program.cs` | Probe mapping, `UseForwardedHeaders` only when enabled (before auth), WebSocket-only hub, fatal-start message |
| `src/PeakMediaRemoteMcpServer/Auth/McpAuthSetup.cs` | Per-request issuer and audience validation; resource metadata from the public origin |
| `src/PeakMediaRemoteMcpServer/Broker/JwtIssuer.cs`, `UpstreamOidcClient.cs`, `Broker/Endpoints/{AuthorizationServerMetadata,Authorize,Callback}Endpoint.cs` | Use the public origin |
| `src/PeakMediaRemoteMcpServer/Configuration/BrokerOptions.cs` | `CallbackUri` removed (derived from the public origin) |
| `src/PeakMediaRemoteMcpServer/GlobalUsings.cs`, `appsettings.json` | Usings; `Logging:File:Enabled: true`, `ForwardedHeaders:Enabled` default off |
| `src/PeakMediaMcpTools/LoggingSetup.cs` | `Logging:File:Enabled` switch (default on) |
| `src/PeakMediaMcpServer/Program.cs` | Fatal-start message wording |
| `src/PeakMediaRemoteMcpServer/Components/App.razor` | `blazor.web.js` `autostart="false"`; loads `js/live-connection.js` |
| `src/PeakMediaRemoteMcpServer/wwwroot/js/live-connection.js` | New: WebSocket-only start (skip negotiation), reconnect options, poll after `failed`, reload on `rejected` |
| `src/PeakMediaRemoteMcpServer/Components/Layout/MainLayout.razor` | Connection lost banner (`BbAlert` Warning + `BbSpinner`) in `#components-reconnect-modal` |
| `src/PeakMediaRemoteMcpServer/wwwroot/app.css` | Banner visibility by Blazor's reconnect classes; resets the library's full-screen modal `inset` and `padding` so the banner aligns with the page heading; reduced-motion spinner |
| `tests/PeakMediaRemoteMcpServer.Tests/HealthEndpointTests.cs` | New: TOR-12-kvBBscu, QbmNIBj, 4BKrKne, VSuQI20, fdxB8Od |
| `tests/PeakMediaRemoteMcpServer.Tests/ForwardedHeadersTests.cs` | New: TOR-12-SOZSEZR (+ broker-token regression), 8f0G9NQ, tIvnHhL, NuUSRGn |
| `tests/PeakMediaRemoteMcpServer.Tests/GatewayLoggingProcessTests.cs` | TOR-12-9KjRa1v; TOR-01-hKj2s2e cite |
| `tests/PeakMediaRemoteMcpServer.E2E/LiveConnectionTests.cs` | New: TOR-12-VVAkhXK, p1FCR8c |
| `tests/PeakMediaRemoteMcpServer.E2E/ContainerTests.cs`, `ContainerImage.cs` (helper) | New: TOR-12-6XgC6hQ, hHVUImb |
| `tests/PeakMediaRemoteMcpServer.Tests/GatewayTestHost.cs`, `tests/TestSupport/ServerProcess.cs`, `tests/TestSupport/S3TestServer.cs`, `tests/StubAuthorizationServer/StubOidcIssuer.cs`, `tests/Fakes/FakeOpenRouter.cs` | Test support: storage fault, forwarded-header clients, run from copied build output, bucket delete, listen on all interfaces, public host |
| `tests/PeakMediaRemoteMcpServer.E2E/AdminNavTests.cs` | Waits for focus inside the sheet before Escape (see Key Decisions) |
| `docs/architecture.md`, `CHANGELOG.md`, `README.md` | Probes, published-address rule and trust assumption, live connection and banner, container; settings table |

## Spec Deviations

| TOR ID | As-Written | As-Implemented | Reason |
|---|---|---|---|

None. Every TOR is implemented as its Given/When/Then states.

## Key Decisions

- **Public origin:** with `ForwardedHeaders:Enabled`, `PublicOrigin` derives the issuer G from the forwarded request. Otherwise G is `Broker:IssuerUri` and the resource is `McpAuth:Resource`. JwtBearer checks issuer and audience per request (`IssuerValidator` / `AudienceValidator`). Protected-resource metadata comes from `McpAuthenticationEvents.OnResourceMetadataRequest`. `ResourceMetadataUri` is relative when forwarding is on, so the SDK builds the challenge from the forwarded scheme and host. `KnownIPNetworks` / `KnownProxies` are cleared; the trust assumption (only the proxy can reach the gateway) is in `docs/architecture.md`.
- **Readiness:** each check gives up after 5 s. The database is checked first. Failure details name the dependency and a setting key, never a value. The S3 probe is `ListObjectsV2` with `MaxKeys=1` under the prefix.
- **Live-connection endpoint definition:** the hub `/_blazor`, its negotiate request, and its transports. `/_blazor/initializers` is a startup asset fetch and is excluded. The TOR-12-VVAkhXK test watches a fresh tab, so the previous page's unload beacon (`/_blazor/disconnect`) is not counted. A mutation check confirmed the test fails when negotiation returns.
- **Banner:** a `BbAlert` (Warning, accent border, `role="none"` overriding its `role="alert"`) inside a `role="status" aria-live="polite"` `#components-reconnect-modal`. `BbSpinner` is `aria-hidden`. Visibility comes from the classes Blazor sets (`components-reconnect-show` / `-retrying` / `-failed` / `-paused`). The script reloads on `rejected`; after `failed` it polls `Blazor.reconnect()` every 2 s. Reconnection options: 120 retries, 1 s apart. Event and state names were confirmed in the shipped `blazor.web.js` (.NET 11.0.1). No new tokens.
- **Banner alignment (this session):** the 16 px inset came from the library's layered default for `#components-reconnect-modal` (a full-screen fixed modal with `inset: 0` and `padding: 1rem`). `app.css` now resets `inset` and `padding` on `.reconnect-banner`, so the banner's edges match the H1 and content edges (measured 152 / 1128 px at 1280 px; 16 / 304 px at 320 px). No library CSS was edited.
- **Container test networking:** the gateway accepts a plain-http provider only on loopback (product rule, unchanged). The test keeps the stub's authority at `http://127.0.0.1:<port>` and starts an `alpine/socat:1.8.0.3` sidecar in the gateway container's network namespace that forwards that port to `host.docker.internal`. OpenRouter, PostgreSQL, and S3 are reached through `host.docker.internal` (`--add-host host-gateway`). The image is published with `-p:LocalRegistry=Docker`, because without it the SDK picked the WSL `wslc` runtime on this machine.
- **Read-only root:** no extra container setting was needed. The run with PostgreSQL + S3 + file log off had no `[ERR]` / `[FTL]` record.
- **TOR-01-hKj2s2e date:** the test uses the run's actual UTC date in place of the Given's example date 2026-11-12, because a child process's clock cannot be set. The Then (file named with the UTC start date, holding the startup record) is asserted as written.
- **AdminNavTests (TOR-08-leBAXoJ, not this epic's TOR):** it failed consistently only in the full parallel `build.py test` run on this branch, and passed alone and on `develop`. Cause: Escape was pressed before focus had moved into the sheet. The test now waits for focus inside the sheet before Escape, an assertion the UX Baseline already requires. The full suite is green.
- Design skills used: frontend-design:frontend-design, mcp__blazorblueprint__* (`get_component` Alert and Spinner, `search_components`, `validate_icon` wifi-off and loader-circle).
- **Owner documentation item (outside this epic's edit):** add `curl http://localhost:5108/healthz` to the "Run the tool" gate in `CLAUDE.md`.

## TOR Coverage (self-assessment)

This is the implementer's own assessment of its own work. `/peak-workflow:wrapup-epic` re-verifies every TOR independently in a fresh session.

| TOR | Verdict | Test | Implementation |
|---|---|---|---|
| TOR-12-kvBBscu | PASS | `tests/PeakMediaRemoteMcpServer.Tests/HealthEndpointTests.cs:13` | `src/PeakMediaRemoteMcpServer/Health/HealthEndpoints.cs:27` |
| TOR-12-QbmNIBj | PASS (SQLite and PostgreSQL) | `HealthEndpointTests.cs:26` | `HealthEndpoints.cs:56`, `:93` |
| TOR-12-4BKrKne | PASS | `HealthEndpointTests.cs:38` | `HealthEndpoints.cs:45`, `:103` |
| TOR-12-VSuQI20 | PASS (S3Mock) | `HealthEndpointTests.cs:56` | `HealthEndpoints.cs:52`, `:93`; `Cache/S3AudioStore.cs` `CheckAsync` |
| TOR-12-fdxB8Od | PASS (S3Mock) | `HealthEndpointTests.cs:76` | `HealthEndpoints.cs:103` (setting keys only) |
| TOR-12-SOZSEZR | PASS | `tests/PeakMediaRemoteMcpServer.Tests/ForwardedHeadersTests.cs:26`, `:105` | `Configuration/PublicOrigin.cs:11`; `Program.cs:121`; `Auth/McpAuthSetup.cs:72`, `:80` |
| TOR-12-8f0G9NQ | PASS | `ForwardedHeadersTests.cs:61` | `Program.cs:121` (dashboard OIDC derives redirect_uri from the forwarded request) |
| TOR-12-tIvnHhL | PASS | `ForwardedHeadersTests.cs:79` | `Program.cs:121`; `Auth/DashboardAuthSetup.cs:41` (`SameAsRequest`) |
| TOR-12-NuUSRGn | PASS | `ForwardedHeadersTests.cs:45` | `Program.cs:121` (forwarded headers read only when enabled) |
| TOR-12-9KjRa1v | PASS | `tests/PeakMediaRemoteMcpServer.Tests/GatewayLoggingProcessTests.cs:115` | `src/PeakMediaMcpTools/LoggingSetup.cs:31`, `:40` |
| TOR-01-hKj2s2e | PASS | `GatewayLoggingProcessTests.cs:74` (cite at `:68`) | `LoggingSetup.cs:31`; `appsettings.json:5` |
| TOR-12-VVAkhXK | PASS | `tests/PeakMediaRemoteMcpServer.E2E/LiveConnectionTests.cs:30` | `wwwroot/js/live-connection.js:70`; `Components/App.razor:18`; `Program.cs:147` |
| TOR-12-p1FCR8c | PASS | `LiveConnectionTests.cs:64` | `Components/Layout/MainLayout.razor` (banner); `live-connection.js:13`, `:27`, `:46`; `wwwroot/app.css` |
| TOR-12-6XgC6hQ | PASS | `tests/PeakMediaRemoteMcpServer.E2E/ContainerTests.cs:39` | SDK image default user `app` (uid 1654) |
| TOR-12-hHVUImb | PASS | `ContainerTests.cs:61` | Stateless configuration; no extra container setting |

## Verification Results (self-assessment)

Run 2026-12-16, after the banner alignment change in `app.css`.

| Gate | Result |
|---|---|
| Lint: `dotnet format PeakMediaMcpServers.sln --verify-no-changes` | PASS |
| Build: `build.py build` | PASS |
| Tests: `build.py test` | PASS: 21 + 143 + 61 passed, 0 failed (skips: PostgreSQL, S3, live) |
| Tests on PostgreSQL: `build.py test-postgres` | PASS: 228 passed, 0 failed, 1 skipped (live OpenRouter test, allowed); includes E2E and both container tests |
| Live upstream: `build.py test-live` | PASS earlier on 2026-12-16 (1 passed, 0 skipped); the alignment change touches CSS only and was not re-run |
| Run the tool: `build.py smoke` | PASS |
| `/version`, `/healthz`, `/readyz` | PASS: 200 `{"name":"PeakMediaRemoteMcpServer","version":"0.1.0"}`, 200 `{"status":"ok"}`, 200 `{"status":"ready"}`. Gateway run against the test sign-in server, because this machine's `.env` lacks the Okta settings `build.py start` needs |
| Stdio `--version` | PASS: `PeakMediaMcpServer v0.1.0`, exit 0 |
| Console errors | PASS: 0 errors after the automatic reload (WebSocket retry errors during downtime are expected) |
| Visual (playwright-cli) | PASS: the banner showed "Reconnecting to the gateway…" while the gateway was down, aligned with the H1; after the restart the page reloaded by itself (navigation type `reload`) and the banner hid |
| Mechanical: TOR grep per ID | PASS: all 15 TORs cited under `tests/` |
| Mechanical: files citing no TOR | PASS: only `ContainerImage.cs` (helper) |
| Mechanical: marker grep | PASS: hits are the stub OIDC issuer test double and docs naming it; none describes incomplete TOR behavior |
| Mechanical: `tor-lifecycle sweep TOR-01-mDo59qy TOR-12-8nvEgcA` | Exit 1, but every hit is a planning artifact under `docs/doctor/doctor-cleanup/`. No test or source file cites a retired ID |

UX Baseline (banner, App Shell):

| Line | Result |
|---|---|
| Screen states | PASS: banner adds a visible "Reconnecting to the gateway…" state; existing screen states unchanged |
| Keyboard & focus | PASS: the banner takes no focus and adds no keyboard trap; Tab order unchanged |
| Forms | N/A: no form changed |
| Destructive actions | N/A: no destructive action changed |
| Progress feedback | PASS: spinner and text show at once while reconnecting; reconnection needs no user action, so no cancel applies |
| Layout floor | PASS: 320 px and 640 px (200% zoom of 1280 px) show no horizontal scroll and no clipped text; banner aligned with H1 |
| Contrast | PASS: banner text 19.80:1 (light), 18.97:1 (dark). The accent border is decorative (the banner is not a control) |
| Reduced motion | PASS: spinner `animation-name: none` under `prefers-reduced-motion: reduce` |
| Navigation | PASS: titles, H1, and current nav item unchanged |
