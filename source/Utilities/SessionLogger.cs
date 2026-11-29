using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace ACE.RCON.Desktop.Utilities
{
    /// <summary>
    /// Logs RCON session activity to files for replay/review
    /// </summary>
    public class SessionLogger
    {
        private const string SessionsDir = "data/sessions";
        private string currentSessionFile;
        private StringBuilder currentSessionBuffer;
        private bool isLogging;
        private DateTime sessionStartTime;
        private string serverAddress;

        public bool IsLogging => isLogging;
        public string CurrentSessionFile => currentSessionFile;

        public SessionLogger()
        {
            currentSessionBuffer = new StringBuilder();
        }

        /// <summary>
        /// Start logging a new session
        /// </summary>
        public void StartSession(string address)
        {
            if (isLogging)
            {
                Logger.Warning("Session logging is already active");
                return;
            }

            try
            {
                serverAddress = SanitizeFilename(address);
                sessionStartTime = DateTime.Now;

                // Create sessions directory if it doesn't exist
                if (!Directory.Exists(SessionsDir))
                {
                    Directory.CreateDirectory(SessionsDir);
                }

                // Create session filename: Session_Address_YYYYMMDD_HHmmss.log
                var timestamp = sessionStartTime.ToString("yyyyMMdd_HHmmss");
                currentSessionFile = Path.Combine(SessionsDir, $"Session_{serverAddress}_{timestamp}.log");

                currentSessionBuffer.Clear();
                isLogging = true;

                // Write session header
                LogLine($"=== ACE RCON Session Log ===");
                LogLine($"Server: {address}");
                LogLine($"Started: {sessionStartTime:yyyy-MM-dd HH:mm:ss}");
                LogLine($"================================\n");

                SaveToFile();
                Logger.Info($"Session logging started: {currentSessionFile}");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to start session logging", ex);
                isLogging = false;
            }
        }

        /// <summary>
        /// Stop logging the current session
        /// </summary>
        public void StopSession()
        {
            if (!isLogging)
            {
                return;
            }

            try
            {
                var sessionEndTime = DateTime.Now;
                var duration = sessionEndTime - sessionStartTime;

                LogLine($"\n================================");
                LogLine($"Session Ended: {sessionEndTime:yyyy-MM-dd HH:mm:ss}");
                LogLine($"Duration: {duration.Hours}h {duration.Minutes}m {duration.Seconds}s");
                LogLine($"================================");

                SaveToFile();

                Logger.Info($"Session logging stopped. Saved to: {currentSessionFile}");
                isLogging = false;
                currentSessionBuffer.Clear();
                currentSessionFile = null;
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to stop session logging", ex);
            }
        }

        /// <summary>
        /// Log a line to the current session
        /// </summary>
        public void LogLine(string line)
        {
            if (!isLogging)
            {
                return;
            }

            try
            {
                var timestamp = DateTime.Now.ToString("HH:mm:ss");
                currentSessionBuffer.AppendLine($"[{timestamp}] {line}");

                // Auto-save every 10 lines
                if (currentSessionBuffer.Length > 5000)
                {
                    SaveToFile();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to log line to session", ex);
            }
        }

        /// <summary>
        /// Flush current buffer to file
        /// </summary>
        private void SaveToFile()
        {
            if (!isLogging || string.IsNullOrEmpty(currentSessionFile))
            {
                return;
            }

            try
            {
                File.AppendAllText(currentSessionFile, currentSessionBuffer.ToString());
                currentSessionBuffer.Clear();
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to save session to file", ex);
            }
        }

        /// <summary>
        /// Get list of all saved sessions
        /// </summary>
        public List<SessionInfo> GetSavedSessions()
        {
            var sessions = new List<SessionInfo>();

            try
            {
                if (!Directory.Exists(SessionsDir))
                {
                    return sessions;
                }

                var files = Directory.GetFiles(SessionsDir, "Session_*.log");

                foreach (var file in files)
                {
                    var info = new FileInfo(file);
                    var filename = Path.GetFileNameWithoutExtension(file);

                    // Parse filename: Session_Address_YYYYMMDD_HHmmss
                    var parts = filename.Split('_');
                    if (parts.Length >= 4)
                    {
                        var address = string.Join("_", parts.Skip(1).Take(parts.Length - 3));
                        var dateStr = parts[parts.Length - 2];
                        var timeStr = parts[parts.Length - 1];

                        DateTime sessionDate = DateTime.MinValue;
                        if (DateTime.TryParseExact($"{dateStr} {timeStr}", "yyyyMMdd HHmmss",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out sessionDate))
                        {
                            sessions.Add(new SessionInfo
                            {
                                FilePath = file,
                                ServerAddress = address,
                                StartTime = sessionDate,
                                FileSize = info.Length,
                                DisplayName = $"{address} - {sessionDate:yyyy-MM-dd HH:mm:ss}"
                            });
                        }
                    }
                }

                // Sort by start time descending (most recent first)
                sessions = sessions.OrderByDescending(s => s.StartTime).ToList();
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to get saved sessions", ex);
            }

            return sessions;
        }

        /// <summary>
        /// Load session content from file
        /// </summary>
        public string LoadSession(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    return File.ReadAllText(filePath);
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to load session: {filePath}", ex);
            }

            return "Error loading session file.";
        }

        /// <summary>
        /// Delete a session file
        /// </summary>
        public bool DeleteSession(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    Logger.Info($"Deleted session: {filePath}");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to delete session: {filePath}", ex);
            }

            return false;
        }

        private string SanitizeFilename(string filename)
        {
            var invalid = Path.GetInvalidFileNameChars();
            foreach (var c in invalid)
            {
                filename = filename.Replace(c, '_');
            }
            return filename.Replace(':', '-').Replace('/', '-');
        }
    }

    public class SessionInfo
    {
        public string FilePath { get; set; }
        public string ServerAddress { get; set; }
        public DateTime StartTime { get; set; }
        public long FileSize { get; set; }
        public string DisplayName { get; set; }

        public override string ToString()
        {
            return DisplayName;
        }
    }
}
