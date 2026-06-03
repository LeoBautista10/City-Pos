using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class AutoTransporte:CommonTableTrackingWithId

    {
        public AutoTransporte()
        {
            this.CFDI_InvoiceTransferInformation = new HashSet<CFDI_InvoiceTransferInformation>();

        }

        public int Cat_CompanyId_FK { get; set; }
        public int Sys_SAT_CPorte_TipoPermisoId_FK { get; set; }
        public string NumPermiso { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public virtual Company Company { get; set; }
        public virtual SAT_CPorte_TipoPermiso SAT_CPorte_TipoPermiso { get; set; }

        public virtual ICollection<CFDI_InvoiceTransferInformation> CFDI_InvoiceTransferInformation { get; set; }
    }
}
