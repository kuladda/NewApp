using NA.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NA.Services.Tests
{
    public partial interface ITestService
    {        

        #region test
        List<Test> GetAllTest();
        List<DifficultType> getTestDifficultTypeList();
        List<TestLanguage> getTestLanguages();
        Test GetTest(int testId);

        Test GetTestByCode(string testcode);

        void InsertTest(Test test);
        void UpdateTest(Test test);
        void DeteleTest(Test test);
        #endregion

        #region testGroup
        List<TestGroup> GetTestGroupByTestId(int TestId);

        TestGroup GetTestGroup(int testGroupId);

        void InsertTestGroup(TestGroup testgroup);
        void UpdateTestGroup(TestGroup testgroup);
        void DeteleTestGroup(TestGroup testgroup);
        #endregion

        #region testQuestion
       
        List<Question> GetQuestionByTestGroupId(int TestGroupId);
        List<Question> GetParentQuestions(int TestId,int GroupId); 
        Question GetQuestion(int questionid);
        void InsertQuestion(Question question);
        void UpdateQuestion(Question question);
        void DeteleQuestion(Question question);
        #endregion

        #region Contents
        List<Content> GetAllContets();

        Content GetContent(int contentid);
        List<ContentType> GetContentTypes();

        void InsertContent(Content content);
        void UpdateContent(Content content);
        void DeteleContent(Content content);
        #endregion

        #region Question Choice
        List<QuestionChoice> GetQuestionChoices(int questionid);

        QuestionChoice GetChoice(int choiceid);

        void InsertChoice(QuestionChoice choice);
        void UpdateChoice(QuestionChoice choice);
        void DeteleChoice(QuestionChoice choice);
        #endregion

        #region TestReult
        List<TestResult> GetTestResultByUserid(int userid);
        List<TestResult> GetAllTestResults();
        TestResult GetIncompleteTestResultByUserid(int userid,int testid);
        TestResult GetIncompleteTestResultByIPAddress(string ipaddress, int testid);
        TestResult GetTestResult(int testresultid);

        void InsertTestResult(TestResult testresul);
        void UpdateTestResult(TestResult testresul);
        void DeteleTestResult(TestResult testresul);
        #endregion

        #region QuestionsAnswer
        List<QuestionsAnswer> GetQuestionsAnswerByTestResultid(int testresultid);
        QuestionsAnswer GetQuestionsAnswer(int testresultid,int questionid);
        QuestionsAnswer GetQuestionsAnswer(int questionanswerid);

        void InsertQuestionsAnswer(QuestionsAnswer questionanswer);
        void UpdateQuestionsAnswer(QuestionsAnswer questionanswer);
        void DeteleQuestionsAnswer(QuestionsAnswer questionanswer);
        #endregion

        #region common
        List<Subject> GetAllSubject();
        #endregion

       
    }
}
