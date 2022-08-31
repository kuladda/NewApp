using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Settings
{
    public class EmailAccountViewModel
    {
        public int Id { get; set; }
        public string DisplayName { get; set; }
        public string Email { get; set; }
        public string Host { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ConfirmedPassword { get; set; }
        public int Port { get; set; }

        public bool IsEnableSsl { get; set; }
        public bool IsUseDefaultCredentials { get; set; }
        public int AddedById { get; set; }
        public string AddedBy { get; set; }
        public bool IsDefault { get; set; }

        public int SentMailCount { get; set; }
    }

    public class EmailLogViewModel
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Ads { get; set; }
        public string EmailAccount { get; set; }
        public DateTime SendDate { get; set; }
    }

}