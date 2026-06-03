using ITNS.ERP.Data;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers.BuroCredito;
using ITNS.ERP.Services.Credit.Helpers.Moffin;
using ITNS.ERP.Services.Credit.ViewModels.Moffin;
using Newtonsoft.Json;
using System;
using RfcFacil;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using static ITNS.ERP.Services.Credit.Services.MoffinService;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using ITNS.ERP.Model.Credit;
using System.Globalization;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IMoffinService
    {
        // Obtiene y almacena el score crediticio de un cliente. Si el cliente ya tiene un score vigente, devuelve el score existente.
        HttpResponseMessage ScoreCrediticio(int ClienteId, int? UserId);

        HttpResponseMessage ScoreCrediticio(ERPContext _context, int ClienteId, int? UserId);

        // Realiza una solicitud para obtener el historial laboral del IMSS y recibir la información mediante un webhook.
        bool GetIMSSJobHistory(int ClientId, int? UserId);

        // Verifica si un cliente con un RFC específico se encuentra en la lista negra del SAT.
        bool GetSatBlackList(string RFC, Moffin_TipoCuenta TipoCuenta, int? UserId);

        // Obtiene la información de la lista negra de Comply Advantage para un cliente específico.
        bool GetComplyAdvantageBlacklist(int ClientId, int? UserId, int CompanyId);

        // Obtiene el score crediticio en circulo de credito de un cliente.
        string ReporteConsolidadoV2ScoreCirculoCredito(int ClientId, int UserId, int CompanyId);

        // Realiza una Busqueda Judicial de Buho Legal.
        bool BusquedaJudicial(string PrimerNombre, string NombreComercial, int UserId);

        // Obtienes una lista de los servicios e informacion consumidos en Moffin.
        object ServiceQueries(int UserId);

        // Obtiene reporte crediticio de un cliente.
        object ReportPF(int ClientId, int UserId);

        // Realiza una solicitud para consulta de perfil de certificados Sat rfc y recibir la información mediante un webhook.
        object SATRFCCertificatesQuery(int ClientId, int UserId);

        bool ServiceQueriesLimit();

        HttpResponseMessage ReportCrediticioCirculoCredito(int ClienteId, int? UserId);
    }
    public class MoffinService : ApiController, IMoffinService
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_MoffinConfig> _CreMoffinConfigRepository;
        private readonly IEntityBaseRepository<CreCirculoCredito> _CreCirculoCreditoRepository;

        private readonly ICirculoCreditoService _CirculoCreditoService;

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
        private readonly string Vacio = "NULL";
        #endregion

        #region Constructor
        public MoffinService(
               IEntityBaseRepository<Cre_MoffinConfig> CreMoffinConfigRepository
            ,IEntityBaseRepository<CreCirculoCredito> CreCirculoCreditoRepository

            , ICirculoCreditoService CirculoCreditoService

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
            _CreMoffinConfigRepository = CreMoffinConfigRepository;
            _CreCirculoCreditoRepository = CreCirculoCreditoRepository;

            _CirculoCreditoService = CirculoCreditoService;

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
        public MoffinService()
        {
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        #endregion

        #region Actions
        public HttpResponseMessage ScoreCrediticio(int ClienteId, int? UserId)
        {
            Cre_MoffinLog MoffinLog = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            CreHstoriaConsultaBuro MoffinHistorial = new CreHstoriaConsultaBuro();
            decimal valorScore = 0;
            string responseMoffin = null;
            string requestMoffin = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId}";
            ScoreCreditVM ProcessingScore = null;

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBasePROD = _CreMoffinConfigRepository.GetSingle(x => x.Nombre == "ApiBasePROD").Valor;
                    string ApiUrlScore = _CreMoffinConfigRepository.GetSingle(x => x.Nombre == "ApiUrlScore").Valor;
                    string ApiTokenPROD = EncryptionService.Decrypt(_CreMoffinConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);

                    bool ValidateScore = ProcessingValidateScore(_context, ClienteId, UserId);
                    if (ValidateScore)
                        return Request.CreateResponse(HttpStatusCode.OK, GetScoreExist(_context, ClienteId));

                    Moffin Moffin = new Moffin(ApiTokenPROD, ApiBasePROD, ApiUrlScore);

                    ProcessingScore = ProcessingScoreCrediticio(_context, ClienteId);
                    var resultMoffin = Moffin.GetScore(ProcessingScore);
                    responseMoffin = resultMoffin.Content;

                    if (!resultMoffin.Estatus)
                        throw new Exception("Error Consulta Moffin");

                    dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);

                    valorScore = responseContent.response.json.score.value;
                    try
                    {
                        var UpdateScore = _context.CreCliente.FirstOrDefault(x => x.Id == ClienteId);
                        Cre_MoffinLog MoffinLogRquest = new Cre_MoffinLog();
                        MoffinLogRquest.AddMoffinLog($"Request: {requestMoffin ?? "null"}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingScore) ?? "null"}", UserId.Value);
                        MoffinLog.AddMoffinLog($"Response:{responseMoffin}", UserId.Value);
                        MoffinTransacciones.AddMoffinTransaccion(ClienteId.ToString(), valorScore.ToString(), null, null, true, Cre_MoffinEnums.SolicitudCalificacionCredito, UserId.Value);
                        MoffinHistorial.AddBuroCreditoHistorial(valorScore, ClienteId, UserId.Value);

                        UpdateScore.CalificacionBuro = valorScore;
                        UpdateScore.FechaConsultaBuro = DateTime.Now;
                        UpdateScore.Modified_Date = DateTime.Now;
                        UpdateScore.Modified_User = UserId.Value;

                        _context.CreMoffinLogg.Add(MoffinLogRquest);
                        _context.CreMoffinLogg.Add(MoffinLog);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.CreHstoriaConsultaBuro.Add(MoffinHistorial);

                        _context.SaveChanges();
                        return Request.CreateResponse(HttpStatusCode.OK, valorScore.ToString());
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLog.AddMoffinLog($"Request: {requestMoffin ?? "null"}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingScore) ?? "null"}", UserId.Value);
                        MoffinTransacciones.AddMoffinTransaccion(ClienteId.ToString(), valorScore.ToString() ?? "", null, null, false, Cre_MoffinEnums.SolicitudCalificacionCredito, UserId.Value);
                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreMoffinLogg.Add(MoffinLog);
                            _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                            _context.SaveChanges();
                        }
                    }

                    MoffinLog.AddMoffinLog($"Response: {responseMoffin ?? "null"}, Error: {ex.Message}.", UserId.Value);

                    using (ERPContext _context = new ERPContext())
                    {
                        _context.CreMoffinLogg.Add(MoffinLog);
                        _context.SaveChanges();
                    }

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");


                }
                catch
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }

            }

        }

        public HttpResponseMessage ScoreCrediticio(ERPContext _context, int ClienteId, int? UserId)
        {
            Cre_MoffinLog MoffinLog = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            CreHstoriaConsultaBuro MoffinHistorial = new CreHstoriaConsultaBuro();
            decimal valorScore = 0;
            string responseMoffin = null;
            string requestMoffin = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId}";
            ScoreCreditVM ProcessingScore = null;

            try
            {

                string ApiBasePROD = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBasePROD").Valor;
                string ApiUrlScore = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlScore").Valor;
                string ApiTokenPROD = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenPROD").Valor);

                bool ValidateScore = ProcessingValidateScore(_context, ClienteId, UserId);
                if (ValidateScore)
                    return Request.CreateResponse(HttpStatusCode.OK, GetScoreExist(_context, ClienteId));

                Moffin Moffin = new Moffin(ApiTokenPROD, ApiBasePROD, ApiUrlScore);

                ProcessingScore = ProcessingScoreCrediticio(_context, ClienteId);
                var resultMoffin = Moffin.GetScore(ProcessingScore);
                responseMoffin = resultMoffin.Content;

                if (!resultMoffin.Estatus)
                    throw new Exception("Error Consulta Moffin");

                dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);

                valorScore = responseContent.response.json.score.value;
                try
                {
                    var UpdateScore = _context.CreCliente.FirstOrDefault(x => x.Id == ClienteId);
                    Cre_MoffinLog MoffinLogRquest = new Cre_MoffinLog();
                    MoffinLogRquest.AddMoffinLog($"Request: {requestMoffin ?? "null"}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingScore) ?? "null"}", UserId.Value);
                    MoffinLog.AddMoffinLog($"Response:{responseMoffin}", UserId.Value);
                    MoffinTransacciones.AddMoffinTransaccion(ClienteId.ToString(), valorScore.ToString(), null, null, true, Cre_MoffinEnums.SolicitudCalificacionCredito, UserId.Value);
                    MoffinHistorial.AddBuroCreditoHistorial(valorScore, ClienteId, UserId.Value);

                    UpdateScore.CalificacionBuro = valorScore;
                    UpdateScore.FechaConsultaBuro = DateTime.Now;
                    UpdateScore.Modified_Date = DateTime.Now;
                    UpdateScore.Modified_User = UserId.Value;

                    _context.CreMoffinLogg.Add(MoffinLogRquest);
                    _context.CreMoffinLogg.Add(MoffinLog);
                    _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                    _context.CreHstoriaConsultaBuro.Add(MoffinHistorial);

                    _context.SaveChanges();
                    return Request.CreateResponse(HttpStatusCode.OK, valorScore.ToString());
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
                    if (requestMoffin != null)
                    {
                        MoffinLog.AddMoffinLog($"Request: {requestMoffin ?? "null"}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingScore) ?? "null"}", UserId.Value);
                        MoffinTransacciones.AddMoffinTransaccion(ClienteId.ToString(), valorScore.ToString() ?? "", null, null, false, Cre_MoffinEnums.SolicitudCalificacionCredito, UserId.Value);
                        _context.CreMoffinLogg.Add(MoffinLog);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();
                    }

                    MoffinLog.AddMoffinLog($"Response: {responseMoffin ?? "null"}, Error: {ex.Message}.", UserId.Value);

                    _context.CreMoffinLogg.Add(MoffinLog);
                    _context.SaveChanges();

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");


                }
                catch
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }

            }

        }

        public bool GetIMSSJobHistory(int ClientId, int? UserId)
        {
            Cre_MoffinLog MoffinLogRequest = new Cre_MoffinLog();
            Cre_MoffinLog MoffinLogResponse = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            string status = null;
            string curp = null;
            string responseMoffin = null;
            string requestMoffin = $"{nameof(ClientId)}:{ClientId},{nameof(UserId)}:{UserId}";
            MoffinIMSSJobsHistoryVM ProcessingIMSSJobs = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBaseSandBox = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBaseSandBox").Valor;
                    string ApiUrlIMSSJob = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlIMSSJob").Valor;
                    string ApiTokenSandBox = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenSandBox").Valor);

                    Moffin Moffin = new Moffin(ApiTokenSandBox, ApiBaseSandBox, ApiUrlIMSSJob);

                    ProcessingIMSSJobs = ProcessingIMSSJobsHistory(_context, ClientId);
                    var resultMoffin = Moffin.GetIMSSJobsHistory(ProcessingIMSSJobs);
                    responseMoffin = resultMoffin.Content;

                    if (!resultMoffin.Estatus)
                        throw new Exception("Error Consulta Moffin");

                    dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);

                    status = responseContent.status;
                    curp = responseContent.response.curp;
                    if (status != "PENDING")
                        throw new Exception($"Estatus:{status}");
                    if (curp == null)
                        throw new Exception($"Curp {Vacio}");
                    try
                    {

                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingIMSSJobs) ?? Vacio}", UserId.Value);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio}", UserId.Value);
                        MoffinTransacciones.AddMoffinTransaccion(ClientId.ToString(), curp ?? Vacio, status ?? Vacio, null, true, Cre_MoffinEnums.SolicitudIMSSJobsHistory, UserId.Value);

                        _context.CreMoffinLogg.Add(MoffinLogRequest);
                        _context.CreMoffinLogg.Add(MoffinLogResponse);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingIMSSJobs) ?? Vacio}", UserId.Value);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio},Error:{ex.Message ?? Vacio}", UserId.Value);

                        MoffinTransacciones.AddMoffinTransaccion(ClientId.ToString(), curp ?? Vacio, status ?? Vacio, null, false, Cre_MoffinEnums.SolicitudIMSSJobsHistory, UserId.Value);
                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreMoffinLogg.Add(MoffinLogRequest);
                            _context.CreMoffinLogg.Add(MoffinLogResponse);
                            _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                            _context.SaveChanges();
                        }
                    }
                    return false;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool GetSatBlackList(string RFC, Moffin_TipoCuenta TipoCuenta, int? UserId)
        {
            Cre_MoffinLog MoffinLogRequest = new Cre_MoffinLog();
            Cre_MoffinLog MoffinLogResponse = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            MoffinSatBlackListVM ProcessingSatBlackListVM = null;
            string responseMoffin = null;
            string requestMoffin = $"{nameof(RFC)}:{RFC},{nameof(TipoCuenta)}:{TipoCuenta.ToString()}" +
                $",{nameof(UserId)}:{UserId}";

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBaseSandBox = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBaseSandBox").Valor;
                    string ApiUrlBlckList = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlBlckList").Valor;
                    string ApiTokenSandBox = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenSandBox").Valor);

                    Moffin Moffin = new Moffin(ApiTokenSandBox, ApiBaseSandBox, ApiUrlBlckList);
                    ProcessingSatBlackListVM = ProcessingSatBlackList(RFC, TipoCuenta);
                    var resultMoffin = Moffin.GetSatBlackList(ProcessingSatBlackListVM);
                    responseMoffin = resultMoffin.Content;

                    if (!resultMoffin.Estatus)
                        throw new Exception("Error Consulta Moffin");

                    dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);
                    var BlackList = responseContent.response;
                    if (BlackList == null)
                        throw new Exception("Error Consulta Moffin");

                    try
                    {

                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, " +
                            $"ProccesInternal: {JsonConvert.SerializeObject(ProcessingSatBlackListVM) ?? Vacio}", UserId.Value);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio}", UserId.Value);
                        MoffinTransacciones.AddMoffinTransaccion(RFC, TipoCuenta.ToString() ?? Vacio, null, null, true, Cre_MoffinEnums.SolicitudSatBlackList, UserId.Value);

                        _context.CreMoffinLogg.Add(MoffinLogRequest);
                        _context.CreMoffinLogg.Add(MoffinLogResponse);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingSatBlackListVM) ?? Vacio}", UserId.Value);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio},Error:{ex.Message ?? Vacio}", UserId.Value);

                        MoffinTransacciones.AddMoffinTransaccion(RFC, TipoCuenta.ToString() ?? Vacio, null, null, false, Cre_MoffinEnums.SolicitudSatBlackList, UserId.Value);
                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreMoffinLogg.Add(MoffinLogRequest);
                            _context.CreMoffinLogg.Add(MoffinLogResponse);
                            _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                            _context.SaveChanges();
                        }
                    }
                    return false;
                }
                catch
                {
                    return false;
                }
            }
        }

        public bool GetComplyAdvantageBlacklist(int ClientId, int? UserId, int CompanyId)
        {
            Cre_MoffinLog MoffinLogRequest = new Cre_MoffinLog();
            Cre_MoffinLog MoffinLogResponse = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            MoffinComplyAdvantageBlacklistVM ProcessingComplyAdvantageBlacklistVM = null;
            string responseMoffin = null;
            string requestMoffin = $"{nameof(ClientId)}:{ClientId},{nameof(UserId)}:{UserId}" +
                $",{nameof(CompanyId)}:{CompanyId}";

            string MatchStatus = null;
            string RiskLevel = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBaseSandBox = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBaseSandBox").Valor;
                    string ApiUrlComplyAdvantageBlacklist = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlComplyAdvantageBlacklist").Valor;
                    string ApiTokenSandBox = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenSandBox").Valor);

                    Moffin Moffin = new Moffin(ApiTokenSandBox, ApiBaseSandBox, ApiUrlComplyAdvantageBlacklist);
                    ProcessingComplyAdvantageBlacklistVM = ProcessingComplyAdvantageBlacklist(_context, ClientId, CompanyId);
                    var resultMoffin = Moffin.ComplyAdvantageBlacklist(ProcessingComplyAdvantageBlacklistVM);
                    responseMoffin = resultMoffin.Content;

                    if (!resultMoffin.Estatus)
                        throw new Exception("Error Consulta Moffin");

                    dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);
                    var BlackList = responseContent.response;
                    if (BlackList == null)
                        throw new Exception("Error Consulta Moffin");

                    MatchStatus = responseContent.response.matchStatus;
                    RiskLevel = responseContent.response.riskLevel;

                    try
                    {

                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, " +
                            $"ProccesInternal: {JsonConvert.SerializeObject(ProcessingComplyAdvantageBlacklistVM) ?? Vacio}", UserId.Value);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio}", UserId.Value);
                        MoffinTransacciones.AddMoffinTransaccion(ClientId.ToString(), MatchStatus, RiskLevel, null, true, Cre_MoffinEnums.SolicitudComplyAdvantageBlacklist, UserId.Value);

                        _context.CreMoffinLogg.Add(MoffinLogRequest);
                        _context.CreMoffinLogg.Add(MoffinLogResponse);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingComplyAdvantageBlacklistVM) ?? Vacio}", UserId.Value);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio},Error:{ex.Message ?? Vacio}", UserId.Value);

                        MoffinTransacciones.AddMoffinTransaccion(ClientId.ToString(), MatchStatus, RiskLevel, null, false, Cre_MoffinEnums.SolicitudComplyAdvantageBlacklist, UserId.Value);
                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreMoffinLogg.Add(MoffinLogRequest);
                            _context.CreMoffinLogg.Add(MoffinLogResponse);
                            _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                            _context.SaveChanges();
                        }
                    }
                    return false;
                }
                catch
                {
                    return false;
                }
            }
        }

        public string ReporteConsolidadoV2ScoreCirculoCredito(int ClientId, int UserId, int CompanyId)
        {
            Cre_MoffinLog MoffinLogRequest = new Cre_MoffinLog();
            Cre_MoffinLog MoffinLogResponse = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            MoffinReporteConsolidadoV2ScoreVM ProcessingReporteConsolidadoV2ScoreVM = null;
            string responseMoffin = null;
            string requestMoffin = $"{nameof(ClientId)}:{ClientId},{nameof(UserId)}:{UserId}" +
                $",{nameof(CompanyId)}:{CompanyId}";

            string Score = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBaseSandBox = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBaseSandBox").Valor;
                    string ApiUrlReportConsolidadoV2Score = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlReportConsolidadoV2Score").Valor;
                    string ApiTokenSandBox = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenSandBox").Valor);

                    Moffin Moffin = new Moffin(ApiTokenSandBox, ApiBaseSandBox, ApiUrlReportConsolidadoV2Score);
                    ProcessingReporteConsolidadoV2ScoreVM = ProcessingReporteConsolidadoV2ScoreCirculoCredito(_context, ClientId, CompanyId);
                    var resultMoffin = Moffin.ReporteConsolidadoV2ScoreCirculoCredito(ProcessingReporteConsolidadoV2ScoreVM);
                    responseMoffin = resultMoffin.Content;

                    if (!resultMoffin.Estatus)
                        throw new Exception("Error Consulta Moffin");

                    dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);

                    Score = responseContent.response.riskLevel;

                    try
                    {

                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, " +
                            $"ProccesInternal: {JsonConvert.SerializeObject(ProcessingReporteConsolidadoV2ScoreVM) ?? Vacio}", UserId);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio}", UserId);
                        MoffinTransacciones.AddMoffinTransaccion(ClientId.ToString(), Score, null, null, true, Cre_MoffinEnums.SolicitudReporteConsolidadoV2ScoreCirculoCredito, UserId);

                        _context.CreMoffinLogg.Add(MoffinLogRequest);
                        _context.CreMoffinLogg.Add(MoffinLogResponse);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();
                        return Score;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingReporteConsolidadoV2ScoreVM) ?? Vacio}", UserId);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio},Error:{ex.Message ?? Vacio}", UserId);

                        MoffinTransacciones.AddMoffinTransaccion(ClientId.ToString(), Score, null, null, false, Cre_MoffinEnums.SolicitudReporteConsolidadoV2ScoreCirculoCredito, UserId);
                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreMoffinLogg.Add(MoffinLogRequest);
                            _context.CreMoffinLogg.Add(MoffinLogResponse);
                            _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                            _context.SaveChanges();
                        }
                    }
                    return null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public bool BusquedaJudicial(string PrimerNombre, string NombreComercial, int UserId)
        {
            Cre_MoffinLog MoffinLogRequest = new Cre_MoffinLog();
            Cre_MoffinLog MoffinLogResponse = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            MoffinBusquedaJudicialVM ProcessingBusquedaJudicialVM = null;
            string responseMoffin = null;
            string requestMoffin = $"{nameof(PrimerNombre)}:{PrimerNombre},{nameof(NombreComercial)}:{NombreComercial}" +
                $",{nameof(UserId)}:{UserId}";

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBaseSandBox = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBaseSandBox").Valor;
                    string ApiUrlBusquedaJudicial = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlBusquedaJudicial").Valor;
                    string ApiTokenSandBox = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenSandBox").Valor);

                    Moffin Moffin = new Moffin(ApiTokenSandBox, ApiBaseSandBox, ApiUrlBusquedaJudicial);
                    ProcessingBusquedaJudicialVM = ProcessingBusquedaJudicial(_context, PrimerNombre, NombreComercial);
                    var resultMoffin = Moffin.BusquedaJudicial(ProcessingBusquedaJudicialVM);
                    responseMoffin = resultMoffin.Content;

                    if (!resultMoffin.Estatus)
                        throw new Exception("Error Consulta Moffin");

                    dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);
                    try
                    {

                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, " +
                            $"ProccesInternal: {JsonConvert.SerializeObject(ProcessingBusquedaJudicialVM) ?? Vacio}", UserId);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio}", UserId);
                        MoffinTransacciones.AddMoffinTransaccion(PrimerNombre, NombreComercial, null, null, true, Cre_MoffinEnums.SolicitudBusquedaJudicial, UserId);

                        _context.CreMoffinLogg.Add(MoffinLogRequest);
                        _context.CreMoffinLogg.Add(MoffinLogResponse);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingBusquedaJudicialVM) ?? Vacio}", UserId);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio},Error:{ex.Message ?? Vacio}", UserId);

                        MoffinTransacciones.AddMoffinTransaccion(PrimerNombre, NombreComercial, null, null, false, Cre_MoffinEnums.SolicitudBusquedaJudicial, UserId);
                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreMoffinLogg.Add(MoffinLogRequest);
                            _context.CreMoffinLogg.Add(MoffinLogResponse);
                            _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                            _context.SaveChanges();
                        }
                    }
                    return false;
                }
                catch
                {
                    return false;
                }
            }
        }

        public object ServiceQueries(int UserId)
        {
            Cre_MoffinLog MoffinLogRequest = new Cre_MoffinLog();
            Cre_MoffinLog MoffinLogResponse = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            string responseMoffin = null;
            string requestMoffin = $"{nameof(UserId)}:{UserId}";

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBasePROD = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBasePROD").Valor;
                    string ApiUrlServiceQueries = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlServiceQueries").Valor;
                    string ApiTokenPROD = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenPROD").Valor);

                    Moffin Moffin = new Moffin(ApiTokenPROD, ApiBasePROD, ApiUrlServiceQueries);
                    var resultMoffin = Moffin.GetServiceQueries(null);
                    responseMoffin = resultMoffin.Content;

                    if (!resultMoffin.Estatus)
                        throw new Exception("Error Consulta Moffin");

                    dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);
                    try
                    {

                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}", UserId);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio}", UserId);
                        MoffinTransacciones.AddMoffinTransaccion(UserId.ToString(), null, null, null, true, Cre_MoffinEnums.SolicitudConsultasdeServicios, UserId);

                        _context.CreMoffinLogg.Add(MoffinLogRequest);
                        //_context.CreMoffinLogg.Add(MoffinLogResponse);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();
                        return responseContent;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}", UserId);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio},Error:{ex.Message ?? Vacio}", UserId);

                        MoffinTransacciones.AddMoffinTransaccion(UserId.ToString(), null, null, null, false, Cre_MoffinEnums.SolicitudConsultasdeServicios, UserId);
                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreMoffinLogg.Add(MoffinLogRequest);
                            //_context.CreMoffinLogg.Add(MoffinLogResponse);
                            _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                            _context.SaveChanges();
                        }
                    }
                    return null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public bool ServiceQueriesLimit()
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBasePROD = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBasePROD").Valor;
                    string ApiUrlServiceQueriesLimit = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlServiceQueriesLimit").Valor;
                    string ApiTokenPROD = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenPROD").Valor);

                    Moffin Moffin = new Moffin(ApiTokenPROD, ApiBasePROD, ApiUrlServiceQueriesLimit);
                    var resultMoffin = Moffin.GetServiceQueries(null);
                    if (!resultMoffin.Estatus)
                        throw new Exception("Error Consulta Moffin");

                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }


        public object ReportPF(int ClientId, int UserId)
        {
            Cre_MoffinLog MoffinLogRequest = new Cre_MoffinLog();
            Cre_MoffinLog MoffinLogResponse = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            ScoreCreditVM ProcessingReportPFVM = null;
            string responseMoffin = null;
            string requestMoffin = $"{nameof(ClientId)}:{ClientId},{nameof(UserId)}:{UserId}";
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBaseSandBox = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBaseSandBox").Valor;
                    string ApiUrlReportePF = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlReportePF").Valor;
                    string ApiTokenSandBox = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenSandBox").Valor);

                    Moffin Moffin = new Moffin(ApiTokenSandBox, ApiBaseSandBox, ApiUrlReportePF);
                    ProcessingReportPFVM = ProcessingScoreCrediticio(_context, ClientId);
                    var resultMoffin = Moffin.GetReportPF(ProcessingReportPFVM);
                    responseMoffin = resultMoffin.Content;

                    if (!resultMoffin.Estatus)
                        throw new Exception("Error Consulta Moffin");

                    dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);

                    try
                    {

                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, " +
                            $"ProccesInternal: {JsonConvert.SerializeObject(ProcessingReportPFVM) ?? Vacio}", UserId);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio}", UserId);
                        MoffinTransacciones.AddMoffinTransaccion(ClientId.ToString(), null, null, null, true, Cre_MoffinEnums.SolicitudReportePF, UserId);

                        _context.CreMoffinLogg.Add(MoffinLogRequest);
                        _context.CreMoffinLogg.Add(MoffinLogResponse);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();
                        return responseContent;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}" +
                            $", ProccesInternal: {JsonConvert.SerializeObject(ProcessingReportPFVM) ?? Vacio}", UserId);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio},Error:{ex.Message ?? Vacio}", UserId);

                        MoffinTransacciones.AddMoffinTransaccion(ClientId.ToString(), null, null, null, false, Cre_MoffinEnums.SolicitudReportePF, UserId);
                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreMoffinLogg.Add(MoffinLogRequest);
                            _context.CreMoffinLogg.Add(MoffinLogResponse);
                            _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                            _context.SaveChanges();
                        }
                    }
                    return null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public object SATRFCCertificatesQuery(int ClientId, int UserId)
        {
            Cre_MoffinLog MoffinLogRequest = new Cre_MoffinLog();
            Cre_MoffinLog MoffinLogResponse = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            MoffinSatBlackListVM ProcessingSATRFCCertificatesQueryVM = null;
            string responseMoffin = null;
            string requestMoffin = $"{nameof(ClientId)}:{ClientId},{nameof(UserId)}:{UserId}";
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBaseSandBox = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBaseSandBox").Valor;
                    string ApiUrlSATRFCCertificatesQuery = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlSATRFCCertificatesQuery").Valor;
                    string ApiTokenSandBox = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenSandBox").Valor);

                    Moffin Moffin = new Moffin(ApiTokenSandBox, ApiBaseSandBox, ApiUrlSATRFCCertificatesQuery);
                    ProcessingSATRFCCertificatesQueryVM = ProcessingSATRFCCertificatesQuery(_context, ClientId);
                    var resultMoffin = Moffin.GetSATRFCCertificatesQuery(ProcessingSATRFCCertificatesQueryVM);
                    responseMoffin = resultMoffin.Content;

                    if (!resultMoffin.Estatus)
                        throw new Exception("Error Consulta Moffin");

                    dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);

                    try
                    {

                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, " +
                            $"ProccesInternal: {JsonConvert.SerializeObject(ProcessingSATRFCCertificatesQueryVM) ?? Vacio}", UserId);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio}", UserId);
                        MoffinTransacciones.AddMoffinTransaccion(ClientId.ToString(), null, null, null, true, Cre_MoffinEnums.SolicitudSATRFCCertificatesQueryVM, UserId);

                        _context.CreMoffinLogg.Add(MoffinLogRequest);
                        _context.CreMoffinLogg.Add(MoffinLogResponse);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();
                        return responseContent;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}" +
                            $", ProccesInternal: {JsonConvert.SerializeObject(ProcessingSATRFCCertificatesQueryVM) ?? Vacio}", UserId);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio},Error:{ex.Message ?? Vacio}", UserId);

                        MoffinTransacciones.AddMoffinTransaccion(ClientId.ToString(), null, null, null, false, Cre_MoffinEnums.SolicitudSATRFCCertificatesQueryVM, UserId);
                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreMoffinLogg.Add(MoffinLogRequest);
                            _context.CreMoffinLogg.Add(MoffinLogResponse);
                            _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                            _context.SaveChanges();
                        }
                    }
                    return null;
                }
                catch
                {
                    return null;
                }
            }
        }

        public HttpResponseMessage ReportCrediticioCirculoCredito(int ClienteId, int? UserId)
        {
            Cre_MoffinLog MoffinLog = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            CreHstoriaConsultaBuro MoffinHistorial = new CreHstoriaConsultaBuro();
            CreCirculoCredito CreCirculoCredito = new CreCirculoCredito();

            decimal valorScore = 0;
            string responseMoffin = null;
            string requestMoffin = $"{nameof(ClienteId)}:{ClienteId},{nameof(UserId)}:{UserId}";
            ScoreCreditVM ProcessingScore = null;

            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    string ApiBasePROD = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiBasePROD").Valor;
                    string ApiUrlReportCirculoCredito = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiUrlReportCirculoCredito").Valor;
                    string ApiTokenPROD = EncryptionService.Decrypt(_context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "ApiTokenPROD").Valor);

                    //bool ValidateScore = ProcessingValidateScoreCirculoCredito(_context, ClienteId, UserId);
                    //if (ValidateScore)
                    //    return Request.CreateResponse(HttpStatusCode.OK, GetScoreCirculoCreditoExist(_context, ClienteId));

                    Moffin Moffin = new Moffin(ApiTokenPROD, ApiBasePROD, ApiUrlReportCirculoCredito);

                    ProcessingScore = ProcessingScoreCrediticio(_context, ClienteId);
                    //var resultMoffin = Moffin.GetReportCrediticioCirculoCredito(ProcessingScore);
                    responseMoffin = "{\"id\":1611338,\"uuid\":\"337b8909-4139-4cbe-8d25-51372fd0bcaf\",\"authentication\":\"MOFFIN\",\"service\":\"circulo_credito_pf\",\"status\":\"SUCCESS\",\"metadata\":{\"clientType\":\"PF\",\"reportType\":\"PF\",\"query\":{\"RFC\":\"COHC0206173N6\",\"domicilio\":{\"CP\":\"26843\",\"ciudad\":\"SAN JUAN DE SABINAS\",\"estado\":\"COAH\",\"direccion\":\"FUTURA  1067\",\"coloniaPoblacion\":\"PROLONGACION ALLENDE\",\"delegacionMunicipio\":\"SAN JUAN DE SABINAS\"},\"nacionalidad\":\"MX\",\"primerNombre\":\"CARLOS ABRAHAM\",\"segundoNombre\":null,\"apellidoMaterno\":\"HERNANDEZ\",\"apellidoPaterno\":\"GALLEGOS\",\"fechaNacimiento\":\"2002-06-17\",\"apellidoAdicional\":null,\"numeroSeguridadSocial\":null}},\"query\":{\"apellidoPaterno\":\"GALLEGOS\",\"apellidoMaterno\":\"HERNANDEZ\",\"apellidoAdicional\":null,\"primerNombre\":\"CARLOS ABRAHAM\",\"segundoNombre\":null,\"fechaNacimiento\":\"2002-06-17\",\"RFC\":\"COHC0206173N6\",\"numeroSeguridadSocial\":null,\"nacionalidad\":\"MX\",\"domicilio\":{\"direccion\":\"FUTURA  1067\",\"coloniaPoblacion\":\"PROLONGACION ALLENDE\",\"delegacionMunicipio\":\"SAN JUAN DE SABINAS\",\"ciudad\":\"SAN JUAN DE SABINAS\",\"estado\":\"COAH\",\"CP\":\"26843\"}},\"response\":{\"folioConsulta\":\"1590618024\",\"consultas\":[{\"fechaConsulta\":\"2025-01-29\",\"nombreOtorgante\":\"MOFFIN\",\"tipoCredito\":\"M\",\"importeCredito\":1000,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-12-27\",\"nombreOtorgante\":\"SERVICIOS\",\"tipoCredito\":\"M\",\"importeCredito\":1000,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-11-01\",\"nombreOtorgante\":\"SERVICIOS\",\"tipoCredito\":\"M\",\"importeCredito\":1000,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-11-01\",\"nombreOtorgante\":\"SIC\",\"tipoCredito\":\"F\",\"importeCredito\":0,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-10-29\",\"nombreOtorgante\":\"SIC\",\"tipoCredito\":\"F\",\"importeCredito\":0,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-10-03\",\"nombreOtorgante\":\"SERVICIOS\",\"tipoCredito\":\"M\",\"importeCredito\":1000,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-10-02\",\"nombreOtorgante\":\"SERVICIOS\",\"tipoCredito\":\"M\",\"importeCredito\":1000,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-08-01\",\"nombreOtorgante\":\"SIC\",\"tipoCredito\":\"F\",\"importeCredito\":0,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-07-31\",\"nombreOtorgante\":\"SIC\",\"tipoCredito\":\"F\",\"importeCredito\":0,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-07-26\",\"nombreOtorgante\":\"SIC\",\"tipoCredito\":\"F\",\"importeCredito\":0,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-06-07\",\"nombreOtorgante\":\"SIC\",\"tipoCredito\":\"F\",\"importeCredito\":0,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-06-05\",\"nombreOtorgante\":\"SOCIEDADES FINANCIERAS POPULARES\",\"tipoCredito\":\"M\",\"importeCredito\":1000,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-06-05\",\"nombreOtorgante\":\"SIC\",\"tipoCredito\":\"F\",\"importeCredito\":0,\"claveUnidadMonetaria\":\"MX\"},{\"fechaConsulta\":\"2024-11-01\",\"nombreOtorgante\":\"BANCO\",\"tipoCredito\":\"NC\",\"importeCredito\":0,\"tipoResponsabilidad\":\"I\"},{\"fechaConsulta\":\"2024-10-29\",\"nombreOtorgante\":\"BANCO\",\"tipoCredito\":\"TC\",\"importeCredito\":0,\"tipoResponsabilidad\":\"I\"},{\"fechaConsulta\":\"2024-08-18\",\"nombreOtorgante\":\"BANCO\",\"tipoCredito\":\"NC\",\"importeCredito\":0,\"tipoResponsabilidad\":\"I\"},{\"fechaConsulta\":\"2024-08-01\",\"nombreOtorgante\":\"FINANCIERA\",\"tipoCredito\":\"TC\",\"importeCredito\":0,\"tipoResponsabilidad\":\"I\"},{\"fechaConsulta\":\"2024-07-31\",\"nombreOtorgante\":\"FINANCIERA\",\"tipoCredito\":\"TC\",\"importeCredito\":0,\"tipoResponsabilidad\":\"I\"},{\"fechaConsulta\":\"2024-07-26\",\"nombreOtorgante\":\"FINANCIERA\",\"tipoCredito\":\"TC\",\"importeCredito\":0,\"tipoResponsabilidad\":\"I\"},{\"fechaConsulta\":\"2024-06-07\",\"nombreOtorgante\":\"BANCO\",\"tipoCredito\":\"NC\",\"importeCredito\":0,\"tipoResponsabilidad\":\"I\"},{\"fechaConsulta\":\"2024-06-05\",\"nombreOtorgante\":\"FINANCIERA\",\"tipoCredito\":\"TC\",\"importeCredito\":0,\"tipoResponsabilidad\":\"I\"}],\"creditos\":[{\"fechaActualizacion\":\"2024-12-31\",\"registroImpugnado\":\"0\",\"nombreOtorgante\":\"SOCIEDADES FINANCIERAS POPULARES\",\"tipoResponsabilidad\":\"I\",\"tipoCuenta\":\"R\",\"tipoCredito\":\"TC\",\"claveUnidadMonetaria\":\"MX\",\"numeroPagos\":0,\"frecuenciaPagos\":\"R\",\"montoPagar\":0,\"fechaAperturaCuenta\":\"2024-06-06\",\"fechaUltimoPago\":\"2024-11-29\",\"fechaUltimaCompra\":\"2024-11-09\",\"fechaReporte\":\"2024-12-31\",\"ultimaFechaSaldoCero\":\"2024-12-31\",\"creditoMaximo\":1986,\"saldoActual\":0,\"limiteCredito\":2000,\"saldoVencido\":0,\"numeroPagosVencidos\":0,\"pagoActual\":\" V\",\"historicoPagos\":\" V V V V V V V\",\"totalPagosReportados\":0,\"peorAtraso\":0,\"saldoVencidoPeorAtraso\":0},{\"fechaActualizacion\":\"2025-01-18\",\"registroImpugnado\":\"0\",\"nombreOtorgante\":\"BANCO\",\"tipoResponsabilidad\":\"I\",\"tipoCuenta\":\"R\",\"tipoCredito\":\"TC\",\"claveUnidadMonetaria\":\"MX\",\"frecuenciaPagos\":\"M\",\"montoPagar\":250,\"fechaAperturaCuenta\":\"2024-11-04\",\"fechaUltimoPago\":\"2024-12-27\",\"fechaUltimaCompra\":\"2024-12-10\",\"fechaReporte\":\"2024-12-31\",\"creditoMaximo\":8164,\"saldoActual\":4354,\"limiteCredito\":15000,\"saldoVencido\":0,\"numeroPagosVencidos\":0,\"pagoActual\":\" V\",\"historicoPagos\":\" V--\",\"fechaRecienteHistoricoPagos\":\"2024-12-31\",\"fechaAntiguaHistoricoPagos\":\"2024-11-30\",\"peorAtraso\":13,\"saldoVencidoPeorAtraso\":0},{\"fechaActualizacion\":\"2024-12-12\",\"registroImpugnado\":\"0\",\"nombreOtorgante\":\"BANCO\",\"tipoResponsabilidad\":\"I\",\"tipoCuenta\":\"R\",\"tipoCredito\":\"TC\",\"claveUnidadMonetaria\":\"MX\",\"frecuenciaPagos\":\"M\",\"montoPagar\":0,\"fechaAperturaCuenta\":\"2024-11-04\",\"fechaUltimoPago\":\"2024-11-29\",\"fechaUltimaCompra\":\"2024-11-15\",\"fechaCierreCuenta\":\"2024-11-30\",\"fechaReporte\":\"2024-11-30\",\"creditoMaximo\":868,\"saldoActual\":0,\"limiteCredito\":15000,\"saldoVencido\":0,\"numeroPagosVencidos\":0,\"pagoActual\":\"--\",\"historicoPagos\":\"--\",\"fechaRecienteHistoricoPagos\":\"2024-11-30\",\"fechaAntiguaHistoricoPagos\":\"2024-11-30\",\"clavePrevencion\":\"LS\",\"peorAtraso\":0,\"saldoVencidoPeorAtraso\":0}],\"domicilios\":[{\"direccion\":\"FUTURA  1067\",\"ciudad\":\"SAN JUAN DE SABINAS\",\"estado\":\"COAH\",\"fechaResidencia\":\"2025-01-29\"},{\"direccion\":\"FUTURA 1067\",\"ciudad\":\"NVA ROSITA\",\"estado\":\"COAH\",\"fechaResidencia\":\"2024-05-08\",\"tipoAsentamiento\":\"0\"}],\"persona\":{\"apellidoPaterno\":\"GALLEGOS\",\"apellidoMaterno\":\"HERNANDEZ\",\"nombres\":\"CARLOS ABRAHAM\",\"fechaNacimiento\":\"2002-06-17\",\"RFC\":\"COHC0206173N6\",\"nacionalidad\":\"MX\",\"residencia\":5,\"numeroDependientes\":0},\"scores\":[{\"nombreScore\":\"FICO\",\"razones\":[{},{},{},{}]}]},\"requesterId\":2478,\"organizationId\":233,\"profileId\":1220327,\"formId\":null,\"externalId\":null,\"createdAt\":\"2025-01-29T17:30:21.305Z\",\"updatedAt\":\"2025-01-29T17:30:24.647Z\",\"deletedAt\":null,\"cachedFrom\":null,\"completedAt\":null,\"tagIds\":[]}";

                    //if (!resultMoffin.Estatus)
                    //    throw new Exception("Error Consulta Moffin");

                    dynamic responseContent = JsonConvert.DeserializeObject(responseMoffin);

                    ResponseReportCrediticioCirculoCreditoVM responseDataReport = JsonConvert.DeserializeObject<ResponseReportCrediticioCirculoCreditoVM>(responseMoffin);

                    AddResponseCirculoCredito(CreCirculoCredito, responseDataReport, ClienteId, UserId);
                    _CreCirculoCreditoRepository.Add(CreCirculoCredito);
                    _UnitOfWork.Commit();
                    //valorScore = responseContent.response.json.score.value;
                    try
                    {
                        var UpdateScore = _context.CreCliente.FirstOrDefault(x => x.Id == ClienteId);
                        Cre_MoffinLog MoffinLogRquest = new Cre_MoffinLog();
                        MoffinLogRquest.AddMoffinLog($"Request: {requestMoffin ?? "null"}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingScore) ?? "null"}", UserId.Value);
                        MoffinLog.AddMoffinLog($"Response:{responseMoffin}", UserId.Value);
                        MoffinTransacciones.AddMoffinTransaccion(ClienteId.ToString(), valorScore.ToString(), null, null, true, Cre_MoffinEnums.SolicitudCalificacionCirculoCredito, UserId.Value);
                        MoffinHistorial.AddBuroCreditoHistorial(valorScore, ClienteId, UserId.Value);

                        UpdateScore.CalifCirculoCredito = valorScore;
                        UpdateScore.FechaConsultaCirculoCredito = DateTime.Now;
                        UpdateScore.Modified_Date = DateTime.Now;
                        UpdateScore.Modified_User = UserId.Value;

                        _context.CreMoffinLogg.Add(MoffinLogRquest);
                        _context.CreMoffinLogg.Add(MoffinLog);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.CreHstoriaConsultaBuro.Add(MoffinHistorial);

                        _context.SaveChanges();
                        return Request.CreateResponse(HttpStatusCode.OK, valorScore.ToString());
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLog.AddMoffinLog($"Request: {requestMoffin ?? "null"}, ProccesInternal: {JsonConvert.SerializeObject(ProcessingScore) ?? "null"}", UserId.Value);
                        MoffinTransacciones.AddMoffinTransaccion(ClienteId.ToString(), valorScore.ToString() ?? "", null, null, false, Cre_MoffinEnums.SolicitudCalificacionCirculoCredito, UserId.Value);
                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreMoffinLogg.Add(MoffinLog);
                            _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                            _context.SaveChanges();
                        }
                    }

                    MoffinLog.AddMoffinLog($"Response: {responseMoffin ?? "null"}, Error: {ex.Message}.", UserId.Value);

                    using (ERPContext _context = new ERPContext())
                    {
                        _context.CreMoffinLogg.Add(MoffinLog);
                        _context.SaveChanges();
                    }

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");


                }
                catch
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }

            }

        }


        #endregion

        #region Privates

        private string GetScoreExist(ERPContext _context, int clienteId)
        {
            try
            {
                var CalificacionBuro = _context.CreCliente.FirstOrDefault(x => x.Id == clienteId).CalificacionBuro;
                return CalificacionBuro.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private static DateTime FormatDateTimeCirculoCredito(string Date)
        {
            string FormatoFecha = "yyyy-MM-dd";
            CultureInfo Cultura = CultureInfo.InvariantCulture;
            DateTime FormatDateTime = DateTime.ParseExact(Date, FormatoFecha, Cultura);
            return FormatDateTime;
        }

        private string GetScoreCirculoCreditoExist(ERPContext _context, int clienteId)
        {
            try
            {
                var CalificacionBuro = _context.CreCliente.FirstOrDefault(x => x.Id == clienteId).CalificacionBuro;
                return CalificacionBuro.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private string GetTypeCredit(string Clave)
        {
            var descripcion = _CreCatCirculoCreditoTipoCreditoRepository
                .GetSingle(x => x.Clave == Clave)?
                .Descripcion;
            return descripcion;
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
        private DataClient GetDataClient(ERPContext _context, int ClienteId)
        {
            try
            {
                var ClienteData = _context.CreCliente.FirstOrDefault(x => x.Id == ClienteId);
                if (ClienteData == null)
                    throw new ArgumentException("El crédito con el ID especificado no se encontró.");


                string FechaNacimiento = ClienteData.FechaNacimiento.ToString("yyyy-MM-dd");
                string Email = ClienteData.Email ?? "";
                string Nombre = ClienteData.Nombre;
                string ApPaterno = ClienteData.ApPaterno;
                string ApMaterno = ClienteData.ApMaterno ?? "";
                DateTime FechaRFC = ClienteData.FechaNacimiento;
                string RFC = ClienteData.CURP.Substring(0, 10);

                //if (string.IsNullOrEmpty(RFC))
                //{
                //    RFC = CreateRFC(Nombre, ApPaterno, ApMaterno, FechaRFC);
                //    ClienteData.RFC = RFC;
                //    _context.SaveChanges();
                //}
                string Direccion = ClienteData.DirCalle;
                string Ciudad = ClienteData.City?.Name;
                string Municipio = ClienteData.City?.Name;
                string DirEstado = GetEstadoAbreviatura(ClienteData.City?.State?.Name);
                string CP = ClienteData.CodigoPostal;
                string NumExterior = ClienteData.NumeroExterior;
                string DirColonia = ClienteData.DirCol;

                DataClient DataClient = new DataClient
                {
                    FechaNacimiento = FechaNacimiento,
                    Email = Email,
                    Nombre = Nombre,
                    ApPaterno = ApPaterno,
                    ApMaterno = ApMaterno,
                    RFC = RFC,
                    Direccion = Direccion,
                    Ciudad = Ciudad,
                    Municipio = Ciudad,
                    DirEstado = DirEstado,
                    CP = CP,
                    NumExterior = ClienteData.NumeroExterior,
                    DirColonia = DirColonia,
                };
                return DataClient;

            }
            catch (Exception ex)
            {

                throw new ArgumentException($"{ex.Message}");
            }

        }
        private ConfigMoffin ConfiguracionMoffin(ERPContext _context)
        {
            string TipoCuenta = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "AccountType").Valor;
            string Pais = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "Country").Valor;
            string Nacionalidad = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "Nationality").Valor;

            ConfigMoffin Moffin = new ConfigMoffin
            {
                TipoCuenta = TipoCuenta,
                Pais = Pais,
                Nacionalidad = Nacionalidad
            };

            return Moffin;

        }

        private bool ProcessingValidateScore(ERPContext _context, int clienteId, int? UserId)
        {
            try
            {
                var DataClient = _context.CreCliente.FirstOrDefault(x => x.Id == clienteId);
                if (DataClient == null)
                    throw new Exception($"{nameof(clienteId)} : {clienteId} {Resource.NotFound}");
                var CalifBuro = DataClient.CalificacionBuro;
                var FechaConsulta = DataClient.FechaConsultaBuro;
                var DiasVigenciaBuro = double.Parse(_context.CreParametros.FirstOrDefault(x => x.Categoria == "ParametrosGenerales" && x.Nombre == "DiasVigenciaConsultaBuroCredito").Valor);


                if (FechaConsulta != null && CalifBuro != null)
                {
                    DateTime FechaVigencia = FechaConsulta.Value.AddDays(DiasVigenciaBuro);
                    if (FechaVigencia >= DateTime.Now)
                    {
                        Cre_MoffinLog MoffinLogRquest = new Cre_MoffinLog();
                        Cre_MoffinLog MoffinLog = new Cre_MoffinLog();
                        Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();

                        MoffinLogRquest.AddMoffinLog($"Request: {nameof(clienteId)}:{clienteId}, {nameof(CalifBuro)}: {CalifBuro}.", UserId.Value);
                        MoffinLog.AddMoffinLog($"Response:{nameof(CalifBuro)}: {CalifBuro}.", UserId.Value);
                        MoffinTransacciones.AddMoffinTransaccion(clienteId.ToString(), CalifBuro.ToString() ?? "", null, null, true, Cre_MoffinEnums.SolicitudCalificacionCreditoExistent, UserId.Value);

                        _context.CreMoffinLogg.Add(MoffinLogRquest);
                        _context.CreMoffinLogg.Add(MoffinLog);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();

                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        private bool ProcessingValidateScoreCirculoCredito(ERPContext _context, int clienteId, int? UserId)
        {
            try
            {
                var DataClient = _context.CreCliente.FirstOrDefault(x => x.Id == clienteId);
                if (DataClient == null)
                    throw new Exception($"{nameof(clienteId)} : {clienteId} {Resource.NotFound}");
                var CalifBuro = DataClient.CalifCirculoCredito;
                var FechaConsulta = DataClient.FechaConsultaCirculoCredito;
                var DiasVigenciaBuro = double.Parse(_context.CreParametros.FirstOrDefault(x => x.Categoria == "ParametrosGenerales" && x.Nombre == "DiasVigenciaConsultaBuroCredito").Valor);


                if (FechaConsulta != null && CalifBuro != null)
                {
                    DateTime FechaVigencia = FechaConsulta.Value.AddDays(DiasVigenciaBuro);
                    if (FechaVigencia >= DateTime.Now)
                    {
                        Cre_MoffinLog MoffinLogRquest = new Cre_MoffinLog();
                        Cre_MoffinLog MoffinLog = new Cre_MoffinLog();
                        Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();

                        MoffinLogRquest.AddMoffinLog($"Request: {nameof(clienteId)}:{clienteId}, {nameof(CalifBuro)}: {CalifBuro}.", UserId.Value);
                        MoffinLog.AddMoffinLog($"Response:{nameof(CalifBuro)}: {CalifBuro}.", UserId.Value);
                        MoffinTransacciones.AddMoffinTransaccion(clienteId.ToString(), CalifBuro.ToString() ?? "", null, null, true, Cre_MoffinEnums.SolicitudCalificacionCirculoCreditoExistent, UserId.Value);

                        _context.CreMoffinLogg.Add(MoffinLogRquest);
                        _context.CreMoffinLogg.Add(MoffinLog);
                        _context.CreMoffinTransacciones.Add(MoffinTransacciones);
                        _context.SaveChanges();

                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

        }

        private MoffinSatBlackListVM ProcessingSatBlackList(string RFC, Moffin_TipoCuenta TipoCuenta)
        {
            MoffinSatBlackListVM SatBlackList = new MoffinSatBlackListVM()
            {
                rfc = RFC,
                accountType = TipoCuenta.ToString(),
            };
            return SatBlackList;
        }
        private MoffinComplyAdvantageBlacklistVM ProcessingComplyAdvantageBlacklist(ERPContext _context, int ClientId, int CompanyId)
        {
            try
            {
                var DataClient = _context.CreCliente.FirstOrDefault(x => x.Id == ClientId && x.CompanyId_FK == CompanyId);
                string TipoCuenta = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "AccountType").Valor;

                MoffinComplyAdvantageBlacklistVM ComplyAdvantageBlacklist = new MoffinComplyAdvantageBlacklistVM()
                {
                    firstName = DataClient.Nombre,
                    firstLastName = DataClient.ApPaterno,
                    secondLastName = DataClient.ApMaterno,
                    accountType = TipoCuenta,
                };
                return ComplyAdvantageBlacklist;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }
        private MoffinReporteConsolidadoV2ScoreVM ProcessingReporteConsolidadoV2ScoreCirculoCredito(ERPContext _context, int ClientId, int CompanyId)
        {
            try
            {
                var DataClient = _context.CreCliente.FirstOrDefault(x => x.Id == ClientId && x.CompanyId_FK == CompanyId);
                string Nationality = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "Nationality").Valor;
                string Country = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "Country").Valor;
                string AccountType = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "AccountType").Valor;

                MoffinReporteConsolidadoV2ScoreVM ReporteConsolidadoV2ScoreCirculoCredito = new MoffinReporteConsolidadoV2ScoreVM()
                {
                    //Required
                    birthdate = DataClient.FechaNacimiento.ToString("yyyy-MM-dd"),  //
                    email = DataClient.Email,
                    externalId = null,
                    firstName = DataClient.Nombre, //
                    middleName = null,
                    firstLastName = DataClient.ApPaterno, //
                    secondLastName = DataClient.ApMaterno, //
                    tradeName = null,
                    phone = DataClient.Telefono,
                    rfc = DataClient.RFC, //
                    curp = DataClient.CURP,
                    accountType = AccountType,
                    address = DataClient.DirCalle, //
                    neighborhood = DataClient.DirCol, //
                    city = DataClient.City.Name,  //
                    municipality = DataClient.City.Name, //
                    state = GetEstadoAbreviatura(DataClient.City.State.Name), //
                    zipCode = DataClient.CodigoPostal, //
                    exteriorNumber = DataClient.NumeroExterior,
                    interiorNumber = null,
                    country = Country,
                    nationality = Nationality, //
                    nss = null
                };
                return ReporteConsolidadoV2ScoreCirculoCredito;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        private MoffinBusquedaJudicialVM ProcessingBusquedaJudicial(ERPContext _context, string FirstName, string TradeName)
        {
            try
            {
                string Nationality = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "Nationality").Valor;
                string Country = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "Country").Valor;
                MoffinBusquedaJudicialVM BusquedaJudicial = new MoffinBusquedaJudicialVM()
                {
                    //Required
                    firstName = FirstName,
                    nationality = Nationality,
                    accountType = "PM",
                    tradeName = TradeName,
                    country = Country

                };
                return BusquedaJudicial;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }


        private MoffinIMSSJobsHistoryVM ProcessingIMSSJobsHistory(ERPContext _context, int ClientId)
        {
            var ClientCurp = _context.CreCliente.FirstOrDefault(x => x.Id == ClientId).CURP;
            if (ClientCurp == null)
                throw new Exception($"{nameof(ClientId)} : {ClientId} {Resource.NotFound}");

            MoffinIMSSJobsHistoryVM IMSSJobsHistory = new MoffinIMSSJobsHistoryVM()
            {
                curp = ClientCurp,
            };
            return IMSSJobsHistory;
        }
        private ScoreCreditVM ProcessingScoreCrediticio(ERPContext _context, int ClienteId)
        {
            var ConfigMoffin = ConfiguracionMoffin(_context);
            var DataClient = GetDataClient(_context, ClienteId);

            ScoreCreditVM ScoreCredit = new ScoreCreditVM
            {
                birthdate = DataClient.FechaNacimiento, // Required
                //email = null,
                firstName = DataClient.Nombre, //Required
                firstLastName = DataClient.ApPaterno,//Required
                secondLastName = DataClient.ApMaterno,
                rfc = DataClient.RFC,//Required
                accountType = ConfigMoffin.TipoCuenta,
                address = DataClient.Direccion, //Required
                city = DataClient.Ciudad,//Required
                municipality = DataClient.Municipio,//Required
                state = DataClient.DirEstado,//Required
                zipCode = DataClient.CP,//Required
                exteriorNumber = DataClient.NumExterior,
                neighborhood = DataClient.DirColonia,
                country = ConfigMoffin.Pais, //Required
                nationality = ConfigMoffin.Nacionalidad //Required
            };
            return ScoreCredit;
        }

        private MoffinSatBlackListVM ProcessingSATRFCCertificatesQuery(ERPContext _context, int ClienteId)
        {
            var RFC = _context.CreCliente.FirstOrDefault(x => x.Id == ClienteId).RFC;
            string TipoCuenta = _context.CreMoffinConfig.FirstOrDefault(x => x.Nombre == "AccountType").Valor;

            MoffinSatBlackListVM SATRFCCertificatesQuery = new MoffinSatBlackListVM
            {
                rfc = RFC,
                accountType = TipoCuenta
            };
            return SATRFCCertificatesQuery;
        }

        private string GetEstadoAbreviatura(string nombreEstado)
        {
            var estados = new Dictionary<string, string>
            {
                { "Aguascalientes", "AGU" },
                { "Baja California", "BCN" },
                { "Baja California Sur", "BCS" },
                { "Campeche", "CAM" },
                { "Chiapas", "CHP" },
                { "Chihuahua", "CHH" },
                { "Ciudad de México", "CMX" },
                { "Coahuila de Zaragoza", "COA" },
                { "Colima", "COL" },
                { "Durango", "DUR" },
                { "México", "MEX" },
                { "Guanajuato", "GUA" },
                { "Guerrero", "GRO" },
                { "Hidalgo", "HID" },
                { "Jalisco", "JAL" },
                { "Michoacán de Ocampo", "MIC" },
                { "Morelos", "MOR" },
                { "Nayarit", "NAY" },
                { "Nuevo León", "NLE" },
                { "Oaxaca", "OAX" },
                { "Puebla", "PUE" },
                { "Querétaro", "QUE" },
                { "Quintana Roo", "ROO" },
                { "San Luis Potosí", "SLP" },
                { "Sinaloa", "SIN" },
                { "Sonora", "SON" },
                { "Tabasco", "TAB" },
                { "Tamaulipas", "TAM" },
                { "Tlaxcala", "TLA" },
                { "Veracruz de Ignacio de la Llave", "VER" },
                { "Yucatán", "YUC" },
                { "Zacatecas", "ZAC" }

            };

            return estados.TryGetValue(nombreEstado, out string abreviatura) ? abreviatura : "Nombre de estado no válido";
        }

        public static string ObtenerEstadoPorClaveCirculoCredito(string clave)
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

        public void AddResponseCirculoCredito(CreCirculoCredito CirculoCredito, ResponseReportCrediticioCirculoCreditoVM ResponseReport, int ClienteId, int? UserId)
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

                CirculoCredito.FolioConsulta = ResponseReport.response.folioConsulta; 
                CirculoCredito.FolioConsultaOtorgante = ResponseReport.response.folioConsultaOtorgante ?? "NoAplica";
                CirculoCredito.ClaveOtorgante = ResponseReport.response.claveOtorgante;
                CirculoCredito.DeclaracionesConsumidor = ResponseReport.response.declaracionesConsumidor;
                CirculoCredito.Cre_CC_Cliente_FK = ClienteId;

                CirculoCredito.Created_Date = DateTime.Now;
                CirculoCredito.Created_User = UserId.Value;

                if (ResponseReport.response.persona != null)
                {
                    CirculoCredito.CC_Persona = new CreCirculoCreditoPersona
                    {
                        ApellidoPaterno = ResponseReport.response.persona.apellidoPaterno,
                        ApellidoMaterno = ResponseReport.response.persona.apellidoMaterno,
                        Nombres = ResponseReport.response.persona.nombres,
                        FechaNacimiento = FormatDateTimeCirculoCredito(ResponseReport.response.persona.fechaNacimiento),
                        RFC = ResponseReport.response.persona.RFC,
                        Nacionalidad = ResponseReport.response.persona.nacionalidad,
                        Cre_Cat_CC_ResidenciaId_FK = ResponseReport.response.persona.residencia != null ?
                        (List_CC_Residencia.TryGetValue(ResponseReport.response.persona.residencia, out int ResidenciaId) ?
                        (int?)ResidenciaId : null) : null,

                        Cre_Cat_CC_EstadoCivil_FK = ResponseReport.response.persona.estadoCivil != null ?
                        (List_CC_EstadoCivil.TryGetValue(ResponseReport.response.persona.estadoCivil, out int EdoCivilId) ?
                        (int?)EdoCivilId : null) : null,


                        //Sexo = GetTypeSex(ResponseReport.persona.sexo),
                        NumeroDependientes = ResponseReport.response.persona.numeroDependientes,
                        Created_Date = DateTime.Now,
                        Created_User = UserId.Value,

                    };
                }

                if (ResponseReport.response.consultas != null)
                {
                    CirculoCredito.CC_Consultas = ResponseReport.response.consultas.Select(CC_Consulta => new Cre_CirculoCreditoConsulta
                    {
                        FechaConsulta = CC_Consulta.fechaConsulta != null ? FormatDateTimeCirculoCredito(CC_Consulta.fechaConsulta) : (DateTime?)null,
                        NombreOtorgante = CC_Consulta.nombreOtorgante ?? null,
                        TelefonoOtorgante = CC_Consulta.telefonoOtorgante ?? null,
                        TipoCredito = CC_Consulta.tipoCredito != null ? GetTypeCredit(CC_Consulta.tipoCredito) : null,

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

                if (ResponseReport.response.creditos != null)
                {
                    CirculoCredito.CC_Creditos = ResponseReport.response.creditos.Select(CC_Creditos => new Cre_CirculoCreditoCreditos
                    {
                        CC_CAN = CC_Creditos.CAN != null ? new Cre_CirculoCreditoCAN
                        {
                            //IdentificadorCAN = GetIdentificadorCAN(CC_Creditos.CAN.identificadorCAN),
                            PrelacionOrigen = CC_Creditos.CAN.prelacionOrigen,
                            PrelacionActual = CC_Creditos.CAN.prelacionActual,
                            FechaAperturaCAN = CC_Creditos.CAN.fechaAperturaCAN != null ?
                            FormatDateTimeCirculoCredito(CC_Creditos.CAN.fechaAperturaCAN) : (DateTime?)null,

                            FechaCancelacionCAN = CC_Creditos.CAN.fechaCancelacionCAN != null ?
                            FormatDateTimeCirculoCredito(CC_Creditos.CAN.fechaCancelacionCAN) : (DateTime?)null,

                            //HistoricoCAN = GetHistoricoCAN(CC_Creditos.CAN.historicoCAN),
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

                if (ResponseReport.response.domicilios != null)
                {
                    CirculoCredito.CC_Domicilios = ResponseReport.response.domicilios.Select(CC_Domicilio => new Cre_CirculoCreditoDomicilios
                    {
                        Direccion = CC_Domicilio.direccion,
                        ColoniaPoblacion = CC_Domicilio.coloniaPoblacion,
                        DelegacionMunicipio = CC_Domicilio.delegacionMunicipio,
                        Ciudad = CC_Domicilio.ciudad,
                        Estado = CC_Domicilio.estado != null ? ObtenerEstadoPorClaveCirculoCredito(CC_Domicilio.estado) : null,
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

                if (ResponseReport.response.empleos != null)
                {
                    CirculoCredito.CC_Empleos = ResponseReport.response.empleos.Select(CC_Empleo => new Cre_CirculoCreditoEmpleos
                    {
                        NombreEmpresa = CC_Empleo.nombreEmpresa,
                        Direccion = CC_Empleo.direccion,
                        ColoniaPoblacion = CC_Empleo.coloniaPoblacion,
                        DelegacionMunicipio = CC_Empleo.delegacionMunicipio,
                        Ciudad = CC_Empleo.ciudad,
                        Estado = CC_Empleo.estado != null ? ObtenerEstadoPorClaveCirculoCredito(CC_Empleo.estado) : null,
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

                //if (ResponseReport.scores != null)
                //{
                //    CirculoCredito.CC_Score = ResponseReport.scores.Select(CC_Score => new Cre_CirculoCreditoScore
                //    {
                //        NombreScore = CC_Score.nombreScore,
                //        valor = CC_Score.valor,
                //        CC_Razones = CC_Score.razones != null ? CC_Score.razones.Select(CC_Razones => new Cre_CirculoCreditoScoreRazones
                //        {
                //            Cre_Cat_CC_Razones_FK = CC_Razones != null ?
                //           (List_CC_Razones.TryGetValue(CC_Razones, out int RazonId) ?
                //           (int?)RazonId : null) : null,

                //            Created_Date = DateTime.Now,
                //            Created_User = UserId.Value,

                //        }).ToList() : null,

                //        Created_Date = DateTime.Now,
                //        Created_User = UserId.Value,

                //    }).ToList();

                //}

            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }


        #endregion

        #region PrivateClass
        private class DataClient
        {
            public string FechaNacimiento { get; set; }
            public string Email { get; set; }
            public string Nombre { get; set; }
            public string ApPaterno { get; set; }
            public string ApMaterno { get; set; }
            public string RFC { get; set; }
            public string Direccion { get; set; }
            public string Ciudad { get; set; }
            public string Municipio { get; set; }
            public string DirEstado { get; set; }
            public string CP { get; set; }
            public string NumExterior { get; set; }
            public string DirColonia { get; set; }
        }
        private class ConfigMoffin
        {
            public string TipoCuenta { get; set; }
            public string Pais { get; set; }
            public string Nacionalidad { get; set; }

        }

        #endregion

        #region PublicEnum
        public enum Moffin_TipoCuenta
        {
            PF = 1, //PersonaFisica
            PM = 2, //PersonaMoral
        }
        #endregion
    }
}
