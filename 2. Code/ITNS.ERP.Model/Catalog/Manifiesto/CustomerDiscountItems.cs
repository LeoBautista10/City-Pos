using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class CustomerDiscountItems : CommonTableTrackingWithId
    {
        public int Cat_CustomerDiscountId_FK { get; set; }
        public int Cat_DiscountId_FK { get; set; }
        public bool Percentage { get; set; }
        public decimal Value { get; set; }

        public virtual Discounts Discounts { get; set; }
        public virtual CustomerDiscount CustomerDiscount { get; set; }
    }
}
