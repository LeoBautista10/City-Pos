using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.Cincel
{
    public class GenerateTokenCincel
    {
        private readonly string _ApiBasicAuth;
        private readonly string _ApiBase;
        public GenerateTokenCincel(string ApiBasicAuth,string ApiBase)
        {
            _ApiBasicAuth = ApiBasicAuth;
            _ApiBase = ApiBase;
        }
        public string GenerateToken()
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest("/tokens/jwt", Method.GET);
                request.AddHeader("Authorization", "Basic " + _ApiBasicAuth);

                request.AddParameter("application/json", ParameterType.RequestBody);
                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK)
                    throw new Exception("Fallo al generar token");

                string Token = response.Content;

                return Token;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al CrearToken: " + ex.Message, ex);
            }
        }
    }
}