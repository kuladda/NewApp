using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Course
{
    public class CourseDetailsViewModel
    {
        public CourseDetailsViewModel()
        {
            this.Chapters = new List<ChapterItem>();
        }
        public int CourseId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool Istutorial { get; set; }
        public int TotalDuration { get; set; }
        public string MetaData { get; set; }
        public List<ChapterItem> Chapters { get; set; }
    }

    public class ChapterItem
    {
        public ChapterItem()
        {
            this.Contents = new List<ChapterContentDetailsViewModel>();
        }
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int leftpadding { get; set; }
        public List<ChapterContentDetailsViewModel> Contents { get; set; }
    }
        

    public class ChapterContentDetailsViewModel
    { 
        public ChapterContentDetailsViewModel()
        {
            this.IsImageShow = false;
            this.IsAudioShow = false;
            this.IsVideoShow = false;
            this.IsYoutubeShow = false;
        }
        public int leftpadding { get; set; }
        public int ContentId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsImageShow { get; set; }
        public bool IsVideoShow { get; set; }
        public bool IsAudioShow { get; set; }
        public bool IsYoutubeShow { get; set; }
        public string ContentPath { get; set; }
    }
}