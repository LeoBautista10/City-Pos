using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Labels
{
    public class TraceTag
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Code1 { get; set; }
        public string PurchaseOrder { get; set; }
        public string Provider { get; set; }
        public string RProduct { get; set; }
        public decimal Quantity { get; set; }
        public string LotCode { get; set; }
        public string Lot { get; set; }

        public TraceTag() { }
    }
}