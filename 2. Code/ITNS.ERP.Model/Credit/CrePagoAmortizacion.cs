using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
     public class CrePagoAmortizacion : CommonTableTrackingWithId
    {
        public DateTime FechaPago { get; set; }
        public decimal MontoPago { get; set; }
        public CanalPago CanalPago { get; set; }
        public PagoCobertura PagoCobertura { get; set; }

        public int AmortizacionId_FK { get; set; }
        public virtual CreAmortizacion Amortizacion { get; set; }

        public int PagoId_FK { get; set; }
        public virtual CrePagos Pago { get; set; }

    }

}
