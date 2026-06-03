using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Incoterm : CommonTableTrackingWithId
    { 
        public Incoterm()
        {
            this.Sale = new HashSet<Sale>();
            this.Customer = new HashSet<Customer>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
        }


        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Active { get; set; }
        public bool ShipTo { get; set; }

         
        public virtual ICollection<Sale> Sale { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
    }
}
