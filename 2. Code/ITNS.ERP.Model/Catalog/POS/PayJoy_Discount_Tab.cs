using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
    public class PayJoy_Discount_Tab : CommonTableTrackingWithId
    {
        public PayJoy_Discount_Tab () { }
        public int Cat_CompanyId_FK { get; set; }
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public decimal PercentageDiscount { get; set; }
        public decimal Coupon { get; set; }
        public bool Active { get; set; }
        public virtual Company Company { get; set; }
    }
}
