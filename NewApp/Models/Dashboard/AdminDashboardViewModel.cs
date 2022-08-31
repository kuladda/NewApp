using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Dashboard
{
    public class DashboardViewModel
    {
        public DashboardViewModel()
        {
            this.UserProfile = new NA.Data.Models.Profile();
            this.TestResults = new List<NA.Data.Models.TestResult>();
            this.ListOfDays = new List<SelectListItem>();
        }

        public int SelectedDays { get; set; }
        public List<SelectListItem> ListOfDays { get; set; }
        public string DashboardFor { get; set; }
        public string CurrentDateTime { get; set; }
        public List<NA.Data.Models.TestResult> TestResults { get; set; }
        public NA.Data.Models.Profile UserProfile { get; set; }
    }

    public class BloggerDashboardViewModel
    {
        public int TotalPost { get; set; }
        public int TotalComments { get; set; }
        public int TotalViews { get; set; }
    }

}