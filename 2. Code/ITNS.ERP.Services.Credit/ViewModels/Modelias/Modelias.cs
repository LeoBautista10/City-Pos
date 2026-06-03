using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Modelias
{
    public class Modelias
    {
        private readonly string _ApiKey;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;
        private readonly int _ApiResponseTimeOut;

        private const string HeaderApiKey = "x-api-key";

        public Modelias(string apiKey
                       , string apiBase
                       , string apiUrl
                       , int ApiResponseTimeOut)
        {
            _ApiKey = apiKey;
            _ApiBase = apiBase;
            _ApiUrl = apiUrl;
            _ApiResponseTimeOut = ApiResponseTimeOut;
        }

        public ApiResultVM ExecuteRequest(Method method, string apiURL, dynamic requestJson = null)
        {
            try
            {
                ApiResultVM apiResult = new ApiResultVM() {Estatus = false };
                var client = new RestClient(_ApiBase) 
                {
                    Timeout = _ApiResponseTimeOut * 1000
                };
                var request = new RestRequest(apiURL, method);

                request.AddHeader(HeaderApiKey, _ApiKey);
                if (requestJson != null)
                {
                    var json = JsonConvert.SerializeObject(requestJson);
                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                }

                var response = client.Execute(request);
                apiResult.Content = response.Content;

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    apiResult.Estatus = true;
                }

                return apiResult;
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        public ApiResultVM GetScoreCrediticio(ModeliasScoreCrediticioRequestApiVM apiVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiUrl, apiVM);
            }
            catch (Exception ex)
            {
                return new ApiResultVM() { Estatus = false};
            }
        }

    }
}
