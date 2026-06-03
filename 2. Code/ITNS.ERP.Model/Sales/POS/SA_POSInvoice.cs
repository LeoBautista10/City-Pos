using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POSInvoice : CommonTableTracking
    {
        public int SA_POSId_FK { get; set; }
        public int InvoiceId_FK { get; set; }
        public virtual CFDI_Invoice CFDI_Invoice { get; set; }
        public virtual SA_POS SA_POS { get; set; }
    }
}
