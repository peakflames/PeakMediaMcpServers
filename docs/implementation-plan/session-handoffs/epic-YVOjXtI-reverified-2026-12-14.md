# Epic YVOjXtI: Stdio server and client contract — Reverified 2026-12-14

**Verified by:** `/peak-workflow:wrapup-epic YVOjXtI reverify` (model: claude-opus-5-5, fresh session)

| TOR ID | Title | Was | Verdict | Evidence |
|--------|-------|-----|---------|----------|
| TOR-06-c4nmbP5 | The stdio server shall synthesize a clip again, and replace the cached file, when the file under the clip's cacheKey is not a valid WAV | Verification failed (2026-12-14: NOT RUN GREEN - passes by reading the code; its test fails on Windows (HOME ignored by UserProfile, CRLF JSON block); reverify on macOS or Linux (plan step 3b)) | PASS | tests/PeakMediaMcpServer.Tests/SoloNarration/LocalCacheTests.cs:74 (system level: drives the built stdio server as a child process through `StdioClient`; passes on Windows), src/PeakMediaMcpServer/LocalClipStore.cs:31 (an invalid WAV is a miss), src/PeakMediaMcpTools/Narration/WavAudio.cs:43 (validity check), src/PeakMediaMcpTools/Narration/NarrationService.cs:76 (a miss is synthesized and saved over the old file) |

Tests gate: PASS (full suite with `dotnet test PeakMediaMcpServers.sln` on Windows 11: 206 passed, 0 failed, 2 skipped — the live OpenRouter test and TOR_06_heFgF6C, which is skipped on Windows). UX Baseline: N/A — no UI requirement in scope.

Note on the evidence: the test checks "a request for that clip" with `Assert.Single(fake.Requests)`. The call sends one clip, so the single request is that clip's request.

---

# Epic YVOjXtI: Stdio server and client contract — Reverified 2026-12-14

**Verified by:** `/peak-workflow:wrapup-epic YVOjXtI reverify` (model: claude-opus-5-5, fresh session)

| TOR ID | Title | Was | Verdict | Evidence |
|--------|-------|-----|---------|----------|
| TOR-06-9pHfHvV | The stdio server shall report a rejected OpenRouter key with an error that tells the user to fix their own key, without revealing the key | Verification failed (2026-12-14: NOT RUN GREEN - passes by reading the code; its test fails on Windows (HOME ignored by UserProfile, CRLF JSON block); reverify on macOS or Linux (plan step 3b)) | PASS | tests/PeakMediaMcpServer.Tests/SoloNarration/SoloKeyTests.cs:62 (system level: drives the built stdio server as a child process through `StdioClient`, with `PEAK_MEDIA_OPENROUTER_API_KEY` set and the fake OpenRouter answering 401; passes on Windows), src/PeakMediaMcpTools/OpenRouter/SpeechError.cs:54 (401 is KeyRejected), src/PeakMediaMcpTools/Narration/NarrationService.cs:266 (KeyRejected returns the account's message), src/PeakMediaMcpTools/Narration/NarrationAccount.cs:19 (the stdio server's message names the user's key and PEAK_MEDIA_OPENROUTER_API_KEY), src/PeakMediaMcpServer/Program.cs:105 (the stdio server uses that account) |

Tests gate: PASS (full suite with `dotnet test PeakMediaMcpServers.sln` on Windows 11: 206 passed, 0 failed, 2 skipped — the live OpenRouter test and TOR_06_heFgF6C, which is skipped on Windows). UX Baseline: N/A — no UI requirement in scope.

Note on the evidence: the test asserts the exact message text, which starts with "ERROR:", says the user's OpenRouter key was rejected and names PEAK_MEDIA_OPENROUTER_API_KEY. It checks the key is absent from the whole JSON-RPC response (`RawResponse`), not only the result text.
