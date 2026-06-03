using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.MoonFlow;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.Helpers.MoonFlow;
using ITNS.ERP.Services.Credit.ViewModels.MoonFlow;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IMoonFlowService
    {
        bool GetClientPortafolio(ERPContext _context);
        ManageClientB2CMassiveVM ManageClientB2C(int ClienteId, int UserId, bool? Active = null, bool? Deleted = null, bool? SendEmail = false);
        void ManageClientB2CMassive(ERPContext _context, int UserId = 1);
        ManagePaymentOrderRecordsB2CMassive ManagePaymentOrderRecordB2C(int AmortizacionId, int UserId = 1, bool? Deleted = false, bool SendEmail = false);
        ManagePaymentOrderRecordsB2CMassive ManagePaymentOrderRecordsB2C(int ClienteId, int UserId = 1, bool? Deleted = false, bool SendEmail = false);
        void ManagePaymentOrderRecordsB2CMassive(ERPContext _context, int UserId = 1);
        ResponseMoonFlowViewAPIBatchVM ViewAPIBatchProcessStatus(string ApiBatchProcessId, int UserId = 1);
        void ProccessMoonFlowCreditos(ERPContext _context);
        List<ManageClientB2CMassiveDatumVM> DeleteManageClientB2CMassive(int UserId = 1);
    }
    public class MoonFlowService : IMoonFlowService
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_MoonFlowConfig> _CreMoonFlowConfigRepository;
        private readonly IEntityBaseRepository<Cre_MoonFlowTransacciones> _CreMoonFlowTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_MoonFlowLog> _CreMoonFlowLogRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;

        protected readonly IUnitOfWork _UnitOfWork;

        #endregion

        #region Constructor
        public MoonFlowService(
              IEntityBaseRepository<Cre_MoonFlowConfig> CreMoonFlowConfigRepository
            , IEntityBaseRepository<Cre_MoonFlowTransacciones> CreMoonFlowTransaccionesRepository
            , IEntityBaseRepository<Cre_MoonFlowLog> CreMoonFlowLogRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepositoy
            , IUnitOfWork unitOfWork)
        {
            _CreMoonFlowConfigRepository = CreMoonFlowConfigRepository;
            _CreMoonFlowTransaccionesRepository = CreMoonFlowTransaccionesRepository;
            _CreMoonFlowLogRepository = CreMoonFlowLogRepository;
            _CreClienteRepository = CreClienteRepository;
            _CreAmortizacionRepository = CreAmortizacionRepositoy;

            _UnitOfWork = unitOfWork;

        }
        public MoonFlowService()
        {

        }
        #endregion

        #region Actions
        public void ManageClientB2CMassive(ERPContext _context, int UserId = 1)
        {
            Cre_MoonFlowLog MoonFlowLog = new Cre_MoonFlowLog();
            Cre_MoonFlowTransacciones MoonFlowTransacciones = new Cre_MoonFlowTransacciones();
            string ResponseMoonFlow = null;

            string ResponseMoonFlowId = null;
            string ResponseMoonFlowRegisterDate = null;
            try
            {
                string BaseApi = null;
                string ApiKey = null;
                string ApiUrl = null;
                try
                {
                    bool ActiveProd = bool.Parse(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "ActiveProd").Valor);
                    if (!ActiveProd)
                        return;

                    BaseApi = _context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "ApiBasePROD").Valor;
                    ApiKey = EncryptionService.Decrypt(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "Apikey").Valor);
                    ApiUrl = _context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "ApiUrlManageClientB2CMassive").Valor;
                }
                catch (Exception)
                {

                    return;
                }
                bool SendEmail = bool.Parse(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "SendEmailManageClient").Valor);

                var Processing = ProcessingManageClientB2CMassive(_context);

                int ProcessingCount = Processing.Count();
                int take = 5000;

                MoonFlow MoonFlow = new MoonFlow(ApiKey, BaseApi, ApiUrl);


                int skip = 0;
                while (skip < ProcessingCount)
                {
                    var batch = Processing.Skip(skip).Take(take).ToList();
                    var batchJson = JsonConvert.SerializeObject(batch);


                    ManageClientB2CMassiveVM ManageClientB2CMassive = new ManageClientB2CMassiveVM()
                    {
                        sendEmail = SendEmail,
                        data = batch,
                    };
                    var ResultMoonFlow = MoonFlow.ManageClientB2CMassive(ManageClientB2CMassive);

                    ResponseMoonFlow = ResultMoonFlow.Content;

                    if (!ResultMoonFlow.Estatus)
                        throw new Exception($"{Resource.Error}:ConsultarMoonFlow");

                    skip += 5000;

                    ResponseMoonFlowMassive ResponseData = JsonConvert.DeserializeObject<ResponseMoonFlowMassive>(ResponseMoonFlow);
                    ResponseMoonFlowId = ResponseData.id.ToString();
                    ResponseMoonFlowRegisterDate = ResponseData.registerDate;

                    MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA}", UserId);
                    MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseData.id,
                        ResponseData.registerDate, null,
                        null, true, Cre_MoonFlowEnums.SolicitudManageClientB2CMassive, UserId);

                    try
                    {
                        _context.Cre_MoonFlowLog.Add(MoonFlowLog);
                        _context.Cre_MoonFlowTransacciones.Add(MoonFlowTransacciones);
                        _context.SaveChanges();
                    }
                    catch (Exception ex)
                    {

                        throw new Exception(ex.Message);
                    }
                }

                return;
            }
            catch (Exception ex)
            {

                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA},{Resource.Error}:{ex.Message}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseMoonFlowId,
                    ResponseMoonFlowRegisterDate, null,
                    null, false,Cre_MoonFlowEnums.SolicitudManageClientB2CMassive,UserId);

                _context.Cre_MoonFlowLog.Add(MoonFlowLog);
                _context.Cre_MoonFlowTransacciones.Add(MoonFlowTransacciones);
                _context.SaveChanges();

                return;
            }
        }

        public void ManagePaymentOrderRecordsB2CMassive(ERPContext _context, int UserId = 1)
        {
            Cre_MoonFlowLog MoonFlowLog = new Cre_MoonFlowLog();
            Cre_MoonFlowTransacciones MoonFlowTransacciones = new Cre_MoonFlowTransacciones();
            string ResponseMoonFlow = null;
            string ResponseMoonFlowId = null;
            string ResponseMoonFlowRegisterDate = null;

            try
            {
                string BaseApi = null;
                string ApiKey = null;
                string ApiUrl = null;
                try
                {
                    bool ActiveProd = bool.Parse(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "ActiveProd").Valor);
                    if (!ActiveProd)
                        return;

                    BaseApi = _context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "ApiBasePROD").Valor;
                    ApiKey = EncryptionService.Decrypt(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "ApiKey").Valor);
                    ApiUrl = _context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "ApiUrlManagePaymentOrderRecordsB2CMassive").Valor;
                }
                catch (Exception)
                {
                    return;
                }
                bool SendEmail = bool.Parse(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "SendEmailManageOrders").Valor);

                var Processing = ProcessingManagePaymentOrderRecordsB2CMassive(_context);
                int ProcessingCount = Processing.Count();
                int take = 5000;

                MoonFlow MoonFlow = new MoonFlow(ApiKey, BaseApi, ApiUrl);

                int skip = 0;
                while (skip < ProcessingCount)
                {
                    var batch = Processing.Skip(skip).Take(take).ToList();
                    var batchJson = JsonConvert.SerializeObject(batch);


                    ManagePaymentOrderRecordsB2CMassive ManagePaymentOrderRecordsB2CMassive = new ManagePaymentOrderRecordsB2CMassive()
                    {
                        sendEmail = SendEmail,
                        data = batch,
                    };
                    var ResultMoonFlow = MoonFlow.ManagePaymentOrderRecordsB2CMassive(ManagePaymentOrderRecordsB2CMassive);

                    ResponseMoonFlow = ResultMoonFlow.Content;

                    if (!ResultMoonFlow.Estatus)
                        throw new Exception($"{Resource.Error}:ConsultarMoonFlow");

                    skip += 5000; 

                    ResponseMoonFlowMassive ResponseData = JsonConvert.DeserializeObject<ResponseMoonFlowMassive>(ResponseMoonFlow);
                    ResponseMoonFlowId = ResponseData.id.ToString();
                    ResponseMoonFlowRegisterDate = ResponseData.registerDate;

                    MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA}", UserId);
                    MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseData.id.ToString(),
                        ResponseData.registerDate, null,
                        null, true, Cre_MoonFlowEnums.SolicitudManagePaymentOrderRecordsB2CMassive, UserId);

                    try
                    {
                        _context.Cre_MoonFlowLog.Add(MoonFlowLog);
                        _context.Cre_MoonFlowTransacciones.Add(MoonFlowTransacciones);
                        _context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }

                return;
            }
            catch (Exception ex)
            {
                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA},{Resource.Error}:{ex.Message}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseMoonFlowId,
                    ResponseMoonFlowRegisterDate, null,
                    null, false, Cre_MoonFlowEnums.SolicitudManagePaymentOrderRecordsB2CMassive, UserId);

                _context.Cre_MoonFlowLog.Add(MoonFlowLog);
                _context.Cre_MoonFlowTransacciones.Add(MoonFlowTransacciones);
                _context.SaveChanges();

                return;
            }
        }

        public ResponseMoonFlowViewAPIBatchVM ViewAPIBatchProcessStatus(string ApiBatchProcessId, int UserId = 1)
        {
            Cre_MoonFlowLog MoonFlowLog = new Cre_MoonFlowLog();
            Cre_MoonFlowTransacciones MoonFlowTransacciones = new Cre_MoonFlowTransacciones();
            string ResponseMoonFlow = null;

            string ResponseMoonFlowId = null;
            string ResponseMoonFlowRegisterDate = null;
            string ResponseMoonFlowStatus = null;
            string ResponseMoonFlowType = null;

            try
            {
                var BaseApi = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiBasePROD").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "Apikey").Valor);
                string ApiUrl = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiUrlViewAPIBatchProcessStatus").Valor;

                MoonFlow MoonFlow = new MoonFlow(ApiKey, BaseApi, ApiUrl);
                var ResultMoonFlow = MoonFlow.ViewAPIBatchProcessStatus(ApiBatchProcessId);

                ResponseMoonFlow = ResultMoonFlow.Content;

                //if (!ResultMoonFlow.Estatus)
                //    throw new Exception($"{Resource.Error}:ConsultarMoonFlow");

                ResponseMoonFlowViewAPIBatchVM ResponseData = JsonConvert.DeserializeObject<ResponseMoonFlowViewAPIBatchVM>(ResponseMoonFlow);
                ResponseMoonFlowId = ResponseData.id.ToString();
                ResponseMoonFlowRegisterDate = ResponseData.registerDate;

                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseData.id,
                    ResponseData.registerDate, 
                    ResponseMoonFlowStatus,
                    ResponseMoonFlowType, 
                    true, 
                    Cre_MoonFlowEnums.solicitudViewAPIBatchProcessStatus, 
                    UserId);

                try
                {
                    _CreMoonFlowLogRepository.Add(MoonFlowLog);
                    _CreMoonFlowTransaccionesRepository.Add(MoonFlowTransacciones);
                    _UnitOfWork.Commit();
                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }


                return ResponseData;
            }
            catch (Exception ex)
            {

                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA},{Resource.Error}:{ex.Message}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseMoonFlowId,
                    ResponseMoonFlowRegisterDate, 
                    ResponseMoonFlowStatus,
                    ResponseMoonFlowType, 
                    false, 
                    Cre_MoonFlowEnums.solicitudViewAPIBatchProcessStatus, 
                    UserId);

                _CreMoonFlowLogRepository.Add(MoonFlowLog);
                _CreMoonFlowTransaccionesRepository.Add(MoonFlowTransacciones);
                _UnitOfWork.Commit();
                return null;
            }
        }

        public List<ManageClientB2CMassiveDatumVM> DeleteManageClientB2CMassive(int UserId = 1)
        {
            Cre_MoonFlowLog MoonFlowLog = new Cre_MoonFlowLog();
            Cre_MoonFlowTransacciones MoonFlowTransacciones = new Cre_MoonFlowTransacciones();
            string ResponseMoonFlow = null;

            string ResponseMoonFlowId = null;
            string ResponseMoonFlowRegisterDate = null;
            try
            {
                var BaseApi = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiBasePROD").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "Apikey").Valor);
                string ApiUrl = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiUrlManageClientB2CMassive").Valor;
                bool SendEmail = bool.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "SendEmailManageClientDelete").Valor);

                var Processing = ProcessingManageClientB2CMassiveDelete();

                int ProcessingCount = Processing.Count();
                int take = 5000;

                MoonFlow MoonFlow = new MoonFlow(ApiKey, BaseApi, ApiUrl);

                int skip = 0;
                while (skip < ProcessingCount)
                {
                    var batch = Processing.Skip(skip).Take(take).ToList();
                    var batchJson = JsonConvert.SerializeObject(batch);


                    ManageClientB2CMassiveVM ManagePaymentOrderRecordsB2CMassive = new ManageClientB2CMassiveVM()
                    {
                        sendEmail = SendEmail,
                        data = batch,
                    };
                    var ResultMoonFlow = MoonFlow.ManageClientB2CMassive(ManagePaymentOrderRecordsB2CMassive);

                    ResponseMoonFlow = ResultMoonFlow.Content;

                    if (!ResultMoonFlow.Estatus)
                        throw new Exception($"{Resource.Error}:ConsultarMoonFlow");

                    skip += 5000;

                    ResponseMoonFlowMassive ResponseData = JsonConvert.DeserializeObject<ResponseMoonFlowMassive>(ResponseMoonFlow);
                    ResponseMoonFlowId = ResponseData.id.ToString();
                    ResponseMoonFlowRegisterDate = ResponseData.registerDate;

                    MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA}", UserId);
                    MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseData.id,
                        ResponseData.registerDate, null,
                        null, true, Cre_MoonFlowEnums.SolicitudManageClientB2CMassiveDelete, UserId);

                    try
                    {
                        _CreMoonFlowLogRepository.Add(MoonFlowLog);
                        _CreMoonFlowTransaccionesRepository.Add(MoonFlowTransacciones);
                        _UnitOfWork.Commit();
                    }
                    catch (Exception ex)
                    {

                        throw new Exception(ex.Message);
                    }

                }




                return Processing;
            }
            catch (Exception ex)
            {

                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA},{Resource.Error}:{ex.Message}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseMoonFlowId,
                    ResponseMoonFlowRegisterDate, null,
                    null, false, Cre_MoonFlowEnums.SolicitudManageClientB2CMassiveDelete, UserId);

                _CreMoonFlowLogRepository.Add(MoonFlowLog);
                _CreMoonFlowTransaccionesRepository.Add(MoonFlowTransacciones);
                _UnitOfWork.Commit();

                return null;
            }
        }

        public void ProccessMoonFlowCreditos(ERPContext _context)
        {
            ManageClientB2CMassive(_context);
            ManagePaymentOrderRecordsB2CMassive(_context);
        }

        public ManageClientB2CMassiveVM ManageClientB2C(int ClienteId,int UserId,bool? Active = null,bool? Deleted = null,bool? SendEmail = false)
        {
            Cre_MoonFlowLog MoonFlowLog = new Cre_MoonFlowLog();
            Cre_MoonFlowTransacciones MoonFlowTransacciones = new Cre_MoonFlowTransacciones();
            string ResponseMoonFlow = null;

            string ResponseMoonFlowId = null;
            string ResponseMoonFlowRegisterDate = null;
            try
            {
                var BaseApi =_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiBasePROD").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "Apikey").Valor);
                string ApiUrl = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiUrlManageClientB2CMassive").Valor;

                var Processing = ProcessingManageClientB2C(ClienteId,Active,Deleted);
                MoonFlow MoonFlow = new MoonFlow(ApiKey, BaseApi, ApiUrl);

                ManageClientB2CMassiveVM ManageClientB2CMassive = new ManageClientB2CMassiveVM()
                {
                    sendEmail = SendEmail.Value,
                    data = new List<ManageClientB2CMassiveDatumVM>() 
                    {
                       Processing
                    },
                };
                var ResultMoonFlow = MoonFlow.ManageClientB2CMassive(ManageClientB2CMassive);

                ResponseMoonFlow = ResultMoonFlow.Content;

                if (!ResultMoonFlow.Estatus)
                    throw new Exception($"{Resource.Error}:ConsultarMoonFlow");

                ResponseMoonFlowMassive ResponseData = JsonConvert.DeserializeObject<ResponseMoonFlowMassive>(ResponseMoonFlow);
                ResponseMoonFlowId = ResponseData.id.ToString();
                ResponseMoonFlowRegisterDate = ResponseData.registerDate;

                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseData.id,
                    ResponseData.registerDate, null,
                    null, true, Cre_MoonFlowEnums.SolicitudManageClientB2CM, UserId);

                try
                {
                    _CreMoonFlowLogRepository.Add(MoonFlowLog);
                    _CreMoonFlowTransaccionesRepository.Add(MoonFlowTransacciones);
                    _UnitOfWork.Commit();
                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

                return ManageClientB2CMassive;
            }
            catch (Exception ex)
            {

                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA},{Resource.Error}:{ex.Message}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseMoonFlowId,
                    ResponseMoonFlowRegisterDate, null,
                    null, false, Cre_MoonFlowEnums.SolicitudManageClientB2CM, UserId);

                _CreMoonFlowLogRepository.Add(MoonFlowLog);
                _CreMoonFlowTransaccionesRepository.Add(MoonFlowTransacciones);
                _UnitOfWork.Commit();

                return null;
            }
        }

        public ManagePaymentOrderRecordsB2CMassive ManagePaymentOrderRecordB2C(int AmortizacionId,int UserId = 1,bool? Deleted = false,bool SendEmail = false)
        {
            Cre_MoonFlowLog MoonFlowLog = new Cre_MoonFlowLog();
            Cre_MoonFlowTransacciones MoonFlowTransacciones = new Cre_MoonFlowTransacciones();
            string ResponseMoonFlow = null;
            string ResponseMoonFlowId = null;
            string ResponseMoonFlowRegisterDate = null;

            try
            {
                var BaseApi = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiBasePROD").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrl = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiUrlManagePaymentOrderRecordsB2CMassive").Valor;

                var Processing = ProcessingManagePaymentOrderRecordB2C(AmortizacionId,Deleted);

                MoonFlow MoonFlow = new MoonFlow(ApiKey, BaseApi, ApiUrl);

                ManagePaymentOrderRecordsB2CMassive ManagePaymentOrderRecordsB2C = new ManagePaymentOrderRecordsB2CMassive()
                {
                    sendEmail = SendEmail,
                    data = new List<ManagePaymentOrderRecordsB2CMassiveDatumVM>()
                    {
                        Processing
                    }
                };
                var ResultMoonFlow = MoonFlow.ManagePaymentOrderRecordsB2CMassive(ManagePaymentOrderRecordsB2C);

                ResponseMoonFlow = ResultMoonFlow.Content;

                if (!ResultMoonFlow.Estatus)
                    throw new Exception($"{Resource.Error}:ConsultarMoonFlow");

                ResponseMoonFlowMassive ResponseData = JsonConvert.DeserializeObject<ResponseMoonFlowMassive>(ResponseMoonFlow);
                ResponseMoonFlowId = ResponseData.id.ToString();
                ResponseMoonFlowRegisterDate = ResponseData.registerDate;

                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseData.id.ToString(),
                    ResponseData.registerDate, null,
                    null, true, Cre_MoonFlowEnums.SolicitudManagePaymentOrderRecordB2C, UserId);

                try
                {
                    _CreMoonFlowLogRepository.Add(MoonFlowLog);
                    _CreMoonFlowTransaccionesRepository.Add(MoonFlowTransacciones);
                    _UnitOfWork.Commit();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

                return ManagePaymentOrderRecordsB2C;
            }
            catch (Exception ex)
            {
                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA},{Resource.Error}:{ex.Message}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseMoonFlowId,
                    ResponseMoonFlowRegisterDate, null,
                    null, false, Cre_MoonFlowEnums.SolicitudManagePaymentOrderRecordB2C, UserId);

                _CreMoonFlowLogRepository.Add(MoonFlowLog);
                _CreMoonFlowTransaccionesRepository.Add(MoonFlowTransacciones);
                _UnitOfWork.Commit();

                return null;
            }
        }
        public ManagePaymentOrderRecordsB2CMassive ManagePaymentOrderRecordsB2C(int ClienteId, int UserId = 1, bool? Deleted = false, bool SendEmail = false) 
        {
            Cre_MoonFlowLog MoonFlowLog = new Cre_MoonFlowLog();
            Cre_MoonFlowTransacciones MoonFlowTransacciones = new Cre_MoonFlowTransacciones();
            string ResponseMoonFlow = null;
            string ResponseMoonFlowId = null;
            string ResponseMoonFlowRegisterDate = null;

            try
            {
                var BaseApi = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiBasePROD").Valor;
                var ApiKey = EncryptionService.Decrypt(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiKey").Valor);
                string ApiUrl = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "ApiUrlManagePaymentOrderRecordsB2CMassive").Valor;

                var Processing = ProcessingManagePaymentOrderRecordsB2C(ClienteId, Deleted);
                MoonFlow MoonFlow = new MoonFlow(ApiKey, BaseApi, ApiUrl);

                ManagePaymentOrderRecordsB2CMassive ManagePaymentOrderRecordsB2CMassive = new ManagePaymentOrderRecordsB2CMassive()
                {
                    sendEmail = SendEmail,
                    data = Processing,
                };
                var ResultMoonFlow = MoonFlow.ManagePaymentOrderRecordsB2CMassive(ManagePaymentOrderRecordsB2CMassive);

                ResponseMoonFlow = ResultMoonFlow.Content;

                if (!ResultMoonFlow.Estatus)
                    throw new Exception($"{Resource.Error}:ConsultarMoonFlow");

                ResponseMoonFlowMassive ResponseData = JsonConvert.DeserializeObject<ResponseMoonFlowMassive>(ResponseMoonFlow);
                ResponseMoonFlowId = ResponseData.id.ToString();
                ResponseMoonFlowRegisterDate = ResponseData.registerDate;

                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseData.id.ToString(),
                    ResponseData.registerDate, null,
                    null, true, Cre_MoonFlowEnums.SolicitudManagePaymentOrderRecordsB2C, UserId);

                try
                {
                    _CreMoonFlowLogRepository.Add(MoonFlowLog);
                    _CreMoonFlowTransaccionesRepository.Add(MoonFlowTransacciones);
                    _UnitOfWork.Commit();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

                return ManagePaymentOrderRecordsB2CMassive;
            }
            catch (Exception ex)
            {
                MoonFlowLog.AddMoonFlowLogEntity($"Response:{ResponseMoonFlow ?? Resource.NA},{Resource.Error}:{ex.Message}", UserId);
                MoonFlowTransacciones.AddMoonFlowTransaccionesEntity(ResponseMoonFlowId,
                    ResponseMoonFlowRegisterDate, null,
                    null, false, Cre_MoonFlowEnums.SolicitudManagePaymentOrderRecordsB2C, UserId);

                _CreMoonFlowLogRepository.Add(MoonFlowLog);
                _CreMoonFlowTransaccionesRepository.Add(MoonFlowTransacciones);
                _UnitOfWork.Commit();

                return null;
            }
        }

        #endregion

        #region Privates

        private List<ManagePaymentOrderRecordsB2CMassiveDatumVM> ProcessingManagePaymentOrderRecordsB2CMassive(ERPContext _context)
        {
            try
            {
                string Currency = _context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "Currency").Valor;
                int DefaultDocumentType = int.Parse(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "DefaultDocumentType").Valor);

                List<ManagePaymentOrderRecordsB2CMassiveDatumVM> ListManagePaymentOrderRecordsB2CMassiveDatumVM = new List<ManagePaymentOrderRecordsB2CMassiveDatumVM>();

                var Amortizaciones = _context.CreAmortizacion
                    .AsNoTracking()
                    .Where(x => x.Credito.Activo && (x.Credito.Estatus == Model.EstatusCredito.ActivoEnTiempo || x.Credito.Estatus == Model.EstatusCredito.ActivoRetraso))
                    .Include(x => x.Credito)
                    .ToList();

                ListManagePaymentOrderRecordsB2CMassiveDatumVM = Amortizaciones.Select(amortizacion => new ManagePaymentOrderRecordsB2CMassiveDatumVM
                {
                    documentTypeId = DefaultDocumentType,
                    documentNumber = amortizacion.Credito.Cliente.CURP,
                    paymentCode = amortizacion.Id.ToString(),
                    currency = Currency,
                    amount = (int)amortizacion.MontoTotal,
                    dueDate = amortizacion.FechaVencim.ToString("yyyy-MM-dd"),
                    productName = $"Amortización {amortizacion.Idx}",
                    discount = (int)amortizacion.PagosAmortizacion.Sum(x => x.MontoPago),
                    externalClientId = amortizacion.Credito.Cliente.Id.ToString(),
                    quota = amortizacion.Idx.Value,
                    issuedDate = amortizacion.Created_Date.ToString("yyyy-MM-dd"),
                    deleted = false,
                    externalOrderId = amortizacion.Id.ToString()
                })
               .ToList();

                return ListManagePaymentOrderRecordsB2CMassiveDatumVM;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        private List<ManagePaymentOrderRecordsB2CMassiveDatumVM> ProcessingManagePaymentOrderRecordsB2C(int ClienteId, bool? Deleted = false)
        {
            try
            {
                string Currency = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "Currency").Valor;
                int DefaultDocumentType = int.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "DefaultDocumentType").Valor);

                List<ManagePaymentOrderRecordsB2CMassiveDatumVM> ListManagePaymentOrderRecordsB2CMassiveDatumVM = new List<ManagePaymentOrderRecordsB2CMassiveDatumVM>();

                var Amortizaciones = _CreAmortizacionRepository
                    .GetAll()
                    .AsNoTracking()
                    .Where(x => x.Credito.ClienteId_FK == ClienteId && x.Credito.Activo && (x.Credito.Estatus == Model.EstatusCredito.ActivoEnTiempo || x.Credito.Estatus == Model.EstatusCredito.ActivoRetraso))
                    .Include(x => x.Credito)
                    .ToList();

                ListManagePaymentOrderRecordsB2CMassiveDatumVM = Amortizaciones.Select(amortizacion => new ManagePaymentOrderRecordsB2CMassiveDatumVM
                {
                    documentTypeId = DefaultDocumentType,
                    documentNumber = amortizacion.Credito.Cliente.CURP,
                    paymentCode = amortizacion.Id.ToString(),
                    currency = Currency,
                    amount = (int)amortizacion.MontoTotal,
                    dueDate = amortizacion.FechaVencim.ToString("yyyy-MM-dd"),
                    productName = $"Amortización {amortizacion.Idx}",
                    discount = (int)amortizacion.PagosAmortizacion.Sum(x => x.MontoPago),
                    externalClientId = amortizacion.Credito.Cliente.Id.ToString(),
                    quota = amortizacion.Idx.Value,
                    issuedDate = amortizacion.Created_Date.ToString("yyyy-MM-dd"),
                    deleted = Deleted.Value,
                    externalOrderId = amortizacion.Id.ToString()
                })
               .ToList();

                return ListManagePaymentOrderRecordsB2CMassiveDatumVM;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private ManagePaymentOrderRecordsB2CMassiveDatumVM ProcessingManagePaymentOrderRecordB2C(int AmortizacionId,bool? Deleted = false)
        {
            try
            {
                string Currency = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "Currency").Valor;
                int DefaultDocumentType = int.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "DefaultDocumentType").Valor);

                var Amortizacion = _CreAmortizacionRepository
                    .GetSingle(x => x.Id == AmortizacionId && x.Credito.Activo && (x.Credito.Estatus == Model.EstatusCredito.ActivoEnTiempo || x.Credito.Estatus == Model.EstatusCredito.ActivoRetraso));

                ManagePaymentOrderRecordsB2CMassiveDatumVM ManagePaymentOrderRecordsB2CDatumVM = new ManagePaymentOrderRecordsB2CMassiveDatumVM() 
                {
                    documentTypeId = DefaultDocumentType,
                    documentNumber = Amortizacion.Credito.Cliente.CURP,
                    paymentCode = Amortizacion.Id.ToString(),
                    currency = Currency,
                    amount = (int)Amortizacion.MontoTotal,
                    dueDate = Amortizacion.FechaVencim.ToString("yyyy-MM-dd"),
                    productName = $"Amortización {Amortizacion.Idx}",
                    discount = (int)Amortizacion.PagosAmortizacion.Sum(x => x.MontoPago),
                    //discount = (int)(Amortizacion?.PagosAmortizacion?.Sum(x => (decimal?)x.MontoPago) ?? 0),
                    externalClientId = Amortizacion.Credito.Cliente.Id.ToString(),
                    quota = Amortizacion.Idx.Value,
                    issuedDate = Amortizacion.Created_Date.ToString("yyyy-MM-dd"),
                    deleted = Deleted != null? Deleted.Value : true,
                    externalOrderId = Amortizacion.Id.ToString()
                };
                return ManagePaymentOrderRecordsB2CDatumVM;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private List<ManageClientB2CMassiveDatumVM> ProcessingManageClientB2CMassive(ERPContext _context)
        {
            try
            {
                string CountryCode = _context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "CountryCode").Valor;
                int DefaultDocumentType = int.Parse(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "DefaultDocumentType").Valor);
                int FavoritePaymentMethodId = int.Parse(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "FavoritePaymentMethodId").Valor);
                int FavoriteCommunicationChannelId = int.Parse(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "FavoriteCommunicationChannelId").Valor);
                bool LastPaymentStatus = bool.Parse(_context.Cre_MoonFlowConfig.FirstOrDefault(x => x.Nombre == "LastPaymentStatus").Valor);

                List<ManageClientB2CMassiveDatumVM> ManageClientB2CMassive = new List<ManageClientB2CMassiveDatumVM>();

                var clientes = _context.CreCliente
                    .AsNoTracking()
                    .OrderByDescending(x => x.Id)
                    .ToList();

                ManageClientB2CMassive = clientes.Select(Client => new ManageClientB2CMassiveDatumVM
                {
                    cellphone1 = $"+521{Client.Telefono}",
                    cellphone1CountryCode = CountryCode,
                    documentTypeId = DefaultDocumentType,
                    documentNumber = Client.CURP,
                    email1 = Client.Email,
                    externalClientId = Client.Id.ToString(),
                    lastName = $"{Client.ApPaterno} {Client.ApMaterno}",
                    name = Client.Nombre,
                    gender = Client.Genero == "M" ? "F" : "M",
                    active = Client.Creditos.Any(c => c.Estatus == Model.EstatusCredito.ActivoEnTiempo || c.Estatus == Model.EstatusCredito.ActivoRetraso),
                    lastPaymentStatus = LastPaymentStatus,
                    favoriteCommunicationChannelId = FavoriteCommunicationChannelId,
                    favoritePaymentMethodId = FavoritePaymentMethodId,
                    birthdate = Client.FechaNacimiento.ToString("yyyy-MM-dd"),
                    deleted = !Client.Creditos.Any(x=>x.Activo)
                })
                .ToList();

                return ManageClientB2CMassive;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private ManageClientB2CMassiveDatumVM ProcessingManageClientB2C(int ClienteId,bool? Active = null,bool? Deleted = null)
        {
            try
            {
                string CountryCode = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "CountryCode").Valor;
                int DefaultDocumentType = int.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "DefaultDocumentType").Valor);
                int FavoritePaymentMethodId = int.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "FavoritePaymentMethodId").Valor);
                int FavoriteCommunicationChannelId = int.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "FavoriteCommunicationChannelId").Valor);
                bool LastPaymentStatus = bool.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "LastPaymentStatus").Valor);

                var Client = _CreClienteRepository.GetSingle(x => x.Id == ClienteId);

                ManageClientB2CMassiveDatumVM ManageClientB2C = new ManageClientB2CMassiveDatumVM() 
                {
                    cellphone1 = $"+521{Client.Telefono}",
                    cellphone1CountryCode = CountryCode,
                    documentTypeId = DefaultDocumentType,
                    documentNumber = Client.CURP,
                    email1 = Client.Email,
                    externalClientId = Client.Id.ToString(),
                    lastName = $"{Client.ApPaterno} {Client.ApMaterno}",
                    name = Client.Nombre,
                    gender = Client.Genero == "M" ? "F" : "M",
                    active = Active != null? Active.Value : Client.Creditos.Any(c => c.Estatus == Model.EstatusCredito.ActivoEnTiempo || c.Estatus == Model.EstatusCredito.ActivoRetraso),
                    lastPaymentStatus = LastPaymentStatus,
                    favoriteCommunicationChannelId = FavoriteCommunicationChannelId,
                    favoritePaymentMethodId = FavoritePaymentMethodId,
                    birthdate = Client.FechaNacimiento.ToString("yyyy-MM-dd"),
                    deleted = Deleted != null? Deleted.Value : !Client.Creditos.Any(x => x.Activo)
                };
                return ManageClientB2C;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        private List<ManageClientB2CMassiveDatumVM> ProcessingManageClientB2CMassiveDelete()
        {
            try
            {
                string CountryCode = _CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "CountryCode").Valor;
                int DefaultDocumentType = int.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "DefaultDocumentType").Valor);
                int FavoritePaymentMethodId = int.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "FavoritePaymentMethodId").Valor);
                int FavoriteCommunicationChannelId = int.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "FavoriteCommunicationChannelId").Valor);
                bool LastPaymentStatus = bool.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "LastPaymentStatus").Valor);
                bool SendEmail = bool.Parse(_CreMoonFlowConfigRepository.GetSingle(x => x.Nombre == "SendEmailManageClientDelete").Valor);

                List<ManageClientB2CMassiveDatumVM> ManageClientB2CMassive = new List<ManageClientB2CMassiveDatumVM>();

                var clientes = _CreClienteRepository.All
                    .AsNoTracking()
                    .OrderByDescending(x => x.Id)
                    .ToList();

                ManageClientB2CMassive = clientes.Select(Client => new ManageClientB2CMassiveDatumVM
                {
                    cellphone1 = $"+521{Client.Telefono}",
                    cellphone1CountryCode = CountryCode,
                    documentTypeId = DefaultDocumentType,
                    documentNumber = Client.CURP,
                    email1 = Client.Email,
                    externalClientId = Client.Id.ToString(),
                    lastName = $"{Client.ApPaterno} {Client.ApMaterno}",
                    name = Client.Nombre,
                    gender = Client.Genero == "M" ? "F" : "M",
                    active = Client.Creditos.Any(c => c.Estatus == Model.EstatusCredito.ActivoEnTiempo || c.Estatus == Model.EstatusCredito.ActivoRetraso),
                    lastPaymentStatus = LastPaymentStatus,
                    favoriteCommunicationChannelId = FavoriteCommunicationChannelId,
                    favoritePaymentMethodId = FavoritePaymentMethodId,
                    birthdate = Client.FechaNacimiento.ToString("yyyy-MM-dd"),
                    deleted = true,
                })
                .ToList();

                return ManageClientB2CMassive;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #endregion

        public bool GetClientPortafolio(ERPContext _context)
        {
            var ClientPortafolio = _context.CreCredito
                .AsNoTracking()
                .Where(x => x.Activo &&
                    (x.Estatus == Model.EstatusCredito.ActivoEnTiempo || x.Estatus == Model.EstatusCredito.ActivoRetraso) &&
                    x.stpClabe != null &&
                    x.Dispositivos.Any(d => d.IMEI1 != null))
                .ToList();
            return true;
        }
    }


}
