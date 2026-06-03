using ITNS.ERP.Model.Credit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreCatMotivoVentaCancelada : CommonTableTrackingWithId
    {
        public CreCatMotivoVentaCancelada()
        {
            this.VentasCanceladas = new HashSet<Cre_VentaCancelada>();
        }

        public string Code{ get; set; }
        public string CausaCancelacion { get; set; }

        public virtual ICollection<Cre_VentaCancelada> VentasCanceladas { get; set; }

    }
}
