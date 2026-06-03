using ITNS.ERP.Services.POSServices.Dtos.ClubPago;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Runtime.Caching;


namespace ITNS.ERP.Services.POSServices.ClubPagoServices
{
    public interface IClubPagoService
    {
         string GetToken(string UserName, string Password, string Url, bool ProjectInProduction);
        ReferenceDto GetPaymentReference(string Token, string Url, GenerateReferenceVM dataReference, bool ProjectInProduction);
      
    }


    public class ClubPagoService : IClubPagoService
    {

        #region Properties

        #endregion
        #region Constructor
        public ClubPagoService()
        {

        }
        #endregion
        public string GetToken(string UserName, string Password, string Url, bool ProjectInProduction)
        {
            try
            {
                var cache = new MemoryCache("ClubPagoCache");

                if (cache.Contains("ClubPago_Token"))
                {
                    var Token = cache.GetCacheItem("ClubPago_Token");
                    if (Token == null)
                        goto _getToken;

                    return (string)Token.Value;

                }

            _getToken:
                var _Body = new { User = UserName, Pswd = EncryptionService.Decrypt(Password) };
                string JsonBody = JsonConvert.SerializeObject(_Body);

                string BaseUrl;
                if (ProjectInProduction)
                    BaseUrl = "https://auth.clubpago.site/api/auth";
                else
                    BaseUrl = Url + "/auth/api/auth";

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
                    if (data.Message.Equals("Exito"))
                    {
                       
                        cache.Add("ClubPago_Token", data.Token, data.Expiration.Value.AddMinutes(-5));
                        return data.Token;
                    }
                }




             
            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Error al generar token");
                _Utils._Utilities.AddLog2(e.Message);
                _Utils._Utilities.AddLog2(e.InnerException?.Message);

            }
            return "";



        }

        public ReferenceDto  GetPaymentReference(string Token,string Url, GenerateReferenceVM dataReference, bool ProjectInProduction)
        {

            string BaseUrl;

            if (ProjectInProduction)
                BaseUrl = "https://referencias.clubpago.site/svc/generator/reference";
            else
                BaseUrl = Url + "/referencegenerator/svc/generator/reference";


            ReferenceDto reference = null;
            try
            {
                var client = new RestClient(BaseUrl)
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/json");
                request.AddHeader("authorization", "Bearer " + Token);

                string NewDescription = dataReference.Description;
                if (NewDescription.Length > 50)
                   NewDescription = NewDescription.Substring(0, 50);

                dataReference.Description = NewDescription;

                string JsonBody = JsonConvert.SerializeObject(dataReference);

               

                request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                
             

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    reference = JsonConvert.DeserializeObject<ReferenceDto>(response.Content);
                    if (reference.Error != null && reference.Message != "Exitosa")
                        return null;



                }
            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Error al generar referencia");
                _Utils._Utilities.AddLog2(e.Message);
                _Utils._Utilities.AddLog2(e.InnerException?.Message);

            }

            return reference;
        }

        
    }

    
}
