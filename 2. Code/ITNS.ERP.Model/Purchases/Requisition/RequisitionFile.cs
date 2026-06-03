namespace ITNS.ERP.Model.Purchases
{
    public class RequisitionFile : CommonTableTrackingWithId
    {
        public RequisitionFile() { }

        public int Req_RequisitionId_FK { get; set; }
        public string Name { get; set; }

        public virtual Requisition Requisition { get; set; }
    }
}
