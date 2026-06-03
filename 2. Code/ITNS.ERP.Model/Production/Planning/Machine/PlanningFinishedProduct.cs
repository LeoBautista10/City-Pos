namespace ITNS.ERP.Model
{
    public class PlanningFinishedProduct : CommonTableTrackingWithId
    {
        public PlanningFinishedProduct()
        {
        }

        public int Folio { get; set; }
        public int Pln_PlanningHeadId_FK { get; set; }
        public int WHS_WarehouseLotItemId_FK { get; set; }
        public int Quantity { get; set; }
        public int StandardPack { get; set; }
        public string Observations { get; set; }
        public bool? Authorize { get; set; }
        public int? Admin_User_AuthorizeId_FK { get; set; }
        public string AuthorizeObservations { get; set; }
        public bool Close { get; set; }


        public virtual PlanningHead PlanningHead { get; set; }
        public virtual Warehouse_LotItem Warehouse_LotItem { get; set; }
        public virtual User User_Created { get; set; }
        public virtual User User_Authorize { get; set; }
    }
}
