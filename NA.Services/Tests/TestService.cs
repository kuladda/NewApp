using NA.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NA.Services.Tests
{
    public partial class TestService:ITestService
    {
        #region Fields

        private readonly NA.Data.Models.TestDBEntities dbContext;
       
        #endregion
        public TestService()
        {
            this.dbContext = new Data.Models.TestDBEntities();
        }



        public List<TestLanguage> getTestLanguages()
        {
            return dbContext.TestLanguages.ToList();
        }

        public List<DifficultType> getTestDifficultTypeList()
        {
            return dbContext.DifficultTypes.ToList();
        }

        #region test
        public List<Test> GetAllTest()
        {
            return dbContext.Tests.ToList();
        }

        public Test GetTest(int testId)
        {
            return dbContext.Tests.FirstOrDefault(m => m.Id == testId);
        }

        public Test GetTestByCode(string testcode)
        {
            return dbContext.Tests.FirstOrDefault(m => m.TestCode == testcode);
        }

        public void InsertTest(Test test)
        {
            if(test!=null)
            {
                dbContext.Tests.Add(test);
                dbContext.SaveChanges();
            }
        }
        public void UpdateTest(Test test)
        {
            if (test != null)
            {
                
                dbContext.SaveChanges();
            }
        }
        public void DeteleTest(Test test)
        {
            if (test != null)
            {
                dbContext.Tests.Remove(test);
                dbContext.SaveChanges();
            }
        }
        #endregion

        #region common
        public List<Subject> GetAllSubject()
        {
            return dbContext.Subjects.OrderBy(k=>k.Title).ToList();
        }
        #endregion

        #region testGroup
        public List<TestGroup> GetTestGroupByTestId(int TestId)
        {
            return dbContext.TestGroups.Where(k => k.TestId == TestId).OrderBy(k => k.Title).ToList();
        }
        public TestGroup GetTestGroup(int testGroupId)
        {
            return dbContext.TestGroups.FirstOrDefault(k => k.Id == testGroupId);
        }

        public void InsertTestGroup(TestGroup testgroup)
        {
            if (testgroup != null)
            {
                dbContext.TestGroups.Add(testgroup);
                dbContext.SaveChanges();
            }
        }
        public void UpdateTestGroup(TestGroup testgroup)
        {
            if (testgroup != null)
            {
                dbContext.SaveChanges();
            }
        }
        public void DeteleTestGroup(TestGroup testgroup)
        {
            if (testgroup != null)
            {
                dbContext.TestGroups.Remove(testgroup);
                dbContext.SaveChanges();
            }
        }
        #endregion

        #region testQuestion
       
        public List<Question> GetQuestionByTestGroupId(int TestGroupId)
        {
            return dbContext.Questions.Where(k => k.TestGroupId == TestGroupId).OrderBy(k => k.DisplayOrder).ToList();
        }

        public List<Question> GetParentQuestions(int TestId, int GroupId)
        {
            var result=dbContext.Questions.Where(k=>k.TestId==TestId && k.IsParent==true).OrderBy(k=>k.DisplayOrder).ToList();

            if(GroupId>0)
            {
                result = result.Where(k => k.TestGroupId == GroupId && k.IsParent == true).OrderBy(k => k.DisplayOrder).ToList();
            }
            return result;
        }

        public Question GetQuestion(int questionid)
        {
            return dbContext.Questions.FirstOrDefault(k => k.Id == questionid);
        }

        public void InsertQuestion(Question question)
        {
            if (question != null)
            {
                dbContext.Questions.Add(question);
                dbContext.SaveChanges();
            }
        }
        public void UpdateQuestion(Question question)
        {
            if (question != null)
            {               
                dbContext.SaveChanges();
            }
        }
        public void DeteleQuestion(Question question)
        {
            if (question != null)
            {
                dbContext.Questions.Remove(question);
                dbContext.SaveChanges();
            }
        }
        #endregion

        #region Contents
        public List<Content> GetAllContets()
        {
            return dbContext.Contents.OrderByDescending(k=>k.UploadedOn).ToList();
        }

        public Content GetContent(int contentid)
        {
            return dbContext.Contents.FirstOrDefault(k => k.Id == contentid);
        }
        public List<ContentType> GetContentTypes()
        {
            return dbContext.ContentTypes.OrderBy(k => k.Name).ToList();
        }

        public void InsertContent(Content content)
        {
            if (content != null)
            {
                dbContext.Contents.Add(content);
                dbContext.SaveChanges();
            }
        }
        public void UpdateContent(Content content)
        {
            if (content != null)
            {
               
                dbContext.SaveChanges();
            }
        }
        public void DeteleContent(Content content)
        {
            if (content != null)
            {
                dbContext.Contents.Remove(content);
                dbContext.SaveChanges();
            }
        }
        #endregion

        #region Question Choice
        public List<QuestionChoice> GetQuestionChoices(int questionid)
        {
            return dbContext.QuestionChoices.Where(k => k.QuestionId == questionid).OrderBy(k => k.DisplayOrder).ToList();
        }

        public QuestionChoice GetChoice(int choiceid)
        {
            return dbContext.QuestionChoices.FirstOrDefault(k => k.Id == choiceid);
        }
        public void InsertChoice(QuestionChoice choice)
        {
            if (choice != null)
            {
                dbContext.QuestionChoices.Add(choice);
                dbContext.SaveChanges();
            }
        }
        public void UpdateChoice(QuestionChoice choice)
        {
            if (choice != null)
            {
               
                dbContext.SaveChanges();
            }
        }
        public void DeteleChoice(QuestionChoice choice)
        {
            if (choice != null)
            {
                dbContext.QuestionChoices.Remove(choice);
                dbContext.SaveChanges();
            }
        }
        #endregion


        #region TestReult
        public List<TestResult> GetTestResultByUserid(int userid)
        {
            return dbContext.TestResults.Where(k => k.UserId == userid).OrderByDescending(k => k.TestAssignOn).ToList();
        }

        public List<TestResult> GetAllTestResults()
        {
            return dbContext.TestResults.OrderByDescending(k => k.TestAssignOn).ToList();
        }
        public TestResult GetIncompleteTestResultByUserid(int userid, int testid)
        {
            return dbContext.TestResults.FirstOrDefault(k => k.UserId==userid && k.TestId==testid && (k.IsTestCompleted==null || k.IsTestCompleted==false));
        }
        public TestResult GetIncompleteTestResultByIPAddress(string ipaddress, int testid)
        {
            return dbContext.TestResults.FirstOrDefault(k => k.IPAddressFromConducted == ipaddress && k.TestId == testid && (k.IsTestCompleted == null || k.IsTestCompleted == false));
        }
        
        public TestResult GetTestResult(int testresultid)
        {
            return dbContext.TestResults.FirstOrDefault(k => k.Id == testresultid);
        }

        public void InsertTestResult(TestResult testresul)
        {
            if (testresul != null)
            {
                dbContext.TestResults.Add(testresul);
                dbContext.SaveChanges();
            }
        }
        public void UpdateTestResult(TestResult testresul)
        {
            if (testresul != null)
            {
                
                dbContext.SaveChanges();
            }
        }
        public void DeteleTestResult(TestResult testresul)
        {
            if (testresul != null)
            {
                dbContext.TestResults.Remove(testresul);
                dbContext.SaveChanges();
            }
        }
        #endregion

        #region QuestionsAnswer
        public List<QuestionsAnswer> GetQuestionsAnswerByTestResultid(int testresultid)
        {
            return dbContext.QuestionsAnswers.Where(k => k.TestResultId == testresultid).OrderBy(k => k.Question.DisplayOrder).ToList();
        }

        public QuestionsAnswer GetQuestionsAnswer(int testresultid, int questionid)
        {
            return dbContext.QuestionsAnswers.FirstOrDefault(k => k.TestResultId == testresultid && k.QuestionId==questionid);
        }

        public QuestionsAnswer GetQuestionsAnswer(int questionanswerid)
        {
            return dbContext.QuestionsAnswers.FirstOrDefault(k => k.Id == questionanswerid);
        }

        public void InsertQuestionsAnswer(QuestionsAnswer questionanswer)
        {
            if (questionanswer != null)
            {
                dbContext.QuestionsAnswers.Add(questionanswer);
                dbContext.SaveChanges();
            }
        }
        public void UpdateQuestionsAnswer(QuestionsAnswer questionanswer)
        {
            if (questionanswer != null)
            {
                
                dbContext.SaveChanges();
            }
        }
        public void DeteleQuestionsAnswer(QuestionsAnswer questionanswer)
        {
            if (questionanswer != null)
            {
                dbContext.QuestionsAnswers.Remove(questionanswer);
                dbContext.SaveChanges();
            }
        }
        #endregion

       
    }
        

   

    public enum QuestionPattern
    {
        SingleChoice = 0,
        MultipleChoice = 1,
        Text = 2,
    }

    //public enum ContentType
    //{
    //    Image = 0,
    //    Video = 1,
    //    Audio = 2,
    //}

   
}
