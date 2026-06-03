using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PPTaxs : CommonTableTrackingWithId
    {
        public PPTaxs()
        { }

        public int PP_InvoiceId_FK { get; set; }
        public bool Retention { get; set; }
        public bool IVA { get; set; }
        public decimal Tasa { get; set; }
        public decimal Total { get; set; } 
        public string TaxCodeSAT { get; set; }

        public virtual PPInvoice PPInvoice { get; set; }
    }
}
