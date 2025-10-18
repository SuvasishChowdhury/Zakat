using Oss.Zakat.Models.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.Content
{
    public class Notice_Info : CoreModel
    {
        [Required]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy hh:mm}")]
        public DateTime Date { get; set; }
       // [MaxLength(10000)]
        public string Notice { get; set; }
    }
}
