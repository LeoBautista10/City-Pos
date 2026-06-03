using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class SAT_UseCFDI : CommonTableTrackingWithId
    {
        public SAT_UseCFDI()
        {
            this.Customer = new HashSet<Customer>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.Sale_InvoiceTo = new HashSet<Sale_InvoiceTo>();
        }

        public string Code { get; set; }
        public string Description { get; set; }
        public bool Fisica { get; set; }
        public bool Moral { get; set; }
        public bool Active { get; set; }


        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<Sale_InvoiceTo> Sale_InvoiceTo { get; set; }
    }
}
