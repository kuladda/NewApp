using NA.Services.Common;
using NA.Services.Home;
using NewApp.Models.Home;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IEnquiryService _enquiryService;
        private readonly IHomeService _homeService;
        private readonly NA.Services.Examination.IExaminationService _examinationService;

        public HomeController()
        {
            this._enquiryService = new NA.Services.Common.EnquiryService();
            this._homeService = new NA.Services.Home.HomeService();
            this._examinationService = new NA.Services.Examination.ExaminationService();
        }
        public ActionResult Index()
        {
            var model = new HomeViewModel();
            model.Examinations = _examinationService.GetActiveExamination(true).Where(k => k.IsDisplayOnHome == true).ToList();
            model.Courses = _homeService.GetActiveCourseShowOnHomepage();
            model.Tests = _homeService.GetPublishedTest();
            var tResults = _homeService.GetTestResults();
            model.TestAttempted = tResults.Count;
            model.QuestionAttempted = tResults.Sum(k => k.QuestionsAnswers.Count);
            return View(model);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            ViewBag.currenttime = DateTime.Now;
            ViewBag.currenttimeutc = DateTime.UtcNow;
            var now=getIndianDateTime(DateTime.UtcNow);
            ViewBag.currenttimeindia = now;

            ViewBag.currenttimeafertadd = now.Add(System.Web.Security.FormsAuthentication.Timeout);
             

            return View();
        }

        public ActionResult Videos()
        {
           
            return View();
        }

        public DateTime getIndianDateTime(DateTime dt)
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
            DateTime time2 = TimeZoneInfo.ConvertTimeFromUtc(dt, tz);
            return time2;
        }

        public ActionResult Contact(string id)
        {
            var model = new ContactViewModel();
            ViewBag.Message = "Your contact page.";

            Random rnd = new Random();
            model.Code = rnd.Next(1000, 9999).ToString();

            return View(model);
        }

        [HttpPost]
        public ActionResult Contact(string id, ContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (model.Code == model.ValidationCode)
                {
                    var contactenquiry = new NA.Data.Models.ContactEnquiry()
                    {
                        Name = model.Name,
                        Email = model.Email,
                        ContactNo = model.ContactNo,
                        Message = model.Message,
                        EnquiryFor = model.EnquiryFor,
                        IsReplyed = false,
                        EnquiryDateUtc = DateTime.UtcNow
                    };

                    _enquiryService.InsertEnquiry(contactenquiry);
                }
                else
                {
                    ModelState.AddModelError("ValidationCode", "Validation Code Not matching. Please enter the correct validation code.");
                }

            }

            return View(model);
        }

        public ActionResult _ExaminationCard()
        {
            return View();
        }
        public ActionResult _CourseCard()
        {
            return View();
        }
        public ActionResult _PracticSetCard()
        {
            return View();
        }
    }
}