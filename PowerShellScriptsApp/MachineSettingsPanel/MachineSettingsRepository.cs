using System.Collections.Generic;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.MachineSettingsPanel
{
    /// <summary>
    /// Class for the Machine Settings repository elements
    /// </summary>
    class MachineSettingsRepository
    {
        /// <summary>
        /// Return values related to the 'PANE - Machine settings' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> PaneMachineSettings
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "panelMachineSettings"},
                        { "Name", "PaneMachineSettings"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='panelMachineSettings']"},
                        { "LocalizedControlType", "pane" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'BUTTON - Get date/time of system' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> ButtonGetDateTime
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "buttonGetDateTimeOfMachine"},
                        { "Name", "BtnGetDateTime"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='buttonGetDateTimeOfMachine']"},
                        { "LocalizedControlType", "button" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'TEXTBOX - Get date/time of machine result' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> TextBoxGetDateTimeResult
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "textBoxGetDateTimeOfMachine"},
                        { "Name", "TxtGetDateTimeResult"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='textBoxGetDateTimeOfMachine']"},
                        { "LocalizedControlType", "edit" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'BUTTON - Get occupied resources' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> ButtonGeOccupiedResources
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "buttonOccupiedResources"},
                        { "Name", "BtnGetResources"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='buttonOccupiedResources']"},
                        { "LocalizedControlType", "button" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'TEXTBOX - Get occupied resources result' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> TextBoxGetOccupiedResourcesResult
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "textBoxOccupiedResources"},
                        { "Name", "TxtGetOccupiedResourcesResult"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='textBoxOccupiedResources']"},
                        { "LocalizedControlType", "edit" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'BUTTON - Get disk space of the system' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> ButtonGetDiskSpace
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "buttonDiskResources"},
                        { "Name", "BtnGetSpace"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='buttonDiskResources']"},
                        { "LocalizedControlType", "button" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'TEXTBOX - Get disk space result' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> TextBoxGetDiskSpaceResult
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "textBoxDiskResources"},
                        { "Name", "TxtFreeDiskSpaceResult"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='textBoxDiskResources']"},
                        { "LocalizedControlType", "edit" }
                    };
            }
        }
    }
}
