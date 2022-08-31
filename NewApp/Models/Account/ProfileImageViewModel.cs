using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NewApp.Models.Account
{
    public class ProfileImageViewModel
    {
        [Required(ErrorMessage = "Please Upload File")]
        [Display(Name = "Upload File")]
        [ValidateFile]
        public HttpPostedFileBase file { get; set; }
        public string DefaultProfilePhotoPath { get; set; }
    }

    public class ValidateFileAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            string AllowedFileExtensions = ".JPEG, .JPG, .PNG, .jpeg, .jpg, .png";

            var file = value as HttpPostedFileBase;

            if (file == null)
            {
                ErrorMessage = "Please upload only jpg or png file";
                return false;
            }

            else if (!file.FileName.Contains('.'))
            {
                ErrorMessage = "Please upload only jpg or png file";
                return false;
            }

            else if (!AllowedFileExtensions.Contains(file.FileName.Substring(file.FileName.LastIndexOf('.'))))
            {
                ErrorMessage = "Please upload only jpg or png file";
                return false;
            }
            else
                return true;
        }
    }
}