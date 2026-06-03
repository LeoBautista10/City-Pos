namespace ITNS.ERP.Model
{
    public class PPInvoiceHistorical : CommonTableTrackingWithId
    {
        public PPInvoiceHistorical()
        { }

        public int PP_InvoiceId_FK { get; set; } 
        public int PP_InvoiceStatusID_FK { get; set; }
        public string Comments { get; set; }

        public virtual PPInvoice PPInvoice { get; set; }
        public virtual PPInvoiceStatus PPInvoiceStatus { get; set; }
        public virtual User User { get; set; }
    }
}
