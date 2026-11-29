using System;

namespace ACE.RCON.Desktop.Models
{
    /// <summary>
    /// Represents a saved server connection profile
    /// </summary>
    public class ConnectionProfile
    {
        public string ProfileName { get; set; }
        public string Address { get; set; }
        public int Port { get; set; }
        public string Password { get; set; }
        public string AccountName { get; set; }
        public bool UseTcp { get; set; }
        public DateTime LastUsed { get; set; }

        public ConnectionProfile()
        {
            ProfileName = "Default";
            Address = "127.0.0.1";
            Port = 9005;
            Password = "";
            AccountName = "";
            UseTcp = false;
            LastUsed = DateTime.Now;
        }

        public ConnectionProfile(string name, string address, int port, string password, string accountName, bool useTcp)
        {
            ProfileName = name;
            Address = address;
            Port = port;
            Password = password;
            AccountName = accountName;
            UseTcp = useTcp;
            LastUsed = DateTime.Now;
        }

        public override string ToString()
        {
            return ProfileName;
        }

        public ConnectionProfile Clone()
        {
            return new ConnectionProfile
            {
                ProfileName = this.ProfileName,
                Address = this.Address,
                Port = this.Port,
                Password = this.Password,
                AccountName = this.AccountName,
                UseTcp = this.UseTcp,
                LastUsed = this.LastUsed
            };
        }
    }
}
