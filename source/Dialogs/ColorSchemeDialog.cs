using System;
using System.Windows.Forms;
using ACE.RCON.Desktop.Models;

namespace ACE.RCON.Desktop.Dialogs
{
    public partial class ColorSchemeDialog : Form
    {
        public ColorScheme SelectedScheme { get; private set; }

        public ColorSchemeDialog()
        {
            InitializeComponent();
            LoadColorSchemes();
        }

        private void LoadColorSchemes()
        {
            var schemes = ColorScheme.GetPredefinedSchemes();
            listBoxSchemes.Items.Clear();

            foreach (var scheme in schemes)
            {
                listBoxSchemes.Items.Add(scheme);
            }

            listBoxSchemes.DisplayMember = "Name";

            if (listBoxSchemes.Items.Count > 0)
            {
                listBoxSchemes.SelectedIndex = 0;
            }
        }

        private void listBoxSchemes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxSchemes.SelectedItem is ColorScheme scheme)
            {
                UpdatePreview(scheme);
            }
        }

        private void UpdatePreview(ColorScheme scheme)
        {
            txtPreview.BackColor = scheme.Colors.ConsoleBackground;
            txtPreview.ForeColor = scheme.Colors.ConsoleText;

            txtPreview.Clear();
            txtPreview.AppendText("Preview of color scheme:\r\n\r\n");

            AppendColoredText($"[INFO] Info message example\r\n", scheme.Colors.InfoMessageColor);
            AppendColoredText($"[SUCCESS] Success message example\r\n", scheme.Colors.SuccessMessageColor);
            AppendColoredText($"[WARNING] Warning message example\r\n", scheme.Colors.WarningMessageColor);
            AppendColoredText($"[ERROR] Error message example\r\n", scheme.Colors.ErrorMessageColor);
            AppendColoredText($"[DEBUG] Debug message example\r\n", scheme.Colors.DebugMessageColor);
            AppendColoredText($"[CMD] Command message example\r\n", scheme.Colors.CommandColor);
            AppendColoredText($"[12:34:56] Timestamp example\r\n", scheme.Colors.TimestampColor);
        }

        private void AppendColoredText(string text, System.Drawing.Color color)
        {
            int start = txtPreview.TextLength;
            txtPreview.AppendText(text);
            txtPreview.Select(start, text.Length);
            txtPreview.SelectionColor = color;
            txtPreview.Select(txtPreview.TextLength, 0);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (listBoxSchemes.SelectedItem is ColorScheme scheme)
            {
                SelectedScheme = scheme;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Please select a color scheme.", "Selection Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
