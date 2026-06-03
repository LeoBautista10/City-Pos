using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ReportsServices.Entities.Cxc
{
   public class CxcToReturnVM
    {
        public string CustomerCode { get; set; }
        public string Customer { get; set; }
        public string FolioInvoice { get; set; }
        public string Seller { get; set; }
        public string Observation { get; set; }
        public string ShipTo { get; set; }
        public string Sale { get; set; }
        public int? PaymentDays { get; set; }
        public string BillingDate { get; set; }
        public string CollectionDate { get; set; }
        public double? CollectionDays { get; set; }
        public decimal Total { get; set; }
        public string Currency { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal ValueMXN { get; set; }
        public decimal PaymentsOnTime { get; set; }
        public decimal? Days30 { get; set; }
        public decimal? Days60 { get; set; }
        public decimal? Days90 { get; set; }
        public decimal? PastDuePortfolio { get; set; }//%
        public decimal? CreditUsed { get; set; }//%
        public CxcToReturnVM()
        {

        }

    }
}
