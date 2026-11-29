using System;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;

namespace ACE.RCON.Desktop.Utilities
{
    /// <summary>
    /// Manages sound notifications for events
    /// </summary>
    public class SoundManager
    {
        // Windows system sounds via MessageBeep
        [DllImport("user32.dll")]
        private static extern bool MessageBeep(uint type);

        private const uint MB_ICONASTERISK = 0x00000040;
        private const uint MB_ICONEXCLAMATION = 0x00000030;
        private const uint MB_ICONERROR = 0x00000010;
        private const uint MB_ICONQUESTION = 0x00000020;
        private const uint MB_OK = 0x00000000;

        private bool enableSounds = true;
        private bool enablePlayerLoginSound = true;
        private bool enablePlayerLogoffSound = true;
        private bool enableErrorSound = true;
        private bool enableConnectionSound = true;
        private bool enableCommandSound = false;
        private int volume = 100;

        public bool SoundsEnabled
        {
            get => enableSounds;
            set => enableSounds = value;
        }

        public bool EnableSounds
        {
            get => enableSounds;
            set => enableSounds = value;
        }

        public int Volume
        {
            get => volume;
            set => volume = Math.Max(0, Math.Min(100, value));
        }

        public bool EnablePlayerLoginSound
        {
            get => enablePlayerLoginSound;
            set => enablePlayerLoginSound = value;
        }

        public bool EnablePlayerLogoffSound
        {
            get => enablePlayerLogoffSound;
            set => enablePlayerLogoffSound = value;
        }

        public bool EnableErrorSound
        {
            get => enableErrorSound;
            set => enableErrorSound = value;
        }

        public bool EnableConnectionSound
        {
            get => enableConnectionSound;
            set => enableConnectionSound = value;
        }

        public bool EnableCommandSound
        {
            get => enableCommandSound;
            set => enableCommandSound = value;
        }

        /// <summary>
        /// Play sound for player login event
        /// </summary>
        public void PlayPlayerLogin()
        {
            if (enableSounds && enablePlayerLoginSound)
            {
                try
                {
                    MessageBeep(MB_ICONASTERISK);
                }
                catch (Exception ex)
                {
                    Logger.Debug($"Failed to play player login sound: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Play sound for player logoff event
        /// </summary>
        public void PlayPlayerLogoff()
        {
            if (enableSounds && enablePlayerLogoffSound)
            {
                try
                {
                    MessageBeep(MB_OK);
                }
                catch (Exception ex)
                {
                    Logger.Debug($"Failed to play player logoff sound: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Play sound for error event
        /// </summary>
        public void PlayError()
        {
            if (enableSounds && enableErrorSound)
            {
                try
                {
                    MessageBeep(MB_ICONERROR);
                }
                catch (Exception ex)
                {
                    Logger.Debug($"Failed to play error sound: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Play sound for connection event
        /// </summary>
        public void PlayConnection()
        {
            if (enableSounds && enableConnectionSound)
            {
                try
                {
                    MessageBeep(MB_ICONEXCLAMATION);
                }
                catch (Exception ex)
                {
                    Logger.Debug($"Failed to play connection sound: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Play sound for command sent event
        /// </summary>
        public void PlayCommand()
        {
            if (enableSounds && enableCommandSound)
            {
                try
                {
                    MessageBeep(MB_OK);
                }
                catch (Exception ex)
                {
                    Logger.Debug($"Failed to play command sound: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Play a generic notification sound
        /// </summary>
        public void PlayNotification()
        {
            if (enableSounds)
            {
                try
                {
                    SystemSounds.Asterisk.Play();
                }
                catch (Exception ex)
                {
                    Logger.Debug($"Failed to play notification sound: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Play warning sound
        /// </summary>
        public void PlayWarning()
        {
            if (enableSounds)
            {
                try
                {
                    MessageBeep(MB_ICONEXCLAMATION);
                }
                catch (Exception ex)
                {
                    Logger.Debug($"Failed to play warning sound: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Load sound settings from configuration
        /// </summary>
        public void LoadSettings()
        {
            try
            {
                const string soundFile = "data/sounds.json";

                if (!File.Exists(soundFile))
                {
                    Logger.Info("No sound settings file found, using defaults");
                    return;
                }

                var json = File.ReadAllText(soundFile);
                var settings = Newtonsoft.Json.JsonConvert.DeserializeObject<SoundSettings>(json);

                if (settings != null)
                {
                    enableSounds = settings.EnableSounds;
                    enablePlayerLoginSound = settings.EnablePlayerLoginSound;
                    enablePlayerLogoffSound = settings.EnablePlayerLogoffSound;
                    enableErrorSound = settings.EnableErrorSound;
                    enableConnectionSound = settings.EnableConnectionSound;
                    enableCommandSound = settings.EnableCommandSound;
                    volume = settings.Volume;

                    Logger.Info("Sound settings loaded");
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load sound settings, using defaults", ex);
            }
        }

        /// <summary>
        /// Save sound settings to configuration
        /// </summary>
        public void SaveSettings()
        {
            try
            {
                const string soundFile = "data/sounds.json";
                var dataDir = Path.GetDirectoryName(soundFile);

                if (!Directory.Exists(dataDir))
                {
                    Directory.CreateDirectory(dataDir);
                }

                var settings = new SoundSettings
                {
                    EnableSounds = enableSounds,
                    EnablePlayerLoginSound = enablePlayerLoginSound,
                    EnablePlayerLogoffSound = enablePlayerLogoffSound,
                    EnableErrorSound = enableErrorSound,
                    EnableConnectionSound = enableConnectionSound,
                    EnableCommandSound = enableCommandSound,
                    Volume = volume
                };

                var json = Newtonsoft.Json.JsonConvert.SerializeObject(settings, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(soundFile, json);
                Logger.Info("Sound settings saved");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to save sound settings", ex);
            }
        }

        private class SoundSettings
        {
            public bool EnableSounds { get; set; } = true;
            public bool EnablePlayerLoginSound { get; set; } = true;
            public bool EnablePlayerLogoffSound { get; set; } = true;
            public bool EnableErrorSound { get; set; } = true;
            public bool EnableConnectionSound { get; set; } = true;
            public bool EnableCommandSound { get; set; } = false;
            public int Volume { get; set; } = 100;
        }
    }
}
