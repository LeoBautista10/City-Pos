using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit.apis.CirculoCredito
{
    public class Cre_Cat_CirculoCreditoTipoAsentamiento :CommonCatCirculoCredito
    {
        public virtual ICollection<Cre_CirculoCreditoDomicilios> CC_Domicilios { get; set; }
        public Cre_Cat_CirculoCreditoTipoAsentamiento() { }

    }
}
