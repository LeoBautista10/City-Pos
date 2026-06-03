using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;

namespace ITNS.ERP.Web.ViewModels.Warehouses
{
    public class InventoryPerDayVM
    {
        public string Warehouse { get; set; }
        public string Article { get; set; }
        public int Lot { get; set; }
        public int Folio { get; set; }
        public decimal Quantity { get; set; }
        public decimal ReservedQuantity { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Subtotal { get; set; }


        public InventoryPerDayVM(Warehouse_Historical wh, Warehouse_Reserved_Historical wrh)
        {
            var LotItemOriginal = Utilities.GetLotItemParent(wh.Warehouse_LotItem);

            this.Warehouse = string.Format("{0} | {1}"
                ,wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Code
                ,wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name
                );
            this.Article = string.Format("{0} | {1}"
                ,wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code
                ,wh.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Name
                );
            this.Lot = wh.Warehouse_LotItem.Warehouse_Lot.Lot;
            this.Folio = LotItemOriginal.Folio;
            this.Quantity = wh.Balance;
            this.AverageCost = wh.CurrentAverageCost;

            if (wrh != null)
            {
                this.ReservedQuantity = wrh.Balance;
                this.TotalQuantity = this.Quantity + this.ReservedQuantity;
            }
            else
                this.TotalQuantity = this.Quantity;

            this.Subtotal = this.TotalQuantity * wh.CurrentAverageCost;
        }

        public InventoryPerDayVM() { }
    }
}