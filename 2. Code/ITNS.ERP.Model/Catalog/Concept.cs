using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Concept : CommonCat
    {
        public Concept()
        {
            this.PlanningWeekLog = new HashSet<PlanningWeekLog>();
        }

        public bool TypeConcept { get; set; }

        public virtual Company Company { get; set; }
        public virtual ICollection<PlanningWeekLog> PlanningWeekLog { get; set; }
    }
}
