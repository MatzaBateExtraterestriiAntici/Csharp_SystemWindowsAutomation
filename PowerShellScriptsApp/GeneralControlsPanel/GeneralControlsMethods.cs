using System.Windows.Automation;
using System.Collections.Generic;
using PowerShellScriptsAppAutomation.PowerShellScriptsApp.UsersPanel;
using PowerShellScriptsAppAutomation.PowerShellScriptsApp.MachineSettingsPanel;
using PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.GeneralControlsPanel
{
    class GeneralControlsMethods
    {
        // General Controls repository
        private readonly GeneralControlsRepository gcRepo = new GeneralControlsRepository();
        // Users repository
        private readonly UsersRepository usersRepo = new UsersRepository();
        // Machine Settings repository
        private readonly MachineSettingsRepository msRepo = new MachineSettingsRepository();
        
        // Automation element for the parent window
        private AutomationElement parent;

        /// <summary>
        /// 
        /// </summary>
        public GeneralControlsMethods(AutomationElement window)
        {
            this.parent = window;
        }

        /// <summary>
        /// Click the 'Clear All' button
        /// </summary>
        public void VerifyClearAllButton()
        {
            // Find the AutomationElement of the button to 'Clear All' text boxes
            var buttonClearAll = new FindElements().ReturnACertainElementUsingACertainCondition(
                parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    gcRepo.ButtonClearAllInputFields["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );

            // Click on the 'Clear All' button
            new ClickInvoke().LeftClick(buttonClearAll);

            // Create a list with AutomationID values to search for AutomationElements
            List<string> automationIDsOfTextBoxes = new List<string>()
            {
                usersRepo.TextBoxGetAllUsersResult["AutomationID"],         // text box for the result of searching for all users on the system
                usersRepo.TextBoxGetLoggedInUserResult["AutomationID"],     // text box for the result of searching the current logged in user on the system
                msRepo.TextBoxGetDateTimeResult["AutomationID"],            // text box for the result of searching the date/time
                msRepo.TextBoxGetOccupiedResourcesResult["AutomationID"],   // text box for the result of the occupied resources
                msRepo.TextBoxGetDiskSpaceResult["AutomationID"]            // text box for the result of the free resources
            };

            // Run the needer actions for each of the elements in the list of AutomationIDs
            foreach (string automationID in automationIDsOfTextBoxes)
            {
                // Find the needed AutomationElement 
                AutomationElement textBoxElement = new FindElements().ReturnACertainElementUsingACertainCondition(
                    parent,
                    TreeScope.Descendants,
                    new PropertyCondition(
                        AutomationElement.AutomationIdProperty,
                        automationID,
                        PropertyConditionFlags.IgnoreCase)
                    );
                // Wait until the AutomationElement is not enabled anymore
                new WaitForElements().WaitUntilTheElementIsNotEnabled(textBoxElement);
            }
        }
    }
}
