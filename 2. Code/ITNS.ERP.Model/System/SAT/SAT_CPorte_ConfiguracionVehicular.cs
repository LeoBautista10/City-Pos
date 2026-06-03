using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SAT_CPorte_ConfiguracionVehicular:CommonTableTrackingWithId
    {
        public SAT_CPorte_ConfiguracionVehicular()
        {
            this.IdentificacionVehicular = new HashSet<IdentificacionVehicular>();
        }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string NumeroEjes { get; set; }
        public string NumeroLlantas { get; set; }
        public bool Active { get; set; }
        public virtual ICollection<IdentificacionVehicular> IdentificacionVehicular { get; set; }
    }
}
