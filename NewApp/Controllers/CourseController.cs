using NA.Services.Account;
using NA.Services.Courses;
using NA.Services.Tests;
using NewApp.Libraries;
using NewApp.Models.Course;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Controllers
{
    public class CourseController : BaseController
    {
        //public readonly ITestService _testService;
        public readonly ICustomerService _customerService;
        public readonly ICourseService _courseService;

        public CourseController()
        {
            //this._testService = new NA.Services.Tests.TestService();
            this._customerService = new NA.Services.Account.CustomerService();
            this._courseService = new NA.Services.Courses.CourseService();
        }

        [NewAppAuthorizeAttribute]
        //
        // GET: /Course/
        public ActionResult Index()
        {
            var model = _courseService.GetAllCourse();
            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult NewCourse()
        {
            var model = new CourseViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult NewCourse(CourseViewModel model)
        {
            if(ModelState.IsValid)
            {
                var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
                var course = new NA.Data.Models.Course
                {
                    Title=model.Title,
                    Description=model.Description,
                    IsActive=true,
                    IsShowOnHomePage=model.IsShowOnHomePage,
                    CreatedBy=user.Id,
                    MetaData=model.MetaData,
                    IsTutorial=model.IsTutorial,
                    CreatedOn=DateTime.UtcNow
                };

                _courseService.InsertCourse(course);

                AddNotification(NotifyType.Success,"Course added successfully",true);

                return RedirectToAction("Index");

            }
            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult UpdateCourse(int id)
        {
            
            var course = _courseService.GetCourse(id);
            if (course == null)
            {
                AddNotification(NotifyType.Error, "Course not found!!", true);
                return RedirectToAction("Index");
            }
            var model = new CourseViewModel {
                Title = course.Title,
                Description = course.Description,
                IsActive = course.IsActive == null ? false : (bool)course.IsActive,
                IsShowOnHomePage = course.IsShowOnHomePage == null ? false : (bool)course.IsShowOnHomePage,
                IsTutorial=course.IsTutorial==null?false:(bool)course.IsTutorial,
                MetaData=course.MetaData
            };
            return View(model);
        }

        [HttpPost]
        public ActionResult UpdateCourse(int id,CourseViewModel model)
        {
            if (ModelState.IsValid)
            {
                var course = _courseService.GetCourse(id);
                if (course == null)
                {
                    AddNotification(NotifyType.Error, "Course not found!!", true);
                    return RedirectToAction("Index");
                }
                
                
                    course.Title = model.Title;
                    course.Description = model.Description;
                    course.IsActive = model.IsActive;
                    course.IsShowOnHomePage = model.IsShowOnHomePage;
                    course.IsTutorial = model.IsTutorial;
                    course.MetaData = model.MetaData;
                _courseService.UpdateCourse(course);

                AddNotification(NotifyType.Success, "Course updated successfully", true);

                return RedirectToAction("Index");

            }
            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult UploadCourseTemplate(int id)
        {

            var course = _courseService.GetCourse(id);
            if (course == null)
            {
                AddNotification(NotifyType.Error, "Course not found!!", true);
                return RedirectToAction("Index");
            }
            var model = new PictureViewModel();
            
            return View(model);
        }


        [HttpPost]
        public ActionResult UploadCourseTemplate(int id,PictureViewModel model)
        {

            var course = _courseService.GetCourse(id);
            if (course == null)
            {
                AddNotification(NotifyType.Error, "Course not found!!", true);
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                if (model.PictureFile != null && model.PictureFile.ContentLength > 0)
                {
                    try
                    {


                        var fileName = System.IO.Path.GetFileName(model.PictureFile.FileName);
                        string prefix = DateTime.Now.Date.Year + "" + DateTime.Now.Date.Month + "" + DateTime.Now.Date.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second;
                        fileName = prefix + fileName;
                        var path = System.IO.Path.Combine(Server.MapPath("~/Content/Images/Courses/"), fileName);

                        NA.Data.Models.Content content = new NA.Data.Models.Content
                        {
                            Title = model.Title,
                            Description = model.Description,
                            ContentPath = fileName,
                            ContentTypeId=1,
                            UploadedOn = DateTime.UtcNow
                        };

                        

                        _courseService.InsertContent(content);
                        course.TemplatePhotoId = content.Id;
                        _courseService.UpdateCourse(course);


                        model.PictureFile.SaveAs(path);

                    }
                    catch (Exception ex)
                    {
                        LogException(ex);
                    }
                }

                AddNotification(NotifyType.Success, "Content uploaded successfully.", true);

                return RedirectToAction("Index");
            }

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult Chapters(int id)
        {
            var model = _courseService.GetCourse(id);
            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult NewChapter(int id)
        {

            var model = new NewApp.Models.Course.ChapterViewModel();            
            model.Course=_courseService.GetCourse(id);
            model.DisplayOrder = model.Course.Chapters.Count + 1;

            model.ParentList.Add(new SelectListItem{Text="Select Parent Chapter",Value="0"});
            foreach (var item in model.Course.Chapters.OrderBy(k=>k.DisplayOrder))
            {
                model.ParentList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString() });
                
            }

            return View(model);
        }


        [HttpPost]
        public ActionResult NewChapter(int id,NewApp.Models.Course.ChapterViewModel model)
        {

            model.Course = _courseService.GetCourse(id);
            if(ModelState.IsValid)
            {
                var chapter = new NA.Data.Models.Chapter
                {
                    Name=model.Name,
                    DisplayOrder=model.DisplayOrder,
                    Description=model.Description,
                    Duration=model.ChapterDuration
                };

                if(model.ParentChapterId>0)
                {
                    chapter.ParentChapter = model.ParentChapterId;
                }

                model.Course.Chapters.Add(chapter);

                _courseService.UpdateCourse(model.Course);

                AddNotification(NotifyType.Success, "Chapter added successfully!", true);

                return RedirectToAction("Chapters","Course", new { id = model.Course.Id });
            }

            
            model.DisplayOrder = model.Course.Chapters.Count + 1;

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult UpdateChapter(int id)
        {
            var chapter = _courseService.GetChapterById(id);

            var model = new NewApp.Models.Course.ChapterViewModel();
            model.Course = _courseService.GetCourse(chapter.CourseId);
            model.DisplayOrder = chapter.DisplayOrder;
            model.Name = chapter.Name;
            model.Description = chapter.Description;
            model.ChapterDuration = chapter.Duration==null?0:(int)chapter.Duration;
            model.ParentChapterId =chapter.ParentChapter==null?0: (int) chapter.ParentChapter;


            model.ParentList.Add(new SelectListItem { Text = "Select Parent Chapter", Value = "0" });
            foreach (var item in model.Course.Chapters.OrderBy(k => k.DisplayOrder))
            {
                model.ParentList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(),Selected=item.Id==model.ParentChapterId });

            }

            return View(model);
        }


        [HttpPost]
        public ActionResult UpdateChapter(int id, NewApp.Models.Course.ChapterViewModel model)
        {
            var chapter = _courseService.GetChapterById(id);

            model.Course = _courseService.GetCourse(chapter.CourseId);
            if (ModelState.IsValid)
            {
               
                    chapter.Name = model.Name;
                    chapter.DisplayOrder = model.DisplayOrder;
                    chapter.Description = model.Description;
                    chapter.Duration = model.ChapterDuration;

                    if (model.ParentChapterId > 0)
                        chapter.ParentChapter = model.ParentChapterId;


                    _courseService.UpdateChapter(chapter);

                AddNotification(NotifyType.Success, "Chapter updated successfully!", true);

                return RedirectToAction("Chapters", "Course", new { id = model.Course.Id });
            }


            model.DisplayOrder = model.Course.Chapters.Count + 1;

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult ChapterContent(int id)
        {
            var model = _courseService.GetChapterById(id);
            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult NewChapterContent(int id)
        {

            var model = new NewApp.Models.Course.ChapterContentViewModel();
            model.Chapter = _courseService.GetChapterById(id);
            model.DisplayOrder = model.Chapter.ChapterContents.Count + 1;

            var contenttypes = _courseService.GetContentTypes();

            model.ContentTypeList.Add(new SelectListItem { Text = "Select Content Type", Value = "0" });
            foreach (var item in contenttypes)
            {
                model.ContentTypeList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString() });

            }

            return View(model);
        }


        [HttpPost]
        public ActionResult NewChapterContent(int id, NewApp.Models.Course.ChapterContentViewModel model)
        {

            model.Chapter = _courseService.GetChapterById(id);

            var contenttypes = _courseService.GetContentTypes();

            var selContentType = contenttypes.FirstOrDefault(k => k.Id == model.ContentTypeId);

            if (selContentType==null)
            {
                ModelState.AddModelError("", "Please select the type of Content!");
            }
            else
            {
                if(selContentType.Name.Equals("Image") || selContentType.Name.Equals("Video") || selContentType.Name.Equals("Audio"))
                {
                    if (model.PictureFile == null)
                    {
                        ModelState.AddModelError("", "Please select the file of the content!");
                    }
                }
            }

            if (ModelState.IsValid)
            {
                var fileName = "";



                if (selContentType.Name.Equals("Image") || selContentType.Name.Equals("Video") || selContentType.Name.Equals("Audio"))
                {
                    fileName = System.IO.Path.GetFileName(model.PictureFile.FileName);
                    string prefix = DateTime.Now.Date.Year + "" + DateTime.Now.Date.Month + "" + DateTime.Now.Date.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second;
                    fileName = prefix + fileName;
                    var path = System.IO.Path.Combine(Server.MapPath("~/Content/Images/Courses/"), fileName);

                    NA.Data.Models.Content content = new NA.Data.Models.Content
                    {
                        Title = model.Name,
                        Description = model.Description,
                        ContentPath = fileName,
                        ContentTypeId = model.ContentTypeId,                        
                        UploadedOn = DateTime.UtcNow
                    };

                    _courseService.InsertContent(content);

                    var chaptercontent = new NA.Data.Models.ChapterContent
                    {
                        ContentId = content.Id,
                        DisplayOrder = model.DisplayOrder,
                        Tags=model.Tags,
                        Duration = model.ChapterDuration
                    };

                    model.Chapter.ChapterContents.Add(chaptercontent);

                    _courseService.UpdateChapter(model.Chapter);

                    model.PictureFile.SaveAs(path);

                    AddNotification(NotifyType.Success, "Content added successfully!", true);

                    return RedirectToAction("ChapterContent", "Course", new { id = model.Chapter.Id });
                }
                else
                {
                    NA.Data.Models.Content content = new NA.Data.Models.Content
                    {
                        Title = model.Name,
                        Description = model.Description,                        
                        ContentTypeId = model.ContentTypeId,
                        UploadedOn = DateTime.UtcNow
                    };

                    if (selContentType.Name.Equals("Youtube"))
                    {
                        content.ContentPath = model.YoutubeLink;
                    }


                    _courseService.InsertContent(content);

                    var chaptercontent = new NA.Data.Models.ChapterContent
                    {
                        ContentId = content.Id,
                        DisplayOrder = model.DisplayOrder,
                        Duration = model.ChapterDuration
                    };

                    model.Chapter.ChapterContents.Add(chaptercontent);
                    _courseService.UpdateChapter(model.Chapter);

                    AddNotification(NotifyType.Success, "Content added successfully!", true);

                    return RedirectToAction("ChapterContent", "Course", new { id = model.Chapter.Id });
                }

                
            }


            model.DisplayOrder = model.Chapter.ChapterContents.Count + 1;

            

            model.ContentTypeList.Add(new SelectListItem { Text = "Select Content Type", Value = "0" });
            foreach (var item in contenttypes)
            {
                model.ContentTypeList.Add(new SelectListItem { Text = item.Name, Value = item.Id.ToString(),Selected=item.Id==model.ContentTypeId });

            }

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult UpdateChapterContent(int id)
        {
            var chaptercontent = _courseService.GetChapterContentById(id);
            var model = new NewApp.Models.Course.ChapterContentViewModel();
            model.Chapter = chaptercontent.Chapter;
            model.DisplayOrder = chaptercontent.DisplayOrder;
            model.Name = chaptercontent.Content.Title;
            model.Tags = chaptercontent.Tags;
            model.Description = chaptercontent.Content.Description;
            model.ChapterDuration = chaptercontent.Duration==null?0:(int)chaptercontent.Duration;           

            return View(model);
        }


        [HttpPost]
        public ActionResult UpdateChapterContent(int id, NewApp.Models.Course.ChapterContentViewModel model)
        {

            var chaptercontent = _courseService.GetChapterContentById(id);

            model.Chapter = chaptercontent.Chapter;

          

            if (ModelState.IsValid)
            {

                chaptercontent.Content.Title = model.Name;
                chaptercontent.Content.Description = model.Description;
                chaptercontent.DisplayOrder = model.DisplayOrder;
                chaptercontent.Duration = model.ChapterDuration;
                chaptercontent.Tags = model.Tags;
                _courseService.UpdateChapterContent(chaptercontent);

                AddNotification(NotifyType.Success, "Content updated successfully!",true);


                return RedirectToAction("ChapterContent", "Course", new { id = model.Chapter.Id });
            }



            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public JsonResult DeleteChapterContent(int id)
        {
            var chaptercontent = _courseService.GetChapterContentById(id);

            string str = "";

            if (chaptercontent != null)
            {


                try
                {
                    if (_courseService.DeleteChapterContent(chaptercontent))
                    {

                        AddNotification(NotifyType.Success, "Chapter content deleted successfullly!", true);
                        str = "Yes";
                    }

                }
                catch (Exception ex)
                {
                    AddNotification(NotifyType.Error, ex.Message, true);
                    str = "No";
                }
            }
            else
            {
                str = "No";
            }

            return Json(str, JsonRequestBehavior.AllowGet);
        }


        [NewAppAuthorizeAttribute]
        public JsonResult DeleteChapter(int id)
        {
            var chapter = _courseService.GetChapterById(id);

            string str = "";

            if (chapter != null)
            {


                try
                {
                    if (_courseService.DeleteChapter(chapter))
                    {

                        AddNotification(NotifyType.Success, "Chapter deleted successfullly!", true);
                        str = "Yes";
                    }

                }
                catch (Exception ex)
                {
                    AddNotification(NotifyType.Error, ex.Message, true);
                    str = "No";
                }
            }
            else
            {
                str = "No";
            }

            return Json(str, JsonRequestBehavior.AllowGet);
        }
	}
}