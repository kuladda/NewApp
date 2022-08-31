using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Home
{
    public class HomeViewModel
    {
        public HomeViewModel()
        {
            this.Courses = new List<NA.Data.Models.Course>();
            this.Examinations = new List<NA.Data.Models.Examination>();
            this.Tests = new List<NA.Data.Models.Test>();
        }
        public List<NA.Data.Models.Course> Courses { get; set; }
        public List<NA.Data.Models.Examination> Examinations { get; set; }
        public List<NA.Data.Models.Test> Tests { get; set; }
        public int TestAttempted { get; set; }
        public int QuestionAttempted { get; set; }
    }
}