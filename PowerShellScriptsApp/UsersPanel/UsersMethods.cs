using NUnit.Framework;
using System.Windows.Automation;
using PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation;
using static PowerShellScriptsAppAutomation.Environment.Assertions.CustomAssertions;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.UsersPanel
{
    /// <summary>
    /// Class with the Users methods
    /// </summary>
    class UsersMethods
    {
        // Users repository
        private readonly UsersRepository usersRepo = new UsersRepository();
        // Automation element for the parent window
        private AutomationElement parent;

        /// <summary>
        /// Initialize the Window element.
        /// </summary>
        public UsersMethods(AutomationElement window)
        {
            this.parent = window;
        }

        /// <summary>
        /// Verify the currently logged in user on the system
        /// </summary>
        public void VerifyCurrentlyLoggedInUser()
        {
            // Assert that the parent Automation Element of the window exists
            Assert.That(parent != null);
            // Find the AutomationElement button to get the currently logged in user 
            AutomationElement buttonLoggedInUser = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    usersRepo.ButtonGetLoggedInUser["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Find the AutomationElement text box to for the currently logged in user
            AutomationElement textBoxLoggedInUser = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    usersRepo.TextBoxGetLoggedInUserResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Perform a left click on the button
            new ClickInvoke().LeftClick(buttonLoggedInUser);
            // Wait until the text box AutomationElement is enabled
            new WaitForElements().WaitUntilTheElementIsEnabled(textBoxLoggedInUser);
            // Verify that the text is the expected one
            CustomAssertTwoElementsAreEqual("win10ent-ad\\adriandlocal", textBoxLoggedInUser.GetCurrentPropertyValue(ValuePattern.ValueProperty, false), true);
        }

        /// <summary>
        /// Verify all the users on the system
        /// </summary>
        public void VerifyAllUsersOnTheSystem() 
        {
            // Assert that the parent Automation Element of the window exists
            Assert.That(parent != null);
            // Find the AutomationElement button for the get all users on the system
            var buttonGetAllUsers = new FindElements().ReturnACertainElementUsingACertainCondition(parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    usersRepo.ButtonGetAllUsers["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Find the AutomationElement text box for the get all users on the system
            var textBoxForAllUsersResult = new FindElements().ReturnACertainElementUsingACertainCondition(parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    usersRepo.TextBoxGetAllUsersResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            // Perform a left click on the button
            new ClickInvoke().LeftClick(buttonGetAllUsers);
            // Wait until the text box AutomationElement is enabled
            new WaitForElements().WaitUntilTheElementIsEnabled(textBoxForAllUsersResult);
            // Create a string value to be verified against the value in the application
            string usersOnTheSystem = @"Caption                       
-------                       
WIN10ENT-AD\Administrator     
WIN10ENT-AD\AdrianDLocal      
WIN10ENT-AD\DefaultAccount    
WIN10ENT-AD\Guest             
WIN10ENT-AD\name              
WIN10ENT-AD\WDAGUtilityAccount";
            // Validate that the string contains the proper value
            CustomAssertIsEqualOrHasDifferenceInCertainTolerance(
                usersOnTheSystem.TrimStart(null).TrimEnd(null),
                textBoxForAllUsersResult.GetCurrentPropertyValue(ValuePattern.ValueProperty, false).ToString().TrimStart(null).TrimEnd(null),
                " ",
                "NOT FOUND",
                true
                );
        }

        /// <summary>
        /// Verify the found file on the disk
        /// </summary>
        public void VerifyFoundFile()
        {
            // Assert that the parent Automation Element of the window exists
            Assert.That(parent != null);
            // Find the Automation Element text box for the name of the file to be searched for
            AutomationElement fileNameInputBox = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty, 
                    "textBoxFindSpecificFileInput", 
                    PropertyConditionFlags.IgnoreCase)
            );

            ///// ▼▼▼ TO REMOVE ONCE THE FILE VALIDATION IS DONE ▼▼▼
            // Perform a right click on the button
            new ClickInvoke().RightClick(fileNameInputBox);
            // Perform a left click on the button to clear all text boxes
            new GeneralControlsPanel.GeneralControlsMethods(parent).VerifyClearAllButton();
            // Perform a left click in the file name text box
            new ClickInvoke().LeftClick(fileNameInputBox);
            ///// ▲▲▲ TO REMOVE ONCE THE FILE VALIDATION IS DONE ▲▲▲

            // TO ADD VALIDATION FOR SEARCHING A FILE

        }
    }
}