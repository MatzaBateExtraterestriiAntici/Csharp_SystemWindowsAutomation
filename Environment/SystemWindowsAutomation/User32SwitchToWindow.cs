using System;
using System.Runtime.InteropServices;

namespace PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation
{
    /// <summary>
    /// Class to switch to a certain window using the user32.dll
    /// </summary>
    class User32SwitchToWindow
    {
        [DllImport("User32.dll")]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);
        [DllImport("User32.dll")]
        static extern int SetForegroundWindow(IntPtr hWnd);

        /// <summary>
        /// Switch to a certain window
        /// </summary>
        /// <param name="className">Search for the className of the window</param>
        /// <param name="windowName">Search for the windowName</param>
        public static void SwitchToWindow(string className, string windowName)
        {
            IntPtr ptrFF = FindWindow(className, windowName);
            SetForegroundWindow(ptrFF);
        }
    }
}
