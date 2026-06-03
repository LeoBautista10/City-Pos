using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;


namespace ITNS.ERP.Services.Credit.ViewModels.Moffin
{
    public class Moffin
    {
        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;
        public Moffin(string ApiToken, string ApiBase, string ApiUrl)
        {
            _ApiToken = ApiToken;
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
                request.AddHeader("Authorization", $"TOKEN {_ApiToken}");
                request.AddHeader("Content-Type", "application/json");

                string jsonBody = JsonConvert.SerializeObject(message);
                request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

                var response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.Created || response.StatusCode == HttpStatusCode.OK)
                {
                    result.Content = response.Content;
                    result.Estatus = true;
                    return result;
                }
                result.Content = response.Content;
                result.Estatus = false;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        public ApiResultVM GetScore(ScoreCreditVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM GetIMSSJobsHistory(MoffinIMSSJobsHistoryVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM GetSatBlackList(MoffinSatBlackListVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM ComplyAdvantageBlacklist(MoffinComplyAdvantageBlacklistVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM ReporteConsolidadoV2ScoreCirculoCredito(MoffinReporteConsolidadoV2ScoreVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM BusquedaJudicial(MoffinBusquedaJudicialVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM GetServiceQueries(object sendMessage)
        {
            Method Method = Method.GET;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM GetReportPF(ScoreCreditVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM GetSATRFCCertificatesQuery(MoffinSatBlackListVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }

        public ApiResultVM GetReportCrediticioCirculoCredito(ScoreCreditVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
    }
}
