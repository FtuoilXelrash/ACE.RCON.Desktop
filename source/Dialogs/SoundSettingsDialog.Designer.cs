namespace ACE.RCON.Desktop.Dialogs
{
    partial class SoundSettingsDialog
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
            this.grpSoundSettings = new System.Windows.Forms.GroupBox();
            this.lblVolumeValue = new System.Windows.Forms.Label();
            this.lblVolume = new System.Windows.Forms.Label();
            this.trackBarVolume = new System.Windows.Forms.TrackBar();
            this.chkEnableSounds = new System.Windows.Forms.CheckBox();
            this.grpTestSounds = new System.Windows.Forms.GroupBox();
            this.btnTestWarning = new System.Windows.Forms.Button();
            this.btnTestError = new System.Windows.Forms.Button();
            this.btnTestNotification = new System.Windows.Forms.Button();
            this.btnTestDisconnect = new System.Windows.Forms.Button();
            this.btnTestConnect = new System.Windows.Forms.Button();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.grpSoundSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarVolume)).BeginInit();
            this.grpTestSounds.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            //
            // grpSoundSettings
            //
            this.grpSoundSettings.Controls.Add(this.lblVolumeValue);
            this.grpSoundSettings.Controls.Add(this.lblVolume);
            this.grpSoundSettings.Controls.Add(this.trackBarVolume);
            this.grpSoundSettings.Controls.Add(this.chkEnableSounds);
            this.grpSoundSettings.Location = new System.Drawing.Point(12, 12);
            this.grpSoundSettings.Name = "grpSoundSettings";
            this.grpSoundSettings.Size = new System.Drawing.Size(360, 120);
            this.grpSoundSettings.TabIndex = 0;
            this.grpSoundSettings.TabStop = false;
            this.grpSoundSettings.Text = "Sound Settings";
            //
            // lblVolumeValue
            //
            this.lblVolumeValue.AutoSize = true;
            this.lblVolumeValue.Location = new System.Drawing.Point(310, 55);
            this.lblVolumeValue.Name = "lblVolumeValue";
            this.lblVolumeValue.Size = new System.Drawing.Size(33, 13);
            this.lblVolumeValue.TabIndex = 3;
            this.lblVolumeValue.Text = "100%";
            //
            // lblVolume
            //
            this.lblVolume.AutoSize = true;
            this.lblVolume.Location = new System.Drawing.Point(15, 55);
            this.lblVolume.Name = "lblVolume";
            this.lblVolume.Size = new System.Drawing.Size(45, 13);
            this.lblVolume.TabIndex = 2;
            this.lblVolume.Text = "Volume:";
            //
            // trackBarVolume
            //
            this.trackBarVolume.Location = new System.Drawing.Point(70, 50);
            this.trackBarVolume.Maximum = 100;
            this.trackBarVolume.Name = "trackBarVolume";
            this.trackBarVolume.Size = new System.Drawing.Size(230, 45);
            this.trackBarVolume.TabIndex = 1;
            this.trackBarVolume.TickFrequency = 10;
            this.trackBarVolume.Value = 100;
            this.trackBarVolume.Scroll += new System.EventHandler(this.trackBarVolume_Scroll);
            //
            // chkEnableSounds
            //
            this.chkEnableSounds.AutoSize = true;
            this.chkEnableSounds.Checked = true;
            this.chkEnableSounds.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEnableSounds.Location = new System.Drawing.Point(15, 25);
            this.chkEnableSounds.Name = "chkEnableSounds";
            this.chkEnableSounds.Size = new System.Drawing.Size(133, 17);
            this.chkEnableSounds.TabIndex = 0;
            this.chkEnableSounds.Text = "Enable Sound Notifications";
            this.chkEnableSounds.UseVisualStyleBackColor = true;
            this.chkEnableSounds.CheckedChanged += new System.EventHandler(this.chkEnableSounds_CheckedChanged);
            //
            // grpTestSounds
            //
            this.grpTestSounds.Controls.Add(this.btnTestWarning);
            this.grpTestSounds.Controls.Add(this.btnTestError);
            this.grpTestSounds.Controls.Add(this.btnTestNotification);
            this.grpTestSounds.Controls.Add(this.btnTestDisconnect);
            this.grpTestSounds.Controls.Add(this.btnTestConnect);
            this.grpTestSounds.Location = new System.Drawing.Point(12, 138);
            this.grpTestSounds.Name = "grpTestSounds";
            this.grpTestSounds.Size = new System.Drawing.Size(360, 120);
            this.grpTestSounds.TabIndex = 1;
            this.grpTestSounds.TabStop = false;
            this.grpTestSounds.Text = "Test Sounds";
            //
            // btnTestWarning
            //
            this.btnTestWarning.Location = new System.Drawing.Point(190, 65);
            this.btnTestWarning.Name = "btnTestWarning";
            this.btnTestWarning.Size = new System.Drawing.Size(150, 30);
            this.btnTestWarning.TabIndex = 4;
            this.btnTestWarning.Text = "Test Warning";
            this.btnTestWarning.UseVisualStyleBackColor = true;
            this.btnTestWarning.Click += new System.EventHandler(this.btnTestWarning_Click);
            //
            // btnTestError
            //
            this.btnTestError.Location = new System.Drawing.Point(20, 65);
            this.btnTestError.Name = "btnTestError";
            this.btnTestError.Size = new System.Drawing.Size(150, 30);
            this.btnTestError.TabIndex = 3;
            this.btnTestError.Text = "Test Error";
            this.btnTestError.UseVisualStyleBackColor = true;
            this.btnTestError.Click += new System.EventHandler(this.btnTestError_Click);
            //
            // btnTestNotification
            //
            this.btnTestNotification.Location = new System.Drawing.Point(190, 25);
            this.btnTestNotification.Name = "btnTestNotification";
            this.btnTestNotification.Size = new System.Drawing.Size(150, 30);
            this.btnTestNotification.TabIndex = 2;
            this.btnTestNotification.Text = "Test Notification";
            this.btnTestNotification.UseVisualStyleBackColor = true;
            this.btnTestNotification.Click += new System.EventHandler(this.btnTestNotification_Click);
            //
            // btnTestDisconnect
            //
            this.btnTestDisconnect.Location = new System.Drawing.Point(105, 25);
            this.btnTestDisconnect.Name = "btnTestDisconnect";
            this.btnTestDisconnect.Size = new System.Drawing.Size(70, 30);
            this.btnTestDisconnect.TabIndex = 1;
            this.btnTestDisconnect.Text = "Disconnect";
            this.btnTestDisconnect.UseVisualStyleBackColor = true;
            this.btnTestDisconnect.Click += new System.EventHandler(this.btnTestDisconnect_Click);
            //
            // btnTestConnect
            //
            this.btnTestConnect.Location = new System.Drawing.Point(20, 25);
            this.btnTestConnect.Name = "btnTestConnect";
            this.btnTestConnect.Size = new System.Drawing.Size(70, 30);
            this.btnTestConnect.TabIndex = 0;
            this.btnTestConnect.Text = "Connect";
            this.btnTestConnect.UseVisualStyleBackColor = true;
            this.btnTestConnect.Click += new System.EventHandler(this.btnTestConnect_Click);
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Controls.Add(this.btnApply);
            this.panelButtons.Controls.Add(this.btnOK);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 270);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(384, 50);
            this.panelButtons.TabIndex = 2;
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(282, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnApply
            //
            this.btnApply.Location = new System.Drawing.Point(186, 10);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 30);
            this.btnApply.TabIndex = 1;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            //
            // btnOK
            //
            this.btnOK.Location = new System.Drawing.Point(90, 10);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(90, 30);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // SoundSettingsDialog
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 320);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.grpTestSounds);
            this.Controls.Add(this.grpSoundSettings);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SoundSettingsDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sound Settings";
            this.grpSoundSettings.ResumeLayout(false);
            this.grpSoundSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarVolume)).EndInit();
            this.grpTestSounds.ResumeLayout(false);
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpSoundSettings;
        private System.Windows.Forms.CheckBox chkEnableSounds;
        private System.Windows.Forms.TrackBar trackBarVolume;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.Label lblVolumeValue;
        private System.Windows.Forms.GroupBox grpTestSounds;
        private System.Windows.Forms.Button btnTestConnect;
        private System.Windows.Forms.Button btnTestDisconnect;
        private System.Windows.Forms.Button btnTestNotification;
        private System.Windows.Forms.Button btnTestError;
        private System.Windows.Forms.Button btnTestWarning;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnCancel;
    }
}
