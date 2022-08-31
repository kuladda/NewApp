using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NewApp.Models.Course
{
    public class PictureViewModel
    {
        public PictureViewModel()
        {
            this.Pictures = new List<NA.Data.Models.Content>();
        }

        [Required(ErrorMessage = "Please Upload File")]
        [Display(Name = "Upload Picture File")]
        [ValidateFile]
        public HttpPostedFileBase PictureFile { get; set; }

        [Required(ErrorMessage = "Please Enter the title of the photo!!!")]
        public string Title { get; set; }

        public string Description { get; set; }

        public bool IsDefault { get; set; }

        public int DisplayOrder { get; set; }

        public List<NA.Data.Models.Content> Pictures { get; set; }
    }

    public class ValidateFileAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            string AllowedFileExtensions = ".jpg, .png";

            var file = value as HttpPostedFileBase;

            if (file == null)
            {
                ErrorMessage = "Please upload only content file";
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