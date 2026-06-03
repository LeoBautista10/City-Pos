using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
     public class CrePagos : CommonTableTrackingWithId
    {

        public CrePagos()
        {
            this.PagosAmortizacion = new HashSet<CrePagoAmortizacion>();
        }

        public DateTime FechaPago { get; set; }
        public decimal MontoPago { get; set; }
        public CanalPago CanalPago { get; set; }

        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }

        public virtual ICollection<CrePagoAmortizacion> PagosAmortizacion { get; set; }

    }

}
