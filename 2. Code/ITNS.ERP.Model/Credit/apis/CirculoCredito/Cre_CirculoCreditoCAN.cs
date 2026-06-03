using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_CirculoCreditoCAN : CommonTableTrackingWithId
    {
        public IdentificadorCAN? IdentificadorCAN { get; set; }
        public int? PrelacionOrigen { get; set; }
        public int? PrelacionActual { get; set; }
        public DateTime? FechaAperturaCAN { get; set; }
        public DateTime? FechaCancelacionCAN { get; set; }
        public HistoricoCAN? HistoricoCAN { get; set; }
        public DateTime? FechaMACAN { get; set; }

        public virtual ICollection<Cre_CirculoCreditoCreditos> CC_Creditos { get; set; }

        public Cre_CirculoCreditoCAN() { }

    }
}
