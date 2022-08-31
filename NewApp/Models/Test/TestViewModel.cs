using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Test
{
    public class TestViewModel
    {
        public TestViewModel()
        {
            this.TestLanguageList = new List<SelectListItem>();
            this.TestTypeList = new List<SelectListItem>();
            this.TestSubjectList = new List<SelectListItem>();
            this.ExaminationList = new List<SelectListItem>();
            this.CourseList = new List<SelectListItem>();            
        }

        [Required(ErrorMessage = "Please enter the test code!")]
        [Display(Name = "Test Code")]
        public string TestCode { get; set; }

        [Required(ErrorMessage = "Please enter the title of Test!")]
        [Display(Name = "Test Title")]
        public string Title { get; set; }


        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        [Display(Name = "Is Paid")]
        public bool IsPaid { get; set; }

        [Display(Name = "Test Fee")]
        public decimal TestFee { get; set; }

        [Display(Name = "Is Time Limit")]
        public bool IsTimeLimit { get; set; }

        [Display(Name = "Test Time Limit")]
        public int TimeLimit { get; set; }

        [Display(Name = "Is Negative Marking")]
        public bool IsNegativeMarking { get; set; }

        [Display(Name = "Negative Marking Percentage")]
        public int NegativeMarkingPercentage { get; set; }

        [Display(Name = "Total Questions")]
        public int TotalQuestion { get; set; }

        [Display(Name = "Show Question Random Sequence")]
        public bool IsShowRandomSequence { get; set; }

        [Required(ErrorMessage = "Please select the Test Type!")]
        [Display(Name = "Test Level")]
        public int SelectedTestType { get; set; }
        public List<SelectListItem> TestTypeList { get; set; }

        [Required(ErrorMessage = "Please select the Subject!")]
        [Display(Name = "Test Subject")]
        public int SelectedTestSubject { get; set; }
        public List<SelectListItem> TestSubjectList { get; set; }           

        [Display(Name = "Is Published")]
        public bool IsPublished { get; set; }

        [Display(Name = "Test for Registered Users Only")]
        public bool IsForRegistedUser { get; set; }

        [Display(Name = "Show answer")]
        public bool IsShowAnswer { get; set; }

        [Display(Name = "Meta Data")]
        public string MetaData { get; set; }

        public int SelectedLanguage { get; set; }
        public List<SelectListItem> TestLanguageList{get;set;}


        public int ExaminationId { get; set; }
        public List<SelectListItem> ExaminationList { get; set; }

        public int CourseId { get; set; }
        public List<SelectListItem> CourseList { get; set; }

        
    }
}