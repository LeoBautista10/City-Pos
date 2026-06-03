using RestSharp;
using System;
using System.Net;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.Cincel
{
    public class Cincel
    {
        private readonly string _ApiToken;
        private readonly string _ApiBase;

        public Cincel(string ApiToken, string ApiBase)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
        }

        private string ExecuteRequest(string endpoint)
        {
            var client = new RestClient(_ApiBase);
            var request = new RestRequest(endpoint, Method.GET);
            request.AddHeader("accept", "application/json");
            request.AddHeader("Authorization", "Bearer " + _ApiToken);

            var response = client.Execute(request);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception(response.Content);
            }

            return response.Content;
        }

        public string IdentityVerification(string CURP)
        {
            try
            {
                return ExecuteRequest($"/vips/{CURP}");
            }
            catch (Exception ex)
            {
                throw new Exception("Error in IdentityVerification: " + ex.Message, ex);
            }
        }

        public string SearchRFCbyCURP(string CURP)
        {
            try
            {
                return ExecuteRequest($"/vips/{CURP}/rfc");
            }
            catch (Exception ex)
            {
                throw new Exception("Error in SearchRFCbyCURP: " + ex.Message, ex);
            }
        }

        public string BlackListRFC(string RFC)
        {
            try
            {
                return ExecuteRequest($"/69b/{RFC}***");
            }
            catch (Exception ex)
            {
                throw new Exception("Error in BlackListRFC: " + ex.Message, ex);
            }
        }

        public string NSSbyCURP(string CURP)
        {
            try
            {
                return ExecuteRequest($"/vips/{CURP}/nss");
            }
            catch (Exception ex)
            {
                throw new Exception("Error in NSSbyCURP: " + ex.Message, ex);
            }
        }

        public string JobHistorybyCURPandNSS(string CURP, string NSS)
        {
            try
            {
                return ExecuteRequest($"/vips/{CURP}/empleos?nss={NSS}");
            }
            catch (Exception ex)
            {
                throw new Exception("Error in JobHistorybyCURPandNSS: " + ex.Message, ex);
            }
        }

        public string ValidateINE(string MRZ)
        {
            try
            {
                return ExecuteRequest($"/vips/ines/{MRZ}");
            }
            catch (Exception ex)
            {
                throw new Exception("Error in ValidateINE: " + ex.Message, ex);
            }
        }

        public string LegalRecordsbyCURP(string CURP)
        {
            try
            {
                return ExecuteRequest($"/vips/{CURP}/expedientes");
            }
            catch (Exception ex)
            {
                throw new Exception("Error in LegalRecordsbyCURP: " + ex.Message, ex);
            }
        }
    }
}
