using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NA.Services.Organization
{
    public partial class OrganizationService : IOrganizationService
    {
        private readonly NA.Data.Models.NewAppAccountDBEntities dbContext;

        public OrganizationService()
        {
            this.dbContext = new Data.Models.NewAppAccountDBEntities();
        }


        public List<Data.Models.Organization> GetAllOrganization()
        {
            return dbContext.Organizations.Where(k => k.ParentId == null).ToList();
        }

        public List<NA.Data.Models.OrganizationType> GetOrganizationType()
        {
            return dbContext.OrganizationTypes.OrderBy(k => k.DisplayOrder).ToList();
        }

        
        public void InsertOrganization(NA.Data.Models.Organization organiztion)
        {
            if (organiztion != null)
            {
                dbContext.Organizations.Add(organiztion);
                dbContext.SaveChanges();
            }
        }

        public void InsertEmployee(NA.Data.Models.Employee employee)
        {
            if (employee != null)
            {
                if (string.IsNullOrEmpty(employee.EmployeeCode))
                {
                    employee.EmployeeCode = GetEmployeeCode();
                }

                dbContext.Employees.Add(employee);
                dbContext.SaveChanges();
            }
        }

        private string GetEmployeeCode()
        {
            int sCount = 1000 + dbContext.Employees.Count();
            string stdCode = sCount.ToString();
            var std = dbContext.Employees.Count(k => k.EmployeeCode == stdCode);

            while (std > 0)
            {
                sCount++;
                stdCode = sCount.ToString();
                std = dbContext.Employees.Count(k => k.EmployeeCode == stdCode);
            }

            return stdCode;
        }

        public void SaveOrg(NA.Data.Models.Organization org)
        {
            if(org!=null)
            {
                dbContext.SaveChanges();
            }
        }

        public List<NA.Data.Models.Organization> GetOrganizationByCode(string code)
        {
            return dbContext.Organizations.Where(k => k.OrganizationCode == code).ToList();
        }

        public NA.Data.Models.Organization GetOrganizationById(int OrganizationId)
        {
            return dbContext.Organizations.FirstOrDefault(k => k.Id == OrganizationId);
        }
    }
}
