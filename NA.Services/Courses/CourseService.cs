using NA.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;


namespace NA.Services.Courses
{
    public class CourseService:ICourseService
    {
        #region Fields

        private readonly NA.Data.Models.TestDBEntities dbContext;
       
        #endregion
        public CourseService()
        {
            this.dbContext = new Data.Models.TestDBEntities();
        }

        public List<Course> GetAllCourse(bool isActive)
        {
            return dbContext.Courses.Where(k => k.IsActive == isActive).OrderBy(k => k.Title).ToList();

        }
        public List<Data.Models.Course> GetAllCourse()
        {
            return dbContext.Courses.ToList();
        }

       

        public List<Data.Models.Course> GetCourseShowOnHomePage()
        {
            return dbContext.Courses.Where(k => k.IsShowOnHomePage == true).ToList();
        }

        public Course GetCourse(int courseId)
        {
            return dbContext.Courses.FirstOrDefault(k => k.Id == courseId);
        }

        public void InsertCourse(Data.Models.Course course)
        {
            if (course != null)
            {
                dbContext.Courses.Add(course);
                dbContext.SaveChanges();
            }
        }

        public void UpdateCourse(Data.Models.Course course)
        {
            if (course != null)
                dbContext.SaveChanges();
        }

        public void DeteleCourse(Data.Models.Course course)
        {
            if (course != null)
            {
                dbContext.Courses.Remove(course);
                dbContext.SaveChanges();
            }
        }

        public List<ContentType> GetContentTypes()
        {
            return dbContext.ContentTypes.OrderBy(k => k.Name).ToList();
        }

        public void InsertContent(Content content)
        {
            if (content != null)
            {
                dbContext.Contents.Add(content);
                dbContext.SaveChanges();
            }
        }

        #region chapter
        public NA.Data.Models.Chapter GetChapterById(int chapterid)
        {
            return dbContext.Chapters.FirstOrDefault(k => k.Id == chapterid);
        }

        public void UpdateChapter(NA.Data.Models.Chapter chapter)
        {
            if(chapter!=null)
            {
                dbContext.SaveChanges();
            }
        }

        public NA.Data.Models.ChapterContent GetChapterContentById(int chaptercontentid)
        {
            return dbContext.ChapterContents.FirstOrDefault(k => k.Id == chaptercontentid);
        }
        public void UpdateChapterContent(NA.Data.Models.ChapterContent chaptercontent)
        {
            if(chaptercontent!=null)
            {
                dbContext.SaveChanges();
            }
        }

        public bool DeleteChapterContent(NA.Data.Models.ChapterContent chaptercontent)
        {
            try
            {
                if (chaptercontent != null)
                {
                    dbContext.Contents.Remove(chaptercontent.Content);
                    dbContext.ChapterContents.Remove(chaptercontent);
                    dbContext.SaveChanges();

                    return true;
                }
            }
            catch(Exception ex)
            {
                return false;
            }

            return false;
        }
        public bool DeleteChapter(NA.Data.Models.Chapter chapter)
        {
            try
            {
                if (chapter != null)
                {                    
                    dbContext.Chapters.Remove(chapter);
                    dbContext.SaveChanges();

                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return false;
        }
        #endregion
    }
}
