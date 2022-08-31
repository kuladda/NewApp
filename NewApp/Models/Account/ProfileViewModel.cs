using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Account
{
    public class ProfileViewModel
    {
        public ProfileViewModel()
        {
            this.GenderList = new List<SelectListItem>();
            this.CountryList = new List<SelectListItem>();
            this.StateList = new List<SelectListItem>();
            this.DistrictList = new List<SelectListItem>();
        }

        [Required(ErrorMessage = "Please enter the First name")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Middle Name")]
        public string MiddleName { get; set; }


        [Display(Name = "Last Name")]
        [Required(ErrorMessage = "Please enter the last name")]
        public string LastName { get; set; }


        [Display(Name = "Mobile")]
        public string MobileNo { get; set; }

        
        [Display(Name = "Email")]
        public string Email { get; set; }

        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? DistrictId { get; set; }
        public string City { get; set; }
        public string Pincode { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }

        public List<SelectListItem> GenderList { get; set; }
        public List<SelectListItem> CountryList { get; set; }
        public List<SelectListItem> StateList { get; set; }
        public List<SelectListItem> DistrictList { get; set; }

        public NA.Data.Models.AppUser User { get; set; }
    }
}