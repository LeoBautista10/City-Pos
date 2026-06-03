using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreTipoProductoCaracteristica : CommonTableTrackingWithId
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int TipoProductoId_FK { get; set; }
    }
}
