using NA.Services.Courses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace NewApp.Controllers
{
    public class CourseApiController : ApiController
    {
        private readonly ICourseService _courseService;

        public CourseApiController()
        {
            this._courseService = new CourseService();
        }

        [Route("api/courseapi/{id?}")]
        public NewApp.Models.Course.CourseDetailsViewModel Get(int id)
        {
            var course = _courseService.GetCourse(id);

            var model = new NewApp.Models.Course.CourseDetailsViewModel();
            if (course == null)
            {
                model.Title = "NotFound";
                return model;
            }

            model.Title = course.Title;
            model.Description = course.Description;
            model.Istutorial = course.IsShowOnHomePage == null ? false : (bool)course.IsTutorial;
            if(model.Istutorial)
            {
                model.TotalDuration =(int) course.Chapters.Where(k=>k.Duration!=null).Sum(k => k.Duration);
            }

            int lpadding = 0;

            foreach (var item in course.Chapters.Where(k => k.Chapter2 == null).OrderBy(j => j.DisplayOrder))
            {

                AddChapters(item, model,lpadding);
            }          

            return model;

        }

        private void AddChapters(NA.Data.Models.Chapter chapter, NewApp.Models.Course.CourseDetailsViewModel model,int lp)
        {
            var chap = new Models.Course.ChapterItem { Id = chapter.Id, Title = chapter.Name,leftpadding=lp };
            foreach (var con in chapter.ChapterContents.OrderBy(k => k.DisplayOrder))
            {
                chap.Contents.Add(new Models.Course.ChapterContentDetailsViewModel
                {
                    ContentId = con.Id,
                    leftpadding=lp+10,
                    Title = con.Content.Title,
                    Description = con.Content.Description,
                    ContentPath = con.Content.ContentPath,
                    IsAudioShow = con.Content.ContentType.Name == "Audio" ? true : false,
                    IsVideoShow = con.Content.ContentType.Name == "Video" ? true : false,
                    IsYoutubeShow = con.Content.ContentType.Name == "Youtube" ? true : false,
                    IsImageShow = con.Content.ContentType.Name == "Image" ? true : false,
                });
            }
            model.Chapters.Add(chap);

            foreach (var item in chapter.Chapter1.OrderBy(k=>k.DisplayOrder))
            {
                AddChapters(item, model,lp+20);
            }
        }

        [Route("api/getChapter/{id?}")]
        [HttpGet]
        public NewApp.Models.Course.CourseDetailsViewModel getChapter(int id)
        {
            var chapter = _courseService.GetChapterById(id);

            var model = new NewApp.Models.Course.CourseDetailsViewModel();

            if (chapter == null)
            {
                model.Title = "NotFound";
                return model;
            }

            model.CourseId = chapter.CourseId;
            model.Title = chapter.Name;
            model.Description = chapter.Description;

            foreach (var item in chapter.Chapter1.OrderBy(j => j.DisplayOrder))
            {
                var chap = new Models.Course.ChapterItem { Id = item.Id, Title = item.Name };
                foreach (var con in item.ChapterContents.OrderBy(k=>k.DisplayOrder))
                {
                    chap.Contents.Add(new Models.Course.ChapterContentDetailsViewModel {ContentId=con.Id,Title=con.Content.Title,
                    Description=con.Content.Description,
                    ContentPath=con.Content.ContentPath,
                    IsAudioShow=con.Content.ContentType.Name=="Audio"?true:false,
                    IsVideoShow=con.Content.ContentType.Name=="Video"?true:false,
                    IsYoutubeShow = con.Content.ContentType.Name == "Youtube" ? true : false,
                    IsImageShow=con.Content.ContentType.Name=="Image"?true:false,
                    });
                }
                model.Chapters.Add(chap);
            }          

            return model;

        }
    }
}
