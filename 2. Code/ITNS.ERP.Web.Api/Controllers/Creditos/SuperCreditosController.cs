using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/SuperCreditos")]
    [Authorize]
    public class SuperCreditosController : BaseAPIController
    {

        #region Properties
        private readonly ISuperCreditosService _SuperCreditosService;
        #endregion

        #region Constructor
        public SuperCreditosController(ISuperCreditosService SuperCreditosService,
                                       IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _SuperCreditosService = SuperCreditosService;
        }
        #endregion

        #region Actions

        /// <summary>
        /// Realiza la busqueda del dispositivo en Api de Reporting de DataCultr, regresa el estatus del enrolamiento del dispositivo 
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="imei"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="404">NotFound. El recurso no fue encontrado</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpGet]
        [Route("GetQrCode")]
        public async Task<HttpResponseMessage> GetQRCode()
        {
            try
            {
                var response = await _SuperCreditosService.GetQRCode();
                return response;
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza el bloque del dispositivo de la plataforma Super Creditos
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="imei"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpPut]
        [Route("OnlineLock")]
        public async Task<HttpResponseMessage> OnlineLock(string imei)
        {
            try
            {
                var response = await _SuperCreditosService.OnlineLock(imei, CurrentUserId);
                return response;
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza el desbloqueo del dispositivo de la plataforma Super Creditos
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="imei"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpPut]
        [Route("OnlineUnLock")]
        public async Task<HttpResponseMessage> OnlineUnLock(string imei)
        {
            try
            {
                var response = await _SuperCreditosService.OnlineUnLock(imei, CurrentUserId);
                return response;
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza el desenrolamiento del dispositivo de la plataforma Super Creditos.  
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="user"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpDelete]
        [Route("Unenroll")]
        public async Task<HttpResponseMessage> Unenroll(string imei)
        {
            try
            {
                var response = await _SuperCreditosService.Unenroll(imei, CurrentUserId);
                return response;
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza la busqueda del dispositivo en Api de Reporting de DataCultr
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="imei"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="404">NotFound. El recurso no fue encontrado</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpGet]
        [Route("Search")]
        public async Task<HttpResponseMessage> Search(string imei)
        {
            try
            {
                var response = await _SuperCreditosService.Search(imei, CurrentUserId);
                return response;
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza la busqueda del dispositivo en Api de Reporting de DataCultr, regresa el estatus del enrolamiento del dispositivo 
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="imei"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="404">NotFound. El recurso no fue encontrado</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpGet]
        [Route("SearchForEnroll")]
        public async Task<HttpResponseMessage> SearchForEnroll(string imei)
        {
            try
            {
                var response = await _SuperCreditosService.SearchForEnroll(imei);
                return response;
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }


        /// <summary>
        /// Realiza la busqueda del dispositivo en Api de Reporting de DataCultr, regresa el estatus del enrolamiento del dispositivo 
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="imei"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="404">NotFound. El recurso no fue encontrado</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpGet]
        [Route("DeviceInfo")]
        public async Task<HttpResponseMessage> DeviceInfo(string imei)
        {
            try
            {
                var response = await _SuperCreditosService.DeviceInfo(imei);
                return response;
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        #endregion

    }
}
