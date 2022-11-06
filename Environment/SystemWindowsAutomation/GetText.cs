using System.Windows.Automation;

namespace PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation
{
    /// <summary>
    /// Get text value from an AutomationElement
    /// </summary>
    public static class GetText
    {
        /// <summary>
        /// Get either the 'Value', or 'Text' or otherwise the 'Name' of a certain element.
        /// </summary>
        /// <param name="element">AutomationElement to get the text value from.</param>
        /// <returns>String with the value to be returned.</returns>
        public static string ReturnFoundValue(AutomationElement element)
        {
            object patterObject;
            if (element.TryGetCurrentPattern(ValuePattern.Pattern, out patterObject))
            {
                // Cast the patternObject to a ValuePattern
                ValuePattern valuePattern = (ValuePattern)patterObject;
                // Return the value of the element.
                return valuePattern.Current.Value;
            }
            else if (element.TryGetCurrentPattern(TextPattern.Pattern, out patterObject))
            {
                // Cast the patternObject to a TextPattern
                TextPattern textPattern = (TextPattern)patterObject;
                // Return the entire length of the available text of the element
                return textPattern.DocumentRange.GetText(-1); // .GetText( int maxLength = =1 )
            }
            else
            {
                // Return the 'Name' value of the element.
                return element.Current.Name;
            }
        }
    }
}
