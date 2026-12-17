# TOR-08-BL7grCM — Sign out after a real Okta sign-in ends the Okta session

**Requirement:** The dashboard shall end the person's Okta session when the person signs out after a
real Okta sign-in.
**Verification:** operator-observed (a person runs this against a real Okta org; tests never call Okta).
The automated counterpart with the stub provider is
`TOR_08_F0Gau1p_sign_out_shows_signed_out_and_ends_the_browser_session` in
`tests/PeakMediaRemoteMcpServer.E2E/SignInTests.cs`. This checklist confirms that a real Okta org accepts
the gateway's sign-out request the way the stub does.

## One-time Okta setup

Use the Okta app, groups and redirect URIs from `tests/manual/TOR-02-hKpbfCf.md` ("Okta administrator
checklist") and `tests/manual/TOR-08-nLHs0pq.md`, with one addition for sign-out:

- App → **General** → **Sign-out redirect URIs:** add `http://localhost:5108/signout-callback-oidc`.
  Without it Okta refuses the sign-out and its session survives.

## Given

- The gateway is configured against an Okta developer (Integrator) org whose app lists the gateway's
  sign-out callback as a sign-out redirect URI. In your own terminal (secrets never leave it):

  ```bash
  set -a; source .env; set +a      # Broker__Upstream*, Admin__Group, OpenRouter__ApiKey
  .venv/bin/python build.py start
  ```

- Open a private browser window at `http://localhost:5108/` and sign in on the Okta page as an
  assigned user. The browser shows **My usage**.

## When

1. Choose **Sign out** in the app header.

## Then — what you should see

- [x] The browser shows Signed Out, with the message **You are signed out**.
- [x] In the same window, open `http://localhost:5108/`. The browser shows the **Okta sign-in page**
      (it asks for the username or password). It does not go straight back to **My usage**.
- [x] `.venv/bin/python build.py log --tail 50` shows
      `Dashboard sign-out is ending the provider session as well.` and no
      `Dashboard sign-out ended the browser session only` line for this sign-out.
- [x] The log holds no ID token, access token, authorization code or client secret.
- [ ] (Expired ID token case, optional — not run) Sign in, leave the window open longer than the ID token's
      lifetime (Okta's default is 1 hour), then sign out and open `/`. The Okta sign-in page shows.

Stop the gateway afterwards: `.venv/bin/python build.py stop`.

## Result

| Date | Operator | Okta org | Result |
|------|----------|----------|--------|
| 2026-12-17 | owner | Okta developer (Integrator) org | Pass (expired-token case not run) |

Note (2026-12-17): the gateway ran in a local container stack (PostgreSQL + S3-compatible store), built from develop at 8b7bb88, in place of `build.py start`. The Okta round trip is the same.
