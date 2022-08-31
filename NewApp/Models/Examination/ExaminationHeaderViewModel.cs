using NewApp.Models.Course;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Examination
{
    public class ExaminationHeaderViewModel
    {
        public ExaminationHeaderViewModel()
        {
            this.TitleList = new List<SelectListItem>();
        }

        [Required(ErrorMessage = "Please Upload File")]
        [Display(Name = "Upload Picture File")]
        [ValidateFile]
        public HttpPostedFileBase PictureFile { get; set; }

        [Required(ErrorMessage = "Please Enter the title of the photo!!!")]
        public string Title { get; set; }

        public List<SelectListItem> TitleList { get; set; }

        public NA.Data.Models.Examination Examination { get; set; }
    }
}