using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ITNS.ERP.Web.Helpers.Credit
{
    public class CreditApiHelper
    {
        private readonly string CategoriaParametroAPI = "API";
        private readonly string CategoriaParametroBaseAddress = "APIBaseAddress";

        private static string _token = string.Empty;
        private static DateTime _tokenExpirationDate = DateTime.Now.AddDays(-1);

        public CreditApiHelper() { }

        public async Task<bool> ApiLogin()
        {
            bool result = false;
            try
            {
                var Username = CreditParams.ParamValueString("API", "APILoginUsername");
                var Password = CreditParams.ParamValueString("API", "APILoginPassword");

                using (HttpClient client = new HttpClient())
                {
                    var data = new { Username = Username, Password = Password };
                    var jsonString = JsonConvert.SerializeObject(data);
                    var httpContent = new StringContent(jsonString, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync(EndpointFor("APILoginURL"), httpContent);
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        result = true;
                        string content = await response.Content.ReadAsStringAsync();
                        ApiLoginResponse ApiResponse = JsonConvert.DeserializeObject<ApiLoginResponse>(content);
                        _token = ApiResponse.token;
                        _tokenExpirationDate = ApiResponse.Expire;
                    }
                }
            }
            catch { result = false; }

            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> OnlineLock(OnlineLockData OnlineLockData)
        {
            var url = EndpointFor("OnlineLock") + OnlineLockData.ToQueryString();
            var result = await ApiCall(url, "PUT");
            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> OnlineUnLock(OnlineLockData OnlineLockData)
        {
            var url = EndpointFor("OnlineUnLock") + OnlineLockData.ToQueryString();
            var result = await ApiCall(url, "PUT");
            return await Task.FromResult(result);
        }

        //Unenroll

        public async Task<HttpResponseMessage> SendCodeSMS(SendCodeSMSData SendCodeSMSData)
        {
            var url = EndpointFor("SendCodeSMS") + SendCodeSMSData.ToQueryString();
            var result = await ApiCall(url);
            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> ValidateCodeSMS(ValidateCodeSMSData ValidateCodeSMSData)
        {
            var url = EndpointFor("ValidateCodeSMS") + ValidateCodeSMSData.ToQueryString();
            var result = await ApiCall(url);
            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> GetScoreCrediticioPruebas(ScoreCrediticioNuevoData ScoreCrediticioNuevoData)
        {
            var url = EndpointFor("GetScoreCrediticioPruebas") + ScoreCrediticioNuevoData.ToQueryString();
            var result = await ApiCall(url);
            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> ScoreCrediticioNuevo(ScoreCrediticioNuevoData ScoreCrediticioNuevoData)
        {
            var url = EndpointFor("ScoreCrediticioNuevo") + ScoreCrediticioNuevoData.ToQueryString();
            var result = await ApiCall(url);
            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> RegisterPayment(DatosPago DatosPago)
        {
            var url = EndpointFor("GetRegistroPago") + DatosPago.ToQueryString();
            var result = await ApiCall(url, "GET");
            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> GetCuentaClave(BirdParamCreditoId CuentaClaveData)
        {
            var url = EndpointFor("GetCuentaClave") + CuentaClaveData.ToQueryString();
            var result = await ApiCall(url);
            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> SafeUEMSearch(OnlineLockData OnlineLockData)
        {
            var url = EndpointFor("SafeUEMSearch") + OnlineLockData.ToQueryString();
            var result = await ApiCall(url, "GET");
            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> GetQRCode()
        {
            var url = EndpointFor("GetQRCode");
            var result = await ApiCall(url, "GET");
            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> PushMesssage(PushMessageData PushMessageData)
        {
            var url = EndpointFor("PushMessage") + PushMessageData.ToQueryString();
            var result = await ApiCall(url, "PUT", PushMessageData);
            return await Task.FromResult(result);
        }

        public async Task<HttpResponseMessage> Unenroll(UnEnrollData UnEnrollData)
        {
            var url = EndpointFor("Unenroll") + UnEnrollData.ToQueryString();
            var result = await ApiCall(url, "DELETE", UnEnrollData);
            return await Task.FromResult(result);
        }

        private async Task<bool> IsTokenValid()
        {
            bool result = true;
            if (DateTime.Now > _tokenExpirationDate)
            {
                result = await ApiLogin();
            }
            return result;
        }

        private string EndpointFor(string Endpoint)
        {
            return CreditParams.ParamValueString(CategoriaParametroAPI, CategoriaParametroBaseAddress) + CreditParams.ParamValueString(CategoriaParametroAPI, Endpoint);
        }

        private async Task<HttpResponseMessage> ApiCall(string url, string Tipo = "POST", dynamic objectData = null)
        {
            HttpResponseMessage result = null;

            try
            {
                if (await IsTokenValid())
                {
                    using (HttpClient client = new HttpClient())
                    {
                        var data = objectData == null ? new { } : objectData;
                        var jsonString = JsonConvert.SerializeObject(data);
                        var httpContent = new StringContent(jsonString, Encoding.UTF8, "application/json");
                        client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _token);
                        switch (Tipo.ToUpper())
                        {
                            case "GET":
                                result = await client.GetAsync(url);
                                break;
                            case "POST":
                                result = await client.PostAsync(url, httpContent);
                                break;
                            case "PUT":
                                result = await client.PutAsync(url, httpContent);
                                break;
                            case "DELETE":
                                result = await client.DeleteAsync(url);
                                break;
                        }
                    }
                }
            }
            catch(Exception ex) { }

            return await Task.FromResult(result);
        }

        internal class ApiLoginResponse
        {
            public string token { get; set; }
            public DateTime Expire { get; set; }
            public string UserName { get; set; }
            public string Warehouse { get; set; }
        }

        #region EstructurasDatosAPIs

        public class OnlineLockData { 
            public string imei { get; set; }
        }

        public class OnlineUnLockData : OnlineLockData { }

        public class DeviceSearchData : OnlineLockData { }
        public class UnEnrollData : OnlineLockData { }

        public class SendCodeSMSData { 
            public string TelCliente { get; set; }
            public string CreditoId { get; set; }
            public bool ActiveSandBox { get; set; } = false;
        }

        public class ValidateCodeSMSData
        {
            public string CreditoId { get; set; }
            public string CodeSMS { get; set; }
        }
        public class ScoreCrediticioNuevoData
        {
            public string ClienteId { get; set; }
        }

        public class BirdParamTelCliente
        {
            public string TelCliente { get; set; }
        }
        public class BirdParamNumCliente
        {
            public string NumCliente { get; set; }
        }
        public class BirdParamCreditoId
        {
            public string CreditoId { get; set; }
        }
        public class ValidatePhoneNumberPruebasData : BirdParamTelCliente { }
        public class SendEstadoCuentaPruebasData : BirdParamTelCliente { }
        public class SendPromocionesPruebasData : BirdParamNumCliente { }
        public class SendCreditoAprobadoPruebasData : BirdParamTelCliente { }
        public class SendCreditExpiredSMSData
        {
            public string TelCliente { get; set; }
            public string CreditoId { get; set; }
        }
        public class SendPaymentReminderSMSData
        {
            public string TelCliente { get; set; }
            public string CreditoId { get; set; }
        }
        public class ValidatePhoneNumberData : BirdParamTelCliente { }
        public class SendCreditInfoData : BirdParamTelCliente { }
        public class SendEstadoCuentaData : BirdParamTelCliente { }
        public class SendCreditAuthorizeData
        {
            public string TelCliente { get; set; }
            public string CreditoId { get; set; }
        }
        public class SendCreditExpiredData
        {
            public string TelCliente { get; set; }
            public string CreditoId { get; set; }
        }
        public class SendPaymentReminderData
        {
            public string TelCliente { get; set; }
            public string CreditoId { get; set; }
        }
        public class SendPublicidadV2Data : BirdParamTelCliente { }
        public class SendPublicidadData : BirdParamTelCliente { }
        public class DatosPago
        {
            public int CreditoId { get; set; }
            public decimal MontoPago { get; set; }
            public int CanalPago { get; set; }
        }

        public class PushMessageData
        {
            public string imei { get; set; }
            public string param { get; set; }
        }
        #endregion
    }

    public static class ObjectExtensionMethods
    {
        public static string ToQueryString(this object obj)
        {
            var properties = from p in obj.GetType().GetProperties()
                             where p.GetValue(obj, null) != null
                             select p.Name + "=" + HttpUtility.UrlEncode(p.GetValue(obj, null).ToString());

            return "?" + String.Join("&", properties.ToArray());
        }
    }
}