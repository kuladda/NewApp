using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Settings
{
    public class AdsViewModel
    {
        public int Id { get; set; }
        public string Publisher { get; set; }
        public string Subject { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
        public bool IsHorizontal { get; set; }
        public bool IsCodeAvailable { get; set; }
        [AllowHtml]
        public string Link { get; set; }
        [AllowHtml]
        public string HtmlCode { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsSquare { get; set; }
        public bool IsMailable { get; set; }
    }
}