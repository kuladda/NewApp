using NewApp.Libraries;
using NewApp.Models.Test;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NewApp.Extensions;

namespace NewApp.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly NA.Data.Models.TestDBEntities dbTestContext;
        private readonly NA.Data.Models.NewAppAccountDBEntities dbAccountContext;
        private readonly NA.Data.Models.BlogDBEntities dbBlogContext;

        public DashboardController()
        {
            this.dbTestContext = new NA.Data.Models.TestDBEntities();
            this.dbAccountContext = new NA.Data.Models.NewAppAccountDBEntities();
            this.dbBlogContext = new NA.Data.Models.BlogDBEntities();
        }
        //
        // GET: /Dashboard/

        [NewAppAuthorizeAttribute]
        public ActionResult Index()
        {
            var user = dbAccountContext.AppUsers.FirstOrDefault(k=>k.Username==HttpContext.User.Identity.Name);
            var model = new Models.Dashboard.DashboardViewModel();

            if (user.AppRoles.Count(k => k.Name == "Administrator") > 0)
            {
                model.DashboardFor = "Administrator";
            }
            
            if (user.AppRoles.Count(k => k.Name == "Blogger") > 0)
            {
                if(string.IsNullOrEmpty(model.DashboardFor))
                {
                    model.DashboardFor = "Blogger";
                }
                else
                {
                    model.DashboardFor = model.DashboardFor+",Blogger";
                }
                
            }
            if (user.AppRoles.Count(k => k.Name == "Owner") > 0)
            {
                if (string.IsNullOrEmpty(model.DashboardFor))
                {
                    model.DashboardFor = "Owner";
                }
                else
                {
                    model.DashboardFor = model.DashboardFor + ",Owner";
                }
            }
            if (user.AppRoles.Count(k => k.Name == "Student") > 0)
            {
                if (string.IsNullOrEmpty(model.DashboardFor))
                {
                    model.DashboardFor = "Student";
                }
                else
                {
                    model.DashboardFor = model.DashboardFor + ",Student";
                }
            }
            if (user.AppRoles.Count(k => k.Name == "Emplyee") > 0)
            {
                if (string.IsNullOrEmpty(model.DashboardFor))
                {
                    model.DashboardFor = "Emplyee";
                }
                else
                {
                    model.DashboardFor = model.DashboardFor + ",Emplyee";
                }
            }
            if (user.AppRoles.Count(k => k.Name == "Registered") > 0)
            {
                if (string.IsNullOrEmpty(model.DashboardFor))
                {
                    model.DashboardFor = "Registered";
                }
                else
                {
                    model.DashboardFor = model.DashboardFor + ",Registered";
                }
            }

            if(user.Profiles.Count>0)
                model.UserProfile = user.Profiles.FirstOrDefault();

            model.CurrentDateTime = DateTime.UtcNow.ConvertToLocalUserDateTime().ToString();

            DateTime dt = DateTime.Now;

            model.TestResults = dbTestContext.TestResults.Where(k => k.UserId == user.Id && k.TestAssignOn!=null && k.TestAssignOn.Value.Day==dt.Day && k.TestAssignOn.Value.Month==dt.Month && k.TestAssignOn.Value.Year==dt.Year).OrderByDescending(k=>k.Id).ToList();

            model.ListOfDays.Add(new SelectListItem { Text = "Today", Value = "0" });
            model.ListOfDays.Add(new SelectListItem { Text = "Last 7 Days", Value = "7" });
            model.ListOfDays.Add(new SelectListItem { Text = "Last 30 Days", Value = "30" });
            model.ListOfDays.Add(new SelectListItem { Text = "All Days", Value = "-1" });
          
            return View(model);
        }

        [NewAppAuthorizeAttribute]
        [HttpPost]
        public ActionResult Index(Models.Dashboard.DashboardViewModel model)
        {
            var user = dbAccountContext.AppUsers.FirstOrDefault(k => k.Username == HttpContext.User.Identity.Name);
           
            if (user.AppRoles.Count(k => k.Name == "Administrator") > 0)
            {
                model.DashboardFor = "Administrator";
            }

            if (user.AppRoles.Count(k => k.Name == "Blogger") > 0)
            {
                if (string.IsNullOrEmpty(model.DashboardFor))
                {
                    model.DashboardFor = "Blogger";
                }
                else
                {
                    model.DashboardFor = model.DashboardFor + ",Blogger";
                }

            }
            if (user.AppRoles.Count(k => k.Name == "Owner") > 0)
            {
                if (string.IsNullOrEmpty(model.DashboardFor))
                {
                    model.DashboardFor = "Owner";
                }
                else
                {
                    model.DashboardFor = model.DashboardFor + ",Owner";
                }
            }
            if (user.AppRoles.Count(k => k.Name == "Student") > 0)
            {
                if (string.IsNullOrEmpty(model.DashboardFor))
                {
                    model.DashboardFor = "Student";
                }
                else
                {
                    model.DashboardFor = model.DashboardFor + ",Student";
                }
            }
            if (user.AppRoles.Count(k => k.Name == "Emplyee") > 0)
            {
                if (string.IsNullOrEmpty(model.DashboardFor))
                {
                    model.DashboardFor = "Emplyee";
                }
                else
                {
                    model.DashboardFor = model.DashboardFor + ",Emplyee";
                }
            }
            if (user.AppRoles.Count(k => k.Name == "Registered") > 0)
            {
                if (string.IsNullOrEmpty(model.DashboardFor))
                {
                    model.DashboardFor = "Registered";
                }
                else
                {
                    model.DashboardFor = model.DashboardFor + ",Registered";
                }
            }

            if (user.Profiles.Count > 0)
                model.UserProfile = user.Profiles.FirstOrDefault();

            model.CurrentDateTime = DateTime.UtcNow.ConvertToLocalUserDateTime().ToString();

            if (model.SelectedDays < 0)
            {
                model.TestResults = dbTestContext.TestResults.Where(k => k.UserId == user.Id).OrderByDescending(k => k.Id).ToList();
            }
            else
            {

                DateTime dt = DateTime.Now.AddDays(-model.SelectedDays);

                model.TestResults = dbTestContext.TestResults.Where(k => k.UserId == user.Id && k.TestAssignOn != null && k.TestAssignOn.Value.Day >= dt.Day && k.TestAssignOn.Value.Month>= dt.Month && k.TestAssignOn.Value.Year >= dt.Year).OrderByDescending(k => k.Id).ToList();
            }

            model.ListOfDays.Add(new SelectListItem { Text = "Today", Value = "0",Selected=model.SelectedDays==0 });
            model.ListOfDays.Add(new SelectListItem { Text = "Last 7 Days", Value = "7",Selected=model.SelectedDays==7 });
            model.ListOfDays.Add(new SelectListItem { Text = "Last 30 Days", Value = "30",Selected=model.SelectedDays==30 });
            model.ListOfDays.Add(new SelectListItem { Text = "All Days", Value = "-1",Selected=model.SelectedDays==-1 });

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult _AttemptedTestsView()
        {
            return View();
        }

       [NewAppAuthorizeAttribute]
        public ActionResult ProfileView()
        {            
            return View();
        }

       

        [NewAppAuthorizeAttribute]
        public ActionResult Blogger(int id)
        {
            var auther = dbBlogContext.Blog_Author.FirstOrDefault(k => k.UserId == id);

            if(auther==null)
            {
                AddNotification(NotifyType.Error, "Invalid request!", true);
                return RedirectToAction("Index", "Home");
            }
            var model = new Models.Dashboard.BloggerDashboardViewModel
            {
                TotalPost = dbBlogContext.Blog_Post.Count(k => k.Authorid==auther.Id),
                TotalViews = dbBlogContext.Blog_Post.Where(k => k.Authorid == auther.Id).ToList().Sum(k => k.ViewCount) == null ? 0 : (int)dbBlogContext.Blog_Post.Where(k => k.Authorid == auther.Id).ToList().Sum(k => k.ViewCount),
                TotalComments = dbBlogContext.Blog_Post.Where(k => k.Authorid == auther.Id).ToList().Sum(k => k.Blog_Comment.Count)
            };

            return View(model);
        }



        /// <summary>
        /// This is used for registered user
        /// </summary>
        /// <returns></returns>
        [NewAppAuthorizeAttribute]
        public ActionResult Dashboard()
        {
            var user = dbAccountContext.AppUsers.FirstOrDefault(k => k.Username == HttpContext.User.Identity.Name);

            if (user.AppRoles.Count(k => k.Name == "Administrator") > 0)
            {
                return RedirectToAction("Index");
                
            }
            else if (user.AppRoles.Count(k => k.Name == "Blogger") > 0)
            {
                return RedirectToAction("Blogger", new { id = user.Id });
            }

            var model = new Models.Dashboard.DashboardViewModel();
           

            return View(model);
        }

        [NewAppAuthorize]
        public ActionResult ProfilePhoto()
        {
            var user = dbAccountContext.AppUsers.FirstOrDefault(k => k.Username == HttpContext.User.Identity.Name);
            if (user == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index", "Dashboard");
            }

            var model = new NewApp.Models.Account.ProfileImageViewModel();
            if (user.Pictures.Count > 0)
            {
                model.DefaultProfilePhotoPath = "~/Content/Images/ProfileImages/" + user.Pictures.FirstOrDefault().Path;
            }
            else
            {
                model.DefaultProfilePhotoPath = "~/Content/Images/nophoto.jpg";                
            }

            return View(model);
        }



        [HttpPost]
        [NewAppAuthorize]
        public ActionResult ProfilePhoto(NewApp.Models.Account.ProfileImageViewModel model)
        {
            var user = dbAccountContext.AppUsers.FirstOrDefault(k => k.Username == HttpContext.User.Identity.Name);
            if (user == null)
            {
                AddNotification(NotifyType.Error, "Invalid request!!", true);
                return RedirectToAction("Index", "Dashboard");
            }

            if (ModelState.IsValid)
            {

                if (model.file != null && model.file.ContentLength > 0)
                {


                    try
                    {
                        var fileName = System.IO.Path.GetFileName(model.file.FileName);
                        string prefix = DateTime.Now.Date.Year + "" + DateTime.Now.Date.Month + "" + DateTime.Now.Date.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second;
                        fileName = prefix + fileName;
                        var path = System.IO.Path.Combine(Server.MapPath("~/Content/Images/ProfileImages/"), fileName);


                        NA.Data.Models.Picture pics = new NA.Data.Models.Picture
                        {
                            Title = "Profile Image",
                            IsDefault = true,
                            Path = fileName,
                            UserId=user.Id,
                            DisplayOrder = 0
                        };

                        dbAccountContext.Pictures.Add(pics);
                        dbAccountContext.SaveChanges();

                        model.file.SaveAs(path);

                        AddNotification(NotifyType.Success, "Profile Photo uploaded successfully!", true);

                        return RedirectToAction("Index","Dashboard");
                    }
                    catch (Exception ex)
                    {
                        TempData["Message"] = ex.Message;
                    }
                }


            }

            if (user.Pictures.Count > 0)
            {
                model.DefaultProfilePhotoPath = "~/Content/Images/ProfileImages/" + user.Pictures.FirstOrDefault().Path;
            }
            else
            {
                model.DefaultProfilePhotoPath = "~/Content/Images/nophoto.jpg";
            }

            return View(model);
        }
	}
}