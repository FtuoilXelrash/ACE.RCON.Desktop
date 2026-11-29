using System;
using System.Windows.Forms;
using ACE.RCON.Desktop.Utilities;

namespace ACE.RCON.Desktop.Dialogs
{
    public partial class SoundSettingsDialog : Form
    {
        private SoundManager soundManager;
        private bool soundsEnabled;
        private int volume;

        public SoundSettingsDialog(SoundManager manager)
        {
            soundManager = manager;
            InitializeComponent();
            LoadSettings();
        }

        private void LoadSettings()
        {
            soundsEnabled = soundManager.SoundsEnabled;
            volume = soundManager.Volume;

            chkEnableSounds.Checked = soundsEnabled;
            trackBarVolume.Value = volume;
            lblVolumeValue.Text = $"{volume}%";
            UpdateControlStates();
        }

        private void chkEnableSounds_CheckedChanged(object sender, EventArgs e)
        {
            soundsEnabled = chkEnableSounds.Checked;
            UpdateControlStates();
        }

        private void trackBarVolume_Scroll(object sender, EventArgs e)
        {
            volume = trackBarVolume.Value;
            lblVolumeValue.Text = $"{volume}%";
        }

        private void UpdateControlStates()
        {
            trackBarVolume.Enabled = soundsEnabled;
            lblVolume.Enabled = soundsEnabled;
            lblVolumeValue.Enabled = soundsEnabled;
            grpTestSounds.Enabled = soundsEnabled;
        }

        private void btnTestConnect_Click(object sender, EventArgs e)
        {
            soundManager.PlayConnection();
        }

        private void btnTestDisconnect_Click(object sender, EventArgs e)
        {
            soundManager.PlayError();
        }

        private void btnTestNotification_Click(object sender, EventArgs e)
        {
            soundManager.PlayNotification();
        }

        private void btnTestError_Click(object sender, EventArgs e)
        {
            soundManager.PlayError();
        }

        private void btnTestWarning_Click(object sender, EventArgs e)
        {
            soundManager.PlayWarning();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            soundManager.SoundsEnabled = soundsEnabled;
            soundManager.Volume = volume;
            soundManager.SaveSettings();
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
            soundManager.SoundsEnabled = soundsEnabled;
            soundManager.Volume = volume;
            soundManager.SaveSettings();
        }
    }
}
