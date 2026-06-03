using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.STP;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.STP;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.STP;
using ITNS.ERP.Web.Api.ViewModels.Creditos.Pagos;
using ITNS.ERP.Web.Api.ViewModels.Creditos.STP;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Http;
using static ITNS.ERP.Services.Credit.STP.STPService;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/STP")]
    public class STPController : BaseAPIController
    {
        #region Properties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<Cre_STPConfig> _CreSTPConfigRepository;
        private readonly IEntityBaseRepository<Cre_STPSolicitudes> _CreSTPSolicitudesRepository;
        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly PagosController _PagosController;
        private readonly ISTPService _STPService;
        private readonly IPagoServices _PagoServices;
        #endregion

        #region Constructor
        public STPController(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Cre_STPConfig> CreSTPConfigRepository
            , IEntityBaseRepository<Cre_STPSolicitudes> CreSTPSolicitudesRepository
            , IEntityBaseRepository<CrePagos> CrePagosRepository
            , PagosController PagosController
            , ISTPService STPService
            , IPagoServices PagoService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreSTPConfigRepository = CreSTPConfigRepository;
            _CreSTPSolicitudesRepository = CreSTPSolicitudesRepository;
            _CrePagosRepository = CrePagosRepository;
            _PagosController = PagosController;
            _PagoServices = PagoService;
            _STPService = STPService;
        }
        #endregion

        #region ActionsPruebas
        [HttpGet]
        [Route("GetPagos")]
        public async Task<HttpResponseMessage> GetPagos()
        {
            try
            {
                var response = _CrePagosRepository.All.Select(x => new { x.Id, x.FechaPago, x.CanalPago, x.MontoPago, x.CreditoId_FK }).ToList();
                if (response == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No se pudo obtenerSaldoCuenta");

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        [HttpGet]
        [Route("GetCreSolicitudes")]
        public async Task<HttpResponseMessage> GetCreSolicitudes()
        {
            try
            {
                var response = _CreSTPSolicitudesRepository.All.ToList();
                if (response == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No se pudo obtenerSaldoCuenta");

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }


        #endregion

        #region Actions

        #region Config

        [HttpGet]
        [Route("GetConfig")]
        public async Task<HttpResponseMessage> GetCreParametros()
        {
            try
            {
                var DataConfig = _CreSTPConfigRepository.All.ToList();
                return Request.CreateResponse(HttpStatusCode.OK, DataConfig);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        [HttpPost]
        [Route("AddConfig")]
        public async Task<HttpResponseMessage> AddConfig(string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                Cre_STPConfig Config = new Cre_STPConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreSTPConfigRepository.Add(Config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPut]
        [Route("EditConfig")]
        public async Task<HttpResponseMessage> EditConfig(int ConfigId, string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                var DataConfig = _CreSTPConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;

                _CreSTPConfigRepository.Edit(DataConfig);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpDelete]
        [Route("DeleteConfig")]
        public async Task<HttpResponseMessage> DeleteConfig(int ConfigId)
        {
            try
            {
                var config = _CreSTPConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreSTPConfigRepository.Delete(config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion


        /// <summary>
        /// Obtiene el saldo de la cuenta STP. La consulta puede incluir una fecha específica o no, ya que es opcional.
        /// </summary>
        /// <param name="FechaConsulta"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetSaldoCuenta")]
        public async Task<HttpResponseMessage> GetSaldoCuenta(DateTime? FechaConsulta = null)
        {
            try
            {
                var response = _STPService.GetSaldoCuenta(CurrentUserId, FechaConsulta);
                if (response == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No se pudo obtenerSaldoCuenta");

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        /// <summary>
        /// Método para actualizar los prefijo de la CLABE de los clientes de un credito.
        /// </summary>
        /// <param name="Prefix">Prefijo de 4 dígitos que se asignará a la CLABE</param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateClabePrefixClient")]
        public async Task<HttpResponseMessage> UpdateClabePrefixClient( int Prefix)
        {
            try
            {
                var response = _STPService.UpdateClabePrefixClient(Prefix);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Método para actualizar manualmente la CLABE un credito.
        /// </summary>
        /// <param name="CreditoId"></param>
        /// <param name="ClabeSTP"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("UpdateClabeByCredit")]
        public async Task<HttpResponseMessage> UpdateClabeByCredit(int CreditoId,string ClabeSTP)
        {
            try
            {
                var response = _STPService.UpdateClabeByCredit(CreditoId, ClabeSTP);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtines las operaciones enviadas o recibidas del día o históricas.Si no se proporciona una fecha, usa la fecha actual.
        /// </summary>
        /// <param name="TipoOrden"></param>
        /// <param name="Page"></param>
        /// <param name="FechaConsulta"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetConciliacion")]
        public async Task<HttpResponseMessage> GetConciliacion(STPTipoOrden TipoOrden, int Page = 0, DateTime? FechaConsulta = null)
        {
            try
            {

                var response = _STPService.GetConciliacion(CurrentUserId, TipoOrden, Page, FechaConsulta);
                if (response == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No se pudo obtenerSaldoCuenta");

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPost]
        [Route("AddConciliacion")]
        public async Task<HttpResponseMessage> GetConciliacionERP_STP()
        {
            try
            {

                var response = _STPService.AddHistoricoConciliacion(1);
                if (response == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No se pudo obtenerSaldoCuenta");

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }


        [HttpPost]
        [Route("HealthCheckApiPuente")]
        public async Task<HttpResponseMessage> HealthCheckApiPuente()
        {
            try
            {

                var response = _STPService.HealthCheckApiPuente();
                if (response == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No se pudo obtener HealthCheckApiPuente");

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetConciliacionSTP_ERP")]
        public async Task<HttpResponseMessage> GetConciliacionSTP_ERP(STPTipoOrden TipoOrden, int Page = 0, DateTime? FechaConsulta = null)
        {
            try
            {

                var response = _STPService.GetConciliacionSTP_ERP(CurrentUserId, TipoOrden, Page, FechaConsulta);
                if (response == null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, "No se pudo obtenerSaldoCuenta");

                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene la cuenta clave de un crédito. Si el crédito no tiene una cuenta clave asociada,
        /// se generará una nueva cuenta clave.
        /// </summary>
        /// <param name="CreditoId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetCuentaClave")]
        public async Task<HttpResponseMessage> GetCuentaClave(int CreditoId)
        {
            try
            {
                var response = _STPService.GetCuentaClave(CreditoId, CurrentUserId, CurrentCompanyId);
                var contentString = await response.Result.Content.ReadAsStringAsync();
                var value = contentString.Trim('"');

                if (response.Result.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpGet]
        [Route("StatusServer")]
        public async Task<HttpResponseMessage> StatusServer()
        {
            try
            {
                var response = _STPService.StatusServer();
                if (response !=true)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);


                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }


        [HttpGet]
        [Route("CheckApiConnectivity")]
        public async Task<HttpResponseMessage> CheckApiConnectivity()
        {
            try
            {
                var response = _STPService.CheckApiConnectivity();
                if (response != true)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);


                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        /// <summary>
        /// Realiza el retorno de una orden de transferencia aceptada y acreditada en la cuenta del cliente.
        /// </summary>
        /// <param name="FechaOperacion"></param>
        /// <param name="InstitucionOperante"></param>
        /// <param name="ClaveRastreo"></param>
        /// <param name="Monto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("RetornaOrden")]
        public async Task<HttpResponseMessage> RetornaOrden(DateTime FechaOperacion, string InstitucionOperante, string ClaveRastreo, decimal Monto)
        {
            try
            {
                var response = _STPService.RetornaOrden(CurrentUserId, FechaOperacion, InstitucionOperante, ClaveRastreo, Monto);
                if (response.resultado.descripcionError != null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, response);
                }
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        /// <summary>
        /// Obtines una lista de ordenes creadas o recibidas mediante Claves de rastreo.
        /// </summary>
        /// <param name="ClaveRastreo"></param>
        /// <param name="TipoOrden"></param>
        /// <param name="FechaOperacion"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ConsultaOrdenes")]
        public async Task<HttpResponseMessage> ConsultaOrdenes(string ClaveRastreo, STPTipoOrden TipoOrden, DateTime? FechaOperacion = null)
        {
            try
            {
                var response = _STPService.ConsultaOrdenes(CurrentUserId, ClaveRastreo, TipoOrden, FechaOperacion);
                //if (response..descripcionError != null)
                //{
                //    return Request.CreateResponse(HttpStatusCode.BadRequest, response);
                //}
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }


        /// <summary>
        /// Registra una sola orden de pago en STP para que pueda enviarse a Banxico.
        /// </summary>
        /// <param name="ConceptoPago"></param>
        /// <param name="CuentaBeneficiario"></param>
        /// <param name="InstitucionContraparte"></param>
        /// <param name="Monto"></param>
        /// <param name="NombreBeneficiario"></param>
        /// <param name="RfcCurpBeneficiario"></param>
        /// <param name="TipoCuentaBeneficiario"></param>
        /// <param name="Latitud"></param>
        /// <param name="Longitud"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("RegistraOrden")]
        public async Task<HttpResponseMessage> RegistraOrden(string ConceptoPago, string CuentaBeneficiario, string InstitucionContraparte, decimal Monto
            , string NombreBeneficiario, string RfcCurpBeneficiario, string TipoCuentaBeneficiario, string Latitud, string Longitud)
        {
            try
            {
                var response = _STPService.RegistraOrden(CurrentUserId, ConceptoPago, CuentaBeneficiario, InstitucionContraparte, Monto,
                    NombreBeneficiario, RfcCurpBeneficiario, TipoCuentaBeneficiario, Latitud, Longitud);
                //if (response..descripcionError != null)
                //{
                //    return Request.CreateResponse(HttpStatusCode.BadRequest, response);
                //}
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Devuelve el detalle de la Carta Confirmación de Cuenta consultada en el día vigente. "Inhabilitada"
        /// </summary>
        /// <param name="ConceptoPago"></param>
        /// <param name="NumeroCuenta"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CartaConfirmacionCuenta")]
        public async Task<HttpResponseMessage> CartaConfirmacionCuenta(string ConceptoPago, string NumeroCuenta)
        {
            try
            {
                var response = _STPService.CartaConfirmacionCuenta(CurrentUserId, NumeroCuenta);
                //if (response..descripcionError != null)
                //{
                //    return Request.CreateResponse(HttpStatusCode.BadRequest, response);
                //}
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Recibe y procesa la respuesta de cada cuenta de STP.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("WebHook")]
        public HttpResponseMessage STPWebHook([FromBody] STPResponseWebHookVM request, CancellationToken cancellationToken)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                Cre_STPSolicitudes STPSolicitud = new Cre_STPSolicitudes();
                STPSolicitud.AddsSTPSolicitudes(request, CurrentUserId);
                _CreSTPSolicitudesRepository.Add(STPSolicitud);
                _unitOfWork.Commit();

                if (cancellationToken.IsCancellationRequested)
                {
                    stopwatch.Stop();
                    Services._Utils._Utilities.AddLog2("catch en STPWebHook");
                    Services._Utils._Utilities.AddLog2("IsCancellationRequested");
                    Services._Utils._Utilities.AddLog2($"Tiempo de ejecución:{stopwatch.ElapsedMilliseconds} ms");
                    return Request.CreateResponse(HttpStatusCode.RequestTimeout, "La solicitud fue cancelada debido a un timeout en la API_Puente.");
                }

                DateTime FechaOperacion = ConvertirAFecha(request.FechaOperacion.Value);

                bool ExistSolicitud = _CreSTPSolicitudesRepository.All.Any(
                    x => x.ClaveRastreo == request.ClaveRastreo &&
                    x.Pagada == true &&
                          DbFunctions.TruncateTime(x.FechaOperacion) == FechaOperacion);

                if (ExistSolicitud)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, "confirmar");
                }

                var credito = _CreCreditoRepository.GetSingle(x => x.stpClabe == request.CuentaBeneficiario);
                if (credito == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest, $"{Resource.NotFound}:{request.CuentaBeneficiario}");
                }

                int CreditoId = credito.Id;
                int PagoServiceResult = 0;

                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
                {
                    PagoServiceResult = _PagoServices.RegistrarPagoSTP(CreditoId,
                    request.Monto.Value,
                    VerifyPaymentChannel(request.CuentaBeneficiario),
                    CurrentUserId);

                    bool PagoExitoso = PagoServiceResult > 0;

                    if (!PagoExitoso)
                    {
                        return Request.CreateResponse(HttpStatusCode.BadRequest, $"{Resource.NotFound}:{nameof(PagoExitoso)}:{PagoExitoso}");
                    }
                    bool AddConciliacion = _STPService.AddConciliacion(CurrentUserId, request.ClaveRastreo, request.FechaOperacion.ToString(), request.Monto.Value, CreditoId);

                    if (!AddConciliacion)
                    {
                        return Request.CreateResponse(HttpStatusCode.BadRequest, $"{Resource.NotFound}:{nameof(AddConciliacion)}:{AddConciliacion}");

                    }
                    STPSolicitud.Pagada = true;
                    _unitOfWork.Commit();
                    stopwatch.Stop();

                    if (cancellationToken.IsCancellationRequested)
                    {
                        stopwatch.Stop();
                        Services._Utils._Utilities.AddLog2("catch en STPWebHook");
                        Services._Utils._Utilities.AddLog2("IsCancellationRequested");
                        Services._Utils._Utilities.AddLog2($"Tiempo de ejecución:{stopwatch.ElapsedMilliseconds} ms");

                        return Request.CreateResponse(HttpStatusCode.RequestTimeout, "La solicitud fue cancelada debido a un timeout en la API_Puente.");
                    }

                    scope.Complete();
                }
                _ = Task.Run(() => RunOperationPayments(PagoServiceResult, VerifyPaymentChannel(request.CuentaBeneficiario), request.Monto.Value));
                return Request.CreateResponse(HttpStatusCode.OK, "confirmar");

            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                Services._Utils._Utilities.AddLog2("catch en STPWebHook");
                Services._Utils._Utilities.AddLog2(ex.Message);
                Services._Utils._Utilities.AddLog2(ex.InnerException?.Message);
                Services._Utils._Utilities.AddLog2($"Tiempo de ejecución:{stopwatch.ElapsedMilliseconds} ms");
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [Route("WebHookP")]
        public async Task<HttpResponseMessage> STPWebHookP(string CuentaOrdenante, decimal MontoRecibido)
        {
            try
            {
                int CreditoId = _CreCreditoRepository.GetSingle(x => x.stpClabe == CuentaOrdenante).Id;
                if (CreditoId == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);

                return Request.CreateResponse(HttpStatusCode.OK, "confirmar");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest);
            }

        }
        #endregion

        #region Privates

        private async void RunOperationPayments(int CreditoId,CanalPago canalPago,decimal Monto)
        {
            using (ERPContext _Context = new ERPContext())
            {
                await _PagoServices.RunSTPOperationPayments(_Context, CreditoId, canalPago,Monto);
            }
        }
        private DateTime ConvertirAFecha(long FechaInt)
        {
            string fechaString = FechaInt.ToString();

            DateTime fecha;
            if (DateTime.TryParseExact(fechaString, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha))
            {
                return fecha;
            }
            else
            {
                throw new ArgumentException("La cadena de fecha no está en el formato correcto.");
            }
        }

        private CanalPago VerifyPaymentChannel(string ClabeSTP)
        {
            string CustomerPrefix = ClabeSTP.Substring(6, 4);
            return CustomerPrefix == "6585"
                ? CanalPago.STPSOSA
                : CanalPago.STPCAPER;
        }
        #endregion

    }
}
