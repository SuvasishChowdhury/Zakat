using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.ViewModels
{
    public abstract class BaseVM
    {
        public string ID { get; set; }
        public string User { get; set; }
        public int UserID { get; set; }
        public DateTime Time { get; set; }
        public int ActionId { get; set; } = 1;
        public bool IsActive { get; set; }
        public string Code { get; set; }
        public string error { get; set; } = "";
    }

}
