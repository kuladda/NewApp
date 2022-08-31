using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Examination
{
    public class ExaminationViewModel
    {
        [Required(ErrorMessage = "Please enter the Plain title of the Examination")]
        [Display(Name = "Examination Title")]
        public string Title { get; set; }

        [Required(ErrorMessage="Please enter the Plain text description")]
        [Display(Name = "Plain Text Description")]
        public string PlainDesciption { get; set; }

        [Display(Name = "Description")]
        [AllowHtml]
        public string Description { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        [Display(Name = "Show on Home Page")]
        public bool IsDisplayOnHomePage { get; set; }

        [Display(Name = "Website")]
        public string Website { get; set; }

        [Display(Name = "Meta Data")]
        public string MetaData { get; set; }
    }
}