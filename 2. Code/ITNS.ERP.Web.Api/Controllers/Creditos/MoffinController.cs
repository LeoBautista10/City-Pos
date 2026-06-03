using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Helpers.Moffin;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Api.ViewModels.Creditos.Moffin;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using static ITNS.ERP.Services.Credit.Services.MoffinService;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/Moffin")]

    public class MoffinController : BaseAPIController
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_MoffinLog> _CreMoffinLogRepository;
        private readonly IEntityBaseRepository<Cre_MoffinTransacciones> _CreMoffinTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_MoffinConfig> _CreMoffinConfigRepository;
        private readonly IMoffinService _MoffinService;
        private readonly string Vacio = "NULL";
        #endregion

        #region Constructor
        public MoffinController(
              IEntityBaseRepository<Cre_MoffinLog> CreMoffinLogRepository
            , IEntityBaseRepository<Cre_MoffinTransacciones> CreMoffinTransaccionesRepository
            , IEntityBaseRepository<Cre_MoffinConfig> CreMoffinConfigRepository
            , IMoffinService MoffinService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreMoffinLogRepository = CreMoffinLogRepository;
            _CreMoffinTransaccionesRepository = CreMoffinTransaccionesRepository;
            _CreMoffinConfigRepository = CreMoffinConfigRepository;
            _MoffinService = MoffinService;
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
                var DataConfig = _CreMoffinConfigRepository.All.ToList();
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

                Cre_MoffinConfig Config = new Cre_MoffinConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreMoffinConfigRepository.Add(Config);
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

                var DataConfig = _CreMoffinConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;
                DataConfig.Modified_User = CurrentUserId;
                DataConfig.Modified_Date = DateTime.Now;

                _CreMoffinConfigRepository.Edit(DataConfig);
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
                var config = _CreMoffinConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreMoffinConfigRepository.Delete(config);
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
        ///  Obtiene y almacena el score crediticio de un cliente. Si el cliente ya tiene un score vigente, devuelve el score existente.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("ScoreCrediticio")]
        public async Task<HttpResponseMessage> ScoreCrediticio(int ClienteId)
        {
            try
            {

                var response = _MoffinService.ScoreCrediticio(ClienteId, CurrentUserId);
                var contentString = await response.Content.ReadAsStringAsync();
                var value = contentString.Trim('"');

                if (response.StatusCode != HttpStatusCode.OK)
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

        /// <summary>
        /// Realiza una solicitud para obtener el historial laboral del IMSS y recibir la información mediante un webhook.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("IMSSJobsHistory")]
        public async Task<HttpResponseMessage> IMSSJobsHistory(int ClienteId)
        {
            try
            {
                bool response = _MoffinService.GetIMSSJobHistory(ClienteId, CurrentUserId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest,Resource.InternalServerError);


                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        /// <summary>
        /// Verifica si un cliente con un RFC específico se encuentra en la lista negra del SAT.
        /// </summary>
        /// <param name="RFC"></param>
        /// <param name="TipoCuenta"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("SatBlackList")]
        public async Task<HttpResponseMessage> SatBlackList(string RFC, Moffin_TipoCuenta TipoCuenta)
        {
            try
            {
                bool response = _MoffinService.GetSatBlackList(RFC, TipoCuenta,CurrentUserId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);


                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene la información de la lista negra de Comply Advantage para un cliente específico.
        /// </summary>
        /// <param name="ClientId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetComplyAdvantageBlacklist")]
        public async Task<HttpResponseMessage> GetComplyAdvantageBlacklist(int ClientId)
        {
            try
            {
                bool response = _MoffinService.GetComplyAdvantageBlacklist(ClientId, CurrentUserId,CurrentCompanyId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);


                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene el score crediticio en circulo de credito de un cliente.
        /// </summary>
        /// <param name="ClientId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetReporteConsolidadoV2ScoreCirculoCredito")]
        public async Task<HttpResponseMessage> GetReporteConsolidadoV2ScoreCirculoCredito(int ClientId)
        {
            try
            {
                string response = _MoffinService.ReporteConsolidadoV2ScoreCirculoCredito(ClientId, CurrentUserId, CurrentCompanyId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);


                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Realiza una Busqueda Judicial de Buho Legal
        /// </summary>
        /// <param name="PrimerNombre"></param>
        /// <param name="NombreComercial"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetBusquedaJudicial")]
        public async Task<HttpResponseMessage> GetBusquedaJudicial(string PrimerNombre, string NombreComercial)
        {
            try
            {
                bool response = _MoffinService.BusquedaJudicial(PrimerNombre, NombreComercial, CurrentCompanyId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);


                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtienes una lista de los servicios e informacion consumidos en Moffin 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("ServiceQueries")]
        public async Task<HttpResponseMessage> ServiceQueries()
        {
            try
            {
                var response = _MoffinService.ServiceQueries(CurrentCompanyId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);


                return Request.CreateResponse(HttpStatusCode.OK,response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene reporte crediticio de un cliente.
        /// </summary>
        /// <param name="ClientId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetReportPF")]
        public async Task<HttpResponseMessage> GetReportPF(int ClientId)
        {
            try
            {
                var response = _MoffinService.ReportPF(ClientId,CurrentCompanyId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);


                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Realiza una solicitud para consulta de perfil de certificados Sat rfc y recibir la información mediante un webhook.
        /// </summary>
        /// <param name="ClientId"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetSATRFCCertificatesQuery")]
        public async Task<HttpResponseMessage> GetSATRFCCertificatesQuery(int ClientId)
        {
            try
            {
                var response = _MoffinService.SATRFCCertificatesQuery(ClientId, CurrentCompanyId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);


                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetReportCrediticioCirculoCredito")]
        public async Task<HttpResponseMessage> ReportCrediticioCirculoCredito(int ClientId)
        {
            try
            {
                var response = _MoffinService.ReportCrediticioCirculoCredito(ClientId, CurrentCompanyId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.InternalServerError);


                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("WebHook")]
        public async Task<HttpResponseMessage> WebHook()
        {
            Cre_MoffinLog MoffinLogRequest = new Cre_MoffinLog();
            Cre_MoffinLog MoffinLogResponse = new Cre_MoffinLog();
            Cre_MoffinTransacciones MoffinTransacciones = new Cre_MoffinTransacciones();
            string body = null;
            MoffinResponseWebHookIMSSJobs responseData = null;
            string requestMoffin = null;
            string Curp = null;
            string NSS = null;
            string responseMoffin = HttpStatusCode.OK.ToString();
            try
            {
                var reader = new StreamReader(Request.Content.ReadAsStreamAsync().Result);
                body = await reader.ReadToEndAsync();
                requestMoffin = body;
                responseData = JsonConvert.DeserializeObject<MoffinResponseWebHookIMSSJobs>(body);
                Curp = responseData.response.curp;
                NSS = responseData.response.nss;

                if (responseData.status != "SUCCESS")
                    throw new Exception($"StatusCode:{responseData.status}");

                MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, ProccesInternal: {JsonConvert.SerializeObject(responseData) ?? Vacio}", 1);
                MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio}", 1);
                MoffinTransacciones.AddMoffinTransaccion(Curp??Vacio, NSS ?? Vacio, null, null, true, Cre_MoffinEnums.RecepcionWebHookIMSSJobs, 1);
                try
                {
                    _CreMoffinLogRepository.Add(MoffinLogRequest);
                    _CreMoffinLogRepository.Add(MoffinLogResponse);
                    _CreMoffinTransaccionesRepository.Add(MoffinTransacciones);
                    _unitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK);

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }
            }
            catch (Exception ex)
            {
                responseMoffin = HttpStatusCode.BadRequest.ToString();
                try
                {
                    if (requestMoffin != null)
                    {
                        MoffinLogRequest.AddMoffinLog($"Request: {requestMoffin ?? Vacio}, ProccesInternal: {JsonConvert.SerializeObject(responseData) ?? Vacio}", 1);
                        MoffinLogResponse.AddMoffinLog($"Response:{responseMoffin ?? Vacio},Error:{ex.Message}", 1);
                        MoffinTransacciones.AddMoffinTransaccion(Curp ?? Vacio, NSS ?? Vacio, null, null, false, Cre_MoffinEnums.RecepcionWebHookIMSSJobs, 1);

                        _CreMoffinLogRepository.Add(MoffinLogRequest);
                        _CreMoffinLogRepository.Add(MoffinLogResponse);
                        _CreMoffinTransaccionesRepository.Add(MoffinTransacciones);
                        _unitOfWork.Commit();
                    }
                    return Request.CreateResponse(HttpStatusCode.BadRequest);
                }
                catch
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest);
                }
            }

        }
        #endregion
    }
}
