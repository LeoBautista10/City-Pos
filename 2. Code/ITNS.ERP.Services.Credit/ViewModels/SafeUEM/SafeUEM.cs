using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.SafeUEM
{
    public class SafeUEM
    {

        private readonly string MoveUrl = "/partner/device/move";
        private readonly string UnenrollUrl = "/api/device?group=";
        private readonly string SearchUrl = "/partner/device/search?extensive=true&keyword=";
        private readonly string MessageUrl = "/api/device/message";

        private readonly string _ApiToken;
        private readonly string _ApiBase;

        public SafeUEM(string ApiToken, string ApiBase)
        {
            _ApiToken = ApiToken;
            _ApiBase = ApiBase;
        }

        public string ExecuteRequest(Method method, string apiURL, dynamic requestJson = null)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(apiURL, method);
                request.AddCookie("token", _ApiToken);
                request.AddHeader("Content-Type", "application/json");

                var json = JsonConvert.SerializeObject(requestJson);
                request.AddParameter("application/json", json, ParameterType.RequestBody);

                var response = client.Execute(request);

                if (response.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    throw new Exception(response.Content);
                }

                return response.Content;
            }
            catch (Exception ex)
            {

                throw new Exception("Error: " + ex.Message, ex);
            }
        }

        public string Search(string imei)
        {
            try
            {
                return ExecuteRequest(Method.GET, SearchUrl + imei);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Search: " + ex.Message, ex);
            }
        }

        public string Move(OnlineLockVM onlineLockVM)
        {
            try
            {
                return ExecuteRequest(Method.PUT, MoveUrl, onlineLockVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Move: " + ex.Message, ex);
            }
        }

        public string Unenroll(UnenrollVM unenrollVM, string groupId)
        {
            try
            {
                return ExecuteRequest(Method.DELETE, UnenrollUrl + groupId, unenrollVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Unenroll: " + ex.Message, ex);
            }
        }

        public string Message(MessageVM messageVM)
        {
            try
            {
                return ExecuteRequest(Method.PUT, MessageUrl, messageVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Message: " + ex.Message, ex);
            }
        }

    }
}
