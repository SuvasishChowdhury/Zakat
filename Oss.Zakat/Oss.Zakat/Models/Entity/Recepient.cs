using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.Entity
{
    public class Recepient : CoreModel
    {
        [Required]
        [Display(Name="Contact Person")]
        public string Name { get; set; }
        
        [Required]
        [StringLength(14, MinimumLength = 11, ErrorMessage = "Phone Number length must be 11-14")]
        [RegularExpression(@"^\+?[0-9]*$", ErrorMessage = "Invalid Phone Number")]
        public string Phone { get; set; }
        [Required]
        public string Address { get; set; }

        [EmailAddress]
        public string Email { get; set; } = "";
        [Display(Name= "Organization Name")]
        public string OrganizationName { get; set; } = "";
        [Display(Name = "Reference")]
        public string RefName { get; set; }
        [Required]
        [Display(Name = "Recepient Type")]
        [Range(2, 9, ErrorMessage = "Recepient Type is Required")]
        public int RecepientType { get; set; }
        [NotMapped]
        public string RecepientTypeName { get { return Base.GetEnumDescription((EnumRecepientType)this.RecepientType); } }
        [NotMapped]
        public SelectList RecepientTypes { get { return new SelectList(Base.GetEnumList<EnumRecepientType>().Where(x => ((int)x.GetType().GetProperty("Value").GetValue(x, null)) != (int)EnumRecepientType.All), "Value", "Text"); } }
    }

    
}
