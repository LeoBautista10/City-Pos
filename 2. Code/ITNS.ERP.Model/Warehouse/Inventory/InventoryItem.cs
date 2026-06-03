namespace ITNS.ERP.Model
{
    public class InventoryItem : CommonTableTrackingWithId
    {
        public InventoryItem()
        {
        }

        public int Inv_InventoryId_FK { get; set; }
        public int? WHS_WarehouseLotItem_OriginalId_FK { get; set; }
        public int? WHS_WarehouseLotItem_ParentId_FK { get; set; }
        public int? WHS_WarehouseItemId_FK { get; set; }
        public decimal CurrentQuantity { get; set; }
        public string NoSerie { get; set; }
        public bool IsAddSerie { get; set; }
        public bool? SeriesFoundInAnotherWarehouse { get; set; }



        public virtual Inventory Inventory { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem_Original { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem_Parent { get; set; }
        public virtual WarehouseItem WarehouseItem { get; set; }
    }
}
