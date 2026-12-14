Feature: 11.0 Stateless Runtime
    As an operator who runs the gateway with no local volume
    I want the gateway's audio, its cookie keys, and its background work to live in shared storage
    So that a restart or a second copy of the gateway loses nothing and nobody has to sign in again


# --------------------------------------------------------------------------------------------------
# Audio store
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-11-0eFwUEj] The gateway shall store cached clips in the audio directory next to its database when Storage:Audio:Provider is not set
    Given Storage:Audio:Provider is not set
    And Storage:DatabasePath is 'data/peakmedia.db'
    When a signed-in caller synthesizes a clip with cacheKey K
    Then a valid WAV file named K should exist in the audio directory under 'data/'

Scenario: [TOR-11-irhTSpc] The gateway shall store each synthesized clip as the object "<prefix><cacheKey>" in the configured bucket when Storage:Audio:Provider is "S3"
    Given Storage:Audio:Provider is "S3" with Storage:Audio:Bucket "peakmedia-test" and Storage:Audio:Prefix "clips/" on the test S3-compatible server
    When a signed-in caller synthesizes a clip with cacheKey K
    Then the bucket "peakmedia-test" should hold the object "clips/K" whose bytes are a valid WAV
    And no WAV file should exist next to the gateway's database

Scenario: [TOR-11-XcDjHW7] The gateway shall serve a clip kept in S3 through its own /clips/{token} address, so the bucket stays private
    Given Storage:Audio:Provider is "S3"
    And a signed-in caller holds the url that synthesize_narration returned for the clip with cacheKey K
    When the client sends GET to that url
    Then the response status should be 200 with Content-Type "audio/wav"
    And the response body should equal the bytes of the clip's object in the bucket
    And the response should not redirect the client to the bucket

Scenario: [TOR-11-jea2qMm] The gateway shall treat a cached clip whose S3 object is missing as a cache miss and synthesize it again
    Given Storage:Audio:Provider is "S3" with Storage:Audio:Prefix "clips/"
    And the cache lists the clip with cacheKey K, but the object "clips/K" has been deleted from the bucket
    When a signed-in caller calls synthesize_narration for that clip
    Then the clip's result should report "cached": false
    And the bucket should hold the object "clips/K" again

Scenario: [TOR-11-Qhq7pZ1] The gateway shall delete an evicted clip's object from the S3 bucket
    Given Storage:Audio:Provider is "S3"
    And Storage:CacheMaxGb is set so that the cache holds at most 3 clips of the test size
    And the cache holds clips A, B and C, with A the least recently used
    When a caller synthesizes clip D and the eviction service has run
    Then the bucket should no longer hold clip A's object
    And the bucket should still hold the objects of clips B, C and D

Scenario: [TOR-11-QhDwkwJ] The gateway shall refuse to start when Storage:Audio:Provider is "S3" and Storage:Audio:Bucket is not set
    Given Storage:Audio:Provider is "S3"
    And Storage:Audio:Bucket is not set
    And the sign-in settings and OpenRouter__ApiKey are set
    When the gateway is started
    Then the process should exit with a non-zero exit code
    And the standard error should name Storage:Audio:Bucket as the missing setting and say how to set it


# --------------------------------------------------------------------------------------------------
# Data Protection keys
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-11-VWDO8qv] The gateway shall keep the keys that protect dashboard cookies in its database, so a dashboard session survives a restart
    Given a user is signed in to the dashboard and the browser holds the gateway's session cookie
    When the gateway is stopped and started again with the same database on a fresh filesystem
    Then the browser's next GET / with that cookie should show My Usage (S-01) for that user without sending the browser to sign in

Scenario: [TOR-11-uPFMduM] The gateway shall accept a dashboard session cookie issued by another copy of the gateway that shares its database
    Given gateways A and B share one test PostgreSQL database
    And a user signed in to the dashboard on gateway A and the browser holds A's session cookie
    When the browser sends GET / with that cookie to gateway B
    Then gateway B should show My Usage (S-01) for that user without sending the browser to sign in

Scenario: [TOR-11-WAgsQHB] The gateway shall complete a dashboard sign-in whose callback reaches a different copy of the gateway from the one that started it
    Given gateways A and B share one test PostgreSQL database
    And a browser started the dashboard sign-in on gateway A
    When the test sign-in server's callback for that sign-in reaches gateway B
    Then gateway B should complete the sign-in and show My Usage (S-01)


# --------------------------------------------------------------------------------------------------
# Cache eviction across copies
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-11-Uj34lmU] The gateway shall let only one copy run a cache eviction at a time when several share one PostgreSQL database, so the cache is never trimmed twice
    Given gateways A and B share one test PostgreSQL database and one test bucket
    And Storage:CacheMaxGb is set so that the cache holds at most 3 clips of the test size
    And the cache holds 5 clips
    When the eviction services of gateways A and B run at the same time
    Then exactly the 2 least recently used clips should have been evicted
    And the cache should hold the other 3 clips


# --------------------------------------------------------------------------------------------------
# Restart with no local state
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-11-jjlP1YR] The gateway shall keep usage records, quota overrides and cached audio across a restart when it runs with PostgreSQL and S3 and no writable volume
    Given Storage:Database:Provider is "Postgres" and Storage:Audio:Provider is "S3"
    And a caller has spent $0.52 this month and an administrator has set that caller's quota to $60.00
    And one clip with cacheKey K is in the gateway cache
    When the gateway is stopped and started again on a fresh filesystem with the same database and bucket
    Then the caller's my_usage result should show spent "$0.52" and quota "$60.00"
    And a synthesize_narration call for the clip with cacheKey K should report "cached": true

Scenario: [TOR-11-U1BIteO] The gateway shall honor access tokens and clip download links it issued before a restart
    Given Storage:Database:Provider is "Postgres" and Storage:Audio:Provider is "S3"
    And a caller holds a gateway access token and a clip download url issued 2 minutes earlier
    When the gateway is stopped and started again on a fresh filesystem with the same database and bucket
    Then a tool call with that access token should succeed
    And GET on that download url should return 200 with the clip's WAV

Scenario: [TOR-11-1RFLvkB] The gateway shall store and serve clips in an AWS S3 bucket using the AWS identity it runs under
    # Verification: operator-observed
    Given the gateway is deployed with Storage:Audio:Provider "S3" naming a private AWS S3 bucket
    And no AWS access key appears anywhere in the gateway's configuration or environment
    When a signed-in caller completes one synthesize_narration call and downloads one clip url
    Then the bucket should hold that clip's object
    And the download should return the clip's WAV
