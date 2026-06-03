using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Enums;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.ViewModels.PayTrigger;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IMultiCandadoService
    {
        // Realiza el bloqueo al IMEI por el candado que tiene asignado el dipositivo
        Task<HttpResponseMessage> Lock(string imei, int creditoId, int? UserId = 1);
        //Sobrecarga de metodo para usarlo en procesos de creditos, remover cuando se pueda usar DI en los procesos
        Task<HttpResponseMessage> Lock(ERPContext _context, string imei, int creditoId, int? UserId = 1);
        // Realiza el desbloqueo al IMEI por el candado que tiene asignado el dipositivo
        Task<HttpResponseMessage> Unlock(string imei, int creditoId, int? UserId = 1);
        //Sobrecarga de metodo para usarlo en procesos de creditos, remover cuando se pueda usar DI en los procesos
        Task<HttpResponseMessage> Unlock(ERPContext _context, string imei, int creditoId, int? UserId = 1);
        // Realiza el unenroll al IMEI por el candado que tiene asignado el dipositivo
        Task<HttpResponseMessage> Unenroll(string imei, int creditoId, int? UserId = 1);
        Task<HttpResponseMessage> Unenroll(ERPContext _context, string imei, int creditoId, int? UserId = 1);
        // Busca el dispositivo en la plataforma del IMEI por el candado que tiene asignado el dipositivo o si el idCandado es enviado,se realiza la busqueda por el candado recibido
        Task<HttpResponseMessage> Search(string imei, int creditoId, int? UserId = 1,int? idCandado=null);
        // Busca el dispositivo en la plataforma del IMEI por el candado que tiene asignado el dipositivo o si el idCandado es enviado,se realiza la busqueda por el candado recibido
        // Regresa el estatus del dispositivo en el que se encuentra en la plataforma
        Task<HttpResponseMessage> SearchForEnroll(string imei, int creditoId, int? UserId = 1, int? idCandado = null);
        // Realiza el registro del IMEI por el id del candado recibido
        Task<HttpResponseMessage> Enroll(string imei, int idCandado, int? UserId = 1);
        // Realiza la validacion  del registro del IMEI por el id del candado recibido
        Task<HttpResponseMessage> EnrollmentStatus(string uploadID,int idCandado, int? UserId = 1);
        // Obtiene el codigo QR de la plataforma para el registro del dispositivo por el id del candado recibido
        Task<HttpResponseMessage> GetQR(int idCandado);
        // Manda un mensaje al IMEI por el candado que tiene asignado el dipositivo
        Task<HttpResponseMessage> Message(string imei, int creditoId, string message, int? UserId = 1);
        //Sobrecarga de metodo para usarlo en procesos de creditos, remover cuando se pueda usar DI en los procesos
        Task<HttpResponseMessage> Message(ERPContext _context, string imei, int creditoId, string message, int? UserId = 1);
        //Obtiene informacion sobre el dispositivo de acuerdo al candado asignado 
        Task<HttpResponseMessage> DeviceInfo(string imei, int creditoId, int? UserId = 1, int? idCandado = null);
    }
    public class MultiCandadoService : ApiController, IMultiCandadoService
    {

        #region Properties
        private const int IdCandadoSuperCreditosIOS = 1;
        private const int IdCandadoSuperCreditosAndroid = 2;
        private const int IdCandadoTrustonicAndroid = 3;
        private const int IdCandadoDataCultrAndroid = 4;
        private const int IdCandadoPayTriggerAndroid = 5;
        private const int IdCandadoKnoxGuardAndroid = 6;
        private const int IdCandadoDataCultrTabletAndroid = 7;


        private const string ErrorMultiCandado = "Error MultiCandado: ";
        private const string ErrorDispositivoNoEncontrado = ErrorMultiCandado + "Dispositivo no encontrado en registro de dispositivo";
        private const string ErrorCandadoNoEncontrado = ErrorMultiCandado + "Candado no encontrado";
        private const string ErrorInformacionImei = ErrorMultiCandado + "No se pudo encontrar informacion de este IMEI";


        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivo;
        private readonly IEntityBaseRepository<CreCandado> _CreCandado;
        private readonly ISafeUEMService _SafeUEMService;
        private readonly ISuperCreditosService _SuperCreditosService;
        private readonly ITrustonicService _TrustonicService;
        private readonly IDataCultrService _DataCultrService;
        private readonly ICreditInfoService _CreditInfoService;
        private readonly IDataCultrTabletService _DataCultrTabletService;
        private readonly IPayTriggerService _PayTriggerService;
        private readonly IKnoxGuardService _KnoxGuardService;
        protected readonly IUnitOfWork _unitOfWork;
        #endregion

        #region Constructor
        public MultiCandadoService(IEntityBaseRepository<CreDispositivo> CreDispositivo
                                 , IEntityBaseRepository<CreCandado> CreCandado
                                 , ISafeUEMService SafeUEMService
                                 , ISuperCreditosService SuperCreditosService
                                 , ITrustonicService TrustonicService
                                 , IDataCultrService DataCultrService
                                 , ICreditInfoService CreditInfoService
                                 , IDataCultrTabletService DataCultrTabletService
                                 , IPayTriggerService PayTriggerService
                                 , IKnoxGuardService KnoxGuardService
                                 , IUnitOfWork UnitOfWork)
        {
            _CreCandado = CreCandado;
            _CreDispositivo = CreDispositivo;
            _SafeUEMService = SafeUEMService;
            _SuperCreditosService = SuperCreditosService;
            _TrustonicService = TrustonicService;
            _DataCultrService = DataCultrService;
            _CreditInfoService = CreditInfoService;
            _DataCultrTabletService = DataCultrTabletService;
            _PayTriggerService = PayTriggerService;
            _KnoxGuardService = KnoxGuardService;
            _unitOfWork = UnitOfWork;
            Configuration = new HttpConfiguration();
            Request = new HttpRequestMessage();
        }

        public MultiCandadoService()
        {
            _SafeUEMService = new SafeUEMService();
            _TrustonicService = new TrustonicService(null, null, null, null);
            _SuperCreditosService = new SuperCreditosService();
            _DataCultrService = new DataCultrService(null,null,null,null);
            _CreditInfoService = new CreditInfoService();
            _DataCultrTabletService = new DataCultrTabletService(null, null, null, null,null);
            _PayTriggerService = new PayTriggerService(null, null, null, null);
            _KnoxGuardService = new KnoxGuardService(null,null,null,null);
            Configuration = new HttpConfiguration();
            Request = new HttpRequestMessage();
        }

        #endregion


        #region Actions
        public async Task<HttpResponseMessage> GetQR(int idCandado)
        {
            CreCandado creCandado = _CreCandado.GetSingle(x => x.Activo && x.QR && x.Id==idCandado);

            if (creCandado == null)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
            }

            return Request.CreateResponse(HttpStatusCode.OK, new { QRCode = creCandado?.QRImagen });
        }

        public async Task<HttpResponseMessage> Lock(string imei, int creditoId, int? UserId = 1)
        {
            try
            {
                imei = ValidateIMEI(imei);
                CreDispositivo creDispositivo = GetCreDispositivo(imei, creditoId);
                HttpResponseMessage responseHttp = null;

                if (creDispositivo == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                }

                switch (creDispositivo.Candado.Id)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = await _SuperCreditosService.OnlineLock(imei, UserId);
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.OnlineLock(imei, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = await _DataCultrService.OnlineUnLock(imei, DateTime.Now.AddMinutes(3));
                        break;
                    case IdCandadoPayTriggerAndroid:
                        var siguenteAmortizacion = _CreditInfoService.SiguienteAmortizacionPendiente(creditoId);
                        decimal nextRepayAmount = siguenteAmortizacion.SaldoPendienteCapital + siguenteAmortizacion.SaldoPendienteIntereses;
                        var changeRepaymentParams = new PayTriggerChangeRepaymentParamsVM(imei, nextRepayAmount, 0, Convert.ToInt32(siguenteAmortizacion.Idx),
                                                                                          creDispositivo.Credito.TotalCredito, DateTime.Now.AddMinutes(5),
                                                                                          creDispositivo.Credito.Cliente.Telefono, creDispositivo.Credito.SemanasPlazo, UserId.Value,
                                                                                          string.Empty);
                        responseHttp = await _PayTriggerService.ChangeRepaymentStatus(changeRepaymentParams);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.Relock(imei, DateTime.Now.AddMinutes(3), UserId);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = await _DataCultrTabletService.Lock(imei, UserId);
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace +"|imei:"+imei+"|IdCredito:"+ creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }

        public async Task<HttpResponseMessage> Lock(ERPContext _context, string imei, int creditoId, int? UserId = 1)
        {
            try
            {
                imei = ValidateIMEI(imei);
                CreDispositivo creDispositivo = GetCreDispositivo(_context, imei, creditoId);
                HttpResponseMessage responseHttp = null;

                if (creDispositivo == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                }

                switch (creDispositivo.Candado.Id)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = await _SuperCreditosService.OnlineLock(imei, UserId);
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.OnlineLock(_context,imei, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = await _DataCultrService.OnlineUnLock(_context, imei, DateTime.Now.AddMinutes(3));
                        break;
                    case IdCandadoPayTriggerAndroid:
                        var siguenteAmortizacion = _CreditInfoService.SiguienteAmortizacionPendiente(creditoId);
                        decimal nextRepayAmount = siguenteAmortizacion.SaldoPendienteCapital + siguenteAmortizacion.SaldoPendienteIntereses;
                        var changeRepaymentParams = new PayTriggerChangeRepaymentParamsVM(imei, nextRepayAmount, 0, Convert.ToInt32(siguenteAmortizacion.Idx),
                                                                                          creDispositivo.Credito.TotalCredito, DateTime.Now.AddMinutes(5),
                                                                                          creDispositivo.Credito.Cliente.Telefono, creDispositivo.Credito.SemanasPlazo, UserId.Value,
                                                                                          string.Empty);
                        responseHttp = await _PayTriggerService.ChangeRepaymentStatus(_context, changeRepaymentParams);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.Relock(_context,imei, DateTime.Now.AddMinutes(3), UserId);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = await _DataCultrTabletService.Lock(_context,imei, UserId);
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace  + "|imei:" + imei + "|IdCredito:" + creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }


        public async Task<HttpResponseMessage> Unlock(string imei, int creditoId, int? UserId = 1)
        {
            try
            {
                imei = ValidateIMEI(imei);
                CreDispositivo creDispositivo = GetCreDispositivo(imei, creditoId);
                HttpResponseMessage responseHttp = null;

                if (creDispositivo == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                }

                switch (creDispositivo.Candado.Id)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = await _SuperCreditosService.OnlineUnLock(imei, UserId);
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.OnlineUnLock(imei, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        var lockDate = GetNextDateDataCultr(imei,creditoId,creDispositivo);
                        responseHttp = await _DataCultrService.OnlineUnLock(imei, lockDate);
                        break;
                    case IdCandadoPayTriggerAndroid:
                        var changeRepaymentParams = MapToPayTriggerChangeRepaymentParamsVM(imei,creditoId,UserId.Value,creDispositivo);
                        responseHttp = await _PayTriggerService.ChangeRepaymentStatus(changeRepaymentParams);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.Relock(imei, Convert.ToDateTime(GetNextLockDate(imei, creditoId, creDispositivo)), UserId);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = await _DataCultrTabletService.Unlock(imei, UserId);
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace + "|imei:" + imei + "|IdCredito:" + creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }

        public async Task<HttpResponseMessage> Unlock(ERPContext _context, string imei, int creditoId, int? UserId = 1)
        {
            try
            {
                imei = ValidateIMEI(imei);
                CreDispositivo creDispositivo = GetCreDispositivo(_context, imei, creditoId);
                HttpResponseMessage responseHttp = null;

                if (creDispositivo == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                }

                switch (creDispositivo.Candado.Id)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = await _SuperCreditosService.OnlineUnLock(imei, UserId);
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.OnlineUnLock(_context,imei, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        var lockDate = GetNextDateDataCultr(imei, creditoId, creDispositivo);
                        responseHttp = await _DataCultrService.OnlineUnLock(_context, imei, lockDate);
                        break;
                    case IdCandadoPayTriggerAndroid:
                        var changeRepaymentParams = MapToPayTriggerChangeRepaymentParamsVM(imei, creditoId, UserId.Value, creDispositivo);
                        responseHttp = await _PayTriggerService.ChangeRepaymentStatus(_context, changeRepaymentParams);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.Relock(_context,imei,Convert.ToDateTime(GetNextLockDate(imei, creditoId, creDispositivo)), UserId);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = await _DataCultrTabletService.Unlock(_context,imei, UserId);
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message +"|"+ ex.StackTrace + "|imei:" + imei + "|IdCredito:" + creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }


        public async Task<HttpResponseMessage> Search(string imei, int creditoId, int? UserId = 1,int? idCandado=null)
        {
            try
            {
                imei = ValidateIMEI(imei);
                int? idCandadoAsociado = null;
                HttpResponseMessage responseHttp = null;

                if (idCandado == null)
                {
                    CreDispositivo creDispositivo = GetCreDispositivo(imei, creditoId);
                    if (creDispositivo == null)
                    {
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                    }
                    idCandadoAsociado = creDispositivo.Candado.Id;
                }
                else
                {
                    idCandadoAsociado = idCandado;
                }


                switch (idCandadoAsociado.Value)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = await _SuperCreditosService.Search(imei, UserId);
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.Search(imei, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = await _DataCultrService.Search(imei, UserId);
                        /*Se valida si se encontró el dispositivo en plataforma*/
                        if (responseHttp.IsSuccessStatusCode)
                        {
                            /*Se busca si el dispositivo tiene activo el AutoLock, sino lo tiene activo hay que activar primer AutoLock*/
                            var responseHttpSearchAutoLock = await _DataCultrService.SearchForAutoLock(imei, UserId);
                            if (responseHttpSearchAutoLock.StatusCode == HttpStatusCode.NotFound)
                            {
                                 await _DataCultrService.EnableFirstAutoLock(imei, UserId);
                            }
                        }
                        break;
                    case IdCandadoPayTriggerAndroid:
                        responseHttp = await _PayTriggerService.Search(imei, UserId);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.Search(imei, UserId);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = await _DataCultrTabletService.Search(imei, UserId);
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace + "|imei:" + imei + "|IdCredito:" + creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }

        public async Task<HttpResponseMessage> SearchForEnroll(string imei, int creditoId, int? UserId = 1, int? idCandado = null)
        {
            try
            {
                imei = ValidateIMEI(imei);
                int? idCandadoAsociado = null;
                HttpResponseMessage responseHttp = null;

                if (idCandado == null)
                {
                    CreDispositivo creDispositivo = GetCreDispositivo(imei, creditoId);
                    if (creDispositivo == null)
                    {
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                    }
                    idCandadoAsociado = creDispositivo.Candado.Id;
                }
                else
                {
                    idCandadoAsociado = idCandado;
                }


                switch (idCandadoAsociado.Value)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = await _SuperCreditosService.SearchForEnroll(imei, UserId);
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.SearchForEnroll(imei, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = await _DataCultrService.SearchForEnroll(imei, UserId);
                        break;
                    case IdCandadoPayTriggerAndroid:
                        responseHttp = await _PayTriggerService.SearchForEnroll(imei, UserId);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.SearchForEnroll(imei, UserId);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = await _DataCultrTabletService.SearchForEnroll(imei, UserId);
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace + "|imei:" + imei + "|IdCredito:" + creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }


        public async Task<HttpResponseMessage> Unenroll(string imei, int creditoId, int? UserId = 1)
        {
            try
            {
                imei = ValidateIMEI(imei);
                CreDispositivo creDispositivo = GetCreDispositivo(imei, creditoId);
                HttpResponseMessage responseHttp = null;
                string nombreCandado = string.Empty;

                if (creDispositivo == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                }

                switch (creDispositivo.Candado.Id)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = await _SuperCreditosService.Unenroll(imei, UserId);
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.Unenroll(imei, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = await _DataCultrService.Unenroll(imei, UserId);
                        break;
                    case IdCandadoPayTriggerAndroid:
                        responseHttp = await _PayTriggerService.RemoveDeviceLock(imei, UserId);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.Unenroll(imei, UserId);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = await _DataCultrTabletService.Unenroll(imei, UserId);
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace + "|imei:" + imei + "|IdCredito:" + creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }

        public async Task<HttpResponseMessage> Unenroll(ERPContext _context, string imei, int creditoId, int? UserId = 1)
        {
            try
            {
                imei = ValidateIMEI(imei);
                CreDispositivo creDispositivo = GetCreDispositivo(_context, imei, creditoId);
                HttpResponseMessage responseHttp = null;
                string nombreCandado = string.Empty;

                if (creDispositivo == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                }

                switch (creDispositivo.Candado.Id)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = await _SuperCreditosService.Unenroll(imei, UserId);
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.Unenroll(_context,imei, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = await _DataCultrService.Unenroll(_context, imei, UserId);
                        break;
                    case IdCandadoPayTriggerAndroid:
                        responseHttp = await _PayTriggerService.RemoveDeviceLock(_context, imei, UserId);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.Unenroll(_context,imei, UserId);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = await _DataCultrTabletService.Unenroll(_context,imei, UserId);
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace + "|imei:" + imei + "|IdCredito:" + creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }

        public async Task<HttpResponseMessage> Message(string imei, int creditoId, string message, int? UserId = 1)
        {
            try
            {
                imei = ValidateIMEI(imei);
                CreDispositivo creDispositivo = GetCreDispositivo(imei, creditoId);
                HttpResponseMessage responseHttp = null;

                if (creDispositivo == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                }

                switch (creDispositivo.Candado.Id)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de message");
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.Message(new ViewModels.Trustonic.TrustonicMessageVM() { imei = imei, Message = message }, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de message");
                        break;
                    case IdCandadoPayTriggerAndroid:
                        responseHttp = await _PayTriggerService.PushMessage(imei, message,PayTriggerPushType.PopUp, UserId);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.Message(imei, message, creDispositivo.Credito.Cliente.Telefono, UserId.Value);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de message");
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace + "|imei:" + imei + "|IdCredito:" + creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }

        public async Task<HttpResponseMessage> Message(ERPContext _context, string imei, int creditoId, string message, int? UserId = 1)
        {
            try
            {
                imei = ValidateIMEI(imei);
                CreDispositivo creDispositivo = GetCreDispositivo(_context, imei, creditoId);
                HttpResponseMessage responseHttp = null;

                if (creDispositivo == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                }

                switch (creDispositivo.Candado.Id)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de message");
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.Message(_context,new ViewModels.Trustonic.TrustonicMessageVM() { imei = imei, Message = message }, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de message");
                        break;
                    case IdCandadoPayTriggerAndroid:
                        responseHttp = await _PayTriggerService.PushMessage(_context, imei, message, PayTriggerPushType.PopUp, UserId);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.Message(_context,imei,message,creDispositivo.Credito.Cliente.Telefono, UserId.Value);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de message");
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace + "|imei:" + imei + "|IdCredito:" + creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }


        public async Task<HttpResponseMessage> Enroll(string imei, int idCandado, int? UserId = 1)
        {
            try
            {
                imei = ValidateIMEI(imei);
                HttpResponseMessage responseHttp = null;
                CreCandado creCandado = _CreCandado.GetSingle(x => x.Id == idCandado && x.Activo);

                if (creCandado == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                }

                switch (creCandado.Id)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de enroll");
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.UploadDevices(imei);
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de enroll");
                        break;
                    case IdCandadoPayTriggerAndroid:
                        responseHttp = await _PayTriggerService.PreEnroll(imei, DateTime.Now.AddDays(1));
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.UploadDevice(imei, UserId.Value);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de enroll");
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace + "|imei:" + imei + "|IdCandado:" + idCandado, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }

        }

        public async Task<HttpResponseMessage> EnrollmentStatus(string uploadID, int idCandado, int? UserId = 1)
        {
            try
            {
                HttpResponseMessage responseHttp = null;

                switch (idCandado)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de enrollment estatus");
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.UploadStatus(Convert.ToInt32(uploadID));
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de de enrollment estatus");
                        break;
                    case IdCandadoPayTriggerAndroid:
                        responseHttp = await _PayTriggerService.EnrollmentStatus(uploadID, UserId.Value);
                        break;
                    case IdCandadoKnoxGuardAndroid:
                        responseHttp = await _KnoxGuardService.UploadStatus(uploadID, UserId.Value);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.ServiceUnavailable, ErrorMultiCandado + "El candado no cuenta con servicio de enroll");
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace + "|UploadID:" + uploadID + "|IdCandado:" + idCandado, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorMultiCandado + "Enrollment status");
            }
        }

        public async Task<HttpResponseMessage> DeviceInfo(string imei, int creditoId, int? UserId = 1, int? idCandado = null)
        {
            try
            {
                imei = ValidateIMEI(imei);
                int? idCandadoAsociado = null;
                HttpResponseMessage responseHttp = null;

                if (idCandado == null)
                {
                    CreDispositivo creDispositivo = GetCreDispositivo(imei, creditoId);
                    if (creDispositivo == null)
                    {
                        return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorDispositivoNoEncontrado);
                    }
                    idCandadoAsociado = creDispositivo.Candado.Id;
                }
                else
                {
                    idCandadoAsociado = idCandado;
                }


                switch (idCandadoAsociado.Value)
                {
                    case IdCandadoSuperCreditosIOS:
                    case IdCandadoSuperCreditosAndroid:
                        responseHttp = await _SuperCreditosService.DeviceInfo(imei, UserId);
                        break;
                    case IdCandadoTrustonicAndroid:
                        responseHttp = await _TrustonicService.DeviceInfo(imei, UserId);
                        break;
                    case IdCandadoDataCultrAndroid:
                        responseHttp = await _DataCultrService.DeviceInfo(imei, UserId);
                        break;
                    case IdCandadoDataCultrTabletAndroid:
                        //responseHttp = await _DataCultrTabletService.SearchForEnroll(imei, UserId);
                        break;
                    default:
                        responseHttp = Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorCandadoNoEncontrado);
                        break;
                }

                return responseHttp;
            }
            catch (Exception ex)
            {
                Utilities.LogError(ErrorMultiCandado + ex.Message + "|" + ex.StackTrace + "|imei:" + imei + "|IdCredito:" + creditoId, UserId.Value, 0);
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, ErrorInformacionImei);
            }
        }

        #endregion

        #region privates

        private CreDispositivo GetCreDispositivo(string imei, int idCredito)
        {
            return _CreDispositivo.FindBy(x => (x.Estatus == EstatusDispositivo.Activo
                                                                || x.Estatus == EstatusDispositivo.Bloqueado
                                                                || x.Estatus == EstatusDispositivo.BloqueadoAdmin
                                                                || x.Estatus == EstatusDispositivo.EnBuro) 
                                                  && x.CreditoId_FK == idCredito && x.IMEI1.Trim().Contains(imei.Trim())).AsNoTracking()
                .OrderByDescending(x => x.Created_Date).FirstOrDefault();
        }

        private CreDispositivo GetCreDispositivo(ERPContext _context, string imei, int idCredito)
        {
            return _context.CreDispositivo.Where(x => (x.Estatus == EstatusDispositivo.Activo
                                                                || x.Estatus == EstatusDispositivo.Bloqueado
                                                                || x.Estatus == EstatusDispositivo.BloqueadoAdmin
                                                                || x.Estatus == EstatusDispositivo.EnBuro)
                                                  && x.CreditoId_FK == idCredito && x.IMEI1.Trim().Contains(imei.Trim())).AsNoTracking()
                .OrderByDescending(x => x.Created_Date).FirstOrDefault();
        }


        private string ValidateIMEI(string IMEI)
        {
            if (IMEI.Contains(","))
            {
                IMEI = IMEI.Split(',')[0];
            }
            return IMEI.Trim();
        }

        private PayTriggerChangeRepaymentParamsVM MapToPayTriggerChangeRepaymentParamsVM(string imei,int creditoId,int? UserId, CreDispositivo creDispositivo)
        {
            DateTime? nextRepayTime = DateTime.Now;
            int currentTerm = 1;
            decimal nextRepayAmount = 0;
            var siguenteAmortizacion = _CreditInfoService.SiguienteAmortizacionPendiente(creditoId);
            if (siguenteAmortizacion != null)
            {
                nextRepayAmount = siguenteAmortizacion.SaldoPendienteCapital + siguenteAmortizacion.SaldoPendienteIntereses;
                currentTerm = Convert.ToInt32(siguenteAmortizacion.Idx);
                nextRepayTime = siguenteAmortizacion.FechaVencim.AddDays(1);
            }

            nextRepayTime = AdjustNextDateByCreditStatus(creDispositivo.Credito.Estatus, nextRepayTime);

            return new PayTriggerChangeRepaymentParamsVM(imei, nextRepayAmount, 0, currentTerm,creDispositivo.Credito.TotalCredito, 
                                                         Convert.ToDateTime(nextRepayTime),creDispositivo.Credito.Cliente.Telefono, 
                                                         creDispositivo.Credito.SemanasPlazo, UserId.Value,string.Empty);
        }

        private DateTime? GetNextDateDataCultr(string imei, int creditoId, CreDispositivo creDispositivo)
        {
            var siguenteAmortizacion = _CreditInfoService.SiguienteAmortizacionPendiente(creditoId);
            DateTime? lockDate = null;

            lockDate = siguenteAmortizacion?.FechaVencim.AddDays(1);
            lockDate = AdjustNextDateByCreditStatus(creDispositivo.Credito.Estatus, lockDate);

            return lockDate;
        }

        private DateTime? GetNextLockDate(string imei, int creditoId, CreDispositivo creDispositivo)
        {
            var siguenteAmortizacion = _CreditInfoService.SiguienteAmortizacionPendiente(creditoId);
            DateTime? lockDate = null;

            lockDate = siguenteAmortizacion?.FechaVencim.AddDays(1);
            lockDate = AdjustNextDateByCreditStatus(creDispositivo.Credito.Estatus, lockDate);

            return lockDate;
        }


        private DateTime? AdjustNextDateByCreditStatus(EstatusCredito estatusCredito,DateTime? nextDate)
        {
            switch (estatusCredito)
            {
                case EstatusCredito.TerminadoCorrecto:
                case EstatusCredito.TerminadoCancelado:
                case EstatusCredito.TerminadoDevolucion:
                    return DateTime.Now.AddYears(1);
                default:
                    return nextDate;
            }
        }

        #endregion



    }
}
