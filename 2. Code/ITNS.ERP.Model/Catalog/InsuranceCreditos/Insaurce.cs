using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Insaurce : CommonTableTrackingWithId
    {
        public Insaurce() { }
        public int Cat_CompanyId_FK { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal RangePrice1 { get; set; }
        public decimal RangePrice2 { get; set; }
        public decimal PayYear { get; set; }
        public decimal PayMonth { get; set; }
        public decimal PayWeek { get; set; }
        public bool Active { get; set; }
        public virtual Company Company { get; set; }
    }
}
