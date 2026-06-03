using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreMovimientosCapitalConvenio : CommonTableTrackingWithId
    {
        public int Cre_ConvenioId_FK { get; set; }
        public virtual Cre_Convenio Cre_Convenio { get; set; }
        public TipoMovimientoConvenio TipoMovimiento { get; set; }
        public OrigenMovimientoConvenio OrigenMovimiento { get; set; }
        public decimal Monto { get; set; }

        public int? Cre_CreditoId_FK { get; set; }
        public virtual CreCredito CreCredito { get; set; }
    }
}
