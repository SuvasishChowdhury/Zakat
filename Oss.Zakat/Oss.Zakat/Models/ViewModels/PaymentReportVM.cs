using Oss.Zakat.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.ViewModels
{
    public class PaymentReportVM
    {
        public List<PaymentVM> Payments { get; set; } = new List<PaymentVM>();
    }

    public class PaymentVM : CoreModel
    {
        public int PaymentId { get; set; }
        public string SenderName { get; set; }
        public string SenderPhone { get; set; }
        public string SenderEmail { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        public string PaymentDateString { get { return this.PaymentDate.ToString("yyyy/MM/dd"); } }
        public int Currency { get; set; }
        //public string PaymentCurrencyName { get { return Base.GetEnumDescription((EnumCurrency)this.Currency); } }
        public double PaymentAmount { get; set; }
        public string Note { get; set; }
        //public List<PaymentRecipients> PaymentRecepients { get; set; }
        //public string PaymentRecepientNames { get { return string.Join(", ", this.PaymentRecepients.Select(y => Base.GetEnumDescription((EnumRecepientType)y.RecepientType)).AsEnumerable()); } }
        //public double DisburseAmount { get; set; }
        //public double AvailableAmount { get { return this.PaymentAmount - this.DisburseAmount; } }

        public bool PaymentType { get; set; }
    }
}
