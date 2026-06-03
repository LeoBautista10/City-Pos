using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ConektaResponsePaymentCardVM
    {
        public bool livemode { get; set; }
        public int amount { get; set; }
        public string currency { get; set; }
        public string payment_status { get; set; }
        public string id { get; set; }
        public int created_at { get; set; }
        public int updated_at { get; set; }
        public ResponsePaymentCardChargesVM charges { get; set; }
    }
    public class ResponsePaymentCardChargesVM
    {
        public List<ResponsePaymentCardDataVM> data { get; set; }
    }
    public class ResponsePaymentCardDataVM
    {
        public ResponsePaymentCardPaymentMethodVM payment_method { get; set; }
        public string status { get; set; }
        public int paid_at { get; set; }
        public int fee { get; set; }
        public string customer_id { get; set; }
        public string order_id { get; set; }
    }
    public class ResponsePaymentCardPaymentMethodVM
    {
        public string name { get; set; }
        public string exp_month { get; set; }
        public string exp_year { get; set; }
        public string auth_code { get; set; }
        public string @object { get; set; }
        public string type { get; set; }
        public string last4 { get; set; }
        public string brand { get; set; }
        public string issuer { get; set; }
        public string account_type { get; set; }
        public string country { get; set; }
        public List<object> fraud_indicators { get; set; }
        public string antifraud_flag { get; set; }
        public bool three_ds_flow_required { get; set; }
    }
}
