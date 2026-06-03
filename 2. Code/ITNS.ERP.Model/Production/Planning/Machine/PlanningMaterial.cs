using System;
using System.Collections;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PlanningMaterial : CommonTableTrackingWithId
    {
        public PlanningMaterial()
        { }

        public int Pln_PlanningHeadId_FK { get; set; }
        public int Cat_ArticleId_FK { get; set; }
        public decimal QtyPize { get; set; }

        public virtual PlanningHead PlanningHead { get; set; }
        public virtual Article Article { get; set; }
    }
}
