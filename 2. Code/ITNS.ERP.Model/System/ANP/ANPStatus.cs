using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANPStatus : CommonTableTrackingWithId
    {
        public ANPStatus()
        {
            this.ANP = new HashSet<ANP>();
            this.ANP_LOG = new HashSet<ANP_LOG>();
        }
        public string Name { get; set; }
        public virtual ICollection<ANP> ANP { get; set; }
        public virtual ICollection<ANP_LOG> ANP_LOG { get; set; }

    }
}
