using FlaUI.Core.AutomationElements;
using FlaUI.Core.Conditions;
using FlaUI.UIA3;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        private AutomationElement _loginWindow;

        [Given("the PlanIt application is running")]
        public void GivenThePlanItApplicationIsRunning()
        {
            Assert.IsNotNull(Hooks.Application, "Aplikacija nije pokrenuta!");
            _loginWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByName("PlanIt - Prijava"));

            if (_loginWindow == null)
            {
                _loginWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                    cf => cf.ByClassName("Window"));
            }
            Assert.IsNotNull(_loginWindow, "Login prozor nije pronađen!");
        }

        [Given("I am on the login form")]
        public void GivenIAmOnTheLoginForm()
        {
            Assert.IsNotNull(_loginWindow, "Login prozor nije dostupan!");
        }

        [When("I enter username {string} and password {string}")]
        public void WhenIEnterUsernameAndPassword(string username, string password)
        {
            var usernameBox = _loginWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("txtLoginUsername"))?.AsTextBox();
            Assert.IsNotNull(usernameBox, "Polje za korisničko ime nije pronađeno!");
            usernameBox.Text = username;

            var passwordBox = _loginWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("txtLoginPassword"));

            if (passwordBox != null)
            {
                try
                {
                    passwordBox.AsTextBox().Text = password;
                }
                catch
                {
                    passwordBox.Focus();
                    System.Threading.Thread.Sleep(200);
                    FlaUI.Core.Input.Keyboard.Type(password);
                }
            }
        }

        [When("I click the Login button")]
        public void WhenIClickTheLoginButton()
        {
            var loginButton = _loginWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("btnLogin"))?.AsButton();
            Assert.IsNotNull(loginButton, "Gumb za prijavu nije pronađen!");
            loginButton.Click();
            System.Threading.Thread.Sleep(2000); 
        }

        [Then("I should see the main window")]
        public void ThenIShouldSeeTheMainWindow()
        {
            var mainWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByName("PlanIt"));
            Assert.IsNotNull(mainWindow, "Glavni prozor se nije otvorio!");
        }

        [Then("I should see welcome message containing {string}")]
        public void ThenIShouldSeeWelcomeMessageContaining(string username)
        {
            var mainWindow = Hooks.Automation.GetDesktop().FindFirstDescendant(
                cf => cf.ByName("PlanIt"));
            Assert.IsNotNull(mainWindow, "Glavni prozor nije pronađen!");

            var welcomeText = mainWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("txtWelcome"));
            Assert.IsNotNull(welcomeText, "Poruka dobrodošlice nije pronađena!");
            Assert.IsTrue(welcomeText.Name.Contains(username) ||
                          welcomeText.AsLabel().Text.Contains(username),
                          $"Poruka dobrodošlice ne sadrži '{username}'");
        }

        [Then("I should see error message {string}")]
        public void ThenIShouldSeeErrorMessage(string expectedMessage)
        {
            var errorLabel = _loginWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("txtLoginError"));
            Assert.IsNotNull(errorLabel, "Labela za grešku nije pronađena!");

            string actualText = errorLabel.AsLabel().Text;
            Assert.AreEqual(expectedMessage, actualText,
                $"Očekivana poruka: '{expectedMessage}', stvarna: '{actualText}'");
        }


        [Given("I am on the registration tab")]
        public void GivenIAmOnTheRegistrationTab()
        {
            var registerTab = _loginWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("RegisterTab"));
            Assert.IsNotNull(registerTab, "Tab za registraciju nije pronađen!");
            registerTab.Click();
            System.Threading.Thread.Sleep(500);
        }

        [When("I enter registration email {string}")]
        public void WhenIEnterRegistrationEmail(string email)
        {
            var emailBox = _loginWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("txtRegisterEmail"))?.AsTextBox();
            Assert.IsNotNull(emailBox, "Polje za email nije pronađeno!");
            emailBox.Text = email;
        }

        [When("I enter registration username {string}")]
        public void WhenIEnterRegistrationUsername(string username)
        {
            var usernameBox = _loginWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("txtRegisterUsername"))?.AsTextBox();
            Assert.IsNotNull(usernameBox, "Polje za korisničko ime nije pronađeno!");
            usernameBox.Text = username;
        }

        [When("I enter registration password {string}")]
        public void WhenIEnterRegistrationPassword(string password)
        {
            var passwordBox = _loginWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("txtRegisterPassword"));
            if (passwordBox != null)
            {
                passwordBox.Focus();
                System.Threading.Thread.Sleep(200);
                FlaUI.Core.Input.Keyboard.Type(password);
            }
        }

        [When("I click the Register button")]
        public void WhenIClickTheRegisterButton()
        {
            var registerButton = _loginWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("btnRegister"))?.AsButton();
            Assert.IsNotNull(registerButton, "Gumb za registraciju nije pronađen!");
            registerButton.Click();
            System.Threading.Thread.Sleep(2000);
        }

        [Then("I should see registration error {string}")]
        public void ThenIShouldSeeRegistrationError(string expectedMessage)
        {
            var errorLabel = _loginWindow.FindFirstDescendant(
                cf => cf.ByAutomationId("txtRegisterError"));
            Assert.IsNotNull(errorLabel, "Labela za grešku registracije nije pronađena!");

            string actualText = errorLabel.AsLabel().Text;
            Assert.AreEqual(expectedMessage, actualText);
        }
    }
}