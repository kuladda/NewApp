using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Test
{
    public class TestQuestionListViewModel
    {
        public TestQuestionListViewModel()
        {
            this.TestGroupList = new List<SelectListItem>();
            this.QuestionList = new List<NA.Data.Models.Question>();            
        }

        public NA.Data.Models.Test Test { get; set; }

        public List<NA.Data.Models.Question> QuestionList { get; set; }
        public int SelectedTestGroup { get; set; }
        public List<SelectListItem> TestGroupList { get; set; }
    }
}