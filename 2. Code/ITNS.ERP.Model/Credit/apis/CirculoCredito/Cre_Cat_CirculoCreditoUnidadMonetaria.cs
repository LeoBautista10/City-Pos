using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_Cat_CirculoCreditoUnidadMonetaria :CommonTableTrackingWithId
    {
        public string Valor { get; set; }
        public string Moneda { get; set; }

        public virtual ICollection<Cre_CirculoCreditoConsulta> CC_Consulta { get; set; }
        public virtual ICollection<Cre_CirculoCreditoCreditos> CC_Creditos { get; set; }
        public virtual ICollection<Cre_CirculoCreditoEmpleos> CC_Empleo { get; set; }

        public Cre_Cat_CirculoCreditoUnidadMonetaria() { }

    }
}
