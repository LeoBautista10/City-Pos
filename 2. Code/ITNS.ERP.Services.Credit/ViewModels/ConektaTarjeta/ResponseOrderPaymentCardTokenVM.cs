using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class ResponseOrderPaymentCardTokenVM
    {
        public int Amount { get; set; }
        public string id { get; set; }
        public string payment_status  { get; set; }
        public ResponseOrderPaymentCardTokenChargesVM charges { get; set; }
        public class ResponseOrderPaymentCardTokenChargesVM
        {
            public List<ResponseOrderPaymentCardTokenDatumVM> data { get; set; }
        }
        public class ResponseOrderPaymentCardTokenDatumVM
        {
            public ResponseOrderPaymentCardTokenPaymentMethodVM payment_method { get; set; }
            public int paid_at { get; set; }
        }
        public class ResponseOrderPaymentCardTokenPaymentMethodVM
        {
            public string id { get; set; }

            public string name { get; set; }
            public int exp_month { get; set; }
            public int exp_year { get; set; }
            public string auth_code { get; set; }
            public string type { get; set; }
            public int last4 { get; set; }
            public string brand { get; set; }
            public string issuer { get; set; }
            public string account_type { get; set; }
            public string token_id { get; set; }
        }
    }


}
