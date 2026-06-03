using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Inventory
{
    public class InventoryItemsFullField:InventoryItemsVM
    {

        public int? ArticleId { get; set; }
        public int? WarehouseId { get; set; }
        public int? UnitOfMeasureId { get; set; }
        public int? ProviderId { get; set; }




        public InventoryItemsFullField(InventoryItemsVM i)
        {


            this.ItemSku = i.ItemSku;
            this.Description = i.Description;
            this.UMCode = i.UMCode;
            this.Lot = i.Lot;
            this.WarehouseCode = i.WarehouseCode;
            this.Amount = i.Amount;
            this.SpecificCost = i.SpecificCost;
            this.POFolio = i.POFolio;

            this.RFCProvider = i.RFCProvider;
            this.ProviderName = i.ProviderName;
            this.IDZoho = i.IDZoho;
        }
        public InventoryItemsFullField() { }
    }
}