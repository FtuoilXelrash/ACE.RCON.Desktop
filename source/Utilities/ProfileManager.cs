using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ACE.RCON.Desktop.Models;
using Newtonsoft.Json;

namespace ACE.RCON.Desktop.Utilities
{
    /// <summary>
    /// Manages connection profiles
    /// </summary>
    public class ProfileManager
    {
        private const string ProfilesFile = "data/profiles.json";
        private const int MaxProfiles = 50;

        private List<ConnectionProfile> profiles;
        private string lastUsedProfileName;

        public ProfileManager()
        {
            profiles = new List<ConnectionProfile>();
            LoadProfiles();
        }

        /// <summary>
        /// Gets all profiles sorted by last used
        /// </summary>
        public List<ConnectionProfile> GetProfiles()
        {
            return profiles.OrderByDescending(p => p.LastUsed).ToList();
        }

        /// <summary>
        /// Gets a profile by name
        /// </summary>
        public ConnectionProfile GetProfile(string name)
        {
            return profiles.FirstOrDefault(p => p.ProfileName.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Gets the last used profile
        /// </summary>
        public ConnectionProfile GetLastUsedProfile()
        {
            if (!string.IsNullOrEmpty(lastUsedProfileName))
            {
                var profile = GetProfile(lastUsedProfileName);
                if (profile != null)
                    return profile;
            }

            return profiles.OrderByDescending(p => p.LastUsed).FirstOrDefault();
        }

        /// <summary>
        /// Saves a new profile or updates existing one
        /// </summary>
        public bool SaveProfile(ConnectionProfile profile)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(profile.ProfileName))
                {
                    Logger.Warning("Cannot save profile with empty name");
                    return false;
                }

                // Check if profile already exists
                var existing = profiles.FirstOrDefault(p =>
                    p.ProfileName.Equals(profile.ProfileName, StringComparison.OrdinalIgnoreCase));

                if (existing != null)
                {
                    // Update existing profile
                    existing.Address = profile.Address;
                    existing.Port = profile.Port;
                    existing.Password = profile.Password;
                    existing.AccountName = profile.AccountName;
                    existing.UseTcp = profile.UseTcp;
                    existing.LastUsed = DateTime.Now;
                }
                else
                {
                    // Check max profiles limit
                    if (profiles.Count >= MaxProfiles)
                    {
                        Logger.Warning($"Maximum profile limit ({MaxProfiles}) reached");
                        return false;
                    }

                    // Add new profile
                    profile.LastUsed = DateTime.Now;
                    profiles.Add(profile);
                }

                lastUsedProfileName = profile.ProfileName;
                SaveProfiles();
                Logger.Info($"Profile saved: {profile.ProfileName}");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to save profile: {profile.ProfileName}", ex);
                return false;
            }
        }

        /// <summary>
        /// Deletes a profile by name
        /// </summary>
        public bool DeleteProfile(string name)
        {
            try
            {
                var profile = profiles.FirstOrDefault(p =>
                    p.ProfileName.Equals(name, StringComparison.OrdinalIgnoreCase));

                if (profile == null)
                {
                    Logger.Warning($"Profile not found: {name}");
                    return false;
                }

                profiles.Remove(profile);

                if (lastUsedProfileName == name)
                    lastUsedProfileName = null;

                SaveProfiles();
                Logger.Info($"Profile deleted: {name}");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to delete profile: {name}", ex);
                return false;
            }
        }

        /// <summary>
        /// Updates the last used timestamp for a profile
        /// </summary>
        public void UpdateLastUsed(string name)
        {
            var profile = GetProfile(name);
            if (profile != null)
            {
                profile.LastUsed = DateTime.Now;
                lastUsedProfileName = name;
                SaveProfiles();
            }
        }

        /// <summary>
        /// Checks if a profile name already exists
        /// </summary>
        public bool ProfileExists(string name)
        {
            return profiles.Any(p => p.ProfileName.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        private void LoadProfiles()
        {
            try
            {
                if (!File.Exists(ProfilesFile))
                {
                    Logger.Info("No profiles file found, starting fresh");
                    CreateDefaultProfile();
                    return;
                }

                var json = File.ReadAllText(ProfilesFile);
                var data = JsonConvert.DeserializeObject<ProfileData>(json);

                if (data != null)
                {
                    profiles = data.Profiles ?? new List<ConnectionProfile>();
                    lastUsedProfileName = data.LastUsedProfileName;
                    Logger.Info($"Loaded {profiles.Count} profile(s)");
                }
                else
                {
                    CreateDefaultProfile();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load profiles", ex);
                CreateDefaultProfile();
            }
        }

        private void SaveProfiles()
        {
            try
            {
                var dataDir = Path.GetDirectoryName(ProfilesFile);
                if (!Directory.Exists(dataDir))
                {
                    Directory.CreateDirectory(dataDir);
                }

                var data = new ProfileData
                {
                    Profiles = profiles,
                    LastUsedProfileName = lastUsedProfileName
                };

                var json = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(ProfilesFile, json);
                Logger.Debug("Profiles saved");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to save profiles", ex);
            }
        }

        private void CreateDefaultProfile()
        {
            profiles = new List<ConnectionProfile>
            {
                new ConnectionProfile("Local Server", "127.0.0.1", 9005, "", "", false)
            };
            lastUsedProfileName = "Local Server";
            SaveProfiles();
        }

        private class ProfileData
        {
            public List<ConnectionProfile> Profiles { get; set; }
            public string LastUsedProfileName { get; set; }
        }
    }
}
