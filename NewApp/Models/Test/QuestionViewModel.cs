using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Test
{
    public class QuestionViewModel
    {
        public QuestionViewModel()
        {
            this.QuestionPatternList = new List<SelectListItem>();
            this.TestGroupList = new List<SelectListItem>();
            this.ParentQuestions = new List<SelectListItem>();
        }

        
        [Display(Name = "Code")]
        public string QuestionCode { get; set; }

        [Required(ErrorMessage = "Please enter the text of Question!")]
        [Display(Name = "Question Text")]
        [AllowHtml]
        public string QuetionText { get; set; }

        [Required(ErrorMessage = "Please enter the clean text of Question!")]
        [Display(Name = "Clean Question Text")]       
        public string CleanQuetionText { get; set; }

        
        [Display(Name = "Question Description")]
        [AllowHtml]
        public string Description { get; set; }

        [Display(Name = "Answer Description")]
        [AllowHtml]
        public string AnswerDescription { get; set; }
        
        [Display(Name = "Is Time Limit")]
        public bool IsTimeLimit { get; set; }

        [Display(Name = "Test Time Limit")]
        public int TimeLimit { get; set; }

       
        [Required(ErrorMessage = "Please enter the dispaly order!")]
        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Question Score")]
        public decimal Score { get; set; }

       
        
        [Display(Name = "Question Pattern")]
        public string SelectedQuestionPattern { get; set; }
        public List<SelectListItem> QuestionPatternList { get; set; }

        public NA.Data.Models.Test Test { get; set; }

        [Display(Name = "Select Test Group")]
        public int SelectedTestGroup { get; set; }
        public List<SelectListItem> TestGroupList { get; set; }


        public List<SelectListItem> ParentQuestions { get; set; }
        public int SelectedParentQuestion { get; set; }

         [Display(Name = "Parent Question")]
        public bool IsParentQuestion { get; set; }
        
    }
}