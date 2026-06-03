using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.OXXOPay;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Helpers.OXXOPay;
using ITNS.ERP.Services.Credit.ViewModels;
using ITNS.ERP.Services.Credit.ViewModels.OXXOPay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IOXXOPayService
    {
        /// <summary>
        ///   Obtiene la referencia de pago en OXXO Pay asociada a un credito.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM{OXXOPayGetReferenceVM}"/> que indica el resultado de la operación:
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
        ResponseServiceSuccessVM<OXXOPayGetReferenceVM> GetReferenceOXXO(int CreditoId, int UserId);
        ResponseServiceSuccessVM<OXXOPayGetReferenceVM> GetReferenceOXXO(ERPContext _context, int CreditoId, int UserId);

        /// <summary>
        ///   Registra un nuevo WebHook en OXXOPay.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operacion:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: true si el WebHook se creo correctamente, false en caso contrario.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje con el resultado de la operacion.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM CreateWebHooks(string Url, int UserId);

        /// <summary>
        ///    Obtiene la lista de WebHooks registrados en OXXO Pay
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operacion:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: true si se obtuvieron los WebHooks correctamente, false en caso contrario.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje con el resultado de la operacion.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM<OXXOPayGetWebHookVM> GetWebHooks(int UserId);

        /// <summary>
        ///   Actualiza la configuracion de un WebHook existente en OXXO Pay.
        /// </summary>
        /// <returns>
        ///   Un objeto <see cref="ResponseServiceSuccessVM"/> que indica el resultado de la operacion:
        ///   <list type="bullet">
        ///     <item>
        ///       <description><c>Success</c>: true si la actualizacion se realizo correctamente, falso en caso contrario.</description>
        ///     </item>
        ///     <item>
        ///       <description><c>Message</c>: Mensaje con el resultado de la operacion.</description>
        ///     </item>
        ///   </list>
        /// </returns>
        ResponseServiceSuccessVM UpdateWebHooks(string WebHookId, string Url, List<string> Events, int UserId);

        /// <summary>
        ///   Agrega registros de Logs OXXO Pay al contexto para su despues guardarlos.
        /// </summary>
        void SaveLogs(Cre_OXXOPayLog LogRequest, Cre_OXXOPayLog LogResponse, string Request, string Response, int UserId, string Error = null);

        /// <summary>
        ///   Agrega registros de Transacciones  OXXO Pay al contexto para su despues guardarlos.
        /// </summary>
        void SaveTransaction(Cre_OXXOPayTransacciones Transaccion, Cre_TipoTransaccionesOXXOPay Tipo,
            Cre_EstatusTransaccionesOXXOPay Estatus, Cre_ActivoTransaccionesOXXOPay Activo, int UserId
            , int? CreditoId = null, decimal? Monto = null, string Ref1 = null, string Ref2 = null, string Ref3 = null
            , string Ref4 = null);

        /// <summary>
        ///   Crea una transaccion  OXXO Pay con la informacion proporcionada.
        /// </summary>
        ResponseServiceSuccessVM<int?> CreateTransaction(Cre_TipoTransaccionesOXXOPay Tipo,
            Cre_EstatusTransaccionesOXXOPay Estatus, Cre_ActivoTransaccionesOXXOPay Activo, int UserId
            , int? CreditoId = null, decimal? Monto = null, string Ref1 = null, string Ref2 = null, string Ref3 = null
            , string Ref4 = null);
    }
    public class OXXOPayService : IOXXOPayService
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_OXXOPayTransacciones> _CreOXXOPayTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_OXXOPayLog> _CreOXXOPayLogRepository;
        private readonly IEntityBaseRepository<Cre_OXXOPayConfig> _CreOXXOPayConfigRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<Cre_OXXOPayReferencias> _CreOXXOPayReferenciasRepository;

        private static string _NA = Resource.NA;
        private static string _ErrorQueryOXXOPay = $"{Resource.Error} {Resource.Query} {Resource.OXXOPay}";


        protected readonly IUnitOfWork _UnitOfWork;

        #endregion

        #region Constructor
        public OXXOPayService(
              IEntityBaseRepository<Cre_OXXOPayTransacciones> CreOXXOPayTransaccionesRepository
            , IEntityBaseRepository<Cre_OXXOPayLog> CreOXXOPayLogRepository
            , IEntityBaseRepository<Cre_OXXOPayConfig> CreOXXOPayConfigRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<Cre_OXXOPayReferencias> CreOXXOPayReferenciasRepository
            , IUnitOfWork unitOfWork)
        {
            _CreOXXOPayTransaccionesRepository = CreOXXOPayTransaccionesRepository;
            _CreOXXOPayLogRepository = CreOXXOPayLogRepository;
            _CreOXXOPayConfigRepository = CreOXXOPayConfigRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _CreOXXOPayReferenciasRepository = CreOXXOPayReferenciasRepository;
            _UnitOfWork = unitOfWork;
        }

        public OXXOPayService()
        {

        }
        #endregion

        #region Actions
        public ResponseServiceSuccessVM<OXXOPayGetReferenceVM> GetReferenceOXXO(int CreditoId, int UserId)
        {
            Cre_OXXOPayTransacciones Transaccion = new Cre_OXXOPayTransacciones();
            Cre_OXXOPayLog LogRequest = new Cre_OXXOPayLog();
            Cre_OXXOPayLog LogResponse = new Cre_OXXOPayLog();
            OXXOPayCreateRecurringCustomerVM ProcessingCustomerRecurrings = null;
            ResponseServiceSuccessVM<OXXOPayGetReferenceVM> CreateCustomerRecurring = new ResponseServiceSuccessVM<OXXOPayGetReferenceVM>();

            ValidateReference Validate = ValidateReference.NULL;

            string requestCustomerRecurring = $"{nameof(CreditoId)}:{CreditoId}" +
                $",{nameof(UserId)}:{UserId}";

            string ResponseCustomerRecurring = null;
            string NumReference = null;
            DateTime? ExpireAt = null;
            string CustomerId = null;

            try
            {

                var ApiToken = EncryptionService.Decrypt(_CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBase = _CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlCustomers = _CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiUrlCustomers").Valor;

                Validate = ValidateReferenceOXXO(CreditoId);
                if (Validate == ValidateReference.Activa)
                {
                    CreateCustomerRecurring.Success = true;
                    CreateCustomerRecurring.Message = string.Empty;
                    CreateCustomerRecurring.Value = GetCustomerRecurring(CreditoId, requestCustomerRecurring, UserId);
                    return CreateCustomerRecurring;
                }


                if (Validate == ValidateReference.Expirada)
                    UpdateToExpiredReferences(CreditoId, UserId);

                ProcessingCustomerRecurrings = ProcessingCustomerRecurring(CreditoId);
                OXXOPay OXXOPay = new OXXOPay(ApiToken, ApiBase, ApiUrlCustomers);
                var ResultCustomerRecurring = OXXOPay.CreateCustomerRecurring(ProcessingCustomerRecurrings);
                ResponseCustomerRecurring = ResultCustomerRecurring.Content;

                if (!ResultCustomerRecurring.Estatus)
                    throw new Exception(_ErrorQueryOXXOPay);

                ResponseOXXOPayRecurringCustomerVM responseData = JsonConvert.DeserializeObject<ResponseOXXOPayRecurringCustomerVM>(ResponseCustomerRecurring);

                NumReference = responseData.payment_sources.data.FirstOrDefault().reference;
                ExpireAt = Utilities.UnixTimeStampToDateTime(responseData.payment_sources.data.FirstOrDefault().expires_at);
                CustomerId = responseData.id;

                Cre_OXXOPayReferencias Referencias = new Cre_OXXOPayReferencias();
                Referencias.AddOXXOPayReferencia(CreditoId, NumReference, ExpireAt.Value, CustomerId, UserId);

                SaveLogs(LogRequest, LogResponse, requestCustomerRecurring, ResponseCustomerRecurring, UserId);
                SaveTransaction(Transaccion, Cre_TipoTransaccionesOXXOPay.SolicitudReferenciaOXXO, Cre_EstatusTransaccionesOXXOPay.Exitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, CreditoId, null, NumReference, ExpireAt.ToString(), CustomerId);


                CreateCustomerRecurring.Message = null;
                CreateCustomerRecurring.Success = true;
                CreateCustomerRecurring.Value = new OXXOPayGetReferenceVM { Referencia = NumReference, FechaVencim = ExpireAt,OXXOPayCustomerId  = CustomerId };

                _CreOXXOPayReferenciasRepository.Add(Referencias);
                _UnitOfWork.Commit();
                return CreateCustomerRecurring;

            }
            catch (Exception ex)
            {
                SaveLogs(LogRequest, LogResponse, requestCustomerRecurring, ResponseCustomerRecurring, UserId);
                SaveTransaction(Transaccion, Cre_TipoTransaccionesOXXOPay.SolicitudReferenciaOXXO, Cre_EstatusTransaccionesOXXOPay.NoExitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, CreditoId, null, NumReference, ExpireAt?.ToString()??_NA, CustomerId??_NA);

                CreateCustomerRecurring.Message = Resource.InternalServerError;
                CreateCustomerRecurring.Success = false;
                CreateCustomerRecurring.Value = null;
                _UnitOfWork.Commit();

                return CreateCustomerRecurring;
            }
        }
        public ResponseServiceSuccessVM<OXXOPayGetReferenceVM> GetReferenceOXXO(ERPContext _context,int CreditoId, int UserId)
        {
            Cre_OXXOPayTransacciones Transaccion = new Cre_OXXOPayTransacciones();
            Cre_OXXOPayLog LogRequest = new Cre_OXXOPayLog();
            Cre_OXXOPayLog LogResponse = new Cre_OXXOPayLog();
            OXXOPayCreateRecurringCustomerVM ProcessingCustomerRecurrings = null;
            ResponseServiceSuccessVM<OXXOPayGetReferenceVM> CreateCustomerRecurring = new ResponseServiceSuccessVM<OXXOPayGetReferenceVM>();

            ValidateReference Validate = ValidateReference.NULL;

            string requestCustomerRecurring = $"{nameof(CreditoId)}:{CreditoId}" +
                $",{nameof(UserId)}:{UserId}";

            string ResponseCustomerRecurring = null;
            string NumReference = null;
            DateTime? ExpireAt = null;
            string CustomerId = null;

            try
            {

                var ApiToken = EncryptionService.Decrypt(_context.Cre_OXXOPayConfig.FirstOrDefault(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBase = _context.Cre_OXXOPayConfig.FirstOrDefault(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlCustomers = _context.Cre_OXXOPayConfig.FirstOrDefault(x => x.Nombre == "ApiUrlCustomers").Valor;

                Validate = ValidateReferenceOXXO(_context, CreditoId);
                if (Validate == ValidateReference.Activa)
                {
                    CreateCustomerRecurring.Success = true;
                    CreateCustomerRecurring.Message = string.Empty;
                    CreateCustomerRecurring.Value = GetCustomerRecurring(_context,CreditoId, requestCustomerRecurring, UserId);
                    return CreateCustomerRecurring;
                }


                if (Validate == ValidateReference.Expirada)
                    UpdateToExpiredReferences(_context,CreditoId, UserId);

                ProcessingCustomerRecurrings = ProcessingCustomerRecurring(_context,CreditoId);
                OXXOPay OXXOPay = new OXXOPay(ApiToken, ApiBase, ApiUrlCustomers);
                var ResultCustomerRecurring = OXXOPay.CreateCustomerRecurring(ProcessingCustomerRecurrings);
                ResponseCustomerRecurring = ResultCustomerRecurring.Content;

                if (!ResultCustomerRecurring.Estatus)
                    throw new Exception(_ErrorQueryOXXOPay);

                ResponseOXXOPayRecurringCustomerVM responseData = JsonConvert.DeserializeObject<ResponseOXXOPayRecurringCustomerVM>(ResponseCustomerRecurring);

                NumReference = responseData.payment_sources.data.FirstOrDefault().reference;
                ExpireAt = Utilities.UnixTimeStampToDateTime(responseData.payment_sources.data.FirstOrDefault().expires_at);
                CustomerId = responseData.id;

                Cre_OXXOPayReferencias Referencias = new Cre_OXXOPayReferencias();
                Referencias.AddOXXOPayReferencia(CreditoId, NumReference, ExpireAt.Value, CustomerId, UserId);

                SaveLogs(_context, LogRequest, LogResponse, requestCustomerRecurring, ResponseCustomerRecurring, UserId);
                SaveTransaction(_context, Transaccion, Cre_TipoTransaccionesOXXOPay.SolicitudReferenciaOXXO, Cre_EstatusTransaccionesOXXOPay.Exitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, CreditoId, null, NumReference, ExpireAt.ToString(), CustomerId);


                CreateCustomerRecurring.Message = null;
                CreateCustomerRecurring.Success = true;
                CreateCustomerRecurring.Value = new OXXOPayGetReferenceVM { Referencia = NumReference, FechaVencim = ExpireAt, OXXOPayCustomerId = CustomerId };

                _context.Cre_OXXOPayReferencias.Add(Referencias);
                _context.SaveChanges();
                return CreateCustomerRecurring;

            }
            catch (Exception ex)
            {
                SaveLogs(_context,LogRequest, LogResponse, requestCustomerRecurring, ResponseCustomerRecurring, UserId);
                SaveTransaction(_context, Transaccion, Cre_TipoTransaccionesOXXOPay.SolicitudReferenciaOXXO, Cre_EstatusTransaccionesOXXOPay.NoExitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, CreditoId, null, NumReference, ExpireAt?.ToString() ?? _NA, CustomerId ?? _NA);

                CreateCustomerRecurring.Message = Resource.InternalServerError;
                CreateCustomerRecurring.Success = false;
                CreateCustomerRecurring.Value = null;
                _context.SaveChanges();

                return CreateCustomerRecurring;
            }
        }

        public ResponseServiceSuccessVM<OXXOPayGetWebHookVM> GetWebHooks(int UserId)
        {
            Cre_OXXOPayTransacciones Transaccion = new Cre_OXXOPayTransacciones();
            Cre_OXXOPayLog LogRequest = new Cre_OXXOPayLog();
            Cre_OXXOPayLog LogResponse = new Cre_OXXOPayLog();
            ResponseServiceSuccessVM<OXXOPayGetWebHookVM> GetWebHook = new ResponseServiceSuccessVM<OXXOPayGetWebHookVM>();


            string request =
                $"{nameof(UserId)}:{UserId}";

            string Response = null;


            try
            {

                var ApiToken = EncryptionService.Decrypt(_CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBase = _CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlWebHook = $"{_CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiUrlWebHooks").Valor}?limit=20";



                OXXOPay OXXOPay = new OXXOPay(ApiToken, ApiBase, ApiUrlWebHook);
                var Result = OXXOPay.GetWebHook();
                Response = Result.Content;

                if (!Result.Estatus)
                    throw new Exception(_ErrorQueryOXXOPay);

                OXXOPayGetWebHookVM responseData = JsonConvert.DeserializeObject<OXXOPayGetWebHookVM>(Response);

                SaveLogs(LogRequest, LogResponse, request, Response, UserId);
                SaveTransaction(Transaccion, Cre_TipoTransaccionesOXXOPay.GetWebHook, Cre_EstatusTransaccionesOXXOPay.Exitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, 1);


                GetWebHook.Message = null;
                GetWebHook.Success = true;
                GetWebHook.Value = responseData;
                
                _UnitOfWork.Commit();
                return GetWebHook;

            }
            catch (Exception ex)
            {
                SaveLogs(LogRequest, LogResponse, request, Response, UserId);
                SaveTransaction(Transaccion, Cre_TipoTransaccionesOXXOPay.GetWebHook, Cre_EstatusTransaccionesOXXOPay.NoExitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, 1);

                GetWebHook.Message = Resource.InternalServerError;
                GetWebHook.Success = false;
                GetWebHook.Value = null;

                _UnitOfWork.Commit();

                return GetWebHook;
            }
        }
        public ResponseServiceSuccessVM CreateWebHooks(string Url , int UserId)
        {
            Cre_OXXOPayTransacciones Transaccion = new Cre_OXXOPayTransacciones();
            Cre_OXXOPayLog LogRequest = new Cre_OXXOPayLog();
            Cre_OXXOPayLog LogResponse = new Cre_OXXOPayLog();
            OXXOPayCreateWebHookVM ProcessingWebHook = null;
            ResponseServiceSuccessVM CreateWebHook = new ResponseServiceSuccessVM();


            string request = $"{nameof(Url)}:{Url}" +
                $",{nameof(UserId)}:{UserId}";

            string Response = null;


            try
            {

                var ApiToken = EncryptionService.Decrypt(_CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBase= _CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlWebHook = _CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiUrlWebHooks").Valor;



                ProcessingWebHook = ProcessingCreateWebHook(Url);
                OXXOPay OXXOPay = new OXXOPay(ApiToken, ApiBase, ApiUrlWebHook);
                var Result = OXXOPay.CreateWebHook(ProcessingWebHook);
                Response = Result.Content;

                if (!Result.Estatus)
                    throw new Exception(_ErrorQueryOXXOPay);

                SaveLogs(LogRequest, LogResponse, request, Response, UserId);
                SaveTransaction(Transaccion, Cre_TipoTransaccionesOXXOPay.CreateWebHook, Cre_EstatusTransaccionesOXXOPay.Exitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, 1);


                CreateWebHook.Message = null;
                CreateWebHook.Success = true;

                _UnitOfWork.Commit();
                return CreateWebHook;

            }
            catch (Exception ex)
            {
                SaveLogs(LogRequest, LogResponse, request, Response, UserId);
                SaveTransaction(Transaccion, Cre_TipoTransaccionesOXXOPay.CreateWebHook, Cre_EstatusTransaccionesOXXOPay.NoExitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, 1);

                CreateWebHook.Message = Resource.InternalServerError;
                CreateWebHook.Success = false;
                _UnitOfWork.Commit();

                return CreateWebHook;
            }
        }
        public ResponseServiceSuccessVM UpdateWebHooks(string WebHookId, string Url, List<string> Events, int UserId)
        {
            Cre_OXXOPayTransacciones Transaccion = new Cre_OXXOPayTransacciones();
            Cre_OXXOPayLog LogRequest = new Cre_OXXOPayLog();
            Cre_OXXOPayLog LogResponse = new Cre_OXXOPayLog();
            OXXOPayUpdateWebHookVM ProcessingWebHook = null;
            ResponseServiceSuccessVM UpdateWebHook = new ResponseServiceSuccessVM();


            string request = $"{nameof(WebHookId)}:{WebHookId}" +
                $"{nameof(Url)}:{Url}" +
                $"{nameof(Events)}:{string.Join(",", Events)}" +
                $",{nameof(UserId)}:{UserId}";

            string Response = null;


            try
            {

                var ApiToken = EncryptionService.Decrypt(_CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiTokenPROD").Valor);
                var ApiBase= _CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiBase").Valor;
                var ApiUrlWebHook = $"{_CreOXXOPayConfigRepository.GetSingle(x => x.Nombre == "ApiUrlWebHooks").Valor}/{WebHookId}";



                ProcessingWebHook = ProcessingUpdateWebHook(Url,Events);
                OXXOPay OXXOPay = new OXXOPay(ApiToken, ApiBase, ApiUrlWebHook);
                var Result = OXXOPay.UpdateWebHook(ProcessingWebHook);
                Response = Result.Content;

                if (!Result.Estatus)
                    throw new Exception(_ErrorQueryOXXOPay);

                SaveLogs(LogRequest, LogResponse, request, Response, UserId);
                SaveTransaction(Transaccion, Cre_TipoTransaccionesOXXOPay.UpdateWebHook, Cre_EstatusTransaccionesOXXOPay.Exitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, 1);


                UpdateWebHook.Message = null;
                UpdateWebHook.Success = true;

                _UnitOfWork.Commit();
                return UpdateWebHook;

            }
            catch (Exception ex)
            {
                SaveLogs(LogRequest, LogResponse, request, Response, UserId);
                SaveTransaction(Transaccion, Cre_TipoTransaccionesOXXOPay.UpdateWebHook, Cre_EstatusTransaccionesOXXOPay.NoExitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, 1);

                UpdateWebHook.Message = Resource.InternalServerError;
                UpdateWebHook.Success = false;
                _UnitOfWork.Commit();

                return UpdateWebHook;
            }
        }
        public void SaveLogs(Cre_OXXOPayLog LogRequest, Cre_OXXOPayLog LogResponse, string Request, string Response, int UserId, string Error  = null)
        {
            LogRequest.AddOXXOPayLog($"Request:{Request}", UserId);
            LogResponse.AddOXXOPayLog($"Response:{Response},Error:{Error}", UserId);

            _CreOXXOPayLogRepository.Add(LogRequest);
            _CreOXXOPayLogRepository.Add(LogResponse);
        }

        public void SaveLogs(ERPContext _context,Cre_OXXOPayLog LogRequest, Cre_OXXOPayLog LogResponse, string Request, string Response, int UserId, string Error = null)
        {
            LogRequest.AddOXXOPayLog($"Request:{Request}", UserId);
            LogResponse.AddOXXOPayLog($"Response:{Response},Error:{Error}", UserId);

            _context.Cre_OXXOPayLog.Add(LogRequest);
            _context.Cre_OXXOPayLog.Add(LogResponse);
        }

        public void SaveTransaction(Cre_OXXOPayTransacciones Transaccion, Cre_TipoTransaccionesOXXOPay Tipo,
            Cre_EstatusTransaccionesOXXOPay Estatus, Cre_ActivoTransaccionesOXXOPay Activo,int UserId
            ,int? CreditoId = null,decimal? Monto = null,string Ref1 = null, string Ref2 = null, string Ref3 = null
            ,string Ref4 = null)
        {
            Transaccion.AddOXXOPayTransaccion(Tipo,CreditoId,Ref1,Ref2,Ref3,Ref4,Monto, Estatus, Activo, UserId);
            _CreOXXOPayTransaccionesRepository.Add(Transaccion);
        }


        public void SaveTransaction(ERPContext _context,Cre_OXXOPayTransacciones Transaccion, Cre_TipoTransaccionesOXXOPay Tipo,
            Cre_EstatusTransaccionesOXXOPay Estatus, Cre_ActivoTransaccionesOXXOPay Activo, int UserId
            , int? CreditoId = null, decimal? Monto = null, string Ref1 = null, string Ref2 = null, string Ref3 = null
            , string Ref4 = null)
        {
            Transaccion.AddOXXOPayTransaccion(Tipo, CreditoId, Ref1, Ref2, Ref3, Ref4, Monto, Estatus, Activo, UserId);
            _context.Cre_OXXOPayTransacciones.Add(Transaccion);
        }


        public ResponseServiceSuccessVM<int?> CreateTransaction(Cre_TipoTransaccionesOXXOPay Tipo,
            Cre_EstatusTransaccionesOXXOPay Estatus, Cre_ActivoTransaccionesOXXOPay Activo, int UserId
            , int? CreditoId = null, decimal? Monto = null, string Ref1 = null, string Ref2 = null, string Ref3 = null
            , string Ref4 = null)
        {
            ResponseServiceSuccessVM<int?> Response = new ResponseServiceSuccessVM<int?>();
            Cre_OXXOPayTransacciones Transaccion = new Cre_OXXOPayTransacciones();
            try
            {
                Transaccion.AddOXXOPayTransaccion(Tipo, CreditoId, Ref1, Ref2, Ref3, Ref4, Monto, Estatus, Activo, UserId);
                _CreOXXOPayTransaccionesRepository.Add(Transaccion);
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

        #region Funtions

        private long AddDaysToCurrentDate(int Days)
        {
            DateTime currentDate = DateTime.Now;

            DateTime newDate = currentDate.AddDays(Days);

            long unixDate = new DateTimeOffset(newDate).ToUnixTimeSeconds();

            return unixDate;
        }
        private ValidateReference ValidateReferenceOXXO(int CreditoId)
        {
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId && x.Activo);
            if (Credito == null)
                throw new ArgumentException($"{Resource.Credit} :{CreditoId} {Resource.NotFound}");

            var ReferenceValidate = Credito.CreOXXOPayReferencias.FirstOrDefault(x=>x.Activa);
            if (ReferenceValidate == null)
                return ValidateReference.Nueva;

            if (ReferenceValidate.FechaVencim <= DateTime.Now) { return ValidateReference.Expirada; } else { return ValidateReference.Activa; }
              
        }
        private ValidateReference ValidateReferenceOXXO(ERPContext _context,int CreditoId)
        {
            var Credito = _context.CreCredito.FirstOrDefault(x => x.Id == CreditoId && x.Activo);
            if (Credito == null)
                throw new ArgumentException($"{Resource.Credit} :{CreditoId} {Resource.NotFound}");

            var ReferenceValidate = Credito.CreOXXOPayReferencias.FirstOrDefault(x => x.Activa);
            if (ReferenceValidate == null)
                return ValidateReference.Nueva;

            if (ReferenceValidate.FechaVencim <= DateTime.Now) { return ValidateReference.Expirada; } else { return ValidateReference.Activa; }

        }

        private OXXOPayGetReferenceVM GetCustomerRecurring(int CreditoId, string request, int UserId)
        {
            try
            {
                OXXOPayGetReferenceVM GetReference = new OXXOPayGetReferenceVM();
                Cre_OXXOPayTransacciones Transaccion = new Cre_OXXOPayTransacciones();
                Cre_OXXOPayLog LogRequest = new Cre_OXXOPayLog();
                Cre_OXXOPayLog LogResponse = new Cre_OXXOPayLog();

                var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
                var ReferenceValidate = Credito.CreOXXOPayReferencias.OrderByDescending(x=>x.Created_Date).FirstOrDefault(x=>x.Activa);


                if (ReferenceValidate != null)
                {
                    GetReference.Referencia = ReferenceValidate.Referencia;
                    GetReference.FechaVencim = ReferenceValidate.FechaVencim;
                    GetReference.OXXOPayCustomerId = ReferenceValidate.OxxoPayCustomerId;
                }

                SaveLogs(LogRequest, LogResponse, request, JsonConvert.SerializeObject(GetReference) ?? _NA,UserId);
                SaveTransaction(Transaccion, Cre_TipoTransaccionesOXXOPay.SolicitudReferenciaOXXOExistente, Cre_EstatusTransaccionesOXXOPay.Exitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado,UserId, CreditoId,null, ReferenceValidate.Referencia, ReferenceValidate.FechaVencim.ToString(),
                    ReferenceValidate.OxxoPayCustomerId);

;
                _UnitOfWork.Commit();

                return GetReference;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        private OXXOPayGetReferenceVM GetCustomerRecurring(ERPContext _context,int CreditoId, string request, int UserId)
        {
            try
            {
                OXXOPayGetReferenceVM GetReference = new OXXOPayGetReferenceVM();
                Cre_OXXOPayTransacciones Transaccion = new Cre_OXXOPayTransacciones();
                Cre_OXXOPayLog LogRequest = new Cre_OXXOPayLog();
                Cre_OXXOPayLog LogResponse = new Cre_OXXOPayLog();

                var Credito = _context.CreCredito.FirstOrDefault(x => x.Id == CreditoId);
                var ReferenceValidate = Credito.CreOXXOPayReferencias.OrderByDescending(x => x.Created_Date).FirstOrDefault(x => x.Activa);


                if (ReferenceValidate != null)
                {
                    GetReference.Referencia = ReferenceValidate.Referencia;
                    GetReference.FechaVencim = ReferenceValidate.FechaVencim;
                    GetReference.OXXOPayCustomerId = ReferenceValidate.OxxoPayCustomerId;
                }

                SaveLogs(_context,LogRequest, LogResponse, request, JsonConvert.SerializeObject(GetReference) ?? _NA, UserId);
                SaveTransaction(_context,Transaccion, Cre_TipoTransaccionesOXXOPay.SolicitudReferenciaOXXOExistente, Cre_EstatusTransaccionesOXXOPay.Exitosa,
                    Cre_ActivoTransaccionesOXXOPay.Terminado, UserId, CreditoId, null, ReferenceValidate.Referencia, ReferenceValidate.FechaVencim.ToString(),
                    ReferenceValidate.OxxoPayCustomerId);

                ;
                _context.SaveChanges();

                return GetReference;
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        private CustomerRecurringConfigVM ConfigurationCustomerRecurring()
        {
            try
            {

                var keysNeeded = new[]
                {
                    "CashRecurrent","DefaultEmail","ExpireDate",
                };

                var configDict = _CreOXXOPayConfigRepository
                    .FindBy(c => keysNeeded.Contains(c.Nombre))
                    .ToDictionary(c => c.Nombre, c => c.Valor);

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
        private CustomerRecurringConfigVM ConfigurationCustomerRecurring(ERPContext _context)
        {
            try
            {

                var keysNeeded = new[]
                {
                    "CashRecurrent","DefaultEmail","ExpireDate",
                };

                var configDict = _context.Cre_OXXOPayConfig.Where(c => keysNeeded.Contains(c.Nombre))
                    .ToDictionary(c => c.Nombre, c => c.Valor);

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

        private OXXOPayCreateRecurringCustomerVM ProcessingCustomerRecurring(int CreditoId)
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

                var Customer = new OXXOPayCreateRecurringCustomerVM
                {
                    name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                    email = Credito.Cliente.Email ?? ConfigConekta.DefaultEmail,
                    phone = Credito.Cliente.Telefono,
                    custom_reference = $"CreditoId:{CreditoId},{DateTime.Now}",
                    payment_sources = new List<OXXOPayRecurringCustomerPaymentSourceVM>
                    {
                        new OXXOPayRecurringCustomerPaymentSourceVM
                        {
                            type = ConfigConekta.CashRecurrent,
                            expires_at = AddDaysToCurrentDate(int.Parse(ConfigConekta.ExpireDate))
                        }
                    },
                    metadata = new ViewModels.Conekta.MetadataVM
                    {
                       datos_extra = $"CreditoId:{CreditoId}",
                    }
                    
                };

                return Customer;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }
        private OXXOPayCreateRecurringCustomerVM ProcessingCustomerRecurring(ERPContext _context,int CreditoId)
        {
            try
            {
                var ConfigConekta = ConfigurationCustomerRecurring(_context);

                var Credito = _context.CreCredito.FirstOrDefault(x => x.Id == CreditoId && x.Activo);

                string Email = Credito.Cliente.Email;
                if (Email != null)
                {
                    bool EmailValid = Utilities.ValidateEmail(Email);
                    if (!EmailValid)
                        throw new ArgumentException($"{Resource.EmailInvalid}:{Email}");
                }

                var Customer = new OXXOPayCreateRecurringCustomerVM
                {
                    name = $"{Credito.Cliente.Nombre} {Credito.Cliente.ApPaterno}",
                    email = Credito.Cliente.Email ?? ConfigConekta.DefaultEmail,
                    phone = Credito.Cliente.Telefono,
                    custom_reference = $"CreditoId:{CreditoId},{DateTime.Now}",
                    payment_sources = new List<OXXOPayRecurringCustomerPaymentSourceVM>
                    {
                        new OXXOPayRecurringCustomerPaymentSourceVM
                        {
                            type = ConfigConekta.CashRecurrent,
                            expires_at = AddDaysToCurrentDate(int.Parse(ConfigConekta.ExpireDate))
                        }
                    },
                    metadata = new ViewModels.Conekta.MetadataVM
                    {
                        datos_extra = $"CreditoId:{CreditoId}",
                    }

                };

                return Customer;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }

        private OXXOPayCreateWebHookVM ProcessingCreateWebHook(string Url)
        {
            try
            {
                var WebHooks = new OXXOPayCreateWebHookVM
                {
                    url = Url
                };

                return WebHooks;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }
        private OXXOPayUpdateWebHookVM ProcessingUpdateWebHook(string Url,List<string>Events)
        {
            try
            {
                var WebHooks = new OXXOPayUpdateWebHookVM
                {
                    url = Url,
                    events = Events,
                };

                return WebHooks;

            }
            catch (Exception ex)
            {
                throw new ArgumentException($"{ex.Message}");
            }



        }
        private void UpdateToExpiredReferences(int CreditoId, int? UserId)
        {
            var Credito = _CreCreditoRepository.GetSingle(x => x.Id == CreditoId);
            var ReferencesValidate = Credito.CreOXXOPayReferencias.Where(x => x.Activa).ToList();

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
        private void UpdateToExpiredReferences(ERPContext _context,int CreditoId, int? UserId)
        {
            var Credito = _context.CreCredito.FirstOrDefault(x => x.Id == CreditoId);
            var ReferencesValidate = Credito.CreOXXOPayReferencias.Where(x => x.Activa).ToList();

            foreach (var Reference in ReferencesValidate)
            {
                Reference.Activa = false;
                Reference.Modified_Date = DateTime.Now;
                Reference.Modified_User = UserId;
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


        #endregion

        #region Enums
        private enum ValidateReference
        {
            Expirada = 1,
            Activa = 2,
            Nueva = 3,
            NULL =4 

        }
        #endregion

        #region Class
        private class CustomerRecurringConfigVM
        {
            public string ExpireDate { get; set; }

            public string CashRecurrent { get; set; }
            public string DefaultEmail { get; set; }
        }
        #endregion

        #endregion



    }
}
