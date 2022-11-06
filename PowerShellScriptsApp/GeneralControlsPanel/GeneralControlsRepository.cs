using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.GeneralControlsPanel
{
    class GeneralControlsRepository
    {
        /// <summary>
        /// Return values related to the 'PANE - General Controls' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> PaneGeneralControls
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "panelGeneralControls"},
                        { "Name", "PaneGeneralControls"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='panelGeneralControls']"},
                        { "LocalizedControlType", "pane" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'BUTTON - Clear all input fields' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> ButtonClearAllInputFields
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "buttonClearAllInputFields"},
                        { "Name", "BtnClearAllInputFields"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='buttonClearAllInputFields']"},
                        { "LocalizedControlType", "button" }
                    };
            }
        }
    }
}
