using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Truora
{
    public class Truora
    {
        #region properties
        private readonly string _ApiKey;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;
        private readonly string UrlShowDetails = "?show_details=";
        #endregion

        #region constructor
        public Truora(string apiKey,
                      string apiBase,
                      string apiUrl)
        {
            _ApiKey = apiKey;
            _ApiBase = apiBase;
            _ApiUrl = apiUrl;
        }
        #endregion


        #region actions

        public RestResponse ExecuteRequest(Method method, string apiurl)
        {
            try
            {
                RestClient restClient = new RestClient(_ApiBase);
                RestRequest restRequest = new RestRequest(apiurl, method);

                restRequest.AddHeader("Truora-API-Key", _ApiKey);

                var response = restClient.Execute(restRequest);

                return (RestResponse)response;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public RestResponse ExecuteGenerateTokenKey(Method method, string apiurl, Dictionary<string, object> keyValuePairs)
        {
            RestClient restClient = new RestClient(_ApiBase);
            RestRequest restRequest = new RestRequest(apiurl, method);

            restRequest.AddHeader("Truora-API-Key", _ApiKey);
            restRequest.AddHeader("Content-Type", "application/x-www-form-urlencoded");

            foreach (var item in keyValuePairs)
            {
                restRequest.AddParameter(item.Key, item.Value);
            }
            var response = restClient.Execute(restRequest);

            return (RestResponse)response;
        }

        public RestResponse ExecuteUploadFile(Method method, string apiurl, byte[] fileArray)
        {
            try
            {
                RestClient restClient = new RestClient(_ApiBase);
                RestRequest restRequest = new RestRequest(method);

                restRequest.AddParameter("text/plain", fileArray, ParameterType.RequestBody);

                var response = restClient.Execute(restRequest);

                return (RestResponse)response;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public byte[] ExecuteDownloadFile(Method method, string apiURL)
        {
            try
            {
                var client = new RestClient(apiURL);
                var request = new RestRequest(method);
                var result = client.DownloadData(request);

                return result;
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        public RestResponse GenerateTokenKey(TruoraGenerateTokenApiRequestVM generateTokenRequestVM)
        {
            return ExecuteGenerateTokenKey(Method.POST, _ApiUrl, ObjectToDictionary(generateTokenRequestVM));
        }

        public RestResponse GetProcessResult(string processId)
        {
            string endpointURL = string.Empty;
            endpointURL = _ApiUrl.Replace("{process_id}", processId);
            return ExecuteRequest(Method.GET, endpointURL);
        }

        public RestResponse GetMediaResult(string mediaId)
        {
            string endpointURL = string.Empty;
            endpointURL = _ApiUrl.Replace("{input_data.media_id}", mediaId);
            return ExecuteRequest(Method.GET, endpointURL);
        }
        public RestResponse GetValidationResult(string processId, bool showDetails)
        {
            string endpointURL = string.Empty;
            endpointURL = _ApiUrl.Replace("{validation_id}", processId);
            if (showDetails)
                endpointURL += UrlShowDetails + showDetails.ToString().ToLower();

            return ExecuteRequest(Method.GET, endpointURL);
        }

        public RestResponse UploadPhoto(byte[] fileArray)
        {
            return ExecuteUploadFile(Method.PUT, string.Empty, fileArray);
        }

        public byte[] DownloadFile(string url)
        {
            try
            {
                return ExecuteDownloadFile(Method.GET, url);
            }
            catch (Exception ex)
            {
                throw new Exception("Error GetVerificationMedia: " + ex.Message, ex);
            }
        }

        public Dictionary<string, object> ObjectToDictionary(object obj)
        {
            var dict = new Dictionary<string, object>();

            foreach (var prop in obj.GetType().GetProperties())
            {
                var value = prop.GetValue(obj, null);
                if (value != null)
                {
                    dict[prop.Name] = value;
                }
            }
            return dict;
        }

        #endregion



    }
}
