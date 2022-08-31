using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Course
{
    public class ChapterContentViewModel
    {
        public ChapterContentViewModel()
        {
            this.ContentTypeList = new List<SelectListItem>();
        }

        [Required]
        [Display(Name = "Content Title")]
        public string Name { get; set; }

        [AllowHtml]
        [Display(Name = "Description")]
        public string Description { get; set; }

        
        [Display(Name = "Youtube Link")]
        public string YoutubeLink { get; set; }


        [Display(Name = "Chapter Duration")]
        public int ChapterDuration{ get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        public NA.Data.Models.Chapter Chapter { get; set; }

        public int ContentTypeId { get; set; }

        public List<SelectListItem> ContentTypeList { get; set; }
        
        [Display(Name = "Upload Content File")]        
        public HttpPostedFileBase PictureFile { get; set; }

        public string Tags { get; set; }
    }
}