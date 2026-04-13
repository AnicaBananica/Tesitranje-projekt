Feature: Logout
    Kao prijavljeni korisnik
    želim se moći odjaviti
    kako bih osigurao sigurnost svog računa.

    Background:
        Given the PlanIt application is running
        And I am logged in as "ana123" with password "lozinka123"

    Scenario: Successful logout
        When I click the logout button
        Then I should see the login window