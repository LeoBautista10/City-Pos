using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Creditos;
using ITNS.ERP.Services.Credit.Helpers.DataCultr;
using ITNS.ERP.Services.Credit.ViewModels.DataCultr;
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
    public interface IDataCultrService
    {
        // Realiza el auto lock del dispositivo en Api de DataCultr, el parametro lockDate debe de ser mayor a la fecha de hoy
        Task<HttpResponseMessage> OnlineLock(string imei, DateTime lockDate, int? UserId = 1);
        Task<HttpResponseMessage> OnlineLock(ERPContext _context, string imei, DateTime lockDate, int? UserId = 1);

        // Desbloquea el dispositivo en Api de DataCultr, el parametro lockDate debe de ser mayor a la fecha de hoy
        Task<HttpResponseMessage> OnlineUnLock(string imei, DateTime? lockDate, int? UserId = 1);
        Task<HttpResponseMessage> OnlineUnLock(ERPContext _context, string imei, DateTime? lockDate, int? UserId = 1);

        // Libera el dispositivo de la plataforma de DataCultr. 
        Task<HttpResponseMessage> Unenroll(string imei, int? UserId = 1);
        Task<HttpResponseMessage> Unenroll(ERPContext _context, string imei, int? UserId = 1);

        //Realiza la busqueda del dispositivo en Api de Reporting de DataCultr
        Task<HttpResponseMessage> Search(string imei, int? UserId = 1);
        Task<HttpResponseMessage> SearchForEnroll(string imei, int? UserId = 1);
        Task<HttpResponseMessage> GetQRCode();
        Task<HttpResponseMessage> SearchForAutoLock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> EnableFirstAutoLock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> DeviceInfo(string imei, int? UserId = 1);
        Task<HttpResponseMessage> Message(string imei, string content, int? UserId = 1);
        Task<HttpResponseMessage> Message(ERPContext _context,string imei, string content, int? UserId = 1);

    }

    public class DataCultrService : ApiController, IDataCultrService
    {


        private readonly string TokenUrl = "/api/token/";
        private const string HeadersCsvLock = "IMEI,DueDate,Time";
        private const string HeadersCsvStaticNotification = "IMEI,TriggerID,Notification_Code";
        private const string MensajeError = "No se ha podido encontrar informacion de este IMEI";
        private const string RequestLog = "Request: ";

        private readonly IEntityBaseRepository<Cre_DataCultrConfig> _DataCultrConfig;
        private readonly IEntityBaseRepository<Cre_DataCultrLog> _DataCultrLog;
        private readonly IEntityBaseRepository<Cre_DataCultrTransacciones> _DataCultrTransacciones;
        protected readonly IUnitOfWork _unitOfWork;

        public DataCultrService(
            IEntityBaseRepository<Cre_DataCultrConfig> DataCultrConfig
            , IEntityBaseRepository<Cre_DataCultrLog> DataCultrLog
            , IEntityBaseRepository<Cre_DataCultrTransacciones> DataCultrTransacciones
            , IUnitOfWork unitOfWork)
        {
            _DataCultrConfig = DataCultrConfig;
            _DataCultrLog = DataCultrLog;
            _DataCultrTransacciones = DataCultrTransacciones;
            _unitOfWork = unitOfWork;
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }

        #region Actions
        public async Task<HttpResponseMessage> GetQRCode()
        {
            var qrCode = _DataCultrConfig.GetSingle(e => e.Nombre == "QRCityCell").Valor;
            return Request.CreateResponse(HttpStatusCode.OK, new { QRCode = qrCode });
        }

        public async Task<HttpResponseMessage> OnlineLock(string imei, DateTime lockDate, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();

            try
            {

                configDataCultr = ConfiguracionDataCultr();
                string token = GetToken(configDataCultr.ApiBaseUrl, configDataCultr.ApiUserName, configDataCultr.ApiPassword);
                dataCultr = new DataCultr(token, configDataCultr.ApiBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrLockVM dataCultrLockVM = ProcessingAutoLock(imei, lockDate);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrLockVM), UserId.Value);
                _DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.Lock(Encoding.ASCII.GetBytes(dataCultrLockVM.CsvFile), dataCultrLockVM.FileName, dataCultrLockVM.TransactionId);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                    creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.AutoLockActivate, false);

                    _DataCultrLog.Add(creDataCultrLog);
                    _DataCultrTransacciones.Add(creDataCultrTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.AutoLockActivate, true);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.AutoLockActivate, false);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> OnlineLock(ERPContext _context, string imei, DateTime lockDate, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();

            try
            {

                configDataCultr = ConfiguracionDataCultr(_context);
                string token = GetToken(_context,configDataCultr.ApiBaseUrl, configDataCultr.ApiUserName, configDataCultr.ApiPassword);
                dataCultr = new DataCultr(token, configDataCultr.ApiBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrLockVM dataCultrLockVM = ProcessingAutoLock(imei, lockDate);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrLockVM), UserId.Value);
                _context.Cre_DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.Lock(Encoding.ASCII.GetBytes(dataCultrLockVM.CsvFile), dataCultrLockVM.FileName, dataCultrLockVM.TransactionId);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                    creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.AutoLockActivate, false);

                    _context.Cre_DataCultrLog.Add(creDataCultrLog);
                    _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.AutoLockActivate, true);

                _context.Cre_DataCultrLog.Add(creDataCultrLog);
                _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.AutoLockActivate, false);

                _context.Cre_DataCultrLog.Add(creDataCultrLog);
                _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> OnlineUnLock(string imei, DateTime? nextLockDate, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();

            try
            {

                configDataCultr = ConfiguracionDataCultr();
                string token = GetToken(configDataCultr.ApiBaseUrl, configDataCultr.ApiUserName, configDataCultr.ApiPassword);
                dataCultr = new DataCultr(token, configDataCultr.ApiBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrUnlockVM dataCultrUnlockVM = ProcessingUnLockVM(imei, nextLockDate);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrUnlockVM), UserId.Value);
                _DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.Unlock(dataCultrUnlockVM);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                    creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, 2, false);

                    _DataCultrLog.Add(creDataCultrLog);
                    _DataCultrTransacciones.Add(creDataCultrTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, 2, true);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, 2, false);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> OnlineUnLock(ERPContext _context, string imei, DateTime? nextLockDate, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();

            try
            {

                configDataCultr = ConfiguracionDataCultr(_context);
                string token = GetToken(_context,configDataCultr.ApiBaseUrl, configDataCultr.ApiUserName, configDataCultr.ApiPassword);
                dataCultr = new DataCultr(token, configDataCultr.ApiBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrUnlockVM dataCultrUnlockVM = ProcessingUnLockVM(imei, nextLockDate);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrUnlockVM), UserId.Value);
                _context.Cre_DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.Unlock(dataCultrUnlockVM);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                    creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.ApplyUnlock, false);

                    _context.Cre_DataCultrLog.Add(creDataCultrLog);
                    _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.ApplyUnlock, true);

                _context.Cre_DataCultrLog.Add(creDataCultrLog);
                _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.ApplyUnlock, false);

                _context.Cre_DataCultrLog.Add(creDataCultrLog);
                _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Search(string imei, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();
            bool hasRegistrationDate = false;

            try
            {

                configDataCultr = ConfiguracionDataCultr();
                dataCultr = new DataCultr(null, configDataCultr.ApiReportingBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrSearchVM dataCultrSearchVM = ProcessingSearchVM(imei);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrSearchVM), UserId.Value);
                _DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.SearchRegistration(dataCultrSearchVM);
                DataCultrResponseSearchVM dataCultrResponseSearchVM = JsonConvert.DeserializeObject<DataCultrResponseSearchVM>(response.Content);

                DataCultrHit deviceSearch = dataCultrResponseSearchVM.hits.FirstOrDefault();
                hasRegistrationDate = deviceSearch?.REGISTRATION_DATE != null;

                if (response.StatusCode != HttpStatusCode.OK || !hasRegistrationDate)
                {
                    creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                    creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.SearchRegistration, false);

                    _DataCultrLog.Add(creDataCultrLog);
                    _DataCultrTransacciones.Add(creDataCultrTransacciones);
                    _unitOfWork.Commit();

                    response.StatusCode = !hasRegistrationDate ? HttpStatusCode.NotFound : response.StatusCode;

                    return Request.CreateResponse(statusCode: response.StatusCode, new { Message = MensajeError });
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.SearchRegistration, false);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    EnrollTime = deviceSearch.REGISTRATION_DATE.Value,
                    LastOffline = DateTime.MinValue, //device.lastOffline, La api no regresa fecha de la ultima vez que el dispositivo esta activo
                    LastOnline = DateTime.MinValue
                });

            }
            catch (Exception ex)
            {
                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.SearchRegistration, false);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> SearchForEnroll(string imei, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();
            MultiCandadoSearchEnrollStatus multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
            bool hasRegistrationDate = false;
            string errorMessage = string.Empty;


            try
            {

                configDataCultr = ConfiguracionDataCultr();
                dataCultr = new DataCultr(null, configDataCultr.ApiReportingBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrSearchVM dataCultrSearchVM = ProcessingSearchVM(imei);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrSearchVM), UserId.Value);
                _DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.SearchRegistration(dataCultrSearchVM);

                if ((int)response.StatusCode >= 500)
                {
                    multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
                    errorMessage = "DataCultr: " + Resource.FailConnectServer;
                }
                else
                {
                    DataCultrResponseSearchVM dataCultrResponseSearchVM = JsonConvert.DeserializeObject<DataCultrResponseSearchVM>(response.Content);
                    hasRegistrationDate = dataCultrResponseSearchVM.hits.FirstOrDefault()?.REGISTRATION_DATE != null;

                    if (hasRegistrationDate && response.StatusCode == HttpStatusCode.OK)
                    {
                        multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Enrolled;
                    }
                    else
                    {
                        if (dataCultrResponseSearchVM.hits.Count >= 1)
                        {
                            multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Registered;
                        }
                        else if (!hasRegistrationDate)
                        {
                            multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Enroll;
                        }
                        else
                        {
                            multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
                        }
                    }
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, $"Enroll Status: {multiCandadoSearchEnrollStatus}", UserId.Value, (int)Cre_DataCultrEnum.SearchRegistration, false);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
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
                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, $"Enroll Status: {multiCandadoSearchEnrollStatus}", UserId.Value, (int)Cre_DataCultrEnum.SearchRegistration, false);
                multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    DeviceStatus = multiCandadoSearchEnrollStatus,
                    Message = MensajeError
                });
            }
        }

        public async Task<HttpResponseMessage> Unenroll(string imei, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();

            try
            {

                configDataCultr = ConfiguracionDataCultr();
                string token = GetToken(configDataCultr.ApiBaseUrl, configDataCultr.ApiUserName, configDataCultr.ApiPassword);
                dataCultr = new DataCultr(token, configDataCultr.ApiBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrReleaseVM dataCultrReleaseVM = ProcessingReleaseVM(imei);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrReleaseVM), UserId.Value);
                _DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.Release(dataCultrReleaseVM);


                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                    creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.Release, false);

                    _DataCultrLog.Add(creDataCultrLog);
                    _DataCultrTransacciones.Add(creDataCultrTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.Release, true);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.Release, false);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Unenroll(ERPContext _context, string imei, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();

            try
            {

                configDataCultr = ConfiguracionDataCultr(_context);
                string token = GetToken(_context, configDataCultr.ApiBaseUrl, configDataCultr.ApiUserName, configDataCultr.ApiPassword);
                dataCultr = new DataCultr(token, configDataCultr.ApiBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrReleaseVM dataCultrReleaseVM = ProcessingReleaseVM(imei);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrReleaseVM), UserId.Value);
                _context.Cre_DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.Release(dataCultrReleaseVM);


                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                    creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.Release, false);

                    _context.Cre_DataCultrLog.Add(creDataCultrLogRequest);
                    _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.Release, true);

                _context.Cre_DataCultrLog.Add(creDataCultrLogRequest);
                _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.Release, false);

                _context.Cre_DataCultrLog.Add(creDataCultrLogRequest);
                _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> SearchForAutoLock(string imei, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();

            try
            {

                configDataCultr = ConfiguracionDataCultr();
                string token = GetToken(configDataCultr.ApiBaseUrl, configDataCultr.ApiUserName, configDataCultr.ApiPassword);
                dataCultr = new DataCultr(token, configDataCultr.ApiReportingBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrSearchAutoLock dataCultrSearchAutoLock = ProcessingSearchAutoLockVM(imei, configDataCultr.ApiClient);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrSearchAutoLock), UserId.Value);
                _DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.SearchForAutoLock(dataCultrSearchAutoLock);
                DataCultrResponseSearchAutoLock dataCultrResponseSearchAutoLock = JsonConvert.DeserializeObject<DataCultrResponseSearchAutoLock>(response.Content);


                if (response.StatusCode != HttpStatusCode.OK || dataCultrResponseSearchAutoLock.total_counts <= 0)
                {
                    creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                    creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.SearchAutoLock, false);

                    _DataCultrLog.Add(creDataCultrLog);
                    _DataCultrTransacciones.Add(creDataCultrTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.NotFound, new { Message = MensajeError });
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.SearchAutoLock, true);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.SearchAutoLock, false);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> EnableFirstAutoLock(string imei, int? UserId = 1)
        {
            /*Se envia unlock sin fecha y hora*/
            await OnlineUnLock(imei, null, UserId);

            /*Se envia el primer AutoLock con un dia posterior*/
            await OnlineLock(imei, DateTime.Now.AddDays(1), UserId);

            return Request.CreateResponse(HttpStatusCode.OK);
        }

        public async Task<HttpResponseMessage> DeviceInfo(string imei, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();
            bool hasRegistrationDate = false;
            DateTime? lastOnline = null;

            try
            {

                configDataCultr = ConfiguracionDataCultr();
                dataCultr = new DataCultr(null, configDataCultr.ApiReportingBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrGetLastOnlineVM dataCultrGetLastOnlineVM = ProcessingDeviceInfoVM(configDataCultr.ApiClient,"all");
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrGetLastOnlineVM), UserId.Value);
                _DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.GetLastOnline(dataCultrGetLastOnlineVM);
                DataCultrResponseGetLastOnlineVM dataCultrResponseGetLastOnlineVM = JsonConvert.DeserializeObject<DataCultrResponseGetLastOnlineVM>(response.Content);

                DataCultrResponseHitGetLastOnlineVM dataCultrResponseHit = dataCultrResponseGetLastOnlineVM.hits.FirstOrDefault(x=>x.imei1 == imei);
                lastOnline = dataCultrResponseHit != null ? GetLastOnlineDate(dataCultrResponseHit.last_seen) : null;

                creDataCultrLog.AddDataCultrLog(JsonConvert.SerializeObject(dataCultrResponseHit?? new DataCultrResponseHitGetLastOnlineVM()), UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.GetLastOnline, true);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    LastOnline = lastOnline
                });

            }
            catch (Exception ex)
            {
                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.SearchRegistration, false);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Message(string imei, string content, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();

            try
            {

                configDataCultr = ConfiguracionDataCultr();
                string token = GetToken(configDataCultr.ApiBaseUrl, configDataCultr.ApiUserName, configDataCultr.ApiPassword);
                dataCultr = new DataCultr(token, configDataCultr.ApiBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrLockVM dataCultrMessage = ProcessingMessage(imei, content, configDataCultr.MessageNotificationCode);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrMessage), UserId.Value);
                _DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.BulkNotification(Encoding.ASCII.GetBytes(dataCultrMessage.CsvFile), dataCultrMessage.FileName, dataCultrMessage.TransactionId);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                    creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.ApplyBulkNotification, false);

                    _DataCultrLog.Add(creDataCultrLog);
                    _DataCultrTransacciones.Add(creDataCultrTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.ApplyBulkNotification, true);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.ApplyBulkNotification, false);

                _DataCultrLog.Add(creDataCultrLog);
                _DataCultrTransacciones.Add(creDataCultrTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Message(ERPContext _context, string imei, string content, int? UserId = 1)
        {
            DataCultr dataCultr;
            DataCultrConfiguration configDataCultr;
            string request = $"{nameof(imei)} : {imei}";
            Cre_DataCultrLog creDataCultrLog = new Cre_DataCultrLog();
            Cre_DataCultrLog creDataCultrLogRequest = new Cre_DataCultrLog();
            Cre_DataCultrTransacciones creDataCultrTransacciones = new Cre_DataCultrTransacciones();

            try
            {

                configDataCultr = ConfiguracionDataCultr(_context);
                string token = GetToken(_context, configDataCultr.ApiBaseUrl, configDataCultr.ApiUserName, configDataCultr.ApiPassword);
                dataCultr = new DataCultr(token, configDataCultr.ApiBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey);

                DataCultrLockVM dataCultrMessage = ProcessingMessage(imei, content, configDataCultr.MessageNotificationCode);
                creDataCultrLogRequest.AddDataCultrLog(RequestLog + JsonConvert.SerializeObject(dataCultrMessage), UserId.Value);
                _context.Cre_DataCultrLog.Add(creDataCultrLogRequest);

                var response = dataCultr.BulkNotification(Encoding.ASCII.GetBytes(dataCultrMessage.CsvFile), dataCultrMessage.FileName, dataCultrMessage.TransactionId);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                    creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.ApplyBulkNotification, false);

                    _context.Cre_DataCultrLog.Add(creDataCultrLog);
                    _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrLog.AddDataCultrLog(response.Content, UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.ApplyBulkNotification, true);

                _context.Cre_DataCultrLog.Add(creDataCultrLog);
                _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrLog.AddDataCultrLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTransacciones.AddDataCultrTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrEnum.ApplyBulkNotification, false);

                _context.Cre_DataCultrLog.Add(creDataCultrLog);
                _context.Cre_DataCultrTransacciones.Add(creDataCultrTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }


        #endregion

        #region privates

        private DataCultrResponseToken GetTokenLogin(string apiBase, string userName, string password)
        {
            var client = new RestClient(apiBase + TokenUrl);
            var request = new RestRequest(Method.POST);

            DataCultrRequestToken dataCultrRequest = new DataCultrRequestToken();
            dataCultrRequest.username = userName;
            dataCultrRequest.password = password;

            var jsonBody = JsonConvert.SerializeObject(dataCultrRequest);
            request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

            var response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var responseToken = JsonConvert.DeserializeObject<DataCultrResponseToken>(response.Content);
                responseToken.TokenExipre = DateTime.Now.AddMinutes(20).ToString("o");
                return responseToken;
            }
            else
            {
                throw new HttpRequestException($"Error al obtener el token: {response.StatusCode} - {response.ErrorMessage}");
            }
        }

        private string GetToken(string apiBase, string userName, string password)
        {
            Cre_DataCultrConfig token = _DataCultrConfig.GetSingle(x => x.Nombre == "ApiToken");
            Cre_DataCultrConfig tokenExpireTime = _DataCultrConfig.GetSingle(x => x.Nombre == "ApiTokenExpireDate");

            if (string.IsNullOrWhiteSpace(token.Valor) || string.IsNullOrWhiteSpace(tokenExpireTime.Valor) || DateTime.ParseExact(tokenExpireTime.Valor, "o", CultureInfo.InvariantCulture) < DateTime.Now)
            {
                DataCultrResponseToken dataCultrResponseToken = GetTokenLogin(apiBase, userName, password);

                token.Valor = dataCultrResponseToken.Access;
                tokenExpireTime.Valor = dataCultrResponseToken.TokenExipre;

                _unitOfWork.Commit();
            }

            return token.Valor;
        }

        private string GetToken(ERPContext _context, string apiBase, string userName, string password)
        {
            Cre_DataCultrConfig token = _context.Cre_DataCultrConfig.FirstOrDefault(x => x.Nombre == "ApiToken");
            Cre_DataCultrConfig tokenExpireTime = _context.Cre_DataCultrConfig.FirstOrDefault(x => x.Nombre == "ApiTokenExpireDate");

            if (string.IsNullOrWhiteSpace(token.Valor) || string.IsNullOrWhiteSpace(tokenExpireTime.Valor) || DateTime.ParseExact(tokenExpireTime.Valor, "o", CultureInfo.InvariantCulture) < DateTime.Now)
            {
                DataCultrResponseToken dataCultrResponseToken = GetTokenLogin(apiBase, userName, password);

                token.Valor = dataCultrResponseToken.Access;
                tokenExpireTime.Valor = dataCultrResponseToken.TokenExipre;

                _context.SaveChanges();
            }

            return token.Valor;
        }

        private DataCultrConfiguration ConfiguracionDataCultr()
        {
            DataCultrConfiguration dataCultrConfig = new DataCultrConfiguration();

            dataCultrConfig.ApiBaseUrl = _DataCultrConfig.GetSingle(x => x.Nombre == "ApiBaseUrl").Valor;
            dataCultrConfig.ApiReportingBaseUrl = _DataCultrConfig.GetSingle(x => x.Nombre == "ApiReportingBaseUrl").Valor;
            dataCultrConfig.ApiKey = _DataCultrConfig.GetSingle(x => x.Nombre == "ReportingApiKey").Valor;
            dataCultrConfig.ApiUserName = _DataCultrConfig.GetSingle(x => x.Nombre == "ApiUserName").Valor;
            dataCultrConfig.ApiPassword = _DataCultrConfig.GetSingle(x => x.Nombre == "ApiUserPassword").Valor;
            dataCultrConfig.ApiClient = _DataCultrConfig.GetSingle(x => x.Nombre == "ApiClient").Valor;


            return dataCultrConfig;
        }

        private DataCultrConfiguration ConfiguracionDataCultr(ERPContext _context)
        {
            DataCultrConfiguration dataCultrConfig = new DataCultrConfiguration();

            dataCultrConfig.ApiBaseUrl = _context.Cre_DataCultrConfig.FirstOrDefault(x => x.Nombre == "ApiBaseUrl").Valor;
            dataCultrConfig.ApiReportingBaseUrl = _context.Cre_DataCultrConfig.FirstOrDefault(x => x.Nombre == "ApiReportingBaseUrl").Valor;
            dataCultrConfig.ApiKey = _context.Cre_DataCultrConfig.FirstOrDefault(x => x.Nombre == "ReportingApiKey").Valor;
            dataCultrConfig.ApiUserName = _context.Cre_DataCultrConfig.FirstOrDefault(x => x.Nombre == "ApiUserName").Valor;
            dataCultrConfig.ApiPassword = _context.Cre_DataCultrConfig.FirstOrDefault(x => x.Nombre == "ApiUserPassword").Valor;
            dataCultrConfig.ApiClient = _context.Cre_DataCultrConfig.FirstOrDefault(x => x.Nombre == "ApiClient").Valor;


            return dataCultrConfig;
        }

        private DataCultrLockVM ProcessingAutoLock(string IMEI, DateTime lockDate)
        {
            DataCultrLockVM dataCultrLockVM = new DataCultrLockVM();
            StringBuilder csvFile = new StringBuilder();
            DateTime lockDateUTC = lockDate.ToUniversalTime();
            string triggerID = GenerateTriggerId();

            csvFile.AppendLine(HeadersCsvLock);
            csvFile.Append($"{IMEI},{lockDateUTC.ToString("dd/MM/yyyy")},{lockDateUTC.ToString("HH:mm")}");

            dataCultrLockVM.CsvFile = csvFile.ToString();
            dataCultrLockVM.FileName = $"DC_LOCK_{DateTime.Now.ToString("yyyyMMddHHmmss")}_REQ.csv";
            dataCultrLockVM.TransactionId = Guid.NewGuid().ToString();

            return dataCultrLockVM;
        }

        private DataCultrUnlockVM ProcessingUnLockVM(string IMEI, DateTime? lockDate)
        {
            DataCultrUnlockVM dataCultrUnlockVM = new DataCultrUnlockVM();
            
            dataCultrUnlockVM.imei1 = IMEI;
            dataCultrUnlockVM.TriggerID = GenerateTriggerId();
            if (lockDate.HasValue)
            {
                DateTime lockDateUTC = lockDate.Value.ToUniversalTime();
                dataCultrUnlockVM.due_date = lockDateUTC.ToString("dd/MM/yyyy");
                dataCultrUnlockVM.due_time = lockDateUTC.ToString("HH:mm");
            }
            else
            {
                dataCultrUnlockVM.due_date = "";
                dataCultrUnlockVM.due_time = "";
            }


            return dataCultrUnlockVM;
        }

        private DataCultrReleaseVM ProcessingReleaseVM(string IMEI)
        {
            DataCultrReleaseVM dataCultrReleaseVM = new DataCultrReleaseVM();
            dataCultrReleaseVM.imei = IMEI;

            return dataCultrReleaseVM;
        }

        private DataCultrSearchVM ProcessingSearchVM(string IMEI)
        {
            DataCultrSearchVM dataCultrSearchVM = new DataCultrSearchVM();
            dataCultrSearchVM.imei = IMEI;

            return dataCultrSearchVM;
        }

        private DataCultrSearchAutoLock ProcessingSearchAutoLockVM(string IMEI, string actor)
        {
            DataCultrSearchAutoLock dataCultrSearchAutoLock = new DataCultrSearchAutoLock();
            dataCultrSearchAutoLock.imei = IMEI;
            dataCultrSearchAutoLock.actor = actor;
            return dataCultrSearchAutoLock;
        }

        private DataCultrGetLastOnlineVM ProcessingDeviceInfoVM(string apiClient,string seen)
        {
            DataCultrGetLastOnlineVM dataCultrGetLastOnlineVM = new DataCultrGetLastOnlineVM();
            dataCultrGetLastOnlineVM.actor = apiClient;
            dataCultrGetLastOnlineVM.seen = seen;

            return dataCultrGetLastOnlineVM;
        }

        private DateTime? GetLastOnlineDate(string seen)
        {
            DateTime? lastSeen = null;

            if (string.IsNullOrEmpty(seen))
            {

            }
            else if (seen.ToLower().Contains("hour"))
            {
                double hours = double.Parse(seen.Split(' ')[0]);
                lastSeen = DateTime.Now.AddHours(-hours);
            }
            else if (seen.ToLower().Contains("day"))
            {
                double days = double.Parse(seen.Split(' ')[0]);
                lastSeen = DateTime.Now.AddDays(-days);
            }

            return lastSeen;
        }

        public string GenerateTriggerId()
        {
            return Guid.NewGuid().ToString("n");
        }

        private DataCultrLockVM ProcessingMessage(string IMEI, string content, string notificationCode)
        {
            DataCultrLockVM dataCultrFileVM = new DataCultrLockVM();
            StringBuilder csvFile = new StringBuilder();
            string triggerId = GenerateTriggerId();

            csvFile.AppendLine(HeadersCsvStaticNotification);
            csvFile.Append($"{IMEI},{triggerId},{notificationCode}");

            dataCultrFileVM.TransactionId = GenerateTriggerId();
            dataCultrFileVM.FileName = $"DC_MSG_{DateTime.Now.ToString("yyyyMMddHHmmss")}_REQ.csv";
            dataCultrFileVM.CsvFile = csvFile.ToString();

            return dataCultrFileVM;
        }

        #endregion
    }

    #region class

    public class DataCultrConfiguration
    {
        public string ApiKey { get; set; }
        public string ApiBaseUrl { get; set; }
        public string ApiReportingBaseUrl { get; set; }
        public string ApiUserName { get; set; }
        public string ApiPassword { get; set; }
        public string ApiClient { get; set; }
        public string ApiToken { get; set; }
        public string ApiTokenExpireDate { get; set; }
        public string MessageNotificationCode { get; set; }
    }

    public class DataCultrRequestToken
    {
        public string username { get; set; }
        public string password { get; set; }
    }

    public class DataCultrResponseToken
    {
        public string Refresh { get; set; }
        public string Access { get; set; }
        public string TokenExipre { get; set; }
    }
    #endregion

}
