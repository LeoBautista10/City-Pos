using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class CKCard_ResponsePayRecurringCustomerVM
    {
        public string id { get; set; }
        public CKCard_ResponsePayRecurringPaymentSourcesVM payment_sources { get; set; }

    }
    public class CKCard_ResponsePayRecurringPaymentSourcesVM
    {
        public List<CKCard_ResponsePayRecurringCustomerDatumVM> data { get; set; }
    }
    public class CKCard_ResponsePayRecurringCustomerDatumVM
    {
        public string id { get; set; }
        public string type { get; set; }
        public string reference { get; set; }
        public string barcode { get; set; }
        public string barcode_url { get; set; }
        public string expires_at { get; set; }
        public string parent_id { get; set; }
        public List<CKCard_ResponsePayRecurringCustomerAgreementVM> agreements { get; set; }
    }
    public class CKCard_ResponsePayRecurringCustomerAgreementVM
    {
        public string provider { get; set; }
        public string agreement { get; set; }
    }
}
