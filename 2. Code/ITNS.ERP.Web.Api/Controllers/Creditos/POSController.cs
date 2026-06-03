using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos;
using ITNS.ERP.Web.Api.ViewModels.Creditos;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System.Web.Http.Description;
using ITNS.ERP.Web.Api.Models;
using ITNS.ERP.Web.Api.ViewModels.Creditos.Pagos;
using ITNS.ERP.Web.Api.Helpers;
using ITNS.ERP.Services.Credit.Pago;
using System.Data.Entity;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Web.Api.ViewModels.Creditos.Creditos;
using ITNS.ERP.Services.Credit.Services;
using System.Web;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [Authorize]
    public class POSController : BaseAPIController
    {
        #region Properties

        private readonly string _INDEFINIDO_ = "No disponible.";
        private readonly string _NO_PARAMETERS_ = Resource.Parameter + " " + Resource.Missing + ".";
        private readonly string _NO_RECORD_CREATED_ = "La información no pudo ser registrada.";


        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository;
        private readonly IEntityBaseRepository<CreCancelacionCredito> _CreCancelacionCreditoRepository;
        private readonly ICreditInfoService _CreditInfo;
        private readonly ICreditoService _CreditoService;
        private readonly ICreditEvalService _CreditEvalService;


        #endregion

        #region Constructor

        public POSController(IUnitOfWork unitOfWork
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreFoliosAutorizacion> CreFoliosAutorizacionRepository
            , IEntityBaseRepository<CreCancelacionCredito> CreCancelacionCreditoRepository
            , ICreditInfoService CreditInfo
            , ICreditoService CreditoService
            , ICreditEvalService CreditEvalService
            ) : base(unitOfWork)
        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreFoliosAutorizacionRepository = CreFoliosAutorizacionRepository;
            _CreCancelacionCreditoRepository = CreCancelacionCreditoRepository;
            _CreditInfo = CreditInfo;
            _CreditoService = CreditoService;
            _CreditEvalService = CreditEvalService;
        }

        #endregion

        #region Actions

        /// <summary>
        /// Búsqueda de crédito mediante CURP, Teléfono o Número de contrato.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="Id">CURP del cliente</param>
        /// <param name="Phone">Teléfono registrado del cliente</param>
        /// <param name="Credit">Número de crédito</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrió un error inesperado en el server.</response>
        [HttpPost]
        [Route("api/Creditos/POS/Search")]
        public HttpResponseMessage SearchCredit(string Id = null, string Phone = null, int? Credit = null)
        {
            try
            {
                if (Id is null && Phone is null && Credit is null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, _NO_PARAMETERS_);

                return Request.CreateResponse(HttpStatusCode.OK, _CreditoService.DatosClienteCredito(Id, Phone, Credit));
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Creación de folio de autorización.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="SolicitudFolioAutorizacion">ViewModel con la información necesaria</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrió un error inesperado en el server.</response>
        [HttpPost]
        [Route("api/Creditos/POS/CreateFolio")]
        public async Task<HttpResponseMessage> CreateFolio(SolicitudFolioAutorizacionVM SolicitudFolioAutorizacion)
        {
            try
            {

                if (SolicitudFolioAutorizacion == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, _NO_PARAMETERS_);
                }

                var solicitud = JsonConvert.SerializeObject(SolicitudFolioAutorizacion);

                //  Se solicita creación de folio.
                int folio = _CreditoService.CrearFolioAutorizacion(solicitud);
                
                // La creación de folio falló. Regresar error.
                if (folio == 0)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, _NO_RECORD_CREATED_);
                }

                // El folio fue creado con éxito.
                object result = new
                {
                    folio = folio
                };

                // Regresar id.
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex) {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }

        }

        /// <summary>
        /// Listado de créditos otorgados en una fecha especificada.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="Fecha">Fecha de búsqueda</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrió un error inesperado en el server.</response>
        [HttpPost]
        [Route("api/Creditos/POS/CreditosPorFecha")]
        public HttpResponseMessage CreditosPorFecha(DateTime? Fecha = null)
        {
            try
            {
                DateTime dt = Fecha == null ? DateTime.Now : Fecha.Value;
                return Request.CreateResponse(HttpStatusCode.OK, _CreditoService.CreditosOtorgadosPorFecha(dt));
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Verifica si un IMEI ya está asociado a un crédito.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="IMEI">IMEI a verificar</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrió un error inesperado en el server.</response>
        [HttpPost]
        [Route("api/Creditos/POS/IMEIYaAsignado")]
        public HttpResponseMessage IMEIYaAsignado(string IMEI)
        {
            try
            {
                if (IMEI is null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, _NO_PARAMETERS_);

                return Request.CreateResponse(HttpStatusCode.OK, _CreditInfo.VerificarSiIMEIYaEstaAsignado(IMEI));
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Verifica si un número de teléfono ya está registrado en la base de datos.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="Telefono">Teléfono a verificar</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrió un error inesperado en el server.</response>
        [HttpPost]
        [Route("api/Creditos/POS/TelefonoExiste")]
        public HttpResponseMessage TelefonoExiste(string Telefono)
        {
            try
            {
                if (Telefono is null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, _NO_PARAMETERS_);

                return Request.CreateResponse(HttpStatusCode.OK, _CreditoService.TelefonoExiste(Telefono));
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Obtiene los datos de un cliente a partir del Id de una venta.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="SA_POSId">Id de la venta</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrió un error inesperado en el server.</response>
        [HttpPost]
        [Route("api/Creditos/POS/DatosClientePorIdVenta")]
        public HttpResponseMessage DatosClientePorIdVenta(int SA_POSId)
        {
            try
            {
                return Request.CreateResponse(HttpStatusCode.OK, _CreditoService.DatosClientePorIdVenta(SA_POSId));
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Obtiene los datos de un cliente a partir del Ticket de una venta.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="Ticket">Ticket de la venta</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrió un error inesperado en el server.</response>
        [HttpPost]
        [Route("api/Creditos/POS/DatosClientePorTicketVenta")]
        public HttpResponseMessage DatosClientePorTicketVenta(string Ticket)
        {
            try
            {
                return Request.CreateResponse(HttpStatusCode.OK, _CreditoService.DatosClientePorTicketVenta(Ticket));
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Obtiene los datos generales de un crédito.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="Id">Id del crédito</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrió un error inesperado en el server.</response>
        [HttpPost]
        [Route("api/Creditos/POS/DatosCredito")]
        public HttpResponseMessage DatosCredito(int Id)
        {
            try
            {
                return Request.CreateResponse(HttpStatusCode.OK, _CreditoService.DatosCredito(Id));
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Regresa información del estatus de enrolamiento de un equipo.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="IMEI">IMEI del equipo</param>
        /// <param name="CurrentUserWarehouseId">Id del almacén</param>
        /// <param name="CreditoId">Id del crédito</param>
        /// <param name="CurrentUserId">Id del usuario actual</param>
        /// <param name="CurrentCompanyId">Id de la empresa actual</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrió un error inesperado en el server.</response>
        [HttpPost]
        [Route("api/Creditos/POS/SearchForEnroll")]
        public HttpResponseMessage SearchForEnroll(string IMEI, int CurrentUserWarehouseId, int CreditoId, int CurrentUserId, int CurrentCompanyId)
        {
            try
            {
                return Request.CreateResponse(HttpStatusCode.OK, _CreditoService.SearchForEnroll(IMEI, CurrentUserWarehouseId, CreditoId, CurrentUserId, CurrentCompanyId));
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Buscar un cliente a partir de su CURP.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="CURP">CURP del cliente a buscar</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrió un error inesperado en el server.</response>
        [HttpPost]
        [Route("api/Creditos/POS/ClienteEvaluacion")]
        public HttpResponseMessage ClienteEvaluacion(string CURP)
        {
            try
            {
                if (CURP is null)
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, _NO_PARAMETERS_);

                return Request.CreateResponse(HttpStatusCode.OK, _CreditEvalService.BuscarCliente(CURP));
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        #endregion

    }

}
