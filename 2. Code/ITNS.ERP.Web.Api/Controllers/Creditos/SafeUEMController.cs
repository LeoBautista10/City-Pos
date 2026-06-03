using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.ViewModels.Creditos.SafeUEM;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.SafeUEM;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using Newtonsoft.Json;
using ITNS.ERP.Services.Credit.Pago;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/SafeUEM")]
    [Authorize]
    public class SafeUEMController : BaseAPIController
    {

        #region Properties
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<Cre_SafeUEMConfig> _CreSafeUEMConfigRepository;
        private readonly IEntityBaseRepository<Cre_SafeUEMLog> _CreSafeUEMLogRepository;
        private readonly IEntityBaseRepository<Cre_SafeUEMTransacciones> _CreSafeUEMTransaccionesRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _WarehouseLotItemRepository;
        private readonly ISafeUEMService _SafeUEMService;
        #endregion


        #region Constructor
        public SafeUEMController(
             IEntityBaseRepository<CreDispositivo> CreDispositivoRepository,
             IEntityBaseRepository<Cre_SafeUEMConfig> CreSafeUEMConfigRepository,
             IEntityBaseRepository<Cre_SafeUEMLog> CreSafeUEMLogRepository,
             IEntityBaseRepository<Cre_SafeUEMTransacciones> CreSafeUEMTransaccionesRepository,
             IEntityBaseRepository<Warehouse_LotItem> WarehouseLotItemRepository,
             ISafeUEMService SafeUEMService,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreDispositivoRepository = CreDispositivoRepository;
            _CreSafeUEMConfigRepository = CreSafeUEMConfigRepository;
            _CreSafeUEMLogRepository = CreSafeUEMLogRepository;
            _CreSafeUEMTransaccionesRepository = CreSafeUEMTransaccionesRepository;
            _WarehouseLotItemRepository = WarehouseLotItemRepository;
            _SafeUEMService = SafeUEMService;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Realiza el bloqueo de un dispositivo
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
                var response = await _SafeUEMService.OnlineLock(imei, CurrentUserId);

                return response;


            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza el bloqueo duro de un dispositivo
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
        [Route("OnlineHardLock")]
        public async Task<HttpResponseMessage> OnlineHardLock(string imei)
        {
            try
            {
                var response = await _SafeUEMService.OnlineHardLock(imei, CurrentUserId);

                return response;


            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza el desbloqueo de un dispositivo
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

                var response = await _SafeUEMService.OnlineUnLock(imei, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza el unenroll de un dispositivo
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
                var response = await _SafeUEMService.Unenroll(imei, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza la busqueda de un dispositivo en api de SafeUEM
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
                var response = await _SafeUEMService.Search(imei, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza el envio de un mensaje a un dispositivo
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="requestMessageVM"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="404">NotFound. El recurso no fue encontrado</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpPut]
        [Route("Message")]
        public async Task<HttpResponseMessage> Message(RequestMessageVM requestMessageVM)
        {
            try
            {
                var response = await _SafeUEMService.Message(new Services.Credit.ViewModels.SafeUEM.RequestMessageVM()
                {
                    imei = requestMessageVM.imei,
                    param = requestMessageVM.param
                }, CurrentUserId);

                return response;

            }
            catch (Exception e)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Regresa codigo QR de para registro de dispositivos de SafeUEM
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
        [HttpGet]
        [Route("GetQRCode")]
        public async Task<HttpResponseMessage> GetQRCode()
        {
            try
            {
                var response = await _SafeUEMService.GetQRCode();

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
