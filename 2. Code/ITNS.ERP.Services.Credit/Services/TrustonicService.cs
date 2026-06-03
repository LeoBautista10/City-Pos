using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Creditos;
using ITNS.ERP.Model.System.enums.Creditos.apis.Trustonic;
using ITNS.ERP.Services.Credit.Helpers.Trustonic;
using ITNS.ERP.Services.Credit.ViewModels.Trustonic;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface ITrustonicService
    {
        // Para cargar dispositivos con servicio "DeviceFinancing" al inventario en plataforma de Trustonic. 
        Task<HttpResponseMessage> UploadDevices(string imei, int? UserId = 1);
        // Para validar el estatus del registro del dispositivo en plataforma de Trustonic. 
        Task<HttpResponseMessage> UploadStatus(int uploadID, int? UserId = 1);
        // Realiza el bloqueo del dispositivo en Api de Trustonic
        Task<HttpResponseMessage> OnlineLock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> OnlineLock(ERPContext _context, string imei, int? UserId = 1);

        // Desbloquea el dispositivo desde el estado de bloqueo en Api de Trustonic
        Task<HttpResponseMessage> OnlineUnLock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> OnlineUnLock(ERPContext _context, string imei, int? UserId = 1);

        // Libera el dispositivo de la plataforma de trustonic. 
        Task<HttpResponseMessage> Unenroll(string imei, int? UserId = 1);
        Task<HttpResponseMessage> Unenroll(ERPContext _context, string imei, int? UserId = 1);
        //Realiza la busqueda del dispositivo en Api de Trustonic
        Task<HttpResponseMessage> Search(string imei, int? UserId = 1);
        //Realiza la busqueda del dispositivo en Api de Trustonic, Regresa el estatus del dispositivo
        Task<HttpResponseMessage> SearchForEnroll(string imei, int? UserId = 1);
        // Envia notificación al dispositivo en Api de Trustonic
        Task<HttpResponseMessage> Message(TrustonicMessageVM requestMessageVM, int? UserId = 1);
        Task<HttpResponseMessage> Message(ERPContext _context, TrustonicMessageVM requestMessageVM, int? UserId = 1);
        // Envia mensaje a al dispositivo con estatus bloqueado en Api de Trustonic.
        Task<HttpResponseMessage> LockMessage(TrustonicMessageVM requestMessageVM, int? UserId = 1);
        Task<HttpResponseMessage> LockMessage(ERPContext _context, TrustonicMessageVM requestMessageVM, int? UserId = 1);
        Task<HttpResponseMessage> GetQRCode();
        Task<HttpResponseMessage> DeviceInfo(string imei, int? UserId = 1);
    }
    public class TrustonicService : ApiController, ITrustonicService
    {

        #region Properties

        private readonly string TokenUrl = "/api/v1/authorization/token";
        private const string MensajeError = "La plataforma de bloqueo no pudo encontrar informacion de este IMEI";
        private const string MensajeErrorUploadDevices = "Error al subir el dispositivo en la plataforma de bloqueo.";
        private const string MensajeErrorTacNotExist = "Por el momento este modelo no está disponible. Favor de cambiar de modelo";
        private const string RequestLog = "Request: ";
        private const string DeviceStateInfoNotFound = "Not Found";
        private const string UploadStatusInProgress = "INPROGRESS";
        private const string UploadStatusTacNotExists = "ERR_TAC_NOT_EXIST";
        private const string UploadStatusUIdAlreadyExists = "ERR_DEVICE_UID_EXIST";
        private readonly string[] ValidDeviceStateInfoList = new string[] {"Active","Locked" };

        private readonly IEntityBaseRepository<Cre_TrustonicConfig> _TrustonicConfig;
        private readonly IEntityBaseRepository<Cre_TrustonicLog> _TrustonicLog;
        private readonly IEntityBaseRepository<Cre_TrustonicTransacciones> _TrustonicTransacciones;
        protected readonly IUnitOfWork _unitOfWork;

        #endregion

        #region Constructor
        public TrustonicService(
            IEntityBaseRepository<Cre_TrustonicConfig> TrustonicConfig
            , IEntityBaseRepository<Cre_TrustonicLog> TrustonicLog
            , IEntityBaseRepository<Cre_TrustonicTransacciones> TrustonicTransacciones
            , IUnitOfWork unitOfWork)
        {
            _TrustonicConfig = TrustonicConfig;
            _TrustonicLog = TrustonicLog;
            _TrustonicTransacciones = TrustonicTransacciones;
            _unitOfWork = unitOfWork;
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        #endregion

        #region Actions


        public async Task<HttpResponseMessage> GetQRCode()
        {
            return Request.CreateResponse(HttpStatusCode.ServiceUnavailable);
        }

        public async Task<HttpResponseMessage> Message(TrustonicMessageVM requestMessageVM, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(requestMessageVM.imei)} : {requestMessageVM.imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic();
                string token = GetToken(configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicNotifyVM notifyVM = ProcessingDeviceNotify(requestMessageVM.imei, requestMessageVM.Message, configTrustonic.NotifyMessageTitle,configTrustonic.NotifyNotificationType);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(notifyVM), UserId.Value);
                _TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.Notify(notifyVM);
                TrustonicResponseNotifyVM trustonicResponseNotifyVM = JsonConvert.DeserializeObject<TrustonicResponseNotifyVM>(response.Content);

                if (response.StatusCode != HttpStatusCode.OK || trustonicResponseNotifyVM.messageResponseList.FirstOrDefault().resultCode!=200)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Notify, false);

                    _TrustonicLog.Add(creTrustonicLog);
                    _TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Notify, true);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Notify, false);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Message(ERPContext _context, TrustonicMessageVM requestMessageVM, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(requestMessageVM.imei)} : {requestMessageVM.imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic(_context);
                string token = GetToken(_context, configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicNotifyVM notifyVM = ProcessingDeviceNotify(requestMessageVM.imei, requestMessageVM.Message, configTrustonic.NotifyMessageTitle, configTrustonic.NotifyNotificationType);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(notifyVM), UserId.Value);
                _context.Cre_TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.Notify(notifyVM);
                TrustonicResponseNotifyVM trustonicResponseNotifyVM = JsonConvert.DeserializeObject<TrustonicResponseNotifyVM>(response.Content);

                if (response.StatusCode != HttpStatusCode.OK || trustonicResponseNotifyVM.messageResponseList.FirstOrDefault().resultCode != 200)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Notify, false);

                    _context.Cre_TrustonicLog.Add(creTrustonicLog);
                    _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Notify, true);

                _context.Cre_TrustonicLog.Add(creTrustonicLog);
                _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Notify, false);

                _context.Cre_TrustonicLog.Add(creTrustonicLog);
                _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }


        public async Task<HttpResponseMessage> OnlineLock(string imei, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(imei)} : {imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic();
                string token = GetToken(configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicLockVM lockVM = ProcessingLock(imei,configTrustonic.LockMessageContent,configTrustonic.LockMessageTitle);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(lockVM), UserId.Value);
                _TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.Lock(lockVM);
                TrustonicResponseLockVM trustonicResponseLockVM = JsonConvert.DeserializeObject<TrustonicResponseLockVM>(response.Content);


                if (response.StatusCode != HttpStatusCode.OK || trustonicResponseLockVM.lockResponseList.FirstOrDefault().resultCode!=200)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Lock, false);

                    _TrustonicLog.Add(creTrustonicLog);
                    _TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Lock, true);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Lock, false);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }

        }

        public async Task<HttpResponseMessage> OnlineLock(ERPContext _context, string imei, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(imei)} : {imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic(_context);
                string token = GetToken(_context, configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicLockVM lockVM = ProcessingLock(imei, configTrustonic.LockMessageContent, configTrustonic.LockMessageTitle);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(lockVM), UserId.Value);
                _context.Cre_TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.Lock(lockVM);
                TrustonicResponseLockVM trustonicResponseLockVM = JsonConvert.DeserializeObject<TrustonicResponseLockVM>(response.Content);


                if (response.StatusCode != HttpStatusCode.OK || trustonicResponseLockVM.lockResponseList.FirstOrDefault().resultCode != 200)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Lock, false);

                    _context.Cre_TrustonicLog.Add(creTrustonicLog);
                    _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Lock, true);

                _context.Cre_TrustonicLog.Add(creTrustonicLog);
                _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Lock, false);

                _context.Cre_TrustonicLog.Add(creTrustonicLog);
                _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }

        }


        public async Task<HttpResponseMessage> OnlineUnLock(string imei, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(imei)} : {imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic();
                string token = GetToken(configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicUnlockVM unlockVM = ProcessingUnlock(imei);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(unlockVM), UserId.Value);
                _TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.Unlock(unlockVM);
                TrustonicResponseUnlockVM trustonicResponseUnlockVM = JsonConvert.DeserializeObject<TrustonicResponseUnlockVM>(response.Content);


                if (response.StatusCode != HttpStatusCode.OK || trustonicResponseUnlockVM.unlockResponseList.FirstOrDefault().resultCode!=200)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Unlock, false);

                    _TrustonicLog.Add(creTrustonicLog);
                    _TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Unlock, true);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Unlock, false);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> OnlineUnLock(ERPContext _context, string imei, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(imei)} : {imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic(_context);
                string token = GetToken(_context, configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicUnlockVM unlockVM = ProcessingUnlock(imei);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(unlockVM), UserId.Value);
                _context.Cre_TrustonicLog.Add(creTrustonicLog);

                var response = trustonic.Unlock(unlockVM);
                TrustonicResponseUnlockVM trustonicResponseUnlockVM = JsonConvert.DeserializeObject<TrustonicResponseUnlockVM>(response.Content);


                if (response.StatusCode != HttpStatusCode.OK || trustonicResponseUnlockVM.unlockResponseList.FirstOrDefault().resultCode != 200)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Unlock, false);

                    _context.Cre_TrustonicLog.Add(creTrustonicLog);
                    _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Unlock, true);

                _context.Cre_TrustonicLog.Add(creTrustonicLog);
                _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Unlock, false);

                _context.Cre_TrustonicLog.Add(creTrustonicLog);
                _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }


        public async Task<HttpResponseMessage> Search(string imei, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(imei)} : {imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic();
                string token = GetToken(configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicDeviceInfoVM deviceInfoVM = ProcessingDeviceInfo(imei);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(deviceInfoVM), UserId.Value);
                _TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.DeviceInfo(deviceInfoVM);
                TrustonicResponseDeviceInfoVM responseDeviceInfoVM = JsonConvert.DeserializeObject<TrustonicResponseDeviceInfoVM>(response.Content);

                DeviceResponseList deviceResponse = responseDeviceInfoVM?.deviceResponseList.First();
                bool isDeviceInactive = !ValidDeviceStateInfoList.Contains(deviceResponse?.stateInfo,StringComparer.OrdinalIgnoreCase);

                if (response.StatusCode != HttpStatusCode.OK || isDeviceInactive)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.DeviceInfo, false);

                    _TrustonicLog.Add(creTrustonicLog);
                    _TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _unitOfWork.Commit();

                    response.StatusCode = (response.StatusCode == HttpStatusCode.NoContent || isDeviceInactive) ? HttpStatusCode.NotFound : response.StatusCode;

                    return Request.CreateResponse(statusCode: response.StatusCode, new { Message = MensajeError });
                }


                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.DeviceInfo, true);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    EnrollTime = deviceResponse.createdTimeStamp,
                    LastOffline = DateTime.MinValue, //device.lastOffline, La api no regresa fecha de la ultima vez que el dispositivo esta activo
                    LastOnline = deviceResponse.lastCheckIn
                });

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.DeviceInfo, false);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Unenroll(string imei, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(imei)} : {imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic();
                string token = GetToken(configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicReleaseVM releaseVM = ProcessingRelease(imei);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(releaseVM), UserId.Value);
                _TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.Release(releaseVM);
                TrustonicResponseReleaseVM trustonicResponseReleaseVM = JsonConvert.DeserializeObject<TrustonicResponseReleaseVM>(response.Content);


                if (response.StatusCode != HttpStatusCode.OK|| trustonicResponseReleaseVM.releaseResponseList.FirstOrDefault().resultCode!=200)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Release, false);

                    _TrustonicLog.Add(creTrustonicLog);
                    _TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Release, true);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Release, false);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Unenroll(ERPContext _context,string imei, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(imei)} : {imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic(_context);
                string token = GetToken(_context, configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicReleaseVM releaseVM = ProcessingRelease(imei);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(releaseVM), UserId.Value);
                _context.Cre_TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.Release(releaseVM);
                TrustonicResponseReleaseVM trustonicResponseReleaseVM = JsonConvert.DeserializeObject<TrustonicResponseReleaseVM>(response.Content);


                if (response.StatusCode != HttpStatusCode.OK || trustonicResponseReleaseVM.releaseResponseList.FirstOrDefault().resultCode != 200)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Release, false);

                    _context.Cre_TrustonicLog.Add(creTrustonicLog);
                    _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Release, true);

                _context.Cre_TrustonicLog.Add(creTrustonicLog);
                _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.Release, false);

                _context.Cre_TrustonicLog.Add(creTrustonicLog);
                _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> UploadDevices(string imei, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(imei)} : {imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic();
                string token = GetToken(configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicUploadDevicesVM uploadDevicesVM = ProcessingUploadDevices(imei,
                                                                                  configTrustonic.UploadDevicesDeviceType,
                                                                                  configTrustonic.UploadDevicesIdType,
                                                                                  configTrustonic.UploadDevicesServiceName,
                                                                                  configTrustonic.UploadDevicesPaymentMethod);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(uploadDevicesVM), UserId.Value);
                _TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.UploadDevices(uploadDevicesVM);
                TrustonicResponseUploadDeviceVM trustonicResponseUploadDeviceVM = JsonConvert.DeserializeObject<TrustonicResponseUploadDeviceVM>(response.Content);


                if (response.StatusCode != HttpStatusCode.OK|| trustonicResponseUploadDeviceVM.invalidDeviceCount>=1)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.UploadDevices, false);

                    _TrustonicLog.Add(creTrustonicLog);
                    _TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _unitOfWork.Commit();

                    var messageError = GetUploadDevicesMessage(trustonicResponseUploadDeviceVM?.deviceList?.FirstOrDefault()?.resultCode);

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = messageError, UploadId =string.Empty });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.UploadDevices, true);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK, new {UploadId = trustonicResponseUploadDeviceVM.uploadID });

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.UploadDevices, false);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.BadRequest, new { Message = MensajeErrorUploadDevices, UploadId = string.Empty });
            }
        }

        public async Task<HttpResponseMessage> UploadStatus(int uploadID, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(uploadID)} : {uploadID}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();
            int numberOfAttempts = 1;
            const int maxAttempts = 10;
            bool isInProgress = true;
            RestResponse response = null;
            TrustonicResponseUploadStatusVM trustonicResponseUploadStatusVM = null;

            try
            {

                configTrustonic = ConfiguracionTrustonic();
                string token = GetToken(configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);


                creTrustonicLogRequest.AddTrustonicLog(RequestLog + request, UserId.Value);
                _TrustonicLog.Add(creTrustonicLogRequest);


                while (isInProgress && numberOfAttempts<=maxAttempts)
                {
                    response = trustonic.UploadStatus(uploadID);
                    trustonicResponseUploadStatusVM = JsonConvert.DeserializeObject<TrustonicResponseUploadStatusVM>(response.Content);

                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.UploadStatus, true);

                    _TrustonicLog.Add(creTrustonicLog);
                    _TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _unitOfWork.Commit();
                    
                    if (trustonicResponseUploadStatusVM.uploadStatus != UploadStatusInProgress)
                    {
                        isInProgress = false;
                    }
                    else
                    {
                        numberOfAttempts++;
                        await Task.Delay(2000);
                    }

                }

                if (response.StatusCode != HttpStatusCode.OK || trustonicResponseUploadStatusVM.invalidDeviceCount >= 1)
                {
                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = GetUploadEstatusMessage(trustonicResponseUploadStatusVM?.deviceList?.FirstOrDefault()?.resultCode) });
                }

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.UploadDevices, false);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
            }
        }

        public async Task<HttpResponseMessage> SearchForEnroll(string imei, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(imei)} : {imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();
            MultiCandadoSearchEnrollStatus multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
            string deviceStateInfo = string.Empty;
            string errorMessage = string.Empty;

            try
            {

                configTrustonic = ConfiguracionTrustonic();
                string token = GetToken(configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicDeviceInfoVM deviceInfoVM = ProcessingDeviceInfo(imei);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(deviceInfoVM), UserId.Value);
                _TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.DeviceInfo(deviceInfoVM);

                if ((int)response.StatusCode >= 500)
                {
                    multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
                    errorMessage = Resource.FailConnectServer + "plataforma de bloqueo.";
                }
                else
                {
                    TrustonicResponseDeviceInfoVM responseDeviceInfoVM = JsonConvert.DeserializeObject<TrustonicResponseDeviceInfoVM>(response.Content);

                    DeviceResponseList deviceResponse = responseDeviceInfoVM?.deviceResponseList.First();

                    if (response.StatusCode == HttpStatusCode.NoContent)
                    {
                        deviceStateInfo = DeviceStateInfoNotFound;
                    }
                    else
                    {
                        deviceStateInfo = deviceResponse.stateInfo;
                    }
                }
                multiCandadoSearchEnrollStatus = GetMultiCandadoSearchEnrollStatus(deviceStateInfo);

                if (multiCandadoSearchEnrollStatus == MultiCandadoSearchEnrollStatus.Error)
                {
                    errorMessage = MensajeError;
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, $"Enroll Status: {multiCandadoSearchEnrollStatus}", UserId.Value, (int)Cre_TrustonicEnum.DeviceInfo, true);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK,
                        new
                        {
                            DeviceStatus = multiCandadoSearchEnrollStatus,
                            Message = errorMessage
                        });

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, $"Enroll Status: {multiCandadoSearchEnrollStatus}", UserId.Value, (int)Cre_TrustonicEnum.DeviceInfo, false);
                multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK,new
                {
                    DeviceStatus = multiCandadoSearchEnrollStatus,
                    Message = MensajeError
                });
            }
        }

        public async Task<HttpResponseMessage> DeviceInfo(string imei, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(imei)} : {imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();
            DateTime? lastOnline = null;
            bool exitoso = false;

            try
            {

                configTrustonic = ConfiguracionTrustonic();
                string token = GetToken(configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicDeviceInfoVM deviceInfoVM = ProcessingDeviceInfo(imei);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(deviceInfoVM), UserId.Value);
                _TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.DeviceInfo(deviceInfoVM);
                TrustonicResponseDeviceInfoVM responseDeviceInfoVM = JsonConvert.DeserializeObject<TrustonicResponseDeviceInfoVM>(response.Content);

                DeviceResponseList deviceResponse = responseDeviceInfoVM?.deviceResponseList.First();

                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    lastOnline = null;
                    exitoso = false;
                }
                else
                {
                    lastOnline = deviceResponse?.lastCheckIn;
                    exitoso = true;
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.DeviceInfo, true);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    LastOnline = lastOnline
                });

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.DeviceInfo, false);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }
        public async Task<HttpResponseMessage> LockMessage(TrustonicMessageVM requestMessageVM, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(requestMessageVM.imei)} : {requestMessageVM.imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic();
                string token = GetToken(configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicLockMessageVM lockMessageVM = ProcessingLockMessage(requestMessageVM.imei, requestMessageVM.Message, configTrustonic.LockMessageTitle);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(lockMessageVM), UserId.Value);
                _TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.LockMessage(lockMessageVM);
                TrustonicResponseLockMessageVM trustonicResponseNotifyVM = JsonConvert.DeserializeObject<TrustonicResponseLockMessageVM>(response.Content);

                if (response.StatusCode != HttpStatusCode.OK || trustonicResponseNotifyVM.messageResponseList.FirstOrDefault().resultCode != 200)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.LockMessage, false);

                    _TrustonicLog.Add(creTrustonicLog);
                    _TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.LockMessage, true);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.LockMessage, false);

                _TrustonicLog.Add(creTrustonicLog);
                _TrustonicTransacciones.Add(creTrustonicTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> LockMessage(ERPContext _context, TrustonicMessageVM requestMessageVM, int? UserId = 1)
        {
            Trustonic trustonic;
            TrustonicConfig configTrustonic;
            string request = $"{nameof(requestMessageVM.imei)} : {requestMessageVM.imei}";
            Cre_TrustonicLog creTrustonicLog = new Cre_TrustonicLog();
            Cre_TrustonicLog creTrustonicLogRequest = new Cre_TrustonicLog();
            Cre_TrustonicTransacciones creTrustonicTransacciones = new Cre_TrustonicTransacciones();

            try
            {

                configTrustonic = ConfiguracionTrustonic(_context);
                string token = GetToken(_context, configTrustonic.ApiBaseUrl, configTrustonic.ApiKey);
                trustonic = new Trustonic(token, configTrustonic.ApiBaseUrl);

                TrustonicLockMessageVM lockMessageVM = ProcessingLockMessage(requestMessageVM.imei, requestMessageVM.Message, configTrustonic.LockMessageTitle);
                creTrustonicLogRequest.AddTrustonicLog(RequestLog + JsonConvert.SerializeObject(lockMessageVM), UserId.Value);
                _context.Cre_TrustonicLog.Add(creTrustonicLogRequest);

                var response = trustonic.LockMessage(lockMessageVM);
                TrustonicResponseLockMessageVM trustonicResponseNotifyVM = JsonConvert.DeserializeObject<TrustonicResponseLockMessageVM>(response.Content);

                if (response.StatusCode != HttpStatusCode.OK || trustonicResponseNotifyVM.messageResponseList.FirstOrDefault().resultCode != 200)
                {
                    creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                    creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.LockMessage, false);

                    _context.Cre_TrustonicLog.Add(creTrustonicLog);
                    _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creTrustonicLog.AddTrustonicLog(response.Content, UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.LockMessage, true);

                _context.Cre_TrustonicLog.Add(creTrustonicLog);
                _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creTrustonicLog.AddTrustonicLog($"Error: {ex.Message}", UserId.Value);
                creTrustonicTransacciones.AddTrustonicTransaccion(request, string.Empty, UserId.Value, (int)Cre_TrustonicEnum.LockMessage, false);

                _context.Cre_TrustonicLog.Add(creTrustonicLog);
                _context.Cre_TrustonicTransacciones.Add(creTrustonicTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        #endregion

        #region Privates

        private TrustonicResponseToken GetTokenLogin(string apiBase, string apiKey)
        {
            var client = new RestClient(apiBase + TokenUrl);
            var request = new RestRequest(Method.POST);

            request.AddHeader("apiKey", apiKey);

            var response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var responseToken = JsonConvert.DeserializeObject<TrustonicResponseToken>(response.Content);
                responseToken.ExpireTime = responseToken.ExpireTime.AddMinutes(-10);

                return responseToken;
            }
            else
            {
                throw new HttpRequestException($"Error al obtener el token: {response.StatusCode} - {response.ErrorMessage}");
            }
        }

        private string GetToken(string apiBase, string apiKey) 
        {
            Cre_TrustonicConfig token = _TrustonicConfig.GetSingle(x => x.Nombre == "ApiToken");
            Cre_TrustonicConfig tokenExpireTime = _TrustonicConfig.GetSingle(x => x.Nombre == "ApiTokenExpireDate");

            if (string.IsNullOrWhiteSpace(token.Valor)||string.IsNullOrWhiteSpace(tokenExpireTime.Valor)|| DateTime.ParseExact(tokenExpireTime.Valor, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) < DateTime.Now)
            {
                TrustonicResponseToken trustonicResponseToken = GetTokenLogin(apiBase, apiKey);

                token.Valor = trustonicResponseToken.Token;
                tokenExpireTime.Valor = trustonicResponseToken.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                _unitOfWork.Commit();
            }

            return token.Valor;
        }

        private string GetToken(ERPContext _context, string apiBase, string apiKey)
        {
            Cre_TrustonicConfig token = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "ApiToken");
            Cre_TrustonicConfig tokenExpireTime = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "ApiTokenExpireDate");

            if (string.IsNullOrWhiteSpace(token.Valor) || string.IsNullOrWhiteSpace(tokenExpireTime.Valor) || DateTime.ParseExact(tokenExpireTime.Valor, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) < DateTime.Now)
            {
                TrustonicResponseToken trustonicResponseToken = GetTokenLogin(apiBase, apiKey);

                token.Valor = trustonicResponseToken.Token;
                tokenExpireTime.Valor = trustonicResponseToken.ExpireTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

                _context.SaveChanges();
            }

            return token.Valor;
        }

        private TrustonicLockVM ProcessingLock(string imei,string lockMsgContent,string lockMsgTitle)
        {
            TrustonicLockVM lockVM = new TrustonicLockVM();

            lockVM.lockList.Add(new TrustonicDeviceLock()
            {
                deviceUid = imei,
                lockMsgContent = lockMsgContent,
                lockMsgTitle = lockMsgTitle
            });
            return lockVM;
        }

        private TrustonicUnlockVM ProcessingUnlock(string imei)
        {
            TrustonicUnlockVM unlockVM = new TrustonicUnlockVM();

            unlockVM.unLockList.Add(new TrustonicDeviceUnlock()
            {
                deviceUid = imei
            });
            return unlockVM;
        }

        private TrustonicReleaseVM ProcessingRelease(string imei)
        {
            TrustonicReleaseVM releaseVM = new TrustonicReleaseVM();

            releaseVM.deviceReleaseList.Add(new TrustonicDeviceRelease()
            {
                deviceUid = imei,
                reason=string.Empty
            });
            return releaseVM;
        }

        private TrustonicDeviceInfoVM ProcessingDeviceInfo(string imei)
        {
            TrustonicDeviceInfoVM deviceInfoVM = new TrustonicDeviceInfoVM();

            deviceInfoVM.deviceList.Add(new TrustonicDeviceInfo()
            {
                deviceUid = imei
            });
            return deviceInfoVM;
        }

        private TrustonicNotifyVM ProcessingDeviceNotify(string imei, string message, string title,string notificationType)
        {
            TrustonicNotifyVM notifyVM = new TrustonicNotifyVM();

            notifyVM.messageList.Add(new TrustonicDeviceNotify()
            {
                deviceUid = imei,
                notificationContent = message,
                notificationType = notificationType,
                notificationTitle = title
            });
            return notifyVM;
        }

        private TrustonicUploadDevicesVM ProcessingUploadDevices(string imei,string deviceType,string idType,string serviceName,string paymentMethod)
        {
            TrustonicUploadDevicesVM uploadDeviceVM = new TrustonicUploadDevicesVM();

            string[] listImeis = new string[1] {imei };
            foreach (var imeiDevice in listImeis)
            {
                UploadDeviceList deviceList = new UploadDeviceList();
                deviceList.deviceUid = imeiDevice;
                deviceList.deviceType = deviceType;
                deviceList.idType = idType;
                deviceList.reloadDays = 0;
                deviceList.serviceList.Add(new UploadServiceList() { serviceName = serviceName,paymentMethod= paymentMethod });
                uploadDeviceVM.deviceList.Add(deviceList);
            }

            return uploadDeviceVM;
        }
        private TrustonicLockMessageVM ProcessingLockMessage(string imei, string message, string title)
        {
            TrustonicLockMessageVM trustonicLockMessageVM = new TrustonicLockMessageVM();

            trustonicLockMessageVM.lockMessageList.Add(new TrustonicLockMessageItemVM()
            {
                deviceUid = imei,
                messageTitle = title,
                messageContent = message
            });

            return trustonicLockMessageVM;
        }

        private TrustonicConfig ConfiguracionTrustonic()
        {
            TrustonicConfig trustonicConfig = new TrustonicConfig();

            trustonicConfig.ApiBaseUrl = _TrustonicConfig.GetSingle(x => x.Nombre == "ApiBaseUrl").Valor;
            trustonicConfig.ApiKey = _TrustonicConfig.GetSingle(x => x.Nombre == "ApiKey").Valor;
            trustonicConfig.LockMessageTitle = _TrustonicConfig.GetSingle(x => x.Nombre == "LockMessageTitle").Valor;
            trustonicConfig.LockMessageContent = _TrustonicConfig.GetSingle(x => x.Nombre == "LockMessageContent").Valor;
            trustonicConfig.NotifyMessageTitle = _TrustonicConfig.GetSingle(x => x.Nombre == "NotifyMessageTitle").Valor;
            trustonicConfig.NotifyNotificationType = _TrustonicConfig.GetSingle(x => x.Nombre == "NotifyNotificationType").Valor;
            trustonicConfig.UploadDevicesPaymentMethod = _TrustonicConfig.GetSingle(x => x.Nombre == "UploadDevicesPaymentMethod").Valor;
            trustonicConfig.UploadDevicesServiceName = _TrustonicConfig.GetSingle(x => x.Nombre == "UploadDevicesServiceName").Valor;
            trustonicConfig.UploadDevicesDeviceType = _TrustonicConfig.GetSingle(x => x.Nombre == "UploadDevicesDeviceType").Valor;
            trustonicConfig.UploadDevicesIdType = _TrustonicConfig.GetSingle(x => x.Nombre == "UploadDevicesIdType").Valor;

            return trustonicConfig;
        }

        private TrustonicConfig ConfiguracionTrustonic(ERPContext _context)
        {
            TrustonicConfig trustonicConfig = new TrustonicConfig();

            trustonicConfig.ApiBaseUrl = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "ApiBaseUrl").Valor;
            trustonicConfig.ApiKey = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "ApiKey").Valor;
            trustonicConfig.LockMessageTitle = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "LockMessageTitle").Valor;
            trustonicConfig.LockMessageContent = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "LockMessageContent").Valor;
            trustonicConfig.NotifyMessageTitle = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "NotifyMessageTitle").Valor;
            trustonicConfig.NotifyNotificationType = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "NotifyNotificationType").Valor;
            trustonicConfig.UploadDevicesPaymentMethod = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "UploadDevicesPaymentMethod").Valor;
            trustonicConfig.UploadDevicesServiceName = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "UploadDevicesServiceName").Valor;
            trustonicConfig.UploadDevicesDeviceType = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "UploadDevicesDeviceType").Valor;
            trustonicConfig.UploadDevicesIdType = _context.Cre_TrustonicConfig.FirstOrDefault(x => x.Nombre == "UploadDevicesIdType").Valor;

            return trustonicConfig;
        }

        public MultiCandadoSearchEnrollStatus GetMultiCandadoSearchEnrollStatus(string stateInfo)
        {
            switch (stateInfo)
            {
                case "Idle":
                    return MultiCandadoSearchEnrollStatus.RegistrationProcess;
                case "Active":
                case "Locked":
                    return MultiCandadoSearchEnrollStatus.Enrolled;
                case "Ready For Use":
                case "Enrolled":
                    return MultiCandadoSearchEnrollStatus.Registered;
                case "Not Found":
                    return MultiCandadoSearchEnrollStatus.Enroll;
                case "Released":
                    return MultiCandadoSearchEnrollStatus.Error;
                default:
                    return MultiCandadoSearchEnrollStatus.Error;
            }
        }

        public string GetUploadEstatusMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return Resource.Error;
            }
            switch (message)
            {
                case UploadStatusTacNotExists:
                    return MensajeErrorTacNotExist;
                case UploadStatusUIdAlreadyExists:
                    return string.Format("{0} {1}",Resource.IMEI,Resource.ItAlreadyExists);
                default:
                    return Resource.Error;
            }
        }

        public string GetUploadDevicesMessage(string resultCode)
        {
            if (string.IsNullOrEmpty(resultCode))
            {
                return MensajeErrorUploadDevices;
            }
            switch (resultCode)
            {
                case UploadStatusTacNotExists:
                    return MensajeErrorTacNotExist;
                default:
                    return MensajeErrorUploadDevices;
            }
        }
        #endregion

        #region Class

        public class TrustonicConfig
        {
            public string ApiKey { get; set; }
            public string ApiBaseUrl { get; set; }
            public string ApiToken { get; set; }
            public string ApiTokenExpireDate { get; set; }
            public string LockMessageTitle { get; set; }
            public string LockMessageContent { get; set; }
            public string NotifyMessageTitle { get; set; }
            public string NotifyNotificationType { get; set; }
            public string UploadDevicesPaymentMethod { get; set; }
            public string UploadDevicesServiceName { get; set; }
            public string UploadDevicesDeviceType { get; set; }
            public string UploadDevicesIdType { get; set; }
        }

        public class TrustonicResponseToken
        {
            public string Token { get; set; }
            public DateTime ExpireTime { get; set; }
        }

        #endregion


    }
}
