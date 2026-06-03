using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PaymentTerms : CommonCat
    {
        public PaymentTerms()
        {
            this.Provider = new HashSet<Provider>();
            this.Customer = new HashSet<Customer>();
            this.Sale = new HashSet<Sale>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
        }

        public int Days { get; set; }
        public virtual Company Company { get; set; }


        public virtual ICollection<Provider> Provider { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<Sale> Sale { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
    }
}
