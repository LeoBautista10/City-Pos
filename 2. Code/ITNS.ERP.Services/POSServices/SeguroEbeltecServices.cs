using ITNS.ERP.Services.POSServices.Dtos.SeguroEbeltec;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices.SeguroEbeltec
{
    public interface ISeguroEbeltecServices
    {
        //public string GetToken(string UserName, string Password);
    }
   public class SeguroEbeltecServices
    {
        private readonly string LoginPRD = "";

        private void Login(string UserName, string Password, string Url, bool ProjectInProduction)
        {
            try
            {
               
                var _Body = new { user = UserName, password = EncryptionService.Decrypt(Password) };
                string JsonBody = JsonConvert.SerializeObject(_Body);

                string BaseUrl;
                if (ProjectInProduction)
                    BaseUrl = "https://www.api.ebeltec.com/api/v1/auth/token/CPA_Certificate";
                else
                    BaseUrl = "https://www.qa.ebeltec.com/api/v1/auth/token/EbeltecInsuranceApi";

                var client = new RestClient(BaseUrl)
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/json");
                request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);



                IRestResponse response = client.Execute(request);




                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    LoginDTO data = JsonConvert.DeserializeObject<LoginDTO>(response.Content);
                    
                }





            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Error al generar token");
                _Utils._Utilities.AddLog2(e.Message);
                _Utils._Utilities.AddLog2(e.InnerException?.Message);

            }
            



        }

        public bool Certicate(string Url, CertificateDTO certificate, bool ProjectInProduction)
        {
            string BaseUrl;
            if (ProjectInProduction)
                BaseUrl = "https://www.api.ebeltec.com/api/v1/certificate";
            else
                BaseUrl = "https://www.qa.ebeltec.com/api/v1/insurance/single";

            var client = new RestClient(BaseUrl)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("content-type", "application/json");
            //request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);



            IRestResponse response = client.Execute(request);
            return true;
        }

        
    }
}
