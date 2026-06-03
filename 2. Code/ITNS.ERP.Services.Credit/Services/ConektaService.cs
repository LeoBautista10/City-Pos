using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Helpers.Conekta;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web.Http;
using ZXing;
using static ITNS.ERP.Services.Credit.Services.ConektaService;


namespace ITNS.ERP.Services.Credit.Services
{
    public interface IConektaService
    {
        // Obtiene la orden de pago de un crédito mediante un monto especifico. Si el crédito no tiene una orden de pago o si esta ha expirado,
        // se generará una nueva orden.
        HttpResponseMessage CreateOrderPaymentNuevo(int CreditoId, decimal Monto, int? UserId);

        // Obtiene la orden de pago de un crédito mediante un monto especifico. Si el crédito no tiene una orden de pago o si esta ha expirado,
        // se generará una nueva orden.
        HttpResponseMessage CreateOrderPaymentNuevo(ERPContext _context, int CreditoId, decimal Monto, int? UserId);

        // Obtiene la orden de pago de un crédito. Si el crédito no tiene una orden de pago o si esta ha expirado,
        // se generará una nueva orden.
        HttpResponseMessage CreateOrderPaymentNuevo(int CreditoId, int? UserId);

        //Genera un codigo de barras en formato Base64 a partir de una referencia.
        string GenerarCodigoBarras(string referencia);

        // Obtine link de pago de un credito a traves del sistema de Conekta.
        object CreatePaymentLink(int CreditoId, decimal Monto, int? UserId);

        // Enviar Link de pago por email a travez del sistema de Conekta
        bool SendPaymentLinkByEmail(string Email, string PaymentLinkId, int? UserId);

        // Obtiene la Clabe SPEI para crédito,la cual tiene tiempo de validez determinado.
        object CreateClabeSPEI(int CreditoId, decimal Monto, int? UserId);

        // Obtienes un token de unico uso.
        object CreateTokenConekta(int CreditoId, int? UserId);

        // Crea un plan de suscripción en conekta.
        bool CreatePlan(string NombrePlan, decimal MontoPlan, ConektaPlanType TipoPlan, int? UserId);

        // Suscribe un credito a un plan especifico en conekta.
        bool SubscribeToaPlan(int CreditoId, string TokenId, string PlanId, int? UserId);

        // Crea un cliente en Conekta y devuelve el id unico del cliente creado.
        string CreateClient(int ClienteId, int? UserId);

        // Crea un cliente tokenizado en Conekta y devuelve el id unico del cliente creado.
        string CreateClientTokenizer(int ClienteId, string TokenId, int? UserId);

        // Crea una orden de pago con tarjeta de credito o debito para un cliente que ha sido previamente tokenizado.
        object CreateOrderPaymentCard(int ClienteId, decimal Monto, string CustomerId, int? UserId);

        // Obtiene una lista de las últimas transacciones en Conekta.
        object GetListTransactions(string Reference, int? UserId);

        // Obtiene una lista de ordenes según un límite definido.
        object GetListOrders(int Limit, int? UserId);

        // Obtiene detalles de una orden específica por su OrderId.
        object GetOrdersByOrderId(string OrderId, int? UserId);
    }
    public class ConektaService : ApiController, IConektaService
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_ConektaConfig> _CreConektaConfigRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<Cre_ConektaLog> _CreConektaLogRepository;
        private readonly IEntityBaseRepository<Cre_ConektaTransacciones> _CreConektaTransaccionesRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreOrdenDePago> _CreOrdenDePagoRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;



        protected readonly IUnitOfWork _UnitOfWork;
        private static string Vacio = "NULL";
        #endregion

        #region Constructor
        public ConektaService(
              IEntityBaseRepository<Cre_ConektaConfig> CreConektaConfigRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Cre_ConektaLog> CreConektaLogRepository
            , IEntityBaseRepository<Cre_ConektaTransacciones> CreConektaTransaccionesRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreOrdenDePago> CreOrdenDePagoRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IUnitOfWork unitOfWork)
        {
            _CreConektaConfigRepository = CreConektaConfigRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreConektaLogRepository = CreConektaLogRepository;
            _CreConektaTransaccionesRepository = CreConektaTransaccionesRepository;
            _CreClienteRepository = CreClienteRepository;
            _CreOrdenDePagoRepository = CreOrdenDePagoRepository;
            _CreParametrosRepository = CreParametrosRepository;

            _UnitOfWork = unitOfWork;

            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        public ConektaService()
        {
            Request = new HttpRequestMessage();
            Configuration = new HttpConfiguration();
        }
        #endregion

        #region Actions
        public HttpResponseMessage CreateOrderPaymentNuevo(int CreditoId, decimal Monto, int? UserId)
        {
            decimal MontoCeiling = Math.Ceiling(Monto);
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            OrderPaymentVM ProcessingOrdenPayment = null;

            List<string> ListOrden = null;
            ValidateOrder Validate = ValidateOrder.NULL;

            string requestOrdenPayment = $"{nameof(CreditoId)}:{CreditoId}" +
                $"{nameof(Monto)}:{MontoCeiling}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseOrderPayment = null;
            string NumReference = null;
            string EstatusOrder = null;
            DateTime? ExpireAt = null;
            try
            {

                var ApiTokenPROD = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBaseDigitalFemsa = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseDigitalFemsa").Valor;
                var ApiUrlOrder = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlOrder").Valor;

                Validate = ValidateOrderPayment(CreditoId, MontoCeiling);
                if (Validate == ValidateOrder.Activa)
                    return Request.CreateResponse(HttpStatusCode.OK, GetOrderExisting(CreditoId, requestOrdenPayment, UserId));

                if (Validate == ValidateOrder.Expirada)
                    UpdateToExpiredOrder(CreditoId, UserId.Value);

                ProcessingOrdenPayment = ProcessingOrderPaymentMonto(CreditoId, MontoCeiling);
                Conekta conekta = new Conekta(ApiTokenPROD, ApiBaseDigitalFemsa, ApiUrlOrder);
                var ResultOrderPayment = conekta.CreateOrderPayment(ProcessingOrdenPayment);
                ResponseOrderPayment = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                    throw new Exception($"{Resource.Error} {Resource.Query} {Resource.Conekta}");

                ResponseOrderPaymentVM responseData = JsonConvert.DeserializeObject<ResponseOrderPaymentVM>(ResponseOrderPayment);

                NumReference = responseData.Charges.Data.FirstOrDefault().payment_method.Reference;
                ExpireAt = UnixTimeStampToDateTime(responseData.Charges.Data.FirstOrDefault().payment_method.expires_at);
                EstatusOrder = responseData.Payment_Status;
                ListOrden = new List<string>();

                ListOrden.Add(NumReference);
                ListOrden.Add(ExpireAt.ToString());
                ListOrden.Add(MontoCeiling.ToString());

                CreOrdenDePago OrdenPago = new CreOrdenDePago();

                OrdenPago.AddOrdenDePago(responseData, CreditoId, UserId.Value, true);

                ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), NumReference ?? Vacio,
                    ExpireAt.ToString() ?? Vacio, EstatusOrder ?? Vacio, true
                    , Cre_TransaccionesConekta.SolicitudCodigoPagoEfectivo, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestOrdenPayment}" +
                    $"ValidateOrder:{Validate}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingOrdenPayment)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseOrderPayment ?? Vacio}", UserId.Value);
                try
                {
                    _CreOrdenDePagoRepository.Add(OrdenPago);
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return Request.CreateResponse(HttpStatusCode.OK, ListOrden);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestOrdenPayment != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), NumReference ?? Vacio,
                            ExpireAt.ToString() ?? Vacio, EstatusOrder ?? Vacio, false
                            , Cre_TransaccionesConekta.SolicitudCodigoPagoEfectivo, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestOrdenPayment}" +
                            $"ValidateOrder:{Validate}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingOrdenPayment) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseOrderPayment ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();

                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }
        }

        public HttpResponseMessage CreateOrderPaymentNuevo(ERPContext _context, int CreditoId, decimal Monto, int? UserId)
        {
            decimal MontoCeiling = Math.Ceiling(Monto);
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            OrderPaymentVM ProcessingOrdenPayment = null;

            List<string> ListOrden = null;
            ValidateOrder Validate = ValidateOrder.NULL;

            string requestOrdenPayment = $"{nameof(CreditoId)}:{CreditoId}" +
                $"{nameof(Monto)}:{MontoCeiling}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseOrderPayment = null;
            string NumReference = null;
            string EstatusOrder = null;
            DateTime? ExpireAt = null;
            try
            {
                var ApiTokenPROD = EncryptionService.Decrypt(_context.CreConektaConfig.FirstOrDefault(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBaseDigitalFemsa = _context.CreConektaConfig.FirstOrDefault(x => x.Nombre == "ApiBaseDigitalFemsa").Valor;
                var ApiUrlOrder = _context.CreConektaConfig.FirstOrDefault(x => x.Nombre == "ApiUrlOrder").Valor;

                Validate = ValidateOrderPayment(_context, CreditoId, MontoCeiling);
                if (Validate == ValidateOrder.Activa)
                    return Request.CreateResponse(HttpStatusCode.OK, GetOrderExisting(_context, CreditoId, requestOrdenPayment, UserId));

                if (Validate == ValidateOrder.Expirada)
                    UpdateToExpiredOrder(_context, CreditoId, UserId.Value);

                ProcessingOrdenPayment = ProcessingOrderPaymentMonto(_context, CreditoId, MontoCeiling);
                Conekta conekta = new Conekta(ApiTokenPROD, ApiBaseDigitalFemsa, ApiUrlOrder);
                var ResultOrderPayment = conekta.CreateOrderPayment(ProcessingOrdenPayment);
                ResponseOrderPayment = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                    throw new Exception("Error Consulta Conekta");

                ResponseOrderPaymentVM responseData = JsonConvert.DeserializeObject<ResponseOrderPaymentVM>(ResponseOrderPayment);

                NumReference = responseData.Charges.Data.FirstOrDefault().payment_method.Reference;
                ExpireAt = UnixTimeStampToDateTime(responseData.Charges.Data.FirstOrDefault().payment_method.expires_at);
                EstatusOrder = responseData.Payment_Status;
                ListOrden = new List<string>();

                ListOrden.Add(NumReference);
                ListOrden.Add(ExpireAt.ToString());
                ListOrden.Add(MontoCeiling.ToString());

                CreOrdenDePago OrdenPago = new CreOrdenDePago();

                OrdenPago.AddOrdenDePago(responseData, CreditoId, UserId.Value, true);

                ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), NumReference ?? Vacio,
                    ExpireAt.ToString() ?? Vacio, EstatusOrder ?? Vacio, true
                    , Cre_TransaccionesConekta.SolicitudCodigoPagoEfectivo, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestOrdenPayment}" +
                    $"ValidateOrder:{Validate}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingOrdenPayment)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseOrderPayment ?? Vacio}", UserId.Value);
                try
                {
                    _context.CreOrdenDePago.Add(OrdenPago);
                    _context.CreConektaTransacciones.Add(ConektaTransacciones);
                    _context.CreConektaLog.Add(ConektaLogRequest);
                    _context.CreConektaLog.Add(ConektaLogResponse);
                    _context.SaveChanges();
                    return Request.CreateResponse(HttpStatusCode.OK, ListOrden);
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestOrdenPayment != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), NumReference ?? Vacio,
                            ExpireAt.ToString() ?? Vacio, EstatusOrder ?? Vacio, false
                            , Cre_TransaccionesConekta.SolicitudCodigoPagoEfectivo, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestOrdenPayment}" +
                            $"ValidateOrder:{Validate}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingOrdenPayment) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseOrderPayment ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _context.CreConektaTransacciones.Add(ConektaTransacciones);
                        _context.CreConektaLog.Add(ConektaLogRequest);
                        _context.CreConektaLog.Add(ConektaLogResponse);
                        _context.SaveChanges();

                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }
        }


        public HttpResponseMessage CreateOrderPaymentNuevo(int CreditoId, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            OrderPaymentVM ProcessingOrdenPayment = null;

            List<string> ListOrden = null;
            ValidateOrder Validate = ValidateOrder.NULL;

            string requestOrdenPayment = $"{nameof(CreditoId)}:{CreditoId}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseOrderPayment = null;
            string NumReference = null;
            string EstatusOrder = null;
            DateTime? ExpireAt = null;
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    var ApiTokenPROD = EncryptionService.Decrypt(_context.CreConektaConfig.FirstOrDefault(x => x.Nombre == "ApiTokenPROD").Valor);
                    var ApiBaseDigitalFemsa = _context.CreConektaConfig.FirstOrDefault(x => x.Nombre == "ApiBaseDigitalFemsa").Valor;
                    var ApiUrlOrder = _context.CreConektaConfig.FirstOrDefault(x => x.Nombre == "ApiUrlOrder").Valor;

                    Validate = ValidateOrderPayment(_context, CreditoId, 15);
                    if (Validate == ValidateOrder.Activa)
                        return Request.CreateResponse(HttpStatusCode.OK, GetOrderExisting(_context, CreditoId, requestOrdenPayment, UserId));

                    if (Validate == ValidateOrder.Expirada)
                        UpdateToExpiredOrder(_context, CreditoId, UserId.Value);

                    ProcessingOrdenPayment = ProcessingOrderPayment(_context, CreditoId);
                    if (ProcessingOrdenPayment == null)
                        return Request.CreateResponse(HttpStatusCode.OK, "Amortizaciones Pagadas");

                    Conekta conekta = new Conekta(ApiTokenPROD, ApiBaseDigitalFemsa, ApiUrlOrder);
                    var ResultOrderPayment = conekta.CreateOrderPayment(ProcessingOrdenPayment);
                    ResponseOrderPayment = ResultOrderPayment.Content;

                    if (!ResultOrderPayment.Estatus)
                        throw new Exception("Error Consulta Conekta");

                    ResponseOrderPaymentVM responseData = JsonConvert.DeserializeObject<ResponseOrderPaymentVM>(ResponseOrderPayment);

                    NumReference = responseData.Charges.Data.FirstOrDefault().payment_method.Reference;
                    ExpireAt = UnixTimeStampToDateTime(responseData.Charges.Data.FirstOrDefault().payment_method.expires_at);
                    EstatusOrder = responseData.Payment_Status;
                    decimal Monto = responseData.Amount / 100;
                    ListOrden = new List<string>();

                    ListOrden.Add(NumReference);
                    ListOrden.Add(ExpireAt.ToString());
                    ListOrden.Add(Monto.ToString("C"));

                    CreOrdenDePago OrdenPago = new CreOrdenDePago();

                    OrdenPago.AddOrdenDePago(responseData, CreditoId, UserId.Value, true);

                    ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), NumReference ?? Vacio,
                        ExpireAt.ToString() ?? Vacio, EstatusOrder ?? Vacio, true
                        , Cre_TransaccionesConekta.SolicitudCodigoPagoEfectivo, UserId.Value);

                    ConektaLogRequest.AddConektaLog($"Request:{requestOrdenPayment}" +
                        $"ValidateOrder:{Validate}" +
                        $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingOrdenPayment)}", UserId.Value);

                    ConektaLogResponse.AddConektaLog($"Response:{ResponseOrderPayment ?? Vacio}", UserId.Value);
                    try
                    {
                        _context.CreOrdenDePago.Add(OrdenPago);
                        _context.CreConektaTransacciones.Add(ConektaTransacciones);
                        _context.CreConektaLog.Add(ConektaLogRequest);
                        _context.CreConektaLog.Add(ConektaLogResponse);
                        _context.SaveChanges();
                        return Request.CreateResponse(HttpStatusCode.OK, ListOrden);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                try
                {
                    if (requestOrdenPayment != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), NumReference ?? Vacio,
                            ExpireAt.ToString() ?? Vacio, EstatusOrder ?? Vacio, false
                            , Cre_TransaccionesConekta.SolicitudCodigoPagoEfectivo, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestOrdenPayment}" +
                            $"ValidateOrder:{Validate}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingOrdenPayment) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseOrderPayment ?? Vacio},Error:{ex.Message}", UserId.Value);

                        using (ERPContext _context = new ERPContext())
                        {
                            _context.CreConektaTransacciones.Add(ConektaTransacciones);
                            _context.CreConektaLog.Add(ConektaLogRequest);
                            _context.CreConektaLog.Add(ConektaLogResponse);
                            _context.SaveChanges();
                        }
                    }
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
                catch (Exception)
                {

                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.AnUnexpectedError}: {ex.Message}");
                }
            }
        }

        public string GenerarCodigoBarras(string referencia)
        {
            var writer = new BarcodeWriter
            {
                Format = BarcodeFormat.CODE_128,
                Options = new ZXing.Common.EncodingOptions
                {
                    Width = 300,
                    Height = 100
                }
            };

            // Generar el código de barras como imagen
            using (Bitmap bitmap = writer.Write(referencia))
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    bitmap.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Png);
                    var imageBytes = memoryStream.ToArray();

                    return Convert.ToBase64String(imageBytes);
                }
            }
        }

        public object CreatePaymentLink(int CreditoId, decimal Monto, int? UserId)
        {
            decimal MontoCeiling = Math.Ceiling(Monto);
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            ConektaCreatePaymentLinkVM ProcessingPaymentLinkVM = null;
            string requestPaymentLink = $"{nameof(CreditoId)}:{CreditoId}" +
            $",{nameof(Monto)}:{Monto}" +
            $",{nameof(UserId)}:{UserId}";

            string ResponsePaymentLink = null;
            string PaymentLinkId = null;
            string PaymentLinkUrl = null;

            try
            {

                var ApiBaseConekta = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenSandBoxConekta = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenSandBoxConekta").Valor);
                var ApiUrlLinkOrder = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlLinkOrder").Valor;

                ProcessingPaymentLinkVM = ProcessingPaymentLink(CreditoId, MontoCeiling);
                Conekta conekta = new Conekta(ApiTokenSandBoxConekta, ApiBaseConekta, ApiUrlLinkOrder);

                var ResultPaymentLink = conekta.CreatePaymentLink(ProcessingPaymentLinkVM);
                ResponsePaymentLink = ResultPaymentLink.Content;

                if (!ResultPaymentLink.Estatus)
                    throw new Exception("Error Consulta Conekta");

                ResponsePaymentLinkVM responseData = JsonConvert.DeserializeObject<ResponsePaymentLinkVM>(ResponsePaymentLink);
                PaymentLinkId = responseData.Id;
                PaymentLinkUrl = responseData.Url;

                ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), MontoCeiling.ToString() ?? Vacio,
                   PaymentLinkId ?? Vacio, PaymentLinkUrl ?? Vacio, true
                    , Cre_TransaccionesConekta.SolicitudLinkPago, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestPaymentLink}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingPaymentLinkVM)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponsePaymentLink ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return responseData;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestPaymentLink != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), MontoCeiling.ToString() ?? Vacio,
                            PaymentLinkId ?? Vacio, PaymentLinkUrl ?? Vacio, false
                            , Cre_TransaccionesConekta.SolicitudLinkPago, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestPaymentLink}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingPaymentLinkVM) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponsePaymentLink ?? Vacio},Error:{ex.Message}", UserId.Value);


                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();

                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }
            }
        }

        public bool SendPaymentLinkByEmail(string Email, string PaymentLinkId, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            ConektaSendPaymentLinkByEmailVM ProcessingPaymentLinkVM = null;

            string requestSendPaymentLinkByEmail = $"{nameof(Email)}:{Email}" +
            $",{nameof(PaymentLinkId)}:{PaymentLinkId}" +
            $",{nameof(UserId)}:{UserId}";

            string ResponseSendPaymentLinkByEmail = null;


            try
            {

                var ApiBaseDigitalFemsa = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseDigitalFemsa").Valor;
                var ApiTokenSandBoxDigitalFemsa = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenSandBoxDigitalFemsa").Valor);


                ProcessingPaymentLinkVM = ProcessingSenPaymentLinkByEmail(Email, PaymentLinkId);
                Conekta conekta = new Conekta(ApiTokenSandBoxDigitalFemsa, ApiBaseDigitalFemsa, GetUrlSendPaymentLink(PaymentLinkId, SendPaymentLink.email));

                var ResultPaymentLink = conekta.SendPaymentLinkByEmail(ProcessingPaymentLinkVM);
                ResponseSendPaymentLinkByEmail = ResultPaymentLink.Content;

                if (!ResultPaymentLink.Estatus)
                    throw new Exception("Error Consulta Conekta");

                ConektaTransacciones.AddConektaTransacciones(Email, PaymentLinkId ?? Vacio,
                   null, null, true
                   , Cre_TransaccionesConekta.EnviarLinkPagoEmail, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestSendPaymentLinkByEmail}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingPaymentLinkVM)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseSendPaymentLinkByEmail ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {

                try
                {
                    if (requestSendPaymentLinkByEmail != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(Email, PaymentLinkId ?? Vacio,
                            null, null, false
                            , Cre_TransaccionesConekta.EnviarLinkPagoEmail, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestSendPaymentLinkByEmail}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingPaymentLinkVM) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseSendPaymentLinkByEmail ?? Vacio},Error:{ex.Message}", UserId.Value);


                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();

                    }
                    return false;
                }
                catch (Exception)
                {

                    return false;
                }
            }
        }

        public object CreateClabeSPEI(int CreditoId, decimal Monto, int? UserId)
        {
            decimal MontoCeiling = Math.Ceiling(Monto);

            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            OrderPaymentVM ProcessingOrdenPayment = null;


            string requestClabeSPEI = $"{nameof(CreditoId)}:{CreditoId}" +
                $",{nameof(Monto)}:{MontoCeiling}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseClabeSPEI = null;

            string OrderId = null;
            DateTime? ExpireAt = null;
            string Clabe = null;

            try
            {
                var ApiUrlOrder = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlOrder").Valor;
                var ApiBaseConekta = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenSandBoxConekta = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenSandBoxConekta").Valor);

                ProcessingOrdenPayment = ProcessingClabeSPEI(CreditoId, MontoCeiling);


                Conekta conekta = new Conekta(ApiTokenSandBoxConekta, ApiBaseConekta, ApiUrlOrder);
                var ResultOrderPayment = conekta.CreateClabeSPEI(ProcessingOrdenPayment);
                ResponseClabeSPEI = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                    throw new Exception("Error Consulta Conekta");

                ConektaResponseClabeSPEIVM responseData = JsonConvert.DeserializeObject<ConektaResponseClabeSPEIVM>(ResponseClabeSPEI);
                Clabe = responseData.charges.data.FirstOrDefault().payment_method.clabe;
                OrderId = responseData.charges.data.FirstOrDefault().order_id;
                ExpireAt = UnixTimeStampToDateTime(responseData.charges.data.FirstOrDefault().payment_method.expires_at);
                string Banco = responseData.charges.data.FirstOrDefault().payment_method.bank;

                ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), Clabe ?? Vacio,
                    ExpireAt.ToString() ?? Vacio, OrderId ?? Vacio, true
                    , Cre_TransaccionesConekta.SolicitarClabeSPEI, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestClabeSPEI}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingOrdenPayment)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseClabeSPEI ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return new { Clabe, OrderId, ExpireAt, Banco, Monto = MontoCeiling };
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestClabeSPEI != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), Clabe ?? Vacio,
                            ExpireAt.ToString() ?? Vacio, OrderId ?? Vacio, false
                            , Cre_TransaccionesConekta.SolicitudCodigoPagoEfectivo, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestClabeSPEI}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingOrdenPayment) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseClabeSPEI ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }
            }
        }

        public object CreateTokenConekta(int CreditoId, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            ConektaGetTokenVM ProcessingGetTokenVM = null;


            string requestClabeSPEI = $"{nameof(CreditoId)}:{CreditoId}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseClabeSPEI = null;

            string TokenId = null;
            DateTime? ExpireAt = null;
            string Name = null;

            try
            {

                var ApiBaseConekta = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenSandBoxConekta = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenSandBoxConekta").Valor);
                var ApiUrlToken = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlToken").Valor;

                ProcessingGetTokenVM = ProcessingGetToken(CreditoId);


                Conekta conekta = new Conekta(ApiTokenSandBoxConekta, ApiBaseConekta, ApiUrlToken);
                var ResultOrderPayment = conekta.GetToken(ProcessingGetTokenVM);
                ResponseClabeSPEI = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                    throw new Exception("Error Consulta Conekta");

                ConektaResponseGetTokenVM responseData = JsonConvert.DeserializeObject<ConektaResponseGetTokenVM>(ResponseClabeSPEI);
                TokenId = responseData.id;
                ExpireAt = UnixTimeStampToDateTime(responseData.checkout.expires_at);
                Name = responseData.checkout.name;

                ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), TokenId ?? Vacio,
                    ExpireAt.ToString() ?? Vacio, Name ?? Vacio, true
                    , Cre_TransaccionesConekta.SolicitarToken, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestClabeSPEI}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingGetTokenVM)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseClabeSPEI ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return new { TokenId, ExpireAt, Name };
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestClabeSPEI != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), TokenId ?? Vacio,
                            ExpireAt.ToString() ?? Vacio, Name ?? Vacio, false
                            , Cre_TransaccionesConekta.SolicitarToken, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestClabeSPEI}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingGetTokenVM) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseClabeSPEI ?? Vacio},Error:{ex.Message}", UserId.Value);


                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();

                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }
            }
        }

        public bool CreatePlan(string NombrePlan, decimal MontoPlan, ConektaPlanType TipoPlan, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            ConektaCreatePlanVM ProcessingPlanVM = null;


            string requestPlan = $"{nameof(NombrePlan)}:{NombrePlan}" +
            $",{nameof(MontoPlan)}:{MontoPlan}" +
            $",{nameof(TipoPlan)}:{TipoPlan.ToString()}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponsePlan = null;

            try
            {

                var ApiBaseConekta = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenSandBoxConekta = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenSandBoxConekta").Valor);
                var ApiUrlPlan = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlPlan").Valor;

                ProcessingPlanVM = ProcessingPlan(NombrePlan, MontoPlan, TipoPlan);


                Conekta conekta = new Conekta(ApiTokenSandBoxConekta, ApiBaseConekta, ApiUrlPlan);
                var ResultPlan = conekta.CreatePlan(ProcessingPlanVM);
                ResponsePlan = ResultPlan.Content;

                if (!ResultPlan.Estatus)
                    throw new Exception("Error Consulta Conekta");


                ConektaTransacciones.AddConektaTransacciones(NombrePlan, MontoPlan.ToString() ?? Vacio,
                    TipoPlan.ToString() ?? Vacio, ProcessingPlanVM.id ?? Vacio, true
                    , Cre_TransaccionesConekta.CrearPlan, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestPlan}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingPlanVM)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponsePlan ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestPlan != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(NombrePlan, MontoPlan.ToString() ?? Vacio,
                            TipoPlan.ToString() ?? Vacio, ProcessingPlanVM.id ?? Vacio, false
                            , Cre_TransaccionesConekta.CrearPlan, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestPlan}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingPlanVM) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponsePlan ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();

                    }
                    return false;
                }
                catch (Exception)
                {

                    return false;
                }
            }
        }

        public bool SubscribeToaPlan(int CreditoId, string TokenId, string PlanId, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            ConektaSubscribeToaPlanVM ProcessingSubscribeToaPlanVM = null;


            string requestSubscribe = $"{nameof(CreditoId)}:{CreditoId}" +
            $",{nameof(TokenId)}:{TokenId}" +
            $",{nameof(PlanId)}:{PlanId}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseSubscribe = null;

            try
            {

                var ApiBaseConekta = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenSandBoxConekta = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenSandBoxConekta").Valor);
                var ApiUrlCustomers = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCustomers").Valor;

                ProcessingSubscribeToaPlanVM = ProcessingSubscribeToaPlan(CreditoId, TokenId, PlanId);

                Conekta conekta = new Conekta(ApiTokenSandBoxConekta, ApiBaseConekta, ApiUrlCustomers);
                var ResultSubscribeToPLan = conekta.SubscribeToaPlan(ProcessingSubscribeToaPlanVM);
                ResponseSubscribe = ResultSubscribeToPLan.Content;

                if (!ResultSubscribeToPLan.Estatus)
                    throw new Exception("Error Consulta Conekta");


                ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), TokenId ?? Vacio,
                    PlanId ?? Vacio, null, true
                    , Cre_TransaccionesConekta.SubscribeToaPlan, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestSubscribe}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingSubscribeToaPlanVM)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseSubscribe ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            catch (Exception ex)
            {
                try
                {
                    if (requestSubscribe != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), TokenId ?? Vacio,
                            PlanId ?? Vacio, null ?? Vacio, false
                            , Cre_TransaccionesConekta.SubscribeToaPlan, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestSubscribe}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingSubscribeToaPlanVM) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseSubscribe ?? Vacio},Error:{ex.Message}", UserId.Value);


                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();

                    }
                    return false;
                }
                catch (Exception)
                {

                    return false;
                }
            }
        }

        public string CreateClient(int ClienteId, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            CustomInfoVM ProcessingCustomInfoVM = null;


            string requestCustomInfo = $"{nameof(ClienteId)}:{ClienteId}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseCustomInfo = null;

            string CustomInfoId = null;

            try
            {

                var ApiBaseConekta = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenSandBoxConekta = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenSandBoxConekta").Valor);
                var ApiUrlCustomers = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCustomers").Valor;

                ProcessingCustomInfoVM = ProcessingCustomInfo(ClienteId);

                Conekta conekta = new Conekta(ApiTokenSandBoxConekta, ApiBaseConekta, ApiUrlCustomers);
                var ResultCustomInfo = conekta.CustomInfo(ProcessingCustomInfoVM);
                ResponseCustomInfo = ResultCustomInfo.Content;

                if (!ResultCustomInfo.Estatus)
                    throw new Exception("Error Consulta Conekta");

                dynamic ResponseData = JsonConvert.DeserializeObject(ResponseCustomInfo);

                CustomInfoId = ResponseData.id;

                ConektaTransacciones.AddConektaTransacciones(ClienteId.ToString(), CustomInfoId,
                    null, null, true
                    , Cre_TransaccionesConekta.CrearCliente, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestCustomInfo}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingCustomInfoVM)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseCustomInfo ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return CustomInfoId;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestCustomInfo != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(ClienteId.ToString(), CustomInfoId ?? Vacio,
                            null, null, false
                            , Cre_TransaccionesConekta.CrearCliente, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestCustomInfo}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingCustomInfoVM) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseCustomInfo ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();

                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }
            }
        }

        public string CreateClientTokenizer(int ClienteId, string TokenId, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            ConektaCreateClientTokenizerVM ProcessingCustomInfoVM = null;


            string requestCustomInfo = $"{nameof(ClienteId)}:{ClienteId}" +
            $",{nameof(TokenId)}:{TokenId}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseCustomInfo = null;

            string CustomInfoId = null;

            try
            {

                var ApiBaseConekta = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenSandBoxConekta = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenSandBoxConekta").Valor);
                var ApiUrlCustomers = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCustomers").Valor;

                ProcessingCustomInfoVM = ProcessingCustomInfoTokenizer(ClienteId, TokenId);

                Conekta conekta = new Conekta(ApiTokenSandBoxConekta, ApiBaseConekta, ApiUrlCustomers);
                var ResultCustomInfo = conekta.CustomInfoTokenizer(ProcessingCustomInfoVM);
                ResponseCustomInfo = ResultCustomInfo.Content;

                if (!ResultCustomInfo.Estatus)
                    throw new Exception("Error Consulta Conekta");

                dynamic ResponseData = JsonConvert.DeserializeObject(ResponseCustomInfo);

                CustomInfoId = ResponseData.id;

                ConektaTransacciones.AddConektaTransacciones(ClienteId.ToString(), CustomInfoId,
                    null, null, true
                    , Cre_TransaccionesConekta.CrearClienteTokenizado, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestCustomInfo}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingCustomInfoVM)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseCustomInfo ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return CustomInfoId;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestCustomInfo != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(ClienteId.ToString(), CustomInfoId ?? Vacio,
                            null, null, false
                            , Cre_TransaccionesConekta.CrearClienteTokenizado, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestCustomInfo}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ProcessingCustomInfoVM) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseCustomInfo ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();

                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }
            }
        }

        public object CreateOrderPaymentCard(int ClienteId, decimal Monto, string CustomerId, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();
            ConektaCreateOrderPaymentCard ProcessingOrderPaymentCardVM = null;


            string requestOrderPaymentCard = $"{nameof(ClienteId)}:{ClienteId}" +
            $",{nameof(Monto)}:{Monto}" +
            $",{nameof(CustomerId)}:{CustomerId}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseOrderPaymentCard = null;

            string TypeCard = null;
            string OrderId = null;
            string TypeAccount = null;
            try
            {

                var ApiUrlOrder = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlOrder").Valor;
                var ApiBaseConekta = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenSandBoxConekta = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenSandBoxConekta").Valor);

                ProcessingOrderPaymentCardVM = ProcessingOrderPaymentCard(ClienteId, Monto, CustomerId);

                Conekta conekta = new Conekta(ApiTokenSandBoxConekta, ApiBaseConekta, ApiUrlOrder);
                var ResultOrderPaymentCard = conekta.CreateOrderPaymentCard(ProcessingOrderPaymentCardVM);
                ResponseOrderPaymentCard = ResultOrderPaymentCard.Content;

                if (!ResultOrderPaymentCard.Estatus)
                    throw new Exception("Error Consulta Conekta");

                ConektaResponsePaymentCardVM ResponseData = JsonConvert.DeserializeObject<ConektaResponsePaymentCardVM>(ResponseOrderPaymentCard);

                TypeCard = ResponseData.charges.data.FirstOrDefault().payment_method.type;
                OrderId = ResponseData.charges.data.FirstOrDefault().order_id;
                TypeAccount = ResponseData.charges.data.FirstOrDefault().payment_method.account_type;

                ConektaTransacciones.AddConektaTransacciones(ClienteId.ToString(), TypeCard,
                    OrderId, TypeAccount, true
                    , Cre_TransaccionesConekta.CrearOrdenPagoTarjeta, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestOrderPaymentCard}" +
                    $"ProcesingInternal:{JsonConvert.SerializeObject(ResponseOrderPaymentCard)}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseOrderPaymentCard ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return ResponseData;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestOrderPaymentCard != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(ClienteId.ToString(), TypeCard ?? Vacio,
                            OrderId, TypeAccount, false
                            , Cre_TransaccionesConekta.CrearClienteTokenizado, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestOrderPaymentCard}" +
                            $"ProcesingInternal:{JsonConvert.SerializeObject(ResponseOrderPaymentCard) ?? Vacio}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseOrderPaymentCard ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();

                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }
            }
        }

        public object GetListTransactions(string Reference, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();


            string requestListTransactions = $"{nameof(Reference)}:{Reference}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseListTransactions = null;

            try
            {

                var ApiBaseConekta = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenSandBoxConekta = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenSandBoxConekta").Valor);
                var ApiUrlTransactions = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlTransactions").Valor;

                Conekta conekta = new Conekta(ApiTokenSandBoxConekta, ApiBaseConekta, ApiUrlTransactions);
                var ResultListTransactions = conekta.GetListTransactions(null);
                ResponseListTransactions = ResultListTransactions.Content;

                if (!ResultListTransactions.Estatus)
                    throw new Exception("Error Consulta Conekta");

                dynamic ResponseData = JsonConvert.DeserializeObject(ResponseListTransactions);

                ConektaTransacciones.AddConektaTransacciones(Reference, null,
                    null, null, true
                    , Cre_TransaccionesConekta.SolicitarTransacciones, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestListTransactions}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseListTransactions ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return ResponseData;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
            catch (Exception ex)
            {
                try
                {
                    if (requestListTransactions != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(Reference, null,
                            null, null, false
                            , Cre_TransaccionesConekta.SolicitarTransacciones, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestListTransactions}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseListTransactions ?? Vacio},Error:{ex.Message}", UserId.Value);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }
            }
        }

        public object GetListOrders(int Limit, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();


            string requestListOrders = $"{nameof(Limit)}:{Limit}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseListOrders = null;

            try
            {

                var ApiUrlOrder = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlOrder").Valor;
                var ApiBaseDigitalFemsa = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseDigitalFemsa").Valor;
                var ApiTokenPROD = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);

                Conekta conekta = new Conekta(ApiTokenPROD, ApiBaseDigitalFemsa, GetUrlListOrders(ApiUrlOrder, Limit));
                var ResultListOrders = conekta.GetOrder(null);
                ResponseListOrders = ResultListOrders.Content;

                if (!ResultListOrders.Estatus)
                    throw new Exception("Error Consulta Conekta");

                ConektaGetListOrdersVM ResponseData = JsonConvert.DeserializeObject<ConektaGetListOrdersVM>(ResponseListOrders);

                ConektaTransacciones.AddConektaTransacciones(Limit.ToString(), null,
                    null, null, true
                    , Cre_TransaccionesConekta.SolicitarOrdenes, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestListOrders}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseListOrders ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    //_context.CreConektaLog.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return ResponseData;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestListOrders != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(Limit.ToString(), null,
                            null, null, false
                            , Cre_TransaccionesConekta.SolicitarOrdenes, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestListOrders}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:Error:{ex.Message}", UserId.Value);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        //_context.CreConektaLog.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();

                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }
            }
        }

        public object GetOrdersByOrderId(string OrderId, int? UserId)
        {
            Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
            Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
            Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();


            string requestOrders = $"{nameof(OrderId)}:{OrderId}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseOrders = null;

            try
            {

                var ApiTokenPROD = EncryptionService.Decrypt(_CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBaseDigitalFemsa = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseDigitalFemsa").Valor;
                var ApiUrlOrder = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlOrder").Valor;

                Conekta conekta = new Conekta(ApiTokenPROD, ApiBaseDigitalFemsa, GetUrlOrders(ApiUrlOrder, OrderId));
                var ResultListOrders = conekta.GetOrder(null);
                ResponseOrders = ResultListOrders.Content;

                if (!ResultListOrders.Estatus)
                    throw new Exception("Error Consulta Conekta");

                ResponseOrderPaymentVM ResponseData = JsonConvert.DeserializeObject<ResponseOrderPaymentVM>(ResponseOrders);

                ConektaTransacciones.AddConektaTransacciones(OrderId, null,
                    null, null, true
                    , Cre_TransaccionesConekta.SolicitarOrdenes, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{requestOrders}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{ResponseOrders ?? Vacio}", UserId.Value);
                try
                {
                    _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                    _CreConektaLogRepository.Add(ConektaLogRequest);
                    _CreConektaLogRepository.Add(ConektaLogResponse);
                    _UnitOfWork.Commit();
                    return ResponseData;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestOrders != null)
                    {

                        ConektaTransacciones.AddConektaTransacciones(OrderId, null,
                            null, null, false
                            , Cre_TransaccionesConekta.SolicitarOrdenes, UserId.Value);

                        ConektaLogRequest.AddConektaLog($"Request:{requestOrders}", UserId.Value);
                        ConektaLogResponse.AddConektaLog($"Response:{ResponseOrders},Error:{ex.Message}", UserId.Value);

                        _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                        _CreConektaLogRepository.Add(ConektaLogRequest);
                        _CreConektaLogRepository.Add(ConektaLogResponse);
                        _UnitOfWork.Commit();
                    }
                    return null;
                }
                catch (Exception)
                {

                    return null;
                }
            }
        }


        #endregion

        #region Privates

        private ConektaEfectivoConfigVM ConfigurationConektaRecurring()
        {
            try
            {

                var keysNeeded = new[]
                {
                    "CashRecurrent","DefaultEmail","ExpireDate",
                };

                var configDict = _CreConektaConfigRepository
                    .FindBy(c => keysNeeded.Contains(c.Nombre))
                    .ToDictionary(c => c.Nombre, c => c.Valor);

                var conektaConfig = new ConektaEfectivoConfigVM
                {
                    CashRecurrent = configDict.ContainsKey("CashRecurrent") ? configDict["CashRecurrent"] : null,
                    DefaultEmail = configDict.ContainsKey("DefaultEmail") ? configDict["DefaultEmail"] : null,
                    ExpireDate = configDict.ContainsKey("ExpireDate") ? configDict["ExpireDate"] : null,
                };

                return conektaConfig;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        private string GetUrlListOrders(string URL, int Limit)
        {
            return $"{URL}?limit={Limit}";
        }
        private string GetUrlOrders(string URL, string OrderId)
        {
            return $"{URL}/{OrderId}";
        }
        static DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime unixBaseTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return unixBaseTime.AddSeconds(unixTimeStamp).ToLocalTime();
        }
        private ValidateOrder ValidateOrderPayment(ERPContext _context, int CreditoId, decimal Monto)
        {
            var Credito = _context.CreCredito.FirstOrDefault(x => x.Id == CreditoId && x.Activo);
            if (Credito == null)
                throw new ArgumentException("El crédito con el ID especificado no se encontró.");

            var OrdenValidate = Credito.OrdenesDePago.Where(x => x.Estatus == EstatusOrdenPago.Activa).FirstOrDefault();
            if (OrdenValidate == null)
                return ValidateOrder.Nueva;

            if (Credito.OrdenesDePago.Any(X => X.Estatus == EstatusOrdenPago.Activa))
                if (OrdenValidate.FechaVencim <= DateTime.Now)
                    return ValidateOrder.Expirada;

            if (Credito.OrdenesDePago.Any(X => X.Estatus == EstatusOrdenPago.Activa))
                if (OrdenValidate.Monto != Monto) { return ValidateOrder.Expirada; } else { return ValidateOrder.Activa; }

            return ValidateOrder.Nueva;
        }
        private ValidateOrder ValidateOrderPayment(int CreditoId, decimal Monto)
        {
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);
            if (Credito == null)
                throw new ArgumentException("El crédito con el ID especificado no se encontró.");

            var OrdenValidate = Credito.OrdenesDePago.Where(x => x.Estatus == EstatusOrdenPago.Activa).FirstOrDefault();
            if (OrdenValidate == null)
                return ValidateOrder.Nueva;

            if (Credito.OrdenesDePago.Any(X => X.Estatus == EstatusOrdenPago.Activa))
                if (OrdenValidate.FechaVencim <= DateTime.Now)
                    return ValidateOrder.Expirada;

            if (Credito.OrdenesDePago.Any(X => X.Estatus == EstatusOrdenPago.Activa))
                if (OrdenValidate.Monto != Monto) { return ValidateOrder.Expirada; } else { return ValidateOrder.Activa; }

            return ValidateOrder.Nueva;
        }

        private List<string> GetOrderExisting(ERPContext _context, int CreditoId, string request, int? UserId)
        {
            try
            {
                Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
                Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
                Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();

                var Credito = _context.CreCredito.FirstOrDefault(x => x.Id == CreditoId);
                var OrdenValidate = Credito.OrdenesDePago.Where(x => x.Estatus == EstatusOrdenPago.Activa).FirstOrDefault();
                List<string> ListOrden = new List<string>();


                if (OrdenValidate != null)
                {
                    ListOrden.Add(OrdenValidate.Referencia);
                    ListOrden.Add(OrdenValidate.FechaVencim.ToString());
                    ListOrden.Add(OrdenValidate.Monto.ToString());
                }
                ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), OrdenValidate.Referencia ?? Vacio,
                    OrdenValidate.FechaVencim.ToString() ?? Vacio, OrdenValidate.Monto.ToString("C") ?? Vacio, true
                , Cre_TransaccionesConekta.SolicitudCodigoPagoEfectivoExistente, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{request}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{JsonConvert.SerializeObject(ListOrden) ?? Vacio}", UserId.Value);

                _context.CreConektaTransacciones.Add(ConektaTransacciones);
                _context.CreConektaLog.Add(ConektaLogRequest);
                _context.CreConektaLog.Add(ConektaLogResponse);
                _context.SaveChanges();

                return ListOrden;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        private List<string> GetOrderExisting(int CreditoId, string request, int? UserId)
        {
            try
            {
                Cre_ConektaTransacciones ConektaTransacciones = new Cre_ConektaTransacciones();
                Cre_ConektaLog ConektaLogRequest = new Cre_ConektaLog();
                Cre_ConektaLog ConektaLogResponse = new Cre_ConektaLog();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                var OrdenValidate = Credito.OrdenesDePago.Where(x => x.Estatus == EstatusOrdenPago.Activa).FirstOrDefault();
                List<string> ListOrden = new List<string>();


                if (OrdenValidate != null)
                {
                    ListOrden.Add(OrdenValidate.Referencia);
                    ListOrden.Add(OrdenValidate.FechaVencim.ToString());
                    ListOrden.Add(OrdenValidate.Monto.ToString());
                }
                ConektaTransacciones.AddConektaTransacciones(CreditoId.ToString(), OrdenValidate.Referencia ?? Vacio,
                    OrdenValidate.FechaVencim.ToString() ?? Vacio, OrdenValidate.Monto.ToString("C") ?? Vacio, true
                , Cre_TransaccionesConekta.SolicitudCodigoPagoEfectivoExistente, UserId.Value);

                ConektaLogRequest.AddConektaLog($"Request:{request}", UserId.Value);

                ConektaLogResponse.AddConektaLog($"Response:{JsonConvert.SerializeObject(ListOrden) ?? Vacio}", UserId.Value);

                _CreConektaTransaccionesRepository.Add(ConektaTransacciones);
                _CreConektaLogRepository.Add(ConektaLogRequest);
                _CreConektaLogRepository.Add(ConektaLogResponse);
                _UnitOfWork.Commit();

                return ListOrden;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        private long AddHoursToCurrentDate(int hours)
        {
            DateTime currentDate = DateTime.Now;

            DateTime newDate = currentDate.AddHours(hours);

            long unixDate = new DateTimeOffset(newDate).ToUnixTimeSeconds();

            return unixDate;
        }

        private void UpdateToExpiredOrder(ERPContext _context, int CreditoId, int? UserId)
        {
            var Credito = _context.CreCredito.FirstOrDefault(x => x.Id == CreditoId);
            var OrdensValidate = Credito.OrdenesDePago.Where(x => x.Estatus == EstatusOrdenPago.Activa).ToList();

            foreach (var Orden in OrdensValidate)
            {
                Orden.Estatus = EstatusOrdenPago.Vencida;
                Orden.Modified_Date = DateTime.Now;
                Orden.Modified_User = UserId;
            }
            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }
        }
        private void UpdateToExpiredOrder(int CreditoId, int? UserId)
        {
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
            var OrdensValidate = Credito.OrdenesDePago.Where(x => x.Estatus == EstatusOrdenPago.Activa).ToList();

            foreach (var Orden in OrdensValidate)
            {
                Orden.Estatus = EstatusOrdenPago.Vencida;
                Orden.Modified_Date = DateTime.Now;
                Orden.Modified_User = UserId;
            }
            try
            {
                _UnitOfWork.Commit();
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message}");
            }
        }

        private ConektaConfig ConfigurationConekta(ERPContext _context)
        {
            try
            {
                var ConfigData = _context.CreConektaConfig.ToList();
                var ExpireDate = _context.CreParametros.FirstOrDefault(x => x.Nombre == "HorasVigenciaCodigoBarrasPago" && x.Categoria == "ParametrosGenerales");
                var Currency = ConfigData.FirstOrDefault(x => x.Nombre == "Currency");
                var Type = ConfigData.FirstOrDefault(x => x.Nombre == "Type");
                var Country = ConfigData.FirstOrDefault(x => x.Nombre == "Country");
                var Default = ConfigData.FirstOrDefault(x => x.Nombre == "Default");
                var Street1 = ConfigData.FirstOrDefault(x => x.Nombre == "Street1");
                var City = ConfigData.FirstOrDefault(x => x.Nombre == "City");
                var State = ConfigData.FirstOrDefault(x => x.Nombre == "State");
                var PostalCode = ConfigData.FirstOrDefault(x => x.Nombre == "PostalCode");
                var DefaultEmail = ConfigData.FirstOrDefault(x => x.Nombre == "DefaultEmail").Valor;


                ConektaConfig ConektaConfig = new ConektaConfig
                {
                    ExpireDate = ExpireDate.Valor,
                    Currency = Currency.Valor,
                    Type = Type.Valor,
                    Country = Country.Valor,
                    Default = Default.Valor,
                    Street1 = Street1.Valor,
                    City = City.Valor,
                    State = State.Valor,
                    PostalCode = PostalCode.Valor,
                    DefaultEmail = DefaultEmail

                };

                return ConektaConfig;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }
        private ConektaConfig ConfigurationConekta()
        {
            try
            {
                var ConfigData = _CreConektaConfigRepository.GetAll().ToList();
                var ExpireDate = _CreParametrosRepository.GetSingle(x=>x.Nombre == "HorasVigenciaCodigoBarrasPago" && x.Categoria == "ParametrosGenerales");
                var Currency = ConfigData.FirstOrDefault(x => x.Nombre == "Currency");
                var Type = ConfigData.FirstOrDefault(x => x.Nombre == "Type");
                var Country = ConfigData.FirstOrDefault(x => x.Nombre == "Country");
                var Default = ConfigData.FirstOrDefault(x => x.Nombre == "Default");
                var Street1 = ConfigData.FirstOrDefault(x => x.Nombre == "Street1");
                var City = ConfigData.FirstOrDefault(x => x.Nombre == "City");
                var State = ConfigData.FirstOrDefault(x => x.Nombre == "State");
                var PostalCode = ConfigData.FirstOrDefault(x => x.Nombre == "PostalCode");
                var DefaultEmail = ConfigData.FirstOrDefault(x => x.Nombre == "DefaultEmail").Valor;


                ConektaConfig ConektaConfig = new ConektaConfig
                {
                    ExpireDate = ExpireDate.Valor,
                    Currency = Currency.Valor,
                    Type = Type.Valor,
                    Country = Country.Valor,
                    Default = Default.Valor,
                    Street1 = Street1.Valor,
                    City = City.Valor,
                    State = State.Valor,
                    PostalCode = PostalCode.Valor,
                    DefaultEmail = DefaultEmail

                };

                return ConektaConfig;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        private OrderPaymentVM ProcessingOrderPaymentMonto(ERPContext _context, int CreditoId, decimal Monto)
        {
            try
            {
                var ConfigConekta = ConfigurationConekta(_context);

                var Credito = _context.CreCredito.FirstOrDefault(x => x.Id == CreditoId && x.Activo);

                if (Monto < 10 || Monto > 10000)
                    throw new ArgumentException("Monto debe ser mayor a $10 y menor a $10,000");

                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }


                var order = new OrderPaymentVM
                {
                    line_items = new List<LineItemVM>
                    {

                        new LineItemVM
                        {
                              name = ConfigConekta.Default,
                              unit_price = (int)Monto*100,
                              quantity = 1
                        }
                    },
                    currency = ConfigConekta.Currency,
                    customer_info = new CustomInfoVM
                    {
                        name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                        email = Credito.Cliente.Email ?? ConfigConekta.DefaultEmail,
                        phone = Credito.Cliente.Telefono
                    },
                    metadata = new MetadataVM
                    {
                        datos_extra = $"CreditoId:{CreditoId}",
                    },
                    charges = new List<ChargeVM>
                    {
                        new ChargeVM
                        {
                            payment_method = new PaymentMethodVM
                            {
                                type = ConfigConekta.Type,
                                expires_at = AddHoursToCurrentDate(int.Parse(ConfigConekta.ExpireDate))
                            }
                        }
                    },
                    shipping_lines = new List<ShippingLineVM>
                    {
                        new ShippingLineVM
                        {
                            amount = 0,
                            carrier = ConfigConekta.Default,
                            method = ConfigConekta.Default,
                            tracking_number = ConfigConekta.Default
                        }
                    },
                    shipping_contact = new ShippingContactVM
                    {
                        receiver = Credito.Cliente.Nombre,
                        phone = Credito.Cliente.Telefono,
                        address = new AddressVM
                        {
                            street1 = ConfigConekta.Street1,
                            city = ConfigConekta.City,
                            state = ConfigConekta.State,
                            country = ConfigConekta.Country,
                            postal_code = ConfigConekta.PostalCode
                        }
                    }
                };
                return order;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }
        private OrderPaymentVM ProcessingOrderPaymentMonto(int CreditoId, decimal Monto)
        {
            try
            {
                var ConfigConekta = ConfigurationConekta();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);

                if (Monto < 10 || Monto > 10000)
                    throw new ArgumentException("Monto debe ser mayor a $10 y menor a $10,000");

                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }


                var order = new OrderPaymentVM
                {
                    line_items = new List<LineItemVM>
                    {

                        new LineItemVM
                        {
                              name = ConfigConekta.Default,
                              unit_price = (int)Monto*100,
                              quantity = 1
                        }
                    },
                    currency = ConfigConekta.Currency,
                    customer_info = new CustomInfoVM
                    {
                        name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                        email = Credito.Cliente.Email ?? ConfigConekta.DefaultEmail,
                        phone = Credito.Cliente.Telefono
                    },
                    metadata = new MetadataVM
                    {
                        datos_extra = $"CreditoId:{CreditoId}",
                    },
                    charges = new List<ChargeVM>
                    {
                        new ChargeVM
                        {
                            payment_method = new PaymentMethodVM
                            {
                                type = ConfigConekta.Type,
                                expires_at = AddHoursToCurrentDate(int.Parse(ConfigConekta.ExpireDate))
                            }
                        }
                    },
                    shipping_lines = new List<ShippingLineVM>
                    {
                        new ShippingLineVM
                        {
                            amount = 0,
                            carrier = ConfigConekta.Default,
                            method = ConfigConekta.Default,
                            tracking_number = ConfigConekta.Default
                        }
                    },
                    shipping_contact = new ShippingContactVM
                    {
                        receiver = Credito.Cliente.Nombre,
                        phone = Credito.Cliente.Telefono,
                        address = new AddressVM
                        {
                            street1 = ConfigConekta.Street1,
                            city = ConfigConekta.City,
                            state = ConfigConekta.State,
                            country = ConfigConekta.Country,
                            postal_code = ConfigConekta.PostalCode
                        }
                    }
                };
                return order;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }

        private OrderPaymentVM ProcessingOrderPayment(ERPContext _context, int CreditoId)
        {
            try
            {
                var ConfigConekta = ConfigurationConekta(_context);

                var Credito = _context.CreCredito.FirstOrDefault(x => x.Id == CreditoId);
                if (Credito == null)
                    throw new ArgumentException("El crédito con el ID  no se encontró.");

                if (Credito.OrdenesDePago.Any(X => X.Estatus == EstatusOrdenPago.Activa))
                    throw new ArgumentException("Ya existe una orden de pago");


                var amortizacionMasTemprana = Credito.Amortizaciones.Where(x => x.Activo).OrderBy(x => x.FechaVencim).FirstOrDefault();

                if (amortizacionMasTemprana == null)
                    return new OrderPaymentVM();

                var amortizacionUltima = Credito.Amortizaciones.Where(x => x.Activo).OrderByDescending(x => x.FechaVencim).FirstOrDefault();

                decimal MontoaPagar;

                if (amortizacionMasTemprana.Id == amortizacionUltima.Id)
                {
                    decimal SaldoPediente = amortizacionMasTemprana.SaldoPendienteCapital + amortizacionMasTemprana.SaldoPendienteIntereses;
                    MontoaPagar = SaldoPediente;
                }
                else
                {
                    MontoaPagar = amortizacionMasTemprana.MontoTotal;
                }

                if (MontoaPagar < 10 || MontoaPagar > 10000)
                    throw new ArgumentException("Monto debe ser mayor a $10 y menor a $10,000");

                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }


                var order = new OrderPaymentVM
                {
                    line_items = new List<LineItemVM>
                    {

                        new LineItemVM
                        {
                              name = ConfigConekta.Default,
                              unit_price = (int)MontoaPagar*100,
                              quantity = 1
                        }
                    },
                    currency = ConfigConekta.Currency,
                    customer_info = new CustomInfoVM
                    {
                        name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                        email = Credito.Cliente.Email ?? ConfigConekta.DefaultEmail,
                        phone = Credito.Cliente.Telefono
                    },
                    metadata = new MetadataVM
                    {
                        datos_extra = $"CreditoId:{CreditoId}",
                    },
                    charges = new List<ChargeVM>
                    {
                        new ChargeVM
                        {
                            payment_method = new PaymentMethodVM
                            {
                                type = ConfigConekta.Type,
                                expires_at = AddHoursToCurrentDate(int.Parse(ConfigConekta.ExpireDate))
                            }
                        }
                    },
                    shipping_lines = new List<ShippingLineVM>
                    {
                        new ShippingLineVM
                        {
                            amount = 0,
                            carrier = ConfigConekta.Default,
                            method = ConfigConekta.Default,
                            tracking_number = ConfigConekta.Default
                        }
                    },
                    shipping_contact = new ShippingContactVM
                    {
                        receiver = Credito.Cliente.Nombre,
                        phone = Credito.Cliente.Telefono,
                        address = new AddressVM
                        {
                            street1 = ConfigConekta.Street1,
                            city = ConfigConekta.City,
                            state = ConfigConekta.State,
                            country = ConfigConekta.Country,
                            postal_code = ConfigConekta.PostalCode
                        }
                    }
                };
                return order;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }


        private OrderPaymentVM ProcessingClabeSPEI(int CreditoId, decimal Monto)
        {
            try
            {
                var ConfigConekta = ConfigurationConekta();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);


                if (Monto < 15)
                    throw new ArgumentException("Monto debe ser mayor a $10 y menor a $10,000");

                var order = new OrderPaymentVM
                {
                    line_items = new List<LineItemVM>
                    {

                        new LineItemVM
                        {
                              name = ConfigConekta.Default,
                              unit_price = (int)Monto*100,
                              quantity = 1
                        }
                    },
                    currency = ConfigConekta.Currency,
                    customer_info = new CustomInfoVM
                    {
                        name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                        email = Credito.Cliente.Email,
                        phone = Credito.Cliente.Telefono
                    },
                    metadata = new MetadataVM
                    {
                        datos_extra = $"CreditoId:{CreditoId}",
                    },
                    charges = new List<ChargeVM>
                    {
                        new ChargeVM
                        {
                            payment_method = new PaymentMethodVM
                            {
                                type = "spei",
                                expires_at = AddHoursToCurrentDate(int.Parse(ConfigConekta.ExpireDate))
                            }
                        }
                    },
                    shipping_lines = new List<ShippingLineVM>
                    {
                        new ShippingLineVM
                        {
                            amount = 0,
                            carrier = ConfigConekta.Default,
                            method = ConfigConekta.Default,
                            tracking_number = ConfigConekta.Default
                        }
                    },
                    shipping_contact = new ShippingContactVM
                    {
                        receiver = Credito.Cliente.Nombre,
                        phone = Credito.Cliente.Telefono,
                        address = new AddressVM
                        {
                            street1 = ConfigConekta.Street1,
                            city = ConfigConekta.City,
                            state = ConfigConekta.State,
                            country = ConfigConekta.Country,
                            postal_code = ConfigConekta.PostalCode
                        }
                    }
                };
                return order;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }

        private ConektaGetTokenVM ProcessingGetToken(int CreditoId)
        {
            try
            {
                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                string Checkout = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Checkout").Valor;
                var Token = new ConektaGetTokenVM
                {
                    card = new ConektaGetTokenCheckoutVM
                    {
                        cvc = "123",
                        exp_month = "02",
                        exp_year = "28",
                        name = "Carlos Abraham Gallegos Hernandez",
                        number = "4242424242424242",
                    }
                };
                return Token;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }
        }

        private ConektaCreatePlanVM ProcessingPlan(string NombrePlan, decimal MontoPlan, ConektaPlanType Tipo)
        {
            try
            {
                string Default = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Default").Valor;
                string Currency = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Currency").Valor;
                string Frequency = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Frequency").Valor;
                string TrialPeriodDays = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "TrialPeriodDays").Valor;
                string ExpiryCount = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ExpiryCount").Valor;

                string PlanId = $"{Default}{NombrePlan}";
                PlanId = PlanId.Replace(" ", "_");

                var Plan = new ConektaCreatePlanVM
                {
                    id = PlanId,
                    name = NombrePlan,
                    amount = (int)MontoPlan * 100,
                    currency = Currency,
                    interval = Tipo.ToString(),
                    frequency = int.Parse(Frequency),
                    trial_period_days = int.Parse(TrialPeriodDays),
                    expiry_count = int.Parse(ExpiryCount)

                };
                return Plan;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }
        }
        private ConektaSubscribeToaPlanVM ProcessingSubscribeToaPlan(int CreditoId, string TokenId, string PlanId)
        {
            try
            {

                var CreditoData = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                string TypeCard = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "TypeCard").Valor;

                var Plan = new ConektaSubscribeToaPlanVM
                {
                    name = CreditoData.Cliente.Nombre,
                    email = CreditoData.Cliente.Email,
                    phone = CreditoData.Cliente.Telefono,
                    plan_id = PlanId,
                    payment_sources = new List<ConektaSuscribetoaPlanPaymentSourceVM>
                    {
                        new ConektaSuscribetoaPlanPaymentSourceVM
                        {
                            token_id = TokenId,
                            type = TypeCard
                        }
                    }

                };
                return Plan;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }
        }

        private CustomInfoVM ProcessingCustomInfo(int ClienteId)
        {
            try
            {
                var CreditoData = _CreClienteRepository.GetSingle(x => x.Id == ClienteId);
                var CustomInfo = new CustomInfoVM
                {
                    name = CreditoData.Nombre,
                    email = CreditoData.Email,
                    phone = CreditoData.Telefono,

                };
                return CustomInfo;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }
        }

        private ConektaCreateClientTokenizerVM ProcessingCustomInfoTokenizer(int ClienteId, string TokenId)
        {
            try
            {
                var ClienteData = _CreClienteRepository.GetSingle(x => x.Id == ClienteId);
                string TypeCard = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "TypeCard").Valor;


                var CustomInfo = new ConektaCreateClientTokenizerVM
                {
                    name = ClienteData.Nombre,
                    email = ClienteData.Email,
                    phone = ClienteData.Telefono,

                    payment_sources = new List<ConektaClientTokenPaymentSourcesVM>
                    {
                        new ConektaClientTokenPaymentSourcesVM
                        {
                            token_id = TokenId,
                            type = TypeCard
                        }

                    }
                };
                return CustomInfo;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }
        }

        private ConektaCreateOrderPaymentCard ProcessingOrderPaymentCard(int ClienteId, decimal Monto, string CustomerId)
        {
            try
            {
                var ClienteData = _CreClienteRepository.GetSingle(x => x.Id == ClienteId);
                string Currency = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Currency").Valor;
                string AmountRefunded = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "AmountRefunded").Valor;
                string ShippingPayment = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ShippingPayment").Valor;
                string Default = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Default").Valor;
                string ObjectShippingLine = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ObjectShippingLine").Valor;
                string DefaultBoolTrue = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "DefaultBoolTrue").Valor;
                string ObjectShippingAddress = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ObjectShippingAddress").Valor;
                string Integration = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Integration").Valor;
                string Integration_Type = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Integration_Type").Valor;
                string Quantity = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Quantity").Valor;
                string SKU = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "SKU").Valor;
                string Brand = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Brand").Valor;
                string TypeDefault = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "TypeDefault").Valor;
                string DefaultInt = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "DefaultInt").Valor;
                string TypeLoyalty = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "TypeLoyalty").Valor;
                string IVA = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "IVA").Valor;
                string IVAPago = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "IVAPago").Valor;



                var PaymentCard = new ConektaCreateOrderPaymentCard
                {
                    amount = (int)Monto * 100,
                    currency = Currency,
                    amount_refunded = int.Parse(AmountRefunded),
                    customer_info = new ConektaPaymentCardCustomerInfoVM
                    {
                        customer_id = CustomerId
                    },
                    shipping_lines = new List<ConektaPaymentCardShippingLineVM>
                    {
                        new ConektaPaymentCardShippingLineVM
                        {
                            amount  =int.Parse(ShippingPayment),
                            carrier = Default,
                            method = Default,
                            tracking_number = Default,
                            @object = ObjectShippingLine,
                        }
                    },
                    shipping_contact = new ConektaPaymentCardShippingContactVM
                    {
                        receiver = ClienteData.Nombre,
                        phone = ClienteData.Telefono,
                        between_streets = ClienteData.CalleReferencia ?? TypeDefault,
                        address = new ConektaPaymentCardAddressVM
                        {
                            street1 = ClienteData.DirCalle,
                            city = ClienteData.City.Name,
                            state = ClienteData.City.State.Name,
                            country = ClienteData.City.State.Country.Name,
                            postal_code = ClienteData.CodigoPostal,
                            residential = bool.Parse(DefaultBoolTrue),
                            @object = ObjectShippingAddress,

                        }
                    },
                    metadata = new ConektaPaymentCardMetadataVM
                    {
                        Integration = Integration,
                        Integration_Type = Integration_Type
                    },
                    line_items = new List<ConektaPaymentCardLineItemVM>
                    {
                        new ConektaPaymentCardLineItemVM
                        {
                              name = Default,
                              unit_price = (int)Monto*100,
                              quantity = int.Parse(Quantity),
                              description = Default,
                              sku = SKU,
                              tags = new List<string>{"tag1","tag2"},
                              brand = Brand,
                              metadata =  new ConektaPaymentCardMetadataVM
                              {
                                  Integration = Integration,
                                  Valor3 = TypeDefault,
                              }


                        }
                    },
                    charges = new List<ConektaPaymentCardChargeVM>
                    {
                        new ConektaPaymentCardChargeVM
                        {
                            payment_method = new ConektaPaymentCardPaymentMethodVM
                            {
                                type = TypeDefault
                            }
                        }
                    },
                    discount_lines = new List<ConektaPaymentCardDiscountLineVM>
                    {
                        new ConektaPaymentCardDiscountLineVM
                        {
                            code = Default,
                            amount = int.Parse(DefaultInt),
                            type = TypeLoyalty,
                        }
                    },
                    tax_lines = new List<ConektaPaymentCardTaxLine>
                    {
                        new ConektaPaymentCardTaxLine
                        {
                            amount = int.Parse(IVAPago),
                            description = IVA,
                            metadata =  new ConektaPaymentCardMetadataVM
                            {
                                IEPS = DefaultInt,
                                Integration = Integration
                            }
                        }
                    }
                };
                return PaymentCard;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }
        }


        private ConektaCreatePaymentLinkVM ProcessingPaymentLink(int CreditoId, decimal Monto)
        {


            try
            {
                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);

                if (Monto < 20 || Monto > 10000)
                    throw new ArgumentException("Monto debe ser mayor a $20 y menor a $10,000");

                var ExpireDate = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "ExpireDate").Valor;
                var Currency = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Currency").Valor;
                var AllowedPaymentMethods = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Type").Valor;
                var PaymentLinkType = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "PaymentLinkType").Valor;
                var Recurrent = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "Recurrent").Valor;
                var NeedsShippingContact = _CreConektaConfigRepository.GetSingle(x => x.Nombre == "NeedsShippingContact").Valor;



                ConektaCreatePaymentLinkVM LinkPayment = new ConektaCreatePaymentLinkVM
                {
                    name = $"Pago {Credito.Producto.NombreProducto}",
                    type = PaymentLinkType,////
                    recurrent = true,
                    monthly_installments_enabled = true,
                    on_demand_enabled = true,
                    expires_at = AddHoursToCurrentDate(int.Parse(ExpireDate)),
                    allowed_payment_methods = new List<string> { "card", "bank_transfer" },
                    monthly_installments_options = new List<int> { 3, 6 },
                    needs_shipping_contact = bool.Parse(NeedsShippingContact),
                    payments_limit_count = 6,
                    order_template = new ConektaLinkOrderTemplateVM
                    {
                        line_items = new List<ConketaLinkLineItemVM>
                        {
                            new ConketaLinkLineItemVM
                            {
                                name = Credito.Producto.NombreProducto,
                                unit_price = (int)Monto * 100, //monto
                                quantity = 1
                            }
                        },
                        currency = Currency,
                        customer_info = new ConektaLinkCustomerInfoVM
                        {
                            name = Credito.Cliente.NombreCompleto,
                            email = Credito.Cliente.Email,
                            phone = Credito.Cliente.Telefono,
                        },
                        metadata = new ConketaLinkMetadata
                        {
                            CreditoId = Credito.Id.ToString(),
                        }
                    }

                };
                return LinkPayment;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        private ConektaSendPaymentLinkByEmailVM ProcessingSenPaymentLinkByEmail(string Email, string PaymentLinkId)
        {
            try
            {
                ConektaSendPaymentLinkByEmailVM LinkPayment = new ConektaSendPaymentLinkByEmailVM
                {
                    email = Email
                };
                return LinkPayment;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        private string GetUrlSendPaymentLink(string PaymentLinkId, SendPaymentLink PaymentLink)
        {
            return $"/checkouts/{PaymentLinkId}/{PaymentLink.ToString()}";
        }

        public void SaveLogs(string Error, Cre_ConektaLog LogRequest, Cre_ConektaLog LogResponse, Cre_ConektaTransacciones Transacciones, string Request, string Response, int UserId,
            bool Successful, Cre_TransaccionesConekta Type, string Referencia1 = null, string Referencia2 = null, string Referencia3 = null, string Referencia4 = null)
        {
            LogRequest.AddConektaLog($"Request:{Request}", UserId);
            LogResponse.AddConektaLog($"Response:{Response},Error:{Error}", UserId);

            Transacciones.AddConektaTransacciones(Referencia1,
                Referencia2, Referencia3,
                Referencia4, Successful, Type, UserId);

            _CreConektaLogRepository.Add(LogRequest);
            _CreConektaLogRepository.Add(LogResponse);
            _CreConektaTransaccionesRepository.Add(Transacciones);
        }
        #endregion

        #region PrivatesClass
        private class ConektaConfig
        {
            public string ExpireDate { get; set; }
            public string Currency { get; set; }
            public string Type { get; set; }
            public string Country { get; set; }
            public string Default { get; set; }
            public string Street1 { get; set; }
            public string City { get; set; }
            public string State { get; set; }
            public string PostalCode { get; set; }
            public string DefaultEmail { get; set; }
        }

        private class ConektaEfectivoConfigVM
        {
            public string ExpireDate { get; set; }

            public string CashRecurrent { get; set; }
            public string DefaultEmail { get; set; }
        }

        private class ResponsePaymentLinkVM
        {
            [JsonProperty("id")]
            public string Id { get; set; }

            [JsonProperty("url")]
            public string Url { get; set; }
        }
        private enum ValidateOrder
        {
            NULL = 0,
            Expirada = 1,
            Activa = 2,
            Nueva = 3

        }
        private enum SendPaymentLink
        {
            email = 01,
            sms = 02,
        }

        public enum ConektaPlanType
        {
            week = 01,
            month = 02,
            year = 03
        }
        #endregion

    }
}
