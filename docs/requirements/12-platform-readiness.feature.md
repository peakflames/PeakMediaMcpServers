Feature: 12.0 Platform Readiness
    As an operator who runs the gateway on a managed container platform behind a TLS-terminating proxy
    I want health probes, correct public addresses, stderr-only logs, and a dashboard that needs no sticky sessions
    So that the platform can start, check, route to and restart the gateway with no special handling


# --------------------------------------------------------------------------------------------------
# Health endpoints
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-12-kvBBscu] The gateway shall answer GET /healthz with 200 without sign-in while its process runs, even when its database does not answer
    Given the gateway is running
    And its database has stopped answering
    And the request carries no Authorization header and no session cookie
    When the client sends GET /healthz
    Then the response status should be 200

Scenario: [TOR-12-QbmNIBj] The gateway shall answer GET /readyz with 200 without sign-in when its database answers a query and its audio store is reachable
    Given the gateway is running with a database that answers and an audio store that is reachable
    And the request carries no Authorization header and no session cookie
    When the client sends GET /readyz
    Then the response status should be 200

Scenario: [TOR-12-4BKrKne] The gateway shall answer GET /readyz with 503 and a problem-details body naming the database when its database does not answer
    Given the gateway is running
    And its database has stopped answering
    When the client sends GET /readyz
    Then the response status should be 503
    And the response Content-Type should be "application/problem+json"
    And the response body's "detail" should name the database as the dependency that failed and name the next action

Scenario: [TOR-12-VSuQI20] The gateway shall answer GET /readyz with 503 and a problem-details body naming the audio store when its audio store is not reachable
    Given Storage:Audio:Provider is "S3"
    And the configured bucket does not exist on the test S3-compatible server
    When the client sends GET /readyz
    Then the response status should be 503
    And the response Content-Type should be "application/problem+json"
    And the response body's "detail" should name the audio store as the dependency that failed and name the next action

Scenario: [TOR-12-fdxB8Od] The gateway shall return no user data and no configuration values from GET /healthz and GET /readyz
    Given the caller "pat@example.com" has used the gateway
    And ConnectionStrings:PeakMedia names the host "db.example.com" and Storage:Audio:Bucket is "peakmedia-test"
    And the configured bucket does not exist on the test S3-compatible server
    When the client sends GET /healthz and GET /readyz
    Then neither response body should contain "pat@example.com", "db.example.com" or "peakmedia-test"


# --------------------------------------------------------------------------------------------------
# Behind a TLS-terminating proxy
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-12-SOZSEZR] The gateway shall publish its sign-in metadata with the public address from X-Forwarded-Proto and X-Forwarded-Host when ForwardedHeaders:Enabled is true
    Given ForwardedHeaders:Enabled is true
    When the client sends GET /.well-known/oauth-protected-resource over plain HTTP with X-Forwarded-Proto "https" and X-Forwarded-Host "gateway.example.com"
    Then the response's "resource" should start with "https://gateway.example.com/"
    And every value in the response's "authorization_servers" should start with "https://gateway.example.com"

Scenario: [TOR-12-8f0G9NQ] The gateway shall send the identity provider a redirect URI on its public https address when ForwardedHeaders:Enabled is true
    Given ForwardedHeaders:Enabled is true
    When a browser starts the dashboard sign-in over plain HTTP with X-Forwarded-Proto "https" and X-Forwarded-Host "gateway.example.com"
    Then the redirect to the test sign-in server should carry a redirect_uri that starts with "https://gateway.example.com/"

Scenario: [TOR-12-tIvnHhL] The gateway shall mark the dashboard session cookie Secure when the proxy forwards the request as https
    Given ForwardedHeaders:Enabled is true
    When a browser completes the dashboard sign-in through requests carrying X-Forwarded-Proto "https" and X-Forwarded-Host "gateway.example.com"
    Then the gateway's session cookie should carry the Secure attribute

Scenario: [TOR-12-NuUSRGn] The gateway shall ignore X-Forwarded-Proto and X-Forwarded-Host when ForwardedHeaders:Enabled is not set
    Given ForwardedHeaders:Enabled is not set
    When the client sends GET /.well-known/oauth-protected-resource with X-Forwarded-Proto "https" and X-Forwarded-Host "attacker.example.com"
    Then the response's "resource" should not contain "attacker.example.com"


# --------------------------------------------------------------------------------------------------
# Logging without a file
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-12-9KjRa1v] The gateway shall write no log file and log only to standard error when Logging:File:Enabled is false
    Given Logging:File:Enabled is false
    When the gateway is started and the client sends GET /version
    Then no file should exist under the 'logs/' directory next to the gateway binary
    And the standard error should contain the startup log record


# --------------------------------------------------------------------------------------------------
# Dashboard live connection
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-12-VVAkhXK] The dashboard shall hold its live connection over WebSockets only, so a load balancer needs no sticky sessions
    Given a user is signed in to the dashboard
    When the user opens My Usage (S-01)
    Then the page's live connection to the gateway should be made over WebSockets
    And the browser should make no other request to the gateway's live-connection endpoint

Scenario: [TOR-12-p1FCR8c] The dashboard shall tell the user it is reconnecting when its live connection drops, and reload the page once the gateway answers again
    Given an admin has User Detail (S-03) for "pat@example.com" open
    When the gateway is stopped and started again
    Then the page should show that it is reconnecting to the gateway while the gateway is down
    And once the gateway answers again, the page should reload User Detail (S-03) for "pat@example.com" without the admin acting


# --------------------------------------------------------------------------------------------------
# Container
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-12-hHVUImb] The gateway shall run with a read-only root filesystem when configured with PostgreSQL, S3 and the file log off
    Given the gateway container runs with a read-only root filesystem and no volume
    And Storage:Database:Provider is "Postgres", Storage:Audio:Provider is "S3" and Logging:File:Enabled is false
    When a signed-in caller completes one synthesize_narration call and an admin opens Usage (S-02)
    Then the call should succeed and Usage (S-02) should show that caller's spend
    And the container's standard error should hold no Error record

Scenario: [TOR-12-6XgC6hQ] The published gateway container image shall run the gateway as a non-root user
    Given the container image peakflames/peak-media-remote-mcp-server built from this version
    When the gateway is started in a container from that image with no user override
    Then the gateway process should run with a user ID other than 0
