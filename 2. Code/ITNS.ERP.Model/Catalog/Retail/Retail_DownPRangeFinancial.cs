using ITNS.ERP.Model.System.enums.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{ 
   public class Retail_DownPRangeFinancial:CommonTableTrackingWithId
    {
        public Retail_DownPRangeFinancial()
        {
            this.Retail_DownPRangeFinancialWhs = new HashSet<Retail_DownPRangeFinancialWhs>();
            this.Retail_DownPRangeFinancialModels = new HashSet<Retail_DownPRangeFinancialModels>();
        }
        public int Retail_DownPaymentRangesId_FK { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public FinancialCompanies Financial { get; set; }
        public decimal? PercentageDiscount { get; set; }
        public decimal? Coupon { get; set; }
        public bool Active { get; set; }
        public string Description { get; set; }

        public DateTime? DateStart { get; set; }
        public DateTime? DateEnd { get; set; }
        public bool DiscountPercentage_Amount { get; set; } = true;//True=percentage, False=Amount

        public virtual Company Company { get; set; }
        public virtual Retail_DownPaymentRanges Retail_DownPaymentRanges { get; set; }

        public virtual ICollection<Retail_DownPRangeFinancialWhs> Retail_DownPRangeFinancialWhs { get; set; }
        public virtual ICollection<Retail_DownPRangeFinancialModels> Retail_DownPRangeFinancialModels { get; set; }

    }
}
