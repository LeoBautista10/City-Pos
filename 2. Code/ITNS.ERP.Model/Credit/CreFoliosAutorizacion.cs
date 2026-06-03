using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreFoliosAutorizacion : CommonTableTrackingWithId
    {
        public TipoFolioAutorizacion Tipo { get; set; }
        public DateTime? FechaAprobacion { get; set; }
        public EstatusFolioAutorizacion EstatusAprobacion { get; set; }

        public int SolicitudId_FK { get; set; }
        public virtual CreCancelacionCredito CancelacionCredito { get; set; }

        public int SolicitanteId_FK { get; set; }
        public virtual User Solicitante{ get; set; }

        public int? AproboId_FK { get; set; }
        public virtual User Aprobo { get; set; }

        public virtual ICollection<CreReestructura> ReestructuraCreditos { get; set; }


        public CreFoliosAutorizacion()
        {
            this.ReestructuraCreditos = new HashSet<CreReestructura>();
        }


    }

}
