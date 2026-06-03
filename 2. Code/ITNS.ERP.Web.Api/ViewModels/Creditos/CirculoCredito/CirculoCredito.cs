using ITNS.ERP.Localization;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.CirculoCredito
{
    public class CirculoCredito
    {
        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;

        public CirculoCredito(string ApiToken, string ApiBase, string ApiUrl)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
            _ApiUrl = ApiUrl;
        }
        public string CirculoCreditos<T>(T CirculoCredito)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);
                request.AddHeader("x-api-key", $"{_ApiToken}");
                request.AddHeader("Content-Type", "application/json");

                var json = JsonConvert.SerializeObject(CirculoCredito);
                request.AddParameter("application/json", json, ParameterType.RequestBody);

                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK)
                    throw new Exception(response.Content);

                return response.Content;
            }
            catch (Exception ex)
            {

                throw new Exception( ex.Message);
            }
        }
        public string GetReporCrediticio(ReportCrediticioVM CirculoCredito)
        {
            return CirculoCreditos(CirculoCredito);
        }
        public string GetScoreCrediticio(ScoreCrediticioVM CirculoCredito)
        {
            return CirculoCreditos(CirculoCredito);
        }
    }
}