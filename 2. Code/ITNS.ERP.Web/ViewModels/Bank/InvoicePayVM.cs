using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Bank
{
    public class InvoicePayVM
    {
        public InvoicePayVM() { }
        public string DateBank { get; set; }
        public decimal ExchangeRate { get; set; }
        public string Bank_RFC { get; set; }
        public decimal Total { get; set; }

    }
}