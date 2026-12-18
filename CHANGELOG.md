# Changelog

All notable changes to this project are documented here.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
This project adheres to [Semantic Versioning](https://semver.org/).

---

## [Unreleased]

### Added
- Dashboard **Usage** screen (`/admin`, administrators only): every user's month — spent, quota, characters, clips, cache-hit rate, an `OVER` badge where spend has reached the quota, and a Total row; sorted by spend, highest first.
- Dashboard **Cache** screen (`/admin/cache`, administrators only): cache size against `Storage:CacheMaxGb`, clip count, this month's hit rate and evictions, with Refresh. Evictions are now recorded (schema migration 4, `cache_evictions`), counted from this version onward.
- Narrow screens (below 480 px): the header's links, signed-in email, theme choice and Sign out move into a menu sheet behind an "Open menu" button.
- PostgreSQL as a second database provider: `Storage:Database:Provider=Postgres` keeps every table in the database named by `ConnectionStrings:PeakMedia`, and no database file is written. SQLite stays the default. Optional AWS RDS IAM sign-in (`Storage:Database:Postgres:UseIamAuth`, `:Region`): the gateway signs a token with its own AWS identity and refreshes it every 10 minutes, so no database password is stored. On PostgreSQL, migrations run under an advisory lock (gateways starting together apply each once), and an unreachable database or a failed migration stops startup with exit 1. The gateway refuses to start with an unknown provider or a missing connection string.
- `build.py test-postgres`: the whole gateway suite on a throwaway PostgreSQL container (needs Docker).
- S3 audio store: `Storage:Audio:Provider=S3` keeps each clip as the object `<Storage:Audio:Prefix><cacheKey>` in the private bucket `Storage:Audio:Bucket` (`:Region`; `:ServiceUrl` and `:ForcePathStyle` for S3-compatible servers), signed with the AWS identity the gateway runs under. Clips still download through `/clips/{token}`, streamed by the gateway. A cached clip whose object is missing is synthesized again; evicted clips' objects are deleted. The file system stays the default. The gateway refuses to start with an unknown audio provider or `S3` without a bucket.
- Data Protection keys in the database (schema migration 5, `data_protection_keys`): dashboard sessions survive a restart on a fresh filesystem, and a session or sign-in started on one copy of the gateway completes on another copy sharing the database.
- Cache eviction across copies: one eviction pass is one transaction under a PostgreSQL advisory lock, so gateways sharing a database never trim the cache twice.
- `build.py test-postgres` also runs the S3 tests against a throwaway S3-compatible container (Adobe S3Mock).
- Platform probes, no sign-in needed: `GET /healthz` (liveness, `200` while the process runs) and `GET /readyz` (readiness: `200` when the database answers and the audio store is reachable, else `503` problem details naming the failed dependency and the next action). Neither returns user data or configuration values.
- `ForwardedHeaders:Enabled` (default `false`): behind a TLS-terminating proxy, the gateway takes its public address from `X-Forwarded-Proto` / `X-Forwarded-Host` for sign-in metadata, tokens, the identity provider's redirect URIs, download links and the dashboard session cookie's Secure flag. Off, the headers are ignored.
- `Logging:File:Enabled` (default `true`): `false` sends logs to standard error only, with no file under `logs/`.
- The dashboard's live connection uses WebSockets only (no negotiation, no long polling), so a load balancer needs no sticky sessions.
- Dashboard **Connection lost** banner: when the live connection drops, every signed-in screen shows "Reconnecting to the gateway…" and reloads itself once the gateway answers again.
- The container runs with a read-only root filesystem when configured with PostgreSQL, S3 and the file log off; it runs as a non-root user.
### Changed
- `build.py smoke` runs the Run-the-tool gate unattended: it starts its own gateway against the test sign-in server, signs in through the gateway's real flow (no browser, no bypass), lists the tools and stops everything. The real Okta sign-in (`build.py mcp tools --oauth`) moves to a by-hand release check.
- Dashboard **Sign out** also ends the identity provider's session (RP-initiated logout with `id_token_hint`, returning through `/signout-callback-oidc`), so the next sign-in, in the dashboard or from an MCP client, asks for credentials again and a person can switch accounts. Register `<gateway>/signout-callback-oidc` as a sign-out redirect URI in the provider app. The session cookie now keeps the ID token (no other token) for this. When the provider advertises no end-session endpoint, or a session started before this version holds no ID token, only the browser session ends, as before.
### Fixed
- `build.py smoke` and `build.py start` refuse to start (exit 1) when another program already listens on port 5108, naming the port and the next action. Before, they took that program's `/version` answer for their own gateway, and smoke then failed at sign-in with a misleading "provider authorize: HTTP 200".
- README documents the one-host container run, with the one-time step that gives the `/app/data` volume to uid 1654. Before, a volume mounted as documented was root-owned, so the gateway fell back to a temporary database and lost usage, quotas and the cache on restart.

---

## [0.1.0] — UNDER DEVELOPMENT

### Added
- Solution skeleton: `PeakMediaRemoteMcpServer` (HTTP gateway), `PeakMediaMcpServer` (stdio server),
  `PeakMediaMcpTools` (shared library), test projects, `build.py`, and a tag-triggered container publish
  to Docker Hub (`peakflames/peak-media-remote-mcp-server`).
- Gateway `GET /version` returning `{name, version}` without sign-in; `/mcp` behind authorization.
- Stdio server `--version` flag (exit 0); invalid invocations exit 2 naming the next action; a missing
  `PEAK_MEDIA_OPENROUTER_API_KEY` exits 1.
- MCP handshake `serverInfo` reports the same name and version on both servers.
- Startup log line `<Name> v<version> starting` as the first record; plain-text log format to stderr and
  a daily file under `logs/` named with the UTC date; nothing written to stdout except the MCP protocol.
- The gateway refuses to start when `McpAuth:Enabled` is false, `Broker__UpstreamClientSecret` is unset,
  or `OpenRouter__ApiKey` is unset.
- SQLite storage bootstrap (`Storage:DatabasePath`, temp-path fallback with a warning, schema versioning).
- Okta sign-in through the gateway's own OAuth 2.1 authorization server (broker): protected-resource and
  authorization-server metadata, dynamic client registration (loopback redirect URIs only, plus an
  allowlist), `/authorize` with PKCE S256, `/oauth/callback` validating the OIDC ID token, `/token` with
  authorization-code and rotating refresh-token grants. Connect Claude Code with
  `claude mcp add --transport http peak-media <gateway>/mcp` and one browser sign-in — no client ID to paste.
- `/mcp` accepts the gateway's RS256 access tokens (`sub`, `email`, `role`); a 401 points at
  `/.well-known/oauth-protected-resource`. The `admin` role comes from the Okta `groups` claim (`Admin:Group`).
- The access rule (owner or admin) in one place, `users` table and schema v1 for sign-in state.
- The gateway refuses to start without `Broker:UpstreamAuthority` / `Broker:UpstreamClientId`, or when
  `McpAuth:Resource` is not `Broker:IssuerUri` + `/mcp`.
- `build.py mcp` accepts a token in `PEAK_MEDIA_ACCESS_TOKEN` or signs in with `--oauth`.
- Okta administrator checklist in the README; stub OIDC issuer and `TestSignIn` helper for tests.
- `docs/architecture.md` and `docs/design-notes.md` describe the as-built walking skeleton, its design
  decisions, and known issues.
- `list_voices` MCP tool: the allowed TTS models, the default model, and each model's voices (from the
  `Tts` section of `appsettings.json`).
- `synthesize_narration` MCP tool: narrates 1–40 clips in one call through the gateway's shared
  OpenRouter key, validating the whole request before any spend; clips run in order, cache first, with
  one MCP progress notification per clip; the result is a markdown summary (clips, cached, cost, median
  wpm, slow-clip warnings) plus one JSON block with a download URL per clip. Gateway only — the stdio
  server does not offer it.
- Shared audio cache keyed by model, voice, style and text: schema v2 adds `audio_cache` and
  `clip_downloads`; WAV files under `Storage:AudioDirectory` (default `audio/` beside the database).
- `GET /clips/{token}` downloads a clip without sign-in through a random token valid for 15 minutes;
  unknown tokens return 404 and expired ones 410 as RFC 9457 problem details.
- Per-clip cost from OpenRouter's generation lookup; when it cannot be read, the clip is charged the
  model's configured price (`Tts:Models[].PriceUsdPerThousandCharacters`, estimates) with a `[WRN]`
  log record saying the cost was estimated.
- A clip that times out, cannot reach OpenRouter or gets a 5xx answer is retried once
  (`OpenRouter:RetryDelayMs`, default 1000); the per-request timeout is `OpenRouter:ClipTimeout`
  (default 2 minutes). A clip that still fails ends the call with an error naming the clip and the
  clips already saved, e.g. `ERROR: OpenRouter did not answer for clip 5 of 12 (timeout, retried once).
  Clips 1–4 are saved; run the same request again to continue.` — running it again pays only for the
  missing clips.
- An out-of-credit (402) or rejected-key (401) OpenRouter answer is not retried and is reported as such,
  asking the caller to contact an administrator; the key never appears in the result or the log.
- LRU cache eviction: every `Storage:EvictionIntervalMinutes` (default 10) the gateway removes the
  least-recently-used clips until the cache fits `Storage:CacheMaxGb` (default 10; the gateway refuses
  to start when it is 0 or less), and removes download links that expired more than 24 hours ago.
- Usage log and monthly quotas: schema v3 adds `usage_log` (subject, time, model, voice, characters,
  cost, cache key, hit — never the narration text) and `quota_overrides` (set by, set at). Every
  synthesized clip is charged at its real cost, cache hits cost nothing, and clips finished before a
  failure or cancellation stay charged. Default quota `Quota:DefaultMonthlyUsd` (25), counted per calendar
  month in UTC; administrators' per-user overrides go through `QuotaStore.SetOverrideAsync`.
- `synthesize_narration` refuses a caller whose month-to-date spend has reached their quota, before any
  synthesis or cache lookup: `ERROR: monthly quota of $25.00 reached ($25.32 spent this month). Try again
  after 2026-12-01 00:00 UTC or ask an administrator to raise your quota.` A call that starts under quota
  runs to completion and notes `You are now over your monthly quota ($25.32 of $25.00).`
- `my_usage` MCP tool (gateway only): the caller's own month, spent, quota, remaining, clips synthesized,
  cache hits and reset time, in US dollars to the cent and UTC.
- Stdio server narration for solo users with their own OpenRouter key (`PEAK_MEDIA_OPENROUTER_API_KEY`,
  legacy `TTS_OPENROUTER_API_KEY`): the same `synthesize_narration` and `list_voices` as the gateway (identical
  input schemas), no sign-in and no database. Clips are written straight into the local cache
  (`PEAK_MEDIA_TTS_CACHE`, default `~/.cache/peak-media/tts`) under their cache key and returned as `path` in
  place of `url`; a valid WAV already there is served free without calling OpenRouter. The offline model
  `fake/tone` synthesizes a sine tone with no network call, for testing.
- `docs/client-integration.md`: the contract the peak-media skills follow for either server — tool arguments
  and result fields, the cache key, the selection order (connected `peak-media` server → personal key → beat
  grid, never falling back after an `ERROR:`), the download-into-cache step, and the `claude mcp add` commands.

### Changed
- The narration summary prints a free call's cost as `$0.00` (other costs keep four decimals, e.g. `$0.0100`).
- A clip that OpenRouter did not answer now reports the status as `HTTP 503` (was `status 503`), e.g.
  `ERROR: OpenRouter did not answer for clip 2 of 3 (HTTP 503, retried once). …`, on both servers.
- Tool descriptions no longer say "gateway": `synthesize_narration` and `list_voices` are shared by both servers.
