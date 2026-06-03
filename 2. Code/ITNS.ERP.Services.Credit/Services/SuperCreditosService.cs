using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Creditos;
using ITNS.ERP.Services.Credit.Helpers.SuperCreditos;
using ITNS.ERP.Services.Credit.ViewModels.SuperCreditos;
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
    public interface ISuperCreditosService
    {
        //Realiza el bloqueo del dispositivo en Api de SuperCreditos
        Task<HttpResponseMessage> OnlineLock(string imei, int? UserId = 1);
        //Realiza el desbloqueo del dispositivo en Api de SuperCreditos
        Task<HttpResponseMessage> OnlineUnLock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> OnlineHardLock(string imei, int? UserId = 1);
        //Realiza la solicitud para la desvinvulacion del dispositivo en Api de SuperCreditos
        Task<HttpResponseMessage> Unenroll(string imei, int? UserId = 1);
        //Realiza la busqueda del dispositivo en Api de SuperCreditos, Si el disposito no es encontrado se regresa el tipo de dispositivo(ANDROID o IOS)
        Task<HttpResponseMessage> Search(string imei, int? UserId = 1);
        //Realiza la busqueda del dispositivo en Api de SuperCreditos, Regresa el estatus del dipositivo.
        Task<HttpResponseMessage> SearchForEnroll(string imei, int? UserId = 1);
        //Task<HttpResponseMessage> Message(RequestMessageVM requestMessageVM, int? UserId = 1);
        //Obtiene el QR para el enrolamiento de dispositivos
        Task<HttpResponseMessage> GetQRCode();
        //Obtiene informacion sobre el imei proporcionado
        Task<HttpResponseMessage> DeviceInfo(string imei, int? UserId = 1);
    }
    public class SuperCreditosService : ApiController, ISuperCreditosService
    {

        private const string Android = "ANDROID";
        private const string Ios = "IOS";
        private const string MensajeError = "La plataforma de bloqueo no pudo encontrar informacion de este IMEI";

        public SuperCreditosService()
        {
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }

        public async Task<HttpResponseMessage> GetQRCode()
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var qrCode = _context.Cre_SuperCreditosConfig.FirstOrDefault(e => e.Nombre == "QRCityCell").Valor;
                    return Request.CreateResponse(HttpStatusCode.OK, new { QRCode = qrCode });
                }
            }
            catch (Exception)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        //public async Task<HttpResponseMessage> Message(RequestMessageVM requestMessageVM, int? UserId = 1)
        //{
        //    try
        //    {
        //        using (ERPContext _context = new ERPContext())
        //        {
        //            string deviceType = GetDeviceType(_context, requestMessageVM.imei);

        //            if (String.IsNullOrWhiteSpace(deviceType))
        //            {
        //                return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.TypeDevices + " " + Resource.NotFound);
        //            }

        //            SafeUEM safeUEM;
        //            ConfigSafeUEM configSafeUEM = ConfiguracionSafeUEM(_context, deviceType);
        //            var tokenLogin = await GetTokenLogin(configSafeUEM.ApiBaseUrl, deviceType);

        //            //Se obtiene el id del dispositivo por el imei
        //            safeUEM = new SafeUEM(tokenLogin, configSafeUEM.ApiBaseUrl);
        //            Device device = GetDeviceInfo(safeUEM, requestMessageVM.imei);

        //            if (device == null)
        //            {
        //                return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);
        //            }

        //            MessageVM messageVM = ProcessingMessage(device.id, requestMessageVM.param);
        //            var resultMessage = safeUEM.Message(messageVM);

        //            Cre_SafeUEMLog cre_SafeUEMLog = new Cre_SafeUEMLog();
        //            Cre_SafeUEMTransacciones cre_SafeUEMTransacciones = new Cre_SafeUEMTransacciones();

        //            cre_SafeUEMLog.AddSafeUEMLog(resultMessage, UserId.Value);
        //            cre_SafeUEMTransacciones.AddSafeUEMTransaccion($"imei: {requestMessageVM.imei}", $"id: {device.id}", UserId.Value, 5);

        //            _context.CreSafeUEMLog.Add(cre_SafeUEMLog);
        //            _context.CreSafeUEMTransacciones.Add(cre_SafeUEMTransacciones);
        //            _context.SaveChanges();

        //            return Request.CreateResponse(HttpStatusCode.OK);

        //        }
        //    }
        //    catch (Exception)
        //    {
        //        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
        //    }
        //}

        public async Task<HttpResponseMessage> OnlineLock(string imei, int? UserId = 1)
        {
            imei = ValidateIMEI(imei);
            SuperCreditos superCreditos;
            ConfigSuperCreditos configSuperCreditos;
            string request = $"{nameof(imei)} : {imei}";
            Cre_SuperCreditosLog creSuperCreditosLog = new Cre_SuperCreditosLog();
            Cre_SuperCreditosTransacciones creSuperCreditosTransaccion = new Cre_SuperCreditosTransacciones();

            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    configSuperCreditos = ConfiguracionSuperCreditos(_context);
                    superCreditos = new SuperCreditos(configSuperCreditos.ApiToken, configSuperCreditos.ApiBaseUrl, configSuperCreditos.ApiClientId);

                    //Se realiza el bloqueo del dispositivo
                    var response = superCreditos.Lock(imei);

                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        ResponseSuperCreditosVM responseSuperCreditosVM = JsonConvert.DeserializeObject<ResponseSuperCreditosVM>(response.Content);
                        creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                        creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Lock, false);
                        _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                        _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                        _context.SaveChanges();
                        return Request.CreateResponse(statusCode: response.StatusCode, new { Message = MensajeError });
                    }


                    creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                    creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Lock, true);

                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();

                    return Request.CreateResponse(HttpStatusCode.OK);
                }

            }
            catch (Exception ex)
            {
                creSuperCreditosLog.AddSuperCreditosLog($"Error: {ex.Message}", UserId.Value);
                creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Lock, false);

                using (ERPContext _context = new ERPContext())
                {
                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();
                }

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> OnlineHardLock(string imei, int? UserId = 1)
        {
            SuperCreditos superCreditos;
            ConfigSuperCreditos configSuperCreditos;
            string request = $"{nameof(imei)} : {imei}";
            Cre_SuperCreditosLog creSuperCreditosLog = new Cre_SuperCreditosLog();
            Cre_SuperCreditosTransacciones creSuperCreditosTransaccion = new Cre_SuperCreditosTransacciones();

            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    configSuperCreditos = ConfiguracionSuperCreditos(_context);
                    superCreditos = new SuperCreditos(configSuperCreditos.ApiToken, configSuperCreditos.ApiBaseUrl, configSuperCreditos.ApiClientId);

                    //Se realiza el bloqueo del dispositivo
                    var response = superCreditos.Lock(imei);

                    creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                    creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Lock, true);

                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();

                    return Request.CreateResponse(HttpStatusCode.OK);
                }

            }
            catch (Exception ex)
            {
                creSuperCreditosLog.AddSuperCreditosLog($"Error: {ex.Message}", UserId.Value);
                creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Lock, false);

                using (ERPContext _context = new ERPContext())
                {
                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();
                }

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> OnlineUnLock(string imei, int? UserId = 1)
        {
            imei = ValidateIMEI(imei);
            SuperCreditos superCreditos;
            ConfigSuperCreditos configSuperCreditos;
            string request = $"{nameof(imei)} : {imei}";
            Cre_SuperCreditosLog creSuperCreditosLog = new Cre_SuperCreditosLog();
            Cre_SuperCreditosTransacciones creSuperCreditosTransaccion = new Cre_SuperCreditosTransacciones();

            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    configSuperCreditos = ConfiguracionSuperCreditos(_context);
                    superCreditos = new SuperCreditos(configSuperCreditos.ApiToken, configSuperCreditos.ApiBaseUrl, configSuperCreditos.ApiClientId);

                    //Se realiza el desbloqueo del dispositivo
                    var response = superCreditos.Unlock(imei);

                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        ResponseSuperCreditosVM responseSuperCreditosVM = JsonConvert.DeserializeObject<ResponseSuperCreditosVM>(response.Content);
                        creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                        creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Unlock, false);
                        _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                        _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                        _context.SaveChanges();
                        return Request.CreateResponse(statusCode: response.StatusCode, new { Message = MensajeError });
                    }

                    creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                    creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Unlock, true);

                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();

                    return Request.CreateResponse(HttpStatusCode.OK);
                }

            }
            catch (Exception ex)
            {
                creSuperCreditosLog.AddSuperCreditosLog($"Error: {ex.Message}", UserId.Value);
                creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Unlock, false);

                using (ERPContext _context = new ERPContext())
                {
                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();
                }

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Search(string imei, int? UserId = 1)
        {
            imei = ValidateIMEI(imei);
            SuperCreditos superCreditos;
            ConfigSuperCreditos configSuperCreditos;
            string request = $"{nameof(imei)} : {imei}";
            Cre_SuperCreditosLog creSuperCreditosLog = new Cre_SuperCreditosLog();
            Cre_SuperCreditosTransacciones creSuperCreditosTransaccion = new Cre_SuperCreditosTransacciones();
            
            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    configSuperCreditos = ConfiguracionSuperCreditos(_context);
                    superCreditos = new SuperCreditos(configSuperCreditos.ApiToken, configSuperCreditos.ApiBaseUrl, configSuperCreditos.ApiClientId);

                    //Se realiza el desbloqueo del dispositivo
                    var response = superCreditos.Info(imei);

                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        ResponseSuperCreditosVM responseSuperCreditosVM = JsonConvert.DeserializeObject<ResponseSuperCreditosVM>(response.Content);
                        creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                        creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Info, false);
                        _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                        _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                        _context.SaveChanges();
                        return Request.CreateResponse(statusCode: response.StatusCode, new { Message = MensajeError});
                    }


                    ResponseInfoVM responseInfoVM = JsonConvert.DeserializeObject<ResponseInfoVM>(response.Content);
                    DateTime registeredDate = UnixTimeStampToDateTime(Convert.ToInt64(responseInfoVM.registered_date));
                    DateTime lastOnline = UnixTimeStampToDateTime(Convert.ToInt64(responseInfoVM.lastContactTime));


                    creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                    creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Info, true);

                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();

                    return Request.CreateResponse(HttpStatusCode.OK,
                        new
                        {
                            EnrollTime = registeredDate, 
                            LastOffline = DateTime.MinValue, //device.lastOffline, La api no regresa fecha de la ultima vez que el dispositivo esta activo
                            LastOnline = lastOnline
                        });

                }
            }
            catch (Exception ex)
            {
                creSuperCreditosLog.AddSuperCreditosLog($"Error: {ex.Message}", UserId.Value);
                creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, 1, false);

                using (ERPContext _context = new ERPContext())
                {
                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();
                }

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> Unenroll(string imei, int? UserId = 1)
        {
            imei = ValidateIMEI(imei);
            SuperCreditos superCreditos;
            ConfigSuperCreditos configSuperCreditos;
            string request = $"{nameof(imei)} : {imei}";
            Cre_SuperCreditosLog creSuperCreditosLog = new Cre_SuperCreditosLog();
            Cre_SuperCreditosTransacciones creSuperCreditosTransaccion = new Cre_SuperCreditosTransacciones();

            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    configSuperCreditos = ConfiguracionSuperCreditos(_context);
                    superCreditos = new SuperCreditos(configSuperCreditos.ApiToken, configSuperCreditos.ApiBaseUrl, configSuperCreditos.ApiClientId);

                    //Se realiza el desbloqueo del dispositivo
                    var response = superCreditos.Unregister(imei);

                    if (response.StatusCode != HttpStatusCode.OK)
                    {
                        ResponseSuperCreditosVM responseSuperCreditosVM = JsonConvert.DeserializeObject<ResponseSuperCreditosVM>(response.Content);
                        creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                        creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Unregister, false);
                        _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                        _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                        _context.SaveChanges();
                        return Request.CreateResponse(statusCode: response.StatusCode, new { Message = MensajeError });
                    }

                    creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                    creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Unregister, true);

                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();

                    return Request.CreateResponse(HttpStatusCode.OK);
                }
            }
            catch (Exception ex)
            {
                creSuperCreditosLog.AddSuperCreditosLog($"Error: {ex.Message}", UserId.Value);
                creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Unregister, false);

                using (ERPContext _context = new ERPContext())
                {
                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();
                }

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        public async Task<HttpResponseMessage> SearchForEnroll(string imei, int? UserId = 1)
        {
            imei = ValidateIMEI(imei);
            SuperCreditos superCreditos;
            ConfigSuperCreditos configSuperCreditos;
            string request = $"{nameof(imei)} : {imei}";
            Cre_SuperCreditosLog creSuperCreditosLog = new Cre_SuperCreditosLog();
            Cre_SuperCreditosTransacciones creSuperCreditosTransaccion = new Cre_SuperCreditosTransacciones();
            MultiCandadoSearchEnrollStatus multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
            string errorMessage = string.Empty;

            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    configSuperCreditos = ConfiguracionSuperCreditos(_context);
                    superCreditos = new SuperCreditos(configSuperCreditos.ApiToken, configSuperCreditos.ApiBaseUrl, configSuperCreditos.ApiClientId);

                    //Se realiza el desbloqueo del dispositivo
                    var response = superCreditos.Info(imei);

                    switch (response.StatusCode)
                    {
                        case HttpStatusCode.OK:
                            multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Enrolled;
                            break;
                        case HttpStatusCode.NotFound:
                            multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Enroll;
                            break;
                        case HttpStatusCode.InternalServerError:
                        case HttpStatusCode.NotImplemented:
                        case HttpStatusCode.BadGateway:
                        case HttpStatusCode.ServiceUnavailable:
                        case HttpStatusCode.GatewayTimeout:
                        case HttpStatusCode.HttpVersionNotSupported:
                            multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
                            errorMessage = "SuperCreditos: " + Resource.FailConnectServer;
                            break;
                        default:
                            multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
                            break;
                    }

                    creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                    creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, $"Enroll Status: {multiCandadoSearchEnrollStatus}", UserId.Value, (int)Cre_SuperCreditosEnum.Info, true);

                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();

                    return Request.CreateResponse(HttpStatusCode.OK,
                        new
                        {
                            DeviceStatus = multiCandadoSearchEnrollStatus,
                            Message = errorMessage
                        });

                }
            }
            catch (Exception ex)
            {
                creSuperCreditosLog.AddSuperCreditosLog($"Error: {ex.Message}", UserId.Value);
                creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, $"Enroll Status: {multiCandadoSearchEnrollStatus}", UserId.Value, 1, false);
                multiCandadoSearchEnrollStatus = MultiCandadoSearchEnrollStatus.Error;
                using (ERPContext _context = new ERPContext())
                {
                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();
                }

                return Request.CreateResponse(HttpStatusCode.OK, new
                {
                    DeviceStatus = multiCandadoSearchEnrollStatus,
                    Message = MensajeError
                });
            }
        }

        public async Task<HttpResponseMessage> DeviceInfo(string imei, int? UserId = 1)
        {
            imei = ValidateIMEI(imei);
            SuperCreditos superCreditos;
            ConfigSuperCreditos configSuperCreditos;
            string request = $"{nameof(imei)} : {imei}";
            Cre_SuperCreditosLog creSuperCreditosLog = new Cre_SuperCreditosLog();
            Cre_SuperCreditosTransacciones creSuperCreditosTransaccion = new Cre_SuperCreditosTransacciones();
            DateTime? lastOnline = null;
            bool exitoso = false;

            try
            {
                using (ERPContext _context = new ERPContext())
                {

                    configSuperCreditos = ConfiguracionSuperCreditos(_context);
                    superCreditos = new SuperCreditos(configSuperCreditos.ApiToken, configSuperCreditos.ApiBaseUrl, configSuperCreditos.ApiClientId);

                    var response = superCreditos.Info(imei);

                    switch (response.StatusCode)
                    {
                        case HttpStatusCode.OK:
                            ResponseInfoVM responseInfoVM = JsonConvert.DeserializeObject<ResponseInfoVM>(response.Content);
                            lastOnline = UnixTimeStampToDateTime(Convert.ToInt64(responseInfoVM.lastContactTime));
                            exitoso = true;
                            break;
                        case HttpStatusCode.NotFound:
                            break;
                        default:
                            break;
                    }


                    creSuperCreditosLog.AddSuperCreditosLog(response.Content, UserId.Value);
                    creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, (int)Cre_SuperCreditosEnum.Info, exitoso);

                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();

                    return Request.CreateResponse(HttpStatusCode.OK,
                        new
                        {
                            LastOnline = lastOnline
                        });

                }
            }
            catch (Exception ex)
            {
                creSuperCreditosLog.AddSuperCreditosLog($"Error: {ex.Message}", UserId.Value);
                creSuperCreditosTransaccion.AddSuperCreditosTransaccion(request, string.Empty, UserId.Value, 1, false);

                using (ERPContext _context = new ERPContext())
                {
                    _context.Cre_SuperCreditosLog.Add(creSuperCreditosLog);
                    _context.Cre_SuperCreditosTransacciones.Add(creSuperCreditosTransaccion);
                    _context.SaveChanges();
                }

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, MensajeError);
            }
        }

        #region Privates

        private ConfigSuperCreditos ConfiguracionSuperCreditos(ERPContext _context)
        {
            string apiBaseUrl = string.Empty;
            string token = string.Empty;
            string clientId = string.Empty;

            apiBaseUrl = _context.Cre_SuperCreditosConfig.FirstOrDefault(e => e.Nombre == "ApiBaseUrl").Valor;
            token = _context.Cre_SuperCreditosConfig.FirstOrDefault(e => e.Nombre == "ApiToken").Valor;
            clientId = _context.Cre_SuperCreditosConfig.FirstOrDefault(e => e.Nombre == "ApiClientId").Valor;

            ConfigSuperCreditos configSuperCreditos = new ConfigSuperCreditos()
            {
                ApiBaseUrl = apiBaseUrl,
                ApiToken = token,
                ApiClientId = clientId
            };

            return configSuperCreditos;
        }

        //private ResponseInfoVM GetDeviceInfo(SuperCreditos safeUEM, string imei)
        //{
        //    string searchResult = safeUEM.Search(imei);
        //    ResponseInfoVM responseContent = JsonConvert.DeserializeObject<ResponseInfoVM>(searchResult);

        //    return responseContent;
        //}

        private static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime unixBaseTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return unixBaseTime.AddMilliseconds(unixTimeStamp).ToLocalTime();
        }

        private string ValidateIMEI(string IMEI)
        {
            if (IMEI.Contains(","))
            {
                IMEI = IMEI.Split(',')[0];
            }

            return IMEI.Trim();
        }

        public string GetDeviceType(ERPContext _context, string imei)
        {
            string deviceType = _context.Warehouse_LotItem.Where(x => x.NoSerie.ToUpper().Contains(imei.ToUpper()) && !x.Finished && x.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Code == "TELEFONIA" && (x.Warehouse_Lot.WarehouseItem.Article.Classification_8.Name !=string.Empty && x.Warehouse_Lot.WarehouseItem.Article.Classification_8.Name !=null)).Select(x => x.Warehouse_Lot.WarehouseItem.Article.Classification_8.Name).FirstOrDefault();
            return deviceType;
        }


        #endregion

        #region Class
        public class ConfigSuperCreditos
        {
            public string ApiBaseUrl { get; set; }
            public string ApiToken { get; set; }
            public string ApiClientId { get; set; }
        }
        #endregion


    }
}
