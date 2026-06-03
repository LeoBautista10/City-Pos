using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class WarehouseAssignPriceListVM
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public int PriceListId { get; set; }
        public string PriceList { get; set; }
        public int DiscountListId { get; set; }
        public string DiscountList { get; set; }

        public WarehouseAssignPriceListVM() { }
    }
}