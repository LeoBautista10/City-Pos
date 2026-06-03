using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class RequestQuotationPurchases:CommonTableTracking
    {
        public RequestQuotationPurchases() { }

        public int RequestQuotationID_FK { get; set; }
        public string Observation { get; set; }
        public decimal? ExchangeRate { get; set; }
        public DateTime? ExchangeRateDate { get; set; }


        public virtual RequestQuotation RequestQuotation { get; set; }
    }
}
