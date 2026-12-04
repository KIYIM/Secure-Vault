using System;
using System.Collections.Generic;
using System.Text;

namespace Project_OOD
{
    public class LoginEntry : VaultEntry
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Url { get; set; }

        public LoginEntry(string title, string username, string password, string url)
            : base(title)
        {
            Username = username;
            Password = password;
            Url = url;
        }

        public override string GetDisplayText()
        {
            return Title + " (" + Username + ")";
        }
    }
}