using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PlanningHead : CommonTableTrackingWithId
    {
        public PlanningHead()
        {
            this.PlanningMachine = new HashSet<PlanningMachine>();
            this.PlanningMaterial = new HashSet<PlanningMaterial>();
            this.DocumentWarehouse = new HashSet<DocumentWarehouse>();
            this.PlanningClose = new HashSet<PlanningClose>();
        }

        public int SA_SaleItemId_FK { get; set; }
        public bool? Production { get; set; }
        public bool? ReceptionMaterial { get; set; }
        public int QtyPize { get; set; }
        public int Cat_CompanyId_FK { get; set; }
        public int Folio { get; set; }
        public int? Pil_PickingListId_FK { get; set; }
        public bool? Close { get; set; }


        public virtual Company Company { get; set; }
        public virtual SaleItem SaleItem { get; set; }
        public virtual PlanningWeek PlanningWeek { get; set; }
        public virtual User UserCreate { get; set; }
        public virtual PickingList PickingList { get; set; }
        public virtual ICollection<PlanningMachine> PlanningMachine { get; set; }
        public virtual ICollection<PlanningMaterial> PlanningMaterial { get; set; }
        public virtual ICollection<PlanningFinishedProduct> PlanningFinishedProduct { get; set; }
        public virtual ICollection<DocumentWarehouse> DocumentWarehouse { get; set; }
        public virtual ICollection<PlanningClose> PlanningClose { get; set; }
    }
}
