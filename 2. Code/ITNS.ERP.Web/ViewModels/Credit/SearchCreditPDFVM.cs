using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Credit
{
    public class SearchCreditPDFVM
    {
        public string NumberCredit { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal PendingAmount { get; set; }
        public string NextPaymentDate { get; set; }
        public string Clabe { get; set; }
        public decimal Payment { get; set; }
        public string References { get; set; }
        public string dateVigencia { get; set; }
        public string CustomerName { get; set; }
        public SearchCreditPDFVM() { }
    }
}