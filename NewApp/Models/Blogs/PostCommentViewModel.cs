using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NewApp.Models.Blogs
{
    public class PostCommentViewModel
    {
        public PostCommentViewModel()
        {
            this.CommentList = new List<NA.Data.Models.Blog_Comment>();
        }

        [Required(ErrorMessage = "Please enter the Name!")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter the Name!")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        
        [Display(Name = "Mobile")]
        public string Moblie { get; set; }

        [Required(ErrorMessage = "Please enter the comment!")]
        [Display(Name = "Comment")]
        public string Comment { get; set; }

        public int Blog_PostId { get; set; }

        public List<NA.Data.Models.Blog_Comment> CommentList { get; set; }

        [Required(ErrorMessage = "Please enter the validation code.")]
        [Display(Name = "Validation Code :")]
        public string ValidationCode { get; set; }
        public string Code { get; set; }
    }
}