# TOR-11-1RFLvkB — Clips are stored in and served from an AWS S3 bucket with the gateway's own AWS identity

**Requirement:** The gateway shall store and serve clips in an AWS S3 bucket using the AWS identity it
runs under.
**Verification:** operator-observed (a person runs this against a real AWS account; tests never call AWS).
The automated counterparts use the S3-compatible test server: `tests/PeakMediaRemoteMcpServer.Tests/Storage/S3AudioStoreTests.cs`
(TOR-11-LQ2vBxp, TOR-11-XcDjHW7, TOR-11-jea2qMm, TOR-11-o6zO2mU).

## One-time AWS setup

1. Create a private S3 bucket, here called `my-bucket`. Keep **Block all public access** on.
2. Give the role the gateway runs under (EC2 instance role or ECS task role) this policy on the bucket,
   and nothing broader:
   - `s3:PutObject`, `s3:GetObject`, `s3:DeleteObject` on `arn:aws:s3:::my-bucket/clips/*`
3. Do not create an access key for the gateway.

## Given

- The gateway is deployed at `https://<gateway-host>` on a host or task that runs under the role above,
  with these settings (environment variables or `appsettings.json`):

  ```text
  Storage__Audio__Provider=S3
  Storage__Audio__Bucket=my-bucket
  Storage__Audio__Prefix=clips/
  Storage__Audio__Region=<bucket-region>
  ```

- No AWS access key appears anywhere in the gateway's configuration or environment. Check on the host:

  ```bash
  env | grep -E 'AWS_ACCESS_KEY_ID|AWS_SECRET_ACCESS_KEY|AWS_SESSION_TOKEN'   # prints nothing
  grep -rE 'AKIA|ASIA|aws_secret' /app/appsettings*.json                    # prints nothing
  ```

- The gateway log shows `Audio store: S3 bucket my-bucket, prefix clips/` at startup.

## When

1. From an MCP client signed in to `https://<gateway-host>/mcp`, call `synthesize_narration` with one clip,
   for example `{"clips":[{"n":1,"text":"An operator check of the S3 audio store."}]}`.
2. Note the clip's `cacheKey` and `url` in the result.
3. Download the `url` (no sign-in header needed): `curl -sS -o clip.wav -w '%{http_code} %{content_type}\n' '<url>'`.

## Then — what you should see

- [ ] In the AWS console (or `aws s3 ls s3://my-bucket/clips/`), the bucket holds the object
      `clips/<cacheKey>`.
- [ ] The download prints `200 audio/wav`, with no redirect to an `amazonaws.com` address.
- [ ] `clip.wav` plays, and `file clip.wav` reports `RIFF (little-endian) data, WAVE audio`.

## Result

| Date | Operator | AWS region | Result |
|------|----------|------------|--------|
|      |          |            |        |
