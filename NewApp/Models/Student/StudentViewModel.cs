using NewApp.Models.org;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Student
{
    public class StudentViewModel
    {

        public StudentViewModel()
        {
            this.Organization = new NA.Data.Models.Organization();
            this.GenderList = new List<SelectListItem>();
            this.DayBirthList = new List<SelectListItem>();
            this.MonthBirthList = new List<SelectListItem>();
            this.YearBirthList = new List<SelectListItem>();
            this.CategoryList = new List<SelectListItem>();
            this.BloodGroupList = new List<SelectListItem>();
            this.ParmanentAddress = new AddressViewModel();
            this.PostalAddress = new AddressViewModel();
            this.ClassList = new List<SelectListItem>();
            this.SectionList = new List<SelectListItem>();
            this.HeightList = new List<SelectListItem>();
        }

        public NA.Data.Models.Organization Organization { get; set; }
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Please enter the Student Code!")]
        [Display(Name = "Student Code")]
        public string StudentCode { get; set; }

        [Required(ErrorMessage = "Please enter the First Name!")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Middle Name")]
        public string MiddleName { get; set; }

        [Required(ErrorMessage = "Please enter the Last Name!")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        public string RegistrationNo { get; set; }

        public string Gender { get; set; }
        public List<SelectListItem> GenderList { get; set; }
        public int DayBirth { get; set; }
        public List<SelectListItem> DayBirthList { get; set; }
        public int MonthBirth { get; set; }
        public List<SelectListItem> MonthBirthList { get; set; }
        public int YearBirth { get; set; }
        public List<SelectListItem> YearBirthList { get; set; }

        public int CategoryId { get; set; }
        public List<SelectListItem> CategoryList { get; set; }

        public DateTime DateOfJoining { get; set; }

        public int BloodGroupId { get; set; }
        public List<SelectListItem> BloodGroupList { get; set; }

        public AddressViewModel ParmanentAddress { get; set; }
        public AddressViewModel PostalAddress { get; set; }

        public int HeightId { get; set; }
        public List<SelectListItem> HeightList { get; set; }
        public decimal Weight { get; set; }
        public string IdentificationMark { get; set; }
        public string OtherInformation { get; set; }

        public string FatherName { get; set; }
        public string FatherQualification { get; set; }
        public string FatherOccupation { get; set; }
        public string FatherMobile { get; set; }
        public string FatherEmail { get; set; }
        public string MotherName { get; set; }
        public string MotherQualification { get; set; }
        public string MotherOccupation { get; set; }
        public string MotherMobile { get; set; }
        public string MotherEmail { get; set; }
        public string Caste { get; set; }

        [Required(ErrorMessage = "Please enter the from academic year!")]
        public int AcademicYear { get; set; }
        [Required(ErrorMessage = "Please enter the to academic year!")]
        public int ToAcademicYear { get; set; }
        public int RollNo { get; set; }
        public int ClassId { get; set; }
        public List<SelectListItem> ClassList { get; set; }
        public int SectionId { get; set; }
        public List<SelectListItem> SectionList { get; set; }

        public bool IsActive { get; set; }
        
        
    }
}