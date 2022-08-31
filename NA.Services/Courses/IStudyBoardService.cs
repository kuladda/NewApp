using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NA.Services.Courses
{
    public partial interface IStudyBoardService
    {
        NA.Data.Models.Course getCourseById(int courseid);
        NA.Data.Models.Chapter getChapterById(int chapterid);
    }
}
