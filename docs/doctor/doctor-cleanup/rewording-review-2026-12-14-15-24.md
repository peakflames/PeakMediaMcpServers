# Rewording review — requirements that quote wording, name controls, spell out clicks or make a second promise (2026-12-14)

Applied in CR-sUMR5FV on 2026-12-14; left out: TOR-06-bPXmWnj (marked skip); TOR-03-E04hqrD, TOR-03-eKeTzs6, TOR-04-bIGlR3O, TOR-04-csNgnyQ, TOR-05-3cXUiMQ, TOR-05-MUV56KT, TOR-05-zi52cgw, TOR-06-fTgpl4m, TOR-06-heFgF6C (a citing test fails on this Windows machine; plan steps 17a-17c).

Step 15 of [plan-2026-12-14-13-39.md](plan-2026-12-14-13-39.md). Nothing here is applied yet: the requirement files are unchanged. No requirement is deleted and no test is removed.

Marked 2026-12-14 for step 16 by a delegate (opus) answering for the owner: decision 1 A, every decision 2 row as recommended, 82 entries approved, TOR-06-bPXmWnj skipped. Each answer and how to reverse it is under "Choices made for you" in the plan.

**What this is.** 83 requirements say more than they need to: they spell out keys or clicks, fix a count, order or timing their title does not promise, quote on-screen wording, or make a second promise beyond their title. The goal for each: correct the **text**, keep the **ID**, change **no test**. That is safe when the new text only *removes* detail: the tests that checked the old text still check everything the new text asks.

**Words used below:**
- *Requirement* — one numbered promise the product makes (`TOR-…`), with the steps that check it.
- *Change Record* — the file under `docs/requirements/changes/` that says what changed in a requirement, why, and who approved it. This batch writes one.
- *Supersede* — replace a requirement with a new one under a new ID; the tests that checked the old one are pointed at the new one, and its epic checks it again in a fresh session.
- *Kinds* — why it was flagged: **procedure** (spells out keys, clicks or focus moves), **over-constrained** (fixes a count, order, timing or internal detail the title does not promise), **bundled** (makes a second promise beyond its title), **copy / label / layout** (quotes on-screen wording, a control's name, or where something sits), **diagnostic** (quotes the exact words of an error message).
- *Narrowing* — the new text only removes or loosens detail and adds nothing, and every test that names the requirement passes unchanged: same ID, same tests, no re-check. Below it is **provisional**: the tests run when the list is applied, and an entry whose tests fail then is left out, not applied.
- *Generalised When* — a spelled-out procedure replaced by the action it performs ("clicks the "Retry" button" → "retries"). This project has not decided yet how to treat it: `docs/.peak-workflow.toml` has no `generalised_when` line under `[lifecycle]`. Decision 1 decides it (`"narrowing"` or `"supersede"`).
- *Second promise* — for a bundled one, each promise beyond its title: it **repeats** another requirement (removed here), is **dropped** (not worth a requirement), or moves to a **new requirement** (shown in full with a placeholder ID such as `TOR-08-NEW9`, which gets a real ID when applied; only the tests of that part are pointed at it). A new requirement joins the owning epic (all are Complete) after a fresh agent verifies it against its test.

**How to review.** Answer the Decisions first. Then, for each entry, tick *approve*, tick *skip*, or write what to change on its owner line. **An entry with nothing ticked is applied as proposed** — except one that replaces a procedure when you answer decision 1 with B: it needs *keep the procedure* ticked, or it is left out. Where two answers are ticked, the first of *skip*, *change*, then *keep the procedure* or *supersede* wins over *approve*.

## Summary

- 83 requirements: 8 in feature 01, 14 in feature 03, 3 in feature 04, 5 in feature 05, 4 in feature 06, 31 in feature 08, 18 in feature 09.
- 8 move a second promise to a new requirement (as recommended in decision 2; up to 16 if you choose Split on every row). 28 generalise a When (decision 1). 46 only remove detail (a second promise that repeats another requirement counts here). 1 is recommended *skip* (TOR-06-bPXmWnj: no narrowing wording keeps its title checked). Each entry is counted once, under the first of these that fits.
- 2 decisions need your answer: decision 1 (one yes/no, 30 entries) and decision 2 (one Split-or-Drop or Keep-or-Drop per row, 20 rows). Every entry has a recommendation.
- Not in this list: none. All 83 requirements of the plan's step 15 are Verified, owned by a Complete epic, outside `# Safety`, not disputed, named by at least one test, and in no other open review list. Earlier steps of the plan changed no requirement in this batch; each Current block below is read from the files as they stand now (develop at `d41d83d`).

## Decisions

### 1. Count a replaced procedure as "only removing detail"? (TOR-01-9QIaBsB, TOR-08-6Vzjnrg, TOR-08-6kh4CnB, TOR-08-F0Gau1p, TOR-08-MCIZVXn, TOR-08-NeOMGCI, TOR-08-QNNE1fW, TOR-08-S8MYBHC, TOR-08-TZrQMGu, TOR-08-VHkMu93, TOR-08-Z8HzUrl, TOR-08-bjHma3b, TOR-08-bydYtvm, TOR-08-fX9XW5F, TOR-08-irZrgRw, TOR-08-kX399h8, TOR-08-leBAXoJ, TOR-08-qmHrQZN, TOR-08-rnr0ApF, TOR-08-rxZtbxT, TOR-08-sfJ3IWh, TOR-08-wX5QWUB, TOR-09-7aP7tWP, TOR-09-GFQ80Xs, TOR-09-NtBVF41, TOR-09-RA5qSsd, TOR-09-TpkiHjX, TOR-09-YFn4LMC, TOR-09-do58nOS, TOR-09-qu5yesw)
30 entries replace a spelled-out procedure with the action it performs (for example "clicks the "Retry" button" → "retries", or "types "60" in the "Monthly quota (USD)" input and clicks the "Save" button" → "saves a quota of 60"). The tests still do it the one way they do now. A few also generalise a Given that picks a value ("has picked "2026-09" in the "Month" select" → "has chosen 2026-09").
- **A — yes** (recommended): they are reworded with this list, same IDs, no test's checks change. The Apply adds `generalised_when = "narrowing"` under `[lifecycle]` in `docs/.peak-workflow.toml`.
- **B — no**: add `generalised_when = "supersede"` under `[lifecycle]` in `docs/.peak-workflow.toml`, then answer for each affected entry on its own owner line: **keep the procedure** (the entry drops only its other details, same ID; its "keeping the procedure" block is applied, with control names lifted but the clicks and keys kept) or **supersede** (left out of this batch; each needs its own `/peak-workflow:capture-requirements <TOR>` run in a fresh session, which gives it a new ID, points its tests at it, and has its epic re-check it).
- **Owner:** [x] A  [ ] B

### 2. For each second promise below: make it a requirement of its own, or drop it?
Each row is a promise one requirement makes beyond its title, and that no other requirement makes in the same case. The test that checks it stays either way; only the requirement text changes.
- **Split** — the promise becomes a new requirement with a new ID (its block is in the entry, with a placeholder ID). The Apply writes it into the same feature file, adds a `// Cites <new ID>` comment above the one test that checks it (the only test change), and a fresh agent verifies it before it joins the owning epic. Cost: one new requirement and one verification each.
- **Drop** — the promise leaves the requirement and no requirement makes it any more. The test keeps checking it, but a later change to that behavior needs no Change Record and no one is told it was promised.
- **Keep** (rows 2.1–2.3 and 2.20 only) — the clause stays in the requirement as written; the entry still drops its other details.

| Row | Requirement | Second promise | Answers | Recommended | Owner |
|---|---|---|---|---|---|
| 2.1 | TOR-01-0wIkgxQ | The day's log file starts with the startup record | Keep / Drop | Drop — the file holding the startup record is TOR-01-hKj2s2e's promise (epic 7FjXrOd, not built yet) | [ ] Keep  [x] Drop |
| 2.2 | TOR-01-spPaZpz | Standard output stays empty on an invalid invocation | Keep / Drop | Drop — stdout discipline is TOR-01-6Q14afY's subject; this case adds little | [ ] Keep  [x] Drop |
| 2.3 | TOR-06-WYyXusz | Standard output stays empty when no key is set | Keep / Drop | Drop — same reason as 2.2 | [ ] Keep  [x] Drop |
| 2.4 | TOR-03-eKeTzs6 | durationMs matches the WAV audio (TOR-03-NEW1) | Split / Drop | Split — the skills read durationMs to time video | [x] Split  [ ] Drop |
| 2.5 | TOR-03-ehw1xk6 | Progress messages give audio seconds and cost (TOR-03-NEW2) | Split / Drop | Drop — a person reads the message; no program parses it | [ ] Split  [x] Drop |
| 2.6 | TOR-04-csNgnyQ | A cache hit counts in my_usage at no cost (TOR-04-NEW3) | Split / Drop | Split — usage figures callers and admins rely on | [x] Split  [ ] Drop |
| 2.7 | TOR-06-fTgpl4m | Clips before a failed one stay in the local cache (TOR-06-NEW4) | Split / Drop | Split — it makes "run the same request again" true | [x] Split  [ ] Drop |
| 2.8 | TOR-06-heFgF6C | The stdio server reports the provider's cost per clip (TOR-06-NEW5) | Split / Drop | Split — a solo user pays with their own key and reads it | [x] Split  [ ] Drop |
| 2.9 | TOR-08-JeFRxDI | User Detail rows show time, model, voice, characters, cost, source (TOR-08-NEW6) | Split / Drop | Drop — columns are layout; cost and source stay checked | [ ] Split  [x] Drop |
| 2.10 | TOR-08-RiNk9re | The dashboard footer shows the gateway version (TOR-08-NEW7) | Split / Drop | Drop — the version is declared at GET /version and in the handshake | [ ] Split  [x] Drop |
| 2.11 | TOR-08-fX9XW5F | The theme choice is kept after a reload (TOR-08-NEW8) | Split / Drop | Drop — the library's theme script does it | [ ] Split  [x] Drop |
| 2.12 | TOR-08-iCZ63da | Not Authorized shows no other user's email or figure (TOR-08-NEW9) | Split / Drop | Split — protects other users' data | [x] Split  [ ] Drop |
| 2.13 | TOR-08-kX399h8 | Usage rows show email, spend, quota, characters, clips, hit rate, status (TOR-08-NEW10) | Split / Drop | Drop — columns are layout; status and totals have their own requirements | [ ] Split  [x] Drop |
| 2.14 | TOR-08-rnr0ApF | Going to the current month from Usage's empty state works (TOR-08-NEW11) | Split / Drop | Drop — the offered control stays checked | [ ] Split  [x] Drop |
| 2.15 | TOR-08-sfJ3IWh | User Detail opens on the month chosen on Usage (TOR-08-NEW12) | Split / Drop | Drop — a convenience, redone with one choice | [ ] Split  [x] Drop |
| 2.16 | TOR-08-v8yv7CR | My Usage shows no other user's email (TOR-08-NEW13) | Split / Drop | Split — protects other users' data | [x] Split  [ ] Drop |
| 2.17 | TOR-09-NtBVF41 | A cancelled load says so and offers a retry (TOR-09-NEW14) | Split / Drop | Split — otherwise the screen may show no state after a cancel | [x] Split  [ ] Drop |
| 2.18 | TOR-09-RA5qSsd | An invalid amount leaves the quota unchanged (TOR-09-NEW15) | Split / Drop | Split — guards the quota a user is charged against | [x] Split  [ ] Drop |
| 2.19 | TOR-09-TpkiHjX | The save control is disabled while saving (TOR-09-NEW16) | Split / Drop | Drop — saving the same amount twice gives the same result | [ ] Split  [x] Drop |
| 2.20 | TOR-03-E04hqrD | Every cacheKey of a 2-clip call is 64 hex characters + .wav | Keep / Drop | Drop — the naming rule is TOR-04-lRsfqBV's; its title covers every clip | [ ] Keep  [x] Drop |

A row left unticked takes its recommendation.

## All 83 at a glance

| Requirement | Kinds | Narrowing | Second promise | Tests naming it |
|---|---|---|---|---|
| TOR-01-0wIkgxQ | bundled | yes | decision 2, row 2.1 | GatewayLoggingProcessTests.cs |
| TOR-01-2lmaDWE | diagnostic | yes | — | GatewayStartupRefusalTests.cs |
| TOR-01-9QIaBsB | procedure, bundled | yes, generalised When | repeats another — removed | GatewayLoggingProcessTests.cs |
| TOR-01-B0JJ3Jt | diagnostic | yes | — | DownloadTests.cs |
| TOR-01-EzMqmjt | diagnostic | yes | — | GatewayStartupRefusalTests.cs |
| TOR-01-Ji4u6Ta | diagnostic | yes | — | ValidationTests.cs |
| TOR-01-a1AeUH3 | diagnostic | yes | — | GatewayStartupRefusalTests.cs |
| TOR-01-spPaZpz | diagnostic, bundled | yes | decision 2, row 2.2 | InvalidInvocationTests.cs |
| TOR-03-5607RO5 | diagnostic | yes | — | FailureRecoveryTests.cs |
| TOR-03-A312w2t | diagnostic | yes | — | SecretsInLogTests.cs |
| TOR-03-E04hqrD | bundled | yes | decision 2, row 2.20 | ResultTests.cs |
| TOR-03-FQcysYo | diagnostic | yes | — | FailureRecoveryTests.cs |
| TOR-03-IcVxy00 | diagnostic | yes | — | ValidationTests.cs |
| TOR-03-J5FXU3j | over-constrained | yes | — | ResultTests.cs |
| TOR-03-LeqCLZu | diagnostic | yes | — | ValidationTests.cs |
| TOR-03-eKeTzs6 | bundled | yes | decision 2, row 2.4 | LiveOpenRouterTests.cs, WavTests.cs |
| TOR-03-ehw1xk6 | copy, bundled | yes | decision 2, row 2.5 | ProgressTests.cs |
| TOR-03-eyAaGVV | diagnostic | yes | — | ValidationTests.cs |
| TOR-03-mPpT1yR | diagnostic | yes | — | ValidationTests.cs |
| TOR-03-nt9zDad | diagnostic | yes | — | ValidationTests.cs |
| TOR-03-uMFP7Oc | diagnostic | yes | — | ValidationTests.cs |
| TOR-03-RevSWV4 | copy | yes | — | ResultTests.cs |
| TOR-04-2qCsalR | copy, bundled | yes | repeats another — removed | CachedCallTests.cs, LiveOpenRouterTests.cs |
| TOR-04-bIGlR3O | diagnostic | yes | — | DownloadTests.cs |
| TOR-04-csNgnyQ | bundled | yes | decision 2, row 2.6 | CachedCallTests.cs |
| TOR-05-3cXUiMQ | copy | yes | — | QuotaTests.cs |
| TOR-05-HqJn98D | diagnostic | yes | — | QuotaTests.cs |
| TOR-05-MUV56KT | copy, bundled | yes | repeats another — removed | ChargingTests.cs, CostLookupTests.cs, LiveOpenRouterTests.cs |
| TOR-05-N0KTSFQ | diagnostic | yes | — | QuotaTests.cs |
| TOR-05-zi52cgw | diagnostic | yes | — | QuotaTests.cs |
| TOR-06-WYyXusz | diagnostic, bundled | yes | decision 2, row 2.3 | SoloKeyTests.cs |
| TOR-06-bPXmWnj | diagnostic | no (skip) | — | SoloValidationTests.cs |
| TOR-06-fTgpl4m | diagnostic, bundled | yes | decision 2, row 2.7 | UpstreamTests.cs |
| TOR-06-heFgF6C | bundled | yes | decision 2, row 2.8 | LocalCacheTests.cs |
| TOR-08-0OVqiet | copy | yes | — | MyUsageTests.cs |
| TOR-08-5ZEXDBu | copy, label | yes | — | AdminCacheTests.cs |
| TOR-08-6Vzjnrg | copy, label, procedure | yes, generalised When | — | UserDetailTests.cs |
| TOR-08-6kh4CnB | copy, label, procedure | yes, generalised When | — | MyUsageTests.cs |
| TOR-08-F0Gau1p | copy, label, procedure | yes, generalised When | — | SignInTests.cs |
| TOR-08-JeFRxDI | label, bundled | yes | decision 2, row 2.9 | UserDetailTests.cs |
| TOR-08-MCIZVXn | label | yes, generalised When | — | UserDetailTests.cs |
| TOR-08-NeOMGCI | copy, label | yes, generalised When | — | AdminCacheTests.cs |
| TOR-08-QNNE1fW | copy, label, procedure | yes, generalised When | — | UserDetailServiceTests.cs, UserDetailTests.cs |
| TOR-08-RiNk9re | label, bundled | yes | decision 2, row 2.10 | SignInTests.cs |
| TOR-08-S8MYBHC | copy, label | yes, generalised When | — | AdminUsageTests.cs |
| TOR-08-TZrQMGu | label | yes, generalised When | — | MyUsageTests.cs |
| TOR-08-VHkMu93 | copy, label, procedure | yes, generalised When | copy — removed | AdminCacheTests.cs |
| TOR-08-Z8HzUrl | label | yes, generalised When | — | RolesTests.cs |
| TOR-08-bjHma3b | copy, label, procedure | yes, generalised When | — | UserDetailTests.cs |
| TOR-08-bydYtvm | copy, label | yes, generalised When | — | UserDetailTests.cs |
| TOR-08-fX9XW5F | layout, over-constrained, bundled | yes, generalised When | decision 2, row 2.11 | ThemeTests.cs |
| TOR-08-i1syL2k | label, layout | yes | — | UserDetailTests.cs |
| TOR-08-iCZ63da | copy, label, bundled | yes | decision 2, row 2.12 | RolesTests.cs |
| TOR-08-iUG0WAC | copy, label | yes | — | UserDetailTests.cs |
| TOR-08-irZrgRw | label | yes, generalised When | — | AdminCacheTests.cs |
| TOR-08-kX399h8 | copy, label, procedure, bundled | yes, generalised When | decision 2, row 2.13 | AdminUsageTests.cs |
| TOR-08-leBAXoJ | label, layout | yes, generalised When | — | AdminNavTests.cs |
| TOR-08-nFpaAG7 | label, layout | yes | — | AdminUsageTests.cs |
| TOR-08-nzR0l2p | label | yes | — | AdminUsageTests.cs |
| TOR-08-qmHrQZN | label | yes, generalised When | — | SignInTests.cs |
| TOR-08-rnr0ApF | copy, label, bundled | yes, generalised When | decision 2, row 2.14 | AdminUsageTests.cs |
| TOR-08-rxZtbxT | copy, label | yes, generalised When | — | MyUsageTests.cs |
| TOR-08-sfJ3IWh | label, bundled | yes, generalised When | decision 2, row 2.15 | UserDetailTests.cs |
| TOR-08-v8yv7CR | label, bundled | yes | decision 2, row 2.16 | MyUsageTests.cs |
| TOR-08-wX5QWUB | copy, label, layout | yes, generalised When | — | UserDetailTests.cs |
| TOR-09-7aP7tWP | label, procedure, over-constrained | yes, generalised When | — | UserDetailTests.cs |
| TOR-09-9Orj70T | copy, label | yes | — | UxStatesTests.cs |
| TOR-09-CYbsdon | copy, label | yes | — | UserDetailTests.cs |
| TOR-09-GFQ80Xs | label, over-constrained | yes, generalised When | — | UserDetailTests.cs |
| TOR-09-NtBVF41 | copy, label, layout, bundled | yes, generalised When | decision 2, row 2.17 | UxStatesTests.cs |
| TOR-09-P5YL2JO | label | yes | — | UserDetailTests.cs |
| TOR-09-RA5qSsd | label, diagnostic, procedure, bundled | yes, generalised When | decision 2, row 2.18 | UserDetailTests.cs |
| TOR-09-TpkiHjX | label, procedure, bundled | yes, generalised When | decision 2, row 2.19 | UserDetailTests.cs |
| TOR-09-YFn4LMC | label, procedure, over-constrained | yes, generalised When | — | UserDetailTests.cs |
| TOR-09-ZbKGrFs | copy, label, layout | yes | — | UxStatesTests.cs |
| TOR-09-do58nOS | copy, label, layout | yes, generalised When | — | UserDetailTests.cs |
| TOR-09-dty904j | copy, label | yes | — | UserDetailTests.cs |
| TOR-09-gadlg25 | copy, label | yes | — | UxStatesTests.cs |
| TOR-09-pQcPvui | label | yes | — | UserDetailTests.cs |
| TOR-09-qu5yesw | procedure, over-constrained | yes, generalised When | — | FocusAndContrastTests.cs |
| TOR-09-upSE1xN | copy | yes | — | AdminCacheTests.cs, AdminUsageTests.cs, UxStatesTests.cs |
| TOR-09-9irho1R | copy | yes | — | UserDetailTests.cs |
| TOR-09-hdlqc7J | copy | yes | — | UserDetailTests.cs |

## Entries

### Service foundation — `01-service-foundation.feature.md`

#### TOR-01-0wIkgxQ — The gateway shall emit, as its first log record on startup, an Information record containing its name and semantic version

- **Kinds:** bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-01-0wIkgxQ] The gateway shall emit, as its first log record on startup, an Information record containing its name and semantic version
      Given the gateway is configured with sign-in and an OpenRouter key
      When the gateway is started
      Then the first record written to standard error should match /\[INF\] PeakMediaRemoteMcpServer v\d+\.\d+\.\d+ starting$/
      And the first record of the day's log file under 'logs/' should match the same pattern
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-01-0wIkgxQ] The gateway shall emit, as its first log record on startup, an Information record containing its name and semantic version
      Given the gateway is configured with sign-in and an OpenRouter key
      When the gateway is started
      Then the first record written to standard error should match /\[INF\] PeakMediaRemoteMcpServer v\d+\.\d+\.\d+ starting$/
  ```
- **Removed:**
  - "And the first record of the day's log file under 'logs/' should match the same pattern" → removed (decision 2, row 2.1)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "the day's log file starts with the startup record" — partly repeats TOR-01-hKj2s2e, whose Then checks that the daily file under `logs/` holds the startup record (not that it is the file's first record). TOR-01-hKj2s2e belongs to epic 7FjXrOd (Not Started), so it is not verified yet; its test `GatewayLoggingProcessTests.cs::Daily_file_named_with_utc_date_contains_startup_line` exists. Decision 2, row 2.1: keep the clause or drop it.
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/GatewayLoggingProcessTests.cs:6` — checks the first stderr record (and the file); still checks every clause of Proposed.
- **Recommendation:** Reword as proposed (drop the file clause, decision 2 row 2.1)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-01-2lmaDWE — The gateway shall refuse to start when McpAuth:Enabled is false

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-01-2lmaDWE] The gateway shall refuse to start when McpAuth:Enabled is false
      Given the configuration sets McpAuth:Enabled to false
      And the environment variable OpenRouter__ApiKey is set
      When the gateway is started
      Then the process should exit with a non-zero exit code
      And the standard error should contain the string "McpAuth:Enabled is false. The gateway has no anonymous mode: set McpAuth:Enabled to true and configure the Broker settings, then restart."
      And no request to GET /version should be answered
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-01-2lmaDWE] The gateway shall refuse to start when McpAuth:Enabled is false
      Given the configuration sets McpAuth:Enabled to false
      And the environment variable OpenRouter__ApiKey is set
      When the gateway is started
      Then the process should exit with a non-zero exit code
      And the standard error should say that McpAuth:Enabled is false and the gateway has no anonymous mode, and name the next action: set McpAuth:Enabled to true, configure the Broker settings and restart
      And no request to GET /version should be answered
  ```
- **Removed:**
  - "the standard error should contain the string "McpAuth:Enabled is false. The gateway has no anonymous mode: set McpAuth:Enabled to true and configure the Broker settings, then restart."" → "the standard error should say that McpAuth:Enabled is false and the gateway has no anonymous mode, and name the next action: set McpAuth:Enabled to true, configure the Broker settings and restart"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/GatewayStartupRefusalTests.cs:6` — asserts the exact message; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-01-9QIaBsB — The gateway shall write nothing to standard output

- **Kinds:** procedure, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-01-9QIaBsB] The gateway shall write nothing to standard output
      Given the gateway is started
      When the client sends GET /version and then sends GET /mcp with no Authorization header
      Then the gateway's standard output should be empty
      And the gateway's standard error should contain the startup log record
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-01-9QIaBsB] The gateway shall write nothing to standard output
      Given the gateway is started
      When the gateway serves HTTP requests, including one to /mcp without a token
      Then the gateway's standard output should be empty
  ```
- **Removed:**
  - "When the client sends GET /version and then sends GET /mcp with no Authorization header" → "When the gateway serves HTTP requests, including one to /mcp without a token"
  - "And the gateway's standard error should contain the startup log record" → removed (repeats TOR-01-0wIkgxQ)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-01-9QIaBsB] The gateway shall write nothing to standard output
      Given the gateway is started
      When the client sends GET /version and then sends GET /mcp with no Authorization header
      Then the gateway's standard output should be empty
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "sends GET /version and then sends GET /mcp with no Authorization header" → "serves HTTP requests, including one to /mcp without a token".
- **Second promise:**
  - "the gateway's standard error holds the startup log record" repeats TOR-01-0wIkgxQ — removed. That requirement starts the same gateway and checks that the first stderr record is the startup line, which implies this one.
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/GatewayLoggingProcessTests.cs:110` — sends GET /version and an unauthenticated GET /mcp, checks stdout empty (and stderr); still checks every clause of Proposed, doing the When one concrete way.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-01-B0JJ3Jt — The gateway shall answer a failed request to a non-MCP HTTP endpoint with an RFC 9457 problem-details body whose detail names the problem and the next action

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-01-B0JJ3Jt] The gateway shall answer a failed request to a non-MCP HTTP endpoint with an RFC 9457 problem-details body whose detail names the problem and the next action
      Given the gateway is running
      When the client sends GET /clips/not-a-real-token
      Then the response status should be 404
      And the response Content-Type should be "application/problem+json"
      And the response body should be valid JSON containing the following keys and values:
          | key    | value                                                                          |
          | title  | Not Found                                                                      |
          | status | 404                                                                            |
          | detail | No clip matches this download link. Call synthesize_narration again for a new link. |
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-01-B0JJ3Jt] The gateway shall answer a failed request to a non-MCP HTTP endpoint with an RFC 9457 problem-details body whose detail names the problem and the next action
      Given the gateway is running
      When the client sends GET /clips/not-a-real-token
      Then the response status should be 404
      And the response Content-Type should be "application/problem+json"
      And the response body should be valid JSON with "title" "Not Found" and "status" 404
      And its "detail" should say that no clip matches this download link and name the next action: call synthesize_narration again for a new link
  ```
- **Removed:**
  - "And the response body should be valid JSON containing the following keys and values:" with the table row "| detail | No clip matches this download link. Call synthesize_narration again for a new link. |" → "And the response body should be valid JSON with "title" "Not Found" and "status" 404" / "And its "detail" should say that no clip matches this download link and name the next action: call synthesize_narration again for a new link"
- **Narrowing:** yes (provisional — confirmed when applied); the keys `title` and `status` and their values stay exact (machine-read).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/DownloadTests.cs:72` — asserts status, content type and the three values; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-01-EzMqmjt — The gateway shall refuse to start when the upstream sign-in provider is not configured

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-01-EzMqmjt] The gateway shall refuse to start when the upstream sign-in provider is not configured
      Given the configuration sets McpAuth:Enabled to true
      And the environment variable Broker__UpstreamClientSecret is not set
      And the environment variable OpenRouter__ApiKey is set
      When the gateway is started
      Then the process should exit with a non-zero exit code
      And the standard error should contain the string "Broker__UpstreamClientSecret is not set. Set the OIDC client secret of the organization's sign-in app in the environment and restart."
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-01-EzMqmjt] The gateway shall refuse to start when the upstream sign-in provider is not configured
      Given the configuration sets McpAuth:Enabled to true
      And the environment variable Broker__UpstreamClientSecret is not set
      And the environment variable OpenRouter__ApiKey is set
      When the gateway is started
      Then the process should exit with a non-zero exit code
      And the standard error should say that Broker__UpstreamClientSecret is not set and name the next action: set the OIDC client secret of the organization's sign-in app in the environment and restart
  ```
- **Removed:**
  - "the standard error should contain the string "Broker__UpstreamClientSecret is not set. Set the OIDC client secret of the organization's sign-in app in the environment and restart."" → "the standard error should say that Broker__UpstreamClientSecret is not set and name the next action: set the OIDC client secret of the organization's sign-in app in the environment and restart"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/GatewayStartupRefusalTests.cs:22` — asserts the exact message; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-01-Ji4u6Ta — The gateway shall return every MCP tool failure as a result whose text starts with "ERROR:" and names the problem and the next action

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-01-Ji4u6Ta] The gateway shall return every MCP tool failure as a result whose text starts with "ERROR:" and names the problem and the next action
      Given a signed-in caller holds a gateway access token
      When the caller calls synthesize_narration with an empty 'clips' list
      Then the tool result text should be "ERROR: no clips were given. Send between 1 and 40 clips."
      And the tool result text should not contain an exception type name or a stack trace
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-01-Ji4u6Ta] The gateway shall return every MCP tool failure as a result whose text starts with "ERROR:" and names the problem and the next action
      Given a signed-in caller holds a gateway access token
      When the caller calls synthesize_narration with an empty 'clips' list
      Then the tool result text should start with "ERROR:", say that no clips were given, and name the next action: send at least one clip
      And the tool result text should not contain an exception type name or a stack trace
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: no clips were given. Send between 1 and 40 clips."" → "Then the tool result text should start with "ERROR:", say that no clips were given, and name the next action: send at least one clip" (the 40-clip limit is TOR-03-eyAaGVV's rule)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ValidationTests.cs:114` — asserts the exact text and no stack trace; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-01-a1AeUH3 — The gateway shall refuse to start when the OpenRouter key is not set

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-01-a1AeUH3] The gateway shall refuse to start when the OpenRouter key is not set
      Given the configuration sets McpAuth:Enabled to true with the Broker settings present
      And the environment variable OpenRouter__ApiKey is not set
      When the gateway is started
      Then the process should exit with a non-zero exit code
      And the standard error should contain the string "OpenRouter__ApiKey is not set. Set the organization's OpenRouter key in the environment and restart."
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-01-a1AeUH3] The gateway shall refuse to start when the OpenRouter key is not set
      Given the configuration sets McpAuth:Enabled to true with the Broker settings present
      And the environment variable OpenRouter__ApiKey is not set
      When the gateway is started
      Then the process should exit with a non-zero exit code
      And the standard error should say that OpenRouter__ApiKey is not set and name the next action: set the organization's OpenRouter key in the environment and restart
  ```
- **Removed:**
  - "the standard error should contain the string "OpenRouter__ApiKey is not set. Set the organization's OpenRouter key in the environment and restart."" → "the standard error should say that OpenRouter__ApiKey is not set and name the next action: set the organization's OpenRouter key in the environment and restart"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/GatewayStartupRefusalTests.cs:37` — asserts the exact message; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-01-spPaZpz — The stdio server shall exit with code 2 on an invalid invocation and name the next action on standard error

- **Kinds:** diagnostic, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-01-spPaZpz] The stdio server shall exit with code 2 on an invalid invocation and name the next action on standard error
      Given the user passes the commandline args '--bogus-flag'
      When the stdio server is run
      Then the exit code should be 2
      And the standard error should contain the string "Error: unknown option '--bogus-flag'. Run PeakMediaMcpServer --version, or start it with no arguments to serve MCP over stdio."
      And the standard output should be empty
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-01-spPaZpz] The stdio server shall exit with code 2 on an invalid invocation and name the next action on standard error
      Given the user passes the commandline args '--bogus-flag'
      When the stdio server is run
      Then the exit code should be 2
      And the standard error should contain an "Error:" message that names the unknown option '--bogus-flag' and the next action: run PeakMediaMcpServer --version, or start it with no arguments to serve MCP over stdio
  ```
- **Removed:**
  - "And the standard error should contain the string "Error: unknown option '--bogus-flag'. Run PeakMediaMcpServer --version, or start it with no arguments to serve MCP over stdio."" → "And the standard error should contain an "Error:" message that names the unknown option '--bogus-flag' and the next action: run PeakMediaMcpServer --version, or start it with no arguments to serve MCP over stdio"
  - "And the standard output should be empty" → removed (decision 2, row 2.2)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "standard output stays empty on an invalid invocation" — does not repeat TOR-01-6Q14afY: that requirement checks stdout during a normal MCP session (initialize and tool list), not on an invalid invocation. Decision 2, row 2.2: keep the clause or drop it.
- **Tests:** `tests/PeakMediaMcpServer.Tests/InvalidInvocationTests.cs:6` — asserts exit 2, the exact message and empty stdout; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed (drop the stdout clause, decision 2 row 2.2)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

### Narration — `03-narration.feature.md`

#### TOR-03-5607RO5 — The gateway shall fail a synthesize_narration call with an error naming the clip when OpenRouter does not answer for that clip after one retry

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-03-5607RO5] The gateway shall fail a synthesize_narration call with an error naming the clip when OpenRouter does not answer for that clip after one retry
      Given a signed-in caller under quota
      And the fake OpenRouter answers clips 1 to 4 with audio and never answers for clip 5 within the per-clip timeout
      When the caller calls synthesize_narration with 12 uncached clips
      Then the tool result text should be "ERROR: OpenRouter did not answer for clip 5 of 12 (timeout, retried once). Clips 1–4 are saved; run the same request again to continue."
      And the fake OpenRouter should have received exactly 2 requests for clip 5 and zero requests for clips 6 to 12
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-5607RO5] The gateway shall fail a synthesize_narration call with an error naming the clip when OpenRouter does not answer for that clip after one retry
      Given a signed-in caller under quota
      And the fake OpenRouter answers clips 1 to 4 with audio and never answers for clip 5 within the per-clip timeout
      When the caller calls synthesize_narration with 12 uncached clips
      Then the tool result text should start with "ERROR:", name clip 5 of 12, say that it timed out after one retry, say that clips 1 to 4 are saved, and say that running the same request again continues
      And the fake OpenRouter should have received exactly 2 requests for clip 5 and zero requests for clips 6 to 12
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: OpenRouter did not answer for clip 5 of 12 (timeout, retried once). Clips 1–4 are saved; run the same request again to continue."" → "Then the tool result text should start with "ERROR:", name clip 5 of 12, say that it timed out after one retry, say that clips 1 to 4 are saved, and say that running the same request again continues"
- **Narrowing:** yes (provisional — confirmed when applied); the request counts stay (the title promises one retry, then failure).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/FailureRecoveryTests.cs:26` — asserts the exact text and the request counts; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-A312w2t — The gateway shall report a rejected OpenRouter key without revealing the key

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-03-A312w2t] The gateway shall report a rejected OpenRouter key without revealing the key
      Given the gateway's OpenRouter key is "sk-or-test-SECRET-KEY-123"
      And the fake OpenRouter answers every request with status 401
      When a signed-in caller under quota calls synthesize_narration with one uncached clip
      Then the tool result text should be "ERROR: the gateway's OpenRouter key was rejected. Ask an administrator to check the gateway's key."
      And neither the tool result nor the gateway's log should contain the string "sk-or-test-SECRET-KEY-123"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-A312w2t] The gateway shall report a rejected OpenRouter key without revealing the key
      Given the gateway's OpenRouter key is "sk-or-test-SECRET-KEY-123"
      And the fake OpenRouter answers every request with status 401
      When a signed-in caller under quota calls synthesize_narration with one uncached clip
      Then the tool result text should start with "ERROR:", say that the gateway's OpenRouter key was rejected, and tell the caller to ask an administrator to check it
      And neither the tool result nor the gateway's log should contain the string "sk-or-test-SECRET-KEY-123"
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: the gateway's OpenRouter key was rejected. Ask an administrator to check the gateway's key."" → "Then the tool result text should start with "ERROR:", say that the gateway's OpenRouter key was rejected, and tell the caller to ask an administrator to check it"
- **Narrowing:** yes (provisional — confirmed when applied); the key string is test data and stays.
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/SecretsInLogTests.cs:28` — asserts the exact text and that the key is absent from result and log; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-E04hqrD — The gateway shall return, for every clip, the fields n, cacheKey, durationMs, words, wpm, cached, costUsd, sampleRate and url in one fenced JSON block

- **Kinds:** bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-03-E04hqrD] The gateway shall return, for every clip, the fields n, cacheKey, durationMs, words, wpm, cached, costUsd, sampleRate and url in one fenced JSON block
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with 2 clips
      Then the tool result text should contain exactly one fenced JSON block
      And every clip entry in that block should have exactly the keys "n", "cacheKey", "durationMs", "words", "wpm", "cached", "costUsd", "sampleRate" and "url"
      And every "cacheKey" should match /^[0-9a-f]{64}\.wav$/
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-E04hqrD] The gateway shall return, for every clip, the fields n, cacheKey, durationMs, words, wpm, cached, costUsd, sampleRate and url in one fenced JSON block
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with 2 clips
      Then the tool result text should contain exactly one fenced JSON block
      And every clip entry in that block should have exactly the keys "n", "cacheKey", "durationMs", "words", "wpm", "cached", "costUsd", "sampleRate" and "url"
  ```
- **Removed:**
  - "And every "cacheKey" should match /^[0-9a-f]{64}\.wav$/" → removed (decision 2, row 2.20)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "every cacheKey of the call is 64 lowercase hex characters followed by .wav" — does not strictly repeat TOR-04-lRsfqBV: that requirement makes a one-clip call with a fixed model, voice, style and text and checks that one clip's hash; only its title covers every clip. Decision 2, row 2.20: keep the clause or drop it (Drop recommended: the naming rule is TOR-04-lRsfqBV's, and the cacheKey is a key in this block's own key list).
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ResultTests.cs:5` — asserts one block, the nine keys and the cacheKey shape; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-FQcysYo — The gateway shall report an out-of-credit OpenRouter account without retrying

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-03-FQcysYo] The gateway shall report an out-of-credit OpenRouter account without retrying
      Given a signed-in caller under quota
      And the fake OpenRouter answers every request with status 402
      When the caller calls synthesize_narration with one uncached clip
      Then the tool result text should be "ERROR: the gateway's OpenRouter account is out of credit. Ask an administrator to add credit."
      And the fake OpenRouter should have received exactly 1 request
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-FQcysYo] The gateway shall report an out-of-credit OpenRouter account without retrying
      Given a signed-in caller under quota
      And the fake OpenRouter answers every request with status 402
      When the caller calls synthesize_narration with one uncached clip
      Then the tool result text should start with "ERROR:", say that the gateway's OpenRouter account is out of credit, and tell the caller to ask an administrator to add credit
      And the fake OpenRouter should have received exactly 1 request
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: the gateway's OpenRouter account is out of credit. Ask an administrator to add credit."" → "Then the tool result text should start with "ERROR:", say that the gateway's OpenRouter account is out of credit, and tell the caller to ask an administrator to add credit"
- **Narrowing:** yes (provisional — confirmed when applied); "exactly 1 request" stays (the title promises no retry).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/FailureRecoveryTests.cs:45` — asserts the exact text and one request; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-IcVxy00 — The gateway shall refuse a synthesize_narration call containing a clip with empty text, before any synthesis

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-03-IcVxy00] The gateway shall refuse a synthesize_narration call containing a clip with empty text, before any synthesis
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with 3 clips where clip n=2 has the text "   "
      Then the tool result text should be "ERROR: clip 2 has no text. Give every clip between 1 and 4,000 characters of text."
      And the fake OpenRouter should have received zero requests
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-IcVxy00] The gateway shall refuse a synthesize_narration call containing a clip with empty text, before any synthesis
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with 3 clips where clip n=2 has the text "   "
      Then the tool result text should start with "ERROR:", say that clip 2 has no text, and tell the caller to give every clip text within the allowed length
      And the fake OpenRouter should have received zero requests
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: clip 2 has no text. Give every clip between 1 and 4,000 characters of text."" → "Then the tool result text should start with "ERROR:", say that clip 2 has no text, and tell the caller to give every clip text within the allowed length" (the 4,000-character limit is TOR-03-LeqCLZu's rule)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ValidationTests.cs:47` — asserts the exact text and zero requests; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-J5FXU3j — The gateway shall return no audio bytes in a synthesize_narration result

- **Kinds:** over-constrained
- **Current:**
  ```gherkin
  Scenario: [TOR-03-J5FXU3j] The gateway shall return no audio bytes in a synthesize_narration result
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with 12 clips
      Then every content item of the tool result should be of type "text"
      And the tool result text should be shorter than 20,000 characters
      And the tool result text should not contain a base64 run of 200 or more characters
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-J5FXU3j] The gateway shall return no audio bytes in a synthesize_narration result
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with 12 clips
      Then every content item of the tool result should be of type "text"
      And the tool result text should not contain a base64 run of 200 or more characters
  ```
- **Removed:**
  - "And the tool result text should be shorter than 20,000 characters" → removed (a size bound the title does not promise)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ResultTests.cs:39` — asserts text-only content, the size bound and no base64 run; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed. Differs from the plan's entry: the base64 clause stays as written. Replacing it with "carries no audio data" would ask more than the test checks (audio split into runs shorter than 200 characters passes the test), so it would not be narrowing.
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-LeqCLZu — The gateway shall refuse a synthesize_narration call containing a clip longer than 4,000 characters, before any synthesis

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-03-LeqCLZu] The gateway shall refuse a synthesize_narration call containing a clip longer than 4,000 characters, before any synthesis
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with 3 clips where clip n=3 has 4,001 characters of text
      Then the tool result text should be "ERROR: clip 3 has 4,001 characters and the limit is 4,000. Split it into shorter clips."
      And the fake OpenRouter should have received zero requests
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-LeqCLZu] The gateway shall refuse a synthesize_narration call containing a clip longer than 4,000 characters, before any synthesis
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with 3 clips where clip n=3 has 4,001 characters of text
      Then the tool result text should start with "ERROR:", say that clip 3 has 4,001 characters and the limit is 4,000, and tell the caller to split it into shorter clips
      And the fake OpenRouter should have received zero requests
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: clip 3 has 4,001 characters and the limit is 4,000. Split it into shorter clips."" → "Then the tool result text should start with "ERROR:", say that clip 3 has 4,001 characters and the limit is 4,000, and tell the caller to split it into shorter clips"
- **Narrowing:** yes (provisional — confirmed when applied); the 4,000-character limit stays (business rule).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ValidationTests.cs:72` — asserts the exact text and zero requests; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-eKeTzs6 — The gateway shall deliver each clip as a 16-bit mono 24 kHz WAV file

- **Kinds:** bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-03-eKeTzs6] The gateway shall deliver each clip as a 16-bit mono 24 kHz WAV file
      Given a signed-in caller has received a synthesize_narration result for one clip
      When the caller downloads the clip's "url"
      Then the body should start with a RIFF/WAVE header declaring PCM, 1 channel, 24000 Hz and 16 bits per sample
      And the clip entry's "sampleRate" should be 24000
      And the clip entry's "durationMs" should equal the WAV data length divided by 48 bytes per millisecond, rounded
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-eKeTzs6] The gateway shall deliver each clip as a 16-bit mono 24 kHz WAV file
      Given a signed-in caller has received a synthesize_narration result for one clip
      When the caller downloads the clip's "url"
      Then the body should start with a RIFF/WAVE header declaring PCM, 1 channel, 24000 Hz and 16 bits per sample
      And the clip entry's "sampleRate" should be 24000
  ```
- **Removed:**
  - "And the clip entry's "durationMs" should equal the WAV data length divided by 48 bytes per millisecond, rounded" → removed (decision 2, row 2.4)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "the reported durationMs matches the WAV audio" — behavior of its own; no other live requirement checks it. The peak-media skills read durationMs to time video. Decision 2, row 2.4 (Split recommended). New requirement:
  ```gherkin
  Scenario: [TOR-03-NEW1] The gateway shall report each clip's "durationMs" as the length of its WAV audio in milliseconds
      Given a signed-in caller has received a synthesize_narration result for one clip
      When the caller downloads the clip's "url"
      Then the clip entry's "durationMs" should equal the WAV data length divided by 48 bytes per millisecond, rounded
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.Tests/Narration/WavTests.cs::TOR_03_eKeTzs6_clip_is_16_bit_mono_24khz_wav` (checks both promises: keeps its old cite and adds the new one). `Narration/LiveOpenRouterTests.cs` also checks durationMs against the real upstream, as partial evidence; it gets no new cite.
  - Decided against before? no — no earlier record turned this down (`tor-lifecycle search -- durationMs`: no match).
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/WavTests.cs:5` — checks the header, sampleRate and durationMs; still checks every clause of Proposed. `Narration/LiveOpenRouterTests.cs:12` — real OpenRouter, skipped without a live key; partial evidence (it checks the header and durationMs, not sampleRate).
- **Recommendation:** Reword as proposed, and split the durationMs promise into TOR-03-NEW1 (decision 2, row 2.4)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-ehw1xk6 — The gateway shall send one MCP progress notification per clip while a synthesize_narration call runs

- **Kinds:** copy, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-03-ehw1xk6] The gateway shall send one MCP progress notification per clip while a synthesize_narration call runs
      Given a signed-in caller under quota whose request carries a progress token
      And clips n=1 to n=3 of the 12 clips are in the gateway cache
      When the caller calls synthesize_narration with the 12 clips
      Then the caller should receive exactly 12 progress notifications, with progress 1 to 12 and total 12, before the result
      And the notification for clip 2 should have the message "clip 2/12 cached"
      And the notification for clip 4 should have a message matching /^clip 4\/12 synthesized \(\d+\.\d s audio, \$\d+\.\d{4}\)$/
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-ehw1xk6] The gateway shall send one MCP progress notification per clip while a synthesize_narration call runs
      Given a signed-in caller under quota whose request carries a progress token
      And clips n=1 to n=3 of the 12 clips are in the gateway cache
      When the caller calls synthesize_narration with the 12 clips
      Then the caller should receive exactly 12 progress notifications, with progress 1 to 12 and total 12, before the result
      And the notification for clip 2 should say that clip 2 of 12 was cached
      And the notification for clip 4 should say that clip 4 of 12 was synthesized
  ```
- **Removed:**
  - "And the notification for clip 2 should have the message "clip 2/12 cached"" → "And the notification for clip 2 should say that clip 2 of 12 was cached"
  - "And the notification for clip 4 should have a message matching /^clip 4\/12 synthesized \(\d+\.\d s audio, \$\d+\.\d{4}\)$/" → "And the notification for clip 4 should say that clip 4 of 12 was synthesized" (the audio seconds and cost in the message: decision 2, row 2.5)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "each synthesized clip's progress message also gives its audio seconds and cost" — behavior beyond the title. Decision 2, row 2.5 (Drop recommended: a person reads the message, no program parses it). If split, new requirement:
  ```gherkin
  Scenario: [TOR-03-NEW2] The gateway shall give, in the progress notification of each synthesized clip, the clip's audio length in seconds and its cost
      Given a signed-in caller under quota whose request carries a progress token
      And clips n=1 to n=3 of the 12 clips are in the gateway cache
      When the caller calls synthesize_narration with the 12 clips
      Then the notification for clip 4 should give clip 4's audio length in seconds and its cost in US dollars
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.Tests/Narration/ProgressTests.cs` (the test at line 5 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ProgressTests.cs:5` — asserts the count, progress values and both exact messages; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed; drop the audio-seconds-and-cost detail (decision 2, row 2.5)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-eyAaGVV — The gateway shall refuse a synthesize_narration call with more than 40 clips, before any synthesis

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-03-eyAaGVV] The gateway shall refuse a synthesize_narration call with more than 40 clips, before any synthesis
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with 41 clips
      Then the tool result text should be "ERROR: 41 clips were given and the limit is 40 per call. Split the script into calls of at most 40 clips."
      And the fake OpenRouter should have received zero requests
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-eyAaGVV] The gateway shall refuse a synthesize_narration call with more than 40 clips, before any synthesis
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with 41 clips
      Then the tool result text should start with "ERROR:", say that 41 clips were given and the limit is 40 per call, and tell the caller to split the script into calls of at most 40 clips
      And the fake OpenRouter should have received zero requests
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: 41 clips were given and the limit is 40 per call. Split the script into calls of at most 40 clips."" → "Then the tool result text should start with "ERROR:", say that 41 clips were given and the limit is 40 per call, and tell the caller to split the script into calls of at most 40 clips"
- **Narrowing:** yes (provisional — confirmed when applied); the 40-clip limit stays (business rule).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ValidationTests.cs:60` — asserts the exact text and zero requests; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-mPpT1yR — The gateway shall refuse a synthesize_narration call naming a voice the model does not have, before any synthesis

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-03-mPpT1yR] The gateway shall refuse a synthesize_narration call naming a voice the model does not have, before any synthesis
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with model "google/gemini-3.8-flash-lite-tts", voice "Rasalgeti" and one clip
      Then the tool result text should be "ERROR: unknown voice 'Rasalgeti' for google/gemini-3.8-flash-lite-tts. Call list_voices and pick one of its Gemini voices."
      And the fake OpenRouter should have received zero requests
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-mPpT1yR] The gateway shall refuse a synthesize_narration call naming a voice the model does not have, before any synthesis
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with model "google/gemini-3.8-flash-lite-tts", voice "Rasalgeti" and one clip
      Then the tool result text should start with "ERROR:", name the unknown voice 'Rasalgeti' and the model google/gemini-3.8-flash-lite-tts, and tell the caller to call list_voices and pick one of the model's voices
      And the fake OpenRouter should have received zero requests
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: unknown voice 'Rasalgeti' for google/gemini-3.8-flash-lite-tts. Call list_voices and pick one of its Gemini voices."" → "Then the tool result text should start with "ERROR:", name the unknown voice 'Rasalgeti' and the model google/gemini-3.8-flash-lite-tts, and tell the caller to call list_voices and pick one of the model's voices"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ValidationTests.cs:20` — asserts the exact text and zero requests; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed. Note: TOR-06-bPXmWnj (stdio, same input) quotes this same text; see its entry.
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-nt9zDad — The gateway shall refuse a synthesize_narration call naming a model that is not allowed, before any synthesis

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-03-nt9zDad] The gateway shall refuse a synthesize_narration call naming a model that is not allowed, before any synthesis
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with model "acme/unknown-tts" and one clip
      Then the tool result text should be "ERROR: unknown model 'acme/unknown-tts'. Call list_voices and pick one of its models."
      And the fake OpenRouter should have received zero requests
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-nt9zDad] The gateway shall refuse a synthesize_narration call naming a model that is not allowed, before any synthesis
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with model "acme/unknown-tts" and one clip
      Then the tool result text should start with "ERROR:", name the unknown model 'acme/unknown-tts', and tell the caller to call list_voices and pick one of its models
      And the fake OpenRouter should have received zero requests
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: unknown model 'acme/unknown-tts'. Call list_voices and pick one of its models."" → "Then the tool result text should start with "ERROR:", name the unknown model 'acme/unknown-tts', and tell the caller to call list_voices and pick one of its models"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ValidationTests.cs:8` — asserts the exact text and zero requests; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-uMFP7Oc — The gateway shall refuse the model "fake/tone"

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-03-uMFP7Oc] The gateway shall refuse the model "fake/tone"
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with model "fake/tone" and one clip
      Then the tool result text should be "ERROR: unknown model 'fake/tone'. Call list_voices and pick one of its models."
      And the fake OpenRouter should have received zero requests
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-uMFP7Oc] The gateway shall refuse the model "fake/tone"
      Given a signed-in caller under quota
      When the caller calls synthesize_narration with model "fake/tone" and one clip
      Then the tool result text should start with "ERROR:", name the unknown model 'fake/tone', and tell the caller to call list_voices and pick one of its models
      And the fake OpenRouter should have received zero requests
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: unknown model 'fake/tone'. Call list_voices and pick one of its models."" → "Then the tool result text should start with "ERROR:", name the unknown model 'fake/tone', and tell the caller to call list_voices and pick one of its models"
- **Narrowing:** yes (provisional — confirmed when applied); the model name "fake/tone" stays (machine-read).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ValidationTests.cs:102` — asserts the exact text and zero requests; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed. The plan's alternative (drop it as the same refusal as TOR-03-nt9zDad) is a retire, outside a reword batch: `/peak-workflow:capture-requirements TOR-03-uMFP7Oc retire …` if wanted.
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-03-RevSWV4 — The gateway shall summarize each synthesize_narration result in markdown with the clip count, cached count, cost of the call and median words per minute

- **Kinds:** copy
- **Current:**
  ```gherkin
  Scenario: [TOR-03-RevSWV4] The gateway shall summarize each synthesize_narration result in markdown with the clip count, cached count, cost of the call and median words per minute
      Given a signed-in caller under quota
      And 3 of the 12 clips are in the gateway cache
      And the fake OpenRouter reports a total cost of $0.0284 for the other 9 clips at a median of 127 wpm across the call
      When the caller calls synthesize_narration with the 12 clips
      Then the tool result text should contain the line "12 clips · 3 cached · $0.0284 this call · median 127 wpm"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-03-RevSWV4] The gateway shall summarize each synthesize_narration result in markdown with the clip count, cached count, cost of the call and median words per minute
      Given a signed-in caller under quota
      And 3 of the 12 clips are in the gateway cache
      And the fake OpenRouter reports a total cost of $0.0284 for the other 9 clips at a median of 127 wpm across the call
      When the caller calls synthesize_narration with the 12 clips
      Then the tool result text should contain a summary line giving the clip count 12, the cached count 3, the call's cost $0.0284 and the median of 127 words per minute
  ```
- **Removed:**
  - "Then the tool result text should contain the line "12 clips · 3 cached · $0.0284 this call · median 127 wpm"" → "Then the tool result text should contain a summary line giving the clip count 12, the cached count 3, the call's cost $0.0284 and the median of 127 words per minute"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ResultTests.cs:24` — asserts the exact line; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed (decision 8 of the plan answered Drop: the line's punctuation is copy)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

### Shared audio cache — `04-shared-audio-cache.feature.md`

#### TOR-04-2qCsalR — The gateway shall serve a repeated, unchanged spine entirely from the cache with zero OpenRouter calls

- **Kinds:** copy, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-04-2qCsalR] The gateway shall serve a repeated, unchanged spine entirely from the cache with zero OpenRouter calls
      Given a signed-in caller has synthesized a spine of 12 clips
      When the caller calls synthesize_narration again with the same model, voice, style and texts
      Then the tool result text should contain the line "12 clips · 12 cached · $0.00 this call"
      And every progress notification's message should match /^clip \d+\/12 cached$/
      And the fake OpenRouter should have received zero requests during the second call
      And the caller's month-to-date spend should be unchanged by the second call
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-04-2qCsalR] The gateway shall serve a repeated, unchanged spine entirely from the cache with zero OpenRouter calls
      Given a signed-in caller has synthesized a spine of 12 clips
      When the caller calls synthesize_narration again with the same model, voice, style and texts
      Then the tool result's summary should give 12 clips, 12 cached and a cost of $0.00 for the call
      And every progress notification should say that a clip was cached
      And the fake OpenRouter should have received zero requests during the second call
  ```
- **Removed:**
  - "Then the tool result text should contain the line "12 clips · 12 cached · $0.00 this call"" → "Then the tool result's summary should give 12 clips, 12 cached and a cost of $0.00 for the call"
  - "And every progress notification's message should match /^clip \d+\/12 cached$/" → "And every progress notification should say that a clip was cached"
  - "And the caller's month-to-date spend should be unchanged by the second call" → removed (repeats TOR-04-xYMUNYV)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "the summary and the progress messages report every clip cached" — kept, lifted to their meaning. They do not repeat TOR-03-RevSWV4 or TOR-03-ehw1xk6: those check a mixed call (3 of 12 cached), not an all-cached one. The plan's proposal to replace them with "every clip entry should have "cached": true" is not taken: that clause is not in the current block, so adding it would not be narrowing.
  - "the caller's month-to-date spend is unchanged by a repeated call" repeats TOR-04-xYMUNYV — removed. That requirement repeats the same request and checks that month-to-date spend is unchanged; its Given adds only that the URLs have expired, which does not bear on charging. The independent check agreed that the case differs only in that. (If you read the expired URLs as a different case, tick *change* and keep this line.)
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Usage/CachedCallTests.cs:29` — asserts the exact summary line, every progress message, zero requests and unchanged spend; still checks every clause of Proposed. `Narration/LiveOpenRouterTests.cs:13` — real OpenRouter, skipped without a live key; partial evidence (a one-clip call with no progress notifications and no fake request count).
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-04-bIGlR3O — The gateway shall answer a download of an expired clip URL with 410 Gone and a problem-details body saying to call synthesize_narration again

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-04-bIGlR3O] The gateway shall answer a download of an expired clip URL with 410 Gone and a problem-details body saying to call synthesize_narration again
      Given a signed-in caller has received a clip "url" from synthesize_narration
      When a client sends GET to that url 16 minutes after the result
      Then the response status should be 410
      And the response Content-Type should be "application/problem+json"
      And the response body's "detail" should be "This download link has expired. Call synthesize_narration again with the same request for a new link; cached clips are free."
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-04-bIGlR3O] The gateway shall answer a download of an expired clip URL with 410 Gone and a problem-details body saying to call synthesize_narration again
      Given a signed-in caller has received a clip "url" from synthesize_narration
      When a client sends GET to that url 16 minutes after the result
      Then the response status should be 410
      And the response Content-Type should be "application/problem+json"
      And the response body's "detail" should say that the download link has expired and tell the caller to call synthesize_narration again with the same request for a new link
  ```
- **Removed:**
  - "And the response body's "detail" should be "This download link has expired. Call synthesize_narration again with the same request for a new link; cached clips are free."" → "And the response body's "detail" should say that the download link has expired and tell the caller to call synthesize_narration again with the same request for a new link" ("cached clips are free" is dropped as copy)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/DownloadTests.cs:27` — asserts 410, the content type and the exact detail; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-04-csNgnyQ — The gateway shall serve a clip one caller has synthesized to any other caller from the cache at no cost

- **Kinds:** bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-04-csNgnyQ] The gateway shall serve a clip one caller has synthesized to any other caller from the cache at no cost
      Given caller "pat@example.com" has synthesized a clip with a given model, voice, style and text
      When caller "sam@example.com" calls synthesize_narration with the same model, voice, style and text
      Then the clip entry should have "cached": true and "costUsd": 0
      And the fake OpenRouter should have received zero requests during the second call
      And "sam@example.com"'s my_usage should show spent "$0.00" and cache hits "1"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-04-csNgnyQ] The gateway shall serve a clip one caller has synthesized to any other caller from the cache at no cost
      Given caller "pat@example.com" has synthesized a clip with a given model, voice, style and text
      When caller "sam@example.com" calls synthesize_narration with the same model, voice, style and text
      Then the clip entry should have "cached": true and "costUsd": 0
      And the fake OpenRouter should have received zero requests during the second call
  ```
- **Removed:**
  - "And "sam@example.com"'s my_usage should show spent "$0.00" and cache hits "1"" → removed (decision 2, row 2.6)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "a clip served from the cache counts in my_usage as a cache hit and adds nothing to spend" — behavior of its own. TOR-05-bLVMjT4 shows cache hits through my_usage but seeds the count, so it does not check the counting. Decision 2, row 2.6 (Split recommended). New requirement:
  ```gherkin
  Scenario: [TOR-04-NEW3] The gateway shall count a clip served from the cache as a cache hit in the caller's my_usage, adding nothing to their spend
      Given caller "pat@example.com" has synthesized a clip with a given model, voice, style and text
      When caller "sam@example.com" calls synthesize_narration with the same model, voice, style and text
      Then "sam@example.com"'s my_usage should show spent "$0.00" and cache hits "1"
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.Tests/Usage/CachedCallTests.cs` (the test at line 5 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down (`tor-lifecycle search -- cache hits`: only unrelated word matches).
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Usage/CachedCallTests.cs:5` — asserts cached, costUsd 0, zero requests and the my_usage values; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed, and split the my_usage promise into TOR-04-NEW3 (decision 2, row 2.6)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

### Quotas and usage — `05-quotas-and-usage.feature.md`

#### TOR-05-3cXUiMQ — The gateway shall let a call that starts under quota run to completion and shall note in its result when the caller is then over quota

- **Kinds:** copy
- **Current:**
  ```gherkin
  Scenario: [TOR-05-3cXUiMQ] The gateway shall let a call that starts under quota run to completion and shall note in its result when the caller is then over quota
      Given a signed-in caller has spent $24.80 of a $25.00 quota this month
      And the fake OpenRouter reports a total cost of $0.52 for the clips of the call
      When the caller calls synthesize_narration with those uncached clips
      Then every clip should be synthesized and the tool result text should not start with "ERROR:"
      And the tool result text should contain "You are now over your monthly quota ($25.32 of $25.00)."
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-05-3cXUiMQ] The gateway shall let a call that starts under quota run to completion and shall note in its result when the caller is then over quota
      Given a signed-in caller has spent $24.80 of a $25.00 quota this month
      And the fake OpenRouter reports a total cost of $0.52 for the clips of the call
      When the caller calls synthesize_narration with those uncached clips
      Then every clip should be synthesized and the tool result text should not start with "ERROR:"
      And the tool result text should note that the caller is now over their monthly quota, giving $25.32 spent of $25.00
  ```
- **Removed:**
  - "And the tool result text should contain "You are now over your monthly quota ($25.32 of $25.00)."" → "And the tool result text should note that the caller is now over their monthly quota, giving $25.32 spent of $25.00"
- **Narrowing:** yes (provisional — confirmed when applied); 'should not start with "ERROR:"' stays (declared format).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Usage/QuotaTests.cs:19` — asserts every clip synthesized, no ERROR prefix and the exact note; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-05-HqJn98D — The gateway shall refuse synthesize_narration when the caller's month-to-date spend equals their quota exactly

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-05-HqJn98D] The gateway shall refuse synthesize_narration when the caller's month-to-date spend equals their quota exactly
      Given the current time is 2026-11-12 10:00 UTC
      And a signed-in caller has spent exactly $25.00 of a $25.00 quota this month
      When the caller calls synthesize_narration with one uncached clip
      Then the tool result text should be "ERROR: monthly quota of $25.00 reached ($25.00 spent this month). Try again after 2026-12-01 00:00 UTC or ask an administrator to raise your quota."
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-05-HqJn98D] The gateway shall refuse synthesize_narration when the caller's month-to-date spend equals their quota exactly
      Given the current time is 2026-11-12 10:00 UTC
      And a signed-in caller has spent exactly $25.00 of a $25.00 quota this month
      When the caller calls synthesize_narration with one uncached clip
      Then the tool result text should start with "ERROR:" and say that the monthly quota of $25.00 is reached with $25.00 spent this month
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: monthly quota of $25.00 reached ($25.00 spent this month). Try again after 2026-12-01 00:00 UTC or ask an administrator to raise your quota."" → "Then the tool result text should start with "ERROR:" and say that the monthly quota of $25.00 is reached with $25.00 spent this month" (the reset time and the administrator are TOR-05-N0KTSFQ's to name; this title promises only the refusal at exact equality)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Usage/QuotaTests.cs:56` — asserts the exact text; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-05-MUV56KT — The gateway shall charge the caller the real cost OpenRouter reports for each synthesized clip

- **Kinds:** copy, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-05-MUV56KT] The gateway shall charge the caller the real cost OpenRouter reports for each synthesized clip
      Given a signed-in caller with no usage this month
      And the fake OpenRouter reports generation costs of $0.0031, $0.0042 and $0.0027 for three clips
      When the caller calls synthesize_narration with those three uncached clips
      Then the clip entries' "costUsd" should be 0.0031, 0.0042 and 0.0027
      And the tool result's summary should show "$0.0100 this call"
      And the caller's my_usage should show spent "$0.01" and clips synthesized "3"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-05-MUV56KT] The gateway shall charge the caller the real cost OpenRouter reports for each synthesized clip
      Given a signed-in caller with no usage this month
      And the fake OpenRouter reports generation costs of $0.0031, $0.0042 and $0.0027 for three clips
      When the caller calls synthesize_narration with those three uncached clips
      Then the clip entries' "costUsd" should be 0.0031, 0.0042 and 0.0027
      And the caller's my_usage should show spent "$0.01" and clips synthesized "3"
  ```
- **Removed:**
  - "And the tool result's summary should show "$0.0100 this call"" → removed (repeats TOR-03-RevSWV4)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "the result's summary shows the call's cost" repeats TOR-03-RevSWV4 — removed. That requirement checks that the summary line gives the call's cost as the total OpenRouter reports, on a synthesize_narration result; the 3 cached clips in its Given do not change what the cost figure must show.
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Usage/ChargingTests.cs:10` — asserts the three costUsd values, the summary and the my_usage values; `Narration/CostLookupTests.cs:5` (in part); `Narration/LiveOpenRouterTests.cs:13` — real OpenRouter, skipped without a live key. ChargingTests still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-05-N0KTSFQ — The gateway shall refuse synthesize_narration before any synthesis when the caller's month-to-date spend exceeds their quota, naming the spend, the quota and the reset time

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-05-N0KTSFQ] The gateway shall refuse synthesize_narration before any synthesis when the caller's month-to-date spend exceeds their quota, naming the spend, the quota and the reset time
      Given the current time is 2026-11-12 10:00 UTC
      And a signed-in caller has spent $25.32 of a $25.00 quota this month
      When the caller calls synthesize_narration with one uncached clip
      Then the tool result text should be "ERROR: monthly quota of $25.00 reached ($25.32 spent this month). Try again after 2026-12-01 00:00 UTC or ask an administrator to raise your quota."
      And the fake OpenRouter should have received zero requests
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-05-N0KTSFQ] The gateway shall refuse synthesize_narration before any synthesis when the caller's month-to-date spend exceeds their quota, naming the spend, the quota and the reset time
      Given the current time is 2026-11-12 10:00 UTC
      And a signed-in caller has spent $25.32 of a $25.00 quota this month
      When the caller calls synthesize_narration with one uncached clip
      Then the tool result text should start with "ERROR:", say that the monthly quota of $25.00 is reached with $25.32 spent this month, name the reset time 2026-12-01 00:00 UTC, and say to ask an administrator to raise the quota
      And the fake OpenRouter should have received zero requests
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: monthly quota of $25.00 reached ($25.32 spent this month). Try again after 2026-12-01 00:00 UTC or ask an administrator to raise your quota."" → "Then the tool result text should start with "ERROR:", say that the monthly quota of $25.00 is reached with $25.32 spent this month, name the reset time 2026-12-01 00:00 UTC, and say to ask an administrator to raise the quota"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Usage/QuotaTests.cs:39` — asserts the exact text and zero requests; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-05-zi52cgw — The gateway shall refuse an over-quota caller even when every clip of the call is already cached

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-05-zi52cgw] The gateway shall refuse an over-quota caller even when every clip of the call is already cached
      Given a signed-in caller has spent $25.32 of a $25.00 quota this month
      And every clip of the call is in the gateway cache
      When the caller calls synthesize_narration with those clips
      Then the tool result text should start with "ERROR: monthly quota of $25.00 reached"
      And the tool result should contain no clip URL
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-05-zi52cgw] The gateway shall refuse an over-quota caller even when every clip of the call is already cached
      Given a signed-in caller has spent $25.32 of a $25.00 quota this month
      And every clip of the call is in the gateway cache
      When the caller calls synthesize_narration with those clips
      Then the tool result text should start with "ERROR:" and say that the monthly quota of $25.00 is reached
      And the tool result should contain no clip URL
  ```
- **Removed:**
  - "Then the tool result text should start with "ERROR: monthly quota of $25.00 reached"" → "Then the tool result text should start with "ERROR:" and say that the monthly quota of $25.00 is reached"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Usage/QuotaTests.cs:71` — asserts the text start and no clip URL; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

### Stdio server — `06-stdio-server.feature.md`

#### TOR-06-WYyXusz — The stdio server shall exit with code 1 and name the fix on standard error when no OpenRouter key is set

- **Kinds:** diagnostic, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-06-WYyXusz] The stdio server shall exit with code 1 and name the fix on standard error when no OpenRouter key is set
      Given neither PEAK_MEDIA_OPENROUTER_API_KEY nor TTS_OPENROUTER_API_KEY is set in the environment
      When the stdio server is started with no commandline args
      Then the standard error should contain the string "Error: PEAK_MEDIA_OPENROUTER_API_KEY is not set. Export your OpenRouter key and restart."
      And the exit code should be 1
      And the standard output should be empty
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-06-WYyXusz] The stdio server shall exit with code 1 and name the fix on standard error when no OpenRouter key is set
      Given neither PEAK_MEDIA_OPENROUTER_API_KEY nor TTS_OPENROUTER_API_KEY is set in the environment
      When the stdio server is started with no commandline args
      Then the standard error should contain an "Error:" message that names the missing PEAK_MEDIA_OPENROUTER_API_KEY and says to export the OpenRouter key and restart
      And the exit code should be 1
  ```
- **Removed:**
  - "Then the standard error should contain the string "Error: PEAK_MEDIA_OPENROUTER_API_KEY is not set. Export your OpenRouter key and restart."" → "Then the standard error should contain an "Error:" message that names the missing PEAK_MEDIA_OPENROUTER_API_KEY and says to export the OpenRouter key and restart"
  - "And the standard output should be empty" → removed (decision 2, row 2.3)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "standard output stays empty when no key is set" — does not repeat TOR-01-6Q14afY, which checks stdout during a normal MCP session with a key set. Decision 2, row 2.3: keep the clause or drop it.
- **Tests:** `tests/PeakMediaMcpServer.Tests/SoloNarration/SoloKeyTests.cs:6` — asserts the exact message, exit 1 and empty stdout; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed (drop the stdout clause, decision 2 row 2.3)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-06-bPXmWnj — The stdio server shall refuse invalid synthesize_narration input with the same error text as the gateway

- **Kinds:** diagnostic
- **Current:**
  ```gherkin
  Scenario: [TOR-06-bPXmWnj] The stdio server shall refuse invalid synthesize_narration input with the same error text as the gateway
      Given PEAK_MEDIA_OPENROUTER_API_KEY is set
      When the client calls synthesize_narration with model "google/gemini-3.8-flash-lite-tts", voice "Rasalgeti" and one clip
      Then the tool result text should be "ERROR: unknown voice 'Rasalgeti' for google/gemini-3.8-flash-lite-tts. Call list_voices and pick one of its Gemini voices."
      And the fake OpenRouter should have received zero requests
  ```
- **Proposed:** no change — the block stays as it is (see Narrowing).
- **Removed:**
  - nothing — the block stays as it is
- **Narrowing:** no — the title promises *the same* error text as the gateway, and the one citing test proves that only by asserting the literal both servers share. A Then such as "the text should equal the gateway's text for the same call" asks for a comparison this test does not make, so it would not be narrowing; a Then that only names the voice and model would no longer check the title..
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaMcpServer.Tests/SoloNarration/SoloValidationTests.cs:6` — asserts the exact gateway text and zero requests.
- **Recommendation:** Skip. Leave it as written. If you want the literal out of it, supersede it on its own: `/peak-workflow:capture-requirements TOR-06-bPXmWnj` with a Then that compares the stdio text with the gateway's for the same call, and a test that calls both servers.
- **Owner:** [ ] approve  [x] skip  [ ] change: 

#### TOR-06-fTgpl4m — The stdio server shall retry a clip once on a timeout or 5xx answer and then fail with an error naming the clip

- **Kinds:** diagnostic, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-06-fTgpl4m] The stdio server shall retry a clip once on a timeout or 5xx answer and then fail with an error naming the clip
      Given PEAK_MEDIA_OPENROUTER_API_KEY is set
      And the fake OpenRouter answers clip 1 with audio and every request for clip 2 with status 503
      When the client calls synthesize_narration with 3 uncached clips
      Then the tool result text should be "ERROR: OpenRouter did not answer for clip 2 of 3 (HTTP 503, retried once). Clip 1 is saved; run the same request again to continue."
      And the fake OpenRouter should have received exactly 2 requests for clip 2
      And a WAV file for clip 1 should exist in the local cache directory
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-06-fTgpl4m] The stdio server shall retry a clip once on a timeout or 5xx answer and then fail with an error naming the clip
      Given PEAK_MEDIA_OPENROUTER_API_KEY is set
      And the fake OpenRouter answers clip 1 with audio and every request for clip 2 with status 503
      When the client calls synthesize_narration with 3 uncached clips
      Then the tool result text should start with "ERROR:", name clip 2 of 3 and the HTTP 503 answer, say that it was retried once, say that clip 1 is saved, and say that running the same request again continues
      And the fake OpenRouter should have received exactly 2 requests for clip 2
  ```
- **Removed:**
  - "Then the tool result text should be "ERROR: OpenRouter did not answer for clip 2 of 3 (HTTP 503, retried once). Clip 1 is saved; run the same request again to continue."" → "Then the tool result text should start with "ERROR:", name clip 2 of 3 and the HTTP 503 answer, say that it was retried once, say that clip 1 is saved, and say that running the same request again continues"
  - "And a WAV file for clip 1 should exist in the local cache directory" → removed (decision 2, row 2.7)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "clips synthesized before the failed one stay in the local cache" — behavior of its own; it is what makes "run the same request again to continue" true. Decision 2, row 2.7 (Split recommended). New requirement:
  ```gherkin
  Scenario: [TOR-06-NEW4] The stdio server shall keep in the local cache the clips it synthesized before a clip that failed
      Given PEAK_MEDIA_OPENROUTER_API_KEY is set
      And the fake OpenRouter answers clip 1 with audio and every request for clip 2 with status 503
      When the client calls synthesize_narration with 3 uncached clips
      Then a WAV file for clip 1 should exist in the local cache directory
  ```
  - Tests of that part: `tests/PeakMediaMcpServer.Tests/SoloNarration/UpstreamTests.cs` (the test at line 39 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaMcpServer.Tests/SoloNarration/UpstreamTests.cs:39` — asserts the exact text, 2 requests for clip 2 and clip 1's WAV; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed, and split the saved-clips promise into TOR-06-NEW4 (decision 2, row 2.7)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-06-heFgF6C — The stdio server shall write each clip into the local cache directory under its cacheKey and return its path in place of a url

- **Kinds:** bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-06-heFgF6C] The stdio server shall write each clip into the local cache directory under its cacheKey and return its path in place of a url
      Given PEAK_MEDIA_OPENROUTER_API_KEY is set and PEAK_MEDIA_TTS_CACHE is not set
      And the user's home directory is H
      When the client calls synthesize_narration with 2 uncached clips
      Then every clip entry should have a "path" equal to "H/.cache/peak-media/tts/" followed by its "cacheKey"
      And no clip entry should have a "url"
      And a valid 16-bit mono 24 kHz WAV file should exist at every "path"
      And every clip entry should have a "costUsd" equal to the cost the fake OpenRouter reported
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-06-heFgF6C] The stdio server shall write each clip into the local cache directory under its cacheKey and return its path in place of a url
      Given PEAK_MEDIA_OPENROUTER_API_KEY is set and PEAK_MEDIA_TTS_CACHE is not set
      And the user's home directory is H
      When the client calls synthesize_narration with 2 uncached clips
      Then every clip entry should have a "path" equal to "H/.cache/peak-media/tts/" followed by its "cacheKey"
      And no clip entry should have a "url"
      And a valid 16-bit mono 24 kHz WAV file should exist at every "path"
  ```
- **Removed:**
  - "And every clip entry should have a "costUsd" equal to the cost the fake OpenRouter reported" → removed (decision 2, row 2.8)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "the stdio server reports, per clip, the cost OpenRouter reported" — behavior of its own. TOR-06-PY6kH1r checks only that the stdio clip entry has the same keys as the gateway's, not the cost value. Decision 2, row 2.8 (Split recommended: a solo user pays with their own key and reads this field). New requirement:
  ```gherkin
  Scenario: [TOR-06-NEW5] The stdio server shall report for each synthesized clip the cost OpenRouter reported for it
      Given PEAK_MEDIA_OPENROUTER_API_KEY is set and PEAK_MEDIA_TTS_CACHE is not set
      When the client calls synthesize_narration with 2 uncached clips
      Then every clip entry should have a "costUsd" equal to the cost the fake OpenRouter reported
  ```
  - Tests of that part: `tests/PeakMediaMcpServer.Tests/SoloNarration/LocalCacheTests.cs` (the test at line 6 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down (`tor-lifecycle search -- costUsd`: no match).
- **Tests:** `tests/PeakMediaMcpServer.Tests/SoloNarration/LocalCacheTests.cs:6` — asserts path, no url, the WAV and costUsd; still checks every clause of Proposed. On this Windows machine the stdio cache tests that rely on the home directory fail today (step 2a's Done line: HOME is ignored); if this one does, the Apply leaves this entry out until it runs where the test passes.
- **Recommendation:** Reword as proposed, and split the cost promise into TOR-06-NEW5 (decision 2, row 2.8)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

### Usage dashboard — `08-usage-dashboard.feature.md`

#### TOR-08-0OVqiet — The dashboard shall show a quota notice on My Usage (S-01) when the person's spend has reached their quota

- **Kinds:** copy
- **Current:**
  ```gherkin
  Scenario: [TOR-08-0OVqiet] The dashboard shall show a quota notice on My Usage (S-01) when the person's spend has reached their quota
      Given the current time is 2026-11-12 10:00 UTC
      And "pat@example.com" has spent $25.32 of a $25.00 quota this month
      When the person views My Usage (S-01)
      Then the page should contain the text "You have reached your monthly quota ($25.32 of $25.00). Narration is paused until 2026-12-01 00:00 UTC. Ask an administrator to raise your quota."
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-0OVqiet] The dashboard shall show a quota notice on My Usage (S-01) when the person's spend has reached their quota
      Given the current time is 2026-11-12 10:00 UTC
      And "pat@example.com" has spent $25.32 of a $25.00 quota this month
      When the person views My Usage (S-01)
      Then the page should show a notice that the person has reached their monthly quota, giving $25.32 spent of $25.00, saying that narration is paused until 2026-12-01 00:00 UTC, and saying that an administrator can raise the quota
  ```
- **Removed:**
  - "Then the page should contain the text "You have reached your monthly quota ($25.32 of $25.00). Narration is paused until 2026-12-01 00:00 UTC. Ask an administrator to raise your quota."" → "Then the page should show a notice that the person has reached their monthly quota, giving $25.32 spent of $25.00, saying that narration is paused until 2026-12-01 00:00 UTC, and saying that an administrator can raise the quota"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/MyUsageTests.cs:70` — asserts the exact notice; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-08-5ZEXDBu — The dashboard shall show an empty state on Cache (S-04) when the cache holds no clips

- **Kinds:** copy, label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-5ZEXDBu] The dashboard shall show an empty state on Cache (S-04) when the cache holds no clips
      Given an administrator is signed in and the cache holds no clips
      When the administrator views Cache (S-04)
      Then the main content region should contain the text "The cache is empty" and "Clips appear here after the first narration request."
      And the main content region should contain a "Refresh" button
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-5ZEXDBu] The dashboard shall show an empty state on Cache (S-04) when the cache holds no clips
      Given an administrator is signed in and the cache holds no clips
      When the administrator views Cache (S-04)
      Then the main content region should show an empty state saying that the cache is empty and that clips appear after the first narration request
      And it should offer a control that refreshes the figures
  ```
- **Removed:**
  - "Then the main content region should contain the text "The cache is empty" and "Clips appear here after the first narration request."" → "Then the main content region should show an empty state saying that the cache is empty and that clips appear after the first narration request"
  - "And the main content region should contain a "Refresh" button" → "And it should offer a control that refreshes the figures"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/AdminCacheTests.cs:51` — asserts both texts and the Refresh button; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-08-6Vzjnrg — The dashboard shall clear a user's quota override when an administrator confirms "Use default" on User Detail (S-03)

- **Kinds:** copy, label, procedure
- **Current:**
  ```gherkin
  Scenario: [TOR-08-6Vzjnrg] The dashboard shall clear a user's quota override when an administrator confirms "Use default" on User Detail (S-03)
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator clicks the "Use default…" button and then the "Use default" button in the confirmation dialog
      Then the page should contain the text "Quota reset to the default ($25.00/month)."
      And "pat@example.com"'s my_usage result should show quota "$25.00"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-6Vzjnrg] The dashboard shall clear a user's quota override when an administrator resets it to the default on User Detail (S-03) and confirms
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator resets the quota of "pat@example.com" to the default and confirms
      Then the page should confirm in text that the quota is back to the default of $25.00 a month
      And "pat@example.com"'s my_usage result should show quota "$25.00"
  ```
- **Removed:**
  - title "when an administrator confirms "Use default" on User Detail (S-03)" → "when an administrator resets it to the default on User Detail (S-03) and confirms"
  - "When the administrator clicks the "Use default…" button and then the "Use default" button in the confirmation dialog" → "When the administrator resets the quota of "pat@example.com" to the default and confirms"
  - "Then the page should contain the text "Quota reset to the default ($25.00/month)."" → "Then the page should confirm in text that the quota is back to the default of $25.00 a month"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-6Vzjnrg] The dashboard shall clear a user's quota override when an administrator resets it to the default on User Detail (S-03) and confirms
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator clicks the control that resets the quota to the default and then the confirming control in the dialog
      Then the page should confirm in text that the quota is back to the default of $25.00 a month
      And "pat@example.com"'s my_usage result should show quota "$25.00"
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "clicks the "Use default…" button and then the "Use default" button in the confirmation dialog" → "resets the quota of "pat@example.com" to the default and confirms".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:283` — clicks both buttons, asserts the exact confirmation and my_usage $25.00; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-6kh4CnB — The dashboard shall return My Usage (S-01) to the current month when the "Go to current month" button is used

- **Kinds:** copy, label, procedure
- **Current:**
  ```gherkin
  Scenario: [TOR-08-6kh4CnB] The dashboard shall return My Usage (S-01) to the current month when the "Go to current month" button is used
      Given the current month is 2026-11 and "pat@example.com" has usage in 2026-11 and none in 2026-09
      And the person has picked "2026-09" in the "Month" select and sees "No usage in 2026-09"
      When the person clicks the "Go to current month" button
      Then the "Month" select should show "2026-11"
      And the stat cards should be visible
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-6kh4CnB] The dashboard shall return My Usage (S-01) to the current month when the person chooses to go to the current month
      Given the current month is 2026-11 and "pat@example.com" has usage in 2026-11 and none in 2026-09
      And the person has chosen 2026-09 and sees the empty state for 2026-09
      When the person goes to the current month
      Then the chosen month should be 2026-11
      And the stat cards should be visible
  ```
- **Removed:**
  - title "when the "Go to current month" button is used" → "when the person chooses to go to the current month"
  - "And the person has picked "2026-09" in the "Month" select and sees "No usage in 2026-09"" → "And the person has chosen 2026-09 and sees the empty state for 2026-09"
  - "When the person clicks the "Go to current month" button" → "When the person goes to the current month"
  - "Then the "Month" select should show "2026-11"" → "Then the chosen month should be 2026-11"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-6kh4CnB] The dashboard shall return My Usage (S-01) to the current month when the person chooses to go to the current month
      Given the current month is 2026-11 and "pat@example.com" has usage in 2026-11 and none in 2026-09
      And the person has picked 2026-09 in the month select and sees the empty state for 2026-09
      When the person clicks the control that goes to the current month
      Then the chosen month should be 2026-11
      And the stat cards should be visible
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "has picked "2026-09" in the "Month" select" → "has chosen 2026-09"; "clicks the "Go to current month" button" → "goes to the current month".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/MyUsageTests.cs:88` — picks 2026-09, clicks the button, asserts the select shows 2026-11 and the cards; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-F0Gau1p — The dashboard shall end the browser session and show Signed Out (S-06) when the "Sign out" button is used

- **Kinds:** copy, label, procedure
- **Current:**
  ```gherkin
  Scenario: [TOR-08-F0Gau1p] The dashboard shall end the browser session and show Signed Out (S-06) when the "Sign out" button is used
      Given "pat@example.com" is signed in and is on My Usage (S-01)
      When the person clicks the "Sign out" button in the app header
      Then the browser should show Signed Out (S-06) with the text "You are signed out" and a "Sign in" link
      And opening the gateway's "/" afterwards should redirect to the OIDC provider's sign-in page
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-F0Gau1p] The dashboard shall end the browser session and show Signed Out (S-06) when the person signs out
      Given "pat@example.com" is signed in and is on My Usage (S-01)
      When the person signs out
      Then the browser should show Signed Out (S-06), saying that the person is signed out and offering a way to sign in again
      And opening the gateway's "/" afterwards should redirect to the OIDC provider's sign-in page
  ```
- **Removed:**
  - title "when the "Sign out" button is used" → "when the person signs out"
  - "When the person clicks the "Sign out" button in the app header" → "When the person signs out"
  - "Then the browser should show Signed Out (S-06) with the text "You are signed out" and a "Sign in" link" → "Then the browser should show Signed Out (S-06), saying that the person is signed out and offering a way to sign in again"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-F0Gau1p] The dashboard shall end the browser session and show Signed Out (S-06) when the person signs out
      Given "pat@example.com" is signed in and is on My Usage (S-01)
      When the person clicks the control that signs out
      Then the browser should show Signed Out (S-06), saying that the person is signed out and offering a way to sign in again
      And opening the gateway's "/" afterwards should redirect to the OIDC provider's sign-in page
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "clicks the "Sign out" button in the app header" → "signs out".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/SignInTests.cs:61` — clicks Sign out in the header, asserts S-06, its text and link, and the redirect; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-JeFRxDI — The dashboard shall list on User Detail (S-03) one row per clip of the user's month, newest first, without the narration text

- **Kinds:** label, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-08-JeFRxDI] The dashboard shall list on User Detail (S-03) one row per clip of the user's month, newest first, without the narration text
      Given an administrator is signed in
      And "pat@example.com" requested in 2026-11 a clip with the text "Zebra-quartz-lantern-7391 is the marker sentence." and later the same clip again as a cache hit
      When the administrator views User Detail (S-03) for "pat@example.com" and "2026-11"
      Then the table should have the column headers "Time (UTC)", "Model", "Voice", "Characters", "Cost" and "Source"
      And the first row's Source should be "cached" with Cost "$0.00" and the second row's Source should be "synthesized"
      And the page should not contain the string "Zebra-quartz-lantern-7391"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-JeFRxDI] The dashboard shall list on User Detail (S-03) one row per clip of the user's month, newest first, without the narration text
      Given an administrator is signed in
      And "pat@example.com" requested in 2026-11 a clip with the text "Zebra-quartz-lantern-7391 is the marker sentence." and later the same clip again as a cache hit
      When the administrator views User Detail (S-03) for "pat@example.com" and "2026-11"
      Then the first row should be the later request, shown as cached at a cost of $0.00, and the second row the earlier one, shown as synthesized
      And the page should not contain the string "Zebra-quartz-lantern-7391"
  ```
- **Removed:**
  - "Then the table should have the column headers "Time (UTC)", "Model", "Voice", "Characters", "Cost" and "Source"" → removed (decision 2, row 2.9)
  - "And the first row's Source should be "cached" with Cost "$0.00" and the second row's Source should be "synthesized"" → "Then the first row should be the later request, shown as cached at a cost of $0.00, and the second row the earlier one, shown as synthesized"
- **Narrowing:** yes (provisional — confirmed when applied); "cached" / "synthesized" are display labels of a machine value and $0.00 is the free-cache-hit rule, so both stay in meaning.
- **Second promise:**
  - "each row shows the clip's time (UTC), model, voice, characters, cost and source" — what each row shows, beyond the title. Decision 2, row 2.9 (Drop recommended: the columns are layout, kept in `ux/screens.md` and the test; cost and source stay checked above). If split, new requirement:
  ```gherkin
  Scenario: [TOR-08-NEW6] The dashboard shall show for each clip on User Detail (S-03) its time in UTC, model, voice, characters, cost and whether it was synthesized or cached
      Given an administrator is signed in
      And "pat@example.com" requested a clip in 2026-11
      When the administrator views User Detail (S-03) for "pat@example.com" and "2026-11"
      Then the table should have a column for each of the clip's time (UTC), model, voice, characters, cost and source
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs` (the test at line 104 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:104` — asserts the headers, both rows' Source and Cost, and the marker's absence; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed; drop the column list (decision 2, row 2.9)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-08-MCIZVXn — The dashboard shall show on User Detail (S-03) the rows of the month chosen in the "Month" select

- **Kinds:** label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-MCIZVXn] The dashboard shall show on User Detail (S-03) the rows of the month chosen in the "Month" select
      Given an administrator is on User Detail (S-03) for "pat@example.com", who has 2 usage rows in 2026-10 and 5 in 2026-11
      When the administrator picks "2026-10" in the "Month" select
      Then the table should have exactly 2 rows
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-MCIZVXn] The dashboard shall show on User Detail (S-03) the rows of the month the administrator chooses
      Given an administrator is on User Detail (S-03) for "pat@example.com", who has 2 usage rows in 2026-10 and 5 in 2026-11
      When the administrator chooses 2026-10
      Then the table should have exactly 2 rows
  ```
- **Removed:**
  - title "the rows of the month chosen in the "Month" select" → "the rows of the month the administrator chooses"
  - "When the administrator picks "2026-10" in the "Month" select" → "When the administrator chooses 2026-10"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-MCIZVXn] The dashboard shall show on User Detail (S-03) the rows of the month the administrator chooses
      Given an administrator is on User Detail (S-03) for "pat@example.com", who has 2 usage rows in 2026-10 and 5 in 2026-11
      When the administrator picks 2026-10 in the month select
      Then the table should have exactly 2 rows
  ```
- **Narrowing:** yes (provisional — confirmed when applied); "exactly 2 rows" stays (the title promises the month's rows, 2 are seeded). Generalised When: "picks "2026-10" in the "Month" select" → "chooses 2026-10".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:160` — picks 2026-10 in the select, asserts 2 rows; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-NeOMGCI — The dashboard shall show an error state with a working "Retry" button on Cache (S-04) when the cache statistics cannot be loaded

- **Kinds:** copy, label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-NeOMGCI] The dashboard shall show an error state with a working "Retry" button on Cache (S-04) when the cache statistics cannot be loaded
      Given an administrator is signed in
      And the test fault switch forces the data source to fail
      When the administrator views Cache (S-04)
      Then the main content region should contain the text "Couldn't load cache statistics. Check your connection and try again."
      And the main content region should contain a "Retry" button
      When the test fault switch is cleared and the administrator clicks the "Retry" button
      Then the stat cards should be visible
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-NeOMGCI] The dashboard shall show an error state with a working way to retry on Cache (S-04) when the cache statistics cannot be loaded
      Given an administrator is signed in
      And the test fault switch forces the data source to fail
      When the administrator views Cache (S-04)
      Then the main content region should show an error state saying that the cache statistics could not be loaded and what to do next
      And it should offer a control that retries the load
      When the test fault switch is cleared and the administrator retries
      Then the stat cards should be visible
  ```
- **Removed:**
  - title "with a working "Retry" button" → "with a working way to retry"
  - "Then the main content region should contain the text "Couldn't load cache statistics. Check your connection and try again."" → "Then the main content region should show an error state saying that the cache statistics could not be loaded and what to do next"
  - "And the main content region should contain a "Retry" button" → "And it should offer a control that retries the load"
  - "When the test fault switch is cleared and the administrator clicks the "Retry" button" → "When the test fault switch is cleared and the administrator retries"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-NeOMGCI] The dashboard shall show an error state with a working way to retry on Cache (S-04) when the cache statistics cannot be loaded
      Given an administrator is signed in
      And the test fault switch forces the data source to fail
      When the administrator views Cache (S-04)
      Then the main content region should show an error state saying that the cache statistics could not be loaded and what to do next
      And it should offer a control that retries the load
      When the test fault switch is cleared and the administrator clicks the control that retries
      Then the stat cards should be visible
  ```
- **Narrowing:** yes (provisional — confirmed when applied); the test fault switch stays (the error-state Givens of the UX Baseline name it by design). Generalised When: "clicks the "Retry" button" → "retries".
- **Second promise:**
  - none — the second When/Then is the title's "working"
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/AdminCacheTests.cs:69` — asserts the exact text and button, clicks Retry, asserts the cards; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-QNNE1fW — The dashboard shall save a quota override when an administrator enters an amount in "Monthly quota (USD)" and uses the "Save" button, and shall confirm it in text

- **Kinds:** copy, label, procedure
- **Current:**
  ```gherkin
  Scenario: [TOR-08-QNNE1fW] The dashboard shall save a quota override when an administrator enters an amount in "Monthly quota (USD)" and uses the "Save" button, and shall confirm it in text
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota is the default $25.00
      When the administrator types "60" in the "Monthly quota (USD)" input and clicks the "Save" button
      Then the page should contain the text "Quota set to $60.00/month (was $25.00, the default). Applies to Pat's next call."
      And "pat@example.com"'s my_usage result should show quota "$60.00"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-QNNE1fW] The dashboard shall save a quota override when an administrator sets a monthly quota for a user, and shall confirm it in text
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota is the default $25.00
      When the administrator sets the quota of "pat@example.com" to 60 USD
      Then the page should confirm in text the new quota of $60.00 a month, the previous quota of $25.00 as the default, and that it applies to the user's next call
      And "pat@example.com"'s my_usage result should show quota "$60.00"
  ```
- **Removed:**
  - title "when an administrator enters an amount in "Monthly quota (USD)" and uses the "Save" button" → "when an administrator sets a monthly quota for a user"
  - "When the administrator types "60" in the "Monthly quota (USD)" input and clicks the "Save" button" → "When the administrator sets the quota of "pat@example.com" to 60 USD"
  - "Then the page should contain the text "Quota set to $60.00/month (was $25.00, the default). Applies to Pat's next call."" → "Then the page should confirm in text the new quota of $60.00 a month, the previous quota of $25.00 as the default, and that it applies to the user's next call"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-QNNE1fW] The dashboard shall save a quota override when an administrator sets a monthly quota for a user, and shall confirm it in text
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota is the default $25.00
      When the administrator types 60 in the quota input and clicks the control that saves it
      Then the page should confirm in text the new quota of $60.00 a month, the previous quota of $25.00 as the default, and that it applies to the user's next call
      And "pat@example.com"'s my_usage result should show quota "$60.00"
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "types "60" in the "Monthly quota (USD)" input and clicks the "Save" button" → "sets the quota of "pat@example.com" to 60 USD".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:179` — types 60, clicks Save, asserts the exact confirmation and my_usage $60.00; still checks every clause of Proposed. Also named: `tests/PeakMediaRemoteMcpServer.Tests/Dashboard/UserDetailServiceTests.cs:19`, a convention check (non-admin cannot save) that names this ID in its comment; it checks no clause of this requirement but must pass at the Apply.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-RiNk9re — The dashboard shall land a person on My Usage (S-01) after a successful sign-in and show their email in the app header

- **Kinds:** label, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-08-RiNk9re] The dashboard shall land a person on My Usage (S-01) after a successful sign-in and show their email in the app header
      Given a browser with no gateway session cookie opens the gateway's "/"
      When the person signs in at the OIDC provider as "pat@example.com"
      Then the browser should show My Usage (S-01) with the heading "My usage"
      And the app header should contain the text "pat@example.com" and a "Sign out" button
      And the footer should contain text matching /PeakMediaRemoteMcpServer v\d+\.\d+\.\d+/
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-RiNk9re] The dashboard shall land a person on My Usage (S-01) after a successful sign-in and show their email in the app header
      Given a browser with no gateway session cookie opens the gateway's "/"
      When the person signs in at the OIDC provider as "pat@example.com"
      Then the browser should show My Usage (S-01)
      And the app header should show "pat@example.com"
  ```
- **Removed:**
  - "Then the browser should show My Usage (S-01) with the heading "My usage"" → "Then the browser should show My Usage (S-01)" (repeats TOR-09-hdlqc7J)
  - "And the app header should contain the text "pat@example.com" and a "Sign out" button" → "And the app header should show "pat@example.com"" (repeats TOR-08-F0Gau1p)
  - "And the footer should contain text matching /PeakMediaRemoteMcpServer v\d+\.\d+\.\d+/" → removed (decision 2, row 2.10)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "My Usage (S-01) has the heading My usage" repeats TOR-09-hdlqc7J — removed. That requirement checks the same screen for exactly one visible H1 naming My Usage; it views the screen as a signed-in administrator rather than just after sign-in, which does not change the heading.
  - "a signed-in person on My Usage (S-01) has a way to sign out" repeats TOR-08-F0Gau1p — removed. That requirement starts from a signed-in person on My Usage (S-01) and signs out from there.
  - "the dashboard footer shows the gateway's name and version" — behavior of its own; no other live requirement covers the footer (GET /version is TOR-01-9TZEFBD). Decision 2, row 2.10 (Drop recommended: `CLAUDE.md` declares the version at GET /version and in the MCP handshake, not in the dashboard). If split, new requirement:
  ```gherkin
  Scenario: [TOR-08-NEW7] The dashboard shall show the gateway's name and semantic version in its footer
      Given a browser with no gateway session cookie opens the gateway's "/"
      When the person signs in at the OIDC provider as "pat@example.com"
      Then the footer should contain text matching /PeakMediaRemoteMcpServer v\d+\.\d+\.\d+/
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/SignInTests.cs` (the test at line 43 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/SignInTests.cs:43` — asserts S-01 and its heading, the header email and Sign out, and the footer version; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed; drop the footer version (decision 2, row 2.10)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-08-S8MYBHC — The dashboard shall show an error state with a working "Retry" button on Usage (S-02) when the usage data cannot be loaded

- **Kinds:** copy, label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-S8MYBHC] The dashboard shall show an error state with a working "Retry" button on Usage (S-02) when the usage data cannot be loaded
      Given an administrator is signed in
      And the test fault switch forces the data source to fail
      When the administrator views Usage (S-02) for "2026-11"
      Then the main content region should contain the text "Couldn't load usage for 2026-11. Check your connection and try again."
      And the main content region should contain a "Retry" button
      When the test fault switch is cleared and the administrator clicks the "Retry" button
      Then the users table should be visible
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-S8MYBHC] The dashboard shall show an error state with a working way to retry on Usage (S-02) when the usage data cannot be loaded
      Given an administrator is signed in
      And the test fault switch forces the data source to fail
      When the administrator views Usage (S-02) for "2026-11"
      Then the main content region should show an error state saying that the usage for 2026-11 could not be loaded and what to do next
      And it should offer a control that retries the load
      When the test fault switch is cleared and the administrator retries
      Then the users table should be visible
  ```
- **Removed:**
  - title "with a working "Retry" button" → "with a working way to retry"
  - "Then the main content region should contain the text "Couldn't load usage for 2026-11. Check your connection and try again."" → "Then the main content region should show an error state saying that the usage for 2026-11 could not be loaded and what to do next"
  - "And the main content region should contain a "Retry" button" → "And it should offer a control that retries the load"
  - "When the test fault switch is cleared and the administrator clicks the "Retry" button" → "When the test fault switch is cleared and the administrator retries"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-S8MYBHC] The dashboard shall show an error state with a working way to retry on Usage (S-02) when the usage data cannot be loaded
      Given an administrator is signed in
      And the test fault switch forces the data source to fail
      When the administrator views Usage (S-02) for "2026-11"
      Then the main content region should show an error state saying that the usage for 2026-11 could not be loaded and what to do next
      And it should offer a control that retries the load
      When the test fault switch is cleared and the administrator clicks the control that retries
      Then the users table should be visible
  ```
- **Narrowing:** yes (provisional — confirmed when applied); the test fault switch stays. Generalised When: "clicks the "Retry" button" → "retries".
- **Second promise:**
  - none — the second When/Then is the title's "working"
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/AdminUsageTests.cs:115` — asserts the exact text and button, clicks Retry, asserts the table; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-TZrQMGu — The dashboard shall show on My Usage (S-01) the figures of the month chosen in the "Month" select

- **Kinds:** label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-TZrQMGu] The dashboard shall show on My Usage (S-01) the figures of the month chosen in the "Month" select
      Given "pat@example.com" spent $4.00 in 2026-10 and $12.34 in 2026-11
      And the person is on My Usage (S-01) showing 2026-11
      When the person picks "2026-10" in the "Month" select
      Then the Spent card should show "$4.00"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-TZrQMGu] The dashboard shall show on My Usage (S-01) the figures of the month the person chooses
      Given "pat@example.com" spent $4.00 in 2026-10 and $12.34 in 2026-11
      And the person is on My Usage (S-01) showing 2026-11
      When the person chooses 2026-10
      Then the spent figure should be $4.00
  ```
- **Removed:**
  - title "the figures of the month chosen in the "Month" select" → "the figures of the month the person chooses"
  - "When the person picks "2026-10" in the "Month" select" → "When the person chooses 2026-10"
  - "Then the Spent card should show "$4.00"" → "Then the spent figure should be $4.00"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-TZrQMGu] The dashboard shall show on My Usage (S-01) the figures of the month the person chooses
      Given "pat@example.com" spent $4.00 in 2026-10 and $12.34 in 2026-11
      And the person is on My Usage (S-01) showing 2026-11
      When the person picks 2026-10 in the month select
      Then the spent figure should be $4.00
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "picks "2026-10" in the "Month" select" → "chooses 2026-10".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/MyUsageTests.cs:49` — picks 2026-10, asserts the Spent card; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-VHkMu93 — The dashboard shall show on Cache (S-04) the cache's size, size cap, clip count, hit rate this month and evictions this month

- **Kinds:** copy, label, procedure
- **Current:**
  ```gherkin
  Scenario: [TOR-08-VHkMu93] The dashboard shall show on Cache (S-04) the cache's size, size cap, clip count, hit rate this month and evictions this month
      Given an administrator is signed in
      And the cache holds 12.4 GB in 5,210 clips under a 20 GB Storage:CacheMaxGb, with a 62% hit rate and 37 evictions this month
      When the administrator clicks the "Cache" link
      Then the stat cards on Cache (S-04) should show the following values:
          | card               | value   |
          | Size               | 12.4 GB |
          | Size cap           | 20 GB   |
          | Clips              | 5,210   |
          | Hit rate this month | 62%    |
          | Evicted this month | 37      |
      And the subtitle should read "12.4 GB of 20 GB used (62%) · least-recently-used clips are removed first when full"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-VHkMu93] The dashboard shall show on Cache (S-04) the cache's size, size cap, clip count, hit rate this month and evictions this month
      Given an administrator is signed in
      And the cache holds 12.4 GB in 5,210 clips under a 20 GB Storage:CacheMaxGb, with a 62% hit rate and 37 evictions this month
      When the administrator opens Cache (S-04)
      Then Cache (S-04) should show a size of 12.4 GB, a size cap of 20 GB, 5,210 clips, a hit rate this month of 62% and 37 evictions this month
  ```
- **Removed:**
  - "When the administrator clicks the "Cache" link" → "When the administrator opens Cache (S-04)"
  - "Then the stat cards on Cache (S-04) should show the following values:" with the table rows "| Size | 12.4 GB |", "| Size cap | 20 GB |", "| Clips | 5,210 |", "| Hit rate this month | 62% |", "| Evicted this month | 37 |" → "Then Cache (S-04) should show a size of 12.4 GB, a size cap of 20 GB, 5,210 clips, a hit rate this month of 62% and 37 evictions this month"
  - "And the subtitle should read "12.4 GB of 20 GB used (62%) · least-recently-used clips are removed first when full"" → removed (copy)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-VHkMu93] The dashboard shall show on Cache (S-04) the cache's size, size cap, clip count, hit rate this month and evictions this month
      Given an administrator is signed in
      And the cache holds 12.4 GB in 5,210 clips under a 20 GB Storage:CacheMaxGb, with a 62% hit rate and 37 evictions this month
      When the administrator clicks the Cache link
      Then Cache (S-04) should show a size of 12.4 GB, a size cap of 20 GB, 5,210 clips, a hit rate this month of 62% and 37 evictions this month
  ```
- **Narrowing:** yes (provisional — confirmed when applied); the values and units stay (display formats, test data). Generalised When: "clicks the "Cache" link" → "opens Cache (S-04)".
- **Second promise:**
  - "the subtitle states the used share and that least-recently-used clips go first" — removed as copy: the used share follows from the size and cap that stay in the Then, and the eviction order is TOR-04-SGh52Vj's behavior, which the subtitle only describes. No new requirement.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/AdminCacheTests.cs:18` — clicks the Cache link, asserts the five cards and the subtitle; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-Z8HzUrl — The dashboard shall take a person from Not Authorized (S-05) to My Usage (S-01) through the "Go to My usage" link

- **Kinds:** label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-Z8HzUrl] The dashboard shall take a person from Not Authorized (S-05) to My Usage (S-01) through the "Go to My usage" link
      Given "pat@example.com" is signed in without the admin role and is on Not Authorized (S-05)
      When the person clicks the "Go to My usage" link
      Then the browser should show My Usage (S-01)
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-Z8HzUrl] The dashboard shall take a person from Not Authorized (S-05) to My Usage (S-01) through its way back to My Usage
      Given "pat@example.com" is signed in without the admin role and is on Not Authorized (S-05)
      When the person follows the way back to My Usage
      Then the browser should show My Usage (S-01)
  ```
- **Removed:**
  - title "through the "Go to My usage" link" → "through its way back to My Usage"
  - "When the person clicks the "Go to My usage" link" → "When the person follows the way back to My Usage"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-Z8HzUrl] The dashboard shall take a person from Not Authorized (S-05) to My Usage (S-01) through its way back to My Usage
      Given "pat@example.com" is signed in without the admin role and is on Not Authorized (S-05)
      When the person clicks the link back to My Usage
      Then the browser should show My Usage (S-01)
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "clicks the "Go to My usage" link" → "follows the way back to My Usage".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/RolesTests.cs:55` — clicks the link, asserts S-01; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-bjHma3b — The dashboard shall tell the administrator in text when a quota cannot be saved and keep the entered amount

- **Kinds:** copy, label, procedure
- **Current:**
  ```gherkin
  Scenario: [TOR-08-bjHma3b] The dashboard shall tell the administrator in text when a quota cannot be saved and keep the entered amount
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      And the test fault switch forces the data source to fail
      When the administrator types "60" in the "Monthly quota (USD)" input and clicks the "Save" button
      Then the page should contain the text "Couldn't save the quota. Check your connection and press Save again."
      And the "Monthly quota (USD)" input should still hold the value "60"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-bjHma3b] The dashboard shall tell the administrator in text when a quota cannot be saved and keep the entered amount
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      And the test fault switch forces the data source to fail
      When the administrator tries to set the quota to 60
      Then the page should tell the administrator in text that the quota could not be saved and what to do next
      And the quota input should still hold the value "60"
  ```
- **Removed:**
  - "When the administrator types "60" in the "Monthly quota (USD)" input and clicks the "Save" button" → "When the administrator tries to set the quota to 60"
  - "Then the page should contain the text "Couldn't save the quota. Check your connection and press Save again."" → "Then the page should tell the administrator in text that the quota could not be saved and what to do next"
  - "And the "Monthly quota (USD)" input should still hold the value "60"" → "And the quota input should still hold the value "60""
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-bjHma3b] The dashboard shall tell the administrator in text when a quota cannot be saved and keep the entered amount
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      And the test fault switch forces the data source to fail
      When the administrator types 60 in the quota input and clicks the control that saves it
      Then the page should tell the administrator in text that the quota could not be saved and what to do next
      And the quota input should still hold the value "60"
  ```
- **Narrowing:** yes (provisional — confirmed when applied); the test fault switch stays. Generalised When: "types "60" in the "Monthly quota (USD)" input and clicks the "Save" button" → "tries to set the quota to 60".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:203` — types 60, clicks Save, asserts the exact text and the kept value; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-bydYtvm — The dashboard shall reload User Detail (S-03) when the "Retry" button is used after a failed load

- **Kinds:** copy, label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-bydYtvm] The dashboard shall reload User Detail (S-03) when the "Retry" button is used after a failed load
      Given the test fault switch forces the data source to fail
      And an administrator is on User Detail (S-03) showing "Couldn't load usage for pat@example.com. Check your connection and try again."
      When the test fault switch is cleared and the administrator clicks the "Retry" button
      Then the requests table should be visible
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-bydYtvm] The dashboard shall reload User Detail (S-03) when the administrator retries after a failed load
      Given the test fault switch forces the data source to fail
      And an administrator is on the error state of User Detail (S-03) for "pat@example.com"
      When the test fault switch is cleared and the administrator retries
      Then the requests table should be visible
  ```
- **Removed:**
  - title "when the "Retry" button is used after a failed load" → "when the administrator retries after a failed load"
  - "And an administrator is on User Detail (S-03) showing "Couldn't load usage for pat@example.com. Check your connection and try again."" → "And an administrator is on the error state of User Detail (S-03) for "pat@example.com""
  - "When the test fault switch is cleared and the administrator clicks the "Retry" button" → "When the test fault switch is cleared and the administrator retries"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-bydYtvm] The dashboard shall reload User Detail (S-03) when the administrator retries after a failed load
      Given the test fault switch forces the data source to fail
      And an administrator is on the error state of User Detail (S-03) for "pat@example.com"
      When the test fault switch is cleared and the administrator clicks the control that retries
      Then the requests table should be visible
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "clicks the "Retry" button" → "retries".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:460` — reaches the error state, clicks Retry, asserts the table; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-fX9XW5F — The dashboard shall offer a light, dark and system theme choice and apply the dark theme through the "dark" class on the html element

- **Kinds:** layout, over-constrained, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-08-fX9XW5F] The dashboard shall offer a light, dark and system theme choice and apply the dark theme through the "dark" class on the html element
      Given a signed-in person is on My Usage (S-01) in the light theme
      When the person chooses the dark theme with the theme toggle in the app header
      Then the html element should have the class "dark"
      And the page background's computed color should differ from its light-theme color
      And the choice should still be applied after the page is reloaded
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-fX9XW5F] The dashboard shall offer a light, dark and system theme choice and apply the dark theme through the "dark" class on the html element
      Given a signed-in person is on My Usage (S-01) in the light theme
      When the person chooses the dark theme
      Then the html element should have the class "dark"
  ```
- **Removed:**
  - "When the person chooses the dark theme with the theme toggle in the app header" → "When the person chooses the dark theme"
  - "And the page background's computed color should differ from its light-theme color" → removed (over-constrained: the title promises the class; contrast in both themes is TOR-09-BLJrVJ6's)
  - "And the choice should still be applied after the page is reloaded" → removed (decision 2, row 2.11)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-fX9XW5F] The dashboard shall offer a light, dark and system theme choice and apply the dark theme through the "dark" class on the html element
      Given a signed-in person is on My Usage (S-01) in the light theme
      When the person chooses the dark theme with the theme toggle
      Then the html element should have the class "dark"
  ```
- **Narrowing:** yes (provisional — confirmed when applied); the "dark" class on the html element stays (declared in `CLAUDE.md` UX Baseline). Generalised When: "chooses the dark theme with the theme toggle in the app header" → "chooses the dark theme" (which control removed; "in the app header" is layout and goes in either case).
- **Second promise:**
  - "the chosen theme is kept after a reload" — behavior of its own. Decision 2, row 2.11 (Drop recommended: the library's theme script, which `CLAUDE.md` declares, keeps the choice; the product adds no logic of its own). If split, new requirement:
  ```gherkin
  Scenario: [TOR-08-NEW8] The dashboard shall keep the person's theme choice after the page is reloaded
      Given a signed-in person is on My Usage (S-01) in the light theme
      And the person has chosen the dark theme
      When the page is reloaded
      Then the html element should have the class "dark"
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/ThemeTests.cs` (the test at line 9 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/ThemeTests.cs:9` — uses the header toggle, asserts the class, the background color and the reload; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed; drop the reload promise (decision 2, row 2.11)
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-i1syL2k — The dashboard shall summarize on User Detail (S-03) the user's month: spend against quota, an "OVER" badge when reached, clips and cache-hit rate

- **Kinds:** label, layout
- **Current:**
  ```gherkin
  Scenario: [TOR-08-i1syL2k] The dashboard shall summarize on User Detail (S-03) the user's month: spend against quota, an "OVER" badge when reached, clips and cache-hit rate
      Given an administrator is signed in
      And "pat@example.com" has in 2026-11 spent $25.32 of a $25.00 quota on 300 synthesized clips and 100 cache hits
      When the administrator views User Detail (S-03) for "pat@example.com" and "2026-11"
      Then the subtitle should contain "2026-11", "$25.32 of $25.00", "OVER", "400 clips" and "25% cache hits"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-i1syL2k] The dashboard shall summarize on User Detail (S-03) the user's month: spend against quota, a mark when the quota is reached, clips and cache-hit rate
      Given an administrator is signed in
      And "pat@example.com" has in 2026-11 spent $25.32 of a $25.00 quota on 300 synthesized clips and 100 cache hits
      When the administrator views User Detail (S-03) for "pat@example.com" and "2026-11"
      Then the page should summarize 2026-11 as $25.32 spent of a $25.00 quota, marked as over quota, with 400 clips and a 25% cache-hit rate
  ```
- **Removed:**
  - title "an "OVER" badge when reached" → "a mark when the quota is reached"
  - "Then the subtitle should contain "2026-11", "$25.32 of $25.00", "OVER", "400 clips" and "25% cache hits"" → "Then the page should summarize 2026-11 as $25.32 spent of a $25.00 quota, marked as over quota, with 400 clips and a 25% cache-hit rate"
- **Narrowing:** yes (provisional — confirmed when applied); the figures stay (400 = 300 + 100 and 25% = 100 / 400 are business rules).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:126` — asserts the subtitle holds the five phrases; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-08-iCZ63da — The dashboard shall answer every /admin address opened by a non-administrator with 403 and Not Authorized (S-05)

- **Kinds:** copy, label, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-08-iCZ63da] The dashboard shall answer every /admin address opened by a non-administrator with 403 and Not Authorized (S-05)
      Given "pat@example.com" is signed in without the admin role
      When the person opens each of "/admin", "/admin/cache" and the "/admin/users/{id}" address of another user
      Then every response status should be 403
      And every page should be Not Authorized (S-05) with the text "This page is for gateway administrators." and a "Go to My usage" link
      And no page should contain another user's email or any usage figure
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-iCZ63da] The dashboard shall answer every /admin address opened by a non-administrator with 403 and Not Authorized (S-05)
      Given "pat@example.com" is signed in without the admin role
      When the person opens each of "/admin", "/admin/cache" and the "/admin/users/{id}" address of another user
      Then every response status should be 403
      And every page should be Not Authorized (S-05), saying that the page is for gateway administrators and offering a way to My Usage (S-01)
  ```
- **Removed:**
  - "And every page should be Not Authorized (S-05) with the text "This page is for gateway administrators." and a "Go to My usage" link" → "And every page should be Not Authorized (S-05), saying that the page is for gateway administrators and offering a way to My Usage (S-01)"
  - "And no page should contain another user's email or any usage figure" → removed (decision 2, row 2.12)
- **Narrowing:** yes (provisional — confirmed when applied); the /admin paths and 403 stay (machine-read, access rule).
- **Second promise:**
  - "a Not Authorized page holds no other user's email or usage figure" — behavior of its own (an access rule). TOR-08-7gPJfwq checks that no usage figure reaches a browser with no session, a different case. Decision 2, row 2.12 (Split recommended: it protects other users' data). New requirement:
  ```gherkin
  Scenario: [TOR-08-NEW9] The dashboard shall show a non-administrator no other user's email and no usage figure on any /admin address
      Given "pat@example.com" is signed in without the admin role
      When the person opens each of "/admin", "/admin/cache" and the "/admin/users/{id}" address of another user
      Then no page should contain another user's email or any usage figure
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/RolesTests.cs` (the test at line 28 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/RolesTests.cs:28` — opens the three addresses, asserts 403, S-05, its text and link, and no leak; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed, and split the no-leak promise into TOR-08-NEW9 (decision 2, row 2.12)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-08-iUG0WAC — The dashboard shall show on User Detail (S-03) the user's current monthly quota and whether it is the default

- **Kinds:** copy, label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-iUG0WAC] The dashboard shall show on User Detail (S-03) the user's current monthly quota and whether it is the default
      Given an administrator is signed in and no quota override exists for "pat@example.com"
      When the administrator views User Detail (S-03) for "pat@example.com"
      Then the "Monthly quota (USD)" input should hold the value "25.00"
      And the quota form should contain the text "the default"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-iUG0WAC] The dashboard shall show on User Detail (S-03) the user's current monthly quota and whether it is the default
      Given an administrator is signed in and no quota override exists for "pat@example.com"
      When the administrator views User Detail (S-03) for "pat@example.com"
      Then the quota input should hold the value "25.00"
      And the quota form should say that this quota is the default
  ```
- **Removed:**
  - "Then the "Monthly quota (USD)" input should hold the value "25.00"" → "Then the quota input should hold the value "25.00""
  - "And the quota form should contain the text "the default"" → "And the quota form should say that this quota is the default"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:145` — asserts the input value and the text; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-08-irZrgRw — The dashboard shall reload the figures on Cache (S-04) when the "Refresh" button is used

- **Kinds:** label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-irZrgRw] The dashboard shall reload the figures on Cache (S-04) when the "Refresh" button is used
      Given an administrator is on Cache (S-04) and the Clips card shows "0"
      And a caller has since synthesized one clip
      When the administrator clicks the "Refresh" button
      Then the Clips card should show "1"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-irZrgRw] The dashboard shall reload the figures on Cache (S-04) when the administrator refreshes them
      Given an administrator is on Cache (S-04) and the clip count shown is 0
      And a caller has since synthesized one clip
      When the administrator refreshes the figures
      Then the clip count shown should be 1
  ```
- **Removed:**
  - title "when the "Refresh" button is used" → "when the administrator refreshes them"
  - "Given an administrator is on Cache (S-04) and the Clips card shows "0"" → "Given an administrator is on Cache (S-04) and the clip count shown is 0"
  - "When the administrator clicks the "Refresh" button" → "When the administrator refreshes the figures"
  - "Then the Clips card should show "1"" → "Then the clip count shown should be 1"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-irZrgRw] The dashboard shall reload the figures on Cache (S-04) when the administrator refreshes them
      Given an administrator is on Cache (S-04) and the clip count shown is 0
      And a caller has since synthesized one clip
      When the administrator clicks the control that refreshes the figures
      Then the clip count shown should be 1
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "clicks the "Refresh" button" → "refreshes the figures".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/AdminCacheTests.cs:94` — reads the Clips card (0), seeds a clip, clicks Refresh, reads 1; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-kX399h8 — The dashboard shall list on Usage (S-02) one row per user for the chosen month, sorted by Spent with the highest first

- **Kinds:** copy, label, procedure, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-08-kX399h8] The dashboard shall list on Usage (S-02) one row per user for the chosen month, sorted by Spent with the highest first
      Given an administrator is signed in
      And in 2026-11 "pat@example.com" spent $25.32, "sam@example.com" spent $12.34 and "lee@example.com" spent $0.40
      When the administrator clicks the "Usage" link and picks "2026-11" in the "Month" select
      Then the table on Usage (S-02) should have the column headers "Email", "Spent", "Quota", "Characters", "Clips", "Cache-hit rate" and "Status"
      And the table should have exactly 3 user rows in the order "pat@example.com", "sam@example.com", "lee@example.com"
      And the subtitle should read "2026-11 · 3 users · 1 over quota · sorted by Spent, highest first"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-kX399h8] The dashboard shall list on Usage (S-02) one row per user for the chosen month, sorted by Spent with the highest first
      Given an administrator is signed in
      And in 2026-11 "pat@example.com" spent $25.32, "sam@example.com" spent $12.34 and "lee@example.com" spent $0.40
      When the administrator opens Usage (S-02) for 2026-11
      Then the table should have exactly 3 user rows in the order "pat@example.com", "sam@example.com", "lee@example.com"
  ```
- **Removed:**
  - "When the administrator clicks the "Usage" link and picks "2026-11" in the "Month" select" → "When the administrator opens Usage (S-02) for 2026-11"
  - "Then the table on Usage (S-02) should have the column headers "Email", "Spent", "Quota", "Characters", "Clips", "Cache-hit rate" and "Status"" → removed (decision 2, row 2.13)
  - "And the table should have exactly 3 user rows in the order" → "Then the table should have exactly 3 user rows in the order"
  - "And the subtitle should read "2026-11 · 3 users · 1 over quota · sorted by Spent, highest first"" → removed (copy)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-kX399h8] The dashboard shall list on Usage (S-02) one row per user for the chosen month, sorted by Spent with the highest first
      Given an administrator is signed in
      And in 2026-11 "pat@example.com" spent $25.32, "sam@example.com" spent $12.34 and "lee@example.com" spent $0.40
      When the administrator clicks the Usage link and picks 2026-11 in the month select
      Then the table should have exactly 3 user rows in the order "pat@example.com", "sam@example.com", "lee@example.com"
  ```
- **Narrowing:** yes (provisional — confirmed when applied); the row count and order stay (the title promises one row per user, highest spend first). Generalised When: "clicks the "Usage" link and picks "2026-11" in the "Month" select" → "opens Usage (S-02) for 2026-11".
- **Second promise:**
  - "the subtitle gives the month, the user count, the over-quota count and the sort" — removed as copy: the count and sort repeat this block's own Then, and marking over-quota users is TOR-08-nzR0l2p's promise on the same screen and month.
  - "each row shows the user's email, spent, quota, characters, clips, cache-hit rate and status" — what each row shows, beyond the title. Decision 2, row 2.13 (Drop recommended: the columns are layout, kept in `ux/screens.md` and the test; the status mark is TOR-08-nzR0l2p and the totals TOR-08-nFpaAG7). If split, new requirement:
  ```gherkin
  Scenario: [TOR-08-NEW10] The dashboard shall show for each user on Usage (S-02) their email, spend, quota, characters, clips, cache-hit rate and status for the month
      Given an administrator is signed in
      And in 2026-11 "pat@example.com" spent $25.32
      When the administrator opens Usage (S-02) for 2026-11
      Then the table should have a column for each of the user's email, spend, quota, characters, clips, cache-hit rate and status
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/AdminUsageTests.cs` (the test at line 40 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/AdminUsageTests.cs:40` — clicks Usage, picks 2026-11, asserts the headers, the 3 rows in order and the subtitle; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed; drop the column list (decision 2, row 2.13)
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-leBAXoJ — The dashboard shall collapse the navigation, the signed-in email and the "Sign out" button into a sheet behind a menu button below 480 CSS px

- **Kinds:** label, layout
- **Current:**
  ```gherkin
  Scenario: [TOR-08-leBAXoJ] The dashboard shall collapse the navigation, the signed-in email and the "Sign out" button into a sheet behind a menu button below 480 CSS px
      Given "ada@example.com" is signed in as an administrator and the viewport is 400 CSS px wide
      When the person views My Usage (S-01)
      Then the "Usage" and "Cache" links should not be visible and a menu button should be visible in the app header
      When the person activates the menu button
      Then a sheet should show the "My usage", "Usage" and "Cache" links, the text "ada@example.com" and the "Sign out" button
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-leBAXoJ] The dashboard shall collapse the navigation, the signed-in email and the way to sign out behind a menu below 480 CSS px
      Given "ada@example.com" is signed in as an administrator and the viewport is 400 CSS px wide
      When the person views My Usage (S-01)
      Then the Usage and Cache links should not be visible and a control that opens the menu should be offered
      When the person opens the menu
      Then the menu should show the My Usage, Usage and Cache links, "ada@example.com" and a way to sign out
  ```
- **Removed:**
  - title "the "Sign out" button into a sheet behind a menu button" → "the way to sign out behind a menu"
  - "Then the "Usage" and "Cache" links should not be visible and a menu button should be visible in the app header" → "Then the Usage and Cache links should not be visible and a control that opens the menu should be offered"
  - "When the person activates the menu button" → "When the person opens the menu"
  - "Then a sheet should show the "My usage", "Usage" and "Cache" links, the text "ada@example.com" and the "Sign out" button" → "Then the menu should show the My Usage, Usage and Cache links, "ada@example.com" and a way to sign out"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-leBAXoJ] The dashboard shall collapse the navigation, the signed-in email and the way to sign out behind a menu below 480 CSS px
      Given "ada@example.com" is signed in as an administrator and the viewport is 400 CSS px wide
      When the person views My Usage (S-01)
      Then the Usage and Cache links should not be visible and a control that opens the menu should be offered
      When the person activates the menu control
      Then the menu should show the My Usage, Usage and Cache links, "ada@example.com" and a way to sign out
  ```
- **Narrowing:** yes (provisional — confirmed when applied); the screen names as navigation items stay. Generalised When: "activates the menu button" → "opens the menu".
- **Second promise:**
  - none — the second When/Then is the title's "behind a menu"
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/AdminNavTests.cs:32` — at 400 px asserts hidden links and a menu button, opens it, asserts the sheet's contents; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed. Differs from the plan's entry: the 480 CSS px breakpoint stays in the title. It is the one measurable statement of when the menu appears; dropping it would leave "a narrow viewport", which says nothing a test can check. Tick *change* to drop it anyway.
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-nFpaAG7 — The dashboard shall show on Usage (S-02) a "Total" footer row summing the month

- **Kinds:** label, layout
- **Current:**
  ```gherkin
  Scenario: [TOR-08-nFpaAG7] The dashboard shall show on Usage (S-02) a "Total" footer row summing the month
      Given an administrator is signed in
      And in 2026-11 three users spent $25.32, $12.34 and $0.40 on 300, 120 and 6 clips
      When the administrator views Usage (S-02) for "2026-11"
      Then the table's footer row should be labelled "Total"
      And the footer row should show Spent "$38.06" and Clips "426"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-nFpaAG7] The dashboard shall show on Usage (S-02) the month's total spend and total clips across all users
      Given an administrator is signed in
      And in 2026-11 three users spent $25.32, $12.34 and $0.40 on 300, 120 and 6 clips
      When the administrator views Usage (S-02) for "2026-11"
      Then the totals shown should be $38.06 spent and 426 clips
  ```
- **Removed:**
  - title "a "Total" footer row summing the month" → "the month's total spend and total clips across all users"
  - "Then the table's footer row should be labelled "Total"" → removed (label and position)
  - "And the footer row should show Spent "$38.06" and Clips "426"" → "Then the totals shown should be $38.06 spent and 426 clips"
- **Narrowing:** yes (provisional — confirmed when applied); the sums stay (business rule).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/AdminUsageTests.cs:75` — asserts the footer label and the two sums; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-08-nzR0l2p — The dashboard shall mark on Usage (S-02) every user whose spend has reached their quota with an "OVER" badge

- **Kinds:** label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-nzR0l2p] The dashboard shall mark on Usage (S-02) every user whose spend has reached their quota with an "OVER" badge
      Given an administrator is signed in
      And in 2026-11 "pat@example.com" spent $25.32 of $25.00, "kim@example.com" spent $25.00 of $25.00 and "sam@example.com" spent $12.34 of $25.00
      When the administrator views Usage (S-02) for "2026-11"
      Then the Status cells of "pat@example.com" and "kim@example.com" should contain the text "OVER"
      And the Status cell of "sam@example.com" should not contain the text "OVER"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-nzR0l2p] The dashboard shall mark on Usage (S-02) every user whose spend has reached their quota as over quota
      Given an administrator is signed in
      And in 2026-11 "pat@example.com" spent $25.32 of $25.00, "kim@example.com" spent $25.00 of $25.00 and "sam@example.com" spent $12.34 of $25.00
      When the administrator views Usage (S-02) for "2026-11"
      Then the rows of "pat@example.com" and "kim@example.com" should be marked as over quota
      And the row of "sam@example.com" should not be marked as over quota
  ```
- **Removed:**
  - title "with an "OVER" badge" → "as over quota"
  - "Then the Status cells of "pat@example.com" and "kim@example.com" should contain the text "OVER"" → "Then the rows of "pat@example.com" and "kim@example.com" should be marked as over quota"
  - "And the Status cell of "sam@example.com" should not contain the text "OVER"" → "And the row of "sam@example.com" should not be marked as over quota"
- **Narrowing:** yes (provisional — confirmed when applied); reaching the quota exactly counts (business rule).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/AdminUsageTests.cs:58` — asserts OVER in two Status cells and not in the third; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-08-qmHrQZN — The dashboard shall start a new sign-in from the "Sign in" link on Signed Out (S-06)

- **Kinds:** label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-qmHrQZN] The dashboard shall start a new sign-in from the "Sign in" link on Signed Out (S-06)
      Given a person is on Signed Out (S-06)
      When the person clicks the "Sign in" link
      Then the browser should be redirected to the configured OIDC provider's authorization endpoint
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-qmHrQZN] The dashboard shall start a new sign-in from Signed Out (S-06)
      Given a person is on Signed Out (S-06)
      When the person signs in again
      Then the browser should be redirected to the configured OIDC provider's authorization endpoint
  ```
- **Removed:**
  - title "from the "Sign in" link on Signed Out (S-06)" → "from Signed Out (S-06)"
  - "When the person clicks the "Sign in" link" → "When the person signs in again"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-qmHrQZN] The dashboard shall start a new sign-in from Signed Out (S-06)
      Given a person is on Signed Out (S-06)
      When the person clicks the link that signs in again
      Then the browser should be redirected to the configured OIDC provider's authorization endpoint
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "clicks the "Sign in" link" → "signs in again".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/SignInTests.cs:90` — clicks the link, asserts the redirect; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-rnr0ApF — The dashboard shall show an empty state on Usage (S-02) for a month in which nobody requested narration

- **Kinds:** copy, label, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-08-rnr0ApF] The dashboard shall show an empty state on Usage (S-02) for a month in which nobody requested narration
      Given an administrator is signed in and no user has usage in 2026-09
      When the administrator views Usage (S-02) and picks "2026-09" in the "Month" select
      Then the main content region should contain the text "No usage in 2026-09" and "Nobody requested narration in this month."
      And the main content region should contain a "Go to current month" button
      When the administrator clicks the "Go to current month" button
      Then the "Month" select should show the current month
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-rnr0ApF] The dashboard shall show an empty state on Usage (S-02) for a month in which nobody requested narration
      Given an administrator is signed in and no user has usage in 2026-09
      When the administrator views Usage (S-02) for 2026-09
      Then the main content region should show an empty state saying that nobody requested narration in 2026-09
      And it should offer a control that goes to the current month
  ```
- **Removed:**
  - "When the administrator views Usage (S-02) and picks "2026-09" in the "Month" select" → "When the administrator views Usage (S-02) for 2026-09"
  - "Then the main content region should contain the text "No usage in 2026-09" and "Nobody requested narration in this month."" → "Then the main content region should show an empty state saying that nobody requested narration in 2026-09"
  - "And the main content region should contain a "Go to current month" button" → "And it should offer a control that goes to the current month"
  - "When the administrator clicks the "Go to current month" button" and "Then the "Month" select should show the current month" → removed (decision 2, row 2.14)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-rnr0ApF] The dashboard shall show an empty state on Usage (S-02) for a month in which nobody requested narration
      Given an administrator is signed in and no user has usage in 2026-09
      When the administrator views Usage (S-02) and picks 2026-09 in the month select
      Then the main content region should show an empty state saying that nobody requested narration in 2026-09
      And it should offer a control that goes to the current month
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "views Usage (S-02) and picks "2026-09" in the "Month" select" → "views Usage (S-02) for 2026-09".
- **Second promise:**
  - "going to the current month from the empty state of Usage (S-02) shows the current month" — a second When/Then the title does not state. TOR-08-6kh4CnB checks the same action on My Usage (S-01), another screen, so it does not repeat it. Decision 2, row 2.14 (Drop recommended: the title promises the empty state; the offered control stays checked). If split, new requirement:
  ```gherkin
  Scenario: [TOR-08-NEW11] The dashboard shall return Usage (S-02) to the current month when the administrator chooses to go to the current month from its empty state
      Given an administrator is signed in and no user has usage in 2026-09
      And the administrator views the empty state of Usage (S-02) for 2026-09
      When the administrator goes to the current month from the empty state
      Then the chosen month should be the current month
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/AdminUsageTests.cs` (the test at line 91 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/AdminUsageTests.cs:91` — picks 2026-09, asserts both texts and the button, clicks it, asserts the current month; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed; drop the second When/Then (decision 2, row 2.14)
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-rxZtbxT — The dashboard shall reload My Usage (S-01) when the "Retry" button is used after a failed load

- **Kinds:** copy, label
- **Current:**
  ```gherkin
  Scenario: [TOR-08-rxZtbxT] The dashboard shall reload My Usage (S-01) when the "Retry" button is used after a failed load
      Given the test fault switch forces the data source to fail
      And "pat@example.com" is on My Usage (S-01) showing "Couldn't load your usage. Check your connection and try again."
      When the test fault switch is cleared and the person clicks the "Retry" button
      Then the stat cards should be visible
      And the text "Couldn't load your usage." should no longer be visible
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-rxZtbxT] The dashboard shall reload My Usage (S-01) when the person retries after a failed load
      Given the test fault switch forces the data source to fail
      And "pat@example.com" is on the error state of My Usage (S-01)
      When the test fault switch is cleared and the person retries
      Then the stat cards should be visible
      And the error state should no longer be shown
  ```
- **Removed:**
  - title "when the "Retry" button is used after a failed load" → "when the person retries after a failed load"
  - "And "pat@example.com" is on My Usage (S-01) showing "Couldn't load your usage. Check your connection and try again."" → "And "pat@example.com" is on the error state of My Usage (S-01)"
  - "When the test fault switch is cleared and the person clicks the "Retry" button" → "When the test fault switch is cleared and the person retries"
  - "And the text "Couldn't load your usage." should no longer be visible" → "And the error state should no longer be shown"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-rxZtbxT] The dashboard shall reload My Usage (S-01) when the person retries after a failed load
      Given the test fault switch forces the data source to fail
      And "pat@example.com" is on the error state of My Usage (S-01)
      When the test fault switch is cleared and the person clicks the control that retries
      Then the stat cards should be visible
      And the error state should no longer be shown
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "clicks the "Retry" button" → "retries".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/MyUsageTests.cs:113` — reaches the error state, clicks Retry, asserts the cards and the text gone; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-sfJ3IWh — The dashboard shall open User Detail (S-03) for a user when their email link on Usage (S-02) is used

- **Kinds:** label, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-08-sfJ3IWh] The dashboard shall open User Detail (S-03) for a user when their email link on Usage (S-02) is used
      Given an administrator is on Usage (S-02) for "2026-11" and the table lists "pat@example.com"
      When the administrator clicks the "pat@example.com" link
      Then the browser should show User Detail (S-03) with the heading "pat@example.com"
      And the "Month" select on User Detail (S-03) should show "2026-11"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-sfJ3IWh] The dashboard shall open User Detail (S-03) for a user when the administrator opens that user from Usage (S-02)
      Given an administrator is on Usage (S-02) for "2026-11" and the table lists "pat@example.com"
      When the administrator opens "pat@example.com" from Usage (S-02)
      Then the browser should show User Detail (S-03) for "pat@example.com"
  ```
- **Removed:**
  - title "when their email link on Usage (S-02) is used" → "when the administrator opens that user from Usage (S-02)"
  - "When the administrator clicks the "pat@example.com" link" → "When the administrator opens "pat@example.com" from Usage (S-02)"
  - "Then the browser should show User Detail (S-03) with the heading "pat@example.com"" → "Then the browser should show User Detail (S-03) for "pat@example.com""
  - "And the "Month" select on User Detail (S-03) should show "2026-11"" → removed (decision 2, row 2.15)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-sfJ3IWh] The dashboard shall open User Detail (S-03) for a user when the administrator opens that user from Usage (S-02)
      Given an administrator is on Usage (S-02) for "2026-11" and the table lists "pat@example.com"
      When the administrator clicks the "pat@example.com" link
      Then the browser should show User Detail (S-03) for "pat@example.com"
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "clicks the "pat@example.com" link" → "opens "pat@example.com" from Usage (S-02)".
- **Second promise:**
  - "User Detail (S-03) opens on the month chosen on Usage (S-02)" — behavior of its own. Decision 2, row 2.15 (Drop recommended: a convenience the administrator can redo with one choice). If split, new requirement:
  ```gherkin
  Scenario: [TOR-08-NEW12] The dashboard shall open User Detail (S-03) on the month chosen on Usage (S-02)
      Given an administrator is on Usage (S-02) for "2026-11" and the table lists "pat@example.com"
      When the administrator opens "pat@example.com" from Usage (S-02)
      Then User Detail (S-03) should show 2026-11 as the chosen month
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs` (the test at line 64 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:64` — clicks the email link, asserts S-03 with its heading and the month select; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed; drop the month carry-over (decision 2, row 2.15)
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-08-v8yv7CR — The dashboard shall show on My Usage (S-01) the same figures my_usage returns for the signed-in person

- **Kinds:** label, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-08-v8yv7CR] The dashboard shall show on My Usage (S-01) the same figures my_usage returns for the signed-in person
      Given the current time is 2026-11-12 10:00 UTC
      And "pat@example.com" with a $25.00 quota has this month 40 synthesized clips costing $12.34 in total and 9 cache hits
      And another user has spent $3.00 this month
      When "pat@example.com" views My Usage (S-01)
      Then the stat cards should show the following values:
          | card              | value                 |
          | Spent             | $12.34                |
          | Quota             | $25.00                |
          | Remaining         | $12.66                |
          | Clips synthesized | 40                    |
          | Cache hits        | 9                     |
          | Resets            | 2026-12-01 00:00 UTC  |
      And the page should not contain the other user's email
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-v8yv7CR] The dashboard shall show on My Usage (S-01) the same figures my_usage returns for the signed-in person
      Given the current time is 2026-11-12 10:00 UTC
      And "pat@example.com" with a $25.00 quota has this month 40 synthesized clips costing $12.34 in total and 9 cache hits
      And another user has spent $3.00 this month
      When "pat@example.com" views My Usage (S-01)
      Then the page should show spent $12.34, quota $25.00, remaining $12.66, clips synthesized 40, cache hits 9 and resets 2026-12-01 00:00 UTC
  ```
- **Removed:**
  - "Then the stat cards should show the following values:" with the table rows "| Spent | $12.34 |", "| Quota | $25.00 |", "| Remaining | $12.66 |", "| Clips synthesized | 40 |", "| Cache hits | 9 |", "| Resets | 2026-12-01 00:00 UTC |" → "Then the page should show spent $12.34, quota $25.00, remaining $12.66, clips synthesized 40, cache hits 9 and resets 2026-12-01 00:00 UTC"
  - "And the page should not contain the other user's email" → removed (decision 2, row 2.16)
- **Narrowing:** yes (provisional — confirmed when applied); the values stay (display formats; the field names are my_usage's).
- **Second promise:**
  - "My Usage (S-01) shows no other user's email" — behavior of its own (an access rule). TOR-02-Dc8Z0Ge checks the same rule through the my_usage tool, not on this screen, so it does not repeat it. Decision 2, row 2.16 (Split recommended: it protects other users' data). New requirement:
  ```gherkin
  Scenario: [TOR-08-NEW13] The dashboard shall show on My Usage (S-01) no other user's email
      Given "pat@example.com" has usage this month
      And another user has spent $3.00 this month
      When "pat@example.com" views My Usage (S-01)
      Then the page should not contain the other user's email
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/MyUsageTests.cs` (the test at line 17 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/MyUsageTests.cs:17` — asserts the six cards and that the other user's email is absent; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed, and split the no-leak promise into TOR-08-NEW13 (decision 2, row 2.16)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-08-wX5QWUB — The dashboard shall return an administrator from User Detail (S-03) to Usage (S-02) through the "Usage" breadcrumb link and, in the empty state, the "Back to Usage" link

- **Kinds:** copy, label, layout
- **Current:**
  ```gherkin
  Scenario: [TOR-08-wX5QWUB] The dashboard shall return an administrator from User Detail (S-03) to Usage (S-02) through the "Usage" breadcrumb link and, in the empty state, the "Back to Usage" link
      Given an administrator is on User Detail (S-03) for "pat@example.com" showing "No usage for pat@example.com in 2026-09"
      When the administrator clicks the "Back to Usage" link
      Then the browser should show Usage (S-02)
      When the administrator opens User Detail (S-03) for "pat@example.com" again and clicks the "Usage" breadcrumb link
      Then the browser should show Usage (S-02)
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-08-wX5QWUB] The dashboard shall return an administrator from User Detail (S-03) to Usage (S-02) through its breadcrumb and, in the empty state, through the empty state's way back
      Given an administrator is on the empty state of User Detail (S-03) for "pat@example.com" in 2026-09
      When the administrator follows the empty state's way back to Usage
      Then the browser should show Usage (S-02)
      When the administrator opens User Detail (S-03) for "pat@example.com" again and follows its breadcrumb back to Usage
      Then the browser should show Usage (S-02)
  ```
- **Removed:**
  - title "through the "Usage" breadcrumb link and, in the empty state, the "Back to Usage" link" → "through its breadcrumb and, in the empty state, through the empty state's way back"
  - "Given an administrator is on User Detail (S-03) for "pat@example.com" showing "No usage for pat@example.com in 2026-09"" → "Given an administrator is on the empty state of User Detail (S-03) for "pat@example.com" in 2026-09"
  - "When the administrator clicks the "Back to Usage" link" → "When the administrator follows the empty state's way back to Usage"
  - "When the administrator opens User Detail (S-03) for "pat@example.com" again and clicks the "Usage" breadcrumb link" → "When the administrator opens User Detail (S-03) for "pat@example.com" again and follows its breadcrumb back to Usage"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-08-wX5QWUB] The dashboard shall return an administrator from User Detail (S-03) to Usage (S-02) through its breadcrumb and, in the empty state, through the empty state's way back
      Given an administrator is on the empty state of User Detail (S-03) for "pat@example.com" in 2026-09
      When the administrator clicks the empty state's link back to Usage
      Then the browser should show Usage (S-02)
      When the administrator opens User Detail (S-03) for "pat@example.com" again and clicks the breadcrumb link back to Usage
      Then the browser should show Usage (S-02)
  ```
- **Narrowing:** yes (provisional — confirmed when applied); "breadcrumb" stays: it is what tells the two paths apart. Generalised When: "clicks the "Back to Usage" link" → "follows the empty state's way back to Usage"; "clicks the "Usage" breadcrumb link" → "follows its breadcrumb back to Usage".
- **Second promise:**
  - none — both paths are the title's
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:85` — clicks Back to Usage, then the breadcrumb, asserting S-02 each time; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

### UX baseline — `09-ux-baseline.feature.md`

#### TOR-09-7aP7tWP — The dashboard shall allow every interactive control to be reached and operated by keyboard alone with no keyboard trap

- **Kinds:** label, procedure, over-constrained
- **Current:**
  ```gherkin
  Scenario: [TOR-09-7aP7tWP] The dashboard shall allow every interactive control to be reached and operated by keyboard alone with no keyboard trap
      Given an administrator is on User Detail (S-03) for "pat@example.com" with the pointer unused
      When the administrator presses Tab repeatedly from the top of the page
      Then focus should reach, in document order, the navigation links, the "Sign out" button, the "Usage" breadcrumb link, the "Month" select, the "Monthly quota (USD)" input, the "Save" button and the "Use default…" button
      And pressing Enter on the focused "Save" button should submit the quota form
      And continuing to press Tab should move focus out of the page content and back to the first control
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-7aP7tWP] The dashboard shall allow every interactive control to be reached and operated by keyboard alone with no keyboard trap
      Given an administrator is on User Detail (S-03) for "pat@example.com" with the pointer unused
      When the administrator moves through the page with the keyboard alone
      Then focus should reach the navigation links and the controls that sign out, return to Usage, choose the month, enter the quota, save it and reset it to the default
      And the quota form should be submittable from the keyboard
      And focus should not be trapped inside the page content
  ```
- **Removed:**
  - "When the administrator presses Tab repeatedly from the top of the page" → "When the administrator moves through the page with the keyboard alone"
  - "Then focus should reach, in document order, the navigation links, the "Sign out" button, the "Usage" breadcrumb link, the "Month" select, the "Monthly quota (USD)" input, the "Save" button and the "Use default…" button" → "Then focus should reach the navigation links and the controls that sign out, return to Usage, choose the month, enter the quota, save it and reset it to the default" ("in document order" removed: the title promises no order)
  - "And pressing Enter on the focused "Save" button should submit the quota form" → "And the quota form should be submittable from the keyboard"
  - "And continuing to press Tab should move focus out of the page content and back to the first control" → "And focus should not be trapped inside the page content"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-09-7aP7tWP] The dashboard shall allow every interactive control to be reached and operated by keyboard alone with no keyboard trap
      Given an administrator is on User Detail (S-03) for "pat@example.com" with the pointer unused
      When the administrator presses Tab repeatedly from the top of the page
      Then focus should reach the navigation links and the controls that sign out, return to Usage, choose the month, enter the quota, save it and reset it to the default
      And pressing Enter on the focused save control should submit the quota form
      And continuing to press Tab should move focus out of the page content and back to the first control
  ```
- **Narrowing:** yes (provisional — confirmed when applied). Generalised When: "presses Tab repeatedly from the top of the page" → "moves through the page with the keyboard alone"; "pressing Enter on the focused "Save" button should submit the quota form" → "the quota form should be submittable from the keyboard"; "continuing to press Tab should move focus out of the page content and back to the first control" → "focus should not be trapped inside the page content". The title is about the keyboard but names no key..
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:514` — tabs through the listed controls in order, submits with Enter, tabs out and back; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-09-9Orj70T — The dashboard shall render an explicit empty state, distinguishable by visible text, when a data-bearing screen has nothing to show

- **Kinds:** copy, label
- **Current:**
  ```gherkin
  Scenario: [TOR-09-9Orj70T] The dashboard shall render an explicit empty state, distinguishable by visible text, when a data-bearing screen has nothing to show
      Given "pat@example.com" is signed in with a $25.00 quota and has no usage in 2026-11
      When the person views My Usage (S-01) for "2026-11"
      Then the main content region should contain the visible text "No usage in 2026-11"
      And the main content region should contain the text "Narration you request through the peak-media tools in Claude Code appears here. Your quota is $25.00 for the month."
      And the main content region should contain a "Go to current month" button
      And the text "Loading your usage…" should not be visible
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-9Orj70T] The dashboard shall render an explicit empty state, distinguishable by visible text, when a data-bearing screen has nothing to show
      Given "pat@example.com" is signed in with a $25.00 quota and has no usage in 2026-11
      When the person views My Usage (S-01) for "2026-11"
      Then the main content region should show an empty state saying that there is no usage in 2026-11 and that the person's quota is $25.00 for the month
      And it should offer a control that goes to the current month
      And no loading state should be shown
  ```
- **Removed:**
  - "Then the main content region should contain the visible text "No usage in 2026-11"" and "And the main content region should contain the text "Narration you request through the peak-media tools in Claude Code appears here. Your quota is $25.00 for the month."" → "Then the main content region should show an empty state saying that there is no usage in 2026-11 and that the person's quota is $25.00 for the month" (the sentence about where narration comes from is dropped as copy)
  - "And the main content region should contain a "Go to current month" button" → "And it should offer a control that goes to the current month"
  - "And the text "Loading your usage…" should not be visible" → "And no loading state should be shown"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UxStatesTests.cs:40` — asserts both texts, the button and no loading text; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-09-CYbsdon — The dashboard shall render the error state of User Detail (S-03) in visible text with a "Retry" button

- **Kinds:** copy, label
- **Current:**
  ```gherkin
  Scenario: [TOR-09-CYbsdon] The dashboard shall render the error state of User Detail (S-03) in visible text with a "Retry" button
      Given an administrator is signed in
      And the test fault switch forces the data source to fail
      When the administrator navigates to User Detail (S-03) for "pat@example.com"
      Then the main content region should contain the visible text "Couldn't load usage for pat@example.com. Check your connection and try again."
      And the main content region should contain a "Retry" button
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-CYbsdon] The dashboard shall render the error state of User Detail (S-03) in visible text with a control that retries the load
      Given an administrator is signed in
      And the test fault switch forces the data source to fail
      When the administrator navigates to User Detail (S-03) for "pat@example.com"
      Then the main content region should show an error state saying that the usage for "pat@example.com" could not be loaded and what to do next
      And it should offer a control that retries the load
  ```
- **Removed:**
  - title "with a "Retry" button" → "with a control that retries the load"
  - "Then the main content region should contain the visible text "Couldn't load usage for pat@example.com. Check your connection and try again."" → "Then the main content region should show an error state saying that the usage for "pat@example.com" could not be loaded and what to do next"
  - "And the main content region should contain a "Retry" button" → "And it should offer a control that retries the load"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:460` — asserts the exact text and the Retry button; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-09-GFQ80Xs — The dashboard shall replace non-essential animation with an instant transition when the reduce-motion preference is set

- **Kinds:** label, over-constrained
- **Current:**
  ```gherkin
  Scenario: [TOR-09-GFQ80Xs] The dashboard shall replace non-essential animation with an instant transition when the reduce-motion preference is set
      Given the browser emulates prefers-reduced-motion: reduce
      And an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator activates the "Use default…" button
      Then the dialog should be fully visible within 50 milliseconds
      And the computed animation-duration and transition-duration of the dialog and its overlay should each be at most 0.01s
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-GFQ80Xs] The dashboard shall replace non-essential animation with an instant transition when the reduce-motion preference is set
      Given the browser emulates prefers-reduced-motion: reduce
      And an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator starts to reset the quota to the default
      Then the confirmation dialog and its overlay should appear with an instant transition
  ```
- **Removed:**
  - "When the administrator activates the "Use default…" button" → "When the administrator starts to reset the quota to the default"
  - "Then the dialog should be fully visible within 50 milliseconds" and "And the computed animation-duration and transition-duration of the dialog and its overlay should each be at most 0.01s" → "Then the confirmation dialog and its overlay should appear with an instant transition" (a timing and a CSS detail the title does not promise)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-09-GFQ80Xs] The dashboard shall replace non-essential animation with an instant transition when the reduce-motion preference is set
      Given the browser emulates prefers-reduced-motion: reduce
      And an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator activates the control that resets the quota to the default
      Then the confirmation dialog and its overlay should appear with an instant transition
  ```
- **Narrowing:** yes (provisional — confirmed when applied); prefers-reduced-motion: reduce stays (platform convention). Generalised When: "activates the "Use default…" button" → "starts to reset the quota to the default".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:409` — activates the button, asserts visible within 50 ms and the computed durations; still checks every clause of Proposed. It fails on this Windows machine today (62 ms against the 50 ms bound, step 3a's Choices line), so the Apply leaves this entry out unless it runs where the test passes.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-09-NtBVF41 — The dashboard shall offer a cancel control for any operation that takes longer than 10 seconds

- **Kinds:** copy, label, layout, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-09-NtBVF41] The dashboard shall offer a cancel control for any operation that takes longer than 10 seconds
      Given "pat@example.com" is signed in
      And the test latency switch delays the data source by 15 seconds
      When the person navigates to My Usage (S-01) and 10 seconds pass
      Then a "Cancel" button should be visible next to the loading text
      When the person clicks the "Cancel" button
      Then the text "Loading your usage…" should not be visible
      And the main content region should contain the text "Loading was cancelled." and a "Retry" button
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-NtBVF41] The dashboard shall offer a cancel control for any operation that takes longer than 10 seconds
      Given "pat@example.com" is signed in
      And the test latency switch delays the data source by 15 seconds
      When the person navigates to My Usage (S-01) and 10 seconds pass
      Then a control that cancels the load should be visible
      When the person cancels the load
      Then the loading state should no longer be shown
  ```
- **Removed:**
  - "Then a "Cancel" button should be visible next to the loading text" → "Then a control that cancels the load should be visible"
  - "When the person clicks the "Cancel" button" → "When the person cancels the load"
  - "Then the text "Loading your usage…" should not be visible" → "Then the loading state should no longer be shown"
  - "And the main content region should contain the text "Loading was cancelled." and a "Retry" button" → removed (decision 2, row 2.17)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-09-NtBVF41] The dashboard shall offer a cancel control for any operation that takes longer than 10 seconds
      Given "pat@example.com" is signed in
      And the test latency switch delays the data source by 15 seconds
      When the person navigates to My Usage (S-01) and 10 seconds pass
      Then a control that cancels the load should be visible
      When the person clicks the cancel control
      Then the loading state should no longer be shown
  ```
- **Narrowing:** yes (provisional — confirmed when applied); 10 and 15 seconds stay (timing budget from `CLAUDE.md`). Generalised When: "clicks the "Cancel" button" → "cancels the load".
- **Second promise:**
  - "a cancelled load says so and offers a retry" — behavior of its own; TOR-08-rxZtbxT covers a retry after a failed load, not after a cancel. Decision 2, row 2.17 (Split recommended: without it the screen after a cancel could be left with no state at all, which the UX Baseline's Screen states line rules out). New requirement:
  ```gherkin
  Scenario: [TOR-09-NEW14] The dashboard shall say on My Usage (S-01) that a cancelled load was cancelled and offer a control that retries it
      Given "pat@example.com" is signed in
      And the test latency switch delays the data source by 15 seconds
      And the person has navigated to My Usage (S-01) and waited 10 seconds
      When the person cancels the load
      Then the main content region should say that loading was cancelled
      And it should offer a control that retries the load
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/UxStatesTests.cs` (the test at line 101 checks both promises: keeps its old cite and adds the new one). The text "Loading was cancelled." is not in `ux/screens.md` today; the Apply adds it there if this split is chosen.
  - Decided against before? no — no earlier record turned this down (`tor-lifecycle search -- cancelled cancel`: no match).
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UxStatesTests.cs:101` — waits 10 s, asserts the Cancel button, clicks it, asserts the loading text gone and the cancelled text with Retry; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed, and split the cancelled-state promise into TOR-09-NEW14 (decision 2, row 2.17)
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-09-P5YL2JO — The dashboard shall render control boundaries and focus indicators at a contrast ratio of at least 3:1 against adjacent colors

- **Kinds:** label
- **Current:**
  ```gherkin
  Scenario: [TOR-09-P5YL2JO] The dashboard shall render control boundaries and focus indicators at a contrast ratio of at least 3:1 against adjacent colors
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      When the border colors of the "Monthly quota (USD)" input, the "Month" select and the "Save" button, and the focus indicator of each, are measured against their adjacent background in the light theme and again in the dark theme
      Then every measured contrast ratio should be at least 3:1
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-P5YL2JO] The dashboard shall render control boundaries and focus indicators at a contrast ratio of at least 3:1 against adjacent colors
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      When the border colors of the quota input, the month select and the control that saves the quota, and the focus indicator of each, are measured against their adjacent background in the light theme and again in the dark theme
      Then every measured contrast ratio should be at least 3:1
  ```
- **Removed:**
  - "When the border colors of the "Monthly quota (USD)" input, the "Month" select and the "Save" button, and the focus indicator of each, are measured" → "When the border colors of the quota input, the month select and the control that saves the quota, and the focus indicator of each, are measured"
- **Narrowing:** yes (provisional — confirmed when applied); 3:1 stays (quality floor from `CLAUDE.md`).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:721` — measures the three controls' borders and focus indicators in both themes; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-09-RA5qSsd — The dashboard shall identify an invalid form field in text next to it that names the problem and the fix, and shall move focus to the first invalid field

- **Kinds:** label, diagnostic, procedure, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-09-RA5qSsd] The dashboard shall identify an invalid form field in text next to it that names the problem and the fix, and shall move focus to the first invalid field
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota is $25.00
      When the administrator types "-5" in the "Monthly quota (USD)" input and clicks the "Save" button
      Then the "Monthly quota (USD)" input should have aria-invalid="true"
      And an element referenced by the input's aria-describedby should contain the text "Enter an amount of $0.00 or more, for example 60."
      And document.activeElement should be the "Monthly quota (USD)" input
      And "pat@example.com"'s my_usage result should still show quota "$25.00"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-RA5qSsd] The dashboard shall identify an invalid form field in text next to it that names the problem and the fix, and shall move focus to the first invalid field
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota is $25.00
      When the administrator tries to save a quota of -5
      Then the quota input should have aria-invalid="true"
      And an element referenced by the input's aria-describedby should say that the amount must be $0.00 or more
      And document.activeElement should be the quota input
  ```
- **Removed:**
  - "When the administrator types "-5" in the "Monthly quota (USD)" input and clicks the "Save" button" → "When the administrator tries to save a quota of -5"
  - "Then the "Monthly quota (USD)" input should have aria-invalid="true"" → "Then the quota input should have aria-invalid="true""
  - "And an element referenced by the input's aria-describedby should contain the text "Enter an amount of $0.00 or more, for example 60."" → "And an element referenced by the input's aria-describedby should say that the amount must be $0.00 or more"
  - "And document.activeElement should be the "Monthly quota (USD)" input" → "And document.activeElement should be the quota input"
  - "And "pat@example.com"'s my_usage result should still show quota "$25.00"" → removed (decision 2, row 2.18)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-09-RA5qSsd] The dashboard shall identify an invalid form field in text next to it that names the problem and the fix, and shall move focus to the first invalid field
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota is $25.00
      When the administrator types "-5" in the quota input and clicks the save control
      Then the quota input should have aria-invalid="true"
      And an element referenced by the input's aria-describedby should say that the amount must be $0.00 or more
      And document.activeElement should be the quota input
  ```
- **Narrowing:** yes (provisional — confirmed when applied); aria-invalid and aria-describedby stay (ARIA structure); $0.00 or more stays (business rule). Generalised When: "types "-5" in the "Monthly quota (USD)" input and clicks the "Save" button" → "tries to save a quota of -5".
- **Second promise:**
  - "an invalid amount leaves the stored quota unchanged" — behavior of its own; no other live requirement checks it (the unit test that did was removed in step 2 of the plan). Decision 2, row 2.18 (Split recommended: it guards the quota a user is charged against). New requirement:
  ```gherkin
  Scenario: [TOR-09-NEW15] The dashboard shall leave a user's quota unchanged when an administrator tries to save an invalid amount
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota is $25.00
      When the administrator tries to save a quota of -5
      Then "pat@example.com"'s my_usage result should still show quota "$25.00"
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs` (the test at line 223 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:223` — types -5, clicks Save, asserts aria-invalid, the exact hint, focus and my_usage $25.00; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed, and split the unchanged-quota promise into TOR-09-NEW15 (decision 2, row 2.18)
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-09-TpkiHjX — The dashboard shall show a visible progress indicator within 1 second of starting any operation that takes longer than 1 second

- **Kinds:** label, procedure, bundled
- **Current:**
  ```gherkin
  Scenario: [TOR-09-TpkiHjX] The dashboard shall show a visible progress indicator within 1 second of starting any operation that takes longer than 1 second
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      And the test latency switch delays the data source by 3 seconds
      When the administrator types "60" in the "Monthly quota (USD)" input and clicks the "Save" button
      Then within 1 second an element with role "progressbar" or role "status" should be visible
      And the "Save" button should be disabled until the operation completes
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-TpkiHjX] The dashboard shall show a visible progress indicator within 1 second of starting any operation that takes longer than 1 second
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      And the test latency switch delays the data source by 3 seconds
      When the administrator saves a quota of 60
      Then within 1 second an element with role "progressbar" or role "status" should be visible
  ```
- **Removed:**
  - "When the administrator types "60" in the "Monthly quota (USD)" input and clicks the "Save" button" → "When the administrator saves a quota of 60"
  - "And the "Save" button should be disabled until the operation completes" → removed (decision 2, row 2.19)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-09-TpkiHjX] The dashboard shall show a visible progress indicator within 1 second of starting any operation that takes longer than 1 second
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      And the test latency switch delays the data source by 3 seconds
      When the administrator types "60" in the quota input and clicks the save control
      Then within 1 second an element with role "progressbar" or role "status" should be visible
  ```
- **Narrowing:** yes (provisional — confirmed when applied); 1 second and the ARIA roles stay (timing budget, ARIA structure). Generalised When: "types "60" in the "Monthly quota (USD)" input and clicks the "Save" button" → "saves a quota of 60".
- **Second promise:**
  - "the control that saves is disabled while the save runs" — behavior of its own. Decision 2, row 2.19 (Drop recommended: saving the same amount twice gives the same result). If split, new requirement:
  ```gherkin
  Scenario: [TOR-09-NEW16] The dashboard shall disable the control that saves a quota while the save runs
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      And the test latency switch delays the data source by 3 seconds
      When the administrator saves a quota of 60
      Then the control that saves the quota should be disabled until the save completes
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs` (the test at line 244 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:244` — types 60, clicks Save, asserts the progress role within 1 s and the disabled button; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed; drop the disabled-control promise (decision 2, row 2.19)
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-09-YFn4LMC — The dashboard shall move focus into a modal dialog on open, keep Tab within it, and return focus to the invoking control on close

- **Kinds:** label, procedure, over-constrained
- **Current:**
  ```gherkin
  Scenario: [TOR-09-YFn4LMC] The dashboard shall move focus into a modal dialog on open, keep Tab within it, and return focus to the invoking control on close
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator activates the "Use default…" button with the keyboard
      Then document.activeElement should be inside the element with role "alertdialog"
      When the administrator presses Tab four times
      Then document.activeElement should still be inside that dialog
      When the administrator presses Escape
      Then the dialog should not be visible
      And document.activeElement should be the "Use default…" button
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-YFn4LMC] The dashboard shall move focus into a modal dialog on open, keep Tab within it, and return focus to the invoking control on close
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator starts to reset the quota to the default with the keyboard
      Then document.activeElement should be inside the element with role "alertdialog"
      When the administrator presses Tab repeatedly
      Then document.activeElement should still be inside that dialog
      When the administrator closes the dialog
      Then the dialog should not be visible
      And document.activeElement should be the control that opened it
  ```
- **Removed:**
  - "When the administrator activates the "Use default…" button with the keyboard" → "When the administrator starts to reset the quota to the default with the keyboard"
  - "When the administrator presses Tab four times" → "When the administrator presses Tab repeatedly" (four is a count the title does not promise; Tab is the title's own key)
  - "When the administrator presses Escape" → "When the administrator closes the dialog" (the title names no closing key)
  - "And document.activeElement should be the "Use default…" button" → "And document.activeElement should be the control that opened it"
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-09-YFn4LMC] The dashboard shall move focus into a modal dialog on open, keep Tab within it, and return focus to the invoking control on close
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator activates the control that resets the quota to the default with the keyboard
      Then document.activeElement should be inside the element with role "alertdialog"
      When the administrator presses Tab repeatedly
      Then document.activeElement should still be inside that dialog
      When the administrator presses Escape
      Then the dialog should not be visible
      And document.activeElement should be the control that opened it
  ```
- **Narrowing:** yes (provisional — confirmed when applied); role "alertdialog" and the focus checks stay (the title is about focus). Generalised When: "activates the "Use default…" button with the keyboard" → "starts to reset the quota to the default with the keyboard"; "presses Escape" → "closes the dialog". "presses Tab four times" → "presses Tab repeatedly" is not one: it removes a count the title does not promise, and Tab stays.
- **Second promise:**
  - none — the three When/Thens are the title's three promises
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:328` — opens the dialog by keyboard, tabs four times, presses Escape, asserts focus each time; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-09-ZbKGrFs — The dashboard shall render an explicit populated state on a data-bearing screen that has data

- **Kinds:** copy, label, layout
- **Current:**
  ```gherkin
  Scenario: [TOR-09-ZbKGrFs] The dashboard shall render an explicit populated state on a data-bearing screen that has data
      Given "pat@example.com" is signed in and has usage in the current month
      When the person navigates to My Usage (S-01)
      Then the stat cards "Spent", "Quota", "Remaining", "Clips synthesized", "Cache hits" and "Resets" should be visible
      And none of the texts "Loading your usage…", "No usage in" and "Couldn't load your usage." should be visible
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-ZbKGrFs] The dashboard shall render an explicit populated state on a data-bearing screen that has data
      Given "pat@example.com" is signed in and has usage in the current month
      When the person navigates to My Usage (S-01)
      Then the figures for spend, quota, remaining amount, clips synthesized, cache hits and reset time should be visible
      And no loading, empty or error state should be shown
  ```
- **Removed:**
  - "Then the stat cards "Spent", "Quota", "Remaining", "Clips synthesized", "Cache hits" and "Resets" should be visible" → "Then the figures for spend, quota, remaining amount, clips synthesized, cache hits and reset time should be visible"
  - "And none of the texts "Loading your usage…", "No usage in" and "Couldn't load your usage." should be visible" → "And no loading, empty or error state should be shown"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UxStatesTests.cs:77` — asserts the six cards and none of the three state texts; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-09-do58nOS — The dashboard shall require an explicit confirmation before an irreversible action, with the safe option as the default and Escape cancelling

- **Kinds:** copy, label, layout
- **Current:**
  ```gherkin
  Scenario: [TOR-09-do58nOS] The dashboard shall require an explicit confirmation before an irreversible action, with the safe option as the default and Escape cancelling
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator activates the "Use default…" button
      Then a dialog with role "alertdialog" should be visible containing the text "Reset pat@example.com to the default quota?"
      And the dialog's first button should be "Cancel" and document.activeElement should be the "Cancel" button
      When the administrator presses Escape
      Then the dialog should not be visible
      And "pat@example.com"'s my_usage result should still show quota "$60.00"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-do58nOS] The dashboard shall require an explicit confirmation before an irreversible action, with the safe option as the default and Escape cancelling
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator starts to reset the quota to the default
      Then a dialog with role "alertdialog" should be visible asking whether to reset "pat@example.com" to the default quota
      And document.activeElement should be the dialog's control that cancels
      When the administrator presses Escape
      Then the dialog should not be visible
      And "pat@example.com"'s my_usage result should still show quota "$60.00"
  ```
- **Removed:**
  - "When the administrator activates the "Use default…" button" → "When the administrator starts to reset the quota to the default"
  - "Then a dialog with role "alertdialog" should be visible containing the text "Reset pat@example.com to the default quota?"" → "Then a dialog with role "alertdialog" should be visible asking whether to reset "pat@example.com" to the default quota"
  - "And the dialog's first button should be "Cancel" and document.activeElement should be the "Cancel" button" → "And document.activeElement should be the dialog's control that cancels" (button order removed: layout)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-09-do58nOS] The dashboard shall require an explicit confirmation before an irreversible action, with the safe option as the default and Escape cancelling
      Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
      When the administrator activates the control that resets the quota to the default
      Then a dialog with role "alertdialog" should be visible asking whether to reset "pat@example.com" to the default quota
      And document.activeElement should be the dialog's control that cancels
      When the administrator presses Escape
      Then the dialog should not be visible
      And "pat@example.com"'s my_usage result should still show quota "$60.00"
  ```
- **Narrowing:** yes (provisional — confirmed when applied); "presses Escape" stays (the title names Escape); role "alertdialog" stays. Generalised When: "activates the "Use default…" button" → "starts to reset the quota to the default".
- **Second promise:**
  - none — not resetting on Escape is what the title's "cancelling" means
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:302` — activates the button, asserts the dialog text, Cancel first and focused, Escape, my_usage $60.00; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-09-dty904j — The dashboard shall render the empty state of User Detail (S-03) in visible text while keeping the quota form available

- **Kinds:** copy, label
- **Current:**
  ```gherkin
  Scenario: [TOR-09-dty904j] The dashboard shall render the empty state of User Detail (S-03) in visible text while keeping the quota form available
      Given an administrator is signed in and "pat@example.com" has no usage in 2026-11
      When the administrator views User Detail (S-03) for "pat@example.com" and "2026-11"
      Then the main content region should contain the visible text "No usage for pat@example.com in 2026-11"
      And the main content region should contain the text "This user requested no narration in this month. You can still change their quota above."
      And the "Monthly quota (USD)" input and the "Save" button should be visible
      And the main content region should contain a "Back to Usage" link
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-dty904j] The dashboard shall render the empty state of User Detail (S-03) in visible text while keeping the quota form available
      Given an administrator is signed in and "pat@example.com" has no usage in 2026-11
      When the administrator views User Detail (S-03) for "pat@example.com" and "2026-11"
      Then the main content region should show an empty state saying that "pat@example.com" has no usage in 2026-11 and that their quota can still be changed
      And the quota input and the control that saves it should be visible
      And it should offer a way back to Usage (S-02)
  ```
- **Removed:**
  - "Then the main content region should contain the visible text "No usage for pat@example.com in 2026-11"" and "And the main content region should contain the text "This user requested no narration in this month. You can still change their quota above."" → "Then the main content region should show an empty state saying that "pat@example.com" has no usage in 2026-11 and that their quota can still be changed"
  - "And the "Monthly quota (USD)" input and the "Save" button should be visible" → "And the quota input and the control that saves it should be visible"
  - "And the main content region should contain a "Back to Usage" link" → "And it should offer a way back to Usage (S-02)"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:442` — asserts both texts, the input and button, and the link; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-09-gadlg25 — The dashboard shall render an explicit error state, distinguishable by visible text, when a data-bearing screen fails to load

- **Kinds:** copy, label
- **Current:**
  ```gherkin
  Scenario: [TOR-09-gadlg25] The dashboard shall render an explicit error state, distinguishable by visible text, when a data-bearing screen fails to load
      Given "pat@example.com" is signed in
      And the test fault switch forces the data source to fail
      When the person navigates to My Usage (S-01)
      Then the main content region should contain the visible text "Couldn't load your usage. Check your connection and try again."
      And the main content region should contain a "Retry" button
      And no stat card should be visible
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-gadlg25] The dashboard shall render an explicit error state, distinguishable by visible text, when a data-bearing screen fails to load
      Given "pat@example.com" is signed in
      And the test fault switch forces the data source to fail
      When the person navigates to My Usage (S-01)
      Then the main content region should show an error state saying that the person's usage could not be loaded and what to do next
      And it should offer a control that retries the load
      And no stat card should be visible
  ```
- **Removed:**
  - "Then the main content region should contain the visible text "Couldn't load your usage. Check your connection and try again."" → "Then the main content region should show an error state saying that the person's usage could not be loaded and what to do next"
  - "And the main content region should contain a "Retry" button" → "And it should offer a control that retries the load"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UxStatesTests.cs:58` — asserts the exact text, the Retry button and no card; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-09-pQcPvui — The dashboard shall associate a label with every form field

- **Kinds:** label
- **Current:**
  ```gherkin
  Scenario: [TOR-09-pQcPvui] The dashboard shall associate a label with every form field
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      When the form controls on the page are inspected
      Then the quota input should have the accessible name "Monthly quota (USD)"
      And the month select should have the accessible name "Month"
      And clicking the visible "Monthly quota (USD)" label should move focus to the quota input
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-pQcPvui] The dashboard shall associate a label with every form field
      Given an administrator is on User Detail (S-03) for "pat@example.com"
      When the form controls on the page are inspected
      Then the quota input should have an accessible name naming the monthly quota in USD
      And the month select should have an accessible name naming the month
      And clicking the quota input's visible label should move focus to the quota input
  ```
- **Removed:**
  - "Then the quota input should have the accessible name "Monthly quota (USD)"" → "Then the quota input should have an accessible name naming the monthly quota in USD"
  - "And the month select should have the accessible name "Month"" → "And the month select should have an accessible name naming the month"
  - "And clicking the visible "Monthly quota (USD)" label should move focus to the quota input" → "And clicking the quota input's visible label should move focus to the quota input"
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:265` — asserts both exact accessible names and the label click; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed. Differs from the plan's entry: "every form control on the page should have an accessible name matching its visible label" is not taken. It widens the scope from the two named controls to every control, which asks more than the test checks, so it would not be narrowing.
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-09-qu5yesw — The dashboard shall display a visible focus indicator on the focused control that is not hidden behind the app header

- **Kinds:** procedure, over-constrained
- **Current:**
  ```gherkin
  Scenario: [TOR-09-qu5yesw] The dashboard shall display a visible focus indicator on the focused control that is not hidden behind the app header
      Given "pat@example.com" is on My Usage (S-01) at a viewport height of 480 CSS px, scrolled to the bottom
      When the person presses Shift+Tab until each control has held focus once
      Then every focused control should have a computed outline or box-shadow that differs from its unfocused style
      And every focused control outside the app header should have a bounding box within the viewport that does not overlap the app header's bounding box
      And every focused control inside the app header should have a bounding box within the viewport
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-qu5yesw] The dashboard shall display a visible focus indicator on the focused control that is not hidden behind the app header
      Given "pat@example.com" is on My Usage (S-01) at a viewport height of 480 CSS px, scrolled to the bottom
      When the person moves focus backwards through every control with the keyboard
      Then every focused control should show a visible focus indicator
      And every focused control outside the app header should have a bounding box within the viewport that does not overlap the app header's bounding box
      And every focused control inside the app header should have a bounding box within the viewport
  ```
- **Removed:**
  - "When the person presses Shift+Tab until each control has held focus once" → "When the person moves focus backwards through every control with the keyboard"
  - "Then every focused control should have a computed outline or box-shadow that differs from its unfocused style" → "Then every focused control should show a visible focus indicator" (the CSS property is an internal detail)
- **If decision 1 is B, keeping the procedure:**
  ```gherkin
  Scenario: [TOR-09-qu5yesw] The dashboard shall display a visible focus indicator on the focused control that is not hidden behind the app header
      Given "pat@example.com" is on My Usage (S-01) at a viewport height of 480 CSS px, scrolled to the bottom
      When the person presses Shift+Tab until each control has held focus once
      Then every focused control should show a visible focus indicator
      And every focused control outside the app header should have a bounding box within the viewport that does not overlap the app header's bounding box
      And every focused control inside the app header should have a bounding box within the viewport
  ```
- **Narrowing:** yes (provisional — confirmed when applied); the bounding-box checks stay (they measure "not hidden behind the header"). Generalised When: "presses Shift+Tab until each control has held focus once" → "moves focus backwards through every control with the keyboard".
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/FocusAndContrastTests.cs:47` — Shift+Tabs through every control, asserts a changed outline or box-shadow and the bounding boxes; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed. Differs from the plan's entry: the two bounding-box Thens stay as written in place of "no focused control should be hidden behind the app header"; they are measurable and already the outcome.
- **Owner:** [x] approve  [ ] skip  [ ] change:   — if decision 1 is B: [ ] keep the procedure  [ ] supersede

#### TOR-09-upSE1xN — The dashboard shall render an explicit loading state, distinguishable by visible text, while a data-bearing screen loads

- **Kinds:** copy
- **Current:**
  ```gherkin
  Scenario: [TOR-09-upSE1xN] The dashboard shall render an explicit loading state, distinguishable by visible text, while a data-bearing screen loads
      Given "pat@example.com" is signed in
      And the test latency switch delays the data source by 3 seconds
      When the person navigates to My Usage (S-01)
      Then within 1 second the main content region should contain the visible text "Loading your usage…"
      And no stat card value should be visible until the load completes
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-upSE1xN] The dashboard shall render an explicit loading state, distinguishable by visible text, while a data-bearing screen loads
      Given "pat@example.com" is signed in
      And the test latency switch delays the data source by 3 seconds
      When the person navigates to My Usage (S-01)
      Then within 1 second the main content region should show a loading state saying that the person's usage is loading
      And no stat card value should be visible until the load completes
  ```
- **Removed:**
  - "Then within 1 second the main content region should contain the visible text "Loading your usage…"" → "Then within 1 second the main content region should show a loading state saying that the person's usage is loading"
- **Narrowing:** yes (provisional — confirmed when applied); 1 second stays (timing budget).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UxStatesTests.cs:14` — asserts the exact loading text within 1 s and no card value; still checks every clause of Proposed. Also cited: `AdminCacheTests.cs:108` and `AdminUsageTests.cs:137` — the same promise on Cache (S-04) and Usage (S-02), distinct cases by the plan's level ruling; they check their own screens' loading text.
- **Recommendation:** Reword as proposed
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-09-9irho1R — The dashboard shall give every screen a unique document title

- **Kinds:** copy
- **Current:**
  ```gherkin
  Scenario: [TOR-09-9irho1R] The dashboard shall give every screen a unique document title
      Given an administrator is signed in
      When the administrator views My Usage (S-01) and then User Detail (S-03) for "pat@example.com"
      Then the document title of My Usage (S-01) should be "My usage · PeakMedia Gateway"
      And the document title of User Detail (S-03) should be "pat@example.com · PeakMedia Gateway"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-9irho1R] The dashboard shall give every screen a unique document title
      Given an administrator is signed in
      When the administrator views My Usage (S-01) and then User Detail (S-03) for "pat@example.com"
      Then the document titles of My Usage (S-01) and User Detail (S-03) should differ
      And the document title of My Usage (S-01) should name My Usage, and that of User Detail (S-03) should name "pat@example.com"
  ```
- **Removed:**
  - "Then the document title of My Usage (S-01) should be "My usage · PeakMedia Gateway"" and "And the document title of User Detail (S-03) should be "pat@example.com · PeakMedia Gateway"" → "Then the document titles of My Usage (S-01) and User Detail (S-03) should differ" / "And the document title of My Usage (S-01) should name My Usage, and that of User Detail (S-03) should name "pat@example.com"" (the brand suffix and the capitalisation are copy)
- **Narrowing:** yes (provisional — confirmed when applied); "should differ" adds nothing — the two exact titles already differ.
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:486` — asserts both exact titles; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed (decision 11 of the plan answered Drop)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

#### TOR-09-hdlqc7J — The dashboard shall show on every screen exactly one visible H1 that matches the document title

- **Kinds:** copy
- **Current:**
  ```gherkin
  Scenario: [TOR-09-hdlqc7J] The dashboard shall show on every screen exactly one visible H1 that matches the document title
      Given an administrator is signed in
      When the administrator views My Usage (S-01) and then User Detail (S-03) for "pat@example.com"
      Then My Usage (S-01) should have exactly one visible h1 element, with the text "My usage"
      And User Detail (S-03) should have exactly one visible h1 element, with the text "pat@example.com"
  ```
- **Proposed:**
  ```gherkin
  Scenario: [TOR-09-hdlqc7J] The dashboard shall show on every screen exactly one visible H1 that matches the document title
      Given an administrator is signed in
      When the administrator views My Usage (S-01) and then User Detail (S-03) for "pat@example.com"
      Then My Usage (S-01) should have exactly one visible h1 element, naming My Usage
      And User Detail (S-03) should have exactly one visible h1 element, naming "pat@example.com"
  ```
- **Removed:**
  - "Then My Usage (S-01) should have exactly one visible h1 element, with the text "My usage"" → "Then My Usage (S-01) should have exactly one visible h1 element, naming My Usage"
  - "And User Detail (S-03) should have exactly one visible h1 element, with the text "pat@example.com"" → "And User Detail (S-03) should have exactly one visible h1 element, naming "pat@example.com""
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - none
- **Tests:** `tests/PeakMediaRemoteMcpServer.E2E/UserDetailTests.cs:486` — asserts one h1 with the exact text on each screen; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed (decision 11 of the plan answered Drop)
- **Owner:** [x] approve  [ ] skip  [ ] change: 

## Notes

- Independent check: a fresh agent that did not draft the list read all 83 entries against L3 step 4, the other requirements' Given/When/Then and the citing tests; it changed nothing. 75 entries were clean. It found 8, all corrected here: TOR-03-E04hqrD (the cacheKey-shape "repeat" of TOR-04-lRsfqBV is a different case: now decision 2, row 2.20); TOR-03-eKeTzs6 (the live test does not check sampleRate: now named partial evidence, and TOR-03-NEW1 names one test); TOR-04-2qCsalR ("its clip was cached" asked more than the old pattern: now "a clip was cached"; the live test is partial evidence); TOR-08-6kh4CnB ("from the empty state" added a place: removed); TOR-08-RiNk9re (the heading removal now names its repeat, TOR-09-hdlqc7J, and the case difference); TOR-08-fX9XW5F (the keeping-the-procedure block no longer keeps "in the app header"); TOR-09-GFQ80Xs ("without animation" asked more than the 0.01 s the test allows: now "with an instant transition"); TOR-09-YFn4LMC (the generalised "Use default…" When is now named, and "Tab four times" → "repeatedly" is a removed count in both blocks, not a generalised When). It confirmed every Current block, every Removed list, the citing tests, the other 28 keeping-the-procedure blocks and all 16 new-requirement blocks.
- Differences from the plan's entries (each named in its entry): TOR-03-J5FXU3j keeps its base64 Then; TOR-04-2qCsalR keeps its summary and progress Thens lifted to their meaning instead of a new "cached": true clause; TOR-06-bPXmWnj is recommended *skip*; TOR-08-leBAXoJ keeps its 480 CSS px breakpoint; TOR-09-pQcPvui does not widen to "every form control"; TOR-09-qu5yesw keeps its two bounding-box Thens. Each plan wording was not narrowing or lost the title's check.
- Repeats judged on the other requirement's Given/When/Then: TOR-01-9QIaBsB → TOR-01-0wIkgxQ; TOR-04-2qCsalR (spend) → TOR-04-xYMUNYV (its Given adds expired URLs only); TOR-05-MUV56KT → TOR-03-RevSWV4; TOR-08-RiNk9re (sign out) → TOR-08-F0Gau1p; TOR-08-RiNk9re (heading) → TOR-09-hdlqc7J (same screen and H1, viewed as an administrator). Claims that did not hold and became decision 2 rows instead: TOR-01-0wIkgxQ → TOR-01-hKj2s2e (that one checks the file holds the record, not that it is first); TOR-01-spPaZpz and TOR-06-WYyXusz → TOR-01-6Q14afY (a normal session, not the error case); TOR-03-E04hqrD → TOR-04-lRsfqBV (a one-clip call with fixed inputs; only its title covers every clip).
- Test runs at the Apply: on this Windows machine about 38 tests fail before any change (CRLF in `NarrationClient.Entries` / `StdioClient.Entries`, a timezone case, the 62 ms dialog timing of TOR-09-GFQ80Xs, the stdio home-directory cache). An entry whose citing test fails is left out, so on this machine the Apply would leave out several entries of features 03–06 and TOR-09-GFQ80Xs [UNCLEAR which exactly: the Draft runs no test]. Run the Apply where the suite passes, or after a quick-fix makes `NarrationClient.JsonBlocks` accept `\r?\n`.
- Screen inventory: every on-screen text an outcome-form Then here refers to is in `docs/product-vision-planning/ux/screens.md` today, except "Loading was cancelled." (TOR-09-NtBVF41's split, row 2.17); the Apply adds it if that split is chosen.
- Health check: `tor-lifecycle check --base develop` finds no problem with any requirement in this list. Outside it: 83 non-blocking finding-E lines, all in the doctor files (48 in the plan, 19 in the report, 16 in the rows), which name replaced IDs as history (TOR-01-65SaYiJ, TOR-01-mDo59qy, and those superseded in steps 9–14).
- Re-litigation check: `tor-lifecycle search` was run for each new requirement block (durationMs, cache hits, saved clips, costUsd, another user's email, invalid amount, cancel, footer version, theme reload, chosen month, disabled save, current month, columns, progress message); no record turned any of them down (the matches were unrelated word hits).
- Other plan notes: TOR-03-uMFP7Oc could also be retired as the same refusal as TOR-03-nt9zDad — a retire, outside a reword batch.
