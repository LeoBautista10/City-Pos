using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class TotalInventoryVM
    {
        public TotalInventoryVM() { }

        public int totalCount { get; set; }
        public decimal TotalBalance { get; set; }
        public decimal totalRese { get; set; }
        public decimal totalInvt { get; set; }
        public decimal TotalCost { get; set; }
        
    }
}