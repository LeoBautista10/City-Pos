namespace ITNS.ERP.Model
{
    public class PurchaseOrderFile : CommonTableTrackingWithId
    {
        public PurchaseOrderFile()
        {
        }

        public int PO_PurchaseOrderId_FK { get; set; }
        public string Name { get; set; }
        public string Comments { get; set; }


        public virtual PurchaseOrder PurchaseOrder { get; set; }
    }
}