using NA.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Account
{
    public class ManageUserViewModel
    {
        public ManageUserViewModel()
        {
            this.UserRoles = new List<SelectListItem>();
            this.UserList = new List<AppUser>();            
        }

        public List<AppUser> UserList { get; set; }
        public string SelectedRole { get; set; }
        public List<SelectListItem> UserRoles { get; set; }
    }
}