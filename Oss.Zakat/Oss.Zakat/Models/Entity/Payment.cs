using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.Entity
{
    public class Payment : CoreModel
    {
        public string SenderName { get; set; }
        public string SenderPhone { get; set; }
        public string SenderEmail { get; set; }
        //[Required]
        //[EmailAddress(ErrorMessage = "Invalid Email Address")]
        //public string SenderEmail { get; set; }
        [Required]
        [Display(Name = "Payment Date")]
        public DateTime PaymentDate { get; set; } = DateTime.Now;
        [NotMapped]
        public string PaymentDateString { get { return this.PaymentDate.ToString("yyyy/MM/dd"); } }
        //[Required(ErrorMessage = "Payment Method is Required")]
        [Range(1, 4, ErrorMessage = "Payment Method is Required")]
        public int PaymentCurrency { get; set; }
        [NotMapped]
        public string CurrencyName { get { return Base.GetEnumDescription((EnumCurrency)this.PaymentCurrency); } }
       //---------------------------------------------------------------------------------------------------------------------
        
        [Required(ErrorMessage = "Payment Amount is Required")]
        [Range(1, double.MaxValue, ErrorMessage = "Payment Amount is Required")]
        public double PaymentAmount { get; set; }
        //---------------------------------------------------------------------------------------------------------------------

        public string Note { get; set; }
        //[Required(ErrorMessage = "Please select atleast one Preferred Recepient")]
        [Display(Name = "Preferred Recepients")]
        public List<PaymentRecipients> PaymentRecepients { get; set; } 
        [NotMapped]
        public string PaymentRecepientNames { get { return string.Join(", ", this.PaymentRecepients.Select(y => Base.GetEnumDescription((EnumRecepientType)y.RecepientType)).AsEnumerable()); } }
        [NotMapped]
        public double DisburseAmount { get; set; }
        [NotMapped]
        public double AvailableAmount { get { return this.PaymentAmount - this.DisburseAmount; } }

        public bool IsSadka { get; set; }
        
    }

    public class PaymentRecipients : CoreModel
    {

        public int PaymentId { get; set; }
        [ForeignKey("PaymentId")]
        public Payment Payment { get; set; }
        [NotMapped]
        public bool IsRecepient { get; set; }
        [Required]
        [Range(1, 9, ErrorMessage = "Preferred Recepient is Required")]
        public int RecepientType { get; set; }
        [NotMapped]
        public string RecepientTypeName { get { return Base.GetEnumDescription((EnumRecepientType)this.RecepientType); } }
    }
}
