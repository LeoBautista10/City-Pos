using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SAT_CPorte_DocAduaneros: CommonTableTrackingWithId
    {
        public SAT_CPorte_DocAduaneros()
        {
            this.CFDI_InvoiceTransferInformation_GoodsPedimentos = new HashSet<CFDI_InvoiceTransferInformation_GoodsPedimentos>();
        }
        public string Code { get; set; }
        public string Description { get; set; }
        public DateTime InitDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<CFDI_InvoiceTransferInformation_GoodsPedimentos> CFDI_InvoiceTransferInformation_GoodsPedimentos { get; set; }
    }
}
