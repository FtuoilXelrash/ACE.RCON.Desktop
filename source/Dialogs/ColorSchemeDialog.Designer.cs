namespace ACE.RCON.Desktop.Dialogs
{
    partial class ColorSchemeDialog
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
            this.listBoxSchemes = new System.Windows.Forms.ListBox();
            this.panelSchemeList = new System.Windows.Forms.Panel();
            this.lblSchemes = new System.Windows.Forms.Label();
            this.txtPreview = new System.Windows.Forms.RichTextBox();
            this.panelPreview = new System.Windows.Forms.Panel();
            this.lblPreview = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.panelSchemeList.SuspendLayout();
            this.panelPreview.SuspendLayout();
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
            this.splitContainer.Panel1.Controls.Add(this.listBoxSchemes);
            this.splitContainer.Panel1.Controls.Add(this.panelSchemeList);
            //
            // splitContainer.Panel2
            //
            this.splitContainer.Panel2.Controls.Add(this.txtPreview);
            this.splitContainer.Panel2.Controls.Add(this.panelPreview);
            this.splitContainer.Size = new System.Drawing.Size(700, 400);
            this.splitContainer.SplitterDistance = 250;
            this.splitContainer.TabIndex = 0;
            //
            // listBoxSchemes
            //
            this.listBoxSchemes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxSchemes.FormattingEnabled = true;
            this.listBoxSchemes.Location = new System.Drawing.Point(0, 40);
            this.listBoxSchemes.Name = "listBoxSchemes";
            this.listBoxSchemes.Size = new System.Drawing.Size(250, 360);
            this.listBoxSchemes.TabIndex = 0;
            this.listBoxSchemes.SelectedIndexChanged += new System.EventHandler(this.listBoxSchemes_SelectedIndexChanged);
            //
            // panelSchemeList
            //
            this.panelSchemeList.Controls.Add(this.lblSchemes);
            this.panelSchemeList.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSchemeList.Location = new System.Drawing.Point(0, 0);
            this.panelSchemeList.Name = "panelSchemeList";
            this.panelSchemeList.Size = new System.Drawing.Size(250, 40);
            this.panelSchemeList.TabIndex = 1;
            //
            // lblSchemes
            //
            this.lblSchemes.AutoSize = true;
            this.lblSchemes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSchemes.Location = new System.Drawing.Point(10, 12);
            this.lblSchemes.Name = "lblSchemes";
            this.lblSchemes.Size = new System.Drawing.Size(108, 16);
            this.lblSchemes.TabIndex = 0;
            this.lblSchemes.Text = "Color Schemes";
            //
            // txtPreview
            //
            this.txtPreview.BackColor = System.Drawing.Color.Black;
            this.txtPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPreview.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtPreview.ForeColor = System.Drawing.Color.White;
            this.txtPreview.Location = new System.Drawing.Point(0, 40);
            this.txtPreview.Name = "txtPreview";
            this.txtPreview.ReadOnly = true;
            this.txtPreview.Size = new System.Drawing.Size(446, 360);
            this.txtPreview.TabIndex = 0;
            this.txtPreview.Text = "";
            //
            // panelPreview
            //
            this.panelPreview.Controls.Add(this.lblPreview);
            this.panelPreview.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelPreview.Location = new System.Drawing.Point(0, 0);
            this.panelPreview.Name = "panelPreview";
            this.panelPreview.Size = new System.Drawing.Size(446, 40);
            this.panelPreview.TabIndex = 1;
            //
            // lblPreview
            //
            this.lblPreview.AutoSize = true;
            this.lblPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPreview.Location = new System.Drawing.Point(10, 12);
            this.lblPreview.Name = "lblPreview";
            this.lblPreview.Size = new System.Drawing.Size(64, 16);
            this.lblPreview.TabIndex = 0;
            this.lblPreview.Text = "Preview";
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.btnCancel);
            this.panelButtons.Controls.Add(this.btnOK);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 400);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(700, 50);
            this.panelButtons.TabIndex = 1;
            //
            // btnCancel
            //
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Location = new System.Drawing.Point(590, 10);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnOK
            //
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Location = new System.Drawing.Point(480, 10);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(100, 30);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "Apply";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // ColorSchemeDialog
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 450);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.panelButtons);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "ColorSchemeDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Select Color Scheme";
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.panelSchemeList.ResumeLayout(false);
            this.panelSchemeList.PerformLayout();
            this.panelPreview.ResumeLayout(false);
            this.panelPreview.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.ListBox listBoxSchemes;
        private System.Windows.Forms.Panel panelSchemeList;
        private System.Windows.Forms.Label lblSchemes;
        private System.Windows.Forms.RichTextBox txtPreview;
        private System.Windows.Forms.Panel panelPreview;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
    }
}
