using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class POS_RecargasRegion : CommonTableTrackingWithId
    {
        public POS_RecargasRegion() { }
        public string Code { get; set; }
        public string Value { get; set; }
        public bool Active { get; set; }
        public virtual User User { get; set; }
    }
}
