using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class ResponseAddCardCustomerVM
    {
        public ResponseAddCardCustomePaymentSourcesVM payment_sources { get; set; }

    }
    public class ResponseAddCardCustomePaymentSourcesVM
    {
        public List<ResponseAddCardCustomerDatumVM> data { get; set; }
    }
    public class ResponseAddCardCustomerDatumVM
    {
        public string id { get; set; }
        public string last4 { get; set; }
        public string bin { get; set; }
        public string card_type { get; set; }
        public int exp_month { get; set; }
        public int exp_year { get; set; }
        public string brand { get; set; }
    }

}
