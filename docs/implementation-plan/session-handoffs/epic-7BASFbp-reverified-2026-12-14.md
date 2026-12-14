# Epic 7BASFbp: Sign-in through the broker — Reverified 2026-12-14

**Verified by:** `/peak-workflow:wrapup-epic 7BASFbp reverify` (model: claude-opus-5-5, fresh session)

| TOR ID | Title | Was | Verdict | Evidence |
|--------|-------|-----|---------|----------|
| TOR-02-4zJZ8m7 | The gateway shall register a client only when its redirect URI is a loopback address or is listed in the gateway's configured allowed redirect URIs | Verification failed (2026-12-14: test gap: the refused rows ran without the scenario's allow-list; step 3 now configures it and the 4 cases pass; needs an independent reverify (plan step 3a)) | PASS | tests/PeakMediaRemoteMcpServer.Tests/Broker/DiscoveryAndRegistrationTests.cs:45 (3 refused rows, allow-list configured at :49, asserts 400 and `invalid_redirect_uri`), :63 (allowed row, 201); src/PeakMediaRemoteMcpServer/Broker/Endpoints/RegisterEndpoint.cs:36-42, src/PeakMediaRemoteMcpServer/Broker/RedirectUriValidator.cs:13-26 |

Tests gate: PASS (accepted as pre-existing). The 4 cases citing TOR-02-4zJZ8m7 pass, and so does every Broker test. The full suite (`dotnet test PeakMediaMcpServers.sln`) has 44 failures (12 stdio, 31 gateway, 1 E2E). None of them is in Broker, and none cites TOR-02-4zJZ8m7. This reverify branch changed no code (its tree is develop 5edcef7), so the failures already exist on develop. Most fail in `NarrationClient.Entries`, which finds no fenced JSON block (likely the Windows CRLF parse already known on this machine; not confirmed here). Others are the timezone in `GatewayLogFileTests` and a 62 ms dialog timing in E2E `TOR_09_GFQ80Xs`. UX Baseline: N/A — no UI requirement in scope.
