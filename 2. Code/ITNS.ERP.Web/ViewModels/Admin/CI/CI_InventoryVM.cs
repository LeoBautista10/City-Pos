using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Admin.CI
{
    public class CI_InventoryVM
    {
        public int Index { get; set; }
        public string WarehouseCode { get; set; }
        public int? WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; }
        public string ItemCode { get; set; }
        public int? ItemId { get; set; }
        public Article Article  { get; set; }
        public int Lot { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public string Shelf { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string NoSerie { get; set; }
        public decimal? BoxAverangeWeight { get; set; }
        public List<Model.Warehouse_LotItem> LotItem { get; set; }

        public CI_InventoryVM() { }

    }
}