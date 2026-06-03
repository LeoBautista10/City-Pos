using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public  class RetailTypeSalePaymentMethods: CommonTableTrackingWithId
    {
     
        public int RetailTypeSaleId_FK { get; set; }
        public int RetailPaymentMethodId_FK { get; set; }

        public virtual RetailTypeSale RetailTypeSale { get; set; }
        public virtual RetailPaymentMethod RetailPaymentMethod { get; set; }
    }
}
