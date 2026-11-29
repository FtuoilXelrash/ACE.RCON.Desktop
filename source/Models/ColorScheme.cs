using System;
using System.Collections.Generic;
using System.Drawing;

namespace ACE.RCON.Desktop.Models
{
    /// <summary>
    /// Predefined color schemes for the console
    /// </summary>
    public class ColorScheme
    {
        public string Name { get; set; }
        public ColorSettings Colors { get; set; }

        public static List<ColorScheme> GetPredefinedSchemes()
        {
            return new List<ColorScheme>
            {
                new ColorScheme
                {
                    Name = "Default (Dark)",
                    Colors = new ColorSettings
                    {
                        ConsoleBackground = Color.Black,
                        ConsoleText = Color.White,
                        InfoMessageColor = Color.Cyan,
                        SuccessMessageColor = Color.LimeGreen,
                        WarningMessageColor = Color.Yellow,
                        ErrorMessageColor = Color.Red,
                        DebugMessageColor = Color.Gray,
                        CommandColor = Color.DeepSkyBlue,
                        TimestampColor = Color.DarkGray
                    }
                },
                new ColorScheme
                {
                    Name = "Light",
                    Colors = new ColorSettings
                    {
                        ConsoleBackground = Color.White,
                        ConsoleText = Color.Black,
                        InfoMessageColor = Color.DarkBlue,
                        SuccessMessageColor = Color.DarkGreen,
                        WarningMessageColor = Color.DarkOrange,
                        ErrorMessageColor = Color.DarkRed,
                        DebugMessageColor = Color.DarkGray,
                        CommandColor = Color.MediumBlue,
                        TimestampColor = Color.Gray
                    }
                },
                new ColorScheme
                {
                    Name = "Matrix",
                    Colors = new ColorSettings
                    {
                        ConsoleBackground = Color.Black,
                        ConsoleText = Color.FromArgb(0, 255, 0),
                        InfoMessageColor = Color.FromArgb(0, 200, 0),
                        SuccessMessageColor = Color.FromArgb(0, 255, 100),
                        WarningMessageColor = Color.FromArgb(200, 255, 0),
                        ErrorMessageColor = Color.FromArgb(255, 100, 0),
                        DebugMessageColor = Color.FromArgb(0, 150, 0),
                        CommandColor = Color.FromArgb(100, 255, 100),
                        TimestampColor = Color.FromArgb(0, 150, 0)
                    }
                },
                new ColorScheme
                {
                    Name = "Monokai",
                    Colors = new ColorSettings
                    {
                        ConsoleBackground = Color.FromArgb(39, 40, 34),
                        ConsoleText = Color.FromArgb(248, 248, 242),
                        InfoMessageColor = Color.FromArgb(102, 217, 239),
                        SuccessMessageColor = Color.FromArgb(166, 226, 46),
                        WarningMessageColor = Color.FromArgb(230, 219, 116),
                        ErrorMessageColor = Color.FromArgb(249, 38, 114),
                        DebugMessageColor = Color.FromArgb(117, 113, 94),
                        CommandColor = Color.FromArgb(174, 129, 255),
                        TimestampColor = Color.FromArgb(117, 113, 94)
                    }
                },
                new ColorScheme
                {
                    Name = "Solarized Dark",
                    Colors = new ColorSettings
                    {
                        ConsoleBackground = Color.FromArgb(0, 43, 54),
                        ConsoleText = Color.FromArgb(131, 148, 150),
                        InfoMessageColor = Color.FromArgb(38, 139, 210),
                        SuccessMessageColor = Color.FromArgb(133, 153, 0),
                        WarningMessageColor = Color.FromArgb(181, 137, 0),
                        ErrorMessageColor = Color.FromArgb(220, 50, 47),
                        DebugMessageColor = Color.FromArgb(88, 110, 117),
                        CommandColor = Color.FromArgb(108, 113, 196),
                        TimestampColor = Color.FromArgb(88, 110, 117)
                    }
                },
                new ColorScheme
                {
                    Name = "Dracula",
                    Colors = new ColorSettings
                    {
                        ConsoleBackground = Color.FromArgb(40, 42, 54),
                        ConsoleText = Color.FromArgb(248, 248, 242),
                        InfoMessageColor = Color.FromArgb(139, 233, 253),
                        SuccessMessageColor = Color.FromArgb(80, 250, 123),
                        WarningMessageColor = Color.FromArgb(241, 250, 140),
                        ErrorMessageColor = Color.FromArgb(255, 85, 85),
                        DebugMessageColor = Color.FromArgb(98, 114, 164),
                        CommandColor = Color.FromArgb(189, 147, 249),
                        TimestampColor = Color.FromArgb(98, 114, 164)
                    }
                }
            };
        }

        public static ColorScheme FindByName(string name)
        {
            var schemes = GetPredefinedSchemes();
            return schemes.Find(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
