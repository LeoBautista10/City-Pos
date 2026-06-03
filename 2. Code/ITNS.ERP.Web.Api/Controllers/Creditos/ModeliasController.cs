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
    [RoutePrefix("api/Creditos/Modelias")]
    [Authorize]
    public class ModeliasController : BaseAPIController
    {

        #region Properties

        private readonly IModeliasService _ModeliasService;

        #endregion

        #region Constructor
        public ModeliasController(IModeliasService ModeliasService
                                , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _ModeliasService = ModeliasService;
        }
        #endregion

        #region Actions

        /// <summary>
        /// Obtiene el score crediticion de un cliente de Modelias.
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
        [Route("GetScoreCrediticio")]
        public async Task<HttpResponseMessage> GetScoreCrediticio(string curp,string email,string numeroTelefono)
        {
            try
            {
                var result = _ModeliasService.GetScoreCrediticio(curp,email,numeroTelefono,CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, Resource.AnUnexpectedError);
            }
        }

        #endregion

    }
}
