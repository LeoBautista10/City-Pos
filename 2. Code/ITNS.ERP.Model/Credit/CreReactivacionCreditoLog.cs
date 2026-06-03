using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreReactivacionCreditoLog : CommonTableTrackingWithId
    {
        public DateTime? FechaUltimoPago { get; set; }
        public DateTime FechaSiguente { get; set; }
        public decimal MontoTotalCapital { get; set; }
        public decimal MontoTotalInteres { get; set; }
        public decimal MontoTotalPagado { get; set; }
        public int? Cre_CreditoId_FK { get; set; }
        public virtual CreCredito Cre_Credito { get; set; }

    }
}
