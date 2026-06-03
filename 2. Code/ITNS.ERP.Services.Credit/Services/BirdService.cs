using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.Bird;
using ITNS.ERP.Services.Credit.Helpers.Bird;
using ITNS.ERP.Services.Credit.ViewModels.Bird;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using static ITNS.ERP.Services.Credit.Services.BirdService;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IBirdService
    {
        // Valida el número de teléfono y el crédito del cliente.
        HttpResponseMessage ValidatePhoneNumberandCredit(string TelCliente, int? UserId);

        // Envía la información del crédito a través de WhatsApp.
        HttpResponseMessage SendCreditInfo(string TelCliente, int? UserId);

        // Envía un mensaje indicando que el crédito ha sido autorizado a través de WhatsApp.
        HttpResponseMessage SendCreditAuthorize(string TelCliente, int CreditoId, int? UserId);

        // Envía un mensaje indicando que el crédito ha sido expirado a través de WhatsApp.
        HttpResponseMessage SendCreditExpired(string TelCliente, int CreditoId, int? UserId);

        // Envía un mensaje indicando un recordatorio de pago a través de WhatsApp.
        HttpResponseMessage SendPaymentReminder(string TelCliente, int CreditoId, int? UserId);

        //// Envía toda la publicidad activa a través de WhatsApp.
        //HttpResponseMessage SendPublicidad(string TelCliente, int? UserId);

        // Envia un mensaje de informe personalizado  a traves de WhatsApp a un Telefono especifico.
        bool SendMessageCustomInform(string TelCliente, string Message, int? UserId);

        // Envia un mensaje de informe personalizado  a traves de WhatsApp a un Telefono especifico.
        bool SendMessageCustomInform(ERPContext _context, string TelCliente, string Message, int? UserId);

        // Envia Menu de opciones atraves de WhatsApp
        HttpResponseMessage SendOptionMenu(string TelCliente, int? UserId);

        //Valida si un credito esta autorizado o vigente
        string ValidateCreditAuthorizeOrCurrent(string TelCliente);

        // Envia Publicidad a traves de WhatsApp a un Telefono especifico.
        HttpResponseMessage SendingAdvertisingWithoutStartingConversation(string TelCliente, List<WAPublicidadVM> WAPublicidadVM, int? UserId);

        // Valida si existe publicidad para el canal de WhatsApp
        string ValidatePublicidad();

        // Funcion para verificar el estado del servicio de Bird
        bool GetChannelVerify();

        bool SendDiscountCode(string TelCliente, string Code, bool ProjectInProduction, int? UserId = 1);

        /// <summary>
        /// Envía un ticket en formato PDF junto con un mensaje personalizado a traves de WhatsApp a un Telefono especifico.
        /// </summary>
        /// <returns>
        /// Un valor booleano que indica si el mensaje fue enviado correctamente:
        /// <list type="bullet">
        /// <item>
        /// <description><c>true</c>: El mensaje se envió exitosamente.</description>
        /// </item>
        /// <item>
        /// <description><c>false</c>: Ocurrió un error al intentar enviar el mensaje.</description>
        /// </item>
        /// </list>
        /// </returns>

        bool SendMessageTicketPDF(string TelCliente, string PdfUrl, string PDFName, string Message, int UserId);
    }
    public class BirdService : ApiController, IBirdService
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<Cre_BirdConfig> _CreBirdConfigRepository;
        private readonly IEntityBaseRepository<Cre_BirdLog> _CreBirdLogRepository;
        private readonly IEntityBaseRepository<Cre_BirdTransacciones> _CreBirdTransaccionesRepository;
        private readonly IEntityBaseRepository<CrePublicidad> _CrePublicidadRepository;
        private readonly IEntityBaseRepository<Cre_BirdMensajes> _CreBirdMensajesRepository;

        protected readonly IUnitOfWork _UnitOfWork;

        private static string Vacio = "NULL";
        #endregion

        #region Constructor
        public BirdService(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<Cre_BirdConfig> CreBirdConfigRepository
            , IEntityBaseRepository<Cre_BirdLog> CreBirdLogRepository
            , IEntityBaseRepository<Cre_BirdTransacciones> CreBirdTransaccionesRepository
            , IEntityBaseRepository<CrePublicidad> CrePublicidadRepository
            , IEntityBaseRepository<Cre_BirdMensajes> CreBirdMensajesRepository
            , IUnitOfWork unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreClienteRepository = CreClienteRepository;
            _CreBirdConfigRepository = CreBirdConfigRepository;
            _CreBirdLogRepository = CreBirdLogRepository;
            _CreBirdTransaccionesRepository = CreBirdTransaccionesRepository;
            _CrePublicidadRepository = CrePublicidadRepository;
            _CreBirdMensajesRepository = CreBirdMensajesRepository;
            _UnitOfWork = unitOfWork;

            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        public BirdService()
        {
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        #endregion

        #region Actions

        #region Credito
        public HttpResponseMessage ValidatePhoneNumberandCredit(string TelCliente, int? UserId)
        {
            string DeletePrefig = TelCliente.Substring(3);
            var ProcessingValidate = ValidatePhoneNumbeandCredit(DeletePrefig);

            return Request.CreateResponse(HttpStatusCode.OK, ProcessingValidate);
        }

        public HttpResponseMessage SendCreditInfo(string TelCliente, int? UserId)
        {
            Cre_BirdLog BirdLogRequest = new Cre_BirdLog();
            Cre_BirdLog BirdLogResponse = new Cre_BirdLog();
            Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();
            List<SendTemplateVM> ProcessinCreditInfo = null;

            string responseBird = null;
            string requestBird = $"{nameof(TelCliente)}:{TelCliente},{nameof(UserId)}:{UserId}";

            try
            {

                var BaseApi = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = GetApiMessagesUrl();

                SendMessage SendCreditInfo = new SendMessage(ApiKey, BaseApi, ApiUrlMessages);
                ProcessinCreditInfo = ProcesssingCreditInfo(TelCliente);
                if (ProcessinCreditInfo == null || ProcessinCreditInfo.Count <= 0)
                    throw new Exception("CreditInfo=NULL");

                foreach (var CreditInfo in ProcessinCreditInfo)
                {
                    var ResponseCreditoInfo = SendCreditInfo.SendMessageCreditInfo(CreditInfo);
                    responseBird = ResponseCreditoInfo.Content;
                }


                BirdLogRequest.AddBirLog($"Request:{requestBird ?? Vacio}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessinCreditInfo) ?? Vacio}", UserId.Value);

                BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio}", UserId.Value);

                BirdTransacciones.AddBirdransaccion(TelCliente,
                    null, null,
                    null, true, UserId.Value, Cre_TransaccionesBird.SolicitarDataContact);

                try
                {
                    _CreBirdLogRepository.Add(BirdLogRequest);
                    _CreBirdLogRepository.Add(BirdLogResponse);
                    _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, "True");

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestBird != null)
                    {
                        BirdLogRequest.AddBirLog($"Request: {requestBird ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessinCreditInfo) ?? Vacio}", UserId.Value);
                        BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio},Error:{ex.Message}", UserId.Value);
                        BirdTransacciones.AddBirdransaccion(TelCliente,
                            null, null,
                            null, false, UserId.Value, Cre_TransaccionesBird.SolicitarDataContact);

                        _CreBirdLogRepository.Add(BirdLogRequest);
                        _CreBirdLogRepository.Add(BirdLogResponse);
                        _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                        _UnitOfWork.Commit();

                    }
                    return Request.CreateResponse(HttpStatusCode.OK, "False");
                }
                catch (Exception)
                {

                    return Request.CreateResponse(HttpStatusCode.OK, "False");
                }

            }

        }

        public HttpResponseMessage SendCreditAuthorize(string TelCliente, int CreditoId, int? UserId)
        {
            Cre_BirdLog BirdLogRequest = new Cre_BirdLog();
            Cre_BirdLog BirdLogResponse = new Cre_BirdLog();
            Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();
            SendTemplateVM ProcessingCreditAuthorize = null;

            string responseBird = null;
            string requestBird = $"{nameof(TelCliente)}:{TelCliente},{nameof(UserId)}:{UserId}";
            try
            {

                var BaseApi = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = GetApiMessagesUrl();

                SendMessage SenCreditAuhorize = new SendMessage(ApiKey, BaseApi, ApiUrlMessages);
                ProcessingCreditAuthorize = ProcessingSendCreditAuthorize(TelCliente, CreditoId);
                var ResultCreditAuthorize = SenCreditAuhorize.SendMessageCreditAuthorize(ProcessingCreditAuthorize);
                responseBird = ResultCreditAuthorize.Content;

                if (!ResultCreditAuthorize.Estatus)
                    throw new Exception("Error Consulta Bird");

                BirdLogRequest.AddBirLog($"Request:{requestBird ?? Vacio}," +
                $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingCreditAuthorize) ?? Vacio}", UserId.Value);

                BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio}", UserId.Value);

                BirdTransacciones.AddBirdransaccion(CreditoId.ToString(),
                    TelCliente, null,
                    null, true, UserId.Value, Cre_TransaccionesBird.SendCreditAuthorize);


                try
                {
                    _CreBirdLogRepository.Add(BirdLogRequest);
                    _CreBirdLogRepository.Add(BirdLogResponse);
                    _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, true);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestBird != null)
                    {
                        BirdLogRequest.AddBirLog($"Request: {requestBird ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingCreditAuthorize) ?? Vacio}", UserId.Value);
                        BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio},Error:{ex.Message}", UserId.Value);
                        BirdTransacciones.AddBirdransaccion(CreditoId.ToString(),
                            TelCliente, null,
                            null, false, UserId.Value, Cre_TransaccionesBird.SendCreditAuthorize);

                        _CreBirdLogRepository.Add(BirdLogRequest);
                        _CreBirdLogRepository.Add(BirdLogResponse);
                        _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }
        }

        public HttpResponseMessage SendCreditExpired(string TelCliente, int CreditoId, int? UserId)
        {
            Cre_BirdLog BirdLogRequest = new Cre_BirdLog();
            Cre_BirdLog BirdLogResponse = new Cre_BirdLog();
            Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();
            SendTemplateVM ProcessingCreditExpired = null;

            string responseBird = null;
            string requestBird = $"{nameof(TelCliente)}:{TelCliente},{nameof(UserId)}:{UserId}";
            try
            {

                var BaseApi = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = GetApiMessagesUrl();

                SendMessage SenCreditExpired = new SendMessage(ApiKey, BaseApi, ApiUrlMessages);
                ProcessingCreditExpired = ProcessingSendCreditExpired(TelCliente, CreditoId);
                var ResultCreditExpired = SenCreditExpired.SendMessageCreditExpired(ProcessingCreditExpired);

                responseBird = ResultCreditExpired.Content;

                if (!ResultCreditExpired.Estatus)
                    throw new Exception("Error Consulta Bird");

                BirdLogRequest.AddBirLog($"Request:{requestBird ?? Vacio}," +
                $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingCreditExpired) ?? Vacio}", UserId.Value);

                BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio}", UserId.Value);

                BirdTransacciones.AddBirdransaccion(CreditoId.ToString(),
                    TelCliente, null,
                    null, true, UserId.Value, Cre_TransaccionesBird.SendCreditExpired);

                try
                {
                    _CreBirdLogRepository.Add(BirdLogRequest);
                    _CreBirdLogRepository.Add(BirdLogResponse);
                    _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, true);
                }
                catch (Exception ex)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestBird != null)
                    {
                        BirdLogRequest.AddBirLog($"Request: {requestBird ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingCreditExpired) ?? Vacio}", UserId.Value);
                        BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio},Error:{ex.Message}", UserId.Value);
                        BirdTransacciones.AddBirdransaccion(CreditoId.ToString(),
                            TelCliente, null,
                            null, false, UserId.Value, Cre_TransaccionesBird.SendCreditExpired);

                        _CreBirdLogRepository.Add(BirdLogRequest);
                        _CreBirdLogRepository.Add(BirdLogResponse);
                        _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }
        }

        public HttpResponseMessage SendPaymentReminder(string TelCliente, int CreditoId, int? UserId)
        {
            Cre_BirdLog BirdLogRequest = new Cre_BirdLog();
            Cre_BirdLog BirdLogResponse = new Cre_BirdLog();
            Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();
            SendTemplateVM ProcessingPaymentReminder = null;

            string responseBird = null;
            string requestBird = $"{nameof(TelCliente)}:{TelCliente},{nameof(UserId)}:{UserId}";
            try
            {

                var BaseApi = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = GetApiMessagesUrl();

                SendMessage SenPaymentReminder = new SendMessage(ApiKey, BaseApi, ApiUrlMessages);
                ProcessingPaymentReminder = ProcessingSendPaymentReminder(TelCliente, CreditoId);
                var ResultPaymentReminder = SenPaymentReminder.SendMessageRecordatorioPago(ProcessingPaymentReminder);


                responseBird = ResultPaymentReminder.Content;

                if (!ResultPaymentReminder.Estatus)
                    throw new Exception("Error Consulta Bird");

                BirdLogRequest.AddBirLog($"Request:{requestBird ?? Vacio}," +
                $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingPaymentReminder) ?? Vacio}", UserId.Value);

                BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio}", UserId.Value);

                BirdTransacciones.AddBirdransaccion(CreditoId.ToString(),
                    TelCliente, null,
                    null, true, UserId.Value, Cre_TransaccionesBird.SendRecordatorioPago);

                try
                {
                    _CreBirdLogRepository.Add(BirdLogRequest);
                    _CreBirdLogRepository.Add(BirdLogResponse);
                    _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, true);
                }
                catch (Exception ex)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestBird != null)
                    {
                        BirdLogRequest.AddBirLog($"Request: {requestBird ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingPaymentReminder) ?? Vacio}", UserId.Value);
                        BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio},Error:{ex.Message}", UserId.Value);
                        BirdTransacciones.AddBirdransaccion(CreditoId.ToString(),
                            TelCliente, null,
                            null, false, UserId.Value, Cre_TransaccionesBird.SendRecordatorioPago);

                        _CreBirdLogRepository.Add(BirdLogRequest);
                        _CreBirdLogRepository.Add(BirdLogResponse);
                        _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }
        }

        //public HttpResponseMessage SendPublicidad(string TelCliente, int? UserId)
        //{
        //    try
        //    {
        //        using (ERPContext _context = new ERPContext())
        //        {

        //            SendMessage SendPublicidadTemplate = new SendMessage(ApiKey, BaseApi, ApiUrl);
        //            var ProcessingPublicidadTemplate = ProcessingSendPublicidadTemplate(_context, TelCliente);

        //            if (ProcessingPublicidadTemplate == null)
        //                return Request.CreateResponse(HttpStatusCode.OK, $"{Resource.AnUnexpectedError}");

        //            foreach (var SendListPublicidad in ProcessingPublicidadTemplate)
        //            {
        //                var ResponsePromotionesTemplate = SendPublicidadTemplate.SendMessagePublicidadTemplate(SendListPublicidad);
        //                //if (!ResponsePromotionesTemplate)
        //                    continue;
        //            }
        //            Cre_BirdLog BirdLog = new Cre_BirdLog();
        //            Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();

        //            var JsonBody = JsonConvert.SerializeObject(ProcessingPublicidadTemplate);
        //            BirdLog.AddBirLog(JsonBody, UserId.Value);
        //            BirdTransacciones.AddBirdransaccion(TelCliente, null, null,
        //                null, true, UserId.Value, Cre_TransaccionesBird.SendPublicidad);

        //            try
        //            {
        //                _context.CreBirdLog.Add(BirdLog);
        //                _context.CreBirdTransacciones.Add(BirdTransacciones);
        //                _context.SaveChanges();
        //                return Request.CreateResponse(HttpStatusCode.OK, "True");
        //            }
        //            catch (Exception ex)
        //            {
        //                return Request.CreateResponse(HttpStatusCode.OK, $"{Resource.AnUnexpectedError}: {ex.Message}");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateResponse(HttpStatusCode.OK, $"{Resource.AnUnexpectedError}: {ex.Message}");
        //    }
        //}

        public bool SendMessageCustomInform(ERPContext _context, string TelCliente, string Message, int? UserId)
        {
            Cre_BirdLog BirdLogRequest = new Cre_BirdLog();
            Cre_BirdLog BirdLogResponse = new Cre_BirdLog();
            Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();
            SendTemplateVM ProcessingMessageCustom = null;

            string responseBird = null;
            string requestBird = $"{nameof(TelCliente)}:{TelCliente},{nameof(UserId)}:{UserId}";
            try
            {

                var BaseApi = _context.CreBirdConfig.FirstOrDefault(x => x.Nombre == "BaseApi").Valor;
                var ApiKey = EncryptionService.Decrypt(_context.CreBirdConfig.FirstOrDefault(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = GetApiMessagesUrl(_context);

                SendMessage SendMessageCustomInformTemplate = new SendMessage(ApiKey, BaseApi, ApiUrlMessages);
                ProcessingMessageCustom = ProcessingSendMessageCustomTemplate(_context, TelCliente, Message);
                var ResultCustomInformTemplate = SendMessageCustomInformTemplate.SendMessageCustomInform(ProcessingMessageCustom);

                responseBird = ResultCustomInformTemplate.Content;

                if (!ResultCustomInformTemplate.Estatus)
                    throw new Exception("Error Consulta Bird");

                BirdLogRequest.AddBirLog($"Request:{requestBird ?? Vacio}," +
                $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingMessageCustom) ?? Vacio}", UserId.Value);

                BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio}", UserId.Value);

                BirdTransacciones.AddBirdransaccion(TelCliente,
                    null, null,
                    null, true, UserId.Value, Cre_TransaccionesBird.SendMessageCustomInform);

                try
                {
                    _context.CreBirdLog.Add(BirdLogRequest);
                    _context.CreBirdLog.Add(BirdLogResponse);
                    _context.CreBirdTransacciones.Add(BirdTransacciones);
                    _context.SaveChanges();
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }


            }
            catch (Exception ex)
            {

                try
                {
                    if (requestBird != null)
                    {
                        BirdLogRequest.AddBirLog($"Request: {requestBird ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingMessageCustom) ?? Vacio}", UserId.Value);
                        BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio},Error:{ex.Message}", UserId.Value);
                        BirdTransacciones.AddBirdransaccion(TelCliente,
                            null, null,
                            null, false, UserId.Value, Cre_TransaccionesBird.SendRecordatorioPago);

                        _context.CreBirdLog.Add(BirdLogRequest);
                        _context.CreBirdLog.Add(BirdLogResponse);
                        _context.CreBirdTransacciones.Add(BirdTransacciones);
                        _context.SaveChanges();
                    }
                    return false;
                }
                catch (Exception)
                {

                    return false;
                }
            }
        }
        public bool SendMessageCustomInform(string TelCliente, string Message, int? UserId)
        {
            Cre_BirdLog BirdLogRequest = new Cre_BirdLog();
            Cre_BirdLog BirdLogResponse = new Cre_BirdLog();
            Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();
            SendTemplateVM ProcessingMessageCustom = null;

            string responseBird = null;
            string requestBird = $"{nameof(TelCliente)}:{TelCliente},{nameof(UserId)}:{UserId}";
            try
            {

                var BaseApi = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = GetApiMessagesUrl();

                SendMessage SendMessageCustomInformTemplate = new SendMessage(ApiKey, BaseApi, ApiUrlMessages);
                ProcessingMessageCustom = ProcessingSendMessageCustomTemplate(TelCliente, Message);
                var ResultCustomInformTemplate = SendMessageCustomInformTemplate.SendMessageCustomInform(ProcessingMessageCustom);

                responseBird = ResultCustomInformTemplate.Content;

                if (!ResultCustomInformTemplate.Estatus)
                    throw new Exception("Error Consulta Bird");

                BirdLogRequest.AddBirLog($"Request:{requestBird ?? Vacio}," +
                $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingMessageCustom) ?? Vacio}", UserId.Value);

                BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio}", UserId.Value);

                BirdTransacciones.AddBirdransaccion(TelCliente,
                    null, null,
                    null, true, UserId.Value, Cre_TransaccionesBird.SendMessageCustomInform);

                try
                {
                    _CreBirdLogRepository.Add(BirdLogRequest);
                    _CreBirdLogRepository.Add(BirdLogResponse);
                    _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                    _UnitOfWork.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }


            }
            catch (Exception ex)
            {

                try
                {
                    if (requestBird != null)
                    {
                        BirdLogRequest.AddBirLog($"Request: {requestBird ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingMessageCustom) ?? Vacio}", UserId.Value);
                        BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio},Error:{ex.Message}", UserId.Value);
                        BirdTransacciones.AddBirdransaccion(TelCliente,
                            null, null,
                            null, false, UserId.Value, Cre_TransaccionesBird.SendRecordatorioPago);

                        _CreBirdLogRepository.Add(BirdLogRequest);
                        _CreBirdLogRepository.Add(BirdLogResponse);
                        _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return false;
                }
                catch (Exception)
                {

                    return false;
                }
            }
        }
        public HttpResponseMessage SendOptionMenu(string TelCliente, int? UserId)
        {
            try
            {
                string DeletePrefig = TelCliente.Substring(3);

                var BaseApi = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = GetApiMessagesUrl();

                SendMessage SendCreditInfo = new SendMessage(ApiKey, BaseApi, ApiUrlMessages);
                var ProcessinCreditInfo = ProcessingOptionMenu(DeletePrefig);
                var ResponseCreditoInfo = SendCreditInfo.SendMessageOptionMenu(ProcessinCreditInfo);

                return Request.CreateResponse(HttpStatusCode.OK, "True");


            }
            catch (Exception ex)
            {

                return Request.CreateResponse(HttpStatusCode.OK, $"Error:{ex.Message}");
            }

        }

        public string ValidateCreditAuthorizeOrCurrent(string TelCliente)
        {
            try
            {
                bool Validate = ValidateCreditValids(TelCliente);
                if (!Validate)
                    return "False";

                return "True";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public HttpResponseMessage SendingAdvertisingWithoutStartingConversation(string TelCliente, List<WAPublicidadVM> WAPublicidadVM, int? UserId)
        {
            Cre_BirdLog BirdLogRequest = new Cre_BirdLog();
            Cre_BirdLog BirdLogResponse = new Cre_BirdLog();
            Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();
            SendPublicidadVM ProcessingPublicidad = null;

            string responseBird = null;
            string requestBird = $"{nameof(TelCliente)}:{TelCliente},{nameof(UserId)}:{UserId}";
            try
            {

                var BaseApi = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = GetApiMessagesUrl();

                SendMessage SendPublicidad = new SendMessage(ApiKey, BaseApi, ApiUrlMessages);
                ProcessingPublicidad = ProcessingSendPublicidad(WAPublicidadVM, TelCliente);

                var ResultPublicidad = SendPublicidad.SendMessagePublicidad(ProcessingPublicidad);


                responseBird = ResultPublicidad.Content;

                if (!ResultPublicidad.Estatus)
                    throw new Exception("Error Consulta Bird");

                BirdLogRequest.AddBirLog($"Request:{requestBird ?? Vacio}," +
                $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingPublicidad) ?? Vacio}", UserId.Value);

                BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio}", UserId.Value);

                BirdTransacciones.AddBirdransaccion(TelCliente,
                    null, null,
                    null, true, UserId.Value, Cre_TransaccionesBird.SendPublicidad);


                try
                {
                    _CreBirdLogRepository.Add(BirdLogRequest);
                    _CreBirdLogRepository.Add(BirdLogResponse);
                    _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, "True");
                }
                catch (Exception ex)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestBird != null)
                    {
                        BirdLogRequest.AddBirLog($"Request: {requestBird ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingPublicidad) ?? Vacio}", UserId.Value);
                        BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio},Error:{ex.Message}", UserId.Value);
                        BirdTransacciones.AddBirdransaccion(TelCliente,
                            null, null,
                            null, false, UserId.Value, Cre_TransaccionesBird.SendPublicidad);

                        _CreBirdLogRepository.Add(BirdLogRequest);
                        _CreBirdLogRepository.Add(BirdLogResponse);
                        _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateResponse(HttpStatusCode.OK, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateResponse(HttpStatusCode.OK, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }

            }
        }

        public string ValidatePublicidad()
        {
            try
            {

                var Publicidad = _CrePublicidadRepository.All
                    .Where(x => x.Activo && x.Canal == CanalPublicidad.WhatsApp)
                    .ToList();

                if (!Publicidad.Any())
                {
                    return "False";
                }
                return "True";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public bool GetChannelVerify()
        {
            try
            {

                var BaseApi = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrlMessages = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiUrlChannel").Valor;
                string WorkSpaceId = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "WorkSpaceId").Valor);
                string ChannelId = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ChannelId").Valor);
                string URL = ApiUrlMessages.Replace($"[{nameof(WorkSpaceId)}]", WorkSpaceId).Replace($"[{nameof(ChannelId)}]", ChannelId);

                SendMessage Bird = new SendMessage(ApiKey, BaseApi, URL);
                var ResultPublicidad = Bird.GetChannelVerify(null);

                if (!ResultPublicidad.Estatus)
                    throw new Exception("Error Consulta Bird");

                return true;

            }
            catch (Exception ex)
            {
                return false;
            }

        }
        #endregion

        #region POS
        public bool SendDiscountCode(string TelCliente,string Code, bool ProjectInProduction, int? UserId = 1)
        {
            Cre_BirdLog BirdLogRequest = new Cre_BirdLog();
            Cre_BirdLog BirdLogResponse = new Cre_BirdLog();
            Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();
            SendTemplateVM ProcesssingDiscountCode = null;

            string responseBird = null;
            string requestBird = $"{nameof(TelCliente)}:{TelCliente},{nameof(UserId)}:{UserId}";
            try
            {
                var Credentials = GetCredentialsMessages();

                SendMessage DiscountCode = new SendMessage(Credentials.ApiKey, Credentials.BaseApi, Credentials.Url);
                ProcesssingDiscountCode = ProcessingDiscountCode(TelCliente, Code);
                var ResultCreditAuthorize = DiscountCode.SendMessageTemplate(ProcesssingDiscountCode);
                responseBird = ResultCreditAuthorize.Content;

                if (!ResultCreditAuthorize.Estatus)
                    throw new Exception("Error Consulta Bird");

                BirdLogRequest.AddBirLog($"Request:{requestBird ?? Vacio}," +
                $"ProccesInternal:{JsonConvert.SerializeObject(ProcesssingDiscountCode) ?? Vacio}", UserId.Value);

                BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio}", UserId.Value);

                BirdTransacciones.AddBirdransaccion(TelCliente,
                    null, null,
                    null, true, UserId.Value, Cre_TransaccionesBird.SendDiscountCode);


                try
                {
                    _CreBirdLogRepository.Add(BirdLogRequest);
                    _CreBirdLogRepository.Add(BirdLogResponse);
                    _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                    _UnitOfWork.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestBird != null)
                    {
                        BirdLogRequest.AddBirLog($"Request: {requestBird ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcesssingDiscountCode) ?? Vacio}", UserId.Value);
                        BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio},Error:{ex.Message}", UserId.Value);
                        BirdTransacciones.AddBirdransaccion(TelCliente,
                            null, null,
                            null, false, UserId.Value, Cre_TransaccionesBird.SendDiscountCode);

                        _CreBirdLogRepository.Add(BirdLogRequest);
                        _CreBirdLogRepository.Add(BirdLogResponse);
                        _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return false;
                }
                catch (Exception)
                {

                    return false;
                }
            }
        }
        public bool SendMessageTicketPDF(string TelCliente,string PdfUrl,string PDFName, string Message, int UserId)
        {
            Cre_BirdLog BirdLogRequest = new Cre_BirdLog();
            Cre_BirdLog BirdLogResponse = new Cre_BirdLog();
            Cre_BirdTransacciones BirdTransacciones = new Cre_BirdTransacciones();
            SendTemplateVM ProcessingMessageTicket = null;

            string responseBird = null;
            string requestBird = $"{nameof(TelCliente)}:{TelCliente},{nameof(UserId)}:{UserId}";
            try
            {

                var Credentials = GetCredentialsMessages();

                SendMessage SendMessageTicketPDF = new SendMessage(Credentials.ApiKey, Credentials.BaseApi, Credentials.Url);
                ProcessingMessageTicket = ProcessingSendMessageTicketPDF(TelCliente,PdfUrl,PDFName, Message);
                var ResultTicketPDFTemplate = SendMessageTicketPDF.SendMessageTemplate(ProcessingMessageTicket);

                responseBird = ResultTicketPDFTemplate.Content;

                if (!ResultTicketPDFTemplate.Estatus)
                    throw new Exception("Error Consulta Bird");

                BirdLogRequest.AddBirLog($"Request:{requestBird ?? Vacio}," +
                $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingMessageTicket) ?? Vacio}", UserId);

                BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio}", UserId);

                BirdTransacciones.AddBirdransaccion(TelCliente,
                    null, null,
                    null, true, UserId, Cre_TransaccionesBird.SendTicketPDF);

                try
                {
                    _CreBirdLogRepository.Add(BirdLogRequest);
                    _CreBirdLogRepository.Add(BirdLogResponse);
                    _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                    _UnitOfWork.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }


            }
            catch (Exception ex)
            {

                try
                {
                    if (requestBird != null)
                    {
                        BirdLogRequest.AddBirLog($"Request: {requestBird ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingMessageTicket) ?? Vacio}", UserId);
                        BirdLogResponse.AddBirLog($"Response:{responseBird ?? Vacio},Error:{ex.Message}", UserId);
                        BirdTransacciones.AddBirdransaccion(TelCliente,
                            null, null,
                            null, false, UserId, Cre_TransaccionesBird.SendTicketPDF);

                        _CreBirdLogRepository.Add(BirdLogRequest);
                        _CreBirdLogRepository.Add(BirdLogResponse);
                        _CreBirdTransaccionesRepository.Add(BirdTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return false;
                }
                catch (Exception)
                {

                    return false;
                }
            }
        }

        #endregion

        #endregion

        #region Privates
        private string GetApiMessagesUrl()
        {
            string ApiUrlMessages = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "ApiUrlMessages").Valor;
            string WorkSpaceId = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "WorkSpaceId").Valor);
            string ChannelId = EncryptionService.Decrypt(_CreBirdConfigRepository.GetSingle(x => x.Nombre == "ChannelId").Valor);

            string URL = ApiUrlMessages.Replace($"[{nameof(WorkSpaceId)}]", WorkSpaceId).Replace($"[{nameof(ChannelId)}]", ChannelId);
            return URL;
        }

        private string GetApiMessagesUrl(ERPContext _context)
        {
            string ApiUrlMessages = _context.CreBirdConfig.FirstOrDefault(x => x.Nombre == "ApiUrlMessages").Valor;
            string WorkSpaceId = EncryptionService.Decrypt(_context.CreBirdConfig.FirstOrDefault(x => x.Nombre == "WorkSpaceId").Valor);
            string ChannelId = EncryptionService.Decrypt(_context.CreBirdConfig.FirstOrDefault(x => x.Nombre == "ChannelId").Valor);

            string URL = ApiUrlMessages.Replace($"[{nameof(WorkSpaceId)}]", WorkSpaceId).Replace($"[{nameof(ChannelId)}]", ChannelId);
            return URL;


        }
        private string FormatearFecha(DateTime Fecha)
        {
            CultureInfo culturaMX = new CultureInfo("es-MX");
            string fechaFormateada = Fecha.ToString("dd/MMMM/yyyy", culturaMX);
            TextInfo ti = culturaMX.TextInfo;
            fechaFormateada = ti.ToTitleCase(fechaFormateada);

            return fechaFormateada;
        }
        private ValidatePhone ValidatePhoneNumbeandCredit(string TelCliente)
        {
            ValidatePhone validate = new ValidatePhone();
            var DataCliente = _CreClienteRepository.GetSingle(x => x.Telefono == TelCliente);
            if (DataCliente != null)
            {
                var Creditos = DataCliente.Creditos.Count();
                if (Creditos <= 0)
                    validate.Credit = false;
            }
            else
            {
                validate.PhoneNumber = false;
                validate.Credit = false;
            }

            return validate;
        }

        private bool ValidateCreditValids(string TelCliente)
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

            if (!Creditos.Any() || Creditos == null)
                return false;


            return true;
        }
        private SendTemplateVM ProcessingSendCreditAuthorize(string TelCliente, int CreditoId)
        {
            try
            {
                string Locale = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Locale").Valor;
                string ProjectId = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "CreditAuthorizeProjectId").Valor;
                string Version = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "CreditAuthorizeVersion").Valor;
                string Type = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Type").Valor;


                var DataCredito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);

                string NombreContacto = $"{DataCredito.Cliente.Nombre} {DataCredito.Cliente.ApPaterno}";
                var amortizacionMasTemprana = DataCredito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault();

                if (amortizacionMasTemprana == null)
                    throw new Exception("Todas las amortizaciones han sido pagadas");

                string ProxPago = (amortizacionMasTemprana.SaldoPendienteCapital + amortizacionMasTemprana.SaldoPendienteIntereses).ToString("C2");
                string FechaPago = FormatearFecha(amortizacionMasTemprana.FechaVencim);

                SendTemplateVM CreditAuthorize = new SendTemplateVM
                {
                    receiver = new ReceiverVM
                    {
                        contacts = new List<Contact>
                    {
                        new Contact
                        {
                            identifierValue = $"+52{TelCliente}"
                        }
                    }
                    },
                    template = new Template
                    {
                        projectId = ProjectId,
                        version = Version,
                        locale = Locale,
                        parameters = new List<ParameterTP>
                    {
                        new ParameterTP
                        {
                            type =Type,
                            key ="NameCliente",
                            value =NombreContacto

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="CreditoId",
                            value =CreditoId.ToString()

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="FechaPago",
                            value =FechaPago

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="MontoPago",
                            value =ProxPago

                        }

                    }
                    }

                };
                return CreditAuthorize;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        private SendTemplateVM ProcessingDiscountCode(string TelCliente,string Code)
        {
            try
            {
                string Locale = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Locale").Valor;
                string ProjectId = "6b4e3809-dddb-40c3-a43b-1e84e8be76ef";
                string Version = "962fbbad-dfc2-492f-88a0-fe576644ef19";
                string Type = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Type").Valor;


                SendTemplateVM CreditAuthorize = new SendTemplateVM
                {
                    receiver = new ReceiverVM
                    {
                        contacts = new List<Contact>
                    {
                        new Contact
                        {
                            identifierValue = $"+52{TelCliente}"
                        }
                    }
                    },
                    template = new Template
                    {
                        projectId = ProjectId,
                        version = Version,
                        locale = Locale,
                        parameters = new List<ParameterTP>
                    {
                        new ParameterTP
                        {
                            type =Type,
                            key ="CodigoDescuento",
                            value =Code

                        }
                    }
                    }

                };
                return CreditAuthorize;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }


        private List<SendTemplateVM> ProcesssingCreditInfo(string TelCliente)
        {
            try
            {
                string Locale = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Locale").Valor;
                string ProjectId = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "CreditInfoProjectId").Valor;
                string Version = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "CreditInfoVersion").Valor;
                string Banco = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Banco").Valor;
                string Type = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Type").Valor;


                var DataClient = _CreClienteRepository.GetSingle(x => x.Telefono == TelCliente);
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

                List<SendTemplateVM> ListCreditInfo = new List<SendTemplateVM>();
                foreach (var Credito in Creditos)
                {

                    string NombreContacto = $"{DataClient.Nombre} {DataClient.ApPaterno}";

                    decimal Saldo = Credito.MontoMaximoCredito;

                    var amortizacionMasTemprana = Credito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault();

                    if (amortizacionMasTemprana == null)
                        continue;

                    decimal ProxPago = amortizacionMasTemprana.SaldoPendienteCapital + amortizacionMasTemprana.SaldoPendienteIntereses;
                    DateTime FechaPago = amortizacionMasTemprana.FechaVencim;
                    string ClabeBanco = Credito.stpClabe ?? " ";

                    SendTemplateVM CreditInfo = new SendTemplateVM
                    {
                        receiver = new ReceiverVM
                        {
                            contacts = new List<Contact>
                            {
                                new Contact
                                {
                                    identifierValue = $"+52{TelCliente}"
                                }
                            }
                        },
                        template = new Template
                        {
                            projectId = ProjectId,
                            version = Version,
                            locale = Locale,
                            parameters = new List<ParameterTP>
                            {
                                new ParameterTP
                                {
                                    type = Type,
                                    key ="CreditoId",
                                    value = Credito.Id.ToString("D8")
                                },
                                new ParameterTP
                                {
                                    type = Type,
                                    key ="Saldo",
                                    value = Saldo.ToString("C2")
                                },
                                new ParameterTP
                                {
                                    type = Type,
                                    key ="MontoPago",
                                    value = ProxPago.ToString("C2")
                                },
                                new ParameterTP
                                {
                                    type = Type,
                                    key ="FechaPago",
                                    value = FormatearFecha(FechaPago)
                                },
                                new ParameterTP
                                {
                                    type = Type,
                                    key ="Banco",
                                    value = Banco
                                },
                                new ParameterTP
                                {
                                    type = Type,
                                    key ="ClabeSTP",
                                    value = ClabeBanco
                                }
                            }
                        }
                    };

                    ListCreditInfo.Add(CreditInfo);
                }
                return ListCreditInfo;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }


        }
        private SendTemplateVM ProcessingSendPaymentReminder(string TelCliente, int CreditoId)
        {
            try
            {
                string Locale = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Locale").Valor;
                string ProjectId = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "PaymentReminderProjectId").Valor;
                string Version = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "PaymentReminderVersion").Valor;
                string Banco = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Banco").Valor;
                string Type = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Type").Valor;


                var DataCredito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);

                var amortizacionMasTemprana = DataCredito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault();

                if (amortizacionMasTemprana == null)
                    throw new Exception("Todas las amortizaciones han sido pagadas");

                string ProxPago = (amortizacionMasTemprana.SaldoPendienteCapital + amortizacionMasTemprana.SaldoPendienteIntereses).ToString("C2");
                string FechaPago = FormatearFecha(amortizacionMasTemprana.FechaVencim);
                string CuntaCableSTP = DataCredito.stpClabe ?? " ";

                SendTemplateVM CreditExpired = new SendTemplateVM
                {
                    receiver = new ReceiverVM
                    {
                        contacts = new List<Contact>
                    {
                        new Contact
                        {
                            identifierValue = $"+52{TelCliente}"
                        }
                    }
                    },
                    template = new Template
                    {
                        projectId = ProjectId,
                        version = Version,
                        locale = Locale,
                        parameters = new List<ParameterTP>
                    {
                        new ParameterTP
                        {
                            type =Type,
                            key ="CreditoId",
                            value =CreditoId.ToString()

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="FechaPago",
                            value =FechaPago

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="MontoPago",
                            value =ProxPago

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="Banco",
                            value =Banco

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="ClabeSTP",
                            value =CuntaCableSTP

                        }

                    }
                    }

                };
                return CreditExpired;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }

        }
        private List<SendTemplateVM> ProcessingSendPublicidadTemplate(string TelCliente)
        {
            try
            {
                string ProjectId = "12aae737-6d9c-4319-a1c4-267563f7a30a";
                string Version = "fe32d5ea-867e-41ca-a449-b752992cf39e";
                string Locale = "es-MX";

                string DeletePrefig = TelCliente.Substring(3);
                var DataClient = _CreClienteRepository.GetSingle(x => x.Telefono == DeletePrefig);
                if (DataClient == null)
                    throw new Exception("El telefono al que se va enviar la publicidad no existe en nuestra base de datos");

                var Publicidades = _CrePublicidadRepository.All.Where(x => x.Activo && x.Canal == CanalPublicidad.WhatsApp).ToList();

                List<SendTemplateVM> ListPublicidad = new List<SendTemplateVM>();

                foreach (var publicidad in Publicidades)
                {
                    SendTemplateVM CreditExpired = new SendTemplateVM
                    {
                        receiver = new ReceiverVM
                        {
                            contacts = new List<Contact>
                    {
                        new Contact
                        {
                            identifierValue = $"+52{DeletePrefig}"
                        }
                    }
                        },
                        template = new Template
                        {
                            projectId = ProjectId,
                            version = Version,
                            locale = Locale,
                            parameters = new List<ParameterTP>
                    {
                        new ParameterTP
                        {
                            type ="string",
                            key ="imageURL",
                            value = publicidad.FotoPath

                        },
                        new ParameterTP
                        {
                            type ="string",
                            key ="Name",
                            value =publicidad.Nombre
                        },
                        new ParameterTP
                        {
                            type ="string",
                            key ="Descript",
                            value = publicidad.Descripcion

                        },
                        new ParameterTP
                        {
                            type = "string",
                            key = "AltText",
                            value = "Para más detalles y compra, visita nuestra página"
                        }
                        }
                        }

                    };

                    ListPublicidad.Add(CreditExpired);
                }
                return ListPublicidad;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }

        }
        private SendTemplateVM ProcessingSendMessageCustomTemplate(ERPContext _context, string TelCliente, string Message)
        {
            try
            {
                string Locale = _context.CreBirdConfig.FirstOrDefault(x => x.Nombre == "Locale").Valor;
                string ProjectId = _context.CreBirdConfig.FirstOrDefault(x => x.Nombre == "MessageCustomProjectId").Valor;
                string Version = _context.CreBirdConfig.FirstOrDefault(x => x.Nombre == "MessageCustomVersion").Valor;
                string Type = _context.CreBirdConfig.FirstOrDefault(x => x.Nombre == "Type").Valor;



                var DataCliente = _context.CreCliente.FirstOrDefault(x => x.Telefono == TelCliente);


                SendTemplateVM MessageCustomInform = new SendTemplateVM
                {
                    receiver = new ReceiverVM
                    {
                        contacts = new List<Contact>
                    {
                        new Contact
                        {
                            identifierValue = $"+52{TelCliente}"
                        }
                    }
                    },
                    template = new Template
                    {
                        projectId = ProjectId,
                        version = Version,
                        locale = Locale,
                        parameters = new List<ParameterTP>
                    {
                        new ParameterTP
                        {
                            type =Type,
                            key ="Inform",
                            value =Message

                        }
                    }
                    }

                };
                return MessageCustomInform;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }

        }

        private SendTemplateVM ProcessingSendMessageCustomTemplate(string TelCliente, string Message)
        {
            try
            {
                string Locale = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Locale").Valor;
                string ProjectId = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "MessageCustomProjectId").Valor;
                string Version = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "MessageCustomVersion").Valor;
                string Type = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Type").Valor;


                SendTemplateVM MessageCustomInform = new SendTemplateVM
                {
                    receiver = new ReceiverVM
                    {
                        contacts = new List<Contact>
                    {
                        new Contact
                        {
                            identifierValue = $"+52{TelCliente}"
                        }
                    }
                    },
                    template = new Template
                    {
                        projectId = ProjectId,
                        version = Version,
                        locale = Locale,
                        parameters = new List<ParameterTP>
                    {
                        new ParameterTP
                        {
                            type =Type,
                            key ="Inform",
                            value =Message

                        }
                    }
                    }

                };
                return MessageCustomInform;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }

        }
        private SendTemplateVM ProcessingSendMessageTicketPDF(string TelCliente, string PdfUrl, string PDFName, string Message)
        {
            try
            {
                var keysNeeded = new[]
   {
                    "Locale","CityCellTicketV1ProjectId","CityCellTicketV1Version","Type",
                };

                var configDict = _CreBirdConfigRepository
                    .FindBy(c => keysNeeded.Contains(c.Nombre))
                    .ToDictionary(c => c.Nombre, c => c.Valor);

                var ConfigTicketPDF = new 
                {
                    Locale = configDict.ContainsKey("Locale") ? configDict["Locale"] : null,
                    ProjectId = EncryptionService.Decrypt(configDict.ContainsKey("CityCellTicketV1ProjectId") ? configDict["CityCellTicketV1ProjectId"] : null),
                    Version = EncryptionService.Decrypt(configDict.ContainsKey("CityCellTicketV1Version") ? configDict["CityCellTicketV1Version"] : null),
                    Type = configDict.ContainsKey("Type") ? configDict["Type"] : null,

                };

                SendTemplateVM MessageTicketPDF = new SendTemplateVM
                {
                    receiver = new ReceiverVM
                    {
                        contacts = new List<Contact>
                    {
                        new Contact
                        {
                            identifierValue = $"+52{TelCliente}"
                        }
                    }
                    },
                    template = new Template
                    {
                        projectId = ConfigTicketPDF.ProjectId,
                        version = ConfigTicketPDF.Version,
                        locale = ConfigTicketPDF.Locale,
                        parameters = new List<ParameterTP>
                    {
                        new ParameterTP
                        {
                            type =ConfigTicketPDF.Type,
                            key ="UrlPDF",
                            value =PdfUrl

                        },
                        new ParameterTP
                        {
                            type =ConfigTicketPDF.Type,
                            key ="NamePDF",
                            value =PDFName

                        },
                        new ParameterTP
                        {
                            type =ConfigTicketPDF.Type,
                            key ="TicketMessage",
                            value =Message

                        }
                    }
                    }

                };
                return MessageTicketPDF;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }

        }

        private SendOptionMenuVM ProcessingOptionMenu(string TelCliente)
        {
            SendOptionMenuVM optionMenu = new SendOptionMenuVM
            {
                receiver = new ReceiverVM
                {
                    contacts = new List<Contact>
                    {
                        new Contact
                        {
                           identifierValue = $"+52{TelCliente}"
                        }
                    }
                },
                body = new BodyOpMenuVM
                {
                    type = "list",
                    list = new ListOpMenuVM
                    {
                        items = new List<ItemOpMenuVM>
                        {
                            new ItemOpMenuVM
                            {
                                title = "Mi Información",
                                actions = new List<ActionOpMenuVM>
                                {
                                    new ActionOpMenuVM
                                    {
                                        type = "postback",
                                        postback = new PostbackOpMenuVM
                                        {
                                            payload = "postback-action-payload-1",
                                            text = "Información",
                                            metadata = new MetadataOpMenuVM
                                            {
                                                description = new DescriptionOpMenuVM
                                                {
                                                    label = "Información del credito"
                                                }
                                            }
                                        }
                                    }
                                }
                            },
                            new ItemOpMenuVM
                            {
                                title = "Mi estado de cuenta",
                                actions = new List<ActionOpMenuVM>
                                {
                                    new ActionOpMenuVM
                                    {
                                        type = "postback",
                                        postback = new PostbackOpMenuVM
                                        {
                                            payload = "postback-action-payload-2",
                                            text = "Estado Cuenta",
                                            metadata = new MetadataOpMenuVM
                                            {
                                                description = new DescriptionOpMenuVM
                                                {
                                                    label = "Solicitar el estado de cuenta"
                                                }
                                            }
                                        }
                                    }                                }
                            },
                            new ItemOpMenuVM
                            {
                                title = "Promociones CityCell",
                                actions = new List<ActionOpMenuVM>
                                {
                                    new ActionOpMenuVM
                                    {
                                        type = "postback",
                                        postback = new PostbackOpMenuVM
                                        {
                                            payload = "postback-action-payload-3",
                                            text = "Promociones",
                                            metadata = new MetadataOpMenuVM
                                            {
                                                description = new DescriptionOpMenuVM
                                                {
                                                    label = "Recibe nuestras últimas promociones y ofertas"
                                                }
                                            }
                                        }
                                    }                                }
                            },
                            new ItemOpMenuVM
                            {
                                title = "Codigo Referencia Pago",
                                actions = new List<ActionOpMenuVM>
                                {
                                    new ActionOpMenuVM
                                    {
                                        type = "postback",
                                        postback = new PostbackOpMenuVM
                                        {
                                            payload = "postback-action-payload-4",
                                            text = "Código de Referencia",
                                            metadata = new MetadataOpMenuVM
                                            {
                                                description = new DescriptionOpMenuVM
                                                {
                                                    label = "Solicitar código para pago en tiendas de conveniencia"
                                                }
                                            }
                                        }
                                    }                                }
                            }
                        },
                        title = "Menu Principal",
                        altText = "Presiona Opciones para ver las funciones disponibles",
                        text = "¿Qué te gustaría hacer?",
                        metadata = new ListMetadataOpMenu
                        {
                            button = new ButtonOpMenuVM
                            {
                                label = "Opciones"
                            }
                        }
                    }
                }
            };

            return optionMenu;
        }


        private SendTemplateVM ProcessingSendCreditExpired(string TelCliente, int CreditoId)
        {
            try
            {
                string Locale = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Locale").Valor;
                string ProjectId = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "CreditExpiredProjectId").Valor;
                string Version = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "CreditExpiredVersion").Valor;
                string Type = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Type").Valor;
                string Banco = _CreBirdConfigRepository.GetSingle(x => x.Nombre == "Banco").Valor;


                var DataCredito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);

                var amortizacionMasTemprana = DataCredito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault();

                if (amortizacionMasTemprana == null)
                    throw new Exception("Todas las amortizaciones han sido pagadas");

                string ProxPago = (amortizacionMasTemprana.SaldoPendienteCapital + amortizacionMasTemprana.SaldoPendienteIntereses).ToString("C2");
                string FechaPago = FormatearFecha(amortizacionMasTemprana.FechaVencim);
                string CuntaCableSTP = DataCredito.stpClabe ?? " ";

                SendTemplateVM CreditExpired = new SendTemplateVM
                {
                    receiver = new ReceiverVM
                    {
                        contacts = new List<Contact>
                    {
                        new Contact
                        {
                            identifierValue = $"+52{TelCliente}"
                        }
                    }
                    },
                    template = new Template
                    {
                        projectId = ProjectId,
                        version = Version,
                        locale = Locale,
                        parameters = new List<ParameterTP>
                    {
                        new ParameterTP
                        {
                            type =Type,
                            key ="CreditoId",
                            value =CreditoId.ToString()

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="PagoVencido",
                            value =FechaPago

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="MontoPago",
                            value =ProxPago

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="Banco",
                            value =Banco

                        },
                        new ParameterTP
                        {
                            type =Type,
                            key ="ClabeSTP",
                            value =CuntaCableSTP

                        }

                    }
                    }

                };
                return CreditExpired;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }

        }

        private SendPublicidadVM ProcessingSendPublicidad(List<WAPublicidadVM> listPublicidad, string TelCliente)
        {
            string TypeImg = "image";

            SendPublicidadVM Promociones = new SendPublicidadVM
            {
                receiver = new ReceiverVM
                {
                    contacts = new List<Contact>
                        {
                            new Contact { identifierValue = $"+52{TelCliente}" }
                        }
                },
                body = new BodyPublicidad
                {
                    type = TypeImg,
                    image = new PublicidadImageVM
                    {
                        images = new List<PublicidadImagesVM>()
                    }
                }
            };
            foreach (var image in listPublicidad)
            {
                string AltText = $"_¡Publicidad CityCell!!_ \n*{image.Name}* \n*Descripción:* {image.Descripcion}";
                Promociones.body.image.images.Add(new PublicidadImagesVM
                {

                    altText = AltText,
                    mediaUrl = image.FullPath,
                });
            }
            return Promociones;
        }


        #endregion

        #region Credentials
        private Credentials GetCredentialsMessages()
        {
            var keysNeeded = new[]
            {
                "BaseApi", "ApiKey", "WorkSpaceId", "ChannelId", "ApiUrlMessages"
            };

            var configDict = _CreBirdConfigRepository
                .FindBy(c => keysNeeded.Contains(c.Nombre))
                .ToDictionary(c => c.Nombre, c => c.Valor);

            var apiUrlTemplate = configDict.ContainsKey("ApiUrlMessages") ? configDict["ApiUrlMessages"] : null;

            var workSpaceId = EncryptionService.Decrypt(configDict.ContainsKey("WorkSpaceId") ? configDict["WorkSpaceId"] : null);
            var channelId = EncryptionService.Decrypt(configDict.ContainsKey("ChannelId") ? configDict["ChannelId"] : null);

            var credentials = new Credentials
            {
                BaseApi = configDict.ContainsKey("BaseApi") ? configDict["BaseApi"] : null,
                ApiKey = EncryptionService.Decrypt(configDict.ContainsKey("ApiKey") ? configDict["ApiKey"] : null),
                WorkSpaceId = workSpaceId,
                ChannelId = channelId,
                Url = apiUrlTemplate?
                    .Replace($"[{nameof(Credentials.WorkSpaceId)}]", workSpaceId)
                    .Replace($"[{nameof(Credentials.ChannelId)}]", channelId)
            };

            return credentials;
        }
        #endregion

        #region PrivateClass
        private class ValidatePhone
        {
            public bool PhoneNumber { get; set; } = true;
            public bool Credit { get; set; } = true;
        }
        private class Credentials
        {
            public string BaseApi { get; set; }
            public string ApiKey { get; set; }
            public string Url { get; set; }
            public string WorkSpaceId { get; set; }
            public string ChannelId { get; set; }

        }
        public class WAPublicidadVM
        {
            public string Name { get; set; }
            public string Descripcion { get; set; }
            public string FullPath { get; set; }
        }

        #endregion
    }
}
