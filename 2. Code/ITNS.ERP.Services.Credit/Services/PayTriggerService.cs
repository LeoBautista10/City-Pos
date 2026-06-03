using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Creditos;
using ITNS.ERP.Services.Credit.ViewModels.PayTrigger;
using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.Helpers.PayTrigger;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Localization;

namespace ITNS.ERP.Services.Credit.Services
{

    public interface IPayTriggerService
    {
        Task<HttpResponseMessage> Lock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> Lock(ERPContext _context, string imei, int? UserId = 1);

        Task<HttpResponseMessage> Unlock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> Unlock(ERPContext _context, string imei, int? UserId = 1);

        Task<HttpResponseMessage> Unenroll(string imei, int? UserId = 1);
        Task<HttpResponseMessage> Unenroll(ERPContext _context, string imei, int? UserId = 1);

        Task<HttpResponseMessage> Search(string imei, int? UserId = 1);
        Task<HttpResponseMessage> SearchForEnroll(string imei, int? UserId = 1);
        Task<HttpResponseMessage> EnrollmentStatus(string imei, int? UserId = 1);

        Task<HttpResponseMessage> PreEnroll(string imei, DateTime expirationDate, int? UserId = 1);
        Task<HttpResponseMessage> PushMessage(string imei, string message, PayTriggerPushType payTriggerPushType, int? UserId = 1);
        Task<HttpResponseMessage> PushMessage(ERPContext _context, string imei, string contentMessage, PayTriggerPushType payTriggerPushType, int? UserId = 1);
        Task<HttpResponseMessage> RemoveDeviceLock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> RemoveDeviceLock(ERPContext _context, string imei, int? UserId = 1);
        Task<HttpResponseMessage> ChangeRepaymentStatus(PayTriggerChangeRepaymentParamsVM changeRepaymentParamsVM);
        Task<HttpResponseMessage> ChangeRepaymentStatus(ERPContext _context, PayTriggerChangeRepaymentParamsVM changeRepaymentParamsVM);
        Task<HttpResponseMessage> WebHook(string headerSignIn, string bodyContent);

    }

    public class PayTriggerService : ApiController, IPayTriggerService
    {

        #region Properties

        private const string MensajeError = "La plataforma de bloqueo no pudo encontrar informacion de este IMEI";
        private const string MensajeErrorPreEnroll = "Error al subir el dispositivo en la plataforma";
        private const string RequestLog = "Request: ";

        public const int LockStateUnregistered = 0;
        public const int LockStateRegistered = 1000;
        public const int LockStateReadyToActivate = 2000;
        public const int LockStateActive = 3000;
        public const int LockStateRemovable = 5000;
        public const int ServerStateEnrolled = 500;
        public const int CodeDeviceTagOrIMEINotExistOrMatch = 20001;
        public const int CodeDeviceNotFound = 72002;
        public const int CodeDeviceLockNotExist = 50071;
        public const int CodeImeiNotExist = 50051;
        public const int CodeSuccess = 200;
        public const int CodeNonExistentData = 201;
        public const int CodeImeiHasBeenEnrolled = 50015;
        public const int CodeImeiHasBeenRegisteredByAnotherCompany = 30021;

        private readonly IEntityBaseRepository<Cre_PayTriggerConfig> _PaytriggerConfig;
        private readonly IEntityBaseRepository<Cre_PayTriggerLog> _PayTriggerLog;
        private readonly IEntityBaseRepository<Cre_PayTriggerTransacciones> _PaytriggerTransacciones;
        protected readonly IUnitOfWork _unitOfWork;

        #endregion

        #region Constructor
        public PayTriggerService(IEntityBaseRepository<Cre_PayTriggerConfig> PaytriggerConfig
                               , IEntityBaseRepository<Cre_PayTriggerLog> PayTriggerLog
                               , IEntityBaseRepository<Cre_PayTriggerTransacciones> PaytriggerTransacciones
                               , IUnitOfWork unitOfWork)
        {
            _PaytriggerConfig = PaytriggerConfig;
            _PayTriggerLog = PayTriggerLog;
            _PaytriggerTransacciones = PaytriggerTransacciones;
            _unitOfWork = unitOfWork;
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        #endregion

        #region Actions

        public Task<HttpResponseMessage> Lock(string imei, int? UserId = 1)
        {
            throw new NotImplementedException();
        }

        public Task<HttpResponseMessage> Lock(ERPContext _context, string imei, int? UserId = 1)
        {
            throw new NotImplementedException();
        }

        public async Task<HttpResponseMessage> PreEnroll(string imei, DateTime expirationDate, int? UserId = 1)
        {

            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerPreEnrollSignRequestVM payTriggerPreEnrollRequest;
            PayTriggerPreEnrollInputApiRequestVM payTriggerPreEnrollInputApiRequestVM;
            PayTriggerBaseApiResponseVM<List<PayTriggerPreEnrollDeviceApiResponseVM>> payTriggerBaseApiResponseVM;
            PayTriggerConfig payTriggerConfig;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   platformMessage = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty,
                   uploadId = string.Empty;
            bool successful = false;

            try
            {
                payTriggerConfig = GetPayTriggerConfigs();
                endpointURL = GetPaytriggerConfig("ApiUrlPreEnroll").Valor;

                payTriggerPreEnrollRequest = ProcessingPreEnrollSign(imei, payTriggerConfig.ApiKey, payTriggerConfig.PreEnrollPreLockFlag, expirationDate);
                jsonRequest = JsonConvert.SerializeObject(payTriggerPreEnrollRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerPreEnrollRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));
                payTriggerPreEnrollInputApiRequestVM = ProcessingPreEnrollInput(payTriggerPreEnrollRequest.imeiInfo,payTriggerPreEnrollRequest.apiKey,payTriggerPreEnrollRequest.preLockFlag);

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.PreEnroll(payTriggerPreEnrollInputApiRequestVM);
                contentResponse = response.Content;

                payTriggerBaseApiResponseVM = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM<List<PayTriggerPreEnrollDeviceApiResponseVM>>>(contentResponse);

                if (response.StatusCode == HttpStatusCode.OK && payTriggerBaseApiResponseVM?.code == CodeSuccess)
                {
                    uploadId = imei;
                    httpStatusCode = HttpStatusCode.OK;
                    successful = true;
                }
                else
                {
                    platformMessage = payTriggerBaseApiResponseVM?.message;
                    message = GetErrorMessage(payTriggerBaseApiResponseVM.code); 
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeErrorPreEnroll;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse,DateTime.Now, UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(imei, string.Empty, string.Empty, string.Empty, UserId.Value, (int)PayTriggerActions.PreEnroll, successful,DateTime.Now);

            _PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _PaytriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _unitOfWork.Commit();

            return Request.CreateResponse(httpStatusCode, new { UploadId = uploadId, Message = message, PlatformMessage = platformMessage });
        }

        public async Task<HttpResponseMessage> PushMessage(string imei, string contentMessage,PayTriggerPushType payTriggerPushType, int? UserId = 1)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerPushMessageApiRequestVM payTriggerPushMessageRequest;
            PayTriggerConfig payTriggerConfig;
            PayTriggerBaseApiResponseVM payTriggerBaseApiResponseVM;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;


            try
            {
                payTriggerConfig = GetPayTriggerConfigs();
                endpointURL = GetPaytriggerConfig("ApiUrlPushMessage").Valor;

                payTriggerPushMessageRequest = ProcessingPushMessage(imei, payTriggerConfig.ApiKey, contentMessage, payTriggerConfig.PushMessageTitle, payTriggerPushType,payTriggerConfig.PushMessageImageUrl);
                jsonRequest = JsonConvert.SerializeObject(payTriggerPushMessageRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerPushMessageRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.PushMessage(payTriggerPushMessageRequest);
                contentResponse = response.Content;

                payTriggerBaseApiResponseVM = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM>(contentResponse);

                if (response.StatusCode != HttpStatusCode.OK || payTriggerBaseApiResponseVM.code != CodeSuccess)
                {
                    message = MensajeError;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
                else
                {
                    httpStatusCode = HttpStatusCode.OK;
                    successful = true;
                }
            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(imei, string.Empty, string.Empty, string.Empty, UserId.Value, (int)PayTriggerActions.PushMessage, successful, DateTime.Now);

            _PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _PaytriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _unitOfWork.Commit();

            return Request.CreateResponse(httpStatusCode, new { Message = message });
        }

        public async Task<HttpResponseMessage> PushMessage(ERPContext _context,string imei, string contentMessage, PayTriggerPushType payTriggerPushType, int? UserId = 1)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerPushMessageApiRequestVM payTriggerPushMessageRequest;
            PayTriggerConfig payTriggerConfig;
            PayTriggerBaseApiResponseVM payTriggerBaseApiResponseVM;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;


            try
            {
                payTriggerConfig = GetPayTriggerConfigs(_context);
                endpointURL = GetPaytriggerConfig(_context, "ApiUrlPushMessage").Valor;

                payTriggerPushMessageRequest = ProcessingPushMessage(imei, payTriggerConfig.ApiKey, contentMessage, payTriggerConfig.PushMessageTitle, payTriggerPushType, payTriggerConfig.PushMessageImageUrl);
                jsonRequest = JsonConvert.SerializeObject(payTriggerPushMessageRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerPushMessageRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.PushMessage(payTriggerPushMessageRequest);
                contentResponse = response.Content;

                payTriggerBaseApiResponseVM = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM>(contentResponse);

                if (response.StatusCode != HttpStatusCode.OK || payTriggerBaseApiResponseVM.code != CodeSuccess)
                {
                    message = MensajeError;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
                else
                {
                    httpStatusCode = HttpStatusCode.OK;
                    successful = true;
                }
            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(imei, string.Empty, string.Empty, string.Empty, UserId.Value, (int)PayTriggerActions.PushMessage, successful, DateTime.Now);

            _context.Cre_PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _context.Cre_PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _context.Cre_PayTriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _context.SaveChanges();

            return Request.CreateResponse(httpStatusCode, new { Message = message });
        }

        public async Task<HttpResponseMessage> RemoveDeviceLock(string imei, int? UserId = 1)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerRemoveDeviceLockApiRequestVM payTriggerRemoveDeviceLockRequest;
            PayTriggerConfig payTriggerConfig;
            PayTriggerBaseApiResponseVM payTriggerBaseApiResponseVM;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;

            try
            {
                payTriggerConfig = GetPayTriggerConfigs();
                endpointURL = GetPaytriggerConfig("ApiUrlRemoveDeviceLock").Valor;

                payTriggerRemoveDeviceLockRequest = ProcessingRemoveDeviceLock(imei, payTriggerConfig.ApiKey);
                jsonRequest = JsonConvert.SerializeObject(payTriggerRemoveDeviceLockRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerRemoveDeviceLockRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.RemoveDeviceLock(payTriggerRemoveDeviceLockRequest);
                contentResponse = response.Content;

                payTriggerBaseApiResponseVM = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM>(contentResponse);

                if (response.StatusCode != HttpStatusCode.OK || payTriggerBaseApiResponseVM.code != CodeSuccess)
                {
                    message = MensajeError;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
                else
                {
                    httpStatusCode = HttpStatusCode.OK;
                }
            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(imei, string.Empty, string.Empty, string.Empty, UserId.Value, (int)PayTriggerActions.RemoveDeviceLock, successful, DateTime.Now);

            _PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _PaytriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _unitOfWork.Commit();

            return Request.CreateResponse(httpStatusCode, new { Message = message });
        }

        public async Task<HttpResponseMessage> RemoveDeviceLock(ERPContext _context, string imei, int? UserId = 1)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerRemoveDeviceLockApiRequestVM payTriggerRemoveDeviceLockRequest;
            PayTriggerConfig payTriggerConfig;
            PayTriggerBaseApiResponseVM payTriggerBaseApiResponseVM;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;

            try
            {
                payTriggerConfig = GetPayTriggerConfigs(_context);
                endpointURL = GetPaytriggerConfig(_context, "ApiUrlRemoveDeviceLock").Valor;

                payTriggerRemoveDeviceLockRequest = ProcessingRemoveDeviceLock(imei, payTriggerConfig.ApiKey);
                jsonRequest = JsonConvert.SerializeObject(payTriggerRemoveDeviceLockRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerRemoveDeviceLockRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.RemoveDeviceLock(payTriggerRemoveDeviceLockRequest);
                contentResponse = response.Content;

                payTriggerBaseApiResponseVM = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM>(contentResponse);

                if (response.StatusCode != HttpStatusCode.OK || payTriggerBaseApiResponseVM.code != CodeSuccess)
                {
                    message = MensajeError;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
                else
                {
                    httpStatusCode = HttpStatusCode.OK;
                }
            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(imei, string.Empty, string.Empty, string.Empty, UserId.Value, (int)PayTriggerActions.RemoveDeviceLock, successful, DateTime.Now);

            _context.Cre_PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _context.Cre_PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _context.Cre_PayTriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _context.SaveChanges();

            return Request.CreateResponse(httpStatusCode, new { Message = message });
        }

        public async Task<HttpResponseMessage> Search(string imei, int? UserId = 1)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerQueryDeviceLockStatusApiRequestVM payTriggerQueryDeviceLockStatusRequest;
            PayTriggerBaseApiResponseVM<PayTriggerQueryDeviceLockStatusDataApiResponseVM> payTriggerQueryDeviceLockResponse;
            PayTriggerConfig payTriggerConfig;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   platformMessage = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;

            DateTime enrollTime = DateTime.MinValue,
                     lastOffline = DateTime.MinValue,
                     lastOnline = DateTime.MinValue;

            try
            {
                payTriggerConfig = GetPayTriggerConfigs();
                endpointURL = GetPaytriggerConfig("ApiUrlQueryDeviceLockStatus").Valor;

                payTriggerQueryDeviceLockStatusRequest = ProcessingQueryDeviceLock(imei, payTriggerConfig.ApiKey);
                jsonRequest = JsonConvert.SerializeObject(payTriggerQueryDeviceLockStatusRequest,new JsonSerializerSettings() {NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerQueryDeviceLockStatusRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.QueryDeviceLockStatus(payTriggerQueryDeviceLockStatusRequest);
                contentResponse = response.Content;

                payTriggerQueryDeviceLockResponse = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM<PayTriggerQueryDeviceLockStatusDataApiResponseVM>>(contentResponse);
                platformMessage = payTriggerQueryDeviceLockResponse?.message;
                message = GetErrorMessage(payTriggerQueryDeviceLockResponse.code);

                if (response.StatusCode >= (HttpStatusCode)500 || (payTriggerQueryDeviceLockResponse.code >= 500 && payTriggerQueryDeviceLockResponse.code <= 530))
                {
                    message = MensajeError;
                    httpStatusCode = HttpStatusCode.InternalServerError;
                }
                else
                {

                    if (payTriggerQueryDeviceLockResponse.code == CodeDeviceLockNotExist || payTriggerQueryDeviceLockResponse.code == CodeDeviceTagOrIMEINotExistOrMatch
                                                                                         || payTriggerQueryDeviceLockResponse.code == CodeDeviceNotFound
                                                                                         || payTriggerQueryDeviceLockResponse.code == CodeImeiNotExist
                                                                                         || payTriggerQueryDeviceLockResponse?.data?.lockState == LockStateUnregistered
                                                                                         || payTriggerQueryDeviceLockResponse?.data?.lockState == LockStateRegistered
                                                                                         || payTriggerQueryDeviceLockResponse?.data?.lockState == LockStateReadyToActivate)
                    {
                        httpStatusCode = HttpStatusCode.NotFound;
                    }
                    else if (payTriggerQueryDeviceLockResponse.code == CodeSuccess && payTriggerQueryDeviceLockResponse?.data?.lockState == LockStateActive)
                    {
                        httpStatusCode = HttpStatusCode.OK;
                    }

                }


            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(imei, string.Empty, string.Empty, string.Empty, UserId.Value, (int)PayTriggerActions.QueryDeviceLockStatus, successful, DateTime.Now);

            _PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _PaytriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _unitOfWork.Commit();

            return Request.CreateResponse(httpStatusCode, new
            {
                EnrollTime = enrollTime,
                LastOffline = lastOffline,
                LastOnline = lastOnline,
                Message = message,
                PlatformMessage = platformMessage
            });
        }

        public async Task<HttpResponseMessage> SearchForEnroll(string imei, int? UserId = 1)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerQueryDeviceLockStatusApiRequestVM payTriggerQueryDeviceLockStatusRequest;
            PayTriggerBaseApiResponseVM<PayTriggerQueryDeviceLockStatusDataApiResponseVM> payTriggerQueryDeviceLockResponse;
            PayTriggerConfig payTriggerConfig;

            HttpStatusCode httpStatusCode = HttpStatusCode.OK;
            MultiCandadoSearchEnrollStatus multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   platformMessage = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;

            try
            {
                payTriggerConfig = GetPayTriggerConfigs();
                endpointURL = GetPaytriggerConfig("ApiUrlQueryDeviceLockStatus").Valor;

                payTriggerQueryDeviceLockStatusRequest = ProcessingQueryDeviceLock(imei, payTriggerConfig.ApiKey);
                jsonRequest = JsonConvert.SerializeObject(payTriggerQueryDeviceLockStatusRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerQueryDeviceLockStatusRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.QueryDeviceLockStatus(payTriggerQueryDeviceLockStatusRequest);
                contentResponse = response.Content;

                payTriggerQueryDeviceLockResponse = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM<PayTriggerQueryDeviceLockStatusDataApiResponseVM>>(contentResponse);
                platformMessage = payTriggerQueryDeviceLockResponse?.message;
                message = GetErrorMessage(payTriggerQueryDeviceLockResponse.code);

                if (response.StatusCode >= (HttpStatusCode)500 || (payTriggerQueryDeviceLockResponse.code >= 500 && payTriggerQueryDeviceLockResponse.code <= 530))
                {
                    message = MensajeError;
                    multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
                }
                else
                {
                    if (payTriggerQueryDeviceLockResponse.code == CodeNonExistentData || payTriggerQueryDeviceLockResponse.code == CodeDeviceLockNotExist
                                                                                      || payTriggerQueryDeviceLockResponse.code == CodeDeviceTagOrIMEINotExistOrMatch
                                                                                      || payTriggerQueryDeviceLockResponse.code == CodeDeviceNotFound
                                                                                      || payTriggerQueryDeviceLockResponse.code == CodeImeiNotExist)
                    {
                        message = MensajeError;
                        multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Enroll;
                    }
                    else if (payTriggerQueryDeviceLockResponse?.data?.lockState == LockStateRegistered 
                             || payTriggerQueryDeviceLockResponse?.data?.lockState == LockStateReadyToActivate
                             || payTriggerQueryDeviceLockResponse?.data?.serverState == ServerStateEnrolled
                             || payTriggerQueryDeviceLockResponse?.data?.serverState == LockStateRegistered
                             || payTriggerQueryDeviceLockResponse?.data?.serverState == LockStateReadyToActivate)
                    {
                        multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Registered;
                    }
                    else if (payTriggerQueryDeviceLockResponse.code == CodeSuccess && payTriggerQueryDeviceLockResponse?.data?.lockState == LockStateActive)
                    {
                        multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Enrolled;
                    }
                }


            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(imei, string.Empty, string.Empty, string.Empty, UserId.Value, (int)PayTriggerActions.QueryDeviceLockStatus, successful, DateTime.Now);

            _PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _PaytriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _unitOfWork.Commit();

            return Request.CreateResponse(httpStatusCode, new
            {
                DeviceStatus = multiCandadoSearchEnrollStatus,
                Message = message,
                PlatformMessage = platformMessage
            });
        }

        public async Task<HttpResponseMessage> Unenroll(string imei, int? UserId = 1)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerUnenrollApiRequestVM payTriggerUnenrollRequest;
            PayTriggerConfig payTriggerConfig;
            PayTriggerBaseApiResponseVM<List<PayTriggerBaseDeviceApiResponseVM>> payTriggerBaseApiResponseVM;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;

            try
            {
                payTriggerConfig = GetPayTriggerConfigs();
                endpointURL = GetPaytriggerConfig("ApiUrlUnenroll").Valor;

                payTriggerUnenrollRequest = ProcessingUnenroll(imei, payTriggerConfig.ApiKey);
                jsonRequest = JsonConvert.SerializeObject(payTriggerUnenrollRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerUnenrollRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.Unenroll(payTriggerUnenrollRequest);
                contentResponse = response.Content;

                payTriggerBaseApiResponseVM = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM<List<PayTriggerBaseDeviceApiResponseVM>>>(contentResponse);
                var device = payTriggerBaseApiResponseVM?.data?.FirstOrDefault(x => x.imei == imei);

                if (response.StatusCode != HttpStatusCode.OK || payTriggerBaseApiResponseVM.code != CodeSuccess || device?.errCode != 200)
                {
                    message = MensajeError;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
                else
                {
                    httpStatusCode = HttpStatusCode.OK;
                }
            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(imei, string.Empty, string.Empty, string.Empty, UserId.Value, (int)PayTriggerActions.Unenroll, successful, DateTime.Now);

            _PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _PaytriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _unitOfWork.Commit();

            return Request.CreateResponse(httpStatusCode, new { Message = message });

        }

        public async Task<HttpResponseMessage> Unenroll(ERPContext _context, string imei, int? UserId = 1)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerUnenrollApiRequestVM payTriggerUnenrollRequest;
            PayTriggerConfig payTriggerConfig;
            PayTriggerBaseApiResponseVM<List<PayTriggerBaseDeviceApiResponseVM>> payTriggerBaseApiResponseVM;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;

            try
            {
                payTriggerConfig = GetPayTriggerConfigs(_context);
                endpointURL = GetPaytriggerConfig(_context, "ApiUrlUnenroll").Valor;

                payTriggerUnenrollRequest = ProcessingUnenroll(imei, payTriggerConfig.ApiKey);
                jsonRequest = JsonConvert.SerializeObject(payTriggerUnenrollRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerUnenrollRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.Unenroll(payTriggerUnenrollRequest);
                contentResponse = response.Content;

                payTriggerBaseApiResponseVM = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM<List<PayTriggerBaseDeviceApiResponseVM>>>(contentResponse);
                var device = payTriggerBaseApiResponseVM?.data?.FirstOrDefault(x => x.imei == imei);

                if (response.StatusCode != HttpStatusCode.OK||payTriggerBaseApiResponseVM.code != CodeSuccess || device?.errCode != 200)
                {
                    message = MensajeError;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
                else
                {
                    httpStatusCode = HttpStatusCode.OK;
                }
            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(imei, string.Empty, string.Empty, string.Empty, UserId.Value, (int)PayTriggerActions.Unenroll, successful, DateTime.Now);

            _context.Cre_PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _context.Cre_PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _context.Cre_PayTriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _context.SaveChanges();

            return Request.CreateResponse(httpStatusCode, new { Message = message });
        }

        public Task<HttpResponseMessage> Unlock(string imei, int? UserId = 1)
        {
            throw new NotImplementedException();
        }

        public Task<HttpResponseMessage> Unlock(ERPContext _context, string imei, int? UserId = 1)
        {
            throw new NotImplementedException();
        }

        public async Task<HttpResponseMessage> ChangeRepaymentStatus(PayTriggerChangeRepaymentParamsVM changeRepaymentParamsVM)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerChangeRepaymentApiRequestVM payTriggerChangeRepaymentRequest;
            PayTriggerConfig payTriggerConfig;
            PayTriggerBaseApiResponseVM payTriggerBaseApiResponseVM;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;

            try
            {
                payTriggerConfig = GetPayTriggerConfigs();
                endpointURL = GetPaytriggerConfig("ApiUrlChangeRepaymentStatus").Valor;

                payTriggerChangeRepaymentRequest = ProcessingChangeRepaymentStatus(changeRepaymentParamsVM, payTriggerConfig.ApiKey, payTriggerConfig.ChangeRepaymentStatusCurrencType);
                jsonRequest = JsonConvert.SerializeObject(payTriggerChangeRepaymentRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore});
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerChangeRepaymentRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.ChangeRepaymentStatus(payTriggerChangeRepaymentRequest);
                contentResponse = response.Content;

                payTriggerBaseApiResponseVM = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM>(contentResponse);

                if (response.StatusCode != HttpStatusCode.OK || payTriggerBaseApiResponseVM.code != CodeSuccess)
                {
                    message = MensajeError;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
                else
                {
                    httpStatusCode = HttpStatusCode.OK;
                }
            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, changeRepaymentParamsVM.UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, changeRepaymentParamsVM.UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(changeRepaymentParamsVM.imei, string.Empty, string.Empty, string.Empty, changeRepaymentParamsVM.UserId.Value, (int)PayTriggerActions.ChangeRepaymentStatus, successful, DateTime.Now);

            _PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _PaytriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _unitOfWork.Commit();

            return Request.CreateResponse(httpStatusCode, new { Message = message });
        }

        public async Task<HttpResponseMessage> ChangeRepaymentStatus(ERPContext _context,PayTriggerChangeRepaymentParamsVM changeRepaymentParamsVM)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerChangeRepaymentApiRequestVM payTriggerChangeRepaymentRequest;
            PayTriggerConfig payTriggerConfig;
            PayTriggerBaseApiResponseVM payTriggerBaseApiResponseVM;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;

            try
            {
                payTriggerConfig = GetPayTriggerConfigs(_context);
                endpointURL = GetPaytriggerConfig(_context, "ApiUrlChangeRepaymentStatus").Valor;

                payTriggerChangeRepaymentRequest = ProcessingChangeRepaymentStatus(changeRepaymentParamsVM, payTriggerConfig.ApiKey, payTriggerConfig.ChangeRepaymentStatusCurrencType);
                jsonRequest = JsonConvert.SerializeObject(payTriggerChangeRepaymentRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerChangeRepaymentRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.ChangeRepaymentStatus(payTriggerChangeRepaymentRequest);
                contentResponse = response.Content;

                payTriggerBaseApiResponseVM = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM>(contentResponse);

                if (response.StatusCode != HttpStatusCode.OK || payTriggerBaseApiResponseVM.code != CodeSuccess)
                {
                    message = MensajeError;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
                else
                {
                    httpStatusCode = HttpStatusCode.OK;
                }
            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, changeRepaymentParamsVM.UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, changeRepaymentParamsVM.UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(changeRepaymentParamsVM.imei, string.Empty, string.Empty, string.Empty, changeRepaymentParamsVM.UserId.Value, (int)PayTriggerActions.ChangeRepaymentStatus, successful, DateTime.Now);

            _context.Cre_PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _context.Cre_PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _context.Cre_PayTriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _context.SaveChanges();

            return Request.CreateResponse(httpStatusCode, new { Message = message });
        }

        public async Task<HttpResponseMessage> WebHook(string headerSignIn, string bodyContent)
        {
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggerTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerConfig payTriggerConfig;
            PayTriggerBaseApiResponseVM payTriggerBaseApiResponseVM = new PayTriggerBaseApiResponseVM();
            PayTriggerWebHookDataResponseVM payTriggerWebHookDataResponse = new PayTriggerWebHookDataResponseVM();

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;

            try
            { 
                payTriggerWebHookDataResponse = JsonConvert.DeserializeObject<PayTriggerWebHookDataResponseVM>(bodyContent);
                payTriggerConfig = GetPayTriggerConfigs();
                contentResponse = bodyContent;

                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerWebHookDataResponse));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));
                
                if (headerSignIn == signIn)
                {
                    successful = true;
                    httpStatusCode = HttpStatusCode.OK;
                    payTriggerBaseApiResponseVM.message = "Success";
                    payTriggerBaseApiResponseVM.code = 200;
                }
            }
            catch (Exception ex)
            {
                contentResponse = ex.Message;
                message = "Fail";
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, 1);
            cre_PayTriggerTransaccion.AddPayTriggerTransaccion(payTriggerWebHookDataResponse.imei, payTriggerWebHookDataResponse.notifyType.ToString(), payTriggerWebHookDataResponse.mobileStatus.ToString(), httpStatusCode.ToString(), 1, (int)PayTriggerActions.ChangeRepaymentStatus, successful, DateTime.Now);

            _PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _PaytriggerTransacciones.Add(cre_PayTriggerTransaccion);
            _unitOfWork.Commit();

            return Request.CreateResponse(httpStatusCode, payTriggerBaseApiResponseVM);
        }

        public async Task<HttpResponseMessage> EnrollmentStatus(string imei, int? UserId = 1)
        {
            Cre_PayTriggerLog cre_PayTriggerLogRequest = new Cre_PayTriggerLog();
            Cre_PayTriggerLog cre_PayTriggerLogResponse = new Cre_PayTriggerLog();
            Cre_PayTriggerTransacciones cre_PayTriggeTransaccion = new Cre_PayTriggerTransacciones();
            PayTriggerQueryDeviceLockStatusApiRequestVM payTriggerQueryDeviceLockStatusRequest;
            PayTriggerBaseApiResponseVM<PayTriggerQueryDeviceLockStatusDataApiResponseVM> payTriggerQueryDeviceLockResponse;
            PayTriggerConfig payTriggerConfig;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            string signIn = string.Empty,
                   jsonRequest = string.Empty,
                   contentResponse = string.Empty,
                   message = string.Empty,
                   platformMessage = string.Empty,
                   hmac256Content = string.Empty,
                   endpointURL = string.Empty;
            bool successful = false;

            try
            {
                payTriggerConfig = GetPayTriggerConfigs();
                endpointURL = GetPaytriggerConfig("ApiUrlQueryDeviceLockStatus").Valor;

                payTriggerQueryDeviceLockStatusRequest = ProcessingQueryDeviceLock(imei, payTriggerConfig.ApiKey);
                jsonRequest = JsonConvert.SerializeObject(payTriggerQueryDeviceLockStatusRequest, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
                hmac256Content = Hmac256(payTriggerConfig.ApiKey, ToQueryFormat(payTriggerQueryDeviceLockStatusRequest));
                signIn = Convert.ToBase64String(Encoding.ASCII.GetBytes(hmac256Content));

                PayTrigger paytrigger = new PayTrigger(payTriggerConfig.ApiUrlBase, signIn, endpointURL);
                var response = paytrigger.QueryDeviceLockStatus(payTriggerQueryDeviceLockStatusRequest);
                contentResponse = response.Content;

                payTriggerQueryDeviceLockResponse = JsonConvert.DeserializeObject<PayTriggerBaseApiResponseVM<PayTriggerQueryDeviceLockStatusDataApiResponseVM>>(contentResponse);
                platformMessage = payTriggerQueryDeviceLockResponse?.message;

                if (response.StatusCode >= (HttpStatusCode)500 || (payTriggerQueryDeviceLockResponse.code >= 500 && payTriggerQueryDeviceLockResponse.code <= 530))
                {
                    message = MensajeError;
                    httpStatusCode = HttpStatusCode.InternalServerError;
                }
                else
                {
                    if (payTriggerQueryDeviceLockResponse.code == CodeSuccess && (payTriggerQueryDeviceLockResponse?.data?.serverState == ServerStateEnrolled
                                                                                   || payTriggerQueryDeviceLockResponse?.data?.serverState == LockStateRegistered
                                                                                   || payTriggerQueryDeviceLockResponse?.data?.serverState == LockStateReadyToActivate
                                                                                   || payTriggerQueryDeviceLockResponse?.data?.serverState == LockStateActive
                                                                                   || payTriggerQueryDeviceLockResponse?.data?.lockState == LockStateActive
                                                                                   || payTriggerQueryDeviceLockResponse?.data?.lockState == LockStateRegistered
                                                                                   || payTriggerQueryDeviceLockResponse?.data?.lockState == LockStateReadyToActivate))
                    {
                        httpStatusCode = HttpStatusCode.OK;
                    }
                    else
                    {
                        message = GetErrorMessage(payTriggerQueryDeviceLockResponse.code);
                    }

                }


            }
            catch (Exception ex)
            {
                contentResponse = $"Error: {contentResponse}|{ex.Source}|{ex.StackTrace}";
                message = MensajeError;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            cre_PayTriggerLogRequest.AddPayTriggerLog(RequestLog + jsonRequest, DateTime.Now, UserId.Value);
            cre_PayTriggerLogResponse.AddPayTriggerLog(contentResponse, DateTime.Now, UserId.Value);
            cre_PayTriggeTransaccion.AddPayTriggerTransaccion(imei, string.Empty, string.Empty, string.Empty, UserId.Value, (int)PayTriggerActions.QueryDeviceLockStatus, successful, DateTime.Now);

            _PayTriggerLog.Add(cre_PayTriggerLogRequest);
            _PayTriggerLog.Add(cre_PayTriggerLogResponse);
            _PaytriggerTransacciones.Add(cre_PayTriggeTransaccion);
            _unitOfWork.Commit();

            return Request.CreateResponse(httpStatusCode, new
            {
                Message = message,
                PlatformMessage = platformMessage
            });
        }

        #endregion

        #region Privates

        public string ToQueryFormat(string json)
        {
            var obj = JObject.Parse(json);
            string message = string.Empty;

            List<string> list = new List<string>();

            foreach (var property in obj.Properties().OrderBy(x => x.Name, StringComparer.Ordinal))
            {
                string value;
                if (property.Value.Type == JTokenType.Array || property.Value.Type == JTokenType.Object)
                {
                    value = property.Value.ToString(Newtonsoft.Json.Formatting.None);
                }
                else if (property.Value.Type == JTokenType.Boolean)
                {
                    value = property.Value.ToString().ToLowerInvariant();
                }
                else if (property.Value.Type == JTokenType.Float)
                {

                    value = Uri.EscapeDataString(property.Value.ToString(Formatting.None));
                }
                else
                {
                    value = property.Value.ToString();
                }

                list.Add($"{property.Name}={value}");
            }
            message = string.Join("&", list);
            return message;
        }

        public string ToQueryFormat(object classObject)
        {
            var obj = JObject.FromObject(classObject,new JsonSerializer() {NullValueHandling = NullValueHandling.Ignore,FloatFormatHandling = FloatFormatHandling.String });
            string message = string.Empty;

            List<string> list = new List<string>();

            foreach (var property in obj.Properties().OrderBy(x => x.Name, StringComparer.Ordinal))
            {
                string value;
                if (property.Value.Type == JTokenType.Array || property.Value.Type == JTokenType.Object)
                {
                    value = property.Value.ToString(Newtonsoft.Json.Formatting.None);
                }
                else if (property.Value.Type == JTokenType.Boolean)
                {
                    value = property.Value.ToString().ToLowerInvariant();
                }
                else if (property.Value.Type == JTokenType.Float)
                {
                    value = property.Value.ToString(Formatting.None);
                }
                else
                {
                    value = property.Value.ToString();
                }

                list.Add($"{property.Name}={value}");
            }
            message = string.Join("&", list);
            return message;
        }

        private string Hmac256(string key, string message)
        {
            byte[] keyByte = Encoding.UTF8.GetBytes(key);
            byte[] messageBytes = Encoding.UTF8.GetBytes(message);

            using (var hmacsha256 = new HMACSHA256(keyByte))
            {
                byte[] hashBytes = hmacsha256.ComputeHash(messageBytes);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToUpperInvariant();
            }
        }

        private PayTriggerConfig GetPayTriggerConfigs()
        {
            PayTriggerConfig payTriggerConfig = new PayTriggerConfig();

            payTriggerConfig.ApiKey = GetPaytriggerConfig("ApiKey").Valor;
            payTriggerConfig.ApiUrlBase = GetPaytriggerConfig("ApiUrlBase").Valor;
            payTriggerConfig.PushMessageTitle = GetPaytriggerConfig("PushMessageTitle").Valor;
            payTriggerConfig.PushMessageImageUrl = GetPaytriggerConfig("PushMessageImageUrl").Valor;
            payTriggerConfig.PreEnrollPreLockFlag = Convert.ToBoolean(GetPaytriggerConfig("PreEnrollPreLockFlag").Valor);
            payTriggerConfig.ChangeRepaymentStatusCurrencType = GetPaytriggerConfig("ChangeRepaymentStatusCurrencyType").Valor;


            return payTriggerConfig;
        }

        private PayTriggerConfig GetPayTriggerConfigs(ERPContext _context)
        {
            PayTriggerConfig payTriggerConfig = new PayTriggerConfig();

            payTriggerConfig.ApiKey = GetPaytriggerConfig(_context, "ApiKey").Valor;
            payTriggerConfig.ApiUrlBase = GetPaytriggerConfig(_context, "ApiUrlBase").Valor;
            payTriggerConfig.PushMessageTitle = GetPaytriggerConfig(_context, "PushMessageTitle").Valor;
            payTriggerConfig.PushMessageImageUrl = GetPaytriggerConfig(_context,"PushMessageImageUrl").Valor;
            payTriggerConfig.PreEnrollPreLockFlag = Convert.ToBoolean(GetPaytriggerConfig(_context, "PreEnrollPreLockFlag").Valor);
            payTriggerConfig.ChangeRepaymentStatusCurrencType = GetPaytriggerConfig(_context, "ChangeRepaymentStatusCurrencyType").Valor;


            return payTriggerConfig;
        }

        private Cre_PayTriggerConfig GetPaytriggerConfig(string name)
        {
            return _PaytriggerConfig.GetSingle(x => x.Nombre == name);
        }

        private Cre_PayTriggerConfig GetPaytriggerConfig(ERPContext _context, string name)
        {
            return _context.Cre_PayTriggerConfig.FirstOrDefault(x => x.Nombre == name);
        }

        private PayTriggerPushMessageApiRequestVM ProcessingPushMessage(string imei, string apiKey, string content, string title, PayTriggerPushType pushType,string imageUrl = null)
        {
            PayTriggerPushMessageApiRequestVM payTriggerPushMessageRequest = new PayTriggerPushMessageApiRequestVM();

            content = (content.Length > 500)? content.Substring(0,500) : content;
            title = (title.Length > 80) ? title.Substring(0, 80) : title;

            payTriggerPushMessageRequest.apiKey = apiKey;
            payTriggerPushMessageRequest.imei = imei;
            payTriggerPushMessageRequest.content = content;
            payTriggerPushMessageRequest.title = title;
            payTriggerPushMessageRequest.pushType = Convert.ToInt32(pushType);

            if (pushType == PayTriggerPushType.PopUp && !string.IsNullOrWhiteSpace(imageUrl))
            {
                payTriggerPushMessageRequest.imgUrl = imageUrl;
            }

            return payTriggerPushMessageRequest;
        }

        private PayTriggerQueryDeviceLockStatusApiRequestVM ProcessingQueryDeviceLock(string imei, string apiKey)
        {
            PayTriggerQueryDeviceLockStatusApiRequestVM payTriggerQueryDeviceLockStatusRequest = new PayTriggerQueryDeviceLockStatusApiRequestVM();

            payTriggerQueryDeviceLockStatusRequest.apiKey = apiKey;
            payTriggerQueryDeviceLockStatusRequest.imei = imei;

            return payTriggerQueryDeviceLockStatusRequest;
        }

        private PayTriggerUnenrollApiRequestVM ProcessingUnenroll(string imei, string apiKey)
        {
            PayTriggerUnenrollApiRequestVM payTriggerUnenrollRequest = new PayTriggerUnenrollApiRequestVM();

            payTriggerUnenrollRequest.apiKey = apiKey;
            payTriggerUnenrollRequest.imeiInfo = imei;

            return payTriggerUnenrollRequest;
        }

        private PayTriggerPreEnrollSignRequestVM ProcessingPreEnrollSign(string imei, string apiKey, bool preLockFlag, DateTime expirationDate)
        {
            PayTriggerPreEnrollSignRequestVM payTriggerInputRequest = new PayTriggerPreEnrollSignRequestVM();

            PayTriggerPreEnrollImeiInfoApiRequestVM payTriggerImeiinfoRequest = new PayTriggerPreEnrollImeiInfoApiRequestVM();
            long expirationDateUnix = new DateTimeOffset(expirationDate).ToUnixTimeMilliseconds();


            payTriggerImeiinfoRequest.expiration = expirationDateUnix;
            payTriggerImeiinfoRequest.imei = imei;
            payTriggerImeiinfoRequest.model = string.Empty;
            payTriggerImeiinfoRequest.orderNum = string.Empty;
            payTriggerImeiinfoRequest.ram = string.Empty;
            payTriggerImeiinfoRequest.rom = string.Empty;

            payTriggerInputRequest.apiKey = apiKey;
            payTriggerInputRequest.imeiInfo = new List<PayTriggerPreEnrollImeiInfoApiRequestVM>();
            payTriggerInputRequest.imeiInfo.Add(payTriggerImeiinfoRequest);
            payTriggerInputRequest.preLockFlag = preLockFlag;

            return payTriggerInputRequest;
        }

        private PayTriggerPreEnrollInputApiRequestVM ProcessingPreEnrollInput(List<PayTriggerPreEnrollImeiInfoApiRequestVM> imeiInfo, string apiKey, bool preLockFlag)
        {
            PayTriggerPreEnrollInputApiRequestVM enrollInputApiRequestVM = new PayTriggerPreEnrollInputApiRequestVM();


            enrollInputApiRequestVM.imeiInfo = JsonConvert.SerializeObject(imeiInfo, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore });
            enrollInputApiRequestVM.apiKey = apiKey;
            enrollInputApiRequestVM.preLockFlag = preLockFlag;

            return enrollInputApiRequestVM;
        }


        private PayTriggerRemoveDeviceLockApiRequestVM ProcessingRemoveDeviceLock(string imei, string apiKey)
        {
            PayTriggerRemoveDeviceLockApiRequestVM payTriggerRemoveDeviceLockRequest = new PayTriggerRemoveDeviceLockApiRequestVM();

            payTriggerRemoveDeviceLockRequest.apiKey = apiKey;
            payTriggerRemoveDeviceLockRequest.imei = imei;

            return payTriggerRemoveDeviceLockRequest;
        }

        private PayTriggerChangeRepaymentApiRequestVM ProcessingChangeRepaymentStatus(PayTriggerChangeRepaymentParamsVM triggerChangeRepaymentParamsVM, string apiKey, string currencyType)
        {
            PayTriggerChangeRepaymentApiRequestVM payTriggerChangeRepaymentRequest = new PayTriggerChangeRepaymentApiRequestVM();
            long rePayTimeUnix = new DateTimeOffset(triggerChangeRepaymentParamsVM.nextRepayTime).ToUnixTimeSeconds();

            //if (string.IsNullOrEmpty(triggerChangeRepaymentParamsVM.orderNum))
            //{
            //    triggerChangeRepaymentParamsVM.orderNum = Guid.NewGuid().ToString("n");
            //}

            payTriggerChangeRepaymentRequest.imei = triggerChangeRepaymentParamsVM.imei;
            payTriggerChangeRepaymentRequest.nextRepayAmt = triggerChangeRepaymentParamsVM.nextRePayAmount;
            payTriggerChangeRepaymentRequest.totalAmt = triggerChangeRepaymentParamsVM.totalAmount;
            payTriggerChangeRepaymentRequest.nextRepayTime = rePayTimeUnix;
            payTriggerChangeRepaymentRequest.repayedAmt = triggerChangeRepaymentParamsVM.paidAmount;
            payTriggerChangeRepaymentRequest.currencyType = currencyType;
            payTriggerChangeRepaymentRequest.currentTerm = triggerChangeRepaymentParamsVM.currenTerm;
            payTriggerChangeRepaymentRequest.totalTerm = triggerChangeRepaymentParamsVM.totalTerm;
            payTriggerChangeRepaymentRequest.phoneNum = triggerChangeRepaymentParamsVM.phoneNumber;
            payTriggerChangeRepaymentRequest.orderNum = triggerChangeRepaymentParamsVM.orderNum;
            payTriggerChangeRepaymentRequest.relatedMerchant = apiKey;


            return payTriggerChangeRepaymentRequest;
        }
        #endregion

        private string GetErrorMessage(int code)
        {
            string errorMessage = string.Empty;

            switch (code)
            {
                case CodeImeiHasBeenEnrolled:
                    errorMessage = string.Format("{0} {1} {2} {3}", Resource.IMEI, Resource.ItAlreadyExists, Resource.In, "Plataforma");
                    break;
                case CodeImeiHasBeenRegisteredByAnotherCompany:
                    errorMessage = string.Format("{0} {1} {2} {3} {4}", Resource.IMEI, Resource.ItAlreadyExists, Resource.In, "Otra", Resource.Company);
                    break;
                case CodeSuccess:
                    errorMessage = string.Empty;
                    break;
                default:
                    errorMessage = string.Format("{0} {1} {2}", Resource.Error, Resource.In, "Plataforma");
                    break;
            }

            return errorMessage;
        }

    }

    #region Class

    public class PayTriggerConfig
    {
        public string ApiKey { get; set; }
        public string ApiUrlBase { get; set; }
        public string PushMessageTitle { get; set; }
        public string PushMessageImageUrl { get; set; }
        public bool PreEnrollPreLockFlag { get; set; }
        public string ChangeRepaymentStatusCurrencType { get; set; }


    }
    
    #endregion

}
