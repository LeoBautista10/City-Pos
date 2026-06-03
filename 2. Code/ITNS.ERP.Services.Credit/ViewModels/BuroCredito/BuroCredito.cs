using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.BuroCredito
{
    public class BuroCredito
    {
        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;
        public BuroCredito(string ApiToken, string ApiBase, string ApiUrl)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
            _ApiUrl = ApiUrl;
        }
        public ApiResultVM GetCredit(ConsultaCreditoVM consultaCredito)
        {
            try
            {
                ApiResultVM result = new ApiResultVM();

                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);
                request.AddHeader("Authorization", $"bearer {_ApiToken}");
                request.AddHeader("Content-Type", "application/json");

                var json = JsonConvert.SerializeObject(consultaCredito);
                request.AddParameter("application/json", json, ParameterType.RequestBody);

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
                throw new Exception("Error Consulta Credito: " + ex.Message, ex);
            }
        }
    }
}
