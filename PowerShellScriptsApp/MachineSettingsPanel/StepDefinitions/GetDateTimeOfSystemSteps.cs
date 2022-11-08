using TechTalk.SpecFlow;
using System.Windows.Automation;
using System.Collections.Generic;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtilsOthers;
using static PowerShellScriptsAppAutomation.Environment.SpecFlow.ObjectConverters;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.StartApplication;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.CloseApplication;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.MachineSettingsPanel
{

    [Binding]
    public class GetDateTimeOfSystemSteps
    {
        // Automation element for the parent window
        private readonly AutomationElement parent;

        /// <summary>
        /// Initialize the Window element
        /// </summary>
        public GetDateTimeOfSystemSteps()
        {
            this.parent = ReturnApplicationWindow();
        }

        [BeforeFeature]
        public static void StartLogging()
        {
            ReturnLoggerSession(false).Debug("Get date time of system");
        }

        [Given(@"the DateTime button having the description '(.*)' exists")]
        public void GivenTheDateTimeButtonHavingTheDescriptionExists(string p0)
        {
            // Verify that the button properly exists
            new MachineSettingsMethods(parent).EnsureButtonHavingACertainDescriptionTextExists(p0);
        }

        [Given(@"the DateTime button is pressed")]
        public void GivenTheDateTimeButtonIsPressed()
        {
            // Click on the DateTime button
            new MachineSettingsMethods(parent).DateTimeButtonClick();
        }

        [When(@"the DateTime result text box is enabled and populated with text")]
        public void WhenTheDateTimeResultTextBoxIsEnabledAndPopulatedWithText()
        {
            // Wait until the DateTime result text box has a value
            new MachineSettingsMethods(parent).DateTimeTextBoxWaitUntilTheElementHasAValue();
        }

        [Then(@"the DateTime result should contain the following strings")]
        public void ThenTheDateTimeResultShouldContainTheFollowingStrings(Table table)
        {
            // Convert the received table to a List<string> object
            List<string> list = ConvertToStringFromSpecFlowTable(table);
            // Verify that the result has the expected subString elements
            new MachineSettingsMethods(parent).DateTimeTextBoxVerifyValues(list);
        }

        [AfterFeature]
        public static void CloseApplication()
        {
            EndOfTest();
            CloseTheProcess();
        }
    }
}
