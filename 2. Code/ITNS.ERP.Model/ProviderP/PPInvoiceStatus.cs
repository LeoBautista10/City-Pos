using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PPInvoiceStatus 
    {
        public PPInvoiceStatus()
        {
            this.PPInvoice = new HashSet<PPInvoice>();
            this.PPInvoiceHistorical = new HashSet<PPInvoiceHistorical>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.CFDI_Manual = new HashSet<CFDI_Manual>();
        }

        public int Id { get; set; }
        public string Name { get; set; } 
        public int Created_User { get; set; }
        public DateTime Created_Date { get; set; }

        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        public virtual ICollection<PPInvoice> PPAdvance { get; set; }
        public virtual ICollection<PPInvoiceHistorical> PPInvoiceHistorical { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<CFDI_Manual> CFDI_Manual { get; set; }
    }
}