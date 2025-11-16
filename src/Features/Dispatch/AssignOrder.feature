Feature: Assign Order to Shift
  As a dispatcher
  I want to assign an order to a shift for the current date
  So that the order appears under the selected shift

  Background:
    Given the user navigates to the login page
    When I login with JSON data "Users[1]"

  Scenario: Assign order to shift
    Given the user navigates to the Dispatch Board page
    Then the Order List grid contains at least one order
    When the user selects the first order
      And the user drags the selected order onto the shift "CF Driver" for today
      Then the order should be assigned to the "CF Driver" shift for today
    And a confirmation message should be displayed
