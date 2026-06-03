using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.ViewModels.Sale.PaymentsClubPago;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Orders
{
 
    [AllowAnonymous]
    public class SO_PaymentsClubPagoController : BaseAPIController
    {
        #region Propierties
        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
        private readonly IEntityBaseRepository<SA_POSPaymentsMethod> _SA_POSPaymentsMethodRepository;
        private readonly IEntityBaseRepository<ExternalConnection> _configApisRepository;
        private readonly Sqids.SqidsEncoder _sqids;
        #endregion

        #region Constructor
        public SO_PaymentsClubPagoController(
      IEntityBaseRepository<SA_POS> SA_POSRepository,
      IEntityBaseRepository<SA_POSPaymentsMethod> SA_POSPaymentsMethodRepository,
   IEntityBaseRepository<ExternalConnection> configApisRepository,
              Sqids.SqidsEncoder sqids,

        IUnitOfWork unitOfWork
  ) : base(unitOfWork)
        {
            _SA_POSRepository = SA_POSRepository;
            _SA_POSPaymentsMethodRepository = SA_POSPaymentsMethodRepository;
            _configApisRepository = configApisRepository;
            _sqids = sqids;
        }
        #endregion

        #region Actions

        // POST: api/newsale
        /// <summary>
        /// Crea un nuevo objeto en la BD.
        /// </summary>
        /// <remarks>
        ///Crea una venta en la base de datos del cliente que se le indique
        /// </remarks>
        /// <param name="sale">Objeto a crear en la BD.</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="201">Created. Objeto correctamente creado en la BD.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        /// 

        [HttpGet]
        [Route("api/clubpago/Service/ConsultaReferencia")]
        public HttpResponseMessage ConsultaReferencia(string r)
        {
            ClubPagoResponse _response = new ClubPagoResponse();
            try {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, new { codigo =(int)CodigosRespuesta.TokenInvalido, mensaje = "Token Inválido" });


                if (!headers.Contains("User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden, new { codigo =(int)CodigosRespuesta.OrigenDesconocido, mensaje = "Origen Desconocido" });

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.GetValues("User-Agent").FirstOrDefault();

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _configApisRepository.GetSingle(a => a.Code == "CLUB_PAGO" && 
                                                                   a.Operator==Token && 
                                                                   a.Description==UserAgent &&
                                                                   a.Active);



                if (APiData == null)
                {
                    _response = new ClubPagoResponse(CodigosRespuesta.ErrorDeSistema, "Ocurrio un error inesperado 400", 0, r, 0);
                    goto _return;
                }

                var POData = _SA_POSRepository.FindBy(a => a.Status == Model.System.enums.Retail.POSStatus.EsperandoPago && 
                                                               a.Cat_CompanyId_FK==APiData.Cat_CompanyId_FK &&
                                                               a.SA_POSPaymentsMethod.Any(b=>b.ItsClubPago && b.SA_POSPaymentsMethodExtraInfo.Referencia==r)
                        
                                                        )
                                                    .AsNoTracking()
                                                    .FirstOrDefault();

                if (POData == null)
                {
                    _response = new ClubPagoResponse(CodigosRespuesta.AdquirienteInvalido, "Folio no localizado", 0, r, 0);
                }
                else
                {

                    if (POData.Created_Date.Date < DateTime.Now.Date)
                        _response = new ClubPagoResponse(CodigosRespuesta.ReferenciaFueraDeVigencia, "El tiempo de pago ya caduco por parte del ERP", 0, r, 0);
                    else
                    {
                        _response = new ClubPagoResponse(CodigosRespuesta.OperacionExitosa,
                                                           "OK",
                                                           POData.SA_POSPaymentsMethod.Where(a => a.ItsClubPago).Sum(a => a.AmountMXN),
                                                           POData.SA_POSPaymentsMethod.Where(a => a.ItsClubPago).FirstOrDefault().SA_POSPaymentsMethodExtraInfo.Referencia,
                                                           POData.Id);
                    }
                }
                

            }
            catch(Exception e)
            {
                _response = new ClubPagoResponse(CodigosRespuesta.ErrorDeSistema, "Ocurrio un error inesperado 500", 0, r, 0);
            }
            _return:
            return Request.CreateResponse(HttpStatusCode.OK, _response);
        }

        [HttpPost]
        [Route("api/clubpago/Service/PagoReferencia")]
        public HttpResponseMessage PagoReferencia(RequestPagoReferencia pagoReferencia)
        {
            PagoReferenciaResponse _response = new PagoReferenciaResponse();
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, new { codigo = (int)CodigosRespuesta.TokenInvalido, mensaje = "Token Inválido" });


                if (!headers.Contains("User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden, new { codigo = (int)CodigosRespuesta.OrigenDesconocido, mensaje = "Origen Desconocido" });

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.GetValues("User-Agent").FirstOrDefault();

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _configApisRepository.GetSingle(a => a.Code == "CLUB_PAGO" &&
                                                                   a.Operator == Token &&
                                                                   a.Description == UserAgent &&
                                                                   a.Active);

                decimal PagoFromRequest = pagoReferencia.Monto / 100;
                if (APiData == null)
                {
                    _response = new PagoReferenciaResponse(CodigosRespuesta.ErrorDeSistema, "Ocurrio un error inesperado 400",0,0);
                    goto _return;
                }


                var POData = _SA_POSRepository.GetSingle(a => a.Status == Model.System.enums.Retail.POSStatus.EsperandoPago &&
                                                               a.Cat_CompanyId_FK == APiData.Cat_CompanyId_FK &&
                                                               a.SA_POSPaymentsMethod.Any(b => b.ItsClubPago && b.SA_POSPaymentsMethodExtraInfo.Referencia == pagoReferencia.Referencia)
                                                        );

                if (POData == null)
                {
                    _response = new PagoReferenciaResponse(CodigosRespuesta.AdquirienteInvalido, "Folio no localizado", 0, 0);
                }
                else
                {

                    if (POData.Created_Date.Date < DateTime.Now.Date)
                        _response = new PagoReferenciaResponse(CodigosRespuesta.ReferenciaFueraDeVigencia, "El tiempo de pago ya caduco por parte del ERP", 0, 0);
                    else
                    {
                        var PayMentCLubPago = POData.SA_POSPaymentsMethod.Where(a => a.ItsClubPago).FirstOrDefault();

                        if (PayMentCLubPago.AmountMXN != PagoFromRequest)
                        {
                            _response = new PagoReferenciaResponse(CodigosRespuesta.MontoInvalido, "se esperaba un pago por " + PayMentCLubPago.AmountMXN, 0, 0);
                            goto _return;
                        }

                        POData.Status = Model.System.enums.Retail.POSStatus.CapturandoDatosAuditoria;
                        POData.Modified_Date = DateTime.Now;



                        DateTime Modified_Date = DateTime.Now;

                        PayMentCLubPago.Reference = pagoReferencia.Transaccion;
                        PayMentCLubPago.Modified_Date = Modified_Date;

                        _SA_POSPaymentsMethodRepository.Edit(PayMentCLubPago);
                        _SA_POSRepository.Edit(POData);
                        _unitOfWork.Commit();
                        _response = new PagoReferenciaResponse(CodigosRespuesta.OperacionExitosa, "OK", POData.Id, POData.Id, POData.Prospect?.PhoneNumber, Modified_Date);

                    }

                }
                

            }
            catch
            {
                _response = new PagoReferenciaResponse(CodigosRespuesta.ErrorDeSistema,"Ocurrio un error inesperado", 0, 0);
            }
        _return:
            return Request.CreateResponse(HttpStatusCode.OK, _response);
        }

        [HttpDelete]
        [Route("api/clubpago/Service/CancelaPago")]
        public HttpResponseMessage CancelaPago(RequestCancelacionPago pagoReferencia)
        {
            PagoReferenciaResponse _response = new PagoReferenciaResponse();
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized, new { codigo = (int)CodigosRespuesta.TokenInvalido, mensaje = "Token Inválido" });


                if (!headers.Contains("User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden, new { codigo = (int)CodigosRespuesta.OrigenDesconocido, mensaje = "Origen Desconocido" });

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.GetValues("User-Agent").FirstOrDefault();

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _configApisRepository.GetSingle(a => a.Code == "CLUB_PAGO" &&
                                                                   a.Operator == Token &&
                                                                   a.Description == UserAgent &&
                                                                   a.Active);



                if (APiData == null)
                    return Request.CreateResponse(HttpStatusCode.OK, new { codigo = (int)CodigosRespuesta.ErrorDeSistema, mensaje = "Ocurrio un error inesperado 400" });

                var POData = _SA_POSRepository.FindBy(a => (a.Status == Model.System.enums.Retail.POSStatus.EsperandoPago ||
                                                            a.Status==Model.System.enums.Retail.POSStatus.CapturandoDatosAuditoria)&&
                                                            a.Cat_CompanyId_FK == APiData.Cat_CompanyId_FK &&
                                                            a.SA_POSPaymentsMethod.Any(b => b.ItsClubPago && b.SA_POSPaymentsMethodExtraInfo.Referencia == pagoReferencia.Referencia)
                                                        ).FirstOrDefault();

                    if (POData == null)
                        return Request.CreateResponse(HttpStatusCode.OK, new { codigo = (int)CodigosRespuesta.AdquirienteInvalido, mensaje = "Folio no localizado" });
                    else
                    {

                        if (POData.Created_Date.Date!= DateTime.Now.Date)//validar cuando ya se haya entregado el equipo no sera poisble cancelar
                            return Request.CreateResponse(HttpStatusCode.OK, new { codigo = (int)CodigosRespuesta.CancelacionFallida, mensaje = "NO es posible cancelar esta operacion" });
                        else
                        {
                            POData.Status = Model.System.enums.Retail.POSStatus.VentaNoProcesada;
                            POData.Modified_Date = DateTime.Now;
                            _SA_POSRepository.Edit(POData);
                            _unitOfWork.Commit();

                            return Request.CreateResponse(HttpStatusCode.OK, new { codigo = (int)CodigosRespuesta.OperacionExitosa, mensaje = "OK" });
                            
                        }

                    }
                

            }
            catch
            {
                return Request.CreateResponse(HttpStatusCode.OK, new { codigo = (int)CodigosRespuesta.ErrorDeSistema, mensaje = "Ocurrio un error inesperado 500" });
            }

            
        }
        #endregion

    }
}
