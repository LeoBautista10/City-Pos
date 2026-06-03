using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.SuperCreditos
{
    public class SuperCreditos
    {

        private readonly string LockUrl = "/api/v1/lock/";
        private readonly string UnlockUrl = "/api/v1/unlock/";
        private readonly string UnregisterUrl = "/api/v1/unregister/";
        private readonly string InfoUrl = "/api/v1/info/";
        private readonly string LocationUrl = "/api/v1/location/";

        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiClientId;

        public SuperCreditos(string ApiToken, string ApiBase, string ApiClientId)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
            _ApiClientId = ApiClientId;
        }

        public RestResponse ExecuteRequest(Method method, string url)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(url, method);
                request.AddHeader("Authorization", _ApiToken);
                request.AddHeader("client_id", _ApiClientId);

                var response = client.Execute(request);

                return (RestResponse)response;
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        public RestResponse Info(string imei)
        {
            try
            {
                return ExecuteRequest(Method.GET, InfoUrl + imei);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Info: " + ex.Message, ex);
            }
        }

        public RestResponse Location(string imei)
        {
            try
            {
                return ExecuteRequest(Method.GET, LocationUrl + imei);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Location: " + ex.Message, ex);
            }
        }

        public RestResponse Lock(string imei)
        {
            try
            {
                return ExecuteRequest(Method.POST, LockUrl + imei);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Lock: " + ex.Message, ex);
            }
        }

        public RestResponse Unlock(string imei)
        {
            try
            {
                return ExecuteRequest(Method.POST, UnlockUrl + imei);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Unlock: " + ex.Message, ex);
            }
        }

        public RestResponse Unregister(string imei)
        {
            try
            {
                return ExecuteRequest(Method.POST, UnregisterUrl + imei);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Unregister: " + ex.Message, ex);
            }
        }


    }
}
