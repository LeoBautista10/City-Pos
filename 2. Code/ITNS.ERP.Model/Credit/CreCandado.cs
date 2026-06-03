using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreCandado : CommonTableTrackingWithId
    {

        public CreCandado()
        {
            this.Dispositivos = new HashSet<CreDispositivo>();
            this.Articulos = new HashSet<CreArticulo>();
        }

        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public TipoCel SistemaOperativo { get; set; }
        public bool QR { get; set; }
        public string QRImagen { get; set; }
        public bool Activo { get; set; }
        public bool API { get; set; }

        public VinculacionCandado? Vinculacion { get; set; }


        public virtual ICollection<CreDispositivo> Dispositivos { get; set; }
        public virtual ICollection<CreArticulo_Candado> CreArticulo_Candado { get; set; }
        public virtual ICollection<CreArticulo> Articulos { get; set; }

    }

}
