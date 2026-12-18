# Changelog

All notable changes to this project are documented here.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
This project adheres to [Semantic Versioning](https://semver.org/).

---

## [0.2.0] — UNDER DEVELOPMENT

---

## [0.1.0] — 2026-12-18

First release. Two MCP servers generate text-to-speech narration through OpenRouter for the
peak-media skills (`/web2video`, `/plate-factory`):

- **`PeakMediaRemoteMcpServer`** — an HTTP gateway that holds one shared OpenRouter key. Callers sign
  in through the organization's identity provider (Okta); the gateway logs usage, enforces monthly
  quotas, caches audio, and serves a usage dashboard. Published as the container
  `peakflames/peak-media-remote-mcp-server`.
- **`PeakMediaMcpServer`** — a stdio server for one person with their own OpenRouter key. No sign-in
  and no database.

### Added

#### MCP tools
- `synthesize_narration`: narrates 1–40 clips in one call. The whole request is validated before any
  spend; clips run in order, cache first, with one MCP progress notification per clip. The result is a
  markdown summary (clips, cached, cost, median wpm, slow-clip warnings) plus one JSON block with a
  download URL (gateway) or local file path (stdio) per clip.
- `list_voices`: the allowed TTS models, the default model, and each model's voices.
- `my_usage` (gateway only): the caller's month — spent, quota, remaining, clips synthesized, cache hits
  and reset time, in US dollars and UTC.
- A clip that times out, cannot reach OpenRouter or gets a 5xx answer is retried once
  (`OpenRouter:RetryDelayMs`, `OpenRouter:ClipTimeout`). A clip that still fails ends the call with an
  error naming the clip and the clips already saved; running the same request again pays only for the
  missing clips. Out-of-credit (402) and rejected-key (401) answers are not retried, and the key never
  appears in a result or the log.
- `docs/client-integration.md`: the contract the peak-media skills follow — tool arguments and result
  fields, the cache key, the server selection order, the download-into-cache step, and the
  `claude mcp add` commands for both servers.

#### Sign-in and access (gateway)
- The gateway is its own OAuth 2.1 authorization server and delegates sign-in to any OIDC provider:
  protected-resource and authorization-server metadata, dynamic client registration (loopback redirect
  URIs plus an allowlist), PKCE S256, and rotating refresh tokens. Connect Claude Code with
  `claude mcp add --transport http peak-media <gateway>/mcp` and one browser sign-in.
- Two roles: `admin` (the OIDC `groups` claim contains `Admin:Group`) and `user`. One access rule —
  owner or admin — decides every read and write.
- Dashboard **Sign out** also ends the identity provider's session, so the next sign-in asks for
  credentials again. Register `<gateway>/signout-callback-oidc` as a sign-out redirect URI.
- The gateway refuses to start without sign-in configured (`McpAuth:Enabled`, `Broker:*` settings,
  `Broker__UpstreamClientSecret`) or without `OpenRouter__ApiKey`. There is no anonymous mode.
- Okta administrator checklist in the README.

#### Usage, quotas and cache (gateway)
- Every clip is charged at its real cost from OpenRouter; when the cost cannot be read, the model's
  configured price is used and a warning is logged. Cache hits cost nothing. The usage log never stores
  narration text.
- Monthly quotas in US dollars per user, counted per calendar month in UTC (default
  `Quota:DefaultMonthlyUsd` = 25), with per-user overrides by administrators. A caller at or over quota
  is refused before any spend; a call that starts under quota runs to completion.
- Shared audio cache keyed by model, voice, style and text, with least-recently-used eviction down to
  `Storage:CacheMaxGb` (default 10).
- Clips download from `GET /clips/{token}` through a random link valid for 15 minutes.

#### Usage dashboard (gateway)
- Blazor dashboard at `/`, signed in through the same identity provider. **My usage** for everyone;
  **Usage** (every user's month, with `OVER` badges and a total), **User detail** (quota edits) and
  **Cache** (size, clips, hit rate, evictions) for administrators.
- Light, dark and system themes; a menu sheet on narrow screens; a **Connection lost** banner that
  reloads the page once the gateway answers again.

#### Stdio server
- The same `synthesize_narration` and `list_voices` input schemas as the gateway, using
  `PEAK_MEDIA_OPENROUTER_API_KEY` (legacy `TTS_OPENROUTER_API_KEY`). Clips are written straight into the
  local cache (`PEAK_MEDIA_TTS_CACHE`, default `~/.cache/peak-media/tts`); a valid cached WAV is served
  without calling OpenRouter.
- The offline model `fake/tone` synthesizes a sine tone with no network call, for testing.
- Exit codes: 0 success, 1 operational failure (for example no OpenRouter key), 2 invalid invocation.

#### Deployment (gateway)
- **One host (default):** SQLite database and WAV files on a data volume at `/app/data`. The README
  documents the one-time step that gives the volume to the container's non-root user (uid 1654).
- **Stateless:** PostgreSQL (`Storage:Database:Provider=Postgres`, optional AWS RDS IAM sign-in) and S3
  or S3-compatible storage (`Storage:Audio:Provider=S3`), with the file log off
  (`Logging:File:Enabled=false`) and a read-only root filesystem. Dashboard sessions and sign-ins work
  across copies sharing the database; migrations and cache eviction take a database lock.
- `GET /healthz` (liveness) and `GET /readyz` (database and audio store) for platform probes, without
  sign-in and without user data.
- `ForwardedHeaders:Enabled` for running behind a TLS-terminating proxy. The dashboard connects over
  WebSockets only, so a load balancer needs no sticky sessions.

#### Operations
- `GET /version` (gateway) and `--version` (stdio) report the version; the MCP handshake's
  `serverInfo` carries the same value.
- The first log line is `<Name> v<version> starting`. Logs go to stderr and a daily file under `logs/`;
  stdout carries only the MCP protocol.
- `build.py` builds, starts, stops and tests the project, including `smoke` (unattended sign-in and
  tool list), `test-postgres` (PostgreSQL and S3 containers) and `test-live` (one real OpenRouter call).
