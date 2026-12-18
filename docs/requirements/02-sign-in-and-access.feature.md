Feature: 2.0 Sign-in and Access
    As a skill user inside the organization
    I want to connect Claude Code to the gateway with one command and one browser sign-in
    So that I get narration without holding an OpenRouter key, and nobody outside the organization can spend its credit


# --------------------------------------------------------------------------------------------------
# Discovery and client registration
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-02-8R5ouns] The gateway shall reject an unauthenticated request to /mcp with 401 and a WWW-Authenticate header pointing at its protected-resource metadata
    Given the gateway is running
    When the client sends an MCP initialize request to /mcp with no Authorization header
    Then the response status should be 401
    And the WWW-Authenticate header should contain a resource_metadata URL ending in "/.well-known/oauth-protected-resource"

Scenario: [TOR-02-eXSTt0Q] The gateway shall publish protected-resource metadata naming itself as the authorization server
    Given the gateway is running at the public URL G
    When the client sends GET /.well-known/oauth-protected-resource
    Then the response status should be 200
    And the JSON body's "resource" should be the gateway's /mcp URL under G
    And the JSON body's "authorization_servers" should contain G

Scenario: [TOR-02-VOsRKOw] The gateway shall publish authorization-server metadata listing its authorize, token and registration endpoints with S256 PKCE
    Given the gateway is running at the public URL G
    When the client sends GET /.well-known/oauth-authorization-server
    Then the response status should be 200
    And the JSON body should contain the following keys and values:
        | key                              | value         |
        | authorization_endpoint           | G/authorize   |
        | token_endpoint                   | G/token       |
        | registration_endpoint            | G/register    |
    And the JSON body's "code_challenge_methods_supported" should contain "S256"

Scenario: [TOR-02-Mb6PQo5] The gateway shall register an MCP client through dynamic client registration without any pre-shared client ID
    Given the gateway is running
    When the client sends POST /register with a JSON body naming a loopback redirect URI
    Then the response status should be 201
    And the JSON body should contain a non-empty "client_id"
    And the JSON body's "redirect_uris" should contain the redirect URI that was sent


# --------------------------------------------------------------------------------------------------
# Sign-in through the organization's identity provider
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-02-PosyPLa] The gateway shall redirect an authorization request to the organization's OIDC sign-in page
    Given a registered MCP client
    When the browser opens the gateway's /authorize with the client's ID, redirect URI, a state value and an S256 code challenge
    Then the response status should be 302
    And the Location header should start with the configured OIDC provider's authorization endpoint
    And the Location header's redirect_uri parameter should be the gateway's /oauth/callback URL

Scenario: [TOR-02-DU3EQVF] The gateway shall refuse an authorization request that carries no PKCE code challenge
    Given a registered MCP client
    When the browser opens the gateway's /authorize with the client's ID and redirect URI but no code_challenge
    Then the browser should not be redirected to the OIDC provider
    And the response should carry the OAuth error "invalid_request"

Scenario: [TOR-02-QFiwMY7] The gateway shall return an authorization code to the client's redirect URI after a successful sign-in and exchange it for an access token and a refresh token
    Given a registered MCP client has started an authorization request with state "xyz" and an S256 code challenge
    And the person signs in at the OIDC provider as "pat@example.com"
    When the OIDC provider redirects the browser to the gateway's /oauth/callback
    Then the browser should be redirected to the client's redirect URI with a "code" parameter and state "xyz"
    When the client sends POST /token with that code and the matching code verifier
    Then the response status should be 200
    And the JSON body should contain a non-empty "access_token" and a non-empty "refresh_token"
    And an MCP initialize request to /mcp bearing that access token should succeed

Scenario: [TOR-02-x3ci8yI] The gateway shall refuse a token request whose code verifier does not match the code challenge
    Given a registered MCP client holds an authorization code issued for an S256 code challenge
    When the client sends POST /token with that code and a different code verifier
    Then the response status should be 400
    And the JSON body's "error" should be "invalid_grant"
    And the JSON body should not contain "access_token"

Scenario: [TOR-02-kx8Nl0i] The gateway shall issue a new access token in exchange for a valid refresh token
    Given a signed-in client holds a refresh token
    When the client sends POST /token with grant_type "refresh_token" and that refresh token
    Then the response status should be 200
    And the JSON body should contain a non-empty "access_token"
    And an MCP initialize request to /mcp bearing the new access token should succeed

Scenario: [TOR-02-KmwGCjA] The gateway shall issue no authorization code and no token when the identity provider refuses the sign-in
    Given a registered MCP client has started an authorization request
    And the OIDC provider refuses the person because they are not assigned to the gateway's app
    When the OIDC provider redirects the browser to the gateway's /oauth/callback with error "access_denied"
    Then the browser should be redirected to the client's redirect URI with error "access_denied" and no "code" parameter
    And no access token should exist for that person

Scenario: [TOR-02-hKpbfCf] The gateway shall complete a real Okta sign-in started by "claude mcp add --transport http" with no client ID to paste
    # Verification: operator-observed
    Given the gateway is configured against an Okta developer org and the person is assigned to its OIDC app
    And the person has run 'claude mcp add --transport http peak-media https://<gateway-host>/mcp'
    When the person signs in on the Okta page that Claude Code opens in the browser
    Then '/mcp' in Claude Code should show "peak-media" as connected
    And the person should not have been asked to enter a client ID or an OpenRouter key


# --------------------------------------------------------------------------------------------------
# Access rule
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-02-NwWTAqU] The gateway shall reject a request to /mcp whose access token is expired, malformed or not issued by the gateway
    Given the gateway is running
    When the client sends an MCP initialize request to /mcp with each of these Authorization headers:
        | token                                             |
        | Bearer <an expired gateway access token>          |
        | Bearer not-a-token                                |
        | Bearer <a well-formed token signed by another key> |
    Then every response status should be 401
    And every response should carry a WWW-Authenticate header

Scenario: [TOR-02-dj60B0R] The gateway shall offer every signed-in caller exactly the tools synthesize_narration, list_voices and my_usage, whether or not the caller is an administrator
    Given caller "pat@example.com" whose groups claim does not contain the configured Admin:Group
    And caller "ada@example.com" whose groups claim contains the configured Admin:Group
    When each caller requests the MCP tool list
    Then each tool list should contain exactly "synthesize_narration", "list_voices" and "my_usage"
    And the two tool lists should be identical, including every tool's input schema

Scenario: [TOR-02-Dc8Z0Ge] The gateway shall keep each caller's usage under that caller's own OIDC subject so that no caller sees another caller's records
    Given caller "pat@example.com" has synthesized 12 clips this month at a cost of $0.03
    And caller "sam@example.com" has made no calls
    When "sam@example.com" calls my_usage
    Then the result should show spent "$0.00" and clips synthesized "0"
    And the result should not contain the string "pat@example.com"

Scenario: [TOR-02-GIUxnmc] The gateway shall ignore any identity asserted by a request header or query parameter other than a gateway access token
    Given the gateway is running
    When the client sends an MCP initialize request to /mcp?user=pat@example.com with the header "X-User: pat@example.com" and no Authorization header
    Then the response status should be 401


# --------------------------------------------------------------------------------------------------
# Sign-in safeguards
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-02-1gsQRA6] The gateway shall exchange an authorization code for tokens only once
    Given a registered MCP client has exchanged an authorization code for tokens
    When the client sends POST /token with that same code and its code verifier again
    Then the response status should be 400

Scenario: [TOR-02-JNa8B3u] The gateway shall refuse a refresh token that has already been exchanged for a new access token
    Given a signed-in client has exchanged its refresh token once
    When the client sends POST /token with grant_type "refresh_token" and that same refresh token again
    Then the response status should be 400

Scenario: [TOR-02-P7IcYa8] The gateway shall refuse a token request that carries a wrong client secret
    Given a signed-in client holds a refresh token
    When the client sends POST /token with grant_type "refresh_token", that refresh token, its client ID and a wrong client secret
    Then the response status should be 401

Scenario: [TOR-02-4zJZ8m7] The gateway shall register a client only when its redirect URI is a loopback address or is listed in the gateway's configured allowed redirect URIs
    Given the gateway's configured allowed redirect URIs hold "https://app.example.com/oauth/done"
    When the client sends POST /register naming each of these redirect URIs:
        | redirect URI                               | expected status | expected error       |
        | https://evil.example.com/callback          | 400             | invalid_redirect_uri |
        | http://localhost@evil.example.com/callback | 400             | invalid_redirect_uri |
        | not a uri                                  | 400             | invalid_redirect_uri |
        | https://app.example.com/oauth/done         | 201             |                      |
    Then each response status should be its expected status
    And each refused response's JSON "error" should be its expected error

Scenario: [TOR-02-aXMQxzz] The gateway shall answer an authorization request whose redirect URI the client did not register with an error and no redirect
    Given a registered MCP client
    When the browser opens the gateway's /authorize with the client's ID and a redirect URI the client did not register
    Then the response status should be 400
    And the response should carry no Location header

Scenario: [TOR-02-Zhl6jf7] The gateway shall publish the public part of its token-signing key and no private key material
    Given the gateway is running
    When the client sends GET /.well-known/jwks.json
    Then the published key should be an RSA key
    And the published key should not carry the private exponent "d"

Scenario: [TOR-02-LEwbUSg] The gateway shall refuse a sign-in callback that arrives without the consent cookie of the browser that started the sign-in, issuing no authorization code
    Given a registered MCP client has started an authorization request in one browser
    And the person has signed in at the OIDC provider
    When the OIDC provider's redirect reaches the gateway's /oauth/callback carrying another browser's consent cookie
    Then the response status should be 403
    And the gateway should have issued no authorization code

Scenario: [TOR-02-SeZmAhN] The gateway shall refuse a sign-in callback whose state it did not issue
    Given the gateway is running
    When the browser opens the gateway's /oauth/callback with a code and a state the gateway never issued
    Then the response status should be 400

Scenario: [TOR-02-DX72GcV] The gateway shall reject a GET or DELETE request to /mcp that carries no access token with 401
    Given the gateway is running
    When the client sends GET /mcp and DELETE /mcp with no Authorization header
    Then every response status should be 401

Scenario: [TOR-02-esSUKsd] The gateway shall exchange the identity provider's authorization code using its client secret and a PKCE code verifier
    Given the gateway is configured with the OIDC client ID and client secret of the organization's sign-in app
    When a person completes a sign-in through the gateway
    Then the gateway's token request to the OIDC provider should authenticate with the client secret in an HTTP Basic Authorization header
    And that token request should carry a non-empty "code_verifier"

Scenario: [TOR-02-8UYBl1U] The gateway shall give the admin role in the access tokens it issues, at sign-in and at refresh, exactly when the identity provider's groups claim under the configured claim name contains the configured admin group
    Given the gateway is configured with a groups claim name and an admin group
    And "ada@example.com" has the admin group in that claim and "pat@example.com" does not
    When each person signs in and the client then exchanges the refresh token for a new access token
    Then both of "ada@example.com"'s access tokens should carry the role "admin"
    And both of "pat@example.com"'s access tokens should carry the role "user"
