using System;
using System.Collections.Generic;
using System.Linq;

namespace NA.Services.Examination
{
    public partial interface IExaminationService
    {
        List<NA.Data.Models.Examination> GetAllExamination();
        List<NA.Data.Models.Examination> GetActiveExamination(bool isActive);
        List<NA.Data.Models.Examination> GetExaminationShowOnHomePage();
        NA.Data.Models.Examination GetExamination(int examinationId);



        void InsertExamination(NA.Data.Models.Examination examination);
        void UpdateExamination(NA.Data.Models.Examination examination);
        void DeteleExamination(NA.Data.Models.Examination examination);

        List<NA.Data.Models.JobOppening> GetAllJobOpening();
        NA.Data.Models.JobOppening GetJobOpening(int jobopeningid);

        void InsertJobOpening(NA.Data.Models.JobOppening jobopening);
        void UpdateJobOpening(NA.Data.Models.JobOppening jobopening);
        void DeteleJobOpening(NA.Data.Models.JobOppening jobopening);


        NA.Data.Models.JobPost GetJobPost(int jobpostid);

        void InsertJobPost(NA.Data.Models.JobPost jobpost);
        void UpdateJobPost(NA.Data.Models.JobPost jobpost);
        void DeteleJobPost(NA.Data.Models.JobPost jobpost);


    }
}
