using System;
using System.Windows.Forms;
using ACE.RCON.Desktop.Utilities;

namespace ACE.RCON.Desktop.Dialogs
{
    public partial class SessionViewerDialog : Form
    {
        private SessionLogger sessionLogger;

        public SessionViewerDialog(SessionLogger logger)
        {
            sessionLogger = logger;
            InitializeComponent();
            LoadSessions();
        }

        private void LoadSessions()
        {
            listBoxSessions.Items.Clear();
            var sessions = sessionLogger.GetSavedSessions();

            foreach (var session in sessions)
            {
                listBoxSessions.Items.Add(session);
            }

            if (sessions.Count == 0)
            {
                txtSessionContent.Text = "No saved sessions found.\r\n\r\nSessions are automatically saved when you connect to a server.";
            }
        }

        private void listBoxSessions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxSessions.SelectedItem is SessionInfo session)
            {
                lblSessionInfo.Text = $"Server: {session.ServerAddress} | Started: {session.StartTime:yyyy-MM-dd HH:mm:ss} | Size: {session.FileSize / 1024} KB";
                txtSessionContent.Text = "Loading session...";
                txtSessionContent.Text = sessionLogger.LoadSession(session.FilePath);
                btnDeleteSession.Enabled = true;
                btnExportSession.Enabled = true;
            }
            else
            {
                lblSessionInfo.Text = "Select a session to view";
                txtSessionContent.Text = "";
                btnDeleteSession.Enabled = false;
                btnExportSession.Enabled = false;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSessions();
        }

        private void btnDeleteSession_Click(object sender, EventArgs e)
        {
            if (listBoxSessions.SelectedItem is SessionInfo session)
            {
                var result = MessageBox.Show(
                    $"Delete session from {session.StartTime:yyyy-MM-dd HH:mm:ss}?\r\n\r\nServer: {session.ServerAddress}\r\n\r\nThis cannot be undone.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (sessionLogger.DeleteSession(session.FilePath))
                    {
                        MessageBox.Show("Session deleted successfully.", "Session Deleted",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSessions();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete session. Check logs for details.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnExportSession_Click(object sender, EventArgs e)
        {
            if (listBoxSessions.SelectedItem is SessionInfo session)
            {
                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "Log Files (*.log)|*.log|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                    dialog.DefaultExt = "log";
                    dialog.FileName = $"Session_{session.ServerAddress}_{session.StartTime:yyyyMMdd_HHmmss}.log";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            System.IO.File.Copy(session.FilePath, dialog.FileName, true);
                            MessageBox.Show($"Session exported successfully!\r\n\r\n{dialog.FileName}",
                                "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error exporting session: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
