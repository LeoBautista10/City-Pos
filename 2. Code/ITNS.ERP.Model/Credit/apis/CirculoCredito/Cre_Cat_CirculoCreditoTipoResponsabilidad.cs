using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_Cat_CirculoCreditoTipoResponsabilidad : CommonCatCirculoCredito
    {
        public virtual ICollection<Cre_CirculoCreditoConsulta> CC_Consulta { get; set; }
        public virtual ICollection<Cre_CirculoCreditoCreditos> CC_Creditos { get; set; }

        public Cre_Cat_CirculoCreditoTipoResponsabilidad() { }

    }
}
