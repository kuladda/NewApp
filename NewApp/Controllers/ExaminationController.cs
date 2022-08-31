using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NA.Services.Examination;
using NewApp.Libraries;
using NewApp.Models.Examination;
using NA.Services.Account;

namespace NewApp.Controllers
{
    public class ExaminationController : BaseController
    {
        private readonly IExaminationService _examinationService;
        public readonly ICustomerService _customerService;

        public ExaminationController()
        {
            this._examinationService = new ExaminationService();
            _customerService = new CustomerService();
        }


        [NewAppAuthorizeAttribute]
        //
        // GET: /Examination/
        public ActionResult Index()
        {
            var model = _examinationService.GetAllExamination();
            return View(model);
        }

        public ActionResult Details(int id)
        {
            var model = _examinationService.GetExamination(id);
            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult NewExamination()
        {
            var model = new ExaminationViewModel();
            return View(model);
        }

        [HttpPost]
        public ActionResult NewExamination(ExaminationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
                var examination = new NA.Data.Models.Examination
                {
                    Title = model.Title,
                    Description = model.Description,
                    IsActive = true,
                    IsDisplayOnHome = model.IsDisplayOnHomePage,
                    OfficialWebsite=model.Website,
                    CreatedBy = user.Id,
                    MetaTag = model.MetaData,
                    PlainDescription=model.PlainDesciption,
                    CreatedOn = DateTime.UtcNow
                };

                _examinationService.InsertExamination(examination);
                AddNotification(NotifyType.Success, "Examination added successfully", true);
                return RedirectToAction("Index");
            }

            return View(model);
        }






        [NewAppAuthorizeAttribute]
        public ActionResult UpdateExamination(int id)
        {
            var examination = _examinationService.GetExamination(id);
            if (examination == null)
            {
                AddNotification(NotifyType.Error, "examination not found!!", true);
                return RedirectToAction("Index");
            }
            var model = new ExaminationViewModel
            {
                Title = examination.Title,
                Description = examination.Description,
                IsActive = examination.IsActive == null ? false : true,
                IsDisplayOnHomePage = examination.IsDisplayOnHome == null ? false : true,
                Website=examination.OfficialWebsite,
                PlainDesciption=examination.PlainDescription,
                MetaData = examination.MetaTag
            };
            return View(model);
        }

        [HttpPost]
        public ActionResult UpdateExamination(int id, ExaminationViewModel model)
        {
            if (ModelState.IsValid)
            {
                var examinatin = _examinationService.GetExamination(id);
                if (examinatin == null)
                {
                    AddNotification(NotifyType.Error, "Examination not found!!", true);
                    return RedirectToAction("Index");
                }

                examinatin.PlainDescription = model.PlainDesciption;
                examinatin.Title = model.Title;
                examinatin.Description = model.Description;
                examinatin.IsActive = model.IsActive;
                examinatin.IsDisplayOnHome = model.IsDisplayOnHomePage;
                examinatin.OfficialWebsite = model.Website;
                examinatin.MetaTag = model.MetaData;
                _examinationService.UpdateExamination(examinatin);

                AddNotification(NotifyType.Success, "Examination updated successfully", true);

                return RedirectToAction("Index");

            }
            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public JsonResult DeactivateExamination(int id)
        {
            var examination = _examinationService.GetExamination(id);

            string str = "";

            if (examination != null)
            {


                try
                {
                    examination.IsActive = false;

                    _examinationService.UpdateExamination(examination);

                    str = "Yes";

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
        public JsonResult ActivateExamination(int id)
        {
            var examination = _examinationService.GetExamination(id);

            string str = "";

            if (examination != null)
            {


                try
                {
                    examination.IsActive = true;

                    _examinationService.UpdateExamination(examination);

                    str = "Yes";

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
        public ActionResult UploadHeaderImages(int id)
        {

            var examination = _examinationService.GetExamination(id);

            if (examination == null)
            {
                AddNotification(NotifyType.Error, "Examination not found!!", true);
                return RedirectToAction("Index");
            }

            var model = new ExaminationHeaderViewModel();
            model.TitleList.Add(new SelectListItem { Text = "Examination Header Photo", Value = "Examination Header Photo" });
            model.TitleList.Add(new SelectListItem { Text = "Examination thumbnail Photo", Value = "Examination thumbnail Photo" });
            model.Examination = examination;

            return View(model);
        }


        [HttpPost]
        public ActionResult UploadHeaderImages(int id, ExaminationHeaderViewModel model)
        {

            var examination = _examinationService.GetExamination(id);

            if (examination == null)
            {
                AddNotification(NotifyType.Error, "Examination not found!!", true);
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
                        var path = System.IO.Path.Combine(Server.MapPath("~/Content/Images/Examinations/"), fileName);

                        NA.Data.Models.Content content = new NA.Data.Models.Content
                        {
                            Title = model.Title,
                            Description = model.Title,
                            ContentPath = fileName,
                            ContentTypeId = 1,//1 content type is image
                            UploadedOn = DateTime.UtcNow
                        };


                        NA.Services.Tests.ITestService _testService = new NA.Services.Tests.TestService();

                        _testService.InsertContent(content);

                        if (model.Title == "Examination thumbnail Photo")
                        {
                            examination.HeaderThumbnailId = content.Id;
                        }
                        else
                        {
                            examination.HeaderImageId = content.Id;
                        }
                       
                        _examinationService.UpdateExamination(examination);


                        model.PictureFile.SaveAs(path);

                        AddNotification(NotifyType.Success, "Photo Uploaded successfully!", true);

                      //  return RedirectToAction("Index");

                    }
                    catch (Exception ex)
                    {
                        LogException(ex);
                    }
                }

            
            }

            model.TitleList.Add(new SelectListItem { Text = "Examination Header Photo", Value = "Examination Header Photo" });
            model.TitleList.Add(new SelectListItem { Text = "Examination thumbnail Photo", Value = "Examination thumbnail Photo" });
            model.Examination = examination;

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult UploadOpeningHeaderImages(int id)
        {

            var jobopening = _examinationService.GetJobOpening(id);
            if (jobopening == null)
            {
                AddNotification(NotifyType.Error, "Job Opening not found!!", true);
                return RedirectToAction("Index");
            }

            var model = new JobOpeningHeaderViewModel();
            model.TitleList.Add(new SelectListItem { Text = "Job Opening Header Photo", Value = "Job Opening Header Photo" });
            model.TitleList.Add(new SelectListItem { Text = "Job Opening thumbnail Photo", Value = "Job Opening thumbnail Photo" });
            model.JobOpening = jobopening;

            return View(model);
        }


        [HttpPost]
        public ActionResult UploadOpeningHeaderImages(int id, JobOpeningHeaderViewModel model)
        {
            var jobopening = _examinationService.GetJobOpening(id);
            if (jobopening == null)
            {
                AddNotification(NotifyType.Error, "Job Opening not found!!", true);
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
                        var path = System.IO.Path.Combine(Server.MapPath("~/Content/Images/Examinations/"), fileName);

                        NA.Data.Models.Content content = new NA.Data.Models.Content
                        {
                            Title = model.Title,
                            Description = model.Title,
                            ContentPath = fileName,
                            ContentTypeId = 1,//1 content type is image
                            UploadedOn = DateTime.UtcNow
                        };


                        NA.Services.Tests.ITestService _testService = new NA.Services.Tests.TestService();

                        _testService.InsertContent(content);

                        if (model.Title == "Examination thumbnail Photo")
                        {
                            jobopening.HeaderThumbnailImageId = content.Id;
                        }
                        else
                        {
                            jobopening.HeaderImageId = content.Id;
                        }
                       
                        _examinationService.UpdateExamination(jobopening.Examination);


                        model.PictureFile.SaveAs(path);

                    }
                    catch (Exception ex)
                    {
                        LogException(ex);
                    }
                }

            
            }

            model.TitleList.Add(new SelectListItem { Text = "Job Opening Header Photo", Value = "Job Opening Header Photo" });
            model.TitleList.Add(new SelectListItem { Text = "Job Opening thumbnail Photo", Value = "Job Opening thumbnail Photo" });
            model.JobOpening = jobopening;

            return View(model);
        }

        

        [NewAppAuthorizeAttribute]
        public ActionResult JobOpenings(int id=0)
        {            
            var model = new JobOpeningListViewModel();
            model.ExaminationId=id;
            var exams = _examinationService.GetAllExamination();
            if (model.ExaminationId > 0)
            {
                model.Examination = exams.FirstOrDefault(k => k.Id == model.ExaminationId);
                model.JobOppening = model.Examination.JobOppenings.OrderByDescending(k=>k.Id).ToList();
            }
            else
            {
                model.JobOppening = _examinationService.GetAllJobOpening();
            }

            model.ExaminationList.Add(new SelectListItem { Text = "Select Examination", Value = "0" });
            
            foreach (var item in exams)
            {
                model.ExaminationList.Add(new SelectListItem { Text = item.Title, Value = item.Id.ToString(), Selected = item.Id == model.ExaminationId });
            }
                        
            return View(model);
        }

        [HttpPost]
        public ActionResult JobOpenings(int id, JobOpeningListViewModel model)
        {          
            var exams = _examinationService.GetAllExamination();
            if (model.ExaminationId > 0)
            {
                model.Examination = exams.FirstOrDefault(k => k.Id == model.ExaminationId);
                model.JobOppening = model.Examination.JobOppenings.OrderByDescending(k => k.Id).ToList();
            }
            else
            {
                model.JobOppening = _examinationService.GetAllJobOpening();
            }
                       
            model.ExaminationList.Add(new SelectListItem { Text = "Select Examination", Value = "0" });          
            foreach (var item in exams)
            {
                model.ExaminationList.Add(new SelectListItem { Text = item.Title, Value = item.Id.ToString(), Selected = item.Id == model.ExaminationId });
            }
                      

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult NewJobOpening(int id)
        {
            var model = new JobOpeningViewModel();
            model.Examination = _examinationService.GetExamination(id);

            if(model.Examination==null)
            {
                AddNotification(NotifyType.Error, "Invalid Request!", true);
                return RedirectToAction("Index");
            }

            return View(model);
        }

        [HttpPost]
        [NewAppAuthorizeAttribute]
        public ActionResult NewJobOpening(int id,JobOpeningViewModel model)
        {
            model.Examination = _examinationService.GetExamination(id);

            if (model.Examination == null)
            {
                AddNotification(NotifyType.Error, "Invalid Request!", true);
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
                var jobopening = new NA.Data.Models.JobOppening
                {
                    ExaminationId=id,
                    Title = model.Title,
                    Description = model.Description,
                    IsActive = false,
                    Website = model.Website,
                    CreatedBy = user.Id,
                    MetaTags = model.MetaData,
                    IsOnlineApplication=model.IsOnline,
                    Fee=model.fee,
                    CreatedOn = DateTime.UtcNow
                };

                if(model.ApplicationStartDate.HasValue)
                {
                    jobopening.ApplicationStartDate = model.ApplicationStartDate;
                }
                if (model.ApplicationEndDate.HasValue)
                {
                    jobopening.ApplicationEndDate = model.ApplicationEndDate;
                }
                if (model.ExaminationDate.HasValue)
                {
                    jobopening.ExaminationDate = model.ExaminationDate;
                }

                _examinationService.InsertJobOpening(jobopening);
                AddNotification(NotifyType.Success, "Job Opening added successfully", true);
                return RedirectToAction("JobOpenings", "Examination", new { id = model.Examination.Id });
            }

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult UpdateJobOpening(int id)
        {
            var jobopening = _examinationService.GetJobOpening(id);
            if (jobopening == null)
            {
                AddNotification(NotifyType.Error, "Job Opening not found!!", true);
                return RedirectToAction("Index");
            }
            var model = new JobOpeningViewModel
            {
                Title = jobopening.Title,
                Description = jobopening.Description,
                IsOnline = jobopening.IsOnlineApplication == null ? false : true,
                ApplicationStartDate = jobopening.ApplicationStartDate,
                ApplicationEndDate=jobopening.ApplicationEndDate,
                ExaminationDate=jobopening.ExaminationDate,
                fee=jobopening.Fee==null?0:(decimal)jobopening.Fee,
                Website = jobopening.Website,
                MetaData = jobopening.MetaTags
            };

            return View(model);
        }

        [HttpPost]
        public ActionResult UpdateJobOpening(int id, JobOpeningViewModel model)
        {
            var jobopening = _examinationService.GetJobOpening(id);
            if (jobopening == null)
            {
                AddNotification(NotifyType.Error, "Job Opening not found!!", true);
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {

                jobopening.Title = model.Title;
                jobopening.Description = model.Description;
                jobopening.IsOnlineApplication = model.IsOnline;
                jobopening.Fee = model.fee;
                jobopening.Website = model.Website;
                jobopening.MetaTags = model.MetaData;
                if (model.ApplicationStartDate.HasValue)
                {
                    jobopening.ApplicationStartDate = model.ApplicationStartDate;
                }
                if (model.ApplicationEndDate.HasValue)
                {
                    jobopening.ApplicationEndDate = model.ApplicationEndDate;
                }
                if (model.ExaminationDate.HasValue)
                {
                    jobopening.ExaminationDate = model.ExaminationDate;
                }
                _examinationService.UpdateJobOpening(jobopening);

                AddNotification(NotifyType.Success, "Job Opening updated successfully", true);

                return RedirectToAction("Index");

            }
            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public JsonResult DeactivateJobOpening(int id)
        {
            var jobopening = _examinationService.GetJobOpening(id);

            string str = "";

            if (jobopening != null)
            {


                try
                {
                    jobopening.IsActive = false;

                    _examinationService.UpdateJobOpening(jobopening);
                   
                    str = "Yes";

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
        public JsonResult ActivateJobOpening(int id)
        {
            var jobopening = _examinationService.GetJobOpening(id);

            string str = "";

            if (jobopening != null)
            {


                try
                {
                    jobopening.IsActive = true;

                    _examinationService.UpdateJobOpening(jobopening);

                    str = "Yes";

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
        public ActionResult JobPostList(int id)
        {
            var model = _examinationService.GetJobOpening(id);
            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public JsonResult DeleteJobPost(int id)
        {
            NA.Data.Models.JobPost temp = _examinationService.GetJobPost(id);
            string str = "";

            if (temp != null)
            {


                try
                {
                    _examinationService.DeteleJobPost(temp);

                    AddNotification(NotifyType.Success, "Job Post deleted successfullly!", true);
                    str = "Yes";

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
        public ActionResult NewJobPost(int id)
        {
            var model = new JobPostViewModel();
            model.Jobopening = _examinationService.GetJobOpening(id);
            return View(model);
        }

        [HttpPost]
        public ActionResult NewJobPost(int id,JobPostViewModel model)
        {
            model.Jobopening = _examinationService.GetJobOpening(id);
            if (ModelState.IsValid)
            {
                var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
                var jobpost = new NA.Data.Models.JobPost
                {
                    PostTitle = model.Title,
                    Description = model.Description,
                    AgeMinLimit = model.AgeMinLimit,
                    AgeMaxLimit = model.AgeMaxLimit,
                    JobOppeningId = model.Jobopening.Id,
                    ExaminationId = model.Jobopening.ExaminationId,
                    Fee = model.Fee
                };



                _examinationService.InsertJobPost(jobpost);
                AddNotification(NotifyType.Success, "Job post added successfully", true);

                return RedirectToAction("JobPostList", new { id = jobpost.JobOppeningId });
            }



            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult UpdateJobPost(int id)
        {
            var jobpost = _examinationService.GetJobPost(id);

            var model = new JobPostViewModel() { 
            Title=jobpost.PostTitle,
            Description=jobpost.Description,
            AgeMinLimit=jobpost.AgeMinLimit,
            AgeMaxLimit=jobpost.AgeMaxLimit,
            Fee=jobpost.Fee,
            Jobopening=jobpost.JobOppening

            };
           
            return View(model);
        }

        [HttpPost]
        public ActionResult UpdateJobPost(int id, JobPostViewModel model)
        {
            model.Jobopening = _examinationService.GetJobOpening(id);
            if (ModelState.IsValid)
            {
                var jobpost = _examinationService.GetJobPost(id);

                jobpost.PostTitle = model.Title;
                jobpost.Description = model.Description;
                jobpost.AgeMinLimit = model.AgeMinLimit;
                jobpost.AgeMaxLimit = model.AgeMaxLimit;
                jobpost.Fee = model.Fee;

                _examinationService.UpdateJobPost(jobpost);
                AddNotification(NotifyType.Success, "Job post updated successfully", true);

                return RedirectToAction("JobPostList", new { id = jobpost.JobOppeningId });
            }

            return View(model);
        }

	}
}