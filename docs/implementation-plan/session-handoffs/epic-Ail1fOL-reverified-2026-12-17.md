# Epic Ail1fOL: Dashboard shell and My Usage — Reverified 2026-12-17

**Verified by:** `/peak-workflow:wrapup-epic Ail1fOL reverify` (model: claude-opus-5-5, fresh session)

| TOR ID | Title | Was | Verdict | Evidence |
|--------|-------|-----|---------|----------|
| TOR-08-F0Gau1p | The dashboard shall end the browser session and show Signed Out (S-06) when the person signs out | Verified (reworded) | PASS | tests/PeakMediaRemoteMcpServer.E2E/SignInTests.cs:59 (runs against the stub provider with `keepsProviderSession: true`; after Sign out asserts `/signed-out`, "You are signed out" and the "Sign in" link, then `/` shows the stub provider sign-in page and no My Usage heading), src/PeakMediaRemoteMcpServer/Dashboard/DashboardEndpoints.cs:21 (clears the dashboard cookie, then RP-initiated logout with `id_token_hint` when the provider publishes an end-session endpoint), src/PeakMediaRemoteMcpServer/Auth/DashboardAuthSetup.cs:182 (hint put on the end-session request), src/PeakMediaRemoteMcpServer/Components/Pages/SignedOut.razor:9 (copy matches ux/screens.md S-06 and the wireframe) |

Tests gate: PASS (`build.py test`: 225 passed, 26 skipped, 0 failed; skips are the PostgreSQL/S3 container tests and platform-only tests). UX Baseline: PASS on S-06 (playwright-cli at 320 px: unique title, one H1 "You are signed out", no horizontal scroll, Tab reaches "Sign in" with a visible focus ring and no trap, text contrast 19.8:1 light and 19.0:1 dark, no animation); S-01 lines are held by the passing TOR-09 E2E tests and S-01 code is unchanged since its last verification.
