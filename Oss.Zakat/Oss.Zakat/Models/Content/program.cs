using Oss.Zakat.Models.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.Content
{
    public class programs : CoreModel
    {
        [Required,Display(Name ="Program Name")]
        public string Pro_Title { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
    }
}
