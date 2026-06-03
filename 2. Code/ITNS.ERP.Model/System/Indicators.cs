using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public  class Indicators:CommonCat
    {
        public Indicators()
        {
            this.KPIS_Parameters = new HashSet<KPIS_Parameters>();
        }
        public string UnitMeasurement { get; set; }
        public decimal GreenValue { get; set; }
        public decimal YellowValue { get; set; }
        public bool AscendingCalculation { get; set; }
        public int KPIS_AreasId_FK { get; set; }

        public virtual ICollection<KPIS_Parameters> KPIS_Parameters { get; set; }
        public virtual Company Company { get; set; }
        public virtual KPIS_Areas KPIS_Areas { get; set; }
    }
}
