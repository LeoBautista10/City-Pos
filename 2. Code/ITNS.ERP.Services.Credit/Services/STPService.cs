using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.STP;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.STP;
using ITNS.ERP.Services.Notification;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using static ITNS.ERP.Services.Credit.STP.STPService;

namespace ITNS.ERP.Services.Credit.STP
{
    public interface ISTPService
    {
        // Obtiene la cuenta clave de un crédito. Si el crédito no tiene una cuenta clave asociada,
        Task<HttpResponseMessage> GetCuentaClave(int CreditoId, int? UserId, int CompanyId);

        // Obtiene el saldo de la cuenta STP. Si no se proporciona una fecha, usa la fecha actual
        STPResponseSaldoCuentaVM GetSaldoCuenta(int? UserId, DateTime? FechaConsulta = null);

        // Obtines las operaciones enviadas o recibidas del día o históricas.Si no se proporciona una fecha, usa la fecha actual.
        STPResponseConciliacionVM GetConciliacion(int? UserId, STPTipoOrden TipoOrden, int Page = 0, DateTime? FechaConsulta = null);

        // Realiza el retorno de una orden de transferencia aceptada y acreditada en la cuenta del cliente.
        STPResponseRetornaOrdenVM RetornaOrden(int UserId, DateTime FechaOperacion, string InstitucionOperante, string ClaveRastreo, decimal Monto);

        // Obtines una lista de ordenes creadas o recibidas mediante Claves de rastreo.
        STPReponseConsultaOrdenes ConsultaOrdenes(int UserId, string ClaveRastreo, STPTipoOrden TipoOrden, DateTime? FechaOperacion = null);

        // Registra una sola orden de pago en STP para que pueda enviarse a Banxico.
        STPResponseRegistraOrden RegistraOrden(int UserId, string ConceptoPago, string CuentaBeneficiario, string InstitucionContraparte, decimal Monto
            , string NombreBeneficiario, string RfcCurpBeneficiario, string TipoCuentaBeneficiario, string Latitud, string Longitud);

        // Devuelve el detalle de la Carta Confirmación de Cuenta consultada en el día vigente. "Inhabilitada"
        object CartaConfirmacionCuenta(int UserId, string NumeroCuenta);

        //STPConciliacionResultadoVM GetConciliacion2(int? UserId, STPTipoOrden TipoOrden, int Page = 0, DateTime? FechaConsulta = null);

        List<STPConciliacionVM> GetConciliacionERP_STP(int? UserId, STPTipoOrden TipoOrden, int Page = 0, DateTime? FechaConsulta = null);

        List<STPConciliacionVM> GetConciliacionSTP_ERP(int? UserId, STPTipoOrden TipoOrden, int Page = 0, DateTime? FechaConsulta = null);

        bool? StatusServerPuente();
        bool? StatusServerPuente(ERPContext _context);
        bool? GetSaldoCuenta(ERPContext _context, int? UserId, DateTime? FechaConsulta = null);
        bool? GetSaldoCuenta(int? UserId);
        bool AddHistoricoConciliacion(int? UserId);
        bool? AddHistoricoConciliacion(ERPContext _context, int? UserId);
        bool AddConciliacion(int? UserId, string ClaveRastreo, string FechaOperacion, decimal Monto, int CreditoId);
        STPResponseHealthCheckVM HealthCheckApiPuente();

        /// <summary>
        /// Envía una notificacion por correo en caso de que se encuentre algunas de las  fallas en el Servidor Puente STP.
        /// </summary>
        /// <returns>
        /// No devuelve ningún valor.
        /// </returns>
        void NotifyIfServiceFails(bool IsProd);

        /// <summary>
        /// Actualiza el prefijo de las cuentas CLABE de todos los creditos.
        /// Las posiciones marcadas como "xxxx" en la CLABE representan el prefijo del cliente y seran reemplazadas.
        /// Ejemplo de CLABE antes: "646180xxxx00000006"
        /// Ejemplo de CLABE despues: "646180123400000006" (donde "1234" es el nuevo prefijo).
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se actualizaron correctamente, falso en caso contrario.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM UpdateClabePrefixClient(int ClientPrefix);

        /// <summary>
        ///   Actualiza la cuenta CLABE de un credito específico.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si se actualizo correctamente, falso en caso contrario.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM UpdateClabeByCredit(int CreditoId, string ClabeSTP);

        /// <summary>
        /// Verifica el estado de la API de STP.
        /// </summary>
        /// <returns>
        /// Devuelve <c>true</c> si la conexion es exitosa,<c>false</c> si la conexion falla,o <c>null</c> si no se puede determinar el estado.
        /// </returns>
        bool? StatusServer();

        /// <summary>
        /// Verifica la conectividad de la API de STP hacia nuestra API.
        /// </summary>
        /// <returns>
        /// Devuelve <c>true</c> si la conexion es exitosa,<c>false</c> si la conexion falla,o <c>null</c> si no se puede determinar el estado.
        /// </returns>
        bool? CheckApiConnectivity();
    }
    public class STPService : ApiController, ISTPService
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<Cre_STPSolicitudes> _CreSTPSolicitudesRepository;
        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly IEntityBaseRepository<Cre_STPConfig> _CreSTPConfigRepository;
        private readonly IEntityBaseRepository<Cre_STPLog> _CreSTPLogRepository;
        private readonly IEntityBaseRepository<Cre_STPHistoricoConsultaConciliacion> _CreSTPHistoricoConsultaConciliacionRepository;
        private readonly IEntityBaseRepository<Cre_STPConciliacion> _CreSTPConciliacionRepository;
        private readonly INotificationServices _NotificationServices;

        protected readonly IUnitOfWork _UnitOfWork;
        private readonly string _EstadoConfirmada = "CCO";
        private readonly string _EstadoLiquidado = "LQ";
        #endregion

        #region Constructor
        public STPService(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Cre_STPSolicitudes> CreSTPSolicitudesRepository
            , IEntityBaseRepository<CrePagos> CrePagosRepository
            , IEntityBaseRepository<Cre_STPConfig> CreSTPConfigRepository
            , IEntityBaseRepository<Cre_STPLog> CreSTPLogRepository
            , IEntityBaseRepository<Cre_STPHistoricoConsultaConciliacion> CreSTPHistoricoConsultaConciliacionRepository
            , IEntityBaseRepository<Cre_STPConciliacion> CreSTPConciliacionRepository
            , INotificationServices NotificationServices
            , IUnitOfWork unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreSTPSolicitudesRepository = CreSTPSolicitudesRepository;
            _CrePagosRepository = CrePagosRepository;
            _CreSTPConfigRepository = CreSTPConfigRepository;
            _CreSTPHistoricoConsultaConciliacionRepository = CreSTPHistoricoConsultaConciliacionRepository;
            _CreSTPConciliacionRepository = CreSTPConciliacionRepository;
            _NotificationServices = NotificationServices;
            _CreSTPLogRepository = CreSTPLogRepository;
            _UnitOfWork = unitOfWork;
            
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();

            ServicePointManager.ServerCertificateValidationCallback =
            new RemoteCertificateValidationCallback((sender, certificate, chain, sslPolicyErrors) => true);
        }

        public STPService()
        {
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();

            ServicePointManager.ServerCertificateValidationCallback =
            new RemoteCertificateValidationCallback((sender, certificate, chain, sslPolicyErrors) => true);
        }
        #endregion

        #region Actions
        public async Task<HttpResponseMessage> GetCuentaClave(int CreditoId, int? UserId, int CompanyId)
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlCuentaClave = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCuentaClave").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.CompanyId_FK == CompanyId);
                if (CreditoData == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Credito no existe");

                string CuentaClave = CreditoData.stpClabe;
                if (CuentaClave != null)
                    return Request.CreateResponse(HttpStatusCode.OK, CuentaClave);

                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlCuentaClave);
                var ResponseSTP = stp.GetSTP(CreditoId, UserId.Value);

                CreditoData.stpClabe = ResponseSTP;
                CreditoData.Modified_Date = DateTime.Now;
                CreditoData.Modified_User = UserId.Value;
                _UnitOfWork.Commit();
                return Request.CreateResponse(HttpStatusCode.OK, ResponseSTP);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}:{ex.Message}");
            }

        }
        public STPResponseSaldoCuentaVM GetSaldoCuenta(int? UserId, DateTime? FechaConsulta = null)
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlConsultaSaldo = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConsultaSaldo").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

                STPResponseSaldoCuentaVM SaldoCuenta = new STPResponseSaldoCuentaVM();
                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlConsultaSaldo);
                var ResponseSTP = stp.GetConsultaSaldo(UserId.Value, FechaConsulta);

                STPResponseSaldoCuentaVM responseSaldoCuenta = JsonConvert.DeserializeObject<STPResponseSaldoCuentaVM>(ResponseSTP.Content);
                if (responseSaldoCuenta.respuesta != null)
                    if (responseSaldoCuenta.respuesta.fecha != null)
                    {
                        var DateParsed = DateTime.ParseExact(responseSaldoCuenta.respuesta.fecha, "yyyyMMdd", CultureInfo.InvariantCulture);
                        responseSaldoCuenta.respuesta.fecha = DateParsed.ToString("yyyy-MMM-dd", new CultureInfo("es-MX"));
                    }
                    else { responseSaldoCuenta.respuesta.fecha = DateTime.Now.ToString("yyyy-MMM-dd", new CultureInfo("es-MX")); }
                SaldoCuenta.respuesta = responseSaldoCuenta.respuesta;

                return SaldoCuenta;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public STPResponseConciliacionVM GetConciliacion(int? UserId, STPTipoOrden TipoOrden, int Page = 0, DateTime? FechaConsulta = null)
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor; 
                var ApiUrlConciliacion = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConciliacion").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

                STPResponseConciliacionVM Conciliacion = new STPResponseConciliacionVM();
                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlConciliacion);
                var ResponseSTP = stp.GetConciliacion(UserId.Value, TipoOrden, Page, FechaConsulta);

                STPResponseConciliacionVM responseConciliacion = JsonConvert.DeserializeObject<STPResponseConciliacionVM>(ResponseSTP);

                return responseConciliacion;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public  bool AddHistoricoConciliacion(int? UserId)
        {
            var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
            var ApiUrlConciliacion = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConciliacion").Valor;
            var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
            int Page = 0;

            TimeZoneInfo zonaMexico = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time");
            DateTime FechaConsulta = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zonaMexico);

            STPTipoOrden TipoOrden = STPTipoOrden.R;
            try
            {

                if (FechaConsulta.DayOfWeek == DayOfWeek.Saturday || FechaConsulta.DayOfWeek == DayOfWeek.Sunday)
                {
                    if (FechaConsulta.DayOfWeek == DayOfWeek.Saturday)
                        FechaConsulta = FechaConsulta.Date.AddDays(2);

                    if (FechaConsulta.DayOfWeek == DayOfWeek.Sunday)
                        FechaConsulta = FechaConsulta.Date.AddDays(1);
                }

                List<STPConciliacionVM> ListConciliacion = new List<STPConciliacionVM>();
                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlConciliacion);

                int currentPage = Page;
                bool continuar = true;
                STPResponseConciliacionVM responseConciliacionSTP = new STPResponseConciliacionVM();

                while (continuar)
                {
                    var ResponseSTP = stp.GetConciliacion(UserId.Value, TipoOrden, currentPage, FechaConsulta);
                    var responseConciliacionSTPTemp = JsonConvert.DeserializeObject<STPResponseConciliacionVM>(ResponseSTP);

                    if (responseConciliacionSTPTemp?.datos != null)
                    {
                        responseConciliacionSTP.datos.AddRange(responseConciliacionSTPTemp.datos);
                        continuar = responseConciliacionSTPTemp.total >= 999;
                        currentPage++;
                    }
                    else
                    {
                        continuar = false;
                    }
                }
                if (responseConciliacionSTP.datos.Count() <= 0)
                    return false;

                var JsonResponse = JsonConvert.SerializeObject(responseConciliacionSTP.datos);
                Cre_STPHistoricoConsultaConciliacion HistoricoConsulta = new Cre_STPHistoricoConsultaConciliacion
                {
                    Info = JsonResponse,
                    FechaConsulta = DateTime.Now,

                    Created_User = UserId.Value,
                    Created_Date = DateTime.Now,
                };

                AddConcilicion(responseConciliacionSTP.datos,FechaConsulta);
                _CreSTPHistoricoConsultaConciliacionRepository.Add(HistoricoConsulta);
                _UnitOfWork.Commit();


                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }
        public bool? AddHistoricoConciliacion(ERPContext _context,int? UserId)
        {
            try
            {
                var ApiBase = _context.CreSTPConfig.FirstOrDefault(x => x.Nombre == "ApiBase2").Valor;
                var ApiUrlConciliacion = _context.CreSTPConfig.FirstOrDefault(x => x.Nombre == "ApiUrlConciliacion2").Valor;
                var ApiKey = EncryptionService.Decrypt(_context.CreSTPConfig.FirstOrDefault(x => x.Nombre == "ApiKey2").Valor);
                int Page = 0;

                TimeZoneInfo zonaMexico = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time");
                DateTime FechaConsulta = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zonaMexico);
                STPTipoOrden TipoOrden = STPTipoOrden.R;
                try
                {
                    if (FechaConsulta.DayOfWeek == DayOfWeek.Saturday || FechaConsulta.DayOfWeek == DayOfWeek.Sunday)
                    {
                        if (FechaConsulta.DayOfWeek == DayOfWeek.Saturday)
                            FechaConsulta = FechaConsulta.Date.AddDays(2);

                        if (FechaConsulta.DayOfWeek == DayOfWeek.Sunday)
                            FechaConsulta = FechaConsulta.Date.AddDays(1);
                    }


                    //if (FechaConsulta.DayOfWeek == DayOfWeek.Friday && FechaConsulta.Hour >= 18)
                    //{
                    //    FechaConsulta = FechaConsulta.Date.AddDays(3);
                    //}
                    //else if (FechaConsulta.DayOfWeek == DayOfWeek.Saturday || FechaConsulta.DayOfWeek == DayOfWeek.Sunday)
                    //{
                    //    if (FechaConsulta.DayOfWeek == DayOfWeek.Saturday)
                    //        FechaConsulta = FechaConsulta.Date.AddDays(2);

                    //    if (FechaConsulta.DayOfWeek == DayOfWeek.Sunday)
                    //        FechaConsulta = FechaConsulta.Date.AddDays(1);
                    //}
                    //else if (FechaConsulta.Hour >= 18)
                    //{
                    //    FechaConsulta = FechaConsulta.Date.AddDays(1);
                    //}

                    List<STPConciliacionVM> ListConciliacion = new List<STPConciliacionVM>();
                    STPs stp = new STPs(ApiKey, ApiBase, ApiUrlConciliacion);

                    int currentPage = Page;
                    bool continuar = true;
                    STPResponseConciliacionVM responseConciliacionSTP = new STPResponseConciliacionVM();

                    while (continuar)
                    {
                        var ResponseSTP = stp.GetConciliacion(UserId.Value, TipoOrden, currentPage, FechaConsulta);
                        var responseConciliacionSTPTemp = JsonConvert.DeserializeObject<STPResponseConciliacionVM>(ResponseSTP);

                        if (responseConciliacionSTPTemp?.datos != null)
                        {
                            responseConciliacionSTP.datos.AddRange(responseConciliacionSTPTemp.datos);
                            continuar = responseConciliacionSTPTemp.total >= 999;
                            currentPage++;
                        }
                        else
                        {
                            continuar = false;
                        }
                    }
                    if (responseConciliacionSTP.datos.Count() <= 0)
                        return false;

                    var JsonResponse = JsonConvert.SerializeObject(responseConciliacionSTP.datos);
                    Cre_STPHistoricoConsultaConciliacion HistoricoConsulta = new Cre_STPHistoricoConsultaConciliacion
                    {
                        Info = JsonResponse,
                        FechaConsulta = DateTime.Now,

                        Created_User = UserId.Value,
                        Created_Date = DateTime.Now,
                    };

                    AddConcilicion(_context, responseConciliacionSTP.datos, FechaConsulta);
                    _context.CreSTPHistoricoConsultaConciliacion.Add(HistoricoConsulta);
                    _context.SaveChanges();

                    return true;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
            catch (Exception)
            {

                return null;
            }

        }
        public bool AddConciliacion(int? UserId,string ClaveRastreo, string FechaOperacion,decimal Monto,int CreditoId)
        {
            try
            {
                DateTime DatetimeFechaOperacion = ConvertirAFecha(FechaOperacion);
                var CheckExist = _CreSTPConciliacionRepository.GetSingle(x => x.ClaveRastreo == ClaveRastreo && DbFunctions.TruncateTime(x.FechaOperacion) == DatetimeFechaOperacion.Date);
                if (CheckExist != null)
                {
                    if (CheckExist.MontoRecibidoConciliacionSTP != null)
                    {
                        decimal Diferencia = CheckExist.MontoRecibidoConciliacionSTP.Value - Monto;
                        CheckExist.EstatusConciliacion = Diferencia == 0 ? EstatusConciliacion.Exitosa : (Diferencia > 0 ? EstatusConciliacion.MontoExcedente : EstatusConciliacion.MontoFaltante);
                        CheckExist.MontoRecibidoTransaccion = Monto;

                        CheckExist.Modified_User = UserId.Value;
                        CheckExist.Modified_Date = DateTime.Now;
                        _UnitOfWork.Commit();
                        return true;
                    }
                }

                Cre_STPConciliacion STPConciliacion = new Cre_STPConciliacion
                {
                    ClaveRastreo = ClaveRastreo,
                    FechaOperacion = DatetimeFechaOperacion,
                    MontoRecibidoTransaccion = Monto,
                    EstatusConciliacion = EstatusConciliacion.NoReportado,
                    CreditoId_FK = CreditoId,

                    Created_Date = DateTime.Now,
                    Created_User = UserId.Value,
                };
                _CreSTPConciliacionRepository.Add(STPConciliacion);
                _UnitOfWork.Commit(); 
                return true;
            }
            catch (Exception)
            {

                return false;
            }

        }
        private void AddConcilicion(List<STPDatoVM> datos,DateTime FechaOperacion)
        {
            List<Cre_STPConciliacion> ListaConciliaciones = new List<Cre_STPConciliacion>();
            var DataCreSTPConciliacion = _CreSTPConciliacionRepository.All.Where(x => DbFunctions.TruncateTime(x.FechaOperacion) == FechaOperacion.Date).ToList();
            foreach (var Conciliacion in datos)
            {
                var CheckExist = DataCreSTPConciliacion.FirstOrDefault(x => x.ClaveRastreo == Conciliacion.claveRastreo);
                if (CheckExist != null)
                {
                    if (CheckExist.MontoRecibidoConciliacionSTP != null)
                        continue;

                    if (CheckExist.MontoRecibidoTransaccion != null)
                    {
                        decimal Diferencia = CheckExist.MontoRecibidoTransaccion.Value - Conciliacion.monto;
                        CheckExist.EstatusConciliacion = Diferencia == 0 ? EstatusConciliacion.Exitosa : (Diferencia > 0 ? EstatusConciliacion.MontoFaltante : EstatusConciliacion.MontoExcedente);
                        CheckExist.MontoRecibidoConciliacionSTP = Conciliacion.monto;

                        CheckExist.Modified_User = 1;
                        CheckExist.Modified_Date = DateTime.Now;
                    }
                    continue;
                }

                Cre_STPConciliacion STPConciliacion = new Cre_STPConciliacion
                {
                    ClaveRastreo = Conciliacion.claveRastreo,
                    FechaOperacion = ConvertirAFecha(Conciliacion.fechaOperacion),
                    MontoRecibidoConciliacionSTP = Conciliacion.monto,
                    EstatusConciliacion = EstatusConciliacion.NoReportado,
                    

                    Created_Date = DateTime.Now,
                    Created_User = 1,
                };
                ListaConciliaciones.Add(STPConciliacion);
            }
            _CreSTPConciliacionRepository.AddRange(ListaConciliaciones);
            _UnitOfWork.Commit();
        }
        private void AddConcilicion(ERPContext _context,List<STPDatoVM> datos, DateTime FechaOperacion)
        {
            List<Cre_STPConciliacion> ListaConciliaciones = new List<Cre_STPConciliacion>();
            var DataCreSTPConciliacion = _context.CreSTPConciliacion.Where(x => DbFunctions.TruncateTime(x.FechaOperacion) == FechaOperacion.Date).ToList();
            foreach (var Conciliacion in datos)
            {
                var CheckExist = DataCreSTPConciliacion.FirstOrDefault(x => x.ClaveRastreo == Conciliacion.claveRastreo);
                if (CheckExist != null)
                {
                    if (CheckExist.MontoRecibidoConciliacionSTP != null)
                        continue;

                    if (CheckExist.MontoRecibidoTransaccion != null)
                    {
                        decimal Diferencia = CheckExist.MontoRecibidoTransaccion.Value - Conciliacion.monto;
                        CheckExist.EstatusConciliacion = Diferencia == 0 ? EstatusConciliacion.Exitosa : (Diferencia > 0 ? EstatusConciliacion.MontoFaltante : EstatusConciliacion.MontoExcedente);
                        CheckExist.MontoRecibidoConciliacionSTP = Conciliacion.monto;

                        CheckExist.Modified_User = 1;
                        CheckExist.Modified_Date = DateTime.Now;
                    }
                    continue;
                }

                int? CreditoId = _context.CreCredito.FirstOrDefault(x => x.stpClabe == Conciliacion.cuentaBeneficiario)?.Id;

                Cre_STPConciliacion STPConciliacion = new Cre_STPConciliacion
                {
                    ClaveRastreo = Conciliacion.claveRastreo,
                    FechaOperacion = ConvertirAFecha(Conciliacion.fechaOperacion),
                    MontoRecibidoConciliacionSTP = Conciliacion.monto,
                    EstatusConciliacion = EstatusConciliacion.NoReportado,
                    CreditoId_FK = CreditoId,

                    Created_Date = DateTime.Now,
                    Created_User = 1,
                };
                ListaConciliaciones.Add(STPConciliacion);
            }
            _context.Set<Cre_STPConciliacion>().AddRange(ListaConciliaciones);
            _context.SaveChanges();
        }


        //public STPConciliacionResultadoVM GetConciliacion2(int? UserId, STPTipoOrden TipoOrden, int Page = 0, DateTime? FechaConsulta = null)
        //{
        //    try
        //    {
        //        STPResponseConciliacionVM Conciliacion = new STPResponseConciliacionVM();
        //        STPs stp = new STPs(_ApiKey, _ApiBase, _ApiUrlConciliacion);
        //        var ResponseSTP = stp.GetConciliacion(UserId.Value, TipoOrden, Page, FechaConsulta);

        //        STPResponseConciliacionVM responseConciliacion = JsonConvert.DeserializeObject<STPResponseConciliacionVM>(ResponseSTP);
        //        var STPData = responseConciliacion.datos
        //            .GroupBy(x => x.estado)
        //            .ToDictionary(
        //                g => g.Key,
        //                g => new STPEstadoResumenVM
        //                {
        //                    DescripcionEstado = CatalogoEstados(g.Key),
        //                    SumaMontos = g.Sum(x => x.monto),
        //                    Cantidad = g.Count(),
        //                    MontoMaximo = g.Max(x => x.monto),
        //                    MontoMinimo = g.Min(x => x.monto),
        //                }
        //            );
        //        if (FechaConsulta == null)
        //            FechaConsulta = DateTime.Now;

        //        var DataSolcitudes = _CreSTPSolicitudesRepository.All
        //            .Where(x => DbFunctions.TruncateTime(x.FechaOperacion) >= DbFunctions.TruncateTime(FechaConsulta.Value) && x.Pagada);

        //        decimal? AmountsPaidSolicitudes = DataSolcitudes.Sum(x => x.Monto);
        //        int? CantidadPagosConfirmadosSolicitudes = DataSolcitudes.Count();



        //        DateTime CutOffDate = FechaConsulta.Value.Date.AddHours(18);
        //        DateTime PreviousDaycutoffDate = FechaConsulta.Value.AddDays(-1).Date.AddHours(18);
        //        DayOfWeek Day = FechaConsulta.Value.Date.DayOfWeek;
        //        if (Day == DayOfWeek.Monday || Day == DayOfWeek.Sunday || Day == DayOfWeek.Saturday)
        //        {
        //            int daysToSubtract = (Day == DayOfWeek.Monday) ? 3 : (Day == DayOfWeek.Sunday) ? 2 : 1;
        //            PreviousDaycutoffDate = FechaConsulta.Value.AddDays(-daysToSubtract).Date.AddHours(18);


        //        }
        //        if (Day == DayOfWeek.Friday || Day == DayOfWeek.Saturday || Day == DayOfWeek.Sunday)
        //        {
        //            CutOffDate = FechaConsulta.Value.AddDays(1 + ((int)DayOfWeek.Monday - (int)Day + 7) % 7)
        //                                            .Date.AddHours(18);
        //        }


        //        var DatosCrePagos = _CrePagosRepository.All
        //            .Where(x => x.FechaPago >= PreviousDaycutoffDate && x.FechaPago <= CutOffDate).ToList();



        //        decimal? AmountsPaidCrePagos = DatosCrePagos.Sum(x => (decimal?)x.MontoPago);
        //        int? CantidadPagosConfirmadosCrepagos = DatosCrePagos.Count();

        //        var DataEstadoConfirmadoSTP = responseConciliacion.datos.Where(x => x.estado == _EstadoConfirmada);
        //        var AmountsPaidSTP = STPData.FirstOrDefault(x => x.Key == _EstadoConfirmada).Value.SumaMontos;
        //        int? CantidadPagosConfirmadosSTP = DataEstadoConfirmadoSTP.Count();


        //        var conciliacionResultado = new STPConciliacionResultadoVM
        //        {
        //            FechaConsulta = FechaConsulta.Value,
        //            MontoSolicitudes = AmountsPaidSolicitudes,
        //            CantidadPagosConfirmadosSolicitudes = CantidadPagosConfirmadosSolicitudes,
        //            MontoCrePagos = AmountsPaidCrePagos,
        //            CantidadPagosConfirmadosCrePagos = CantidadPagosConfirmadosCrepagos,
        //            MontoSTP = (decimal)AmountsPaidSTP,
        //            CantidadPagosConfirmadosSTP = CantidadPagosConfirmadosSTP,
        //            Diferencia = AmountsPaidSolicitudes - (decimal)AmountsPaidSTP,
        //            EstadoConciliacion = AmountsPaidSolicitudes == (decimal)AmountsPaidSTP
        //            ? STPEstadoConciliacion.Conciliado
        //            : STPEstadoConciliacion.Diferencia_Detectada,
        //            EstadosResumen = STPData
        //        };

        //        return conciliacionResultado;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}

        public List<STPConciliacionVM> GetConciliacionERP_STP(int? UserId, STPTipoOrden TipoOrden, int Page = 0, DateTime? FechaConsulta = null)
        {
            var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
            var ApiUrlConciliacion = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConciliacion").Valor;
            var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

            try
            {

                if (!FechaConsulta.HasValue)
                    FechaConsulta = DateTime.Now.Date;

                if (FechaConsulta.Value.DayOfWeek == DayOfWeek.Friday && FechaConsulta.Value.Hour >= 18)
                {
                    FechaConsulta = FechaConsulta.Value.Date.AddDays(3);
                }
                else if (FechaConsulta.Value.DayOfWeek == DayOfWeek.Saturday || FechaConsulta.Value.DayOfWeek == DayOfWeek.Sunday)
                {
                    if (FechaConsulta.Value.DayOfWeek == DayOfWeek.Saturday)
                        FechaConsulta = FechaConsulta.Value.Date.AddDays(2);

                    if (FechaConsulta.Value.DayOfWeek == DayOfWeek.Sunday)
                        FechaConsulta = FechaConsulta.Value.Date.AddDays(1);  
                }
                else if (FechaConsulta.Value.Hour >= 18)
                {
                    FechaConsulta = FechaConsulta.Value.Date.AddDays(1);
                }

                List<STPConciliacionVM> ListConciliacion = new List<STPConciliacionVM>();
                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlConciliacion);

                int currentPage = Page;
                bool continuar = true;
                STPResponseConciliacionVM responseConciliacionSTP = new STPResponseConciliacionVM();

                while (continuar)
                {
                    var ResponseSTP = stp.GetConciliacion(UserId.Value, TipoOrden, currentPage, FechaConsulta);
                    var responseConciliacionSTPTemp = JsonConvert.DeserializeObject<STPResponseConciliacionVM>(ResponseSTP);

                    if (responseConciliacionSTPTemp?.datos != null)
                    {
                        responseConciliacionSTP.datos.AddRange(responseConciliacionSTPTemp.datos);
                        continuar = responseConciliacionSTPTemp.total >= 999;
                        currentPage++;
                    }
                    else
                    {
                        continuar = false;
                    }
                }
                var DataSolcitudes = _CreSTPSolicitudesRepository.All
                    .Where(x => DbFunctions.TruncateTime(x.FechaOperacion) >= DbFunctions.TruncateTime(FechaConsulta.Value) && x.Pagada);

                foreach (var Solicitud in DataSolcitudes)
                {
                    var Conciliacion = responseConciliacionSTP.datos.
                        Where(x => ConvertirAFecha(x.fechaOperacion) == Solicitud.FechaOperacion 
                        && x.claveRastreo == Solicitud.ClaveRastreo
                        && x.idEF == Solicitud.IdSTP 
                        && x.cuentaBeneficiario == Solicitud.ClabeSTP).ToList();
                    decimal Diferencia = Solicitud.Monto.Value - Conciliacion.Sum(x => x.monto);
                    if (Conciliacion.Count > 1)
                    {
                        var xd = Conciliacion.Select(x => x.estado);
                        string Estados = string.Join(", ", Conciliacion.Select(x => x.estado));

                        ListConciliacion.Add(
                            new STPConciliacionVM 
                            { 
                                FechaTransaccion = Solicitud.FechaOperacion, 
                                ClaveRastreo = Solicitud.ClaveRastreo, 
                                Monto = Solicitud.Monto.Value, 
                                MontoReportadoSTP = Conciliacion.Sum(x => x.monto), 
                                Aplicado = null,
                                Estado = Estados,
                                Conciliacion = TipoConciliacion.MultipleCoincidencia,
                                Diferencia = Diferencia,
                            });

                    }
                    else if (Conciliacion.Count == 1)
                    {
                        string Estado = Conciliacion.FirstOrDefault().estado;
                        bool Aplicado = false;
                        if (Estado == _EstadoConfirmada)
                            Aplicado = true;

                        ListConciliacion.Add(
                            new STPConciliacionVM
                            {
                                FechaTransaccion = Solicitud.FechaOperacion,
                                ClaveRastreo = Solicitud.ClaveRastreo,
                                Monto = Solicitud.Monto.Value,
                                MontoReportadoSTP = Conciliacion.Sum(x => x.monto),
                                Aplicado = Aplicado,
                                Estado = Estado,
                                Conciliacion = Diferencia == 0
                                    ? TipoConciliacion.Exitosa
                                    : Diferencia > 0
                                        ? TipoConciliacion.MontoFaltante
                                        : TipoConciliacion.MontoExcedente,
                                Diferencia = Diferencia
                            });

                    }
                    else
                    {

                        ListConciliacion.Add( 
                            new STPConciliacionVM 
                            { 
                                FechaTransaccion = Solicitud.FechaOperacion, 
                                ClaveRastreo = Solicitud.ClaveRastreo, 
                                Monto = Solicitud.Monto.Value, 
                                MontoReportadoSTP = null, 
                                Aplicado = false, 
                                Estado = null, 
                                Conciliacion = TipoConciliacion.NoReportado,
                                Diferencia = null,
                            });
                    }
                }

                return ListConciliacion;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<STPConciliacionVM> GetConciliacionSTP_ERP(int? UserId, STPTipoOrden TipoOrden, int Page = 0, DateTime? FechaConsulta = null)
        {
            var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
            var ApiUrlConciliacion = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConciliacion").Valor;
            var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

            try
            {

                if (!FechaConsulta.HasValue)
                    FechaConsulta = DateTime.Now.Date;

                if (FechaConsulta.Value.DayOfWeek == DayOfWeek.Friday && FechaConsulta.Value.Hour >= 18)
                {
                    FechaConsulta = FechaConsulta.Value.Date.AddDays(3);
                }
                else if (FechaConsulta.Value.DayOfWeek == DayOfWeek.Saturday || FechaConsulta.Value.DayOfWeek == DayOfWeek.Sunday)
                {
                    if (FechaConsulta.Value.DayOfWeek == DayOfWeek.Saturday)
                        FechaConsulta = FechaConsulta.Value.Date.AddDays(2);

                    if (FechaConsulta.Value.DayOfWeek == DayOfWeek.Sunday)
                        FechaConsulta = FechaConsulta.Value.Date.AddDays(1);
                }
                else if (FechaConsulta.Value.Hour >= 18)
                {
                    FechaConsulta = FechaConsulta.Value.Date.AddDays(1);
                }

                List<STPConciliacionVM> ListConciliacion = new List<STPConciliacionVM>();
                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlConciliacion);

                int currentPage = Page;
                bool continuar = true;
                STPResponseConciliacionVM responseConciliacionSTP = new STPResponseConciliacionVM();

                while (continuar)
                {
                    var ResponseSTP = stp.GetConciliacion(UserId.Value, TipoOrden, currentPage, FechaConsulta);
                    var responseConciliacionSTPTemp = JsonConvert.DeserializeObject<STPResponseConciliacionVM>(ResponseSTP);

                    if (responseConciliacionSTPTemp?.datos != null)
                    {
                        responseConciliacionSTP.datos.AddRange(responseConciliacionSTPTemp.datos);
                        continuar = responseConciliacionSTPTemp.total >= 999;
                        currentPage++;
                    }
                    else
                    {
                        continuar = false;
                    }
                }
                var DataSolcitudes = _CreSTPSolicitudesRepository.All
                    .Where(x => DbFunctions.TruncateTime(x.FechaOperacion) >= DbFunctions.TruncateTime(FechaConsulta.Value) && x.Pagada).ToList();

                var ConciliacionesSTP = responseConciliacionSTP.datos.Where(x=>x.estado == _EstadoConfirmada || x.estado == _EstadoLiquidado).ToList();

                foreach (var Conciliacion in ConciliacionesSTP)
                {
                    var Solicitud = DataSolcitudes.Where(x => x.FechaOperacion == ConvertirAFecha(Conciliacion.fechaOperacion)
                    && x.ClaveRastreo == Conciliacion.claveRastreo
                    && x.IdSTP == Conciliacion.idEF
                    && x.ClabeSTP == Conciliacion.cuentaBeneficiario).ToList();


                    decimal Diferencia = Conciliacion.monto - Solicitud.Sum(x => x.Monto.Value);
                    if (Solicitud.Count > 1)
                    {
                        //var xd = Conciliacion.Select(x => x.estado);
                        //string Estados = string.Join(", ", Conciliacion.Select(x => x.estado));

                        ListConciliacion.Add(
                            new STPConciliacionVM
                            {
                                FechaTransaccion = ConvertirAFecha(Conciliacion.fechaOperacion),
                                ClaveRastreo = Conciliacion.claveRastreo,
                                Monto = Conciliacion.monto,
                                MontoReportadoSTP = Solicitud.Sum(x => x.Monto.Value),
                                Aplicado = null,
                                Estado = Conciliacion.estado,
                                Conciliacion = TipoConciliacion.MultipleCoincidencia,
                                Diferencia = Diferencia,
                            });

                    }
                    else if (Solicitud.Count == 1)
                    {
                        string Estado = Conciliacion.estado;
                        bool Aplicado = false;
                        if (Estado == _EstadoConfirmada)
                            Aplicado = true;

                        ListConciliacion.Add(
                            new STPConciliacionVM
                            {
                                FechaTransaccion = ConvertirAFecha(Conciliacion.fechaOperacion),
                                ClaveRastreo = Conciliacion.claveRastreo,
                                Monto = Conciliacion.monto,
                                MontoReportadoSTP = Solicitud.Sum(x => x.Monto.Value),
                                Aplicado = Aplicado,
                                Estado = Estado,
                                Conciliacion = Diferencia == 0
                                    ? TipoConciliacion.Exitosa
                                    : Diferencia > 0
                                        ? TipoConciliacion.MontoFaltante
                                        : TipoConciliacion.MontoExcedente,
                                Diferencia = Diferencia
                            });

                    }
                    else
                    {

                        ListConciliacion.Add(
                            new STPConciliacionVM
                            {
                                FechaTransaccion = ConvertirAFecha(Conciliacion.fechaOperacion),
                                ClaveRastreo = Conciliacion.claveRastreo,
                                Monto = Conciliacion.monto,
                                MontoReportadoSTP = null,
                                Aplicado = false,
                                Estado = Conciliacion.estado,
                                Conciliacion = TipoConciliacion.NoReportado,
                                Diferencia = null,
                            });
                    }
                }

                return ListConciliacion;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public STPResponseRetornaOrdenVM RetornaOrden(int UserId, DateTime FechaOperacion, string InstitucionOperante, string ClaveRastreo, decimal Monto)
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlRetornaOrden = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlRetornaOrden").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

                STPResponseRetornaOrdenVM Retorna = new STPResponseRetornaOrdenVM();
                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlRetornaOrden);
                var ResponseSTP = stp.RetornaOrden(UserId, FechaOperacion, InstitucionOperante, ClaveRastreo, Monto);

                STPResponseRetornaOrdenVM responseConciliacion = JsonConvert.DeserializeObject<STPResponseRetornaOrdenVM>(ResponseSTP);

                return responseConciliacion;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public STPReponseConsultaOrdenes ConsultaOrdenes(int UserId, string ClaveRastreo, STPTipoOrden TipoOrden, DateTime? FechaOperacion = null)
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiURLConsultaOrdenes = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiURLConsultaOrdenes").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

                STPs stp = new STPs(ApiKey, ApiBase, ApiURLConsultaOrdenes);
                var ResponseSTP = stp.ConsultaOrdenes(UserId, ClaveRastreo, TipoOrden, FechaOperacion);
                STPReponseConsultaOrdenes responseConciliacion = JsonConvert.DeserializeObject<STPReponseConsultaOrdenes>(ResponseSTP);

                return responseConciliacion;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public STPResponseRegistraOrden RegistraOrden(int UserId, string ConceptoPago, string CuentaBeneficiario, string InstitucionContraparte, decimal Monto
            , string NombreBeneficiario, string RfcCurpBeneficiario, string TipoCuentaBeneficiario, string Latitud, string Longitud)
        {
            var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
            var ApiUrlRegistraOrden = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlRegistraOrden").Valor;
            var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

            STPs stp = new STPs(ApiKey, ApiBase, ApiUrlRegistraOrden);
            var ResponseSTP = stp.RegistraOrden(UserId, ConceptoPago, CuentaBeneficiario, InstitucionContraparte, Monto, NombreBeneficiario, RfcCurpBeneficiario, TipoCuentaBeneficiario, Latitud, Longitud);
            STPResponseRegistraOrden responseRegistraOrden = JsonConvert.DeserializeObject<STPResponseRegistraOrden>(ResponseSTP);
            return responseRegistraOrden;
        }

        public object CartaConfirmacionCuenta(int UserId, string NumeroCuenta)
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiURLCartaConfirmacionCuenta = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiURLCartaConfirmacionCuenta").Valor;

                var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

                STPs stp = new STPs(ApiKey, ApiBase, ApiURLCartaConfirmacionCuenta);
                var ResponseSTP = stp.CartaConfirmacionCuenta(UserId, NumeroCuenta);
                return ResponseSTP;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public bool? StatusServerPuente()
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlStatusServer = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlStatusServer").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlStatusServer);
                var ResponseSTP = stp.GetStatus();
                if (ResponseSTP.Estatus == false)
                    return false;

                return true;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public bool? StatusServerPuente(ERPContext _context)
        {
            try
            {
                var ApiBase = _context.CreSTPConfig.FirstOrDefault(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlStatusServer = _context.CreSTPConfig.FirstOrDefault(x => x.Nombre == "ApiUrlStatusServer").Valor;
                var ApiKey = EncryptionService.Decrypt(_context.CreSTPConfig.FirstOrDefault(x => x.Nombre == "ApiKey").Valor);

                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlStatusServer);
                var ResponseSTP = stp.GetStatus();
                if (ResponseSTP.Estatus == false)
                    return false;

                return true;
            }
            catch (Exception)
            {
                return null;
            }
        }
        public bool? GetSaldoCuenta(ERPContext _context, int? UserId, DateTime? FechaConsulta = null)
        {
            try
            {
                var ApiBase = _context.CreSTPConfig.FirstOrDefault(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlConsultaSaldo = _context.CreSTPConfig.FirstOrDefault(x => x.Nombre == "ApiUrlConsultaSaldo").Valor;
                var ApiKey = EncryptionService.Decrypt(_context.CreSTPConfig.FirstOrDefault(x => x.Nombre == "ApiKey").Valor);

                STPResponseSaldoCuentaVM SaldoCuenta = new STPResponseSaldoCuentaVM();
                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlConsultaSaldo);
                var ResponseSTP = stp.GetConsultaSaldo(UserId.Value, FechaConsulta);
                if (ResponseSTP.Estatus == false)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public bool? GetSaldoCuenta(int? UserId)
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlConsultaSaldo = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlConsultaSaldo").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

                STPResponseSaldoCuentaVM SaldoCuenta = new STPResponseSaldoCuentaVM();
                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlConsultaSaldo);
                var ResponseSTP = stp.GetConsultaSaldo(UserId.Value, null);
                if (ResponseSTP.Estatus == false)
                {
                    Cre_STPLog Log = new Cre_STPLog()
                    {
                        Created_Date = DateTime.Now,
                        Fecha = DateTime.Now,
                        Created_User = 1,
                        Info = $"{ResponseSTP.Estatus} - {ResponseSTP.Content}"
                    };

                    _CreSTPLogRepository.Add(Log);
                    _UnitOfWork.Commit();

                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public STPResponseHealthCheckVM HealthCheckApiPuente()
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlHealth = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlHealth").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

                STPResponseHealthCheckVM HealthCheck = new STPResponseHealthCheckVM();
                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlHealth);
                var ResponseSTP = stp.HealthCheckApiPuente();
                STPResponseHealthCheckVM ResponseHealthCheck = JsonConvert.DeserializeObject<STPResponseHealthCheckVM>(ResponseSTP);
                return ResponseHealthCheck;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public void NotifyIfServiceFails(bool IsProd)
        {
            if (!IsProd)
                return;

            List<string> to = new List<string>();
            to.Add("gallegoscarlos616@gmail.com");
            to.Add("carlos.gallegos@itns.com.mx");
            to.Add("sergio.davila@itns.com.mx");
            to.Add("sdavila001@hotmail.com");
            to.Add("vsalais@tecnocom.com.mx");

            bool? StatusPuenteSTP = StatusServerPuente();
            if (StatusPuenteSTP == false)
            {
                _NotificationServices.SendCreditStatusService(to, "Falla en servicio", "Advertencia Revisar estatus PuenteSTP");

            }
            bool? StatusConnectivitySTP = CheckApiConnectivity();
            if (StatusConnectivitySTP == false)
            {
                _NotificationServices.SendCreditStatusService(to, "Falla en servicio", "Advertencia Revisar conectividad Puente - ERP");

            }
            bool? StatusSTP = GetSaldoCuenta(1);
            if (StatusSTP == false)
            {                
                _NotificationServices.SendCreditStatusService(to, "Falla en servicio", "Advertencia Revisar estatus STP");
            }
        }

        public ResponseServiceSuccessVM UpdateClabePrefixClient(int ClientPrefix)
        {
            ResponseServiceSuccessVM UpdateClabePrefix = new ResponseServiceSuccessVM();
            try
            {
                if (ClientPrefix.ToString().Length != 4)
                    throw new ArgumentException($"{Resource.TheLengthMustBeEqualTo} 4");

                var Clabes = _CreCreditoRepository.FindBy(x => x.stpClabe != null).ToList();
                foreach (var clabe in Clabes)
                {
                    if (clabe.stpClabe.Length == 18)
                    {
                        clabe.stpClabe = clabe.stpClabe.Substring(0, 6) + ClientPrefix + clabe.stpClabe.Substring(10);
                    }
                }
                _UnitOfWork.Commit();
                UpdateClabePrefix.Success = true;
                return UpdateClabePrefix;
            }
            catch (Exception ex)
            {
                UpdateClabePrefix.Success = false;
                UpdateClabePrefix.Message = ex.Message;
                return UpdateClabePrefix;
            }
        }
        public ResponseServiceSuccessVM UpdateClabeByCredit(int CreditoId,string ClabeSTP)
        {
            ResponseServiceSuccessVM UpdateClabePrefix = new ResponseServiceSuccessVM();
            try
            {
                if (ClabeSTP.Length != 18)
                    throw new ArgumentException($"{Resource.TheLengthMustBeEqualTo} 18");

                var Credito = _CreCreditoRepository.GetSingle(x=>x.Id == CreditoId);
                Credito.stpClabe = ClabeSTP;

                _CreCreditoRepository.Edit(Credito);
                _UnitOfWork.Commit();

                UpdateClabePrefix.Success = true;
                return UpdateClabePrefix;
            }
            catch (Exception ex)
            {
                UpdateClabePrefix.Success = false;
                UpdateClabePrefix.Message = ex.Message;
                return UpdateClabePrefix;
            }
        }

        public bool? StatusServer()
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                if (ApiBase == null)
                    return false;

                return true;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public bool? CheckApiConnectivity()
        {
            try
            {
                var ApiBase = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlConsultaSaldo = _CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCheckApiConnectivity").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreSTPConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);

                STPs stp = new STPs(ApiKey, ApiBase, ApiUrlConsultaSaldo);
                var ResponseSTP = stp.GetStatus();
                if (ResponseSTP.Estatus == false)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


        #endregion

        #region Private

        private DateTime ConvertirAFecha(string Fecha)
        {
            DateTime fecha;
            if (DateTime.TryParseExact(Fecha, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                return fecha;
            }
            else
            {
                throw new ArgumentException("La cadena de fecha no está en el formato correcto.");
            }
        }

        public class STPEstadoResumenVM
        {
            public string DescripcionEstado { get; set; }
            public double SumaMontos { get; set; }
            public int Cantidad { get; set; }
            public double MontoMaximo { get; set; }
            public double MontoMinimo { get; set; }
        }
        public class STPConciliacionResultadoVM
        {
            public DateTime FechaConsulta { get; set; }
            public decimal? MontoSolicitudes { get; set; }
            public int? CantidadPagosConfirmadosSolicitudes { get; set; }
            public decimal? MontoCrePagos { get; set; }
            public int? CantidadPagosConfirmadosCrePagos { get; set; }
            public decimal? MontoSTP { get; set; }
            public int? CantidadPagosConfirmadosSTP { get; set; }
            public decimal? Diferencia { get; set; }
            public STPEstadoConciliacion EstadoConciliacion { get; set; }
            public Dictionary<string, STPEstadoResumenVM> EstadosResumen { get; set; }
        }

        private string CatalogoEstados(string Estado)
        {
            var estados = new Dictionary<string, string>
            {
                { "C", "Capturada: Es el primer estado en el que se genera la operación por registro manual en el sistema de Enlace Financiero SPEI, se encuentra en espera de liberar la orden por el usuario de captura." },
                { "PL", "Pendiente Liberar: Es un estado transitorio entre Capturada y Liberada el cual dura segundos." },
                { "L", "Liberada: Es una orden lista para ser autorizada en el sistema de Enlace Financiero SPEI por el usuario Autorizador." },
                { "PA", "Pendiente Autorizar: Estado transitorio por el que pasa una orden entre liberada y autorizada." },
                { "A", "Autorizada: Se refiere a una operación en proceso para ser enviada a la institución contraparte." },
                { "E", "Enviada: Es un estado transitorio donde se realizan las validaciones previas antes del envío del pago a Banxico." },
                { "LQ", "Liquidada: Operación entregada a la institución del beneficiario, se puede obtener el comprobante en https://www.banxico.org.mx/cep/." },
                { "XC", "Por Cancelar: Es un estado transitorio en el que se encuentra la orden antes de ser Cancelada." },
                { "CN", "Cancelada: Es cuando se anula la orden desde que ingresa hasta antes de enviarla." },
                { "D", "Devuelta: Operación devuelta por la Institución Beneficiaria. Cada operación cuenta con el detalle de devolución." },
                { "XD", "Por Devolver: Estado transitorio al aplicar una devolución, en espera de autorización." },
                { "CL", "Cancelada Local: Órdenes que cancela el usuario autorizador localmente en el Sistema." },
                { "CR", "Canc. Rechazada: Órdenes canceladas que se rechazan por Banco de México." },
                { "RL", "Rechazada Local: Orden rechazada de autorización y devueltas a captura para su corrección." },
                { "EA", "Enviada Adapter: Estado transitorio de una orden para ser procesada en el Adapter." },
                { "CA", "Cancelada Adapter: Operación cancelada, en espera de acuse cancelación por parte de Banco de México." },
                { "RA", "Rechazada Adapter: Orden que el Adapter regresa y puede volverse a procesar." },
                { "RB", "Rechazada Banxico: Orden que tiene algún dato erróneo el cual no se detectó por EF ni por el Adapter." },
                { "CCE", "Confirmación enviada: Operación exitosa entregada a la empresa operante, cuenta con el Comprobante Electrónico de Pago (CEP)." },
                { "CXO", "Por enviar confirma: Operación autorizada para confirmación electrónica de pago, en espera de ser enviada al CEP." },
                { "CCO", "Confirmada: Operación exitosa entregada a la empresa Operante, cuenta con el Comprobante Electrónico de Pago (CEP)." },
                { "CCR", "Confirmación rechazada: Operación exitosa entregada a la empresa Operante, cuenta con algún motivo de rechazo en la generación del Comprobante Electrónico de Pago (CEP)." }
            };

            return estados.TryGetValue(Estado, out string abreviatura) ? abreviatura : "Nombre de estado no válido";
        }



        #endregion

        #region PublicEnum
        public enum STPTipoOrden
        {
            R = 1, //Recibida
            E = 2  //Enviada
        }

        public enum STPEstadoConciliacion
        {
            Conciliado =1,
            Diferencia_Detectada = 2,
        }
        public enum TipoConciliacion
        {
            Exitosa = 1,          // Cuando los montos coinciden perfectamente
            MontoFaltante = 2,    // Cuando el monto en STP es menor al esperado
            MontoExcedente = 3,   // Cuando el monto en STP es mayor al esperado
            NoReportado = 4,      // Cuando no se encontró la transacción en STP
            MultipleCoincidencia = 5 // Cuando hay más de una transacción que coincide
        }

        #endregion
    }

}
