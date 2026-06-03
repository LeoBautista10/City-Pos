using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreLesPagoCarga : CommonTableTrackingWithId
    {
        public CreLesPagoCarga()
        {
            this.Detalle = new HashSet<CreLesPagoCargaDetalle>();
        }

        public LesPagoTipoOperacion TipoOperacion { get; set; }
        public LesPagoEstatus Estatus { get; set; }
        public int RegistrosTotales { get; set; }
        public bool Activo { get; set; }

        public virtual ICollection<CreLesPagoCargaDetalle> Detalle { get; set; }


    }

}
