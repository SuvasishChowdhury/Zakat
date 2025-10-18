using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.Entity
{



    public abstract class CoreModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public bool Active { get; set; } = true;
        public string UserID { get; set; }
        public string DBUser { get; set; }
        public DateTime DBDateTime { get; set; } = DateTime.Now;
    }
}
