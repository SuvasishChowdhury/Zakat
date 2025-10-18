using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.Entity
{
    public class Disburse : CoreModel
    {
        [Required]
        [Display(Name = "Disburse Date")]
        public DateTime DisburseDate { get; set; } = DateTime.Now;
        [Required(ErrorMessage = "Disburse Method is Required")]
        [Range(1, 4, ErrorMessage = "Disburse Method is Required")]
        public int DisburseCurrencyType { get; set; }
        [NotMapped]
        public string DisburseCurrency { get { return Base.GetEnumDescription((EnumCurrency)this.DisburseCurrencyType); } }
        [Required(ErrorMessage = "Disburse Amount is Required")]
        [Range(1, double.MaxValue, ErrorMessage = "Disburse Amount is Required")]
        public double DisburseAmount { get; set; }
        public string Note { get; set; }
        [Required(ErrorMessage = "Recepient Type is Required")]
        [Range(2, 9, ErrorMessage = "Recepient Type is Required")]
        public int RecepientType { get; set; }
        [NotMapped]
        public string RecepientTypeName { get { return Base.GetEnumDescription((EnumRecepientType)this.RecepientType); } }

        [NotMapped]
        public SelectList RecepientTypes { get { return new SelectList(Base.GetEnumList<EnumRecepientType>().Where(x => ((int)x.GetType().GetProperty("Value").GetValue(x, null)) != (int)EnumRecepientType.All), "Value", "Text"); } }

        [NotMapped]
        public double AvailableAmount { get; set; }
        [Required(ErrorMessage = "Recepient is Required")]
        [Range(1, int.MaxValue, ErrorMessage = "Recepient is Required")]
        public int RecepientId { get; set; }
        [ForeignKey("RecepientId")]
        public Recepient Recepient { get; set; }
        [NotMapped]
        public SelectList RecepientList { get; set; }
        [NotMapped]
        [Range(typeof(bool), "true", "true", ErrorMessage ="Disburse Amount must be smaller than Available Amount")]
        public bool IsValidAmount { get { return AvailableAmount >= DisburseAmount; } }
        public List<DisbursePaymentMapping> DisbursePaymentMappings { get; set; } = new List<DisbursePaymentMapping>();
    }
    

    public class DisbursePaymentMapping : CoreModel
    {
        public int PaymentId { get; set; }
        [ForeignKey("PaymentId")]
        public Payment Payment { get; set; }
        public int DisburseId { get; set; }
        [ForeignKey("DisburseId")]
        public Disburse Disburse { get; set; }
    }
}
