using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaEfectivo
{
    public class CKEfec_ResponsePayRecurringCustomerVM
    {
        public string id { get; set; }
        public CKEfec_ResponsePayRecurringPaymentSourcesVM payment_sources { get; set; }

    }
    public class CKEfec_ResponsePayRecurringPaymentSourcesVM
    {
        public List<CKEfec_ResponsePayRecurringCustomerDatumVM> data { get; set; }
    }
    public class CKEfec_ResponsePayRecurringCustomerDatumVM
    {
        public string id { get; set; }
        public string type { get; set; }
        public string reference { get; set; }
        public string barcode { get; set; }
        public string barcode_url { get; set; }
        public int expires_at { get; set; }
        public string parent_id { get; set; }
        public List<CKEfec_ResponsePayRecurringCustomerAgreementVM> agreements { get; set; }
    }
    public class CKEfec_ResponsePayRecurringCustomerAgreementVM
    {
        public string provider { get; set; }
        public string agreement { get; set; }
    }
}
