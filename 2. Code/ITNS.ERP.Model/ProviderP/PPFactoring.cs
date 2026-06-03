namespace ITNS.ERP.Model
{
    public class PPFactoring
    { 
        public PPFactoring()
        { }

        public int CFDI_InvoiceId_FK { get; set; }
        public int PP_InvoiceId_FK { get; set; }
        public decimal Amount { get; set; }

        public virtual CFDI_Invoice CFDI_Invoice { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
    }
}
