using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SAT_PaymentMethod : CommonTableTrackingWithId
    {
        public SAT_PaymentMethod()
        {
            this.Customer = new HashSet<Customer>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.Sale_InvoiceTo = new HashSet<Sale_InvoiceTo>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public bool Active { get; set; }


        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<Sale_InvoiceTo> Sale_InvoiceTo { get; set; }
    }
}
