using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.MoonFlow
{
    public class MoonFlow
    {
        private readonly string _ApiKey;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;
        public MoonFlow(string ApiKey, string ApiBase, string ApiUrl)
        {
            _ApiKey = ApiKey;
            _ApiBase = ApiBase;
            _ApiUrl = ApiUrl;
        }
        private ApiResultVM SendRequest<T>(T message, Method TypeMethod)
        {
            try
            {
                ApiResultVM result = new ApiResultVM();
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, TypeMethod);

                request.AddHeader("moonflow-authorization", $"{_ApiKey}");
                request.AddHeader("Content-Type", "application/json");

                if (message is string param)
                {
                    request.AddQueryParameter("apiBatchProcessId", param);
                }
                else
                {
                    string jsonBody = JsonConvert.SerializeObject(message);
                    request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);
                }

                int maxRetries = 3;
                int attempts = 0;

                while (attempts < maxRetries)
                {
                    var response = client.Execute(request);

                    if (response.StatusCode == HttpStatusCode.Accepted || response.StatusCode == HttpStatusCode.OK)
                    {
                        dynamic responseData = JsonConvert.DeserializeObject(response.Content);
                        if (responseData.errors != null && responseData.errors.Count > 0)
                        {
                            result.Content = response.Content;
                            result.Estatus = false;
                            return result;
                        }

                        result.Content = response.Content;
                        result.Estatus = true;
                        return result;
                    }
                    else if (response.StatusCode == HttpStatusCode.GatewayTimeout)
                    {
                        attempts++;
                        if (attempts >= maxRetries)
                        {
                            result.Content = $"Error: MoonFlow Gateway Timeout después de {maxRetries} intentos.";
                            result.Estatus = false;
                            return result;
                        }
                        Task.Delay(15000).Wait(); 
                    }
                    else
                    {
                        result.Content = response.Content;
                        result.Estatus = false;
                        return result;
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        public ApiResultVM ManageClientB2CMassive(ManageClientB2CMassiveVM Request)
        {
            Method Method = Method.POST;
            return SendRequest(Request, Method);
        }
        public ApiResultVM ManagePaymentOrderRecordsB2CMassive(ManagePaymentOrderRecordsB2CMassive Request)
        {
            Method Method = Method.POST;
            return SendRequest(Request, Method);
        }
        public ApiResultVM ViewAPIBatchProcessStatus(string apiBatchProcessId)
        {
            Method Method = Method.GET;
            return SendRequest(apiBatchProcessId, Method);
        }
    }
}
