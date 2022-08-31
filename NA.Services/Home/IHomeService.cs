using System;
using System.Collections.Generic;
using System.Linq;

namespace NA.Services.Home
{
    public interface IHomeService
    {
        List<NA.Data.Models.Test> GetPublishedTest();
        List<NA.Data.Models.Course> GetActiveCourseShowOnHomepage();
        List<NA.Data.Models.TestResult> GetTestResults();
    }
}
