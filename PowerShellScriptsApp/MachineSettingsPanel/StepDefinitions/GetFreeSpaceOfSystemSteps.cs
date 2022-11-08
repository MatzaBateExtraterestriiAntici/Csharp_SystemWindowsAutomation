using TechTalk.SpecFlow;
using System.Windows.Automation;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtilsOthers;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.StartApplication;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.CloseApplication;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.MachineSettingsPanel.StepDefinitions
{
    [Binding]
    public class GetFreeSpaceOfSystemSteps
    {
        // Automation element for the parent window
        private AutomationElement parent;

        /// <summary>
        /// Initialize the Window element
        /// </summary>
        public GetFreeSpaceOfSystemSteps()
        {
            this.parent = ReturnApplicationWindow();
        }

        [BeforeFeature]
        public static void StartLoggingAndVideo()
        {
            ReturnLoggerSession(false).Debug("Get date time of system");
        }

        [Given(@"the button having the description '(.*)' exists")]
        public void GivenTheButtonHavingTheDescriptionExists(string p0)
        {
            // Verify that the button properly exists
            new MachineSettingsMethods(parent).EnsureButtonHavingACertainDescriptionTextExists(p0);
        }

        [Given(@"the free disk resources button is pressed")]
        public void GivenTheFreeDiskResourcesButtonIsPressed()
        {
            // Click on the get occupied resources button
            new MachineSettingsMethods(parent).FreeDiskResourcesButtonClick();
        }

        [When(@"the free disk resources result text box is enabled and populated with text")]
        public void WhenTheFreeDiskResourcesResultTextBoxIsEnabledAndPopulatedWithText()
        {
            // Wait until the result text box has a value
            new MachineSettingsMethods(parent).FreeDiskResourcesTextBoxWaitUntilTheElementHasAValue();
        }

        [Then(@"the free disk resources result should contain the following '(.*)'")]
        public void ThenTheFreeDiskResourcesResultShouldContainTheFollowing(string p0)
        {
            // Verify that the result has the expected string elements
            new MachineSettingsMethods(parent).FreeDiskResourcesTextBoxVerifyValues(p0);
        }

        [AfterFeature]
        public static void CloseApplication()
        {
            EndOfTest();
            CloseTheProcess();
        }
    }
}
