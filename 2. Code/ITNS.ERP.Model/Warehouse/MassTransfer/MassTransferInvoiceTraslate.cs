using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
  public  class MassTransferInvoiceTraslate:CommonTableTracking
    {
        public int MassTransferId_FK { get; set; }
        public int Cfdi_InvoiceId_FK { get; set; }

        public virtual MassTransfer MassTransfer { get; set; }
        public virtual CFDI_Invoice CFDI_Invoice { get; set; }
    }
}
