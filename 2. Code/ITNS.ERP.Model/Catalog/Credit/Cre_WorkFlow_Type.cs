using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Catalog.Credit
{
    public class Cre_WorkFlow_Type : CommonCat
    {
        public Cre_WorkFlow_Type()
        {
            this.Cre_WorkFlowTypeEvent = new HashSet<Cre_WorkFlow_TypeEvent>();
            this.Cre_WorkFlowMeasurement = new HashSet<Cre_WorkFlow_Measurement>();

        }
        public virtual Company Company { get; set; }

        public virtual ICollection<Cre_WorkFlow_TypeEvent> Cre_WorkFlowTypeEvent{ get; set; }
        public virtual ICollection<Cre_WorkFlow_Measurement> Cre_WorkFlowMeasurement { get; set; }

    }
}
