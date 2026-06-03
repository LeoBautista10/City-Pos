namespace ITNS.ERP.Model
{
    public class PPInvoiceOC
    {
        public PPInvoiceOC()
        { }

        public int PP_CN_InvoiceId_FK { get; set; }
        public int PO_PurchaseOrderId_FK { get; set; }
        public decimal Amount { get; set; }
        public decimal Expense_Amount { get; set; }

        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual PPInvoice PPInvoice { get; set; }
    }
}
