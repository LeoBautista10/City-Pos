using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.OXXOPay
{
    public class ResponseOXXOPayOrderPaidVM
    {
        public ResponseOXXOPayOrderPaidDataVM data { get; set; }

    }
    public class ResponseOXXOPayOrderPaidDataVM
    {
        public ResponseOXXOPayOrderPaidObjectVM @object { get; set; }

    }
    public class ResponseOXXOPayOrderPaidObjectVM
    {
        public int amount { get; set; }

        public string currency { get; set; }
        public string payment_status { get; set; }
        public ResponseOXXOPayOrderPaidCustomerInfoVM customer_info { get; set; }
        public string id { get; set; }
        public int created_at { get; set; }
        public ResponseOXXOPayOrderPaidChargesVM charges { get; set; }

    }
    public class ResponseOXXOPayOrderPaidChargesVM
    {
        public List<ResponseOXXOPayOrderPaidDataChargesVM> data { get; set; }
    }
    public class ResponseOXXOPayOrderPaidDataChargesVM
    {
        public ResponseOXXOPayOrderPaidPaymentMethodVM Payment_Method { get; set; }

    }
    public class ResponseOXXOPayOrderPaidPaymentMethodVM
    {
        public string reference { get; set; }
    }

    public class ResponseOXXOPayOrderPaidCustomerInfoVM
    {
        public string email { get; set; }
        public string phone { get; set; }
        public string name { get; set; }
        public string customer_id { get; set; }
        public string customer_custom_reference { get; set; }
    }
}