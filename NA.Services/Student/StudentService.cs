using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NA.Services.Student
{
    public partial class StudentService:IStudentService
    {
        private readonly NA.Data.Models.NewAppAccountDBEntities dbContext;
        public StudentService()
        {
            this.dbContext = new Data.Models.NewAppAccountDBEntities();
        }

        public List<Data.Models.Student> GetAllStudents()
        {
            return dbContext.Students.OrderByDescending(k => k.Id).ToList();
        }

        public List<Data.Models.Student> GetAllStudents(int OrganizationId)
        {
            return dbContext.Students.Where(k=>k.OrgId==OrganizationId).OrderByDescending(k => k.Id).ToList();
        }

        public Data.Models.Student GetStudentById(int studentid)
        {
            return dbContext.Students.FirstOrDefault(k => k.Id == studentid);
        }

        public List<Data.Models.ClassSection> GetSectionList()
        {
            return dbContext.ClassSections.OrderBy(k => k.DisplayOrder).ToList();
        }

        public List<NA.Data.Models.Height> GetHeightList()
        {
            return dbContext.Heights.OrderBy(k => k.DisplayOrder).ToList();
        }

        public List<Data.Models.tbl_Class> GetClassList()
        {
            return dbContext.tbl_Class.OrderBy(k=>k.DisplayOrder).ToList();
        }

        public List<Data.Models.StudentCategory> GetStudentCategoryList()
        {
            return dbContext.StudentCategories.OrderBy(k => k.DisplayOrder).ToList();
        }

        public List<Data.Models.BloodGroup> GetBloodGroupList()
        {
            return dbContext.BloodGroups.OrderBy(k => k.DisplayOrder).ToList();
        }

        public string GetStudentCode()
        {
            int sCount = 1000 + dbContext.Students.Count();
            string stdCode=sCount.ToString();
            var std = dbContext.Students.Count(k => k.StudentCode == stdCode);

            while (std>0)
            {
                sCount++;
                stdCode = sCount.ToString();
                std = dbContext.Students.Count(k => k.StudentCode == stdCode);
            }

            return stdCode;
        }

        public void InsertStudent(Data.Models.Student student)
        {
            if(student!=null)
            {
                dbContext.Students.Add(student);
                dbContext.SaveChanges();
            }
        }

        public void UploadStudent(Data.Models.Student student)
        {

            if (student != null)
            {               
                dbContext.SaveChanges();
            }
        }

        public void DeleteStudent(Data.Models.Student student)
        {
            if (student != null)
            {

                student.IsActive = false;
                dbContext.SaveChanges();

            }
        }
    }
}
