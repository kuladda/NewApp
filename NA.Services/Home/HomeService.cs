using System;
using System.Collections.Generic;
using System.Linq;


namespace NA.Services.Home
{
    public class HomeService:IHomeService
    {
        #region Fields

        private readonly NA.Data.Models.TestDBEntities dbContext;

        #endregion
        public HomeService()
        {
            this.dbContext = new Data.Models.TestDBEntities();
        }
        public List<Data.Models.Test> GetPublishedTest()
        {
            return dbContext.Tests.Where(k => k.IsActive == true && k.IsPublished == true).OrderByDescending(k=>k.Id).ToList();
        }

        public List<NA.Data.Models.TestResult> GetTestResults()
        {
            return dbContext.TestResults.OrderByDescending(k => k.Id).ToList();
        }

       public List<NA.Data.Models.Course> GetActiveCourseShowOnHomepage()
        {
            return dbContext.Courses.Where(k => k.IsActive == true && k.IsShowOnHomePage == true).OrderByDescending(k=>k.Id).ToList();
        }
    }
}
