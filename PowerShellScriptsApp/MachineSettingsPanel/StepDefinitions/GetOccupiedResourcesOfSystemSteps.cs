using TechTalk.SpecFlow;
using System.Windows.Automation;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtilsOthers;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.StartApplication;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.CloseApplication;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.MachineSettingsPanel.Features
{
    [Binding]
    public class GetOccupiedResourcesOfSystemSteps
    {
        // Automation element for the parent window
        private AutomationElement parent;

        /// <summary>
        /// Initialize the Window element
        /// </summary>
        public GetOccupiedResourcesOfSystemSteps()
        {
            this.parent = ReturnApplicationWindow();
        }

        [BeforeFeature]
        public static void StartLogging()
        {
            ReturnLoggerSession(false).Debug("Get occupied resources of the system");
        }

        [Given(@"the occupied resources button having the description '(.*)' exists")]
        public void GivenTheOccupiedResourcesButtonHavingTheDescriptionExists(string p0)
        {
            // Verify that the button properly exists
            new MachineSettingsMethods(parent).EnsureButtonHavingACertainDescriptionTextExists(p0);
        }

        [Given(@"the occupied resources button is pressed")]
        public void GivenTheOccupiedResourcesButtonIsPressed()
        {
            // Click on the get occupied resources button
            new MachineSettingsMethods(parent).OccupiedResourcesButtonClick();
        }


        [When(@"the occupied resources result text box is enabled and populated with text")]
        public void WhenTheOccupiedResourcesResultTextBoxIsEnabledAndPopulatedWithText()
        {
            // Wait until the result text box has a value
            new MachineSettingsMethods(parent).OccupiedResourcesTextBoxWaitUntilTheElementHasAValue();
        }

        [Then(@"the occupied resources result should contain the following string '(.*)'")]
        public void ThenTheOccupiedResourcesResultShouldContainTheFollowingString(string p0)
        {
            // Verify that the result has the expected string elements
            new MachineSettingsMethods(parent).OccupiedResourcesTextBoxVerifyValues(p0);
        }

        [AfterFeature]
        public static void CloseApplication()
        {
            EndOfTest();
            CloseTheProcess();
        }
    }
}
