using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Inventory
{
    public class InventoryItemsVM
    {

        public string ItemSku { get; set; }
        public string Description { get; set; }
        public string UMCode { get; set; }
        public int? Lot { get; set; }
        public string WarehouseCode { get; set; }
        public decimal? Amount { get; set; }
        public decimal SpecificCost { get; set; }
        public int? POFolio { get; set; }
        
        public string RFCProvider { get; set; }
        public string ProviderName { get; set; }
        public string IDZoho { get; set; }
        public InventoryItemsVM() { }
    }
}