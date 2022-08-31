using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NA.Services.Common
{
    public interface IEnquiryService
    {
        List<NA.Data.Models.ContactEnquiry> GetAllEnquiry();
        NA.Data.Models.ContactEnquiry GetEnquiry(int enquiryid);

        void InsertEnquiry(NA.Data.Models.ContactEnquiry enquiry);
        void UpdateEnquiry(NA.Data.Models.ContactEnquiry enquiry);
        void DeleteEnquiry(NA.Data.Models.ContactEnquiry enquiry);
    }
}
