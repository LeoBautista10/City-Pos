using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta
{
    public class ConektaTarjeta
    {
        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;
        public ConektaTarjeta(string ApiToken, string ApiBase, string ApiUrl)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
            _ApiUrl = ApiUrl;
        }
        public ApiResultVM ConektaApi<T>(T Conekta, string Accept, Method TypeMethod)
        {
            try
            {
                ApiResultVM result = new ApiResultVM();
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, TypeMethod);
                request.AddHeader("Authorization", "Bearer " + _ApiToken);
                request.AddHeader("Accept", Accept);
                request.AddHeader("Content-Type", "application/json");

                var body = JsonConvert.SerializeObject(Conekta);
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                var response = client.Execute(request);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    result.Content = response.Content;
                    result.Estatus = false;
                    return result;
                }
                result.Content = response.Content;
                result.Estatus = true;

                return result;

            }
            catch (Exception ex)
            {
                throw new Exception("Conekta Error: " + ex.Message, ex);
            }
        }
        public ApiResultVM CreateOrderPayment(CKCard_CreateOrderPaymentWithTokenVM Payment)
        {
            string Accept = "application/vnd.conekta-v2.2.0+json";
            Method Method = Method.POST;
            return ConektaApi(Payment, Accept, Method);
        }
        public ApiResultVM CreateOrderPayment(CKCard_CreateOrderPaymentVM Payment)
        {
            string Accept = "application/vnd.conekta-v2.2.0+json";
            Method Method = Method.POST;
            return ConektaApi(Payment, Accept, Method);
        }
        public ApiResultVM CreateOrderPayment(CKCard_CreateLinkOrderPaymentVM Payment)
        {
            string Accept = "application/vnd.conekta-v2.2.0+json";
            Method Method = Method.POST;
            return ConektaApi(Payment, Accept, Method);
        }
        public ApiResultVM CreateCustomerRecurring(CKCard_CreateRecurringCustomerVM Customer)
        {
            string Accept = "application/vnd.conekta-v2.2.0+json";
            Method Method = Method.POST;
            return ConektaApi(Customer, Accept, Method);
        }
        public ApiResultVM CreateCustomer(CKCard_AddCardToCustomerVM Customer)
        {
            string Accept = "application/vnd.conekta-v2.2.0+json";
            Method Method = Method.POST;
            return ConektaApi(Customer, Accept, Method);
        }
        public ApiResultVM UpdatePaymentSource(PaymentSourceVM Customer)
        {
            string Accept = "application/vnd.conekta-v2.2.0+json";
            Method Method = Method.POST;
            return ConektaApi(Customer, Accept, Method);
        }
        public ApiResultVM CreateOrderPayment(CKCard_CreateOrderPayment2VM Payment)
        {
            string Accept = "application/vnd.conekta-v2.2.0+json";
            Method Method = Method.POST;
            return ConektaApi(Payment, Accept, Method);
        }
        public ApiResultVM UpdateDefaultPaymentSource(CKCard_UpdateDefaultPaymentSourceVM PaymentSource)
        {
            string Accept = "application/vnd.conekta-v2.2.0+json";
            Method Method = Method.PUT;
            return ConektaApi(PaymentSource, Accept, Method);
        }
    }
}
