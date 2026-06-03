using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers.SafeUEM;
using ITNS.ERP.Services.Credit.ViewModels.SafeUEM;
using ITNS.ERP.Services.Credit.Services;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Services.Credit.Pago
{
    public interface ISafeUEMService
    {
        Task<HttpResponseMessage> OnlineLock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> OnlineUnLock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> OnlineHardLock(string imei, int? UserId = 1);
        Task<HttpResponseMessage> Unenroll(string imei, int? UserId = 1);
        Task<HttpResponseMessage> Search(string imei, int? UserId = 1);
        Task<HttpResponseMessage> Message(RequestMessageVM requestMessageVM, int? UserId = 1);
        Task<HttpResponseMessage> GetQRCode();
    }
    public class SafeUEMService : ApiController, ISafeUEMService
    {
        private readonly string LoginUrl = "/partner/login";

        private const string Android = "ANDROID";
        private const string Ios = "IOS";

        public SafeUEMService()
        {
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }

        public async Task<HttpResponseMessage> GetQRCode()
        {

            ISuperCreditosService superCreditosService = new SuperCreditosService();
            return await superCreditosService.GetQRCode();

            //try
            //{
            //    using (ERPContext _context = new ERPContext())
            //    {
            //        var qrCode = _context.CreSafeUEMConfig.FirstOrDefault(e => e.Nombre == "QRCityCell").Valor;
            //        return Request.CreateResponse(HttpStatusCode.OK, new { QRCode = qrCode });
            //    }
            //}
            //catch (Exception)
            //{
            //    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            //}
        }

        public async Task<HttpResponseMessage> Message(RequestMessageVM requestMessageVM, int? UserId = 1)
        {
            return Request.CreateResponse(HttpStatusCode.ServiceUnavailable);
            //try
            //{
            //    using (ERPContext _context = new ERPContext())
            //    {
            //        string deviceType = GetDeviceType(_context, requestMessageVM.imei);

            //        if (String.IsNullOrWhiteSpace(deviceType))
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.TypeDevices + " " + Resource.NotFound);
            //        }

            //        SafeUEM safeUEM;
            //        ConfigSafeUEM configSafeUEM = ConfiguracionSafeUEM(_context, deviceType);
            //        var tokenLogin = await GetTokenLogin(configSafeUEM.ApiBaseUrl, deviceType);

            //        //Se obtiene el id del dispositivo por el imei
            //        safeUEM = new SafeUEM(tokenLogin, configSafeUEM.ApiBaseUrl);
            //        Device device = GetDeviceInfo(safeUEM, requestMessageVM.imei);

            //        if (device == null)
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);
            //        }

            //        MessageVM messageVM = ProcessingMessage(device.id, requestMessageVM.param);
            //        var resultMessage = safeUEM.Message(messageVM);

            //        Cre_SafeUEMLog cre_SafeUEMLog = new Cre_SafeUEMLog();
            //        Cre_SafeUEMTransacciones cre_SafeUEMTransacciones = new Cre_SafeUEMTransacciones();

            //        cre_SafeUEMLog.AddSafeUEMLog(resultMessage, UserId.Value);
            //        cre_SafeUEMTransacciones.AddSafeUEMTransaccion($"imei: {requestMessageVM.imei}", $"id: {device.id}", UserId.Value, 5);

            //        _context.CreSafeUEMLog.Add(cre_SafeUEMLog);
            //        _context.CreSafeUEMTransacciones.Add(cre_SafeUEMTransacciones);
            //        _context.SaveChanges();

            //        return Request.CreateResponse(HttpStatusCode.OK);

            //    }
            //}
            //catch (Exception)
            //{
            //    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            //}
        }

        public async Task<HttpResponseMessage> OnlineLock(string imei, int? UserId = 1)
        {

            ISuperCreditosService superCreditosService = new SuperCreditosService();
            return await superCreditosService.OnlineLock(imei,UserId);

            //try
            //{
            //    using (ERPContext _context = new ERPContext())
            //    {
            //        string deviceType = GetDeviceType(_context, imei);

            //        if (String.IsNullOrWhiteSpace(deviceType))
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.TypeDevices + " " + Resource.NotFound);
            //        }

            //        SafeUEM safeUEM;
            //        ConfigSafeUEM configSafeUEM = ConfiguracionSafeUEM(_context, deviceType);
            //        var tokenLogin = await GetTokenLogin(configSafeUEM.ApiBaseUrl, deviceType);

            //        //Se obtiene el id del dispositivo por el imei
            //        safeUEM = new SafeUEM(tokenLogin, configSafeUEM.ApiBaseUrl);
            //        Device device = GetDeviceInfo(safeUEM, imei);

            //        if (device == null)
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);
            //        }

            //        //Se preparan los datos a enviar para el desbloqueo del dispositivo
            //        OnlineLockVM onlineLockVM = ProcessingLock(device.id, configSafeUEM.IdGrupoDesbloqueo, configSafeUEM.IdGrupoBloqueo);

            //        Cre_SafeUEMLog cre_SafeUEMLog = new Cre_SafeUEMLog();
            //        Cre_SafeUEMTransacciones cre_SafeUEMTransacciones = new Cre_SafeUEMTransacciones();

            //        //Se realiza el bloqueo del dispositivo
            //        var Response = safeUEM.Move(onlineLockVM);

            //        cre_SafeUEMLog.AddSafeUEMLog(Response, UserId.Value);
            //        cre_SafeUEMTransacciones.AddSafeUEMTransaccion($"from: {configSafeUEM.IdGrupoDesbloqueo}, to: {configSafeUEM.IdGrupoBloqueo}", $"imei: {imei}", UserId.Value, 1);

            //        _context.CreSafeUEMLog.Add(cre_SafeUEMLog);
            //        _context.CreSafeUEMTransacciones.Add(cre_SafeUEMTransacciones);
            //        _context.SaveChanges();

            //        return Request.CreateResponse(HttpStatusCode.OK);
            //    }

            //}
            //catch (Exception ex)
            //{

            //    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            //}
        }

        public async Task<HttpResponseMessage> OnlineHardLock(string imei, int? UserId = 1)
        {
            return Request.CreateResponse(HttpStatusCode.ServiceUnavailable);
            //try
            //{
            //    using (ERPContext _context = new ERPContext())
            //    {
            //        string deviceType = GetDeviceType(_context, imei);

            //        if (String.IsNullOrWhiteSpace(deviceType))
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.TypeDevices + " " + Resource.NotFound);
            //        }

            //        SafeUEM safeUEM;
            //        ConfigSafeUEM configSafeUEM = ConfiguracionSafeUEM(_context, deviceType);
            //        var tokenLogin = await GetTokenLogin(configSafeUEM.ApiBaseUrl, deviceType);

            //        //Se obtiene el id del dispositivo por el imei
            //        safeUEM = new SafeUEM(tokenLogin, configSafeUEM.ApiBaseUrl);
            //        Device device = GetDeviceInfo(safeUEM, imei);

            //        if (device == null)
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);
            //        }

            //        //Se preparan los datos a enviar para el bloqueo duro del dispositivo
            //        OnlineLockVM onlineLockVM = ProcessingLock(device.id, device.groups.First(), configSafeUEM.IdGrupoRobo);

            //        Cre_SafeUEMLog cre_SafeUEMLog = new Cre_SafeUEMLog();
            //        Cre_SafeUEMTransacciones cre_SafeUEMTransacciones = new Cre_SafeUEMTransacciones();

            //        //Se realiza el bloqueo duro del dispositivo
            //        var Response = safeUEM.Move(onlineLockVM);

            //        cre_SafeUEMLog.AddSafeUEMLog(Response, UserId.Value);
            //        cre_SafeUEMTransacciones.AddSafeUEMTransaccion($"from: {device.groups.First()}, to: {configSafeUEM.IdGrupoRobo}", $"imei: {imei}", UserId.Value, 6);

            //        _context.CreSafeUEMLog.Add(cre_SafeUEMLog);
            //        _context.CreSafeUEMTransacciones.Add(cre_SafeUEMTransacciones);
            //        _context.SaveChanges();

            //        return Request.CreateResponse(HttpStatusCode.OK);
            //    }

            //}
            //catch (Exception)
            //{

            //    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            //}
        }

        public async Task<HttpResponseMessage> OnlineUnLock(string imei, int? UserId = 1)
        {
            ISuperCreditosService superCreditosService = new SuperCreditosService();
            return await superCreditosService.OnlineUnLock(imei, UserId);

            //try
            //{
            //    using (ERPContext _context = new ERPContext())
            //    {
            //        string deviceType = GetDeviceType(_context, imei);

            //        if (String.IsNullOrWhiteSpace(deviceType))
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.TypeDevices + " " + Resource.NotFound);
            //        }

            //        SafeUEM safeUEM;
            //        ConfigSafeUEM configSafeUEM = ConfiguracionSafeUEM(_context, deviceType);
            //        var tokenLogin = await GetTokenLogin(configSafeUEM.ApiBaseUrl, deviceType);

            //        //Se obtiene el id del dispositivo por el imei
            //        safeUEM = new SafeUEM(tokenLogin, configSafeUEM.ApiBaseUrl);
            //        Device device = GetDeviceInfo(safeUEM, imei);

            //        if (device == null)
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);
            //        }

            //        //Se preparan los datos a enviar para el desbloqueo del dispositivo
            //        OnlineLockVM onlineLockVM = ProcessingLock(device.id, configSafeUEM.IdGrupoBloqueo, configSafeUEM.IdGrupoDesbloqueo);

            //        Cre_SafeUEMLog cre_SafeUEMLog = new Cre_SafeUEMLog();
            //        Cre_SafeUEMTransacciones cre_SafeUEMTransacciones = new Cre_SafeUEMTransacciones();

            //        //Se realiza el desbloqueo del dispositivo
            //        var Response = safeUEM.Move(onlineLockVM);

            //        cre_SafeUEMLog.AddSafeUEMLog(Response, UserId.Value);
            //        cre_SafeUEMTransacciones.AddSafeUEMTransaccion($"from: {configSafeUEM.IdGrupoBloqueo}, to: {configSafeUEM.IdGrupoDesbloqueo}", $"imei: {imei}", UserId.Value, 2);

            //        _context.CreSafeUEMLog.Add(cre_SafeUEMLog);
            //        _context.CreSafeUEMTransacciones.Add(cre_SafeUEMTransacciones);
            //        _context.SaveChanges();

            //        return Request.CreateResponse(HttpStatusCode.OK);

            //    }
            //}
            //catch (Exception)
            //{

            //    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            //}
        }

        public async Task<HttpResponseMessage> Search(string imei, int? UserId = 1)
        {
            ISuperCreditosService superCreditosService = new SuperCreditosService();
            return await superCreditosService.Search(imei, UserId);

            //try
            //{
            //    using (ERPContext _context = new ERPContext())
            //    {

            //        string deviceType = GetDeviceType(_context, imei);

            //        if (String.IsNullOrWhiteSpace(deviceType))
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.TypeDevices +" " + Resource.NotFound);
            //        }

            //        SafeUEM safeUEM;
            //        ConfigSafeUEM configSafeUEM = ConfiguracionSafeUEM(_context, deviceType);
            //        var tokenLogin = await GetTokenLogin(configSafeUEM.ApiBaseUrl, deviceType);

            //        //Se obtiene el id del dispositivo por el imei
            //        safeUEM = new SafeUEM(tokenLogin, configSafeUEM.ApiBaseUrl);
            //        Device device = GetDeviceInfo(safeUEM, imei);

            //        deviceType = deviceType.ToUpper().Contains(Android) ? Android : deviceType.Contains(Ios) ? Ios : string.Empty;
            //        if (device == null)
            //        {
            //            return Request.CreateResponse(statusCode: HttpStatusCode.NotFound,new {Message = Resource.NotFound ,DeviceType = deviceType });
            //        }

            //        string deviceJson = JsonConvert.SerializeObject(device);


            //        Cre_SafeUEMLog cre_SafeUEMLog = new Cre_SafeUEMLog();
            //        Cre_SafeUEMTransacciones cre_SafeUEMTransacciones = new Cre_SafeUEMTransacciones();

            //        cre_SafeUEMLog.AddSafeUEMLog(deviceJson, UserId.Value);
            //        cre_SafeUEMTransacciones.AddSafeUEMTransaccion($"imei: {imei}", $"id: {device.id}", UserId.Value, 4);

            //        _context.CreSafeUEMLog.Add(cre_SafeUEMLog);
            //        _context.CreSafeUEMTransacciones.Add(cre_SafeUEMTransacciones);
            //        _context.SaveChanges();

            //        return Request.CreateResponse(HttpStatusCode.OK,
            //            new
            //            {
            //                EnrollTime = device.enrollTime,
            //                DeviceType = deviceType,
            //                LastOffline = device.lastOffline,
            //                LastOnline = device.lastOnline
            //            });

            //    }
            //}
            //catch (Exception)
            //{

            //    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            //}
        }

        public async Task<HttpResponseMessage> Unenroll(string imei, int? UserId = 1)
        {
            ISuperCreditosService superCreditosService = new SuperCreditosService();
            return await superCreditosService.Unenroll(imei, UserId);

            //try
            //{
            //    using (ERPContext _context = new ERPContext())
            //    {
            //        string deviceType = GetDeviceType(_context, imei);

            //        if (String.IsNullOrWhiteSpace(deviceType))
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.TypeDevices + " " + Resource.NotFound);
            //        }

            //        SafeUEM safeUEM;
            //        ConfigSafeUEM configSafeUEM = ConfiguracionSafeUEM(_context, deviceType);
            //        var tokenLogin = await GetTokenLogin(configSafeUEM.ApiBaseUrl, deviceType);

            //        //Se obtiene el id del dispositivo por el imei
            //        safeUEM = new SafeUEM(tokenLogin, configSafeUEM.ApiBaseUrl);
            //        Device device = GetDeviceInfo(safeUEM, imei);

            //        if (device == null)
            //        {
            //            return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);
            //        }


            //        UnenrollVM unenrollVM = ProcessingUenroll(device.id, device.name, configSafeUEM.UnenrollWipe, configSafeUEM.UnenrollDisown);
            //        var resultUnenroll = safeUEM.Unenroll(unenrollVM, device.groups.First());

            //        Cre_SafeUEMLog cre_SafeUEMLog = new Cre_SafeUEMLog();
            //        Cre_SafeUEMTransacciones cre_SafeUEMTransacciones = new Cre_SafeUEMTransacciones();

            //        cre_SafeUEMLog.AddSafeUEMLog(resultUnenroll, UserId.Value);
            //        cre_SafeUEMTransacciones.AddSafeUEMTransaccion($"Wipe: {unenrollVM.Wipe}, Disown: {unenrollVM.Disown}", $"imei: {imei}, device_name: {device.name}", UserId.Value, 3);

            //        _context.CreSafeUEMLog.Add(cre_SafeUEMLog);
            //        _context.CreSafeUEMTransacciones.Add(cre_SafeUEMTransacciones);
            //        _context.SaveChanges();

            //        return Request.CreateResponse(HttpStatusCode.OK);

            //    }
            //}
            //catch (Exception)
            //{

            //    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            //}
        }

        #region Privates

        private async Task<string> GetTokenLogin(string apiBase, string deviceType)
        {
            var client = new RestClient(apiBase + LoginUrl);
            var request = new RestRequest(Method.POST);

            string username = string.Empty;
            string password = string.Empty;
            deviceType = deviceType.ToUpper();

            if (deviceType.Contains(Android))
            {
                username = "administrator";
                password = "4537Welcome!";
            }
            else if (deviceType.Contains(Ios))
            {
                username = "citycell";
                password = "Mexico2023";
            }

            request.AddJsonBody(new
            {
                username = username,
                password = password
            });

            var response = client.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var token = response.Cookies.FirstOrDefault(e => e.Name == "token").Value;
                return token;
            }
            else
            {
                throw new HttpRequestException($"Error al obtener el cookie: {response.StatusCode} - {response.ErrorMessage}");
            }
        }

        private OnlineLockVM ProcessingLock(string deviceIdSafeUEM, string idFrom, string idTo)
        {
            List<string> ids = new List<string>();
            ids.Add(deviceIdSafeUEM);
            OnlineLockVM onlineLockVM = new OnlineLockVM();
            onlineLockVM.ids = ids.ToArray();
            onlineLockVM.from = idFrom;
            onlineLockVM.to = idTo;

            return onlineLockVM;
        }

        private UnenrollVM ProcessingUenroll(string deviceIdSafeUEM, string deviceName, bool wipe, bool disown)
        {
            UnenrollVM unenrollVM = new UnenrollVM();
            unenrollVM.Devices.Add(deviceIdSafeUEM, deviceName);
            unenrollVM.Wipe = wipe;
            unenrollVM.Disown = disown;
            return unenrollVM;
        }

        private MessageVM ProcessingMessage(string deviceIdSafeUEM, string message)
        {
            List<string> ids = new List<string>();
            ids.Add(deviceIdSafeUEM);
            MessageVM messageVM = new MessageVM();
            messageVM.ids = ids.ToArray();
            messageVM.param = (message.Length > 180) ? message.Substring(0, 180) : message;

            return messageVM;
        }


        private ConfigSafeUEM ConfiguracionSafeUEM(ERPContext _context, string deviceType)
        {
            string apiBaseUrl = string.Empty;
            string idGrupoBloqueo = string.Empty;
            string idGrupoDesbloqueo = string.Empty;
            string idGrupoRobo = string.Empty;
            deviceType = deviceType.ToUpper();

            if (deviceType.Contains(Android))
            {
                apiBaseUrl = _context.CreSafeUEMConfig.FirstOrDefault(e => e.Nombre == "ApiBaseUrl").Valor;
                idGrupoBloqueo = _context.CreSafeUEMConfig.FirstOrDefault(e => e.Nombre == "IdAdeudoBloqueo").Valor;
                idGrupoDesbloqueo = _context.CreSafeUEMConfig.FirstOrDefault(e => e.Nombre == "IdFinanciamientoAlDia").Valor;
                idGrupoRobo = _context.CreSafeUEMConfig.FirstOrDefault(e => e.Nombre == "IdRobo").Valor;
            }
            else if (deviceType.Contains(Ios))
            {
                apiBaseUrl = _context.CreSafeUEMConfig.FirstOrDefault(e => e.Nombre == "ApiBaseUrlIOS").Valor;
                idGrupoBloqueo = _context.CreSafeUEMConfig.FirstOrDefault(e => e.Nombre == "IdAdeudoBloqueoIOS").Valor;
                idGrupoDesbloqueo = _context.CreSafeUEMConfig.FirstOrDefault(e => e.Nombre == "IdFinanciamientoAlDiaIOS").Valor;
            }
            bool unenrollWipe = bool.Parse(_context.CreSafeUEMConfig.FirstOrDefault(e => e.Nombre == "UnenrollWipe").Valor);
            bool unenrollDisown = bool.Parse(_context.CreSafeUEMConfig.FirstOrDefault(e => e.Nombre == "UnenrollDisown").Valor);

            ConfigSafeUEM configSafeUEM = new ConfigSafeUEM()
            {
                ApiBaseUrl = apiBaseUrl,
                IdGrupoBloqueo = idGrupoBloqueo,
                IdGrupoDesbloqueo = idGrupoDesbloqueo,
                IdGrupoRobo = idGrupoRobo,
                UnenrollWipe = unenrollWipe,
                UnenrollDisown = unenrollDisown
            };

            return configSafeUEM;
        }

        private Device GetDeviceInfo(SafeUEM safeUEM, string imei)
        {
            string searchResult = safeUEM.Search(imei);
            SearchVM responseContent = JsonConvert.DeserializeObject<SearchVM>(searchResult);
            Device deviceInfo = responseContent.devices.SingleOrDefault(e => e.info.iMEI1 == imei || e.info.iMEI2 == imei);

            return deviceInfo;
        }

        public string GetDeviceType(ERPContext _context, string imei)
        {
            string deviceType = _context.Warehouse_LotItem.Where(x => x.NoSerie.ToUpper().Contains(imei.ToUpper()) && !x.Finished && x.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.Code == "TELEFONIA").Select(x => x.Warehouse_Lot.WarehouseItem.Article.Classification_8.Name).FirstOrDefault();
            return deviceType;
        }
        #endregion

        #region Class
        public class ConfigSafeUEM
        {
            public string ApiBaseUrl { get; set; }
            public string IdGrupoBloqueo { get; set; }
            public string IdGrupoDesbloqueo { get; set; }
            public string IdGrupoRobo { get; set; }
            public bool UnenrollWipe { get; set; }
            public bool UnenrollDisown { get; set; }
        }
        #endregion

    }
}
