# Rewording review — the 9 requirements step 17 left out because their tests failed on Windows (2026-12-14)

Applied in CR-uoXRsbx on 2026-12-14; left out: TOR-06-heFgF6C (its only citing test skips on Windows; plan step 17d applies it on macOS or Linux).
Applied in CR-C5ATrti on 2026-12-17 (TOR-06-heFgF6C, split TOR-06-1VBMfPQ; plan-2026-12-16-21-56.md step 3, run on Linux); left out: none.

Step 17a of [plan-2026-12-14-13-39.md](plan-2026-12-14-13-39.md). Nothing here is applied yet: the requirement files are unchanged. No requirement is deleted and no test is removed.

**Where this list comes from.** Step 15 drafted these 9 entries in [rewording-review-2026-12-14-15-24.md](rewording-review-2026-12-14-15-24.md). A fresh agent checked them there, and step 16 marked them. Step 17 applied that list but left these 9 out, because their tests failed on Windows. Commit f657546 fixed the tests on Windows, so the 9 come back here. Each entry is copied from that list unchanged, except where this list says otherwise. Every requirement still reads exactly as it did then. Since then, three things changed:
- **TOR-06-heFgF6C:** its only citing test now skips on Windows. See its entry and the Summary.
- **TOR-06-fTgpl4m:** the test helper now sets the cache folder explicitly. What the test checks did not change.
- **TOR-05-MUV56KT:** step 17 reworded TOR-03-RevSWV4, the requirement whose promise this entry's dropped clause repeats. That repeat still holds.

Step 16's marks are carried over. Step 17b (a delegate for the owner, 2026-12-14) confirmed every mark and changed none.

**What this is.** 9 requirements say more than they need to. Some quote the wording of a message. Others make a second promise beyond their title. The goal for each: correct the **text**, keep the **ID**, change **no test**. That is safe when the new text only *removes* detail: the tests that checked the old text still check everything the new text asks.

**Words used below:**
- *Requirement* — one numbered promise the product makes (`TOR-…`), with the steps that check it.
- *Change Record* — the file under `docs/requirements/changes/` that says what changed in a requirement, why, and who approved it. This batch writes one.
- *Supersede* — replace a requirement with a new one under a new ID. The tests that checked the old one are pointed at the new one, and its epic checks it again in a fresh session.
- *Kinds* — why it was flagged:
  - **bundled** — makes a second promise beyond its title.
  - **copy** — quotes on-screen wording.
  - **diagnostic** — quotes the exact words of an error message.
- *Narrowing* — the new text only removes or loosens detail and adds nothing, and every test that names the requirement passes unchanged. Same ID, same tests, no re-check. Below it is **provisional**: the tests run when the list is applied. An entry whose tests fail or skip then is left out, not applied.
- *Generalised When* — a spelled-out procedure replaced by the action it performs. This project treats it as narrowing (`docs/.peak-workflow.toml` `[lifecycle] generalised_when = "narrowing"`, set by step 17). No entry here generalises a When.
- *Second promise* — for a bundled requirement, each promise beyond its title. It goes one of three ways:
  - it **repeats** another requirement: removed here;
  - it is **dropped**: not worth a requirement;
  - it moves to a **new requirement**: shown in full with a placeholder ID such as `TOR-03-NEW1`, which gets a real ID when applied. Only the tests of that part are pointed at it. A new requirement joins the owning epic (all are Complete) after a fresh agent verifies it against its test.

**How to review.** Answer the decision first. Then, for each entry, tick *approve* or *skip*, or write what to change on its owner line. **An entry with nothing ticked is applied as proposed.** When two answers are ticked, *skip* wins first, then *change*, then *approve*.

## Summary

- 9 requirements: 2 in feature 03, 2 in feature 04, 3 in feature 05, 2 in feature 06.
- 4 move a second promise to a new requirement (decision 1: rows 1.2–1.5 Split). 5 only remove detail (TOR-05-MUV56KT's second promise repeats another requirement and counts here; TOR-03-E04hqrD's is dropped, row 1.1). Each entry is counted once, under the first of these that fits.
- 1 decision, with 5 rows. Step 16 answered every row (its row numbers are given), and the answers are ticked below. Every entry has a recommendation.
- **Where to apply.**
  - **8 entries can apply on this Windows machine.** Commit f657546 made the suite pass here: 206 passed, 0 failed, 2 skipped. The tests naming these 8 are not among the skipped ones. LiveOpenRouterTests, the only skip, is partial evidence for TOR-03-eKeTzs6 and TOR-05-MUV56KT. Each of the two also has a test that runs offline.
  - **TOR-06-heFgF6C needs macOS or Linux.** Its only citing test is marked to skip on Windows, and a skipped test does not count as a pass. An Apply on Windows (step 17c) leaves it out. A later step applies it on macOS or Linux from this same entry.
- Not in this list: none. All 9 are Verified, owned by a Complete epic (8po1tRg, EYGrros, YVOjXtI), outside `# Safety`, not disputed, and named by at least one test. The step-15 list that held them is closed (its `Applied in CR-sUMR5FV` line), so no other open review list holds them. Each Current block below is read from the files as they stand now (develop at `9bd4fa7`).

## Decisions

### 1. For each second promise below: make it a requirement of its own, or drop it?
Each row is a promise that one requirement makes beyond its title. No other requirement makes that promise in the same case. The test that checks it stays either way; only the requirement text changes.
- **Split** — the promise becomes a new requirement with a new ID. Its block is in the entry, with a placeholder ID. The Apply does three things:
  - writes the new requirement into the same feature file;
  - adds a `// Cites <new ID>` comment above the one test that checks it (the only test change);
  - has a fresh agent verify it before it joins the owning epic.

  Cost: one new requirement and one verification each.
- **Drop** — the promise leaves the requirement, and no requirement makes it any more. The test keeps checking it. A later change to that behavior needs no Change Record, and no one is told it was promised.
- **Keep** (row 1.1 only) — the clause stays in the requirement as written.

| Row | Step-15 row | Requirement | Second promise | Answers | Recommended | Owner |
|---|---|---|---|---|---|---|
| 1.1 | 2.20 | TOR-03-E04hqrD | Every cacheKey of a 2-clip call is 64 hex characters + .wav | Keep / Drop | Drop — the naming rule is TOR-04-lRsfqBV's; its title covers every clip | [ ] Keep  [x] Drop |
| 1.2 | 2.4 | TOR-03-eKeTzs6 | durationMs matches the WAV audio (TOR-03-NEW1) | Split / Drop | Split — the skills read durationMs to time video | [x] Split  [ ] Drop |
| 1.3 | 2.6 | TOR-04-csNgnyQ | A cache hit counts in my_usage at no cost (TOR-04-NEW3) | Split / Drop | Split — usage figures callers and admins rely on | [x] Split  [ ] Drop |
| 1.4 | 2.7 | TOR-06-fTgpl4m | Clips before a failed one stay in the local cache (TOR-06-NEW4) | Split / Drop | Split — it makes "run the same request again" true | [x] Split  [ ] Drop |
| 1.5 | 2.8 | TOR-06-heFgF6C | The stdio server reports the provider's cost per clip (TOR-06-NEW5) | Split / Drop | Split — a solo user pays with their own key and reads it | [x] Split  [ ] Drop |

The ticks are step 16's answers; step 17b confirmed every row. A row left unticked takes its recommendation.

## All 9 at a glance

| Requirement | Kinds | Narrowing | Second promise | Tests naming it |
|---|---|---|---|---|
| TOR-03-E04hqrD | bundled | yes | decision 1, row 1.1 | ResultTests.cs |
| TOR-03-eKeTzs6 | bundled | yes | decision 1, row 1.2 | LiveOpenRouterTests.cs (skips without a live key), WavTests.cs |
| TOR-04-bIGlR3O | diagnostic | yes | — | DownloadTests.cs |
| TOR-04-csNgnyQ | bundled | yes | decision 1, row 1.3 | CachedCallTests.cs |
| TOR-05-3cXUiMQ | copy | yes | — | QuotaTests.cs |
| TOR-05-MUV56KT | copy, bundled | yes | repeats another — removed | ChargingTests.cs, CostLookupTests.cs, LiveOpenRouterTests.cs (skips without a live key) |
| TOR-05-zi52cgw | diagnostic | yes | — | QuotaTests.cs |
| TOR-06-fTgpl4m | diagnostic, bundled | yes | decision 1, row 1.4 | UpstreamTests.cs |
| TOR-06-heFgF6C | bundled | yes — on macOS or Linux only | decision 1, row 1.5 | LocalCacheTests.cs (skips on Windows) |

## Entries

### Narration — `03-narration.feature.md`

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
  - "And every "cacheKey" should match /^[0-9a-f]{64}\.wav$/" → removed (decision 1, row 1.1)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "every cacheKey of the call is 64 lowercase hex characters followed by .wav" — does not strictly repeat TOR-04-lRsfqBV: that requirement makes a one-clip call with a fixed model, voice, style and text and checks that one clip's hash; only its title covers every clip. Decision 1, row 1.1: keep the clause or drop it (Drop recommended: the naming rule is TOR-04-lRsfqBV's, and the cacheKey is a key in this block's own key list).
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/ResultTests.cs:5` — asserts one block, the nine keys and the cacheKey shape; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Step 16's mark:** approve, confirmed by step 17b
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
  - "And the clip entry's "durationMs" should equal the WAV data length divided by 48 bytes per millisecond, rounded" → removed (decision 1, row 1.2)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "the reported durationMs matches the WAV audio" — behavior of its own; no other live requirement checks it. The peak-media skills read durationMs to time video. Decision 1, row 1.2 (Split recommended). New requirement:
  ```gherkin
  Scenario: [TOR-03-NEW1] The gateway shall report each clip's "durationMs" as the length of its WAV audio in milliseconds
      Given a signed-in caller has received a synthesize_narration result for one clip
      When the caller downloads the clip's "url"
      Then the clip entry's "durationMs" should equal the WAV data length divided by 48 bytes per millisecond, rounded
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.Tests/Narration/WavTests.cs::TOR_03_eKeTzs6_clip_is_16_bit_mono_24khz_wav` (checks both promises: keeps its old cite and adds the new one). `Narration/LiveOpenRouterTests.cs` also checks durationMs against the real upstream, as partial evidence; it gets no new cite.
  - Decided against before? no — no earlier record turned this down (`tor-lifecycle search -- durationMs`: no match).
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Narration/WavTests.cs:5` — checks the header, sampleRate and durationMs; still checks every clause of Proposed. `Narration/LiveOpenRouterTests.cs:12` — real OpenRouter, skipped without a live key; partial evidence (it checks the header and durationMs, not sampleRate).
- **Recommendation:** Reword as proposed, and split the durationMs promise into TOR-03-NEW1 (decision 1, row 1.2)
- **Step 16's mark:** approve, confirmed by step 17b
- **Owner:** [x] approve  [ ] skip  [ ] change: 

### Shared audio cache — `04-shared-audio-cache.feature.md`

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
- **Step 16's mark:** approve, confirmed by step 17b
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
  - "And "sam@example.com"'s my_usage should show spent "$0.00" and cache hits "1"" → removed (decision 1, row 1.3)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "a clip served from the cache counts in my_usage as a cache hit and adds nothing to spend" — behavior of its own. TOR-05-bLVMjT4 shows cache hits through my_usage but seeds the count, so it does not check the counting. Decision 1, row 1.3 (Split recommended). New requirement:
  ```gherkin
  Scenario: [TOR-04-NEW3] The gateway shall count a clip served from the cache as a cache hit in the caller's my_usage, adding nothing to their spend
      Given caller "pat@example.com" has synthesized a clip with a given model, voice, style and text
      When caller "sam@example.com" calls synthesize_narration with the same model, voice, style and text
      Then "sam@example.com"'s my_usage should show spent "$0.00" and cache hits "1"
  ```
  - Tests of that part: `tests/PeakMediaRemoteMcpServer.Tests/Usage/CachedCallTests.cs` (the test at line 5 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down (`tor-lifecycle search -- cache hits`: only unrelated word matches).
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Usage/CachedCallTests.cs:5` — asserts cached, costUsd 0, zero requests and the my_usage values; still checks every clause of Proposed.
- **Recommendation:** Reword as proposed, and split the my_usage promise into TOR-04-NEW3 (decision 1, row 1.3)
- **Step 16's mark:** approve, confirmed by step 17b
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
- **Step 16's mark:** approve, confirmed by step 17b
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
  - "the result's summary shows the call's cost" repeats TOR-03-RevSWV4 — removed. That requirement checks that the summary line gives the call's cost as the total OpenRouter reports, on a synthesize_narration result; the 3 cached clips in its Given do not change what the cost figure must show. Step 17 reworded TOR-03-RevSWV4 (CR-sUMR5FV); its Then still checks the call's cost on the summary line, so the repeat still holds.
- **Tests:** `tests/PeakMediaRemoteMcpServer.Tests/Usage/ChargingTests.cs:10` — asserts the three costUsd values, the summary and the my_usage values; `Narration/CostLookupTests.cs:5` (in part); `Narration/LiveOpenRouterTests.cs:13` — real OpenRouter, skipped without a live key. ChargingTests still checks every clause of Proposed.
- **Recommendation:** Reword as proposed
- **Step 16's mark:** approve, confirmed by step 17b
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
- **Step 16's mark:** approve, confirmed by step 17b
- **Owner:** [x] approve  [ ] skip  [ ] change: 

### Stdio server — `06-stdio-server.feature.md`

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
  - "And a WAV file for clip 1 should exist in the local cache directory" → removed (decision 1, row 1.4)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "clips synthesized before the failed one stay in the local cache" — behavior of its own; it is what makes "run the same request again to continue" true. Decision 1, row 1.4 (Split recommended). New requirement:
  ```gherkin
  Scenario: [TOR-06-NEW4] The stdio server shall keep in the local cache the clips it synthesized before a clip that failed
      Given PEAK_MEDIA_OPENROUTER_API_KEY is set
      And the fake OpenRouter answers clip 1 with audio and every request for clip 2 with status 503
      When the client calls synthesize_narration with 3 uncached clips
      Then a WAV file for clip 1 should exist in the local cache directory
  ```
  - Tests of that part: `tests/PeakMediaMcpServer.Tests/SoloNarration/UpstreamTests.cs` (the test at line 39 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down.
- **Tests:** `tests/PeakMediaMcpServer.Tests/SoloNarration/UpstreamTests.cs:39` — asserts the exact text, 2 requests for clip 2 and clip 1's WAV; still checks every clause of Proposed. Since step 15, `tests/TestSupport/StdioClient.cs` sets `PEAK_MEDIA_TTS_CACHE` to `H/.cache/peak-media/tts` (commit f657546), so the local cache directory is set explicitly on every OS; the test itself and what it asserts are unchanged.
- **Recommendation:** Reword as proposed, and split the saved-clips promise into TOR-06-NEW4 (decision 1, row 1.4)
- **Step 16's mark:** approve, confirmed by step 17b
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
  - "And every clip entry should have a "costUsd" equal to the cost the fake OpenRouter reported" → removed (decision 1, row 1.5)
- **Narrowing:** yes (provisional — confirmed when applied).
- **Second promise:**
  - "the stdio server reports, per clip, the cost OpenRouter reported" — behavior of its own. TOR-06-PY6kH1r checks only that the stdio clip entry has the same keys as the gateway's, not the cost value. Decision 1, row 1.5 (Split recommended: a solo user pays with their own key and reads this field). New requirement:
  ```gherkin
  Scenario: [TOR-06-NEW5] The stdio server shall report for each synthesized clip the cost OpenRouter reported for it
      Given PEAK_MEDIA_OPENROUTER_API_KEY is set and PEAK_MEDIA_TTS_CACHE is not set
      When the client calls synthesize_narration with 2 uncached clips
      Then every clip entry should have a "costUsd" equal to the cost the fake OpenRouter reported
  ```
  - Tests of that part: `tests/PeakMediaMcpServer.Tests/SoloNarration/LocalCacheTests.cs` (the test at line 6 checks both promises: keeps its old cite and adds the new one).
  - Decided against before? no — no earlier record turned this down (`tor-lifecycle search -- costUsd`: no match).
- **Tests:** `tests/PeakMediaMcpServer.Tests/SoloNarration/LocalCacheTests.cs:6` — asserts path, no url, the WAV and costUsd; still checks every clause of Proposed. Since step 15 (commit f657546) the test carries `[NotOnWindowsFact]`: it needs `PEAK_MEDIA_TTS_CACHE` unset, and on Windows the server finds home through the user profile, so the test would write into the real profile cache. Its assertions are unchanged (the path check now uses `Path.Combine`, the same path on macOS and Linux). **It runs only on macOS or Linux.** It is the only test naming this requirement and its split part, so an Apply on Windows leaves this entry out (a skipped test is not a passing one) and the entry is applied on macOS or Linux.
- **Recommendation:** Reword as proposed, and split the cost promise into TOR-06-NEW5 (decision 1, row 1.5) — on macOS or Linux
- **Step 16's mark:** approve, confirmed by step 17b
- **Owner:** [x] approve  [ ] skip  [ ] change: 

## Notes

- **Step 17b review (develop `9c0fd59`).** A delegate that did not draft this list read every entry again:
  - Each Current block matches `tor-lifecycle text` exactly.
  - Each Proposed block only removes or loosens detail, and the Removed lines name every changed clause.
  - Each cited test still asserts every clause of Proposed and of its new block: `ResultTests.cs:7`, `WavTests.cs:8`, `DownloadTests.cs:29`, `CachedCallTests.cs:8`, `QuotaTests.cs:22` and `:73`, `ChargingTests.cs:13`, `UpstreamTests.cs:41`, `LocalCacheTests.cs:10`.
  - The repeat claim (TOR-05-MUV56KT → TOR-03-RevSWV4) and the three "not covered" claims hold.
  - None of the 9 is in a `# Safety` section.
  - Considered, not changed: TOR-06-NEW5 keeps "PEAK_MEDIA_TTS_CACHE is not set" in its Given. The cost promise does not depend on it, but it matches the one test exactly, and it narrows nothing anyone relies on.
- **Independent check: reused from step 15. No new check was run.** A fresh agent checked all 9 entries in the step-15 list. It changed nothing there. It corrected 2 of the 9 entries, and the list holds the corrected text:
  - TOR-03-E04hqrD: the "repeat" of TOR-04-lRsfqBV covers a different case, so it became a decision row.
  - TOR-03-eKeTzs6: the live test does not check sampleRate, so it is named as partial evidence.

  The reuse holds because nothing that check read has changed:
  - Every Current block is unchanged. `tor-lifecycle text` prints each one exactly as that list quotes it.
  - Every Proposed block and new-requirement block is copied verbatim.
  - No citing test file changed its assertions since step 15. The only changes:
    - `LocalCacheTests.cs` gained `[NotOnWindowsFact]`, and its path check now uses `Path.Combine`.
    - `tests/TestSupport/StdioClient.cs` now sets `PEAK_MEDIA_TTS_CACHE` for every stdio test that does not set or remove it.

  The drafting session read those diffs (`git diff 7a82807..HEAD -- tests/`). They change no clause that a test checks. The step-17b reviewer reads every entry again.
- **Repeats, judged on the other requirement's Given/When/Then.**
  - TOR-05-MUV56KT → TOR-03-RevSWV4 holds. Step 17 reworded RevSWV4 (CR-sUMR5FV). Its Then still checks that the summary line gives the call's cost.
  - TOR-03-E04hqrD → TOR-04-lRsfqBV does not hold: that requirement checks a one-clip call with fixed inputs. It stays decision 1, row 1.1.
  - TOR-04-csNgnyQ's second promise is not covered by TOR-05-bLVMjT4, which seeds the cache-hit count and does not count hits.
  - TOR-06-heFgF6C's second promise is not covered by TOR-06-PY6kH1r, which compares keys, not the cost value.

  All four were re-read at develop `9bd4fa7`.
- **Re-litigation check:** `tor-lifecycle search` was run again for each new requirement block (`durationMs`, `cache hit`, `clips saved before`, `costUsd`). No record turned any of them down. Every search exited 0.
- **Test runs at the Apply.**
  - The 8 Windows entries: the suite passes on this Windows machine since commit f657546 (206 passed, 0 failed, 2 skipped). The Draft runs no test, so their narrowing verdicts stay provisional until step 17c runs their citing tests.
  - TOR-06-heFgF6C and its split TOR-06-NEW5: `LocalCacheTests.cs::TOR_06_heFgF6C_clips_written_to_home_cache_with_path_and_reported_cost` skips on Windows. It is the only test that names either one, and no other stdio test checks that `costUsd` equals the cost the provider reported. They apply only on macOS or Linux.
- **Screen inventory:** none of these 9 requirements names a dashboard screen. No `ux/screens.md` or wireframe change follows.
- **Health check:** `tor-lifecycle check --base develop` finds no problem with any requirement in this list (0 blocking). Outside it there are 85 non-blocking finding-E lines, all in the doctor files: 48 in the plan, 19 in the report, 16 in the rows and 2 in the step-15 list. They name replaced IDs as history.
