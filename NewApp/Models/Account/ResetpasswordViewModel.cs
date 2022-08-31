using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Account
{
    public class ResetpasswordViewModel
    {
        public string Password { get; set; }
        public string Confrimpassword { get; set; }
        public string UserName { get; set; }
    }
}