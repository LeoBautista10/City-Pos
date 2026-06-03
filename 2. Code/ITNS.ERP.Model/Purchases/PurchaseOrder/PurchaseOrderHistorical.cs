namespace ITNS.ERP.Model
{
    public class PurchaseOrderHistorical : CommonTableTrackingWithId
    {
        public PurchaseOrderHistorical()
        {
        }

        public int PO_PurchaseOrderId_FK { get; set; }
        public int Level { get; set; }
        public bool Status { get; set; }
        public string Comments { get; set; }


        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual User User { get; set; }
    }
}