using System;

namespace ACE.RCON.Desktop.Models
{
    /// <summary>
    /// Represents a saved command macro/favorite
    /// </summary>
    public class CommandMacro
    {
        public string Name { get; set; }
        public string Command { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime LastUsed { get; set; }
        public int UseCount { get; set; }

        public CommandMacro()
        {
            CreatedDate = DateTime.Now;
            LastUsed = DateTime.Now;
            UseCount = 0;
        }

        public CommandMacro(string name, string command, string description = "")
        {
            Name = name;
            Command = command;
            Description = description;
            CreatedDate = DateTime.Now;
            LastUsed = DateTime.Now;
            UseCount = 0;
        }

        public override string ToString()
        {
            return Name;
        }

        public CommandMacro Clone()
        {
            return new CommandMacro
            {
                Name = this.Name,
                Command = this.Command,
                Description = this.Description,
                CreatedDate = this.CreatedDate,
                LastUsed = this.LastUsed,
                UseCount = this.UseCount
            };
        }
    }
}
