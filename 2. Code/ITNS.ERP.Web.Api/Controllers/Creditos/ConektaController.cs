using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos;
using ITNS.ERP.Web.Api.ViewModels.Creditos;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using ITNS.ERP.Web.Api.ViewModels.Creditos.Pagos;
using System.Globalization;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.Helpers.Conekta;
using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Data;
using static ITNS.ERP.Services.Credit.Services.ConektaService;
using ITNS.ERP.Services;
using System.Data.Entity;
using ITNS.ERP.Web.Api.Helpers;
using System.Threading;
using System.Transactions;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/Conekta")]
    public class ConektaController : BaseAPIController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreOrdenDePago> _CreOrdenDePagoRepository;
        private readonly IEntityBaseRepository<Cre_ConektaTransacciones> _CreConektaTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_ConektaLog> _CreConektaLogRepository;
        private readonly IEntityBaseRepository<Cre_ConektaConfig> _CreConektaConfigRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;

        private readonly IPagoServices _PagoServices;
        private readonly IConektaService _ConektaService;

        #endregion

        #region Constructor
        public ConektaController(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreOrdenDePago> CreOrdenDePagoRepository
            , IEntityBaseRepository<Cre_ConektaTransacciones> CreConektaTransaccionesRepository
            , IEntityBaseRepository<Cre_ConektaLog> CreConektaLogRepository
            , IEntityBaseRepository<Cre_ConektaConfig> CreConektaConfigRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IConektaService ConektaService
            , IPagoServices PagoService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreClienteRepository = CreClienteRepository;
            _CreOrdenDePagoRepository = CreOrdenDePagoRepository;
            _CreConektaTransaccionesRepository = CreConektaTransaccionesRepository;
            _CreConektaLogRepository = CreConektaLogRepository;
            _CreConektaConfigRepository = CreConektaConfigRepository;
            _CreParametrosRepository = CreParametrosRepository;

            _ConektaService = ConektaService;
            _PagoServices = PagoService;
        }
        #endregion

        #region Actions

        #region Config

        [HttpGet]
        [Route("GetConfig")]
        public async Task<HttpResponseMessage> GetCreParametros()
        {
            try
            {
                var DataConfig = _CreConektaConfigRepository.All.ToList();
                return Request.CreateResponse(HttpStatusCode.OK, DataConfig);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        [HttpPost]
        [Route("AddConfig")]
        public async Task<HttpResponseMessage> AddConfig(string Nombre, string Valor,bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                Cre_ConektaConfig Config = new Cre_ConektaConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreConektaConfigRepository.Add(Config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPut]
        [Route("EditConfig")]
        public async Task<HttpResponseMessage> EditConfig(int ConfigId,string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                var DataConfig = _CreConektaConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;

                _CreConektaConfigRepository.Edit(DataConfig);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpDelete]
        [Route("DeleteConfig")]
        public async Task<HttpResponseMessage> DeleteConfig(int ConfigId)
        {
            try
            {
                var config = _CreConektaConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreConektaConfigRepository.Delete(config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion

        #region Get

        [HttpGet]
        [Route("GetEmailsInvalid")]
        public async Task<HttpResponseMessage> GetEmailsInvalid()
        {
            try
            {
                var Emails = _CreClienteRepository.GetAll()
                                      .AsNoTracking()
                                      .ToList() 
                                      .Select(x => x.Email);

                var invalidEmails = Emails
                                    .Where(email => email != null && !Utilities.ValidateEmail(email))
                                    .ToList();
                return Request.CreateResponse(HttpStatusCode.OK, invalidEmails);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene la orden de pago de un crédito. Si el crédito no tiene una orden de pago o si esta ha expirado,
        /// se generará una nueva orden.
        /// </summary>
        /// <param name="CreditoId"></param>
        /// <param name="Monto"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetOrderPayment")]
        public async Task<HttpResponseMessage> CreateOrderPaymentNuevo(int CreditoId, decimal Monto)
        {
            try
            {
                var response = _ConektaService.CreateOrderPaymentNuevo(CreditoId,Monto, CurrentUserId);
                var contentString = await response.Content.ReadAsStringAsync();
             
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{contentString}");
                }
                var jsonResponse = JsonConvert.DeserializeObject<List<string>>(contentString);

                var NumRefer = jsonResponse[0];
                var FechaExp = jsonResponse[1];
                var MontoPagar = jsonResponse[2];
                return Request.CreateResponse(HttpStatusCode.OK, new { NumRefer, FechaExp, MontoPagar });
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtine link de pago de un credito a traves del sistema de Conekta
        /// </summary>s
        /// <param name="CreditoId"></param>s
        /// <param name="Monto"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetPaymentLink")]
        public async Task<HttpResponseMessage> GetPaymentLink(int CreditoId, decimal Monto)
        {
            try
            {
                var response = _ConektaService.CreatePaymentLink(CreditoId, Monto, CurrentUserId);

                return Request.CreateResponse(HttpStatusCode.OK,response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }


        /// <summary>
        /// Obtiene la Clabe SPEI para crédito,la cual tiene tiempo de validez determinado.
        /// </summary>
        /// <param name="CreditoId"></param>
        /// <param name="Monto"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetClabeSPEI")]
        public async Task<HttpResponseMessage> GetClabeSPEI(int CreditoId,decimal Monto)
        {
            try
            {
                var response = _ConektaService.CreateClabeSPEI(CreditoId, Monto, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK,response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtienes un token de unico uso.
        /// </summary>
        /// <param name="CreditoId"></param>
        /// <param name="Monto"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetToken")]
        public async Task<HttpResponseMessage> GetToken(int CreditoId)
        {
            try
            {
                var response = _ConektaService.CreateTokenConekta(CreditoId, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene una lista de las últimas transacciones en Conekta.
        /// </summary>
        /// <param name="Reference"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetListTransactions")]
        public async Task<HttpResponseMessage> GetListTransactions(string Reference)
        {
            try
            {
                var response = _ConektaService.GetListTransactions(Reference, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene una lista de ordenes según un límite definido
        /// </summary>
        /// <param name="Limit"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetListOrders")]
        public async Task<HttpResponseMessage> GetListOrders(int Limit)
        {
            try
            {
                var response = _ConektaService.GetListOrders(Limit, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene detalles de una orden específica por su OrderId
        /// </summary>
        /// <param name="OrderId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetOrderByOrderId")]
        public async Task<HttpResponseMessage> GetOrderByOrderId(string OrderId)
        {
            try
            {
                var response = _ConektaService.GetOrdersByOrderId(OrderId, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion

        #region Post
        /// <summary>
        /// Enviar Link de pago por email a travez del sistema de Conekta
        /// </summary>
        /// <param name="Email"></param>
        /// <param name="PaymentLinkId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendPaymentLinkEmail")]
        public async Task<HttpResponseMessage> SendPaymentLinkEmail(string Email, string PaymentLinkId)
        {
            try
            {
                var response = _ConektaService.SendPaymentLinkByEmail(Email, PaymentLinkId, CurrentUserId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Crea un plan de suscripción en conekta.
        /// </summary>
        /// <param name="NombrePlan"></param>
        /// <param name="MontoPlan"></param>
        /// <param name="TipoPlan"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreatePlan")]
        public async Task<HttpResponseMessage> CreatePlan(string NombrePlan,decimal MontoPlan, ConektaPlanType TipoPlan)
        {
            try
            {
                var response = _ConektaService.CreatePlan(NombrePlan,MontoPlan,TipoPlan, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Suscribe un credito a un plan especifico en conekta
        /// </summary>
        /// <param name="CreditoId"></param>
        /// <param name="TokenId"></param>
        /// <param name="PlanId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SubscribeToaPlan")]
        public async Task<HttpResponseMessage> SubscribeToaPlan(int CreditoId, string TokenId, string PlanId)
        {
            try
            {
                var response = _ConektaService.SubscribeToaPlan(CreditoId, TokenId, PlanId, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Crea un cliente en Conekta y devuelve el id unico del cliente creado.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateClient")]
        public async Task<HttpResponseMessage> CreateClient(int ClienteId)
        {
            try
            {
                var response = _ConektaService.CreateClient(ClienteId, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Crea un cliente tokenizado en Conekta y devuelve el id unico del cliente creado.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <param name="TokenId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateClientTokenizer")]
        public async Task<HttpResponseMessage> CreateClientTokenizer(int ClienteId,string TokenId)
        {
            try
            {
                var response = _ConektaService.CreateClientTokenizer(ClienteId, TokenId, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Crea una orden de pago con tarjeta de credito o debito para un cliente que ha sido previamente tokenizado.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <param name="Monto"></param>
        /// <param name="CustomerId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateOrderPaymentCard")]
        public async Task<HttpResponseMessage> CreateOrderPaymentCard(int ClienteId, decimal Monto,string CustomerId)
        {
            try
            {
                var response = _ConektaService.CreateOrderPaymentCard(ClienteId, Monto, CustomerId, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Recibe y procesa la respuesta de una orden de pago de Conekta.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        [Route("WebHook")]
        public async Task<HttpResponseMessage> WebhookHandler()
        {
            var CancellationToken = new CancellationTokenSource(TimeSpan.FromSeconds(10));


            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();

            var reader = new StreamReader(Request.Content.ReadAsStreamAsync().Result);
            var body = await reader.ReadToEndAsync();
            dynamic data = JObject.Parse(body);
            string Type = data.type;

            string KeyWebHook = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "KeyWebHookPROD").Valor);
            try
            {
                var Signature = Request.Headers.GetValues("DIGEST").FirstOrDefault();
                switch (Type)
                {
                    case "order.pending_payment":

                        if (await VerifySignature(KeyWebHook, body, Signature))
                        {
                            ResponseWebHookVM responseData = JsonConvert.DeserializeObject<ResponseWebHookVM>(body);
                            int CreditoId = int.Parse(responseData.Data.Object.Metadata.datos_extra.Replace("CreditoId:", ""));

                            ConektaTransacciones.AddConektaTransaccionesWebHook(responseData, CreditoId, 1, Cre_TransaccionesConekta.RecepcionCodigoPagoEfectivo, true);
                            ConektaLogRequest.AddConektaLog($"Request{body}",1);
                            ConektaLogResponse.AddConektaLog($"Response:{HttpStatusCode.OK.ToString()}", 1);

                            try
                            {
                                _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                                _CreConektaLogRepository.Add(ConektaLogRequest);
                                _CreConektaLogRepository.Add(ConektaLogResponse);
                                _unitOfWork.Commit();
                                return Request.CreateResponse(HttpStatusCode.OK);
                            }
                            catch (Exception ex)
                            {

                                throw new Exception(ex.Message);
                            }
                            break;
                        }
                        else
                        {
                            return Request.CreateResponse(HttpStatusCode.Unauthorized);
                        }
                    case "order.paid":

                        if (await VerifySignature(KeyWebHook, body, Signature))
                        {
                            try
                            {
                                int PagoServiceResult = 0;

                                    ResponseWebHookVM responseDataPaid = JsonConvert.DeserializeObject<ResponseWebHookVM>(body);

                                    string NumOrden = responseDataPaid.Data.Object.Charges.Data.FirstOrDefault().Order_Id;
                                    if (CancellationToken.IsCancellationRequested)
                                    {
                                        throw new Exception($"{HttpStatusCode.BadRequest.ToString()}La solicitud fue cancelada debido a un timeout de 10 seg");
                                    }

                                    var OrdenesPago = _CreOrdenDePagoRepository.GetSingle(x => x.NumeroOrden == NumOrden);
                                    if (OrdenesPago == null)
                                        return Request.CreateResponse(HttpStatusCode.OK);

                                    int CreditoId = int.Parse(responseDataPaid.Data.Object.Metadata.datos_extra.Replace("CreditoId:", ""));

                                    decimal MontoRecibidos = responseDataPaid.Data.Object.Amount / 100m;

                                    var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                                    if (CreditoData == null)
                                        return Request.CreateResponse(HttpStatusCode.InternalServerError, $"{Resource.AnUnexpectedError}:{nameof(CreditoData)}:{CreditoData}");

                                    if (CreditoData.OrdenesDePago.Any(x => x.NumeroOrden == NumOrden && x.Estatus == EstatusOrdenPago.Pagada))
                                        return Request.CreateResponse(HttpStatusCode.OK);

                                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                                {
                                    PagoServiceResult = _PagoServices.RegistrarPagoSTP(CreditoId, MontoRecibidos, CanalPago.Conekta, 1);
                                    bool PagoExitoso = PagoServiceResult > 0;
                                    if (!PagoExitoso)
                                    {
                                        throw new Exception($"{HttpStatusCode.BadRequest.ToString()}{Resource.NotFound}:{nameof(PagoExitoso)}:{PagoExitoso}");
                                    }

                                    int OrdenPagoId = CreditoData.OrdenesDePago.Where(x => x.NumeroOrden == NumOrden && x.Estatus == EstatusOrdenPago.Activa).Select(x => x.Id).FirstOrDefault();
                                    var ActualizarOrdenDePago = CreditoData.OrdenesDePago.FirstOrDefault(x => x.Id == OrdenPagoId);


                                    if (ActualizarOrdenDePago == null)
                                        throw new Exception(HttpStatusCode.InternalServerError.ToString());

                                    //Editar OrdenPago
                                    ActualizarOrdenDePago.Estatus = EstatusOrdenPago.Pagada;
                                    ActualizarOrdenDePago.Modified_Date = DateTime.Now;
                                    ActualizarOrdenDePago.Modified_User = 1;

                                    ConektaTransacciones.AddConektaTransaccionesWebHook(responseDataPaid, CreditoId, 1, Cre_TransaccionesConekta.RecepcionPagoEfectivo, true);
                                    ConektaLogRequest.AddConektaLog($"Reuqest:{body}", 1);
                                    ConektaLogResponse.AddConektaLog($"Response:{HttpStatusCode.OK.ToString()}", 1);


                                    try
                                    {
                                        _CreOrdenDePagoRepository.Edit(ActualizarOrdenDePago);
                                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                                        _CreConektaLogRepository.Add(ConektaLogRequest);
                                        _CreConektaLogRepository.Add(ConektaLogResponse);
                                        _unitOfWork.Commit();
                                        if (CancellationToken.IsCancellationRequested)
                                        {
                                            throw new Exception($"{HttpStatusCode.BadRequest.ToString()}La solicitud fue cancelada debido a un timeout de 10 seg");
                                        }
                                        scope.Complete();

                                    }
                                    catch (Exception ex)
                                    {

                                        throw new Exception(ex.Message);
                                    }

                                }
                                _ = Task.Run(() => RunOperationPayments(PagoServiceResult, MontoRecibidos));
                                return Request.CreateResponse(HttpStatusCode.OK);
                                break;

                            }
                            catch (Exception ex)
                            {
                                throw new Exception($"{ex.Message}");
                            }
                        }
                        else
                        {
                            return Request.CreateResponse(HttpStatusCode.Unauthorized);
                        }

                    case "order.expired":

                        if (await VerifySignature(KeyWebHook, body, Signature))
                        {
                            ResponseWebHookVM responseDataExpired = JsonConvert.DeserializeObject<ResponseWebHookVM>(body);
                            string NumOrden2 = responseDataExpired.Data.Object.Charges.Data.FirstOrDefault().Order_Id;

                            var OrdenesPago = _CreOrdenDePagoRepository.GetSingle(x => x.NumeroOrden == NumOrden2);
                            if (OrdenesPago == null)
                                return Request.CreateResponse(HttpStatusCode.OK);

                            string NumOrdenExpired = responseDataExpired.Data.Object.Charges.Data.FirstOrDefault().Order_Id;

                            int CreditoIdExpired = int.Parse(responseDataExpired.Data.Object.Metadata.datos_extra.Replace("CreditoId:", ""));

                            var CreditoDataExpired = _CreCreditoRepository.GetSingle(x => x.Id == CreditoIdExpired);
                            if (CreditoDataExpired == null)
                                return Request.CreateResponse(HttpStatusCode.OK);


                            var OrdenDePaagoActualizarExpired = CreditoDataExpired.OrdenesDePago.FirstOrDefault(x => x.NumeroOrden == NumOrden2 && x.Estatus == EstatusOrdenPago.Activa);
                            if (OrdenDePaagoActualizarExpired == null)
                                return Request.CreateResponse(HttpStatusCode.OK);


                            //EditarOrdenPago
                            OrdenDePaagoActualizarExpired.Estatus = EstatusOrdenPago.Vencida;
                            OrdenDePaagoActualizarExpired.Modified_Date = DateTime.Now;
                            OrdenDePaagoActualizarExpired.Modified_User = 1;

                            ConektaTransacciones.AddConektaTransaccionesWebHook(responseDataExpired, CreditoIdExpired, 1, Cre_TransaccionesConekta.RecepcionPagoExpirado, true);
                            ConektaLogRequest.AddConektaLog($"Request:{body}", 1);
                            ConektaLogResponse.AddConektaLog($"Response{HttpStatusCode.OK.ToString()}", 1);

                            try
                            {
                                _CreOrdenDePagoRepository.Edit(OrdenDePaagoActualizarExpired);
                                _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                                _CreConektaLogRepository.Add(ConektaLogRequest);
                                _CreConektaLogRepository.Add(ConektaLogResponse);
                                _unitOfWork.Commit();
                                return Request.CreateResponse(HttpStatusCode.OK);

                            }
                            catch (Exception ex)
                            {

                                throw new Exception(ex.Message);
                            }
                            break;
                        }
                        else
                        {
                            return Request.CreateResponse(HttpStatusCode.Unauthorized);
                        }
                    default:
                        return Request.CreateResponse(HttpStatusCode.OK);


                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (body != null)
                    {
                        ResponseWebHookVM response = JsonConvert.DeserializeObject<ResponseWebHookVM>(body);
                        if (response.Data.Object.Metadata == null || response.Data.Object.Metadata.datos_extra == null || !response.Data.Object.Metadata.datos_extra.StartsWith("CreditoId:"))
                        {
                            return Request.CreateResponse(HttpStatusCode.OK);
                        }
                        int CreditoId = int.Parse(response.Data.Object.Metadata.datos_extra.Replace("CreditoId:", ""));
                        Cre_TransaccionesConekta? Tipo = null;
                        switch (Type)
                        {
                            case"order.pending_payment":
                                Tipo = Cre_TransaccionesConekta.RecepcionCodigoPagoEfectivo;
                                break;

                            case "order.paid":
                                Tipo = Cre_TransaccionesConekta.RecepcionPagoEfectivo;
                                break;

                            default:
                                Tipo = Cre_TransaccionesConekta.RecepcionPagoExpirado;
                                break;
                        }

                        ConektaTransacciones.AddConektaTransaccionesWebHook(response, CreditoId, 1, Tipo.Value,false);
                        ConektaLogRequest.AddConektaLog($"Request:{body}", 1);
                        ConektaLogResponse.AddConektaLog($"Response:Error:{ex.Message}", 1);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _unitOfWork.Commit();

                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }

            }


        }



        [HttpPost]
        [AllowAnonymous]
        [Route("ReceiptPayments")]
        public async Task<HttpResponseMessage> ReceiptPayments()
        {
            string KeyWebHook = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "KeyWebHookPROD").Valor);
            var reader = new StreamReader(Request.Content.ReadAsStreamAsync().Result);
            var body = await reader.ReadToEndAsync();
            var Signature = Request.Headers.GetValues("DIGEST").FirstOrDefault();

            if (await VerifySignature(KeyWebHook, body, Signature))
            {
                bool EnableConektaCash = _CreParametrosRepository.GetSingle(x => x.Nombre == "EnableOxxoPay" && x.Categoria == "EnableServicios").Activo;
                return Request.CreateResponse(HttpStatusCode.OK, new { payable = EnableConektaCash });

            }
            else
            {
                return Request.CreateResponse(HttpStatusCode.OK, new { payable = false });
            }


        }
        [HttpPost]
        [AllowAnonymous]
        [Route("WebHookConekta")]
        public async Task<HttpResponseMessage> WebHookConekta()
        {
            var CancellationToken = new CancellationTokenSource(TimeSpan.FromSeconds(10));


            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();

            var reader = new StreamReader(Request.Content.ReadAsStreamAsync().Result);
            var body = await reader.ReadToEndAsync();
            dynamic data = JObject.Parse(body);
            string Type = data.type;

            string KeyWebHook = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "KeyWebHookConektaSandBox").Valor);
            try
            {
                var Signature = Request.Headers.GetValues("DIGEST").FirstOrDefault();
                switch (Type)
                {
                    case "charge.paid":

                        if (await VerifySignature(KeyWebHook, body, Signature))
                        {
                            try
                            {
                                int PagoServiceResult = 0;

                                ResponseLinkPaymentVM responseDataPaid = JsonConvert.DeserializeObject<ResponseLinkPaymentVM>(body);

                                string LinkPaymentId = responseDataPaid.data.@object.channel.checkout_request_id;
                                if (CancellationToken.IsCancellationRequested)
                                {
                                    throw new Exception($"{HttpStatusCode.BadRequest.ToString()}La solicitud fue cancelada debido a un timeout de 10 seg");
                                }

                                //var OrdenesPago = _CreOrdenDePagoRepository.GetSingle(x => x.NumeroOrden == NumOrden);
                                //if (OrdenesPago == null)
                                //    return Request.CreateResponse(HttpStatusCode.OK);

                                int CreditoId = 1970;

                                decimal MontoRecibidos = responseDataPaid.data.@object.amount / 100m;

                                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                                if (CreditoData == null)
                                    return Request.CreateResponse(HttpStatusCode.InternalServerError, $"{Resource.AnUnexpectedError}:{nameof(CreditoData)}:{CreditoData}");

                                //if (CreditoData.OrdenesDePago.Any(x => x.NumeroOrden == NumOrden && x.Estatus == EstatusOrdenPago.Pagada))
                                //    return Request.CreateResponse(HttpStatusCode.OK);

                                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                                {
                                    PagoServiceResult = _PagoServices.RegistrarPagoSTP(CreditoId, MontoRecibidos, CanalPago.Conekta, 1);
                                    bool PagoExitoso = PagoServiceResult > 0;
                                    if (!PagoExitoso)
                                    {
                                        throw new Exception($"{HttpStatusCode.BadRequest.ToString()}{Resource.NotFound}:{nameof(PagoExitoso)}:{PagoExitoso}");
                                    }

                                    //int OrdenPagoId = CreditoData.OrdenesDePago.Where(x => x.NumeroOrden == NumOrden && x.Estatus == EstatusOrdenPago.Activa).Select(x => x.Id).FirstOrDefault();
                                    //var ActualizarOrdenDePago = CreditoData.OrdenesDePago.FirstOrDefault(x => x.Id == OrdenPagoId);


                                    //if (ActualizarOrdenDePago == null)
                                    //    throw new Exception(HttpStatusCode.InternalServerError.ToString());

                                    ////Editar OrdenPago
                                    //ActualizarOrdenDePago.Estatus = EstatusOrdenPago.Pagada;
                                    //ActualizarOrdenDePago.Modified_Date = DateTime.Now;
                                    //ActualizarOrdenDePago.Modified_User = 1;

                                    ConektaTransacciones.AddConektaTransaccionesWebHookLinkPayment(responseDataPaid, CreditoId, 1, Cre_TransaccionesConekta.RecepcionLinkPago, true);
                                    ConektaLogRequest.AddConektaLog($"Reuqest:{body}", 1);
                                    ConektaLogResponse.AddConektaLog($"Response:{HttpStatusCode.OK.ToString()}", 1);


                                    try
                                    {
                                        //_CreOrdenDePagoRepository.Edit(ActualizarOrdenDePago);
                                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                                        _CreConektaLogRepository.Add(ConektaLogRequest);
                                        _CreConektaLogRepository.Add(ConektaLogResponse);
                                        _unitOfWork.Commit();
                                        if (CancellationToken.IsCancellationRequested)
                                        {
                                            throw new Exception($"{HttpStatusCode.BadRequest.ToString()}La solicitud fue cancelada debido a un timeout de 10 seg");
                                        }
                                        scope.Complete();

                                    }
                                    catch (Exception ex)
                                    {

                                        throw new Exception(ex.Message);
                                    }

                                }
                                _ = Task.Run(() => RunOperationPayments(PagoServiceResult,MontoRecibidos));
                                return Request.CreateResponse(HttpStatusCode.OK);
                                break;

                            }
                            catch (Exception ex)
                            {
                                throw new Exception($"{ex.Message}");
                            }
                        }
                        else
                        {
                            return Request.CreateResponse(HttpStatusCode.Unauthorized);
                        }

                    default:
                        return Request.CreateResponse(HttpStatusCode.OK);


                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (body != null)
                    {
                        ResponseLinkPaymentVM response = JsonConvert.DeserializeObject<ResponseLinkPaymentVM>(body);
                        //if (response.Data.Object.Metadata == null || response.Data.Object.Metadata.datos_extra == null || !response.Data.Object.Metadata.datos_extra.StartsWith("CreditoId:"))
                        //{
                        //    return Request.CreateResponse(HttpStatusCode.OK);
                        //}
                        //int CreditoId = int.Parse(response.Data.Object.Metadata.datos_extra.Replace("CreditoId:", ""));
                        //Cre_TransaccionesConekta? Tipo = null;
                        //switch (Type)
                        //{
                        //    case "order.pending_payment":
                        //        Tipo = Cre_TransaccionesConekta.RecepcionCodigoPagoEfectivo;
                        //        break;

                        //    case "order.paid":
                        //        Tipo = Cre_TransaccionesConekta.RecepcionPagoEfectivo;
                        //        break;

                        //    default:
                        //        Tipo = Cre_TransaccionesConekta.RecepcionPagoExpirado;
                        //        break;
                        //}
                        int CreditoId = 1970;

                        ConektaTransacciones.AddConektaTransaccionesWebHookLinkPayment(response, CreditoId, 1, Cre_TransaccionesConekta.RecepcionLinkPago, false);
                        ConektaLogRequest.AddConektaLog($"Request:{body}", 1);
                        ConektaLogResponse.AddConektaLog($"Response:Error:{ex.Message}", 1);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _unitOfWork.Commit();

                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }

            }


        }

        #endregion

        #endregion

        #region Privates


        private static async Task<bool> VerifySignature(string clavePublicaPEM, string mensaje, string firma)
        {
            try
            {
                if (!clavePublicaPEM.Contains("-----BEGIN PUBLIC KEY-----") || !clavePublicaPEM.Contains("-----END PUBLIC KEY-----"))
                {
                    throw new ArgumentException("La clave pública PEM no contiene las etiquetas correctas.");
                }

                clavePublicaPEM = clavePublicaPEM.Replace("-----BEGIN PUBLIC KEY-----", "")
                                                .Replace("-----END PUBLIC KEY-----", "")
                                                .Replace("\n", "")
                                                .Replace("\r", "")
                                                .Trim();

                byte[] clavePublicaBytes = Convert.FromBase64String(clavePublicaPEM);
                RSAParameters rsaParams;
                using (var reader = new StringReader("-----BEGIN PUBLIC KEY-----\n" + Convert.ToBase64String(clavePublicaBytes) + "\n-----END PUBLIC KEY-----"))
                {
                    var pemReader = new PemReader(reader);
                    var publicKey = (AsymmetricKeyParameter)pemReader.ReadObject();
                    var rsaKeyParameters = (RsaKeyParameters)publicKey;
                    rsaParams = DotNetUtilities.ToRSAParameters(rsaKeyParameters);
                }

                using (var rsa = new RSACryptoServiceProvider())
                {
                    rsa.ImportParameters(rsaParams);
                    byte[] firmaBytes = Convert.FromBase64String(firma);
                    byte[] mensajeBytes = Encoding.UTF8.GetBytes(mensaje);
                    return rsa.VerifyData(mensajeBytes, CryptoConfig.MapNameToOID("SHA256"), firmaBytes);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocurrió un error: " + ex.Message);
                return false;
            }
        }

        private async void RunOperationPayments(int CreditoId,decimal Monto)
        {
            using (ERPContext _Context = new ERPContext())
            {
                await _PagoServices.RunSTPOperationPayments(_Context, CreditoId,CanalPago.Conekta,Monto);
            }
        }


        #endregion


    }

}
