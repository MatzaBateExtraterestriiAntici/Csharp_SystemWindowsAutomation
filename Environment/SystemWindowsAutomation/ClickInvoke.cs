using System;
using System.Windows.Automation;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;
using static PowerShellScriptsAppAutomation.Environment.ScreenshotVideoCapture.ScreenshotCapture;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.User32MouseEvents;

namespace PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation
{
    /// <summary>
    /// Class for click or invoke actions
    /// </summary>
    public class ClickInvoke
    {
       
        public ClickInvoke()
        {

        }

        /// <summary>
        /// Invoke action on a certain element
        /// </summary>
        /// <param name="element">AutomationElement to be invoked.</param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure the application will simply log an error message but will not halt the test execution. </param>
        /// <returns>Boolean value if the invoke action worked properly.</returns>
        public bool Invoke(AutomationElement element, bool softAssert = true)
        {
            try
            {
                // Wait until the AutomationElement is enabled
                new WaitForElements().WaitUntilTheElementIsEnabled(element);
                // Get the invoke partern of the element
                InvokePattern invokePattern = element.GetCurrentPattern(InvokePattern.Pattern) as InvokePattern;
                // Initiate an invoke action using the element patern
                invokePattern.Invoke();
                ReturnLoggerSession(false).Debug(string.Format("Found the child element having the 'id' '{0}' and 'name' '{1}", element.Current.AutomationId, element.Current.Name)); // Log
                return true; // Return the value true if the action was successfull
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug("FAILED --- encountered the exception: " + e.InnerException); // Log
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                if (!softAssert)
                    throw new Exception(string.Format("FAILED --- Could not perform the action 'invoke' on the element: id '{0}' / name '{1}", element.Current.AutomationId, element.Current.Name));
                return false;
            }
        }

        /// <summary>
        /// Left click action on a certain element
        /// </summary>
        /// <param name="element">AutomationElement to be invoked.</param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure the application will simply log an error message but will not halt the test execution. </param>
        /// <returns>Boolean value if the left click action worked properly.</returns>
        public bool LeftClick(AutomationElement element, bool softAssert = true)
        {
            try
            {
                // Wait until the AutomationElement is enabled
                new WaitForElements().WaitUntilTheElementIsEnabled(element);
                ReturnLoggerSession(false).Debug(string.Format("Found the child element having the 'id' '{0}' and 'name' '{1}", element.Current.AutomationId, element.Current.Name)); // Log
                // Perform a left click action on the element clickable point
                MouseLeftClick((int)element.GetClickablePoint().X, (int)element.GetClickablePoint().Y);
                ReturnLoggerSession(false).Debug(string.Format("Performed a mouse left click on the element 'id' '{0}' and 'name' '{1}", element.Current.AutomationId, element.Current.Name)); // Log
                return true; // Return the value true if the action was successfull
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug("FAILED --- encountered the exception: " + e.InnerException); // Log
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                if (!softAssert)
                    throw new Exception(string.Format("FAILED --- Could not perform the action 'left click' on the element: id '{0}' / name '{1}", element.Current.AutomationId, element.Current.Name));
                return false;
            }
        }

        /// <summary>
        /// Right click action on a certain element
        /// </summary>
        /// <param name="element">AutomationElement to be invoked.</param>
        /// <param name="softAssert"> In case the boolean 'softAssert' is set to true, upon failure the application will simply log an error message but will not halt the test execution. </param>
        /// <returns>Boolean value if the left click action worked properly.</returns>
        public bool RightClick(AutomationElement element, bool softAssert = true)
        {
            try
            {
                ReturnLoggerSession(false).Debug(string.Format("Found the child element having the 'id' '{0}' and 'name' '{1}", element.Current.AutomationId, element.Current.Name)); // Log
                // Perform a right click action on the element clickable point
                MouseRightClick((int)element.GetClickablePoint().X, (int)element.GetClickablePoint().Y);
                ReturnLoggerSession(false).Debug(string.Format("Performed a mouse right click on the element 'id' '{0}' and 'name' '{1}", element.Current.AutomationId, element.Current.Name)); // Log
                return true; // Return the value true if the action was successfull
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug("FAILED --- encountered the exception: " + e.InnerException); // Log
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                if (!softAssert)
                    throw new Exception(string.Format("FAILED --- Could not perform the action 'left click' on the element: id '{0}' / name '{1}", element.Current.AutomationId, element.Current.Name));
                return false;
            }
        }
    }
}
