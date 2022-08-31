using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.org
{
    public class OrgViewModel
    {
        public OrgViewModel()
        {
            this.Address = new AddressViewModel();
            this.GenderList = new List<SelectListItem>();
            this.OrgTypeList = new List<SelectListItem>();
        }

        [Required(ErrorMessage = "Please enter the Organization Code!")]
        [Display(Name = "Organization Code")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Please enter the Organization Name!")]
        [Display(Name = "Organization Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter the Owner First Name!")]
        [Display(Name = "Owner First Name")]
        public string OwnerFirstName { get; set; }
        public string OwnerMiddleName { get; set; }

        [Required(ErrorMessage = "Please enter the Owner Last Name!")]
        [Display(Name = "Owner Last Name")]
        public string OwnerLastName { get; set; }
        public string Description { get; set; }
        public string Website { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }

        public string Gender { get; set; }
        public List<SelectListItem> GenderList { get; set; }
        public int TypeOfOrganizationId { get; set; }
        public bool IsActive { get; set; }

        public List<SelectListItem> OrgTypeList { get; set; }

        public AddressViewModel Address { get; set; }

    }

    public class AddressViewModel
    {
        public AddressViewModel()
        {
            this.CountryList = new List<SelectListItem>();
            this.StateList = new List<SelectListItem>();
            this.DistrictList = new List<SelectListItem>();
        }

        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string Pincode { get; set; }

       
        [Display(Name = "Email Id")]
        public string EmailId { get; set; }

       
        [Display(Name = "Contact No")]
        public string ContactNo { get; set; }
        public string ContactCode { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }
        public int CountryId { get; set; }

       


        public List<SelectListItem> CountryList { get; set; }
        public List<SelectListItem> StateList { get; set; }
        public List<SelectListItem> DistrictList { get; set; }
    }
}