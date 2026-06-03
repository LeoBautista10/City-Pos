using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.OXXOPay
{
    public class OXXOPayCreateRecurringCustomerVM : CustomInfoVM
    {
        public List<OXXOPayRecurringCustomerPaymentSourceVM> payment_sources { get; set; }
        public MetadataVM metadata { get; set; }
        public string custom_reference { get; set; }
    }
    public class OXXOPayRecurringCustomerPaymentSourceVM
    {
        public string type { get; set; }
        public long expires_at { get; set; }
    }
}
