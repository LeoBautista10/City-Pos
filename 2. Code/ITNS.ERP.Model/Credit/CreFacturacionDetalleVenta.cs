using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreFacturacionDetalleVenta : CommonTableTrackingWithId
    {
        public CreFacturacionDetalleVenta()
        {
        }

        public int Cantidad { get; set; }
        public string Descripcion { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal Importe { get; set; }
        public decimal IVA { get; set; }

        public int CreFacturacionSolicitudId_FK { get; set; }
        public virtual CreFacturacionSolicitud CreFacturacionSolicitud { get; set; }

        public int ArticleId_FK { get; set; }
        public virtual Article Article { get; set; }

    }
}
