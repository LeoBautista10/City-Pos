using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class KPIS_ParametersItems:CommonTableTrackingWithId
    {

        public KPIS_ParametersItems()
        {

        }

        public int KPIS_ParametersId_FK { get; set; }
        public int Month { get; set; }
        public decimal? Value { get; set; }
        public bool ParameterOrValue { get; set; } //True=Paramter False=value
        public decimal? PercentageComplete { get; set; }
        public int? Color { get; set; }  //1=verde,2=amarillo,3=rojo
        public bool Closed { get; set; }
        public decimal? FinalBalance_CXC { get; set; }
        public decimal? FinalBalance_CXP { get; set; }

        public KPIS_Parameters KPIS_Parameters { get; set; }
    }
}
