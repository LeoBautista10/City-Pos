using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Net;

namespace ITNS.ERP.Services.Credit.ViewModels.SMSMasivos
{
    public class SMSMasivos
    {
        private readonly RestClient _client;
        private readonly string _apiKey;
        private readonly string _apiUrl;

        public SMSMasivos(string apiKey, string apiBase, string apiUrl)
        {
            _apiKey = apiKey;
            _apiUrl = apiUrl;
            _client = new RestClient(apiBase);
        }

        private ApiResultVM ExecuteRequest(Method method, object parameters = null)
        {
            try
            {
                ApiResultVM result = new ApiResultVM();

                var request = new RestRequest(_apiUrl, method);
                request.AddHeader("apikey", _apiKey);

                if (parameters != null)
                {
                    foreach (var prop in parameters.GetType().GetProperties())
                    {
                        request.AddParameter(prop.Name, prop.GetValue(parameters)?.ToString());
                    }
                }

                var response = _client.Execute(request);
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
                throw new Exception("Error sending SMS: " + ex.Message, ex);
            }
        }

        public ApiResultVM SendSMS(string message, string numbers, string country_code, bool sandbox)
        {
            return ExecuteRequest(Method.POST, new
            {
                message,
                numbers,
                country_code,
                sandbox = sandbox ? 1 : 0
            });
        }
        public ApiResultVM SendSMSOTP(string phone_number, string country_code,string company, string template,bool Voice,string code_type,string code_length,string expiration_date)
        {
            string voice = Voice ? "true" : "false";
            return ExecuteRequest(Method.POST, new
            {
                phone_number,
                country_code,
                company,
                template,
                voice,
                code_type,
                code_length,
                expiration_date,
                showcode = "1",
            });
        }
        public ApiResultVM SendSMSOTPCheck(string phone_number, string verification_code)
        {
            return ExecuteRequest(Method.POST, new
            {
                phone_number,
                verification_code,
            });
        }
        public ApiResultVM SendSMSOTPreset(string phone_number, string country_code/*, string company, string template, string voice, string code_type, string code_length, string expiration_date*/)
        {
            return ExecuteRequest(Method.POST, new
            {
                phone_number,
                country_code,
                //company,
                //template,
                //voice,
                //code_type,
                //code_length,
                //expiration_date,
            });
        }
        public ApiResultVM SendSMSOTPResend(string phone_number, string country_code, string company, string template, bool Voice, string code_type, string code_length, string expiration_date,bool Reset_code)
        {
            string voice = Voice ? "true" : "false";
            string reset_code = Reset_code ? "true" : "false";

            return ExecuteRequest(Method.POST, new
            {
                phone_number,
                country_code,
                company,
                template,
                voice,
                code_type,
                code_length,
                expiration_date,
                reset_code,
                showcode = "1",
            });
        }

        public ApiResultVM CheckCredits() => ExecuteRequest(Method.POST);

        public ApiResultVM DeliveryReport(string startDate, string endDate)
        {
            return ExecuteRequest(Method.POST, new { start_date = startDate, end_date = endDate });
        }

        public ApiResultVM SendSMSVoice(string voice_message, string numbers, string country_code)
        {
            return ExecuteRequest(Method.POST, new
            {
                voice_message,
                numbers,
                country_code,
                template = "k"
            });
        }

        public ApiResultVM CreateAgenda(string name) => ExecuteRequest(Method.POST, new { agenda_name = name });

        public ApiResultVM GetAgendas() => ExecuteRequest(Method.GET);

        public ApiResultVM AgendaChangeName(string newName, string listKey)
        {
            return ExecuteRequest(Method.POST, new { list_key = listKey, agenda_name = newName });
        }

        public ApiResultVM DeleteAgenda(string listKey) => ExecuteRequest(Method.POST, new { list_key = listKey });

        public ApiResultVM AddContact(string listKey, string number, string name)
        {
            return ExecuteRequest(Method.POST, new { list_key = listKey, number, name });
        }

        public ApiResultVM GetContacts(string listKey) => ExecuteRequest(Method.GET, new { list_key = listKey });

        public ApiResultVM DeleteContacts(string listKey, string number)
        {
            var result = ExecuteRequest(Method.POST, new { list_key = listKey, number });

            if (!result.Estatus || !JsonConvert.DeserializeObject<dynamic>(result.Content).success)
            {
                result.Estatus = false;
            }

            return result;
        }
    }
}
