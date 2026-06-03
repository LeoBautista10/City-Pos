using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Creditos;
using ITNS.ERP.Services.Credit.ViewModels.DataCultr;
using ITNS.ERP.Services.Credit.Helpers.DataCultr;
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
    public interface IDataCultrTabletService
    {
        // Realiza el lock del dispositivo en Api de DataCultr Tablets WiFi
        Task<HttpResponseMessage> Lock(string SerialNO, int? UserId = 1);
        Task<HttpResponseMessage> Lock(ERPContext _context, string imei, int? UserId = 1);

        // Desbloquea el dispositivo en Api de DataCultr Tablets WiFi
        Task<HttpResponseMessage> Unlock(string SerialNO, int? UserId = 1);
        Task<HttpResponseMessage> Unlock(ERPContext _context, string imei, int? UserId = 1);

        // Libera el dispositivo de la plataforma de DataCultr Tablets WiFi. 
        Task<HttpResponseMessage> Unenroll(string SerialNO, int? UserId = 1);
        Task<HttpResponseMessage> Unenroll(ERPContext _context, string imei, int? UserId = 1);

        //Realiza la busqueda del dispositivo en Api de Reporting de DataCultr Tablets WiFi
        Task<HttpResponseMessage> Search(string SerialNO, int? UserId = 1);
        Task<HttpResponseMessage> SearchForEnroll(string SerialNO, int? UserId = 1);
        Task<HttpResponseMessage> GetQRCode();
    }

    public class DataCultrTabletService : ApiController, IDataCultrTabletService
    {

        #region properties

        private readonly string TokenUrl = "/api/token/";
        private const string HeadersCsv = "SerialNO";
        private const string MensajeError = "No se ha podido encontrar informacion de este IMEI";
        private const string RequestLog = "Request: ";

        private readonly IEntityBaseRepository<Cre_DataCultrTabletConfig> _DataCultrTabletConfig;
        private readonly IEntityBaseRepository<Cre_DataCultrConfig> _DataCultrConfig;
        private readonly IEntityBaseRepository<Cre_DataCultrTabletLog> _DataCultrTabletLog;
        private readonly IEntityBaseRepository<Cre_DataCultrTabletTransacciones> _DataCultrTabletTransacciones;
        protected readonly IUnitOfWork _unitOfWork;

        #endregion

        #region constructor
        public DataCultrTabletService(
              IEntityBaseRepository<Cre_DataCultrTabletConfig> DataCultrTabletConfig
            , IEntityBaseRepository<Cre_DataCultrTabletLog> DataCultrTabletLog
            , IEntityBaseRepository<Cre_DataCultrTabletTransacciones> DataCultrTabletTransacciones
            , IEntityBaseRepository<Cre_DataCultrConfig> DataCultrConfig
            , IUnitOfWork unitOfWork)
        {
            _DataCultrTabletConfig = DataCultrTabletConfig;
            _DataCultrTabletLog = DataCultrTabletLog;
            _DataCultrTabletTransacciones = DataCultrTabletTransacciones;
            _DataCultrConfig = DataCultrConfig;
            _unitOfWork = unitOfWork;
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        #endregion

        #region Actions

        public Task<HttpResponseMessage> GetQRCode()
        {
            throw new NotImplementedException();
        }

        public async Task<HttpResponseMessage> Lock(string SerialNO, int? UserId = 1)
        {
            DataCultrTablet dataCultrTablet;
            DataCultrTabletConfiguration configDataCultrTablet;
            string request = $"{nameof(SerialNO)} : {SerialNO}";
            Cre_DataCultrTabletLog creDataCultrTabletLog = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletLog creDataCultrTabletLogRequest = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletTransacciones creDataCultrTabletTransacciones = new Cre_DataCultrTabletTransacciones();

            try
            {

                configDataCultrTablet = ConfiguracionDataCultr();
                string token = GetToken(configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiUserName, configDataCultrTablet.ApiPassword);
                dataCultrTablet = new DataCultrTablet(token, configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiClient, configDataCultrTablet.ApiKey, configDataCultrTablet.ApiIdDeviceType);

                DataCultrTabletRequestFile dataCultrTabletRequestFileVM = ProcessingRequestFile(SerialNO);
                creDataCultrTabletLogRequest.AddDataCultrTabletLog(RequestLog + JsonConvert.SerializeObject(dataCultrTabletRequestFileVM), UserId.Value);
                _DataCultrTabletLog.Add(creDataCultrTabletLogRequest);

                var response = dataCultrTablet.Lock(Encoding.ASCII.GetBytes(dataCultrTabletRequestFileVM.CsvFile), dataCultrTabletRequestFileVM.FileName, dataCultrTabletRequestFileVM.TransactionId);
                creDataCultrTabletLog.AddDataCultrTabletLog(response.Content, UserId.Value);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkLock, false);

                    _DataCultrTabletLog.Add(creDataCultrTabletLog);
                    _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkLock, true);

                _DataCultrTabletLog.Add(creDataCultrTabletLog);
                _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrTabletLog.AddDataCultrTabletLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkLock, false);

                _DataCultrTabletLog.Add(creDataCultrTabletLog);
                _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Lock(ERPContext _context, string SerialNO, int? UserId = 1)
        {
            DataCultrTablet dataCultrTablet;
            DataCultrTabletConfiguration configDataCultrTablet;
            string request = $"{nameof(SerialNO)} : {SerialNO}";
            Cre_DataCultrTabletLog creDataCultrTabletLog = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletLog creDataCultrTabletLogRequest = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletTransacciones creDataCultrTabletTransacciones = new Cre_DataCultrTabletTransacciones();

            try
            {

                configDataCultrTablet = ConfiguracionDataCultr(_context);
                string token = GetToken(_context, configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiUserName, configDataCultrTablet.ApiPassword);
                dataCultrTablet = new DataCultrTablet(token, configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiClient, configDataCultrTablet.ApiKey, configDataCultrTablet.ApiIdDeviceType);

                DataCultrTabletRequestFile dataCultrTabletRequestFileVM = ProcessingRequestFile(SerialNO);
                creDataCultrTabletLogRequest.AddDataCultrTabletLog(RequestLog + JsonConvert.SerializeObject(dataCultrTabletRequestFileVM), UserId.Value);
                _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLogRequest);

                var response = dataCultrTablet.Lock(Encoding.ASCII.GetBytes(dataCultrTabletRequestFileVM.CsvFile), dataCultrTabletRequestFileVM.FileName, dataCultrTabletRequestFileVM.TransactionId);
                creDataCultrTabletLog.AddDataCultrTabletLog(response.Content, UserId.Value);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkLock, false);

                    _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLog);
                    _context.Cre_DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkLock, true);

                _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLog);
                _context.Cre_DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrTabletLog.AddDataCultrTabletLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkLock, false);

                _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLog);
                _context.Cre_DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Search(string SerialNO, int? UserId = 1)
        {
            DataCultrTablet dataCultrTablet;
            DataCultrTabletConfiguration configDataCultrTablet;
            string request = $"{nameof(SerialNO)} : {SerialNO}";
            Cre_DataCultrTabletLog creDataCultrTabletLog = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletLog creDataCultrTabletLogRequest = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletTransacciones creDataCultrTabletTransacciones = new Cre_DataCultrTabletTransacciones();
            bool hasRegistrationDate = false;

            try
            {

                configDataCultrTablet = ConfiguracionDataCultr();
                dataCultrTablet = new DataCultrTablet(null, configDataCultrTablet.ApiReportingBaseUrl, configDataCultrTablet.ApiClient, configDataCultrTablet.ApiKey, configDataCultrTablet.ApiIdDeviceType);

                DataCultrTabletSearchVM dataCultrTabletSearchVM = ProcessingSearchVM(SerialNO);
                creDataCultrTabletLogRequest.AddDataCultrTabletLog(RequestLog + JsonConvert.SerializeObject(dataCultrTabletSearchVM), UserId.Value);
                _DataCultrTabletLog.Add(creDataCultrTabletLogRequest);

                var response = dataCultrTablet.SearchRegistration(dataCultrTabletSearchVM);
                creDataCultrTabletLog.AddDataCultrTabletLog(response.Content, UserId.Value);

                DataCultrTabletResponseSearchVM dataCultrTabletResponseSearchVM = JsonConvert.DeserializeObject<DataCultrTabletResponseSearchVM>(response.Content);

                DataCultrTabletHit deviceSearch = dataCultrTabletResponseSearchVM.hits.FirstOrDefault();
                hasRegistrationDate = deviceSearch?.REGISTRATION_DATE != null;

                if (response.StatusCode != HttpStatusCode.OK || !hasRegistrationDate)
                {
                    creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.SearchRegistration, false);

                    _DataCultrTabletLog.Add(creDataCultrTabletLog);
                    _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                    _unitOfWork.Commit();

                    response.StatusCode = !hasRegistrationDate ? HttpStatusCode.NotFound : response.StatusCode;

                    return Request.CreateResponse(statusCode: response.StatusCode, new { Message = MensajeError });
                }

                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.SearchRegistration, true);

                _DataCultrTabletLog.Add(creDataCultrTabletLog);
                _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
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
                creDataCultrTabletLog.AddDataCultrTabletLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.SearchRegistration, false);

                _DataCultrTabletLog.Add(creDataCultrTabletLog);
                _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> SearchForEnroll(string SerialNO, int? UserId = 1)
        {
            DataCultrTablet dataCultr;
            DataCultrTabletConfiguration configDataCultr;
            string request = $"{nameof(SerialNO)} : {SerialNO}";
            Cre_DataCultrTabletLog creDataCultrTabletLog = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletLog creDataCultrTabletLogRequest = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletTransacciones creDataCultrTabletTransacciones = new Cre_DataCultrTabletTransacciones();
            MultiCandadoSearchEnrollStatus multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
            bool hasRegistrationDate = false;


            try
            {

                configDataCultr = ConfiguracionDataCultr();
                dataCultr = new DataCultrTablet(null, configDataCultr.ApiReportingBaseUrl, configDataCultr.ApiClient, configDataCultr.ApiKey, configDataCultr.ApiIdDeviceType);

                DataCultrTabletSearchVM dataCultrTabletSearchVM = ProcessingSearchVM(SerialNO);
                creDataCultrTabletLogRequest.AddDataCultrTabletLog(RequestLog + JsonConvert.SerializeObject(dataCultrTabletSearchVM), UserId.Value);
                _DataCultrTabletLog.Add(creDataCultrTabletLogRequest);

                var response = dataCultr.SearchRegistration(dataCultrTabletSearchVM);
                DataCultrTabletResponseSearchVM dataCultrResponseSearchVM = JsonConvert.DeserializeObject<DataCultrTabletResponseSearchVM>(response.Content);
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


                creDataCultrTabletLog.AddDataCultrTabletLog(response.Content, UserId.Value);
                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, $"Enroll Status: {multiCandadoSearchEnrollStatus}", UserId.Value, (int)Cre_DataCultrTabletEnum.SearchRegistration, true);

                _DataCultrTabletLog.Add(creDataCultrTabletLog);
                _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK,
                        new
                        {
                            DeviceStatus = multiCandadoSearchEnrollStatus
                        });
            }
            catch (Exception ex)
            {
                creDataCultrTabletLog.AddDataCultrTabletLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, $"Enroll Status: {multiCandadoSearchEnrollStatus}", UserId.Value, (int)Cre_DataCultrTabletEnum.SearchRegistration, false);

                _DataCultrTabletLog.Add(creDataCultrTabletLog);
                _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Unenroll(string SerialNO, int? UserId = 1)
        {
            DataCultrTablet dataCultrTablet;
            DataCultrTabletConfiguration configDataCultrTablet;
            string request = $"{nameof(SerialNO)} : {SerialNO}";
            Cre_DataCultrTabletLog creDataCultrTabletLog = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletLog creDataCultrTabletLogRequest = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletTransacciones creDataCultrTabletTransacciones = new Cre_DataCultrTabletTransacciones();

            try
            {

                configDataCultrTablet = ConfiguracionDataCultr();
                string token = GetToken(configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiUserName, configDataCultrTablet.ApiPassword);
                dataCultrTablet = new DataCultrTablet(token, configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiClient, configDataCultrTablet.ApiKey, configDataCultrTablet.ApiIdDeviceType);

                DataCultrTabletRequestFile dataCultrTabletRequestFileVM = ProcessingRequestFile(SerialNO);
                creDataCultrTabletLogRequest.AddDataCultrTabletLog(RequestLog + JsonConvert.SerializeObject(dataCultrTabletRequestFileVM), UserId.Value);
                _DataCultrTabletLog.Add(creDataCultrTabletLogRequest);

                var response = dataCultrTablet.Release(Encoding.ASCII.GetBytes(dataCultrTabletRequestFileVM.CsvFile), dataCultrTabletRequestFileVM.FileName, dataCultrTabletRequestFileVM.TransactionId);
                creDataCultrTabletLog.AddDataCultrTabletLog(response.Content, UserId.Value);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkRelease, false);

                    _DataCultrTabletLog.Add(creDataCultrTabletLog);
                    _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkRelease, true);

                _DataCultrTabletLog.Add(creDataCultrTabletLog);
                _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrTabletLog.AddDataCultrTabletLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkRelease, false);

                _DataCultrTabletLog.Add(creDataCultrTabletLog);
                _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Unenroll(ERPContext _context, string SerialNO, int? UserId = 1)
        {
            DataCultrTablet dataCultrTablet;
            DataCultrTabletConfiguration configDataCultrTablet;
            string request = $"{nameof(SerialNO)} : {SerialNO}";
            Cre_DataCultrTabletLog creDataCultrTabletLog = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletLog creDataCultrLogTabletRequest = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletTransacciones creDataCultrTabletTransacciones = new Cre_DataCultrTabletTransacciones();

            try
            {

                configDataCultrTablet = ConfiguracionDataCultr(_context);
                string token = GetToken(_context,configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiUserName, configDataCultrTablet.ApiPassword);
                dataCultrTablet = new DataCultrTablet(token, configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiClient, configDataCultrTablet.ApiKey, configDataCultrTablet.ApiIdDeviceType);

                DataCultrTabletRequestFile dataCultrTabletRequestFileVM = ProcessingRequestFile(SerialNO);
                creDataCultrLogTabletRequest.AddDataCultrTabletLog(RequestLog + JsonConvert.SerializeObject(dataCultrTabletRequestFileVM), UserId.Value);
                _context.Cre_DataCultrTabletLog.Add(creDataCultrLogTabletRequest);

                var response = dataCultrTablet.Release(Encoding.ASCII.GetBytes(dataCultrTabletRequestFileVM.CsvFile), dataCultrTabletRequestFileVM.FileName, dataCultrTabletRequestFileVM.TransactionId);
                creDataCultrTabletLog.AddDataCultrTabletLog(response.Content, UserId.Value);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkRelease, false);

                    _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLog);
                    _context.Cre_DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkRelease, true);

                _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLog);
                _context.Cre_DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrTabletLog.AddDataCultrTabletLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkRelease, false);

                _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLog);
                _context.Cre_DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Unlock(string SerialNO, int? UserId = 1)
        {
            DataCultrTablet dataCultrTablet;
            DataCultrTabletConfiguration configDataCultrTablet;
            string request = $"{nameof(SerialNO)} : {SerialNO}";
            Cre_DataCultrTabletLog creDataCultrTabletLog = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletLog creDataCultrTabletLogRequest = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletTransacciones creDataCultrTabletTransacciones = new Cre_DataCultrTabletTransacciones();

            try
            {

                configDataCultrTablet = ConfiguracionDataCultr();
                string token = GetToken(configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiUserName, configDataCultrTablet.ApiPassword);
                dataCultrTablet = new DataCultrTablet(token, configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiClient, configDataCultrTablet.ApiKey, configDataCultrTablet.ApiIdDeviceType);

                DataCultrTabletRequestFile dataCultrTabletRequestFileVM = ProcessingRequestFile(SerialNO);
                creDataCultrTabletLogRequest.AddDataCultrTabletLog(RequestLog + JsonConvert.SerializeObject(dataCultrTabletRequestFileVM), UserId.Value);
                _DataCultrTabletLog.Add(creDataCultrTabletLogRequest);

                var response = dataCultrTablet.Unlock(Encoding.ASCII.GetBytes(dataCultrTabletRequestFileVM.CsvFile), dataCultrTabletRequestFileVM.FileName, dataCultrTabletRequestFileVM.TransactionId);
                creDataCultrTabletLog.AddDataCultrTabletLog(response.Content, UserId.Value);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkUnlock, false);

                    _DataCultrTabletLog.Add(creDataCultrTabletLog);
                    _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                    _unitOfWork.Commit();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkUnlock, true);

                _DataCultrTabletLog.Add(creDataCultrTabletLog);
                _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrTabletLog.AddDataCultrTabletLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkUnlock, false);

                _DataCultrTabletLog.Add(creDataCultrTabletLog);
                _DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _unitOfWork.Commit();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Unlock(ERPContext _context, string SerialNO, int? UserId = 1)
        {
            DataCultrTablet dataCultrTablet;
            DataCultrTabletConfiguration configDataCultrTablet;
            string request = $"{nameof(SerialNO)} : {SerialNO}";
            Cre_DataCultrTabletLog creDataCultrTabletLog = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletLog creDataCultrTabletLogRequest = new Cre_DataCultrTabletLog();
            Cre_DataCultrTabletTransacciones creDataCultrTabletTransacciones = new Cre_DataCultrTabletTransacciones();

            try
            {

                configDataCultrTablet = ConfiguracionDataCultr(_context);
                string token = GetToken(_context,configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiUserName, configDataCultrTablet.ApiPassword);
                dataCultrTablet = new DataCultrTablet(token, configDataCultrTablet.ApiBaseUrl, configDataCultrTablet.ApiClient, configDataCultrTablet.ApiKey, configDataCultrTablet.ApiIdDeviceType);

                DataCultrTabletRequestFile dataCultrTabletRequestFileVM = ProcessingRequestFile(SerialNO);
                creDataCultrTabletLogRequest.AddDataCultrTabletLog(RequestLog + JsonConvert.SerializeObject(dataCultrTabletRequestFileVM), UserId.Value);
                _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLogRequest);

                var response = dataCultrTablet.Unlock(Encoding.ASCII.GetBytes(dataCultrTabletRequestFileVM.CsvFile), dataCultrTabletRequestFileVM.FileName, dataCultrTabletRequestFileVM.TransactionId);
                creDataCultrTabletLog.AddDataCultrTabletLog(response.Content, UserId.Value);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkUnlock, false);

                    _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLog);
                    _context.Cre_DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                    _context.SaveChanges();

                    return Request.CreateResponse(statusCode: HttpStatusCode.BadRequest, new { Message = MensajeError });
                }

                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkUnlock, true);

                _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLog);
                _context.Cre_DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _context.SaveChanges();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {

                creDataCultrTabletLog.AddDataCultrTabletLog($"Error: {ex.Message}", UserId.Value);
                creDataCultrTabletTransacciones.AddDataCultrTabletTransaccion(request, string.Empty, UserId.Value, (int)Cre_DataCultrTabletEnum.BulkUnlock, false);

                _context.Cre_DataCultrTabletLog.Add(creDataCultrTabletLog);
                _context.Cre_DataCultrTabletTransacciones.Add(creDataCultrTabletTransacciones);
                _context.SaveChanges();

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        #endregion

        #region privates

        private DataCultrTabletResponseToken GetTokenLogin(string apiBase, string userName, string password)
        {
            var client = new RestClient(apiBase + TokenUrl);
            var request = new RestRequest(Method.POST);

            DataCultrTabletRequestToken dataCultrRequest = new DataCultrTabletRequestToken();
            dataCultrRequest.username = userName;
            dataCultrRequest.password = password;

            var jsonBody = JsonConvert.SerializeObject(dataCultrRequest);
            request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

            var response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var responseToken = JsonConvert.DeserializeObject<DataCultrTabletResponseToken>(response.Content);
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
                DataCultrTabletResponseToken dataCultrResponseToken = GetTokenLogin(apiBase, userName, password);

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
                DataCultrTabletResponseToken dataCultrResponseToken = GetTokenLogin(apiBase, userName, password);

                token.Valor = dataCultrResponseToken.Access;
                tokenExpireTime.Valor = dataCultrResponseToken.TokenExipre;

                _context.SaveChanges();
            }

            return token.Valor;
        }

        private DataCultrTabletConfiguration ConfiguracionDataCultr()
        {
            DataCultrTabletConfiguration dataCultrTabConfig = new DataCultrTabletConfiguration();

            dataCultrTabConfig.ApiBaseUrl = _DataCultrTabletConfig.GetSingle(x => x.Nombre == "ApiBaseUrl").Valor;
            dataCultrTabConfig.ApiReportingBaseUrl = _DataCultrTabletConfig.GetSingle(x => x.Nombre == "ApiReportingBaseUrl").Valor;
            dataCultrTabConfig.ApiKey = _DataCultrTabletConfig.GetSingle(x => x.Nombre == "ReportingApiKey").Valor;
            dataCultrTabConfig.ApiUserName = _DataCultrTabletConfig.GetSingle(x => x.Nombre == "ApiUserName").Valor;
            dataCultrTabConfig.ApiPassword = _DataCultrTabletConfig.GetSingle(x => x.Nombre == "ApiUserPassword").Valor;
            dataCultrTabConfig.ApiClient = _DataCultrTabletConfig.GetSingle(x => x.Nombre == "ApiClient").Valor;
            dataCultrTabConfig.ApiIdDeviceType = _DataCultrTabletConfig.GetSingle(x => x.Nombre == "ApiIdDeviceTypeTablet").Valor;


            return dataCultrTabConfig;
        }

        private DataCultrTabletConfiguration ConfiguracionDataCultr(ERPContext _context)
        {
            DataCultrTabletConfiguration dataCultrTabConfig = new DataCultrTabletConfiguration();

            dataCultrTabConfig.ApiBaseUrl = _context.Cre_DataCultrTabletConfig.FirstOrDefault(x => x.Nombre == "ApiBaseUrl").Valor;
            dataCultrTabConfig.ApiReportingBaseUrl = _context.Cre_DataCultrTabletConfig.FirstOrDefault(x => x.Nombre == "ApiReportingBaseUrl").Valor;
            dataCultrTabConfig.ApiKey = _context.Cre_DataCultrTabletConfig.FirstOrDefault(x => x.Nombre == "ReportingApiKey").Valor;
            dataCultrTabConfig.ApiUserName = _context.Cre_DataCultrTabletConfig.FirstOrDefault(x => x.Nombre == "ApiUserName").Valor;
            dataCultrTabConfig.ApiPassword = _context.Cre_DataCultrTabletConfig.FirstOrDefault(x => x.Nombre == "ApiUserPassword").Valor;
            dataCultrTabConfig.ApiClient = _context.Cre_DataCultrTabletConfig.FirstOrDefault(x => x.Nombre == "ApiClient").Valor;
            dataCultrTabConfig.ApiIdDeviceType = _context.Cre_DataCultrTabletConfig.FirstOrDefault(x => x.Nombre == "ApiIdDeviceTypeTablet").Valor;



            return dataCultrTabConfig;
        }

        private DataCultrTabletRequestFile ProcessingRequestFile(string SerialNO)
        {
            DataCultrTabletRequestFile requestFile = new DataCultrTabletRequestFile();
            StringBuilder csvFile = new StringBuilder();

            csvFile.AppendLine(HeadersCsv);
            csvFile.Append($"{SerialNO}");

            requestFile.CsvFile = csvFile.ToString();
            requestFile.FileName = $"DC_{DateTime.Now.ToString("yyyyMMddHHmmss")}_REQ.csv";
            requestFile.TransactionId = Guid.NewGuid().ToString();

            return requestFile;
        }

        private DataCultrTabletSearchVM ProcessingSearchVM(string SerialNO)
        {
            DataCultrTabletSearchVM dataCultrSearchVM = new DataCultrTabletSearchVM();
            dataCultrSearchVM.imei = SerialNO;

            return dataCultrSearchVM;
        }

        #endregion
    }


    #region class

    public class DataCultrTabletConfiguration
    {
        public string ApiKey { get; set; }
        public string ApiBaseUrl { get; set; }
        public string ApiReportingBaseUrl { get; set; }
        public string ApiUserName { get; set; }
        public string ApiPassword { get; set; }
        public string ApiClient { get; set; }
        public string ApiToken { get; set; }
        public string ApiTokenExpireDate { get; set; }
        public string ApiIdDeviceType { get; set; }
    }

    public class DataCultrTabletRequestToken
    {
        public string username { get; set; }
        public string password { get; set; }
    }

    public class DataCultrTabletResponseToken
    {
        public string Refresh { get; set; }
        public string Access { get; set; }
        public string TokenExipre { get; set; }
    }
    #endregion

}
