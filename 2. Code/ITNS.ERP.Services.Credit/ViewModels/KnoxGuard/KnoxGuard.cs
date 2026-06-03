using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.KnoxGuard
{
    public class KnoxGuard
    {
        private readonly string _ApiToken;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;

        private const string HeaderApiKCSToken = "x-knox-apitoken";
        private const string URLParameterUploadId = "{UploadId}";


        public KnoxGuard(string apiToken
                       , string apiBase
                       , string apiUrl)
        {
            _ApiToken = apiToken;
            _ApiBase = apiBase;
            _ApiUrl = apiUrl;
        }

        public RestResponse ExecuteRequest(Method method, string apiURL, dynamic requestJson = null)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(apiURL, method);

                request.AddHeader(HeaderApiKCSToken, _ApiToken);
                if (requestJson != null)
                {
                    var json = JsonConvert.SerializeObject(requestJson);
                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                }

                var response = client.Execute(request);
                return (RestResponse)response;
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        public RestResponse ExecuteRequestAutenthication(Method method, string apiURL, dynamic requestJson = null)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(apiURL, method);

                if (requestJson != null)
                {
                    var json = JsonConvert.SerializeObject(requestJson);
                    request.AddParameter("application/json", json, ParameterType.RequestBody);
                }

                var response = client.Execute(request);
                return (RestResponse)response;
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        public RestResponse SendAccessToken(KCSAccessTokenResquestApiVM kCSAccessTokenResquestApi)
        {
            try
            {
                return ExecuteRequestAutenthication(Method.POST, _ApiUrl, kCSAccessTokenResquestApi);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorMessage = ex.Message };
            }
        }

        public RestResponse UploadDevices(KgUploadDevicesRequestApiVM requestApiVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiUrl, requestApiVM);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorMessage = ex.Message };
            }
        }

        public RestResponse UploadInformation(string uploadId)
        {
            try
            {
                return ExecuteRequest(Method.GET, _ApiUrl.Replace(URLParameterUploadId, uploadId));
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorMessage = ex.Message };
            }
        }

        public RestResponse DeviceInfo(KgDeviceInfoRequestApiVM requestApiVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiUrl, requestApiVM);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorMessage = ex.Message };
            }
        }

        public RestResponse SendMessageToDevice(KgSendMessageRequestApiVM requestApiVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiUrl, requestApiVM);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorMessage = ex.Message };
            }
        }

        public RestResponse CompleteDeviceManagement(KgCompleteManagementRequestApiVM requestApiVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiUrl, requestApiVM);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorMessage = ex.Message };
            }
        }

        public RestResponse Relock(KgRelockTimestampRequestApiVM requestApiVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiUrl, requestApiVM);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorMessage = ex.Message };
            }
        }

        public RestResponse GetPinWithPassKey(KgGetPinWithPassKeyRequestApiVM requestApiVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiUrl, requestApiVM);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorMessage = ex.Message };
            }
        }

        public RestResponse GetPinWithoutPassKey(KgGetPinRequestApiVM requestApiVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, _ApiUrl, requestApiVM);
            }
            catch (Exception ex)
            {
                return new RestResponse() { ErrorMessage = ex.Message };
            }
        }
    }
}
