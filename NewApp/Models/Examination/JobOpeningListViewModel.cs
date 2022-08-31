using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Examination
{
    public class JobOpeningListViewModel
    {
        public JobOpeningListViewModel()
        {
            this.ExaminationList = new List<SelectListItem>();
            this.JobOppening = new List<NA.Data.Models.JobOppening>();
        }
        public int ExaminationId { get; set; }
        public List<NA.Data.Models.JobOppening> JobOppening { get; set; }
        public List<SelectListItem> ExaminationList { get; set; }
        public NA.Data.Models.Examination Examination { get; set; }
    }
}