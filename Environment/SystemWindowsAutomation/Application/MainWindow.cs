using System;
using System.Windows.Automation;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;
using static PowerShellScriptsAppAutomation.Environment.ScreenshotVideoCapture.ScreenshotCapture;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.User32SwitchToWindow;

namespace PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application
{
    /// <summary>
    /// Get the MainWindow element (parent of the application)
    /// </summary>
    public static class MainWindow
    {

        /// <summary>
        /// Return the main window AutomationElement for the application
        /// </summary>
        /// <param name="automationId">AutomationID value to be used to search for a certain element</param>
        /// <param name="xPath">XPath value to be used to search for a certain element</param>
        /// <param name="className">ClassName value to be used to switch the view to the certain element</param>
        /// <param name="windowName">windowName value to be used to switch the view to the certain element</param>
        /// <returns>AutomationElement with the parent window</returns>
        public static AutomationElement ReturnTheMainWindowElement(string automationId, string xPath, string className, string windowName)
        {
            try
            {
                // Retrieve the MainWindow of the PSSA application from the RootElement
                AutomationElement parentElement = AutomationElement.RootElement.FindFirst(
                    TreeScope.Children,
                    new PropertyCondition(AutomationElement.AutomationIdProperty, automationId, PropertyConditionFlags.IgnoreCase)
                    );
                // Ensure that the windows is brought into view
                SwitchToWindow(className, windowName);
                ReturnLoggerSession(false).Debug(string.Format("Found the parent element using the 'id' '{0}' or xPath  '{1}'", automationId, xPath)); // Log
                return parentElement; // Return the needed element
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug("FAILED --- encountered the exception: " + e.InnerException); // Log
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                return null;
            }
        }
    }
}