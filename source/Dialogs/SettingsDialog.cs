using System;
using System.Drawing;
using System.Windows.Forms;
using ACE.RCON.Desktop.Models;

namespace ACE.RCON.Desktop.Dialogs
{
    /// <summary>
    /// Settings and preferences dialog
    /// </summary>
    public partial class SettingsDialog : Form
    {
        private ColorSettings colorSettings;
        private bool settingsChanged = false;

        public bool SettingsChanged => settingsChanged;
        public ColorSettings ColorSettings => colorSettings;

        public SettingsDialog(ColorSettings currentColorSettings)
        {
            InitializeComponent();

            // Clone the settings so we can cancel changes
            colorSettings = currentColorSettings.Clone();

            LoadSettings();
        }

        private void LoadSettings()
        {
            // Load color settings into color pickers
            btnConsoleBackground.BackColor = colorSettings.ConsoleBackground;
            btnConsoleText.BackColor = colorSettings.ConsoleText;
            btnInfoColor.BackColor = colorSettings.InfoMessageColor;
            btnSuccessColor.BackColor = colorSettings.SuccessMessageColor;
            btnWarningColor.BackColor = colorSettings.WarningMessageColor;
            btnErrorColor.BackColor = colorSettings.ErrorMessageColor;
            btnDebugColor.BackColor = colorSettings.DebugMessageColor;
            btnCommandColor.BackColor = colorSettings.CommandColor;
            btnTimestampColor.BackColor = colorSettings.TimestampColor;
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            using (var colorDialog = new ColorDialog())
            {
                colorDialog.Color = button.BackColor;
                colorDialog.FullOpen = true;

                if (colorDialog.ShowDialog() == DialogResult.OK)
                {
                    button.BackColor = colorDialog.Color;
                    settingsChanged = true;

                    // Update the color settings object
                    if (button == btnConsoleBackground)
                        colorSettings.ConsoleBackground = colorDialog.Color;
                    else if (button == btnConsoleText)
                        colorSettings.ConsoleText = colorDialog.Color;
                    else if (button == btnInfoColor)
                        colorSettings.InfoMessageColor = colorDialog.Color;
                    else if (button == btnSuccessColor)
                        colorSettings.SuccessMessageColor = colorDialog.Color;
                    else if (button == btnWarningColor)
                        colorSettings.WarningMessageColor = colorDialog.Color;
                    else if (button == btnErrorColor)
                        colorSettings.ErrorMessageColor = colorDialog.Color;
                    else if (button == btnDebugColor)
                        colorSettings.DebugMessageColor = colorDialog.Color;
                    else if (button == btnCommandColor)
                        colorSettings.CommandColor = colorDialog.Color;
                    else if (button == btnTimestampColor)
                        colorSettings.TimestampColor = colorDialog.Color;
                }
            }
        }

        private void btnResetColors_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Reset all colors to default values?",
                "Reset Colors",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                colorSettings.ApplyDefaults();
                LoadSettings();
                settingsChanged = true;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            // Apply button - saves settings but keeps dialog open
            settingsChanged = true;
        }
    }
}
