using System;
using System.Diagnostics;
using System.Windows.Automation;
using static PowerShellScriptsAppAutomation.Environment.Config;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;
using static PowerShellScriptsAppAutomation.Environment.ScreenshotVideoCapture.ScreenshotCapture;

namespace PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation
{
    /// <summary>
    /// Wait for elements to have a certain attribute class
    /// </summary>
    class WaitForElements
    {
        public WaitForElements()
        {
            /////
        }

        /// <summary>
        /// Wait until the element has the status 'Enabled'
        /// </summary>
        /// <param name="element">AutomationElement to be invoked.</param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure the application will simply log an error message but will not halt the test execution. </param>
        /// <returns>Boolean value if the wait worked properly.</returns>
        public bool WaitUntilTheElementIsEnabled(AutomationElement element, bool softAssert = true)
        {
            // Stopwatch object used to track the elapsed time for the element to be enabled
            Stopwatch watch = new Stopwatch();
            watch.Start();
            // Retry the action of validating that the element is enabled for a certain amount of time
            while (watch.Elapsed < TimeSpan.FromSeconds(double.Parse(_TimeToWaitLong)))
            {
                if (element.Current.IsEnabled)
                {
                    ReturnLoggerSession(false).Debug(string.Format("Waited until enabled for the element having the 'id' '{0}' and 'name' '{1}'", element.Current.AutomationId, element.Current.Name)); // Log
                    return true; // Return the needed element
                }
            }
            ReturnLoggerSession(false).Debug(string.Format("FAILED --- Found not enabled status for the element having the 'id' '{0}' and 'name' '{1}'", element.Current.AutomationId, element.Current.Name)); // Log
            TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
            if (!softAssert)
                throw new Exception(string.Format("FAILED --- Exception thrown as the element 'id' '{0}' and 'name' '{1}' does not have the enabled status", element.Current.AutomationId, element.Current.Name)); // Log
            return false;
        }

        /// <summary>
        /// Wait until the element does not have the status 'Enabled'
        /// </summary>
        /// <param name="element">AutomationElement to be invoked.</param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure the application will simply log an error message but will not halt the test execution. </param>
        /// <returns>Boolean value if the wait worked properly.</returns>
        public bool WaitUntilTheElementIsNotEnabled(AutomationElement element, bool softAssert = true)
        {
            // Stopwatch object used to track the elapsed time for the element to not be enabled
            Stopwatch watch = new Stopwatch();
            watch.Start();
            // Retry the action of validating that the element is not enabled for a certain amount of time
            while (watch.Elapsed < TimeSpan.FromSeconds(double.Parse(_TimeToWaitLong)))
            {
                if (!element.Current.IsEnabled)
                {
                    ReturnLoggerSession(false).Debug(string.Format("Waited until not enabled for the element having the 'id' '{0}' and 'name' '{1}'", element.Current.AutomationId, element.Current.Name)); // Log
                    return true; // Return the needed element
                }
            }
            ReturnLoggerSession(false).Debug(string.Format("FAILED --- Found enabled status for the element having the 'id' '{0}' and 'name' '{1}'", element.Current.AutomationId, element.Current.Name)); // Log
            TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
            if (!softAssert)
                throw new Exception(string.Format("FAILED --- Exception thrown as the element 'id' '{0}' and 'name' '{1}' does not have the not enabled status", element.Current.AutomationId, element.Current.Name)); // Log
            return false;
        }

        /// <summary>
        /// Wait until the element has a value of text that is not empty
        /// </summary>
        /// <param name="element">AutomationElement to be invoked.</param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure the application will simply log an error message but will not halt the test execution. </param>
        /// <returns>Boolean value if the wait worked properly.</returns>
        public bool WaitUntilTheElementHasAValue(AutomationElement element, bool softAssert = true)
        {
            // Stopwatch object used to track the elapsed time for the element to be focusable
            Stopwatch watch = new Stopwatch();
            watch.Start();
            // Retry the action of validating that the element is focusable for a certain amount of time
            while (watch.Elapsed < TimeSpan.FromSeconds(double.Parse(_TimeToWaitLong)))
            {
                if (GetText.ReturnFoundValue(element) != string.Empty)
                {
                    ReturnLoggerSession(false).Debug(string.Format("Waited until text value exists for the element having the 'id' '{0}' and 'name' '{1}'", element.Current.AutomationId, element.Current.Name)); // Log
                    return true; // Return the value true in case the element has text
                }
            }
            ReturnLoggerSession(false).Debug(string.Format("FAILED --- Found no text value for the element having the 'id' '{0}' and 'name' '{1}'", element.Current.AutomationId, element.Current.Name)); // Log
            TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
            if (!softAssert)
                throw new Exception(string.Format("FAILED --- Exception thrown as the element 'id' '{0}' and 'name' '{1}' does not have any text value.", element.Current.AutomationId, element.Current.Name)); // Log
            return false;
        }
    }
}
