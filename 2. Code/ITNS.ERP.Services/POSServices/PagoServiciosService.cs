using ITNS.ERP.Services.POSServices.Dtos.Arcadial;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace ITNS.ERP.Services.POSServices
{
    public interface IPagoServiciosService
    {
        ArcadialRootAPI<CatalogDTO> Get_Services(string UserName, string Password, string Host);
        ArcadialRootAPI<ResponseSaleOrdeDTO> Create_SalesOrder(RequestSaleOrdeDTO SaleOrder, string UserName, string Password, string Host);
        ArcadialRootAPI<ResponseSaleOrdeDTO> FindTransaccion(RequestSaleOrdeDTO SaleOrder, string UserName, string Password, string Host, string JsonBody="");

    }
    public class  PagoServiciosService : IPagoServiciosService
    {
        public ArcadialRootAPI<CatalogDTO> Get_Services(string UserName, string Password, string Host)
        {

            string BaseUrl=Host + "/api/servicios/catalogo";

            

            ArcadialRootAPI<CatalogDTO> Services = null;

    
      
            try
            {
                var client = new RestClient(BaseUrl)
                {
                    Timeout = -1
                };
                var request = new RestRequest(Method.GET);
                request.AddHeader("content-type", "application/json");
                string securityDataB64 = Convert.ToBase64String(Encoding.ASCII.GetBytes(UserName + ":" + Password));
                request.AddHeader("Authorization", "Basic " + securityDataB64);


                IRestResponse response = client.Execute(request);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    Services = JsonConvert.DeserializeObject<ArcadialRootAPI<CatalogDTO>>(response.Content);

                    if (!Services.Success)
                        return null;
                }
            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Arcadial, Error al obtener catalogo de servicios");
                _Utils._Utilities.AddLog2(e.Message);
                _Utils._Utilities.AddLog2(e.InnerException?.Message);

            }
            returndata:
            return Services;
        }

        public ArcadialRootAPI<ResponseSaleOrdeDTO> Create_SalesOrder(RequestSaleOrdeDTO SaleOrder, string UserName, string Password, string Host)
        {
            string BaseUrl = Host + "/api/servicios/venta";
            

            ArcadialRootAPI< ResponseSaleOrdeDTO> reference = null;
            try
            {



                var client = new RestClient(BaseUrl)
                {
                    
                    Timeout = 30000//30 segundos
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/json");
                string securityDataB64 = Convert.ToBase64String(Encoding.ASCII.GetBytes(UserName + ":" + Password));
                request.AddHeader("Authorization", "Basic " + securityDataB64);



                SaleOrder.monto = decimal.Round(SaleOrder.monto, 0);

                string JsonBody = JsonConvert.SerializeObject(SaleOrder);

                _Utils._Utilities.AddLog2("Arcadial: Venta Json Request");
                _Utils._Utilities.AddLog2(JsonBody);


                request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);


                Stopwatch timeMeasure = new Stopwatch();
                timeMeasure.Start();
                DateTime FechaHoraInicio = DateTime.Now;


                IRestResponse response = client.Execute(request);

                _Utils._Utilities.AddLog2("Arcadial: Venta Json Response");
                _Utils._Utilities.AddLog2(response.Content);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    reference=JsonConvert.DeserializeObject<ArcadialRootAPI<ResponseSaleOrdeDTO>>(response.Content);

                    
                    if (timeMeasure.Elapsed.TotalSeconds < 62 &&
                        (reference.Data.VentaResponse.Respuesta.codigoRespuesta == 66 ||
                        reference.Data.VentaResponse.Respuesta.codigoRespuesta == 67))
                    {
                        reference = Reintentos(timeMeasure, JsonBody, UserName, Password, Host);
                    }
                    
                }
                else
                {
                    _Utils._Utilities.AddLog2("Error al generar la venta en Arcadial" + SaleOrder.folio);
                    _Utils._Utilities.AddLog2(response?.Content);
                    string String_StatusCode=response.StatusCode.ToString();

                  if (timeMeasure.Elapsed.TotalSeconds < 62 && 
                    (String_StatusCode =="0"|| String_StatusCode=="408" || String_StatusCode=="502" || String_StatusCode=="566"))
                    {
                        reference = Reintentos(timeMeasure, JsonBody, UserName, Password, Host);
                        goto _return;
                    }
                        reference = new ArcadialRootAPI<ResponseSaleOrdeDTO>
                        {
                            Success = false,
                            Message = response.Content,
                            Data = new ResponseSaleOrdeDTO()
                            {
                                VentaResponse = new VentaResponse()
                                {
                                    Respuesta = new Respuesta()
                                    {
                                        codigoRespuesta = -1111
                                    }
                                }
                            }
                        };
                }
            }
            catch (Exception e)
            {
                _Utils._Utilities.AddLog2("Error al generar la venta en Arcadial"+ SaleOrder.folio);
                _Utils._Utilities.AddLog2(e.Message);
                _Utils._Utilities.AddLog2(e.InnerException?.Message);
            }
            _return:
            return reference;
        }
        private ArcadialRootAPI<ResponseSaleOrdeDTO> Reintentos(Stopwatch timeMeasure,string JsonBody, string UserName, string Password, string Host)
        {
         
            ArcadialRootAPI<ResponseSaleOrdeDTO> reference = null;
   

            while (timeMeasure.Elapsed.TotalSeconds < 63)
            {

                //_Utils._Utilities.AddLog2("en while =>"+ timeMeasure.Elapsed.TotalSeconds);
                try
                {
                    reference = FindTransaccion(null, UserName, Password, Host, JsonBody);
                    if (reference.Success && reference.Data.VentaResponse.Respuesta.codigoRespuesta == 0)
                        break;

                    
                }
                catch
                {
                 
                }
                Thread.Sleep(2000);
            }
        
            timeMeasure.Stop();
            return reference;
        }

        public ArcadialRootAPI<ResponseSaleOrdeDTO> FindTransaccion(RequestSaleOrdeDTO SaleOrder, string UserName, string Password, string Host, string JsonBody="")
        {
            string BaseUrl = Host + "/api/servicios/consulta";


            ArcadialRootAPI<ResponseSaleOrdeDTO> reference = null;
            try
            {
                var client = new RestClient(BaseUrl)
                {
                    Timeout = 30000//30 segundos
                };
                var request = new RestRequest(Method.POST);
                request.AddHeader("content-type", "application/json");
                string securityDataB64 = Convert.ToBase64String(Encoding.ASCII.GetBytes(UserName + ":" + Password));
                request.AddHeader("Authorization", "Basic " + securityDataB64);



                if(string.IsNullOrEmpty(JsonBody))
                    JsonBody = JsonConvert.SerializeObject(SaleOrder);



                request.AddParameter("application/json", JsonBody, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                _Utils._Utilities.AddLog2("Response reintento");
                _Utils._Utilities.AddLog2(response?.Content);


                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    //_Utils._Utilities.AddLog2("Response reintento");
                    //_Utils._Utilities.AddLog2(response.Content);
                    reference = JsonConvert.DeserializeObject<ArcadialRootAPI<ResponseSaleOrdeDTO>>(response.Content);
                }
                else
                {
                        reference = new ArcadialRootAPI<ResponseSaleOrdeDTO>
                        {
                            Success = false,
                            Message = response.Content,
                            Data = new ResponseSaleOrdeDTO()
                            {
                                VentaResponse = new VentaResponse()
                                {
                                    Respuesta = new Respuesta()
                                    {
                                        codigoRespuesta = -1111
                                    }
                                }
                            }
                        };

                       
                    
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
