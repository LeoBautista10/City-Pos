using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.OXXOPay
{
    public class ResponseOXXOPayRecurringCustomerVM
    {
        public string id { get; set; }
        public ResponseOXXOPayRecurringCustomerPaymentSourcesVM payment_sources { get; set; }


        public class ResponseOXXOPayRecurringCustomerPaymentSourcesVM
        {

            public List<ResponseOXXOPayRecurringCustomerDatumVM> data { get; set; }
        }
        public class ResponseOXXOPayRecurringCustomerDatumVM
        {
            public string id { get; set; }
            public string @object { get; set; }
            public string provider { get; set; }
            public string type { get; set; }
            public string reference { get; set; }
            public string barcode { get; set; }
            public string barcode_url { get; set; }
            public int expires_at { get; set; }
            public int created_at { get; set; }
            public string parent_id { get; set; }
        }
    }
}
