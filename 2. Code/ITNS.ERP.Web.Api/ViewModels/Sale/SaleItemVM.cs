using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Sale
{
    public class SaleItemVM
    {
        //public int? Index { get; set; }
        public string ArticleSKU { get; set; }
        public string Description { get; set; }
        
        public string UMCode { get; set; }
        public decimal? Amount { get; set; }
        public decimal? UnitPrice { get; set; }
        public string IDZoho { get; set; }
        public SaleItemVM() { }

    }
}