using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ACE.RCON.Desktop.Models;
using Newtonsoft.Json;

namespace ACE.RCON.Desktop.Utilities
{
    /// <summary>
    /// Manages command macros/favorites
    /// </summary>
    public class MacroManager
    {
        private const string MacrosFile = "data/macros.json";
        private const int MaxMacros = 100;

        private List<CommandMacro> macros;

        public MacroManager()
        {
            macros = new List<CommandMacro>();
            LoadMacros();
        }

        /// <summary>
        /// Gets all macros sorted by usage
        /// </summary>
        public List<CommandMacro> GetMacros()
        {
            return macros.OrderByDescending(m => m.UseCount).ThenByDescending(m => m.LastUsed).ToList();
        }

        /// <summary>
        /// Gets a macro by name
        /// </summary>
        public CommandMacro GetMacro(string name)
        {
            return macros.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Saves a new macro or updates existing one
        /// </summary>
        public bool SaveMacro(CommandMacro macro)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(macro.Name))
                {
                    Logger.Warning("Cannot save macro with empty name");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(macro.Command))
                {
                    Logger.Warning("Cannot save macro with empty command");
                    return false;
                }

                // Check if macro already exists
                var existing = macros.FirstOrDefault(m =>
                    m.Name.Equals(macro.Name, StringComparison.OrdinalIgnoreCase));

                if (existing != null)
                {
                    // Update existing macro
                    existing.Command = macro.Command;
                    existing.Description = macro.Description;
                }
                else
                {
                    // Check max macros limit
                    if (macros.Count >= MaxMacros)
                    {
                        Logger.Warning($"Maximum macro limit ({MaxMacros}) reached");
                        return false;
                    }

                    // Add new macro
                    macros.Add(macro);
                }

                SaveMacros();
                Logger.Info($"Macro saved: {macro.Name}");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to save macro: {macro.Name}", ex);
                return false;
            }
        }

        /// <summary>
        /// Deletes a macro by name
        /// </summary>
        public bool DeleteMacro(string name)
        {
            try
            {
                var macro = macros.FirstOrDefault(m =>
                    m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

                if (macro == null)
                {
                    Logger.Warning($"Macro not found: {name}");
                    return false;
                }

                macros.Remove(macro);
                SaveMacros();
                Logger.Info($"Macro deleted: {name}");
                return true;
            }
            catch (Exception ex)
            {
                Logger.Error($"Failed to delete macro: {name}", ex);
                return false;
            }
        }

        /// <summary>
        /// Updates the last used timestamp and increments use count
        /// </summary>
        public void IncrementUsage(string name)
        {
            var macro = GetMacro(name);
            if (macro != null)
            {
                macro.LastUsed = DateTime.Now;
                macro.UseCount++;
                SaveMacros();
            }
        }

        /// <summary>
        /// Checks if a macro name already exists
        /// </summary>
        public bool MacroExists(string name)
        {
            return macros.Any(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        private void LoadMacros()
        {
            try
            {
                if (!File.Exists(MacrosFile))
                {
                    Logger.Info("No macros file found, starting fresh");
                    CreateDefaultMacros();
                    return;
                }

                var json = File.ReadAllText(MacrosFile);
                var loadedMacros = JsonConvert.DeserializeObject<List<CommandMacro>>(json);

                if (loadedMacros != null)
                {
                    macros = loadedMacros;
                    Logger.Info($"Loaded {macros.Count} macro(s)");
                }
                else
                {
                    CreateDefaultMacros();
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to load macros", ex);
                CreateDefaultMacros();
            }
        }

        private void SaveMacros()
        {
            try
            {
                var dataDir = Path.GetDirectoryName(MacrosFile);
                if (!Directory.Exists(dataDir))
                {
                    Directory.CreateDirectory(dataDir);
                }

                var json = JsonConvert.SerializeObject(macros, Formatting.Indented);
                File.WriteAllText(MacrosFile, json);
                Logger.Debug("Macros saved");
            }
            catch (Exception ex)
            {
                Logger.Error("Failed to save macros", ex);
            }
        }

        private void CreateDefaultMacros()
        {
            macros = new List<CommandMacro>
            {
                new CommandMacro("Server Status", "status", "Get server status information"),
                new CommandMacro("List Players", "listplayers", "Show all online players"),
                new CommandMacro("Server Info", "hello", "Display server information"),
                new CommandMacro("Show Uptime", "uptime", "Display server uptime"),
                new CommandMacro("Save World", "save", "Save the world state")
            };
            SaveMacros();
        }
    }
}
