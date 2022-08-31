using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.StudyBoard
{
    public class StudyBoardViewModel
    {
        public NA.Data.Models.Course Course { get; set; }       
        public NA.Data.Models.AppUser CurrentUser { get; set; }
    }
}