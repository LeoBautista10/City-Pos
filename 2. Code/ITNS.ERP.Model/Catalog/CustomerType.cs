using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model.Catalog
{
    public class CustomerType : CommonCat
    {
        public CustomerType()
        {
            this.Customer = new HashSet<Customer>();
        }

        public virtual ICollection<Customer> Customer { get; set; }
    }
}
