using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreTipoProducto : CommonTableTrackingWithId
    {
        public CreTipoProducto()
        {
            this.Articulos = new HashSet<CreArticulo>();
        }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool Activo { get; set; }
        public virtual ICollection<CreArticulo> Articulos { get; set; }


    }

}
