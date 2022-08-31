using NewApp.Models.org;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Employee
{
    public class EmployeeViewModel
    {

        public EmployeeViewModel()
        {
            this.Organization = new NA.Data.Models.Organization();
            this.GenderList = new List<SelectListItem>();
            this.DayBirthList = new List<SelectListItem>();
            this.MonthBirthList = new List<SelectListItem>();
            this.YearBirthList = new List<SelectListItem>();
            this.MaritalStatusList = new List<SelectListItem>();
            this.DepartmentList = new List<SelectListItem>();
            this.DesignationList = new List<SelectListItem>();
            this.EmployeeTypeList = new List<SelectListItem>();
            this.ParmanentAddress = new AddressViewModel();
            this.PostalAddress = new AddressViewModel();

        }

        public NA.Data.Models.Organization Organization { get; set; }

        [Required(ErrorMessage = "Please enter the Employee Code!")]
        [Display(Name = "Employee Code")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Please enter the First Name!")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Middle Name")]
        public string MiddleName { get; set; }

        [Required(ErrorMessage = "Please enter the Last Name!")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        public string Gender { get; set; }
        public List<SelectListItem> GenderList { get; set; }
        public int DayBirth { get; set; }
        public List<SelectListItem> DayBirthList { get; set; }
        public int MonthBirth { get; set; }
        public List<SelectListItem> MonthBirthList { get; set; }
        public int YearBirth { get; set; }
        public List<SelectListItem> YearBirthList { get; set; }
        public int MaritalId { get; set; }
        public List<SelectListItem> MaritalStatusList { get; set; }
        public DateTime? JoiningDate { get; set; }

        public int DepartmentId { get; set; }
        public List<SelectListItem> DepartmentList { get; set; }

        public AddressViewModel ParmanentAddress { get; set; }
        public AddressViewModel PostalAddress { get; set; }

        public int DesignationId { get; set; }
        public List<SelectListItem> DesignationList { get; set; }
        public int EmployeeTypeId { get; set; }
        public List<SelectListItem> EmployeeTypeList { get; set; }

        [Required(ErrorMessage = "Please enter the mobile no!")]
        public string MobileNo { get; set; }
        public string AlternateMobileNo { get; set; }

        [Required(ErrorMessage = "Please enter the email id!")]
        public string EmailId { get; set; }
        public string PersonalEmailId { get; set; }
        public bool IsActive { get; set; }
        
        

    }
}