using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Test
{
    public class TestEngineViewModel
    {
        public bool IsTestStarted { get; set; }
        public int TestResultId { get; set; }
        public int TestId { get; set; }
        public int CurrentDisplayOrder { get; set; }
        public NA.Data.Models.TestResult TestResult { get; set; }
        public NA.Data.Models.Test Test { get; set; }
    }
}