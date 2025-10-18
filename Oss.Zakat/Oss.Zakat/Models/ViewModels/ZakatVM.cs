using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.ViewModels
{
    public class ZakatVM
    {
        public string  Name { get; set; }
        public decimal  Amount { get; set; }
        public string  Email { get; set; }
        public string  Mobile { get; set; }
        public bool  Zakat { get; set; }
        public bool  Condition { get; set; }
    }
}
