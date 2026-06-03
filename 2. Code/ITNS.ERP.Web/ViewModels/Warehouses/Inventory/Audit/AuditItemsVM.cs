using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.ViewModels.Warehouses.Inventory.Audit
{
    public class AuditItemsVM
    {
        public int? Id { get; set; }
        public int? Whs_WarehouseItemId { get; set; }
        public int? Whs_WarehouseLotItemId { get; set; }
        public int? ItemId { get; set; }
        public string ItemCode { get; set; }
        public string ItemName { get; set; }
        public int? Quantity { get; set; }
        public bool IsSerial { get; set; }
        public List<string> Series { get; set; }
        public string Serie_Txt { get; set; }

        public int? QuantityRead { get; set; }
        public int? QuantityRead_backup { get; set; }
        public decimal? UnitPrice { get; set; }
        public bool DefectiveItem { get; set; }

        public AuditItemsVM(Model.InventoryCount c)
        {
            this.Id = c.Id;
            this.Whs_WarehouseItemId = c.WHS_WarehouseItemId_FK;
            this.Whs_WarehouseLotItemId = c.WHS_WarehouseLotItemId_FK;
            this.ItemId = c.WarehouseItem?.Cat_ArticleId_FK;
            this.ItemCode = c.WarehouseItem?.Article.Code;
            this.ItemName = c.WarehouseItem?.ArticleFullName;
            this.Quantity = (int)(c.CurrentQuantity??0);
            this.QuantityRead = (int)(c.Count1??0);
            this.IsSerial = string.IsNullOrEmpty(c.Warehouse_LotItem?.NoSerie);
            this.Serie_Txt = c.Warehouse_LotItem?.NoSerie;
            if(IsSerial)
                this.Series = new List<string>() { c.Warehouse_LotItem?.NoSerie };

        }

        public AuditItemsVM(Model.InventoryItem ii) {
            this.Id = ii.Id;
            this.Whs_WarehouseItemId = ii.WHS_WarehouseItemId_FK;
            this.Whs_WarehouseLotItemId = ii.WHS_WarehouseLotItem_OriginalId_FK;
            this.ItemId = ii.WarehouseItem?.Cat_ArticleId_FK;
            this.ItemCode = ii.WarehouseItem?.Article.Code;
            this.ItemName = ii.WarehouseItem?.ArticleFullName;
            this.Quantity =(int)ii.CurrentQuantity;
            this.QuantityRead = (int)ii.CurrentQuantity;
            this.QuantityRead_backup = this.QuantityRead;
            this.IsSerial = string.IsNullOrEmpty(ii.NoSerie);
            this.Serie_Txt = ii.NoSerie;
            this.Series = new List<string>() { ii.NoSerie };
            
        }
        public AuditItemsVM() { }

    }
}