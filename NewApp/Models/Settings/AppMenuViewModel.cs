using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Settings
{
    public class AppMenuViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CountTitle { get; set; }
        public string ActionTitle { get; set; }
        public string ControllerTitle { get; set; }
        public string FaFont { get; set; }
        public string ImgPath { get; set; }
        public bool IsShowImage { get; set; }
        public HttpPostedFileBase file { get; set; }
    }
}