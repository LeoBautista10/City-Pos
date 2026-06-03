namespace ITNS.ERP.Model
{
    public class PlanningClose_Material : CommonTableTrackingWithId
    {
        public PlanningClose_Material()
        {   
        }

        public int Pln_PlanninCloseId_FK { get; set; }
        public int DcW_DocumentWarehouseItemLotId_FK { get; set; }
        public decimal Delivered { get; set; }
        public decimal Returned { get; set; }
        public decimal Used { get; set; }
        public decimal AverageCost { get; set; }
        public decimal Subtotal { get; set; }


        public virtual PlanningClose PlanningClose { get; set; }
        public virtual DocumentWarehouseItemLot DocumentWarehouseItemLot { get; set; }
    }
}
