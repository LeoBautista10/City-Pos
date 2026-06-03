using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Catalog.Credit
{
    public class Cre_WorkFlow_Measurement :CommonTableTrackingWithId
    {
        public Cre_WorkFlow_Measurement()
        {
            this.Cre_WorkFlowEventMeasurement = new HashSet<Cre_WorkFlow_Event_Measurement>();
        }
        public int Cre_CreWorkFlowTypeId_FK { get; set; }
        public virtual Cre_WorkFlow_Type Cre_WorkFlowType { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime? FechaFin { get; set; }

        public virtual ICollection<Cre_WorkFlow_Event_Measurement> Cre_WorkFlowEventMeasurement { get; set; }

    }
}
