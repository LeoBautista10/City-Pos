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
    [RoutePrefix("api/Creditos/DataCultrTablet")]
    [Authorize]
    public class DataCultrTabletController : BaseAPIController
    {

        #region Properties
        private readonly IDataCultrTabletService _DataCultrTabletService;
        #endregion

        #region Constructor
        public DataCultrTabletController(IDataCultrTabletService DataCultrService,
                                         IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _DataCultrTabletService = DataCultrService;
        }
        #endregion

        #region Actions

        /// <summary>
        /// Realiza el auto lock del dispositivo en Api de DataCultr, el parametro lockDate debe de ser mayor a la fecha de hoy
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
        [Route("Lock")]
        public async Task<HttpResponseMessage> Lock(string SerialNO)
        {
            try
            {
                var response = await _DataCultrTabletService.Lock(SerialNO, CurrentUserId);

                return response;


            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Desbloquea el dispositivo en Api de DataCultr, el parametro lockDate debe de ser mayor a la fecha de hoy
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
        [Route("Unlock")]
        public async Task<HttpResponseMessage> Unlock(string SerialNO)
        {
            try
            {

                var response = await _DataCultrTabletService.Unlock(SerialNO, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza el release del dispositivo de la plataforma de DataCultr.  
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
        public async Task<HttpResponseMessage> Unenroll(string SerialNO)
        {
            try
            {
                var response = await _DataCultrTabletService.Unenroll(SerialNO, CurrentUserId);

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
        public async Task<HttpResponseMessage> Search(string SerialNO)
        {
            try
            {
                var response = await _DataCultrTabletService.Search(SerialNO, CurrentUserId);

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
        public async Task<HttpResponseMessage> SearchForEnroll(string SerialNO)
        {
            try
            {
                return await _DataCultrTabletService.SearchForEnroll(SerialNO,CurrentUserId);

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }


        #endregion

    }
}
