using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NA.Services.Account;
using NA.Services.Tests;
using NewApp.Libraries;
using NewApp.Models.Test;
using NA.Services.Common;

namespace NewApp.Controllers
{
    public class TestSettingsController : BaseController
    {
        private readonly ITestService _testService;
        private readonly ICustomerService _customerService;
        private readonly IWebHelper _webHelper;

        private readonly NA.Services.Courses.ICourseService _courseService;

        public TestSettingsController()
        {
            this._testService = new NA.Services.Tests.TestService();
            this._customerService = new NA.Services.Account.CustomerService();
            this._webHelper = new NA.Services.Common.WebHelper();
            this._courseService = new NA.Services.Courses.CourseService();
        }
        
        /// <summary>
        /// Show Test list
        /// </summary>
        /// <param name="id">CourseId</param>
        /// <returns></returns>
        [NewAppAuthorizeAttribute]
        public ActionResult Index(int id)
        {
            var model = new TestListViewModel();
            model.TestList = _testService.GetAllTest();

            if (id > 0)
            {
                model.TestList = model.TestList.Where(k => k.CourseId == id).ToList();
            }

            var courses = _courseService.GetAllCourse(true);
            model.SelectedCourse = id;
            model.CourseList.Add(new SelectListItem() { Value = "0", Text = "Select Course" });
            foreach (var item in courses)
            {
                model.CourseList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title,Selected=model.SelectedCourse==item.Id });
            }

            return View(model);
        }

        [HttpPost]
        public ActionResult Index(int id, TestListViewModel model)
        { 
           
            model.TestList = _testService.GetAllTest();

            if (model.SelectedCourse > 0)
                model.TestList = model.TestList.Where(k => k.CourseId== model.SelectedCourse).ToList();

            var courses = _courseService.GetAllCourse(true);
           
            model.CourseList.Add(new SelectListItem() { Value = "0", Text = "Select Course" });
            foreach (var item in courses)
            {
                model.CourseList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = model.SelectedCourse == item.Id });
            }

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult NewTest(int id)
        {
            //TestType tType = (TestType)Enum.Parse(typeof(TestType), model.SelectedTestType);
            var model = new TestViewModel();

            //add test type 
            var tTypes = _testService.getTestDifficultTypeList();
            model.TestTypeList.Add(new SelectListItem { Value = "0", Text = "Select Test Type" });
            foreach (var item in tTypes)
            {
                model.TestTypeList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name });
            }

            //Add Test language
            var tLanguage = _testService.getTestLanguages();
            model.TestLanguageList.Add(new SelectListItem { Value = "0", Text = "Select Test Language" });
            foreach (var item in tLanguage)
            {
                model.TestLanguageList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name });
            }

            //add test subject
            var subjects = _testService.GetAllSubject();

            model.TestSubjectList.Add(new SelectListItem { Value = "0", Text = "Select Test Subject" });
            foreach (var item in subjects)
            {
                model.TestSubjectList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title });
            }

            var courses = _courseService.GetAllCourse(true);

            model.CourseList.Add(new SelectListItem { Text = "Select Course", Value = "0" });
            foreach (var item in courses)
            {
                model.CourseList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title });
            }


            NA.Services.Examination.IExaminationService _examService = new NA.Services.Examination.ExaminationService();
            var examinations = _examService.GetAllExamination();

            model.ExaminationList.Add(new SelectListItem { Text = "Select Examination", Value = "0" });
            foreach (var item in examinations)
            {
                model.ExaminationList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title });
            }
          

            return View(model);
        }

        [HttpPost]
        [NewAppAuthorizeAttribute]
        public ActionResult NewTest(int id,TestViewModel model)
        {
            //TestType tType = (TestType)Enum.Parse(typeof(TestType), model.SelectedTestType);

            if (string.IsNullOrEmpty(model.TestCode))
            {
                ModelState.AddModelError("", "Please enter the test code!!");
            }
            else
            {
                var testtemp=_testService.GetTestByCode(model.TestCode);
                if(testtemp!=null)
                {
                    ModelState.AddModelError("", "Test Code alreay exist. Please enter other code!!");
                }
            }

            if (model.SelectedLanguage <=0)
            {

                ModelState.AddModelError("", "Please select test language!!");

            }

            if (model.SelectedTestSubject <= 0)
            {

                ModelState.AddModelError("", "Please select subject of the test!!");

            }

            if (model.SelectedTestType<=0)
            {
                ModelState.AddModelError("", "Please select Type of the test!!");
            }
            if (model.TotalQuestion <=0)
            {
                ModelState.AddModelError("", "Please enter the total question more than 0!!");
            }

            if(ModelState.IsValid)
            {

                var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

                var test = new NA.Data.Models.Test
                {
                    TestCode=model.TestCode,
                    Title=model.Title,
                    Description=model.Description,
                    IsActive=true,
                    IsPaid=model.IsPaid,
                    IsTimeLimit=model.IsTimeLimit,
                    IsNegativeMarking=model.IsNegativeMarking,
                    TotalQuestion=model.TotalQuestion,
                    SubjectId=model.SelectedTestSubject,
                    IsShowRandomSequence=model.IsShowRandomSequence,                   
                    IsPublished=false,
                    MetaData=model.MetaData,
                    IsForRegistedUser=model.IsForRegistedUser,
                    CreatedBy = user.Id,
                    IsShowAnswer=model.IsShowAnswer,
                    CreatedOn = DateTime.UtcNow

                };

                if(model.IsPaid)
                {
                    test.TestFee = model.TestFee;
                }

                if (model.IsNegativeMarking)
                {
                    test.NegativeMaringInPercentage = model.NegativeMarkingPercentage;
                }

                if (model.IsTimeLimit)
                {
                    test.MaxTimeInMinutes = model.TimeLimit;
                }

                if(model.SelectedTestType>0)
                {

                    test.DifficultTypeId = model.SelectedTestType;

                }

                if (model.SelectedLanguage >0)
                {
                   
                    test.TestLanguageId = model.SelectedLanguage;
                }

               if(model.CourseId>0)
               {
                   test.CourseId = model.CourseId;
               }

               if (model.ExaminationId > 0)
               {
                   test.ExaminationId = model.ExaminationId;
               }


                _testService.InsertTest(test);

                AddNotification(NotifyType.Success, "Test added successfully.", true);

                return RedirectToAction("Index", new { id = 0 });

            }
            

            //add test type 
            var tTypes = _testService.getTestDifficultTypeList();
            model.TestTypeList.Add(new SelectListItem { Value = "0", Text = "Select Test Type" });
            foreach (var item in tTypes)
            {
                model.TestTypeList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name, Selected=item.Id==model.SelectedTestType});
            }

            //Add Test language
            var tLanguage = _testService.getTestLanguages();
            model.TestLanguageList.Add(new SelectListItem { Value = "0", Text = "Select Test Language" });
            foreach (var item in tLanguage)
            {
                model.TestLanguageList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name,Selected=item.Id==model.SelectedLanguage });
            }

            //add test subject
            var subjects = _testService.GetAllSubject();

            model.TestSubjectList.Add(new SelectListItem { Value = "0", Text = "Select Test Subject" });
            foreach (var item in subjects)
            {
                model.TestSubjectList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title,Selected=item.Id==model.SelectedTestSubject });
            }


            var courses = _courseService.GetAllCourse(true);

            model.CourseList.Add(new SelectListItem { Text = "Select Course", Value = "0" });
            foreach (var item in courses)
            {
                model.CourseList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.CourseId });
            }


            NA.Services.Examination.IExaminationService _examService = new NA.Services.Examination.ExaminationService();
            var examinations = _examService.GetAllExamination();

            model.ExaminationList.Add(new SelectListItem { Text = "Select Examination", Value = "0" });
            foreach (var item in examinations)
            {
                model.ExaminationList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.ExaminationId });
            }

            

            return View(model);
        }

           [NewAppAuthorizeAttribute]
        public ActionResult PublishedTest(int id)
        {
            var test = _testService.GetTest(id);

            if (test == null)
            {
                AddNotification(NotifyType.Error, "Test not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            if(test.TotalQuestion==test.Questions.Count(k=>k.IsParent==false || k.IsParent==null))
            {
                test.IsPublished = true;
                test.PublishedOn = DateTime.UtcNow;
                _testService.UpdateTest(test);

                AddNotification(NotifyType.Success, "Test Published successfully.", true);
            }
            else
            {
                AddNotification(NotifyType.Error, "Please check the total question of the Test!", true);
            }

            return RedirectToAction("Index", new { id = 0 });
        }

       

        #region Question

        [NewAppAuthorizeAttribute]
        public ActionResult TestQuestions(int id,int groupid)
        {
            var model = new TestQuestionListViewModel();
            model.Test = _testService.GetTest(id);
            model.QuestionList = model.Test.Questions.ToList();

            var testgroups = _testService.GetTestGroupByTestId(id);

            model.TestGroupList.Add(new SelectListItem { Value = "0", Text = "Select Test Group" });
            model.SelectedTestGroup = groupid;

            foreach (var item in testgroups)
            {
                model.TestGroupList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.SelectedTestGroup });
            }

            if(groupid>0)
            {
                model.QuestionList = model.QuestionList.Where(k => k.TestGroupId == groupid).ToList();
            }

            return View(model);
        }

        [HttpPost]
        public ActionResult TestQuestions(int id, int groupid, TestQuestionListViewModel model)
        {
           
            model.Test = _testService.GetTest(id);
            model.QuestionList = model.Test.Questions.ToList();

            var testgroups = _testService.GetTestGroupByTestId(id);

            model.TestGroupList.Add(new SelectListItem { Value = "0", Text = "Select Test Group" });
           

            foreach (var item in testgroups)
            {
                model.TestGroupList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.SelectedTestGroup });
            }

            if (model.SelectedTestGroup > 0)
            {
                model.QuestionList = model.QuestionList.Where(k => k.TestGroupId == model.SelectedTestGroup).ToList();
            }

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult NewQuestion(int id, int groupid)
        {
            var test = _testService.GetTest(id);

            if(test==null)
            {
                AddNotification(NotifyType.Error, "Test not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            if(test.Questions.Count(k=>k.IsParent==false || k.IsParent==null)>=test.TotalQuestion)
            {
                AddNotification(NotifyType.Error, "Total Question already added. You are trying to add more question than limit!!", true);
            }

            var model = new QuestionViewModel();
            model.Test = test;


            var pquestions = _testService.GetParentQuestions(id,groupid);
            model.ParentQuestions.Add(new SelectListItem { Value = "0", Text = "Select Parent Question" });

            foreach (var item in pquestions)
            {
                model.ParentQuestions.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Clean_QuestionText, Selected=model.SelectedParentQuestion==item.Id });
            }

            var testGroups = _testService.GetTestGroupByTestId(id);
            model.TestGroupList.Add(new SelectListItem { Value = "0", Text = "Select Test Group" });
            model.SelectedTestGroup = groupid;
            foreach (var item in testGroups)
            {
                model.TestGroupList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == groupid });
            }

            //add test type 
            var qPatterns = Enum.GetValues(typeof(QuestionPattern)).Cast<QuestionPattern>().ToList();
            model.QuestionPatternList.Add(new SelectListItem { Value = "0", Text = "Select Question Pattern" });
            foreach (var item in qPatterns)
            {
                model.QuestionPatternList.Add(new SelectListItem() { Value = item.ToString(), Text = item.ToString() });
            }

            return View(model);
        }

        [HttpPost]
        public ActionResult NewQuestion(int id, int groupid,QuestionViewModel model)
        {
            var test = _testService.GetTest(id);

            if (test == null)
            {
                AddNotification(NotifyType.Error, "Test not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            if (test.Questions.Count(k=>k.IsParent==false ||k.IsParent==null) >= test.TotalQuestion)
            {
                AddNotification(NotifyType.Error, "Total Question already added. You are trying to add more question than limit!!", true);
                return RedirectToAction("TestQuestions", new { id = test.Id, groupid = model.SelectedTestGroup });
            }



            if (model.IsParentQuestion!=true && model.SelectedQuestionPattern=="0")
            {
                ModelState.AddModelError("", "Please select the Question Pattern!!");
            }

          
                        
            model.Test = test;

            if(ModelState.IsValid)
            {
                var question = new NA.Data.Models.Question
                {                   
                    DisplayOrder = model.DisplayOrder,
                    QuestionText = model.QuetionText,
                    Clean_QuestionText = model.CleanQuetionText,                    
                    TestId = test.Id,
                    CourseId = test.CourseId
                };

                if (model.IsParentQuestion == true)
                {
                    question.IsParent = true;
                }
                else
                {
                    question.QuestionCode = model.QuestionCode;
                    question.QuestionDescription = model.Description;
                    question.IsTimeLimit = model.IsTimeLimit;
                    question.AnswerDescription = model.AnswerDescription;
                    question.Score = model.Score;
                    question.IsParent = false;


                    if (model.SelectedQuestionPattern != "0")
                    {
                        QuestionPattern qp = (QuestionPattern)Enum.Parse(typeof(QuestionPattern), model.SelectedQuestionPattern);
                        question.QuestionPatternId = (int)qp;
                    }

                    if (model.SelectedTestGroup > 0)
                    {
                        question.TestGroupId = model.SelectedTestGroup;
                    }

                    if (model.SelectedParentQuestion > 0)
                    {
                        question.ParentQuestionId = model.SelectedParentQuestion;
                    }
                }

                _testService.InsertQuestion(question);

                AddNotification(NotifyType.Success, "Question Added successfully.", true);

                return RedirectToAction("TestQuestions", new { id = test.Id, groupid = model.SelectedTestGroup });
            }

            var pquestions = _testService.GetParentQuestions(id, groupid);
            model.ParentQuestions.Add(new SelectListItem { Value = "0", Text = "Select Parent Question" });

            foreach (var item in pquestions)
            {
                model.ParentQuestions.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Clean_QuestionText, Selected = model.SelectedParentQuestion == item.Id });
            }

            var testGroups = _testService.GetTestGroupByTestId(id);
            model.TestGroupList.Add(new SelectListItem { Value = "0", Text = "Select Test Group" });
            model.SelectedTestGroup = groupid;
            foreach (var item in testGroups)
            {
                model.TestGroupList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.SelectedTestGroup});
            }

            //add test type 
            var qPatterns = Enum.GetValues(typeof(QuestionPattern)).Cast<QuestionPattern>().ToList();
            model.QuestionPatternList.Add(new SelectListItem { Value = "0", Text = "Select Question Pattern" });
            foreach (var item in qPatterns)
            {
                model.QuestionPatternList.Add(new SelectListItem() { Value = item.ToString(), Text = item.ToString(),Selected=item.ToString()==model.SelectedQuestionPattern });
            }

          
            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult DeleteQuestion(int id)
        {
            var question = _testService.GetQuestion(id);

           
            if (question == null)
            {
                AddNotification(NotifyType.Error, "Question not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }
            else
            {
                try
                {
                    _testService.DeteleQuestion(question);

                    AddNotification(NotifyType.Success, "Question deleted Successfully!!", true);
                }
                catch(Exception ex)
                {
                    AddNotification(NotifyType.Error, ex.Message, true);
                }
            }




            return RedirectToAction("TestQuestions", new { id = question.TestId, groupid= question.TestGroupId==null?0:(int)question.TestGroupId});
        }

        [NewAppAuthorizeAttribute]
        public ActionResult UploadQuestionContent(int id)
        {
            var question = _testService.GetQuestion(id);
            

            if (question == null)
            {
                AddNotification(NotifyType.Error, "Question not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            var model = new QuestionContentViewModel();
            model.Question = question;

            //add test type 
            var cTypes = _testService.GetContentTypes();
            model.ContentTypeList.Add(new SelectListItem { Value = "0", Text = "Select Content Type" });
            foreach (var item in cTypes)
            {
                model.ContentTypeList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name});
            }

            return View(model);
        }

        [HttpPost]
        public ActionResult UploadQuestionContent(int id, QuestionContentViewModel model)
        {
            var question = _testService.GetQuestion(id);

            if (question == null)
            {
                AddNotification(NotifyType.Error, "Question not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            if (model.SelectedContentType<=0)
            {
                ModelState.AddModelError("", "Please select the content type!!");
            }

            if(ModelState.IsValid)
            {
                if (model.file != null && model.file.ContentLength > 0)
                {
                    try
                    {


                        var fileName = System.IO.Path.GetFileName(model.file.FileName);
                        string prefix = DateTime.Now.Date.Year + "" + DateTime.Now.Date.Month + "" + DateTime.Now.Date.Day + "" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second;
                        fileName = prefix + fileName;
                        var path = System.IO.Path.Combine(Server.MapPath("~/Content/Images/Questions/"), fileName);




                        NA.Data.Models.Content content = new NA.Data.Models.Content
                        {
                            Title = model.Title,
                            Description = model.Description,
                            ContentPath = fileName,
                            ContentTypeId=model.SelectedContentType,
                            UploadedOn = DateTime.UtcNow
                        };

                      

                        _testService.InsertContent(content);
                        question.QuestionContentId = content.Id;
                        _testService.UpdateQuestion(question);


                        model.file.SaveAs(path);

                    }
                    catch (Exception ex)
                    {
                        LogException(ex);
                    }
                }

                AddNotification(NotifyType.Success, "Content uploaded successfully.", true);

                return RedirectToAction("TestQuestions", new { id = question.TestId, groupid = question.TestGroup == null ? 0 : (int)question.TestGroupId });
            }

            model.Question = question;

            //add test type 
            var cTypes = _testService.GetContentTypes();
            model.ContentTypeList.Add(new SelectListItem { Value = "0", Text = "Select Content Type" });
            foreach (var item in cTypes)
            {
                model.ContentTypeList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name });
            }

            return View(model);
        }


        [NewAppAuthorize]
        public ActionResult QuestionChoices(int id)
        {
            var question = _testService.GetQuestion(id);

            if (question == null)
            {
                AddNotification(NotifyType.Error, "Question not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            var model = new QuestionChoiceViewModel();
            model.Question = question;
            model.QuestionChoiceList = _testService.GetQuestionChoices(id);

            return View(model);
        }

        [HttpPost]
        public ActionResult QuestionChoices(int id, QuestionChoiceViewModel model)
        {
            var question = _testService.GetQuestion(id);

            if (question == null)
            {
                AddNotification(NotifyType.Error, "Question not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            if(model.IsCorrectChoice && question.QuestionPatternId==0 && question.QuestionChoices.Count(k=>k.IsCorrect==true)>0)
            {
                ModelState.AddModelError("", "Correct choice already added. Please check it!");
            }

            if (ModelState.IsValid)
            {
                
                var choice = new NA.Data.Models.QuestionChoice
                {
                    Code = model.ChoiceCode,
                    DisplayOrder = model.DisplayOrder,
                    DisplayText = model.DisplayText,
                    IsCorrect = model.IsCorrectChoice,
                    Score = model.Score,
                    QuestionId = question.Id
                };

                _testService.InsertChoice(choice);

                AddNotification(NotifyType.Success, "Question Choice added successfully.", true);

                model = new QuestionChoiceViewModel();
            }

            model.Question = question;
            model.QuestionChoiceList = _testService.GetQuestionChoices(id);

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult DeleteQuestionChoices(int id)
        {
            var choice = _testService.GetChoice(id);

            if (choice == null)
            {
                AddNotification(NotifyType.Error, "Question choice not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }
            else
            {
                _testService.DeteleChoice(choice);

                AddNotification(NotifyType.Success, "Question choice deleted Successfully!!", true);
            }


            return RedirectToAction("QuestionChoices", new { id = choice.QuestionId });
        }

        [NewAppAuthorizeAttribute]
        public ActionResult UpdateQuestion(int id)
        {
            var question = _testService.GetQuestion(id);

            if (question == null)
            {
                AddNotification(NotifyType.Error, "Question not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            var model = new QuestionViewModel();
            model.Test = question.Test;
            model.QuestionCode = question.QuestionCode;
            model.DisplayOrder = question.DisplayOrder==null?0:(int)question.DisplayOrder;
            model.QuetionText = question.QuestionText;
            model.Description = question.QuestionDescription;
            model.IsTimeLimit = question.IsTimeLimit == null ? false : (bool)question.IsTimeLimit;
            model.AnswerDescription = question.AnswerDescription;
            model.Score = question.Score==null?0:(decimal)question.Score;
            model.CleanQuetionText = question.Clean_QuestionText;

            model.IsParentQuestion = question.IsParent == null ? false : (bool)question.IsParent;

            model.SelectedParentQuestion = question.ParentQuestionId == null ? 0 : (int)question.ParentQuestionId;

           
            model.TestGroupList.Add(new SelectListItem { Value = "0", Text = "Select Test Group" });
            model.SelectedTestGroup = question.TestGroupId == null ? 0 : (int)question.TestGroupId; ;
            foreach (var item in model.Test.TestGroups.OrderBy(k=>k.Title))
            {
                model.TestGroupList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.SelectedTestGroup });
            }

            var pquestions = _testService.GetParentQuestions(question.TestId, model.SelectedTestGroup);
            model.ParentQuestions.Add(new SelectListItem { Value = "0", Text = "Select Parent Question" });
            foreach (var item in pquestions)
            {
                model.ParentQuestions.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Clean_QuestionText, Selected = model.SelectedParentQuestion == item.Id });
            }

            //add test type 
            var qPatterns = Enum.GetValues(typeof(QuestionPattern)).Cast<QuestionPattern>().ToList();
            model.QuestionPatternList.Add(new SelectListItem { Value = "0", Text = "Select Question Pattern" });
            if(question.QuestionPatternId!=null)
            {
                model.SelectedQuestionPattern = ((QuestionPattern)(int)question.QuestionPatternId).ToString();
            }
            foreach (var item in qPatterns)
            {
                model.QuestionPatternList.Add(new SelectListItem() { Value = item.ToString(), Text = item.ToString(),Selected=item.ToString()==model.SelectedQuestionPattern });
            }

            return View(model);          
        }

        [HttpPost]
        public ActionResult UpdateQuestion(int id, QuestionViewModel model)
        {
            var question = _testService.GetQuestion(id);

            if (question == null)
            {
                AddNotification(NotifyType.Error, "Question not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            model.Test = question.Test;

            if (ModelState.IsValid)
            {

                question.Clean_QuestionText = model.CleanQuetionText;
                question.QuestionText = model.QuetionText;
                if (model.IsParentQuestion == true)
                {

                    question.IsParent = true;
                    if (model.SelectedTestGroup > 0)
                    {
                        question.TestGroupId = model.SelectedTestGroup;
                    }
                }
                else
                {
                    question.QuestionCode = model.QuestionCode;
                    question.DisplayOrder = model.DisplayOrder;
                   
                    question.QuestionDescription = model.Description;
                    question.IsTimeLimit = model.IsTimeLimit;
                    question.AnswerDescription = model.AnswerDescription;
                    question.Score = model.Score;
                   

                    question.IsParent = false;

                    if(model.SelectedParentQuestion>0)
                    {
                        question.ParentQuestionId = model.SelectedParentQuestion;
                    }

                    if (model.SelectedQuestionPattern != "0")
                    {
                        QuestionPattern qp = (QuestionPattern)Enum.Parse(typeof(QuestionPattern), model.SelectedQuestionPattern);
                        question.QuestionPatternId = (int)qp;
                    }

                    if (model.SelectedTestGroup > 0)
                    {
                        question.TestGroupId = model.SelectedTestGroup;
                    }
                }

                _testService.UpdateQuestion(question);

                AddNotification(NotifyType.Success, "Question Updated successfully.", true);

                return RedirectToAction("TestQuestions", new { id = model.Test.Id, groupid = model.SelectedTestGroup });
            }

            model.TestGroupList.Add(new SelectListItem { Value = "0", Text = "Select Test Group" });

           
            foreach (var item in model.Test.TestGroups.OrderBy(k => k.Title))
            {
                model.TestGroupList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.SelectedTestGroup });
            }

            var pquestions = _testService.GetParentQuestions(question.TestId, model.SelectedTestGroup);
            model.ParentQuestions.Add(new SelectListItem { Value = "0", Text = "Select Parent Question" });
            foreach (var item in pquestions)
            {
                model.ParentQuestions.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Clean_QuestionText, Selected = model.SelectedParentQuestion == item.Id });
            }

            //add test type 
            var qPatterns = Enum.GetValues(typeof(QuestionPattern)).Cast<QuestionPattern>().ToList();
            model.QuestionPatternList.Add(new SelectListItem { Value = "0", Text = "Select Question Pattern" });
           
            foreach (var item in qPatterns)
            {
                model.QuestionPatternList.Add(new SelectListItem() { Value = item.ToString(), Text = item.ToString(), Selected = item.ToString() == model.SelectedQuestionPattern });
            }

            return View(model);
        }
       
       

        #endregion
        
        #region TestGroup

        [NewAppAuthorizeAttribute]
        public ActionResult TestGroups(int id)
        {
            var test = _testService.GetTest(id);

            if (test == null)
            {
                AddNotification(NotifyType.Error, "Test not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }
            var model = new TestGroupListViewModel();
            model.Test = test;
            model.TestGroupList = _testService.GetTestGroupByTestId(id);

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult NewTestGroup(int id)
        {
            var test = _testService.GetTest(id);

            if (test == null)
            {
                AddNotification(NotifyType.Error, "Test not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            var model =new TestGroupViewModel();
            model.Test = test;

            return View(model);
        }

        [HttpPost]
        public ActionResult NewTestGroup(int id,TestGroupViewModel model)
        {
            var test = _testService.GetTest(id);

            if (test == null)
            {
                AddNotification(NotifyType.Error, "Test not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            if(ModelState.IsValid)
            {
                var testgroup = new NA.Data.Models.TestGroup
                {
                    GroupCode=model.TestGroupCode,
                    DisplayOrder=model.DisplayOrder,
                    Title=model.Title,
                    Description=model.Description,
                    IsTimeLimit=model.IsTimeLimit,
                    TotalNoOfQuestions=model.TotalQuestion,
                    IsShowRandomSequence=model.IsShowRandomSequence,
                    TimeInMinutes = model.TimeLimit,
                    TestId=test.Id
                };

                if(model.IsTimeLimit)
                {
                    testgroup.TimeInMinutes = model.TimeLimit;
                }

                _testService.InsertTestGroup(testgroup);

                AddNotification(NotifyType.Success, "Test group added successfully.", true);

                return RedirectToAction("TestGroups", new { id = test.Id });
            }

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult UpdateTestGroup(int id)
        {
            var testgroup = _testService.GetTestGroup(id);

            if (testgroup == null)
            {
                AddNotification(NotifyType.Error, "Test group not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            var model = new TestGroupViewModel();
            model.Test = testgroup.Test;
            model.TestGroupCode = testgroup.GroupCode;
            model.DisplayOrder = testgroup.DisplayOrder;
            model.Title = testgroup.Title;
            model.Description = testgroup.Description;
            model.IsTimeLimit = testgroup.IsTimeLimit;
            model.TotalQuestion = testgroup.TotalNoOfQuestions;
            model.IsShowRandomSequence = testgroup.IsShowRandomSequence == null ? false : (bool)testgroup.IsShowRandomSequence;

            if (model.IsTimeLimit)
            {
                testgroup.TimeInMinutes = model.TimeLimit;
            }

            return View(model);
        }

        [HttpPost]
        public ActionResult UpdateTestGroup(int id, TestGroupViewModel model)
        {
            var testgroup = _testService.GetTestGroup(id);

            if (testgroup == null)
            {
                AddNotification(NotifyType.Error, "Test group not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }

            if (ModelState.IsValid)
            {
                
                    testgroup.GroupCode = model.TestGroupCode;
                    testgroup.DisplayOrder = model.DisplayOrder;
                    testgroup.Title = model.Title;
                    testgroup.Description = model.Description;
                    testgroup.IsTimeLimit = model.IsTimeLimit;
                    testgroup.TotalNoOfQuestions = model.TotalQuestion;
                    testgroup.IsShowRandomSequence = model.IsShowRandomSequence;                   
               

                if (model.IsTimeLimit)
                {
                    testgroup.TimeInMinutes = model.TimeLimit;
                }

                _testService.UpdateTestGroup(testgroup);

                AddNotification(NotifyType.Success, "Test group updated successfully.", true);

                return RedirectToAction("TestGroups", new { id = testgroup.TestId });
            }

            return View(model);
        }

        [NewAppAuthorizeAttribute]
        public ActionResult DeleteTestGroup(int id)
        {
            var choice = _testService.GetTestGroup(id);

            int testid = 0;

            if (choice == null)
            {
                AddNotification(NotifyType.Error, "Test gorup not found!!", true);
                return RedirectToAction("Index", new { id = 0 });
            }
            else
            {
                testid = choice.TestId == null ? 0 : (int)choice.TestId;
                _testService.DeteleTestGroup(choice);

                AddNotification(NotifyType.Success, "Test group deleted Successfully!!", true);
            }


            return RedirectToAction("TestGroups", new { id = testid });
        }

        [NewAppAuthorizeAttribute]
        public ActionResult AttemptedTests()
        {
            var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
            

            var model = new AttemptedTestsViewModel();
            if (user.AppRoles.Count(k => k.Name == "Administrator") > 0)
            {
                model.TestResultList = _testService.GetAllTestResults();
                model.IsFor = "Administrator";
            }
            else if(user.AppRoles.Count(k => k.Name == "Registered") > 0)
            {
                model.TestResultList = _testService.GetAllTestResults().Where(k=>k.UserId==user.Id).ToList();
                model.IsFor = "Registered";
            }

            //get distinct test
            var tList = model.TestResultList.GroupBy(k => k.TestId).Select(g => g.First()).ToList();
            model.TestList.Add(new SelectListItem { Value = "0", Text = "Select Test" });

            foreach (var item in tList)
            {
                model.TestList.Add(new SelectListItem { Value = item.TestId.ToString(), Text = item.Test.Title });
            }

            return View(model);
        }


        [NewAppAuthorizeAttribute]
        public ActionResult UpdateTest(int id)
        {
            //TestType tType = (TestType)Enum.Parse(typeof(TestType), model.SelectedTestType);

            var test = _testService.GetTest(id);

            if (test == null)
            {
                AddNotification(NotifyType.Error, "Invalid Test update request!", true);

                return RedirectToAction("Index", new { id = 0 });
            }

            var model = new TestViewModel();

            if (test.DifficultType != null)
            {
                model.SelectedTestType = (int)test.DifficultTypeId;
            }

            //add test type 
            var tTypes = _testService.getTestDifficultTypeList();
            model.TestTypeList.Add(new SelectListItem { Value = "0", Text = "Select Test Type" });
            foreach (var item in tTypes)
            {
                model.TestTypeList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name, Selected = item.Id == model.SelectedTestType });
            }

            //Add Test language

            if (test.TestLanguage != null)
            {
                model.SelectedLanguage = (int)test.TestLanguageId;
            }

            var tLanguage = _testService.getTestLanguages();
            model.TestLanguageList.Add(new SelectListItem { Value = "0", Text = "Select Test Language" });
            foreach (var item in tLanguage)
            {
                model.TestLanguageList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name, Selected = item.Id == model.SelectedLanguage });
            }

            //add test subject
            var subjects = _testService.GetAllSubject();

            model.SelectedTestSubject = test.SubjectId == null ? 0 : (int)test.SubjectId;

            model.TestSubjectList.Add(new SelectListItem { Value = "0", Text = "Select Test Subject" });
            foreach (var item in subjects)
            {
                model.TestSubjectList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.SelectedTestSubject });
            }


            var courses = _courseService.GetAllCourse(true);

            model.CourseList.Add(new SelectListItem { Text = "Select Course", Value = "0" });
            foreach (var item in courses)
            {
                model.CourseList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title,Selected=item.Id==test.CourseId });
            }


            NA.Services.Examination.IExaminationService _examService = new NA.Services.Examination.ExaminationService();
            var examinations = _examService.GetAllExamination();

            model.ExaminationList.Add(new SelectListItem { Text = "Select Examination", Value = "0" });
            foreach (var item in examinations)
            {
                model.ExaminationList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == test.ExaminationId });
            }
          



            model.TestCode = test.TestCode;
            model.Title = test.Title;
            model.Description = test.Description;
            model.IsActive = test.IsActive == null ? false : (bool)test.IsActive;
            model.IsPaid = test.IsPaid == null ? false : (bool)test.IsPaid;
            model.IsTimeLimit = test.IsTimeLimit == null ? false : (bool)test.IsTimeLimit;
            model.IsNegativeMarking = test.IsNegativeMarking == null ? false : (bool)test.IsNegativeMarking;
            model.TotalQuestion = test.TotalQuestion == null ? 0 : (int)test.TotalQuestion;
            model.IsShowRandomSequence = test.IsShowRandomSequence == null ? false : (bool)test.IsShowRandomSequence;
            model.IsPublished = test.IsPublished == null ? false : (bool)test.IsPublished;
            model.MetaData = test.MetaData;
            model.IsForRegistedUser = test.IsForRegistedUser == null ? false : (bool)test.IsForRegistedUser;
            model.CourseId = test.CourseId==null?0:(int)test.CourseId;
            model.ExaminationId = test.ExaminationId == null ? 0 : (int)test.ExaminationId;
            model.IsShowAnswer = test.IsShowAnswer == null ? false : (bool)test.IsShowAnswer;
            model.TimeLimit = test.MaxTimeInMinutes == null ? 0 : (int)test.MaxTimeInMinutes;

            return View(model);
        }

        [HttpPost]
        public ActionResult UpdateTest(int id, TestViewModel model)
        {
            //TestType tType = (TestType)Enum.Parse(typeof(TestType), model.SelectedTestType);

           

            if (model.SelectedLanguage <=0)
            {

                ModelState.AddModelError("", "Please select test language!!");

            }

            if (model.SelectedTestSubject <= 0)
            {

                ModelState.AddModelError("", "Please select subject of the test!!");

            }

            if (model.SelectedTestType <=0)
            {
                ModelState.AddModelError("", "Please select Type of the test!!");
            }
            if (model.TotalQuestion <= 0)
            {
                ModelState.AddModelError("", "Please enter the total question more than 0!!");
            }

            if (ModelState.IsValid)
            {

                var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);

                var test = _testService.GetTest(id);
                
                    test.TestCode = model.TestCode;
                    test.Title = model.Title;
                    test.Description = model.Description;
                    test.IsActive = model.IsActive;
                    test.IsPaid = model.IsPaid;
                    test.IsTimeLimit = model.IsTimeLimit;
                    test.IsNegativeMarking = model.IsNegativeMarking;
                    test.TotalQuestion = model.TotalQuestion;
                    test.SubjectId = model.SelectedTestSubject;
                    test.IsShowRandomSequence = model.IsShowRandomSequence;
                    test.IsShowAnswer = model.IsShowAnswer;
                    test.IsPublished = model.IsPublished;
                    test.MetaData = model.MetaData;
                    test.IsForRegistedUser = model.IsForRegistedUser;
                    

                if (model.IsPaid)
                {
                    test.TestFee = model.TestFee;
                }

                if (model.IsNegativeMarking)
                {
                    test.NegativeMaringInPercentage = model.NegativeMarkingPercentage;
                }

                if (model.IsTimeLimit)
                {
                    test.MaxTimeInMinutes = model.TimeLimit;
                }

                if (model.SelectedTestType>0)
                {
                    
                    test.DifficultTypeId = (int)model.SelectedTestType;
                }

                if (model.SelectedLanguage>0)
                {
                    
                    test.TestLanguageId = (int)model.SelectedLanguage;
                }

                if (model.CourseId > 0)
                {
                    test.CourseId = model.CourseId;
                }

                if (model.ExaminationId > 0)
                {
                    test.ExaminationId = model.ExaminationId;
                }


                _testService.UpdateTest(test);

                AddNotification(NotifyType.Success, "Test Updated successfully.", true);

                return RedirectToAction("Index", new { id =0 });

            }


            //add test type 
            var tTypes = _testService.getTestDifficultTypeList();
            model.TestTypeList.Add(new SelectListItem { Value = "0", Text = "Select Test Type" });
            foreach (var item in tTypes)
            {
                model.TestTypeList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name, Selected = item.Id == model.SelectedTestType });
            }

            //Add Test language
            var tLanguage = _testService.getTestLanguages();
            model.TestLanguageList.Add(new SelectListItem { Value = "0", Text = "Select Test Language" });
            foreach (var item in tLanguage)
            {
                model.TestLanguageList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Name, Selected = item.Id == model.SelectedLanguage });
            }

            //add test subject
            var subjects = _testService.GetAllSubject();

            model.TestSubjectList.Add(new SelectListItem { Value = "0", Text = "Select Test Subject" });
            foreach (var item in subjects)
            {
                model.TestSubjectList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.SelectedTestSubject });
            }


            var courses = _courseService.GetAllCourse(true);

            model.CourseList.Add(new SelectListItem { Text = "Select Course", Value = "0" });
            foreach (var item in courses)
            {
                model.CourseList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.CourseId });
            }


            NA.Services.Examination.IExaminationService _examService = new NA.Services.Examination.ExaminationService();
            var examinations = _examService.GetAllExamination();

            model.ExaminationList.Add(new SelectListItem { Text = "Select Examination", Value = "0" });
            foreach (var item in examinations)
            {
                model.ExaminationList.Add(new SelectListItem() { Value = item.Id.ToString(), Text = item.Title, Selected = item.Id == model.ExaminationId });
            }          

            return View(model);
        }
        #endregion


	}
}