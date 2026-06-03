using ITNS.ERP.Localization;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Notification.ViewModels.SMS
{
    public class SMS
    {
        private readonly string _apiKey;
        private readonly string _apiUrl;

        public SMS(Model.ExternalConnection ExternalConnection)
        {
            _apiKey = EncryptionService.Decrypt(ExternalConnection.PrivateKey);
            _apiUrl = ExternalConnection.Url;
        }

        private ApiResultVM ExecuteRequest(Method method, string Endpoint, object parameters = null)
        {
            try
            {
                ApiResultVM result = new ApiResultVM();

                var client = new RestClient(_apiUrl);
                var request = new RestRequest(Endpoint, method);
                request.AddHeader("apikey", _apiKey);

                if (parameters != null)
                {
                    foreach (var prop in parameters.GetType().GetProperties())
                    {
                        request.AddParameter(prop.Name, prop.GetValue(parameters)?.ToString());
                    }
                }

                var response = client.Execute(request);
                dynamic responseData = JsonConvert.DeserializeObject(response.Content);
                bool Succes = responseData.success;

                if (response.StatusCode != HttpStatusCode.OK || !Succes)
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
                throw new Exception($"{Resource.Error} {Resource.Sending} {Resource.SMS}");
            }
        }

        public ApiResultVM SendSMS(string message, string numbers, int country_code, bool sandbox)
        {
            return ExecuteRequest(Method.POST, "/sms/send", new
            {
                message,
                numbers,
                country_code,
                sandbox = sandbox ? 1 : 0
            });
        }

        public ApiResultVM SendVoiceSMS(string voice_message, string numbers, int country_code, bool formal_tone)
        {
            return ExecuteRequest(Method.POST, "/voice/send", new
            {
                voice_message,
                numbers,
                country_code,
                template = "k",
                formal_tone
            });
        }
        public ApiResultVM AvailableCredits() => ExecuteRequest(Method.POST, "/credits/consult");

    }

}
