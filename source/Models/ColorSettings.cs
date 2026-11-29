using System;
using System.Drawing;
using Newtonsoft.Json;

namespace ACE.RCON.Desktop.Models
{
    /// <summary>
    /// Color settings for console messages
    /// </summary>
    public class ColorSettings
    {
        // Console colors
        public Color ConsoleBackground { get; set; }
        public Color ConsoleText { get; set; }
        public Color InfoMessageColor { get; set; }
        public Color SuccessMessageColor { get; set; }
        public Color WarningMessageColor { get; set; }
        public Color ErrorMessageColor { get; set; }
        public Color DebugMessageColor { get; set; }
        public Color CommandColor { get; set; }
        public Color TimestampColor { get; set; }

        public ColorSettings()
        {
            // Default colors (ACE RCON style)
            ConsoleBackground = Color.Black;
            ConsoleText = Color.Lime;
            InfoMessageColor = Color.Cyan;
            SuccessMessageColor = Color.LimeGreen;
            WarningMessageColor = Color.Yellow;
            ErrorMessageColor = Color.Red;
            DebugMessageColor = Color.Gray;
            CommandColor = Color.White;
            TimestampColor = Color.DarkGray;
        }

        public ColorSettings Clone()
        {
            return new ColorSettings
            {
                ConsoleBackground = this.ConsoleBackground,
                ConsoleText = this.ConsoleText,
                InfoMessageColor = this.InfoMessageColor,
                SuccessMessageColor = this.SuccessMessageColor,
                WarningMessageColor = this.WarningMessageColor,
                ErrorMessageColor = this.ErrorMessageColor,
                DebugMessageColor = this.DebugMessageColor,
                CommandColor = this.CommandColor,
                TimestampColor = this.TimestampColor
            };
        }

        public void ApplyDefaults()
        {
            var defaults = new ColorSettings();
            ConsoleBackground = defaults.ConsoleBackground;
            ConsoleText = defaults.ConsoleText;
            InfoMessageColor = defaults.InfoMessageColor;
            SuccessMessageColor = defaults.SuccessMessageColor;
            WarningMessageColor = defaults.WarningMessageColor;
            ErrorMessageColor = defaults.ErrorMessageColor;
            DebugMessageColor = defaults.DebugMessageColor;
            CommandColor = defaults.CommandColor;
            TimestampColor = defaults.TimestampColor;
        }
    }
}
