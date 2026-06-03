using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
  public  class Sale_ManifiestoDiscountItems:CommonTableTrackingWithId
    {
    
        public int SA_ManifiestoDiscountId_FK { get; set; }
        public int Cat_DiscountId_FK { get; set; }
        public bool Percentage { get; set; }
        public decimal Value { get; set; }

        public virtual Sale_ManifiestoDiscount Sale_ManifiestoDiscount { get; set; }
        public virtual Discounts Discounts { get; set; }
    }
}
