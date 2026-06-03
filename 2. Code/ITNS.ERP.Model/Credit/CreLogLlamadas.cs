using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreLogLlamadas : CommonTableTrackingWithId
    {
        public string PersonaContactada { get; set; }
        public string Comentarios { get; set; }
        public DateTime? CompromisoPago { get; set; }

        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }

    }

}
