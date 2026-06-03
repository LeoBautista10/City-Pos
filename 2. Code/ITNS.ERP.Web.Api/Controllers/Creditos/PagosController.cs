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

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [Authorize]
    public class PagosController : BaseAPIController
    {
        #region Properties
        private readonly IPagoServices _PagoService;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        #endregion
        #region Constructor
        public PagosController(
              IPagoServices PagoService
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _PagoService = PagoService;
            _CreCreditoRepository = CreCreditoRepository;
        }
        #endregion

        /// <summary>
        /// Registra el pago a las amortizciones de un crédito
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="CreditoId">Número de contrato del crédito</param>
        /// <param name="MontoPago">Monto total del pago a aplicar</param>
        /// <param name="CanalPago">Id del canal que envía el pago: POS | STP | Konecta</param>
        /// <param name="UserId">Id del usuario que genera el movimiento</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el servidor.</response>
        [HttpGet]
        [Route("api/Creditos/Pagos/GetRegistroPago")]
        public HttpResponseMessage GetRegistroPago(int CreditoId, decimal MontoPago, int CanalPago, int UserId)
        {
            try
            {
                ResultadoPagoVM Result = RegistroPago(CreditoId, MontoPago, CanalPago, UserId);
                var json = JsonConvert.SerializeObject(Result);
                return Request.CreateResponse(HttpStatusCode.OK, json);
            }
            catch (Exception e)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        [ApiExplorerSettings(IgnoreApi = true)]

        public ResultadoPagoVM RegistroPago(int CreditoId, decimal MontoPago, int CanalPago, int UserId)
        {
            ResultadoPagoVM result = null;
            try
            {
                bool PagoExitoso = _PagoService.RegistrarPago(CreditoId, MontoPago, CanalPago, UserId);
                if (PagoExitoso)
                {

                    var Credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId && a.Activo);
                    result = new ResultadoPagoVM
                    {
                        CapitalPendiente = Credito.TotalCapital - Credito.CapitalPagado,
                        InteresPendiente = Credito.TotalIntereses - Credito.InteresPagado
                    };

                }
            }
            catch (Exception e)
            {
                result = null;
            }
            return result;
        }



    }

}
