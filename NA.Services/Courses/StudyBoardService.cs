using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NA.Services.Courses
{
    public class StudyBoardService:IStudyBoardService
    {
        private readonly NA.Data.Models.TestDBEntities dbContext;
        public StudyBoardService()
        {
            this.dbContext = new Data.Models.TestDBEntities();
        }
        
        public NA.Data.Models.Course getCourseById(int courseid)
        {
            return dbContext.Courses.FirstOrDefault(k => k.Id == courseid);
        }

        public NA.Data.Models.Chapter getChapterById(int chapterid)
        {
            return dbContext.Chapters.FirstOrDefault(k => k.Id == chapterid);
        }
    }
}
