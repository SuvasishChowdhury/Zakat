using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Oss.Zakat.Models.ViewModels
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
    public class CalculatorVM
    {
        public int Id { get; set; }

        [EnumDataType(typeof(Title))]
        public Title Title { get; set; }
        [Display(Name = "First Name")]
        public string FirstName { get; set; }
        [Display(Name = "Last Name")]
        public string LastName { get; set; }
        public string Email { get; set; }
        public bool? IsCalculated { get; set; }
        public decimal? CalCulated_Amount { get; set; } = 0;
        //AssetList--------------
        public decimal? Cash { get; set; }
        public decimal? Gold { get; set; }
        public decimal? Silver { get; set; }
        public decimal? Share { get; set; }
        public decimal? Pension { get; set; }
        public decimal? Debts { get; set; }
        public decimal? BsAsset { get; set; }

        //Liabilities--------------
        public decimal? BLiabilities { get; set; }
        public decimal? PLiabilities { get; set; }
        public decimal? TotalAsset { get; set; }
        public decimal? TotalLiabilities { get; set; }

        public decimal NisabValue { get; set; }
        public decimal NisabRate { get; set; }
    }


    public class NisabValueVM
    {
        public int ID { get; set; }
        public decimal NisabAmount { get; set; }

        public decimal NisabRate { get; set; }

        public List<NisabValueVM> Datalist { get; set; }
    }
}
