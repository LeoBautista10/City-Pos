using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.MetaMap
{
    public class MetaMap
    {

        private readonly string VerificationsUrl = "/v2/verifications/";
        private readonly string OnDemandConfigurationUrl = "/v2/on-demand-configuration";

        private readonly string _ApiToken;
        private readonly string _ApiBase;

        public MetaMap(string ApiToken, string ApiBase)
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
                request.AddHeader("Authorization", "Bearer " + _ApiToken);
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

        public byte[] ExecuteRequesDownloadMedia(Method method, string apiURL)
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

        public string GetVerificationData(string verificationId)
        {
            try
            {
                return ExecuteRequest(Method.GET, VerificationsUrl + verificationId);
            }
            catch (Exception ex)
            {
                throw new Exception("Error Search: " + ex.Message, ex);
            }
        }

        public string GetConfigurationId(MetaMapOnDemandConfigurationVM metaMapOnDemandConfigurationVM)
        {
            try
            {
                return ExecuteRequest(Method.POST, OnDemandConfigurationUrl, metaMapOnDemandConfigurationVM);
            }
            catch (Exception ex)
            {
                throw new Exception("Error GetConfigurationId: " + ex.Message, ex);
            }
        }

        public byte[] GetVerificationMedia(string url)
        {
            try
            {
                return ExecuteRequesDownloadMedia(Method.GET, url);
            }
            catch (Exception ex)
            {
                throw new Exception("Error GetVerificationMedia: " + ex.Message, ex);
            }
        }


    }
}
