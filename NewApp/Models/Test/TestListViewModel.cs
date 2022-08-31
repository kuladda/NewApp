using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Test
{
    public class TestListViewModel
    {
        public TestListViewModel()
        {
            this.CourseList = new List<SelectListItem>();
            this.TestList = new List<NA.Data.Models.Test>();            
        }

        public List<NA.Data.Models.Test> TestList { get; set; }
        public int SelectedCourse { get; set; }
        public List<SelectListItem> CourseList { get; set; }
    }
}