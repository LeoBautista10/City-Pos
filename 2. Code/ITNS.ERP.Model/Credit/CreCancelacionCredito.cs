using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreCancelacionCredito : CommonTableTrackingWithId
    {
        public CreCancelacionCredito() {
            this.FoliosAutorizacion = new HashSet<CreFoliosAutorizacion>();
            this.CancelacionFotosCel = new HashSet<CreCancelacionFotoCel>();
        }

        public string INEFront { get; set; }
        public string INEBack{ get; set; }
        public string Selfie { get; set; }
        public string IMEI { get; set; }
        public string MotivoCancelacion { get; set; }
        public string ComentariosAprobador { get; set; }
        public string DatosAdicionales { get; set; }

        public int CreditoId_FK { get; set; }
        public virtual CreCredito Credito { get; set; }

        public virtual ICollection<CreFoliosAutorizacion> FoliosAutorizacion { get; set; }
        public virtual ICollection<CreCancelacionFotoCel> CancelacionFotosCel { get; set; }



    }

}
