using System;
using NUnit.Framework;
using System.Windows.Automation;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation;
using static PowerShellScriptsAppAutomation.Environment.Assertions.CustomAssertions;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.MachineSettingsPanel
{
    /// <summary>
    /// Class with the Machine Settings methods
    /// </summary>
    class MachineSettingsMethods
    {
        // Machine Settings repository
        private readonly MachineSettingsRepository msRepo = new MachineSettingsRepository();
        // Automation element for the parent window
        private AutomationElement parent;

        /// <summary>
        /// Initialize the Window element
        /// </summary>
        public MachineSettingsMethods(AutomationElement window)
        {
            this.parent = window;
        }

        /// <summary>
        /// Verify the Date/Time of the system
        /// </summary>
        public void VerifyDateTimeOfSystem()
        {
            // Assert that the parent Automation Element of the window exists
            Assert.That(parent != null);
            // Find the button to get the date/time AutomationElement
            AutomationElement buttonGetDateTime = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.ButtonGetDateTime["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Find the AutomationElement of the text box for the result of searching the date/time
            AutomationElement textBoxGetDateTime = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.TextBoxGetDateTimeResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Perform a left click on the button
            new ClickInvoke().LeftClick(buttonGetDateTime);
            // Wait until the text box has a value
            new WaitForElements().WaitUntilTheElementHasAValue(textBoxGetDateTime);
            // Create a string with the date
            string date = DateTime.Now.Date.ToLongDateString();
            // Create a list of string to be verified
            List<string> subStrings = new List<string>() { 
                "Id                         : Pacific Standard Time",
                "DisplayName                : (UTC-08:00) Pacific Time (US & Canada)",
                "StandardName               : Pacific Standard Time",
                "DaylightName               : Pacific Daylight Time",
                "BaseUtcOffset              : -08:00:00",
                "SupportsDaylightSavingTime : True"
            };
            // Add the date string to the list
            subStrings.Add(date);
            // Foreach string in the List perform the required actions
            foreach (string subString in subStrings)
            {
                // Validate that the string contains the expected sub-string value
                CustomAssertIsTrue(
                    GetText.ReturnFoundValue(textBoxGetDateTime).Contains(subString),
                    string.Format("The found string contain the expected sub-string '{0}'!", subString),
                    false
                );
            }
        }

        /// <summary>
        /// Verify the ocuppied resources of the system
        /// </summary>
        public void VerifyOccupiedResourcesOfSystem()
        {
            // Assert that the parent Automation Element of the window exists
            Assert.That(parent != null);
            // Find the button to get the occupied resources AutomationElement
            AutomationElement buttonGetOccupiedResources = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.ButtonGeOccupiedResources["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Find the AutomationElement of the text box for the result of the occupied resources
            AutomationElement textBoxGetOccupiedResources = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.TextBoxGetOccupiedResourcesResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Perform a left click on the button
            new ClickInvoke().LeftClick(buttonGetOccupiedResources);
            // Wait until the text box has a value
            new WaitForElements().WaitUntilTheElementHasAValue(textBoxGetOccupiedResources);
            // Create a string with the date 
            string date = DateTime.Now.Date.ToString("dd - MM - yyyy");
            // Validate that the string contains the proper sub-string value
            CustomAssertIsTrue(
                GetText.ReturnFoundValue(textBoxGetOccupiedResources).Contains(date),
                string.Format("The found string contain the expected sub-string '{0}'!", date),
                false
            );
            // Create the regex expression to be searched for
            var regex = @"CPU usage [0-9]{2}.[0-9]{2} % █ RAM usage: [0-9]{2}.[0-9]{2} %";
            // Validate that the string contains the regex expression
            CustomAssertIsTrue(
                Regex.Match(GetText.ReturnFoundValue(textBoxGetOccupiedResources), regex, RegexOptions.IgnoreCase).Success,
                string.Format("The found string matches the regex expression '{0}'!", regex),
                true
            );
        }

        /// <summary>
        /// Verify the free space on the system
        /// </summary>
        public void VerifyFreeSpaceOfSystem()
        {
            // Assert that the parent Automation Element of the window exists
            Assert.That(parent != null);
            // Find the button to get the free space AutomationElement
            AutomationElement buttonGetFreeResources = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.ButtonGetDiskSpace["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Find the text box for the result of the free resources
            AutomationElement textBoxGetFreeResources = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.TextBoxGetDiskSpaceResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Perform a left click on the button
            new ClickInvoke().LeftClick(buttonGetFreeResources);
            // Wait until the text box has a value
            new WaitForElements().WaitUntilTheElementHasAValue(textBoxGetFreeResources);
            // Create the regex expression to be searched for
            var regex = @"C: █ OCCUPIED SPACE - [0-9]{2}.[0-9]{3} \(in GBs\) █ FREE SPACE - [0-9]{2}.[0-9]{3} \(in GBs\)";
            // Validate that the string contains the regex expression
            CustomAssertIsTrue(
                Regex.Match(GetText.ReturnFoundValue(textBoxGetFreeResources), regex, RegexOptions.IgnoreCase).Success,
                string.Format("The found string matches the regex expression '{0}'!", regex),
                true
            );
        }
    }
}
