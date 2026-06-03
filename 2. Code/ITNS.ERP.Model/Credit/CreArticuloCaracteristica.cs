using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreArticuloCaracteristica : CommonTableTrackingWithId
    {
        public int ArticuloId_FK { get; set; }
        public int TipoProductoCaracteristicaId_FK { get; set; }
        public string Valor { get; set; }
    }
}
