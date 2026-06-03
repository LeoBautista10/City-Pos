using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model
{
   public class SA_POSPaymentsMethod:CommonTableTrackingWithId
    {

        public int SA_POSId_FK { get; set; }
        public int Cat_RetailPaymentMethodId_FK { get; set; }
        public int Cat_CurrencyId_FK { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Amount { get; set; }
        public decimal AmountMXN { get; set; }
        public string Reference { get; set; }
        public string Voucher { get; set; }
        public string FolioINE { get; set; }
        public int? Cat_TPVId_FK { get; set; }
        public int?  Return_SA_POSId_FK { get;set; }
        public int? SA_CouponId_FK { get; set; }
        public bool ItsClubPago { get; set; }


        public virtual SA_POS SA_POS { get; set; }
        public virtual SA_POS Return_SA_POs { get; set; }
        public virtual RetailPaymentMethod RetailPaymentMethod { get; set; }
        public virtual CompanyDevices CompanyDevices { get; set; }
        public virtual Currency Currency { get; set; }
        public virtual Coupons Coupons { get; set; }
        public virtual SA_POSPaymentsMethodExtraInfo SA_POSPaymentsMethodExtraInfo { get; set; }
    }
}
