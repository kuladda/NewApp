using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Student
{
    public class StudentInfoViewModel
    {
        public StudentInfoViewModel()
        {
            this.Student = new NA.Data.Models.Student();
        }
        public NA.Data.Models.Student Student { get; set; }
    }
}