using System;
using System.Collections.Generic;
using System.Linq;

namespace NA.Services.Ads
{
    public interface IAdsService
    {
        List<NA.Data.Models.AdsRecord> GetAllAdsRecords();
        NA.Data.Models.AdsRecord GetAdsRecordById(int adsrecordid);

        void Insert(NA.Data.Models.AdsRecord adsrecord);
        void Update(NA.Data.Models.AdsRecord adsrecord);
        void Delete(NA.Data.Models.AdsRecord adsrecord);
    }
}
