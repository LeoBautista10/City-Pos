using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class AppoimentStatus : CommonTableTrackingWithId
    {
        public AppoimentStatus()
        {
            this.Appoiment = new HashSet<Appoiment>();
        }
        public string Name { get; set; }
        public virtual ICollection<Appoiment> Appoiment { get; set; }
    }
}
