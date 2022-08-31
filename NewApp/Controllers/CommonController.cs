using NA.Services.Account;
using NA.Services.Common;
using NewApp.Libraries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Controllers
{
    public class CommonController : BaseController
    {
        private readonly IDirectoryService _directoryService;
        private readonly ICustomerService _customerService;

        public CommonController()
        {
            this._directoryService = new DirectoryService();
            this._customerService = new NA.Services.Account.CustomerService();
            
        }

        public ActionResult PageNotFound()
        {
            return View();
        }

        public ActionResult ErrorPage()
        {
            return View();
        }

        [AllowAnonymous]
        public JsonResult GetCountry()
        {
            List<NA.Data.Models.Country> stList = _directoryService.GetCountryList();

            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem { Text = "Select State", Value = "0" });
            foreach (var item in stList)
            {
                list.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.Name });
            }

            return Json(list, JsonRequestBehavior.AllowGet);
        }


        [AllowAnonymous]
        public JsonResult GetStateList(int id)
        {
            List<NA.Data.Models.State> stList = _directoryService.GetStateList(id);

            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem { Text = "Select State", Value = "0" });
            foreach (var item in stList)
            {
                list.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.Name });
            }

            return Json(list, JsonRequestBehavior.AllowGet);
        }




        [AllowAnonymous]
        public JsonResult GetDistrictList(int id)
        {

            List<NA.Data.Models.District> stList = _directoryService.GetDistrictList(id);

            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem { Value = "0", Text = "Select District" });
            foreach (var item in stList)
            {
                list.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.Name, Selected = (item.Id == id) });
            }

            return Json(list, JsonRequestBehavior.AllowGet);
        }

        [NewAppAuthorizeAttribute]
        [ChildActionOnly]
        public ActionResult ProfilePhoto()
        {
            NewApp.Models.Common.ProfilePhotoViewModel model = new Models.Common.ProfilePhotoViewModel();
            model.PhotoPath = "~/Content/Images/nophoto.jpg";

            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
            model.ProfileName = "User";
            model.User = user;
            if (user != null)
            {

                if(user.Pictures.Count>0)
                {
                    model.PhotoPath = "~/Content/Images/ProfileImages/" + user.Pictures.LastOrDefault().Path;
                }


                var uProfile = user.Profiles.FirstOrDefault();
                if(uProfile!=null)
                {
                    model.ProfileName = uProfile.FirstName + " " + uProfile.LastName;
                }
            }

            return View(model);
        }

        [ChildActionOnly]
        public ActionResult VerticalMenus()
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

            NewApp.Models.Common.VerticalMenuViewModel model = new Models.Common.VerticalMenuViewModel();
            model.MenuFor = "Guest";

            if (user != null)
            {
                NA.Data.Models.TestDBEntities dbTestContext = new NA.Data.Models.TestDBEntities();
                NA.Data.Models.NewAppAccountDBEntities dbAccou = new NA.Data.Models.NewAppAccountDBEntities();

                if (user.AppRoles.Count(k => k.Name == "Administrator") <= 0)
                {
                    if (user.AppRoles.Count(k => k.Name == "Blogger") > 0)
                    {
                        model.MenuFor = "Blogger";
                    }
                    else
                    {
                        model.MenuFor = "Registered";
                        model.TestAttemptCount = dbTestContext.TestResults.Count(k => k.UserId == user.Id);
                    }
                }
                else
                {
                    model.MenuFor = "Administrator";
                    model.UserCount = dbAccou.AppUsers.Count(k =>k.Active==true && k.Deleted!=true && k.AppRoles.Count(j =>j.Name == "Registered") > 0);
                    model.BloggerCount = dbAccou.AppUsers.Count(k => k.AppRoles.Count(j => j.Name == "Blogger") > 0);
                    model.CourseCount = dbTestContext.Courses.Count(k => k.IsActive == true);
                    model.TestCount = dbTestContext.Tests.Count(k => k.IsPublished == true);
                    model.ExamCount = dbTestContext.Examinations.Count(k => k.IsActive == true);

                    model.OrgCount = dbAccou.Organizations.Count(k => k.IsActive == true);
                    model.StudentCount=dbAccou.Students.Count();
                    model.EmpCount = dbAccou.Employees.Count();

                }
            }
            return View(model);
        }


        [ChildActionOnly]
        public ActionResult VerticalForRegistered()
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

            NewApp.Models.Common.VerticalForRegisteredViewModel model = new Models.Common.VerticalForRegisteredViewModel();
            model.MenuFor = "Guest";

            if (user != null)
            {
                NA.Data.Models.TestDBEntities dbTestContext = new NA.Data.Models.TestDBEntities();
                NA.Data.Models.NewAppAccountDBEntities dbAccou = new NA.Data.Models.NewAppAccountDBEntities();

                model.TestAttemptCount = dbTestContext.TestResults.Count(k => k.UserId == user.Id);
                if (user.AppRoles.Count(k => k.Name == "Administrator") > 0)
                {
                    model.MenuFor = "Administrator";
                }
                else if (user.AppRoles.Count(k => k.Name == "Blogger") > 0)
                {
                    model.MenuFor = "Blogger";
                }
                else if (user.AppRoles.Count(k => k.Name == "Owner") > 0)
                {
                    model.MenuFor = "Owner";
                }
                else if (user.AppRoles.Count(k => k.Name == "Student") > 0)
                {
                    model.MenuFor = "Student";
                }
                else if (user.AppRoles.Count(k => k.Name == "Emplyee") > 0)
                {
                    model.MenuFor = "Emplyee";
                }
                else
                {
                    model.MenuFor = "Registered";
                }
            }
            return View(model);
        }

        
	}
}