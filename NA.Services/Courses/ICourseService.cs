using NA.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NA.Services.Courses
{
    public partial interface ICourseService
    {
        #region Course
        List<Course> GetAllCourse();
        List<Course> GetAllCourse(bool isActive);
        List<Course> GetCourseShowOnHomePage();
        Course GetCourse(int courseId);

        void InsertCourse(Course course);
        void UpdateCourse(Course course);
        void DeteleCourse(Course course);
        List<ContentType> GetContentTypes();

        void InsertContent(Content content);
        #endregion


        #region Chapter
        NA.Data.Models.Chapter GetChapterById(int chapterid);
        void UpdateChapter(NA.Data.Models.Chapter chapter);

        NA.Data.Models.ChapterContent GetChapterContentById(int chaptercontentid);
        void UpdateChapterContent(NA.Data.Models.ChapterContent chaptercontent);
        bool DeleteChapterContent(NA.Data.Models.ChapterContent chaptercontent);
        bool DeleteChapter(NA.Data.Models.Chapter chapter);
        #endregion
    }
}
