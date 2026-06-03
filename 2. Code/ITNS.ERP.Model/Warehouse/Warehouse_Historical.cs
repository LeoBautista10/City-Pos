namespace ITNS.ERP.Model
{
    public class Warehouse_Historical : CommonTableTrackingWithId
    {
        public Warehouse_Historical()
        {
        }


        public int? WHS_WarehouseLotItemId_FK { get; set; }
        public int? WHS_WarehouseItemId_FK { get; set; }

        public int Sys_HistoricalTypeMovementId_FK { get; set; }
        public int OperationId { get; set; }
        public int Folio { get; set; }
        public decimal Initial { get; set; }
        public decimal Movement { get; set; }
        public decimal Balance { get; set; }
        public decimal GeneralInitial { get; set; }
        public decimal GeneralBalance { get; set; }
        public decimal CurrentAverageCost { get; set; }
        public decimal NewAverageCost { get; set; }
        public string Ubication { get; set; }
        public string ExtraInfo { get; set; } 

        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual WarehouseItem WarehouseItem { get; set; }
        public virtual HistoricalTypeMovement HistoricalTypeMovement { get; set; }
        public virtual User User_Create { get; set; }
        public virtual User User_Modify { get; set; }
    }
}
