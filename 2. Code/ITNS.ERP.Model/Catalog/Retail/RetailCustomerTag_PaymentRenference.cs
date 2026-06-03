using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class RetailCustomerTag_PaymentRenference:CommonTableTrackingWithId
    {
        public RetailCustomerTag_PaymentRenference()
        {
            this.SA_POSMonthlyPayment = new HashSet<SA_POSMonthlyPayment>();
        }
        public int RetailCustomerTagsId_FK { get; set; }
        public string PaymentReference { get; set; }
        public DateTime PaymentExpiration { get; set; }
        public decimal Amount { get; set; }

        public virtual RetailCustomerTags RetailCustomerTags { get; set; }
       public virtual ICollection<SA_POSMonthlyPayment> SA_POSMonthlyPayment { get; set; }

    }
}
