using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ITNS.ERP.Model
{
    public class KPIS_Parameters: CommonTableTrackingWithId
    {
        public KPIS_Parameters()
        {
            this.KPIS_ParametersItems = new HashSet<KPIS_ParametersItems>();
        }
        
        public int Cat_CompanyId_FK { get; set; }
        public int Year { get; set; }
        public int Cat_IndicatorId_FK { get; set; }
        public bool Closed { get; set; }
        public virtual ICollection<KPIS_ParametersItems> KPIS_ParametersItems { get; set; }
        public virtual Indicators Indicators { get; set; } 
        public virtual Company Company { get; set; }
        //public virtual KPIS_Areas  KPIS_Areas { get; set; }
    }
}
