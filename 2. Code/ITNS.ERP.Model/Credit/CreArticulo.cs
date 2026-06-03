using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreArticulo : CommonTableTrackingWithId
    {
        public CreArticulo()
        {
            this.Article = new HashSet<Article>();
            this.ArticuloPrecio = new HashSet<CreArticuloPrecio>();

        }
        public string Codigo { get; set; }
        public string Modelo { get; set; }
        public bool Activo { get; set; }
        public TipoCel? SistemaOperativo { get; set; }
        public decimal? PrecioMinimo { get; set; }
        public decimal? PrecioMaximo { get; set; }
        public decimal? PrecioListaSugerido { get; set; }
        public bool RequiereCandado { get; set; }

        public decimal? PorcentajeEnganche { get; set; }

        public string Imagen { get; set; }

        public int MarcaId_FK { get; set; }
        public virtual CreMarca Marca { get; set; }

        public int? CandadoId_FK { get; set; }
        public virtual CreCandado CandadoAsignado { get; set; }

        public int? TipoProductoId_FK { get; set; }
        public virtual CreTipoProducto TipoProducto { get; set; }

        public int? ArticuloCandado_FK { get; set; }

        public virtual CreArticulo_Candado ArticuloCandado { get; set; }

        public int? CreProductoId_FK { get; set; }

        public virtual ICollection<Article> Article { get; set; }

        public virtual ICollection<CreArticuloPrecio> ArticuloPrecio { get; set; }



    }

}
