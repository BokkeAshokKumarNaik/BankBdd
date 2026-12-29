Feature: Login functionality

Background: 
    Given I navigate to the application
    @smoke
Scenario Outline: Verify login with credentials Operation
     When I enter the "<username>" and "<password>"
    And I click the login button
    Then I should see the Product page

    
    Examples: 
     | username      | password     |
     | standard_user | secret_sauce |
     
     @Regression
 Scenario Outline: Verify login with invalid credentials
     When I enter the "<username>" and "<password>"
    And I click the login button
    Then I should see an error message

    Examples:
      | username      | password       |
      | invalid_user  | wrong_password |
      | standard_user |                |
      |               | secret_sauce   |
      |               |                |
