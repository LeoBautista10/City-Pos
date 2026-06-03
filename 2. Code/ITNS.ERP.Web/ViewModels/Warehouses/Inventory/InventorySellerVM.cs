using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory
{
    public class InventorySellerVM
    {
        public int UserdId { get; set; }
        public int InventoryId { get; set; }
        public string FullName { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? Quantity { get; set; }

        public InventorySellerVM() { }
        public InventorySellerVM(InventorySellers ins) 
        {
            this.UserdId = ins.UserId_Fk;
            this.InventoryId = ins.InventoryId_Fk;
            this.FullName = ins.User.FullName;
            this.Percentage = ins.Percentage;
            this.Quantity = ins.Quantity;
        }
    }
}