# TOR-10-kcURh2X — The gateway connects to AWS RDS for PostgreSQL with an RDS IAM token

**Requirement:** The gateway shall connect to an AWS RDS for PostgreSQL database with an RDS IAM token
signed by the AWS identity it runs under.
**Verification:** operator-observed (a person runs this against a real AWS account; tests never call AWS).
The automated counterparts against the test PostgreSQL server are
`TOR_10_2fD6FSA_signs_in_with_an_rds_iam_token_in_place_of_a_password` and
`TOR_10_z3L3Cen_gets_a_new_token_before_the_15_minute_lifetime_ends` in
`tests/PeakMediaRemoteMcpServer.Tests/Storage/PostgresIamTests.cs`.

Placeholders: `<rds-endpoint>` (the instance endpoint), `<db-name>`, `<db-user>`, `<account-id>`,
`<resource-id>` (the instance's `DbiResourceId`). The region in the examples is `us-east-1`; use the
instance's own region.

## One-time AWS setup

1. The RDS for PostgreSQL instance has **IAM database authentication** turned on
   (Console → RDS → instance → Modify → Database authentication → Password and IAM).
2. As the master user, create the gateway's database user and grant it IAM sign-in and table creation:

   ```sql
   CREATE USER <db-user>;
   GRANT rds_iam TO <db-user>;
   CREATE DATABASE <db-name> OWNER <db-user>;
   ```

3. The AWS identity the gateway runs under (instance profile, task role or your local profile) has an
   IAM policy that allows `rds-db:connect` on
   `arn:aws:rds-db:us-east-1:<account-id>:dbuser:<resource-id>/<db-user>`.
4. The machine running the gateway can reach `<rds-endpoint>:5432` (security group / network).

## Given

- No database password appears anywhere in the gateway's configuration or environment. Check:
  `ConnectionStrings__PeakMedia` has no `Password=` part, and no `PGPASSWORD` or `.pgpass` is present.
- The gateway runs with these settings (plus the usual sign-in and OpenRouter settings in `.env`):

  ```bash
  export Storage__Database__Provider=Postgres
  export Storage__Database__Postgres__UseIamAuth=true
  export Storage__Database__Postgres__Region=us-east-1
  export ConnectionStrings__PeakMedia="Host=<rds-endpoint>;Port=5432;Database=<db-name>;Username=<db-user>;SSL Mode=Require"
  .venv/bin/python build.py start
  ```

- The gateway's log (`.venv/bin/python build.py log --tail 20`) shows
  `Storage: PostgreSQL database at <rds-endpoint>/<db-name>` and no `[ERR]` or `[FTL]` record.

## When

1. Sign in to the gateway from your MCP client (or `.venv/bin/python build.py mcp tools --oauth`).
2. Call `synthesize_narration` once with one short clip, e.g.
   `.venv/bin/python build.py mcp call synthesize_narration '{"clips":[{"n":1,"text":"Hello from RDS."}]}' --oauth`.

## Then — what you should see

- [ ] The call succeeds: the result text does not start with `ERROR:` and lists one clip.
- [ ] As `<db-user>` (sign in with a token from `aws rds generate-db-auth-token --hostname <rds-endpoint> --port 5432 --username <db-user> --region us-east-1`),
      `SELECT subject, model, characters, at_utc FROM usage_log ORDER BY id DESC LIMIT 1;` returns that
      call's usage row (your subject, the model used, 15 characters).
- [ ] The gateway's stderr and files under `logs/` contain no token (search for `X-Amz-Signature`:
      `.venv/bin/python build.py log X-Amz-Signature` finds nothing).

Stop the gateway afterwards: `.venv/bin/python build.py stop`.
