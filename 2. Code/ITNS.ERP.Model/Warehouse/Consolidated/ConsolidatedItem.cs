namespace ITNS.ERP.Model
{
    public class ConsolidatedItem : CommonTableTrackingWithId
    {
        public int WHS_ConsolidatedId_FK { get; set; }
        public int WHS_WarehouseLotItemId_FK { get; set; }


        public virtual Consolidated Consolidated { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
    }
}
