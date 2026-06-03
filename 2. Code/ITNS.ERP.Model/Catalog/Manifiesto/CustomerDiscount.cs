using ITNS.ERP.Model.System.enums.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class CustomerDiscount:CommonTableTrackingWithId
    {
        public CustomerDiscount()
        {
            this.CustomerDiscountItems = new HashSet<CustomerDiscountItems>();
        }
        public string Name { get; set; }
        public int Cat_CustomerId_FK { get; set; }
        public bool Active { get; set; }
        public PlaceShipto ApplyTo { get; set; }

        public virtual ICollection<CustomerDiscountItems> CustomerDiscountItems { get; set; }
        public virtual Customer Customer { get; set; }
    }
}
