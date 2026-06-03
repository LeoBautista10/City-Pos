using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.Bird;
using ITNS.ERP.Web.Api.ViewModels;
using ITNS.ERP.Web.Api.ViewModels.Creditos.Bird;
using ITNS.ERP.Web.Api.ViewModels.Creditos.Motores;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using static ITNS.ERP.Services.Credit.Services.BirdService;
using static ITNS.ERP.Services.Credit.Services.ReportsCreditsService;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/Bird")]
    public class BirdController : BaseAPIController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CrePublicidad> _CrePublicidadRepository;
        private readonly IEntityBaseRepository<Cre_BirdConfig> _CreBirdConfigRepository;
        private readonly IEntityBaseRepository<Cre_BirdLog> _CreBirdLogRepository;
        private readonly IEntityBaseRepository<Cre_BirdTransacciones> _CreBirdTransaccionesRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly MotoresController _motoresController;
        private readonly IBirdService _BirdService;
        private readonly IReportsCreditsService _ReportsCreditsService;
        #endregion

        #region Constructor 
        public BirdController(
              IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CrePublicidad> CrePublicidadRepository
            , IEntityBaseRepository<Cre_BirdConfig> CreBirdConfigRepository
            , IEntityBaseRepository<Cre_BirdLog> CreBirdLogRepository
            , IEntityBaseRepository<Cre_BirdTransacciones> CreBirdTransaccionesRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , MotoresController motoresController
            , IBirdService BirdService
            , IReportsCreditsService ReportsCreditsService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreClienteRepository = CreClienteRepository;
            _CrePublicidadRepository = CrePublicidadRepository;
            _CreBirdConfigRepository = CreBirdConfigRepository;
            _CreBirdLogRepository = CreBirdLogRepository;
            _CreBirdTransaccionesRepository = CreBirdTransaccionesRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _motoresController = motoresController;
            _CreParametrosRepository = CreParametrosRepository;
            _BirdService = BirdService;
            _ReportsCreditsService = ReportsCreditsService;
        }
        #endregion

        #region ActionsPruebas
        //[ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [Route("PruebasR0")]
        public HttpResponseMessage PruebasR(int Num, int? DeleteId = null, int? IntUpdateCampo = null, string StringUpdateCampos = null, int? CreditoId = null, EstatusCredito? estatusCredito = null)
        {
            try
            {



                if (Num == 1)
                {
                    var response2 = _ReportsCreditsService.ReportCreditsWareHouse(8, DateTime.Parse("2024-07-25 13:39:29.680"), CurrentCompanyId, estatusCredito);
                    return Request.CreateResponse(HttpStatusCode.OK, response2);
                }
                if (Num == 2)
                {
                    var response3 = _ReportsCreditsService.ReportPaymentReceivedAdminByPeriod(DateTime.Parse("2024-07-25 23:39:29.680"), DateTime.Parse("2024-09-19 13:39:29.680"), null);
                    return Request.CreateResponse(HttpStatusCode.OK, response3);

                }
                if (Num == 3)
                {
                    var response3 = _ReportsCreditsService.ReportAmortizationStatementByPeriod(DateTime.Parse("2024-05-01 23:39:29.680"), DateTime.Parse("2024-08-12 13:39:29.680"));
                    return Request.CreateResponse(HttpStatusCode.OK, response3);
                }
                if (Num == 4)
                {
                    var response3 = _ReportsCreditsService.ReportPortafolioDetails(DateTime.Parse("2024-05-01 23:39:29.680"), DateTime.Parse("2024-08-12 13:39:29.680"), CurrentCompanyId, null, null, null, null, null, null, null, null);
                    return Request.CreateResponse(HttpStatusCode.OK, response3);
                }
                if (Num == 5)
                {
                    var response45 = _CreClienteRepository.GetAll().ToList();
                    return Request.CreateResponse(HttpStatusCode.OK);
                }
                if (Num == 6)
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        var Circulo = _context.CreCirculoCredito.ToList();
                        var response45 = _CreClienteRepository.GetAll().Where(x => x.Id == 6).ToList();
                        var credito = _CreCreditoRepository.GetAll().Where(x => x.Id == 1).ToList();
                        return Request.CreateResponse(HttpStatusCode.OK);
                    }

                }
                if (Num == 7)
                {
                    var DelPublicidad = _CrePublicidadRepository.GetSingle(x => x.Id == DeleteId);
                    _CrePublicidadRepository.Delete(DelPublicidad);
                    _unitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK);

                }
                if (Num == 8)
                {
                    var Publicidad = _CrePublicidadRepository.GetAll().ToList();
                    return Request.CreateResponse(HttpStatusCode.OK, Publicidad);

                }

                if (Num == 9)
                {
                    var cliente = _CreClienteRepository.GetSingle(x => x.Id == DeleteId);
                    cliente.Telefono = StringUpdateCampos;
                    _unitOfWork.Commit();

                    return Request.CreateResponse(HttpStatusCode.OK);

                }
                if (Num == 10)
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        var cliente = _context.CreCliente.Select(x => new { x.Id, x.Nombre, x.ApPaterno, x.ApMaterno, x.Telefono }).ToList();
                        return Request.CreateResponse(HttpStatusCode.OK, cliente);
                    }

                }
                if (Num == 11)
                {
                    using (ERPContext _context = new ERPContext())
                    {

                        var credito = _context.CreCredito.Select(x => new { x.Id, x.NombreProducto, x.TipoCredito, x.Activo, x.Estatus, x.ClienteId_FK }).FirstOrDefault(x => x.Id == CreditoId);
                        return Request.CreateResponse(HttpStatusCode.OK, credito);
                    }

                }
                if (Num == 12)
                {
                    var status = _BirdService.GetChannelVerify();
                    return Request.CreateResponse(HttpStatusCode.OK, status);

                }
                if (Num == 13)
                {
                    using (ERPContext _context = new ERPContext())
                    {

                        var credito = _context.CreCredito.ToList();

                        var conciliacion = _context.CreSTPConciliacion.ToList();

                        var credito1 = _context.CreCredito.Where(a => a.Activo && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso)).FirstOrDefault();
                        return Request.CreateResponse(HttpStatusCode.OK, credito);
                    }
                }
                if (Num == 14)
                {

                    var credito = _CreCreditoRepository.All.ToList();
                    var credito1 = _CreCreditoRepository.All.Where(a => a.Activo && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso)).FirstOrDefault();
                    return Request.CreateResponse(HttpStatusCode.OK, credito);

                }
                if (Num == 15)
                {
                    var test15 = _ReportsCreditsService.ReportMorosidad(TipoMorosidad.Sucursal);
                    return Request.CreateResponse(HttpStatusCode.OK, test15);

                }
                if (Num == 16)
                {
                    using (ERPContext _context = new ERPContext())
                    {
                        IExecuteScrptSQLService _execute = new ExecuteScrptSQLService();
                        _execute.ProcessExecuteCreScrptSQL(_context);
                        return Request.CreateResponse(HttpStatusCode.OK);

                    }
                }
                if (Num == 17)
                {
                    _ReportsCreditsService.ProcessSendReportCollection();

                    return Request.CreateResponse(HttpStatusCode.OK);

                }
                var response = _ReportsCreditsService.ReportPaymentReceived(8, DateTime.Parse("2024-07-25 13:39:29.680"));
                return Request.CreateResponse(HttpStatusCode.OK, response);



                DateTime FechaIni = DateTime.Parse("2024-04-24 13:37:04.270");
                DateTime FechaFin = DateTime.Parse("2024-05-31 16:03:32.990");
                var CreditoData = _CreCreditoRepository.GetAll().Where(x => x.FechaActivacionCredito >= FechaIni && x.FechaActivacionCredito <= FechaFin && x.Activo).ToList();

                var reportVM = new ReportInformationFinancialVM(CreditoData);

                var json = JsonConvert.SerializeObject(reportVM);

                return Request.CreateResponse(HttpStatusCode.OK, reportVM);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
            }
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
                var DataConfig = _CreBirdConfigRepository.All.ToList();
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

                Cre_BirdConfig Config = new Cre_BirdConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreBirdConfigRepository.Add(Config);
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

                var DataConfig = _CreBirdConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;
                DataConfig.Modified_User = CurrentUserId;
                DataConfig.Modified_Date = DateTime.Now;

                _CreBirdConfigRepository.Edit(DataConfig);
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
                var config = _CreBirdConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreBirdConfigRepository.Delete(config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion


        /// <summary>
        /// Valida el número de teléfono y el crédito del cliente.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ValidatePhoneNumberandCredit")]
        public async Task<HttpResponseMessage> ValidatePhoneNumberandCredit(string TelCliente)
        {
            try
            {
                var response = _BirdService.ValidatePhoneNumberandCredit(TelCliente, CurrentUserId);
                var contentString = await response.Content.ReadAsStringAsync();

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{contentString}");
                }
                dynamic jsonResponse = JsonConvert.DeserializeObject<dynamic>(contentString);

                bool PhoneNumber = jsonResponse.PhoneNumber;
                bool Credit = jsonResponse.Credit;
                return Request.CreateResponse(HttpStatusCode.OK, new { PhoneNumber, Credit });
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Valida si un credito esta autorizado o vigente
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ValidateCreditAuthorizeOrCurrent")]
        public async Task<HttpResponseMessage> ValidateCreditAuthorizeOrCurrent(string TelCliente)
        {
            try
            {
                var response = _BirdService.ValidateCreditAuthorizeOrCurrent(TelCliente);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.OK, $"{ex.Message}");
            }
        }

        /// <summary>
        ///  Valida si existe publicidad para el canal de WhatsApp
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("ValidatePublicidad")]
        public async Task<HttpResponseMessage> ValidatePublicidad()
        {
            try
            {
                var response = _BirdService.ValidatePublicidad();
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.OK, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Envía la información del crédito a través de WhatsApp.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCreditInfo")]
        public async Task<HttpResponseMessage> SendDataContact(string TelCliente)
        {
            try
            {
                string DeletePrefig = TelCliente.Substring(3);

                var response = _BirdService.SendCreditInfo(DeletePrefig, CurrentUserId);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }

        }

        /// <summary>
        /// Envia Menu de opciones atraves de WhatsApp
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendOptionsMenu")]
        public async Task<HttpResponseMessage> SendOptionsMenu(string TelCliente)
        {
            try
            {
                var response = _BirdService.SendOptionMenu(TelCliente, CurrentUserId);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.OK, $"{ex.Message}");
            }

        }

        /// <summary>
        /// Envía estados de cuenta a través de WhatsApp.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendEstadoCuenta")]
        public async Task<HttpResponseMessage> SendEstadoCuentaNuevo(string TelCliente)
        {
            try
            {
                string BaseApi = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                string ApiKey = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = GetApiMessagesUrl();
                SendMessage SendPDF = new SendMessage(ApiKey, BaseApi, ApiUrlMessages);
                var ProcessingPDF = await ProcessingSendPDF(TelCliente);
                bool ResponseSendPDF = SendPDF.SendMessagePDF(ProcessingPDF);
                if (!ResponseSendPDF)
                    return Request.CreateResponse(HttpStatusCode.OK, $"{Resource.AnUnexpectedError}");

                Cre_BirdLog BirdLog = new Cre_BirdLog();
                Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();

                var JsonBody = JsonConvert.SerializeObject(ProcessingPDF);
                BirdLog.AddBirLog(JsonBody, CurrentUserId);
                BirdTransacciones.AddBirdransaccion(TelCliente, null, null, null, CurrentUserId, Cre_TransaccionesBird.SendEstadoCuenta);

                try
                {
                    _CreBirdLogRepository.Add(BirdLog);
                    _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                    _unitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, "True");
                }
                catch (Exception ex)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, $"Error: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.OK, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Envia Recibo pago Conekta a traves de WhatsApp
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendPaymentReceipt")]
        public async Task<HttpResponseMessage> SendPaymentReceipt(string TelCliente)
        {
            try
            {
                string BaseApi = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                string ApiKey = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = GetApiMessagesUrl();

                SendMessage SendPDF = new SendMessage(ApiKey, BaseApi, ApiUrlMessages);
                var ProcessingPDF = await ProcessingSendReciboPago(TelCliente);
                bool ResponseSendPDF = SendPDF.SendMessagePDF(ProcessingPDF);
                if (!ResponseSendPDF)
                    return Request.CreateResponse(HttpStatusCode.OK, $"{Resource.AnUnexpectedError}");

                Cre_BirdLog BirdLog = new Cre_BirdLog();
                Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();

                var JsonBody = JsonConvert.SerializeObject(ProcessingPDF);
                BirdLog.AddBirLog(JsonBody, CurrentUserId);
                BirdTransacciones.AddBirdransaccion(TelCliente, null, null, null, CurrentUserId, Cre_TransaccionesBird.SendEstadoCuenta);

                try
                {
                    _CreBirdLogRepository.Add(BirdLog);
                    _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                    _unitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, "True");
                }
                catch (Exception ex)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, $"Error: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.OK, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Envía un mensaje indicando que el crédito ha sido autorizado a través de WhatsApp.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="CreditoId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCreditAuthorize")]
        public async Task<HttpResponseMessage> SendCreditAuthorize(string TelCliente, int CreditoId)
        {
            try
            {
                string DeletePrefig = TelCliente.Substring(3);

                var response = _BirdService.SendCreditAuthorize(DeletePrefig, CreditoId, CurrentUserId);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Envía un mensaje indicando que el crédito ha sido expirado a través de WhatsApp.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="CreditoId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCreditExpired")]
        public async Task<HttpResponseMessage> SendCreditExpired(string TelCliente, int CreditoId)
        {
            try
            {
                string DeletePrefig = TelCliente.Substring(3);

                var response = _BirdService.SendCreditExpired(DeletePrefig, CreditoId, CurrentUserId);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Envía un mensaje indicando un recordatorio de pago a través de WhatsApp.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="CreditoId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendPaymentReminder")]
        public async Task<HttpResponseMessage> SendPaymentReminder(string TelCliente, int CreditoId)
        {
            try
            {
                string DeletePrefig = TelCliente.Substring(3);

                var response = _BirdService.SendPaymentReminder(DeletePrefig, CreditoId, CurrentUserId);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        ///// <summary>
        ///// Envía toda la publicidad activa a través de WhatsApp.
        ///// </summary>
        ///// <param name="TelCliente"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Route("SendPublicidadV2")]
        //public async Task<HttpResponseMessage> SendPublicidadTemplates(string TelCliente)
        //{
        //    try
        //    {
        //        IBirdService _BirdService = new BirdService();
        //        var response = _BirdService.SendPublicidad(TelCliente, CurrentUserId);
        //        var contentString = response.Content.ReadAsStringAsync();
        //        var value = contentString.Result.Trim('"');
        //        if (response.StatusCode != HttpStatusCode.OK)
        //        {
        //            return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
        //        }
        //        return Request.CreateResponse(HttpStatusCode.OK, value);
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
        //    }
        //}

        /// <summary>
        /// Envia un mensaje de informe personalizado  a traves de WhatsApp a un Telefono especifico.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="Message"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendMessageCustomInform")]
        public async Task<HttpResponseMessage> SendMessageCustomInform(string TelCliente, string Message)
        {
            try
            {
                string DeletePrefig = TelCliente.Substring(3);

                bool response = _BirdService.SendMessageCustomInform(DeletePrefig, Message, CurrentUserId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, false);

                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPost]
        [Route("SendDiscountCode")]
        public async Task<HttpResponseMessage> SendDiscountCode(string TelCliente, string Code, bool IsProd)
        {
            try
            {
                string DeletePrefig = TelCliente.Substring(3);

                bool response = _BirdService.SendDiscountCode(DeletePrefig, Code, IsProd, CurrentUserId);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Envía un ticket en formato PDF junto con un mensaje personalizado a traves de WhatsApp a un Telefono especifico.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="PdfUrl"></param>
        /// <param name="PDFName"></param>
        /// <param name="Message"></param>
        /// <param name="IsProd"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendMessageTicketPDF")]
        public async Task<HttpResponseMessage> SendMessageTicketPDF(string TelCliente, string PdfUrl, string PDFName, string Message)
        {
            try
            {
                string DeletePrefig = TelCliente.Substring(3);

                bool response = _BirdService.SendMessageTicketPDF(DeletePrefig,PdfUrl,PDFName,Message, CurrentUserId);

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Envia Publicidad a traves de WhatsApp a un Telefono especifico.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendPublicidad")]
        public async Task<HttpResponseMessage> SendPromociones(string TelCliente)
        {
            try
            {
                var advertisingPath = _CreParametrosRepository.GetSingle(a => a.Categoria == "RutaArchivos" && a.Nombre == "RutaArchivosPublicidad").Valor.Replace("[CompanyId]", CurrentCompanyId.ToString()).Replace("~", "");
                string BaseApi = _CreParametrosRepository.GetSingle(x => x.Categoria == "API" && x.Nombre == "APIBaseAddress").Valor;

                string ERPWebUrl = BaseApi + advertisingPath + "/";
                List<WAPublicidadVM> listPublicidad = _CrePublicidadRepository.All.Where(x => x.Canal == CanalPublicidad.WhatsApp && x.Activo).Select(x=> new WAPublicidadVM { Name = x.Nombre ,Descripcion = x.Descripcion,FullPath = ERPWebUrl + x.FotoPath }).ToList();

                string DeletePrefig = TelCliente.Substring(3);
                var response = _BirdService.SendingAdvertisingWithoutStartingConversation(DeletePrefig, listPublicidad, CurrentUserId);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
            }
        }



        #endregion

        #region Privates

        private string FormatearFechaEstadoCuenta(DateTime Fecha)
        {
            CultureInfo culturaMX = new CultureInfo("es-MX");
            string fechaFormateada = Fecha.ToString("dd-MMM-yyyy", culturaMX);
            TextInfo ti = culturaMX.TextInfo;
            fechaFormateada = ti.ToTitleCase(fechaFormateada);

            return fechaFormateada;
        }
        private string GetApiMessagesUrl()
        {
            string ApiUrlMessages = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiUrlMessages").Valor;
            string WorkSpaceId = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "WorkSpaceId").Valor);
            string ChannelId = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ChannelId").Valor);

            string URL = ApiUrlMessages.Replace($"[{nameof(WorkSpaceId)}]", WorkSpaceId).Replace($"[{nameof(ChannelId)}]", ChannelId);
            return URL;
        }


        private async Task<SendEstadoCuentaVM> ProcessingSendPDF(string TelCliente)
        {
            try
            {
                string DeletePrefig = TelCliente.Substring(3);

                var DataClient = _CreClienteRepository.GetSingle(x => x.Telefono == DeletePrefig);
                if (DataClient == null)
                    throw new Exception("El telefono no existe");

                var Creditos = DataClient.Creditos.Where(x => x.Activo &&
                    (x.Estatus == EstatusCredito.ActivoEnTiempo
                    || x.Estatus == EstatusCredito.ActivoRetraso
                    || x.Estatus == EstatusCredito.Fraude
                    || x.Estatus == EstatusCredito.TerminadoFraude
                    || (x.Estatus == EstatusCredito.TerminadoCorrecto && x.Amortizaciones?.OrderByDescending(a => a.FechaPago).FirstOrDefault()?.FechaPago >= DateTime.Now.AddDays(-30))
                    || (x.Estatus == EstatusCredito.Cancelado && x.Amortizaciones?.OrderByDescending(a => a.FechaPago).FirstOrDefault()?.FechaPago >= DateTime.Now.AddDays(-30)))
                ).ToList();

                if (!Creditos.Any())
                    throw new Exception("No existe ningun Credito");

                string TypePdf = "file";
                string Text = "";
                string ContentType = "application/pdf";

                DateTime FechaActual = DateTime.Now;

                List<BodyPDF> bodyPDFs = new List<BodyPDF>();
                foreach (var Credito in Creditos)
                {
                    CreEstadoCuentaVM Result = _motoresController.EstadosCuenta(Credito.Id);

                    if (Result == null)
                        continue;

                    BodyPDF PDF = new BodyPDF
                    {
                        NamePdf = $"EstadoCuenta_{Credito.Id}_{FormatearFechaEstadoCuenta(FechaActual)}",
                        PathPDF = Result.respPDF
                    };

                    bodyPDFs.Add(PDF);
                }

                SendEstadoCuentaVM EstadoCuenta = new SendEstadoCuentaVM
                {
                    receiver = new ReceiverVM
                    {
                        contacts = new List<Contact>
                        {
                            new Contact { identifierValue = $"+52{DeletePrefig}" }
                        }
                    },
                    body = new BodyEdoCuenta
                    {
                        type = TypePdf,
                        file = new File
                        {
                            text = Text,
                            files = new List<File2>()
                        }
                    }
                };
                foreach (var item in bodyPDFs)
                {
                    File2 file2 = new File2
                    {
                        contentType = ContentType,
                        mediaUrl = item.PathPDF,
                        filename = item.NamePdf
                    };
                    EstadoCuenta.body.file.files.Add(file2);

                }

                return EstadoCuenta;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }



        }

        private async Task<SendEstadoCuentaVM> ProcessingSendReciboPago(string TelCliente)
        {
            try
            {
                string DeletePrefig = TelCliente.Substring(3);

                var DataClient = _CreClienteRepository.GetSingle(x => x.Telefono == DeletePrefig);
                if (DataClient == null)
                    throw new Exception("El telefono no existe");

                var Creditos = DataClient.Creditos.Where(x => x.Activo &&
                    (x.Estatus == EstatusCredito.ActivoEnTiempo
                    || x.Estatus == EstatusCredito.ActivoRetraso
                    || x.Estatus == EstatusCredito.Fraude
                    || x.Estatus == EstatusCredito.TerminadoFraude
                    || (x.Estatus == EstatusCredito.TerminadoCorrecto && x.Amortizaciones?.OrderByDescending(a => a.FechaPago).FirstOrDefault()?.FechaPago >= DateTime.Now.AddDays(-30))
                    || (x.Estatus == EstatusCredito.Cancelado && x.Amortizaciones?.OrderByDescending(a => a.FechaPago).FirstOrDefault()?.FechaPago >= DateTime.Now.AddDays(-30)))
                ).ToList();

                if (!Creditos.Any())
                    throw new Exception("No existe ningun Credito");

                string TypePdf = "file";
                string Text = "";
                string ContentType = "application/pdf";

                DateTime FechaActual = DateTime.Now;

                List<BodyPDF> bodyPDFs = new List<BodyPDF>();
                foreach (var Credito in Creditos)
                {
                    CreReciboPagoConektaVM Result = await _motoresController.ReciboPagoConekta(Credito.Id,1);

                    if (Result == null)
                        continue;

                    BodyPDF PDF = new BodyPDF
                    {
                        NamePdf = $"ReciboPago_{Credito.Id}_{FormatearFechaEstadoCuenta(FechaActual)}",
                        PathPDF = Result.respPDF
                    };

                    bodyPDFs.Add(PDF);
                }

                SendEstadoCuentaVM ReciboPago = new SendEstadoCuentaVM
                {
                    receiver = new ReceiverVM
                    {
                        contacts = new List<Contact>
                        {
                            new Contact { identifierValue = $"+52{DeletePrefig}" }
                        }
                    },
                    body = new BodyEdoCuenta
                    {
                        type = TypePdf,
                        file = new File
                        {
                            text = Text,
                            files = new List<File2>()
                        }
                    }
                };
                foreach (var item in bodyPDFs)
                {
                    File2 file2 = new File2
                    {
                        contentType = ContentType,
                        mediaUrl = item.PathPDF,
                        filename = item.NamePdf
                    };
                    ReciboPago.body.file.files.Add(file2);

                }

                return ReciboPago;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }



        }
   


        #endregion

        #region Class
        private class BodyPDF
        {
            public string NamePdf { get; set; }
            public string PathPDF { get; set; }
        }
        private class ValidatePhone
        {
            public bool PhoneNumber { get; set; } = true;
            public bool Credit { get; set; } = true;
        }
        public class ReportInformationFinancialVM
        {
            public Dictionary<string, MesInfo> CreditosPorMes { get; set; }

            public ReportInformationFinancialVM(List<Model.CreCredito> creditos)
            {
                CreditosPorMes = new Dictionary<string, MesInfo>();

                foreach (var credito in creditos)
                {
                    string mes = credito.FechaActivacionCredito.Value.ToString("MMMM");

                    if (!CreditosPorMes.ContainsKey(mes))
                    {
                        var unidadesDeVenta = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes).Count();
                        var precioVentaPublico = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes).Sum(x => x.Dispositivos.Sum(c => c.PrecioOriginal));
                        var enganchesRecabados = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes).Sum(x => x.MontoPagoInicial);
                        var importeFinanciarCliente = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes).Sum(x => x.MontoMaximoCredito);
                        var interesesImporteFinanciado = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes).Sum(x => x.TotalIntereses);

                        //var semanalidadesRecaudadas = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes).Sum(x => x.Amortizaciones.Where(a=>a.Activo && a.FechaPago.ToString("MMMM") ==mes).Sum(m=>m.MontoTotal));
                        //var semanalidadesRecaudadas = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes).Sum(X=>X.Amortizaciones.Sum(x=>x.PagosAmortizacion.Sum(c=>c.MontoPago)));
                        var semanalidadesRecaudadas = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes).Sum(a=>a.Pagos.Sum(c=>c.MontoPago));

                        var creditosNoRecuperables = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes && x.Estatus == EstatusCredito.Fraude).Sum(x=>x.TotalCredito);//
                        var semanalidadesÇreditosAtrasados = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes && x.Estatus == EstatusCredito.ActivoRetraso).Sum(a => a.Pagos.Sum(c => c.MontoPago));
                        var semanalidadesÇreditosVigentes = creditos.Where(x => x.FechaActivacionCredito.Value.ToString("MMMM") == mes && x.Estatus == EstatusCredito.ActivoEnTiempo).Sum(a => a.Pagos.Sum(c => c.MontoPago));

                        var totalIngresoEstimado = semanalidadesRecaudadas + creditosNoRecuperables + semanalidadesÇreditosAtrasados + semanalidadesÇreditosVigentes + enganchesRecabados;

                        var ideal = interesesImporteFinanciado;

                        var UtilidadCreditosNoRecuperables = ideal - creditosNoRecuperables;
                        var PorcentajeNoPagoCreditosNoRecuperables = (creditosNoRecuperables / ideal) * 100;

                        var UtlidadCreditosRecuperablesySemanalidadesAtrasadas = UtilidadCreditosNoRecuperables - semanalidadesÇreditosAtrasados;
                        var PorcentajeNoPagoCreditosRecuperablesySemanalidadesAtrasadas = (semanalidadesÇreditosAtrasados / UtilidadCreditosNoRecuperables)*100;

                        CreditosPorMes[mes] = new MesInfo
                        {
                            UnidadesDeVenta = unidadesDeVenta,
                            PrecioVentaPublico = precioVentaPublico,
                            EnganchesRecabados = enganchesRecabados,
                            MesVenta = mes,
                            ImporteFinanciarCliente = importeFinanciarCliente,
                            InteresesImporteFinanciado = interesesImporteFinanciado,
                            TotalExigible = importeFinanciarCliente + interesesImporteFinanciado,
                            SemanalidadesRecaudadas = semanalidadesRecaudadas,
                            CreditosNoRecuperables = creditosNoRecuperables,
                            SemanalidadesCreditosAtrasados = semanalidadesÇreditosAtrasados,
                            SemanalidadesCreditosVigentes = semanalidadesÇreditosVigentes,
                            TotalIngresoEstimado = totalIngresoEstimado,
                            Ideal = ideal,
                            UtilidadCreditosNoRecuperables = UtilidadCreditosNoRecuperables,
                            PocentajeNoPagoCreditosNoRecuperables = $"{PorcentajeNoPagoCreditosNoRecuperables}%",
                            UtilidadCreditosRecuperablesySemanalidadesAtrasadas = UtlidadCreditosRecuperablesySemanalidadesAtrasadas,
                            PocentajeNoPagoCreditosRecuperablesySemanalidadesAtrasadas = $"{PorcentajeNoPagoCreditosRecuperablesySemanalidadesAtrasadas}%"

                        };
                    }


                }
            }

            public class MesInfo
            {
                public int UnidadesDeVenta { get; set; }
                public decimal? PrecioVentaPublico { get; set; }
                public decimal? EnganchesRecabados { get; set; }
                public string MesVenta { get; set; }
                public decimal? ImporteFinanciarCliente { get; set; }
                public decimal? InteresesImporteFinanciado { get; set; }
                public decimal? TotalExigible { get; set; }
                public decimal? SemanalidadesRecaudadas { get; set; }
                public decimal? CreditosNoRecuperables { get; set; }
                public decimal? SemanalidadesCreditosAtrasados { get; set; }
                public decimal? SemanalidadesCreditosVigentes { get; set; }
                public decimal? TotalIngresoEstimado { get; set; }
                public decimal? Ideal { get; set; }
                public decimal? UtilidadCreditosNoRecuperables { get; set; }
                public string PocentajeNoPagoCreditosNoRecuperables { get; set; }
                public decimal? UtilidadCreditosRecuperablesySemanalidadesAtrasadas { get; set; }
                public string PocentajeNoPagoCreditosRecuperablesySemanalidadesAtrasadas { get; set; }
            }
        }
        #endregion
    }

}
