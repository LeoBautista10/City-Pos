using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreComprobantes : CommonTableTrackingWithId
    {
        public CreComprobantes()
        {
            this.ComprobantesRelacionados = new HashSet<CreComprobantesRelacionados>();
        }

        public TipoComprobante Tipo { get; set; }
        public string ImagePath { get; set; }
        public DateTime Vigencia { get; set; }
        public DateTime? FechaEmision { get; set; }
        public bool Activo { get; set; }

        public int ClienteId_FK { get; set; }
        public virtual CreCliente Cliente { get; set; }

        public virtual ICollection<CreComprobantesRelacionados> ComprobantesRelacionados { get; set; }


    }

}
