namespace ITNS.ERP.Model
{
    public class MassTransferAdjustment : CommonTableTrackingWithId
    {
        public int Tran_MassTransferItemId_FK { get; set; }
        public bool Return { get; set; }
        public int? Cat_ReasonId_FK { get; set; }
        public string Comments { get; set; }


        public virtual MassTransferItem MassTransferItem { get; set; }
        public virtual Reason Reason { get; set; }
    }
}
