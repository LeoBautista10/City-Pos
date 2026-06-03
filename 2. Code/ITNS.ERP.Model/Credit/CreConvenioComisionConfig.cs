using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreConvenioComisionConfig : CommonTableTrackingWithId
    {
        public int Cre_ConvenioId_FK { get; set; }
        public virtual Cre_Convenio Cre_Convenio { get; set; }

        public int? Cre_SocioId_FK { get; set; }
        public virtual Cre_Socio Cre_Socio { get; set; }

        public TipoOperacionConvenioComisiones TipoOperacion { get; set; }
        public TipoEventoConvenioComisiones TipoEvento { get; set; }
        public string Descripcion { get; set; }
        public TipoMontoConvenioComisiones TipoMonto { get; set; }
        public decimal Monto { get; set; }
        public bool Activo { get; set; }
    }
}
