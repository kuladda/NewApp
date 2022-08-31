using NewApp.Libraries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Controllers
{
    public class AdminController : BaseController
    {
        private readonly NA.Data.Models.TestDBEntities dbTestContext;
        private readonly NA.Data.Models.NewAppAccountDBEntities dbAccountContext;
        private readonly NA.Data.Models.BlogDBEntities dbBlogContext;

        public AdminController()
        {
            this.dbTestContext = new NA.Data.Models.TestDBEntities();
            this.dbAccountContext = new NA.Data.Models.NewAppAccountDBEntities();
            this.dbBlogContext = new NA.Data.Models.BlogDBEntities();
        }

        [NewAppAuthorizeAttribute]
        //
        // GET: /Admin/
        public ActionResult Index()
        {
            var user = dbAccountContext.AppUsers.FirstOrDefault(k => k.Username == HttpContext.User.Identity.Name);

            if (user.AppRoles.Count(k => k.Name == "Administrator") <= 0 && user.AppRoles.Count(k => k.Name == "Owner") <=0)
            {
                AddNotification(NotifyType.Error, "You do not have permission to access this feature. Please contact to admin of the system!", true);
                return RedirectToAction("Index","Dashboard");
            }

            var model = new Models.Admin.AdminViewModel
            {
                RegisterUsers = dbAccountContext.AppUsers.Count(k => k.AppRoles.Count(j => j.Name == "Registered") > 0),
                TotalCourses = dbTestContext.Courses.Count(k => k.IsActive == true),
                TotalTests = dbTestContext.Tests.Count(k => k.IsPublished == true),
                ExaminationTotal = dbTestContext.Examinations.Count(k => k.IsActive == true),
                BloggerTotal = dbBlogContext.Blog_Author.Count(k => k.IsActive == true),
                OrgTotal = dbAccountContext.Organizations.Count(k => k.IsActive == true),
                StudentTotal = dbAccountContext.Students.Count(),
                EmpTotal = dbAccountContext.Employees.Count(),
                TotalAttempetedTest = dbTestContext.TestResults.Count()
            };

            return View(model);
        }
	}
}