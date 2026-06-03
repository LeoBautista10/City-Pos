using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.DataCultr
{
    public class DataCultr
    {


        private readonly string SearchRegistrationUrl = "/search/v2/registration/{{Client}}/";
        private readonly string AutoLockUrl = "/api/v3/dem_{{Client}}/auto_lock_activate/";
        private readonly string UnlockUrl = "/api/v3/lifecycle/dem_{{Client}}/applyunlock/";
        private readonly string ReleaseUrl = "/api/v4/dem_{{Client}}/release/";
        private readonly string SearchAutoLockUrl = "/search/v4/autolock/";
        private readonly string GetLastOnlineUrl = "/search/v1/get_last_online/";
        private readonly string BulkNotificationUrl = "/api/v3/lifecycle/dem_{{Client}}/applynotificationbulk/";
        private const string HeaderApiKey = "apikey";
        private const string HeaderBearer = "Bearer";

        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiClient;
        private readonly string _ApiKey;



        public DataCultr(string ApiToken, string ApiBase, string ApiClient, string ApiKey)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
            _ApiClient = ApiClient;
            _ApiKey = ApiKey;
        }

        public RestResponse ExecuteRequest(Method method, string typeAuthorizationHeader, string apiURL, dynamic requestJson = null)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(apiURL, method);
                AddHeaderAuthorization(request, typeAuthorizationHeader);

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

        public RestResponse SearchRegistration(DataCultrSearchVM dataCultrSearchVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, HeaderApiKey, ReplaceUrlClient(SearchRegistrationUrl), dataCultrSearchVM);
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
                return ExecuteRequestWithFile(Method.PUT, HeaderBearer, ReplaceUrlClient(AutoLockUrl), file, fileName, transactionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Lock: " + ex.Message, ex);
            }
        }

        public RestResponse Unlock(DataCultrUnlockVM dataCultrUnlockVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, HeaderBearer, ReplaceUrlClient(UnlockUrl), dataCultrUnlockVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Unlock: " + ex.Message, ex);
            }
        }

        public RestResponse Release(DataCultrReleaseVM dataCultrReleaseVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, HeaderBearer, ReplaceUrlClient(ReleaseUrl), dataCultrReleaseVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Release: " + ex.Message, ex);
            }
        }
        public RestResponse SearchForAutoLock(DataCultrSearchAutoLock dataCultrSearchAutoLock)
        {
            try
            {
                return ExecuteRequest(Method.POST, HeaderBearer, SearchAutoLockUrl, dataCultrSearchAutoLock);
            }
            catch (Exception ex)
            {
                throw new Exception("Error SearchAutoLock: " + ex.Message, ex);
            }
        }

        public RestResponse GetLastOnline(DataCultrGetLastOnlineVM dataCultrGetLastOnline)
        {
            try
            {
                return ExecuteRequest(Method.POST, HeaderApiKey, GetLastOnlineUrl, dataCultrGetLastOnline);
            }
            catch (Exception ex)
            {
                throw new Exception("Error LastOnline: " + ex.Message, ex);
            }
        }

        public RestResponse BulkNotification(byte[] file, string fileName, string transactionId)
        {
            try
            {
                return ExecuteRequestWithFile(Method.POST, HeaderBearer, ReplaceUrlClient(BulkNotificationUrl), file, fileName, transactionId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Message: " + ex.Message, ex);
            }
        }

        private string ReplaceUrlClient(string Url)
        {
            return Url.Replace("{{Client}}", _ApiClient);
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
