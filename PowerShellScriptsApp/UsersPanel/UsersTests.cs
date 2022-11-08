using NUnit.Framework;
using System.Windows.Automation;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtilsOthers;
using static PowerShellScriptsAppAutomation.Environment.ScreenshotVideoCapture.VideoCapture;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.StartApplication;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.CloseApplication;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.UsersPanel
{
    public class UsersTests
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

        [TestCase("Users Pane - Currently Logged in user",
            Author = "AdrianD",
            TestName = "Currently Logged in user")]
        [Order(1)]
        [Repeat(1)]
        [Category("SmokeTest")]
        [Category("UserPane")]
        [Category("CurrentlyLoggedInUser")]
        public void CurrentlyLoggedInUser(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            var users = new UsersMethods(window);
            var generalControls = new GeneralControlsPanel.GeneralControlsMethods(window);
            users.VerifyCurrentlyLoggedInUser();
            generalControls.VerifyClearAllButton();
        }

        [TestCase("Users Pane - All users on the system",
            Author = "AdrianD",
            TestName = "All users on the system")]
        [Order(2)]
        [Repeat(1)]
        [Category("SmokeTest")]
        [Category("UserPane")]
        [Category("AllUsersOnTheSystem")]
        public void AllUsersOnTheSystem(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            var users = new UsersMethods(window);
            var generalControls = new GeneralControlsPanel.GeneralControlsMethods(window);
            users.VerifyAllUsersOnTheSystem();
            generalControls.VerifyClearAllButton();
        }

        [TestCase("Users Pane - Verify file exists",
            Author = "AdrianD",
            TestName = "Verify file exists")]
        [Order(3)]
        [Repeat(1)]
        [Category("SmokeTest")]
        [Category("UserPane")]
        [Category("VerifyFileExists")]
        public void VerifyFileExists(string testName)
        {
            ReturnLoggerSession(false).Debug(testName);

            var users = new UsersMethods(window);
            var generalControls = new GeneralControlsPanel.GeneralControlsMethods(window);
            users.VerifyFoundFile();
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
