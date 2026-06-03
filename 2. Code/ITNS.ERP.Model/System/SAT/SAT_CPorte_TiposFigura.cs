using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SAT_CPorte_TiposFigura:CommonTableTrackingWithId
    {
        public SAT_CPorte_TiposFigura()
        {
            this.TiposFigura = new HashSet<TiposFigura>();
        }

        public string Code { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<TiposFigura> TiposFigura { get; set; }
    }
}
