using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.TestBoard
{
    public class StartPracticeViewModel
    {
        public StartPracticeViewModel()
        {
            this.Questions = new List<TQuestion>();
        }
        public int TestResultId { get; set; }
        public bool IsTestCompleted { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int TestId { get; set; }        
        public string Title { get; set; }
        public int TotalQuestion { get; set; }
        public string QuestionPattern { get;set;}
        public bool NextButtonDisable { get; set; }
        public bool PreviousButtonDisable { get; set; }
        public bool IsShowAnswer { get; set; }
        public int TotalTime { get; set; }
        public bool IsTimeLimit { get; set; }

        public int TotalCorrectQuestions { get; set; }
        public int TotalWorngQuestions { get; set; }
        public string TimeSpent { get; set; }
        public int NotAttemptTotal { get; set; }

        public DateTime CurrentDateTime { get; set; }
        public TQuestion CurrentQuestion { get; set; }
        public List<TQuestion> Questions { get; set; }
        
    }

    public class TQuestion
    {
        public TQuestion()
        {
            this.Choices = new List<QChoice>();
        }
        public int QuestionId { get; set; }
        public int DisplayOrder { get; set; }
        public int DisplayIndex { get; set; }
        public string QuestionCode { get; set; }
        public string QuestionText { get; set; }
        public string Description { get; set; }
        public bool IsContentAvailable { get; set; }
        public string ContentPath { get; set; }
        public string ContentType { get; set; }
        public string Content { get; set; }
        public string AnswerText { get; set; }
        public bool IsShowDescription { get; set; }
        public QChoice SeletedChoice { get; set; }
        public List<QChoice> Choices { get; set; }
        public string cssclass { get; set; }
        public bool IsParentQuestion { get; set; }
        public string ParentQuestion { get; set; }
        public bool IsParentContentAvailable { get; set; }
        public string ParentContentPath { get; set; }
    }

    
    public class QChoice
    {
        public int TestResultId { get; set; }
        public int ChoiceId { get; set; }
        public string ChoiceCode { get; set; }
        public string ChoiceText { get; set; }
        public bool IsCorrect { get; set; }
    }
}