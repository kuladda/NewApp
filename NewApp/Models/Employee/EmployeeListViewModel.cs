using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Employee
{
    public class EmployeeListViewModel
    {
        public EmployeeListViewModel()
        {
            this.EmployeeList = new List<NA.Data.Models.Employee>();
            this.OrgList = new List<SelectListItem>();
        }
        public List<NA.Data.Models.Employee> EmployeeList { get; set; }
        public int SelectedOrg { get; set; }
        public List<SelectListItem> OrgList { get; set; }
    }
}