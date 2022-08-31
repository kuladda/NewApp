using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace NewApp.Models.Home
{
    public class ContactViewModel
    {
        [Required(ErrorMessage = "Please enter the full name.")]
        [Display(Name = "Full Name :")]
        [StringLength(250, ErrorMessage = "Name length should be less than 250 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter the Email.")]
        [Display(Name = "Email :")]
        [StringLength(100, ErrorMessage = "Email length should be less than 100 characters")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please enter the contact number.")]
        [Display(Name = "Contact Number :")]
        [StringLength(100, ErrorMessage = "Contact Number length should be less than 100 characters")]
        public string ContactNo { get; set; }

        [Required(ErrorMessage = "Please enter the Message.")]
        [Display(Name = "Message :")]
        public string Message { get; set; }
        public string EnquiryFor { get; set; }

        [Required(ErrorMessage = "Please enter the validation code.")]
        [Display(Name = "Validation Code :")]
        public string ValidationCode { get; set; }
        public string Code { get; set; }

    }
}