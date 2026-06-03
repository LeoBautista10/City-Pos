using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Conekta
{
    public class Conekta
    {
        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;
        public Conekta(string ApiToken, string ApiBase, string ApiUrl)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
            _ApiUrl = ApiUrl;
        }
        public ApiResultVM ConektaApi<T>(T Conekta,string Accept,Method TypeMethod)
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
                throw new Exception("Error al crear la orden de pago: " + ex.Message, ex);
            }
        }
        public ApiResultVM CreateOrderPayment(OrderPaymentVM Conekta)
        {
            string Accept = "application/vnd.conekta-v2.0.0+json";
            Method Method = Method.POST;
            return ConektaApi(Conekta, Accept, Method);
        }

        public ApiResultVM CreatePaymentLink(ConektaCreatePaymentLinkVM Conekta)
        {
            string Accept = "application/vnd.conekta-v2.2.0+json";
            Method Method = Method.POST;
            return ConektaApi(Conekta, Accept, Method);
        }
        public ApiResultVM SendPaymentLinkByEmail(ConektaSendPaymentLinkByEmailVM Conekta)
        {
            string Accept = "application/vnd.conekta-v2.0.0+json";
            Method Method = Method.POST;
            return ConektaApi(Conekta, Accept, Method);
        }
        public ApiResultVM CreateClabeSPEI(OrderPaymentVM Conekta)
        {
            string Accept = "application/vnd.conekta-v2.0.0+json";
            Method Method = Method.POST;
            return ConektaApi(Conekta, Accept, Method);
        }
        public ApiResultVM GetToken(ConektaGetTokenVM Conekta)
        {
            string Accept = "application/vnd.conekta-v2.1.0+json";
            Method Method = Method.POST;
            return ConektaApi(Conekta, Accept, Method);
        }
        public ApiResultVM CreatePlan(ConektaCreatePlanVM Conekta)
        {
            string Accept = "application/vnd.conekta-v2.1.0+json";
            Method Method = Method.POST;
            return ConektaApi(Conekta, Accept, Method);
        }
        public ApiResultVM SubscribeToaPlan(ConektaSubscribeToaPlanVM Conekta)
        {
            string Accept = "application/vnd.conekta-v2.1.0+json";
            Method Method = Method.POST;
            return ConektaApi(Conekta, Accept, Method);
        }
        public ApiResultVM CustomInfo(CustomInfoVM Conekta)
        {
            string Accept = "application/vnd.conekta-v2.0.0+json";
            Method Method = Method.POST;
            return ConektaApi(Conekta, Accept, Method);
        }
        public ApiResultVM CustomInfoTokenizer(ConektaCreateClientTokenizerVM Conekta)
        {
            string Accept = "application/vnd.conekta-v2.1.0+json";
            Method Method = Method.POST;
            return ConektaApi(Conekta, Accept, Method);
        }
        public ApiResultVM CreateOrderPaymentCard(ConektaCreateOrderPaymentCard Conekta)
        {
            string Accept = "application/vnd.conekta-v2.0.0+json";
            Method Method = Method.POST;
            return ConektaApi(Conekta, Accept, Method);
        }
        public ApiResultVM GetListTransactions(string Conekta)
        {
            string Accept = "application/vnd.conekta-v2.1.0+json";
            Method Method = Method.GET;
            return ConektaApi(Conekta, Accept, Method);
        }
        public ApiResultVM GetOrder(string Conekta)
        {
            string Accept = "application/vnd.conekta-v2.1.0+json";
            Method Method = Method.GET;
            return ConektaApi(Conekta, Accept, Method);
        }

    }

}
