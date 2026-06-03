using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreArticulo_Candado
    {
        public int ArticuloId { get; set; }
        public int CandadoId { get; set; }

        public virtual CreArticulo Articulo { get; set; }
        public virtual CreCandado Candado { get; set; }

    }

}
