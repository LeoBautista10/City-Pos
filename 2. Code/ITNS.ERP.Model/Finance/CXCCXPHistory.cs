using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class CXCCXPHistory : CommonTableTrackingWithId
    {
        public CXCCXPHistory() { }

        public decimal ToPaid { get; set; }
        public decimal ExchangeRate { get; set; }

        public int CurrencyId_FK { get; set; }
        public int? CFDI_InvoiceId_FK { get; set; }
        public int? PP_InvoceId_FK { get; set; }  

        public virtual Currency Currency { get; set; }
        public virtual CFDI_Invoice CFDI_Invoice { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
    }
}
