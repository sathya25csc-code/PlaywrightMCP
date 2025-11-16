Feature: Navigation and Dashboard Access
  As an authenticated user
  I want to navigate through the application
  So that I can access different features

  Scenario: Navigate to dashboard after login
    Given the user navigates to the login page
    When I login with username "automation.user@demandstream.com" and password "Test@123"
    Then the user should be logged in

  Scenario: Verify dashboard page loads
    Given the user navigates to the login page
    When I login with JSON data "Users[1]"
    Then the user should be logged in
    And the user waits for 2 seconds