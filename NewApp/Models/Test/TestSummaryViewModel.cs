using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Test
{
    public class TestSummaryViewModel
    {
        public int TestResultid { get; set; }

        public NA.Data.Models.TestResult TestResult { get; set; }
        public int TotalCorrectQuestions { get; set; }
        public int TotalWorngQuestions { get; set; }
    }
}