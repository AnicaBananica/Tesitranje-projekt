Feature: Login
    Kao korisnik PlanIt aplikacije
    želim se moći prijaviti u sustav
    kako bih mogao upravljati svojim događajima.

    Background:
        Given the PlanIt application is running

    Scenario: Successful login with valid credentials
        Given I am on the login form
        When I enter username "test" and password "test123"
        And I click the Login button
        Then I should see the main window
        And I should see welcome message containing "test"

    Scenario: Failed login with wrong password
        Given I am on the login form
        When I enter username "ana123" and password "kriva_lozinka"
        And I click the Login button
        Then I should see error message "Pogrešno korisničko ime ili lozinka!"

    Scenario: Failed login with empty fields
        Given I am on the login form
        When I enter username "" and password ""
        And I click the Login button
        Then I should see error message "Molimo unesite korisničko ime i lozinku!"

    Scenario Outline: Failed login with invalid credentials
        Given I am on the login form
        When I enter username "<username>" and password "<password>"
        And I click the Login button
        Then I should see error message "<message>"

        Examples:
            | username       | password      | message                                    |
            | nepostoji999   | bilo_sto      | Pogrešno korisničko ime ili lozinka!       |
            | ana123         | kriva123      | Pogrešno korisničko ime ili lozinka!       |