using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP_Planning : CommonTableTrackingWithId
    {
        public ANP_Planning()
        {
            this.ANP_Planning_Machines = new HashSet<ANP_Planning_Machines>();
        }
        public int ANP_ApprovalNewProductsId_FK { get; set; }
        public DateTime DateScheduled { get; set; }
        public string Observation { get; set; }

        public virtual ANP ANP { get; set; }
        public virtual ICollection<ANP_Planning_Machines> ANP_Planning_Machines { get; set; }
    }
}
