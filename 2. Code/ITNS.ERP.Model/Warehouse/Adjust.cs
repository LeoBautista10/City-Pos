namespace ITNS.ERP.Model
{
    public class Adjust : CommonTableTrackingWithId
    {
        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int WHS_WarehouseLotItemId_FK { get; set; }
        public bool National { get; set; }
        public decimal CurrentQuantity { get; set; }
        public decimal NewQuantity { get; set; }
        public decimal AverageCost { get; set; }
        public int? Inv_InventoryCountId_Fk { get; set; }


        public virtual Company Company { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual User User { get; set; }
        public virtual InventoryCount InventoryCount { get; set; }
    }
}
