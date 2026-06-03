using ITNS.ERP.Services.Credit.ViewModels.ApiResult;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.ViewModels.Bird
{
    public class SendMessage
    {
        private readonly string _ApiKey;
        private readonly string _ApiBase;
        private readonly string _ApiUrl;

        public SendMessage(string ApiKey, string ApiBase, string ApiUrl)
        {
            _ApiKey = ApiKey;
            _ApiBase = ApiBase;
            _ApiUrl = ApiUrl;
        }

        private ApiResultVM SendRequest<T>(T message, Method TypeMethod)
        {
            try
            {
                ApiResultVM result = new ApiResultVM();

                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, TypeMethod);

                request.AddHeader("Authorization", $"AccessKey {_ApiKey}");
                request.AddHeader("Content-Type", "application/json");

                string jsonBody = JsonConvert.SerializeObject(message);
                request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

                var response = client.Execute(request);

                if (response.StatusCode == HttpStatusCode.Accepted || response.StatusCode == HttpStatusCode.OK)
                {
                    result.Content = response.Content;
                    result.Estatus = true;
                    return result;
                }
                result.Content = response.Content;
                result.Estatus = false;
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message, ex);
            }
        }
        public ApiResultVM SendMessageTemplate(SendTemplateVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM SendMessageCreditInfo(SendTemplateVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM SendMessageCreditAuthorize(SendTemplateVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM SendMessageCreditExpired(SendTemplateVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM SendMessageCustomInform(SendTemplateVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM SendMessageRecordatorioPago(SendTemplateVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM SendMessagePublicidadTemplate(SendTemplateVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }

        public ApiResultVM SendMessageOptionMenu(SendOptionMenuVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }
        public ApiResultVM SendMessagePublicidad(SendPublicidadVM sendMessage)
        {
            Method Method = Method.POST;
            return SendRequest(sendMessage, Method);
        }

        public ApiResultVM GetChannelVerify(object sendMessage)
        {
            Method Method = Method.GET;
            return SendRequest(sendMessage, Method);
        }
        //public bool SendMessagePDF(SendEstadoCuentaVM sendMessage)
        //{
        //    return SendRequest(sendMessage);

        //}
        //public bool SendMessagePublicidad(SendPromocionesVM sendMessage)
        //{
        //    return SendRequest(sendMessage);
        //}
        //public bool SendMessageStartConversation(SendTemplateVM sendMessage)
        //{
        //    return SendRequest(sendMessage);
        //}


        //public bool SendMessagePagoVencidoSMS(SendTemplateVM sendMessage)
        //{
        //    return SendRequest(sendMessage);
        //}

        //public bool SendMessageRecordatorioPagoSMS(SendTemplateVM sendMessage)
        //{
        //    return SendRequest(sendMessage);
        //}




        //public bool SendMessageSMS(SendTemplateVM sendMessage)
        //{
        //    return SendRequest(sendMessage);
        //}
    }

}
