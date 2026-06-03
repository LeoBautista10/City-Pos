using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.OXXOPay;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Api.ViewModels.Creditos.OXXOPay;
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
    [RoutePrefix("api/Creditos/OXXOPay")]

    public class OXXOPayController : BaseAPIController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<Cre_OXXOPayReferencias> _CreOXXOPayReferenciasRepository;
        private readonly IEntityBaseRepository<Cre_OXXOPayTransacciones> _CreOXXOPayTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_OXXOPayLog> _CreOXXOPayLogRepository;
        private readonly IEntityBaseRepository<Cre_OXXOPayConfig> _CreOXXOPayConfigRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;

        private readonly IPagoServices _PagoServices;
        private readonly IOXXOPayService _OXXOPayService;

        #endregion

        #region Constructor
        public OXXOPayController(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Cre_OXXOPayReferencias> CreOXXOPayReferenciasRepository
            , IEntityBaseRepository<Cre_OXXOPayTransacciones> CreOXXOPayTransaccionesRepository
            , IEntityBaseRepository<Cre_OXXOPayLog> CreOXXOPayLogRepository
            , IEntityBaseRepository<Cre_OXXOPayConfig> CreOXXOPayConfigRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository

            , IPagoServices PagoServices
            , IOXXOPayService OXXOPayService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreOXXOPayReferenciasRepository = CreOXXOPayReferenciasRepository;
            _CreOXXOPayTransaccionesRepository = CreOXXOPayTransaccionesRepository;
            _CreOXXOPayLogRepository = CreOXXOPayLogRepository;
            _CreOXXOPayConfigRepository = CreOXXOPayConfigRepository;
            _CreParametrosRepository = CreParametrosRepository;

            _PagoServices = PagoServices;
            _OXXOPayService = OXXOPayService;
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
                var DataConfig = _CreOXXOPayConfigRepository.All.ToList();
                return Request.CreateResponse(HttpStatusCode.OK, DataConfig);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        [HttpPost]
        [Route("AddConfig")]
        public async Task<HttpResponseMessage> AddConfig(string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                Cre_OXXOPayConfig Config = new Cre_OXXOPayConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreOXXOPayConfigRepository.Add(Config);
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
        public async Task<HttpResponseMessage> EditConfig(int ConfigId, string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                var DataConfig = _CreOXXOPayConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;

                _CreOXXOPayConfigRepository.Edit(DataConfig);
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
                var config = _CreOXXOPayConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreOXXOPayConfigRepository.Delete(config);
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
        [Route("GetReferenceOXXO")]
        public async Task<HttpResponseMessage> GetReferenceOXXO(int CreditoId)
        {
            try
            {
                var response = _OXXOPayService.GetReferenceOXXO(CreditoId, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }


        [HttpGet]
        [Route("GetReferenceOXXOContext")]
        public async Task<HttpResponseMessage> GetReferenceOXXOContext(int CreditoId)
        {
            try
            {
                using (var _context = new ERPContext())
                {
                    OXXOPayService oXXOPayService = new OXXOPayService();
                    var response = oXXOPayService.GetReferenceOXXO(_context, CreditoId, 1);

                    return Request.CreateResponse(HttpStatusCode.OK, response);

                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }


        [HttpGet]
        [Route("GetWebHooks")]
        public async Task<HttpResponseMessage> GetWebHooks()
        {
            try
            {
                var response = _OXXOPayService.GetWebHooks(CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }


        #endregion

        #region POST
        [HttpPost]
        [Route("CreateWebHooks")]
        public async Task<HttpResponseMessage> CreateWebHooks(string Url)
        {
            try
            {
                var response = _OXXOPayService.CreateWebHooks(Url, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPost]
        [Route("UpdateWebHooks")]
        public async Task<HttpResponseMessage> UpdateWebHooks(string WebHookId, string Url, [FromBody] List<string> events)
        {
            try
            {
                var response = _OXXOPayService.UpdateWebHooks(WebHookId,Url, events, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("ReceivingPayments")]
        public async Task<HttpResponseMessage> ReceivingPayments()
        {
            var CancellationToken = new CancellationTokenSource(TimeSpan.FromSeconds(10));

            Cre_OXXOPayTransacciones OXXOPayTransacciones = new Cre_OXXOPayTransacciones();
            Cre_OXXOPayLog OXXOPayLogRequest = new Cre_OXXOPayLog();
            Cre_OXXOPayLog OXXOPayLogResponse = new Cre_OXXOPayLog();

            var reader = new StreamReader(Request.Content.ReadAsStreamAsync().Result);
            var body = await reader.ReadToEndAsync();
            dynamic data = JObject.Parse(body);
            string Type = data.type;

            string KeyWebHook = EncryptionService.Decrypt(_CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "KeyWebHookPROD").Valor);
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
                                ResponseOXXOPayOrderPaidVM responseDataPaidCashRecurring = JsonConvert.DeserializeObject<ResponseOXXOPayOrderPaidVM>(body);


                                var CashPayment = ReceivingCash(responseDataPaidCashRecurring, body,
                                    OXXOPayTransacciones, OXXOPayLogRequest, OXXOPayLogResponse, CancellationToken.Token);

                                return Request.CreateResponse(CashPayment.StatusCode);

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
                        ResponseOXXOPayOrderPaidVM response = JsonConvert.DeserializeObject<ResponseOXXOPayOrderPaidVM>(body);
                        if (!response.data?.@object?.customer_info.customer_custom_reference?.StartsWith("CreditoId:") ?? true)
                        {
                            return Request.CreateResponse(HttpStatusCode.OK);
                        }
                        _OXXOPayService.SaveLogs(OXXOPayLogRequest, OXXOPayLogResponse, body, HttpStatusCode.BadRequest.ToString(), 1, ex.Message);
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
            Cre_OXXOPayTransacciones OXXOPayTransacciones = new Cre_OXXOPayTransacciones();
            Cre_OXXOPayLog OXXOPayLogRequest = new Cre_OXXOPayLog();
            Cre_OXXOPayLog OXXOPayLogResponse = new Cre_OXXOPayLog();

            string KeyWebHook = EncryptionService.Decrypt(_CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "KeyWebHookPROD").Valor);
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
                                bool EnableConektaCash = _CreParametrosRepository.GetSingle(x => x.Nombre == "EnableOxxoPay" && x.Categoria == "EnableServicios").Activo;
                                var Referencias = _CreOXXOPayReferenciasRepository
                                    .FindBy(x => x.Referencia == Referencia && x.OxxoPayCustomerId == CustomerId && x.Activa)
                                    .OrderByDescending(x => x.Created_Date).FirstOrDefault();

                                _OXXOPayService.SaveLogs(OXXOPayLogRequest, OXXOPayLogResponse, body, HttpStatusCode.OK.ToString(), 1);
                                _OXXOPayService.SaveTransaction(OXXOPayTransacciones, Cre_TipoTransaccionesOXXOPay.AprobarPagos,
                                    Cre_EstatusTransaccionesOXXOPay.Exitosa, Cre_ActivoTransaccionesOXXOPay.Terminado, 1, Referencias.CreditoId_FK, null, WebHookId, Referencia, CustomerId);
                                _unitOfWork.Commit();

                                return Request.CreateResponse(HttpStatusCode.OK, new { payable = EnableConektaCash, min_amount = 5000, max_amount = 1000000 });
                            }
                            else
                            {
                                _OXXOPayService.SaveLogs(OXXOPayLogRequest, OXXOPayLogResponse, body, HttpStatusCode.BadRequest.ToString(), 1, Resource.UnauthorizedCancellation);
                                _OXXOPayService.SaveTransaction(OXXOPayTransacciones, Cre_TipoTransaccionesOXXOPay.AprobarPagos,
                                    Cre_EstatusTransaccionesOXXOPay.NoExitosa, Cre_ActivoTransaccionesOXXOPay.Terminado, 1, null, null, WebHookId, Referencia, CustomerId);
                                _unitOfWork.Commit();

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
                _OXXOPayService.SaveLogs(OXXOPayLogRequest, OXXOPayLogResponse, body, HttpStatusCode.OK.ToString(), 1,ex.Message);
                _OXXOPayService.SaveTransaction(OXXOPayTransacciones, Cre_TipoTransaccionesOXXOPay.AprobarPagos,
                    Cre_EstatusTransaccionesOXXOPay.NoExitosa, Cre_ActivoTransaccionesOXXOPay.Terminado, 1, null, null, WebHookId,Referencia,CustomerId);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK, new { payable = false });
            }




        }
        #endregion

        #region Privates

        #region Functions
        private async void RunOperationPayments(int CreditoId,decimal Monto)
        {
            using (ERPContext _Context = new ERPContext())
            {
                await _PagoServices.RunSTPOperationPayments(_Context, CreditoId, CanalPago.Oxxo, Monto);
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
        private ResponseFunctionsWebHookCK ReceivingCash(ResponseOXXOPayOrderPaidVM responseDataPaid, string body,
                Cre_OXXOPayTransacciones OrdenTransaccion,
                Cre_OXXOPayLog LogRequest,
                Cre_OXXOPayLog LogResponse,
                CancellationToken cancellationToken)
        {
            try
            {
                int PagoServiceResult = 0;

                string NumOrden = responseDataPaid.data.@object.id;
                decimal MontoRecibido = responseDataPaid.data.@object.amount / 100m;
                string NumReferencia = responseDataPaid.data.@object.charges.data.FirstOrDefault().Payment_Method.reference;

                if (cancellationToken.IsCancellationRequested)
                    throw new Exception($"{HttpStatusCode.BadRequest} {Resource.ErrorTimeOut} 10 seg");

                int? CreditoId = null;
                string datos = responseDataPaid.data?.@object?.customer_info?.customer_custom_reference?.Split(',')[0].Replace("CreditoId:", "");
                if (datos == null)
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                if (int.TryParse(datos, out int id))
                    CreditoId = id;

                var CreteTransactionOrder = _OXXOPayService.CreateTransaction(
                Cre_TipoTransaccionesOXXOPay.RecibirOrdenPago, Cre_EstatusTransaccionesOXXOPay.Nueva, Cre_ActivoTransaccionesOXXOPay.Activo, 1,
                CreditoId, MontoRecibido, NumOrden, NumReferencia);

                if (!CreteTransactionOrder.Success)
                    throw new Exception($"{HttpStatusCode.InternalServerError} {Resource.AnUnexpectedError}:{nameof(CreteTransactionOrder)}:{CreteTransactionOrder}");


                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (CreditoData == null)
                    throw new Exception($"{HttpStatusCode.InternalServerError} {Resource.AnUnexpectedError}:{nameof(CreditoData)}:{CreditoData}");

                if (CreditoData.CreOXXOPayTransacciones
                    .Any(x => x.Referencia1 == NumOrden && x.Referencia2 == NumReferencia
                    && x.Estatus == Cre_EstatusTransaccionesOXXOPay.PagoAplicado && x.Tipo == Cre_TipoTransaccionesOXXOPay.RecibirOrdenPago))
                    return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                {
                    PagoServiceResult = _PagoServices.RegistrarPagoSTP(CreditoId.Value, MontoRecibido, CanalPago.Oxxo, 1);
                    bool PagoExitoso = PagoServiceResult > 0;
                    if (!PagoExitoso)
                        throw new Exception($"{HttpStatusCode.BadRequest}{Resource.NotFound}:{nameof(PagoExitoso)}:{PagoExitoso}");

                    OrdenTransaccion = CreditoData.CreOXXOPayTransacciones.FirstOrDefault(x => x.Id == CreteTransactionOrder.Value);

                    if (OrdenTransaccion == null)
                        throw new Exception($"{HttpStatusCode.BadRequest}:{nameof(OrdenTransaccion)}:{OrdenTransaccion}");

                    OrdenTransaccion.Estatus = Cre_EstatusTransaccionesOXXOPay.PagoAplicado;
                    OrdenTransaccion.Activo = Cre_ActivoTransaccionesOXXOPay.Terminado;
                    OrdenTransaccion.Modified_User = 1;
                    OrdenTransaccion.Modified_Date = DateTime.Now;

                    _CreOXXOPayTransaccionesRepository.Edit(OrdenTransaccion);
                    _OXXOPayService.SaveLogs(LogRequest, LogResponse, body, HttpStatusCode.OK.ToString(), 1);

                    _unitOfWork.Commit();

                    if (cancellationToken.IsCancellationRequested)
                        throw new Exception($"{HttpStatusCode.BadRequest} {Resource.ErrorTimeOut} 10 seg");

                    scope.Complete();
                }

                _ = Task.Run(() => RunOperationPayments(PagoServiceResult, MontoRecibido));

                return new ResponseFunctionsWebHookCK { StatusCode = HttpStatusCode.OK };
            }
            catch (Exception ex)
            {
                if (OrdenTransaccion.Id != 0)
                {
                    OrdenTransaccion.Estatus = Cre_EstatusTransaccionesOXXOPay.NoExitosa;
                    OrdenTransaccion.Activo = Cre_ActivoTransaccionesOXXOPay.Terminado;
                    OrdenTransaccion.Modified_User = 1;
                    OrdenTransaccion.Modified_Date = DateTime.Now;

                    _CreOXXOPayTransaccionesRepository.Edit(OrdenTransaccion);
                    _unitOfWork.Commit();
                }
                else
                {
                    _OXXOPayService.CreateTransaction(
                    Cre_TipoTransaccionesOXXOPay.RecibirOrdenPago,
                    Cre_EstatusTransaccionesOXXOPay.NoExitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, 1);
                }


                throw new Exception($"{ex.Message}");

            }
        }
        #endregion


        #region Class
        public class ResponseFunctionsWebHookCK
        {
            public HttpStatusCode StatusCode { get; set; }
            public string Error { get; set; }

        }
        #endregion

        #endregion

        #endregion
    }
}
