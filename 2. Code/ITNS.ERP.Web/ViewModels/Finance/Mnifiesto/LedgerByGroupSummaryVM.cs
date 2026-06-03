using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Finance.Mnifiesto
{
    public class LedgerByGroupSummaryVM: ManifiestoLedgerVM
    {
        
        public decimal QuantityPO { get; set; }
        public decimal QuantitySold { get; set; }
        public decimal TotalAmounSales { get; set; }
        public decimal QuantityInWarehouse { get; set; }
        public decimal PersentageProfit { get; set; }
        public decimal Profit { get; set; }

        public LedgerByGroupSummaryVM()
        {

        }
    }
}