using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Invoice.POS
{
    public class InvoiceItemPOSVM
    {
        public int? PosId { get; set; }
        public string Ticket { get; set; }
        public string Item { get; set; }
        public string CodeSAT { get; set; }
        public string UM { get; set; }
        

    }
}