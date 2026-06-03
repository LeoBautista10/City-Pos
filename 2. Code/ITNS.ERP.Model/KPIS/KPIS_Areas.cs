using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class KPIS_Areas:CommonTableTrackingWithId
    {

        public KPIS_Areas()
        {
            //this.KPIS_Parameters = new HashSet<KPIS_Parameters>();
            this.Indicators = new HashSet<Indicators>();
        }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<Indicators> Indicators { get; set; }

        //public virtual ICollection<KPIS_Parameters> KPIS_Parameters { get; set; }
    }

}

