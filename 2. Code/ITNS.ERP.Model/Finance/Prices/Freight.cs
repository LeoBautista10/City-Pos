using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class Freight : CommonTableTrackingWithId
    {
        public Freight() { }
        public int OCityId_FK { get; set; }
        public int DCityId_FK { get; set; }
        public decimal Payment { get; set; }
        public bool Outbound { get; set; }

        public virtual City Origen { get; set; }
        public virtual City Destination { get; set; }

    }
}
