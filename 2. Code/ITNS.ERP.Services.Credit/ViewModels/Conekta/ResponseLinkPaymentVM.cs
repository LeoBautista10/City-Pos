using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class ResponseLinkPaymentVM
    {
        public ResponseLinkPaymentDataVM data { get; set; }

    }
    public class ResponseLinkPaymentDataVM
    {
        public ResponseLinkPaymentObjectVM @object { get; set; }
    }
    public class ResponseLinkPaymentObjectVM
    {
        public string id { get; set; }
        public bool livemode { get; set; }
        public int created_at { get; set; }
        public string currency { get; set; }
        public ResponseLinkPaymentChannelVM channel { get; set; }
        public string description { get; set; }
        public int amount { get; set; }
        public int paid_at { get; set; }
        public int fee { get; set; }
        public string status { get; set; }
        public string customer_id { get; set; }
        public string order_id { get; set; }
    }
    public class ResponseLinkPaymentChannelVM
    {
        public string segment { get; set; }
        public string checkout_request_id { get; set; }
        public string checkout_request_type { get; set; }
        public string id { get; set; }
    }
}
