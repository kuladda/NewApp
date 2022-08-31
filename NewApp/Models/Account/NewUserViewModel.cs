using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Models.Account
{
    public class NewUserViewModel
    {
        public NewUserViewModel()
        {
            this.RoleList = new List<SelectListItem>();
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

        [Required(ErrorMessage = "Please enter the email!")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        [Required(ErrorMessage = "Please Enter the Password.")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Required(ErrorMessage = "Please Enter the Confirm Password.")]
        public string ConfirmPassword { get; set; }

        public int SelectedRoleId { get; set; }

        public List<SelectListItem> RoleList { get; set; }
    }
}