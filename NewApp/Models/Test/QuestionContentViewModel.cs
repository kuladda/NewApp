using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Test
{
    public class QuestionContentViewModel
    {
        public QuestionContentViewModel()
        {
            this.ContentTypeList = new List<SelectListItem>();
        }
        public NA.Data.Models.Question Question { get; set; }

        [Required(ErrorMessage = "Please Upload File")]
        [Display(Name = "Upload File")]
        [ValidateFile]
        public HttpPostedFileBase file { get; set; }

        [Required(ErrorMessage = "Please Enter the title of the photo!!!")]
        public string Title { get; set; }

        public string Description { get; set; }

        
        public int SelectedContentType { get; set; }
        public List<SelectListItem> ContentTypeList { get; set; }
    }

    public class ValidateFileAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            //string AllowedFileExtensions = ".jpg, .png";

            var file = value as HttpPostedFileBase;

            if (file == null)
            {
                ErrorMessage = "Please upload only content file";
                return false;
            }
            //else if (!file.FileName.Contains('.'))
            //{
            //    ErrorMessage = "Please upload only jpg or png file";
            //    return false;
            //}

            //else if (!AllowedFileExtensions.Contains(file.FileName.Substring(file.FileName.LastIndexOf('.'))))
            //{
            //    ErrorMessage = "Please upload only jpg or png file";
            //    return false;
            //}
            else
                return true;
        }
    }
}