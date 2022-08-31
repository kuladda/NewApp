using NA.Services.Account;
using NA.Services.Common;
using NA.Services.Tests;
using NewApp.Libraries;
using NewApp.Models.Test;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Controllers
{
    
    public class Test1Controller : BaseController
    {
        private readonly ITestService _testService;
        private readonly ICustomerService _customerService;
        private readonly IWebHelper _webHelper;


        public Test1Controller()
        {
            this._testService = new NA.Services.Tests.TestService();
            this._customerService = new NA.Services.Account.CustomerService();
            this._webHelper = new NA.Services.Common.WebHelper();
        }
        //
        // GET: /Test/
        [EncryptedActionParameter]
        public ActionResult Index(int id)
        {
            var test = _testService.GetTest(id);
            if (test == null)
            {
                AddNotification(NotifyType.Error, "Test not found!!", true);
                return RedirectToAction("Index", "Home", null);
            }

            if (test.IsForRegistedUser == true)
            {

                if (!HttpContext.User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account", new { returnUrl = "~/Test/Index/" + id.ToString() });
                }
            }

            TempData["MetaData"] = test.MetaData;

            return View(test);
        }

        [EncryptedActionParameter]
        public ActionResult Test(int id)
        {
            var test = _testService.GetTest(id);
            if (test == null)
            {
                AddNotification(NotifyType.Error, "Test not found!!", true);
                return RedirectToAction("Index", "Home", null);
            }

            if (test.IsForRegistedUser == true)
            {
                if (!HttpContext.User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account", new { returnUrl = "~/Test/Test/" + id.ToString() });
                }
            }

            TempData["MetaData"] = test.MetaData;

            var model = new TestEngineViewModel();

            model.IsTestStarted = true;
            model.Test = test;

            if (HttpContext.User.Identity.IsAuthenticated)
            {
                var user = _customerService.GetCustomerByUsername(HttpContext.User.Identity.Name);
                var tResult = _testService.GetIncompleteTestResultByUserid(user.Id, test.Id);
                if (tResult == null)
                {
                    tResult = new NA.Data.Models.TestResult
                    {
                        TestId = test.Id,
                        TestAssignOn = DateTime.UtcNow,
                        UserId = user.Id,
                        IPAddressFromConducted = _webHelper.GetCurrentIpAddress(),
                        IsTestCompleted = false
                    };

                    _testService.InsertTestResult(tResult);

                    model.TestResult = tResult;
                    model.TestResultId = tResult.Id;
                    model.CurrentDisplayOrder = 1;
                }
                else
                {
                    model.TestResult = tResult;
                    model.TestResultId = tResult.Id;

                    var lAnswer = _testService.GetQuestionsAnswerByTestResultid(tResult.Id).LastOrDefault();
                    if (lAnswer == null)
                    {
                        model.CurrentDisplayOrder = 1;
                    }
                    else
                    {
                        model.CurrentDisplayOrder = lAnswer.Question.DisplayOrder == null ? 1 : (int)lAnswer.Question.DisplayOrder + 1;
                    }
                }
            }
            else
            {
                string IPAddressFromConducted = _webHelper.GetCurrentIpAddress();
                var tResult = _testService.GetIncompleteTestResultByIPAddress(IPAddressFromConducted, test.Id);
                if (tResult == null)
                {
                    tResult = new NA.Data.Models.TestResult
                    {
                        TestId = test.Id,                        
                        TestAssignOn = DateTime.UtcNow,
                        IPAddressFromConducted = IPAddressFromConducted,
                        IsTestCompleted = false
                    };

                    _testService.InsertTestResult(tResult);

                    model.TestResult = tResult;
                    model.TestResultId = tResult.Id;
                    model.CurrentDisplayOrder = 1;
                }
                else
                {
                    model.TestResult = tResult;
                    model.TestResultId = tResult.Id;

                    var lAnswer = _testService.GetQuestionsAnswerByTestResultid(tResult.Id).LastOrDefault();
                    if (lAnswer == null)
                    {
                        model.CurrentDisplayOrder = 1;
                    }
                    else
                    {
                        model.CurrentDisplayOrder = lAnswer.Question.DisplayOrder == null ? 1 : (int)lAnswer.Question.DisplayOrder + 1;
                    }
                }
            }

            return View(model);
        }

        [EncryptedActionParameter]
        [HttpPost]
        public ActionResult Test(int id, TestEngineViewModel model)
        {
            var test = _testService.GetTest(id);
            if (test == null)
            {
                AddNotification(NotifyType.Error, "Test not found!!", true);
                return RedirectToAction("Index", "Home", null);
            }

            if (test.IsForRegistedUser == true)
            {
                if (!HttpContext.User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account", new { returnUrl = "~/Test/Test/" + id.ToString() });
                }
            }

            TempData["MetaData"] = test.MetaData;


            model.Test = test;

            var currentQuestion = test.Questions.FirstOrDefault(k => k.DisplayOrder == model.CurrentDisplayOrder);

            if (currentQuestion.QuestionPatternId == (int)QuestionPattern.SingleChoice)
            {
                string selChoiceId = "QuestionChoice";

                if (Request.Form[selChoiceId] != null)
                {
                    
                    int choiceid = 0;
                    if (int.TryParse(Request.Form[selChoiceId], out choiceid))
                    {
                        var cQuestion = test.Questions.FirstOrDefault(k => k.DisplayOrder == model.CurrentDisplayOrder);

                        var qAnswer = _testService.GetQuestionsAnswer(model.TestResultId, cQuestion.Id);
                        if (qAnswer == null)
                        {

                            qAnswer = new NA.Data.Models.QuestionsAnswer
                            {
                                TestResultId = model.TestResultId,
                                TestGroupId = cQuestion.TestGroupId,
                                QuestionId = cQuestion.Id,
                                SubmittedOnUtc=DateTime.UtcNow,
                                QuestionChoiceId = choiceid
                            };

                            _testService.InsertQuestionsAnswer(qAnswer);
                        }
                        else
                        {
                            qAnswer.QuestionChoiceId = choiceid;
                            qAnswer.SubmittedOnUtc = DateTime.UtcNow;
                            _testService.UpdateQuestionsAnswer(qAnswer);
                        }

                        if (model.CurrentDisplayOrder == test.Questions.Count)
                        {
                            var testresult = _testService.GetTestResult(model.TestResultId);
                            if(testresult!=null)
                            {
                                testresult.IsTestCompleted = true;
                                testresult.TestCompletedOn = DateTime.UtcNow;

                                _testService.UpdateTestResult(testresult);
                            }
                            return RedirectToAction("TestSummary", new { id = model.TestResultId });                            
                        }
                        else
                        {
                            return RedirectToAction("Test", new { id = test.Id });
                        }
                    }
                }
                else
                {
                    AddNotification(NotifyType.Error, "Please select the options of the question!", true);
                }
            }
            else if (currentQuestion.QuestionPatternId == (int)QuestionPattern.MultipleChoice)
            {

            }
            else if (currentQuestion.QuestionPatternId == (int)QuestionPattern.Text)
            {

            }

            model.TestResult = _testService.GetTestResult(model.TestResultId);




            return View(model);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id">Test Result id</param>
        /// <returns></returns>
        /// 
        [EncryptedActionParameter]
        [AllowAnonymous]
        public ActionResult TestSummary(int id)
        {
            var testResult = _testService.GetTestResult(id);

            

            if (testResult == null)
            {
                AddNotification(NotifyType.Error, "TestResult not found!!", true);
                return RedirectToAction("Index", "Home", null);
            }

            var qAnswers = testResult.QuestionsAnswers.GroupBy(k=>k.QuestionId).Select(g=>g.First()).ToList();
            var model = new TestSummaryViewModel();
            model.TestResult = testResult;
            model.TestResultid = testResult.Id;
            model.TotalCorrectQuestions = qAnswers.Count(k => k.QuestionChoice.IsCorrect == true);
            model.TotalWorngQuestions = qAnswers.Count(k => k.QuestionChoice.IsCorrect==null || k.QuestionChoice.IsCorrect == false);

            return View(model);
        }

        
        public ActionResult TestBoard(string id)
        {
            ViewBag.testid = id;

            var test = _testService.GetTestByCode(id);

            return View(test);
        }


        public JsonResult getTest(int id)
        {
            var test = _testService.GetTest(id);

            return Json(test, JsonRequestBehavior.AllowGet);
        }

    }
}