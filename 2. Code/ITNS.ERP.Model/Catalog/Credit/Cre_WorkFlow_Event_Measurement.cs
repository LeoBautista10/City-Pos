using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Catalog.Credit
{
    public class Cre_WorkFlow_Event_Measurement : CommonTableTrackingWithId
    {
        public int Cre_CreWorkFlowTypeEventId_FK { get; set; }
        public virtual Cre_WorkFlow_TypeEvent Cre_WorkFlow_TypeEvent { get; set; }

        public int Cre_WorkFlowMeasurementId_FK { get; set; }
        public virtual Cre_WorkFlow_Measurement Cre_WorkFlow_Measurement { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }
    }
}
