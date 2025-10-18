using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.Entity
{
    public enum Title
    {
        [Description("Mr.")]
        Mr = 1,
        [Description("Mrs.")]
        Mrs,
        [Description("Miss.")]
        Miss,
        [Description("Ms.")]
        Ms,
        [Description("Dr.")]
        Dr
    }

    public class NisabValue
    {
        public int ID { get; set; }
        public decimal NisabAmount { get; set; }

        public decimal NisabRate { get; set; }
    }
}
