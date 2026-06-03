namespace ITNS.ERP.Model
{
    public class PPInvoiceCN
    {
        public PPInvoiceCN()
        { }

        public int PP_CN_InvoiceId_FK { get; set; }
        public int PP_InvoiceId_FK { get; set; }
        public decimal Amount { get; set; } 


        public virtual PPInvoice CN_PPInvoice { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
    }
}
