using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SAT_TypeRelation : CommonTableTrackingWithId
    {
        public SAT_TypeRelation()
        {
            this.Customer = new HashSet<Customer>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.CFDI_InvoiceInvoicesRelated = new HashSet<CFDI_InvoiceInvoicesRelated>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }
         
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<CFDI_InvoiceInvoicesRelated> CFDI_InvoiceInvoicesRelated { get; set; }
    }
}
