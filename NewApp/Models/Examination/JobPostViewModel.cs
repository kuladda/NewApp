using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Examination
{
    public class JobPostViewModel
    {
        [Required]
        [Display(Name = "Examination Title")]
        public string Title { get; set; }

        [Display(Name = "Description")]
        [AllowHtml]
        public string Description { get; set; }

        [Display(Name = "Min. Age Limit")]
        public int? AgeMinLimit { get; set; }

        [Display(Name = "Max. Age Limit")]
        public int? AgeMaxLimit { get; set; }

        [Display(Name = "Fee")]
        public decimal? Fee { get; set; }

        public NA.Data.Models.JobOppening Jobopening { get; set; }
    }
}