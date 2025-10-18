using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.ViewModels
{
    public class DisburseReportVM
    {
        public string SenderName { get; set; }
        public string SenderPhone { get; set; }
        public int RecepientType { get; set; }
        public SelectList RecepientTypes { get { return new SelectList(Base.GetEnumList<EnumRecepientType>(), "Value", "Text"); } }
        public List<DisburseVM> Disburses { get; set; } = new List<DisburseVM>();
    }

    public class DisburseVM
    {
        public int DisburseId { get; set; }
        public DateTime DisburseDate { get; set; } = DateTime.Now;
        public string DisburseDateString { get { return this.DisburseDate.ToString("yyyy/MM/dd"); } }
        public int DisburseMethod { get; set; }
        public string DisburseCurrencyName { get { return Base.GetEnumDescription((EnumCurrency)this.DisburseMethod); } }
        public double DisburseAmount { get; set; }
        public string Note { get; set; }
        public int RecepientType { get; set; }
        public string RecepientTypeName { get { return Base.GetEnumDescription((EnumRecepientType)this.RecepientType); } }

        
        public string RecepientName { get; set; }
        public string RecepientPhone { get; set; }
    }

    
    //public class IndividualExpenseReportVM
    //{
    //    public int Id { get; set; }
    //    public string Year { get; set; }
    //    public string Month { get; set; }
    //    public PreferredType PreferredTypes[]
    //}

}
