using System.Diagnostics;
using static PowerShellScriptsAppAutomation.Environment.Config;
using static PowerShellScriptsAppAutomation.Environment.Logger.LoggerUtils;

namespace PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation.Application
{
    /// <summary>
    /// Class for closing the application
    /// </summary>
    class CloseApplication
    {
        /// <summary>
        /// Close all processes (if any are still running) for the application under test.
        /// </summary>
        public static void CloseTheProcess()
        {
            foreach (Process ProcessToClose in Process.GetProcesses())
            {
                if (ProcessToClose.ProcessName == _WindowsProcessName)
                {
                    ReturnLoggerSession(false).Debug("Process (to be closed): {0}  ID: {1}", ProcessToClose.ProcessName, ProcessToClose.Id);
                    try
                    {
                        ProcessToClose.Kill();
                        ProcessToClose.WaitForExit(1000);
                    }
                    catch { }
                }
            }
        }
    }
}
