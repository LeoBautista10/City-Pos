using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Creditos;
using ITNS.ERP.Services.Credit.ViewModels.KnoxGuard;
using ITNS.ERP.Services.Credit.Helpers.KnoxGuard;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Globalization;
using knoxAPIUtility;
using ITNS.ERP.Localization;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IKnoxGuardService
    {
        Task<HttpResponseMessage> UploadDevice(string imei, int? userId = 1);
        Task<HttpResponseMessage> UploadStatus(string uploadId, int? userId = 1);
        Task<HttpResponseMessage> Search(string imei, int? userId = 1);
        Task<HttpResponseMessage> SearchForEnroll(string imei, int? userId = 1);
        Task<HttpResponseMessage> Message(string imei, string content, string phoneNumber, int? userId = 1);
        Task<HttpResponseMessage> Message(ERPContext _context, string imei, string content, string phoneNumber, int? userId = 1);
        Task<HttpResponseMessage> Unenroll(string imei, int? userId = 1);
        Task<HttpResponseMessage> Unenroll(ERPContext _context, string imei, int? userId = 1);
        Task<HttpResponseMessage> Relock(string imei, DateTime nextLockDate, int? userId = 1);
        Task<HttpResponseMessage> Relock(ERPContext _context, string imei, DateTime nextLockDate, int? userId = 1);
        Task<HttpResponseMessage> GetPinWithPassKey(string imei, string passKey, int? userId = 1);
        Task<HttpResponseMessage> FileValidation(string imei, int? userId = 1);
    }

    public class KnoxGuardService : ApiController, IKnoxGuardService
    {

        #region Properties

        private const string MensajeError = "La plataforma de bloqueo no pudo encontrar informacion de este IMEI";
        private const string MensajeErrorUploadDevices = "Error al subir el dispositivo en la plataforma";
        private const string RequestLog = "Request: ";
        private const string ResponseLog = "Response: ";


        public const int SuccessCode = 2000000;

        private readonly IEntityBaseRepository<Cre_KnoxGuardLog> _CreKnoxGuardLogRepository;
        private readonly IEntityBaseRepository<Cre_KnoxGuardTransacciones> _CrekgTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_KnoxGuardConfig> _CreKnoxGuardConfigRepository;
        protected readonly IUnitOfWork _unitOfWork;
        #endregion

        #region Constructor
        public KnoxGuardService(IEntityBaseRepository<Cre_KnoxGuardLog> CreKnoxGuardLogRepository
                              , IEntityBaseRepository<Cre_KnoxGuardTransacciones> CrekgTransaccionesRepository
                              , IEntityBaseRepository<Cre_KnoxGuardConfig> CreKnoxGuardConfigRepository
                              , IUnitOfWork unitOfWork)
        {
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
            _CreKnoxGuardLogRepository = CreKnoxGuardLogRepository;
            _CrekgTransaccionesRepository = CrekgTransaccionesRepository;
            _CreKnoxGuardConfigRepository = CreKnoxGuardConfigRepository;
            _unitOfWork = unitOfWork;
        }
        #endregion

        #region Actions
        public async Task<HttpResponseMessage> Message(string imei, string content, string phoneNumber, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;

            try
            {
                kgConfigurationVM = GetKgConfiguration();
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(kgConfigurationVM);
                kgBaseResultApiVM = ExecuteSendMessageToDeviceApi(imei, content, phoneNumber, kgConfigurationVM);
            }
            catch (Exception ex)
            {
                if (kgBaseResultApiVM == null)
                {
                    kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now, DateTime.Now);
                }
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message, ex.StackTrace);
            }
         
            AddLogAndTransaction(kgLogRequest, kgBaseResultApiVM?.RequestJsonApi,kgBaseResultApiVM.RequestDate, kgLogResponse, string.Format("{0}{1}", kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM?.Message), kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.SendMessageToDevice,DateTime.Now,kgBaseResultApiVM.Successful);
            _unitOfWork.Commit();

            return kgBaseResultApiVM.httpResponseMessage;
        }
        public async Task<HttpResponseMessage> Message(ERPContext _context, string imei, string content, string phoneNumber, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;

            try
            {
                kgConfigurationVM = GetKgConfiguration(_context);
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(_context,kgConfigurationVM);
                kgBaseResultApiVM = ExecuteSendMessageToDeviceApi(imei, content, phoneNumber, kgConfigurationVM);
            }
            catch (Exception ex) 
            {
                if (kgBaseResultApiVM == null)
                {
                    kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now, DateTime.Now);
                }
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message, ex.StackTrace);
            }

            AddLogAndTransaction(_context,kgLogRequest, kgBaseResultApiVM?.RequestJsonApi, kgBaseResultApiVM.RequestDate, kgLogResponse, string.Format("{0}{1}", kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM?.Message), kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.SendMessageToDevice, DateTime.Now, kgBaseResultApiVM.Successful);
            _context.SaveChanges();

            return kgBaseResultApiVM.httpResponseMessage;
        }

        public async Task<HttpResponseMessage> Relock(string imei, DateTime nextLockDate, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;

            try
            {
                kgConfigurationVM = GetKgConfiguration();
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(kgConfigurationVM);
                kgBaseResultApiVM = ExecuteSendRelockTimeStampApi(imei, nextLockDate, kgConfigurationVM);
            }
            catch (Exception ex) 
            {
                if (kgBaseResultApiVM == null)
                {
                    kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now, DateTime.Now);
                }
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message, ex.StackTrace);
            }

            AddLogAndTransaction(kgLogRequest, kgBaseResultApiVM?.RequestJsonApi, kgBaseResultApiVM.RequestDate, kgLogResponse, string.Format("{0}{1}", kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM?.Message), kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.Relock, DateTime.Now, kgBaseResultApiVM.Successful);
            _unitOfWork.Commit();

            return kgBaseResultApiVM.httpResponseMessage;
        }
        public async Task<HttpResponseMessage> Relock(ERPContext _context, string imei, DateTime nextLockDate, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;

            try
            {
                kgConfigurationVM = GetKgConfiguration(_context);
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(_context, kgConfigurationVM);
                kgBaseResultApiVM = ExecuteSendRelockTimeStampApi(imei, nextLockDate, kgConfigurationVM);
            }
            catch (Exception ex) 
            {
                if (kgBaseResultApiVM == null)
                {
                    kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now, DateTime.Now);
                }
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message, ex.StackTrace);
            }

            AddLogAndTransaction(_context, kgLogRequest, kgBaseResultApiVM?.RequestJsonApi, kgBaseResultApiVM.RequestDate, kgLogResponse, string.Format("{0}{1}", kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM?.Message), kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.Relock, DateTime.Now, kgBaseResultApiVM.Successful);
            _context.SaveChanges();

            return kgBaseResultApiVM.httpResponseMessage;
        }

        public async Task<HttpResponseMessage> Search(string imei, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;
            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            try
            {
                kgConfigurationVM = GetKgConfiguration();
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(kgConfigurationVM);

                kgBaseResultApiVM = ExecuteDeviceInfoApi(imei, kgConfigurationVM);

                if (kgBaseResultApiVM.ResponseStatusCode == HttpStatusCode.InternalServerError || kgBaseResultApiVM.ResponseStatusCode == HttpStatusCode.BadRequest)
                {
                    httpStatusCode = kgBaseResultApiVM.ResponseStatusCode;
                }
                else
                {
                    var listDeviceInfo = JsonConvert.DeserializeObject<KgDeviceInfoResponseApiVM>(kgBaseResultApiVM.ResponseJsonApi);

                    if (listDeviceInfo.totalCount <= 0 && kgBaseResultApiVM.Successful)
                    {
                        httpStatusCode = HttpStatusCode.NotFound;
                    }
                    else
                    {
                        var device = listDeviceInfo?.deviceList?.FirstOrDefault(x => x.deviceUid == imei);

                        if (device == null)
                        {
                            httpStatusCode = HttpStatusCode.NotFound;
                        }
                        else
                        {

                            KgDeviceState deviceState = ConvertKgDeviceState(device.status);

                            switch (deviceState)
                            {
                                case KgDeviceState.Pending:
                                case KgDeviceState.Rejected:
                                case KgDeviceState.Accepted:
                                case KgDeviceState.Exchanging:
                                case KgDeviceState.Resetting:
                                case KgDeviceState.Completing:
                                case KgDeviceState.Completed:
                                    httpStatusCode = HttpStatusCode.NotFound;
                                    break;
                                case KgDeviceState.Enrolled:
                                case KgDeviceState.StartingReminder:
                                case KgDeviceState.StoppingReminder:
                                case KgDeviceState.Blinked:
                                case KgDeviceState.Locking:
                                case KgDeviceState.Locked:
                                case KgDeviceState.Unlocking:
                                    httpStatusCode = HttpStatusCode.OK;
                                    break;
                                default:
                                    break;
                            }
                        }
                    }
                }

                kgBaseResultApiVM.httpResponseMessage = Request.CreateResponse(httpStatusCode, new
                {
                    EnrollTime = DateTime.MinValue,
                    LastOffline = DateTime.MinValue,
                    LastOnline = DateTime.MinValue,
                    Message = kgBaseResultApiVM.Message
                });

            }
            catch (Exception ex) 
            {
                if (kgBaseResultApiVM == null)
                {
                    kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now, DateTime.Now);
                }
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message, ex.StackTrace);
            }

            AddLogAndTransaction(kgLogRequest, kgBaseResultApiVM?.RequestJsonApi, kgBaseResultApiVM.RequestDate, kgLogResponse, string.Format("{0}{1}", kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM?.Message), kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.DeviceInfo, DateTime.Now, kgBaseResultApiVM.Successful);
            _unitOfWork.Commit();

            return kgBaseResultApiVM.httpResponseMessage;
        }

        public async Task<HttpResponseMessage> SearchForEnroll(string imei, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;
            MultiCandadoSearchEnrollStatus multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;


            try
            {
                kgConfigurationVM = GetKgConfiguration();
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(kgConfigurationVM);
                kgBaseResultApiVM = ExecuteDeviceInfoApi(imei, kgConfigurationVM);

                if (kgBaseResultApiVM.ResponseStatusCode == HttpStatusCode.InternalServerError || kgBaseResultApiVM.ResponseStatusCode == HttpStatusCode.BadRequest)
                {
                    multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
                }
                else
                {
                    var listDeviceInfo = JsonConvert.DeserializeObject<KgDeviceInfoResponseApiVM>(kgBaseResultApiVM.ResponseJsonApi);
                    if (listDeviceInfo.totalCount <= 0 && kgBaseResultApiVM.Successful)
                    {
                        multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Enroll;
                    }
                    else
                    {
                        var device = listDeviceInfo?.deviceList?.FirstOrDefault(x => x.deviceUid == imei);

                        if (device == null)
                        {
                            multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Enroll;
                        }
                        else
                        {
                            KgDeviceState deviceState = ConvertKgDeviceState(device.status);

                            switch (deviceState)
                            {
                                case KgDeviceState.Pending:
                                case KgDeviceState.Rejected:
                                case KgDeviceState.Accepted:
                                case KgDeviceState.Exchanging:
                                case KgDeviceState.Resetting:
                                    multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Registered;
                                    break;
                                case KgDeviceState.Enrolled:
                                case KgDeviceState.StartingReminder:
                                case KgDeviceState.StoppingReminder:
                                case KgDeviceState.Blinked:
                                case KgDeviceState.Locking:
                                case KgDeviceState.Locked:
                                case KgDeviceState.Unlocking:
                                    multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Enrolled;
                                    break;
                                default:
                                    multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
                                    break;
                            }
                        }
                    }
                }

                kgBaseResultApiVM.httpResponseMessage = Request.CreateResponse(HttpStatusCode.OK, new
                {
                    DeviceStatus = multiCandadoSearchEnrollStatus,
                    Message = kgBaseResultApiVM.Message
                });

            }
            catch (Exception ex) 
            {
                if (kgBaseResultApiVM == null)
                {
                    kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now,DateTime.Now);
                }
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message,ex.StackTrace);
            }

            AddLogAndTransaction(kgLogRequest, kgBaseResultApiVM?.RequestJsonApi, kgBaseResultApiVM.RequestDate, kgLogResponse,string.Format("{0}{1}",kgBaseResultApiVM?.ResponseJsonApi,kgBaseResultApiVM?.Message) , kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.DeviceInfo, DateTime.Now, kgBaseResultApiVM.Successful);
            _unitOfWork.Commit();

            return kgBaseResultApiVM.httpResponseMessage;
        }

        public async Task<HttpResponseMessage> Unenroll(string imei, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;


            try
            {
                kgConfigurationVM = GetKgConfiguration();
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(kgConfigurationVM);
                kgBaseResultApiVM = ExecuteCompleteManagementApi(imei, kgConfigurationVM);
            }
            catch (Exception ex) 
            {
                if (kgBaseResultApiVM == null)
                {
                    kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now, DateTime.Now);
                }
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message, ex.StackTrace);
            }

            AddLogAndTransaction(kgLogRequest, kgBaseResultApiVM?.RequestJsonApi, kgBaseResultApiVM.RequestDate, kgLogResponse, string.Format("{0}{1}", kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM?.Message), kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.CompleteDeviceManagement, DateTime.Now, kgBaseResultApiVM.Successful);
            _unitOfWork.Commit();

            return kgBaseResultApiVM.httpResponseMessage;
        }
        public async Task<HttpResponseMessage> Unenroll(ERPContext _context, string imei, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;

            try
            {
                kgConfigurationVM = GetKgConfiguration(_context);
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(_context, kgConfigurationVM);
                kgBaseResultApiVM = ExecuteCompleteManagementApi(imei, kgConfigurationVM);
            }
            catch (Exception ex) 
            {
                if (kgBaseResultApiVM == null)
                {
                    kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now, DateTime.Now);
                }
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message, ex.StackTrace);
            }

            AddLogAndTransaction(_context,kgLogRequest, kgBaseResultApiVM?.RequestJsonApi, kgBaseResultApiVM.RequestDate, kgLogResponse, string.Format("{0}{1}", kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM?.Message), kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.CompleteDeviceManagement, DateTime.Now, kgBaseResultApiVM.Successful);
            _context.SaveChanges();

            return kgBaseResultApiVM.httpResponseMessage;
        }

        public async Task<HttpResponseMessage> UploadDevice(string imei, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;

            try
            {
                kgConfigurationVM = GetKgConfiguration();
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(kgConfigurationVM);
                kgBaseResultApiVM = ExecuteUploadDevicesApi(imei, kgConfigurationVM);
            }
            catch (Exception ex) 
            {
                if (kgBaseResultApiVM == null)
                {
                    kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now, DateTime.Now);
                }
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message, ex.StackTrace);
            }

            AddLogAndTransaction(kgLogRequest, kgBaseResultApiVM?.RequestJsonApi, kgBaseResultApiVM.RequestDate, kgLogResponse, string.Format("{0}{1}", kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM?.Message), kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.UploadDevice, DateTime.Now, kgBaseResultApiVM.Successful);
            _unitOfWork.Commit();

            return kgBaseResultApiVM.httpResponseMessage;
        }

        public async Task<HttpResponseMessage> UploadStatus(string uploadId, int? userId = 1)
        {
            int numberOfAttempts = 1;
            const int maxAttempts = 5;
            bool isInProgress = true;
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;

            try
            {
                kgConfigurationVM = GetKgConfiguration();
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(kgConfigurationVM);

                while (isInProgress && numberOfAttempts <= maxAttempts)
                {
                    kgBaseResultApiVM = ExecuteUploadInformationApi(uploadId, kgConfigurationVM);

                    AddLogAndTransaction(kgLogRequest, kgBaseResultApiVM?.RequestJsonApi, kgBaseResultApiVM.RequestDate, kgLogResponse, kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM.ResponseDate
                    , kgTransaccion, uploadId, null, null, null, Cre_KnoxGuardEnum.UploadInformation, DateTime.Now, kgBaseResultApiVM.Successful);
                    _unitOfWork.Commit();

                    if (kgBaseResultApiVM.Successful)
                    {
                        isInProgress = false;
                    }
                    else
                    {
                        numberOfAttempts++;
                        await Task.Delay(2000);
                    }
                }
            }
            catch (Exception ex) 
            {
                kgBaseResultApiVM.Message = string.Format("|{0}", ex.Message);
            }

            return kgBaseResultApiVM.httpResponseMessage;
        }

        public async Task<HttpResponseMessage> GetPinWithPassKey(string imei, string passKey, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = null;

            try
            {
                kgConfigurationVM = GetKgConfiguration();
                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(kgConfigurationVM);
                kgBaseResultApiVM = GetPinWithKeyPassKey(imei,passKey, kgConfigurationVM);
            }
            catch (Exception ex)
            {
                if (kgBaseResultApiVM == null)
                {
                    kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now, DateTime.Now);
                }
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message, ex.StackTrace);
            }

            AddLogAndTransaction(kgLogRequest, kgBaseResultApiVM?.RequestJsonApi, kgBaseResultApiVM.RequestDate, kgLogResponse, string.Format("{0}{1}", kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM?.Message), kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.UploadDevice, DateTime.Now, kgBaseResultApiVM.Successful);
            _unitOfWork.Commit();

            return kgBaseResultApiVM.httpResponseMessage;
        }

        public async Task<HttpResponseMessage> FileValidation(string imei, int? userId = 1)
        {
            Cre_KnoxGuardLog kgLogRequest = new Cre_KnoxGuardLog();
            Cre_KnoxGuardLog kgLogResponse = new Cre_KnoxGuardLog();
            Cre_KnoxGuardTransacciones kgTransaccion = new Cre_KnoxGuardTransacciones();

            KgConfigurationVM kgConfigurationVM;
            KgBaseResultApiVM kgBaseResultApiVM = new KgBaseResultApiVM(DateTime.Now, DateTime.Now); ;

            bool fileExists = false;
            string sep = "|";
            string logFile = string.Empty;

            try
            {
                kgConfigurationVM = GetKgConfiguration();

                logFile += "KeysJson: [" + kgConfigurationVM?.PathKeysJson + "]" + sep;


                fileExists = System.IO.File.Exists(kgConfigurationVM?.PathKeysJson);
                logFile += "File.Exists: " + fileExists + sep;

                string folder = System.IO.Path.GetDirectoryName(kgConfigurationVM?.PathKeysJson);
                bool folderExists = System.IO.Directory.Exists(folder);
                logFile += "Folder: [" + folder + "] Exists: " + folderExists + sep;

                if (fileExists)
                {
                    try
                    {
                        using (var stream = System.IO.File.OpenRead(kgConfigurationVM?.PathKeysJson))
                        {
                            logFile += "File opened OK" + sep;
                        }
                    }
                    catch (Exception exOpen)
                    {
                        logFile += "File open error: " + exOpen.Message + sep;
                    }
                }

                kgConfigurationVM.ApiSignedAccessToken = GetKCSToken(kgConfigurationVM);
            }
            catch (Exception ex)
            {
                kgBaseResultApiVM.Message = string.Format("|{0}|{1}", ex.Message, ex.StackTrace);
            }

            AddLogAndTransaction(kgLogRequest, string.Format("{0}{1}", kgBaseResultApiVM?.RequestJsonApi, logFile), kgBaseResultApiVM.RequestDate, kgLogResponse, string.Format("{0}{1}", kgBaseResultApiVM?.ResponseJsonApi, kgBaseResultApiVM?.Message), kgBaseResultApiVM.ResponseDate
                                , kgTransaccion, imei, null, null, null, Cre_KnoxGuardEnum.UploadDevice, DateTime.Now, kgBaseResultApiVM.Successful);
            _unitOfWork.Commit();

            kgBaseResultApiVM.httpResponseMessage = Request.CreateResponse(HttpStatusCode.OK);
            return kgBaseResultApiVM.httpResponseMessage;
        }


        #endregion

        #region Privates

        #region ApiCalls

        private KgBaseResultApiVM ExecuteUploadDevicesApi(string imei, KgConfigurationVM kgConfigurationVM)
        {
            string urlEndpoint = string.Empty,
                   apiToken = string.Empty,
                   uploadId = string.Empty,
                   message = string.Empty;
            bool isSuccesful = false;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            KnoxGuard knoxGuard;
            KgUploadDevicesRequestApiVM kgUploadDevicesRequestApiVM;
            KgBaseResultApiVM kgBaseResultApiVM = new KgBaseResultApiVM();
            kgBaseResultApiVM.RequestDate = DateTime.Now;

            try
            {
                apiToken = kgConfigurationVM.ApiSignedAccessToken;
                kgUploadDevicesRequestApiVM = MapToUploadDevicesRequest(imei, kgConfigurationVM.ApiParamUploadDevicesAutoAccept);
                knoxGuard = new KnoxGuard(apiToken, kgConfigurationVM.ApiBaseUrlKCSKnoxGuard, kgConfigurationVM.ApiUrlUploadDevices);
                kgBaseResultApiVM.RequestJsonApi = JsonConvert.SerializeObject(kgUploadDevicesRequestApiVM);

                var response = knoxGuard.UploadDevices(kgUploadDevicesRequestApiVM);
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = response.Content;

                if (response.StatusCode >= (HttpStatusCode)500)
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.InternalServerError;
                    uploadId = string.Empty;
                }
                else if (response.StatusCode == HttpStatusCode.OK)
                {
                    var resultUploadDevices = JsonConvert.DeserializeObject<KgUploadDevicesResponseApiVM>(response.Content);
                    var kgUploadStatus = ConvertKgUploadStatus(resultUploadDevices.uploadStatus);
                    if (resultUploadDevices.validDeviceCount >= 1 && (kgUploadStatus == KgUploadStatus.Progress || kgUploadStatus == KgUploadStatus.Complete))
                    {
                        isSuccesful = true;
                        httpStatusCode = HttpStatusCode.OK;
                        uploadId = resultUploadDevices.uploadID;
                    }
                }
                else
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.BadRequest;
                    uploadId = string.Empty;
                }
            }
            catch (Exception ex)
            {
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = string.Format("{0}: {1}|{2}|{3}|{4}", Resource.Error, kgBaseResultApiVM.ResponseJsonApi, ex.Source, ex.StackTrace, ex.Message);
                message = MensajeErrorUploadDevices;
                isSuccesful = false;
                httpStatusCode = HttpStatusCode.BadRequest;
            }


            kgBaseResultApiVM.Message = message;
            kgBaseResultApiVM.Successful = isSuccesful;
            kgBaseResultApiVM.ResponseStatusCode = httpStatusCode;
            kgBaseResultApiVM.httpResponseMessage = Request.CreateResponse(httpStatusCode, new { UploadId = uploadId, Message = message });

            return kgBaseResultApiVM;
        }

        private KgBaseResultApiVM ExecuteUploadInformationApi(string uploadId, KgConfigurationVM kgConfigurationVM)
        {
            string urlEndpoint = string.Empty,
                   apiToken = string.Empty,
                   message = string.Empty;
            bool isSuccesful = false;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            KnoxGuard knoxGuard;
            KgBaseResultApiVM kgBaseResultApiVM = new KgBaseResultApiVM();
            kgBaseResultApiVM.RequestDate = DateTime.Now;

            try
            {
                apiToken = kgConfigurationVM.ApiSignedAccessToken;
                knoxGuard = new KnoxGuard(apiToken, kgConfigurationVM.ApiBaseUrlKCSKnoxGuard, kgConfigurationVM.ApiUrlUploadInformation);
                kgBaseResultApiVM.RequestJsonApi = $"{nameof(uploadId)}:{uploadId}";

                var response = knoxGuard.UploadInformation(uploadId);
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = response.Content;

                if (response.StatusCode >= (HttpStatusCode)500)
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.InternalServerError;
                    uploadId = string.Empty;
                }

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    var resultUploadInformation = JsonConvert.DeserializeObject<KgUploadInformationResponseApiVM>(response.Content);
                    var kgResultStatus = ConvertKgResultStatus(resultUploadInformation.status);
                    var device = resultUploadInformation?.devices?.FirstOrDefault();

                    if (kgResultStatus == KgResultStatus.SUCCESS || kgResultStatus == KgResultStatus.FAIL)
                    {
                        isSuccesful = true;
                        httpStatusCode = kgResultStatus == KgResultStatus.SUCCESS ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
                    }
                    else
                    {
                        message = string.Empty;
                        isSuccesful = false;
                        httpStatusCode = HttpStatusCode.BadRequest;
                    }
                }
                else if(response.StatusCode == HttpStatusCode.BadRequest)
                {
                    isSuccesful = true;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
            }
            catch (Exception ex)
            {
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = string.Format("{0}: {1}|{2}|{3}|{4}", Resource.Error, kgBaseResultApiVM.ResponseJsonApi, ex.Source, ex.StackTrace, ex.Message);
                message = MensajeError;
                isSuccesful = false;
                httpStatusCode = HttpStatusCode.BadRequest;
            }


            kgBaseResultApiVM.Message = message;
            kgBaseResultApiVM.Successful = isSuccesful;
            kgBaseResultApiVM.ResponseStatusCode = httpStatusCode;
            kgBaseResultApiVM.httpResponseMessage = Request.CreateResponse(httpStatusCode, new { Message = message });

            return kgBaseResultApiVM;
        }

        private KgBaseResultApiVM ExecuteSendMessageToDeviceApi(string imei, string content, string phoneNumber, KgConfigurationVM kgConfigurationVM)
        {
            string urlEndpoint = string.Empty,
                   apiToken = string.Empty,
                   message = string.Empty;
            bool isSuccesful = false;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            KnoxGuard knoxGuard;
            KgSendMessageRequestApiVM kgMessageRequestApiVM;
            KgBaseResultApiVM kgBaseResultApiVM = new KgBaseResultApiVM();
            kgBaseResultApiVM.RequestDate = DateTime.Now;

            try
            {
                apiToken = kgConfigurationVM.ApiSignedAccessToken;
                kgMessageRequestApiVM = MapToSendMessageRequest(imei, content, phoneNumber, kgConfigurationVM.ApiParamSendMessageToDeviceFullScreen);
                kgBaseResultApiVM.RequestJsonApi = JsonConvert.SerializeObject(kgMessageRequestApiVM);
                knoxGuard = new KnoxGuard(apiToken, kgConfigurationVM.ApiBaseUrlKCSKnoxGuard, kgConfigurationVM.ApiUrlSendMessageToDevice);

                var response = knoxGuard.SendMessageToDevice(kgMessageRequestApiVM);
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = response.Content;

                if (response.StatusCode >= (HttpStatusCode)500)
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.InternalServerError;
                }
                else if (response.StatusCode == HttpStatusCode.OK)
                {
                    isSuccesful = true;
                    httpStatusCode = HttpStatusCode.OK;
                }
                else
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
            }
            catch (Exception ex)
            {
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = string.Format("{0}: {1}|{2}|{3}|{4}", Resource.Error, kgBaseResultApiVM.ResponseJsonApi, ex.Source, ex.StackTrace, ex.Message);
                message = MensajeError;
                isSuccesful = false;
                httpStatusCode = HttpStatusCode.BadRequest;
            }


            kgBaseResultApiVM.Message = message;
            kgBaseResultApiVM.Successful = isSuccesful;
            kgBaseResultApiVM.ResponseStatusCode = httpStatusCode;
            kgBaseResultApiVM.httpResponseMessage = Request.CreateResponse(httpStatusCode, new { Message = message });

            return kgBaseResultApiVM;
        }

        private KgBaseResultApiVM ExecuteCompleteManagementApi(string imei, KgConfigurationVM kgConfigurationVM)
        {
            string urlEndpoint = string.Empty,
                   apiToken = string.Empty,
                   message = string.Empty;
            bool isSuccesful = false;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            KnoxGuard knoxGuard;
            KgCompleteManagementRequestApiVM kgCompleteManagementRequestApiVM;
            KgBaseResultApiVM kgBaseResultApiVM = new KgBaseResultApiVM();
            kgBaseResultApiVM.RequestDate = DateTime.Now;

            try
            {
                apiToken = kgConfigurationVM.ApiSignedAccessToken;
                kgCompleteManagementRequestApiVM = MapToCompleteManagementRequest(imei);
                knoxGuard = new KnoxGuard(apiToken, kgConfigurationVM.ApiBaseUrlKCSKnoxGuard, kgConfigurationVM.ApiUrlCompleteDeviceManagement);
                kgBaseResultApiVM.RequestJsonApi = JsonConvert.SerializeObject(kgCompleteManagementRequestApiVM);

                var response = knoxGuard.CompleteDeviceManagement(kgCompleteManagementRequestApiVM);
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = response.Content;

                if (response.StatusCode >= (HttpStatusCode)500)
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.InternalServerError;
                }
                else if (response.StatusCode == HttpStatusCode.OK)
                {
                    isSuccesful = true;
                    httpStatusCode = HttpStatusCode.OK;
                }
                else
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
            }
            catch (Exception ex)
            {
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = string.Format("{0}: {1}|{2}|{3}|{4}", Resource.Error, kgBaseResultApiVM.ResponseJsonApi, ex.Source, ex.StackTrace, ex.Message);
                message = MensajeError;
                isSuccesful = false;
                httpStatusCode = HttpStatusCode.BadRequest;
            }


            kgBaseResultApiVM.Message = message;
            kgBaseResultApiVM.Successful = isSuccesful;
            kgBaseResultApiVM.ResponseStatusCode = httpStatusCode;
            kgBaseResultApiVM.httpResponseMessage = Request.CreateResponse(httpStatusCode, new { Message = message });

            return kgBaseResultApiVM;
        }

        private KgBaseResultApiVM ExecuteSendRelockTimeStampApi(string imei, DateTime nextLockDate, KgConfigurationVM kgConfigurationVM)
        {
            string urlEndpoint = string.Empty,
                   apiToken = string.Empty,
                   message = string.Empty;
            bool isSuccesful = false;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            KnoxGuard knoxGuard;
            KgRelockTimestampRequestApiVM kgRelockDeviceRequestApiVM;
            KgBaseResultApiVM kgBaseResultApiVM = new KgBaseResultApiVM();
            kgBaseResultApiVM.RequestDate = DateTime.Now;

            try
            {
                apiToken = kgConfigurationVM.ApiSignedAccessToken;
                kgRelockDeviceRequestApiVM = MapToRelockTimestampRequest(imei, nextLockDate);
                knoxGuard = new KnoxGuard(apiToken, kgConfigurationVM.ApiBaseUrlKCSKnoxGuard, kgConfigurationVM.ApiUrlSendOrUpdateRelockTimeStamp);
                kgBaseResultApiVM.RequestJsonApi = JsonConvert.SerializeObject(kgRelockDeviceRequestApiVM);

                var response = knoxGuard.Relock(kgRelockDeviceRequestApiVM);
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = response.Content;

                if (response.StatusCode >= (HttpStatusCode)500)
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.InternalServerError;
                }
                else if (response.StatusCode == HttpStatusCode.OK)
                {
                    isSuccesful = true;
                    httpStatusCode = HttpStatusCode.OK;
                }
                else
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
            }
            catch (Exception ex)
            {
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = string.Format("{0}: {1}|{2}|{3}|{4}", Resource.Error, kgBaseResultApiVM.ResponseJsonApi, ex.Source, ex.StackTrace, ex.Message);
                message = MensajeError;
                isSuccesful = false;
                httpStatusCode = HttpStatusCode.BadRequest;
            }


            kgBaseResultApiVM.Message = message;
            kgBaseResultApiVM.Successful = isSuccesful;
            kgBaseResultApiVM.ResponseStatusCode = httpStatusCode;
            kgBaseResultApiVM.httpResponseMessage = Request.CreateResponse(httpStatusCode, new { Message = message });

            return kgBaseResultApiVM;
        }

        private KgBaseResultApiVM ExecuteDeviceInfoApi(string imei, KgConfigurationVM kgConfigurationVM)
        {
            string urlEndpoint = string.Empty,
                   apiToken = string.Empty,
                   message = string.Empty;
            bool isSuccesful = false;

            KnoxGuard knoxGuard;
            KgDeviceInfoRequestApiVM kgDeviceInfoRequestApiVM;
            KgBaseResultApiVM kgBaseResultApiVM = new KgBaseResultApiVM();
            kgBaseResultApiVM.RequestDate = DateTime.Now;

            try
            {

                apiToken = kgConfigurationVM.ApiSignedAccessToken;
                kgDeviceInfoRequestApiVM = MapToDeviceInfoRequest(imei);
                knoxGuard = new KnoxGuard(apiToken, kgConfigurationVM.ApiBaseUrlKCSKnoxGuard, kgConfigurationVM.ApiUrlGetDeviceInfo);
                kgBaseResultApiVM.RequestJsonApi = JsonConvert.SerializeObject(kgDeviceInfoRequestApiVM);

                var response = knoxGuard.DeviceInfo(kgDeviceInfoRequestApiVM);
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = response.Content;

                if (response.StatusCode >= (HttpStatusCode)500)
                {
                    isSuccesful = false;
                    kgBaseResultApiVM.ResponseStatusCode = HttpStatusCode.InternalServerError;
                }
                else if (response.StatusCode == HttpStatusCode.OK)
                {
                    isSuccesful = true;
                    kgBaseResultApiVM.ResponseStatusCode = HttpStatusCode.OK;
                }
                else
                {
                    isSuccesful = false;
                    kgBaseResultApiVM.ResponseStatusCode = HttpStatusCode.BadRequest;
                }
                
            }
            catch (Exception ex)
            {
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = string.Format("{0}: {1}|{2}|{3}|{4}", Resource.Error, kgBaseResultApiVM.ResponseJsonApi, ex.Source, ex.StackTrace, ex.Message);
                message = MensajeError;
                isSuccesful = false;
                kgBaseResultApiVM.ResponseStatusCode = HttpStatusCode.BadRequest;
            }

            kgBaseResultApiVM.Message = message;
            kgBaseResultApiVM.Successful = isSuccesful;

            return kgBaseResultApiVM;
        }

        private KgBaseResultApiVM GetPinWithKeyPassKey(string imei, string passkey, KgConfigurationVM kgConfigurationVM)
        {
            string urlEndpoint = string.Empty,
                   apiToken = string.Empty,
                   message = string.Empty;
            bool isSuccesful = false;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            KnoxGuard knoxGuard;
            KgGetPinWithPassKeyRequestApiVM kgGetPinWithPassKeyRequest;
            KgBaseResultApiVM kgBaseResultApiVM = new KgBaseResultApiVM();
            kgBaseResultApiVM.RequestDate = DateTime.Now;

            try
            {

                apiToken = kgConfigurationVM.ApiSignedAccessToken;
                kgGetPinWithPassKeyRequest = MapToGetPinWithPassKeyRequest(imei, passkey);
                kgBaseResultApiVM.RequestJsonApi = JsonConvert.SerializeObject(kgGetPinWithPassKeyRequest);
                knoxGuard = new KnoxGuard(apiToken, kgConfigurationVM.ApiBaseUrlKCSKnoxGuard, kgConfigurationVM.ApiUrlGetPinWithPassKey);

                var response = knoxGuard.GetPinWithPassKey(kgGetPinWithPassKeyRequest);
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = response.Content;

                if (response.StatusCode >= (HttpStatusCode)500)
                {
                    isSuccesful = true;
                    httpStatusCode = HttpStatusCode.InternalServerError;
                }
                else if (response.StatusCode == HttpStatusCode.OK)
                {
                    isSuccesful = true;
                    httpStatusCode = HttpStatusCode.OK;
                }
                else
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
            }
            catch (Exception ex)
            {
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = string.Format("{0}: {1}|{2}|{3}|{4}", Resource.Error, kgBaseResultApiVM.ResponseJsonApi, ex.Source, ex.StackTrace, ex.Message);
                message = MensajeError;
                isSuccesful = false;
                httpStatusCode = HttpStatusCode.BadRequest;
            }


            kgBaseResultApiVM.Message = message;
            kgBaseResultApiVM.Successful = isSuccesful;
            kgBaseResultApiVM.ResponseStatusCode = httpStatusCode;
            kgBaseResultApiVM.httpResponseMessage = Request.CreateResponse(httpStatusCode, new { Message = message });

            return kgBaseResultApiVM;
        }

        private KgBaseResultApiVM GetPinPassKey(string imei, KgConfigurationVM kgConfigurationVM)
        {
            string urlEndpoint = string.Empty,
                   apiToken = string.Empty,
                   message = string.Empty;
            bool isSuccesful = false;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            KnoxGuard knoxGuard;
            KgGetPinRequestApiVM kgGetPinRequest;
            KgBaseResultApiVM kgBaseResultApiVM = new KgBaseResultApiVM();
            kgBaseResultApiVM.RequestDate = DateTime.Now;

            try
            {

                apiToken = kgConfigurationVM.ApiSignedAccessToken;
                kgGetPinRequest = MapToGetPinRequest(imei);
                kgBaseResultApiVM.RequestJsonApi = JsonConvert.SerializeObject(kgGetPinRequest);
                knoxGuard = new KnoxGuard(apiToken, kgConfigurationVM.ApiBaseUrlKCSKnoxGuard, kgConfigurationVM.ApiUrlGetPinWithPassKey);

                var response = knoxGuard.GetPinWithoutPassKey(kgGetPinRequest);
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = response.Content;

                if (response.StatusCode >= (HttpStatusCode)500)
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.InternalServerError;
                }
                else if (response.StatusCode == HttpStatusCode.OK)
                {
                    isSuccesful = true;
                    httpStatusCode = HttpStatusCode.OK;
                }
                else
                {
                    isSuccesful = false;
                    httpStatusCode = HttpStatusCode.BadRequest;
                }
            }
            catch (Exception ex)
            {
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = string.Format("{0}: {1}|{2}|{3}|{4}", Resource.Error,kgBaseResultApiVM.ResponseJsonApi, ex.Source, ex.StackTrace, ex.Message);
                message = MensajeError;
                isSuccesful = false;
                httpStatusCode = HttpStatusCode.BadRequest;
            }


            kgBaseResultApiVM.Message = message;
            kgBaseResultApiVM.Successful = isSuccesful;
            kgBaseResultApiVM.ResponseStatusCode = httpStatusCode;
            kgBaseResultApiVM.httpResponseMessage = Request.CreateResponse(httpStatusCode, new { Message = message });

            return kgBaseResultApiVM;
        }

        #endregion

        #region MapToVM
        public KgUploadDevicesRequestApiVM MapToUploadDevicesRequest(string imei, bool autoAccept)
        {
            KgUploadDevicesRequestApiVM kgUploadDevicesRequestApiVM = new KgUploadDevicesRequestApiVM();

            kgUploadDevicesRequestApiVM.deviceList.Add(new KgUploadDevicesDeviceListRequestApiVM() { deviceUid = imei });
            kgUploadDevicesRequestApiVM.autoAccept = autoAccept;

            return kgUploadDevicesRequestApiVM;
        }

        public KgSendMessageRequestApiVM MapToSendMessageRequest(string imei, string content, string phoneNumber, bool fullScreen)
        {
            KgSendMessageRequestApiVM kgMessageRequestApiVM = new KgSendMessageRequestApiVM();

            string message = (content.Length > 500) ? content.Substring(0, 500) : content;

            kgMessageRequestApiVM.deviceUid = imei;
            kgMessageRequestApiVM.message = message;
            kgMessageRequestApiVM.enableFullscreen = fullScreen;

            return kgMessageRequestApiVM;
        }

        public KgCompleteManagementRequestApiVM MapToCompleteManagementRequest(string imei)
        {
            KgCompleteManagementRequestApiVM kgManagementRequestApiVM = new KgCompleteManagementRequestApiVM();

            kgManagementRequestApiVM.deviceUid = imei;

            return kgManagementRequestApiVM;
        }

        public KgDeviceInfoRequestApiVM MapToDeviceInfoRequest(string imei)
        {
            KgDeviceInfoRequestApiVM kgDeviceInfoRequestApiVM = new KgDeviceInfoRequestApiVM();

            kgDeviceInfoRequestApiVM.pageNum = 0;
            kgDeviceInfoRequestApiVM.pageSize = 1;
            kgDeviceInfoRequestApiVM.search = imei;

            return kgDeviceInfoRequestApiVM;
        }

        public KgRelockTimestampRequestApiVM MapToRelockTimestampRequest(string imei, DateTime nextLockDate)
        {
            KgRelockTimestampRequestApiVM kgRelockDeviceRequestApiVM = new KgRelockTimestampRequestApiVM();

            kgRelockDeviceRequestApiVM.deviceUid = imei;
            kgRelockDeviceRequestApiVM.actions.Add(new KgRelockActionRequestApiVM
            {
                action = KgRelockActions.@lock.ToString(),
                message = "Bloqueo",
                timestamp = new DateTimeOffset(nextLockDate.ToUniversalTime()).ToUnixTimeMilliseconds()
            });
            kgRelockDeviceRequestApiVM.actions.Add(new KgRelockActionRequestApiVM
            {
                action = KgRelockActions.unLock.ToString(),
                timestamp = 0
            });

            return kgRelockDeviceRequestApiVM;
        }

        public KgGetPinWithPassKeyRequestApiVM MapToGetPinWithPassKeyRequest(string imei, string passkey)
        {
            KgGetPinWithPassKeyRequestApiVM kgGetPinWithPassKeyRequestApiVM = new KgGetPinWithPassKeyRequestApiVM();

            kgGetPinWithPassKeyRequestApiVM.deviceUid = imei;
            kgGetPinWithPassKeyRequestApiVM.challenge = passkey;

            return kgGetPinWithPassKeyRequestApiVM;
        }

        public KgGetPinRequestApiVM MapToGetPinRequest(string imei)
        {
            KgGetPinRequestApiVM kgGetPinRequestApiVM = new KgGetPinRequestApiVM();

            kgGetPinRequestApiVM.deviceUid = imei;

            return kgGetPinRequestApiVM;
        }


        public KgConfigurationVM MapToConfiguration(List<Cre_KnoxGuardConfig> lstConfigs)
        {
            KgConfigurationVM kgConfigurationVM = new KgConfigurationVM();

            kgConfigurationVM.ApiBaseUrlKCSKnoxGuard = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiBaseUrlKCSKnoxGuard").Valor;
            kgConfigurationVM.ApiBaseUrlKCSAuthentication = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiBaseUrlKCSAuthentication").Valor;
            kgConfigurationVM.PathKeysJson = lstConfigs.FirstOrDefault(x => x.Nombre == "PathKeysJson").Valor;
            kgConfigurationVM.EncodedPublicKey = lstConfigs.FirstOrDefault(x => x.Nombre == "EncodedPublicKey").Valor;
            kgConfigurationVM.ApiClientIdentifier = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiClientIdentifier").Valor;
            kgConfigurationVM.ApiSignedAccessTokenValidity = Convert.ToInt32(lstConfigs.FirstOrDefault(x => x.Nombre == "ApiSignedAccessTokenValidity").Valor);
            kgConfigurationVM.ApiClientIdentifierTokenExpiry = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiClientIdentifierTokenExpiry").Valor;
            kgConfigurationVM.ApiSignedAccessToken = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiSignedAccessToken").Valor;

            kgConfigurationVM.ApiUrlAccessToken = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiUrlAccessToken").Valor;
            kgConfigurationVM.ApiUrlUploadDevices = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiUrlUploadDevices").Valor;
            kgConfigurationVM.ApiUrlUploadInformation = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiUrlUploadInformation").Valor;
            kgConfigurationVM.ApiUrlCompleteDeviceManagement = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiUrlCompleteDeviceManagement").Valor;
            kgConfigurationVM.ApiUrlSendOrUpdateRelockTimeStamp = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiUrlSendOrUpdateRelockTimeStamp").Valor;
            kgConfigurationVM.ApiUrlGetDeviceInfo = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiUrlGetDeviceInfo").Valor;
            kgConfigurationVM.ApiUrlSendMessageToDevice = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiUrlSendMessageToDevice").Valor;
            kgConfigurationVM.ApiUrlGetPinWithPassKey = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiUrlGetPinWithPassKey").Valor;
            kgConfigurationVM.ApiUrlGetPinWithoutPassKey = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiUrlGetPinWithoutPassKey").Valor;

            kgConfigurationVM.ApiParamUploadDevicesAutoAccept = Convert.ToBoolean(lstConfigs.FirstOrDefault(x => x.Nombre == "ApiParamUploadDevicesAutoAccept").Valor);
            kgConfigurationVM.ApiParamSendMessageToDeviceFullScreen = Convert.ToBoolean(lstConfigs.FirstOrDefault(x => x.Nombre == "ApiParamSendMessageToDeviceFullScreen").Valor);

            return kgConfigurationVM;
        }

        public KCSAccessTokenResquestApiVM MapToAccessToken(string encodedBase64PublicKey,string clientIdentifierJWT, int validityInMinutes)
        {
            KCSAccessTokenResquestApiVM kCSAccessTokenResquestApi = new KCSAccessTokenResquestApiVM();

            kCSAccessTokenResquestApi.base64EncodedStringPublicKey = encodedBase64PublicKey;
            kCSAccessTokenResquestApi.clientIdentifierJwt = clientIdentifierJWT;
            kCSAccessTokenResquestApi.validityForAccessTokenInMinutes = validityInMinutes;

            return kCSAccessTokenResquestApi;
        }

        #endregion

        #region Authentication

        public string GetKCSToken(KgConfigurationVM kgConfigurationVM)
        {
            string KCSToken = string.Empty;
            Cre_KnoxGuardLog cre_KnoxGuardLog = new Cre_KnoxGuardLog();
            
            var result = GetSignedAccessToken(kgConfigurationVM);

            if (!string.IsNullOrEmpty(result.ResponseApiJsonToken))
            {
                cre_KnoxGuardLog.AddKnoxGuardLog(string.Format("Response Token: {0}|Error: {1}", result.ResponseApiJsonToken, result.ErrorMessage), DateTime.Now, 1);
                _CreKnoxGuardLogRepository.Add(cre_KnoxGuardLog);
                _unitOfWork.Commit();
            }

            if (!result.SaveSignedAccessToken)
            {
                return result.SignedAccessToken;
            }
            
            Cre_KnoxGuardConfig kgConfigSignedAccessToken = _CreKnoxGuardConfigRepository.GetSingle(x => x.Nombre == "ApiSignedAccessToken");
            Cre_KnoxGuardConfig kgConfigTokenExpiry = _CreKnoxGuardConfigRepository.GetSingle(x => x.Nombre == "ApiClientIdentifierTokenExpiry");
            
            kgConfigSignedAccessToken.Valor = result.SignedAccessToken;
            kgConfigTokenExpiry.Valor = result.ClientIdentifierTokenExpiry;
                
            _unitOfWork.Commit();

            return result.SignedAccessToken;
        }

        public string GetKCSToken(ERPContext _context,KgConfigurationVM kgConfigurationVM)
        {
            string KCSToken = string.Empty;
            Cre_KnoxGuardLog cre_KnoxGuardLog = new Cre_KnoxGuardLog();

            var result = GetSignedAccessToken(kgConfigurationVM);

            if (!string.IsNullOrEmpty(result.ResponseApiJsonToken))
            {
                cre_KnoxGuardLog.AddKnoxGuardLog(string.Format("Response Token: {0}|Error: {1}", result.ResponseApiJsonToken,result.ErrorMessage), DateTime.Now, 1);
                _context.Cre_KnoxGuardLog.Add(cre_KnoxGuardLog);
                _context.SaveChanges();
            }

            if (!result.SaveSignedAccessToken)
            {
                return result.SignedAccessToken;
            }

            Cre_KnoxGuardConfig kgConfigSignedAccessToken = _context.Cre_KnoxGuardConfig.FirstOrDefault(x => x.Nombre == "ApiSignedAccessToken");
            Cre_KnoxGuardConfig kgConfigTokenExpiry = _context.Cre_KnoxGuardConfig.FirstOrDefault(x => x.Nombre == "ApiClientIdentifierTokenExpiry");

            kgConfigSignedAccessToken.Valor = result.SignedAccessToken;
            kgConfigTokenExpiry.Valor = result.ClientIdentifierTokenExpiry;

            _context.SaveChanges();

            return result.SignedAccessToken;
        }

        public string SignClientIdentifier(string pathKeysJson,string clientIdentifier)
        {
            var signedClientId = KnoxTokenUtility.generateSignedClientIdentifierJWT(pathKeysJson, clientIdentifier);
            return signedClientId;
        }

        public string SignAccessApiToken(string pathKeysJson, string accessToken)
        {
            var signedAccessToken = KnoxTokenUtility.generateSignedAccessTokenJWT(pathKeysJson, accessToken);
            return signedAccessToken;
        }

        public KCSBaseResultVM GetSignedAccessToken(KgConfigurationVM kgConfigurationVM)
        {
            KCSBaseResultVM kCSBaseResultVM = new KCSBaseResultVM();

            bool isTokenExpiredOrMissing = string.IsNullOrWhiteSpace(kgConfigurationVM.ApiSignedAccessToken) || string.IsNullOrWhiteSpace(kgConfigurationVM.ApiClientIdentifierTokenExpiry)
                || DateTime.ParseExact(kgConfigurationVM.ApiClientIdentifierTokenExpiry, "o", CultureInfo.InvariantCulture) < DateTime.Now;

            if (!isTokenExpiredOrMissing)
            {
                kCSBaseResultVM.SaveSignedAccessToken = false;
                kCSBaseResultVM.SignedAccessToken = kgConfigurationVM.ApiSignedAccessToken;
                kCSBaseResultVM.ClientIdentifierTokenExpiry = kgConfigurationVM.ApiClientIdentifierTokenExpiry;
                return kCSBaseResultVM;
            }
            
            string signedClientIdentfier = SignClientIdentifier(kgConfigurationVM.PathKeysJson, kgConfigurationVM.ApiClientIdentifier);
            
            var baseResultToken = ExeceuteAccessTokenApi(signedClientIdentfier, kgConfigurationVM);
            
            kCSBaseResultVM.ResponseApiJsonToken = baseResultToken.ResponseJsonApi;
            kCSBaseResultVM.ErrorMessage = baseResultToken.Message;

            if (baseResultToken.ResponseStatusCode != HttpStatusCode.OK || string.IsNullOrWhiteSpace(baseResultToken.ResponseJsonApi))
            {
                kCSBaseResultVM.SaveSignedAccessToken = false;
                kCSBaseResultVM.SignedAccessToken = kgConfigurationVM.ApiSignedAccessToken;
                kCSBaseResultVM.ClientIdentifierTokenExpiry = kgConfigurationVM.ApiClientIdentifierTokenExpiry;
                return kCSBaseResultVM;
            }

            var responseAccessToken = JsonConvert.DeserializeObject<KCSAccessTokenResponseApiVM>(baseResultToken.ResponseJsonApi);

            string signedIdentfiExpiryDate = DateTime.Now.AddMinutes(25).ToString("o");
            string signedAccessToken = SignAccessApiToken(kgConfigurationVM.PathKeysJson, responseAccessToken.accessToken);

            kCSBaseResultVM.SaveSignedAccessToken = true;
            kCSBaseResultVM.SignedAccessToken = signedAccessToken;
            kCSBaseResultVM.ClientIdentifierTokenExpiry = signedIdentfiExpiryDate;

            return kCSBaseResultVM;
        }

        public KgBaseResultApiVM ExeceuteAccessTokenApi(string signedClientIdentifierJWT,KgConfigurationVM kgConfigurationVM)
        {
            string urlEndpoint = string.Empty,
                apiToken = string.Empty,
                message = string.Empty;
            bool isSuccesful = false;

            HttpStatusCode httpStatusCode = HttpStatusCode.BadRequest;

            KnoxGuard knoxGuard;
            KCSAccessTokenResquestApiVM kCSAccessTokenResquestApi;
            KgBaseResultApiVM kgBaseResultApiVM = new KgBaseResultApiVM();
            kgBaseResultApiVM.RequestDate = DateTime.Now;

            try
            {
                knoxGuard = new KnoxGuard(null, kgConfigurationVM.ApiBaseUrlKCSAuthentication, kgConfigurationVM.ApiUrlAccessToken);
                kCSAccessTokenResquestApi = MapToAccessToken(kgConfigurationVM.EncodedPublicKey, signedClientIdentifierJWT, kgConfigurationVM.ApiSignedAccessTokenValidity);
                var response = knoxGuard.SendAccessToken(kCSAccessTokenResquestApi);
                kgBaseResultApiVM.ResponseDate = DateTime.Now;
                kgBaseResultApiVM.ResponseJsonApi = response.Content;

                if (response.StatusCode >= (HttpStatusCode)500)
                {
                    isSuccesful = true;
                    httpStatusCode = HttpStatusCode.InternalServerError;
                }

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    httpStatusCode = HttpStatusCode.OK;
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                isSuccesful = false;
                httpStatusCode = HttpStatusCode.BadRequest;
            }

            kgBaseResultApiVM.ResponseStatusCode = httpStatusCode;
            kgBaseResultApiVM.Message = message;
            kgBaseResultApiVM.Successful = isSuccesful;
            return kgBaseResultApiVM;
        }

        #endregion

        #region Configuration

        public KgConfigurationVM GetKgConfiguration()
        {
            var listConfigurations = _CreKnoxGuardConfigRepository.All.AsNoTracking().ToList();
            return MapToConfiguration(listConfigurations);
        }

        public KgConfigurationVM GetKgConfiguration(ERPContext _context)
        {
            var listConfigurations = _context.Cre_KnoxGuardConfig.AsNoTracking().ToList();
            return MapToConfiguration(listConfigurations);
        }

        #endregion

        #region LogsAndTransaction

        public void AddLogAndTransaction(Cre_KnoxGuardLog cre_KnoxGuardLogRequest, string requestJson,DateTime requestDate,
                                         Cre_KnoxGuardLog cre_KnoxGuardLogResponse, string responseJson, DateTime responsetDate,
                                         Cre_KnoxGuardTransacciones cre_KnoxGuardTransacciones, string referencia1, string referencia2, string referencia3, string referencia4,
                                         Cre_KnoxGuardEnum tipo,DateTime transactionDate,bool success, int? userId = 1)
        {
            if (cre_KnoxGuardLogRequest != null)
            {
                cre_KnoxGuardLogRequest.AddKnoxGuardLog(string.Format("{0}:{1}",RequestLog,requestJson), requestDate, userId.Value);
                _CreKnoxGuardLogRepository.Add(cre_KnoxGuardLogRequest);
            }
            if (cre_KnoxGuardLogResponse != null)
            {
                cre_KnoxGuardLogResponse.AddKnoxGuardLog(string.Format("{0}:{1}", ResponseLog, responseJson), responsetDate, userId.Value);
                _CreKnoxGuardLogRepository.Add(cre_KnoxGuardLogResponse);
            }
            if (cre_KnoxGuardTransacciones != null)
            {
                cre_KnoxGuardTransacciones.AddKnoxGuardTransaccion(referencia1, referencia2,referencia3,referencia4, userId.Value,(int)tipo, success, transactionDate);
                _CrekgTransaccionesRepository.Add(cre_KnoxGuardTransacciones);
            }
        }

        public void AddLogAndTransaction(ERPContext _context,Cre_KnoxGuardLog cre_KnoxGuardLogRequest, string requestJson, DateTime requestDate,
                                         Cre_KnoxGuardLog cre_KnoxGuardLogResponse, string responseJson, DateTime responsetDate,
                                         Cre_KnoxGuardTransacciones cre_KnoxGuardTransacciones, string referencia1, string referencia2, string referencia3, string referencia4,
                                         Cre_KnoxGuardEnum tipo, DateTime transactionDate, bool success, int? userId = 1)
        {
            if (cre_KnoxGuardLogRequest != null)
            {
                cre_KnoxGuardLogRequest.AddKnoxGuardLog(string.Format("{0}:{1}", RequestLog, requestJson), requestDate, userId.Value);
                _context.Cre_KnoxGuardLog.Add(cre_KnoxGuardLogRequest);
            }
            if (cre_KnoxGuardLogResponse != null)
            {
                cre_KnoxGuardLogResponse.AddKnoxGuardLog(string.Format("{0}:{1}", ResponseLog, responseJson), responsetDate, userId.Value);
                _context.Cre_KnoxGuardLog.Add(cre_KnoxGuardLogResponse);
            }
            if (cre_KnoxGuardTransacciones != null)
            {
                cre_KnoxGuardTransacciones.AddKnoxGuardTransaccion(referencia1, referencia2, referencia3, referencia4, userId.Value, (int)tipo, success, transactionDate);
                _context.Cre_KnoxGuardTransacciones.Add(cre_KnoxGuardTransacciones);
            }
        }

        #endregion

        #region ConvertEnum

        private KgDeviceState ConvertKgDeviceState(string value)
        {
            return Enum.TryParse<KgDeviceState>(value, ignoreCase: true, out var result)
                ? result
                : KgDeviceState.Unknown;
        }

        private KgUploadStatus ConvertKgUploadStatus(string value)
        {
            return Enum.TryParse<KgUploadStatus>(value, ignoreCase: true, out var result)
                ? result
                : KgUploadStatus.Unknown;
        }

        private KgResultStatus ConvertKgResultStatus(string value)
        {
            return Enum.TryParse<KgResultStatus>(value, ignoreCase: true, out var result)
                ? result
                : KgResultStatus.Unknown;
        }

        #endregion

        #endregion
    }

    #region Class
    public class KgConfigurationVM
    {
        public string ApiBaseUrlKCSKnoxGuard { get; set; }
        public string ApiBaseUrlKCSAuthentication { get; set; }
        public string PathKeysJson { get; set; }
        public string EncodedPublicKey { get; set; }
        public string ApiClientIdentifier { get; set; }
        public string ApiClientIdentifierTokenExpiry { get; set; }
        public int ApiSignedAccessTokenValidity { get; set; }
        public string ApiSignedAccessToken { get; set; }
        public string ApiUrlAccessToken { get; set; }
        public string ApiUrlUploadDevices { get; set; }
        public string ApiUrlUploadInformation { get; set; }
        public string ApiUrlCompleteDeviceManagement { get; set; }
        public string ApiUrlSendOrUpdateRelockTimeStamp { get; set; }
        public string ApiUrlGetDeviceInfo { get; set; }
        public string ApiUrlSendMessageToDevice { get; set; }
        public string ApiUrlGetPinWithPassKey { get; set; }
        public string ApiUrlGetPinWithoutPassKey { get; set; }
        public bool ApiParamUploadDevicesAutoAccept { get; set; }
        public bool ApiParamSendMessageToDeviceFullScreen { get; set; }
    }
    #endregion
}
