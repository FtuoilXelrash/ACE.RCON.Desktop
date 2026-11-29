using System;
using System.Drawing;
using System.Windows.Forms;

namespace ACE.RCON.Desktop.Models
{
    /// <summary>
    /// Client-side preferences and settings
    /// </summary>
    public class ClientPreferences
    {
        public bool AutoScrollConsole { get; set; }
        public bool MinimizeToTray { get; set; }
        public bool ShowPlayerNotifications { get; set; }
        public bool PlaySoundNotifications { get; set; }
        public bool ConfirmExit { get; set; }

        // Window position and size
        public int WindowX { get; set; }
        public int WindowY { get; set; }
        public int WindowWidth { get; set; }
        public int WindowHeight { get; set; }
        public FormWindowState WindowState { get; set; }
        public bool RememberWindowPosition { get; set; }

        public ClientPreferences()
        {
            // Default values
            AutoScrollConsole = true;
            MinimizeToTray = false;
            ShowPlayerNotifications = true;
            PlaySoundNotifications = true;
            ConfirmExit = true;
            RememberWindowPosition = true;
            WindowState = FormWindowState.Normal;
            WindowX = -1;
            WindowY = -1;
            WindowWidth = 1200;
            WindowHeight = 800;
        }
    }
}
