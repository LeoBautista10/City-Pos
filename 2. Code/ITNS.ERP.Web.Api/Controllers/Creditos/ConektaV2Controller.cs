using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Api.Helpers;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.ConektaEfectivo;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.ConektaTarjeta;
using ITNS.ERP.Web.Api.ViewModels.Creditos.ConektaV2;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/ConektaV2")]

    public class ConektaV2Controller : BaseAPIController
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_ConektaTarjetaConfig> _CreConektaTarjetaConfigRepository;
        private readonly IEntityBaseRepository<Cre_ConektaEfectivoConfig> _CreConektaEfectivoConfigRepository;

        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;

        private readonly IConektaTarjetaService _ConektaTarjetaService;
        private readonly IConektaEfectivoService _ConektaEfectivoService;

        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;

        private readonly IEntityBaseRepository<Cre_ConektaTarjetaOrdenDePago> _CreConektaTarjetaOrdenDePagoRepository;
        private readonly IEntityBaseRepository<Cre_ConektaEfectivoOrdenDePago> _CreConektaEfectivoOrdenDePagoRepository;

        private readonly IEntityBaseRepository<Cre_ConektaEfectivoReferencias> _CreConektaEfectivoReferenciasRepository;
        private readonly IEntityBaseRepository<Cre_ConektaEfectivoTransacciones> _CreConektaEfectivoTransaccionesRepository;

        private readonly IPagoServices _PagoServices;

        #endregion

        #region Constructor
        public ConektaV2Controller(
              IEntityBaseRepository<Cre_ConektaTarjetaConfig> CreConektaTarjetaConfigRepository
            , IEntityBaseRepository<Cre_ConektaEfectivoConfig> CreConektaEfectivoConfigRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Cre_ConektaTarjetaOrdenDePago> CreConektaTarjetaOrdenDePagoRepository
            , IEntityBaseRepository<Cre_ConektaEfectivoOrdenDePago> CreConektaEfectivoOrdenDePagoRepository
            , IEntityBaseRepository<Cre_ConektaEfectivoReferencias> CreConektaEfectivoReferenciasRepository
            , IEntityBaseRepository<Cre_ConektaEfectivoTransacciones> CreConektaEfectivoTransaccionesRepository
            , IConektaTarjetaService ConektaTarjetaService
            , IConektaEfectivoService ConektaEfectivoService
            , IPagoServices PagoServices
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreParametrosRepository = CreParametrosRepository;
            _CreConektaTarjetaConfigRepository = CreConektaTarjetaConfigRepository;
            _CreConektaEfectivoConfigRepository = CreConektaEfectivoConfigRepository;
            _ConektaTarjetaService = ConektaTarjetaService;
            _ConektaEfectivoService = ConektaEfectivoService;
            _CreCreditoRepository = CreCreditoRepository;
            _CreConektaTarjetaOrdenDePagoRepository = CreConektaTarjetaOrdenDePagoRepository;
            _CreConektaEfectivoOrdenDePagoRepository = CreConektaEfectivoOrdenDePagoRepository;
            _CreConektaEfectivoReferenciasRepository = CreConektaEfectivoReferenciasRepository;
            _CreConektaEfectivoTransaccionesRepository = CreConektaEfectivoTransaccionesRepository;
            _PagoServices = PagoServices;
        }

        #endregion

        #region Actions

        #region CardConfig

        [HttpGet]
        [Route("GetConfigTarjeta")]
        public async Task<HttpResponseMessage> GetCreParametros()
        {
            try
            {
                var DataConfig = _CreConektaTarjetaConfigRepository.All.ToList();
                return Request.CreateResponse(HttpStatusCode.OK, DataConfig);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        [HttpPost]
        [Route("AddConfigTarjeta")]
        public async Task<HttpResponseMessage> AddConfig(string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                Cre_ConektaTarjetaConfig Config = new Cre_ConektaTarjetaConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreConektaTarjetaConfigRepository.Add(Config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPut]
        [Route("EditConfigTarjeta")]
        public async Task<HttpResponseMessage> EditConfig(int ConfigId, string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                var DataConfig = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;
                DataConfig.Modified_User = CurrentUserId;
                DataConfig.Modified_Date = DateTime.Now;

                _CreConektaTarjetaConfigRepository.Edit(DataConfig);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpDelete]
        [Route("DeleteConfigTarjeta")]
        public async Task<HttpResponseMessage> DeleteConfig(int ConfigId)
        {
            try
            {
                var config = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreConektaTarjetaConfigRepository.Delete(config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion

        #region CardConfig

        [HttpGet]
        [Route("GetConfigEfectivo")]
        public async Task<HttpResponseMessage> GetConfigEfectivo()
        {
            try
            {
                var DataConfig = _CreConektaEfectivoConfigRepository.All.ToList();
                return Request.CreateResponse(HttpStatusCode.OK, DataConfig);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        [HttpPost]
        [Route("AddConfigEfectivo")]
        public async Task<HttpResponseMessage> AddConfigEfectivo(string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                Cre_ConektaEfectivoConfig Config = new Cre_ConektaEfectivoConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreConektaEfectivoConfigRepository.Add(Config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPut]
        [Route("EditConfigEfectivo")]
        public async Task<HttpResponseMessage> EditConfigEfectivo(int ConfigId, string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                var DataConfig = _CreConektaEfectivoConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;
                DataConfig.Modified_User = CurrentUserId;
                DataConfig.Modified_Date = DateTime.Now;

                _CreConektaEfectivoConfigRepository.Edit(DataConfig);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpDelete]
        [Route("DeleteConfigEfectivo")]
        public async Task<HttpResponseMessage> DeleteConfigEfectivo(int ConfigId)
        {
            try
            {
                var config = _CreConektaEfectivoConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreConektaEfectivoConfigRepository.Delete(config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion

        #region Card
        [HttpPost]
        [Route("CreateOrderPaymentCardToken")]
        public async Task<HttpResponseMessage> CreateOrderPaymentCardToken(string TokenId, int CreditId, decimal Amount)
        {
            try
            {
                var response = _ConektaTarjetaService.CreateOrderPayment(TokenId, CreditId, Amount, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);
            }
        }

        [HttpPost]
        [Route("CreateOrderPaymentCardTokenMSI")]
        public async Task<HttpResponseMessage> CreateOrderPaymentCardTokenMSI(string TokenId, int CreditId, decimal Amount, CuotasMensuales MonthlyInstallments)
        {
            try
            {
                var response = _ConektaTarjetaService.CreateOrderPayment(TokenId, CreditId, Amount, MonthlyInstallments, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);
            }
        }

        [HttpPost]
        [Route("GetReferencesSPEI")]
        public async Task<HttpResponseMessage> GetReferencesSPEI(int CreditId)
        {
            try
            {
                var response = _ConektaTarjetaService.GetReferences(CreditId, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);
            }
        }

        [HttpPost]
        [Route("AddCardToCustomer")]
        public async Task<HttpResponseMessage> AddCardToCustomer(string Token,int CreditId)
        {
            try
            {
                var response = _ConektaTarjetaService.AddCardToCustomer(Token, CreditId,CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);
            }
        }

        [HttpPost]
        [Route("CreateOnDemandPaymentOrder")]
        public async Task<HttpResponseMessage> CreateOnDemandPaymentOrder(int CreditId)
        {
            try
            {
                var response = _ConektaTarjetaService.CreateOnDemandPaymentOrder(CreditId, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);
            }
        }
        #endregion

        #region Cash
        [HttpGet]
        [Route("GetReferences")]
        public async Task<HttpResponseMessage> GetReferences(int CreditId)
        {
            try
            {
                var response = _ConektaEfectivoService.GetReferences(CreditId, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);
            }
        }

        [HttpGet]
        [Route("GetCustomer")]
        public async Task<HttpResponseMessage> GetCustomer(string CustomerId)
        {
            try
            {
                var response = _ConektaEfectivoService.GetCustomer(CustomerId, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);
            }
        }
        #endregion

        #region WebHooks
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

            Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();

            Cre_ConektaEfectivoTransacciones EConektaTransacciones = new Cre_ConektaEfectivoTransacciones();
            Cre_ConektaEfectivoLog EConektaLogRequest = new Cre_ConektaEfectivoLog();
            Cre_ConektaEfectivoLog EConektaLogResponse = new Cre_ConektaEfectivoLog();

            var reader = new StreamReader(Request.Content.ReadAsStreamAsync().Result);
            var body = await reader.ReadToEndAsync();
            dynamic data = JObject.Parse(body);
            string Type = data.type;

            string KeyWebHook = EncryptionService.Decrypt(_CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "KeyWebHookPROD").Valor);
            try
            {
                var Signature = Request.Headers.GetValues("DIGEST").FirstOrDefault();
                switch (Type)
                {
                    case "order.paid":

                        if (await VerifySignature(KeyWebHook, body, Signature))
                        {
                            try
                            {
                                bool EnableConektaCash = _CreParametrosRepository.GetSingle(x => x.Nombre == "EnableConektaCard" && x.Categoria == "EnableServicios").Activo;
                                if (!EnableConektaCash)
                                    return Request.CreateResponse(HttpStatusCode.OK);

                                ReponseWebHookCKVM responseDataPaidCard = JsonConvert.DeserializeObject<ReponseWebHookCKVM>(body);
                                string PaymentType = responseDataPaidCard.data.Object.Charges.Data.FirstOrDefault().Payment_Method.type;

                                //bool CheckOut = responseDataPaidCard.data.Object.Checkout != null;

                                bool CheckOut = responseDataPaidCard.data.Object.channel != null && responseDataPaidCard.data.Object.channel.segment == "Checkout";


                                //if (PaymentType == "cash" && CheckOut ==  true)
                                //{
                                //    var CashPayment = ReceivingCheckoutCash(responseDataPaidCard, body,
                                //        ConektaTransacciones, ConektaLogRequest, ConektaLogResponse, CancellationToken.Token);

                                //    return Request.CreateResponse(CashPayment.StatusCode);
                                //}
                                //if (PaymentType == "cash" && CheckOut == false)
                                //{
                                //    var CashPayment = ReceivingCash(responseDataPaidCard, body,
                                //         EConektaTransacciones, EConektaLogRequest, EConektaLogResponse, CancellationToken.Token);
                                //    return Request.CreateResponse(HttpStatusCode.OK);
                                //}
                                if ((PaymentType == "credit" || PaymentType == "debit") && CheckOut == false)
                                {
                                    var CashPayment = ReceivingCheckoutCardToken(responseDataPaidCard, body, ConektaTransacciones,
                                        ConektaLogRequest, ConektaLogResponse, CancellationToken.Token);
                                    return Request.CreateResponse(CashPayment.StatusCode);

                                }

                                var CardPayment = ReceivingCheckoutCard(responseDataPaidCard, body,
                                    ConektaTransacciones, ConektaLogRequest, ConektaLogResponse, CancellationToken.Token);

                                return Request.CreateResponse(CardPayment.StatusCode);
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
                            ReponseWebHookCKVM responseDataExpired = JsonConvert.DeserializeObject<ReponseWebHookCKVM>(body);

                            var ExpiredCardPaymentOrder = ReceiveExpiredCardPaymentOrder(responseDataExpired, body,
                                ConektaTransacciones, ConektaLogRequest, ConektaLogResponse);

                            return Request.CreateResponse(ExpiredCardPaymentOrder.StatusCode);

                            break;
                        }
                        else
                        {
                            return Request.CreateResponse(HttpStatusCode.Unauthorized);
                        }
                    case "order.declined":
                        if (await VerifySignature(KeyWebHook, body, Signature))
                        {
                            ReponseWebHookCKVM responseDatadeclined = JsonConvert.DeserializeObject<ReponseWebHookCKVM>(body);

                            var ExpiredCardPaymentOrder = ReceiveDeclinedCardPaymentOrder(responseDatadeclined, body,
                                ConektaTransacciones, ConektaLogRequest, ConektaLogResponse);

                            return Request.CreateResponse(ExpiredCardPaymentOrder.StatusCode);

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
                        ReponseWebHookCKVM response = JsonConvert.DeserializeObject<ReponseWebHookCKVM>(body);
                        //if (response.data?.Object?.Metadata == null || response.data?.Object?.Metadata?.datos_extra == null || !response.data.Object.Metadata.datos_extra.StartsWith("CreditoId:"))
                        //{
                        //    return Request.CreateResponse(HttpStatusCode.OK);
                        //}
                        Cre_TransaccionesConektaTarjeta? Tipo = null;
                        int CreditoId = 0;
                        switch (Type)
                        {
                            case "order.paid":
                                string PaymentType = response.data.Object.Charges.Data.FirstOrDefault().Payment_Method.type;
                                bool CheckOut = response.data.Object.Checkout != null;

                                if (PaymentType == "cash" && CheckOut == true)
                                    Tipo = Cre_TransaccionesConektaTarjeta.RecepcionPagoEfectivo;

                                else if (PaymentType == "cash" && CheckOut == false)
                                {
                                     CreditoId = int.Parse(response.data?.Object.Charges.Data.FirstOrDefault().customer_custom_reference?.Split(',')[0].Replace("CreditoId:", ""));

                                    _ConektaEfectivoService.SaveLogs(EConektaLogRequest, EConektaLogResponse, body, HttpStatusCode.OK.ToString(), 1);
                                    _unitOfWork.Commit();

                                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                                }

                                Tipo = Cre_TransaccionesConektaTarjeta.RecepcionPagoTarjeta;
                                break;
                            case "order.declined":
                                Tipo = Cre_TransaccionesConektaTarjeta.RecepcionPagoDeclinado;
                                break;
                            default:
                                Tipo = Cre_TransaccionesConektaTarjeta.RecepcionPagoExpirado;
                                break;
                        }
                         CreditoId = int.Parse(response.data.Object.Metadata.datos_extra.Replace("CreditoId:", ""));

                        _ConektaTarjetaService.SaveLogs(ex.Message, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, body, null, 1,
                            false, Tipo.Value,
                            CreditoId.ToString(),
                            null,
                            null,
                            null);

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
        [Route("ApprovePayments")]
        public async Task<HttpResponseMessage> ApprovePayments()
        {
            Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();

            string KeyWebHook = EncryptionService.Decrypt(_CreConektaEfectivoConfigRepository.GetSingle(x => x.Nombre == "KeyWebHookPROD").Valor);
            var reader = new StreamReader(Request.Content.ReadAsStreamAsync().Result);
            var body = await reader.ReadToEndAsync();
            dynamic data = JObject.Parse(body);
            string Type = data.type;
            string WebHookId = data.id;
            string CustomerId = null;
            string Referencia = null;
            try
            {
                var Signature = Request.Headers.GetValues("DIGEST").FirstOrDefault();
                switch (Type)
                {
                    case "inbound_payment.lookup":
                        if (await VerifySignature(KeyWebHook, body, Signature))
                        {
                            CustomerId = data.data.@object.customer_id;
                            Referencia = data.data.@object.payment_method.reference;
                            if (await VerifySignature(KeyWebHook, body, Signature))
                            {
                                bool EnableConektaCash = _CreParametrosRepository.GetSingle(x => x.Nombre == "EnableConektaCash" && x.Categoria == "EnableServicios").Activo;
                                var Referencias = _CreConektaEfectivoReferenciasRepository
                                    .FindBy(x => x.Referencia == Referencia && x.CustomerId == CustomerId && x.Activa)
                                    .OrderByDescending(x => x.Created_Date).FirstOrDefault();

                                if (Referencias == null)
                                    return Request.CreateResponse(HttpStatusCode.OK, new { payable = false });

                                //_OXXOPayService.SaveLogs(OXXOPayLogRequest, OXXOPayLogResponse, body, HttpStatusCode.OK.ToString(), 1);
                                //_OXXOPayService.SaveTransaction(OXXOPayTransacciones, Cre_TipoTransaccionesOXXOPay.AprobarPagos,
                                //    Cre_EstatusTransaccionesOXXOPay.Exitosa, Cre_ActivoTransaccionesOXXOPay.Terminado, 1, Referencias.CreditoId_FK, null, WebHookId, Referencia, CustomerId);
                                //_unitOfWork.Commit();

                                return Request.CreateResponse(HttpStatusCode.OK, new { payable = EnableConektaCash, min_amount = 500, max_amount = 1000000 });
                            }
                            else
                            {
                                //_OXXOPayService.SaveLogs(OXXOPayLogRequest, OXXOPayLogResponse, body, HttpStatusCode.BadRequest.ToString(), 1, Resource.UnauthorizedCancellation);
                                //_OXXOPayService.SaveTransaction(OXXOPayTransacciones, Cre_TipoTransaccionesOXXOPay.AprobarPagos,
                                //    Cre_EstatusTransaccionesOXXOPay.NoExitosa, Cre_ActivoTransaccionesOXXOPay.Terminado, 1, null, null, WebHookId, Referencia, CustomerId);
                                //_unitOfWork.Commit();

                                return Request.CreateResponse(HttpStatusCode.OK, new { payable = false });
                            }
                        }
                        else
                        {
                            return Request.CreateResponse(HttpStatusCode.Unauthorized);

                        }

                        break;
                    default:
                        return Request.CreateResponse(HttpStatusCode.OK, new { payable = true });

                        break;
                }

            }
            catch (Exception ex)
            {
                //_OXXOPayService.SaveLogs(OXXOPayLogRequest, OXXOPayLogResponse, body, HttpStatusCode.OK.ToString(), 1, ex.Message);
                //_OXXOPayService.SaveTransaction(OXXOPayTransacciones, Cre_TipoTransaccionesOXXOPay.AprobarPagos,
                //    Cre_EstatusTransaccionesOXXOPay.NoExitosa, Cre_ActivoTransaccionesOXXOPay.Terminado, 1, null, null, WebHookId, Referencia, CustomerId);
                //_unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK, new { payable = false });
            }




        }
        #endregion

        #endregion

        #region Privates
        public ResponseFunctionsWebHookCK ReceivingCheckoutCard(ReponseWebHookCKVM responseDataPaid, string body, 
            Cre_ConektaTarjetaTransacciones ConektaTransacciones,
            Cre_ConektaTarjetaLog ConektaLogRequest,
            Cre_ConektaTarjetaLog ConektaLogResponse,
            CancellationToken cancellationToken)
        {
            try
            {
                int PagoServiceResult = 0;

                // Obtener el número de orden
                string NumOrden = responseDataPaid.data.Object.Charges.Data.FirstOrDefault().Order_Id;

                if (cancellationToken.IsCancellationRequested)
                    throw new Exception($"{HttpStatusCode.BadRequest} {Resource.ErrorTimeOut} 10 seg");

                int? CreditoId = null;
                string datos = responseDataPaid.data?.Object?.Metadata?.datos_extra?.Replace("CreditoId:", "");
                if (datos == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                if (int.TryParse(datos, out int id))
                    CreditoId = id;

                var OrdenesPago = _CreConektaTarjetaOrdenDePagoRepository.GetSingle(x => x.NumeroOrden == NumOrden && x.CreditoId_FK == CreditoId);
                if (OrdenesPago == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                decimal MontoRecibidos = responseDataPaid.data.Object.amount / 100m;

                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (CreditoData == null)
                    throw new Exception($"{HttpStatusCode.InternalServerError} {Resource.AnUnexpectedError}:{nameof(CreditoData)}:{CreditoData}");

                if (CreditoData.CreConektaTarjetaOrdenDePago
                    .Any(x => x.NumeroOrden == NumOrden && x.Estatus == ConektaEstatusOrdenPagoTarjeta.Pagada))
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                {
                    PagoServiceResult = _PagoServices.RegistrarPagoSTP(CreditoId.Value, MontoRecibidos, CanalPago.ConektaTarjetaWeb, 1);
                    bool PagoExitoso = PagoServiceResult > 0;
                    if (!PagoExitoso)
                        throw new Exception($"{HttpStatusCode.BadRequest}{Resource.NotFound}:{nameof(PagoExitoso)}:{PagoExitoso}");

                    int OrdenPagoId = CreditoData.CreConektaTarjetaOrdenDePago
                        .Where(x => x.NumeroOrden == NumOrden && (x.Estatus == ConektaEstatusOrdenPagoTarjeta.Activa 
                        || x.Estatus == ConektaEstatusOrdenPagoTarjeta.Rechazada))
                        .Select(x => x.Id).FirstOrDefault();

                    var ActualizarOrdenDePago = CreditoData.CreConektaTarjetaOrdenDePago.FirstOrDefault(x => x.Id == OrdenPagoId);
                    if (ActualizarOrdenDePago == null)
                        throw new Exception(HttpStatusCode.InternalServerError.ToString());

                    //Editar OrdenPago
                    ActualizarOrdenDePago.EditOrdenDePagoTarjeta(responseDataPaid,CreditoId.Value,1
                        ,true, ConektaEstatusOrdenPagoTarjeta.Pagada);


                    _ConektaTarjetaService.SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, body, null, 1,
                        true, Cre_TransaccionesConektaTarjeta.RecepcionPagoTarjeta,
                        CreditoId.ToString(),
                        responseDataPaid.data.Object.Charges.Data.FirstOrDefault().Order_Id,
                        null,
                        null);

                    _CreConektaTarjetaOrdenDePagoRepository.Edit(ActualizarOrdenDePago);
                    _unitOfWork.Commit();

                    if (cancellationToken.IsCancellationRequested)
                        throw new Exception($"{HttpStatusCode.BadRequest} {Resource.ErrorTimeOut} 10 seg");

                    scope.Complete();
                }

                _ = Task.Run(() => RunOperationPayments(PagoServiceResult, CanalPago.ConektaTarjetaWeb,MontoRecibidos));

                return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");

            }
        }

        public ResponseFunctionsWebHookCK ReceivingCheckoutCardToken(ReponseWebHookCKVM responseDataPaid, string body,
            Cre_ConektaTarjetaTransacciones ConektaTransacciones,
            Cre_ConektaTarjetaLog ConektaLogRequest,
            Cre_ConektaTarjetaLog ConektaLogResponse,
            CancellationToken cancellationToken)
        {
            try
            {
                int PagoServiceResult = 0;

                // Obtener el número de orden
                string NumOrden = responseDataPaid.data.Object.Charges.Data.FirstOrDefault().Order_Id;
                decimal MontoRecibido = responseDataPaid.data.Object.amount / 100m;

                if (cancellationToken.IsCancellationRequested)
                    throw new Exception($"{HttpStatusCode.BadRequest} {Resource.ErrorTimeOut} 10 seg");

                int? CreditoId = null;
                string datos = responseDataPaid.data?.Object?.Metadata?.datos_extra?.Replace("CreditoId:", "");
                if (datos == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                if (int.TryParse(datos, out int id))
                    CreditoId = id;

                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (CreditoData == null)
                    throw new Exception($"{HttpStatusCode.InternalServerError} {Resource.AnUnexpectedError}:{nameof(CreditoData)}:{CreditoData}");

                if (CreditoData.CreConektaTarjetaOrdenDePago
                    .Any(x => x.NumeroOrden == NumOrden && x.Estatus == ConektaEstatusOrdenPagoTarjeta.Pagada))
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                {
                    PagoServiceResult = _PagoServices.RegistrarPagoSTP(CreditoId.Value, MontoRecibido, CanalPago.ConektaTarjetaApp, 1);
                    bool PagoExitoso = PagoServiceResult > 0;
                    if (!PagoExitoso)
                        throw new Exception($"{HttpStatusCode.BadRequest}{Resource.NotFound}:{nameof(PagoExitoso)}:{PagoExitoso}");

                    var OrdenPago = CreditoData.CreConektaTarjetaOrdenDePago
                        .Where(x => x.NumeroOrden == NumOrden && (x.Estatus == ConektaEstatusOrdenPagoTarjeta.EnProcesoPago)).FirstOrDefault();

                    if (OrdenPago == null)
                        throw new Exception($"{HttpStatusCode.BadRequest}:{nameof(OrdenPago)}:{OrdenPago}");

                    //Editar OrdenPago
                    OrdenPago.EditOrdenDePagoTarjetaToken(responseDataPaid, CreditoId.Value, 1
                        , true, ConektaEstatusOrdenPagoTarjeta.Pagada);


                    _ConektaTarjetaService.SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, body, null, 1,
                        true, Cre_TransaccionesConektaTarjeta.RecepcionPagoTarjeta,
                        CreditoId.ToString(),
                        responseDataPaid.data.Object.Charges.Data.FirstOrDefault().Order_Id,
                        null,
                        null);

                    _CreConektaTarjetaOrdenDePagoRepository.Edit(OrdenPago);
                    _unitOfWork.Commit();

                    if (cancellationToken.IsCancellationRequested)
                        throw new Exception($"{HttpStatusCode.BadRequest} {Resource.ErrorTimeOut} 10 seg");

                    scope.Complete();
                }

                _ = Task.Run(() => RunOperationPayments(PagoServiceResult, CanalPago.ConektaTarjetaApp, MontoRecibido));

                return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");

            }
        }

        public ResponseFunctionsWebHookCK ReceivingCheckoutCash(ReponseWebHookCKVM responseDataPaid, string body,
            Cre_ConektaTarjetaTransacciones ConektaTransacciones,
            Cre_ConektaTarjetaLog ConektaLogRequest,
            Cre_ConektaTarjetaLog ConektaLogResponse,
            CancellationToken cancellationToken)
        {
            try
            {
                int PagoServiceResult = 0;

                // Obtener el número de orden
                string NumOrden = responseDataPaid.data.Object.Charges.Data.FirstOrDefault().Order_Id;

                if (cancellationToken.IsCancellationRequested)
                    throw new Exception($"{HttpStatusCode.BadRequest} {Resource.ErrorTimeOut} 10 seg");

                int? CreditoId = null;
                string datos = responseDataPaid.data?.Object?.Metadata?.datos_extra?.Replace("CreditoId:", "");
                if (datos == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                if (int.TryParse(datos, out int id))
                    CreditoId = id;

                var OrdenesPago = _CreConektaTarjetaOrdenDePagoRepository.GetSingle(x => x.NumeroOrden == NumOrden && x.CreditoId_FK == CreditoId);
                if (OrdenesPago == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                decimal MontoRecibidos = responseDataPaid.data.Object.amount / 100m;

                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (CreditoData == null)
                    throw new Exception($"{HttpStatusCode.InternalServerError} {Resource.AnUnexpectedError}:{nameof(CreditoData)}:{CreditoData}");

                if (CreditoData.CreConektaTarjetaOrdenDePago
                    .Any(x => x.NumeroOrden == NumOrden && x.Estatus == ConektaEstatusOrdenPagoTarjeta.Pagada))
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                {
                    PagoServiceResult = _PagoServices.RegistrarPagoSTP(CreditoId.Value, MontoRecibidos, CanalPago.Conekta, 1);
                    bool PagoExitoso = PagoServiceResult > 0;
                    if (!PagoExitoso)
                        throw new Exception($"{HttpStatusCode.BadRequest}{Resource.NotFound}:{nameof(PagoExitoso)}:{PagoExitoso}");

                    int OrdenPagoId = CreditoData.CreConektaTarjetaOrdenDePago
                        .Where(x => x.NumeroOrden == NumOrden && (x.Estatus == ConektaEstatusOrdenPagoTarjeta.Activa
                        || x.Estatus == ConektaEstatusOrdenPagoTarjeta.Rechazada))
                        .Select(x => x.Id).FirstOrDefault();

                    var ActualizarOrdenDePago = CreditoData.CreConektaTarjetaOrdenDePago.FirstOrDefault(x => x.Id == OrdenPagoId);
                    if (ActualizarOrdenDePago == null)
                        throw new Exception(HttpStatusCode.InternalServerError.ToString());

                    //Editar OrdenPago
                    ActualizarOrdenDePago.EditOrdenDePagoEfectivo(responseDataPaid, CreditoId.Value, 1
                        , true, ConektaEstatusOrdenPagoTarjeta.Pagada);


                    _ConektaTarjetaService.SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, body, null, 1,
                        true, Cre_TransaccionesConektaTarjeta.RecepcionPagoEfectivo,
                        CreditoId.ToString(),
                        responseDataPaid.data.Object.Charges.Data.FirstOrDefault().Order_Id,
                        null,
                        null);

                    _CreConektaTarjetaOrdenDePagoRepository.Edit(ActualizarOrdenDePago);
                    _unitOfWork.Commit();

                    if (cancellationToken.IsCancellationRequested)
                        throw new Exception($"{HttpStatusCode.BadRequest} {Resource.ErrorTimeOut} 10 seg");

                    scope.Complete();
                }

                _ = Task.Run(() => RunOperationPayments(PagoServiceResult, CanalPago.Conekta, MontoRecibidos));

                return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");

            }
        }


        public ResponseFunctionsWebHookCK ReceiveExpiredCardPaymentOrder(ReponseWebHookCKVM responseDataExpired, string body,
            Cre_ConektaTarjetaTransacciones ConektaTransacciones,
            Cre_ConektaTarjetaLog ConektaLogRequest,
            Cre_ConektaTarjetaLog ConektaLogResponse)
        {
            try
            {

                string NumOrden = responseDataExpired.data.Object.Charges.Data.FirstOrDefault().Order_Id;

                int? CreditoId = null;
                string datos = responseDataExpired.data?.Object?.Metadata?.datos_extra?.Replace("CreditoId:", "");
                if (datos == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                if (int.TryParse(datos, out int id))
                    CreditoId = id;

                var OrdenesPago = _CreConektaTarjetaOrdenDePagoRepository.GetSingle(x => x.NumeroOrden == NumOrden && x.CreditoId_FK == CreditoId);
                if (OrdenesPago == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                string NumOrdenExpired = responseDataExpired.data.Object.Charges.Data.FirstOrDefault().Order_Id;


                var CreditoDataExpired = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (CreditoDataExpired == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };


                var OrdenDePaagoActualizarExpired = CreditoDataExpired.CreConektaTarjetaOrdenDePago.FirstOrDefault(x => x.NumeroOrden == NumOrden && x.Estatus == ConektaEstatusOrdenPagoTarjeta.Activa);
                if (OrdenDePaagoActualizarExpired == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };


                //EditarOrdenPago
                OrdenDePaagoActualizarExpired.EditOrdenDePagoTarjeta(responseDataExpired, CreditoId.Value, 1
                    , false, ConektaEstatusOrdenPagoTarjeta.Vencida);


                _ConektaTarjetaService.SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, body, null, 1,
                    true, Cre_TransaccionesConektaTarjeta.RecepcionPagoExpirado,
                    CreditoId.ToString(),
                    null,
                    null,
                    null);
                _CreConektaTarjetaOrdenDePagoRepository.Edit(OrdenDePaagoActualizarExpired);
                _unitOfWork.Commit();
                return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");

            }
        }

        public ResponseFunctionsWebHookCK ReceiveDeclinedCardPaymentOrder(ReponseWebHookCKVM responseDataExpired, string body,
                Cre_ConektaTarjetaTransacciones ConektaTransacciones,
                Cre_ConektaTarjetaLog ConektaLogRequest,
                Cre_ConektaTarjetaLog ConektaLogResponse)
        {
            try
            {

                string NumOrden = responseDataExpired.data.Object.Charges.Data.FirstOrDefault().Order_Id;

                int? CreditoId = null;
                string datos = responseDataExpired.data?.Object?.Metadata?.datos_extra?.Replace("CreditoId:", "");
                if (datos == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                if (int.TryParse(datos, out int id))
                    CreditoId = id;

                var OrdenesPago = _CreConektaTarjetaOrdenDePagoRepository.GetSingle(x => x.NumeroOrden == NumOrden && x.CreditoId_FK == CreditoId);
                if (OrdenesPago == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                string NumOrdenExpired = responseDataExpired.data.Object.Charges.Data.FirstOrDefault().Order_Id;


                var CreditoDataExpired = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (CreditoDataExpired == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };


                var OrdenDePaagoActualizarExpired = CreditoDataExpired.CreConektaTarjetaOrdenDePago.FirstOrDefault(x => x.NumeroOrden == NumOrden && x.Estatus == ConektaEstatusOrdenPagoTarjeta.Activa);
                if (OrdenDePaagoActualizarExpired == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                OrdenDePaagoActualizarExpired.EditOrdenDePagoTarjeta(responseDataExpired, CreditoId.Value, 1
                    , false, ConektaEstatusOrdenPagoTarjeta.Rechazada);


                _ConektaTarjetaService.SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, body, null, 1,
                    true, Cre_TransaccionesConektaTarjeta.RecepcionPagoDeclinado,
                    CreditoId.ToString(),
                    null,
                    null,
                    null);
                _CreConektaTarjetaOrdenDePagoRepository.Edit(OrdenDePaagoActualizarExpired);
                _unitOfWork.Commit();
                return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");

            }
        }

        private ResponseFunctionsWebHookCK ReceivingCash(ReponseWebHookCKVM responseDataPaid, string body,
                Cre_ConektaEfectivoTransacciones OrdenTransaccion,
                Cre_ConektaEfectivoLog LogRequest,
                Cre_ConektaEfectivoLog LogResponse,
                CancellationToken cancellationToken)
        {
            try
            {
                int PagoServiceResult = 0;

                string NumOrden = responseDataPaid.data.Object.id;
                decimal MontoRecibido = responseDataPaid.data.Object.amount / 100m;
                string NumReferencia = responseDataPaid.data.Object.Charges.Data.FirstOrDefault().Payment_Method.reference;

                if (cancellationToken.IsCancellationRequested)
                    throw new Exception($"{HttpStatusCode.BadRequest} {Resource.ErrorTimeOut} 10 seg");

                int? CreditoId = null;
                string datos = responseDataPaid.data?.Object.Charges.Data.FirstOrDefault().customer_custom_reference?.Split(',')[0].Replace("CreditoId:", "");
                if (datos == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                if (int.TryParse(datos, out int id))
                    CreditoId = id;

                var CreteTransactionOrder = _ConektaEfectivoService.CreateTransaction(false,Cre_TransaccionesConektaEfectivo.RecepcionPagoEfectivo, 1,
                CreditoId, MontoRecibido, NumOrden, NumReferencia);

                if (!CreteTransactionOrder.Success)
                    throw new Exception($"{HttpStatusCode.InternalServerError} {Resource.AnUnexpectedError}:{nameof(CreteTransactionOrder)}:{CreteTransactionOrder}");


                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (CreditoData == null)
                    throw new Exception($"{HttpStatusCode.InternalServerError} {Resource.AnUnexpectedError}:{nameof(CreditoData)}:{CreditoData}");

                if (CreditoData.CreConektaEfectivoTransacciones
                    .Any(x => x.Referencia1 == NumOrden && x.Referencia2 == NumReferencia
                    && x.Exitoso == true && x.Tipo == Cre_TransaccionesConektaEfectivo.RecepcionPagoEfectivo))
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                {
                    PagoServiceResult = _PagoServices.RegistrarPagoSTP(CreditoId.Value, MontoRecibido, CanalPago.ConektaEfectivoWeb, 1);
                    bool PagoExitoso = PagoServiceResult > 0;
                    if (!PagoExitoso)
                        throw new Exception($"{HttpStatusCode.BadRequest}{Resource.NotFound}:{nameof(PagoExitoso)}:{PagoExitoso}");

                    OrdenTransaccion = CreditoData.CreConektaEfectivoTransacciones.FirstOrDefault(x => x.Id == CreteTransactionOrder.Value);

                    if (OrdenTransaccion == null)
                        throw new Exception($"{HttpStatusCode.BadRequest}:{nameof(OrdenTransaccion)}:{OrdenTransaccion}");

                    OrdenTransaccion.Exitoso = true;
                    OrdenTransaccion.Modified_User = 1;
                    OrdenTransaccion.Modified_Date = DateTime.Now;

                    _CreConektaEfectivoTransaccionesRepository.Edit(OrdenTransaccion);
                    _ConektaEfectivoService.SaveLogs(LogRequest, LogResponse, body, HttpStatusCode.OK.ToString(), 1);

                    _unitOfWork.Commit();

                    if (cancellationToken.IsCancellationRequested)
                        throw new Exception($"{HttpStatusCode.BadRequest} {Resource.ErrorTimeOut} 10 seg");

                    scope.Complete();
                }

                _ = Task.Run(() => RunOperationPayments(PagoServiceResult, CanalPago.ConektaEfectivoWeb, MontoRecibido));

                return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                if (OrdenTransaccion.Id != 0)
                {
                    OrdenTransaccion.Exitoso = false;
                    OrdenTransaccion.Modified_User = 1;
                    OrdenTransaccion.Modified_Date = DateTime.Now;

                    _CreConektaEfectivoTransaccionesRepository.Edit(OrdenTransaccion);
                    _unitOfWork.Commit();
                }
                else
                {
                    _ConektaEfectivoService.CreateTransaction(false,Cre_TransaccionesConektaEfectivo.RecepcionPagoEfectivo, 1);
                }


                throw new Exception($"{ex.Message}");

            }
        }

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
        private async void RunOperationPayments(int CreditoId,CanalPago canalPago,decimal Monto)
        {
            using (ERPContext _Context = new ERPContext())
            {
                await _PagoServices.RunSTPOperationPayments(_Context, CreditoId, canalPago, Monto);
            }
        }
        #endregion

        #region PrivatesClass
        public class ResponseFunctionsWebHookCK
        {
            public HttpStatusCode StatusCode { get; set; }
            public string Error { get; set; }
        }
        #endregion
    }
}
