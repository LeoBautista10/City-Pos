extern alias BouncyCastle;

using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using ITNS.ERP.Services.Credit.Helpers.CirculoCredito;
using ITNS.ERP.Services.Credit.ViewModels.BuroCredito;
using ITNS.ERP.Services.Credit.ViewModels.CirculoCredito;
using Newtonsoft.Json;
using BouncyCastle.Org.BouncyCastle.Asn1.Sec;
using BouncyCastle.Org.BouncyCastle.Crypto;
using BouncyCastle.Org.BouncyCastle.Crypto.Parameters;
using BouncyCastle.Org.BouncyCastle.Math;
using BouncyCastle.Org.BouncyCastle.Security;
using RfcFacil;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using static ITNS.ERP.Services.Credit.Services.CirculoCreditoService;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface ICirculoCreditoService
    {
        // Obtiene y almacena el score crediticio de un cliente. Si el cliente ya tiene un score vigente, devuelve el score existente.
        HttpResponseMessage GetScoreCrediticio(int ClienteId, int? UserId, int CompanyId);

        // Obtiene y almacena el score crediticio de un cliente. Si el cliente ya tiene un score vigente, devuelve el score existente.
        HttpResponseMessage GetReporteCreditoConsolidadoFicoPLDCheckScore(int ClienteId, int? UserId, int CompanyId);

        // Obtiene reporte crediticio de un cliente.
        HttpResponseMessage GetReportCrediticio(int ClienteId, int? UserId, int CompanyId);

        // Obtiene reporte crediticio de un cliente.
        HttpResponseMessage GetReporteCreditoConsolidadoFicoPLDCheck(int ClienteId, int? UserId, int CompanyId);

        // Obtiene el score de un cliente que no cuenta aun con un historial crediticio
        HttpResponseMessage GetFIS(int ClienteId, int? UserId, int CompanyId);

        // Score para estimar la probabilidad que una solicitud sea fraudulenta.
        decimal? GuardIAnScore(int ClienteId, string FolioConsulta, string FolioOtorgantes, int? UserId);

        // Predice el desempeño crediticio futuro para una cuenta específica aprobada previamente mendiante un FolioConsulta y FolioOtorgante.
        // Utiliza un conjunto de puntajes de riesgo (Scores) para evaluar el comportamiento crediticio en distintos escenarios
        ScoreLoanAmountEstimatorResponseVM GetLoanAmountEstimator(int ClienteId, string FolioConsulta, string FolioOtorgantes, int? UserId);

        // Predice el desempeño crediticio futuro para una cuenta específica aprobada previamente mendiante un ClienteId.
        // Utiliza un conjunto de puntajes de riesgo (Scores) para evaluar el comportamiento crediticio en distintos escenarios
        ScoreLoanAmountEstimatorResponseVM GetLoanAmountEstimator(int ClienteId, int? UserId);

        // Califica el nivel de cumplimiento de pago de un individuo considerando al grupo de personas con las que comparte domicilio.
        decimal? GetFicoExtended(int ClienteId, string Folio, int? UserId, int CompanyId);

        // Solución de filtrado contra listas públicas de cumplimiento para Prevención de Lavado de Dinero y Financiamiento al Terrorismo (PLD/FT).
        CirculoCreditoPLDCheckResponseVM GetPLDCheck(int ClienteId, int? UserId, int CompanyId);

        //Pruebas
        bool GetReporteCreditoConsolidadoFicoPLDCheck1(int ClienteId, int? UserId, int CompanyId);

        bool SecurityTest();

        void AddResponseCirculoCredito(CreCirculoCredito CirculoCredito, Response_CC_ReportCrediticioFicoPLDCheckVM ResponseReport, int ClienteId, int? UserId);

    }
    public class CirculoCreditoService : ApiController, ICirculoCreditoService
    {
        #region Properties

        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<Cre_CirculoCreditoLog> _CreCirculoCreditoLogRepository;
        private readonly IEntityBaseRepository<Cre_CirculoCreditoTransacciones> _CreCirculoCreditoTransaccionesRepository;
        private readonly IEntityBaseRepository<CreHstoriaConsultaBuro> _CreHstoriaConsultaBuroRepository;
        private readonly IEntityBaseRepository<Cre_CirculoCreditoConfig> _CreCirculoCreditoConfigRepository;
        private readonly IEntityBaseRepository<CreCirculoCredito> _CreCirculoCreditoRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCreditoResidencia> _CreCatCirculoCreditoResidenciaRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCreditoEstadoCivil> _CreCatCirculoCreditoEstadoCivilaRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCreditoUnidadMonetaria> _CreCatCirculoCreditoUnidadMonetariaRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCreditoTipoResponsabilidad> _CreCatCirculoCreditoTipoResponsabilidadRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCreditoTipoCuenta> _CreCatCirculoCreditoTipoCuentaRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCredito_TipoCredito> _CreCatCirculoCreditoTipoCreditoRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCreditoFrecuenciaPagos> _CreCatCirculoCreditoFrecuenciaPagosRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCreditoPrevencion> _CreCatCirculoCreditoPrevencionRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCreditoTipoDomicilio> _CreCatCirculoCreditoTipoDomicilioRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCreditoTipoAsentamiento> _CreCatCirculoCreditoTipoAsentamientoRepository;
        private readonly IEntityBaseRepository<Cre_Cat_CirculoCreditoRazones> _CreCatCirculoCreditoRazonesRepository;
        protected readonly IUnitOfWork _UnitOfWork;
        private static string Vacio = "NULL";
        #endregion

        #region Constructor
        public CirculoCreditoService(
              IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<Cre_CirculoCreditoLog> CreCirculoCreditoLogRepository
            , IEntityBaseRepository<Cre_CirculoCreditoTransacciones> CreCirculoCreditoTransaccionesRepository
            , IEntityBaseRepository<CreHstoriaConsultaBuro> CreHstoriaConsultaBuroRepository
            , IEntityBaseRepository<Cre_CirculoCreditoConfig> CreCirculoCreditoConfigRepository
            , IEntityBaseRepository<CreCirculoCredito> CreCirculoCreditoRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCreditoResidencia> CreCatCirculoCreditoResidenciaRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCreditoEstadoCivil> CreCatCirculoCreditoEstadoCivilaRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCreditoUnidadMonetaria> CreCatCirculoCreditoUnidadMonetariaRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCreditoTipoResponsabilidad> CreCatCirculoCreditoTipoResponsabilidadRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCreditoTipoCuenta> CreCatCirculoCreditoTipoCuentaRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCredito_TipoCredito> CreCatCirculoCreditoTipoCreditoRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCreditoFrecuenciaPagos> CreCatCirculoCreditoFrecuenciaPagosRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCreditoPrevencion> CreCatCirculoCreditoPrevencionRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCreditoTipoDomicilio> CreCatCirculoCreditoTipoDomicilioRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCreditoTipoAsentamiento> CreCatCirculoCreditoTipoAsentamientoRepository
            , IEntityBaseRepository<Cre_Cat_CirculoCreditoRazones> CreCatCirculoCreditoRazonesRepository
            , IUnitOfWork unitOfWork)
        {
            _CreClienteRepository = CreClienteRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreCirculoCreditoLogRepository = CreCirculoCreditoLogRepository;
            _CreCirculoCreditoTransaccionesRepository = CreCirculoCreditoTransaccionesRepository;
            _CreHstoriaConsultaBuroRepository = CreHstoriaConsultaBuroRepository;
            _CreCirculoCreditoConfigRepository = CreCirculoCreditoConfigRepository;
            _CreCirculoCreditoRepository = CreCirculoCreditoRepository;
            _CreCatCirculoCreditoResidenciaRepository = CreCatCirculoCreditoResidenciaRepository;
            _CreCatCirculoCreditoEstadoCivilaRepository = CreCatCirculoCreditoEstadoCivilaRepository;
            _CreCatCirculoCreditoUnidadMonetariaRepository = CreCatCirculoCreditoUnidadMonetariaRepository;
            _CreCatCirculoCreditoTipoResponsabilidadRepository = CreCatCirculoCreditoTipoResponsabilidadRepository;
            _CreCatCirculoCreditoTipoCuentaRepository = CreCatCirculoCreditoTipoCuentaRepository;
            _CreCatCirculoCreditoTipoCreditoRepository = CreCatCirculoCreditoTipoCreditoRepository;
            _CreCatCirculoCreditoFrecuenciaPagosRepository = CreCatCirculoCreditoFrecuenciaPagosRepository;
            _CreCatCirculoCreditoPrevencionRepository = CreCatCirculoCreditoPrevencionRepository;
            _CreCatCirculoCreditoTipoDomicilioRepository = CreCatCirculoCreditoTipoDomicilioRepository;
            _CreCatCirculoCreditoTipoAsentamientoRepository = CreCatCirculoCreditoTipoAsentamientoRepository;
            _CreCatCirculoCreditoRazonesRepository = CreCatCirculoCreditoRazonesRepository;
            _UnitOfWork = unitOfWork;

            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        #endregion

        #region Actions
        public HttpResponseMessage GetScoreCrediticio(int ClienteId, int? UserId, int CompanyId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();
            CreHstoriaConsultaBuro BuroCreditoHistorial = new CreHstoriaConsultaBuro();

            decimal Score = 0;
            string responseCiculoCredito = null;
            string requestCirculoCredito = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId}," +
                $"{nameof(CompanyId)}:{CompanyId}";
            bool ValidateScore = false;
            ScoreCrediticioVM ProcessingScoreCrediticioVM = null;
            try
            {

                ValidateScore = ProcessingValidateScore(ClienteId, CompanyId);
                if (ValidateScore)
                    return Request.CreateResponse(HttpStatusCode.OK, GetScoreExist(ClienteId, UserId, requestCirculoCredito, CompanyId));

                string ApiBaseSandBox = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseSandBox").Valor;
                string ApiKeySandBox = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeySandBox").Valor);
                string ApiUrlFicoScore = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiUrlFicoScore").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeySandBox, ApiBaseSandBox, ApiUrlFicoScore, "", "", "");
                ProcessingScoreCrediticioVM = ProcessingScoreCrediticio(ClienteId, CompanyId);
                var ResultCiculoCredito = CirculoCredito.CirculoCreditos(ProcessingScoreCrediticioVM);
                responseCiculoCredito = ResultCiculoCredito.Content;

                if (!ResultCiculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");

                ResponseScoreCreditoVM responseData = JsonConvert.DeserializeObject<ResponseScoreCreditoVM>(responseCiculoCredito);
                Score = responseData.score.valor;

                var UpdateScore = _CreClienteRepository.GetSingle(x => x.Id == ClienteId && x.CompanyId_FK == CompanyId);

                UpdateScore.CalificacionBuro = Score;
                UpdateScore.FechaConsultaBuro = DateTime.Now;
                UpdateScore.Modified_Date = DateTime.Now;
                UpdateScore.Modified_User = UserId;

                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{requestCirculoCredito ?? Vacio}," +
                    $"ValidateScore:{ValidateScore}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingScoreCrediticioVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, Score.ToString(), null, null, true, CreTransaccionesCirculoCredito.SolicitarScore, UserId.Value);
                BuroCreditoHistorial.AddBuroCreditoHistorial(Score, ClienteId, UserId.Value);


                try
                {
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                    _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                    _CreHstoriaConsultaBuroRepository.Add(BuroCreditoHistorial);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, Score.ToString());

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestCirculoCredito != null)
                    {

                        CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                            $"ValidateScore:{ValidateScore}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingScoreCrediticioVM) ?? Vacio}", UserId.Value);
                        CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, Score.ToString() ?? Vacio, null, null, false, CreTransaccionesCirculoCredito.SolicitarScore, UserId.Value);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                        _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }
        }

        public HttpResponseMessage GetReporteCreditoConsolidadoFicoPLDCheckScore(int ClienteId, int? UserId, int CompanyId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();
            CreHstoriaConsultaBuro BuroCreditoHistorial = new CreHstoriaConsultaBuro();
            CreCirculoCredito CreCirculoCredito = new CreCirculoCredito();

            decimal Score = 0;
            string responseCiculoCredito = null;
            string requestCirculoCredito = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId},{nameof(CompanyId)}:{CompanyId}";
            bool ValidateScore = false;
            ReportCrediticioVM ProcessingReportCrediticioScoreVM = null;
            try
            {

                ValidateScore = ProcessingValidateScore(ClienteId, CompanyId);
                if (ValidateScore)
                    return Request.CreateResponse(HttpStatusCode.OK, GetScoreExist(ClienteId, UserId, requestCirculoCredito, CompanyId));

                ProcessingReportCrediticioScoreVM = ProcessingReportCrediticio(ClienteId, CompanyId);

                string payload = JsonConvert.SerializeObject(ProcessingReportCrediticioScoreVM);

                var Credential = Credentials(payload);
                string ApiBasePROD = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBasePROD").Valor;
                string ApiKeyPROD = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                string ApiReportConsolidadoUrl = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiReportConsolidadoUrl").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeyPROD, ApiBasePROD, ApiReportConsolidadoUrl, Credential.Signature, Credential.Username, Credential.UserPassword);
                var ResultCirculoCredito = CirculoCredito.GetReportCrediticioFicoPLDCheck(ProcessingReportCrediticioScoreVM);
                responseCiculoCredito = ResultCirculoCredito.Content;

                if (!ResultCirculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");

                Response_CC_ReportCrediticioFicoPLDCheckVM responseDataReport = JsonConvert.DeserializeObject<Response_CC_ReportCrediticioFicoPLDCheckVM>(responseCiculoCredito);
                Score = responseDataReport.scores.FirstOrDefault().valor;
                AddResponseCirculoCredito(CreCirculoCredito, responseDataReport, ClienteId, UserId);

                _CreCirculoCreditoRepository.Add(CreCirculoCredito);
                _UnitOfWork.Commit();
                var UpdateScore = _CreClienteRepository.GetSingle(x => x.Id == ClienteId && x.CompanyId_FK == CompanyId);

                UpdateScore.CalifCirculoCredito = Score;
                UpdateScore.FechaConsultaCirculoCredito = DateTime.Now;
                UpdateScore.Modified_Date = DateTime.Now;
                UpdateScore.Modified_User = UserId;

                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{requestCirculoCredito ?? Vacio}," +
                    $"ValidateScore:{ValidateScore}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingReportCrediticioScoreVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, Score.ToString(), null, null, true, CreTransaccionesCirculoCredito.SolicitarReporteConsolidadoFicoPLDCheckScore, UserId.Value);
                BuroCreditoHistorial.AddBuroCreditoHistorial(Score, ClienteId, UserId.Value);


                try
                {
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                    _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                    _CreHstoriaConsultaBuroRepository.Add(BuroCreditoHistorial);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, new { Score, CirculoCreditoId = CreCirculoCredito.Id });

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestCirculoCredito != null)
                    {

                        CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                            $"ValidateScore:{ValidateScore}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingReportCrediticioScoreVM) ?? Vacio}", UserId.Value);
                        CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, Score.ToString() ?? Vacio, null, null, false, CreTransaccionesCirculoCredito.SolicitarReporteConsolidadoFicoPLDCheckScore, UserId.Value);

                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                        _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                        _UnitOfWork.Commit();

                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }
        }

        public HttpResponseMessage GetFIS(int ClienteId, int? UserId, int CompanyId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();
            CreHstoriaConsultaBuro BuroCreditoHistorial = new CreHstoriaConsultaBuro();
            CreCirculoCredito CreCirculoCredito = new CreCirculoCredito();

            decimal Score = 0;
            string responseCiculoCredito = null;
            string requestCirculoCredito = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId}," +
                $"{nameof(CompanyId)}:{CompanyId}";
            bool ValidateScore = false;
            CirculoCreditoFISVM ProcessingFISVM = null;
            try
            {

                ValidateScore = ProcessingValidateFIS(ClienteId, CompanyId);
                if (ValidateScore)
                    return Request.CreateResponse(HttpStatusCode.OK, GetFISExist(ClienteId, UserId, requestCirculoCredito, CompanyId));


                ProcessingFISVM = ProcessingFIS(ClienteId, CompanyId);
                string payload = JsonConvert.SerializeObject(ProcessingFISVM);
                var Credential = Credentials(payload);

                string ApiBasePROD = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBasePROD").Valor;
                string ApiKeyPROD = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                string ApiFISUrl = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiFISUrl").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeyPROD, ApiBasePROD, ApiFISUrl, Credential.Signature, Credential.Username, Credential.UserPassword);

                var ResultCirculoCredito = CirculoCredito.GetFIS(ProcessingFISVM);
                responseCiculoCredito = ResultCirculoCredito.Content;

                if (!ResultCirculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");

                dynamic ResponseFIS = JsonConvert.DeserializeObject<dynamic>(ResultCirculoCredito.Content);

                Score = ResponseFIS.scoreNoHit.valor;

                var UpdateScore = _CreClienteRepository.GetSingle(x => x.Id == ClienteId);

                UpdateScore.CalifFIS = Score;
                UpdateScore.FechaConsultaFIS = DateTime.Now;
                UpdateScore.Modified_Date = DateTime.Now;
                UpdateScore.Modified_User = UserId;

                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{requestCirculoCredito ?? Vacio}," +
                    $"ValidateScore:{ValidateScore}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingFISVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, Score.ToString(), null, null, true, CreTransaccionesCirculoCredito.SolicitarFIS, UserId.Value);
                BuroCreditoHistorial.AddBuroCreditoHistorial(Score, ClienteId, UserId.Value);


                try
                {
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                    _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                    _CreHstoriaConsultaBuroRepository.Add(BuroCreditoHistorial);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, Score.ToString());

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestCirculoCredito != null)
                    {

                        CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                            $"ValidateScore:{ValidateScore}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingFISVM) ?? Vacio}", UserId.Value);
                        CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, Score.ToString() ?? Vacio, null, null, false, CreTransaccionesCirculoCredito.SolicitarFIS, UserId.Value);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                        _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                        _CreHstoriaConsultaBuroRepository.Add(BuroCreditoHistorial);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }
        }

        public HttpResponseMessage GetReporteCreditoConsolidadoFicoPLDCheck(int ClienteId, int? UserId, int CompanyId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();

            string responseCiculoCredito = null;
            string requestCirculoCredito = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId}," +
                $"{nameof(CompanyId)}:{CompanyId}";

            ReportCrediticioVM ProcessingReportCrediticioScoreVM = null;
            try
            {

                ProcessingReportCrediticioScoreVM = ProcessingReportCrediticio(ClienteId, CompanyId);

                string payload = JsonConvert.SerializeObject(ProcessingReportCrediticioScoreVM);
                var Credential = Credentials(payload);

                string ApiBasePROD = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBasePROD").Valor;
                string ApiKeyPROD = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                string ApiReportConsolidadoUrl = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiReportConsolidadoUrl").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeyPROD, ApiBasePROD, ApiReportConsolidadoUrl, Credential.Signature, Credential.Username, Credential.UserPassword);

                var ResultCirculoCredito = CirculoCredito.GetReportCrediticioFicoPLDCheck(ProcessingReportCrediticioScoreVM);
                responseCiculoCredito = ResultCirculoCredito.Content;

                if (!ResultCirculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");

                Response_CC_ReportCrediticioFicoPLDCheckVM responseDataReport = JsonConvert.DeserializeObject<Response_CC_ReportCrediticioFicoPLDCheckVM>(responseCiculoCredito);

                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{requestCirculoCredito ?? Vacio}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingReportCrediticioScoreVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, null, null, null, true, CreTransaccionesCirculoCredito.SolicitarReporteConsolidadoFicoPLDCheck, UserId.Value);

                try
                {
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                    _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, responseDataReport);

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestCirculoCredito != null)
                    {

                        CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingReportCrediticioScoreVM) ?? Vacio}", UserId.Value);
                        CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, null ?? Vacio, null, null, false, CreTransaccionesCirculoCredito.SolicitarReporteConsolidadoFicoPLDCheck, UserId.Value);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                        _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }
        }

        public HttpResponseMessage GetReportCrediticio(int ClienteId, int? UserId, int CompanyId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();
            ReportCrediticioVM ProcessingReportCrediticioVM = null;
            string ResponseCirculoCredito = null;
            string requestCirculoCredito = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId}";

            try
            {
                string ApiBaseSandBox = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseSandBox").Valor;
                string ApiKeySandBox = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeySandBox").Valor);
                string ApiReportUrl = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiReportUrl").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeySandBox, ApiBaseSandBox, ApiReportUrl, "", "", "");
                ProcessingReportCrediticioVM = ProcessingReportCrediticio(ClienteId, CompanyId);
                var ResultCirculoCredito = CirculoCredito.GetReporCrediticio(ProcessingReportCrediticioVM);


                ResponseCirculoCredito = ResultCirculoCredito.Content;

                if (!ResultCirculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");


                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                    $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingReportCrediticioVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{ResponseCirculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, null, null, null, true, CreTransaccionesCirculoCredito.SolicitarReporteCrediticio, UserId.Value);
                try
                {
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                    _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, true);

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestCirculoCredito != null)
                    {

                        CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingReportCrediticioVM) ?? Vacio}", UserId.Value);
                        CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{ResponseCirculoCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, null, null, null, false, CreTransaccionesCirculoCredito.SolicitarReporteCrediticio, UserId.Value);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                        _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }

        }

        public bool GetReporteCreditoConsolidadoFicoPLDCheck1(int ClienteId, int? UserId, int CompanyId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();
            CreCirculoCredito CreCirculoCredito = new CreCirculoCredito();
            ReportCrediticioVM ProcessingReportCrediticioVM = null;
            string ResponseCirculoCredito = null;
            string requestCirculoCredito = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId}";
            try
            {
                string ApiBaseSandBox = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseSandBox").Valor;
                string ApiKeySandBox = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeySandBox").Valor);
                string ApiReportConsolidadoUrl = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiReportConsolidadoUrl").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeySandBox, ApiBaseSandBox, ApiReportConsolidadoUrl, "", "", "");
                ProcessingReportCrediticioVM = ProcessingReportCrediticio(ClienteId, CompanyId);
                var ResultCirculoCredito = CirculoCredito.GetReportCrediticioFicoPLDCheck(ProcessingReportCrediticioVM);


                ResponseCirculoCredito = ResultCirculoCredito.Content;

                if (!ResultCirculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");
                Response_CC_ReportCrediticioFicoPLDCheckVM responseDataReport = JsonConvert.DeserializeObject<Response_CC_ReportCrediticioFicoPLDCheckVM>(ResponseCirculoCredito);
                AddResponseCirculoCredito(CreCirculoCredito, responseDataReport, ClienteId, UserId);

                _CreCirculoCreditoRepository.Add(CreCirculoCredito);
                _UnitOfWork.Commit();

                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                    $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingReportCrediticioVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{ResponseCirculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, null, null, null, true, CreTransaccionesCirculoCredito.SolicitarReporteCrediticio, UserId.Value);
                try
                {
                    return true;
                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }


            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        public decimal? GuardIAnScore(int ClienteId, string FolioConsulta, string FolioOtorgantes, int? UserId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();

            string responseCiculoCredito = null;
            string requestCirculoCredito = $"{nameof(FolioConsulta)}:{FolioConsulta}," +
                $"{nameof(FolioOtorgantes)}:{FolioOtorgantes},{nameof(UserId)}:{UserId}";

            CirculoCreditoGuardIAnScoreVM ProcessingGuardIAnScoreVM = null;
            try
            {
                string ApiBaseSandBox = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseSandBox").Valor;
                string ApiKeySandBox = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeySandBox").Valor);
                string ApiGuardIAnScoreUrl = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiGuardIAnScoreUrl").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeySandBox, ApiBaseSandBox, ApiGuardIAnScoreUrl, "", "", "");
                ProcessingGuardIAnScoreVM = ProcessingGuardIAnScore(FolioConsulta, FolioOtorgantes);
                var ResultCirculoCredito = CirculoCredito.GetGuardIAnScore(ProcessingGuardIAnScoreVM);
                responseCiculoCredito = ResultCirculoCredito.Content;

                if (!ResultCirculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");

                dynamic ResponseGuardIAn = JsonConvert.DeserializeObject<dynamic>(ResultCirculoCredito.Content);

                decimal Score = ResponseGuardIAn.score;

                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{requestCirculoCredito ?? Vacio}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingGuardIAnScoreVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, Score.ToString(), null, null, true, CreTransaccionesCirculoCredito.SolicitarGuardIAnScore, UserId.Value);

                try
                {
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                    _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                    _UnitOfWork.Commit();
                    return Score;

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestCirculoCredito != null)
                    {

                        CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingGuardIAnScoreVM) ?? Vacio}", UserId.Value);
                        CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, null ?? Vacio, null, null, false, CreTransaccionesCirculoCredito.SolicitarGuardIAnScore, UserId.Value);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                        _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public ScoreLoanAmountEstimatorResponseVM GetLoanAmountEstimator(int ClienteId, string FolioConsulta, string FolioOtorgantes, int? UserId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();

            string responseCiculoCredito = null;
            string requestCirculoCredito = $"{nameof(FolioConsulta)}:{FolioConsulta}," +
                $"{nameof(FolioOtorgantes)}:{FolioOtorgantes},{nameof(UserId)}:{UserId}";

            CirculoCreditoLoanAmountEstimatorByFolioVM ProcessingLoanAmountEstimatorVM = null;
            try
            {
                string ApiBaseSandBox = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseSandBox").Valor;
                string ApiKeySandBox = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeySandBox").Valor);
                string ApiLoanAmountEstimatorByFolio = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiLoanAmountEstimatorByFolio").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeySandBox, ApiBaseSandBox, ApiLoanAmountEstimatorByFolio, "", "", "");
                ProcessingLoanAmountEstimatorVM = ProcessingLoanAmountEstimatorByFolio(FolioConsulta, FolioOtorgantes);
                var ResultCirculoCredito = CirculoCredito.GetLoanAmountEstimator(ProcessingLoanAmountEstimatorVM);
                responseCiculoCredito = ResultCirculoCredito.Content;

                if (!ResultCirculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");

                ScoreLoanAmountEstimatorResponseVM ResponseLoanAmountEstimator = JsonConvert.DeserializeObject<ScoreLoanAmountEstimatorResponseVM>(ResultCirculoCredito.Content);


                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{requestCirculoCredito ?? Vacio}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingLoanAmountEstimatorVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, ResponseLoanAmountEstimator.folioConsultaLAE, null, null, true, CreTransaccionesCirculoCredito.SolicitarLoanAmountEstimator, UserId.Value);

                try
                {
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                    _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                    _UnitOfWork.Commit();
                    return ResponseLoanAmountEstimator;

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestCirculoCredito != null)
                    {

                        CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingLoanAmountEstimatorVM) ?? Vacio}", UserId.Value);
                        CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, null ?? Vacio, null, null, false, CreTransaccionesCirculoCredito.SolicitarLoanAmountEstimator, UserId.Value);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                        _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public ScoreLoanAmountEstimatorResponseVM GetLoanAmountEstimator(int ClienteId, int? UserId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();

            string responseCiculoCredito = null;
            string requestCirculoCredito = $"{nameof(ClienteId)}:{ClienteId}," +
                $"{nameof(UserId)}:{UserId}";

            CirculoCreditoLoanAmountEstimatorByPersonaVM ProcessingLoanAmountEstimatorVM = null;
            try
            {
                string ApiBaseSandBox = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseSandBox").Valor;
                string ApiKeySandBox = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeySandBox").Valor);
                string ApiLoanAmountEstimatorByPersona = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiLoanAmountEstimatorByPersona").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeySandBox, ApiBaseSandBox, ApiLoanAmountEstimatorByPersona, "", "", "");
                ProcessingLoanAmountEstimatorVM = ProcessingLoanAmountEstimatorByPersona(ClienteId);
                var ResultCirculoCredito = CirculoCredito.GetLoanAmountEstimator(ProcessingLoanAmountEstimatorVM);
                responseCiculoCredito = ResultCirculoCredito.Content;

                if (!ResultCirculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");

                ScoreLoanAmountEstimatorResponseVM ResponseLoanAmountEstimator = JsonConvert.DeserializeObject<ScoreLoanAmountEstimatorResponseVM>(ResultCirculoCredito.Content);


                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{requestCirculoCredito ?? Vacio}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingLoanAmountEstimatorVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, ResponseLoanAmountEstimator.folioConsultaLAE, null, null, true, CreTransaccionesCirculoCredito.SolicitarLoanAmountEstimator, UserId.Value);

                try
                {
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                    _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                    _UnitOfWork.Commit();
                    return ResponseLoanAmountEstimator;

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestCirculoCredito != null)
                    {

                        CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingLoanAmountEstimatorVM) ?? Vacio}", UserId.Value);
                        CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, null ?? Vacio, null, null, false, CreTransaccionesCirculoCredito.SolicitarLoanAmountEstimator, UserId.Value);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                        _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public decimal? GetFicoExtended(int ClienteId, string Folio, int? UserId, int CompanyId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();

            string responseCiculoCredito = null;
            string requestCirculoCredito = $"{nameof(ClienteId)}:{ClienteId}," +
                $"{nameof(Folio)}:{Folio},{nameof(UserId)}:{UserId}";

            CirculoCreditoFicoExtendedVM ProcessingFicoExtendedVM = null;
            try
            {
                string ApiBaseSandBox = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseSandBox").Valor;
                string ApiKeySandBox = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeySandBox").Valor);
                string ApiFicoExtended = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiFicoExtended").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeySandBox, ApiBaseSandBox, ApiFicoExtended, "", "", "");
                ProcessingFicoExtendedVM = ProcessingFicoExtended(ClienteId, Folio, CompanyId);
                var ResultCirculoCredito = CirculoCredito.GetFicoExtended(ProcessingFicoExtendedVM);
                responseCiculoCredito = ResultCirculoCredito.Content;

                if (!ResultCirculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");

                dynamic ResponseFicoExtended = JsonConvert.DeserializeObject<dynamic>(ResultCirculoCredito.Content);

                decimal Score = ResponseFicoExtended.score.valor;

                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{requestCirculoCredito ?? Vacio}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingFicoExtendedVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, Score.ToString(), null, null, true, CreTransaccionesCirculoCredito.SolicitarFicoExtended, UserId.Value);

                try
                {
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                    _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                    _UnitOfWork.Commit();
                    return Score;

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestCirculoCredito != null)
                    {

                        CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingFicoExtendedVM) ?? Vacio}", UserId.Value);
                        CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, null ?? Vacio, null, null, false, CreTransaccionesCirculoCredito.SolicitarFicoExtended, UserId.Value);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                        _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public CirculoCreditoPLDCheckResponseVM GetPLDCheck(int ClienteId, int? UserId, int CompanyId)
        {
            Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
            Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();

            string responseCiculoCredito = null;
            string requestCirculoCredito = $"{nameof(ClienteId)}:{ClienteId}," +
                $"{nameof(UserId)}:{UserId}";

            CirculoCreditoPLDCheckVM ProcessingPLDCheckVM = null;
            try
            {
                string ApiBaseSandBox = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseSandBox").Valor;
                string ApiKeySandBox = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeySandBox").Valor);
                string ApiPLDCheckUrl = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiPLDCheckUrl").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeySandBox, ApiBaseSandBox, ApiPLDCheckUrl, "", "", "");
                ProcessingPLDCheckVM = ProcessingPLDCheck(ClienteId, CompanyId);
                var ResultCirculoCredito = CirculoCredito.GetPLDCheck(ProcessingPLDCheckVM);
                responseCiculoCredito = ResultCirculoCredito.Content;

                if (!ResultCirculoCredito.Estatus)
                    throw new Exception("Error Consulta CirculoCredito");

                CirculoCreditoPLDCheckResponseVM ResponsePLDCheck = JsonConvert.DeserializeObject<CirculoCreditoPLDCheckResponseVM>(ResultCirculoCredito.Content);


                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{requestCirculoCredito ?? Vacio}," +
                    $"ProccesInternal:{JsonConvert.SerializeObject(ProcessingPLDCheckVM) ?? Vacio}", UserId.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio}", UserId.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, ResponsePLDCheck.folioConsulta, null, null, true, CreTransaccionesCirculoCredito.SolicitarPLDCheck, UserId.Value);

                try
                {
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                    _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                    _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                    _UnitOfWork.Commit();
                    return ResponsePLDCheck;

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestCirculoCredito != null)
                    {

                        CirculoCreLogRequest.AddCiruculoCreditoLog($"Request: {requestCirculoCredito ?? Vacio}," +
                            $" ProccesInternal: {JsonConvert.SerializeObject(ProcessingPLDCheckVM) ?? Vacio}", UserId.Value);
                        CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{responseCiculoCredito ?? Vacio},Error:{ex.Message}", UserId.Value);
                        CirculoCreTransacciones.AddCirculoCreditoTransaccion(ClienteId, null ?? Vacio, null, null, false, CreTransaccionesCirculoCredito.SolicitarPLDCheck, UserId.Value);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                        _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                        _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public bool SecurityTest()
        {
            try
            {
                object Attribute = new { attribute = "HolaMundo" };
                string payload = JsonConvert.SerializeObject(Attribute);
                var Credential = Credentials(payload);

                string ApiBasePROD = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiBasePROD").Valor;
                string ApiKeyPROD = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiKeyPROD").Valor);
                string ApiSecurityTestUrl = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "ApiSecurityTestUrl").Valor;

                CirculodeCredito CirculoCredito = new CirculodeCredito(ApiKeyPROD, ApiBasePROD, ApiSecurityTestUrl, Credential.Signature, Credential.Username, Credential.UserPassword);
                var ResultCirculoCredito = CirculoCredito.GetSecurityTest(Attribute);
                if (!ResultCirculoCredito.Estatus)
                    return false;

                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Privates

        private string GetCurrentUnixTimestamp()
        {
            var currentTime = DateTime.UtcNow;
            var unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            long unixTimestamp = (long)(currentTime - unixEpoch).TotalSeconds;
            return unixTimestamp.ToString();
        }
        private string FormatDateTime(DateTime FechaNacimiento)
        {
            string FormatDate = FechaNacimiento.ToString("yyyy-MM-dd");
            return FormatDate;
        }

        private string FormatDateToDMY(DateTime FechaNacimiento)
        {
            string FormatDate = FechaNacimiento.ToString("dd-MM-yyyy");
            return FormatDate;
        }
        private bool ProcessingValidateScore(int clienteId, int CompanyId)
        {
            try
            {
                var DataClient = _CreClienteRepository.GetSingle(x => x.Id == clienteId && x.CompanyId_FK == CompanyId);
                var CalifBuro = DataClient.CalifCirculoCredito;
                var FechaConsulta = DataClient.FechaConsultaCirculoCredito;
                var DiasVigenciaBuro = double.Parse(_CreParametrosRepository.GetSingle(x => x.Nombre == "DiasVigenciaConsultaBuroCredito" && x.Descripcion == "DiasVigenciaConsultaBuroCredito").Valor);

                if (FechaConsulta != null && CalifBuro != null)
                {
                    DateTime FechaVigencia = FechaConsulta.Value.AddDays(DiasVigenciaBuro);
                    if (FechaVigencia >= DateTime.Now)
                        return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        private bool ProcessingValidateFIS(int clienteId, int CompanyId)
        {
            try
            {
                var DataClient = _CreClienteRepository.GetSingle(x => x.Id == clienteId && x.CompanyId_FK == CompanyId);
                var CalifFIS = DataClient.CalifFIS;
                var FechaConsulta = DataClient.FechaConsultaFIS;
                var DiasVigenciaBuro = double.Parse(_CreParametrosRepository.GetSingle(x => x.Nombre == "DiasVigenciaConsultaBuroCredito" && x.Descripcion == "DiasVigenciaConsultaBuroCredito").Valor);

                if (FechaConsulta != null && CalifFIS != null)
                {
                    DateTime FechaVigencia = FechaConsulta.Value.AddDays(DiasVigenciaBuro);
                    if (FechaVigencia >= DateTime.Now)
                        return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        private ReportCrediticioVM ProcessingReportCrediticio(int clienteId, int CompanyId)
        {
            try
            {
                var ClientData = _CreClienteRepository.GetSingle(x => x.Id == clienteId && x.CompanyId_FK == CompanyId);
                if (ClientData == null)
                    throw new Exception("Id no existe");

                string Nacionalidad = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "Nacionalidad").Valor;

                string RFC = ClientData.CURP.Substring(0, 10);
                //if (string.IsNullOrWhiteSpace(RFC))
                //{
                //    RFC = CreateRFC(ClientData.Nombre, ClientData.ApPaterno, ClientData.ApMaterno, ClientData.FechaNacimiento);
                //    ClientData.RFC = RFC;
                //    _context.SaveChanges();
                //}

                ReportCrediticioVM Report = new ReportCrediticioVM()
                {
                    primerNombre = ClientData.Nombre,
                    apellidoPaterno = ClientData.ApPaterno,
                    apellidoMaterno = ClientData.ApMaterno,
                    fechaNacimiento = FormatDateTime(ClientData.FechaNacimiento),
                    RFC = ClientData.CURP.Substring(0, 10),
                    nacionalidad = Nacionalidad,
                    domicilio = new DomicilioBase
                    {
                        direccion = $"{ClientData.DirCalle} {ClientData.NumeroExterior}",
                        coloniaPoblacion = ClientData.DirCol,
                        delegacionMunicipio = ClientData.City.Name,
                        ciudad = ClientData.City.Name,
                        estado = GetEstadoAbreviatura(ClientData.City?.State?.Name),
                        CP = ClientData.CodigoPostal,
                    }
                };
                return Report;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private string CreateRFC(string Nombre, string ApPaterno, string ApMaterno, DateTime FechaNacimiento)
        {
            var rfc = RfcBuilder.ForNaturalPerson()
                                .WithName(Nombre)
                                .WithFirstLastName(ApPaterno)
                                .WithSecondLastName(ApMaterno)
                                .WithDate(FechaNacimiento.Year, FechaNacimiento.Month, FechaNacimiento.Day)
                                .Build();
            return rfc.ToString();
        }

        private string GetEstadoAbreviatura(string nombreEstado)
        {
            var estados = new Dictionary<string, string>
            {
                { "Aguascalientes", "AGS" },
                { "Baja California", "BC" },
                { "Baja California Sur", "BCS" },
                { "Campeche", "CAMP" },
                { "Chiapas", "CHIS" },
                { "Chihuahua", "CHIH" },
                { "Ciudad de México", "CDMX" },
                { "Coahuila de Zaragoza", "COAH" },
                { "Colima", "COL" },
                { "Durango", "DGO" },
                { "México", "MEX" },
                { "Guanajuato", "GTO" },
                { "Guerrero", "GRO" },
                { "Hidalgo", "HGO" },
                { "Jalisco", "JAL" },
                { "Michoacán de Ocampo", "MICH" },
                { "Morelos", "MOR" },
                { "Nayarit", "NAY" },
                { "Nuevo León", "NL" },
                { "Oaxaca", "OAX" },
                { "Puebla", "PUE" },
                { "Querétaro", "QRO" },
                { "Quintana Roo", "QROO" },
                { "San Luis Potosí", "SLP" },
                { "Sinaloa", "SIN" },
                { "Sonora", "SON" },
                { "Tabasco", "TAB" },
                { "Tamaulipas", "TAMP" },
                { "Tlaxcala", "TLAX" },
                { "Veracruz de Ignacio de la Llave", "VER" },
                { "Yucatán", "YUC" },
                { "Zacatecas", "ZAC" }

            };

            return estados.TryGetValue(nombreEstado, out string abreviatura) ? abreviatura : "Nombre de estado no válido";
        }

        private CirculoCreditoFISVM ProcessingFIS(int clienteId, int CompanyId)
        {
            try
            {
                var ClientData = _CreClienteRepository.GetSingle(x => x.Id == clienteId && x.CompanyId_FK == CompanyId);
                if (ClientData == null)
                    throw new Exception("Id no existe");

                string Nacionalidad = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "Nacionalidad").Valor;


                string RFC = ClientData.INE.Substring(0, 10);
                //if (string.IsNullOrWhiteSpace(RFC))
                //{
                //    RFC = CreateRFC(ClientData.Nombre, ClientData.ApPaterno, ClientData.ApMaterno, ClientData.FechaNacimiento);
                //    ClientData.RFC = RFC;
                //    _context.SaveChanges();
                //}

                CirculoCreditoFISVM Fis = new CirculoCreditoFISVM()
                {
                    primerNombre = ClientData.Nombre,
                    apellidoPaterno = ClientData.ApPaterno,
                    apellidoMaterno = ClientData.ApMaterno,
                    fechaNacimiento = FormatDateToDMY(ClientData.FechaNacimiento),
                    RFC = ClientData.CURP.Substring(0, 10),
                    CURP = ClientData.CURP,
                    nacionalidad = Nacionalidad,
                    domicilio = new DomicilioBase
                    {
                        direccion = $"{ClientData.DirCalle} {ClientData.NumeroExterior}",
                        coloniaPoblacion = ClientData.DirCol,
                        delegacionMunicipio = ClientData.City.Name,
                        ciudad = ClientData.City.Name,
                        estado = GetEstadoAbreviatura(ClientData.City.State.Name),
                        CP = ClientData.CodigoPostal,
                    }

                };
                return Fis;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private CirculoCreditoGuardIAnScoreVM ProcessingGuardIAnScore(string FolioConsulta, string FolioOtorgantes)
        {
            try
            {
                CirculoCreditoGuardIAnScoreVM GuardIAnScore = new CirculoCreditoGuardIAnScoreVM()
                {
                    creditReport = new GuardIAnCreditReportVM
                    {
                        idFolioConsultaReporte = FolioConsulta,
                        folioOtorgante = FolioOtorgantes
                    }

                };
                return GuardIAnScore;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private CirculoCreditoLoanAmountEstimatorByFolioVM ProcessingLoanAmountEstimatorByFolio(string FolioConsulta, string FolioOtorgantes)
        {

            try
            {
                string Segmento = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "Segmento").Valor;

                CirculoCreditoLoanAmountEstimatorByFolioVM LoanAmountEstimator = new CirculoCreditoLoanAmountEstimatorByFolioVM()
                {
                    folioOtorgante = FolioOtorgantes,
                    segmento = Segmento,
                    folioConsulta = FolioConsulta

                };
                return LoanAmountEstimator;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private CirculoCreditoLoanAmountEstimatorByPersonaVM ProcessingLoanAmountEstimatorByPersona(int ClientId)
        {

            try
            {
                string Segmento = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "Segmento").Valor;
                string FolioOtorgante = "1";
                var DataClient = _CreClienteRepository.GetSingle(x => x.Id == ClientId);

                CirculoCreditoLoanAmountEstimatorByPersonaVM LoanAmountEstimator = new CirculoCreditoLoanAmountEstimatorByPersonaVM()
                {
                    folioOtorgante = FolioOtorgante,
                    segmento = Segmento,
                    persona = new LoanAmountEstimatorPersonaVM
                    {
                        primerNombre = DataClient.Nombre,
                        apellidoPaterno = DataClient.ApPaterno,
                        apellidoMaterno = DataClient.ApMaterno,
                        fechaNacimiento = FormatDateTime(DataClient.FechaNacimiento),
                        RFC = DataClient.RFC,
                        domicilio = new LoanAmountEstimatorDomicilioVM
                        {
                            direccion = $"{DataClient.DirCalle} {DataClient.NumeroExterior}",
                            colonia = DataClient.DirCol,
                            municipio = "CIUDAD DE MEXICO",
                            ciudad = DataClient.DirCiudad,
                            estado = DataClient.DirEstado,
                            CP = DataClient.CodigoPostal,
                        }
                    }

                };
                return LoanAmountEstimator;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private CirculoCreditoFicoExtendedVM ProcessingFicoExtended(int CreditoId, string Folio, int CompanyId)
        {
            try
            {
                var DataCliente = _CreClienteRepository.GetSingle(x => x.Id == CreditoId && x.CompanyId_FK == CompanyId);

                string RFC = DataCliente.INE.Substring(0, 10);
                //if (string.IsNullOrWhiteSpace(RFC))
                //{
                //    RFC = CreateRFC(DataCliente.Nombre, DataCliente.ApPaterno, DataCliente.ApMaterno, DataCliente.FechaNacimiento);
                //    DataCliente.RFC = RFC;
                //    _context.SaveChanges();
                //}

                CirculoCreditoFicoExtendedVM FicoExtended = new CirculoCreditoFicoExtendedVM()
                {
                    folio = Folio,
                    persona = new FicoExtendedPersonaVM
                    {
                        nombres = DataCliente.Nombre,
                        apellidoPaterno = DataCliente.ApPaterno,
                        apellidoMaterno = DataCliente.ApMaterno,
                        fechaNacimiento = FormatDateTime(DataCliente.FechaNacimiento),
                        RFC = RFC,
                        domicilio = new DomicilioBase
                        {
                            direccion = $"{DataCliente.DirCalle} {DataCliente.NumeroExterior}",
                            coloniaPoblacion = DataCliente.DirCol,
                            ciudad = DataCliente.DirCiudad,
                            CP = DataCliente.CodigoPostal,
                            delegacionMunicipio = DataCliente.DirCiudad,
                            estado = DataCliente.DirEstado,
                        }

                    }

                };
                return FicoExtended;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private CirculoCreditoPLDCheckVM ProcessingPLDCheck(int ClienteId, int CompanyId)
        {

            try
            {
                var DataCliente = _CreClienteRepository.GetSingle(x => x.Id == ClienteId && x.CompanyId_FK == CompanyId);

                CirculoCreditoPLDCheckVM PLDCheck = new CirculoCreditoPLDCheckVM()
                {
                    nombres = DataCliente.Nombre,
                    apellidoPaterno = DataCliente.ApPaterno,
                    apellidoMaterno = DataCliente.ApMaterno

                };
                return PLDCheck;

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private object GetScoreExist(int clienteId, int? Userid, string request, int CompanyId)
        {
            try
            {
                var DataCliente = _CreClienteRepository.GetSingle(x => x.Id == clienteId && x.CompanyId_FK == CompanyId);
                decimal Score = DataCliente.CalifCirculoCredito.Value;
                int? CirculoCreditoId = DataCliente.CirculoCredito?.LastOrDefault()?.Id;

                Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
                Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
                Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();

                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{request}", Userid.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{nameof(Score)}:{Score}", Userid.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(clienteId, Score.ToString(), null, null, true, CreTransaccionesCirculoCredito.SolicitarScoreExistent, Userid.Value);

                _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                _UnitOfWork.Commit();

                return new { Score, CirculoCreditoId };

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private string GetFISExist(int clienteId, int? Userid, string request, int CompanyId)
        {
            try
            {
                var DataCliente = _CreClienteRepository.GetSingle(x => x.Id == clienteId && x.CompanyId_FK == CompanyId);
                decimal Score = DataCliente.CalifFIS.Value;

                Cre_CirculoCreditoLog CirculoCreLogRequest = new Cre_CirculoCreditoLog();
                Cre_CirculoCreditoLog CirculoCreLogResponse = new Cre_CirculoCreditoLog();
                Cre_CirculoCreditoTransacciones CirculoCreTransacciones = new Cre_CirculoCreditoTransacciones();

                CirculoCreLogRequest.AddCiruculoCreditoLog($"Request:{request}", Userid.Value);
                CirculoCreLogResponse.AddCiruculoCreditoLog($"Response:{nameof(Score)}:{Score}", Userid.Value);
                CirculoCreTransacciones.AddCirculoCreditoTransaccion(clienteId, Score.ToString(), null, null, true, CreTransaccionesCirculoCredito.SolicitarFISExistent, Userid.Value);

                _CreCirculoCreditoLogRepository.Add(CirculoCreLogRequest);
                _CreCirculoCreditoLogRepository.Add(CirculoCreLogResponse);
                _CreCirculoCreditoTransaccionesRepository.Add(CirculoCreTransacciones);
                _UnitOfWork.Commit();

                return Score.ToString();

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private ScoreCrediticioVM ProcessingScoreCrediticio(int clienteId, int CompanyId)
        {
            try
            {
                var DataClient = _CreClienteRepository.GetSingle(x => x.Id == clienteId && x.CompanyId_FK == CompanyId);

                ScoreCrediticioVM scorecredito = new ScoreCrediticioVM
                {
                    folio = GetCurrentUnixTimestamp(),
                    persona = new ViewModels.CirculoCredito.Persona
                    {
                        nombres = DataClient.Nombre,
                        apellidoPaterno = DataClient.ApPaterno,
                        apellidoMaterno = DataClient.ApMaterno,
                        fechaNacimiento = FormatDateTime(DataClient.FechaNacimiento),
                        RFC = DataClient.CURP,

                        domicilio = new DomicilioBase
                        {
                            direccion = $"{DataClient.DirCalle} {DataClient.NumeroExterior}",
                            coloniaPoblacion = DataClient.DirCol,
                            delegacionMunicipio = "GUSTAVO A MADERO",
                            ciudad = DataClient.DirCiudad,
                            estado = GetEstadoAbreviatura(DataClient.DirEstado),
                            CP = DataClient.CodigoPostal
                        }
                    }

                };
                return scorecredito;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        private static byte[] ConvertHexStringToByteArray(string hexString)
        {
            hexString = hexString.Replace(":", "").Replace(" ", "");
            byte[] bytes = new byte[hexString.Length / 2];
            for (int i = 0; i < hexString.Length; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
            }
            return bytes;
        }

        public static string SignPayload(string payload, string privateKeyHex)
        {
            byte[] privateKeyBytes = ConvertHexStringToByteArray(privateKeyHex);
            byte[] dataBytes = Encoding.UTF8.GetBytes(payload);

            var curve = SecNamedCurves.GetByName("secp384r1");
            var domainParams = new ECDomainParameters(curve.Curve, curve.G, curve.N, curve.H);

            BigInteger privateKey = new BigInteger(1, privateKeyBytes);
            ECPrivateKeyParameters privateKeyParams = new ECPrivateKeyParameters(privateKey, domainParams);

            ISigner signer = SignerUtilities.GetSigner("SHA-256withECDSA");
            signer.Init(true, privateKeyParams);
            signer.BlockUpdate(dataBytes, 0, dataBytes.Length);

            byte[] signedBytes = signer.GenerateSignature();

            return ConvertToHexString(signedBytes);
        }

        private static string ConvertToHexString(byte[] bytes)
        {
            StringBuilder hexString = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes)
            {
                hexString.AppendFormat("{0:X2}", b);
            }
            return hexString.ToString();
        }

        private CirculoCredentialsVM Credentials(string payload)
        {
            string Username = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "UsernamePROD").Valor);
            string UserPassword = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "UserPasswordPROD").Valor);
            string PrivateKeyHex = EncryptionService.Decrypt(_CreCirculoCreditoConfigRepository.GetSingle(x => x.Nombre == "PrivateKeyHex").Valor);

            string Signature = SignPayload(payload, PrivateKeyHex);

            return new CirculoCredentialsVM { Username = Username, UserPassword = UserPassword, Signature = Signature };
        }

        #region CreCirculoCredito

        public void AddResponseCirculoCredito(CreCirculoCredito CirculoCredito, Response_CC_ReportCrediticioFicoPLDCheckVM ResponseReport, int ClienteId, int? UserId)
        {
            try
            {

                var List_CC_Residencia = _CreCatCirculoCreditoResidenciaRepository.All.ToDictionary(r => r.Clave, r => r.Id);
                var List_CC_EstadoCivil = _CreCatCirculoCreditoEstadoCivilaRepository.All.ToDictionary(r => r.Clave, r => r.Id);
                var List_CC_UnidadMonetaria = _CreCatCirculoCreditoUnidadMonetariaRepository.All.ToDictionary(r => r.Valor, r => r.Id);
                var List_CC_Responsabilidad = _CreCatCirculoCreditoTipoResponsabilidadRepository.All.ToDictionary(r => r.Clave, r => r.Id);
                var List_CC_Cuenta = _CreCatCirculoCreditoTipoCuentaRepository.All.ToDictionary(r => r.Clave, r => r.Id);
                var List_CC_Credito = _CreCatCirculoCreditoTipoCreditoRepository.All.ToDictionary(r => r.Clave, r => r.Id);
                var List_CC_FrecuenciaPagos = _CreCatCirculoCreditoFrecuenciaPagosRepository.All.ToDictionary(r => r.Clave, r => r.Id);
                var List_CC_Prevencion = _CreCatCirculoCreditoPrevencionRepository.All.ToDictionary(r => r.Clave, r => r.Id);
                var List_CC_TipoDomicilio = _CreCatCirculoCreditoTipoDomicilioRepository.All.ToDictionary(r => r.Clave, r => r.Id);
                var List_CC_TipoAsentamiento = _CreCatCirculoCreditoTipoAsentamientoRepository.All.ToDictionary(r => r.Clave, r => r.Id);
                var List_CC_Razones = _CreCatCirculoCreditoRazonesRepository.All.ToDictionary(r => r.Razon, r => r.Id);

                CirculoCredito.FolioConsulta = ResponseReport.folioConsulta;
                CirculoCredito.FolioConsultaOtorgante = ResponseReport.folioConsultaOtorgante;
                CirculoCredito.ClaveOtorgante = ResponseReport.claveOtorgante;
                CirculoCredito.DeclaracionesConsumidor = ResponseReport.declaracionesConsumidor;
                CirculoCredito.Cre_CC_Cliente_FK = ClienteId;

                CirculoCredito.Created_Date = DateTime.Now;
                CirculoCredito.Created_User = UserId.Value;

                if (ResponseReport.persona != null)
                {
                    CirculoCredito.CC_Persona = new CreCirculoCreditoPersona
                    {
                        ApellidoPaterno = ResponseReport.persona.apellidoPaterno,
                        ApellidoMaterno = ResponseReport.persona.apellidoMaterno,
                        Nombres = ResponseReport.persona.nombres,
                        FechaNacimiento = FormatDateTimeCirculoCredito(ResponseReport.persona.fechaNacimiento),
                        RFC = ResponseReport.persona.RFC,
                        Nacionalidad = ResponseReport.persona.nacionalidad,
                        Cre_Cat_CC_ResidenciaId_FK = ResponseReport.persona.residencia != null ?
                        (List_CC_Residencia.TryGetValue(ResponseReport.persona.residencia, out int ResidenciaId) ?
                        (int?)ResidenciaId : null) : null,

                        Cre_Cat_CC_EstadoCivil_FK = ResponseReport.persona.estadoCivil != null ?
                        (List_CC_EstadoCivil.TryGetValue(ResponseReport.persona.estadoCivil, out int EdoCivilId) ?
                        (int?)EdoCivilId : null) : null,


                        Sexo = GetTypeSex(ResponseReport.persona.sexo),
                        NumeroDependientes = ResponseReport.persona.numeroDependientes,
                        Created_Date = DateTime.Now,
                        Created_User = UserId.Value,

                    };
                }

                if (ResponseReport.consultas != null)
                {
                    CirculoCredito.CC_Consultas = ResponseReport.consultas.Select(CC_Consulta => new Cre_CirculoCreditoConsulta
                    {
                        FechaConsulta = CC_Consulta.fechaConsulta != null ? FormatDateTimeCirculoCredito(CC_Consulta.fechaConsulta) : (DateTime?)null,
                        NombreOtorgante = CC_Consulta.nombreOtorgante ?? null,
                        TelefonoOtorgante = CC_Consulta.telefonoOtorgante ?? null,
                        TipoCredito = CC_Consulta.tipoCredito != null? GetTypeCredit(CC_Consulta.tipoCredito) : null,

                        Cre_Cat_CC_UnidadMonetaria_FK = CC_Consulta.claveUnidadMonetaria != null ?
                       (List_CC_UnidadMonetaria.TryGetValue(CC_Consulta.claveUnidadMonetaria, out int UnidadMonedaId) ?
                       (int?)UnidadMonedaId : null) : null,

                        ImporteCredito = CC_Consulta.importeCredito,

                        Cre_Cat_CC_TipoResponsabilidad_FK = CC_Consulta.tipoResponsabilidad != null ?
                       (List_CC_Responsabilidad.TryGetValue(CC_Consulta.tipoResponsabilidad, out int ResponsabilidadId) ?
                       (int?)ResponsabilidadId : null) : null,



                        Created_Date = DateTime.Now,
                        Created_User = UserId.Value,

                    }).ToList();
                }

                if (ResponseReport.creditos != null)
                {
                    CirculoCredito.CC_Creditos = ResponseReport.creditos.Select(CC_Creditos => new Cre_CirculoCreditoCreditos
                    {
                        CC_CAN = CC_Creditos.CAN != null ? new Cre_CirculoCreditoCAN
                        {
                            IdentificadorCAN = GetIdentificadorCAN(CC_Creditos.CAN.identificadorCAN),
                            PrelacionOrigen = CC_Creditos.CAN.prelacionOrigen,
                            PrelacionActual = CC_Creditos.CAN.prelacionActual,
                            FechaAperturaCAN = CC_Creditos.CAN.fechaAperturaCAN != null ?
                            FormatDateTimeCirculoCredito(CC_Creditos.CAN.fechaAperturaCAN) : (DateTime?)null,

                            FechaCancelacionCAN = CC_Creditos.CAN.fechaCancelacionCAN != null ?
                            FormatDateTimeCirculoCredito(CC_Creditos.CAN.fechaCancelacionCAN) : (DateTime?)null,

                            HistoricoCAN = GetHistoricoCAN(CC_Creditos.CAN.historicoCAN),
                            FechaMACAN = CC_Creditos.CAN.fechaMACAN != null ?
                            FormatDateTimeCirculoCredito(CC_Creditos.CAN.fechaMACAN) : (DateTime?)null,

                            Created_Date = DateTime.Now,
                            Created_User = UserId.Value,
                        } : null,
                        FechaActualizacion = CC_Creditos.fechaActualizacion != null ?
                        FormatDateTimeCirculoCredito(CC_Creditos.fechaActualizacion) : (DateTime?)null,

                        RegistroImpugnado = CC_Creditos.registroImpugnado,
                        NombreOtorgante = CC_Creditos.nombreOtorgante,
                        CuentaActual = CC_Creditos.cuentaActual,

                        Cre_Cat_CC_TipoResponsabilidad_FK = CC_Creditos.tipoResponsabilidad != null ?
                       (List_CC_Responsabilidad.TryGetValue(CC_Creditos.tipoResponsabilidad, out int ResponsabilidadId) ?
                       (int?)ResponsabilidadId : null) : null,

                        Cre_Cat_CC_TipoCuenta_FK = CC_Creditos.tipoCuenta != null ?
                       (List_CC_Cuenta.TryGetValue(CC_Creditos.tipoCuenta, out int CuentaId) ?
                       (int?)CuentaId : null) : null,

                        Cre_Cat_CC_TipoCredito_FK = CC_Creditos.tipoCredito != null ?
                       (List_CC_Credito.TryGetValue(CC_Creditos.tipoCredito, out int CreditoId) ?
                       (int?)CreditoId : null) : null,

                        Cre_Cat_CC_UnidadMonetaria_FK = CC_Creditos.claveUnidadMonetaria != null ?
                       (List_CC_UnidadMonetaria.TryGetValue(CC_Creditos.claveUnidadMonetaria, out int UnidadMonedaId) ?
                       (int?)UnidadMonedaId : null) : null,

                        ValorActivoValuacion = CC_Creditos.valorActivoValuacion,
                        NumeroPagos = CC_Creditos.numeroPagos,

                        Cre_Cat_CC_FrecuenciaPagos_FK = CC_Creditos.frecuenciaPagos != null ?
                       (List_CC_FrecuenciaPagos.TryGetValue(CC_Creditos.frecuenciaPagos, out int FrecuenciaPagoId) ?
                       (int?)FrecuenciaPagoId : null) : null,

                        MontoPagar = CC_Creditos.montoPagar,

                        FechaAperturaCuenta = CC_Creditos.fechaAperturaCuenta != null ?
                        FormatDateTimeCirculoCredito(CC_Creditos.fechaAperturaCuenta) : (DateTime?)null,

                        FechaUltimoPago = CC_Creditos.fechaUltimoPago != null ?
                        FormatDateTimeCirculoCredito(CC_Creditos.fechaUltimoPago) : (DateTime?)null,

                        FechaUltimaCompra = CC_Creditos.fechaUltimaCompra != null ?
                        FormatDateTimeCirculoCredito(CC_Creditos.fechaUltimaCompra) : (DateTime?)null,

                        FechaReporte = CC_Creditos.fechaReporte != null ?
                        FormatDateTimeCirculoCredito(CC_Creditos.fechaReporte) : (DateTime?)null,

                        CreditoMaximo = CC_Creditos.creditoMaximo,
                        SaldoActual = CC_Creditos.saldoActual,
                        LimiteCredito = CC_Creditos.limiteCredito,
                        SaldoVencido = CC_Creditos.saldoVencido,
                        NumeroPagosVencidos = CC_Creditos.numeroPagosVencidos,
                        PagoActual = CC_Creditos.pagoActual,
                        HistoricoPagos = CC_Creditos.historicoPagos,
                        TotalPagosReportados = CC_Creditos.totalPagosReportados,
                        PeorAtraso = CC_Creditos.peorAtraso,
                        FechaPeorAtraso = CC_Creditos.fechaPeorAtraso != null ?
                        FormatDateTimeCirculoCredito(CC_Creditos.fechaPeorAtraso) : (DateTime?)null,

                        SaldoVencidoPeorAtraso = CC_Creditos.saldoVencidoPeorAtraso,

                        Cre_Cat_CC_Prevencion_FK = CC_Creditos.clavePrevencion != null ?
                       (List_CC_Prevencion.TryGetValue(CC_Creditos.clavePrevencion, out int PrevencionId) ?
                       (int?)PrevencionId : null) : null,

                        FechaCierreCuenta = CC_Creditos.fechaCierreCuenta != null ?
                        FormatDateTimeCirculoCredito(CC_Creditos.fechaCierreCuenta) : (DateTime?)null,

                        Created_Date = DateTime.Now,
                        Created_User = UserId.Value,

                    }).ToList();
                }

                if (ResponseReport.domicilios != null)
                {
                    CirculoCredito.CC_Domicilios = ResponseReport.domicilios.Select(CC_Domicilio => new Cre_CirculoCreditoDomicilios
                    {
                        Direccion = CC_Domicilio.direccion,
                        ColoniaPoblacion = CC_Domicilio.coloniaPoblacion,
                        DelegacionMunicipio = CC_Domicilio.delegacionMunicipio,
                        Ciudad = CC_Domicilio.ciudad,
                        Estado = CC_Domicilio.estado != null ? ObtenerEstadoPorClave(CC_Domicilio.estado) : null,
                        CP = CC_Domicilio.CP,
                        FechaResidencia = CC_Domicilio.fechaResidencia != null ?
                        FormatDateTimeCirculoCredito(CC_Domicilio.fechaResidencia) : (DateTime?)null,

                        FechaRegistroDomicilio = CC_Domicilio.fechaRegistroDomicilio != null ?
                        FormatDateTimeCirculoCredito(CC_Domicilio.fechaRegistroDomicilio) : (DateTime?)null,

                        NumeroTelefono = CC_Domicilio.numeroTelefono,
                        Cre_Cat_CC_TipoDomicilio_FK = CC_Domicilio.tipoDomicilio != null ?
                       (List_CC_TipoDomicilio.TryGetValue(CC_Domicilio.tipoDomicilio, out int TipoDomicilioId) ?
                       (int?)TipoDomicilioId : null) : null,

                        Cre_Cat_CC_TipoAsentamiento_FK = CC_Domicilio.tipoAsentamiento != null ?
                       (List_CC_TipoAsentamiento.TryGetValue(CC_Domicilio.tipoAsentamiento, out int TipoAsentamientoId) ?
                       (int?)TipoAsentamientoId : null) : null,


                        Created_Date = DateTime.Now,
                        Created_User = UserId.Value,

                    }).ToList();

                }

                if (ResponseReport.empleos != null)
                {
                    CirculoCredito.CC_Empleos = ResponseReport.empleos.Select(CC_Empleo => new Cre_CirculoCreditoEmpleos
                    {
                        NombreEmpresa = CC_Empleo.nombreEmpresa,
                        Direccion = CC_Empleo.direccion,
                        ColoniaPoblacion = CC_Empleo.coloniaPoblacion,
                        DelegacionMunicipio = CC_Empleo.delegacionMunicipio,
                        Ciudad = CC_Empleo.ciudad,
                        Estado = CC_Empleo.estado != null ? ObtenerEstadoPorClave(CC_Empleo.estado) : null,
                        CP = CC_Empleo.CP,
                        NumeroTelefono = CC_Empleo.numeroTelefono,
                        Extension = CC_Empleo.extension,
                        Fax = CC_Empleo.fax,
                        Puesto = CC_Empleo.puesto,
                        FechaContratacion = CC_Empleo.fechaContratacion != null ?
                        FormatDateTimeCirculoCredito(CC_Empleo.fechaContratacion) : (DateTime?)null,

                        Cre_Cat_CC_UnidadMonetaria_FK = CC_Empleo.claveMoneda != null ?
                       (List_CC_UnidadMonetaria.TryGetValue(CC_Empleo.claveMoneda, out int UnidadMonetariaId) ?
                       (int?)UnidadMonetariaId : null) : null,

                        SalarioMensual = CC_Empleo.salarioMensual,
                        FechaUltimoDiaEmpleo = CC_Empleo.fechaUltimoDiaEmpleo != null ?
                        FormatDateTimeCirculoCredito(CC_Empleo.fechaUltimoDiaEmpleo) : (DateTime?)null,

                        FechaVerificacionEmpleo = CC_Empleo.fechaVerificacionEmpleo != null ?
                        FormatDateTimeCirculoCredito(CC_Empleo.fechaVerificacionEmpleo) : (DateTime?)null,

                        Created_Date = DateTime.Now,
                        Created_User = UserId.Value,

                    }).ToList();

                }

                if (ResponseReport.scores != null)
                {
                    CirculoCredito.CC_Score = ResponseReport.scores.Select(CC_Score => new Cre_CirculoCreditoScore
                    {
                        NombreScore = CC_Score.nombreScore,
                        valor = CC_Score.valor,
                        CC_Razones = CC_Score.razones != null ? CC_Score.razones.Select(CC_Razones => new Cre_CirculoCreditoScoreRazones
                        {
                            Cre_Cat_CC_Razones_FK = CC_Razones != null ?
                           (List_CC_Razones.TryGetValue(CC_Razones, out int RazonId) ?
                           (int?)RazonId : null) : null,

                            Created_Date = DateTime.Now,
                            Created_User = UserId.Value,

                        }).ToList() : null,

                        Created_Date = DateTime.Now,
                        Created_User = UserId.Value,

                    }).ToList();

                }

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        private static TipoSexo? GetTypeSex(string TypeSex)
        {
            switch (TypeSex)
            {
                case "F":
                    return TipoSexo.F;

                case "M":
                    return TipoSexo.M;

                default:
                    return null;
            }
        }
        private string GetTypeCredit(string Clave)
        {
            var descripcion = _CreCatCirculoCreditoTipoCreditoRepository
                .GetSingle(x => x.Clave == Clave)?
                .Descripcion;
            return descripcion;
        }

        private static IdentificadorCAN? GetIdentificadorCAN(string Identificador)
        {
            switch (Identificador)
            {
                case "01":
                    return IdentificadorCAN.Activo;

                case "02":
                    return IdentificadorCAN.Cancelado;

                default:
                    return null;
            }
        }
        private static HistoricoCAN? GetHistoricoCAN(string Historico)
        {
            switch (Historico)
            {
                case "1":
                    return HistoricoCAN.Activo;

                case "2":
                    return HistoricoCAN.Cancelado;

                case "-":
                    return HistoricoCAN.No_Reportado;

                default:
                    return null;
            }
        }
        private static DateTime FormatDateTimeCirculoCredito(string Date)
        {
            string FormatoFecha = "yyyy-MM-dd";
            CultureInfo Cultura = CultureInfo.InvariantCulture;
            DateTime FormatDateTime = DateTime.ParseExact(Date, FormatoFecha, Cultura);
            return FormatDateTime;
        }
        public static string ObtenerEstadoPorClave(string clave)
        {
            var estados = new Dictionary<string, string>
            {
                { "AGS", "AGUASCALIENTES" },
                { "BC", "BAJA CALIFORNIA" },
                { "BCS", "BAJA CALIFORNIA SUR" },
                { "CAMP", "CAMPECHE" },
                { "CDMX", "CIUDAD DE MÉXICO" },
                { "CHIS", "CHIAPAS" },
                { "CHIH", "CHIHUAHUA" },
                { "COAH", "COAHUILA" },
                { "COL", "COLIMA" },
                { "DF", "DISTRITO FEDERAL" },
                { "DGO", "DURANGO" },
                { "GTO", "GUANAJUATO" },
                { "GRO", "GUERRERO" },
                { "HGO", "HIDALGO" },
                { "JAL", "JALISCO" },
                { "MEX", "ESTADO DE MÉXICO" },
                { "MICH", "MICHOACÁN" },
                { "MOR", "MORELOS" },
                { "NAY", "NAYARIT" },
                { "NL", "NUEVO LEÓN" },
                { "OAX", "OAXACA" },
                { "PUE", "PUEBLA" },
                { "QRO", "QUERÉTARO" },
                { "QROO", "QUINTANA ROO" },
                { "SLP", "SAN LUIS POTOSÍ" },
                { "SIN", "SINALOA" },
                { "SON", "SONORA" },
                { "TAB", "TABASCO" },
                { "TAMP", "TAMAULIPAS" },
                { "TLAX", "TLAXCALA" },
                { "VER", "VERACRUZ" },
                { "YUC", "YUCATÁN" },
                { "ZAC", "ZACATECAS" }
            };

            if (estados.TryGetValue(clave.ToUpper(), out string estado))
            {
                return estado;
            }
            else
            {
                return null;
            }
        }

        #endregion

        #endregion

        #region Class
        public class ScoreLoanAmountEstimatorResponseVM
        {
            public string folioOtorgante { get; set; }
            public string folioConsultaLAE { get; set; }
            public List<ScoreLoanAmountEstimatorVM> scores { get; set; }
        }

        public class ScoreLoanAmountEstimatorVM
        {
            public string numero { get; set; }
            public string valor { get; set; }
            public string minimo { get; set; }
            public string maximo { get; set; }
        }

        public class CirculoCreditoPLDCheckResponseVM
        {
            public string folioConsulta { get; set; }
            public List<CirculoCreditoPLDCheckPersonasVM> personas { get; set; }
        }
        public class CirculoCreditoPLDCheckPersonasVM
        {
            public int porcentaje { get; set; }
            public string nombre { get; set; }
            public string apellidoPaterno { get; set; }
            public string apellidoMaterno { get; set; }
            public string RFC { get; set; }
            public string CURP { get; set; }
            public string fechaNacimiento { get; set; }
            public string lista { get; set; }
            public string estatus { get; set; }
            public string dependencia { get; set; }
            public string puesto { get; set; }
            public string dispocisionesId { get; set; }
            public int CURPOk { get; set; }
            public double ingresos { get; set; }
            public string nombreCompleto { get; set; }
            public string apellidos { get; set; }
            public string entidad { get; set; }
            public string sexo { get; set; }
            public string area { get; set; }
            public string tipoPersona { get; set; }
        }


        private class CirculoCredentialsVM
        {
            public string Username { get; set; }
            public string UserPassword { get; set; }
            public string Signature { get; set; }
        }

        #endregion

    }
}
