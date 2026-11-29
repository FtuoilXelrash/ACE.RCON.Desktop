namespace ACE.RCON.Desktop.Dialogs
{
    partial class SettingsDialog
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabColors = new System.Windows.Forms.TabPage();
            this.groupConsoleColors = new System.Windows.Forms.GroupBox();
            this.btnTimestampColor = new System.Windows.Forms.Button();
            this.lblTimestampColor = new System.Windows.Forms.Label();
            this.btnCommandColor = new System.Windows.Forms.Button();
            this.lblCommandColor = new System.Windows.Forms.Label();
            this.btnDebugColor = new System.Windows.Forms.Button();
            this.lblDebugColor = new System.Windows.Forms.Label();
            this.btnErrorColor = new System.Windows.Forms.Button();
            this.lblErrorColor = new System.Windows.Forms.Label();
            this.btnWarningColor = new System.Windows.Forms.Button();
            this.lblWarningColor = new System.Windows.Forms.Label();
            this.btnSuccessColor = new System.Windows.Forms.Button();
            this.lblSuccessColor = new System.Windows.Forms.Label();
            this.btnInfoColor = new System.Windows.Forms.Button();
            this.lblInfoColor = new System.Windows.Forms.Label();
            this.btnConsoleText = new System.Windows.Forms.Button();
            this.lblConsoleText = new System.Windows.Forms.Label();
            this.btnConsoleBackground = new System.Windows.Forms.Button();
            this.lblConsoleBackground = new System.Windows.Forms.Label();
            this.btnResetColors = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabColors.SuspendLayout();
            this.groupConsoleColors.SuspendLayout();
            this.SuspendLayout();
            //
            // tabControl
            //
            this.tabControl.Controls.Add(this.tabColors);
            this.tabControl.Location = new System.Drawing.Point(12, 12);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(560, 438);
            this.tabControl.TabIndex = 0;
            //
            // tabColors
            //
            this.tabColors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.tabColors.Controls.Add(this.btnResetColors);
            this.tabColors.Controls.Add(this.groupConsoleColors);
            this.tabColors.Location = new System.Drawing.Point(4, 24);
            this.tabColors.Name = "tabColors";
            this.tabColors.Padding = new System.Windows.Forms.Padding(3);
            this.tabColors.Size = new System.Drawing.Size(552, 410);
            this.tabColors.TabIndex = 0;
            this.tabColors.Text = "Colors";
            //
            // groupConsoleColors
            //
            this.groupConsoleColors.Controls.Add(this.btnTimestampColor);
            this.groupConsoleColors.Controls.Add(this.lblTimestampColor);
            this.groupConsoleColors.Controls.Add(this.btnCommandColor);
            this.groupConsoleColors.Controls.Add(this.lblCommandColor);
            this.groupConsoleColors.Controls.Add(this.btnDebugColor);
            this.groupConsoleColors.Controls.Add(this.lblDebugColor);
            this.groupConsoleColors.Controls.Add(this.btnErrorColor);
            this.groupConsoleColors.Controls.Add(this.lblErrorColor);
            this.groupConsoleColors.Controls.Add(this.btnWarningColor);
            this.groupConsoleColors.Controls.Add(this.lblWarningColor);
            this.groupConsoleColors.Controls.Add(this.btnSuccessColor);
            this.groupConsoleColors.Controls.Add(this.lblSuccessColor);
            this.groupConsoleColors.Controls.Add(this.btnInfoColor);
            this.groupConsoleColors.Controls.Add(this.lblInfoColor);
            this.groupConsoleColors.Controls.Add(this.btnConsoleText);
            this.groupConsoleColors.Controls.Add(this.lblConsoleText);
            this.groupConsoleColors.Controls.Add(this.btnConsoleBackground);
            this.groupConsoleColors.Controls.Add(this.lblConsoleBackground);
            this.groupConsoleColors.ForeColor = System.Drawing.Color.White;
            this.groupConsoleColors.Location = new System.Drawing.Point(15, 15);
            this.groupConsoleColors.Name = "groupConsoleColors";
            this.groupConsoleColors.Size = new System.Drawing.Size(520, 340);
            this.groupConsoleColors.TabIndex = 0;
            this.groupConsoleColors.TabStop = false;
            this.groupConsoleColors.Text = "Console Colors";
            //
            // btnTimestampColor
            //
            this.btnTimestampColor.BackColor = System.Drawing.Color.DarkGray;
            this.btnTimestampColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimestampColor.Location = new System.Drawing.Point(380, 295);
            this.btnTimestampColor.Name = "btnTimestampColor";
            this.btnTimestampColor.Size = new System.Drawing.Size(120, 25);
            this.btnTimestampColor.TabIndex = 17;
            this.btnTimestampColor.UseVisualStyleBackColor = false;
            this.btnTimestampColor.Click += new System.EventHandler(this.ColorButton_Click);
            //
            // lblTimestampColor
            //
            this.lblTimestampColor.AutoSize = true;
            this.lblTimestampColor.ForeColor = System.Drawing.Color.White;
            this.lblTimestampColor.Location = new System.Drawing.Point(270, 299);
            this.lblTimestampColor.Name = "lblTimestampColor";
            this.lblTimestampColor.Size = new System.Drawing.Size(97, 15);
            this.lblTimestampColor.TabIndex = 16;
            this.lblTimestampColor.Text = "Timestamp Color:";
            //
            // btnCommandColor
            //
            this.btnCommandColor.BackColor = System.Drawing.Color.White;
            this.btnCommandColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCommandColor.Location = new System.Drawing.Point(380, 260);
            this.btnCommandColor.Name = "btnCommandColor";
            this.btnCommandColor.Size = new System.Drawing.Size(120, 25);
            this.btnCommandColor.TabIndex = 15;
            this.btnCommandColor.UseVisualStyleBackColor = false;
            this.btnCommandColor.Click += new System.EventHandler(this.ColorButton_Click);
            //
            // lblCommandColor
            //
            this.lblCommandColor.AutoSize = true;
            this.lblCommandColor.ForeColor = System.Drawing.Color.White;
            this.lblCommandColor.Location = new System.Drawing.Point(270, 264);
            this.lblCommandColor.Name = "lblCommandColor";
            this.lblCommandColor.Size = new System.Drawing.Size(98, 15);
            this.lblCommandColor.TabIndex = 14;
            this.lblCommandColor.Text = "Command Color:";
            //
            // btnDebugColor
            //
            this.btnDebugColor.BackColor = System.Drawing.Color.Gray;
            this.btnDebugColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDebugColor.Location = new System.Drawing.Point(380, 225);
            this.btnDebugColor.Name = "btnDebugColor";
            this.btnDebugColor.Size = new System.Drawing.Size(120, 25);
            this.btnDebugColor.TabIndex = 13;
            this.btnDebugColor.UseVisualStyleBackColor = false;
            this.btnDebugColor.Click += new System.EventHandler(this.ColorButton_Click);
            //
            // lblDebugColor
            //
            this.lblDebugColor.AutoSize = true;
            this.lblDebugColor.ForeColor = System.Drawing.Color.White;
            this.lblDebugColor.Location = new System.Drawing.Point(270, 229);
            this.lblDebugColor.Name = "lblDebugColor";
            this.lblDebugColor.Size = new System.Drawing.Size(74, 15);
            this.lblDebugColor.TabIndex = 12;
            this.lblDebugColor.Text = "Debug Color:";
            //
            // btnErrorColor
            //
            this.btnErrorColor.BackColor = System.Drawing.Color.Red;
            this.btnErrorColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnErrorColor.Location = new System.Drawing.Point(380, 190);
            this.btnErrorColor.Name = "btnErrorColor";
            this.btnErrorColor.Size = new System.Drawing.Size(120, 25);
            this.btnErrorColor.TabIndex = 11;
            this.btnErrorColor.UseVisualStyleBackColor = false;
            this.btnErrorColor.Click += new System.EventHandler(this.ColorButton_Click);
            //
            // lblErrorColor
            //
            this.lblErrorColor.AutoSize = true;
            this.lblErrorColor.ForeColor = System.Drawing.Color.White;
            this.lblErrorColor.Location = new System.Drawing.Point(270, 194);
            this.lblErrorColor.Name = "lblErrorColor";
            this.lblErrorColor.Size = new System.Drawing.Size(67, 15);
            this.lblErrorColor.TabIndex = 10;
            this.lblErrorColor.Text = "Error Color:";
            //
            // btnWarningColor
            //
            this.btnWarningColor.BackColor = System.Drawing.Color.Yellow;
            this.btnWarningColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWarningColor.Location = new System.Drawing.Point(380, 155);
            this.btnWarningColor.Name = "btnWarningColor";
            this.btnWarningColor.Size = new System.Drawing.Size(120, 25);
            this.btnWarningColor.TabIndex = 9;
            this.btnWarningColor.UseVisualStyleBackColor = false;
            this.btnWarningColor.Click += new System.EventHandler(this.ColorButton_Click);
            //
            // lblWarningColor
            //
            this.lblWarningColor.AutoSize = true;
            this.lblWarningColor.ForeColor = System.Drawing.Color.White;
            this.lblWarningColor.Location = new System.Drawing.Point(270, 159);
            this.lblWarningColor.Name = "lblWarningColor";
            this.lblWarningColor.Size = new System.Drawing.Size(87, 15);
            this.lblWarningColor.TabIndex = 8;
            this.lblWarningColor.Text = "Warning Color:";
            //
            // btnSuccessColor
            //
            this.btnSuccessColor.BackColor = System.Drawing.Color.LimeGreen;
            this.btnSuccessColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuccessColor.Location = new System.Drawing.Point(380, 120);
            this.btnSuccessColor.Name = "btnSuccessColor";
            this.btnSuccessColor.Size = new System.Drawing.Size(120, 25);
            this.btnSuccessColor.TabIndex = 7;
            this.btnSuccessColor.UseVisualStyleBackColor = false;
            this.btnSuccessColor.Click += new System.EventHandler(this.ColorButton_Click);
            //
            // lblSuccessColor
            //
            this.lblSuccessColor.AutoSize = true;
            this.lblSuccessColor.ForeColor = System.Drawing.Color.White;
            this.lblSuccessColor.Location = new System.Drawing.Point(270, 124);
            this.lblSuccessColor.Name = "lblSuccessColor";
            this.lblSuccessColor.Size = new System.Drawing.Size(81, 15);
            this.lblSuccessColor.TabIndex = 6;
            this.lblSuccessColor.Text = "Success Color:";
            //
            // btnInfoColor
            //
            this.btnInfoColor.BackColor = System.Drawing.Color.Cyan;
            this.btnInfoColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInfoColor.Location = new System.Drawing.Point(380, 85);
            this.btnInfoColor.Name = "btnInfoColor";
            this.btnInfoColor.Size = new System.Drawing.Size(120, 25);
            this.btnInfoColor.TabIndex = 5;
            this.btnInfoColor.UseVisualStyleBackColor = false;
            this.btnInfoColor.Click += new System.EventHandler(this.ColorButton_Click);
            //
            // lblInfoColor
            //
            this.lblInfoColor.AutoSize = true;
            this.lblInfoColor.ForeColor = System.Drawing.Color.White;
            this.lblInfoColor.Location = new System.Drawing.Point(270, 89);
            this.lblInfoColor.Name = "lblInfoColor";
            this.lblInfoColor.Size = new System.Drawing.Size(62, 15);
            this.lblInfoColor.TabIndex = 4;
            this.lblInfoColor.Text = "Info Color:";
            //
            // btnConsoleText
            //
            this.btnConsoleText.BackColor = System.Drawing.Color.Lime;
            this.btnConsoleText.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsoleText.Location = new System.Drawing.Point(170, 50);
            this.btnConsoleText.Name = "btnConsoleText";
            this.btnConsoleText.Size = new System.Drawing.Size(120, 25);
            this.btnConsoleText.TabIndex = 3;
            this.btnConsoleText.UseVisualStyleBackColor = false;
            this.btnConsoleText.Click += new System.EventHandler(this.ColorButton_Click);
            //
            // lblConsoleText
            //
            this.lblConsoleText.AutoSize = true;
            this.lblConsoleText.ForeColor = System.Drawing.Color.White;
            this.lblConsoleText.Location = new System.Drawing.Point(20, 54);
            this.lblConsoleText.Name = "lblConsoleText";
            this.lblConsoleText.Size = new System.Drawing.Size(127, 15);
            this.lblConsoleText.TabIndex = 2;
            this.lblConsoleText.Text = "Console Text/Forecolor:";
            //
            // btnConsoleBackground
            //
            this.btnConsoleBackground.BackColor = System.Drawing.Color.Black;
            this.btnConsoleBackground.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsoleBackground.Location = new System.Drawing.Point(170, 15);
            this.btnConsoleBackground.Name = "btnConsoleBackground";
            this.btnConsoleBackground.Size = new System.Drawing.Size(120, 25);
            this.btnConsoleBackground.TabIndex = 1;
            this.btnConsoleBackground.UseVisualStyleBackColor = false;
            this.btnConsoleBackground.Click += new System.EventHandler(this.ColorButton_Click);
            //
            // lblConsoleBackground
            //
            this.lblConsoleBackground.AutoSize = true;
            this.lblConsoleBackground.ForeColor = System.Drawing.Color.White;
            this.lblConsoleBackground.Location = new System.Drawing.Point(20, 19);
            this.lblConsoleBackground.Name = "lblConsoleBackground";
            this.lblConsoleBackground.Size = new System.Drawing.Size(126, 15);
            this.lblConsoleBackground.TabIndex = 0;
            this.lblConsoleBackground.Text = "Console Background:";
            //
            // btnResetColors
            //
            this.btnResetColors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(62)))), ((int)(((byte)(66)))));
            this.btnResetColors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetColors.ForeColor = System.Drawing.Color.White;
            this.btnResetColors.Location = new System.Drawing.Point(15, 370);
            this.btnResetColors.Name = "btnResetColors";
            this.btnResetColors.Size = new System.Drawing.Size(120, 30);
            this.btnResetColors.TabIndex = 1;
            this.btnResetColors.Text = "Reset to Defaults";
            this.btnResetColors.UseVisualStyleBackColor = false;
            this.btnResetColors.Click += new System.EventHandler(this.btnResetColors_Click);
            //
            // btnOK
            //
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(62)))), ((int)(((byte)(66)))));
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(260, 460);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(90, 30);
            this.btnOK.TabIndex = 1;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // btnCancel
            //
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(62)))), ((int)(((byte)(66)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(360, 460);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnApply
            //
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(62)))), ((int)(((byte)(66)))));
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Location = new System.Drawing.Point(460, 460);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 30);
            this.btnApply.TabIndex = 3;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            //
            // SettingsDialog
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(584, 501);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.tabControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.tabControl.ResumeLayout(false);
            this.tabColors.ResumeLayout(false);
            this.groupConsoleColors.ResumeLayout(false);
            this.groupConsoleColors.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabColors;
        private System.Windows.Forms.GroupBox groupConsoleColors;
        private System.Windows.Forms.Label lblConsoleBackground;
        private System.Windows.Forms.Button btnConsoleBackground;
        private System.Windows.Forms.Button btnConsoleText;
        private System.Windows.Forms.Label lblConsoleText;
        private System.Windows.Forms.Button btnInfoColor;
        private System.Windows.Forms.Label lblInfoColor;
        private System.Windows.Forms.Button btnSuccessColor;
        private System.Windows.Forms.Label lblSuccessColor;
        private System.Windows.Forms.Button btnWarningColor;
        private System.Windows.Forms.Label lblWarningColor;
        private System.Windows.Forms.Button btnErrorColor;
        private System.Windows.Forms.Label lblErrorColor;
        private System.Windows.Forms.Button btnDebugColor;
        private System.Windows.Forms.Label lblDebugColor;
        private System.Windows.Forms.Button btnCommandColor;
        private System.Windows.Forms.Label lblCommandColor;
        private System.Windows.Forms.Button btnTimestampColor;
        private System.Windows.Forms.Label lblTimestampColor;
        private System.Windows.Forms.Button btnResetColors;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnApply;
    }
}
