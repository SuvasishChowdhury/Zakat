using System;
using System.Collections.Generic;

using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.ViewModels
{
    public class PreferredTypeReportVM
    {
        public IList<PreferredTypeReport> PayPreferredTypeReports { get; set; }
    }

    public class PreferredTypeReport
    {
        public int Id { get; set; }
        public EnumRecepientType RecepientType { get; set; }
        public decimal ReceivedAmount { get; set; }
        public decimal ExpenseAmount { get; set; }
    }
}
