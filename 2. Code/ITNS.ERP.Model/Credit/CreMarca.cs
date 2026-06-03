using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreMarca : CommonTableTrackingWithId
    {
        public CreMarca()
        {
            this.Articulos = new HashSet<CreArticulo>();
        }

        public string Nombre { get; set; }
        public bool Activo { get; set; }
        public virtual ICollection<CreArticulo> Articulos { get; set; }
    }

}
