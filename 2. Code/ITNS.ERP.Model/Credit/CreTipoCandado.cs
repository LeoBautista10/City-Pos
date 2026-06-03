using ITNS.ERP.Model.System.enums.Creditos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.Credit
{
    public class CreTipoCandado : CommonTableTrackingWithId
    {
        public CreTipoCandado()
        {
            this.CreCandadoActivo = new HashSet<CreCandadoActivo>();
        }
        public string Nombre { get; set; }
        public CreTipoCandadoSistemaOperativo SistemaOperativo { get; set; }
        public string QR { get; set; }
        public bool Active { get; set; }
        public virtual ICollection<CreCandadoActivo> CreCandadoActivo { get; set; }
    }
}
