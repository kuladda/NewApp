using NA.Data.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Blogs
{
    public class BlogPostViewModel
    {
        public BlogPostViewModel()
        {
            this.BlogCategoryList = new List<SelectListItem>();
        }

        [Required(ErrorMessage = "Please enter the Post Clean Title!")]
        [Display(Name = "Clean Title")]
        public string Title_Clean { get; set; }

        [Required(ErrorMessage="Please enter the Post Title!")]
        [Display(Name = "Post Title")]
        [AllowHtml]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please enter the Blog Article!")]
        [Display(Name = "Blog Article")]
        [AllowHtml]
        public string Article { get; set; }

        public bool CommentEnabled { get; set; }

        
        [Display(Name = "Upload Image File")]
        [ValidateFile]
        public HttpPostedFileBase file { get; set; }

        public int BlogCategoryId { get; set; }

        public List<SelectListItem> BlogCategoryList { get; set; }

        public int Blog_AuthorId { get; set; }


    }

    public class ValidateFileAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            string AllowedFileExtensions = ".jpg, .png";

            var file = value as HttpPostedFileBase;

            if (file == null)
                return true;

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