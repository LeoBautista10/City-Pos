using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class RetailCustomerTags:CommonTableTrackingWithId
    {
        public RetailCustomerTags()
        {
            this.RetailCustomerTag_PaymentRenference = new HashSet<RetailCustomerTag_PaymentRenference>();
            this.SA_POSMonthlyPayment = new HashSet<SA_POSMonthlyPayment>();

        }

        public int Cat_CustomerId_FK { get; set; }
        public int? SA_POSId_FK { get; set; }
        public string Tag { get; set; }
        public bool IsTelcel { get; set; } ///PayJoy=False , Telcel=True
        public virtual Customer Customer { get; set; }
        public virtual SA_POS SA_POS { get; set; }

        public virtual ICollection<RetailCustomerTag_PaymentRenference> RetailCustomerTag_PaymentRenference { get; set; }
        public virtual ICollection<SA_POSMonthlyPayment> SA_POSMonthlyPayment { get; set; }

    }
}
