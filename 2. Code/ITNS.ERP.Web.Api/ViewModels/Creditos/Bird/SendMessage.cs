using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Net;

namespace ITNS.ERP.Web.Api.ViewModels.Creditos.Bird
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

        private bool SendRequest<T>(T message)
        {
            try
            {
                var client = new RestClient(_ApiBase);
                var request = new RestRequest(_ApiUrl, Method.POST);

                request.AddHeader("Authorization", $"AccessKey {_ApiKey}");
                request.AddHeader("Content-Type", "application/json");

                string jsonBody = JsonConvert.SerializeObject(message);
                request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

                var response = client.Execute(request);

                return response.StatusCode == HttpStatusCode.Accepted;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message, ex);
            }
        }
        public bool SendMessagePDF(SendEstadoCuentaVM sendMessage)
        {
            return SendRequest(sendMessage);

        }
        public bool SendMessagePublicidad(SendPromocionesVM sendMessage)
        {
            return SendRequest(sendMessage);
        }
        public bool SendMessageStartConversation(SendTemplateVM sendMessage)
        {
            return SendRequest(sendMessage);
        }
        public bool SendMessagePagoVencido(SendTemplateVM sendMessage)
        {
            return SendRequest(sendMessage);
        }
        public bool SendMessagePublicidadTemplate(SendTemplateVM sendMessage)
        {
            return SendRequest(sendMessage);
        }
        public bool SendMessagePagoVencidoSMS(SendTemplateVM sendMessage)
        {
            return SendRequest(sendMessage);
        }
        public bool SendMessageRecordatorioPago(SendTemplateVM sendMessage)
        {
            return SendRequest(sendMessage);
        }
        public bool SendMessageRecordatorioPagoSMS(SendTemplateVM sendMessage)
        {
            return SendRequest(sendMessage);
        }

        public bool SendMessageCreditAuthorize(SendTemplateVM sendMessage)
        {
            return SendRequest(sendMessage);
        }
        public bool SendMessageCreditInfo(SendTemplateVM sendMessage)
        {
            return SendRequest(sendMessage);
        }

        public bool SendMessageSMS(SendTemplateVM sendMessage)
        {
            return SendRequest(sendMessage);
        }
    }
}
