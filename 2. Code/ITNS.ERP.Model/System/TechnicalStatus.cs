using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class TechnicalStatus : CommonTableTrackingWithId
    {
        public TechnicalStatus() 
        { 
            this.AssignedTechnicians = new HashSet<AssignedTechnicians>();
        }
        public string Name { get; set; }
        public virtual ICollection<AssignedTechnicians> AssignedTechnicians { get; set; }
    }
}
