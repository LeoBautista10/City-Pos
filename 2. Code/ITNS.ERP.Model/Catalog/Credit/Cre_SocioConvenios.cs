using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class Cre_SocioConvenios:CommonTableTrackingWithId
    {
        public int Cat_Cre_ConvenioId_FK { get; set; }
        public int Cat_Cre_SocioId_FK { get; set; }
       
        public virtual Cre_Convenio Cre_Convenio { get; set; }
        public virtual Cre_Socio Cre_Socio { get; set; }

    }
}
