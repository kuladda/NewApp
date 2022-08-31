using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NewApp.Models.Test
{
    public class QuestionChoiceViewModel
    {

        public QuestionChoiceViewModel()
        {
            this.QuestionChoiceList = new List<NA.Data.Models.QuestionChoice>();           
        }

        public NA.Data.Models.Question Question { get; set; }
        public List<NA.Data.Models.QuestionChoice> QuestionChoiceList { get; set; }

        [Required(ErrorMessage = "Please enter the Choice code!")]
        [Display(Name = "Choice Code")]
        public string ChoiceCode { get; set; }

        [Required(ErrorMessage = "Please enter the text of Choice!")]
        [Display(Name = "Choice Text")]
        public string DisplayText { get; set; }


        [Required(ErrorMessage = "Please enter the dispaly order!")]
        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Choice Score")]
        public decimal? Score { get; set; }

        public bool IsCorrectChoice { get; set; }
    }
}