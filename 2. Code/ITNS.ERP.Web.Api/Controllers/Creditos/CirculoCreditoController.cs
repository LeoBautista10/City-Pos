using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.ViewModels.Creditos.CirculoCredito;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.CirculoCredito;
using Newtonsoft.Json;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/CirculoCredito")]
    public class CirculoCreditoController : BaseAPIController
    {
        #region Properties

        private readonly ICirculoCreditoService _CirculoCreditoService;
        private readonly IEntityBaseRepository<Cre_CirculoCreditoConfig> _CreCirculoCreditoConfigRepository;

        #endregion

        #region Constructor 
        public CirculoCreditoController(
              ICirculoCreditoService CirculoCreditoService
            , IEntityBaseRepository<Cre_CirculoCreditoConfig> CreCirculoCreditoConfigRepository
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CirculoCreditoService = CirculoCreditoService;
            _CreCirculoCreditoConfigRepository = CreCirculoCreditoConfigRepository;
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
                var DataConfig = _CreCirculoCreditoConfigRepository.All.ToList();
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

                Cre_CirculoCreditoConfig Config = new Cre_CirculoCreditoConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreCirculoCreditoConfigRepository.Add(Config);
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

                var DataConfig = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;
                DataConfig.Modified_User = CurrentUserId;
                DataConfig.Modified_Date = DateTime.Now;

                _CreCirculoCreditoConfigRepository.Edit(DataConfig);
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
                var config = _CreCirculoCreditoConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreCirculoCreditoConfigRepository.Delete(config);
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
        /// Obtiene y almacena el score crediticio de un cliente. Si el cliente ya tiene un score vigente, devuelve el score existente.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetScoreCrediticio")]
        public async Task<HttpResponseMessage> GetScoreCrediticio(int ClienteId)
        {
            try
            {
                var response = _CirculoCreditoService.GetReporteCreditoConsolidadoFicoPLDCheckScore(ClienteId, CurrentUserId,CurrentCompanyId);
                var contentString = await response.Content.ReadAsStringAsync();
                var value = contentString.Trim('"');

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                dynamic scoreResponse = JsonConvert.DeserializeObject<dynamic>(contentString);

                var Score = (string)scoreResponse.Score;
                var CirculoCreditoId = (string)scoreResponse.CirculoCreditoId;
                return Request.CreateResponse(HttpStatusCode.OK, new { Score, CirculoCreditoId });
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene reporte crediticio de un cliente.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetReportCrediticio")]
        public async Task<HttpResponseMessage> GetReportCrediticio(int ClienteId)
        {
            try
            {
                var response = _CirculoCreditoService.GetReporteCreditoConsolidadoFicoPLDCheck(ClienteId, CurrentUserId,CurrentCompanyId);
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
        /// Obtiene el score de un cliente que no cuenta aun con un historial crediticio
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetFIS")]
        public async Task<HttpResponseMessage> GetFIS(int ClienteId)
        {
            try
            {
                var response = _CirculoCreditoService.GetFIS(ClienteId, CurrentUserId,CurrentCompanyId);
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
        /// Para pruebas 
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetReportCrediticioFicoPLDCheck")]
        public async Task<HttpResponseMessage> GetReportCrediticioFicoPLDCheck(int ClienteId)
        {
            try
            {
                var response = _CirculoCreditoService.GetReporteCreditoConsolidadoFicoPLDCheck(ClienteId, CurrentUserId,CurrentCompanyId);
                return Request.CreateResponse(HttpStatusCode.OK, true);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }

        }

        /// <summary>
        /// Score para estimar la probabilidad que una solicitud sea fraudulenta.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <param name="FolioConsulta"></param>
        /// <param name="FolioOrtorgantes"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetGuardIAnScore")]
        public async Task<HttpResponseMessage> GetGuardIAnScore(int ClienteId,string FolioConsulta,string FolioOtorgantes)
        {
            try
            {
                var response = _CirculoCreditoService.GuardIAnScore(ClienteId,FolioConsulta, FolioOtorgantes, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);


                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }

        }


        /// <summary>
        /// Predice el desempeño crediticio futuro para una cuenta específica aprobada previamente mendiante un FolioConsulta y FolioOtorgante.
        /// Utiliza un conjunto de puntajes de riesgo (Scores) para evaluar el comportamiento crediticio en distintos escenarios
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <param name="FolioConsulta"></param>
        /// <param name="FolioOrtorgantes"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetLoanAmountEstimatorByFolio")]
        public async Task<HttpResponseMessage> GetLoanAmountEstimatorByFolio(int ClienteId,string FolioConsulta,string FolioOtorgantes)
        {
            try
            {
                var response = _CirculoCreditoService.GetLoanAmountEstimator(ClienteId,FolioConsulta, FolioOtorgantes, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);


                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }

        }

        /// <summary>
        /// Predice el desempeño crediticio futuro para una cuenta específica aprobada previamente mendiante un ClienteId.
        /// Utiliza un conjunto de puntajes de riesgo (Scores) para evaluar el comportamiento crediticio en distintos escenarios
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetLoanAmountEstimatorByPersona")]
        public async Task<HttpResponseMessage> GetLoanAmountEstimatorByPersona(int ClienteId)
        {
            try
            {
                var response = _CirculoCreditoService.GetLoanAmountEstimator(ClienteId, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);


                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }

        }

        /// <summary>
        /// Califica el nivel de cumplimiento de pago de un individuo considerando al grupo de personas con las que comparte domicilio.
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <param name="Folio"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetFicoExtended")]
        public async Task<HttpResponseMessage> GetFicoExtended(int ClienteId,string Folio)
        {
            try
            {
                var response = _CirculoCreditoService.GetFicoExtended(ClienteId,Folio, CurrentUserId,CurrentCompanyId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);


                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }

        }

        /// <summary>
        /// Solución de filtrado contra listas públicas de cumplimiento para Prevención de Lavado de Dinero y Financiamiento al Terrorismo (PLD/FT).
        /// </summary>
        /// <param name="ClienteId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetPLDCheck")]
        public async Task<HttpResponseMessage> GetPLDCheck(int ClienteId)
        {
            try
            {
                var response = _CirculoCreditoService.GetPLDCheck(ClienteId,CurrentUserId,CurrentCompanyId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest);


                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }

        }

        #endregion

    }
}
