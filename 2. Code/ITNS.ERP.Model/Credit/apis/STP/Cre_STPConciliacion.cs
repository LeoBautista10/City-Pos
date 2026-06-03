using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.STP
{
    public class Cre_STPConciliacion : CommonTableTrackingWithId
    {
        public string ClaveRastreo { get; set; }
        public DateTime FechaOperacion { get; set; }
        public decimal? MontoRecibidoTransaccion { get; set; }
        public decimal? MontoRecibidoConciliacionSTP { get; set; }
        public EstatusConciliacion EstatusConciliacion { get; set; }
        public int? CreditoId_FK { get; set; }
        public virtual CreCredito CreCredito { get; set; }

        public Cre_STPConciliacion() { }
    }
}
