using FlaUI.Core.AutomationElements;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class EventStepDefinitions
    {
        private AutomationElement _mainWindow;

        [Given("I am logged in as {string} with password {string}")]
        public void GivenIAmLoggedInAs(string username, string password)
        {
            var loginWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByName("PlanIt - Prijava"));

            if (loginWindow == null)
                loginWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                    cf => cf.ByClassName("Window"));

            var usernameBox = loginWindow?.FindFirstDescendant(
                cf => cf.ByAutomationId("txtLoginUsername"))?.AsTextBox();
            usernameBox.Text = username;

            var passwordBox = loginWindow?.FindFirstDescendant(
                cf => cf.ByAutomationId("txtLoginPassword"));
            if (passwordBox != null)
            {
                passwordBox.Focus();
                System.Threading.Thread.Sleep(200);
                FlaUI.Core.Input.Keyboard.Type(password);
            }

            var loginButton = loginWindow?.FindFirstDescendant(
                cf => cf.ByAutomationId("btnLogin"))?.AsButton();
            loginButton?.Click();
            System.Threading.Thread.Sleep(2000);

            _mainWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByName("PlanIt"));
            Assert.IsNotNull(_mainWindow, "Glavni prozor se nije otvorio nakon prijave!");
        }

        [When("I click the add event button")]
        public void WhenIClickTheAddEventButton()
        {
            System.Threading.Thread.Sleep(1000);

            var addButton = _mainWindow.FindFirstDescendant(
                cf => cf.ByName("+"));
            if (addButton == null)
            {
                addButton = _mainWindow.FindFirstDescendant(
                    cf => cf.ByAutomationId("btnAddEvent"));
            }

            Assert.IsNotNull(addButton, "Gumb za dodavanje događaja nije pronađen!");
            addButton.AsButton().Click();
            System.Threading.Thread.Sleep(1000);
        }

        [When("I enter event name {string}")]
        public void WhenIEnterEventName(string eventName)
        {
            var addEventWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByName("Novi Događaj"));

            if (addEventWindow == null)
                addEventWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                    cf => cf.ByClassName("Window"));

            var nameBox = addEventWindow?.FindFirstDescendant(
                cf => cf.ByAutomationId("txtNaziv"))?.AsTextBox();
            Assert.IsNotNull(nameBox, "Polje za naziv događaja nije pronađeno!");
            nameBox.Text = eventName;
        }

        [When("I enter event location {string}")]
        public void WhenIEnterEventLocation(string location)
        {
            var addEventWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByClassName("Window"));

            var locationBox = addEventWindow?.FindFirstDescendant(
                cf => cf.ByAutomationId("txtLokacija"))?.AsTextBox();
            if (locationBox != null)
                locationBox.Text = location;
        }

        [When("I leave the event name empty")]
        public void WhenILeaveTheEventNameEmpty()
        {
        }

        [When("I click the create event button")]
        public void WhenIClickTheCreateEventButton()
        {
            var addEventWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByClassName("Window"));

            var createButton = addEventWindow?.FindFirstDescendant(
                cf => cf.ByAutomationId("btnCreate"))?.AsButton();
            Assert.IsNotNull(createButton, "Gumb za kreiranje događaja nije pronađen!");
            createButton.Click();
            System.Threading.Thread.Sleep(2000);
        }

        [Then("the event {string} should appear in the events list")]
        public void ThenTheEventShouldAppearInTheEventsList(string eventName)
        {
            _mainWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByName("PlanIt"));
            Assert.IsNotNull(_mainWindow);

            var eventElement = _mainWindow.FindFirstDescendant(
                cf => cf.ByName(eventName));
            Assert.IsNotNull(eventElement,
                $"Događaj '{eventName}' nije pronađen na popisu!");
        }

        [Then("I should see event error message {string}")]
        public void ThenIShouldSeeEventErrorMessage(string message)
        {
            System.Threading.Thread.Sleep(500);
            var messageBox = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByClassName("#32770")); 
            Assert.IsNotNull(messageBox, "Poruka upozorenja se nije prikazala!");
            var okButton = messageBox.FindFirstDescendant(
                cf => cf.ByName("OK"))?.AsButton();
            okButton?.Click();
        }

        [When("I click the logout button")]
        public void WhenIClickTheLogoutButton()
        {
            var logoutButton = _mainWindow?.FindFirstDescendant(
                cf => cf.ByAutomationId("btnLogout"))?.AsButton();
            Assert.IsNotNull(logoutButton, "Gumb za odjavu nije pronađen!");
            logoutButton.Click();
            System.Threading.Thread.Sleep(1000);
        }

        [Then("I should see the login window")]
        public void ThenIShouldSeeTheLoginWindow()
        {
            var loginWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByName("PlanIt - Prijava"));
            Assert.IsNotNull(loginWindow, "Login prozor se nije prikazao nakon odjave!");
        }
    }
}