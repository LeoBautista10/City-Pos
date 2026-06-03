using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_Cat_CirculoCreditoEstadoCivil :CommonCatCirculoCredito
    {
        public virtual ICollection<CreCirculoCreditoPersona> CC_Persona { get; set; }

        public Cre_Cat_CirculoCreditoEstadoCivil() { }

    }
}
