using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.OXXOPay
{
    public class OXXOPay
    {
        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;

        public OXXOPay(string ApiToken, string ApiBase, string ApiUrl)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
            _ApiUrl = ApiUrl;
        }
        public ApiResultVM OXXOPayApi<T>(T OXXOPay, string Accept, Method TypeMethod)
        {
            try
            {
                ApiResultVM result = new ApiResultVM();
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, TypeMethod);
                request.AddHeader("Authorization", "Bearer " + _ApiToken);
                request.AddHeader("Accept", Accept);
                request.AddHeader("Content-Type", "application/json");

                var body = JsonConvert.SerializeObject(OXXOPay);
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
        public ApiResultVM OXXOPayApi(string Accept, Method TypeMethod)
        {
            try
            {
                ApiResultVM result = new ApiResultVM();
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, TypeMethod);
                request.AddHeader("Authorization", "Bearer " + _ApiToken);
                request.AddHeader("Accept", Accept);
                request.AddHeader("Content-Type", "application/json");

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

        public ApiResultVM CreateCustomerRecurring(OXXOPayCreateRecurringCustomerVM OXXOPay)
        {
            string Accept = "application/vnd.app-v2.0.0+json";
            Method Method = Method.POST;
            return OXXOPayApi(OXXOPay, Accept, Method);
        }
        public ApiResultVM GetWebHook()
        {
            string Accept = "application/vnd.app-v2.1.0+json";
            Method Method = Method.GET;
            return OXXOPayApi(Accept, Method);
        }
        public ApiResultVM CreateWebHook(OXXOPayCreateWebHookVM OXXOPay)
        {
            string Accept = "application/vnd.app-v2.1.0+json";
            Method Method = Method.POST;
            return OXXOPayApi(OXXOPay, Accept, Method);
        }
        public ApiResultVM UpdateWebHook(OXXOPayUpdateWebHookVM OXXOPay)
        {
            string Accept = "application/vnd.app-v2.1.0+json";
            Method Method = Method.PUT;
            return OXXOPayApi(OXXOPay, Accept, Method);
        }
    }
}
