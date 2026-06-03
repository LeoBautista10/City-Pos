using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CFDI_InvoiceRelation : CommonTableTrackingWithId
    {
        public CFDI_InvoiceRelation()
        {
        }

        public int InvoiceId_NC { get; set; }
        public int? InvoiceId_OR { get; set; }
        public int? InvoiceId_AP { get; set; }
        public decimal Amount { get; set; } 

        public CFDI_Invoice Invoice_NC { get; set; }
        public CFDI_Invoice Invoice_OR { get; set; }
        public CFDI_Invoice Invoice_AP { get; set; }
    }
}
