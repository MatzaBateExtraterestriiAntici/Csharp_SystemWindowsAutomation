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

        #region Date/Time methods

        /// <summary>
        /// Click the 'DateTime' button
        /// </summary>
        public void DateTimeButtonClick()
        {
            // Find the button to get the date/time AutomationElement
            AutomationElement buttonGetDateTime = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.ButtonGetDateTime["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Perform a left click on the button
            new ClickInvoke().LeftClick(buttonGetDateTime);
        }

        /// <summary>
        /// Wait until the 'DateTime' result text box has a value
        /// </summary>
        public void DateTimeTextBoxWaitUntilTheElementHasAValue()
        {
            // Find the AutomationElement of the text box for the result of searching the date/time
            AutomationElement textBoxGetDateTime = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.TextBoxGetDateTimeResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Wait until the text box has a value
            new WaitForElements().WaitUntilTheElementHasAValue(textBoxGetDateTime);
        }

        /// <summary>
        /// Verify the value in the 'DateTime' result text box
        /// </summary>
        /// <param name="subStringsList"> List of string to verify exist in the result </param>
        public void DateTimeTextBoxVerifyValues(List<string> subStringsList)
        {
            // Find the AutomationElement of the text box for the result of searching the date/time
            AutomationElement textBoxGetDateTime = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.TextBoxGetDateTimeResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );

            // Create a string with the date
            string date = DateTime.Now.Date.ToLongDateString();
           
            // Add the date string to the list
            subStringsList.Add(date);
            // Foreach string in the List perform the required actions
            foreach (string subString in subStringsList)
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
        /// Verify the Date/Time of the system
        /// </summary>
        public void VerifyDateTimeOfSystem(List<string> subStringsList)
        {
            // Assert that the parent Automation Element of the window exists
            Assert.That(parent != null);
            // Click on the get date/time button
            DateTimeButtonClick();
            // Wait until the result text box has a value
            DateTimeTextBoxWaitUntilTheElementHasAValue();
            // Verify that the result has the expected substring elements
            DateTimeTextBoxVerifyValues(subStringsList);
        }

        #endregion Date/Time methods

        #region Occupied Resources methods

        /// <summary>
        /// Click the 'Occupied Resources' button
        /// </summary>
        public void OccupiedResourcesButtonClick()
        {
            // Find the button to get the occupied resources AutomationElement
            AutomationElement buttonGetOccupiedResources = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.ButtonGeOccupiedResources["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Perform a left click on the button
            new ClickInvoke().LeftClick(buttonGetOccupiedResources);
        }

        /// <summary>
        /// Wait until the 'Occupied Resources' result text box has a value
        /// </summary>
        public void OccupiedResourcesTextBoxWaitUntilTheElementHasAValue()
        {
            // Find the AutomationElement of the text box for the result of the occupied resources
            AutomationElement textBoxGetOccupiedResources = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.TextBoxGetOccupiedResourcesResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Wait until the text box has a value
            new WaitForElements().WaitUntilTheElementHasAValue(textBoxGetOccupiedResources);
        }

        /// <summary>
        /// Verify the value in the 'Occupied Resources' result text box
        /// </summary>
        /// <param name="regexStringToVerify"> Regex expression to verify the result against </param>
        public void OccupiedResourcesTextBoxVerifyValues(string regexStringToVerify)
        {
            // Find the AutomationElement of the text box for the result of the occupied resources
            AutomationElement textBoxGetOccupiedResources = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.TextBoxGetOccupiedResourcesResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Create a string with the date 
            string date = DateTime.Now.Date.ToString("dd - MM - yyyy");
            // Validate that the string contains the proper sub-string value
            CustomAssertIsTrue(
                GetText.ReturnFoundValue(textBoxGetOccupiedResources).Contains(date),
                string.Format("The found string contain the expected sub-string '{0}'!", date),
                false
            );
            // Validate that the string contains the regex expression
            CustomAssertIsTrue(
                Regex.Match(GetText.ReturnFoundValue(textBoxGetOccupiedResources), regexStringToVerify, RegexOptions.IgnoreCase).Success,
                string.Format("The found string matches the regex expression '{0}'!", regexStringToVerify),
                true
            );
        }

        /// <summary>
        /// Verify the ocuppied resources of the system
        /// </summary>
        public void VerifyOccupiedResourcesOfSystem()
        {
            // Assert that the parent Automation Element of the window exists
            Assert.That(parent != null);
            // Click on the get occupied resources button
            OccupiedResourcesButtonClick();
            // Wait until the result text box has a value
            OccupiedResourcesTextBoxWaitUntilTheElementHasAValue();
            // Verify that the result has the expected string elements
            OccupiedResourcesTextBoxVerifyValues(@"CPU usage [0-9]{2}.[0-9]{2} % █ RAM usage: [0-9]{2}.[0-9]{2} %");
        }

        #endregion Occupied Resources methods

        #region Free Resources methods

        /// <summary>
        /// Click the 'Free Disk Resources' button
        /// </summary>
        public void FreeDiskResourcesButtonClick()
        {
            // Find the button to get the free space AutomationElement
            AutomationElement buttonGetFreeResources = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.ButtonGetDiskSpace["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Perform a left click on the button
            new ClickInvoke().LeftClick(buttonGetFreeResources);
        }

        /// <summary>
        /// Wait until the 'Free Disk Resources' result text box has a value
        /// </summary>
        public void FreeDiskResourcesTextBoxWaitUntilTheElementHasAValue()
        {
            // Find the text box for the result of the free resources
            AutomationElement textBoxGetFreeResources = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.TextBoxGetDiskSpaceResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Wait until the text box has a value
            new WaitForElements().WaitUntilTheElementHasAValue(textBoxGetFreeResources);
        }

        /// <summary>
        /// Verify the value in the 'Free Disk Resources' result text box
        /// </summary>
        /// <param name="regexStringToVerify"> Regex expression to verify the result against </param>
        public void FreeDiskResourcesTextBoxVerifyValues(string regexStringToVerify)
        {
            // Find the text box for the result of the free resources
            AutomationElement textBoxGetFreeResources = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    msRepo.TextBoxGetDiskSpaceResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Validate that the string contains the regex expression
            CustomAssertIsTrue(
                Regex.Match(GetText.ReturnFoundValue(textBoxGetFreeResources), regexStringToVerify, RegexOptions.IgnoreCase).Success,
                string.Format("The found string matches the regex expression '{0}'!", regexStringToVerify),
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
            // Click on the get occupied resources button
            FreeDiskResourcesButtonClick();
            // Wait until the result text box has a value
            FreeDiskResourcesTextBoxWaitUntilTheElementHasAValue();
            // Verify that the result has the expected string elements
            FreeDiskResourcesTextBoxVerifyValues(@"C: █ OCCUPIED SPACE - [0-9]{2}.[0-9]{3} \(in GBs\) █ FREE SPACE - [0-9]{2}.[0-9]{3} \(in GBs\)");
        }

        #endregion Free Resources methods

        public void EnsureButtonHavingACertainDescriptionTextExists(string descriptionToVerify)
        {
            // Find the button having the desired description text
            AutomationElement button = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.HelpTextProperty,
                    descriptionToVerify,
                    PropertyConditionFlags.IgnoreCase)
                );
            // Verify that the button exists
            bool exists = button != null;
            // Validate that the string contains the regex expression
            CustomAssertIsTrue(
                exists,
                string.Format("The button having the description text '{0}' exists '{1}'!", descriptionToVerify, exists),
                true
            );
        }
    }
}
