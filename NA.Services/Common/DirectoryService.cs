using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NA.Services.Common
{
    public class DirectoryService:IDirectoryService
    {
         #region Fields

        private readonly NA.Data.Models.NewAppAccountDBEntities dbContext;

        #endregion
        public DirectoryService()
        {
            this.dbContext = new Data.Models.NewAppAccountDBEntities();
           
        }

        public List<NA.Data.Models.Country> GetCountryList()
        {
            return dbContext.Countries.OrderBy(k => k.Name).ToList();
        }
        
        public List<NA.Data.Models.State> GetStateList(int countryid)
        {
            return dbContext.States.Where(k => k.CountryId == countryid).OrderBy(k => k.Name).ToList();
        }
        
        public List<NA.Data.Models.District> GetDistrictList(int stateid)
        {
            return dbContext.Districts.Where(k => k.StateId == stateid).OrderBy(k => k.Name).ToList();
        }

        public void InsertAddress(NA.Data.Models.Address address)
        {
            if (address != null)
            {
                dbContext.Addresses.Add(address);
                dbContext.SaveChanges();
            }
        }

        public void UpdateAddress(NA.Data.Models.Address address)
        {
            if (address != null)
            {
                dbContext.SaveChanges();
            }
        }

        public void DeleteAddress(NA.Data.Models.Address address)
        {
            if (address != null)
            {
                dbContext.Addresses.Remove(address);
                dbContext.SaveChanges();
            }
        }
    }

    public enum Month
    {
        January=1,
        February=2,
        March=3,
        April=4,
        May=5,
        June=6,
        July=7,
        August=8,
        Sepenter=9,
        October=10,
        Nobember=11,
        December=12
    }
}
