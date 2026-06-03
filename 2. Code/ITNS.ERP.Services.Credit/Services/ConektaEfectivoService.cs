using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Helpers.ConektaEfectivo;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.Conekta;
using ITNS.ERP.Services.Credit.ViewModels.ConektaEfectivo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IConektaEfectivoService
    {
        /// <summary>
        ///   Obtiene la referencia de pago en Conekta  asociada a un credito.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM{CKEfec_GetReferenceVM}"/> que indica el resultado de la operación:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: true si la referencia se obtuvo o genero correctamente, false en caso contrario.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje con el resultado de la operación.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Value</c>: Contiene la informacion de la referencia OXXO generada o encontrada.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM<CKEfec_GetReferenceVM> GetReferences(int CreditoId, int UserId);

        /// <summary>
        ///   Obtines las ultimas ordenes creadas en conekta
        /// </summary>
        object GetListOrders(int Limit, int? UserId);

        /// <summary>
        ///   Crea una transaccion y logs   Conekta  con la informacion proporcionada.
        /// </summary>
        void SaveLogs(string Error, Cre_ConektaEfectivoLog LogRequest, Cre_ConektaEfectivoLog LogResponse, Cre_ConektaEfectivoTransacciones Transacciones, string Request, string Response, int UserId,
            bool Successful, Cre_TransaccionesConektaEfectivo Type, string Referencia1 = null, string Referencia2 = null, string Referencia3 = null, string Referencia4 = null);

        /// <summary>
        ///   Agrega registros de Logs Conekta al contexto para su despues guardarlos.
        /// </summary>
        void SaveLogs(Cre_ConektaEfectivoLog LogRequest, Cre_ConektaEfectivoLog LogResponse, string Request, string Response, int UserId, string Error = null);

        /// <summary>
        ///   Agrega registros de Transacciones  Conekta al contexto para su despues guardarlos.
        /// </summary>
        void SaveTransaction(Cre_ConektaEfectivoTransacciones Transaccion, bool Exitoso, Cre_TransaccionesConektaEfectivo Tipo, int UserId
            , int? CreditoId = null, decimal? Monto = null, string Ref1 = null, string Ref2 = null, string Ref3 = null
            , string Ref4 = null);

        /// <summary>
        ///   Crea una transaccion  Conekta  con la informacion proporcionada.
        /// </summary>
        ResponseServiceSuccessVM<int?> CreateTransaction(bool Exitoso, Cre_TransaccionesConektaEfectivo Tipo, int UserId
            , int? CreditoId = null, decimal? Monto = null, string Ref1 = null, string Ref2 = null, string Ref3 = null
            , string Ref4 = null);
        object GetCustomer(string CustomerId, int? UserId);

    }
    public class ConektaEfectivoService : IConektaEfectivoService
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_ConektaEfectivoConfig> _CreConektaEfectivoConfigRepository;
        private readonly IEntityBaseRepository<Cre_ConektaEfectivoLog> _CreConektaEfectivoLogRepository;
        private readonly IEntityBaseRepository<Cre_ConektaEfectivoTransacciones> _CreConektaEfectivoTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_ConektaEfectivoOrdenDePago> _CreConektaEfectivoOrdenDePagoRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<Cre_ConektaEfectivoReferencias> _CreConektaEfectivoReferenciasRepository;

        private static string _NA = Resource.NA;

        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor
        public ConektaEfectivoService(
              IEntityBaseRepository<Cre_ConektaEfectivoConfig> CreConektaEfectivoConfigRepository
            , IEntityBaseRepository<Cre_ConektaEfectivoLog> CreConektaEfectivoLogRepository
            , IEntityBaseRepository<Cre_ConektaEfectivoTransacciones> CreConektaEfectivoTransaccionesRepository
            , IEntityBaseRepository<Cre_ConektaEfectivoOrdenDePago> CreConektaEfectivoOrdenDePagoRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<Cre_ConektaEfectivoReferencias> CreConektaEfectivoReferenciasRepository
            , IUnitOfWork unitOfWork)
        {
            _CreConektaEfectivoConfigRepository = CreConektaEfectivoConfigRepository;
            _CreConektaEfectivoLogRepository = CreConektaEfectivoLogRepository;
            _CreConektaEfectivoTransaccionesRepository = CreConektaEfectivoTransaccionesRepository;
            _CreConektaEfectivoOrdenDePagoRepository = CreConektaEfectivoOrdenDePagoRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreConektaEfectivoReferenciasRepository = CreConektaEfectivoReferenciasRepository;
            _UnitOfWork = unitOfWork;
        }
        #endregion

        #region Actions
        public ResponseServiceSuccessVM<CKEfec_GetReferenceVM> GetReferences(int CreditoId, int UserId)
        {
            Cre_ConektaEfectivoTransacciones ConektaTransacciones = new Cre_ConektaEfectivoTransacciones();
            Cre_ConektaEfectivoLog ConektaLogRequest = new Cre_ConektaEfectivoLog();
            Cre_ConektaEfectivoLog ConektaLogResponse = new Cre_ConektaEfectivoLog();
            CKEfec_CreateRecurringCustomerVM ProcessingCustomerRecurrings = null;
            ResponseServiceSuccessVM<CKEfec_GetReferenceVM> CreateReference = new ResponseServiceSuccessVM<CKEfec_GetReferenceVM>();
            ValidateReference Validate = ValidateReference.NULL;

            string requestCustomerRecurring = $"{nameof(CreditoId)}:{CreditoId}" +
                $",{nameof(UserId)}:{UserId}";
            string ResponseCustomerRecurring = null;
            string NumReference = null;
            DateTime? ExpireAt = null;
            try
            {

                var ApiToken = EncryptionService.Decrypt(_CreConektaEfectivoConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBaseConekta = _CreConektaEfectivoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiUrlOrder = _CreConektaEfectivoConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCustomers").Valor;

                Validate = CK_ValidateReference(CreditoId);
                if (Validate == ValidateReference.Activa)
                {
                    CreateReference.Success = true;
                    CreateReference.Message =null;
                    CreateReference.Value = GetCustomerRecurring(CreditoId, requestCustomerRecurring, UserId);
                    return CreateReference;
                }

                if (Validate == ValidateReference.Expirada)
                    UpdateToExpiredReferences(CreditoId, UserId);

                ProcessingCustomerRecurrings = ProcessingCreateRecurringCustomer(CreditoId);
                ConektaEfectivo conekta = new ConektaEfectivo(ApiToken, ApiBaseConekta, ApiUrlOrder);
                var ResultOrderPayment = conekta.CreateCustomerRecurring(ProcessingCustomerRecurrings);
                ResponseCustomerRecurring = ResultOrderPayment.Content;

                if (!ResultOrderPayment.Estatus)
                    throw new Exception($"{Resource.Error} {Resource.Query} {Resource.Conekta}");

                CKEfec_ResponsePayRecurringCustomerVM responseData = JsonConvert.DeserializeObject<CKEfec_ResponsePayRecurringCustomerVM>(ResponseCustomerRecurring);

                NumReference = responseData.payment_sources.data.FirstOrDefault().reference;
                ExpireAt = Utilities.UnixTimeStampToDateTime(responseData.payment_sources.data.FirstOrDefault().expires_at);

                Cre_ConektaEfectivoReferencias Referencias = new Cre_ConektaEfectivoReferencias();
                Referencias.AddReferencia(CreditoId, responseData, UserId);

                SaveLogs(ConektaLogRequest, ConektaLogResponse, requestCustomerRecurring, ResponseCustomerRecurring, UserId);
                SaveTransaction(ConektaTransacciones,true, Cre_TransaccionesConektaEfectivo.SolicitudCodigoPagoEfectivo, UserId, 
                    CreditoId,null, CreditoId.ToString(), NumReference ?? _NA, ExpireAt?.ToString()??_NA);


                CreateReference.Message = null;
                CreateReference.Success = true;
                CreateReference.Value = new CKEfec_GetReferenceVM (responseData);

                _CreConektaEfectivoReferenciasRepository.Add(Referencias);
                _UnitOfWork.Commit();
                return CreateReference;

            }
            catch (Exception ex)
            {
                SaveLogs(ConektaLogRequest, ConektaLogResponse, requestCustomerRecurring, ResponseCustomerRecurring, UserId, ex.Message);
                SaveTransaction(ConektaTransacciones, false, Cre_TransaccionesConektaEfectivo.SolicitudCodigoPagoEfectivo, UserId,
                    CreditoId, null,CreditoId.ToString(), NumReference ?? _NA, ExpireAt?.ToString() ?? _NA);

                CreateReference.Message = Resource.AnUnexpectedError;
                CreateReference.Success = false;
                CreateReference.Value = null;
                _UnitOfWork.Commit();

                return CreateReference;
            }
        }

        public object GetListOrders(int Limit, int? UserId)
        {
            Cre_ConektaEfectivoTransacciones ConektaTransacciones = new Cre_ConektaEfectivoTransacciones();
            Cre_ConektaEfectivoLog ConektaLogRequest = new Cre_ConektaEfectivoLog();
            Cre_ConektaEfectivoLog ConektaLogResponse = new Cre_ConektaEfectivoLog();


            string requestListOrders = $"{nameof(Limit)}:{Limit}" +
            $",{nameof(UserId)}:{UserId}";
            string ResponseListOrders = null;

            try
            {

                var ApiUrlOrder = _CreConektaEfectivoConfigRepository.GetSingle(x => x.Nombre == "ApiUrlOrder").Valor;
                var ApiBaseDigitalFemsa = _CreConektaEfectivoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenPROD = EncryptionService.Decrypt(_CreConektaEfectivoConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);

                Conekta conekta = new Conekta(ApiTokenPROD, ApiBaseDigitalFemsa, GetUrlListOrders(ApiUrlOrder, Limit));
                var ResultListOrders = conekta.GetOrder(null);
                ResponseListOrders = ResultListOrders.Content;

                if (!ResultListOrders.Estatus)
                    throw new Exception("Error Consulta Conekta");

                ConektaGetListOrdersVM ResponseData = JsonConvert.DeserializeObject<ConektaGetListOrdersVM>(ResponseListOrders);


                SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestListOrders, " ", UserId.Value,
                    true, Cre_TransaccionesConektaEfectivo.SolicitarOrdenes,
                    Limit.ToString(),
                    null,
                    null,
                    null);
                _UnitOfWork.Commit();
                return ResponseData;

            }
            catch (Exception ex)
            {
                try
                {
                    if (requestListOrders != null)
                    {

                        SaveLogs(ex.Message, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, requestListOrders, " ", UserId.Value,
                            false, Cre_TransaccionesConektaEfectivo.SolicitarOrdenes,
                            Limit.ToString(),
                            null,
                            null,
                            null);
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

        public object GetCustomer(string CustomerId, int? UserId)
        {
            Cre_ConektaEfectivoTransacciones ConektaTransacciones = new Cre_ConektaEfectivoTransacciones();
            Cre_ConektaEfectivoLog ConektaLogRequest = new Cre_ConektaEfectivoLog();
            Cre_ConektaEfectivoLog ConektaLogResponse = new Cre_ConektaEfectivoLog();


            string request = $"{nameof(CustomerId)}:{CustomerId}" +
            $",{nameof(UserId)}:{UserId}";
            string Response = null;

            try
            {

                var ApiUrlCustomer = _CreConektaEfectivoConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCustomers").Valor;
                var ApiBaseDigitalFemsa = _CreConektaEfectivoConfigRepository.GetSingle(x => x.Nombre == "ApiBaseConekta").Valor;
                var ApiTokenPROD = EncryptionService.Decrypt(_CreConektaEfectivoConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);

                Conekta conekta = new Conekta(ApiTokenPROD, ApiBaseDigitalFemsa, GetCustormerById(ApiUrlCustomer, CustomerId));
                var ResultCustomer = conekta.GetOrder(null);
                Response = ResultCustomer.Content;

                if (!ResultCustomer.Estatus)
                    throw new Exception("Error Consulta Conekta");

                ConektaGetListOrdersVM ResponseData = JsonConvert.DeserializeObject<ConektaGetListOrdersVM>(Response);


                SaveLogs(null, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, request, " ", UserId.Value,
                    true, Cre_TransaccionesConektaEfectivo.SolicitarOrdenes,
                    CustomerId,
                    null,
                    null,
                    null);
                _UnitOfWork.Commit();
                return ResponseData;

            }
            catch (Exception ex)
            {
                try
                {
                    if (request != null)
                    {

                        SaveLogs(ex.Message, ConektaLogRequest, ConektaLogResponse, ConektaTransacciones, request, " ", UserId.Value,
                            false, Cre_TransaccionesConektaEfectivo.SolicitarOrdenes,
                            CustomerId,
                            null,
                            null,
                            null);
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

        #region Save Logs and Transactions
        public void SaveLogs(string Error, Cre_ConektaEfectivoLog LogRequest, Cre_ConektaEfectivoLog LogResponse, Cre_ConektaEfectivoTransacciones Transacciones, string Request, string Response, int UserId,
        bool Successful, Cre_TransaccionesConektaEfectivo Type, string Referencia1 = null, string Referencia2 = null, string Referencia3 = null, string Referencia4 = null)
        {
            LogRequest.AddLog($"Request:{Request}", UserId);
            LogResponse.AddLog($"Response:{Response},Error:{Error}", UserId);

            Transacciones.AddTransacciones(Referencia1,
                Referencia2, Referencia3,
                Referencia4, Successful, Type, UserId);

            _CreConektaEfectivoLogRepository.Add(LogRequest);
            _CreConektaEfectivoLogRepository.Add(LogResponse);
            _CreConektaEfectivoTransaccionesRepository.Add(Transacciones);
        }

        public void SaveLogs(Cre_ConektaEfectivoLog LogRequest, Cre_ConektaEfectivoLog LogResponse, string Request, string Response, int UserId, string Error = null)
        {
            LogRequest.AddLog($"Request:{Request}", UserId);
            LogResponse.AddLog($"Response:{Response},Error:{Error}", UserId);

            _CreConektaEfectivoLogRepository.Add(LogRequest);
            _CreConektaEfectivoLogRepository.Add(LogResponse);
        }

        public void SaveTransaction(Cre_ConektaEfectivoTransacciones Transaccion, bool Exitoso, Cre_TransaccionesConektaEfectivo Tipo, int UserId
            , int? CreditoId = null, decimal? Monto = null, string Ref1 = null, string Ref2 = null, string Ref3 = null
            , string Ref4 = null)
        {
            Transaccion.AddTransacciones(Ref1, Ref2,
                Ref3, Ref4, Exitoso, Tipo, UserId, CreditoId,Monto);

            _CreConektaEfectivoTransaccionesRepository.Add(Transaccion);
        }

        public ResponseServiceSuccessVM<int?> CreateTransaction(bool Exitoso, Cre_TransaccionesConektaEfectivo Tipo, int UserId
            , int? CreditoId = null, decimal? Monto = null, string Ref1 = null, string Ref2 = null, string Ref3 = null
            , string Ref4 = null)
        {
            ResponseServiceSuccessVM<int?> Response = new ResponseServiceSuccessVM<int?>();
            Cre_ConektaEfectivoTransacciones Transaccion = new Cre_ConektaEfectivoTransacciones();
            try
            {
                Transaccion.AddTransacciones(Ref1, Ref2,
                    Ref3, Ref4, Exitoso, Tipo, UserId, CreditoId,Monto);

                _CreConektaEfectivoTransaccionesRepository.Add(Transaccion);
                _UnitOfWork.Commit();
                Response.Success = true;
                Response.Message = null;
                Response.Value = Transaccion.Id;
                return Response;
            }
            catch (Exception ex)
            {
                Response.Success = false;
                Response.Message = ex.Message;
                Response.Value = null;

                return Response;
            }
        }

        #endregion

        #region Privates
        private string GetUrlListOrders(string URL, int Limit)
        {
            return $"{URL}?limit={Limit}";
        }
        private string GetCustormerById(string URL, string CustomerId)
        {
            return $"{URL}/{CustomerId}";
        }
        private CKEfec_CreateRecurringCustomerVM ProcessingCreateRecurringCustomer(int CreditoId)
        {
            try
            {
                var ConfigConekta = ConfigurationConekta();
                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);


                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }
                var Customer = new CKEfec_CreateRecurringCustomerVM
                {
                    name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                    email = Credito.Cliente.Email ?? ConfigConekta.DefaultEmail,
                    phone = Credito.Cliente.Telefono,
                    custom_reference = $"CreditoId:{CreditoId},{DateTime.Now}",
                    payment_sources = new List<CKEfecRecurringCustomerPaymentSourceVM>
                    {
                        new CKEfecRecurringCustomerPaymentSourceVM
                        {
                            type = ConfigConekta.CashRecurrent,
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

        private ValidateReference CK_ValidateReference(int CreditoId)
        {
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);
            if (Credito == null)
                throw new ArgumentException($"{Resource.Credit} :{CreditoId} {Resource.NotFound}");

            var ReferenceValidate = Credito.CreConektaEfectivoReferencias.FirstOrDefault(x => x.Activa);
            if (ReferenceValidate == null)
                return ValidateReference.Nueva;

            if (ReferenceValidate.FechaVencim <= DateTime.Now) { return ValidateReference.Expirada; } else { return ValidateReference.Activa; }

        }
        private CKEfec_GetReferenceVM GetCustomerRecurring(int CreditoId, string request, int UserId)
        {
            try
            {
                CKEfec_GetReferenceVM GetReference = new CKEfec_GetReferenceVM();
                Cre_ConektaEfectivoTransacciones Transaccion = new Cre_ConektaEfectivoTransacciones();
                Cre_ConektaEfectivoLog LogRequest = new Cre_ConektaEfectivoLog();
                Cre_ConektaEfectivoLog LogResponse = new Cre_ConektaEfectivoLog();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                var ReferenceValidate = Credito.CreConektaEfectivoReferencias.OrderByDescending(x => x.Created_Date).FirstOrDefault(x => x.Activa);


                if (ReferenceValidate != null)
                {
                    GetReference.Referencia = ReferenceValidate.Referencia;
                    GetReference.FechaVencim = ReferenceValidate.FechaVencim;
                    GetReference.CustomerId = ReferenceValidate.CustomerId;
                    GetReference.BBVAConvenio = ReferenceValidate.BBVAConvenio;

                }

                SaveLogs(LogRequest, LogResponse, request, JsonConvert.SerializeObject(GetReference) ?? _NA, UserId);
                SaveTransaction(Transaccion, false, Cre_TransaccionesConektaEfectivo.SolicitudCodigoPagoEfectivoExistente, UserId,
                    CreditoId,null, CreditoId.ToString());
                
                _UnitOfWork.Commit();

                return GetReference;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        private void UpdateToExpiredReferences(int CreditoId, int UserId)
        {
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
            var ReferencesValidate = Credito.CreConektaEfectivoReferencias.Where(x => x.Activa).ToList();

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

        private CustomerRecurringConfigVM ConfigurationConekta()
        {
            try
            {
                var keysNeeded = new[]
                {
                    "CashRecurrent","DefaultEmail","ExpireDate",
                };

                var configDict = _CreConektaEfectivoConfigRepository
                    .FindBy(c => keysNeeded.Contains(c.Nombre))
                    .ToDictionary(c => c.Nombre, c => c.Valor);

                var ExpireDate = _CreParametrosRepository.GetSingle(x => x.Nombre == "HorasVigenciaCodigoBarrasPago" && x.Categoria == "ParametrosGenerales");

                var conektaConfig = new CustomerRecurringConfigVM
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
        private long AddDaysToCurrentDate(int Days)
        {
            DateTime currentDate = DateTime.Now;

            DateTime newDate = currentDate.AddDays(Days);

            long unixDate = new DateTimeOffset(newDate).ToUnixTimeSeconds();

            return unixDate;
        }

        private enum ValidateReference
        {
            Expirada = 1,
            Activa = 2,
            Nueva = 3,
            NULL = 4

        }
        #endregion

        #region PrivatesClass
        private class CustomerRecurringConfigVM
        {
            public string ExpireDate { get; set; }

            public string CashRecurrent { get; set; }
            public string DefaultEmail { get; set; }
        }
        #endregion

    }
}
