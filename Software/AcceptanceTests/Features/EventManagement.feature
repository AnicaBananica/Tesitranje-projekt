Feature: Event Management
    Kao prijavljeni korisnik
    želim upravljati svojim događajima
    kako bih mogao planirati i organizirati aktivnosti.

    Background:
        Given the PlanIt application is running
        And I am logged in as "test" with password "test123"

    Scenario: Create a new event with all fields
        When I click the add event button
        And I enter event name "Testni Dogadjaj"
        And I enter event location "Zagreb"
        And I click the create event button
        Then the event "Testni Dogadjaj" should appear in the events list

    Scenario: Create event fails without name
        When I click the add event button
        And I leave the event name empty
        And I click the create event button
        Then I should see event error message "Molimo unesite naziv."