using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SAT_CPorte_TipoMateria: CommonTableTrackingWithId
    {
        public SAT_CPorte_TipoMateria()
        {
            this.CFDI_InvoiceTransferInformation_Goods = new HashSet<CFDI_InvoiceTransferInformation_Goods>();
        }
        public string Code { get; set; }
        public string Description { get; set; }
        
        public DateTime InitDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<CFDI_InvoiceTransferInformation_Goods> CFDI_InvoiceTransferInformation_Goods { get; set; }
    }
}
