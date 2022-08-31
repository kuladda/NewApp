using NA.Services.Account;
using NA.Services.Tests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace NewApp.Controllers
{
    public class TestApiController : ApiController
    {
        private readonly ITestService _testService;
        private readonly ICustomerService _customerService;
        private readonly IAuthenticationService _authenticationService;

        public TestApiController()
        {
            this._testService = new NA.Services.Tests.TestService();
            this._customerService=new NA.Services.Account.CustomerService();
            this._authenticationService = new NA.Services.Account.FormsAuthenticationService(this._customerService);
        }


        [Route("api/testapi/{id?}")]
        public NewApp.Models.TestBoard.TestStartViewModel Get(string id)
        {
            var test=_testService.GetTestByCode(id);

            var model = new NewApp.Models.TestBoard.TestStartViewModel();

            if (test == null)
            {
                model.TestCode = "NotFound";

                return model;
            }
           

           var user = _customerService.GetCustomerByUsername(System.Web.HttpContext.Current.User.Identity.Name);

            if(user==null)
            {
                model.UserId = 0;
                model.UserName = "Guest";
            }
            else
            {
                model.UserId = user.Id;

                if(user.Profiles.Count>0)
                {
                    var profile=user.Profiles.FirstOrDefault();
                    model.UserName = profile.FirstName + " " + profile.LastName;
                }
                else{
                    model.UserName = user.Username;
                }                
            }

            model.TestId = test.Id;
            model.TestCode = test.TestCode;
            model.Title = test.Title;
            model.Description = test.Description;
            model.TotalQuestion=test.TotalQuestion == null ? 0 : (int)test.TotalQuestion;
            model.QuestionId = test.Questions.Where(k=>k.IsParent==false || k.IsParent==null).OrderBy(k => k.DisplayOrder).FirstOrDefault().Id;
            model.IsTimeLimit = test.IsTimeLimit == null ? false : (bool)test.IsTimeLimit;
            model.TotalTime = test.MaxTimeInMinutes == null ? 0 : (int)test.MaxTimeInMinutes;
            

           return model;

        }

        [Route("api/StartPractice")]
        public int Post(Models.TestBoard.TestStartViewModel test)
        {
            int testresultid = 0;
            if (System.Web.HttpContext.Current.User.Identity.IsAuthenticated)
            {
                var user = _customerService.GetCustomerByUsername(System.Web.HttpContext.Current.User.Identity.Name);
                var tResult = _testService.GetIncompleteTestResultByUserid(user.Id, test.TestId);
                if (tResult == null)
                {
                    tResult = new NA.Data.Models.TestResult
                    {
                        TestId = test.TestId,
                        TestAssignOn = DateTime.UtcNow,
                        UserId = user.Id,
                        IPAddressFromConducted = (new NA.Services.Common.WebHelper()).GetCurrentIpAddress(),
                        IsTestCompleted = false
                    };

                    _testService.InsertTestResult(tResult);

                    
                }
                
               testresultid = tResult.Id;
            }
            else
            {
                string IPAddressFromConducted = (new NA.Services.Common.WebHelper()).GetCurrentIpAddress();
                var tResult = _testService.GetIncompleteTestResultByIPAddress(IPAddressFromConducted, test.TestId);
                if (tResult == null)
                {
                    tResult = new NA.Data.Models.TestResult
                    {
                        TestId = test.TestId,
                        TestAssignOn = DateTime.UtcNow,
                        IPAddressFromConducted = IPAddressFromConducted,
                        IsTestCompleted = false
                    };

                    _testService.InsertTestResult(tResult);

                    
                }
               testresultid = tResult.Id;
            }

            return testresultid;

        }

        [Route("api/GetQuestion/{id?}")]
        [HttpGet]
        public NewApp.Models.TestBoard.StartPracticeViewModel GetQuestion(int id)
        {
            var testresult = _testService.GetTestResult(id);

           

            var test = testresult.Test;

            var question = test.Questions.Where(k=>k.IsParent==false || k.IsParent==null).OrderBy(k => k.DisplayOrder).FirstOrDefault();

            if (testresult.QuestionsAnswers.Count>0 && testresult.QuestionsAnswers.Count < test.Questions.Count)
            {
                question = test.Questions.Where(k => k.IsParent == false || k.IsParent == null).OrderBy(k => k.DisplayOrder).FirstOrDefault(k => k.DisplayOrder > testresult.QuestionsAnswers.LastOrDefault().Question.DisplayOrder);

                if(question==null)
                    question = test.Questions.Where(k => k.IsParent == false || k.IsParent == null).OrderBy(k => k.DisplayOrder).LastOrDefault();
            }

            var model = MapModel(testresult, test, question);
           

            return model;

        }

        [Route("api/GetTestSummary/{id?}")]
        [HttpGet]
        public NewApp.Models.TestBoard.StartPracticeViewModel GetTestSummary(int id)
        {
            var testresult = _testService.GetTestResult(id);

            var test = testresult.Test;


            var question = test.Questions.OrderBy(k => k.DisplayOrder).FirstOrDefault();

          
            var model = MapModel(testresult, test, question);

            var qAnswers = testresult.QuestionsAnswers.GroupBy(k => k.QuestionId).Select(g => g.First()).ToList();
            model.TotalCorrectQuestions = qAnswers.Count(k => k.QuestionChoice.IsCorrect == true);
            model.TotalWorngQuestions = qAnswers.Count(k => k.QuestionChoice.IsCorrect == null || k.QuestionChoice.IsCorrect == false);

            model.NotAttemptTotal = model.TotalQuestion - qAnswers.Count;

            DateTime ddcomp=testresult.TestCompletedOn.Value;
            DateTime ddassing=testresult.TestAssignOn.Value;

          

            model.TimeSpent = ddcomp.Subtract(ddassing).ToString("hh\\:mm\\:ss");
            return model;

        }


        [Route("api/SelectOption")]
        [HttpPost]
        public NewApp.Models.TestBoard.StartPracticeViewModel SelectOption(Models.TestBoard.QChoice choice)
        {
            var testresult = _testService.GetTestResult(choice.TestResultId);

            var question = testresult.Test.Questions.Where(k => k.IsParent == false || k.IsParent == null).FirstOrDefault(k => k.QuestionChoices.Count(j => j.Id == choice.ChoiceId) > 0);

            if (testresult.QuestionsAnswers.Count(k => k.QuestionChoiceId == choice.ChoiceId) <= 0)
            {
                var qAnswer = new NA.Data.Models.QuestionsAnswer
                {
                    TestResultId = testresult.Id,
                    TestGroupId = question.TestGroupId,
                    QuestionId = question.Id,
                    QuestionChoiceId = choice.ChoiceId
                };

                _testService.InsertQuestionsAnswer(qAnswer);
            }

            var model = MapModel(testresult,testresult.Test,question);
            model.CurrentQuestion.SeletedChoice = choice;

            if(model.NextButtonDisable)
            {
                testresult.IsTestCompleted = true;
                testresult.TestCompletedOn = DateTime.UtcNow;
                _testService.UpdateTestResult(testresult);
            }

            return model;
        }


        [Route("api/FinishTest/{id?}")]
        [HttpGet]
        public int FinishTest(int id)
        {
            var testresult = _testService.GetTestResult(id);            

            if (testresult!=null)
            {
                testresult.IsTestCompleted = true;
                testresult.TestCompletedOn = DateTime.UtcNow;
                _testService.UpdateTestResult(testresult);
            }

            return id;
        }

        [Route("api/NextQuestion")]
        [HttpPost]
        public NewApp.Models.TestBoard.StartPracticeViewModel NextQuestion(Models.TestBoard.StartPracticeViewModel spModel)
        {
            var testresult = _testService.GetTestResult(spModel.TestResultId);
            var question = testresult.Test.Questions.Where(k => k.IsParent == false || k.IsParent == null).FirstOrDefault(k => k.DisplayOrder > spModel.CurrentQuestion.DisplayOrder);
            if (question == null)
            {
                question = testresult.Test.Questions.FirstOrDefault(k => k.Id == spModel.CurrentQuestion.QuestionId);
            }
            var model = MapModel(testresult,testresult.Test,question);

           
            
            return model;
        }

        [Route("api/PreviousQuestion")]
        [HttpPost]
        public NewApp.Models.TestBoard.StartPracticeViewModel PreviousQuestion(Models.TestBoard.StartPracticeViewModel spModel)
        {
            var testresult = _testService.GetTestResult(spModel.TestResultId);
            var question = testresult.Test.Questions.Where(k => k.IsParent == false || k.IsParent == null).LastOrDefault(k => k.DisplayOrder < spModel.CurrentQuestion.DisplayOrder);

            if(question==null)
            {
                question = testresult.Test.Questions.FirstOrDefault(k => k.Id == spModel.CurrentQuestion.QuestionId);
            }
            var model = MapModel(testresult, testresult.Test, question);

            return model;
        }


        [Route("api/getQuestionById")]
        [HttpGet]
        public NewApp.Models.TestBoard.StartPracticeViewModel getQuestionById(int testresultid, int questionid)
        {
            var testresult = _testService.GetTestResult(testresultid);
            var question = testresult.Test.Questions.Where(k => k.IsParent == false || k.IsParent == null).FirstOrDefault(k => k.Id == questionid);

            if (question == null)
            {
                question = testresult.Test.Questions.FirstOrDefault();
            }
            var model = MapModel(testresult, testresult.Test, question);

            return model;
        }


        private NewApp.Models.TestBoard.StartPracticeViewModel MapModel(NA.Data.Models.TestResult testresult, NA.Data.Models.Test test, NA.Data.Models.Question question)
        {

            var model = new NewApp.Models.TestBoard.StartPracticeViewModel();
            var user = _customerService.GetCustomerByUsername(System.Web.HttpContext.Current.User.Identity.Name);
            if (user == null)
            {
                model.UserId = 0;
                model.UserName = "Guest";
            }
            else
            {
                model.UserId = user.Id;

                if (user.Profiles.Count > 0)
                {
                    var profile = user.Profiles.FirstOrDefault();
                    model.UserName = profile.FirstName + " " + profile.LastName;
                }
                else
                {
                    model.UserName = user.Username;
                }
            }

            if (question.TestGroup != null)
            {
                model.Title = question.TestGroup.Title;
            }
            else
            {
                model.Title = test.TestCode;
            }
            model.TestResultId = testresult.Id;
            model.TotalQuestion = test.TotalQuestion == null ? 0 : (int)test.TotalQuestion;
            model.CurrentDateTime = DateTime.UtcNow;
            model.TestId = test.Id;
            model.IsShowAnswer = test.IsShowAnswer == null ? false : (bool)test.IsShowAnswer;
            model.IsTestCompleted = testresult.IsTestCompleted == null ? false : (bool)testresult.IsTestCompleted;
            model.IsTimeLimit = test.IsTimeLimit == null ? false : (bool)test.IsTimeLimit;
            model.TotalTime = test.MaxTimeInMinutes == null ? 0 : (int)test.MaxTimeInMinutes;

            int displayindex = 1;
            foreach (var item in test.Questions.Where(k => k.IsParent == false || k.IsParent == null))
            {                
                var tquestion = new NewApp.Models.TestBoard.TQuestion
                {
                    QuestionId=item.Id,
                    DisplayOrder = item.DisplayOrder == null ? 0 : (int)item.DisplayOrder,
                    QuestionCode=item.QuestionCode,
                    QuestionText=item.QuestionText,
                    DisplayIndex = displayindex
                };

                if(item.Question2!=null)
                {
                    tquestion.IsParentQuestion = true;
                    tquestion.ParentQuestion = item.Question2.QuestionText;

                    if (item.Question2.Content != null)
                    {
                        tquestion.IsParentContentAvailable = true;
                        if (item.Question2.Content.ContentType.Name.Equals("Image"))
                        {
                            tquestion.ParentContentPath = item.Question2.Content.ContentPath;
                        }
                    }
                }

                if (item.Id == question.Id)
                    tquestion.cssclass = "on";

                if (!string.IsNullOrEmpty(item.QuestionDescription) && item.QuestionDescription.Length > 5)
                {
                    tquestion.IsShowDescription = true;
                    tquestion.Description = item.QuestionDescription;
                }
                else
                {
                    tquestion.IsShowDescription = false;
                }


                if (item.Content != null)
                {
                    tquestion.IsContentAvailable = true;
                    if (item.Content.ContentType.Name.Equals("Image"))
                    {
                        tquestion.ContentPath = item.Content.ContentPath;
                    }
                }

                foreach (var itemCho in item.QuestionChoices.OrderBy(k => k.DisplayOrder))
                {

                    tquestion.Choices.Add(new Models.TestBoard.QChoice { TestResultId = testresult.Id, ChoiceCode = itemCho.Code, ChoiceId = itemCho.Id, ChoiceText = itemCho.DisplayText, IsCorrect = itemCho.IsCorrect == null ? false : (bool)itemCho.IsCorrect });

                }
                var qanswer = testresult.QuestionsAnswers.FirstOrDefault(k => k.QuestionId == item.Id);
                if (qanswer != null)
                {
                    tquestion.SeletedChoice = tquestion.Choices.FirstOrDefault(k => k.ChoiceId == qanswer.QuestionChoiceId);

                    if (tquestion.SeletedChoice.IsCorrect)
                    {
                        tquestion.cssclass = "correct";
                    }                        
                    else
                    {
                        tquestion.cssclass = "wrong";
                    }
                }

                model.Questions.Add(tquestion);

            displayindex++;
            }

            model.CurrentQuestion = model.Questions.FirstOrDefault(k => k.QuestionId == question.Id);

            var temp = test.Questions.Where(k => k.IsParent == false || k.IsParent == null).FirstOrDefault(k => k.DisplayOrder > question.DisplayOrder);
            if(temp!=null)
            {
                model.NextButtonDisable = false;
            }
            else
            {
                model.NextButtonDisable = true;
            }

            if (test.Questions.Where(k => k.IsParent == false || k.IsParent == null).FirstOrDefault(k => k.DisplayOrder < question.DisplayOrder) != null)
            {
                model.PreviousButtonDisable = false;
            }
            else
            {
                model.PreviousButtonDisable = true;
            }

            return model;
        }
    }
}
