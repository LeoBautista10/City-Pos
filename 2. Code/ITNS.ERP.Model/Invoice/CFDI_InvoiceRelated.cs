using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class CFDI_InvoiceInvoicesRelated : CommonTableTrackingWithId
    {
        public CFDI_InvoiceInvoicesRelated()
        {
        } 
        public int InvoiceId_OR_FK { get; set; }//FK Invoice Related
        public int InvoiceId_AP_FK { get; set; } //FK CurrentInvoice
        public int Sys_SAT_TypeRelationId_FK { get; set; }
         
        public CFDI_Invoice Invoice_OR { get; set; }
        public CFDI_Invoice Invoice_AP { get; set; }
        public SAT_TypeRelation SAT_TypeRelation { get; set; }
    }
}
