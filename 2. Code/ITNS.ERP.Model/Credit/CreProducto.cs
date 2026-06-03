using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreProducto : CommonTableTrackingWithId
    {
        public CreProducto() {
            this.Comisiones = new HashSet<CreProdComisiones>();
            this.Plazos = new HashSet<CreProdPlazos>();
            this.RangoBuro = new HashSet<CreRangoBuro>();
            this.Creditos = new HashSet<CreCredito>();
            this.SolicitudesCredito = new HashSet<CreSolicitud>();
        }

        public TipoCredito TipoCredito { get; set; }
        public string NombreProducto { get; set; }
        public string DescripcionProducto { get; set; }
        public decimal MontoMaximoCredito { get; set; }
        public decimal Enganche { get; set; }
        public decimal InteresOrdinarioAnual { get; set; }
        public int DiasGracia { get; set; }
        public int DiasFraude { get; set; }
        public decimal ReactivacionLinea { get; set; }
        public bool Activo { get; set; }
        public int? DiasCancelacion { get; set; }
        public int? DiasAceptacionSwap { get; set; }
        public int? DiasDevolucion { get; set; }
        public decimal? MaxMontoPago { get; set; }
        public OrigenCredito? Origen { get; set; }
        public int CompanyId_FK { get; set; }
        public virtual Company Company { get; set; }


        public virtual ICollection<CreProdComisiones> Comisiones { get; set; }
        public virtual ICollection<CreProdPlazos> Plazos { get; set; }
        public virtual ICollection<CreRangoBuro> RangoBuro { get; set; }
        public virtual ICollection<CreCredito> Creditos { get; set; }
        public virtual ICollection<CreSolicitud> SolicitudesCredito { get; set; }
    }

}
