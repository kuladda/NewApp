using System;
using System.Collections.Generic;
using System.Linq;

namespace NA.Services.Student
{
    public partial interface IStudentService
    {
        List<NA.Data.Models.Student> GetAllStudents();
        List<NA.Data.Models.Student> GetAllStudents(int OrganizationId);
        NA.Data.Models.Student GetStudentById(int studentid);
        List<NA.Data.Models.ClassSection> GetSectionList();
        List<NA.Data.Models.Height> GetHeightList();
        List<NA.Data.Models.tbl_Class> GetClassList();
        List<NA.Data.Models.StudentCategory> GetStudentCategoryList();
        List<NA.Data.Models.BloodGroup> GetBloodGroupList();

        string GetStudentCode();

        void InsertStudent(NA.Data.Models.Student student);
        void UploadStudent(NA.Data.Models.Student student);
        void DeleteStudent(NA.Data.Models.Student student);
    }
}
