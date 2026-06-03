using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Services.Credit.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using ITNS.ERP.Services.Credit.ViewModels.Truora;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/Truora")]
    [Authorize]
    public class TruoraController : BaseAPIController
    {

        #region Properties

        private readonly ITruoraService _TruoraService;

        #endregion

        #region Constructor
        public TruoraController(ITruoraService TruoraService
                              , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _TruoraService = TruoraService;
        }
        #endregion

        #region Actions

        /// <summary>
        /// Genera un QR con un link de proceso para iniciar una validación con Truora.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpPost]
        [Route("GenerateProcessValidationQR")]
        public async Task<HttpResponseMessage> GenerateProcessValidationQR(TruoraGenerateProcessParamsVM truoraGenerateProcessParamsVM)
        {
            try
            {
                var result = _TruoraService.GenerateProcessValidationQR(truoraGenerateProcessParamsVM);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Obtiene la información del documento y estatus del resultado del proceso.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpGet]
        [Route("GetProcessResult")]
        public async Task<HttpResponseMessage> GetProcessResult(string processId)
        {
            try
            {
                var result = _TruoraService.GetProcessResult(processId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Obtiene las urls de las imagenes del resultado del proceso
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpGet]
        [Route("GetMediaByProcess")]
        public async Task<HttpResponseMessage> GetMediaByProcess(string processId)
        {
            try
            {
                var result = _TruoraService.GetMediaByProcess(processId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Webhook para capturar el estatus general de un proceso de validación en truora.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpPost]
        [AllowAnonymous]
        [Route("WebhookProcessTruora")]
        public async Task<HttpResponseMessage> WebhookProcessTruora()
        {
            try
            {
                var bodyJwt = await Request.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(bodyJwt))
                {
                    return Request.CreateResponse(HttpStatusCode.BadRequest);
                }

                _TruoraService.WebhookProcessTruora(bodyJwt);
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        #endregion
    }
}
