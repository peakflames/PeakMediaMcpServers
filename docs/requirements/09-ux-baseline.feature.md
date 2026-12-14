Feature: 9.0 Dashboard UX Baseline
    As anyone using the usage dashboard, with a mouse, a keyboard, a phone-width window or assistive technology
    I want every screen to tell me what state it is in and to behave the same predictable way
    So that I am never left guessing whether the page is loading, empty or broken, and never change a quota by accident


# --------------------------------------------------------------------------------------------------
# UX Baseline
# --------------------------------------------------------------------------------------------------
# Note: reference screens — My Usage (S-01), User Detail (S-03)

Scenario: [TOR-09-upSE1xN] The dashboard shall render an explicit loading state, distinguishable by visible text, while a data-bearing screen loads
    Given "pat@example.com" is signed in
    And the test latency switch delays the data source by 3 seconds
    When the person navigates to My Usage (S-01)
    Then within 1 second the main content region should show a loading state saying that the person's usage is loading
    And no stat card value should be visible until the load completes

Scenario: [TOR-09-9Orj70T] The dashboard shall render an explicit empty state, distinguishable by visible text, when a data-bearing screen has nothing to show
    Given "pat@example.com" is signed in with a $25.00 quota and has no usage in 2026-11
    When the person views My Usage (S-01) for "2026-11"
    Then the main content region should show an empty state saying that there is no usage in 2026-11 and that the person's quota is $25.00 for the month
    And it should offer a control that goes to the current month
    And no loading state should be shown

Scenario: [TOR-09-gadlg25] The dashboard shall render an explicit error state, distinguishable by visible text, when a data-bearing screen fails to load
    Given "pat@example.com" is signed in
    And the test fault switch forces the data source to fail
    When the person navigates to My Usage (S-01)
    Then the main content region should show an error state saying that the person's usage could not be loaded and what to do next
    And it should offer a control that retries the load
    And no stat card should be visible

Scenario: [TOR-09-ZbKGrFs] The dashboard shall render an explicit populated state on a data-bearing screen that has data
    Given "pat@example.com" is signed in and has usage in the current month
    When the person navigates to My Usage (S-01)
    Then the figures for spend, quota, remaining amount, clips synthesized, cache hits and reset time should be visible
    And no loading, empty or error state should be shown

Scenario: [TOR-09-dty904j] The dashboard shall render the empty state of User Detail (S-03) in visible text while keeping the quota form available
    Given an administrator is signed in and "pat@example.com" has no usage in 2026-11
    When the administrator views User Detail (S-03) for "pat@example.com" and "2026-11"
    Then the main content region should show an empty state saying that "pat@example.com" has no usage in 2026-11 and that their quota can still be changed
    And the quota input and the control that saves it should be visible
    And it should offer a way back to Usage (S-02)

Scenario: [TOR-09-CYbsdon] The dashboard shall render the error state of User Detail (S-03) in visible text with a control that retries the load
    Given an administrator is signed in
    And the test fault switch forces the data source to fail
    When the administrator navigates to User Detail (S-03) for "pat@example.com"
    Then the main content region should show an error state saying that the usage for "pat@example.com" could not be loaded and what to do next
    And it should offer a control that retries the load

Scenario: [TOR-09-7aP7tWP] The dashboard shall allow every interactive control to be reached and operated by keyboard alone with no keyboard trap
    Given an administrator is on User Detail (S-03) for "pat@example.com" with the pointer unused
    When the administrator moves through the page with the keyboard alone
    Then focus should reach the navigation links and the controls that sign out, return to Usage, choose the month, enter the quota, save it and reset it to the default
    And the quota form should be submittable from the keyboard
    And focus should not be trapped inside the page content

Scenario: [TOR-09-qu5yesw] The dashboard shall display a visible focus indicator on the focused control that is not hidden behind the app header
    Given "pat@example.com" is on My Usage (S-01) at a viewport height of 480 CSS px, scrolled to the bottom
    When the person moves focus backwards through every control with the keyboard
    Then every focused control should show a visible focus indicator
    And every focused control outside the app header should have a bounding box within the viewport that does not overlap the app header's bounding box
    And every focused control inside the app header should have a bounding box within the viewport

Scenario: [TOR-09-YFn4LMC] The dashboard shall move focus into a modal dialog on open, keep Tab within it, and return focus to the invoking control on close
    Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
    When the administrator starts to reset the quota to the default with the keyboard
    Then document.activeElement should be inside the element with role "alertdialog"
    When the administrator presses Tab repeatedly
    Then document.activeElement should still be inside that dialog
    When the administrator closes the dialog
    Then the dialog should not be visible
    And document.activeElement should be the control that opened it

Scenario: [TOR-09-pQcPvui] The dashboard shall associate a label with every form field
    Given an administrator is on User Detail (S-03) for "pat@example.com"
    When the form controls on the page are inspected
    Then the quota input should have an accessible name naming the monthly quota in USD
    And the month select should have an accessible name naming the month
    And clicking the quota input's visible label should move focus to the quota input

Scenario: [TOR-09-RA5qSsd] The dashboard shall identify an invalid form field in text next to it that names the problem and the fix, and shall move focus to the first invalid field
    Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota is $25.00
    When the administrator tries to save a quota of -5
    Then the quota input should have aria-invalid="true"
    And an element referenced by the input's aria-describedby should say that the amount must be $0.00 or more
    And document.activeElement should be the quota input

Scenario: [TOR-09-0ENTCY4] The dashboard shall leave a user's quota unchanged when an administrator tries to save an invalid amount
    Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota is $25.00
    When the administrator tries to save a quota of -5
    Then "pat@example.com"'s my_usage result should still show quota "$25.00"

Scenario: [TOR-09-do58nOS] The dashboard shall require an explicit confirmation before an irreversible action, with the safe option as the default and Escape cancelling
    Given an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
    When the administrator starts to reset the quota to the default
    Then a dialog with role "alertdialog" should be visible asking whether to reset "pat@example.com" to the default quota
    And document.activeElement should be the dialog's control that cancels
    When the administrator presses Escape
    Then the dialog should not be visible
    And "pat@example.com"'s my_usage result should still show quota "$60.00"

Scenario: [TOR-09-TpkiHjX] The dashboard shall show a visible progress indicator within 1 second of starting any operation that takes longer than 1 second
    Given an administrator is on User Detail (S-03) for "pat@example.com"
    And the test latency switch delays the data source by 3 seconds
    When the administrator saves a quota of 60
    Then within 1 second an element with role "progressbar" or role "status" should be visible

Scenario: [TOR-09-NtBVF41] The dashboard shall offer a cancel control for any operation that takes longer than 10 seconds
    Given "pat@example.com" is signed in
    And the test latency switch delays the data source by 15 seconds
    When the person navigates to My Usage (S-01) and 10 seconds pass
    Then a control that cancels the load should be visible
    When the person cancels the load
    Then the loading state should no longer be shown

Scenario: [TOR-09-0h0nHwu] The dashboard shall say on My Usage (S-01) that a cancelled load was cancelled and offer a control that retries it
    Given "pat@example.com" is signed in
    And the test latency switch delays the data source by 15 seconds
    And the person has navigated to My Usage (S-01) and waited 10 seconds
    When the person cancels the load
    Then the main content region should say that loading was cancelled
    And it should offer a control that retries the load

Scenario: [TOR-09-cTG2frO] The dashboard shall present every screen without horizontal scrolling, overlap or clipped controls at a viewport width of 320 CSS px
    Given an administrator is signed in and the viewport is 320 CSS px wide
    When the administrator views My Usage (S-01) and then User Detail (S-03) for a user with usage rows
    Then on each screen document.documentElement.scrollWidth should not exceed 320
    And every button, link, select and input on each screen should lie fully within the viewport width
    And no two controls' bounding boxes should overlap

Scenario: [TOR-09-1DjTmDv] The dashboard shall present every screen without horizontal scrolling, overlap or clipped controls at 200% zoom
    Given an administrator is signed in on a 1280 CSS px wide window zoomed to 200%
    When the administrator views My Usage (S-01) and then User Detail (S-03) for a user with usage rows
    Then on each screen document.documentElement.scrollWidth should not exceed the viewport width
    And every button, link, select and input on each screen should lie fully within the viewport width

Scenario: [TOR-09-BLJrVJ6] The dashboard shall render body text at a contrast ratio of at least 4.5:1, and large text at least 3:1, in both the light and the dark theme
    Given "pat@example.com" is on My Usage (S-01) with usage in the current month
    When the computed text and background colors of every visible text element are measured in the light theme and again in the dark theme
    Then every text element smaller than 24 CSS px (or 18.66 CSS px bold) should have a contrast ratio of at least 4.5:1
    And every larger text element should have a contrast ratio of at least 3:1

Scenario: [TOR-09-P5YL2JO] The dashboard shall render control boundaries and focus indicators at a contrast ratio of at least 3:1 against adjacent colors
    Given an administrator is on User Detail (S-03) for "pat@example.com"
    When the border colors of the quota input, the month select and the control that saves the quota, and the focus indicator of each, are measured against their adjacent background in the light theme and again in the dark theme
    Then every measured contrast ratio should be at least 3:1

Scenario: [TOR-09-GFQ80Xs] The dashboard shall replace non-essential animation with an instant transition when the reduce-motion preference is set
    Given the browser emulates prefers-reduced-motion: reduce
    And an administrator is on User Detail (S-03) for "pat@example.com", whose quota override is $60.00
    When the administrator starts to reset the quota to the default
    Then the confirmation dialog and its overlay should appear with an instant transition

Scenario: [TOR-09-9irho1R] The dashboard shall give every screen a unique document title
    Given an administrator is signed in
    When the administrator views My Usage (S-01) and then User Detail (S-03) for "pat@example.com"
    Then the document titles of My Usage (S-01) and User Detail (S-03) should differ
    And the document title of My Usage (S-01) should name My Usage, and that of User Detail (S-03) should name "pat@example.com"

Scenario: [TOR-09-hdlqc7J] The dashboard shall show on every screen exactly one visible H1 that matches the document title
    Given an administrator is signed in
    When the administrator views My Usage (S-01) and then User Detail (S-03) for "pat@example.com"
    Then My Usage (S-01) should have exactly one visible h1 element, naming My Usage
    And User Detail (S-03) should have exactly one visible h1 element, naming "pat@example.com"

Scenario: [TOR-09-PVdyo7H] The dashboard shall mark the current item of the primary navigation with aria-current
    Given an administrator is signed in
    When the administrator views My Usage (S-01) and then User Detail (S-03) for "pat@example.com"
    Then on My Usage (S-01) only the "My usage" navigation link should have aria-current="page"
    And on User Detail (S-03) only the "Usage" navigation link should have an aria-current attribute
