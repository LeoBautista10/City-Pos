using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.DataCultr
{
    public class DataCultrTablet
    {
        private readonly string SearchRegistrationUrl = "/search/v4/registration/{{Client}}/ ";
        private readonly string LockUrl = "/dashboard/v1/dem_{{Client}}/{{IdDeviceType}}/bulkapplylock/ ";
        private readonly string UnlockUrl = "/dashboard/v1/dem_{{Client}}/{{IdDeviceType}}/bulkapplyunlock/";
        private readonly string ReleaseUrl = "/dashboard/v1/dem_{{Client}}/{{IdDeviceType}}/bulk_release/";
        private const string HeaderApiKey = "apikey";
        private const string HeaderBearer = "Bearer";

        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiClient;
        private readonly string _ApiKey;
        private readonly string _ApiIdDeviceType;

        public DataCultrTablet(string ApiToken, string ApiBase, string ApiClient, string ApiKey, string ApiIdDeviceType)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
            _ApiClient = ApiClient;
            _ApiKey = ApiKey;
            _ApiIdDeviceType = ApiIdDeviceType;
        }

        public RestResponse ExecuteRequest(Method method, string typeAuthorizationHeader, string apiURL, dynamic requestJson = null, bool paramDeviceType = false)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(apiURL, method);
                AddHeaderAuthorization(request, typeAuthorizationHeader);
                if (paramDeviceType)
                {
                    request.AddHeader("device_type", "TAB");
                }

                var json = JsonConvert.SerializeObject(requestJson);
                request.AddParameter("application/json", json, ParameterType.RequestBody);

                var response = client.Execute(request);
                return (RestResponse)response;
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        public RestResponse ExecuteRequestWithFile(Method method, string typeAuthorizationHeader, string apiURL, byte[] file, string fileName, string transactionId)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(apiURL, method);
                request.AlwaysMultipartFormData = true;

                AddHeaderAuthorization(request, typeAuthorizationHeader);

                request.AddFile("file", file, fileName, "multipart/form-data");
                request.AddParameter("TransactionId", transactionId);

                var response = client.Execute(request);
                return (RestResponse)response;
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        public RestResponse SearchRegistration(DataCultrTabletSearchVM dataCultrSearchVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, HeaderApiKey, ReplaceUrl(SearchRegistrationUrl), dataCultrSearchVM, true);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Info: " + ex.Message, ex);
            }
        }

        public RestResponse Lock(byte[] file, string fileName, string transactionId)
        {
            try
            {
                return ExecuteRequestWithFile(Method.PUT, HeaderBearer, ReplaceUrl(LockUrl), file, fileName, transactionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Lock: " + ex.Message, ex);
            }
        }

        public RestResponse Unlock(byte[] file, string fileName, string transactionId)
        {
            try
            {
                return ExecuteRequestWithFile(Method.PUT, HeaderBearer, ReplaceUrl(UnlockUrl), file, fileName, transactionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Unlock: " + ex.Message, ex);
            }
        }

        public RestResponse Release(byte[] file, string fileName, string transactionId)
        {
            try
            {
                return ExecuteRequestWithFile(Method.PUT, HeaderBearer, ReplaceUrl(ReleaseUrl), file, fileName, transactionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Release: " + ex.Message, ex);
            }
        }

        private string ReplaceUrl(string Url)
        {
            return Url.Replace("{{Client}}", _ApiClient).Replace("{{IdDeviceType}}", _ApiIdDeviceType);
        }

        public void AddHeaderAuthorization(RestRequest restRequest, string typeAuthorizationHeader)
        {
            switch (typeAuthorizationHeader)
            {
                case HeaderBearer:
                    restRequest.AddHeader("Authorization", $"{HeaderBearer} " + _ApiToken);
                    break;
                case HeaderApiKey:
                    restRequest.AddHeader(HeaderApiKey, _ApiKey);
                    break;
                default:
                    break;
            }
        }

    }
}
