using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NewApp.Models.Course
{
    public class CourseViewModel
    {
        [Required]
        [Display(Name = "Course Title")]
        public string Title { get; set; }

       
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        [Display(Name = "Show on Home Page")]
        public bool IsShowOnHomePage { get; set; }

        [Display(Name = "Meta Data")]
        public string MetaData { get; set; }

        public bool IsTutorial { get; set; }


    }
}