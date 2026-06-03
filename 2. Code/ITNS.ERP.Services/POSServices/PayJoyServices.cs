using ITNS.ERP.Services.POSServices.Dtos.PayJoy;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.PayJoyServices
{
    public interface IPayJoyService
    {
        PayJoyRootDTO<PaymentOptionsDTO> FindCustomer(string Host, string ApiKey, string DeviceTag, string Phone, string Imei, int BranchOfficeId, int UserId);
        PayJoyRootDTO<PayJoyRefenceDTO> GenerateReference(string Host, string ApiKey, int merchantId, int salesClerkId, string DeviceTag, decimal Amount, int BranchOfficeId, int UserId, string CurrenceyCode = "MXN");
        PayJoyRootDTO<PayJoyPayRefenceDTO> PayReference(string Host, string ApiKey, int merchantId, int salesClerkId, string paymentReference, decimal Amount, int BranchOfficeId, int UserId,string CurrenceyCode="MXN");
    }
   public class PayJoyService : IPayJoyService
    {
        public PayJoyRootDTO<PaymentOptionsDTO> FindCustomer(string Host, string ApiKey, string DeviceTag, string Phone, string Imei, int BranchOfficeId, int UserId)
        {
            var PaymentOptions = new PayJoyRootDTO<PaymentOptionsDTO>();

            StringBuilder StrBuilder_Ulr = new StringBuilder();
            StrBuilder_Ulr.Append(Host);
            StrBuilder_Ulr.Append("/v2/payments/options?");
            StrBuilder_Ulr.Append("deviceTag=");
            StrBuilder_Ulr.Append(DeviceTag);
            StrBuilder_Ulr.Append("&");
            StrBuilder_Ulr.Append("phoneNumber=");
            StrBuilder_Ulr.Append(Phone);
            StrBuilder_Ulr.Append("&");
            StrBuilder_Ulr.Append("imei=");
            StrBuilder_Ulr.Append(Imei);




            var client = new RestClient(StrBuilder_Ulr.ToString())
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.GET);
            request.AddHeader("X-PayJoy-ApiKey",ApiKey);
            request.AddHeader("Content-Type", "application/json");

            IRestResponse response = client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                PaymentOptions = JsonConvert.DeserializeObject<PayJoyRootDTO<PaymentOptionsDTO>>(response.Content);

            else
            {
                _Utils._Utilities.AddLog2(string.Format("Payjoy Find Customer BranchOfficeId => {0}, UserId => {1}, Response.StatusCode=> {2}, Content=> {3}",
                                                        BranchOfficeId, 
                                                        UserId,
                                                        response.StatusCode.ToString(),
                                                        response.Content));
                
            }



            return PaymentOptions;
        }
         
        public PayJoyRootDTO<PayJoyRefenceDTO> GenerateReference(string Host, string ApiKey, int merchantId,int salesClerkId, string DeviceTag, decimal Amount, int BranchOfficeId, int UserId, string CurrenceyCode)
        {
            var ReferencePayment = new PayJoyRootDTO<PayJoyRefenceDTO>();

            StringBuilder StrBuilder_Ulr = new StringBuilder();
            StrBuilder_Ulr.Append(Host);
            StrBuilder_Ulr.Append("/v2/payments/references");
     




            var client = new RestClient(StrBuilder_Ulr.ToString())
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("X-PayJoy-ApiKey", ApiKey);
            request.AddHeader("Content-Type", "application/json");

            string JsonBody = JsonConvert.SerializeObject(new
            {
                deviceTag = DeviceTag,
                amount = Amount,
                currency = CurrenceyCode,
                merchantId = merchantId,
                salesClerkId = salesClerkId
            });


            _Utils._Utilities.AddLog2(string.Format("Payjoy Get Reference payment, BranchOfficeId => {0}, UserId => {1},Url request=> {2}, JsonBody=> {3}",
                                                       BranchOfficeId,
                                                       UserId,
                                                       StrBuilder_Ulr.ToString(),
                                                       JsonBody));



            request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
                ReferencePayment = JsonConvert.DeserializeObject<PayJoyRootDTO<PayJoyRefenceDTO>>(response.Content);
            else
            {
                _Utils._Utilities.AddLog2(string.Format("Payjoy Get Reference payment, BranchOfficeId => {0}, UserId => {1},Response.StatusCode=> {2}, Content=> {3}",
                                                        BranchOfficeId,
                                                        UserId,
                                                        response.StatusCode.ToString(),
                                                        response.Content));
                _Utils._Utilities.AddLog2(JsonBody);

            }
            return ReferencePayment;
        }


        public PayJoyRootDTO<PayJoyPayRefenceDTO> PayReference(string Host, string ApiKey, int merchantId, int salesClerkId, string paymentReference, decimal Amount, int BranchOfficeId, int UserId, string CurrenceyCode)
        {
            var ReferencePayment = new PayJoyRootDTO<PayJoyPayRefenceDTO>();

            StringBuilder StrBuilder_Ulr = new StringBuilder();
            StrBuilder_Ulr.Append(Host);
            StrBuilder_Ulr.Append("/v2/payments");

            var client = new RestClient(StrBuilder_Ulr.ToString())
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("X-PayJoy-ApiKey", ApiKey);
            request.AddHeader("Content-Type", "application/json");

            string JsonBody = JsonConvert.SerializeObject(new
            {
                paymentReference = paymentReference,
                amount = Amount,
                currency = CurrenceyCode,
                merchantId = merchantId,
                salesClerkId = salesClerkId
            });

            _Utils._Utilities.AddLog2(string.Format("Payjoy Reference payment Request, BranchOfficeId => {0}, UserId => {1},Url request=> {2}, JsonBody=> {3}",
                                           BranchOfficeId,
                                           UserId,
                                           StrBuilder_Ulr.ToString(),
                                           JsonBody));



            request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);

            IRestResponse response = client.Execute(request);

            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                _Utils._Utilities.AddLog2(string.Format("Payjoy POST Reference payment,Response=> {0}",
                             response.Content));

                ReferencePayment = JsonConvert.DeserializeObject<PayJoyRootDTO<PayJoyPayRefenceDTO>>(response.Content);

            }
            else
            {
                _Utils._Utilities.AddLog2(string.Format("Payjoy Pay Reference payment, BranchOfficeId => {0}, UserId => {1},Response.StatusCode=> {2}, Content=> {3}",
                                                        BranchOfficeId,
                                                        UserId,
                                                        response.StatusCode.ToString(),
                                                        response.Content));
                _Utils._Utilities.AddLog2(JsonBody);

            }
            return ReferencePayment;
        }
      

    }
}
