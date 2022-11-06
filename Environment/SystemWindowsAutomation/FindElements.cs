using System;
using System.Windows.Automation;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;
using static PowerShellScriptsAppAutomation.Environment.ScreenshotVideoCapture.ScreenshotCapture;

namespace PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation
{
    /// <summary>
    /// Class used for finding elements
    /// </summary>
    class FindElements
    {
        public FindElements()
        {
            /////
        }

        /// <summary>
        /// Find the first child directly beneath a parent element
        /// </summary>
        /// <param name="parentElement">Parent element to start the search from</param>
        /// <returns>AutomationElemnt that was found</returns>
        public AutomationElement ReturnTheFirstChildFromAParentElement(AutomationElement parentElement)
        {
            try
            {
                // Get the first child element
                AutomationElement firstChild = TreeWalker.RawViewWalker.GetFirstChild(parentElement);
                ReturnLoggerSession(false).Debug(string.Format("Found the child element having the 'id' '{0}' and 'name' '{1}", firstChild.Current.AutomationId, firstChild.Current.Name)); // Log
                return firstChild; // Return the needed element
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug("FAILED --- encountered the exception: " + e.InnerException); // Log
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                return null;
            }
        }

        /// <summary>
        /// Find the parent AutomationElement of a certain child element
        /// </summary>
        /// <param name="childElement">Child element to be used to find the parent of.</param>
        /// <returns>AutomationElemnt that was found</returns>
        public AutomationElement ReturnTheParentFromAChildElement(AutomationElement childElement)
        {
            try
            {
                // Get the parent element from a certain child element
                AutomationElement parentElement = TreeWalker.RawViewWalker.GetParent(childElement);
                ReturnLoggerSession(false).Debug(string.Format("Found the parent element having the 'id' '{0}' and 'name' '{1}", parentElement.Current.AutomationId, parentElement.Current.Name)); // Log
                return parentElement; // Return the needed element
            }
            catch (Exception e)
            {
                ReturnLoggerSession(false).Debug("FAILED --- encountered the exception: " + e.InnerException); // Log
                TakeScreenshotAndAddAsTestAttachment(DateTime.Now.ToString(@"dd.MM.yyyy - HH_mm_ss"));
                return null;
            }
        }

        /// <summary>
        /// Return a certain AutomationElement starting from a certain parent element and then filtering using a certain TreeScope value and a PropertyCondition
        /// </summary>
        /// <param name="parentElement">Parent element to start the search from</param>
        /// <param name="treeScope">TreeScope type to be used to search for the element</param>
        /// <param name="propertyCondition">PropertyCondition to be used to search for the element</param>
        /// <returns>AutomationElemnt that was found</returns>
        public AutomationElement ReturnACertainElementUsingACertainCondition(AutomationElement parentElement, TreeScope treeScope, PropertyCondition propertyCondition)
        {
            try
            {
                // Get the needed child element
                AutomationElement element = parentElement.FindFirst(treeScope, propertyCondition);
                ReturnLoggerSession(false).Debug(string.Format("Found the child element having the 'id' '{0}' and 'name' '{1}", element.Current.AutomationId, element.Current.Name)); // Log
                return element; // Return the needed element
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
