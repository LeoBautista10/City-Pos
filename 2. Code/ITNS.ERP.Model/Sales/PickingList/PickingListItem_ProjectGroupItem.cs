namespace ITNS.ERP.Model
{
    public class PickingListItem_ProjectGroupItem : CommonTableTrackingWithId
    {
        public PickingListItem_ProjectGroupItem()
        {
        }

        public int Pil_PickingListId_FK { get; set; }
        public int SA_ProjectGroupItemId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal CumulativeEstimate { get; set; }
        public virtual PickingList PickingList { get; set; }
        public virtual Sale_ProjectConceptItem Sale_ProjectGroupItem { get; set; }
    }
}
