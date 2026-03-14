Feature: API Testing
  Scenario: Get user details
    Given I have the API endpoint "https://openlibrary.org/search.json?q=the+lord+of+the+rings"
    When I send a GET request
    Then the response status should be 200