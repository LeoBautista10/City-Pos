using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class SAT_TaxRegime:CommonTableTrackingWithId
    {
        public SAT_TaxRegime()
        {
            this.Customer = new HashSet<Customer>();
            this.Sale_InvoiceTo = new HashSet<Sale_InvoiceTo>();
            this.Provider = new HashSet<Provider>();
            this.Company = new HashSet<Company>();
        }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }

        public virtual ICollection<Company> Company { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<Provider> Provider { get; set; }
        public virtual ICollection<Sale_InvoiceTo> Sale_InvoiceTo { get; set; }
    }
}
