using NA.Services.Account;
using NA.Services.Courses;
using NewApp.Libraries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Controllers
{
    public class StudyBoardController : BaseController
    {
        private readonly ICustomerService _customerService;
        private readonly IStudyBoardService _studyBoardService;

        public StudyBoardController()
        {
            this._customerService = new NA.Services.Account.CustomerService();
            this._studyBoardService = new NA.Services.Courses.StudyBoardService();
        }

        //
        // GET: /StudyBoard/
       
        public ActionResult Index(int id)
        {
            var model =new NewApp.Models.StudyBoard.StudyBoardViewModel();
            model.Course = _studyBoardService.getCourseById(id);
            model.CurrentUser = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
            return View(model);
        }


        public ActionResult StartStudy(int id,int contentid)
        {
            var model = new NewApp.Models.StudyBoard.StartStudyViewModel();
            model.CurrentChapter = _studyBoardService.getChapterById(id);
            model.CurrentChapterContent = model.CurrentChapter.ChapterContents.FirstOrDefault(k => k.Id == contentid);
            model.Course = model.CurrentChapter.Course;

           
           
            model.CurrentUser = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
            return View(model);
        }

        [ChildActionOnly]
        public ActionResult ChapterList(int id, int cpcontentid=0)
        {
            var model = new NewApp.Models.StudyBoard.ChapterVerticalListViewModel();
            model.Chapter = _studyBoardService.getChapterById(id);
            
            model.ChapterContentId = cpcontentid;
            return View(model);
        }



	}
}