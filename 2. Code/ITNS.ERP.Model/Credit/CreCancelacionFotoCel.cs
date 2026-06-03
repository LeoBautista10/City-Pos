using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CreCancelacionFotoCel : CommonTableTrackingWithId
    {
        public string Foto { get; set; }

        public int CancelacionCreditoId_FK { get; set; }
        public virtual CreCancelacionCredito CancelacionCredito { get; set; }
    }

}
