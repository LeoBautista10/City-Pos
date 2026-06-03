using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.Conekta;
using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Helpers.Conekta;
using ITNS.ERP.Services.Credit.Helpers.ConektaTarjeta;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using ITNS.ERP.Services.Credit.ViewModels.ConektaEfectivo;
using ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ITNS.ERP.Services.Credit.ViewModels.ConektaTarjeta.CKCard_CreateLinkOrderPaymentVM;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IConektaTarjetaService
    {
        /// <summary>
        ///   Crea una orden de pago con tajeta mediante un crédito específico.
        /// </summary>
        /// <param name="CreditoId">
        ///   Id del crédito al que se aplicará el pago.
        /// </param>
        /// <param name="Monto">
        ///   Monto a pagar correspondiente a la orden.
        /// </param>
        /// <param name="UserId">
        ///   Id del usuario que realiza la operación.
        /// </param>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM{String}"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: Verdadero si la orden se creó correctamente, falso en caso contrario.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje del resultado de la operación.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Value</c>: Cadena con el <c>CheckOutId</c> generado para la orden de pago, o <c>null</c> si falló.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM<string> CreateOrderPayment(int CreditoId, decimal Monto, int UserId);

        /// <summary>
        ///   Crea una orden de pago con tarjeta para un credito especifico utilizando un token de tarjeta.  
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM{CKCard_TonizedVM}"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: true si la orden se creó correctamente, false en caso contrario.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje con el resultado de la operación.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Value</c>: Contiene la información de la orden de pago creada como un objeto <see cref="CKCard_TonizedVM"/>.</description>
        ///     </item>
        ///   </list>
        /// </returns>

        ResponseServiceSuccessVM<CKCard_TonizedVM> CreateOrderPayment(string TokenId, int CreditoId, decimal Monto, int UserId);

        /// <summary>
        /// Obtiene la clave pública configurada para el servicio de Conekta.
        /// </summary>
        /// <returns></returns>
        ResponseServiceSuccessVM<string> GetPublicKey();

        /// <summary>
        /// Crea una orden de pago con tarjeta a mensualidades para un credito especifico utilizando un token de tarjeta.  
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM{CKCard_TonizedVM}"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: true si la orden se creó correctamente, false en caso contrario.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje con el resultado de la operación.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Value</c>: Contiene la información de la orden de pago creada como un objeto <see cref="CKCard_TonizedVM"/>.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM<CKCard_TonizedVM> CreateOrderPayment(string TokenId, int CreditoId, decimal Monto, CuotasMensuales MonthlyInstallments, int UserId);

        ResponseServiceSuccessVM<CKCard_TonizedVM> CreateOnDemandPaymentOrder(int CreditoId, int UserId);
        ResponseServiceSuccessVM<CKCard_TonizedVM> AddCardToCustomer(string TokenId, int CreditoId, int UserId);
        ResponseServiceSuccessVM<CKCard_GetReferenceVM> GetReferences(int CreditoId, int UserId);

        ResponseServiceSuccessVM<string> CreateLinkOrderPayment(int CreditoId, decimal Monto, int UserId);
        void SaveLogs(string Error, Cre_ConektaTarjetaLog LogRequest, Cre_ConektaTarjetaLog LogResponse, Cre_ConektaTarjetaTransacciones Transacciones, string Request, string Response, int UserId,
            bool Successful, Cre_TransaccionesConektaTarjeta Type, string Referencia1 = null, string Referencia2 = null, string Referencia3 = null, string Referencia4 = null);
    }
    public class ConektaTarjetaService : IConektaTarjetaService
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_ConektaTarjetaConfig> _CreConektaTarjetaConfigRepository;
        private readonly IEntityBaseRepository<Cre_ConektaTarjetaLog> _CreConektaTarjetaLogRepository;
        private readonly IEntityBaseRepository<Cre_ConektaTarjetaTransacciones> _CreConektaTarjetaTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_ConektaTarjetaOrdenDePago> _CreConektaTarjetaOrdenDePagoRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<Cre_ConektaClienteTarjetas> _CreConektaClienteTarjetasRepository;

        private static string _NA = Resource.NA;


        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor
        public ConektaTarjetaService(
              IEntityBaseRepository<Cre_ConektaTarjetaConfig> CreConektaTarjetaConfigRepository
            , IEntityBaseRepository<Cre_ConektaTarjetaLog> CreConektaTarjetaLogRepository
            , IEntityBaseRepository<Cre_ConektaTarjetaTransacciones> CreConektaTarjetaTransaccionesRepositor
            , IEntityBaseRepository<Cre_ConektaTarjetaOrdenDePago> CreConektaTarjetaOrdenDePagoRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<Cre_ConektaClienteTarjetas> CreConektaClienteTarjetasRepository
            , IUnitOfWork unitOfWork)
        {
            _CreConektaTarjetaConfigRepository = CreConektaTarjetaConfigRepository;
            _CreConektaTarjetaLogRepository = CreConektaTarjetaLogRepository;
            _CreConektaTarjetaTransaccionesRepository = CreConektaTarjetaTransaccionesRepositor;
            _CreConektaTarjetaOrdenDePagoRepository = CreConektaTarjetaOrdenDePagoRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreConektaClienteTarjetasRepository = CreConektaClienteTarjetasRepository;
            _UnitOfWork = unitOfWork;
        }
        #endregion

        #region Action
        public ResponseServiceSuccessVM<string> CreateOrderPayment(int CreditoId, decimal Monto, int UserId)
        {
            decimal MontoCeiling = Math.Ceiling(Monto);
            Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();
            CKCard_CreateOrderPaymentVM ProcessingOrdenPayment = null;
            ResponseServiceSuccessVM<string> CreateOrderPayment = new ResponseServiceSuccessVM<string>();
            ValidateOrder Validate = ValidateOrder.NULL;

            string requestOrdenPayment = $"{nameof(CreditoId)}:{CreditoId}" +
                $"{nameof(Monto)}:{MontoCeiling}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseOrderPayment = null;

            string NumOrden = null;
            string CheckoutId = null;
            try
            {

                var ApiToken = EncryptionService.Decrypt(_CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBaseConekta = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiUrlOrder = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlOrder").Valor;

                Validate = ValidateOrderPayment(CreditoId, MontoCeiling);
                if (Validate == ValidateOrder.Activa)
                {
                    CreateOrderPayment.Success = true;
                    CreateOrderPayment.Message = string.Empty;
                    CreateOrderPayment.Value = GetOrderExisting(CreditoId, requestOrdenPayment, UserId);
                    return CreateOrderPayment;
                }
                if (Validate == ValidateOrder.Expirada)
                    UpdateToExpiredOrder(CreditoId, UserId);
                ProcessingOrdenPayment = ProcessingOrderPaymentMonto(CreditoId, MontoCeiling);
                ConektaTarjeta conekta = new ConektaTarjeta(ApiToken, ApiBaseConekta, ApiUrlOrder);
                var ResultOrderPayment = conekta.CreateOrderPayment(ProcessingOrdenPayment);
                ResponseOrderPayment = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                    throw new Exception($"{Resource.ErrorApi} {Resource.Conekta}");

                ResponseOrderPaymentCardVM responseData = JsonConvert.DeserializeObject<ResponseOrderPaymentCardVM>(ResponseOrderPayment);
                NumOrden = responseData.id;
                CheckoutId = responseData.checkout.id;

                Cre_ConektaTarjetaOrdenDePago OrdenPago = new Cre_ConektaTarjetaOrdenDePago();
                OrdenPago.AddOrdenDePago(responseData, CreditoId, UserId, true);

                SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                    true, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                    CreditoId.ToString(),
                    NumOrden ?? Resource.NA,
                    CheckoutId ?? Resource.NA,
                    MontoCeiling.ToString() ?? Resource.NA);

                CreateOrderPayment.Message = null;
                CreateOrderPayment.Success = true;
                CreateOrderPayment.Value = responseData.checkout.id;

                _CreConektaTarjetaOrdenDePagoRepository.Add(OrdenPago);
                _UnitOfWork.Commit();
                return CreateOrderPayment;

            }
            catch (Exception ex)
            {
                SaveLogs(ex.Message, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                    false, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                    CreditoId.ToString(),
                    NumOrden?.ToString() ?? Resource.NA,
                    CheckoutId ?? Resource.NA,
                    MontoCeiling.ToString() ?? Resource.NA);

                CreateOrderPayment.Message = Resource.InternalServerError;
                CreateOrderPayment.Success = false;
                CreateOrderPayment.Value = null;
                _UnitOfWork.Commit();

                return CreateOrderPayment;
            }
        }
        public ResponseServiceSuccessVM<CKCard_GetReferenceVM> GetReferences(int CreditoId, int UserId)
        {
            Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();
            CKCard_CreateRecurringCustomerVM ProcessingCustomerRecurrings = null;
            ResponseServiceSuccessVM<CKCard_GetReferenceVM> CreateReference = new ResponseServiceSuccessVM<CKCard_GetReferenceVM>();
            ValidateOrder Validate = ValidateOrder.NULL;

            string requestCustomerRecurring = $"{nameof(CreditoId)}:{CreditoId}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseCustomerRecurring = null;
            string NumReference = null;
            DateTime? ExpireAt = null;
            try
            {

                var ApiToken = EncryptionService.Decrypt(_CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBaseConekta = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiUrlOrder = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCustomers").Valor;

                Validate = CK_ValidateReference(CreditoId);
                if (Validate == ValidateOrder.Activa)
                {
                    CreateReference.Success = true;
                    CreateReference.Message = null;
                    CreateReference.Value = GetCustomerRecurring(CreditoId, requestCustomerRecurring, UserId);
                    return CreateReference;
                }

                if (Validate == ValidateOrder.Expirada)
                    UpdateToExpiredReferences(CreditoId, UserId);

                ProcessingCustomerRecurrings = ProcessingCreateRecurringCustomer(CreditoId);
                ConektaTarjeta conekta = new ConektaTarjeta(ApiToken, ApiBaseConekta, ApiUrlOrder);
                var ResultOrderPayment = conekta.CreateCustomerRecurring(ProcessingCustomerRecurrings);
                ResponseCustomerRecurring = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                    throw new Exception($"{Resource.Error} {Resource.Query} {Resource.Conekta}");

                CKEfec_ResponsePayRecurringCustomerVM responseData = JsonConvert.DeserializeObject<CKEfec_ResponsePayRecurringCustomerVM>(ResponseCustomerRecurring);

                //NumReference = responseData.payment_sources.data.FirstOrDefault().reference;
                //ExpireAt = Utilities.UnixTimeStampToDateTime(responseData.payment_sources.data.FirstOrDefault().expires_at);

                //Cre_ConektaEfectivoReferencias Referencias = new Cre_ConektaEfectivoReferencias();
                //Referencias.AddReferencia(CreditoId, responseData, UserId);

                //SaveLogs(ConektaLogRequest, ConektaLogResponse, requestCustomerRecurring, ResponseCustomerRecurring, UserId);
                //SaveTransaction(ConektaTransacciones, true, Cre_TransaccionesConektaEfectivo.SolicitudCodigoPagoEfectivo, UserId,
                //    CreditoId, null, CreditoId.ToString(), NumReference ?? _NA, ExpireAt?.ToString() ?? _NA);


                //CreateReference.Message = null;
                //CreateReference.Success = true;
                //CreateReference.Value = new CKEfec_GetReferenceVM(responseData);

                //_CreConektaEfectivoReferenciasRepository.Add(Referencias);
                //_UnitOfWork.Commit();
                //return CreateReference;
                return new ResponseServiceSuccessVM<CKCard_GetReferenceVM>() { Success = true, Message = "" };

            }
            catch (Exception ex)
            {
                //SaveLogs(ConektaLogRequest, ConektaLogResponse, requestCustomerRecurring, ResponseCustomerRecurring, UserId, ex.Message);
                //SaveTransaction(ConektaTransacciones, false, Cre_TransaccionesConektaEfectivo.SolicitudCodigoPagoEfectivo, UserId,
                //    CreditoId, null, CreditoId.ToString(), NumReference ?? _NA, ExpireAt?.ToString() ?? _NA);

                //CreateReference.Message = Resource.AnUnexpectedError;
                //CreateReference.Success = false;
                //CreateReference.Value = null;
                //_UnitOfWork.Commit();

                //return CreateReference;
                return new ResponseServiceSuccessVM<CKCard_GetReferenceVM>() { Success = true, Message =""};

            }
        }

        public ResponseServiceSuccessVM<CKCard_TonizedVM> CreateOrderPayment(string TokenId,int CreditoId, decimal Monto, int UserId)
        {
            decimal MontoCeiling = Math.Ceiling(Monto);
            Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();
            CKCard_CreateOrderPaymentWithTokenVM ProcessingOrdenPayment = null;
            ResponseServiceSuccessVM<CKCard_TonizedVM> CreateOrderPayment = new ResponseServiceSuccessVM<CKCard_TonizedVM>();
            ValidateOrder Validate = ValidateOrder.NULL;

            string requestOrdenPayment = $"{nameof(CreditoId)}:{CreditoId}" +
                $"{nameof(Monto)}:{MontoCeiling}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseOrderPayment = null;

            string NumOrden = null;
            try
            {

                var ApiToken = EncryptionService.Decrypt(_CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBaseConekta = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiUrlOrder = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlOrder").Valor;

                //Validate = ValidateOrderPaymentTokenized(CreditoId,TokenId);
                //if (Validate == ValidateOrder.TokenUsado)
                //{
                //    CreateOrderPayment.Success = true;
                //    CreateOrderPayment.Message = null;
                //    CreateOrderPayment.Value = GetOrderExistingTokenized(CreditoId, requestOrdenPayment, UserId);
                //    return CreateOrderPayment;
                //}


                ProcessingOrdenPayment = ProcessingOrderPaymentMonto(TokenId, CreditoId, MontoCeiling);
                ConektaTarjeta conekta = new ConektaTarjeta(ApiToken, ApiBaseConekta, ApiUrlOrder);
                var ResultOrderPayment = conekta.CreateOrderPayment(ProcessingOrdenPayment);
                ResponseOrderPayment = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                {
                    CKCard_TonizedErrorVM Error = JsonConvert.DeserializeObject<CKCard_TonizedErrorVM>(ResponseOrderPayment);
                    var CodeError = Error.details.FirstOrDefault().code;
                    CreateOrderPayment.Success = false;
                    CreateOrderPayment.Message = GetPaymentErrorMessage(CodeError);
                    CreateOrderPayment.Value = null;
                    throw new Exception($"{Resource.ErrorApi} {Resource.Conekta}");

                }

                ResponseOrderPaymentCardTokenVM responseData = JsonConvert.DeserializeObject<ResponseOrderPaymentCardTokenVM>(ResponseOrderPayment);
                NumOrden = responseData.id;

                Cre_ConektaTarjetaOrdenDePago OrdenPago = new Cre_ConektaTarjetaOrdenDePago();
                OrdenPago.AddOrdenDePago(responseData, CreditoId, UserId, true);

                SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                    true, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                    CreditoId.ToString(),
                    NumOrden ?? Resource.NA,
                    TokenId ?? Resource.NA,
                    MontoCeiling.ToString() ?? Resource.NA);

                _CreConektaTarjetaOrdenDePagoRepository.Add(OrdenPago);
                _UnitOfWork.Commit();

                CreateOrderPayment.Message = null;
                CreateOrderPayment.Success = true;
                CreateOrderPayment.Value = new CKCard_TonizedVM(OrdenPago);

                return CreateOrderPayment;

            }
            catch (Exception ex)
            {
                SaveLogs(ex.Message, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                    false, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                    CreditoId.ToString(),
                    NumOrden?.ToString() ?? Resource.NA,
                    TokenId ?? Resource.NA,
                    MontoCeiling.ToString() ?? Resource.NA);

                var message = CreateOrderPayment.Message != null
                              ? CreateOrderPayment.Message
                              : Resource.AnUnexpectedError;

                CreateOrderPayment.Success = false;
                CreateOrderPayment.Value = null;
                _UnitOfWork.Commit();

                return CreateOrderPayment;
            }
        }
        public ResponseServiceSuccessVM<CKCard_TonizedVM> CreateOrderPayment(string TokenId, int CreditoId, decimal Monto, CuotasMensuales MonthlyInstallments, int UserId)
        {
            decimal MontoCeiling = Math.Ceiling(Monto);
            Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();
            CKCard_CreateOrderPaymentWithTokenVM ProcessingOrdenPayment = null;
            ResponseServiceSuccessVM<CKCard_TonizedVM> CreateOrderPayment = new ResponseServiceSuccessVM<CKCard_TonizedVM>();

            string requestOrdenPayment = $"{nameof(CreditoId)}:{CreditoId}" +
                $"{nameof(Monto)}:{MontoCeiling}" +
                $"{nameof(TokenId)}:{TokenId}"+
                $",{nameof(UserId)}:{UserId}";
            string ResponseOrderPayment = null;

            string NumOrden = null;
            try
            {

                var ApiToken = EncryptionService.Decrypt(_CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBaseConekta = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiUrlOrder = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlOrder").Valor;

                ProcessingOrdenPayment = ProcessingOrderPaymentMonto(TokenId, CreditoId, MontoCeiling, MonthlyInstallments);
                ConektaTarjeta conekta = new ConektaTarjeta(ApiToken, ApiBaseConekta, ApiUrlOrder);
                var ResultOrderPayment = conekta.CreateOrderPayment(ProcessingOrdenPayment);
                ResponseOrderPayment = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                {
                    CKCard_TonizedErrorVM Error = JsonConvert.DeserializeObject<CKCard_TonizedErrorVM>(ResponseOrderPayment);
                    var CodeError = Error.details.FirstOrDefault().code;
                    CreateOrderPayment.Success = false;
                    CreateOrderPayment.Message = GetPaymentErrorMessage(CodeError);
                    CreateOrderPayment.Value = null;
                    throw new Exception($"{Resource.ErrorApi} {Resource.Conekta}");

                }

                ResponseOrderPaymentCardTokenVM responseData = JsonConvert.DeserializeObject<ResponseOrderPaymentCardTokenVM>(ResponseOrderPayment);
                NumOrden = responseData.id;

                Cre_ConektaTarjetaOrdenDePago OrdenPago = new Cre_ConektaTarjetaOrdenDePago();
                OrdenPago.AddOrdenDePago(responseData, CreditoId, UserId, true);

                SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                    true, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                    CreditoId.ToString(),
                    NumOrden ?? Resource.NA,
                    TokenId ?? Resource.NA,
                    MontoCeiling.ToString() ?? Resource.NA);

                _CreConektaTarjetaOrdenDePagoRepository.Add(OrdenPago);
                _UnitOfWork.Commit();

                CreateOrderPayment.Message = null;
                CreateOrderPayment.Success = true;
                CreateOrderPayment.Value = new CKCard_TonizedVM(OrdenPago);

                return CreateOrderPayment;

            }
            catch (Exception ex)
            {
                SaveLogs(ex.Message, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                    false, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                    CreditoId.ToString(),
                    NumOrden?.ToString() ?? Resource.NA,
                    TokenId ?? Resource.NA,
                    MontoCeiling.ToString() ?? Resource.NA);

                var message = CreateOrderPayment.Message != null
                              ? CreateOrderPayment.Message
                              : Resource.AnUnexpectedError;

                CreateOrderPayment.Success = false;
                CreateOrderPayment.Value = null;
                _UnitOfWork.Commit();

                return CreateOrderPayment;
            }
        }
        public ResponseServiceSuccessVM<CKCard_TonizedVM> CreateOnDemandPaymentOrder(int CreditoId, int UserId)
        {
            Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();
            CKCard_CreateOrderPayment2VM Processing = null;
            ResponseServiceSuccessVM<CKCard_TonizedVM> CreateOrderPayment = new ResponseServiceSuccessVM<CKCard_TonizedVM>();

            string requestOrdenPayment = $"{nameof(CreditoId)}:{CreditoId}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseOrderPayment = null;

            string NumOrden = null;
            try
            {

                var configs = GetConfigs("ApiTokenPROD", "ApiBaseConekta", "ApiUrlOrder");

                var ApiToken = EncryptionService.Decrypt(configs["ApiTokenPROD"]);
                var ApiBase = configs["ApiBaseConekta"];
                var ApiUrl = configs["ApiUrlOrder"];


                Processing = ProcessingOrderPaymentMonto(CreditoId);
                ConektaTarjeta conekta = new ConektaTarjeta(ApiToken, ApiBase, ApiUrl);
                var ResultOrderPayment = conekta.CreateOrderPayment(Processing);
                ResponseOrderPayment = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                {
                    CKCard_TonizedErrorVM Error = JsonConvert.DeserializeObject<CKCard_TonizedErrorVM>(ResponseOrderPayment);
                    var CodeError = Error.details.FirstOrDefault().code;
                    CreateOrderPayment.Success = false;
                    CreateOrderPayment.Message = GetPaymentErrorMessage(CodeError);
                    CreateOrderPayment.Value = null;
                    throw new Exception($"{Resource.ErrorApi} {Resource.Conekta}");

                }

                ResponseOrderPaymentCardTokenVM responseData = JsonConvert.DeserializeObject<ResponseOrderPaymentCardTokenVM>(ResponseOrderPayment);
                NumOrden = responseData.id;

                Cre_ConektaTarjetaOrdenDePago OrdenPago = new Cre_ConektaTarjetaOrdenDePago();
                OrdenPago.AddOrdenDePago(responseData, CreditoId, UserId, true);

                SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                    true, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                    CreditoId.ToString(),
                    NumOrden ?? Resource.NA);

                _CreConektaTarjetaOrdenDePagoRepository.Add(OrdenPago);
                _UnitOfWork.Commit();

                CreateOrderPayment.Message = null;
                CreateOrderPayment.Success = true;
                CreateOrderPayment.Value = new CKCard_TonizedVM(OrdenPago);

                return CreateOrderPayment;

            }
            catch (Exception ex)
            {
                SaveLogs(ex.Message, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                    false, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                    CreditoId.ToString(),
                    NumOrden?.ToString() ?? Resource.NA);

                var message = CreateOrderPayment.Message != null
                              ? CreateOrderPayment.Message
                              : Resource.AnUnexpectedError;

                CreateOrderPayment.Success = false;
                CreateOrderPayment.Value = null;
                CreateOrderPayment.Message = message;
                _UnitOfWork.Commit();

                return CreateOrderPayment;
            }
        }

        public ResponseServiceSuccessVM UpdateDefaultPaymentSource(string CustomerId,string PaymentSourceId, int UserId)
        {
            Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();
            CKCard_UpdateDefaultPaymentSourceVM Processing = null;
            ResponseServiceSuccessVM UpdateDefaultPaymentSource = new ResponseServiceSuccessVM();

            string request = $"{nameof(CustomerId)}:{CustomerId}" +
                $",{nameof(PaymentSourceId)}:{PaymentSourceId}"+
                $",{nameof(UserId)}:{UserId}";
            string Response = null;

            try
            {

                var configs = GetConfigs("ApiTokenPROD", "ApiBaseConekta", "ApiUrlCustomer");

                var ApiToken = EncryptionService.Decrypt(configs["ApiTokenPROD"]);
                var ApiBase = configs["ApiBaseConekta"];
                var ApiUrl = $"{configs["ApiUrlCustomer"]}/{CustomerId}";


                Processing = ProcessingUpdateDefaultPaymentSource(PaymentSourceId);
                ConektaTarjeta conekta = new ConektaTarjeta(ApiToken, ApiBase, ApiUrl);
                var Result = conekta.UpdateDefaultPaymentSource(Processing);
                Response = Result.Content;

                if (!Result.Estatus)
                    throw new Exception($"{Resource.ErrorApi} {Resource.Conekta}");

                SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, request, Response, UserId,
                    true, Cre_TransaccionesConektaTarjeta.SolicitudCambioMetodoPagoDefault,
                    PaymentSourceId.ToString());

                _UnitOfWork.Commit();

                UpdateDefaultPaymentSource.Message = null;
                UpdateDefaultPaymentSource.Success = true;

                return UpdateDefaultPaymentSource;

            }
            catch (Exception ex)
            {
                SaveLogs(ex.Message, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, request, Response, UserId,
                    false, Cre_TransaccionesConektaTarjeta.SolicitudCambioMetodoPagoDefault,
                    PaymentSourceId.ToString());

                var message = UpdateDefaultPaymentSource.Message != null
                              ? UpdateDefaultPaymentSource.Message
                              : Resource.AnUnexpectedError;

                UpdateDefaultPaymentSource.Success = false;
                UpdateDefaultPaymentSource.Message = message;
                _UnitOfWork.Commit();

                return UpdateDefaultPaymentSource;
            }
        }

        public ResponseServiceSuccessVM<CKCard_TonizedVM> AddCardToCustomer(string TokenId, int CreditoId, int UserId)
        {
            var Cliente = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId).Cliente;
            var CustomerConekta = Cliente?.ConektaCliente;

            if (CustomerConekta == null)
            {
                var NewCustomer = AddCardToNewCustomer(TokenId, CreditoId,Cliente.Id, UserId);
            }
            else
            {
                var ExistingCustomer = AddCardToExistingCustomer(TokenId, CreditoId, CustomerConekta.CustomerId, UserId);

            }
            return new ResponseServiceSuccessVM<CKCard_TonizedVM>();
        }
        public ResponseServiceSuccessVM AddCardToNewCustomer(string TokenId, int CreditoId,int ClienteId, int UserId)
        {
            Cre_ConektaTarjetaTransacciones Transaccion = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog LogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog LogResponse = new Cre_ConektaTarjetaLog();
            CKCard_AddCardToCustomerVM Processing = null;
            ResponseServiceSuccessVM CardToNewCustomer = new ResponseServiceSuccessVM();

            string Request = $"{nameof(CreditoId)}:{CreditoId}" +
                $"{nameof(ClienteId)}:{ClienteId}" +
                $"{nameof(TokenId)}:{TokenId}" +
                $",{nameof(UserId)}:{UserId}";
            string Response = null;

            try
            {

                var configs = GetConfigs("ApiTokenPROD", "ApiBaseConekta", "ApiUrlCustomer");

                var ApiToken = EncryptionService.Decrypt(configs["ApiTokenPROD"]);
                var ApiBase = configs["ApiBaseConekta"];
                var ApiUrl = configs["ApiUrlCustomer"];

                Processing = ProcessingAddCardToCustomer(CreditoId, TokenId);
                ConektaTarjeta conekta = new ConektaTarjeta(ApiToken, ApiBase, ApiUrl);
                var ResultOrderPayment = conekta.CreateCustomer(Processing);
                Response = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                    throw new Exception($"{Resource.ErrorApi} {Resource.Conekta}");


                ResponseAddCardCustomerVM responseData = JsonConvert.DeserializeObject<ResponseAddCardCustomerVM>(Response);

                Cre_ConektaClienteTarjetas OrdenPago = new Cre_ConektaClienteTarjetas();
                OrdenPago.AddTarjeta(responseData, ClienteId, UserId);

                SaveLogs(null, LogRequest, LogResponse, Transaccion, Request, Response, UserId,
                    true, Cre_TransaccionesConektaTarjeta.SolicitudCambioMetodoPagoDefault,
                    CreditoId.ToString(),
                    ClienteId.ToString(),
                    TokenId);

                _CreConektaClienteTarjetasRepository.Add(OrdenPago);
                _UnitOfWork.Commit();

                CardToNewCustomer.Message = null;
                CardToNewCustomer.Success = true;

                return CardToNewCustomer;

            }
            catch (Exception ex)
            {
                SaveLogs(ex.Message, LogRequest, LogResponse, Transaccion, Request, Response, UserId,
                    false, Cre_TransaccionesConektaTarjeta.SolicitudCambioMetodoPagoDefault,
                    CreditoId.ToString(),
                    ClienteId.ToString(),
                    TokenId);

                var message = CardToNewCustomer.Message != null
                              ? CardToNewCustomer.Message
                              : Resource.AnUnexpectedError;

                CardToNewCustomer.Success = false;
                CardToNewCustomer.Message = message;

                _UnitOfWork.Commit();

                return CardToNewCustomer;
            }
        }

        public ResponseServiceSuccessVM<CKCard_TonizedVM> AddCardToExistingCustomer(string TokenId, int CreditoId,string CustomerId, int UserId)
        {
            Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();
            PaymentSourceVM Processing = null;
            ResponseServiceSuccessVM<CKCard_TonizedVM> CreateOrderPayment = new ResponseServiceSuccessVM<CKCard_TonizedVM>();

            string requestOrdenPayment = $"{nameof(CreditoId)}:{CreditoId}" +
                $"{nameof(TokenId)}:{TokenId}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseOrderPayment = null;

            string PaymentSourceId = null;
            try
            {

                var configs = GetConfigs("ApiTokenPROD", "ApiBaseConekta", "ApiUrlCustomer");

                var ApiToken = EncryptionService.Decrypt(configs["ApiTokenPROD"]);
                var ApiBase = configs["ApiBaseConekta"];
                var ApiUrl = $"{configs["ApiUrlCustomer"]}/{CustomerId}/payment_sources";

                //Validate = ValidateOrderPaymentTokenized(CreditoId,TokenId);
                //if (Validate == ValidateOrder.TokenUsado)
                //{
                //    CreateOrderPayment.Success = true;
                //    CreateOrderPayment.Message = null;
                //    CreateOrderPayment.Value = GetOrderExistingTokenized(CreditoId, requestOrdenPayment, UserId);
                //    return CreateOrderPayment;
                //}


                Processing = ProcessingAddCardToCustomer(TokenId);
                ConektaTarjeta conekta = new ConektaTarjeta(ApiToken, ApiBase, ApiUrl);
                var ResultOrderPayment = conekta.UpdatePaymentSource(Processing);
                //ResponseOrderPayment = ResultOrderPayment.Content;

                //if (!ResultOrderPayment.Estatus)
                //{
                //    CKCard_TonizedErrorVM Error = JsonConvert.DeserializeObject<CKCard_TonizedErrorVM>(ResponseOrderPayment);
                //    var CodeError = Error.details.FirstOrDefault().code;
                //    CreateOrderPayment.Success = false;
                //    CreateOrderPayment.Message = GetPaymentErrorMessage(CodeError);
                //    CreateOrderPayment.Value = null;
                //    throw new Exception($"{Resource.ErrorApi} {Resource.Conekta}");

                //}
                ResponseOrderPayment = ResultOrderPayment.Content;
                if (!ResultOrderPayment.Estatus)
                    throw new Exception($"{Resource.ErrorApi} {Resource.Conekta}");

                CardToExistingCustomerVM responseData = JsonConvert.DeserializeObject<CardToExistingCustomerVM>(ResponseOrderPayment);
                PaymentSourceId = responseData.id;
                UpdateDefaultPaymentSource(CustomerId, PaymentSourceId, UserId);

                //Cre_ConektaTarjetaOrdenDePago OrdenPago = new Cre_ConektaTarjetaOrdenDePago();
                //OrdenPago.AddOrdenDePago(responseData, CreditoId, UserId, true);

                //SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                //    true, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                //    CreditoId.ToString(),
                //    NumOrden ?? Resource.NA,
                //    TokenId ?? Resource.NA,
                //    MontoCeiling.ToString() ?? Resource.NA);

                //_CreConektaTarjetaOrdenDePagoRepository.Add(OrdenPago);
                //_UnitOfWork.Commit();

                CreateOrderPayment.Message = null;
                CreateOrderPayment.Success = true;
                //CreateOrderPayment.Value = new CKCard_TonizedVM(OrdenPago);

                return CreateOrderPayment;

            }
            catch (Exception ex)
            {
                //    SaveLogs(ex.Message, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                //        false, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                //        CreditoId.ToString(),
                //        NumOrden?.ToString() ?? Resource.NA,
                //        TokenId ?? Resource.NA,
                //        MontoCeiling.ToString() ?? Resource.NA);

                //    var message = CreateOrderPayment.Message != null
                //                  ? CreateOrderPayment.Message
                //                  : Resource.AnUnexpectedError;

                //    CreateOrderPayment.Success = false;
                CreateOrderPayment.Value = null;
                _UnitOfWork.Commit();

                return CreateOrderPayment;
            }
        }

        public ResponseServiceSuccessVM<string> CreateLinkOrderPayment(int CreditoId, decimal Monto, int UserId)
        {
            decimal MontoCeiling = Math.Ceiling(Monto);
            Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
            Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
            Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();
            CKCard_CreateLinkOrderPaymentVM ProcessingOrdenPayment = null;
            ResponseServiceSuccessVM<string> CreateOrderPayment = new ResponseServiceSuccessVM<string>();
            ValidateOrder Validate = ValidateOrder.NULL;

            string requestOrdenPayment = $"{nameof(CreditoId)}:{CreditoId}" +
                $"{nameof(Monto)}:{MontoCeiling}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseOrderPayment = null;

            string NumOrden = null;
            string CheckoutId = null;
            try
            {

                var ApiToken = EncryptionService.Decrypt(_CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBaseConekta = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiUrlOrder = _CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCheckouts").Valor;

                Validate = ValidateOrderPayment(CreditoId, MontoCeiling);
                if (Validate == ValidateOrder.Activa)
                {
                    CreateOrderPayment.Success = true;
                    CreateOrderPayment.Message = string.Empty;
                    CreateOrderPayment.Value = GetOrderExisting(CreditoId, requestOrdenPayment, UserId);
                    return CreateOrderPayment;
                }

                if (Validate == ValidateOrder.Expirada)
                    UpdateToExpiredOrder(CreditoId, UserId);

                ProcessingOrdenPayment = ProcessingLinkOrderPaymentMonto(CreditoId, MontoCeiling);
                ConektaTarjeta conekta = new ConektaTarjeta(ApiToken, ApiBaseConekta, ApiUrlOrder);
                var ResultOrderPayment = conekta.CreateOrderPayment(ProcessingOrdenPayment);
                ResponseOrderPayment = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                    throw new Exception($"{Resource.ErrorApi} {Resource.Conekta}");

                ResponseOrderPaymentCardVM responseData = JsonConvert.DeserializeObject<ResponseOrderPaymentCardVM>(ResponseOrderPayment);
                NumOrden = responseData.id;
                CheckoutId = responseData.checkout.id;

                Cre_ConektaTarjetaOrdenDePago OrdenPago = new Cre_ConektaTarjetaOrdenDePago();
                OrdenPago.AddOrdenDePago(responseData, CreditoId, UserId, true);

                SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                    true, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                    CreditoId.ToString(),
                    NumOrden ?? Resource.NA,
                    CheckoutId ?? Resource.NA,
                    MontoCeiling.ToString() ?? Resource.NA);

                CreateOrderPayment.Message = null;
                CreateOrderPayment.Success = true;
                CreateOrderPayment.Value = responseData.checkout.id;

                _CreConektaTarjetaOrdenDePagoRepository.Add(OrdenPago);
                _UnitOfWork.Commit();
                return CreateOrderPayment;

            }
            catch (Exception ex)
            {
                SaveLogs(ex.Message, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestOrdenPayment, ResponseOrderPayment, UserId,
                    false, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjeta,
                    CreditoId.ToString(),
                    NumOrden.ToString() ?? Resource.NA,
                    CheckoutId ?? Resource.NA,
                    MontoCeiling.ToString() ?? Resource.NA);

                CreateOrderPayment.Message = Resource.InternalServerError;
                CreateOrderPayment.Success = false;
                CreateOrderPayment.Value = null;
                _UnitOfWork.Commit();

                return CreateOrderPayment;
            }
        }
        public ResponseServiceSuccessVM<string> GetPublicKey()
        {
            ResponseServiceSuccessVM<string> Response = new ResponseServiceSuccessVM<string>();

            try
            {
                string PublicKey = EncryptionService.Decrypt(_CreConektaTarjetaConfigRepository.GetSingle(x => x.Nombre == "PublicKey").Valor);
                Response.Message = null;
                Response.Value = PublicKey;
                Response.Success = true;
            }
            catch (Exception)
            {

                Response.Message = Resource.AnUnexpectedError;
                Response.Value = null;
                Response.Success = false;

            }
            return Response;

        }

        public void SaveLogs(string Error, Cre_ConektaTarjetaLog LogRequest, Cre_ConektaTarjetaLog LogResponse, Cre_ConektaTarjetaTransacciones Transacciones, string Request, string Response, int UserId,
            bool Successful, Cre_TransaccionesConektaTarjeta Type, string Referencia1 = null, string Referencia2 = null, string Referencia3 = null, string Referencia4 = null)
        {
            LogRequest.AddLog($"Request:{Request}", UserId);
            LogResponse.AddLog($"Response:{Response},Error:{Error}", UserId);

            Transacciones.AddTransacciones(Referencia1,
                Referencia2, Referencia3,
                Referencia4, Successful, Type, UserId);

            _CreConektaTarjetaLogRepository.Add(LogRequest);
            _CreConektaTarjetaLogRepository.Add(LogResponse);
            _CreConektaTarjetaTransaccionesRepository.Add(Transacciones);
        }
        #endregion

        #region Privates
        private void UpdateToExpiredOrder(int CreditoId, int UserId)
        {
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
            var OrdensValidate = Credito.CreConektaTarjetaOrdenDePago.Where(x => x.Estatus == ConektaEstatusOrdenPagoTarjeta.Activa).ToList();

            foreach (var Orden in OrdensValidate)
            {
                Orden.Estatus = ConektaEstatusOrdenPagoTarjeta.Vencida;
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

        private string GetOrderExisting(int CreditoId, string request, int UserId)
        {
            try
            {
                Cre_ConektaTarjetaTransacciones ConektaTransacciones = new Cre_ConektaTarjetaTransacciones();
                Cre_ConektaTarjetaLog ConektaLogRequest = new Cre_ConektaTarjetaLog();
                Cre_ConektaTarjetaLog ConektaLogResponse = new Cre_ConektaTarjetaLog();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                var OrdenValidate = Credito.CreConektaTarjetaOrdenDePago.Where(x => x.Estatus == ConektaEstatusOrdenPagoTarjeta.Activa).FirstOrDefault();


                SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, request,
                    string.Empty, UserId,
                    true, Cre_TransaccionesConektaTarjeta.SolicitudOrdenPagoTarjetaExistente,
                    CreditoId.ToString());

                _UnitOfWork.Commit();
                return OrdenValidate.CheckoutId;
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
        private ValidateOrder ValidateOrderPayment(int CreditoId, decimal Monto)
        {
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);
            if (Credito == null)
                throw new ArgumentException($"{Resource.NumCredit} {Resource.NotFound}");

            var OrdenValidate = Credito.CreConektaTarjetaOrdenDePago.Where(x => x.Estatus == ConektaEstatusOrdenPagoTarjeta.Activa).FirstOrDefault();
            if (OrdenValidate == null)
                return ValidateOrder.Nueva;

            if (Credito.CreConektaTarjetaOrdenDePago.Any(X => X.Estatus == ConektaEstatusOrdenPagoTarjeta.Activa))
                if (OrdenValidate.FechaVencim <= DateTime.Now)
                    return ValidateOrder.Expirada;

            if (Credito.CreConektaTarjetaOrdenDePago.Any(X => X.Estatus == ConektaEstatusOrdenPagoTarjeta.Activa))
                if (OrdenValidate.Monto != Monto) { return ValidateOrder.Expirada; } else { return ValidateOrder.Activa; }

            return ValidateOrder.Nueva;
        }


        private ConektaEfectivoConfigVM ConfigurationConekta()
        {
            try
            {
                var ExpireDate = _CreParametrosRepository.GetSingle(x => x.Nombre == "HorasVigenciaCheckoutPagoTarjeta" && x.Categoria == "ParametrosGenerales");

                var keysNeeded = new[]
                {
                    "PreAuthorize","Currency","AllowedPaymentMethods","DefaultEmail","Default","Type",
                };

                var configDict = _CreConektaTarjetaConfigRepository
                    .FindBy(c => keysNeeded.Contains(c.Nombre))
                    .ToDictionary(c => c.Nombre, c => c.Valor);

                var conektaConfig = new ConektaEfectivoConfigVM
                {
                    PreAuthorize = configDict.ContainsKey("PreAuthorize") ? bool.Parse(configDict["PreAuthorize"]) : false,
                    Currency = configDict.ContainsKey("Currency") ? configDict["Currency"] : null,
                    AllowedPaymentMethods = configDict.ContainsKey("AllowedPaymentMethods") ? configDict["AllowedPaymentMethods"] : null,
                    DefaultEmail = configDict.ContainsKey("DefaultEmail") ? configDict["DefaultEmail"] : null,
                    Default = configDict.ContainsKey("Default") ? configDict["Default"] : null,
                    Type = configDict.ContainsKey("Type") ? configDict["Type"] : null,
                    ExpireDate = ExpireDate.Valor,
                };

                return conektaConfig;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }
        private CKCardTokenizedConfigVM ConfigurationConektaTokenized()
        {
            try
            {
                var ExpireDate = _CreParametrosRepository.GetSingle(x => x.Nombre == "HorasVigenciaCheckoutPagoTarjeta" && x.Categoria == "ParametrosGenerales");

                var keysNeeded = new[]
                {
                    "Currency","DefaultEmail","Default",
                };

                var configDict = _CreConektaTarjetaConfigRepository
                    .FindBy(c => keysNeeded.Contains(c.Nombre))
                    .ToDictionary(c => c.Nombre, c => c.Valor);

                var conektaConfig = new CKCardTokenizedConfigVM
                {
                    Currency = configDict.ContainsKey("Currency") ? configDict["Currency"] : null,
                    DefaultEmail = configDict.ContainsKey("DefaultEmail") ? configDict["DefaultEmail"] : null,
                    Default = configDict.ContainsKey("Default") ? configDict["Default"] : null,
                };

                return conektaConfig;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        private ConfigLinkOrderPaymentMontoVM ConfigurationLinkOrderPayment()
        {
            try
            {
                var ExpireDate = _CreParametrosRepository.GetSingle(x => x.Nombre == "HorasVigenciaCheckoutPagoTarjeta" && x.Categoria == "ParametrosGenerales");

                var keysNeeded = new[]
                {
                    "Currency","AllowedPaymentMethods","DefaultEmail","Default","TypePaymentLink",
                };

                var configDict = _CreConektaTarjetaConfigRepository
                    .FindBy(c => keysNeeded.Contains(c.Nombre))
                    .ToDictionary(c => c.Nombre, c => c.Valor);

                var conektaConfig = new ConfigLinkOrderPaymentMontoVM
                {
                    Currency = configDict.ContainsKey("Currency") ? configDict["Currency"] : null,
                    AllowedPaymentMethods = configDict.ContainsKey("AllowedPaymentMethods") ? configDict["AllowedPaymentMethods"] : null,
                    DefaultEmail = configDict.ContainsKey("DefaultEmail") ? configDict["DefaultEmail"] : null,
                    Default = configDict.ContainsKey("Default") ? configDict["Default"] : null,
                    Type = configDict.ContainsKey("TypePaymentLink") ? configDict["TypePaymentLink"] : null,

                    ExpireDate = ExpireDate.Valor,
                };

                return conektaConfig;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }
        private ConfigAddCardToCustomerVM ConfigAddCardToCustomer()
        {
            try
            {
                var keysNeeded = new[]
                {
                    "TypePaymentSource","DefaultEmail",
                };

                var configDict = _CreConektaTarjetaConfigRepository
                    .FindBy(c => keysNeeded.Contains(c.Nombre))
                    .ToDictionary(c => c.Nombre, c => c.Valor);

                var conektaConfig = new ConfigAddCardToCustomerVM
                {

                    DefaultEmail = configDict.ContainsKey("DefaultEmail") ? configDict["DefaultEmail"] : null,
                    TypePaymentSource = configDict.ContainsKey("TypePaymentSource") ? configDict["TypePaymentSource"] : null,

                };

                return conektaConfig;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }

        }

        private CKCard_CreateOrderPaymentVM ProcessingOrderPaymentMonto(int CreditoId, decimal Monto)
        {
            try
            {
                var ConfigConekta = ConfigurationConekta();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);

                if (Monto < 3 || Monto > 10000)
                    throw new ArgumentException($"{Resource.TheAmountMustBeGreaterThan} $10 y {Resource.LessThan} $10,000");

                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }

                var Dispositivo = Credito.Dispositivos.FirstOrDefault();
                var order = new CKCard_CreateOrderPaymentVM
                {
                    pre_authorize = ConfigConekta.PreAuthorize,
                    currency = ConfigConekta.Currency,
                    metadata = new MetadataVM
                    {
                        datos_extra = $"CreditoId:{CreditoId}",
                    },
                    checkout = new CKCard_CheckoutVM
                    {
                        allowed_payment_methods = ConfigConekta.AllowedPaymentMethods
                        .Split(',')
                        .Select(x => x.Trim())
                        .ToList(),
                        type = ConfigConekta.Type,
                        name = $"{Resource.Payment} {Resource.Credit} {Credito.Id.ToString("D8")}",
                        expires_at = AddHoursToCurrentDate(int.Parse(ConfigConekta.ExpireDate))

                    },
                    customer_info = new CustomInfoVM
                    {
                        name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                        email = Credito.Cliente.Email ?? ConfigConekta.DefaultEmail,
                        phone = Credito.Cliente.Telefono
                    },
                    line_items = new List<CKCard_LineItemVM>
                    {

                        new CKCard_LineItemVM
                        {
                              brand =Dispositivo.CelMarca,
                              description =Dispositivo.DescripcionPOS,
                              name = ConfigConekta.Default,
                              unit_price = (int)Monto*100,
                              quantity = 1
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
        private CKCard_CreateOrderPayment2VM ProcessingOrderPaymentMonto(int CreditoId)
        {
            try
            {
                var ConfigConekta = ConfigurationConekta();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);


                string Email = Credito.Cliente.Email;
                string xdd = Credito.Cliente?.ConektaCliente?.CustomerId;

                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }

                var Dispositivo = Credito.Dispositivos.FirstOrDefault();
                var order = new CKCard_CreateOrderPayment2VM
                {
                    currency = ConfigConekta.Currency,
                    customer_info = new CustomInfoVM
                    {
                        customer_id = "cus_2zBHT85stYKtHTQXf",
                    },
                    line_items = new List<CKCard_LineItemVM>
                    {

                        new CKCard_LineItemVM
                        {
                              name = ConfigConekta.Default,
                              unit_price = 500,
                              quantity = 1,
                              description =Dispositivo.DescripcionPOS,
                              sku = "SKU"
                        }
                    },
                    charges = new List<ChargeVM>
                    {
                        new ChargeVM
                        {
                            payment_method =  new PaymentMethodVM
                            {
                                type = "default"
                            }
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
        private CKCard_UpdateDefaultPaymentSourceVM ProcessingUpdateDefaultPaymentSource(string PaymentSourceId)
        {
            try
            {
                var PaymentSource = new CKCard_UpdateDefaultPaymentSourceVM
                {
                    default_payment_source_id = PaymentSourceId
                };
                return PaymentSource;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }

        private CKCard_AddCardToCustomerVM ProcessingAddCardToCustomer(int CreditoId, string TokenId)
        {
            try
            {
                var Config = ConfigAddCardToCustomer();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);
                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }

                var CardToCustomer = new CKCard_AddCardToCustomerVM
                {
                    email = Credito.Cliente.Email ?? Config.DefaultEmail,
                    name = Credito.Cliente.NombreCompleto,
                    payment_sources =  new List<PaymentSourceVM> 
                    {
                        new PaymentSourceVM
                        {
                            type = "card",
                            token_id = TokenId,
                        }
                    }
                };
                return CardToCustomer;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }
        private PaymentSourceVM ProcessingAddCardToCustomer(string TokenId)
        {
            try
            {
                var Config = ConfigAddCardToCustomer();



                var PaymentSource = new PaymentSourceVM
                {

                    type = "card",
                    token_id = TokenId,
                };
                return PaymentSource;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }

        private CKCard_CreateRecurringCustomerVM ProcessingCreateRecurringCustomer(int CreditoId)
        {
            try
            {
                var ConfigConekta = ConfigurationCustomerRecurring();
                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);


                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }
                var Customer = new CKCard_CreateRecurringCustomerVM
                {
                    name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                    email = Credito.Cliente.Email ?? ConfigConekta.DefaultEmail,
                    phone = Credito.Cliente.Telefono,
                    custom_reference = $"CreditoId:{CreditoId},{DateTime.Now}",
                    payment_sources = new List<CKEfecRecurringCustomerPaymentSourceVM>
                    {
                        new CKEfecRecurringCustomerPaymentSourceVM
                        {
                            type = ConfigConekta.SPEIRecurrent,
                            expires_at = AddDaysToCurrentDate(int.Parse(ConfigConekta.ExpireDate))
                        }
                    },

                };
                return Customer;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }
        }
        private long AddDaysToCurrentDate(int Days)
        {
            DateTime currentDate = DateTime.Now;

            DateTime newDate = currentDate.AddDays(Days);

            long unixDate = new DateTimeOffset(newDate).ToUnixTimeSeconds();

            return unixDate;
        }

        private CKCard_CreateOrderPaymentWithTokenVM ProcessingOrderPaymentMonto(string TokenId, int CreditoId, decimal Monto)
        {
            try
            {
                var ConfigConekta = ConfigurationConektaTokenized();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);


                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }

                var Dispositivo = Credito.Dispositivos.FirstOrDefault();
                var order = new CKCard_CreateOrderPaymentWithTokenVM
                {
                    currency = ConfigConekta.Currency,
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
                                type = "card",
                                token_id = TokenId
                            }
                        }

                    },
                    customer_info = new CustomInfoVM
                    {
                        name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                        email = Credito.Cliente.Email ?? ConfigConekta.DefaultEmail,
                        phone = Credito.Cliente.Telefono
                    },
                    line_items = new List<LineItemVM>
                    {

                        new LineItemVM
                        {
                              name = ConfigConekta.Default,
                              unit_price = (int)Monto*100,
                              quantity = 1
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

        public Dictionary<string, string> GetConfigs(params string[] nombres)
        {
            var configs = _CreConektaTarjetaConfigRepository
                            .FindBy(x => nombres.Contains(x.Nombre))
                            .ToDictionary(x => x.Nombre, x => x.Valor);

            return configs;
        }

        private CKCard_CreateOrderPaymentWithTokenVM ProcessingOrderPaymentMonto(string TokenId, int CreditoId, decimal Monto, CuotasMensuales MonthlyInstallments)
        {
            try
            {
                var ConfigConekta = ConfigurationConektaTokenized();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);


                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }

                var Dispositivo = Credito.Dispositivos.FirstOrDefault();
                var order = new CKCard_CreateOrderPaymentWithTokenVM
                {
                    currency = ConfigConekta.Currency,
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
                                type = "card",
                                token_id = TokenId,
                                monthly_installments = (int)MonthlyInstallments
                            }
                        }

                    },
                    customer_info = new CustomInfoVM
                    {
                        name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                        email = Credito.Cliente.Email ?? ConfigConekta.DefaultEmail,
                        phone = Credito.Cliente.Telefono
                    },
                    line_items = new List<LineItemVM>
                    {

                        new LineItemVM
                        {
                              name = ConfigConekta.Default,
                              unit_price = (int)Monto*100,
                              quantity = 1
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

        private CKCard_CreateLinkOrderPaymentVM ProcessingLinkOrderPaymentMonto(int CreditoId, decimal Monto)
        {
            try
            {
                var ConfigConekta = ConfigurationLinkOrderPayment();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);

                if (Monto < 10 || Monto > 10000)
                    throw new ArgumentException($"{Resource.TheAmountMustBeGreaterThan} $10 y {Resource.LessThan} $10,000");

                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }

                var Dispositivo = Credito.Dispositivos.FirstOrDefault();
                var order = new CKCard_CreateLinkOrderPaymentVM
                {
                    order_template = new CKCard_OrderTemplateVM
                    {
                        line_items = new List<LineItemVM>
                        {

                            new LineItemVM
                            {
                                name = $"{ Dispositivo.CelMarca} / { Dispositivo.CelModelo}",
                                unit_price = (int)Monto * 100,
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
                    },
                    name = $"{Resource.Payment} {Resource.Credit} {Credito.Id.ToString("D8")}",
                    type = ConfigConekta.Type,
                    recurrent = false,
                    expired_at = AddHoursToCurrentDate(int.Parse(ConfigConekta.ExpireDate)),
                    allowed_payment_methods = ConfigConekta.AllowedPaymentMethods
                        .Split(',')
                        .Select(x => x.Trim())
                        .ToList(),
                    needs_shipping_contact = false,

                };
                return order;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }

        private string GetPaymentErrorMessage(string code)
        {
            switch (code)
            {
                case "conekta.errors.processing.bank.insufficient_funds":
                    return Resource.CardsInsufficientFunds;
                case "conekta.errors.processing.bank.declined":
                    return Resource.CardDeclined;
                case "invalid_expiry_month":
                    return Resource.CardInvalidExpiryMonth;
                case "invalid_expiry_year":
                    return Resource.CardInvalidExpiryYear;
                case "invalid_cvc":
                    return Resource.CardInvalidCVC;
                case "conekta.errors.processing.bank.pick_up_card":
                    return Resource.CardStolen;
                case "expired_card":
                    return Resource.CardExpired;
                case "conekta.errors.processing.bank.over_limit":
                    return Resource.CardOverLimit;
                case "conekta.errors.processing.charge.card_payment.suspicious_behaviour":
                    return Resource.CardSuspiciousBehaviour;
                case "conekta.errors.parameter_validation.charge.blocked_payment_source":
                    return Resource.CardBlockedPaymentSource;
                case "conekta.errors.processing.bank.attempts_over_limit":
                    return Resource.CardAttemptsOverLimit;
                case "conekta.errors.processing.bank.amount_over_limit":
                    return Resource.CardAmountOverLimit;
                case "conekta.errors.processing.bank.invalid_expiration_date":
                    return Resource.CardInvalidExpirationDate;
                case "conekta.errors.processing.bank.call_issuer":
                    return Resource.CardCallIssuer;
                case "tok_test_msi_error":
                    return Resource.TokTestMsiError;
                case "conekta.errors.processing.tokenization.used":
                    return Resource.CardTokenizationUsed;
                case "conekta.errors.parameter_validation.charge.international_card_not_allowed":
                    return Resource.CardNotAllowed;
                case "conekta.errors.parameter_validation.combo.order.currency_type.card.minimum":
                    return $"{Resource.TheAmountMustBeAtLeast} $3.00";
                case "conekta.errors.parameter_validation.combo.order.currency_type.card.maximum":
                    return Resource.CardMaximumAmount;
                case "conekta.errors.processing.bank.invalid_card":
                    return Resource.CardInvalid;
                case "conekta.errors.parameter_validation.amount.charge.card_payment.minimum_six_monthly_installments":
                    return Resource.CardMinimumSixMonthly;
                case "conekta.errors.parameter_validation.amount.charge.card_payment.minimum_three_monthly_installments":
                    return Resource.CardMinimumThreeMonthly;
                case "conekta.errors.parameter_validation.amount.charge.card_payment.minimum_nine_monthly_installments":
                    return Resource.CardMinimumNineMonthly;
                case "conekta.errors.parameter_validation.amount.charge.card_payment.minimum_twelve_monthly_installments":
                    return Resource.CardMinimumTwelveMonthly;
                case "conekta.errors.parameter_validation.amount.charge.card_payment.minimum_eighteen_monthly_installments":
                    return Resource.CardMinimumEighteenMonthly;
                case "conekta.errors.parameter_validation.amount.charge.card_payment.minimum_twenty_four_monthly_installments":
                    return Resource.CardMinimumTwentyFourMonthly;
                case "conekta.errors.parameter_validation.charge.disabled_msi_company":
                    return Resource.CardMSICompany;
                case "conekta.errors.parameter_validation.card.restricted_bank_18_msi_only":
                    return Resource.CardRestrictedBank18MSI;
                case "conekta.errors.parameter_validation.card.forbidden_mcc_sivale":
                    return Resource.CardForbiddenMCC;
                default:
                    return Resource.AnUnexpectedError;
            }
        }
        private CustomerRecurringConfigVM ConfigurationCustomerRecurring()
        {
            try
            {
                var keysNeeded = new[]
                {
                    "SpeiRecurrent","DefaultEmail","ExpireDate",
                };

                var configDict = _CreConektaTarjetaConfigRepository
                    .FindBy(c => keysNeeded.Contains(c.Nombre))
                    .ToDictionary(c => c.Nombre, c => c.Valor);


                var conektaConfig = new CustomerRecurringConfigVM
                {
                    SPEIRecurrent = configDict.ContainsKey("SpeiRecurrent") ? configDict["SpeiRecurrent"] : null,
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
        private ValidateOrder CK_ValidateReference(int CreditoId)
        {
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);
            if (Credito == null)
                throw new ArgumentException($"{Resource.Credit} :{CreditoId} {Resource.NotFound}");

            var ReferenceValidate = Credito.CreConektaTarjetaReferencias.FirstOrDefault(x => x.Activa);
            if (ReferenceValidate == null)
                return ValidateOrder.Nueva;

            if (ReferenceValidate.FechaVencim <= DateTime.Now) { return ValidateOrder.Expirada; } else { return ValidateOrder.Activa; }

        }
        private void UpdateToExpiredReferences(int CreditoId, int UserId)
        {
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
            var ReferencesValidate = Credito.CreConektaTarjetaReferencias.Where(x => x.Activa).ToList();

            foreach (var Reference in ReferencesValidate)
            {
                Reference.Activa = false;
                Reference.Modified_Date = DateTime.Now;
                Reference.Modified_User = UserId;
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

        private CKCard_GetReferenceVM GetCustomerRecurring(int CreditoId, string request, int UserId)
        {
            try
            {
                CKCard_GetReferenceVM GetReference = new CKCard_GetReferenceVM();
                Cre_ConektaTarjetaTransacciones Transaccion = new Cre_ConektaTarjetaTransacciones();
                Cre_ConektaTarjetaLog LogRequest = new Cre_ConektaTarjetaLog();
                Cre_ConektaTarjetaLog LogResponse = new Cre_ConektaTarjetaLog();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                var ReferenceValidate = Credito.CreConektaTarjetaReferencias.OrderByDescending(x => x.Created_Date).FirstOrDefault(x => x.Activa);


                if (ReferenceValidate != null)
                {
                    GetReference.Referencia = ReferenceValidate.Referencia;
                    GetReference.FechaVencim = ReferenceValidate.FechaVencim;
                    GetReference.CustomerId = ReferenceValidate.CustomerId;
                    //GetReference.BBVAConvenio = ReferenceValidate.BBVAConvenio;

                }

                //SaveLogs(LogRequest, LogResponse, request, JsonConvert.SerializeObject(GetReference) ?? _NA, UserId);
                //SaveTransaction(Transaccion, false, Cre_TransaccionesConektaEfectivo.SolicitudCodigoPagoEfectivoExistente, UserId,
                //    CreditoId, null, CreditoId.ToString());

                _UnitOfWork.Commit();

                return GetReference;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region PrivatesClass
        private enum ValidateOrder
        {
            NULL = 0,
            Expirada = 1,
            Activa = 2,
            Nueva = 3,
            EnProcesoPago =4,
            TokenUsado = 5
        }

        private class ConektaEfectivoConfigVM
        {
            public string ExpireDate { get; set; }

            public bool PreAuthorize { get; set; }
            public string Currency { get; set; }

            public string AllowedPaymentMethods { get; set; }
            public string DefaultEmail { get; set; }
            public string Default { get; set; }
            public string Type { get; set; }

        }
        private class CKCardTokenizedConfigVM
        {
            public string Currency { get; set; }

            public string DefaultEmail { get; set; }
            public string Default { get; set; }

        }

        private class ConfigLinkOrderPaymentMontoVM
        {
            public string ExpireDate { get; set; }

            public string Currency { get; set; }

            public string AllowedPaymentMethods { get; set; }
            public string DefaultEmail { get; set; }
            public string Default { get; set; }
            public string Type { get; set; }

        }
        private class ConfigAddCardToCustomerVM
        {
            public string TypePaymentSource { get; set; }

            public string DefaultEmail { get; set; }


        }
        private class CustomerRecurringConfigVM
        {
            public string ExpireDate { get; set; }

            public string SPEIRecurrent { get; set; }
            public string DefaultEmail { get; set; }
        }
        #endregion

    }
}
