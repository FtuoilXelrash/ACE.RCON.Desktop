using System;
using System.Drawing;
using System.Windows.Forms;
using ACE.RCON.Desktop.RCON;

namespace ACE.RCON.Desktop.Dialogs
{
    /// <summary>
    /// Mini RCON window for quick command access
    /// </summary>
    public partial class MiniRconWindow : Form
    {
        private AceRconClient rconClient;
        private const int MaxConsoleLines = 50;

        public MiniRconWindow(AceRconClient client)
        {
            InitializeComponent();

            rconClient = client;

            // Subscribe to RCON events
            if (rconClient != null)
            {
                rconClient.MessageReceived += RconClient_MessageReceived;
                rconClient.Disconnected += RconClient_Disconnected;
            }

            // Set always on top
            this.TopMost = true;

            // Set console colors
            txtMiniConsole.BackColor = Color.Black;
            txtMiniConsole.ForeColor = Color.Lime;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Unsubscribe from events
            if (rconClient != null)
            {
                rconClient.MessageReceived -= RconClient_MessageReceived;
                rconClient.Disconnected -= RconClient_Disconnected;
            }

            base.OnFormClosing(e);
        }

        private void RconClient_MessageReceived(object sender, RconMessageEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<object, RconMessageEventArgs>(RconClient_MessageReceived), sender, e);
                return;
            }

            if (!string.IsNullOrEmpty(e.Response?.Message))
            {
                AppendMiniLog(e.Response.Message);
            }
        }

        private void RconClient_Disconnected(object sender, string reason)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<object, string>(RconClient_Disconnected), sender, reason);
                return;
            }

            AppendMiniLog($"[DISCONNECTED] {reason}");
        }

        private void AppendMiniLog(string message)
        {
            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var fullMessage = $"[{timestamp}] {message}{Environment.NewLine}";

            txtMiniConsole.AppendText(fullMessage);

            // Limit console lines
            var lines = txtMiniConsole.Lines;
            if (lines.Length > MaxConsoleLines)
            {
                txtMiniConsole.Lines = new string[MaxConsoleLines];
                Array.Copy(lines, lines.Length - MaxConsoleLines, txtMiniConsole.Lines, 0, MaxConsoleLines);
            }

            txtMiniConsole.SelectionStart = txtMiniConsole.TextLength;
            txtMiniConsole.ScrollToCaret();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendCommand();
        }

        private async void txtCommand_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                await SendCommand();
            }
        }

        private async System.Threading.Tasks.Task SendCommand()
        {
            var command = txtCommand.Text.Trim();
            if (string.IsNullOrEmpty(command))
                return;

            if (rconClient == null || !rconClient.IsConnected)
            {
                AppendMiniLog("[ERROR] Not connected to server");
                return;
            }

            try
            {
                AppendMiniLog($"[CMD] {command}");
                var response = await rconClient.SendCommandAsync(command, System.Threading.CancellationToken.None);

                if (response != null && !string.IsNullOrEmpty(response.Message))
                {
                    AppendMiniLog(response.Message);
                }

                txtCommand.Clear();
            }
            catch (Exception ex)
            {
                AppendMiniLog($"[ERROR] {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMiniConsole.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
