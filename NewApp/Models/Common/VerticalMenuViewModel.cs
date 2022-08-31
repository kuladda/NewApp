using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Common
{
    public class VerticalMenuViewModel
    {
        public string MenuFor { get; set; }
        public int CourseCount { get; set; }
        public int TestCount { get; set; }
        public int ExamCount { get; set; }
        public int TestAttemptCount { get; set; }        
        public int BlogCount { get; set; }
        public int UserCount { get; set; }
        public int BloggerCount { get; set; }

        public int OrgCount { get; set; }
        public int EmpCount { get; set; }
        public int StudentCount { get; set; }
    }
}