using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SAT_CPorte_regimenAduanero:CommonTableTrackingWithId
    {

        public SAT_CPorte_regimenAduanero()
        {
            this.CFDI_InvoiceTransferInformation = new HashSet<CFDI_InvoiceTransferInformation>();
        }
        public string Code { get; set; }
        public string Description { get; set; }
        public bool Import { get; set; }
        public bool Export { get; set; }
        public DateTime InitDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<CFDI_InvoiceTransferInformation> CFDI_InvoiceTransferInformation { get; set; }
    }
}
