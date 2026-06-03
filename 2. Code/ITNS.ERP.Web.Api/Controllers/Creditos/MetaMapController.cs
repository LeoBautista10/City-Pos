using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ITNS.ERP.Services.Credit.Helpers.MetaMap;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.ViewModels.MetaMap;
using ITNS.ERP.Model.Credit.apis.MetaMap;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/MetaMap")]
    public class MetaMapController : BaseAPIController
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_MetaMapTransacciones> _CreMetaMapTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_MetaMapReferencia> _CreMetaMapReferenciaRepository;
        private readonly IEntityBaseRepository<Cre_MetaMapLog> _CreCre_MetaMapLog;

        private readonly IMetaMapService _MetaMapService;
        #endregion

        #region Constructor
        public MetaMapController(
              IEntityBaseRepository<Cre_MetaMapTransacciones> CreMetaMapTransaccionesRepository
            , IEntityBaseRepository<Cre_MetaMapReferencia> CreMetaMapReferenciaRepository
            , IEntityBaseRepository<Cre_MetaMapLog> CreCre_MetaMapLog
            , IMetaMapService MetaMapService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreMetaMapTransaccionesRepository = CreMetaMapTransaccionesRepository;
            _CreMetaMapReferenciaRepository = CreMetaMapReferenciaRepository;
            _MetaMapService = MetaMapService;
            _CreCre_MetaMapLog = CreCre_MetaMapLog;
        }
        #endregion

        #region Actions

        [HttpPost]
        [AllowAnonymous]
        [Route("WebHook")]
        public async Task<HttpResponseMessage> WebHook()
        {
            Cre_MetaMapTransacciones creMetaMapTransacciones = new Cre_MetaMapTransacciones();
            IMetaMapService metaMapService = new MetaMapService();
            string body = string.Empty;
            string requestMetaMap = string.Empty;

            try
            {
                var reader = new StreamReader(Request.Content.ReadAsStreamAsync().Result);
                body = await reader.ReadToEndAsync();
                ResultMetaMapVM data = JsonConvert.DeserializeObject<ResultMetaMapVM>(body);
                string idType = data.step?.id;
                string eventName = data.eventName;
                int creMetaMapReferenciaId = data.metadata.Id;
                string creMetaMapReferencia = data.metadata.Referencia;

                var referenciaMetaMap = _CreMetaMapReferenciaRepository.GetSingle(x => x.Id == creMetaMapReferenciaId && x.Referencia == creMetaMapReferencia);

                if (referenciaMetaMap == null)
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest);
                }

                int idCreMetamapEnum = (int)((!string.IsNullOrWhiteSpace(idType))?metaMapService.GetMetaMapEnum(idType): metaMapService.GetMetaMapEnum(eventName));

                creMetaMapTransacciones.AddMetaMapTransaccion(idCreMetamapEnum, DateTime.Now, body, referenciaMetaMap.SucursalId_FK, referenciaMetaMap.Id, referenciaMetaMap.Created_User);

                _CreMetaMapTransaccionesRepository.Add(creMetaMapTransacciones);
                _unitOfWork.Commit();
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }

        }


        [HttpGet]
        [Route("GetResultVerifications")]
        public async Task<HttpResponseMessage> GetResultVerifications(string verificationId)
        {
            try
            {
                if (string.IsNullOrEmpty(verificationId))
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.BadRequest);
                }
                ResultVerificationsVM result = _MetaMapService.GetResultVerifications(verificationId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }

        }

        [HttpPost]
        [Route("GenerateMetaMapReference")]
        public async Task<HttpResponseMessage> GenerateMetaMapReference(MetaMapRequestReferenciaVM metaMapRequestReferenciaVM)
        {
            try
            {
                if (metaMapRequestReferenciaVM == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.BadRequest);
                }
                MetaMapReferenciaVM result = _MetaMapService.InsertCreMetaMapReferencia(metaMapRequestReferenciaVM.WarehouseId,
                                                                                          metaMapRequestReferenciaVM.CreatedUserId,
                                                                                          metaMapRequestReferenciaVM.MetaMapReference,
                                                                                          metaMapRequestReferenciaVM.IsBiometricVerificacionId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }

        }

        [HttpGet]
        [Route("GetVerificationMedia")]
        public async Task<HttpResponseMessage> GetVerificationMedia(string urlMedia)
        {
            try
            {
                if (string.IsNullOrEmpty(urlMedia))
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.BadRequest);
                }
                byte[] result = _MetaMapService.GetVerificationMedia(urlMedia);

                var memoryStream = new MemoryStream(result);

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StreamContent(memoryStream)
                };

                response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                response.Content.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("inline");

                return response;
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }

        }

        [HttpGet]
        [Route("GetConfigurationId")]
        public async Task<HttpResponseMessage> GetConfigurationId(MetaMapCreditInfoVM metaMapCreditInfo)
        {
            try
            {
                if (metaMapCreditInfo == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.BadRequest);
                }
                string result = _MetaMapService.GetConfigurationId(metaMapCreditInfo);
                MetaMapResponseConfigurationVM mapResponseConfigurationVM = new MetaMapResponseConfigurationVM() { ConfigurationId = result };
                return Request.CreateResponse(HttpStatusCode.OK, mapResponseConfigurationVM);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }

        }

        [HttpPut]
        [Route("UpdateLog")]
        public async Task<HttpResponseMessage> UpdateLog(int idMin, int idMax)
        {
            try
            {
                var listUpdate = _CreCre_MetaMapLog.FindBy(x => x.Id >= idMin && x.Id <= idMax && x.Info.StartsWith("{")).ToList();

                foreach (var item in listUpdate)
                {
                    var jsonInfo = JsonConvert.DeserializeObject<ResultVerificationsVM>(item.Info);

                    item.VerificationId = jsonInfo.id;
                    item.VerificationStatus = jsonInfo?.identity?.status;
                    item.WorkFlowId = jsonInfo?.Flow?.Id;
                    item.IdentityId = jsonInfo?.identity?.id;
                    item.MetaMapIdReferencia = jsonInfo?.metadata?.Id;
                    item.MetaMapReferencia = jsonInfo?.metadata?.Referencia;


                    item.Modified_Date = DateTime.Now;
                }
                _unitOfWork.Commit();



                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, $"{ex.Message}");
            }
        }


        #endregion
    }
}
