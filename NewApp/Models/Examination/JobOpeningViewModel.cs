using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Examination
{
    public class JobOpeningViewModel
    {
        public JobOpeningViewModel()
        {
            this.Examination = new NA.Data.Models.Examination();
        }

        [Required]
        [Display(Name = "Examination Title")]
        public string Title { get; set; }

        [Display(Name = "Description")]
        [AllowHtml]
        public string Description { get; set; }

        [Display(Name = "Is Online")]
        public bool IsOnline { get; set; }

        [Display(Name = "Application Start Date")]
        public DateTime? ApplicationStartDate { get; set; }

        [Display(Name = "Application End Date")]
        public DateTime? ApplicationEndDate { get; set; }

        [Display(Name = "Examination Date")]
        public DateTime? ExaminationDate { get; set; }

        [Display(Name = "Examination Fee")]
        public decimal fee { get; set; }

        [Display(Name = "Website")]
        public string Website { get; set; }

        [Display(Name = "Meta Data")]
        public string MetaData { get; set; }

        public NA.Data.Models.Examination Examination { get; set; }
    }
}