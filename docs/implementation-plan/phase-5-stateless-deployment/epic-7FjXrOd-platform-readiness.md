# Epic 7FjXrOd: Platform readiness

**Phase:** 5 — Stateless deployment
**Status:** Implemented — 2026-12-16
**Dependencies:** Epic wGiLy2L (Stateless runtime — S3 audio store for readiness and the read-only-filesystem run)
**Planned by:** ebakkum
**Planned:** 2026-12-11
**Plan branch:** docs/stateless-platform-deploy

> **Design:** UI epic — `/peak-workflow:start-epic` runs a Design pass with the design skills installed at that time (brand kit, `frontend-design`, Blazor Blueprint UI) for the dashboard's Connection lost banner.

---

## Description

Vision goal G10 and the rest of ConOps Scenarios 9 and 10: what a managed container platform needs to run the gateway with no special handling. `GET /healthz` (liveness, no dependency checks) and `GET /readyz` (database and audio store, `503` problem details naming the failed one) answer without sign-in and return no user data. Behind a TLS-terminating proxy, `ForwardedHeaders:Enabled` makes sign-in metadata, the identity provider's redirect URI and the session cookie use the public `https://` address; with the setting off the headers are ignored, so they cannot be spoofed. `Logging:File:Enabled=false` sends logs to stderr only, so the gateway runs on a read-only root filesystem as a non-root user. The dashboard's live connection uses WebSockets only (no negotiation, no long polling), so a load balancer needs no sticky sessions; when the connection drops, the dashboard shows the Connection lost banner and reloads itself once the gateway answers again.

This epic also owns `TOR-01-hKj2s2e`, the successor of `TOR-01-mDo59qy` (CR-uJKMKAN): the daily log file stays on by default. Retarget `tests/PeakMediaRemoteMcpServer.Tests/GatewayLoggingProcessTests.cs:68` to the new ID. Version bump and release are not part of this epic; they follow the Release Protocol in CLAUDE.md once the phase is Complete.

## Requirements Anchors

> The TOR requirement IDs listed below are the acceptance criteria and verification baseline for
> this epic. Each ID maps to a Gherkin scenario in the referenced feature file, which is the only
> place its title and text live.
> `/peak-workflow:start-epic` reads each TOR's Given/When/Then to drive implementation and tests.
> `/peak-workflow:wrapup-epic` independently verifies each TOR's Given/When/Then is satisfied.

| TOR ID | Feature File |
|--------|--------------|
| TOR-12-kvBBscu | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-QbmNIBj | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-4BKrKne | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-VSuQI20 | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-fdxB8Od | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-SOZSEZR | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-8f0G9NQ | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-tIvnHhL | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-NuUSRGn | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-9KjRa1v | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-VVAkhXK | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-p1FCR8c | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-hHVUImb | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-12-6XgC6hQ | `docs/requirements/12-platform-readiness.feature.md` |
| TOR-01-hKj2s2e | `docs/requirements/01-service-foundation.feature.md` |

## Screens

| Screen | Wireframe | States this epic delivers |
|--------|-----------|---------------------------|
| S-03 User Detail | `docs/product-vision-planning/ux/wireframes/S-03-user-detail.html` | extends — Connection lost banner from the App Shell (shown on every signed-in screen) |

## Key Components

### Backend
- New `src/PeakMediaRemoteMcpServer/Health/HealthEndpoints.cs` — `/healthz` and `/readyz` (database query through `IDbConnectionFactory`, audio-store reachability through `IAudioStore`); anonymous; problem-details `503` naming the dependency and the next action, never a configuration value.
- `src/PeakMediaRemoteMcpServer/Program.cs` — `UseForwardedHeaders` behind `ForwardedHeaders:Enabled` (default off), before authentication and the broker metadata endpoints.
- `src/PeakMediaMcpTools/LoggingSetup.cs` — `Logging:File:Enabled` (default `true`) for the gateway's daily file sink.
- Container — confirm the SDK container image runs non-root; with PostgreSQL configured, no `/app/data` default is needed.

### Frontend
- `src/PeakMediaRemoteMcpServer/Components/App.razor` — start Blazor with the circuit's SignalR connection on WebSockets only with negotiation skipped.
- `src/PeakMediaRemoteMcpServer/Components/Layout/MainLayout.razor` (+ `wwwroot/app.css`) — the Connection lost banner (`ux/screens.md` → App Shell) with a progress indicator, replacing the default reconnect modal, and a reload once the gateway answers. Composes from the existing shell and Blazor Blueprint components — look each `Bb*` component up through the `blazorblueprint` MCP server first; no new tokens.

### Tests
- Health, forwarded-header (including the spoofing case) and file-log-off process tests; Playwright E2E for the WebSocket-only connection and the reconnect-and-reload behavior.
- A container test that runs the published image with a read-only root filesystem against the PostgreSQL and MinIO containers, and checks the process user ID.
- Retarget `GatewayLoggingProcessTests.cs:68` from `TOR-01-mDo59qy` to `TOR-01-hKj2s2e`.

### Docs
- `docs/architecture.md` — health endpoints, proxy settings, and the stateless container configuration. The owner adds a `curl /healthz` check to CLAUDE.md's "Run the tool" gate (CLAUDE.md follow-up, not this epic's edit).
