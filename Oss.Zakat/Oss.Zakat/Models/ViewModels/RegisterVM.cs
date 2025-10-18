using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.ViewModels
{

    public class RegisterVM: BaseVM
    {
        [Required]
        [Display(Name = "Name")]
        [Remote(action: "IsUserNameInUse", controller: "Account")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Organization")]
        public string OrganisationName { get; set; }

        [Required]
        [Display(Name = "Address")]
        public string Address { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        [Display(Name="Post Code")]
        public string PostCode { get; set; }

        [Required]
        public string Country { get; set; }

        [Required]
        [EmailAddress(ErrorMessage ="Invalid Email Address")]
        [Remote(action: "IsEmailInUse", controller:"Account")]
        public string Email { get; set; }

        [Required]
        [StringLength(14, MinimumLength = 11, ErrorMessage = "Phone Number length must be 11-14")]
        [RegularExpression(@"^\+?[0-9]*$", ErrorMessage = "Invalid Phone Number")]
        public string Phone { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Display(Name = "Confirm Password")]
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Confirm password doesn't match, Type again !")]
        public string ConfirmPassword { get; set; }
        public string SecureityStamp { get; set; }
        public string ConcurrencyStamp { get; set; }
    }

}
