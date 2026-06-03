using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers.SMSMasivos;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.SMSMasivos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface ISMSMasivosService
    {
        //Devuelve la cantidad de créditos disponibles en SMSMasivos.
        HttpResponseMessage CheckCreditsSMS(int? UserId);

        //Envía un código SMS de 6 dígitos al cliente especificado y lo almacena.
        HttpResponseMessage SendCodeSMS(string TelCliente, int CreditoId, int? UserId, bool ActiveSandBox = true);

        //Valida el código SMS asociado a un crédito específico.
        HttpResponseMessage ValidateCodeSMS(int CreditoId, string CodeSMS, int? UserId);

        //Envía un mensaje SMS de expiración de un crédito a un cliente específico.
        HttpResponseMessage SendCreditExpiredSMS(string TelCliente, int CreditoId, int? UserId, bool ActiveSandBox = true);

        //Envía un mensaje SMS de recordatorio de pago de crédito a un cliente específico.
        HttpResponseMessage SendPaymentReminderSMS(string TelCliente, int CreditoId, int? UserId, bool ActiveSandBox = true);

        //Envia un mensaje SMS personalizado a un Telefono de un cliente especifico.
        bool SendCustomMessageSMS(string TelCliente, string Message, int? UserId, bool ActiveSandBox = true);

        //Envia un mensaje SMS personalizado a un Telefono de un cliente especifico.
        bool SendCustomMessageSMS(ERPContext _context, string TelCliente, string Message, int? UserId, bool ActiveSandBox = true);

        // Genera un reporte de entregas de mensajes SMS masivos.
        // StartDate Example: 2024-10-18 00:00:00 
        // EndDate Example:2024-10-18 23:59:59 
        //Limite diario consulta : "10".
        object DeliveryReport(string StartDate, string EndDate, int? UserId);

        //Envia un mensaje SMS personalizado de vox a un celular de un cliente especifico.
        bool SendCustomVoiceMessageSMS(string TelCliente, string Message, int? UserId);

        // Crea una nueva agenda para envíos de SMS.
        bool CreateAgendaSMS(string NameAgenda, int? UserId);

        // Obtiene una lista de todas las agendas creadas.
        object GetAgendas(int? UserId);

        // Cambia el nombre de una agenda existente mediante su ListKey.
        bool AgendaChangeName(string NewName, string ListKey, int? UserId);

        // Elimina una agenda existente mediante su ListKey.
        bool DeleteAgenda(string ListKey, int? UserId);

        // Agrega o actualiza un contacto en una agenda especifica.
        object AddContactSMS(string list_key, string TelCliente, string Name, int? UserId);

        // Obtienes todos los contactos de una agenda especifica.
        object GetContactsByAgenda(string list_key, int? UserId);

        // Elimina un contacto en una agenda especifica.
        bool DeleteContactByAgenda(string ListKey, string Number, int? UserId);

        // Envía un código OTP por SMS o llamada al cliente especificado
        ResponseServiceSuccessVM ProcessingCodeSMSOTPRecord(string TelCliente, DateTime VigenciaSMS, bool Voice, int UserId);

        // Valida si el código OTP ingresado por el cliente es correcto y aún está vigente.
        bool ValidateCodeSMSOTP(string TelCliente, string CodeSMS, int UserId);

        // Restablece el número de celular de un cliente en caso de que ya haya sido validado previamente
        bool ProcessingCodeSMSOTPReset(string TelCliente, string CodeSMS, int UserId);

        // Reenvía un código OTP por SMS o llamada al cliente especificado
        ResponseServiceSuccessVM ProcessingCodeSMSOTResend(string TelCliente, DateTime VigenciaSMS, bool Voice, int UserId,bool ResetCode);

        // Envía un código de 6 dígitos al cliente especificado a través de SMS (por defecto) o llamada.
        // Para enviar el código por llamada, establecer el parámetro "Voice" en true.
        // Esta función automáticamente envía o reenvía un SMS o llamada si el código ha vencido o se encuentra vigente.
        HttpResponseMessage SendCodeSMSOTP(string TelCliente, int CreditoId, int UserId, bool Voice = false);
    }
    public class SMSMasivosService : ApiController, ISMSMasivosService
    {
        #region Propierties
        private readonly IEntityBaseRepository<Cre_SMSMasivosConfig> _CreSMSMasivosConfigRepository;
        private readonly IEntityBaseRepository<Cre_SMSMasivosLog> _CreSMSMasivosLogRepository;
        private readonly IEntityBaseRepository<Cre_SMSMasivosTransacciones> _CreSMSMasivosTransaccionesRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;

        protected readonly IUnitOfWork _UnitOfWork;

        private static string Vacio = "NULL";
        #endregion

        #region Constructor
        public SMSMasivosService(
              IEntityBaseRepository<Cre_SMSMasivosConfig> CreSMSMasivosConfigRepository
            , IEntityBaseRepository<Cre_SMSMasivosLog> CreSMSMasivosLogRepository
            , IEntityBaseRepository<Cre_SMSMasivosTransacciones> CreSMSMasivosTransaccionesRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IUnitOfWork unitOfWork)

        {
            _CreSMSMasivosConfigRepository = CreSMSMasivosConfigRepository;
            _CreSMSMasivosLogRepository = CreSMSMasivosLogRepository;
            _CreSMSMasivosTransaccionesRepository = CreSMSMasivosTransaccionesRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreClienteRepository = CreClienteRepository;
            _CreParametrosRepository = CreParametrosRepository;

            _UnitOfWork = unitOfWork;

            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        public SMSMasivosService()
        {
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        #endregion

        #region Actions
        public HttpResponseMessage CheckCreditsSMS(int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestCheckCreditsSMS = $",{nameof(UserId)}:{UserId}";
            string ResponseCheckCreditsSMS = null;

            string Credits = null;
            try
            {

                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLCredits = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLCredits").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLCredits);
                var ResultSMS = SMS.CheckCredits();

                ResponseCheckCreditsSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");

                dynamic responseJson = JsonConvert.DeserializeObject(ResponseCheckCreditsSMS);
                bool success = responseJson.success;
                if (!success)
                    throw new Exception(Resource.AnUnexpectedError);

                Credits = responseJson.credit;
                if (Credits == null)
                    throw new Exception($"{Resource.AnUnexpectedError}:Creditos fue null");

                SMSLogRequest.AddSMSLog($"Request:{requestCheckCreditsSMS}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{responseJson ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(Credits, null, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SolicitarCreditos);


                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, $"{nameof(Credits)}:{Credits}");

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
                    if (requestCheckCreditsSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(Credits, null,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SolicitarCreditos
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestCheckCreditsSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseCheckCreditsSMS ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                        _UnitOfWork.Commit();

                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
            }
        }
        public HttpResponseMessage SendCodeSMS(string TelCliente, int CreditoId, int? UserId, bool ActiveSandBox = true)
        {
            string CodeSMS = GenerateSixDigitCode();

            try
            {
                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (CreditoData == null)
                    throw new Exception($"El Identificardor no existe");

                var VigenciaCodigoSMS = CreditoData.VigenciaCodigoSMS;
                int MinutosVigenciaCodeSMS = int.Parse(_CreParametrosRepository.GetSingle(x => x.Nombre == "MinutosVigenciaCodigoSMS" && x.Categoria == "ParametrosGenerales").Valor);

                DateTime VigenciaSMS = DateTime.Now.AddMinutes(MinutosVigenciaCodeSMS);

                switch (VigenciaCodigoSMS)
                {
                    case null:

                        bool UpdateCredito = ProcessingUpdateCredito(CreditoId, VigenciaSMS, CodeSMS, UserId.Value);
                        if (!UpdateCredito)
                            throw new Exception($"Error Consulta SMSMasivos:{nameof(UpdateCredito)}");

                        bool SendMessage = ProcessingCodeSMS(TelCliente, CodeSMS, ActiveSandBox, UserId.Value);
                        if (!SendMessage)
                            throw new Exception($"Error Consulta SMSMasivos: {nameof(SendMessage)}")
                            { Data = { ["Continue"] = 1 } };

                        break;
                    case DateTime vigencia when vigencia <= DateTime.Now:
                        bool UpdateCreditoNovigente = ProcessingUpdateCredito(CreditoId, VigenciaSMS, CodeSMS, UserId);
                        if (!UpdateCreditoNovigente)
                            throw new Exception($"Error Consulta SMSMasivos:{nameof(UpdateCreditoNovigente)}");

                        bool SendMessageNoVigente = ProcessingCodeSMS(TelCliente, CodeSMS, ActiveSandBox, UserId);
                        if (!SendMessageNoVigente)
                            throw new Exception($"Error Consulta SMSMasivos: {nameof(SendMessageNoVigente)}")
                            { Data = { ["Continue"] = 1 } };
                        break;
                    default:
                        var CodeExist = GetCodeExist(CreditoId);

                        CodeSMS = CodeExist;


                        var SendMessageVigente = ProcessingCodeSMS(TelCliente, CodeExist, ActiveSandBox, UserId);
                        if (!SendMessageVigente)
                            throw new Exception($"Error Consulta SMSMasivos:{nameof(SendMessageVigente)}")
                            { Data = { ["Continue"] = 1 } };

                        break;
                }

                _UnitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK, $"Codigo {CodeSMS} SMS Enviado");




            }
            catch (Exception ex)
            {
                bool Continue = false;
                if (ex.Data.Contains("Continue"))
                    Continue = true;

                try
                {
                    Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
                    Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
                    Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

                    string requestProcessingCodeSMS = $"{nameof(TelCliente)}:{TelCliente}" +
                    $",{nameof(CreditoId)}:{CreditoId}" +
                    $",{nameof(UserId)}:{UserId}";
                    string ResponseProcessingCodeSMS = null;

                    string ProcessingMessageSMS = null;
                    if (requestProcessingCodeSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(CreditoId.ToString(), TelCliente,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SolicitudCodigoSMS
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestProcessingCodeSMS}" +
                            $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseProcessingCodeSMS ?? Vacio},Error:{ex.Message}", UserId.Value);


                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                        _UnitOfWork.Commit();

                    }
                    if (Continue)
                        return Request.CreateResponse(HttpStatusCode.OK, $"Codigo {CodeSMS} SMS Enviado");

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
                catch (Exception)
                {
                    if (Continue)
                        return Request.CreateResponse(HttpStatusCode.OK, $"Codigo {CodeSMS} SMS Enviado");

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
            }
        }
        public HttpResponseMessage ValidateCodeSMS(int CreditoId, string CodeSMS, int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestValidateCodeSMS = $"{nameof(CreditoId)}:{CreditoId}" +
            $",{nameof(CodeSMS)}:{CodeSMS}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseValidateCodeSMS = null;

            try
            {
                var ValidateCode = ProcessingValidateCodeSMS(CreditoId, CodeSMS);
                ResponseValidateCodeSMS = ValidateCode.ToString();

                if (ValidateCode)
                    throw new Exception("Codigo Expirado");

                SMSLogRequest.AddSMSLog($"Request:{requestValidateCodeSMS}", UserId.Value);
                SMSLogResponse.AddSMSLog($"Response:{ResponseValidateCodeSMS ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(CreditoId.ToString(), CodeSMS, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SolicitudValidarCodigo);


                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
                    if (requestValidateCodeSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(CreditoId.ToString(), CodeSMS,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SolicitudValidarCodigo
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestValidateCodeSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseValidateCodeSMS ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
            }
        }
        public HttpResponseMessage SendCreditExpiredSMS(string TelCliente, int CreditoId, int? UserId, bool ActiveSandBox = true)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestSendCreditExpiredSMS = $"{nameof(TelCliente)}:{TelCliente}" +
            $",{nameof(CreditoId)}:{CreditoId}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseSendCreditExpiredSMS = null;

            string ProcessingMessageSMS = null;
            try
            {
                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLSendSMS = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLSendSMS").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLSendSMS);
                var ConfigSMS = ConfigurationSMS();
                ProcessingMessageSMS = ProcessingMessageCreditExpiredSMS(TelCliente, CreditoId);
                var ResultSMS = SMS.SendSMS(ProcessingMessageSMS, TelCliente, ConfigSMS.CountryCode, ActiveSandBox);

                ResponseSendCreditExpiredSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");

                SMSLogRequest.AddSMSLog($"Request:{requestSendCreditExpiredSMS}" +
                    $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{ResponseSendCreditExpiredSMS ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(CreditoId.ToString(), TelCliente, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SendCreditoExpirado);
                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
                    if (requestSendCreditExpiredSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(CreditoId.ToString(), TelCliente,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SendCreditoExpirado
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestSendCreditExpiredSMS}" +
                            $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseSendCreditExpiredSMS ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
            }
        }
        public HttpResponseMessage SendPaymentReminderSMS(string TelCliente, int CreditoId, int? UserId, bool ActiveSandBox = true)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestSendPaymentReminderSMS = $"{nameof(TelCliente)}:{TelCliente}" +
            $",{nameof(CreditoId)}:{CreditoId}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseSendPaymentReminderSMS = null;

            string ProcessingMessageSMS = null;
            try
            {
                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLSendSMS = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLSendSMS").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLSendSMS);
                var ConfigSMS = ConfigurationSMS();
                ProcessingMessageSMS = ProcessingMessagePaymentReminderSMS(TelCliente, CreditoId);
                var ResultSMS = SMS.SendSMS(ProcessingMessageSMS, TelCliente, ConfigSMS.CountryCode, ActiveSandBox);

                ResponseSendPaymentReminderSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");

                SMSLogRequest.AddSMSLog($"Request:{requestSendPaymentReminderSMS}" +
                    $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{ResponseSendPaymentReminderSMS ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(CreditoId.ToString(), TelCliente, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SendRecordatorioPago);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
                    if (requestSendPaymentReminderSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(CreditoId.ToString(), TelCliente,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SendRecordatorioPago
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestSendPaymentReminderSMS}" +
                            $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseSendPaymentReminderSMS ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }

            }
        }

        public bool SendCustomMessageSMS(string TelCliente, string Message, int? UserId, bool ActiveSandBox = true)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestSendCustomMessageSMS = $"{nameof(TelCliente)}:{TelCliente}" +
            $",{nameof(Message)}:{Message}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseSendCustomMessageSMS = null;

            bool ProcessingMessageSMS = false;
            try
            {
                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLSendSMS = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLSendSMS").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLSendSMS);
                var ConfigSMS = ConfigurationSMS();
                ProcessingMessageSMS = ProcessingMessageCustomSMS(TelCliente);

                var ResultSMS = SMS.SendSMS(Message, TelCliente, ConfigSMS.CountryCode, ActiveSandBox);
                ResponseSendCustomMessageSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");



                SMSLogRequest.AddSMSLog($"Request:{requestSendCustomMessageSMS}" +
                    $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{ResponseSendCustomMessageSMS ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, null, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SendCustomMessage);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
                    if (requestSendCustomMessageSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, null,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SendCustomMessage
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestSendCustomMessageSMS}" +
                            $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseSendCustomMessageSMS ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
        public bool SendCustomMessageSMS(ERPContext _context, string TelCliente, string Message, int? UserId, bool ActiveSandBox = true)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestSendCustomMessageSMS = $"{nameof(TelCliente)}:{TelCliente}" +
            $",{nameof(Message)}:{Message}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseSendCustomMessageSMS = null;

            bool ProcessingMessageSMS = false;
            try
            {
                var ApiKeyPROD = EncryptionService.Decrypt(_context.CreSMSMasivosConfig.FirstOrDefault(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _context.CreSMSMasivosConfig.FirstOrDefault(x => x.Nombre == "BaseApi").Valor;
                var ApiURLSendSMS = _context.CreSMSMasivosConfig.FirstOrDefault(x => x.Nombre == "ApiURLSendSMS").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLSendSMS);
                var ConfigSMS = ConfigurationSMS(_context);
                ProcessingMessageSMS = ProcessingMessageCustomSMS(_context, TelCliente);

                var ResultSMS = SMS.SendSMS(Message, TelCliente, ConfigSMS.CountryCode, ActiveSandBox);
                ResponseSendCustomMessageSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");



                SMSLogRequest.AddSMSLog($"Request:{requestSendCustomMessageSMS}" +
                    $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{ResponseSendCustomMessageSMS ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, null, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SendCustomMessage);

                try
                {
                    _context.CreSMSMasivosLogg.Add(SMSLogRequest);
                    _context.CreSMSMasivosLogg.Add(SMSLogResponse);
                    _context.CreSMSMasivosTransacciones.Add(SMSTransacciones);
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
                    if (requestSendCustomMessageSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, null,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SendCustomMessage
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestSendCustomMessageSMS}" +
                            $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseSendCustomMessageSMS ?? Vacio},Error:{ex.Message}", UserId.Value);


                        _context.CreSMSMasivosLogg.Add(SMSLogRequest);
                        _context.CreSMSMasivosLogg.Add(SMSLogResponse);
                        _context.CreSMSMasivosTransacciones.Add(SMSTransacciones);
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


        public object DeliveryReport(string StartDate, string EndDate, int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestDeliveryReport = $"{nameof(StartDate)}:{StartDate}" +
            $",{nameof(EndDate)}:{EndDate}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseDeliveryReport = null;

            try
            {
                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLDeliveryReport = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLDeliveryReport").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLDeliveryReport);
                var ConfigSMS = ConfigurationSMS();

                var ResultSMS = SMS.DeliveryReport(StartDate, EndDate);
                ResponseDeliveryReport = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");

                SMSDeliveryReportVM ResponseData = JsonConvert.DeserializeObject<SMSDeliveryReportVM>(ResponseDeliveryReport);

                SMSLogRequest.AddSMSLog($"Request:{requestDeliveryReport}", UserId.Value);
                SMSLogResponse.AddSMSLog($"Response:{ResponseDeliveryReport ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(StartDate, EndDate, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SolicitarReportdeEntrega);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    //_context.CreSMSMasivosLogg.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                    _UnitOfWork.Commit();
                    return ResponseData;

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
                    if (requestDeliveryReport != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(StartDate, null,
                            EndDate, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SolicitarReportdeEntrega
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestDeliveryReport}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseDeliveryReport ?? Vacio},Error:{ex.Message}", UserId.Value);


                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        //_context.CreSMSMasivosLogg.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                        _UnitOfWork.Commit();

                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }

            }
        }

        public bool SendCustomVoiceMessageSMS(string TelCliente, string Message, int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestSendCustomMessageSMS = $"{nameof(TelCliente)}:{TelCliente}" +
            $",{nameof(Message)}:{Message}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseSendCustomMessageSMS = null;

            bool ProcessingMessageSMS = false;
            try
            {

                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLSendVoice = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLSendVoice").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLSendVoice);
                var ConfigSMS = ConfigurationSMS();
                ProcessingMessageSMS = ProcessingMessageCustomSMS(TelCliente);

                var ResultSMS = SMS.SendSMSVoice(Message, TelCliente, ConfigSMS.CountryCode);
                ResponseSendCustomMessageSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");



                SMSLogRequest.AddSMSLog($"Request:{requestSendCustomMessageSMS}" +
                    $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{ResponseSendCustomMessageSMS ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, null, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SendCustomVoiceMessage);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
                    if (requestSendCustomMessageSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, null,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SendCustomVoiceMessage
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestSendCustomMessageSMS}" +
                            $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseSendCustomMessageSMS ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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

        public bool CreateAgendaSMS(string NameAgenda, int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestAgendaAddSMS = $"{nameof(NameAgenda)}:{NameAgenda}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseAgendaAddSMS = null;

            bool ProcessingMessageSMS = false;
            try
            {

                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLAgendaAdd = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLAgendaAdd").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLAgendaAdd);

                var ResultSMS = SMS.CreateAgenda(NameAgenda);
                ResponseAgendaAddSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");



                SMSLogRequest.AddSMSLog($"Request:{requestAgendaAddSMS}" +
                    $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{ResponseAgendaAddSMS ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(NameAgenda, null, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.CreateAgenda);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
                    if (requestAgendaAddSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(NameAgenda, null,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.CreateAgenda
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestAgendaAddSMS}" +
                            $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseAgendaAddSMS ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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

        public object GetAgendas(int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestGetAgendas = $",{nameof(UserId)}:{UserId}";
            string ResponseAgendas = null;

            try
            {

                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLAgendaGet = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLAgendaGet").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLAgendaGet);
                var ResultSMS = SMS.GetAgendas();
                ResponseAgendas = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");

                SMSGetAgendasVM ResponseData = JsonConvert.DeserializeObject<SMSGetAgendasVM>(ResponseAgendas);

                SMSLogRequest.AddSMSLog($"Request:{requestGetAgendas}", UserId.Value);
                SMSLogResponse.AddSMSLog($"Response:{ResponseAgendas ?? Vacio}", UserId.Value);


                SMSTransacciones.AddSMSMasivosTransaccion(UserId.Value.ToString(), null, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SolicitarAgendas);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    //_CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                    _UnitOfWork.Commit();
                    return ResponseData;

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
                    if (requestGetAgendas != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(UserId.Value.ToString(), null,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SolicitarAgendas
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestGetAgendas}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseAgendas ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        //_CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }

            }
        }

        public bool AgendaChangeName(string NewName, string ListKey, int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestAgendaChangeName = $"{nameof(NewName)}:{NewName} " +
            $",{nameof(ListKey)}:{ListKey}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseAgendaChangeName = null;

            try
            {

                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLAgendaChangeName = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLAgendaChangeName").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLAgendaChangeName);

                var ResultSMS = SMS.AgendaChangeName(NewName, ListKey);
                ResponseAgendaChangeName = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");



                SMSLogRequest.AddSMSLog($"Request:{requestAgendaChangeName}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{ResponseAgendaChangeName ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(NewName, ListKey, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.AgendaChangeName);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
                    if (requestAgendaChangeName != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(NewName, ListKey,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.AgendaChangeName
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestAgendaChangeName}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseAgendaChangeName ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
        public bool DeleteAgenda(string ListKey, int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestDeleteAgenda = $"{nameof(ListKey)}:{ListKey} " +
            $",{nameof(UserId)}:{UserId}";
            string ResponseDeleteAgenda = null;

            try
            {

                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLAgendaDelete = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLAgendaDelete").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLAgendaDelete);

                var ResultSMS = SMS.DeleteAgenda(ListKey);
                ResponseDeleteAgenda = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");



                SMSLogRequest.AddSMSLog($"Request:{requestDeleteAgenda}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{ResponseDeleteAgenda ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(ListKey, null, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.DeleteAgenda);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
                    if (requestDeleteAgenda != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(ListKey, null,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.DeleteAgenda
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestDeleteAgenda}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseDeleteAgenda ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
        public object AddContactSMS(string list_key, string TelCliente, string Name, int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestAddContatsSMS = $"{nameof(TelCliente)}:{TelCliente}" +
            $",{nameof(list_key)}:{list_key}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseAddContatsSMS = null;

            try
            {

                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLAddContacts = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLAddContacts").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLAddContacts);
                var ResultSMS = SMS.AddContact(list_key, TelCliente, Name);
                ResponseAddContatsSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");

                dynamic ResponseData = JsonConvert.DeserializeObject(ResponseAddContatsSMS);

                SMSLogRequest.AddSMSLog($"Request:{requestAddContatsSMS}", UserId.Value);
                SMSLogResponse.AddSMSLog($"Response:{ResponseAddContatsSMS ?? Vacio}", UserId.Value);


                SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, list_key, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.AgregarContacto);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                    _UnitOfWork.Commit();
                    return ResponseData;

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
                    if (requestAddContatsSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, list_key,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.AgregarContacto
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestAddContatsSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseAddContatsSMS ?? Vacio},Error:{ex.Message}", UserId.Value);


                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }

            }
        }

        public object GetContactsByAgenda(string list_key, int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestGetContatsSMS = $"{nameof(list_key)}:{list_key}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseGetContatsSMS = null;

            try
            {

                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLGetContactsByAgenda = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLGetContactsByAgenda").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLGetContactsByAgenda);
                var ResultSMS = SMS.GetContacts(list_key);
                ResponseGetContatsSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");

                dynamic ResponseData = JsonConvert.DeserializeObject(ResponseGetContatsSMS);

                SMSLogRequest.AddSMSLog($"Request:{requestGetContatsSMS}", UserId.Value);
                SMSLogResponse.AddSMSLog($"Response:{ResponseGetContatsSMS ?? Vacio}", UserId.Value);


                SMSTransacciones.AddSMSMasivosTransaccion(list_key, null, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SolicitarContactosPorAgenda);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                    _UnitOfWork.Commit();
                    return ResponseData;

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
                    if (requestGetContatsSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(list_key, null,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.SolicitarContactosPorAgenda
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestGetContatsSMS}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseGetContatsSMS ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }

            }
        }

        public bool DeleteContactByAgenda(string ListKey, string TelCliente, int? UserId)
        {
            Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
            Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
            Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

            string requestDeleteContact = $"{nameof(ListKey)}:{ListKey} " +
            $",{nameof(TelCliente)}:{TelCliente}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseDeleteContact = null;

            try
            {

                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLDeleteContactsByAgenda = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLDeleteContactsByAgenda").Valor;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLDeleteContactsByAgenda);

                var ResultSMS = SMS.DeleteContacts(ListKey, TelCliente);
                ResponseDeleteContact = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception("Error Consulta SMSMasivos");



                SMSLogRequest.AddSMSLog($"Request:{requestDeleteContact}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{ResponseDeleteContact ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, ListKey, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.DeleteContact);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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
                    if (requestDeleteContact != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, ListKey,
                            null, null, false,
                            UserId.Value,
                            Cre_SMSMasivosEnums.DeleteContact
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestDeleteContact}", UserId.Value);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseDeleteContact ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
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

        #region Privates
        private string GenerateSixDigitCode()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }
        private string ProcessingMessageCodeSMS(string CodeSMS)
        {
            string Message = $"Su código de verificación para CityCell es: {CodeSMS}";
            return Message;
        }
        private string GetCodeExist(int creditoId)
        {
            var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == creditoId);
            if (CreditoData == null)
                throw new Exception("No existe el ID");

            return CreditoData.SMSCode;
        }

        private ConfigSMS ConfigurationSMS()
        {
            string CountryCode = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "CountryCode").Valor;
            ConfigSMS SMS = new ConfigSMS
            {
                CountryCode = CountryCode,
            };
            return SMS;
        }

        private ConfigSMSOTP ConfigurationSMSOTP()
        {
            string CountryCode = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "CountryCode").Valor;
            string Company = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "Company").Valor;
            string Template = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "Template").Valor;
            string TypeCode = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "TypeCode").Valor;
            string CodeLength = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "CodeLength").Valor;

            return new ConfigSMSOTP { CountryCode = CountryCode, Company= Company, Template = Template, TypeCode = TypeCode, CodeLength = CodeLength };
        }

        private ConfigSMS ConfigurationSMS(ERPContext _context)
        {
            string CountryCode = _context.CreSMSMasivosConfig.FirstOrDefault(x => x.Nombre == "CountryCode").Valor;
            ConfigSMS SMS = new ConfigSMS
            {
                CountryCode = CountryCode,
            };
            return SMS;
        }
        private bool ProcessingCodeSMS(string TelCliente, string CodeSMS, bool ActiveSandBox, int? UserId)
        {
            try
            {
                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLSendSMS = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLSendSMS").Valor;

                Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
                Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
                Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

                string requestProcessingCodeSMS = $"{nameof(TelCliente)}:{TelCliente}" +
                $",{nameof(CodeSMS)}:{CodeSMS}" +
                $",{nameof(UserId)}:{UserId}";
                string ResponseProcessingCodeSMS = null;

                string ProcessingMessageSMS = null;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLSendSMS);
                var ConfigSMS = ConfigurationSMS();
                ProcessingMessageSMS = ProcessingMessageCodeSMS(CodeSMS);
                var ResultSMS = SMS.SendSMS(ProcessingMessageSMS, TelCliente, ConfigSMS.CountryCode, ActiveSandBox);

                ResponseProcessingCodeSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception($"Error Consulta SMSMasivos:{ResponseProcessingCodeSMS}");

                SMSLogRequest.AddSMSLog($"Request:{requestProcessingCodeSMS}" +
                    $"ProcesingInternal:{ProcessingMessageSMS}", UserId.Value);

                SMSLogResponse.AddSMSLog($"Response:{ResponseProcessingCodeSMS ?? Vacio}", UserId.Value);

                SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, CodeSMS, null, null, true, UserId.Value,
                    Cre_SMSMasivosEnums.SolicitudCodigoSMS);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                }
                catch (Exception)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message)
                { Data = { ["Continue"] = 1 } };
            }
        }

        public HttpResponseMessage SendCodeSMSOTP(string TelCliente, int CreditoId, int UserId, bool Voice = false)
        {
            try
            {
                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (CreditoData == null)
                    throw new Exception(Resource.TheIdentifierDoesNotExist);

                var VigenciaCodigoSMS = CreditoData.VigenciaCodigoSMS;
                string CodeSMS = "";
                int MinutosVigenciaCodeSMS = int.Parse(_CreParametrosRepository.GetSingle(x => x.Nombre == "MinutosVigenciaCodigoSMS" && x.Categoria == "ParametrosGenerales").Valor);

                DateTime VigenciaSMS = DateTime.Now.AddMinutes(MinutosVigenciaCodeSMS);

                switch (VigenciaCodigoSMS)
                {
                    case null:
                        var SendMessage = ProcessingCodeSMSOTPRecord(TelCliente, VigenciaSMS ,Voice, UserId);
                        if (!SendMessage.Success)
                            throw new Exception($"Error Consulta SMSMasivos:{nameof(SendMessage)}");

                        CodeSMS = SendMessage.Message;

                        bool UpdateCredito = ProcessingUpdateCredito(CreditoId, VigenciaSMS, CodeSMS, UserId);
                        if (!UpdateCredito)
                            throw new Exception($"Error Consulta SMSMasivos:{nameof(UpdateCredito)}");

                        break;
                    case DateTime vigencia when vigencia <= DateTime.Now:
                        var SendMessageNoVigente = ProcessingCodeSMSOTResend(TelCliente, VigenciaSMS, Voice, UserId,true);

                        if (!SendMessageNoVigente.Success)
                            throw new Exception($"Error Consulta SMSMasivos:{nameof(SendMessageNoVigente)}");

                        CodeSMS = SendMessageNoVigente.Message;

                        bool UpdateCreditoNovigente = ProcessingUpdateCredito(CreditoId, VigenciaSMS, CodeSMS, UserId);
                        if (!UpdateCreditoNovigente)
                            throw new Exception($"Error Consulta SMSMasivos:{nameof(UpdateCreditoNovigente)}");
                        break;
                    default:
                        var SendMessageVigente = ProcessingCodeSMSOTResend(TelCliente, VigenciaSMS, Voice, UserId,false);
                        if (!SendMessageVigente.Success)
                            throw new Exception($"Error Consulta SMSMasivos:{nameof(SendMessageVigente)}");

                        CodeSMS = SendMessageVigente.Message;
                        break;
                }

                _UnitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK, $"Codigo {CodeSMS} SMS Enviado");




            }
            catch (Exception ex)
            {
                try
                {
                    Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
                    Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
                    Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

                    string requestProcessingCodeSMS = $"{nameof(TelCliente)}:{TelCliente}" +
                    $",{nameof(CreditoId)}:{CreditoId}" +
                    $",{nameof(UserId)}:{UserId}";
                    string ResponseProcessingCodeSMS = null;

                    string ProcessingMessageSMS = null;
                    if (requestProcessingCodeSMS != null)
                    {

                        SMSTransacciones.AddSMSMasivosTransaccion(CreditoId.ToString(), TelCliente,
                            null, null, false,
                            UserId,
                            Cre_SMSMasivosEnums.SolicitudCodigoSMS
                            );

                        SMSLogRequest.AddSMSLog($"Request:{requestProcessingCodeSMS}" +
                            $"ProcesingInternal:{ProcessingMessageSMS}", UserId);
                        SMSLogResponse.AddSMSLog($"Response:{ResponseProcessingCodeSMS ?? Vacio},Error:{ex.Message}", UserId);


                        _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                        _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                        _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                        _UnitOfWork.Commit();

                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError} : {ex.Message}");
                }
            }
        }


        public ResponseServiceSuccessVM ProcessingCodeSMSOTPRecord(string TelCliente, DateTime VigenciaSMS,bool Voice, int UserId)
        {
            try
            {
                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLSendSMSOTP = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLSendCodeSMSOTPRecord").Valor;

                Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
                Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
                Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

                string requestProcessingCodeSMS = $"{nameof(TelCliente)}:{TelCliente}" +
                $",{nameof(VigenciaSMS)}:{VigenciaSMS}" +
                $",{nameof(UserId)}:{UserId}";
                string ResponseProcessingCodeSMS = null;


                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLSendSMSOTP);
                var ConfigSMS = ConfigurationSMSOTP();
                var ResultSMS = SMS.SendSMSOTP(TelCliente, 
                    ConfigSMS.CountryCode, 
                    ConfigSMS.Company, 
                    ConfigSMS.Template, 
                    Voice, 
                    ConfigSMS.TypeCode, 
                    ConfigSMS.CodeLength,
                    VigenciaSMS.ToString("yyyy-MM-dd HH:mm:ss"));

                ResponseProcessingCodeSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus) 
                {
                    dynamic responseError = JsonConvert.DeserializeObject<dynamic>(ResponseProcessingCodeSMS);
                    string code = responseError.code;
                    if (code == "verification_02" || code== "verification_03")
                    {
                        var SendMessageNoVigente = ProcessingCodeSMSOTResend(TelCliente, VigenciaSMS, Voice, UserId, true);
                        if (SendMessageNoVigente.Success)
                            return new ResponseServiceSuccessVM { Success = true, Message = SendMessageNoVigente.Message };

                    }
                    throw new Exception($"Error Consulta SMSMasivos:{ResponseProcessingCodeSMS}");
                }

                dynamic response = JsonConvert.DeserializeObject<dynamic>(ResponseProcessingCodeSMS);
                string CodeSMS = response.verification_code;

                SMSLogRequest.AddSMSLog($"Request:{requestProcessingCodeSMS}", UserId);
                SMSLogResponse.AddSMSLog($"Response:{ResponseProcessingCodeSMS ?? Vacio}", UserId);

                SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, CodeSMS, null, null, true, UserId,
                    Cre_SMSMasivosEnums.SolicitudCodigoSMSOTP);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                }
                catch (Exception)
                {
                    return new ResponseServiceSuccessVM { Success = false};
                }
                return new ResponseServiceSuccessVM { Success = true,Message = CodeSMS};
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public bool ValidateCodeSMSOTP(string TelCliente, string CodeSMS, int UserId)
        {
            try
            {
                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLSendSMSOTP = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLCodeSMSOTPValidate").Valor;

                Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
                Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
                Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

                string requestProcessingCodeSMS = $"{nameof(TelCliente)}:{TelCliente}" +
                $",{nameof(CodeSMS)}:{CodeSMS}" +
                $",{nameof(UserId)}:{UserId}";
                string ResponseProcessingCodeSMS = null;

                string ProcessingMessageSMS = null;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLSendSMSOTP);
                ProcessingMessageSMS = ProcessingMessageCodeSMS(CodeSMS);
                var ResultSMS = SMS.SendSMSOTPCheck(TelCliente, CodeSMS);

                ResponseProcessingCodeSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception($"Error Consulta SMSMasivos:{ResponseProcessingCodeSMS}");

                SMSLogRequest.AddSMSLog($"Request:{requestProcessingCodeSMS}" +
                    $"ProcesingInternal:{ProcessingMessageSMS}", UserId);

                SMSLogResponse.AddSMSLog($"Response:{ResponseProcessingCodeSMS ?? Vacio}", UserId);

                SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, CodeSMS, null, null, true, UserId,
                    Cre_SMSMasivosEnums.SolicitudValidarCodigoOTP);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                }
                catch (Exception)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public bool ProcessingCodeSMSOTPReset(string TelCliente, string CodeSMS, int UserId)
        {
            try
            {
                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLSendSMSOTP = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLSendCodeSMSOTPReset").Valor;

                Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
                Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
                Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

                string requestProcessingCodeSMS = $"{nameof(TelCliente)}:{TelCliente}" +
                $",{nameof(CodeSMS)}:{CodeSMS}" +
                $",{nameof(UserId)}:{UserId}";
                string ResponseProcessingCodeSMS = null;

                string ProcessingMessageSMS = null;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLSendSMSOTP);
                var ConfigSMS = ConfigurationSMS();
                ProcessingMessageSMS = ProcessingMessageCodeSMS(CodeSMS);
                var ResultSMS = SMS.SendSMSOTPreset(TelCliente, ConfigSMS.CountryCode);

                ResponseProcessingCodeSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception($"Error Consulta SMSMasivos:{ResponseProcessingCodeSMS}");

                SMSLogRequest.AddSMSLog($"Request:{requestProcessingCodeSMS}" +
                    $"ProcesingInternal:{ProcessingMessageSMS}", UserId);

                SMSLogResponse.AddSMSLog($"Response:{ResponseProcessingCodeSMS ?? Vacio}", UserId);

                SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, CodeSMS, null, null, true, UserId,
                    Cre_SMSMasivosEnums.SolicitudResetCodigoOTP);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                }
                catch (Exception)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public ResponseServiceSuccessVM ProcessingCodeSMSOTResend(string TelCliente,DateTime VigenciaSMS ,bool Voice, int UserId,bool ResetCode)
        {
            try
            {
                var ApiKeyPROD = EncryptionService.Decrypt(_CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                var BaseApi = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "BaseApi").Valor;
                var ApiURLSendSMSOTP = _CreSMSMasivosConfigRepository.GetSingle(x => x.Nombre == "ApiURLSendCodeSMSOTPResend").Valor;

                Cre_SMSMasivosTransacciones SMSTransacciones = new Cre_SMSMasivosTransacciones();
                Cre_SMSMasivosLog SMSLogRequest = new Cre_SMSMasivosLog();
                Cre_SMSMasivosLog SMSLogResponse = new Cre_SMSMasivosLog();

                string requestProcessingCodeSMS = $"{nameof(TelCliente)}:{TelCliente}" +
                $",{nameof(VigenciaSMS)}:{VigenciaSMS}" +
                $",{nameof(Voice)}:{Voice}" +
                $",{nameof(UserId)}:{UserId}";
                string ResponseProcessingCodeSMS = null;

                SMSMasivos SMS = new SMSMasivos(ApiKeyPROD, BaseApi, ApiURLSendSMSOTP);
                var ConfigSMS = ConfigurationSMSOTP();
                var ResultSMS = SMS.SendSMSOTPResend(TelCliente, 
                    ConfigSMS.CountryCode, 
                    ConfigSMS.Company, 
                    ConfigSMS.Template, 
                    Voice,  
                    ConfigSMS.TypeCode, 
                    ConfigSMS.CodeLength, 
                    VigenciaSMS.ToString("yyyy-MM-dd HH:mm:ss"),
                    ResetCode);

                ResponseProcessingCodeSMS = ResultSMS.Content;

                if (!ResultSMS.Estatus)
                    throw new Exception($"Error Consulta SMSMasivos:{ResponseProcessingCodeSMS}");

                dynamic response = JsonConvert.DeserializeObject<dynamic>(ResponseProcessingCodeSMS);
                string CodeSMS = response.verification_code;

                SMSLogRequest.AddSMSLog($"Request:{requestProcessingCodeSMS}", UserId);

                SMSLogResponse.AddSMSLog($"Response:{ResponseProcessingCodeSMS ?? Vacio}", UserId);

                SMSTransacciones.AddSMSMasivosTransaccion(TelCliente, CodeSMS, null, null, true, UserId,
                    Cre_SMSMasivosEnums.SolicitudCodigoSMSOTP);

                try
                {
                    _CreSMSMasivosLogRepository.Add(SMSLogRequest);
                    _CreSMSMasivosLogRepository.Add(SMSLogResponse);
                    _CreSMSMasivosTransaccionesRepository.Add(SMSTransacciones);
                }
                catch (Exception)
                {
                    return new ResponseServiceSuccessVM { Success = false}; ;
                }
                return new ResponseServiceSuccessVM {Success = true,Message = CodeSMS }; ;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        private bool ProcessingUpdateCredito(int CreditoId, DateTime VigenciaCodeSMS, string CodeSMS, int? UserId)
        {
            try
            {
                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (CreditoData == null)
                    throw new Exception("No existe el ID");
                CreditoData.VigenciaCodigoSMS = VigenciaCodeSMS;
                CreditoData.SMSCode = CodeSMS;
                CreditoData.Modified_Date = DateTime.Now;
                CreditoData.Modified_User = UserId;
                _UnitOfWork.Commit();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error{ex.Message}");
            }
        }
        private bool ProcessingValidateCodeSMS(int CreditoId, string CodeSMS)
        {
            try
            {
                var DataCredito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (DataCredito == null)
                    throw new Exception("El Id no existe");
                if (DataCredito.SMSCode != CodeSMS)
                    throw new Exception("El codigo SMS no coinciden");

                var VigenciaCode = DataCredito.VigenciaCodigoSMS;
                if (VigenciaCode <= DateTime.Now)
                    return true;

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }
        }
        private string ProcessingMessageCreditExpiredSMS(string TelCliente, int CreditoId)
        {
            try
            {
                var DataCredito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (DataCredito == null)
                    throw new Exception("El Credito no existe");


                string CelCliente = DataCredito.Cliente.Telefono;
                if (CelCliente == null)
                    throw new Exception("El telefono no existe");

                if (CelCliente != TelCliente)
                    throw new Exception("El telefono no le pertenece a este credito");


                var amortizacionMasTemprana = DataCredito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault();

                if (amortizacionMasTemprana == null)
                    throw new Exception("Todas las amortizaciones han sido pagadas");

                string ProxPago = (amortizacionMasTemprana.Intereses + amortizacionMasTemprana.Capital).ToString("C2");

                string Message = $"Estimado cliente, le recordamos que su crédito #{CreditoId} tiene un retraso en el pago por {ProxPago}; Favor de realizar el pago a la brevedad";
                return Message;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }

        }
        private string ProcessingMessagePaymentReminderSMS(string TelCliente, int CreditoId)
        {
            try
            {
                var DataCredito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                if (DataCredito == null)
                    throw new Exception("El Credito no existe");


                string CelCliente = DataCredito.Cliente.Telefono;
                if (CelCliente == null)
                    throw new Exception("El telefono no existe");

                if (CelCliente != TelCliente)
                    throw new Exception("El telefono no le pertenece a este credito");


                var amortizacionMasTemprana = DataCredito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault();

                if (amortizacionMasTemprana == null)
                    throw new Exception("Todas las amortizaciones han sido pagadas");

                string ProxPago = (amortizacionMasTemprana.Intereses + amortizacionMasTemprana.Capital).ToString("C2");

                string Message = $"Estimado cliente, le recordamos realizar el pago de su crédito {CreditoId}, por un monto de {ProxPago} ";

                return Message;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }

        }


        private bool ProcessingMessageCustomSMS(ERPContext _context, string TelCliente)
        {
            try
            {
                var DataCliente = _context.CreCliente.FirstOrDefault(x => x.Telefono == TelCliente);

                if (DataCliente == null)
                    throw new Exception("El telefono no existe");
                return true;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }

        }
        private bool ProcessingMessageCustomSMS(string TelCliente)
        {
            try
            {
                var DataCliente = _CreClienteRepository.GetSingle(x => x.Telefono == TelCliente);

                if (DataCliente == null)
                    throw new Exception("El telefono no existe");
                return true;
            }
            catch (Exception ex)
            {

                throw new Exception($"{ex.Message}");
            }

        }


        #endregion

        #region PrivateClass
        public class ConfigSMS
        {
            public string CountryCode;
        }
        public class ConfigSMSOTP
        {
            public string CountryCode { get; set; }
            public string Company { get; set; }
            public string Template { get; set; }
            public string TypeCode { get; set; }
            public string CodeLength { get; set; }

        }
        #endregion
    }
}
