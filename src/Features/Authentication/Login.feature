Feature: User Authentication
  As a DemandStream user
  I want to authenticate with valid credentials
  So that I can access the application

  Background:
    Given the user navigates to the login page

  Scenario: Successful login with valid credentials
    When I login with username "Automation" and password "Test!234"
    Then the user should be logged in

  Scenario: Failed login with invalid password
    When I login with username "Automation" and password "InvalidPassword"
    Then the user should see an error message "Invalid Username or Password"

  Scenario: Login with JSON-driven data - Valid User
    When I login with JSON data "Users[1]"
    Then the user should be logged in

  Scenario: Login with JSON-driven data - Invalid User
    When I login with JSON data "Users[3]"
    Then the user should see an error message "Invalid Username or Password"

  Scenario Outline: Multiple user login attempts
    When the user enters username "<username>"
    And the user enters password "<password>"
    And the user clicks the login button
    Then the user should <result>

    Examples:
      | username           | password   | result                 |
      | Automation         | Test!234   | be logged in           |
      | sathyaneco         | Test!234   | be logged in           |
      | invalid@demandstream.com | WrongPass  | see an error message   |
