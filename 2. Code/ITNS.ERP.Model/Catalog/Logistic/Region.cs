using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Region : CommonCat
    {

        public Region()
        {
            this.IdentificacionVehicular = new HashSet<IdentificacionVehicular>();
            this.Warehouse = new HashSet<Warehouse>();
            this.Customer = new HashSet<Customer>();
        }
        public virtual Company Company { get; set; }
        public virtual ICollection<IdentificacionVehicular> IdentificacionVehicular { get; set; }
        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
    }
}
