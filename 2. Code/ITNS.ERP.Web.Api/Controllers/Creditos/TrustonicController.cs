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
    [RoutePrefix("api/Creditos/Trustonic")]
    [Authorize]
    public class TrustonicController : BaseAPIController
    {



        #region Properties
        private readonly ITrustonicService _TrustonicService;
        #endregion

        #region Constructor
        public TrustonicController(ITrustonicService TrustonicService,
                                   IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _TrustonicService = TrustonicService;
        }
        #endregion

        #region Actions

        /// <summary>
        /// Para bloquear el dispositivo.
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
                var response = await _TrustonicService.OnlineLock(imei, CurrentUserId);

                return response;


            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Para desbloquear el dispositivo desde el estado de bloqueo 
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

                var response = await _TrustonicService.OnlineUnLock(imei, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Para liberar el dispositivo de la plataforma de trustonic. 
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
                var response = await _TrustonicService.Unenroll(imei, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Para obtener detalles sobre los dispositivos de Trustonic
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
                var response = await _TrustonicService.Search(imei, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Para enviar notificación o mensaje de advertencia al dispositivo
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
        [HttpPost]
        [Route("Message")]
        public async Task<HttpResponseMessage> Message(Services.Credit.ViewModels.Trustonic.TrustonicMessageVM trustonicMessageVM)
        {
            try
            {
                var response = await _TrustonicService.Message(trustonicMessageVM, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Para cargar dispositivos en plataforma de Trustonic.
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
        [HttpPost]
        [Route("UploadDevices")]
        public async Task<HttpResponseMessage> UploadDevices([FromBody]string imei)
        {
            try
            {
                var response = await _TrustonicService.UploadDevices(imei, CurrentUserId);

                return response;


            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Para validar la carga de dispositivos en plataforma de Trustonic.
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
        [HttpPost]
        [Route("UploadStatus")]
        public async Task<HttpResponseMessage> UploadStatus([FromBody] string uploadID)
        {
            try
            {
                var response = await _TrustonicService.UploadStatus(Convert.ToInt32(uploadID), CurrentUserId);

                return response;


            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Para obtener detalles sobre los dispositivos de Trustonic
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
                var response = await _TrustonicService.SearchForEnroll(imei, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }


        /// <summary>
        /// Para obtener informacion sobre el dispositivo en Trustonic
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
                var response = await _TrustonicService.DeviceInfo(imei, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Para enviar un mensaje cuando el dispositivo esta bloqueado dispositivo en Trustonic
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
        [HttpPost]
        [Route("LockMessage")]
        public async Task<HttpResponseMessage> LockMessage(Services.Credit.ViewModels.Trustonic.TrustonicMessageVM trustonicMessageVM)
        {
            try
            {
                var response = await _TrustonicService.LockMessage(trustonicMessageVM, CurrentUserId);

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
