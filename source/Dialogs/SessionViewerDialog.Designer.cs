namespace ACE.RCON.Desktop.Dialogs
{
    partial class SessionViewerDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.listBoxSessions = new System.Windows.Forms.ListBox();
            this.panelSessionList = new System.Windows.Forms.Panel();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblSessions = new System.Windows.Forms.Label();
            this.txtSessionContent = new System.Windows.Forms.TextBox();
            this.panelSessionContent = new System.Windows.Forms.Panel();
            this.lblSessionInfo = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnExportSession = new System.Windows.Forms.Button();
            this.btnDeleteSession = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.panelSessionList.SuspendLayout();
            this.panelSessionContent.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            //
            // splitContainer
            //
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 0);
            this.splitContainer.Name = "splitContainer";
            //
            // splitContainer.Panel1
            //
            this.splitContainer.Panel1.Controls.Add(this.listBoxSessions);
            this.splitContainer.Panel1.Controls.Add(this.panelSessionList);
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.txtSessionContent);
            this.splitContainer.Panel2.Controls.Add(this.panelSessionContent);
            this.splitContainer.Size = new System.Drawing.Size(1000, 600);
            this.splitContainer.SplitterDistance = 300;
            this.splitContainer.TabIndex = 0;
            //
            // listBoxSessions
            //
            this.listBoxSessions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxSessions.FormattingEnabled = true;
            this.listBoxSessions.Location = new System.Drawing.Point(0, 70);
            this.listBoxSessions.Name = "listBoxSessions";
            this.listBoxSessions.Size = new System.Drawing.Size(300, 530);
            this.listBoxSessions.TabIndex = 0;
            this.listBoxSessions.SelectedIndexChanged += new System.EventHandler(this.listBoxSessions_SelectedIndexChanged);
            //
            // panelSessionList
            //
            this.panelSessionList.Controls.Add(this.btnRefresh);
            this.panelSessionList.Controls.Add(this.lblSessions);
            this.panelSessionList.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSessionList.Location = new System.Drawing.Point(0, 0);
            this.panelSessionList.Name = "panelSessionList";
            this.panelSessionList.Size = new System.Drawing.Size(300, 70);
            this.panelSessionList.TabIndex = 1;
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(10, 35);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 25);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh List";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // lblSessions
            //
            this.lblSessions.AutoSize = true;
            this.lblSessions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSessions.Location = new System.Drawing.Point(10, 10);
            this.lblSessions.Name = "lblSessions";
            this.lblSessions.Size = new System.Drawing.Size(107, 16);
            this.lblSessions.TabIndex = 0;
            this.lblSessions.Text = "Saved Sessions";
            //
            // txtSessionContent
            //
            this.txtSessionContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSessionContent.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtSessionContent.Location = new System.Drawing.Point(0, 50);
            this.txtSessionContent.Multiline = true;
            this.txtSessionContent.Name = "txtSessionContent";
            this.txtSessionContent.ReadOnly = true;
            this.txtSessionContent.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtSessionContent.Size = new System.Drawing.Size(696, 550);
            this.txtSessionContent.TabIndex = 0;
            this.txtSessionContent.WordWrap = false;
            //
            // panelSessionContent
            //
            this.panelSessionContent.Controls.Add(this.lblSessionInfo);
            this.panelSessionContent.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSessionContent.Location = new System.Drawing.Point(0, 0);
            this.panelSessionContent.Name = "panelSessionContent";
            this.panelSessionContent.Size = new System.Drawing.Size(696, 50);
            this.panelSessionContent.TabIndex = 1;
            //
            // lblSessionInfo
            //
            this.lblSessionInfo.AutoSize = true;
            this.lblSessionInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblSessionInfo.Location = new System.Drawing.Point(10, 15);
            this.lblSessionInfo.Name = "lblSessionInfo";
            this.lblSessionInfo.Size = new System.Drawing.Size(150, 15);
            this.lblSessionInfo.TabIndex = 0;
            this.lblSessionInfo.Text = "Select a session to view";
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.btnClose);
            this.panelButtons.Controls.Add(this.btnExportSession);
            this.panelButtons.Controls.Add(this.btnDeleteSession);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 600);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(1000, 50);
            this.panelButtons.TabIndex = 1;
            //
            // btnClose
            //
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(890, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            //
            // btnExportSession
            //
            this.btnExportSession.Enabled = false;
            this.btnExportSession.Location = new System.Drawing.Point(120, 10);
            this.btnExportSession.Name = "btnExportSession";
            this.btnExportSession.Size = new System.Drawing.Size(100, 30);
            this.btnExportSession.TabIndex = 1;
            this.btnExportSession.Text = "Export...";
            this.btnExportSession.UseVisualStyleBackColor = true;
            this.btnExportSession.Click += new System.EventHandler(this.btnExportSession_Click);
            //
            // btnDeleteSession
            //
            this.btnDeleteSession.Enabled = false;
            this.btnDeleteSession.Location = new System.Drawing.Point(10, 10);
            this.btnDeleteSession.Name = "btnDeleteSession";
            this.btnDeleteSession.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteSession.TabIndex = 0;
            this.btnDeleteSession.Text = "Delete";
            this.btnDeleteSession.UseVisualStyleBackColor = true;
            this.btnDeleteSession.Click += new System.EventHandler(this.btnDeleteSession_Click);
            //
            // SessionViewerDialog
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.panelButtons);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "SessionViewerDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Session History Viewer";
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            this.splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.panelSessionList.ResumeLayout(false);
            this.panelSessionList.PerformLayout();
            this.panelSessionContent.ResumeLayout(false);
            this.panelSessionContent.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.ListBox listBoxSessions;
        private System.Windows.Forms.Panel panelSessionList;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblSessions;
        private System.Windows.Forms.TextBox txtSessionContent;
        private System.Windows.Forms.Panel panelSessionContent;
        private System.Windows.Forms.Label lblSessionInfo;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnExportSession;
        private System.Windows.Forms.Button btnDeleteSession;
    }
}
