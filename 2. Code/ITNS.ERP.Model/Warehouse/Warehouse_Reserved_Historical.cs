namespace ITNS.ERP.Model
{
    public class Warehouse_Reserved_Historical: CommonTableTrackingWithId
    {
        public int Warehouse_ReservedId_FK { get; set; }
        public int Sys_HistoricalTypeMovementId_FK { get; set; }
        public int OperationId { get; set; }
        public string Folio { get; set; }
        public decimal Initial { get; set; }
        public decimal Movement { get; set; }
        public decimal Balance { get; set; }
        

        public virtual Warehouse_Reserved Warehouse_Reserved { get; set; }
        public virtual HistoricalTypeMovement HistoricalTypeMovement { get; set; }
    }
}
