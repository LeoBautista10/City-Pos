using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PlanningClose : CommonTableTrackingWithId
    {
        public PlanningClose()
        {
            this.PlanningClose_Machine = new HashSet<PlanningClose_Machine>();
            this.PlanningClose_Material = new HashSet<PlanningClose_Material>();
        }

        public int Pln_PlanningHeadId_FK { get; set; }
        public int Quantity { get; set; }
        public decimal TotalMaterial { get; set; }
        public decimal TotalMachine { get; set; }
        public decimal TotalMan { get; set; }
        public decimal Total { get; set; }
        public decimal UnitCost { get; set; }
        public decimal? RealTotalMaterial { get; set; }
        public decimal? RealTotalMachine { get; set; }
        public decimal? RealTotalMan { get; set; }
        public decimal? RealTotal { get; set; }
        public decimal? RealUnitCost { get; set; }


        public virtual PlanningHead PlanningHead { get; set; }
        public virtual User User { get; set; }
        public virtual ICollection<PlanningClose_Machine> PlanningClose_Machine { get; set; }
        public virtual ICollection<PlanningClose_Material> PlanningClose_Material { get; set; }
    }
}
