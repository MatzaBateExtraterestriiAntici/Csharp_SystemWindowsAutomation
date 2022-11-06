using System.Collections.Generic;

namespace PowerShellScriptsAppAutomation.PowerShellScriptsApp.UsersPanel
{
    /// <summary>
    /// Class for the Users repository elements
    /// </summary>
    class UsersRepository
    {
        /// <summary>
        /// Return values related to the 'PANE - Users' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> PaneUsers
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "panelUser"},
                        { "Name", "PaneUser"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='panelUser']"},
                        { "LocalizedControlType", "pane" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'BUTTON - Get logged in user' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> ButtonGetLoggedInUser
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "buttonForLoggedInUserName"},
                        { "Name", "BtnGetCurrentUser"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='buttonForLoggedInUserName']"},
                        { "LocalizedControlType", "button" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'TEXTBOX - Get logged in user result' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> TextBoxGetLoggedInUserResult
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "textBoxForLoggedInUserName"},
                        { "Name", "TxtResultGetCurrentUserResult"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='textBoxForLoggedInUserName']"},
                        { "LocalizedControlType", "edit" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'BUTTON - Get all users on the system' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> ButtonGetAllUsers
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "buttonGetAllUsers"},
                        { "Name", "BtnGetAllUsers"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='buttonGetAllUsers']"},
                        { "LocalizedControlType", "button" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'TEXTBOX - Get all users on the system result' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> TextBoxGetAllUsersResult
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "richTextBoxGetAllUsersResult"},
                        { "Name", "RichEdit Control"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='richTextBoxGetAllUsersResult']"},
                        { "LocalizedControlType", "document" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'PANE - Find files' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> PaneFindFiles
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "panelFindFiles"},
                        { "Name", "PaneFindFiles"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='panelFindFiles']"},
                        { "LocalizedControlType", "pane" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'TEXTBOX - Find file name' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> TextBoxFindFileName
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "textBoxFindSpecificFileInput"},
                        { "Name", null},
                        { "Value", null},
                        { "XPathValue", "//*[@id='textBoxFindSpecificFileInput']"},
                        { "LocalizedControlType", "edit" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'BUTTON - Start finding files' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> ButtonStartFindingFiles
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "buttonFindSpecificFile"},
                        { "Name", "Find"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='buttonFindSpecificFile']"},
                        { "LocalizedControlType", "button" }
                    };
            }
        }

        /// <summary>
        /// Return values related to the 'TEXTBOX - Found file result' element.
        /// Available return values:  AutomationID, Name, Value, XPathValue, LocalizedControlType
        /// </summary>
        public Dictionary<string, string> TextBoxFoundFileResult
        {
            get
            {
                return new Dictionary<string, string>(){
                        { "AutomationID", "textBoxFindSpecificFileResult"},
                        { "Name", "TxtFoundFileResult"},
                        { "Value", null},
                        { "XPathValue", "//*[@id='textBoxFindSpecificFileResult']"},
                        { "LocalizedControlType", "edit" }
                    };
            }
        }
    }
}
