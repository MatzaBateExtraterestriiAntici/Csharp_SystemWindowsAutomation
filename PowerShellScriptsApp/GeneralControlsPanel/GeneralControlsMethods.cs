using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Automation;
using static PowerShellScriptsAppAutomation.PowerShellScriptsApp.UsersPanel.UsersRepository;
using static PowerShellScriptsAppAutomation.PowerShellScriptsApp.GeneralControlsPanel.GeneralControlsRepository;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.MainWindow;
using static PowerShellScriptsAppAutomation.Environment.Assertions.CustomAssertions;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.WaitForElements;
using static PowerShellScriptsAppAutomation.Environment.Config;
using PowerShellScriptsAppAutomation.PowerShellScriptsApp.UsersPanel;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.GeneralControlsPanel
{
    class GeneralControlsMethods
    {
        // General Controls repository
        private readonly GeneralControlsRepository gcRepo = new GeneralControlsRepository();
        // Users repository
        private readonly UsersRepository usersRepo = new UsersRepository();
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
        /// 
        /// </summary>
        public void VerifyClearAllButton()
        {
            var buttonClearAll = new Environment.SystemWindowsAutomation.FindElements().ReturnACertainElementUsingACertainCondition(parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    gcRepo.ButtonClearAllInputFields["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );

            new Environment.SystemWindowsAutomation.ClickInvoke().LeftClick(buttonClearAll);

            var textBoxForAllUsersResult = new Environment.SystemWindowsAutomation.FindElements().ReturnACertainElementUsingACertainCondition(parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    usersRepo.TextBoxGetAllUsersResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );
            
            var textBoxForGetCurrentLoggedInUser = new Environment.SystemWindowsAutomation.FindElements().ReturnACertainElementUsingACertainCondition(parent,
                TreeScope.Descendants,
                new PropertyCondition(
                    AutomationElement.AutomationIdProperty,
                    usersRepo.TextBoxGetLoggedInUserResult["AutomationID"],
                    PropertyConditionFlags.IgnoreCase)
                );

            new Environment.SystemWindowsAutomation.WaitForElements().WaitUntilTheElementIsNotEnabled(textBoxForAllUsersResult);
            new Environment.SystemWindowsAutomation.WaitForElements().WaitUntilTheElementIsNotEnabled(textBoxForGetCurrentLoggedInUser);
        }
    }
}
