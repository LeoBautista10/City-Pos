using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.CirculoCredito
{
    public class CirculodeCredito
    {
        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;
        private readonly string _ApiSignature;

        private readonly string _ApiUsername ;
        private readonly string _ApiUserPassword ;
        
        public CirculodeCredito(string ApiToken, string ApiBase, string ApiUrl,string Signature,string Username,string UserPassword)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
            _ApiUrl = ApiUrl;
            _ApiSignature = Signature;
            _ApiUsername = Username;
            _ApiUserPassword = UserPassword;
        }
        public ResultCirculoCredito CirculoCreditos<T>(T CirculoCredito)
        {
            try
            {
                ResultCirculoCredito result = new ResultCirculoCredito();
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);

                request.AddHeader("x-api-key", $"{_ApiToken}");
                request.AddHeader("Content-Type", "application/json");

                var json = JsonConvert.SerializeObject(CirculoCredito);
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

                throw new Exception(ex.Message);
            }
        }

        public ResultCirculoCredito CirculoCreditosPROD<T>(T CirculoCredito)
        {
            try
            {
                ResultCirculoCredito result = new ResultCirculoCredito();
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);

                request.AddHeader("x-signature", _ApiSignature);
                request.AddHeader("x-api-key", $"{_ApiToken}");
                request.AddHeader("username", _ApiUsername);
                request.AddHeader("password", _ApiUserPassword);
                request.AddHeader("Content-Type", "application/json");

                var json = JsonConvert.SerializeObject(CirculoCredito);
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

                throw new Exception(ex.Message);
            }
        }

        public ResultCirculoCredito GetReporCrediticio(ReportCrediticioVM CirculoCredito)
        {
            return CirculoCreditos(CirculoCredito);
        }
        public ResultCirculoCredito GetScoreCrediticio(ScoreCrediticioVM CirculoCredito)
        {
            return CirculoCreditos(CirculoCredito);
        }
        public ResultCirculoCredito GetReportCrediticioFicoPLDCheck(ReportCrediticioVM CirculoCredito)
        {
            return CirculoCreditosPROD(CirculoCredito);
        }
        public ResultCirculoCredito GetFIS(CirculoCreditoFISVM CirculoCredito)
        {
            return CirculoCreditosPROD(CirculoCredito);
        }

        public ResultCirculoCredito GetGuardIAnScore(CirculoCreditoGuardIAnScoreVM CirculoCredito)
        {
            return CirculoCreditos(CirculoCredito);
        }
        public ResultCirculoCredito GetLoanAmountEstimator(CirculoCreditoLoanAmountEstimatorByFolioVM CirculoCredito)
        {
            return CirculoCreditos(CirculoCredito);
        }
        public ResultCirculoCredito GetLoanAmountEstimator(CirculoCreditoLoanAmountEstimatorByPersonaVM CirculoCredito)
        {
            return CirculoCreditos(CirculoCredito);
        }
        public ResultCirculoCredito GetFicoExtended(CirculoCreditoFicoExtendedVM CirculoCredito)
        {
            return CirculoCreditos(CirculoCredito);
        }
        public ResultCirculoCredito GetPLDCheck(CirculoCreditoPLDCheckVM CirculoCredito)
        {
            return CirculoCreditos(CirculoCredito);
        }
        public ResultCirculoCredito GetSecurityTest(object CirculoCredito)
        {
            return CirculoCreditosPROD(CirculoCredito);
        }


    }

}

