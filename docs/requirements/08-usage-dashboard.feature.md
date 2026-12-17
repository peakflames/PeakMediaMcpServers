Feature: 8.0 Usage Dashboard
    As a skill user checking my own month, or a gateway admin accountable for everyone's
    I want a plain browser dashboard that shows spend against quota and lets an admin change a person's quota
    So that I can see where I stand without Claude Code, and an admin can steer the organization's spend without touching the server


# --------------------------------------------------------------------------------------------------
# Sign-in, roles and sign-out
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-08-7gPJfwq] The dashboard shall redirect a browser with no session to the organization's OIDC sign-in page
    Given a browser with no gateway session cookie
    When the browser opens the gateway's "/"
    Then the browser should be redirected to the configured OIDC provider's authorization endpoint
    And no usage figure should have been sent to the browser

Scenario: [TOR-08-RiNk9re] The dashboard shall land a person on My Usage (S-01) after a successful sign-in and show their email in the app header
    Given a browser with no gateway session cookie opens the gateway's "/"
    When the person signs in at the OIDC provider as "pat@example.com"
    Then the browser should show My Usage (S-01)
    And the app header should show "pat@example.com"

Scenario: [TOR-08-nLHs0pq] The dashboard shall land a member of the Okta admin group on My Usage (S-01) with the administrator navigation after a real Okta sign-in
    # Verification: operator-observed
    Given the gateway is configured against an Okta developer org whose ID token carries a groups claim
    And the person is a member of the group configured as Admin:Group
    When the person opens the gateway's "/" and signs in on the Okta page
    Then the browser should show My Usage (S-01)
    And the app header's navigation should show the "My usage", "Usage" and "Cache" links

Scenario: [TOR-08-XOxyf4r] The dashboard shall show a person outside the admin group the "My usage" navigation link only
    Given "pat@example.com" is signed in with a groups claim that does not contain the configured Admin:Group
    When the person views My Usage (S-01)
    Then the app header's navigation should contain the "My usage" link
    And the page should contain no "Usage" link and no "Cache" link, enabled or disabled

Scenario: [TOR-08-D1L4ilb] The dashboard shall show a member of the admin group the "My usage", "Usage" and "Cache" navigation links
    Given "ada@example.com" is signed in with a groups claim that contains the configured Admin:Group
    When the person views My Usage (S-01)
    Then the app header's navigation should contain exactly the links "My usage", "Usage" and "Cache"

Scenario: [TOR-08-iCZ63da] The dashboard shall answer every /admin address opened by a non-administrator with 403 and Not Authorized (S-05)
    Given "pat@example.com" is signed in without the admin role
    When the person opens each of "/admin", "/admin/cache" and the "/admin/users/{id}" address of another user
    Then every response status should be 403
    And every page should be Not Authorized (S-05), saying that the page is for gateway administrators and offering a way to My Usage (S-01)

Scenario: [TOR-08-eVJqZ9F] The dashboard shall show a non-administrator no other user's email and no usage figure on any /admin address
    Given "pat@example.com" is signed in without the admin role
    When the person opens each of "/admin", "/admin/cache" and the "/admin/users/{id}" address of another user
    Then no page should contain another user's email or any usage figure

Scenario: [TOR-08-Z8HzUrl] The dashboard shall take a person from Not Authorized (S-05) to My Usage (S-01) through its way back to My Usage
    Given "pat@example.com" is signed in without the admin role and is on Not Authorized (S-05)
    When the person follows the way back to My Usage
    Then the browser should show My Usage (S-01)

Scenario: [TOR-08-F0Gau1p] The dashboard shall end the browser session and show Signed Out (S-06) when the person signs out
    Given "pat@example.com" is signed in and is on My Usage (S-01)
    When the person signs out
    Then the browser should show Signed Out (S-06), saying that the person is signed out and offering a way to sign in again
    And opening the gateway's "/" afterwards should redirect to the OIDC provider's sign-in page

Scenario: [TOR-08-qmHrQZN] The dashboard shall start a new sign-in from Signed Out (S-06)
    Given a person is on Signed Out (S-06)
    When the person signs in again
    Then the browser should be redirected to the configured OIDC provider's authorization endpoint

Scenario: [TOR-08-leBAXoJ] The dashboard shall collapse the navigation, the signed-in email and the way to sign out behind a menu below 480 CSS px
    Given "ada@example.com" is signed in as an administrator and the viewport is 400 CSS px wide
    When the person views My Usage (S-01)
    Then the Usage and Cache links should not be visible and a control that opens the menu should be offered
    When the person opens the menu
    Then the menu should show the My Usage, Usage and Cache links, "ada@example.com" and a way to sign out

Scenario: [TOR-08-fX9XW5F] The dashboard shall offer a light, dark and system theme choice and apply the dark theme through the "dark" class on the html element
    Given a signed-in person is on My Usage (S-01) in the light theme
    When the person chooses the dark theme
    Then the html element should have the class "dark"


# --------------------------------------------------------------------------------------------------
# My Usage (S-01)
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-08-v8yv7CR] The dashboard shall show on My Usage (S-01) the same figures my_usage returns for the signed-in person
    Given the current time is 2026-11-12 10:00 UTC
    And "pat@example.com" with a $25.00 quota has this month 40 synthesized clips costing $12.34 in total and 9 cache hits
    And another user has spent $3.00 this month
    When "pat@example.com" views My Usage (S-01)
    Then the page should show spent $12.34, quota $25.00, remaining $12.66, clips synthesized 40, cache hits 9 and resets 2026-12-01 00:00 UTC

Scenario: [TOR-08-alPEMO0] The dashboard shall show on My Usage (S-01) no other user's email
    Given "pat@example.com" has usage this month
    And another user has spent $3.00 this month
    When "pat@example.com" views My Usage (S-01)
    Then the page should not contain the other user's email

Scenario: [TOR-08-TZrQMGu] The dashboard shall show on My Usage (S-01) the figures of the month the person chooses
    Given "pat@example.com" spent $4.00 in 2026-10 and $12.34 in 2026-11
    And the person is on My Usage (S-01) showing 2026-11
    When the person chooses 2026-10
    Then the spent figure should be $4.00

Scenario: [TOR-08-0OVqiet] The dashboard shall show a quota notice on My Usage (S-01) when the person's spend has reached their quota
    Given the current time is 2026-11-12 10:00 UTC
    And "pat@example.com" has spent $25.32 of a $25.00 quota this month
    When the person views My Usage (S-01)
    Then the page should show a notice that the person has reached their monthly quota, giving $25.32 spent of $25.00, saying that narration is paused until 2026-12-01 00:00 UTC, and saying that an administrator can raise the quota

Scenario: [TOR-08-6kh4CnB] The dashboard shall return My Usage (S-01) to the current month when the person chooses to go to the current month
    Given the current month is 2026-11 and "pat@example.com" has usage in 2026-11 and none in 2026-09
    And the person has chosen 2026-09 and sees the empty state for 2026-09
    When the person goes to the current month
    Then the chosen month should be 2026-11
    And the stat cards should be visible

Scenario: [TOR-08-rxZtbxT] The dashboard shall reload My Usage (S-01) when the person retries after a failed load
    Given the test fault switch forces the data source to fail
    And "pat@example.com" is on the error state of My Usage (S-01)
    When the test fault switch is cleared and the person retries
    Then the stat cards should be visible
    And the error state should no longer be shown


# --------------------------------------------------------------------------------------------------
# Usage (S-02)
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-08-kX399h8] The dashboard shall list on Usage (S-02) one row per user for the chosen month, sorted by Spent with the highest first
    Given an administrator is signed in
    And in 2026-11 "pat@example.com" spent $25.32, "sam@example.com" spent $12.34 and "lee@example.com" spent $0.40
    When the administrator opens Usage (S-02) for 2026-11
    Then the table should have exactly 3 user rows in the order "pat@example.com", "sam@example.com", "lee@example.com"

Scenario: [TOR-08-nzR0l2p] The dashboard shall mark on Usage (S-02) every user whose spend has reached their quota as over quota
    Given an administrator is signed in
    And in 2026-11 "pat@example.com" spent $25.32 of $25.00, "kim@example.com" spent $25.00 of $25.00 and "sam@example.com" spent $12.34 of $25.00
    When the administrator views Usage (S-02) for "2026-11"
    Then the rows of "pat@example.com" and "kim@example.com" should be marked as over quota
    And the row of "sam@example.com" should not be marked as over quota

Scenario: [TOR-08-nFpaAG7] The dashboard shall show on Usage (S-02) the month's total spend and total clips across all users
    Given an administrator is signed in
    And in 2026-11 three users spent $25.32, $12.34 and $0.40 on 300, 120 and 6 clips
    When the administrator views Usage (S-02) for "2026-11"
    Then the totals shown should be $38.06 spent and 426 clips

Scenario: [TOR-08-rnr0ApF] The dashboard shall show an empty state on Usage (S-02) for a month in which nobody requested narration
    Given an administrator is signed in and no user has usage in 2026-09
    When the administrator views Usage (S-02) for 2026-09
    Then the main content region should show an empty state saying that nobody requested narration in 2026-09
    And it should offer a control that goes to the current month

Scenario: [TOR-08-S8MYBHC] The dashboard shall show an error state with a working way to retry on Usage (S-02) when the usage data cannot be loaded
    Given an administrator is signed in
    And the test fault switch forces the data source to fail
    When the administrator views Usage (S-02) for "2026-11"
    Then the main content region should show an error state saying that the usage for 2026-11 could not be loaded and what to do next
    And it should offer a control that retries the load
    When the test fault switch is cleared and the administrator retries
    Then the users table should be visible

Scenario: [TOR-08-sfJ3IWh] The dashboard shall open User Detail (S-03) for a user when the administrator opens that user from Usage (S-02)
    Given an administrator is on Usage (S-02) for "2026-11" and the table lists "pat@example.com"
    When the administrator opens "pat@example.com" from Usage (S-02)
    Then the browser should show User Detail (S-03) for "pat@example.com"


# --------------------------------------------------------------------------------------------------
# User Detail (S-03)
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-08-JeFRxDI] The dashboard shall list on User Detail (S-03) one row per clip of the user's month, newest first, without the narration text
    Given an administrator is signed in
    And "pat@example.com" requested in 2026-11 a clip with the text "Zebra-quartz-lantern-7391 is the marker sentence." and later the same clip again as a cache hit
    When the administrator views User Detail (S-03) for "pat@example.com" and "2026-11"
    Then the first row should be the later request, shown as cached at a cost of $0.00, and the second row the earlier one, shown as synthesized
    And the page should not contain the string "Zebra-quartz-lantern-7391"

Scenario: [TOR-08-i1syL2k] The dashboard shall summarize on User Detail (S-03) the user's month: spend against quota, a mark when the quota is reached, clips and cache-hit rate
    Given an administrator is signed in
    And "pat@example.com" has in 2026-11 spent $25.32 of a $25.00 quota on 300 synthesized clips and 100 cache hits
    When the administrator views User Detail (S-03) for "pat@example.com" and "2026-11"
    Then the page should summarize 2026-11 as $25.32 spent of a $25.00 quota, marked as over quota, with 400 clips and a 25% cache-hit rate

Scenario: [TOR-08-iUG0WAC] The dashboard shall show on User Detail (S-03) the user's current monthly quota and whether it is the default
    Given an administrator is signed in and no quota override exists for "pat@example.com"
    When the administrator views User Detail (S-03) for "pat@example.com"
    Then the quota input should hold the value "25.00"
    And the quota form should say that this quota is the default

Scenario: [TOR-08-QNNE1fW] The dashboard shall save a quota override when an administrator sets a monthly quota for a user, and shall confirm it in text
    Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota is the default $25.00
    When the administrator sets the quota of "pat@example.com" to 60 USD
    Then the page should confirm in text the new quota of $60.00 a month, the previous quota of $25.00 as the default, and that it applies to the user's next call
    And "pat@example.com"'s my_usage result should show quota "$60.00"

Scenario: [TOR-08-bjHma3b] The dashboard shall tell the administrator in text when a quota cannot be saved and keep the entered amount
    Given an administrator is on User Detail (S-03) for "pat@example.com"
    And the test fault switch forces the data source to fail
    When the administrator tries to set the quota to 60
    Then the page should tell the administrator in text that the quota could not be saved and what to do next
    And the quota input should still hold the value "60"

Scenario: [TOR-08-6Vzjnrg] The dashboard shall clear a user's quota override when an administrator resets it to the default on User Detail (S-03) and confirms
    Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
    When the administrator resets the quota of "pat@example.com" to the default and confirms
    Then the page should confirm in text that the quota is back to the default of $25.00 a month
    And "pat@example.com"'s my_usage result should show quota "$25.00"

Scenario: [TOR-08-MCIZVXn] The dashboard shall show on User Detail (S-03) the rows of the month the administrator chooses
    Given an administrator is on User Detail (S-03) for "pat@example.com", who has 2 usage rows in 2026-10 and 5 in 2026-11
    When the administrator chooses 2026-10
    Then the table should have exactly 2 rows

Scenario: [TOR-08-wX5QWUB] The dashboard shall return an administrator from User Detail (S-03) to Usage (S-02) through its breadcrumb and, in the empty state, through the empty state's way back
    Given an administrator is on the empty state of User Detail (S-03) for "pat@example.com" in 2026-09
    When the administrator follows the empty state's way back to Usage
    Then the browser should show Usage (S-02)
    When the administrator opens User Detail (S-03) for "pat@example.com" again and follows its breadcrumb back to Usage
    Then the browser should show Usage (S-02)

Scenario: [TOR-08-bydYtvm] The dashboard shall reload User Detail (S-03) when the administrator retries after a failed load
    Given the test fault switch forces the data source to fail
    And an administrator is on the error state of User Detail (S-03) for "pat@example.com"
    When the test fault switch is cleared and the administrator retries
    Then the requests table should be visible


# --------------------------------------------------------------------------------------------------
# Cache (S-04)
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-08-VHkMu93] The dashboard shall show on Cache (S-04) the cache's size, size cap, clip count, hit rate this month and evictions this month
    Given an administrator is signed in
    And the cache holds 12.4 GB in 5,210 clips under a 20 GB Storage:CacheMaxGb, with a 62% hit rate and 37 evictions this month
    When the administrator opens Cache (S-04)
    Then Cache (S-04) should show a size of 12.4 GB, a size cap of 20 GB, 5,210 clips, a hit rate this month of 62% and 37 evictions this month

Scenario: [TOR-08-5ZEXDBu] The dashboard shall show an empty state on Cache (S-04) when the cache holds no clips
    Given an administrator is signed in and the cache holds no clips
    When the administrator views Cache (S-04)
    Then the main content region should show an empty state saying that the cache is empty and that clips appear after the first narration request
    And it should offer a control that refreshes the figures

Scenario: [TOR-08-NeOMGCI] The dashboard shall show an error state with a working way to retry on Cache (S-04) when the cache statistics cannot be loaded
    Given an administrator is signed in
    And the test fault switch forces the data source to fail
    When the administrator views Cache (S-04)
    Then the main content region should show an error state saying that the cache statistics could not be loaded and what to do next
    And it should offer a control that retries the load
    When the test fault switch is cleared and the administrator retries
    Then the stat cards should be visible

Scenario: [TOR-08-irZrgRw] The dashboard shall reload the figures on Cache (S-04) when the administrator refreshes them
    Given an administrator is on Cache (S-04) and the clip count shown is 0
    And a caller has since synthesized one clip
    When the administrator refreshes the figures
    Then the clip count shown should be 1


# --------------------------------------------------------------------------------------------------
# Sign-out against the real provider
# --------------------------------------------------------------------------------------------------

Scenario: [TOR-08-BL7grCM] The dashboard shall end the person's Okta session when the person signs out after a real Okta sign-in
    # Verification: operator-observed
    Given the gateway is configured against an Okta developer org that lists the gateway's sign-out callback as a sign-out redirect URI
    And the person has signed in on the Okta page and is on My Usage (S-01)
    When the person signs out
    Then opening the gateway's "/" afterwards should show the Okta sign-in page instead of My Usage (S-01)
