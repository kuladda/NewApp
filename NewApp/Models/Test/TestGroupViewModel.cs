using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NewApp.Models.Test
{
    public class TestGroupViewModel
    {

        public NA.Data.Models.Test Test { get; set; }

        [Required(ErrorMessage = "Please enter the dispaly order!")]
        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        [Required(ErrorMessage = "Please enter the test group code!")]
        [Display(Name = "Test Group Code")]
        public string TestGroupCode { get; set; }

        [Required(ErrorMessage = "Please enter the title of Test Group!")]
        [Display(Name = "Test Title")]
        public string Title { get; set; }


        [Display(Name = "Description")]
        public string Description { get; set; }


        [Display(Name = "Is Time Limit")]
        public bool IsTimeLimit { get; set; }

        [Display(Name = "Test Time Limit")]
        public int TimeLimit { get; set; }


        [Display(Name = "Total Questions")]
        public int TotalQuestion { get; set; }

        [Display(Name = "Show Question Random Sequence")]
        public bool IsShowRandomSequence { get; set; }

       
    }
}