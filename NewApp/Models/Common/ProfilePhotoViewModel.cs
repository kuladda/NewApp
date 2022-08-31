using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Common
{
    public class ProfilePhotoViewModel
    {
        public string PhotoPath { get; set; }
        public string ProfileName { get; set; }
        public NA.Data.Models.AppUser User { get; set; }
    }
}