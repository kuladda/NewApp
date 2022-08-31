using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Test
{
    public class AttemptedTestsViewModel
    {
        public AttemptedTestsViewModel()
        {
            this.TestList = new List<SelectListItem>();
            this.TestResultList = new List<NA.Data.Models.TestResult>();
        }
        public int SelectedTest { get; set; }
        public string IsFor { get; set; }
        public List<NA.Data.Models.TestResult> TestResultList { get; set; }
        public List<SelectListItem> TestList { get; set; }
    }
}