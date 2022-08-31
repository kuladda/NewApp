using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.TestBoard
{
    public class TestStartViewModel
    {
        public int TestId { get; set; }
        public int UserId { get; set; }
        public string TestCode { get; set; }
        public string UserName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int TotalQuestion { get; set; }
        public bool IsTimeLimit { get; set; }
        public int TotalTime { get; set; }

        public int QuestionId { get; set; }
    }
}