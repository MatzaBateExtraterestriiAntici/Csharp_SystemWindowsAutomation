using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace PowerShellScriptsAppAutomation.Environment.SystemWindowsAutomation
{
    /// <summary>
    /// Class to perform mouse events using the user32.dll
    /// </summary>
    public class User32MouseEvents
    {
        [DllImport("user32.dll")]
        static extern void mouse_event(int dwFlags, int dx, int dy, int dwData, int dwExtraInfo);

        [Flags]
        public enum MouseEventFlags
        {
            MOUSE_LEFT_BUTTON_DOWN = 0x00000002,
            MOUSE_LEFT_BUTTON_UP = 0x00000004,
            MOUSE_MIDDLE_BUTTON_DOWN = 0x00000020,
            MOUSE_MIDDLE_BUTTON_UP = 0x00000040,
            MOVE = 0x00000001,
            ABSOLUTE = 0x00008000,
            MOUSE_RIGHT_BUTTON_DOWN = 0x00000008,
            MOUSE_RIGHT_BUTTON_UP = 0x00000010
        }

        /// <summary>
        /// Mouse event for left click on a certain point
        /// </summary>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public static void MouseLeftClick(int x, int y)
        {
            // Position the pointer on the needed point
            Cursor.Position = new System.Drawing.Point(x, y);
            // Send the 'Mouse down (left button)' event
            mouse_event((int)(MouseEventFlags.MOUSE_LEFT_BUTTON_DOWN), 0, 0, 0, 0);
            // Send the 'Mouse up (left button)' event
            mouse_event((int)(MouseEventFlags.MOUSE_LEFT_BUTTON_UP), 0, 0, 0, 0);
        }

        /// <summary>
        /// Mouse event for middle click on a certain point
        /// </summary>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public static void MouseMiddleClick(int x, int y)
        {
            // Position the pointer on the needed point
            Cursor.Position = new System.Drawing.Point(x, y);
            // Send the 'Mouse down (middle button)' event
            mouse_event((int)(MouseEventFlags.MOUSE_MIDDLE_BUTTON_DOWN), 0, 0, 0, 0);
            // Send the 'Mouse up (middle button)' event
            mouse_event((int)(MouseEventFlags.MOUSE_MIDDLE_BUTTON_UP), 0, 0, 0, 0);
        }

        /// <summary>
        /// Mouse event for right click on a certain point
        /// </summary>
        /// <param name="x">X coordinate</param>
        /// <param name="y">Y coordinate</param>
        public static void MouseRightClick(int x, int y)
        {
            // Position the pointer on the needed point
            Cursor.Position = new System.Drawing.Point(x, y);
            // Send the 'Mouse down (right button)' event
            mouse_event((int)(MouseEventFlags.MOUSE_RIGHT_BUTTON_DOWN), 0, 0, 0, 0);
            // Send the 'Mouse up (right button)' event
            mouse_event((int)(MouseEventFlags.MOUSE_RIGHT_BUTTON_UP), 0, 0, 0, 0);
        }
    }
}
