using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NewApp.Models.Test
{
    public class TestGroupListViewModel
    {
        public TestGroupListViewModel()
        {
            this.TestGroupList = new List<NA.Data.Models.TestGroup>();
        }
        public NA.Data.Models.Test Test { get; set; }

        public List<NA.Data.Models.TestGroup> TestGroupList { get; set; }
    }
}