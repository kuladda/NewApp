using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NA.Services.Common
{
    public class EnquiryService:IEnquiryService
    {
           #region Fields

        private readonly NA.Data.Models.NewAppDBEntities dbLogContext;
       

        #endregion

        #region Ctor

          
        public EnquiryService()
        {

            // UnitOfWork uWork = new UnitOfWork();

            this.dbLogContext = new Data.Models.NewAppDBEntities();
           

        }

        #endregion



        #region Methods

        public List<NA.Data.Models.ContactEnquiry> GetAllEnquiry()
        {
            return dbLogContext.ContactEnquiries.OrderByDescending(k => k.EnquiryDateUtc).ToList();
        }
        public NA.Data.Models.ContactEnquiry GetEnquiry(int enquiryid)
        {
            return dbLogContext.ContactEnquiries.FirstOrDefault(k => k.Id == enquiryid);
        }

        public void InsertEnquiry(NA.Data.Models.ContactEnquiry enquiry)
        {
           if(enquiry!=null)
           {
               dbLogContext.ContactEnquiries.Add(enquiry);
               dbLogContext.SaveChanges();
           }
        }
        public void UpdateEnquiry(NA.Data.Models.ContactEnquiry enquiry)
        {
            if (enquiry != null)
            {
                dbLogContext.SaveChanges();
            }
        }
        public void DeleteEnquiry(NA.Data.Models.ContactEnquiry enquiry)
        {
            if (enquiry != null)
            {
                dbLogContext.ContactEnquiries.Remove(enquiry);
                dbLogContext.SaveChanges();
            }
        }
        #endregion
    }
}
