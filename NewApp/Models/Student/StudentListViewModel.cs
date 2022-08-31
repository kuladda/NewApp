using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Student
{
    public class StudentListViewModel
    {
        public StudentListViewModel()
        {
            this.StudentList = new List<NA.Data.Models.Student>();
            this.OrgList = new List<SelectListItem>();
        }
        public List<NA.Data.Models.Student> StudentList { get; set; }
        public int SelectedOrg { get; set; }
        public List<SelectListItem> OrgList { get; set; }
    }
}