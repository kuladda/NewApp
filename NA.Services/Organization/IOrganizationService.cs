using System;
using System.Collections.Generic;
using System.Linq;


namespace NA.Services.Organization
{
    public partial interface IOrganizationService
    {
        List<NA.Data.Models.Organization> GetAllOrganization();
        List<NA.Data.Models.Organization> GetOrganizationByCode(string code);
        NA.Data.Models.Organization GetOrganizationById(int OrganizationId);

        List<NA.Data.Models.OrganizationType> GetOrganizationType();
        
        void InsertOrganization(NA.Data.Models.Organization organiztion);
        void InsertEmployee(NA.Data.Models.Employee employee);
        void SaveOrg(NA.Data.Models.Organization org);
    }
}
