using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.Entity
{
    public class ApplicationUser:IdentityUser
    {
        public string OrganizationName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PostCode { get; set; }
        public string Country { get; set; }
        public int UserType { get; set; }
        [NotMapped]
        public string UserTypeName{ get { return Base.GetEnumDescription((EnumUserType)this.UserType); } }
    }
}
