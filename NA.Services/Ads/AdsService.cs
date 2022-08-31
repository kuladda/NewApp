using System;
using System.Collections.Generic;
using System.Linq;
using NA.Data.Models;

namespace NA.Services.Ads
{
    public class AdsService:IAdsService
    {
        private readonly AdsDBEntities _dbContext;
        public AdsService()
        {
            this._dbContext = new AdsDBEntities();
        }

        public List<AdsRecord> GetAllAdsRecords()
        {
           return _dbContext.AdsRecords.ToList();
        }

        public AdsRecord GetAdsRecordById(int adsrecordid)
        {
            throw new NotImplementedException();
        }

        public void Insert(AdsRecord adsrecord)
        {
            throw new NotImplementedException();
        }

        public void Update(AdsRecord adsrecord)
        {
            throw new NotImplementedException();
        }

        public void Delete(AdsRecord adsrecord)
        {
            throw new NotImplementedException();
        }
    }
}
