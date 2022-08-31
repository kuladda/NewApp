using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Admin
{
    public class AdminViewModel
    {
        public int RegisterUsers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalTests { get; set; }
        public int TotalAttempetedTest { get; set; }
        public int ExaminationTotal { get; set; }
        public int OrgTotal { get; set; }
        public int EmpTotal { get; set; }
        public int StudentTotal { get; set; }
        public int BloggerTotal { get; set; }
    }
}