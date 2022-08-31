using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NA.Services.Employee
{
    public partial class EmployeeService:IEmployeeService
    {
        private readonly NA.Data.Models.NewAppAccountDBEntities dbContext;

        public EmployeeService()
        {
            this.dbContext = new Data.Models.NewAppAccountDBEntities();
        }

        public List<NA.Data.Models.Employee> GetAllEmployee()
        {
            return dbContext.Employees.OrderByDescending(k => k.Id).OrderByDescending(k=>k.Id).ToList();
        }
        public List<NA.Data.Models.Employee> GetAllEmployee(int OrganizationId)
        {
            return dbContext.Employees.Where(k => k.OrgId == OrganizationId).OrderByDescending(k => k.Id).ToList();
        }

        public NA.Data.Models.Employee GetEmployeeById(int employeeid)
        {
            return dbContext.Employees.FirstOrDefault(k => k.Id == employeeid);
        }

        public List<NA.Data.Models.MaritalStatu> GetMaritalStatusList()
        {
            return dbContext.MaritalStatus.OrderBy(k => k.DisplayOrder).ToList();
        }

        public List<NA.Data.Models.EmplyeeType> GetEmployeeTypeList()
        {
            return dbContext.EmplyeeTypes.OrderBy(k => k.DisplayOrder).ToList();
        }
        public List<NA.Data.Models.Designation> GetDesignationList()
        {
            return dbContext.Designations.OrderBy(k => k.DisplayOrder).ToList();
        }
        public List<NA.Data.Models.Department> GetDepartmentList()
        {
            return dbContext.Departments.OrderBy(k => k.DisplayOrder).ToList();
        }

        public void InsertEmployee(NA.Data.Models.Employee employee)
        {
            if(employee!=null)
            {
                if(string.IsNullOrEmpty(employee.EmployeeCode))
                {
                    employee.EmployeeCode = GetEmployeeCode();
                }
                dbContext.Employees.Add(employee);
                dbContext.SaveChanges();
            }
        }
        public void UploadEmployee(NA.Data.Models.Employee employee)
        {
            if (employee != null)
            {
                dbContext.Employees.Remove(employee);
                dbContext.SaveChanges();
            }
        }
        public void DeleteEmployee(NA.Data.Models.Employee employee)
        {
            if (employee != null)
            {
                dbContext.SaveChanges();
            }
        }

        public string GetEmployeeCode()
        {
            int emp_count = dbContext.Employees.Count();
            int count = 100 + emp_count;

            return "Emp_" + count;
        }
    }
}
