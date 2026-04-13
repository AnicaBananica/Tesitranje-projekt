Feature: Registration
    Kao novi korisnik
    želim se moći registrirati u PlanIt sustav
    kako bih mogao koristiti aplikaciju.

    Background:
        Given the PlanIt application is running
        And I am on the registration tab

    Scenario: Successful registration
        When I enter registration email "novitest@email.com"
        And I enter registration username "testkorisnik123"
        And I enter registration password "lozinka123"
        And I click the Register button
        Then I should see the main window

    Scenario: Registration fails with short password
        When I enter registration email "test@email.com"
        And I enter registration username "korisnik1"
        And I enter registration password "abc"
        And I click the Register button
        Then I should see registration error "Lozinka mora imati najmanje 6 znakova!"

    Scenario: Registration fails with empty email
        When I enter registration email ""
        And I enter registration username "korisnik2"
        And I enter registration password "lozinka123"
        And I click the Register button
        Then I should see registration error "Email je obavezan!"