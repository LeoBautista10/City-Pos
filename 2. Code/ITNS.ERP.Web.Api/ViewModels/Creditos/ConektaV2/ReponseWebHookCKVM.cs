using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.ConektaV2
{
    public class ReponseWebHookCKVM
    {
        public ReponseWebHookCKDataVM data { get; set; }

        public class ReponseWebHookCKDataVM
        {
            public ReponseWebHookCKObject Object { get; set; }

        }
        public class ReponseWebHookCKObject
        {

            public ReponseWebHookCKMetadataVM Metadata { get; set; }
            public ReponseWebHookCKCheckoutVM Checkout { get; set; }
            public ReponseWebHookCKPaymentChannelVM channel { get; set; }

            public string Payment_Status { get; set; }
            public int amount { get; set; }
            public string id { get; set; }
            public ReponseWebHookCKCharge Charges { get; set; }



        }
        public class ReponseWebHookCKCharge
        {
            public List<ReponseWebHookCKDataCharges> Data { get; set; }
        }
        public class ReponseWebHookCKDataCharges
        {
            public string Id { get; set; }
            public ReponseWebHookCKPaymentMethodVM Payment_Method { get; set; }
            public string Description { get; set; }
            public string Status { get; set; }
            public int Amount { get; set; }
            public string Customer_Id { get; set; }
            public string Order_Id { get; set; }
            public string customer_custom_reference { get; set; }

        }
        public class ReponseWebHookCKCheckoutVM
        {
            public string id { get; set; }
        }
        public class ReponseWebHookCKMetadataVM
        {
            public string datos_extra { get; set; }
        }

        public class ReponseWebHookCKPaymentMethodVM
        {
            public string name { get; set; }
            public int? exp_month { get; set; }
            public int? exp_year { get; set; }
            public string auth_code { get; set; }
            public string @object { get; set; }
            public string type { get; set; }
            public int? last4 { get; set; }
            public string brand { get; set; }
            public string issuer { get; set; }
            public string account_type { get; set; }
            public string country { get; set; }
            public string token_id { get; set; }
            public string reference { get; set; }

        }

        public class ReponseWebHookCKPaymentChannelVM
        {
            public string segment { get; set; }
            public string checkout_request_id { get; set; }
            public string checkout_request_type { get; set; }
            public string id { get; set; }
        }
    }


}