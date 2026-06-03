using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Enums;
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
    [RoutePrefix("api/Creditos/PayTrigger")]
    [Authorize]
    public class PayTriggerController : BaseAPIController
    {

        #region Properties

        private readonly IPayTriggerService _PayTriggerService;
        private readonly IEntityBaseRepository<Cre_PayTriggerLog> _PayTriggerLog;
        #endregion

        #region Constructor

        public PayTriggerController(IPayTriggerService PayTriggerService,
                                    IEntityBaseRepository<Cre_PayTriggerLog> PayTriggerLog,
                                    IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _PayTriggerLog = PayTriggerLog;
            _PayTriggerService = PayTriggerService;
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
        public async Task<HttpResponseMessage> Lock(string imei, DateTime lockDate)
        {
            try
            {
                var response = await _PayTriggerService.Lock(imei, CurrentUserId);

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
        public async Task<HttpResponseMessage> Unlock(string imei, DateTime lockDate)
        {
            try
            {

                var response = await _PayTriggerService.Unlock(imei, CurrentUserId);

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
        public async Task<HttpResponseMessage> Unenroll(string imei)
        {
            try
            {
                var response = await _PayTriggerService.Unenroll(imei, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza la busqueda del dispositivo en plataforma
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
                var response = await _PayTriggerService.Search(imei, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza la busqueda del dispositivo en plataforma, regresa el estatus del enrolamiento del dispositivo 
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
                return await _PayTriggerService.SearchForEnroll(imei);

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza el preenrolamiento del dispositivo en la plataforma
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
        [Route("PreEnroll")]
        public async Task<HttpResponseMessage> PreEnroll(string imei, DateTime expirationDate)
        {
            try
            {
                return await _PayTriggerService.PreEnroll(imei, expirationDate);

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Envia mensje push a dispositivo 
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
        [Route("PushMessage")]
        public async Task<HttpResponseMessage> PushMessage(string imei, string message, PayTriggerPushType pushType)
        {
            try
            {
                return await _PayTriggerService.PushMessage(imei, message, pushType);
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Remueve el bloqueo del y las restricciones del dispositivo 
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
        [HttpDelete]
        [Route("RemoveDeviceLock")]
        public async Task<HttpResponseMessage> RemoveDeviceLock(string imei)
        {
            try
            {
                return await _PayTriggerService.RemoveDeviceLock(imei);
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Actualiza la fecha de vencimiento para bloqueo de dispositivo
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
        [Route("ChangeRepaymentStatus")]
        public async Task<HttpResponseMessage> ChangeRepaymentStatus(string Imei, decimal PaidAmount, decimal TotalAmount, decimal NextRePayAmount, int CurrenTerm,
                                                                     int TotalTerm, string PhoneNumber, string OrderNum, DateTime NextRepayTime)
        {
            try
            {
                return await _PayTriggerService.ChangeRepaymentStatus(new Services.Credit.ViewModels.PayTrigger.PayTriggerChangeRepaymentParamsVM() 
                {
                    imei = Imei,
                    paidAmount = PaidAmount,
                    totalAmount = TotalAmount,
                    nextRePayAmount = NextRePayAmount,
                    currenTerm = CurrenTerm,
                    totalTerm = TotalTerm,
                    phoneNumber = PhoneNumber,
                    orderNum = OrderNum,
                    nextRepayTime = NextRepayTime,
                    UserId = CurrentUserId
                });
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Actualiza la fecha de vencimiento para bloqueo de dispositivo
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
        [Route("EnrollmentStatus")]
        public async Task<HttpResponseMessage> EnrollmentStatus(string Imei)
        {
            try
            {
                return await _PayTriggerService.EnrollmentStatus(Imei);
            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }


        /// <summary>
        /// Webhook para notificacion de activacion y liberacion de dispositivo
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="404">NotFound. El recurso no fue encontrado</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpPost]
        [AllowAnonymous]
        [Route("WebhookPaytrigger")]
        public async Task<HttpResponseMessage> WebhookPaytrigger()
        {
            try
            {
                if (!Request.Headers.Contains("sign"))
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
                }

                string headerSignin = Request.Headers.GetValues("sign").FirstOrDefault();
                var response = await _PayTriggerService.WebHook(headerSignin, await Request.Content.ReadAsStringAsync());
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
