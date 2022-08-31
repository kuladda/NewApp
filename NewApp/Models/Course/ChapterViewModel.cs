using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Course
{
    public class ChapterViewModel
    {
        public ChapterViewModel()
        {
            this.ParentList = new List<SelectListItem>();
        }
        [Required]
        [Display(Name = "Chapter Name")]
        public string Name { get; set; }

        [AllowHtml]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Display(Name = "Chapter Duration")]
        public int ChapterDuration{ get; set; }

        [Display(Name = "Display Order")]
        public int DisplayOrder { get; set; }

        public NA.Data.Models.Course Course { get; set; }

        public int ParentChapterId { get; set; }

        public List<SelectListItem> ParentList { get; set; }
    }
}