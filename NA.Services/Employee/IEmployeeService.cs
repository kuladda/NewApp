using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NA.Services.Employee
{
    public partial interface IEmployeeService
    {
        List<NA.Data.Models.Employee> GetAllEmployee();
        List<NA.Data.Models.Employee> GetAllEmployee(int OrganizationId);
        NA.Data.Models.Employee GetEmployeeById(int employeeid);
        List<NA.Data.Models.MaritalStatu> GetMaritalStatusList();
        List<NA.Data.Models.EmplyeeType> GetEmployeeTypeList();
        List<NA.Data.Models.Designation> GetDesignationList();
        List<NA.Data.Models.Department> GetDepartmentList();

        string GetEmployeeCode();

        void InsertEmployee(NA.Data.Models.Employee employee);
        void UploadEmployee(NA.Data.Models.Employee employee);
        void DeleteEmployee(NA.Data.Models.Employee employee);
    }
}
