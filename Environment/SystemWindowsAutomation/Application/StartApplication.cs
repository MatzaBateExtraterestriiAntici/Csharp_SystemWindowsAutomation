using System;
using System.Diagnostics;
using System.Windows.Automation;
using static PowerShellScriptsAppAutomation.Environment.Config;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;
using static PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application.MainWindow;
using PowerShellScriptsAppAutomation.Environment.Logger;

namespace PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application
{
    /// <summary>
    /// Class for starting the application
    /// </summary>
    public class StartApplication
    {
        /// <summary>
        /// Find and return the required process, based on the expected process name value.
        /// </summary>
        /// <returns> Tupple with Process, string, bool as values. </returns>
        private static AutomationElement FindAndReturnTheWindow()
        {
            // Stopwatch object used to track the elapsed time for finding the proper process
            Stopwatch watch = new Stopwatch();
            watch.Start();
            // Retry the action of finding the right process for a certain amount of time
            while (watch.Elapsed < TimeSpan.FromSeconds(double.Parse(_TimeToWaitLong)))
            {
                AutomationElement window;

                // Reevaluate the list of all processes that have the name equal to the expected one.
                Process[] processes = Process.GetProcessesByName(_WindowsProcessName);
                // Go to each process in the list of processes.
                foreach (var proc in processes)
                {
                    if (proc.MainWindowTitle == _MainWindowName)
                    {
                        ReturnLoggerSession(false).Debug(string.Format("Found the process with the title '{0}'.", _MainWindowName));
                        window = ReturnTheMainWindowElement(_MainWindowAutomationID, _MainWindowXPath, _MainWindowClassName, _MainWindowName);
                        return window;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Method needed to create the process if it does not exist (the length of the processes list with a specific name is 0)
        /// </summary>
        /// <returns></returns>
        public static bool CreateTheProcessIfNotExistent()
        {
            // List of all processes that have the name equal to the expected one.
            var processes = Process.GetProcessesByName(_WindowsProcessName);
            ReturnLoggerSession(false).Debug(string.Format("Found processes with the name '{0}' a total number of '{1}'.", _WindowsProcessName, processes.Length));

            if (Process.GetProcessesByName(_WindowsProcessName).Length == 0)
            {
                ReturnLoggerSession(false).Debug(string.Format("Starting a process with the name '{0}'.", _WindowsProcessName));
                // Create the ProcessStartInfo object.
                ProcessStartInfo startInfo = new ProcessStartInfo();
                // Add the name of the file to be started to the ProcessStartInfo object.
                startInfo.FileName = _PathOfTheExeFile + _ExeFileName;
                // Set the value true for the Shell execution of the ProcessStartInfo object.
                startInfo.UseShellExecute = true;
                // Start the process using the ProcessStartInfo values.
                Process.Start(startInfo);
                LoggerUtilsOthers.StartLogging("New launch");
                return true;
            }
            return false;
        }

        /// <summary>
        /// Create or attach to a Chrome session process and then return the MainWindow element.
        /// </summary>
        /// <returns> MainWindow element for the Chrome application to be used in the test. </returns>
        public static AutomationElement ReturnApplicationWindow()
        {
            // Create the process if it does not already exist. If it already exists move to the next method where we must identify what process we need.
            CreateTheProcessIfNotExistent();
            // Find and return the required process (there might be several processes with the same name running at the same time).
            return FindAndReturnTheWindow();
        }
    }
}
