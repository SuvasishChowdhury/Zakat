using Oss.Zakat.Models.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.Content
{
    public class about_zakat:CoreModel
    {
        public string Heading { get; set; }
        [Required,Display(Name ="About Zakat")]
        public string About { get; set; }
    }
}
