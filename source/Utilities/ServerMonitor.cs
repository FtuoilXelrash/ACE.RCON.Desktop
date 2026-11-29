using System;
using System.Threading;
using System.Threading.Tasks;
using ACE.RCON.Desktop.RCON;
using ACE.RCON.Desktop.RCON.Models;

namespace ACE.RCON.Desktop.Utilities
{
    /// <summary>
    /// Monitors server status and raises events for alerts
    /// </summary>
    public class ServerMonitor
    {
        private AceRconClient rconClient;
        private CancellationTokenSource monitorCts;
        private bool isMonitoring;

        // Monitoring settings
        public int MonitorIntervalSeconds { get; set; } = 30;
        public bool AlertOnServerDown { get; set; } = true;
        public bool AlertOnPlayerJoin { get; set; } = true;
        public bool AlertOnPlayerLeave { get; set; } = true;
        public int LowPlayerThreshold { get; set; } = 5;

        // Last known state
        private bool wasServerOnline = false;
        private int lastPlayerCount = 0;

        // Events
        public event EventHandler<ServerStatusChangedEventArgs> ServerStatusChanged;
        public event EventHandler<PlayerCountChangedEventArgs> PlayerCountChanged;
        public event EventHandler<string> AlertRaised;

        public ServerMonitor()
        {
        }

        public void StartMonitoring(AceRconClient client)
        {
            if (isMonitoring)
            {
                Logger.Warning("Server monitoring is already running");
                return;
            }

            rconClient = client;
            monitorCts = new CancellationTokenSource();
            isMonitoring = true;

            Task.Run(() => MonitorLoop(monitorCts.Token));
            Logger.Info("Server monitoring started");
        }

        public void StopMonitoring()
        {
            if (!isMonitoring)
            {
                return;
            }

            isMonitoring = false;
            monitorCts?.Cancel();
            Logger.Info("Server monitoring stopped");
        }

        private async Task MonitorLoop(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested && isMonitoring)
            {
                try
                {
                    await CheckServerStatus(cancellationToken);
                    await Task.Delay(MonitorIntervalSeconds * 1000, cancellationToken);
                }
                catch (TaskCanceledException)
                {
                    // Expected when stopping
                    break;
                }
                catch (Exception ex)
                {
                    Logger.Error("Error in server monitoring loop", ex);
                    await Task.Delay(5000, cancellationToken); // Wait before retrying
                }
            }
        }

        private async Task CheckServerStatus(CancellationToken cancellationToken)
        {
            if (rconClient == null || !rconClient.IsAuthenticated)
            {
                if (wasServerOnline)
                {
                    // Server went offline
                    wasServerOnline = false;
                    OnServerStatusChanged(false);

                    if (AlertOnServerDown)
                    {
                        OnAlertRaised("Server connection lost");
                    }
                }
                return;
            }

            try
            {
                // Get server status
                var statusResponse = await rconClient.SendCommandAsync("status", cancellationToken);

                if (statusResponse != null && statusResponse.IsSuccess)
                {
                    // Server is online
                    if (!wasServerOnline)
                    {
                        wasServerOnline = true;
                        OnServerStatusChanged(true);
                        OnAlertRaised("Server connection established");
                    }

                    // Parse player count from response
                    // Expected format: "Players: X/Y"
                    var playerCount = ParsePlayerCount(statusResponse.Message);

                    if (playerCount != lastPlayerCount)
                    {
                        var oldCount = lastPlayerCount;
                        lastPlayerCount = playerCount;

                        OnPlayerCountChanged(oldCount, playerCount);

                        // Check for player join/leave alerts
                        if (playerCount > oldCount && AlertOnPlayerJoin)
                        {
                            OnAlertRaised($"Player joined (now {playerCount} online)");
                        }
                        else if (playerCount < oldCount && AlertOnPlayerLeave)
                        {
                            OnAlertRaised($"Player left (now {playerCount} online)");
                        }

                        // Check low player threshold
                        if (playerCount > 0 && playerCount <= LowPlayerThreshold)
                        {
                            OnAlertRaised($"Low player count: {playerCount}");
                        }
                    }
                }
                else
                {
                    // Command failed, treat as offline
                    if (wasServerOnline)
                    {
                        wasServerOnline = false;
                        OnServerStatusChanged(false);

                        if (AlertOnServerDown)
                        {
                            OnAlertRaised("Server not responding");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Error checking server status", ex);

                if (wasServerOnline)
                {
                    wasServerOnline = false;
                    OnServerStatusChanged(false);

                    if (AlertOnServerDown)
                    {
                        OnAlertRaised($"Server check failed: {ex.Message}");
                    }
                }
            }
        }

        private int ParsePlayerCount(string statusMessage)
        {
            try
            {
                // Look for "Players: X/Y" pattern
                var lines = statusMessage.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {
                    if (line.Contains("Players:") || line.Contains("players"))
                    {
                        // Extract the first number
                        var parts = line.Split(new[] { ':', '/' }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (var part in parts)
                        {
                            if (int.TryParse(part.Trim(), out int count))
                            {
                                return count;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Error parsing player count", ex);
            }

            return 0;
        }

        protected virtual void OnServerStatusChanged(bool isOnline)
        {
            ServerStatusChanged?.Invoke(this, new ServerStatusChangedEventArgs { IsOnline = isOnline });
        }

        protected virtual void OnPlayerCountChanged(int oldCount, int newCount)
        {
            PlayerCountChanged?.Invoke(this, new PlayerCountChangedEventArgs
            {
                OldCount = oldCount,
                NewCount = newCount
            });
        }

        protected virtual void OnAlertRaised(string message)
        {
            Logger.Info($"[ALERT] {message}");
            AlertRaised?.Invoke(this, message);
        }
    }

    public class ServerStatusChangedEventArgs : EventArgs
    {
        public bool IsOnline { get; set; }
    }

    public class PlayerCountChangedEventArgs : EventArgs
    {
        public int OldCount { get; set; }
        public int NewCount { get; set; }
    }
}
