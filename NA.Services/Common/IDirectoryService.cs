using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NA.Services.Common
{
    public partial interface IDirectoryService
    {
        List<NA.Data.Models.Country> GetCountryList();
        List<NA.Data.Models.State> GetStateList(int countryid);
        List<NA.Data.Models.District> GetDistrictList(int stateid);

        void InsertAddress(NA.Data.Models.Address address);
        void UpdateAddress(NA.Data.Models.Address address);
        void DeleteAddress(NA.Data.Models.Address address);
    }
}
