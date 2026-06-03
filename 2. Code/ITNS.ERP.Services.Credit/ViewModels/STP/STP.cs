using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static ITNS.ERP.Services.Credit.STP.STPService;

namespace ITNS.ERP.Services.Credit.ViewModels.STP
{
    public class STPs
    {
        private readonly string _ApiKey;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;
        public STPs(string ApiKey, string ApiBase, string ApiUrl)
        {
            _ApiKey = ApiKey;
            _ApiBase = ApiBase;
            _ApiUrl = ApiUrl;
        }
        public string GetSTP(int CreditoId, int CurrentId)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);

                request.AddHeader("x-api-key", _ApiKey);
                request.AddParameter("application/json", ParameterType.RequestBody);
                request.AddQueryParameter("CreditoId", CreditoId.ToString());
                request.AddQueryParameter("CurrentId", CurrentId.ToString());

                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK)
                    throw new Exception(response.ErrorMessage);

                var json = response.Content;
                var parsedJson = JValue.Parse(json);
                return parsedJson.ToString();
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        public ApiResultVM GetConsultaSaldo(int CurrentId,DateTime? FechaConsulta = null) 
        {
            try
            {
                ApiResultVM result = new ApiResultVM();
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);

                request.AddHeader("x-api-key", _ApiKey);
                request.AddParameter("application/json", ParameterType.RequestBody);
                request.AddQueryParameter("CurrentId", CurrentId.ToString());

                if (FechaConsulta != null)
                    request.AddQueryParameter("FechaConsulta", FechaConsulta.Value.ToString("yyyy-MM-dd HH:mm:ss.fffffff"));

                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK)
                {

                    result.Content =
                        $"Falla detectada" +
                        $"StatusCode: {response.StatusCode}" +
                        $"StatusDescription: {response.StatusDescription}" +
                        $"ErrorMessage: {response.ErrorMessage}" +
                        $"Content: {response.Content}";

                    result.Estatus = false;
                    return result;
                }
                var json = response.Content;
                var parsedJson = JValue.Parse(json);
                result.Content = parsedJson.ToString();
                result.Estatus = true;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public string GetConciliacion(int CurrentId, STPTipoOrden TipoOrden,int Page ,DateTime? FechaConsulta = null)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);

                request.AddHeader("x-api-key", _ApiKey);
                request.AddParameter("application/json", ParameterType.RequestBody);
                request.AddQueryParameter("CurrentId", CurrentId.ToString());
                request.AddQueryParameter("TipoOrden", TipoOrden.ToString());
                request.AddQueryParameter("Page", Page.ToString());

                if (FechaConsulta != null)
                    request.AddQueryParameter("FechaConsulta", FechaConsulta.Value.ToString("yyyy-MM-dd HH:mm:ss.fffffff"));

                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK)
                    throw new Exception(response.Content);

                var json = response.Content;
                var parsedJson = JValue.Parse(json);
                return parsedJson.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string HealthCheckApiPuente()
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.GET);

                request.AddHeader("x-api-key", _ApiKey);
                request.AddParameter("application/json", ParameterType.RequestBody);

                var response = client.Execute(request);
                if (response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.ServiceUnavailable)
                {
                    var json = response.Content;
                    var parsedJson = JValue.Parse(json);
                    return parsedJson.ToString();
                }
                throw new Exception(response.ErrorMessage);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public string RetornaOrden(int UserId, DateTime FechaOperacion, string InstitucionOperante, string ClaveRastreo, decimal Monto)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);

                request.AddHeader("x-api-key", _ApiKey);
                request.AddParameter("application/json", ParameterType.RequestBody);
                request.AddQueryParameter("CurrentId", UserId.ToString());
                request.AddQueryParameter("FechaOperacion", FechaOperacion.ToString("yyyy-MM-dd HH:mm:ss.fffffff"));
                request.AddQueryParameter("InstitucionOperante", InstitucionOperante);
                request.AddQueryParameter("ClaveRastreo", ClaveRastreo);
                request.AddQueryParameter("Monto",Monto.ToString());

                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK)
                    throw new Exception(response.Content);

                var json = response.Content;
                var parsedJson = JValue.Parse(json);
                return parsedJson.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public string ConsultaOrdenes(int UserId, string ClaveRastreo, STPTipoOrden TipoOrden, DateTime? FechaOperacion = null)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);

                request.AddHeader("x-api-key", _ApiKey);
                request.AddParameter("application/json", ParameterType.RequestBody);
                request.AddQueryParameter("CurrentId", UserId.ToString());
                request.AddQueryParameter("ClaveRastreo", ClaveRastreo);
                request.AddQueryParameter("TipoOrden", TipoOrden.ToString());

                if (FechaOperacion != null)
                    request.AddQueryParameter("FechaOperacion", FechaOperacion.Value.ToString("yyyy-MM-dd HH:mm:ss.fffffff"));


                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK)
                    throw new Exception(response.Content);

                var json = response.Content;
                var parsedJson = JValue.Parse(json);
                return parsedJson.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public string RegistraOrden(int UserId, string ConceptoPago, string CuentaBeneficiario, string InstitucionContraparte, decimal Monto
            , string NombreBeneficiario, string RfcCurpBeneficiario, string TipoCuentaBeneficiario,string Latitud,string Longitud)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);

                request.AddHeader("x-api-key", _ApiKey);
                request.AddParameter("application/json", ParameterType.RequestBody);
                request.AddQueryParameter("CurrentId", UserId.ToString());
                request.AddQueryParameter("ConceptoPago", ConceptoPago);
                request.AddQueryParameter("CuentaBeneficiario", CuentaBeneficiario);
                request.AddQueryParameter("InstitucionContraparte", InstitucionContraparte);
                request.AddQueryParameter("Monto", Monto.ToString());
                request.AddQueryParameter("NombreBeneficiario", NombreBeneficiario);
                request.AddQueryParameter("RfcCurpBeneficiario", RfcCurpBeneficiario);
                request.AddQueryParameter("TipoCuentaBeneficiario", TipoCuentaBeneficiario);
                request.AddQueryParameter("Latitud", Latitud);
                request.AddQueryParameter("Longitud", Longitud);

                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK)
                    throw new Exception(response.Content);

                var json = response.Content;
                var parsedJson = JValue.Parse(json);
                return parsedJson.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public string CartaConfirmacionCuenta(int UserId, string NumeroCuenta)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);

                request.AddHeader("x-api-key", _ApiKey);
                request.AddParameter("application/json", ParameterType.RequestBody);
                request.AddQueryParameter("CurrentId", UserId.ToString());
                request.AddQueryParameter("NumeroCuenta", NumeroCuenta);

                var response = client.Execute(request);
                if (response.StatusCode != HttpStatusCode.OK)
                    throw new Exception(response.Content);

                var json = response.Content;
                var parsedJson = JValue.Parse(json);
                return parsedJson.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }
        public ApiResultVM GetStatus()
        {
            try
            {
                ApiResultVM result = new ApiResultVM();

                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.GET);

                request.AddHeader("x-api-key", _ApiKey);
                request.AddParameter("application/json", ParameterType.RequestBody);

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

                throw new Exception(ex.Message);
            }
        }
    }

}
