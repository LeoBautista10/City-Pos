using ITNS.ERP.Services.POSServices.Dtos.Arcadial;
using ITNS.ERP.Services.POSServices.Dtos.Arcadial.TodoPuntos;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.POSServices
{
    public interface ITodoPuntosService
    {

    }
   public class TodoPuntosService
    {
        public TodoPuntosLogin Login(string UserName, string Password, string Url, string grant_type, string PrivateKey)
        {

            var _Body = new { username = UserName, password = EncryptionService.Decrypt(Password), grant_type };
            string JsonBody = JsonConvert.SerializeObject(_Body);

            string BaseUrl=Url + "/auth/api/auth";

            var client = new RestClient(BaseUrl)
            {
                Timeout = -1
            };
            var request = new RestRequest(Method.POST);
            request.AddHeader("Authorization:Basic", PrivateKey);
            request.AddHeader("content-type", "application/json");
            request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);



            IRestResponse response = client.Execute(request);




            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                TodoPuntosLogin data = JsonConvert.DeserializeObject<TodoPuntosLogin>(response.Content);
                return data;
            }

            return null;

        }

        public ArcadialRootAPI<InscriptionDTO> Inscription(InscriptionDTO inscription,string Host)
        {
            string BaseUrl = Host + "/api/servicios/venta";


            ArcadialRootAPI<InscriptionDTO> reference = null;
            try
            {



                var client = new RestClient(BaseUrl)
                {

                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/json");
               


                string JsonBody = JsonConvert.SerializeObject(inscription);
                request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);


                IRestResponse response = client.Execute(request);


                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    reference = JsonConvert.DeserializeObject<ArcadialRootAPI<InscriptionDTO>>(response.Content);

                   

                }
             
            }
            catch (Exception e)
            {
               // _Utils._Utilities.AddLog2("Error al generar la venta en Arcadial" + SaleOrder.folio);
                //_Utils._Utilities.AddLog2(e.Message);
                //_Utils._Utilities.AddLog2(e.InnerException?.Message);
            }
        
            return reference;
        }

        public ArcadialRootAPI<AccountDTO> GetAccount(string Host, string search, string storeId)
        {
            string BaseUrl = Host + " /loyalty/inscription ";
            ArcadialRootAPI<AccountDTO> Account = null;

            try
            {
                var client = new RestClient(BaseUrl)
                {

                    Timeout = -1
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/json");
                string JsonBody = JsonConvert.SerializeObject(new { search,storeId  });
                request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);


                IRestResponse response = client.Execute(request);
                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    Account = JsonConvert.DeserializeObject<ArcadialRootAPI<AccountDTO>>(response.Content);
                }

            }
            catch (Exception e)
            {
                // _Utils._Utilities.AddLog2("Error al generar la venta en Arcadial" + SaleOrder.folio);
                //_Utils._Utilities.AddLog2(e.Message);
                //_Utils._Utilities.AddLog2(e.InnerException?.Message);
            }

            return Account;

        }
    }
}
