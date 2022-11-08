using NUnit.Framework;
using System.Windows.Automation;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;
using PowerShellScriptsAppAutomation.PowerShellScriptsApp.GeneralControlsPanel;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtilsOthers;
using static PowerShellScriptsAppAutomation.Environment.ScreenshotVideoCapture.VideoCapture;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.StartApplication;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.CloseApplication;
using System.Collections.Generic;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.MachineSettingsPanel
{
    class MachineSettingsTests
    {
        AutomationElement window;

        [OneTimeSetUp]
        public void StartTest()
        {
            window = ReturnApplicationWindow();
        }

        [SetUp]
        public void Setup()
        {
            videoReturn = Start();
        }

        [TestCase("Users Pane - Get date time of system",
            Author = "AdrianD",
            TestName = "Get date time of system")]
        [Order(1)]
        [Repeat(2)]
        [Category("SmokeTest")]
        [Category("MachineSettingsPanel")]
        [Category("GetDateTimeOfSystem")]
        public void GetDateTimeOfSystem(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            var machineSettings = new MachineSettingsMethods(window);
            var generalControls = new GeneralControlsMethods(window);

            // Create a list of string to be verified
            List<string> subStringsList = new List<string>() {
                "Id                         : Pacific Standard Time",
                "DisplayName                : (UTC-08:00) Pacific Time (US & Canada)",
                "StandardName               : Pacific Standard Time",
                "DaylightName               : Pacific Daylight Time",
                "BaseUtcOffset              : -08:00:00",
                "SupportsDaylightSavingTime : True"
            };
            machineSettings.VerifyDateTimeOfSystem(subStringsList);
            
            generalControls.VerifyClearAllButton();
        }

        [TestCase("Users Pane - Get occupied resources of the system",
            Author = "AdrianD",
            TestName = "Get occupied resources of the system")]
        [Order(2)]
        [Repeat(1)]
        [Category("SmokeTest")]
        [Category("MachineSettingsPanel")]
        [Category("GetOccupiedResourcesOfSystem")]
        public void GetOccupiedResourcesOfSystem(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            var machineSettings = new MachineSettingsMethods(window);
            var generalControls = new GeneralControlsMethods(window);

            machineSettings.VerifyOccupiedResourcesOfSystem();
            generalControls.VerifyClearAllButton();
        }

        [TestCase("Users Pane - Get free space of the system",
            Author = "AdrianD",
            TestName = "Get free space of the system")]
        [Order(3)]
        [Repeat(1)]
        [Category("SmokeTest")]
        [Category("MachineSettingsPanel")]
        [Category("GetFreeSpaceOfSystem")]
        public void GetFreeSpaceOfSystem(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            var machineSettings = new MachineSettingsMethods(window);
            var generalControls = new GeneralControlsMethods(window);

            machineSettings.VerifyFreeSpaceOfSystem();
            generalControls.VerifyClearAllButton();
        }

        [TearDown]
        public void EndTestsFeatures()
        {
            EndOfTest();
            Stop(videoReturn.Process, videoReturn.Name);
        }

        [OneTimeTearDown]
        public void EndTest()
        {
            CloseTheProcess();
        }
    }
}
