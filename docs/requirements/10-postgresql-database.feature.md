Feature: 10.0 PostgreSQL Database
    As an operator who runs the gateway on a managed container platform
    I want the gateway to keep all its data in a PostgreSQL database it can sign in to without a stored password
    So that the gateway holds no data on its own disk and no database secret in its configuration


# --------------------------------------------------------------------------------------------------
# Database provider
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-10-UkstK0F] The gateway shall keep its data in the SQLite file at Storage:DatabasePath when Storage:Database:Provider is not set
    Given Storage:Database:Provider is not set
    And Storage:DatabasePath is 'data/peakmedia.db'
    When the gateway is started and a signed-in caller completes one synthesize_narration call
    Then the SQLite file at 'data/peakmedia.db' should hold that call's usage row

Scenario: [TOR-10-ldqTcoX] The gateway shall keep every table in the PostgreSQL database named by ConnectionStrings:PeakMedia when Storage:Database:Provider is "Postgres"
    Given Storage:Database:Provider is "Postgres"
    And ConnectionStrings:PeakMedia names an empty test PostgreSQL database and carries its password
    And Storage:DatabasePath names the directory D
    When the gateway is started and a signed-in caller completes a synthesize_narration call for 2 clips
    Then the caller's my_usage result should show that call's cost as spent this month
    And the PostgreSQL database should hold that call's usage for that caller
    And directory D should hold no database file

Scenario: [TOR-10-aS1F4BS] The gateway shall complete the broker sign-in with its broker state kept in PostgreSQL
    Given Storage:Database:Provider is "Postgres" with an empty test PostgreSQL database
    When an MCP client registers, signs in through the test sign-in server and requests the tool list
    Then the tool list should contain "synthesize_narration", "list_voices" and "my_usage"
    And the PostgreSQL database should hold that client's registration

Scenario: [TOR-10-1rEKrTK] The gateway shall refuse to start when Storage:Database:Provider is "Postgres" and ConnectionStrings:PeakMedia is not set
    Given Storage:Database:Provider is "Postgres"
    And ConnectionStrings:PeakMedia is not set
    And the sign-in settings and OpenRouter__ApiKey are set
    When the gateway is started
    Then the process should exit with a non-zero exit code
    And the standard error should name ConnectionStrings__PeakMedia as the missing setting and say how to set it

Scenario: [TOR-10-pwbTDd3] The gateway shall refuse to start when Storage:Database:Provider is neither "Sqlite" nor "Postgres"
    Given Storage:Database:Provider is "Oracle"
    And the sign-in settings and OpenRouter__ApiKey are set
    When the gateway is started
    Then the process should exit with a non-zero exit code
    And the standard error should name the value "Oracle" and the allowed values "Sqlite" and "Postgres"


# --------------------------------------------------------------------------------------------------
# Schema migrations
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-10-wpsmfCh] The gateway shall create its full schema in an empty PostgreSQL database on first start and change nothing on a later start
    Given Storage:Database:Provider is "Postgres" with an empty test PostgreSQL database
    When the gateway is started, stopped, and started again
    Then each start should answer GET /version with 200
    And after the second start every table should hold the same rows as after the first

Scenario: [TOR-10-Ft2BC17] The gateway shall apply each schema migration exactly once when two gateways start at the same time against one PostgreSQL database
    Given two gateways are configured with the same empty test PostgreSQL database
    When both gateways are started at the same time
    Then both gateways should answer GET /version with 200
    And the database's record of applied migrations should list each migration exactly once

Scenario: [TOR-10-AvgPOKq] The gateway shall stop starting up when a schema migration fails on PostgreSQL
    Given Storage:Database:Provider is "Postgres"
    And the test PostgreSQL database user may not create tables
    When the gateway is started
    Then the process should exit with a non-zero exit code
    And the standard error should hold an Error record that names the migration that failed and the next action
    And no request to GET /version should be answered

Scenario: [TOR-10-Js32034] The gateway shall refuse to start, naming the database and the next action, when its PostgreSQL database cannot be reached
    Given Storage:Database:Provider is "Postgres"
    And ConnectionStrings:PeakMedia names a host where no database answers
    When the gateway is started
    Then the process should exit with a non-zero exit code
    And the standard error should say that the PostgreSQL database could not be reached and name the next action


# --------------------------------------------------------------------------------------------------
# Signing in to PostgreSQL with RDS IAM authentication
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-10-Ytomtpu] The gateway shall sign in to PostgreSQL with an RDS IAM token in place of a password when Storage:Database:Postgres:UseIamAuth is true
    Given Storage:Database:Provider is "Postgres" and Storage:Database:Postgres:UseIamAuth is true
    And Storage:Database:Postgres:Region is "us-east-1"
    And ConnectionStrings:PeakMedia names the host, port, database and user of the test PostgreSQL server and carries no password
    And the test token generator returns "iam-token-1", which the test PostgreSQL server accepts as that user's password
    When the gateway is started and a signed-in caller calls my_usage
    Then the tool result text should not start with "ERROR:"
    And the test token generator should have been asked for a token for that host, port and user in region "us-east-1"

Scenario: [TOR-10-z3L3Cen] The gateway shall get a new RDS IAM token before the current token's 15-minute lifetime ends, so database work keeps succeeding after it
    Given the gateway signs in to the test PostgreSQL server with RDS IAM tokens from the test token generator
    And the test PostgreSQL server accepts each token for 15 minutes after it was generated
    When 20 minutes of gateway time pass and a signed-in caller then calls my_usage
    Then the tool result text should not start with "ERROR:"
    And the test token generator should have been called again before 15 minutes of gateway time had passed

Scenario: [TOR-10-kcURh2X] The gateway shall connect to an AWS RDS for PostgreSQL database with an RDS IAM token signed by the AWS identity it runs under
    # Verification: operator-observed
    Given the gateway is deployed with Storage:Database:Provider "Postgres" and Storage:Database:Postgres:UseIamAuth true
    And ConnectionStrings:PeakMedia names an AWS RDS for PostgreSQL instance and a database user allowed to sign in with IAM
    And no database password appears anywhere in the gateway's configuration or environment
    When a signed-in caller completes one synthesize_narration call
    Then the call should succeed
    And the RDS database should hold that call's usage row


# --------------------------------------------------------------------------------------------------
# Secrets and privacy
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-10-3VuUPA8] The gateway shall never write the PostgreSQL password to its log
    Given Storage:Database:Provider is "Postgres"
    And the environment variable ConnectionStrings__PeakMedia carries the password "pg-test-SECRET-789"
    When the gateway is started and a signed-in caller completes one synthesize_narration call
    Then neither the standard error nor any file under 'logs/' should contain the string "pg-test-SECRET-789"

Scenario: [TOR-10-DGZtbRA] The gateway shall never write an RDS IAM token to its log
    Given the gateway signs in to the test PostgreSQL server with RDS IAM tokens
    And the test token generator returns "iam-test-TOKEN-321"
    When the gateway is started and a signed-in caller completes one synthesize_narration call
    Then neither the standard error nor any file under 'logs/' should contain the string "iam-test-TOKEN-321"

Scenario: [TOR-10-R6FLRlp] The gateway shall never store narration text in its PostgreSQL database
    Given Storage:Database:Provider is "Postgres"
    And a signed-in caller under quota
    When the caller calls synthesize_narration with one clip whose text is "Zebra-quartz-lantern-7391 is the marker sentence."
    Then no column of any row in any table of the PostgreSQL database should contain the string "Zebra-quartz-lantern-7391"
