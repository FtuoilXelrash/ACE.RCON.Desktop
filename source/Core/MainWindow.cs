using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ACE.RCON.Desktop.RCON;
using ACE.RCON.Desktop.RCON.Models;
using ACE.RCON.Desktop.Models;
using ACE.RCON.Desktop.Utilities;
using Newtonsoft.Json;

namespace ACE.RCON.Desktop
{
    public partial class MainWindow : Form
    {
        private AceRconClient rconClient;
        private CancellationTokenSource connectionCts;

        // Profile management
        private ProfileManager profileManager;

        // Color settings
        private ColorSettings colorSettings;

        // Sound manager
        private SoundManager soundManager;

        // Macro manager
        private MacroManager macroManager;

        // Client preferences
        private ClientPreferences clientPreferences;

        // Server monitor
        private ServerMonitor serverMonitor;

        // Session logger
        private SessionLogger sessionLogger;

        // Mini RCON window
        private Dialogs.MiniRconWindow miniRconWindow;

        // Command and broadcast history
        private List<string> commandHistory = new List<string>();
        private List<string> broadcastHistory = new List<string>();
        private const int MaxHistoryItems = 50;

        // Player tracking
        private List<PlayerInfo> currentPlayers = new List<PlayerInfo>();
        private System.Windows.Forms.Timer playerRefreshTimer;

        // Status bar timer
        private System.Windows.Forms.Timer statusBarTimer;

        // Chat messages
        private List<ChatMessage> chatMessages = new List<ChatMessage>();

        // Ban list
        private List<BannedAccount> bannedAccounts = new List<BannedAccount>();

        // Server status
        private ServerStatus serverStatus = new ServerStatus();

        // Console filters
        private HashSet<string> activeModuleFilters = new HashSet<string>();

        public MainWindow()
        {
            InitializeComponent();
            this.Load += MainWindow_Load;
            this.FormClosing += MainWindow_FormClosing;
            this.Resize += MainWindow_Resize;
            this.ResizeEnd += MainWindow_ResizeEnd;
            this.LocationChanged += MainWindow_LocationChanged;

            // Wire up all event handlers
            WireUpEventHandlers();
        }

        private void WireUpEventHandlers()
        {
            // Menu bar
            menuFileConnect.Click += menuFileConnect_Click;
            menuFileDisconnect.Click += menuFileDisconnect_Click;
            menuFileExit.Click += menuFileExit_Click;
            menuViewMiniRCON.Click += menuViewMiniRCON_Click;
            menuViewSessionHistory.Click += menuViewSessionHistory_Click;
            menuViewAlwaysOnTop.CheckedChanged += menuViewAlwaysOnTop_CheckedChanged;
            menuOptionsSettings.Click += menuOptionsSettings_Click;
            menuOptionsColors.Click += menuOptionsColors_Click;
            menuOptionsSounds.Click += menuOptionsSounds_Click;
            menuHelpDocumentation.Click += menuHelpDocumentation_Click;
            menuHelpAbout.Click += menuHelpAbout_Click;

            // Connection panel
            btnConnect.Click += btnConnect_Click;

            // Profile management
            comboProfiles.SelectedIndexChanged += comboProfiles_SelectedIndexChanged;
            btnSaveProfile.Click += btnSaveProfile_Click;
            btnDeleteProfile.Click += btnDeleteProfile_Click;
            btnNewProfile.Click += btnNewProfile_Click;

            // Console tab
            btnSendCommand.Click += btnSendCommand_Click;
            comboCommandHistory.SelectedIndexChanged += comboCommandHistory_SelectedIndexChanged;
            txtCommand.KeyPress += txtCommand_KeyPress;
            btnSendBroadcast.Click += btnSendBroadcast_Click;
            comboBroadcastHistory.SelectedIndexChanged += comboBroadcastHistory_SelectedIndexChanged;

            // Console filters
            chkFilterAceProgram.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterDatabase.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterDatManager.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterEntity.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterEventManager.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterGuidManager.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterLandblockManager.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterManagers.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterModManager.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterNetwork.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterPlayerManager.CheckedChanged += ConsoleFilter_CheckedChanged;
            chkFilterPropertyManager.CheckedChanged += ConsoleFilter_CheckedChanged;

            // Console search and export
            btnSearch.Click += btnSearch_Click;
            btnClearSearch.Click += btnClearSearch_Click;
            btnExportConsole.Click += btnExportConsole_Click;
            btnClearConsole.Click += btnClearConsole_Click;

            // Players tab
            btnRefreshPlayers.Click += btnRefreshPlayers_Click;
            btnExportPlayers.Click += btnExportPlayers_Click;
            chkAutoRefreshPlayers.CheckedChanged += chkAutoRefreshPlayers_CheckedChanged;
            dataGridPlayers.SelectionChanged += dataGridPlayers_SelectionChanged;
            btnBootPlayer.Click += btnBootPlayer_Click;
            btnBanPlayer.Click += btnBanPlayer_Click;
            btnMutePlayer.Click += btnMutePlayer_Click;

            // Server Info tab - quick commands
            btnStatus.Click += btnStatusCommand_Click;
            btnHello.Click += btnHelloCommand_Click;
            btnAceCommands.Click += btnAceCommandsCommand_Click;
            btnListPlayers.Click += btnListPlayersCommand_Click;
            btnPopulation.Click += btnPopulationCommand_Click;
            btnOpenWorld.Click += btnOpenWorldCommand_Click;
            btnCloseWorld.Click += btnCloseWorldCommand_Click;
            btnStopServer.Click += btnStopServerCommand_Click;

            // Bans tab
            btnRefreshBans.Click += btnRefreshBans_Click;
            dataGridBans.SelectionChanged += dataGridBans_SelectionChanged;
            btnUnban.Click += btnUnban_Click;

            // Chat tab
            chkChatGeneral.CheckedChanged += ChatFilter_CheckedChanged;
            chkChatGuild.CheckedChanged += ChatFilter_CheckedChanged;
            chkChatTrade.CheckedChanged += ChatFilter_CheckedChanged;
            chkChatShowTimestamp.CheckedChanged += ChatFilter_CheckedChanged;

            // Configuration tab
            chkAutoScroll.CheckedChanged += ClientPreference_CheckedChanged;
            chkMinimizeToTray.CheckedChanged += ClientPreference_CheckedChanged;
            chkPlayerNotifications.CheckedChanged += ClientPreference_CheckedChanged;
            chkSoundNotifications.CheckedChanged += ClientPreference_CheckedChanged;
            chkConfirmExit.CheckedChanged += ClientPreference_CheckedChanged;
            btnRefreshSettings.Click += btnRefreshSettings_Click;

            // Quick access toolbar
            toolStripBtnStatus.Click += toolStripBtnStatus_Click;
            toolStripBtnHello.Click += toolStripBtnHello_Click;
            toolStripBtnListPlayers.Click += toolStripBtnListPlayers_Click;
            toolStripBtnUptime.Click += toolStripBtnUptime_Click;
            toolStripBtnSaveWorld.Click += toolStripBtnSaveWorld_Click;
            toolStripBtnBroadcast.Click += toolStripBtnBroadcast_Click;
            toolStripBtnOpenWorld.Click += toolStripBtnOpenWorld_Click;
            toolStripBtnCloseWorld.Click += toolStripBtnCloseWorld_Click;

            // System tray
            notifyIcon.DoubleClick += notifyIcon_DoubleClick;
        }

        private void MainWindow_Load(object sender, EventArgs e)
        {
            Logger.Info("Main window loaded");

            // Initialize color settings
            colorSettings = new ColorSettings();
            LoadColorSettings();
            ApplyColorSettings();

            // Initialize sound manager
            soundManager = new SoundManager();
            soundManager.LoadSettings();

            // Initialize macro manager
            macroManager = new MacroManager();
            LoadMacrosIntoList();

            // Initialize client preferences
            clientPreferences = new ClientPreferences();
            LoadClientPreferences();
            ApplyClientPreferences();

            // Initialize server monitor
            serverMonitor = new ServerMonitor();
            serverMonitor.ServerStatusChanged += ServerMonitor_ServerStatusChanged;
            serverMonitor.PlayerCountChanged += ServerMonitor_PlayerCountChanged;
            serverMonitor.AlertRaised += ServerMonitor_AlertRaised;

            // Initialize session logger
            sessionLogger = new SessionLogger();

            // Initialize profile manager
            profileManager = new ProfileManager();
            LoadProfilesIntoDropdown();

            // Initialize console filters (all enabled by default)
            InitializeConsoleFilters();

            // Initialize player auto-refresh timer
            playerRefreshTimer = new System.Windows.Forms.Timer();
            playerRefreshTimer.Interval = 30000; // 30 seconds
            playerRefreshTimer.Tick += PlayerRefreshTimer_Tick;

            // Initialize status bar timer
            statusBarTimer = new System.Windows.Forms.Timer();
            statusBarTimer.Interval = 1000; // 1 second
            statusBarTimer.Tick += StatusBarTimer_Tick;
            statusBarTimer.Start();

            // Initialize DataGridView columns
            InitializePlayerDataGrid();
            InitializeBanDataGrid();

            // Load last used profile
            LoadLastUsedProfile();

            UpdateConnectionUI(false);

            // Set initial tab
            tabControl.SelectedIndex = 0;
        }

        private void InitializeConsoleFilters()
        {
            // Enable all module filters by default
            activeModuleFilters.Add("ACE.Server.Program");
            activeModuleFilters.Add("ACE.Database");
            activeModuleFilters.Add("ACE.DatLoader");
            activeModuleFilters.Add("ACE.Entity");
            activeModuleFilters.Add("ACE.Server.Managers.EventManager");
            activeModuleFilters.Add("ACE.Server.Managers.GuidManager");
            activeModuleFilters.Add("ACE.Server.Managers.LandblockManager");
            activeModuleFilters.Add("ACE.Server.Managers");
            activeModuleFilters.Add("ACE.Server.Mods");
            activeModuleFilters.Add("ACE.Server.Network");
            activeModuleFilters.Add("ACE.Server.Managers.PlayerManager");
            activeModuleFilters.Add("ACE.Server.Managers.PropertyManager");
        }

        private void InitializePlayerDataGrid()
        {
            dataGridPlayers.AutoGenerateColumns = false;
            dataGridPlayers.Columns.Clear();

            dataGridPlayers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPlayerName",
                HeaderText = "Character",
                DataPropertyName = "Name",
                Width = 150
            });

            dataGridPlayers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAccountName",
                HeaderText = "Account",
                DataPropertyName = "AccountName",
                Width = 120
            });

            dataGridPlayers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLevel",
                HeaderText = "Level",
                DataPropertyName = "Level",
                Width = 60
            });

            dataGridPlayers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colRace",
                HeaderText = "Race",
                DataPropertyName = "Race",
                Width = 80
            });

            dataGridPlayers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLocation",
                HeaderText = "Location",
                DataPropertyName = "Location",
                Width = 200,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        private void InitializeBanDataGrid()
        {
            dataGridBans.AutoGenerateColumns = false;
            dataGridBans.Columns.Clear();

            dataGridBans.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBanAccount",
                HeaderText = "Account Name",
                DataPropertyName = "AccountName",
                Width = 200
            });

            dataGridBans.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBanExpiration",
                HeaderText = "Ban Expiration",
                DataPropertyName = "BanExpiration",
                Width = 150
            });

            dataGridBans.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colBanReason",
                HeaderText = "Reason",
                DataPropertyName = "BanReason",
                Width = 300,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        // ==================== PROFILE MANAGEMENT ====================

        private void LoadProfilesIntoDropdown()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(LoadProfilesIntoDropdown));
                return;
            }

            comboProfiles.Items.Clear();
            var profiles = profileManager.GetProfiles();

            foreach (var profile in profiles)
            {
                comboProfiles.Items.Add(profile);
            }

            Logger.Info($"Loaded {profiles.Count} profile(s) into dropdown");
        }

        private void LoadLastUsedProfile()
        {
            var profile = profileManager.GetLastUsedProfile();
            if (profile != null)
            {
                LoadProfileIntoForm(profile);

                // Select in dropdown
                for (int i = 0; i < comboProfiles.Items.Count; i++)
                {
                    if (comboProfiles.Items[i] is ConnectionProfile p && p.ProfileName == profile.ProfileName)
                    {
                        comboProfiles.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void LoadProfileIntoForm(ConnectionProfile profile)
        {
            txtAddress.Text = profile.Address;
            txtPort.Text = profile.Port.ToString();
            txtPassword.Text = profile.Password;
            txtAccountName.Text = profile.AccountName;
            radioTCP.Checked = profile.UseTcp;
            radioWebSocket.Checked = !profile.UseTcp;

            Logger.Info($"Loaded profile: {profile.ProfileName}");
        }

        private ConnectionProfile GetCurrentFormData()
        {
            var profileName = comboProfiles.SelectedItem is ConnectionProfile prof
                ? prof.ProfileName
                : "Unsaved Profile";

            return new ConnectionProfile(
                profileName,
                txtAddress.Text.Trim(),
                int.TryParse(txtPort.Text, out int port) ? port : 9005,
                txtPassword.Text,
                txtAccountName.Text,
                radioTCP.Checked
            );
        }

        private void comboProfiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboProfiles.SelectedItem is ConnectionProfile profile)
            {
                LoadProfileIntoForm(profile);
            }
        }

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    MessageBox.Show("Please enter a server address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
                {
                    MessageBox.Show("Please enter a valid port (1-65535).", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string profileName;

                // Check if current selection is a profile
                if (comboProfiles.SelectedItem is ConnectionProfile currentProfile)
                {
                    // Ask if they want to update existing or save as new
                    var result = MessageBox.Show(
                        $"Update existing profile '{currentProfile.ProfileName}'?\n\nClick No to save as a new profile.",
                        "Save Profile",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Cancel)
                        return;

                    if (result == DialogResult.Yes)
                    {
                        profileName = currentProfile.ProfileName;
                    }
                    else
                    {
                        // Save as new - prompt for name
                        profileName = PromptForProfileName();
                        if (string.IsNullOrWhiteSpace(profileName))
                            return;
                    }
                }
                else
                {
                    // No profile selected, prompt for name
                    profileName = PromptForProfileName();
                    if (string.IsNullOrWhiteSpace(profileName))
                        return;
                }

                var profile = new ConnectionProfile(
                    profileName,
                    txtAddress.Text.Trim(),
                    port,
                    txtPassword.Text,
                    txtAccountName.Text.Trim(),
                    radioTCP.Checked
                );

                if (profileManager.SaveProfile(profile))
                {
                    LoadProfilesIntoDropdown();

                    // Select the saved profile
                    for (int i = 0; i < comboProfiles.Items.Count; i++)
                    {
                        if (comboProfiles.Items[i] is ConnectionProfile p && p.ProfileName == profileName)
                        {
                            comboProfiles.SelectedIndex = i;
                            break;
                        }
                    }

                    MessageBox.Show($"Profile '{profileName}' saved successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Failed to save profile. Check logs for details.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Save profile error", ex);
                MessageBox.Show($"Error saving profile: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteProfile_Click(object sender, EventArgs e)
        {
            if (comboProfiles.SelectedItem is ConnectionProfile profile)
            {
                var result = MessageBox.Show(
                    $"Delete profile '{profile.ProfileName}'?\n\nThis cannot be undone.",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    if (profileManager.DeleteProfile(profile.ProfileName))
                    {
                        LoadProfilesIntoDropdown();
                        MessageBox.Show($"Profile '{profile.ProfileName}' deleted.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Load first profile if available
                        if (comboProfiles.Items.Count > 0)
                        {
                            comboProfiles.SelectedIndex = 0;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete profile. Check logs for details.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a profile to delete.", "No Profile Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnNewProfile_Click(object sender, EventArgs e)
        {
            // Clear all fields for new profile
            comboProfiles.SelectedIndex = -1;
            txtAddress.Text = "127.0.0.1";
            txtPort.Text = "9005";
            txtPassword.Text = "";
            txtAccountName.Text = "";
            radioWebSocket.Checked = true;

            Logger.Info("New profile form cleared");
        }

        private string PromptForProfileName()
        {
            using (var dialog = new Form())
            {
                dialog.Text = "Profile Name";
                dialog.Width = 400;
                dialog.Height = 150;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                var label = new Label { Left = 20, Top = 20, Text = "Enter profile name:", Width = 350 };
                var textBox = new TextBox { Left = 20, Top = 45, Width = 350 };
                var buttonOk = new Button { Text = "OK", Left = 190, Width = 80, Top = 75, DialogResult = DialogResult.OK };
                var buttonCancel = new Button { Text = "Cancel", Left = 280, Width = 80, Top = 75, DialogResult = DialogResult.Cancel };

                buttonOk.Click += (s, e) =>
                {
                    var name = textBox.Text.Trim();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        MessageBox.Show("Profile name cannot be empty.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dialog.DialogResult = DialogResult.None;
                        return;
                    }

                    if (profileManager.ProfileExists(name) && comboProfiles.SelectedItem is ConnectionProfile p && p.ProfileName != name)
                    {
                        MessageBox.Show($"Profile '{name}' already exists. Please choose a different name.", "Duplicate Name",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        dialog.DialogResult = DialogResult.None;
                        return;
                    }
                };

                dialog.Controls.Add(label);
                dialog.Controls.Add(textBox);
                dialog.Controls.Add(buttonOk);
                dialog.Controls.Add(buttonCancel);
                dialog.AcceptButton = buttonOk;
                dialog.CancelButton = buttonCancel;

                return dialog.ShowDialog() == DialogResult.OK ? textBox.Text.Trim() : null;
            }
        }

        private void MainWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Save window position before closing
            SaveWindowPosition();
            SaveClientPreferences();

            if (rconClient != null && rconClient.IsConnected)
            {
                var result = MessageBox.Show("You are currently connected. Do you want to disconnect and exit?",
                    "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }

                DisconnectAsync().Wait();
            }
        }

        private void MainWindow_ResizeEnd(object sender, EventArgs e)
        {
            SaveWindowPosition();
            SaveClientPreferences();
        }

        private void MainWindow_LocationChanged(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                SaveWindowPosition();
            }
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            if (rconClient != null && rconClient.IsConnected)
            {
                await DisconnectAsync();
                return;
            }

            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please enter a server address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Please enter a valid port (1-65535).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            await ConnectAsync(txtAddress.Text, port, radioTCP.Checked);
        }

        private async System.Threading.Tasks.Task ConnectAsync(string address, int port, bool useTcp)
        {
            try
            {
                UpdateConnectionUI(false);
                lblStatus.Text = "Connecting...";
                lblStatus.ForeColor = System.Drawing.Color.Orange;

                rconClient = new AceRconClient();

                // Subscribe to events
                rconClient.Connected += RconClient_Connected;
                rconClient.Disconnected += RconClient_Disconnected;
                rconClient.MessageReceived += RconClient_MessageReceived;
                rconClient.PlayerLogin += RconClient_PlayerLogin;
                rconClient.PlayerLogoff += RconClient_PlayerLogoff;
                rconClient.ErrorOccurred += RconClient_ErrorOccurred;

                connectionCts = new CancellationTokenSource();

                // New simplified connect and authenticate method
                var success = await rconClient.ConnectAndAuthenticateAsync(
                    address,
                    port,
                    useTcp,
                    txtPassword.Text,
                    txtAccountName.Text, // Empty for Rust-style, filled for ACE-style
                    connectionCts.Token);

                if (success)
                {
                    lblStatus.Text = $"Connected ({rconClient.ConnectionType})";
                    lblStatus.ForeColor = System.Drawing.Color.Green;
                    UpdateConnectionUI(true);

                    AppendLog($"[INFO] Connected to {address}:{port} via {rconClient.ConnectionType}");
                    AppendLog($"[INFO] Authenticated successfully");
                    soundManager?.PlayConnection();

                    // Update last used timestamp if profile is selected
                    if (comboProfiles.SelectedItem is ConnectionProfile currentProfile)
                    {
                        profileManager.UpdateLastUsed(currentProfile.ProfileName);
                    }

                    // Send initial "hello" command to get server info
                    var response = await rconClient.SendCommandAsync("hello", connectionCts.Token);
                    if (response != null && response.IsSuccess)
                    {
                        AppendLog($"[SUCCESS] {response.Message}");
                    }

                    // Start server monitoring
                    serverMonitor.StartMonitoring(rconClient);

                    // Start session logging
                    sessionLogger.StartSession($"{address}:{port}");
                }
                else
                {
                    lblStatus.Text = "Connection/Auth failed";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                    MessageBox.Show("Failed to connect or authenticate. Check logs for details.\n\nMake sure:\n- Server is running\n- RCON is enabled\n- Correct password\n- For ACE auth: Account has AccessLevel >= 4",
                        "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    await DisconnectAsync();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Connection error", ex);
                lblStatus.Text = "Error";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                MessageBox.Show($"Connection error: {ex.Message}\n\nCheck logs for details.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async System.Threading.Tasks.Task DisconnectAsync()
        {
            try
            {
                lblStatus.Text = "Disconnecting...";
                lblStatus.ForeColor = System.Drawing.Color.Orange;

                // Stop server monitoring
                serverMonitor.StopMonitoring();

                // Stop session logging
                sessionLogger.StopSession();

                connectionCts?.Cancel();

                if (rconClient != null)
                {
                    await rconClient.DisconnectAsync();
                    rconClient.Dispose();
                    rconClient = null;
                }

                lblStatus.Text = "Disconnected";
                lblStatus.ForeColor = System.Drawing.Color.Gray;
                UpdateConnectionUI(false);

                AppendLog("[INFO] Disconnected from server");
            }
            catch (Exception ex)
            {
                Logger.Error("Disconnection error", ex);
                MessageBox.Show($"Disconnection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSendCommand_Click(object sender, EventArgs e)
        {
            if (rconClient == null || !rconClient.IsAuthenticated)
            {
                MessageBox.Show("Not connected or authenticated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var command = txtCommand.Text.Trim();
            if (string.IsNullOrEmpty(command))
                return;

            try
            {
                AppendLog($"[CMD] > {command}");

                // Add to command history
                AddCommandToHistory(command);

                var response = await rconClient.SendCommandAsync(command, connectionCts.Token);

                if (response != null)
                {
                    if (response.IsSuccess)
                    {
                        AppendLog($"[SUCCESS] {response.Message}");
                    }
                    else
                    {
                        AppendLog($"[ERROR] {response.Message}");
                    }
                }
                else
                {
                    AppendLog("[ERROR] No response from server (timeout)");
                }

                txtCommand.Clear();
            }
            catch (Exception ex)
            {
                Logger.Error("Command send error", ex);
                AppendLog($"[ERROR] {ex.Message}");
            }
        }

        private void txtCommand_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                btnSendCommand.PerformClick();
            }
        }

        private void UpdateConnectionUI(bool connected)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<bool>(UpdateConnectionUI), connected);
                return;
            }

            txtAddress.Enabled = !connected;
            txtPort.Enabled = !connected;
            txtPassword.Enabled = !connected;
            txtAccountName.Enabled = !connected;
            radioTCP.Enabled = !connected;
            radioWebSocket.Enabled = !connected;

            btnConnect.Text = connected ? "Disconnect" : "Connect";
            btnSendCommand.Enabled = connected;
            txtCommand.Enabled = connected;

            // Update status bar
            if (connected)
            {
                toolStripStatusConnection.Text = "Connected";
                toolStripStatusConnection.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                toolStripStatusConnection.Text = "Disconnected";
                toolStripStatusConnection.ForeColor = System.Drawing.Color.Gray;
                toolStripStatusPlayers.Visible = false;
                toolStripStatusUptime.Visible = false;
            }

            // Update menu state
            UpdateMenuState(connected);
        }

        private void AppendLog(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AppendLog), message);
                return;
            }

            // Log to session file
            sessionLogger?.LogLine(message);

            var timestamp = DateTime.Now.ToString("HH:mm:ss");
            var fullMessage = $"[{timestamp}] {message}{Environment.NewLine}";

            // Determine color based on message type
            Color messageColor = colorSettings.ConsoleText;
            if (message.Contains("[INFO]"))
                messageColor = colorSettings.InfoMessageColor;
            else if (message.Contains("[SUCCESS]"))
                messageColor = colorSettings.SuccessMessageColor;
            else if (message.Contains("[WARNING]"))
                messageColor = colorSettings.WarningMessageColor;
            else if (message.Contains("[ERROR]"))
                messageColor = colorSettings.ErrorMessageColor;
            else if (message.Contains("[DEBUG]"))
                messageColor = colorSettings.DebugMessageColor;
            else if (message.Contains("[CMD]"))
                messageColor = colorSettings.CommandColor;

            // Append with color
            int startIndex = txtConsole.TextLength;
            txtConsole.AppendText(fullMessage);
            txtConsole.Select(startIndex, fullMessage.Length);
            txtConsole.SelectionColor = messageColor;
            txtConsole.Select(txtConsole.TextLength, 0);
            txtConsole.ScrollToCaret();
        }

        // RCON Event Handlers

        private void RconClient_Connected(object sender, EventArgs e)
        {
            Logger.Info("RCON client connected event");
        }

        private void RconClient_Disconnected(object sender, string reason)
        {
            Logger.Info($"RCON client disconnected: {reason}");
            AppendLog($"[DISCONNECTED] {reason}");

            UpdateConnectionUI(false);
            lblStatus.Text = "Disconnected";
            lblStatus.ForeColor = System.Drawing.Color.Gray;
        }

        private void RconClient_MessageReceived(object sender, RconMessageEventArgs e)
        {
            var logLevel = e.Response.GetLogLevel() ?? "INFO";
            AppendLog($"[{logLevel}] {e.Response.Message}");
        }

        private void RconClient_PlayerLogin(object sender, PlayerEventArgs e)
        {
            AppendLog($"[PLAYER] {e.PlayerEvent.PlayerName} logged in (Level {e.PlayerEvent.Level})");
            soundManager?.PlayPlayerLogin();
        }

        private void RconClient_PlayerLogoff(object sender, PlayerEventArgs e)
        {
            AppendLog($"[PLAYER] {e.PlayerEvent.PlayerName} logged off");
            soundManager?.PlayPlayerLogoff();
        }

        private void RconClient_ErrorOccurred(object sender, Exception e)
        {
            Logger.Error("RCON error", e);
            AppendLog($"[ERROR] {e.Message}");
            soundManager?.PlayError();
        }

        // ==================== COLOR SETTINGS MANAGEMENT ====================

        private void LoadColorSettings()
        {
            try
            {
                const string colorFile = "data/colors.json";

                if (!File.Exists(colorFile))
                {
                    Logger.Info("No color settings file found, using defaults");
                    return;
                }

                var json = File.ReadAllText(colorFile);
                var loadedSettings = JsonConvert.DeserializeObject<ColorSettings>(json);

                if (loadedSettings != null)
                {
                    colorSettings = loadedSettings;
                    Logger.Info("Color settings loaded");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load color settings, using defaults", ex);
            }
        }

        private void ApplyColorSettings()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ApplyColorSettings));
                return;
            }

            try
            {
                // Apply to console
                txtConsole.BackColor = colorSettings.ConsoleBackground;
                txtConsole.ForeColor = colorSettings.ConsoleText;

                // Apply to chat
                txtChat.BackColor = colorSettings.ConsoleBackground;
                txtChat.ForeColor = colorSettings.ConsoleText;

                Logger.Debug("Color settings applied");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to apply color settings", ex);
            }
        }

        private void SaveColorSettings()
        {
            try
            {
                const string colorFile = "data/colors.json";
                var dataDir = Path.GetDirectoryName(colorFile);

                if (!Directory.Exists(dataDir))
                {
                    Directory.CreateDirectory(dataDir);
                }

                var json = JsonConvert.SerializeObject(colorSettings, Formatting.Indented);
                File.WriteAllText(colorFile, json);
                Logger.Info("Color settings saved");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to save color settings", ex);
            }
        }

        // ==================== CLIENT PREFERENCES ====================

        private void LoadClientPreferences()
        {
            try
            {
                const string prefsFile = "data/preferences.json";
                if (!File.Exists(prefsFile))
                {
                    Logger.Info("No preferences file found, using defaults");
                    return;
                }

                var json = File.ReadAllText(prefsFile);
                var loadedPrefs = JsonConvert.DeserializeObject<ClientPreferences>(json);
                if (loadedPrefs != null)
                {
                    clientPreferences = loadedPrefs;
                    Logger.Info("Client preferences loaded");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load client preferences, using defaults", ex);
            }
        }

        private void ApplyClientPreferences()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ApplyClientPreferences));
                return;
            }

            try
            {
                // Temporarily disable event handlers to prevent save during load
                chkAutoScroll.CheckedChanged -= ClientPreference_CheckedChanged;
                chkMinimizeToTray.CheckedChanged -= ClientPreference_CheckedChanged;
                chkPlayerNotifications.CheckedChanged -= ClientPreference_CheckedChanged;
                chkSoundNotifications.CheckedChanged -= ClientPreference_CheckedChanged;
                chkConfirmExit.CheckedChanged -= ClientPreference_CheckedChanged;

                chkAutoScroll.Checked = clientPreferences.AutoScrollConsole;
                chkMinimizeToTray.Checked = clientPreferences.MinimizeToTray;
                chkPlayerNotifications.Checked = clientPreferences.ShowPlayerNotifications;
                chkSoundNotifications.Checked = clientPreferences.PlaySoundNotifications;
                chkConfirmExit.Checked = clientPreferences.ConfirmExit;

                // Re-enable event handlers
                chkAutoScroll.CheckedChanged += ClientPreference_CheckedChanged;
                chkMinimizeToTray.CheckedChanged += ClientPreference_CheckedChanged;
                chkPlayerNotifications.CheckedChanged += ClientPreference_CheckedChanged;
                chkSoundNotifications.CheckedChanged += ClientPreference_CheckedChanged;
                chkConfirmExit.CheckedChanged += ClientPreference_CheckedChanged;

                // Restore window position if enabled
                if (clientPreferences.RememberWindowPosition && clientPreferences.WindowX >= 0 && clientPreferences.WindowY >= 0)
                {
                    // Ensure window is visible on screen
                    var bounds = new Rectangle(clientPreferences.WindowX, clientPreferences.WindowY,
                        clientPreferences.WindowWidth, clientPreferences.WindowHeight);
                    bool isVisible = false;
                    foreach (var screen in Screen.AllScreens)
                    {
                        if (screen.WorkingArea.IntersectsWith(bounds))
                        {
                            isVisible = true;
                            break;
                        }
                    }

                    if (isVisible)
                    {
                        StartPosition = FormStartPosition.Manual;
                        Location = new Point(clientPreferences.WindowX, clientPreferences.WindowY);
                        Size = new Size(clientPreferences.WindowWidth, clientPreferences.WindowHeight);
                        WindowState = clientPreferences.WindowState;
                    }
                }

                Logger.Debug("Client preferences applied");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to apply client preferences", ex);
            }
        }

        private void SaveClientPreferences()
        {
            try
            {
                const string prefsFile = "data/preferences.json";
                var dataDir = Path.GetDirectoryName(prefsFile);

                if (!Directory.Exists(dataDir))
                {
                    Directory.CreateDirectory(dataDir);
                }

                var json = JsonConvert.SerializeObject(clientPreferences, Formatting.Indented);
                File.WriteAllText(prefsFile, json);
                Logger.Debug("Client preferences saved");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to save client preferences", ex);
            }
        }

        private void SaveWindowPosition()
        {
            if (clientPreferences.RememberWindowPosition && WindowState != FormWindowState.Minimized)
            {
                if (WindowState == FormWindowState.Normal)
                {
                    clientPreferences.WindowX = Location.X;
                    clientPreferences.WindowY = Location.Y;
                    clientPreferences.WindowWidth = Size.Width;
                    clientPreferences.WindowHeight = Size.Height;
                }
                clientPreferences.WindowState = WindowState;
            }
        }

        private void ClientPreference_CheckedChanged(object sender, EventArgs e)
        {
            // Update preferences based on checkbox state
            clientPreferences.AutoScrollConsole = chkAutoScroll.Checked;
            clientPreferences.MinimizeToTray = chkMinimizeToTray.Checked;
            clientPreferences.ShowPlayerNotifications = chkPlayerNotifications.Checked;
            clientPreferences.PlaySoundNotifications = chkSoundNotifications.Checked;
            clientPreferences.ConfirmExit = chkConfirmExit.Checked;

            // Save immediately
            SaveClientPreferences();
        }

        private async void btnRefreshSettings_Click(object sender, EventArgs e)
        {
            if (rconClient == null || !rconClient.IsAuthenticated)
            {
                MessageBox.Show("Not connected to server. Please connect first.", "Not Connected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnRefreshSettings.Enabled = false;
                btnRefreshSettings.Text = "Loading...";
                txtServerSettings.Text = "Fetching server configuration...\r\n";

                // Fetch server info using various commands
                var helloResponse = await rconClient.SendCommandAsync("hello", connectionCts.Token);
                var statusResponse = await rconClient.SendCommandAsync("status", connectionCts.Token);
                var uptimeResponse = await rconClient.SendCommandAsync("uptime", connectionCts.Token);

                var settings = new System.Text.StringBuilder();
                settings.AppendLine("=== SERVER CONFIGURATION ===");
                settings.AppendLine();

                if (helloResponse != null && helloResponse.IsSuccess)
                {
                    settings.AppendLine("[SERVER INFO]");
                    settings.AppendLine(helloResponse.Message);
                    settings.AppendLine();
                }

                if (statusResponse != null && statusResponse.IsSuccess)
                {
                    settings.AppendLine("[SERVER STATUS]");
                    settings.AppendLine(statusResponse.Message);
                    settings.AppendLine();
                }

                if (uptimeResponse != null && uptimeResponse.IsSuccess)
                {
                    settings.AppendLine("[SERVER UPTIME]");
                    settings.AppendLine(uptimeResponse.Message);
                    settings.AppendLine();
                }

                settings.AppendLine("=================================");
                settings.AppendLine();
                settings.AppendLine("Note: This displays runtime server information.");
                settings.AppendLine("For detailed configuration, check Config.js on the server.");

                txtServerSettings.Text = settings.ToString();
                Logger.Info("Server settings refreshed");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to refresh server settings", ex);
                txtServerSettings.Text = $"Error fetching server settings:\r\n{ex.Message}";
                MessageBox.Show($"Error fetching server settings: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRefreshSettings.Enabled = true;
                btnRefreshSettings.Text = "Refresh Settings";
            }
        }

        // ==================== QUICK ACCESS TOOLBAR ====================

        private async void toolStripBtnStatus_Click(object sender, EventArgs e)
        {
            await ExecuteQuickCommand("status", "Server Status");
        }

        private async void toolStripBtnHello_Click(object sender, EventArgs e)
        {
            await ExecuteQuickCommand("hello", "Server Info");
        }

        private async void toolStripBtnListPlayers_Click(object sender, EventArgs e)
        {
            await ExecuteQuickCommand("listplayers", "List Players");
        }

        private async void toolStripBtnUptime_Click(object sender, EventArgs e)
        {
            await ExecuteQuickCommand("uptime", "Server Uptime");
        }

        private async void toolStripBtnSaveWorld_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Save the current world state?", "Confirm Save",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                await ExecuteQuickCommand("save", "Save World");
            }
        }

        private void toolStripBtnBroadcast_Click(object sender, EventArgs e)
        {
            // Switch to Console tab and focus broadcast textbox
            tabControl.SelectedTab = tabConsole;
            txtBroadcast.Focus();
        }

        private async void toolStripBtnOpenWorld_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Open the world to allow player connections?", "Confirm Open World",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                await ExecuteQuickCommand("openworld", "Open World");
            }
        }

        private async void toolStripBtnCloseWorld_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Close the world to prevent new player connections?", "Confirm Close World",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                await ExecuteQuickCommand("closeworld", "Close World");
            }
        }

        private async Task ExecuteQuickCommand(string command, string description)
        {
            if (rconClient == null || !rconClient.IsAuthenticated)
            {
                MessageBox.Show("Not connected or authenticated.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppendLog($"[QUICK] {description}: {command}");
                var response = await rconClient.SendCommandAsync(command, connectionCts.Token);

                if (response != null)
                {
                    if (response.IsSuccess)
                    {
                        AppendLog($"[SUCCESS] {response.Message}");
                    }
                    else if (response.IsError)
                    {
                        AppendLog($"[ERROR] {response.Message}");
                    }
                    else
                    {
                        AppendLog(response.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Quick command error: {command}", ex);
                AppendLog($"[ERROR] {ex.Message}");
            }
        }

        // ==================== SERVER MONITORING ====================

        private void ServerMonitor_ServerStatusChanged(object sender, ServerStatusChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ServerMonitor_ServerStatusChanged(sender, e)));
                return;
            }

            if (e.IsOnline)
            {
                AppendLog("[MONITOR] Server online");
                soundManager?.PlayConnection();
            }
            else
            {
                AppendLog("[MONITOR] Server offline or not responding");
                soundManager?.PlayError();

                // Show tray notification if enabled
                if (clientPreferences.ShowPlayerNotifications)
                {
                    notifyIcon.BalloonTipTitle = "Server Status";
                    notifyIcon.BalloonTipText = "Server connection lost";
                    notifyIcon.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Warning;
                    notifyIcon.ShowBalloonTip(3000);
                }
            }
        }

        private void ServerMonitor_PlayerCountChanged(object sender, PlayerCountChangedEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ServerMonitor_PlayerCountChanged(sender, e)));
                return;
            }

            AppendLog($"[MONITOR] Player count changed: {e.OldCount} -> {e.NewCount}");
        }

        private void ServerMonitor_AlertRaised(object sender, string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ServerMonitor_AlertRaised(sender, message)));
                return;
            }

            AppendLog($"[ALERT] {message}");

            // Play sound if enabled
            if (clientPreferences.PlaySoundNotifications)
            {
                soundManager?.PlayNotification();
            }

            // Show tray notification if enabled
            if (clientPreferences.ShowPlayerNotifications)
            {
                notifyIcon.BalloonTipTitle = "Server Alert";
                notifyIcon.BalloonTipText = message;
                notifyIcon.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info;
                notifyIcon.ShowBalloonTip(3000);
            }
        }

        // ==================== CONSOLE TAB ====================

        private void comboCommandHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboCommandHistory.SelectedItem != null)
            {
                txtCommand.Text = comboCommandHistory.SelectedItem.ToString();
                txtCommand.SelectAll();
                txtCommand.Focus();
            }
        }

        private void comboBroadcastHistory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBroadcastHistory.SelectedItem != null)
            {
                txtBroadcast.Text = comboBroadcastHistory.SelectedItem.ToString();
                txtBroadcast.SelectAll();
                txtBroadcast.Focus();
            }
        }

        private async void btnSendBroadcast_Click(object sender, EventArgs e)
        {
            if (rconClient == null || !rconClient.IsAuthenticated)
            {
                MessageBox.Show("Not connected or authenticated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var message = txtBroadcast.Text.Trim();
            if (string.IsNullOrEmpty(message))
                return;

            try
            {
                AppendLog($"[BROADCAST] {message}");

                // Send broadcast command
                var response = await rconClient.SendCommandAsync($"broadcast {message}", connectionCts.Token);

                if (response != null && response.IsSuccess)
                {
                    AppendLog($"[SUCCESS] Broadcast sent");

                    // Add to history
                    AddBroadcastToHistory(message);
                    txtBroadcast.Clear();
                }
                else
                {
                    AppendLog($"[ERROR] Failed to send broadcast");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Broadcast error", ex);
                AppendLog($"[ERROR] {ex.Message}");
            }
        }

        private void AddCommandToHistory(string command)
        {
            if (string.IsNullOrWhiteSpace(command))
                return;

            // Remove if already exists
            commandHistory.Remove(command);

            // Add to beginning
            commandHistory.Insert(0, command);

            // Limit size
            if (commandHistory.Count > MaxHistoryItems)
                commandHistory.RemoveAt(commandHistory.Count - 1);

            // Update dropdown
            RefreshCommandHistoryDropdown();
        }

        private void AddBroadcastToHistory(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            broadcastHistory.Remove(message);
            broadcastHistory.Insert(0, message);

            if (broadcastHistory.Count > MaxHistoryItems)
                broadcastHistory.RemoveAt(broadcastHistory.Count - 1);

            RefreshBroadcastHistoryDropdown();
        }

        private void RefreshCommandHistoryDropdown()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(RefreshCommandHistoryDropdown));
                return;
            }

            comboCommandHistory.Items.Clear();
            foreach (var cmd in commandHistory)
            {
                comboCommandHistory.Items.Add(cmd);
            }
        }

        private void RefreshBroadcastHistoryDropdown()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(RefreshBroadcastHistoryDropdown));
                return;
            }

            comboBroadcastHistory.Items.Clear();
            foreach (var msg in broadcastHistory)
            {
                comboBroadcastHistory.Items.Add(msg);
            }
        }

        private void ConsoleFilter_CheckedChanged(object sender, EventArgs e)
        {
            var checkbox = sender as CheckBox;
            if (checkbox == null)
                return;

            string moduleName = GetModuleNameForCheckbox(checkbox);
            if (string.IsNullOrEmpty(moduleName))
                return;

            if (checkbox.Checked)
            {
                activeModuleFilters.Add(moduleName);
            }
            else
            {
                activeModuleFilters.Remove(moduleName);
            }

            Logger.Debug($"Filter {moduleName}: {checkbox.Checked}");
        }

        private string GetModuleNameForCheckbox(CheckBox checkbox)
        {
            if (checkbox == chkFilterAceProgram) return "ACE.Server.Program";
            if (checkbox == chkFilterDatabase) return "ACE.Database";
            if (checkbox == chkFilterDatManager) return "ACE.DatLoader";
            if (checkbox == chkFilterEntity) return "ACE.Entity";
            if (checkbox == chkFilterEventManager) return "ACE.Server.Managers.EventManager";
            if (checkbox == chkFilterGuidManager) return "ACE.Server.Managers.GuidManager";
            if (checkbox == chkFilterLandblockManager) return "ACE.Server.Managers.LandblockManager";
            if (checkbox == chkFilterManagers) return "ACE.Server.Managers";
            if (checkbox == chkFilterModManager) return "ACE.Server.Mods";
            if (checkbox == chkFilterNetwork) return "ACE.Server.Network";
            if (checkbox == chkFilterPlayerManager) return "ACE.Server.Managers.PlayerManager";
            if (checkbox == chkFilterPropertyManager) return "ACE.Server.Managers.PropertyManager";
            return null;
        }

        // Console search functionality
        private void btnSearch_Click(object sender, EventArgs e)
        {
            PerformConsoleSearch();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            txtConsole.SelectionStart = 0;
            txtConsole.SelectionLength = 0;
            txtConsole.SelectionBackColor = txtConsole.BackColor;
            lblSearchResults.Text = "";
        }

        private void btnClearConsole_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Clear all console output?",
                "Confirm Clear",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                txtConsole.Clear();
                Logger.Info("Console cleared");
            }
        }

        private void btnExportConsole_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "Text Files (*.txt)|*.txt|Log Files (*.log)|*.log|All Files (*.*)|*.*";
                    dialog.DefaultExt = "txt";
                    dialog.FileName = $"ACE_Console_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        File.WriteAllText(dialog.FileName, txtConsole.Text);
                        AppendLog($"[SUCCESS] Console log exported to: {dialog.FileName}");
                        MessageBox.Show($"Console log exported successfully!\n\n{dialog.FileName}",
                            "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Export console error", ex);
                MessageBox.Show($"Error exporting console log: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PerformConsoleSearch()
        {
            string searchText = txtSearch.Text;
            if (string.IsNullOrEmpty(searchText))
            {
                lblSearchResults.Text = "Enter search text";
                return;
            }

            // Clear previous highlighting
            txtConsole.SelectionStart = 0;
            txtConsole.SelectionLength = txtConsole.TextLength;
            txtConsole.SelectionBackColor = txtConsole.BackColor;

            StringComparison comparison = chkCaseSensitive.Checked
                ? StringComparison.Ordinal
                : StringComparison.OrdinalIgnoreCase;

            int count = 0;
            int index = 0;
            int firstMatchIndex = -1;

            while (index < txtConsole.TextLength)
            {
                index = txtConsole.Text.IndexOf(searchText, index, comparison);
                if (index == -1)
                    break;

                // Highlight match
                txtConsole.SelectionStart = index;
                txtConsole.SelectionLength = searchText.Length;
                txtConsole.SelectionBackColor = Color.Yellow;

                if (count == 0)
                    firstMatchIndex = index;

                count++;
                index += searchText.Length;
            }

            if (count > 0)
            {
                lblSearchResults.Text = $"{count} match(es)";
                lblSearchResults.ForeColor = Color.LimeGreen;

                // Scroll to first match
                txtConsole.SelectionStart = firstMatchIndex;
                txtConsole.ScrollToCaret();
            }
            else
            {
                lblSearchResults.Text = "No matches";
                lblSearchResults.ForeColor = Color.Gray;
            }
        }

        // Command Macros functionality
        private void LoadMacrosIntoList()
        {
            listBoxMacros.Items.Clear();
            var macros = macroManager.GetMacros();
            foreach (var macro in macros)
            {
                listBoxMacros.Items.Add(macro);
            }
        }

        private void listBoxMacros_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxMacros.SelectedItem == null)
                return;

            var macro = listBoxMacros.SelectedItem as CommandMacro;
            if (macro == null)
                return;

            ExecuteMacro(macro);
        }

        private async void ExecuteMacro(CommandMacro macro)
        {
            if (rconClient == null || !rconClient.IsAuthenticated)
            {
                MessageBox.Show("Not connected or authenticated.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppendLog($"[MACRO] Executing: {macro.Name} - {macro.Command}");

                var response = await rconClient.SendCommandAsync(macro.Command, connectionCts.Token);

                if (response != null)
                {
                    if (response.IsSuccess)
                    {
                        AppendLog($"[SUCCESS] {response.Message}");
                    }
                    else if (response.IsError)
                    {
                        AppendLog($"[ERROR] {response.Message}");
                    }
                    else
                    {
                        AppendLog(response.Message);
                    }
                }

                macroManager.IncrementUsage(macro.Name);
                LoadMacrosIntoList();
            }
            catch (Exception ex)
            {
                Logger.Error($"Macro execution error: {macro.Name}", ex);
                AppendLog($"[ERROR] {ex.Message}");
            }
        }

        private void btnAddMacro_Click(object sender, EventArgs e)
        {
            using (var dialog = new Form())
            {
                dialog.Text = "Add Command Macro";
                dialog.Size = new Size(400, 220);
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                var lblName = new Label { Text = "Name:", Left = 10, Top = 15, Width = 80 };
                var txtName = new TextBox { Left = 100, Top = 12, Width = 270 };

                var lblCommand = new Label { Text = "Command:", Left = 10, Top = 50, Width = 80 };
                var txtCommand = new TextBox { Left = 100, Top = 47, Width = 270 };

                var lblDesc = new Label { Text = "Description:", Left = 10, Top = 85, Width = 80 };
                var txtDesc = new TextBox { Left = 100, Top = 82, Width = 270, Height = 60, Multiline = true };

                var btnOK = new Button { Text = "Save", Left = 220, Top = 155, Width = 75, DialogResult = DialogResult.OK };
                var btnCancel = new Button { Text = "Cancel", Left = 295, Top = 155, Width = 75, DialogResult = DialogResult.Cancel };

                dialog.Controls.Add(lblName);
                dialog.Controls.Add(txtName);
                dialog.Controls.Add(lblCommand);
                dialog.Controls.Add(txtCommand);
                dialog.Controls.Add(lblDesc);
                dialog.Controls.Add(txtDesc);
                dialog.Controls.Add(btnOK);
                dialog.Controls.Add(btnCancel);
                dialog.AcceptButton = btnOK;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCommand.Text))
                    {
                        MessageBox.Show("Name and Command are required.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var macro = new CommandMacro(txtName.Text.Trim(), txtCommand.Text.Trim(), txtDesc.Text.Trim());

                    if (macroManager.SaveMacro(macro))
                    {
                        LoadMacrosIntoList();
                        AppendLog($"[INFO] Macro added: {macro.Name}");
                    }
                    else
                    {
                        MessageBox.Show("Failed to save macro. Check logs for details.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnEditMacro_Click(object sender, EventArgs e)
        {
            if (listBoxMacros.SelectedItem == null)
            {
                MessageBox.Show("Please select a macro to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var macro = (listBoxMacros.SelectedItem as CommandMacro).Clone();

            using (var dialog = new Form())
            {
                dialog.Text = "Edit Command Macro";
                dialog.Size = new Size(400, 220);
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                var lblName = new Label { Text = "Name:", Left = 10, Top = 15, Width = 80 };
                var txtName = new TextBox { Left = 100, Top = 12, Width = 270, Text = macro.Name, ReadOnly = true };

                var lblCommand = new Label { Text = "Command:", Left = 10, Top = 50, Width = 80 };
                var txtCommand = new TextBox { Left = 100, Top = 47, Width = 270, Text = macro.Command };

                var lblDesc = new Label { Text = "Description:", Left = 10, Top = 85, Width = 80 };
                var txtDesc = new TextBox { Left = 100, Top = 82, Width = 270, Height = 60, Multiline = true, Text = macro.Description };

                var btnOK = new Button { Text = "Save", Left = 220, Top = 155, Width = 75, DialogResult = DialogResult.OK };
                var btnCancel = new Button { Text = "Cancel", Left = 295, Top = 155, Width = 75, DialogResult = DialogResult.Cancel };

                dialog.Controls.Add(lblName);
                dialog.Controls.Add(txtName);
                dialog.Controls.Add(lblCommand);
                dialog.Controls.Add(txtCommand);
                dialog.Controls.Add(lblDesc);
                dialog.Controls.Add(txtDesc);
                dialog.Controls.Add(btnOK);
                dialog.Controls.Add(btnCancel);
                dialog.AcceptButton = btnOK;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    macro.Command = txtCommand.Text.Trim();
                    macro.Description = txtDesc.Text.Trim();

                    if (macroManager.SaveMacro(macro))
                    {
                        LoadMacrosIntoList();
                        AppendLog($"[INFO] Macro updated: {macro.Name}");
                    }
                    else
                    {
                        MessageBox.Show("Failed to update macro. Check logs for details.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDeleteMacro_Click(object sender, EventArgs e)
        {
            if (listBoxMacros.SelectedItem == null)
            {
                MessageBox.Show("Please select a macro to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var macro = listBoxMacros.SelectedItem as CommandMacro;

            var result = MessageBox.Show(
                $"Delete macro '{macro.Name}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (macroManager.DeleteMacro(macro.Name))
                {
                    LoadMacrosIntoList();
                    AppendLog($"[INFO] Macro deleted: {macro.Name}");
                }
                else
                {
                    MessageBox.Show("Failed to delete macro. Check logs for details.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ==================== PLAYERS TAB ====================

        private async void btnRefreshPlayers_Click(object sender, EventArgs e)
        {
            await RefreshPlayerListAsync();
        }

        private void chkAutoRefreshPlayers_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAutoRefreshPlayers.Checked)
            {
                playerRefreshTimer.Start();
                Logger.Info("Player auto-refresh enabled");
            }
            else
            {
                playerRefreshTimer.Stop();
                Logger.Info("Player auto-refresh disabled");
            }
        }

        private async void PlayerRefreshTimer_Tick(object sender, EventArgs e)
        {
            await RefreshPlayerListAsync();
        }

        private void StatusBarTimer_Tick(object sender, EventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<object, EventArgs>(StatusBarTimer_Tick), sender, e);
                return;
            }

            // Update current time
            toolStripStatusTime.Text = DateTime.Now.ToString("HH:mm:ss");

            // Update server info if connected
            if (rconClient != null && rconClient.IsConnected && serverStatus != null)
            {
                if (serverStatus.Uptime > 0)
                {
                    toolStripStatusUptime.Text = $"Uptime: {serverStatus.GetFormattedUptime()}";
                    toolStripStatusUptime.Visible = true;
                }
            }
        }

        private async System.Threading.Tasks.Task RefreshPlayerListAsync()
        {
            if (rconClient == null || !rconClient.IsAuthenticated)
                return;

            try
            {
                var response = await rconClient.SendCommandAsync("listplayers", connectionCts.Token);

                if (response != null && response.IsSuccess)
                {
                    // Parse player list from response
                    // TODO: Update this when server sends proper player data
                    // For now, create empty list
                    var players = new List<PlayerInfo>();
                    UpdatePlayerList(players);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to refresh player list", ex);
            }
        }

        private void UpdatePlayerList(List<PlayerInfo> players)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<List<PlayerInfo>>(UpdatePlayerList), players);
                return;
            }

            currentPlayers = players;
            dataGridPlayers.DataSource = null;
            dataGridPlayers.DataSource = currentPlayers;

            lblPlayerCount.Text = $"Players: {currentPlayers.Count}";

            // Update status bar
            if (rconClient != null && rconClient.IsConnected)
            {
                toolStripStatusPlayers.Text = $"Players: {currentPlayers.Count}";
                toolStripStatusPlayers.Visible = true;
            }
        }

        private void dataGridPlayers_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dataGridPlayers.SelectedRows.Count > 0;

            btnBootPlayer.Enabled = hasSelection;
            btnBanPlayer.Enabled = hasSelection;
            btnMutePlayer.Enabled = hasSelection;

            if (hasSelection && dataGridPlayers.SelectedRows[0].DataBoundItem is PlayerInfo player)
            {
                lblSelectedPlayer.Text = $"Selected: {player.Name}";
            }
            else
            {
                lblSelectedPlayer.Text = "Selected: None";
            }
        }

        private async void btnBootPlayer_Click(object sender, EventArgs e)
        {
            if (dataGridPlayers.SelectedRows.Count == 0)
                return;

            var player = dataGridPlayers.SelectedRows[0].DataBoundItem as PlayerInfo;
            if (player == null)
                return;

            var result = MessageBox.Show(
                $"Boot player '{player.Name}'?\n\nThis will disconnect them from the server.",
                "Confirm Boot",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                var response = await rconClient.SendCommandAsync($"boot char {player.Name}", connectionCts.Token);

                if (response != null && response.IsSuccess)
                {
                    AppendLog($"[SUCCESS] Booted player: {player.Name}");
                    await RefreshPlayerListAsync();
                }
                else
                {
                    AppendLog($"[ERROR] Failed to boot player: {player.Name}");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Boot player error", ex);
                MessageBox.Show($"Error booting player: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnBanPlayer_Click(object sender, EventArgs e)
        {
            if (dataGridPlayers.SelectedRows.Count == 0)
                return;

            var player = dataGridPlayers.SelectedRows[0].DataBoundItem as PlayerInfo;
            if (player == null || string.IsNullOrEmpty(player.AccountName))
                return;

            var result = MessageBox.Show(
                $"Ban account '{player.AccountName}' (character: {player.Name})?\n\nThis will permanently ban the account.",
                "Confirm Ban",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                var response = await rconClient.SendCommandAsync($"ban {player.AccountName}", connectionCts.Token);

                if (response != null && response.IsSuccess)
                {
                    AppendLog($"[SUCCESS] Banned account: {player.AccountName}");
                    await RefreshPlayerListAsync();
                }
                else
                {
                    AppendLog($"[ERROR] Failed to ban account: {player.AccountName}");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Ban player error", ex);
                MessageBox.Show($"Error banning player: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnMutePlayer_Click(object sender, EventArgs e)
        {
            if (dataGridPlayers.SelectedRows.Count == 0)
                return;

            var player = dataGridPlayers.SelectedRows[0].DataBoundItem as PlayerInfo;
            if (player == null)
                return;

            var result = MessageBox.Show(
                $"Mute player '{player.Name}'?\n\nThis will prevent them from using chat.",
                "Confirm Mute",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                var response = await rconClient.SendCommandAsync($"gag {player.Name}", connectionCts.Token);

                if (response != null && response.IsSuccess)
                {
                    AppendLog($"[SUCCESS] Muted player: {player.Name}");
                }
                else
                {
                    AppendLog($"[ERROR] Failed to mute player: {player.Name}");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Mute player error", ex);
                MessageBox.Show($"Error muting player: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Context menu handlers for player management
        private void menuPlayerKick_Click(object sender, EventArgs e)
        {
            btnBootPlayer_Click(sender, e);
        }

        private void menuPlayerBan_Click(object sender, EventArgs e)
        {
            btnBanPlayer_Click(sender, e);
        }

        private async void menuPlayerTeleport_Click(object sender, EventArgs e)
        {
            if (dataGridPlayers.SelectedRows.Count == 0)
                return;

            var player = dataGridPlayers.SelectedRows[0].DataBoundItem as PlayerInfo;
            if (player == null)
                return;

            try
            {
                var response = await rconClient.SendCommandAsync($"teleport {player.Name} to me", connectionCts.Token);

                if (response != null && response.IsSuccess)
                {
                    AppendLog($"[SUCCESS] Teleported {player.Name} to you");
                }
                else
                {
                    AppendLog($"[ERROR] Failed to teleport {player.Name}");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Teleport player error", ex);
                MessageBox.Show($"Error teleporting player: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void menuPlayerGrantXP_Click(object sender, EventArgs e)
        {
            if (dataGridPlayers.SelectedRows.Count == 0)
                return;

            var player = dataGridPlayers.SelectedRows[0].DataBoundItem as PlayerInfo;
            if (player == null)
                return;

            using (var dialog = new Form())
            {
                dialog.Text = "Grant XP";
                dialog.Size = new Size(300, 150);
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                var lblPlayer = new Label { Text = $"Player: {player.Name}", Left = 10, Top = 10, Width = 260 };
                var lblAmount = new Label { Text = "XP Amount:", Left = 10, Top = 40, Width = 80 };
                var txtAmount = new TextBox { Left = 100, Top = 37, Width = 170 };
                var btnOK = new Button { Text = "Grant", Left = 120, Top = 70, Width = 75, DialogResult = DialogResult.OK };
                var btnCancel = new Button { Text = "Cancel", Left = 200, Top = 70, Width = 75, DialogResult = DialogResult.Cancel };

                dialog.Controls.Add(lblPlayer);
                dialog.Controls.Add(lblAmount);
                dialog.Controls.Add(txtAmount);
                dialog.Controls.Add(btnOK);
                dialog.Controls.Add(btnCancel);
                dialog.AcceptButton = btnOK;
                dialog.CancelButton = btnCancel;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    if (long.TryParse(txtAmount.Text, out long xpAmount) && xpAmount > 0)
                    {
                        try
                        {
                            var response = await rconClient.SendCommandAsync($"grantxp {player.Name} {xpAmount}", connectionCts.Token);

                            if (response != null && response.IsSuccess)
                            {
                                AppendLog($"[SUCCESS] Granted {xpAmount:N0} XP to {player.Name}");
                            }
                            else
                            {
                                AppendLog($"[ERROR] Failed to grant XP to {player.Name}");
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger.Error("Grant XP error", ex);
                            MessageBox.Show($"Error granting XP: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Please enter a valid positive number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private async void menuPlayerViewInventory_Click(object sender, EventArgs e)
        {
            if (dataGridPlayers.SelectedRows.Count == 0)
                return;

            var player = dataGridPlayers.SelectedRows[0].DataBoundItem as PlayerInfo;
            if (player == null)
                return;

            try
            {
                var response = await rconClient.SendCommandAsync($"showinv {player.Name}", connectionCts.Token);

                if (response != null && response.IsSuccess)
                {
                    AppendLog($"[INFO] Inventory for {player.Name}:");
                    AppendLog(response.Message);
                }
                else
                {
                    AppendLog($"[ERROR] Failed to retrieve inventory for {player.Name}");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("View inventory error", ex);
                MessageBox.Show($"Error viewing inventory: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuPlayerCopyName_Click(object sender, EventArgs e)
        {
            if (dataGridPlayers.SelectedRows.Count == 0)
                return;

            var player = dataGridPlayers.SelectedRows[0].DataBoundItem as PlayerInfo;
            if (player == null)
                return;

            try
            {
                Clipboard.SetText(player.Name);
                AppendLog($"[INFO] Copied player name to clipboard: {player.Name}");
            }
            catch (Exception ex)
            {
                Logger.Error("Copy name error", ex);
                MessageBox.Show($"Error copying to clipboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExportPlayers_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentPlayers == null || currentPlayers.Count == 0)
                {
                    MessageBox.Show("No players to export.", "Export Players",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var dialog = new SaveFileDialog())
                {
                    dialog.Filter = "CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
                    dialog.DefaultExt = "csv";
                    dialog.FileName = $"ACE_Players_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        var sb = new System.Text.StringBuilder();

                        // CSV Header
                        sb.AppendLine("Name,Account,Level,Race,Location,GUID");

                        // CSV Data
                        foreach (var player in currentPlayers)
                        {
                            sb.AppendLine($"\"{player.Name}\",\"{player.AccountName}\",{player.Level},\"{player.Race}\",\"{player.Location}\",\"{player.PlayerGuid}\"");
                        }

                        File.WriteAllText(dialog.FileName, sb.ToString());
                        AppendLog($"[SUCCESS] Exported {currentPlayers.Count} player(s) to: {dialog.FileName}");
                        MessageBox.Show($"Player list exported successfully!\n\n{currentPlayers.Count} players\n{dialog.FileName}",
                            "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Export players error", ex);
                MessageBox.Show($"Error exporting player list: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== SERVER INFO TAB ====================

        private async void btnStatusCommand_Click(object sender, EventArgs e)
        {
            await SendQuickCommandAsync("status");
        }

        private async void btnHelloCommand_Click(object sender, EventArgs e)
        {
            await SendQuickCommandAsync("hello");
        }

        private async void btnAceCommandsCommand_Click(object sender, EventArgs e)
        {
            await SendQuickCommandAsync("acecommands");
        }

        private async void btnListPlayersCommand_Click(object sender, EventArgs e)
        {
            await SendQuickCommandAsync("listplayers");
        }

        private async void btnPopulationCommand_Click(object sender, EventArgs e)
        {
            await SendQuickCommandAsync("pop");
        }

        private async void btnOpenWorldCommand_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Open the server to new connections?",
                "Confirm Open World",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                await SendQuickCommandAsync("world-open");
            }
        }

        private async void btnCloseWorldCommand_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Close the server to new connections?\n\nExisting players will remain connected.",
                "Confirm Close World",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                await SendQuickCommandAsync("world-closed");
            }
        }

        private async void btnStopServerCommand_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "STOP THE SERVER NOW?\n\nThis will immediately shut down the server and disconnect all players!\n\nAre you absolutely sure?",
                "CONFIRM STOP SERVER",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Stop);

            if (result == DialogResult.Yes)
            {
                await SendQuickCommandAsync("stop now");
            }
        }

        private async System.Threading.Tasks.Task SendQuickCommandAsync(string command)
        {
            if (rconClient == null || !rconClient.IsAuthenticated)
            {
                MessageBox.Show("Not connected or authenticated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                AppendLog($"[CMD] > {command}");
                var response = await rconClient.SendCommandAsync(command, connectionCts.Token);

                if (response != null)
                {
                    if (response.IsSuccess)
                    {
                        AppendLog($"[SUCCESS] {response.Message}");
                    }
                    else
                    {
                        AppendLog($"[ERROR] {response.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Quick command error", ex);
                AppendLog($"[ERROR] {ex.Message}");
            }
        }

        private void UpdateServerInfo(ServerStatus status)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<ServerStatus>(UpdateServerInfo), status);
                return;
            }

            serverStatus = status;

            lblServerStatus.Text = $"Status: {status.Status ?? "Unknown"}";
            lblPlayers.Text = $"Players: {status.CurrentPlayers}/{status.MaxPlayers}";
            lblUptime.Text = $"Uptime: {status.GetFormattedUptime()}";
            lblAceVersion.Text = $"ACE Version: {status.AceServerVersion ?? "Unknown"}";
            lblDbBaseVersion.Text = $"Database Base: {status.AceDatabaseBaseVersion}";
            lblDbPatchVersion.Text = $"Database Patch: {status.AceDatabasePatchVersion}";
        }

        // ==================== BANS TAB ====================

        private async void btnRefreshBans_Click(object sender, EventArgs e)
        {
            if (rconClient == null || !rconClient.IsAuthenticated)
            {
                MessageBox.Show("Not connected or authenticated.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var response = await rconClient.SendCommandAsync("listbans", connectionCts.Token);

                if (response != null && response.IsSuccess)
                {
                    // TODO: Parse ban list from response when server implements it
                    // For now, create empty list
                    var bans = new List<BannedAccount>();
                    UpdateBanList(bans);
                }
                else
                {
                    MessageBox.Show("Failed to fetch ban list. Check logs for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Fetch bans error", ex);
                MessageBox.Show($"Error fetching bans: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateBanList(List<BannedAccount> bans)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<List<BannedAccount>>(UpdateBanList), bans);
                return;
            }

            bannedAccounts = bans;
            dataGridBans.DataSource = null;
            dataGridBans.DataSource = bannedAccounts;
        }

        private void dataGridBans_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dataGridBans.SelectedRows.Count > 0;

            btnUnban.Enabled = hasSelection;

            if (hasSelection && dataGridBans.SelectedRows[0].DataBoundItem is BannedAccount ban)
            {
                lblBanAccount.Text = $"Account: {ban.AccountName}";
                string expirationText = ban.BanExpiration.HasValue
                    ? ban.BanExpiration.Value.ToString("yyyy-MM-dd HH:mm")
                    : "Permanent";
                lblBanExpiration.Text = $"Expires: {expirationText}";
            }
            else
            {
                lblBanAccount.Text = "No ban selected";
                lblBanExpiration.Text = "Expiration: ---";
            }
        }

        private async void btnUnban_Click(object sender, EventArgs e)
        {
            if (dataGridBans.SelectedRows.Count == 0)
                return;

            var ban = dataGridBans.SelectedRows[0].DataBoundItem as BannedAccount;
            if (ban == null)
                return;

            var result = MessageBox.Show(
                $"Unban account '{ban.AccountName}'?\n\nThis will allow the account to connect again.",
                "Confirm Unban",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                var response = await rconClient.SendCommandAsync($"unban {ban.AccountName}", connectionCts.Token);

                if (response != null && response.IsSuccess)
                {
                    AppendLog($"[SUCCESS] Unbanned account: {ban.AccountName}");
                    await System.Threading.Tasks.Task.Delay(500);
                    btnRefreshBans.PerformClick();
                }
                else
                {
                    AppendLog($"[ERROR] Failed to unban account: {ban.AccountName}");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Unban account error", ex);
                MessageBox.Show($"Error unbanning account: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ==================== CHAT TAB ====================

        private void ChatFilter_CheckedChanged(object sender, EventArgs e)
        {
            // Just log the change - filtering will happen when messages arrive
            Logger.Debug($"Chat filters changed");
        }

        private void AppendChatMessage(ChatMessage message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<ChatMessage>(AppendChatMessage), message);
                return;
            }

            // Check if this message type should be displayed
            bool shouldDisplay = false;
            switch (message.ChatType?.ToLower())
            {
                case "general":
                case "say":
                case "tell":
                    shouldDisplay = chkChatGeneral.Checked;
                    break;
                case "guild":
                case "allegiance":
                    shouldDisplay = chkChatGuild.Checked;
                    break;
                case "trade":
                    shouldDisplay = chkChatTrade.Checked;
                    break;
                default:
                    shouldDisplay = chkChatGeneral.Checked; // Default to general
                    break;
            }

            if (!shouldDisplay)
                return;

            // Add to chat list
            chatMessages.Add(message);

            // Build display string
            var displayText = "";
            if (chkChatShowTimestamp.Checked)
            {
                var timestamp = message.Timestamp.ToString("HH:mm:ss");
                displayText = $"[{timestamp}] ";
            }

            // Add chat type badge
            var chatType = message.ChatType ?? "General";
            displayText += $"[{chatType}] ";

            // Add player name if available
            if (!string.IsNullOrEmpty(message.PlayerName))
            {
                displayText += $"{message.PlayerName}: ";
            }

            // Add message
            displayText += message.Message + Environment.NewLine;

            // Append to chat display with color
            var startIndex = txtChat.TextLength;
            txtChat.AppendText(displayText);

            // Color the chat type
            var chatTypeColor = GetChatTypeColor(message.ChatType);
            if (chatTypeColor != Color.Lime)
            {
                txtChat.Select(startIndex, displayText.IndexOf(']', displayText.IndexOf('[', 1) + 1) + 1);
                txtChat.SelectionColor = chatTypeColor;
            }

            txtChat.ScrollToCaret();
        }

        private Color GetChatTypeColor(string chatType)
        {
            switch (chatType?.ToLower())
            {
                case "general":
                case "say":
                    return Color.Lime;
                case "tell":
                    return Color.Cyan;
                case "guild":
                case "allegiance":
                    return Color.Yellow;
                case "trade":
                    return Color.Orange;
                default:
                    return Color.Lime;
            }
        }

        private void ClearChatDisplay()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ClearChatDisplay));
                return;
            }

            txtChat.Clear();
        }

        // ==================== SYSTEM TRAY ====================

        private void MainWindow_Resize(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.Hide();
                notifyIcon.Visible = true;
                notifyIcon.ShowBalloonTip(2000, "ACE RCON Desktop", "Minimized to system tray", ToolTipIcon.Info);
            }
        }

        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
            notifyIcon.Visible = false;
        }

        // ==================== MENU HANDLERS ====================

        private void menuFileConnect_Click(object sender, EventArgs e)
        {
            btnConnect.PerformClick();
        }

        private void menuFileDisconnect_Click(object sender, EventArgs e)
        {
            if (rconClient != null && rconClient.IsConnected)
            {
                btnConnect.PerformClick();
            }
        }

        private void menuFileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuViewMiniRCON_Click(object sender, EventArgs e)
        {
            if (miniRconWindow == null || miniRconWindow.IsDisposed)
            {
                // Create new mini window
                miniRconWindow = new Dialogs.MiniRconWindow(rconClient);

                // Position it relative to main window
                miniRconWindow.Location = new Point(
                    this.Location.X + this.Width + 10,
                    this.Location.Y
                );

                miniRconWindow.Show();
                Logger.Info("Mini RCON window opened");
            }
            else
            {
                // Bring existing window to front
                miniRconWindow.BringToFront();
                miniRconWindow.Focus();
            }
        }

        private void menuViewSessionHistory_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialog = new Dialogs.SessionViewerDialog(sessionLogger))
                {
                    dialog.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Error opening session viewer", ex);
                MessageBox.Show($"Error opening session viewer: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuViewAlwaysOnTop_CheckedChanged(object sender, EventArgs e)
        {
            this.TopMost = menuViewAlwaysOnTop.Checked;
            Logger.Info($"Always on top: {menuViewAlwaysOnTop.Checked}");
        }

        private void menuOptionsSettings_Click(object sender, EventArgs e)
        {
            ShowSettingsDialog();
        }

        private void menuOptionsColors_Click(object sender, EventArgs e)
        {
            using (var dialog = new Dialogs.ColorSchemeDialog())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.SelectedScheme != null)
                {
                    // Apply the selected color scheme
                    colorSettings = dialog.SelectedScheme.Colors;
                    ApplyColorSettings();
                    SaveColorSettings();

                    AppendLog($"[INFO] Applied color scheme: {dialog.SelectedScheme.Name}");
                }
            }
        }

        private void ShowSettingsDialog()
        {
            using (var settingsDialog = new Dialogs.SettingsDialog(colorSettings))
            {
                if (settingsDialog.ShowDialog() == DialogResult.OK)
                {
                    if (settingsDialog.SettingsChanged)
                    {
                        // Apply the new color settings
                        colorSettings = settingsDialog.ColorSettings;
                        ApplyColorSettings();
                        SaveColorSettings();

                        Logger.Info("Settings saved and applied");
                        MessageBox.Show("Settings have been saved and applied.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void menuOptionsSounds_Click(object sender, EventArgs e)
        {
            using (var dialog = new Dialogs.SoundSettingsDialog(soundManager))
            {
                dialog.ShowDialog(this);
            }
        }

        private void menuHelpDocumentation_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("https://github.com/ACEmulator/ACE/wiki");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to open documentation", ex);
                MessageBox.Show("Failed to open documentation URL.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void menuHelpAbout_Click(object sender, EventArgs e)
        {
            var aboutMessage = "ACE RCON Desktop v0.0.10\n\n" +
                               "Desktop RCON client for ACE (Asheron's Call Emulator) servers\n\n" +
                               "Developer: Ftuoil Xelrash of Darktide\n" +
                               "Copyright © 2025\n\n" +
                               "Built with .NET Framework 4.8";

            MessageBox.Show(aboutMessage, "About ACE RCON Desktop",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateMenuState(bool connected)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<bool>(UpdateMenuState), connected);
                return;
            }

            menuFileConnect.Enabled = !connected;
            menuFileDisconnect.Enabled = connected;
        }
    }
}
