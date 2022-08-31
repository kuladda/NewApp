using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace NA.Services.Examination
{
    public partial class ExaminationService:IExaminationService
    {
        #region Fields

        private readonly NA.Data.Models.TestDBEntities dbContext;

        #endregion
        public ExaminationService()
        {
            this.dbContext = new Data.Models.TestDBEntities();
        }

        public List<NA.Data.Models.Examination> GetAllExamination()
        {
            return dbContext.Examinations.ToList();
        }

        public List<NA.Data.Models.Examination> GetActiveExamination(bool isActive)
        {
            return dbContext.Examinations.Where(k => k.IsActive == isActive).ToList();
        }
        public List<NA.Data.Models.Examination> GetExaminationShowOnHomePage()
        {
            return dbContext.Examinations.Where(k => k.IsDisplayOnHome==true).ToList();
        }
        
        public NA.Data.Models.Examination GetExamination(int examinationId)
        {
            return dbContext.Examinations.FirstOrDefault(k => k.Id == examinationId);
        }

        public void InsertExamination(NA.Data.Models.Examination examination)
        {
            if(examination!=null)
            {
                dbContext.Examinations.Add(examination);
                dbContext.SaveChanges();
            }
        }

        public void UpdateExamination(NA.Data.Models.Examination examination)
        {
            if(examination!=null)
            {
                dbContext.SaveChanges();
            }
        }
        public void DeteleExamination(NA.Data.Models.Examination examination)
        {
            if(examination!=null)
            {
                dbContext.Examinations.Remove(examination);
                dbContext.SaveChanges();
            }
        }

        public List<NA.Data.Models.JobOppening> GetAllJobOpening()
        {
            return dbContext.JobOppenings.OrderByDescending(k => k.Id).ToList();
        }
        public NA.Data.Models.JobOppening GetJobOpening(int jobopeningid)
        {
            return dbContext.JobOppenings.FirstOrDefault(k => k.Id == jobopeningid);
        }


        public void InsertJobOpening(NA.Data.Models.JobOppening jobopening)
        {
            if (jobopening != null)
            {
                dbContext.JobOppenings.Add(jobopening);
                dbContext.SaveChanges();
            }
        }
        public void UpdateJobOpening(NA.Data.Models.JobOppening jobopening)
        {
            if (jobopening != null)
            {
                dbContext.SaveChanges();
            }
        }
        public void DeteleJobOpening(NA.Data.Models.JobOppening jobopening)
        {

            if (jobopening != null)
            {
                dbContext.JobOppenings.Remove(jobopening);
                dbContext.SaveChanges();
            }
        }


        public NA.Data.Models.JobPost GetJobPost(int jobpostid)
        {
            return dbContext.JobPosts.FirstOrDefault(k => k.Id == jobpostid);
        }

        public void InsertJobPost(NA.Data.Models.JobPost jobpost)
        {
            if (jobpost != null)
            {
                dbContext.JobPosts.Add(jobpost);
                dbContext.SaveChanges();
            }
        }
        public void UpdateJobPost(NA.Data.Models.JobPost jobpost)
        {
            if (jobpost != null)
            {
                dbContext.SaveChanges();
            }
        }
        public void DeteleJobPost(NA.Data.Models.JobPost jobpost)
        {

            if (jobpost != null)
            {
                dbContext.JobPosts.Remove(jobpost);
                dbContext.SaveChanges();
            }
        }
    }
}
