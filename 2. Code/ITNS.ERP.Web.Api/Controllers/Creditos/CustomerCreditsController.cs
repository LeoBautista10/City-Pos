using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Api.ViewModels.Creditos;
using ITNS.ERP.Web.Api.ViewModels.Creditos.Motores;
using ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Creditos.AppMovil;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/CustomerCredits")]
    [AllowAnonymous]
    public class CustomerCreditsController : BaseAPIController
    {

        #region Propierties
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        private readonly IEntityBaseRepository<CrePagoAmortizacion> _CrePagoAmortizacionRepository;
        private readonly IEntityBaseRepository<CrePublicidad> _CrePublicidadRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<ITNS.ERP.Model.Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreComprobantes> _ComprobanteRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<ExternalConnection> _ConfigApisRepository;
        private readonly IEntityBaseRepository<CreAppMsgPopup> _CreAppMsgPopupRepository;
        private readonly IEntityBaseRepository<CreAppMsgToSend> _CreAppMsgToSendRepository;
        private readonly IEntityBaseRepository<CrePreguntasFrecuentes> _CrePreguntasFrecuentesRepository;
        private readonly IEntityBaseRepository<CreAppLog> _CreAppLogRepository;
        private readonly IMotoresCreditosService _MotoresCreditosService;
        private readonly IConektaService _ConektaService;
        private readonly IOXXOPayService _OXXOPayService;
        private readonly IConektaTarjetaService _ConektaTarjetaService;

        private const int CompanyIdCityCell = 1;

        private const string PlaceholderNumeroCredito = "[NumeroCredito]";
        private const string PlaceholderNombre = "[Nombre]";
        private const string PlaceholderCantidad = "[Cantidad]";
        private const string PlaceholderClabe = "[Clabe]";
        private const string PlaceholderReferencia = "[Referencia]";

        private readonly string[] PlaceHoldersCredits = new string[]
        {
            PlaceholderNumeroCredito,
            PlaceholderNombre,
            PlaceholderCantidad,
            PlaceholderClabe,
            PlaceholderReferencia
        };

        #endregion

        #region Constructor

        public CustomerCreditsController(
              IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CrePagoAmortizacion> CrePagoAmortizacionRepository
            , IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository
            , IEntityBaseRepository<CrePublicidad> CrePublicidadRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<ITNS.ERP.Model.Parameter> ParameterRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreComprobantes> ComprobanteRepository
            , IMotoresCreditosService MotoresCreditosService
            , IConektaService ConektaService
            , IEntityBaseRepository<ExternalConnection> ConfigApisRepository
            , IEntityBaseRepository<CreAppMsgPopup> CreAppMsgPopupRepository
            , IEntityBaseRepository<CreAppMsgToSend> CreAppMsgToSendRepository
            , IEntityBaseRepository<CrePreguntasFrecuentes> CrePreguntasFrecuentesRepository
            , IEntityBaseRepository<CreAppLog> CreAppLogRepository
            , IOXXOPayService OXXOPayService
            , IConektaTarjetaService ConektaTarjetaService

            , IUnitOfWork unitOfWork) : base(unitOfWork)

        {
            _CreCreditoRepository = CreCreditoRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _CrePagoAmortizacionRepository = CrePagoAmortizacionRepository;
            _CrePublicidadRepository = CrePublicidadRepository;
            _CreClienteRepository = CreClienteRepository;
            _ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _ComprobanteRepository = ComprobanteRepository;
            _MotoresCreditosService = MotoresCreditosService;
            _ConfigApisRepository = ConfigApisRepository;
            _ConektaService = ConektaService;
            _CreAppMsgPopupRepository = CreAppMsgPopupRepository;
            _CreAppMsgToSendRepository = CreAppMsgToSendRepository;
            _CrePreguntasFrecuentesRepository = CrePreguntasFrecuentesRepository;
            _CreAppLogRepository = CreAppLogRepository;
            _OXXOPayService = OXXOPayService;
            _ConektaTarjetaService = ConektaTarjetaService;
        }



        #endregion

        #region Actions

        /// <summary>
        /// Busca los creditos del cliente y las ofertas disponibles para la aplicacion de cty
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
        [HttpGet]
        [Route("GetCustomerCredits")]
        public async Task<HttpResponseMessage> GetCustomerCredits(string user)
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);


                if (!headers.Contains("User-Agent") && !headers.Contains("X-User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden);

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.TryGetValues("X-User-Agent", out var xua) ? xua.FirstOrDefault()
                    : headers.TryGetValues("User-Agent", out var ua)
                        ? ua.FirstOrDefault()
                        : null;

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _ConfigApisRepository.GetSingle(a => a.Code == "APCITYCELL" &&
                                                                   a.PrivateKey == Token &&
                                                                   a.PublicKey == UserAgent &&
                                                                   a.Active);
                if (APiData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
                }


                ICreditInfoService creditInfoService = new CreditInfoService();
                CustomerCreditsVM responseCreditsUserVM = new CustomerCreditsVM();

                CreCliente creCliente = _CreClienteRepository.GetSingle(x => x.Telefono == user);
                int companyId = creCliente?.CompanyId_FK ?? CompanyIdCityCell;

                List<OffersVM> lstAppOfers = GetActiveOffers(companyId);
                responseCreditsUserVM.Offers = lstAppOfers;

                List<ParameterVM> lstParameters = GetAppPatameters();
                responseCreditsUserVM.Parameters = lstParameters;

                if (creCliente == null)
                {
                    return Request.CreateResponse(HttpStatusCode.OK, responseCreditsUserVM);
                }

          
                var lstActiveCredits = _CreCreditoRepository.All.Where(e => e.Activo && e.ClienteId_FK == creCliente.Id && e.CompanyId_FK == creCliente.CompanyId_FK).AsNoTracking().ToList();
                List<CreAppMsgToSend> lstMessages = GetMessages(creCliente.Telefono);

                foreach (var item in lstActiveCredits.Where(x=>x.Estatus != EstatusCredito.PreAutorizado))
                {
                    CreAmortizacion siguenteAmortizacion =  creditInfoService.SiguienteAmortizacionPendiente(item.Id);
                    decimal nextPendingAmortizationAmount = creditInfoService.MontoPendientePago(item.Id);

                    decimal totalamortizationDue = item.Amortizaciones.Where(e => e.Activo).Sum(e => e.MontoTotal);
                    decimal totalamortizationPaid = item.Amortizaciones.Where(e => !e.Activo).Sum(e => e.MontoTotal);
                    int creditDaysToPay = (siguenteAmortizacion.FechaVencim.Date - DateTime.Now.Date).Days;

                    responseCreditsUserVM.Credits.Add(new CreditVM
                    {
                        credit_id = item.Id,
                        credit_number = item.Id,
                        credit_days_to_pay = creditDaysToPay,
                        clabe_stp = item.stpClabe,
                        next_payment_date = siguenteAmortizacion?.FechaVencim,
                        total_credit = item.TotalCredito,
                        next_payment_amount = nextPendingAmortizationAmount,
                        next_amortization_payment_amount = (siguenteAmortizacion?.SaldoPendienteCapital + siguenteAmortizacion?.SaldoPendienteIntereses),
                        total_amortization_paid = totalamortizationPaid,
                        total_amortization_payment_due = totalamortizationDue
                    });
                }

                foreach (var itemMessage in lstMessages.Where(x=> PlaceHoldersCredits.Any(w=>x.MensajeDetalle.Contains(w))))
                {
                    CreditVM creditVM = responseCreditsUserVM.Credits.FirstOrDefault(x => x.credit_id == itemMessage.CreditoId_FK);
                    PaymentCodeVM paymentCodeVM = new PaymentCodeVM();
                    if (creditVM == null)
                    {
                        continue;
                    }
                    decimal amount = Convert.ToInt32(creditVM.next_amortization_payment_amount);
                    if (itemMessage.MensajeDetalle.Contains(PlaceholderReferencia))
                    {
                        //paymentCodeVM = await GenerateConektaReference(creditVM.credit_id, amount);
                        paymentCodeVM = GenerateOxxoPayReference(creditVM.credit_id, amount);
                    }
                    itemMessage.MensajeDetalle = ReplacePlaceHolders(itemMessage.MensajeDetalle, creditVM.credit_id, creCliente.Nombre, amount, creditVM.clabe_stp, paymentCodeVM.payment_code);
                }

                List<PopUpMessagesVM> lstPopupMessages = GetPopUpMessages(lstMessages);
                UpdatePopUpMessages(lstPopupMessages);

                responseCreditsUserVM.Messages = lstPopupMessages;
                responseCreditsUserVM.customer_name = creCliente.Nombre;


                return Request.CreateResponse(HttpStatusCode.OK, responseCreditsUserVM);


            }
            catch (Exception)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Obtiene el código de pago del credito.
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

        [HttpGet]
        [Route("GetPaymentCode")]
        public async Task<HttpResponseMessage> GetPaymentCode(string user, int creditId)
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);


                if (!headers.Contains("User-Agent") && !headers.Contains("X-User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden);

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.TryGetValues("X-User-Agent", out var xua) ? xua.FirstOrDefault()
                    : headers.TryGetValues("User-Agent", out var ua)
                        ? ua.FirstOrDefault()
                        : null;

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _ConfigApisRepository.GetSingle(a => a.Code == "APCITYCELL" &&
                                                                   a.PrivateKey == Token &&
                                                                   a.PublicKey == UserAgent &&
                                                                   a.Active);
                if (APiData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
                }

                PaymentCodeVM paymentCodeVM = new PaymentCodeVM();
                ICreditInfoService creditInfoService = new CreditInfoService();
                string referenceNumber = string.Empty;
                string expireAt = string.Empty;
                decimal next_amortization_payment_amount = 0m;

                CreCliente creCliente = _CreClienteRepository.GetSingle(x => x.Telefono == user);
                var credit = _CreCreditoRepository.GetSingle(e => e.Activo && e.Id == creditId && e.ClienteId_FK == creCliente.Id && e.CompanyId_FK == creCliente.CompanyId_FK);

                if (credit == null)
                    return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);

                CreAmortizacion siguenteAmortizacion = creditInfoService.SiguienteAmortizacionPendiente(credit.Id);

                if (siguenteAmortizacion == null)
                    return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);

                next_amortization_payment_amount = siguenteAmortizacion.SaldoPendienteIntereses + siguenteAmortizacion.SaldoPendienteCapital;

                //var response = _ConektaService.CreateOrderPaymentNuevo(creditId, next_amortization_payment_amount, 1);
                //if (!response.IsSuccessStatusCode)
                //{
                //    return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);
                //}
                //var responseData = await response.Content.ReadAsAsync<List<string>>();
                //referenceNumber = responseData[0];
                //expireAt = responseData[1];

                //paymentCodeVM.payment_code = referenceNumber;
                //paymentCodeVM.due_date = expireAt;
                //paymentCodeVM.amount_code = next_amortization_payment_amount;

                paymentCodeVM = GenerateOxxoPayReference(creditId, next_amortization_payment_amount);

                return Request.CreateResponse(HttpStatusCode.OK, paymentCodeVM);


            }
            catch (Exception)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Agrega objeto a la bd.
        /// </summary>
        /// <remarks>
        ///
        /// </remarks>
        /// <param name="customerVm"> .</param>
        /// <response code="401">Unauthorized. No se ha indicado o es incorrecto el Token JWT de acceso.</response>              
        /// <response code="200">OK. El recurso ha sido recuperado y se transmite el mensaje al body.</response>        
        /// <response code="400">BadRequest. No se ha creado el objeto en la BD. Formato del objeto incorrecto, ver los errores.</response>
        /// <response code="403">Forbidden. No cuenta con los permisos necesarios para ejecutar esta acción.</response>
        /// <response code="500">Conflict. Ocurrio un error inesperado en el server.</response>
        [HttpPost]
        [Route("AddPreapprovedCredit")]
        public async Task<HttpResponseMessage> AddPreapprovedCredit()
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);


                if (!headers.Contains("User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden);

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.GetValues("User-Agent").FirstOrDefault();

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _ConfigApisRepository.GetSingle(a => a.Code == "APCITYCELL" &&
                                                                   a.PrivateKey == Token &&
                                                                   a.PublicKey == UserAgent &&
                                                                   a.Active);
                if (APiData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
                }

                return Request.CreateResponse(HttpStatusCode.OK);


            }
            catch (Exception e)
            {

                return Request.CreateResponse(HttpStatusCode.BadRequest, e/*Resource.AnUnexpectedError*/);
            }
        }


        /// <summary>
        /// Obtiene el estado de cuenta del cliente por el id del crédito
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
        [HttpGet]
        [Route("GetAccountStatment")]
        public HttpResponseMessage GetAccountStatment(string user, int creditId)
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);


                if (!headers.Contains("User-Agent") && !headers.Contains("X-User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden);

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.TryGetValues("X-User-Agent", out var xua) ? xua.FirstOrDefault()
                    : headers.TryGetValues("User-Agent", out var ua)
                        ? ua.FirstOrDefault()
                        : null;

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _ConfigApisRepository.GetSingle(a => a.Code == "APCITYCELL" &&
                                                                   a.PrivateKey == Token &&
                                                                   a.PublicKey == UserAgent &&
                                                                   a.Active);
                if (APiData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
                }

                CreCliente creCliente = _CreClienteRepository.GetSingle(x => x.Telefono == user);
                var result = _MotoresCreditosService.EstadosCuenta(creditId,creCliente.CompanyId_FK);
                return Request.CreateResponse(HttpStatusCode.OK, result);

            }
            catch (Exception)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Obtiene la lista de preguntas frecuentes activas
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
        [HttpGet]
        [Route("GetFaqs")]
        public HttpResponseMessage GetFaqs()
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);


                if (!headers.Contains("User-Agent") && !headers.Contains("X-User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden);

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.TryGetValues("X-User-Agent", out var xua) ? xua.FirstOrDefault()
                    : headers.TryGetValues("User-Agent", out var ua)
                        ? ua.FirstOrDefault()
                        : null;

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _ConfigApisRepository.GetSingle(a => a.Code == "APCITYCELL" &&
                                                                   a.PrivateKey == Token &&
                                                                   a.PublicKey == UserAgent &&
                                                                   a.Active);
                if (APiData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
                }

                List<CrePreguntasFrecuentes> lstPreguntasFrecuentes = GetActiveFaqs();
                List<FaqVM> lstFaqs = new List<FaqVM>();

                string faqPath = _CreParametrosRepository.GetSingle(a => a.Categoria == "RutaArchivos" && a.Nombre == "RutaArchivosAppFAQs").Valor.Replace("[CompanyId]", CompanyIdCityCell.ToString()).Replace("~", "").TrimStart('/');
                string ERPWebUrl = _CreParametrosRepository.GetSingle(a => a.Categoria == "Web" && a.Nombre == "WebBaseAddress").Valor + faqPath + "/";

                foreach (var itemFaq in lstPreguntasFrecuentes)
                {
                    itemFaq.ImgPath = ERPWebUrl + itemFaq.ImgPath;
                    lstFaqs.Add(new FaqVM(itemFaq));
                }

                return Request.CreateResponse(HttpStatusCode.OK, lstFaqs);
            }
            catch (Exception)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Obtiene la ruta de la imagen de tiendas convenio.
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
        [HttpGet]
        [Route("GetPartnerStoresImage")]
        public HttpResponseMessage GetPartnerStoresImage()
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);


                if (!headers.Contains("User-Agent") && !headers.Contains("X-User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden);

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.TryGetValues("X-User-Agent", out var xua) ? xua.FirstOrDefault()
                    : headers.TryGetValues("User-Agent", out var ua)
                        ? ua.FirstOrDefault()
                        : null;

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _ConfigApisRepository.GetSingle(a => a.Code == "APCITYCELL" &&
                                                                   a.PrivateKey == Token &&
                                                                   a.PublicKey == UserAgent &&
                                                                   a.Active);
                if (APiData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
                }

                PartnerStoresVM partnerStoresVM = new PartnerStoresVM();
                
                string parterImageUrl = _CreParametrosRepository.GetSingle(a => a.Categoria == "RutaArchivos" && a.Nombre == "UrlImgAppCStores")?.Valor;
                partnerStoresVM.image_path = parterImageUrl;

                return Request.CreateResponse(HttpStatusCode.OK, partnerStoresVM);
            }
            catch (Exception)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Obtiene el dispositivo asociado al credito y cliente.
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
        [HttpGet]
        [Route("GetCreditDevice")]
        public HttpResponseMessage GetCreditDevice(string user,int creditId)
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);


                if (!headers.Contains("User-Agent") && !headers.Contains("X-User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden);

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.TryGetValues("X-User-Agent", out var xua) ? xua.FirstOrDefault()
                    : headers.TryGetValues("User-Agent", out var ua)
                        ? ua.FirstOrDefault()
                        : null;

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _ConfigApisRepository.GetSingle(a => a.Code == "APCITYCELL" &&
                                                                   a.PrivateKey == Token &&
                                                                   a.PublicKey == UserAgent &&
                                                                   a.Active);
                if (APiData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
                }


                CreCliente creCliente = _CreClienteRepository.GetSingle(x => x.Telefono == user);
                CreditDeviceVM creditDeviceVM = new CreditDeviceVM();

                if (creCliente==null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Format("{0} {1}",Resource.Client,Resource.NotFound));
                }

                CreCredito creCredito = creCliente.Creditos.FirstOrDefault(x => x.Activo && x.ClienteId_FK == creCliente.Id && x.CompanyId_FK == creCliente.CompanyId_FK && x.Id == creditId);

                if (creCredito == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Format("{0} {1}", Resource.Credit, Resource.NotFound));
                }

                CreDispositivo creDispositivo = creCredito.Dispositivos.Where(x=>x.CreditoId_FK == creCredito.Id).OrderByDescending(x => x.Created_Date).FirstOrDefault();

                if (creDispositivo == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Format("Dispositivo: {0}", Resource.NotFound));
                }

                creditDeviceVM.device_brand = creDispositivo.CelMarca;
                creditDeviceVM.device_model = creDispositivo.CelModelo;

                return Request.CreateResponse(HttpStatusCode.OK, creditDeviceVM);
            }
            catch (Exception)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        /// <summary>
        /// Realiza registro del tipo de accion realizada en la App.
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
        [HttpPost]
        [Route("AddLog")]
        public HttpResponseMessage AddLog(AppLogApiParamsVM appLogApiParamsVM)
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);


                if (!headers.Contains("User-Agent") && !headers.Contains("X-User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden);

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.TryGetValues("X-User-Agent", out var xua) ? xua.FirstOrDefault()
                    : headers.TryGetValues("User-Agent", out var ua)
                        ? ua.FirstOrDefault()
                        : null;

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _ConfigApisRepository.GetSingle(a => a.Code == "APCITYCELL" &&
                                                                   a.PrivateKey == Token &&
                                                                   a.PublicKey == UserAgent &&
                                                                   a.Active);
                if (APiData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
                }

                if (!Enum.IsDefined(typeof(AppLogTipo), appLogApiParamsVM.Access_Type))
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Format("{0} {1}", Resource.Type, Resource.NotFound));
                }

                //CreCliente creCliente = _CreClienteRepository.GetSingle(x => x.Telefono == appLogApiParamsVM.Phone);

                //if (creCliente == null)
                //{
                //    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, string.Format("{0} {1}", Resource.Client, Resource.NotFound));
                //}

                AddLogApp(appLogApiParamsVM);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception)
            {

                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }



        /// <summary>
        /// Crea una orden de pago con tarjeta para un credito especifico utilizando un token de tarjeta.  
        /// </summary>
        /// <param name="TokenId"></param>
        /// <param name="CreditoId"></param>
        /// <param name="Monto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateOrderPaymentCardToken")]
        public async Task<HttpResponseMessage> CreateOrderPaymentCardToken(string User,string TokenId, int CreditId, decimal Amount)
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);


                if (!headers.Contains("User-Agent") && !headers.Contains("X-User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden);

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.TryGetValues("X-User-Agent", out var xua) ? xua.FirstOrDefault()
                    : headers.TryGetValues("User-Agent", out var ua)
                        ? ua.FirstOrDefault()
                        : null;

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _ConfigApisRepository.GetSingle(a => a.Code == "APCITYCELL" &&
                                                                   a.PrivateKey == Token &&
                                                                   a.PublicKey == UserAgent &&
                                                                   a.Active);
                if (APiData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
                }
                var credit = _CreCreditoRepository.GetSingle(e => e.Activo && e.Id == CreditId && e.Cliente.Telefono == User);

                if (credit == null)
                    return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);

                var response = _ConektaTarjetaService.CreateOrderPayment(TokenId, CreditId, Amount, 1);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }

        [HttpGet]
        [Route("GetPublicKeyCK")]
        public async Task<HttpResponseMessage> GetPublicKeyCK(string User)
        {
            try
            {
                var _Request = Request;
                var headers = _Request.Headers;

                if (!headers.Contains("X-Origin"))
                    return Request.CreateResponse(HttpStatusCode.Unauthorized);


                if (!headers.Contains("User-Agent") && !headers.Contains("X-User-Agent"))
                    return Request.CreateResponse(HttpStatusCode.Forbidden);

                string Token = "", UserAgent = "";
                Token = headers.GetValues("X-Origin").FirstOrDefault();
                UserAgent = headers.TryGetValues("X-User-Agent", out var xua) ? xua.FirstOrDefault()
                    : headers.TryGetValues("User-Agent", out var ua)
                        ? ua.FirstOrDefault()
                        : null;

                Token = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(Token));


                var APiData = _ConfigApisRepository.GetSingle(a => a.Code == "APCITYCELL" &&
                                                                   a.PrivateKey == Token &&
                                                                   a.PublicKey == UserAgent &&
                                                                   a.Active);
                if (APiData == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.Error);
                }
                var credit = _CreCreditoRepository.GetSingle(e => e.Activo && e.Cliente.Telefono == User);

                if (credit == null)
                    return Request.CreateErrorResponse(statusCode: HttpStatusCode.NotFound, Resource.NotFound);

                var response = _ConektaTarjetaService.GetPublicKey();
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, Resource.AnUnexpectedError);
            }
        }
        #endregion

        #region Privates

        private List<ParameterVM> GetAppPatameters()
        {
            List<ParameterVM> parameterVMs = new List<ParameterVM>();

            try
            {
                List<CreParametros> lstCreParametros = _CreParametrosRepository.FindBy(x => x.Categoria == "AppCityCell").AsNoTracking().ToList();
                if (lstCreParametros.Count <= 0)
                {
                    return parameterVMs;
                }

                foreach (var item in lstCreParametros)
                {
                    parameterVMs.Add(new ParameterVM(item));
                }
            }
            catch (Exception ex) {}
            return parameterVMs;
        }

        private List<CreAppMsgToSend> GetMessages(string telefono)
        {
            List<CreAppMsgToSend> popUpMessagesVMs = new List<CreAppMsgToSend>();

            try
            {
                popUpMessagesVMs = _CreAppMsgToSendRepository.All.AsNoTracking().Where(x => x.Telefono == telefono && x.Estatus == AppMsgToSendEstatus.Pendiente).ToList();
            }
            catch (Exception) { }

            return popUpMessagesVMs;
        }

        private List<PopUpMessagesVM> GetPopUpMessages(List<CreAppMsgToSend> lstMessages)
        {
            List<PopUpMessagesVM> lstPopUpMessagesVMs = new List<PopUpMessagesVM>();
            if (lstMessages == null || lstMessages.Count <= 0)
            {
                return lstPopUpMessagesVMs;
            }

            lstPopUpMessagesVMs = lstMessages.Select(x => new PopUpMessagesVM()
            {
                message_id = x.Id,
                message_body = x.MensajeDetalle,
                message_header = x.MensajeHeader,
                message_image_path = x.ImgPath
            }).ToList();

            return lstPopUpMessagesVMs;
        }

        private void UpdatePopUpMessages(List<PopUpMessagesVM> popUpMessagesVMs)
        {
            try
            {
                if (popUpMessagesVMs == null || popUpMessagesVMs.Count == 0)
                {
                    return;
                }

                List<int> appMsgIds = popUpMessagesVMs.Select(x => x.message_id).ToList();

                var listPopMsg = _CreAppMsgToSendRepository.GetAll().Where(x => appMsgIds.Contains(x.Id)).ToList();

                foreach (var message in listPopMsg)
                {
                    message.Estatus = AppMsgToSendEstatus.Enviado;
                    message.FechaEntrega = DateTime.Now;
                }

                _unitOfWork.Commit();
            }
            catch (Exception ex) {}
        }

        private string ReplacePlaceHolders(string message, int creditId, string customerName, decimal monto, string clabe, string referenciaPago)
        {
            string creditFormmated = string.Empty,
                   amountFormmated = string.Empty;

            if (string.IsNullOrWhiteSpace(message))
            {
                return message;
            }

            if (creditId >= 0) 
            {
                creditFormmated = creditId.ToString("D8");
                message = message.Replace(PlaceholderNumeroCredito, creditFormmated); 
            }
            if (!string.IsNullOrEmpty(customerName)) 
            {
                message = message.Replace(PlaceholderNombre, customerName);
            }
            if (monto >= 0)
            {
                amountFormmated = monto.ToString("c2");
                message = message.Replace(PlaceholderCantidad, amountFormmated);
            }
            if (!string.IsNullOrEmpty(clabe))
            {
                message = message.Replace(PlaceholderClabe, clabe);
            }
            if (!string.IsNullOrEmpty(referenciaPago))
            {
                message = message.Replace(PlaceholderReferencia, referenciaPago);
            }

            return message;
        }

        private async Task<PaymentCodeVM> GenerateConektaReference(int creditId, decimal amount)
        {
            PaymentCodeVM paymentCodeVM = new PaymentCodeVM();
            try
            {
                string referenceNumber = string.Empty,
                       expireAt = string.Empty;
                var response = _ConektaService.CreateOrderPaymentNuevo(creditId, amount, 1);
                if (!response.IsSuccessStatusCode)
                {
                    return paymentCodeVM;
                }
                var responseData = await response.Content.ReadAsAsync<List<string>>();
                referenceNumber = responseData[0];
                expireAt = responseData[1];

                paymentCodeVM.payment_code = referenceNumber;
                paymentCodeVM.due_date = expireAt;
                paymentCodeVM.amount_code = amount;

            }
            catch (Exception ex) { }

            return paymentCodeVM;
        }

        private PaymentCodeVM GenerateOxxoPayReference(int creditId, decimal amount, int userId = 1)
        {
            PaymentCodeVM paymentCodeVM = new PaymentCodeVM();
            try
            {

                string referenceNumber = string.Empty,
                       expireAt = string.Empty;

                var response = _OXXOPayService.GetReferenceOXXO(creditId, userId);
                if (!response.Success)
                {
                    return paymentCodeVM;
                }

                var responseData = response.Value;

                paymentCodeVM.due_date = Convert.ToDateTime(responseData.FechaVencim).ToString();
                paymentCodeVM.payment_code = responseData.Referencia;
                paymentCodeVM.amount_code = amount;

            }
            catch (Exception ex) { }

            return paymentCodeVM;
        }

        private List<OffersVM> GetActiveOffers(int companyId)
        {
            List<OffersVM> offersVMs = new List<OffersVM>();
            try
            {
                string advertisingPath = _CreParametrosRepository.GetSingle(a => a.Categoria == "RutaArchivos" && a.Nombre == "RutaArchivosPublicidad").Valor.Replace("[CompanyId]", companyId.ToString()).Replace("~", "").TrimStart('/');
                string ERPWebUrl = ConfigurationManager.AppSettings["Credit_EC_PDF_URL"] + advertisingPath + "/";
                offersVMs = _CrePublicidadRepository.All.Where(e => e.Canal == CanalPublicidad.App && e.Activo).Select(e => new OffersVM { path = ERPWebUrl + e.FotoPath }).ToList();
            }
            catch (Exception ex) { }
            return offersVMs;
        }

        private async Task<bool> FolderComprobante(HttpContent Archivo,string categoria, string nombre,string nombreArchivo)
        {
            bool result = true;
            try
            {
                string Folder = _CreParametrosRepository.GetSingle(a => a.Categoria == categoria && a.Nombre == nombre).Valor;
                Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
                Folder = Folder.Replace("[CustomerId]", CurrentUserId.ToString());
                Folder = Folder.Replace("~", "");

                Directory.CreateDirectory(ConfigurationManager.AppSettings["ERP_WEB_DIC"] + Folder);
                string FilePath = Folder + "/" + nombreArchivo;
                string fullPath = ConfigurationManager.AppSettings["ERP_WEB_DIC"] + FilePath;

                using (var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
                {
                    await Archivo.CopyToAsync(fileStream);
                }

            }
            catch { result = false; throw; }
            return result;
        }

        private List<CrePreguntasFrecuentes> GetActiveFaqs()
        {
            List<CrePreguntasFrecuentes> listCrePreguntasFrecuentes = new List<CrePreguntasFrecuentes>();
            try
            {
                listCrePreguntasFrecuentes = _CrePreguntasFrecuentesRepository.All.AsNoTracking().Where(x => x.Activo).OrderBy(x=>x.Id).ToList();
            }
            catch (Exception) { }
            return listCrePreguntasFrecuentes;
        }

        private void AddLogApp(AppLogApiParamsVM appLogApiParamsVM)
        {
            CreAppLog creAppLog = new CreAppLog();

            creAppLog.AddAppLog(appLogApiParamsVM.Access_Type, appLogApiParamsVM.Phone,1,true, appLogApiParamsVM.Credit_Id);

            _CreAppLogRepository.Add(creAppLog);
            _unitOfWork.Commit();
        }


        private string ValorParametro(string NombreParametro, string CategoriaParametro)
        {
            string result = string.Empty;
            try
            {
                var CreParametro = _CreParametrosRepository.GetSingle(a => a.Nombre == NombreParametro && a.Categoria == CategoriaParametro);
                if (CreParametro != null)
                {
                    result = CreParametro.Valor;
                }
            }
            catch { throw; }
            return result;

        }

        private int ValorParametroGeneral(string NombreParametro, string CategoriaParametro)
        {
            int result = 0;
            try
            {
                string valor = ValorParametro(NombreParametro, CategoriaParametro);
                if (!string.IsNullOrEmpty(valor))
                {
                    result = Convert.ToInt32(valor);
                }
            }
            catch { throw; }
            return result;
        }

        private int MesesVigencia(TipoComprobante Tipo)
        {
            switch (Tipo)
            {
                case TipoComprobante.INE:
                    return ValorParametroGeneral("ParametrosGenerales", "MesesVigenciaINE");
                default:
                    return ValorParametroGeneral("ParametrosGenerales", "MesesVigenciaComprobanteDomicilio");
            }
        }

        private async Task ArchivosCliente(HttpContent Archivo, TipoComprobante tipoComprobante, int ClienteId)
        {
            if (Archivo is null) return;

            var nombreArchivo = Archivo.Headers.ContentDisposition.FileName.Trim('"');
            if (nombreArchivo.Length > 0)
            {
                try
                {
                    string tipo = (tipoComprobante == TipoComprobante.INE) ? "Identificacion" : "Direccion";
                    if (await FolderComprobante(Archivo, "RutaArchivos", "RutaArchivosCliente" + tipo, nombreArchivo))
                    {
                        CreComprobantes Comprobante = new CreComprobantes();
                        Comprobante.Activo = true;
                        Comprobante.ClienteId_FK = ClienteId;
                        Comprobante.ImagePath = nombreArchivo;
                        Comprobante.Tipo = tipoComprobante;
                        Comprobante.Vigencia = DateTime.Now.AddMonths(MesesVigencia(Comprobante.Tipo));
                        Comprobante.Created_User = CurrentUserId;
                        Comprobante.Created_Date = DateTime.Now;
                        _ComprobanteRepository.Add(Comprobante);
                    }

                }
                catch { throw; }
            }
        }

        #endregion


    }
}
