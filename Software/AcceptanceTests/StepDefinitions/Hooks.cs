using FlaUI.Core;
using FlaUI.UIA3;
using Reqnroll;

namespace AcceptanceTests.StepDefinitions
{
    [Binding]
    public class Hooks
    {
        private static readonly string AppPath = @"C:\Users\Korisnik\OneDrive\Desktop\TKIPP-Projekt\Software\PlanIt\bin\Debug\PlanIt.exe";

        private static Application _application;
        private static UIA3Automation _automation;

        public static Application Application => _application;
        public static UIA3Automation Automation => _automation;

        [BeforeScenario]
        public void Setup()
        {
            _application = Application.Launch(AppPath);
            _application.WaitWhileMainHandleIsMissing();
            _automation = new UIA3Automation();
            System.Threading.Thread.Sleep(2000);
        }

        [AfterScenario]
        public void CleanUp()
        {
            _automation?.Dispose();
            _application?.Close();
            System.Threading.Thread.Sleep(1000);
        }
    }
}