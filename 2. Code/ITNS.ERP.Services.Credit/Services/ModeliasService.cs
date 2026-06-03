using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.ViewModels.Modelias;
using ITNS.ERP.Services.Credit.Helpers.Modelias;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ITNS.ERP.Localization;
using ITNS.ERP.Services.Credit.ViewModels;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface IModeliasService
    {
        ResponseServiceSuccessVM<ModeliasScoreCrediticioResultVM> GetScoreCrediticio(string curp,string email,string numeroTelefono,int? currentUserId = 0);
    }
    public class ModeliasService : IModeliasService
    {
        #region Properties

        private readonly IEntityBaseRepository<Cre_ModeliasLog> _CreModeliasLogRepository;
        private readonly IEntityBaseRepository<Cre_ModeliasTransacciones> _CreModeliasTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_ModeliasConfig> _CreModeliasConfigRepository;
        protected readonly IUnitOfWork _unitOfWork;
        #endregion

        #region Constructor

        public ModeliasService(IEntityBaseRepository<Cre_ModeliasLog> CreModeliasLogRepository
                              , IEntityBaseRepository<Cre_ModeliasTransacciones> CreModeliasTransaccionesRepository
                              , IEntityBaseRepository<Cre_ModeliasConfig> CreModeliasConfigRepository
                              , IUnitOfWork unitOfWork)
        {
            _CreModeliasLogRepository = CreModeliasLogRepository;
            _CreModeliasTransaccionesRepository = CreModeliasTransaccionesRepository;
            _CreModeliasConfigRepository = CreModeliasConfigRepository;
            _unitOfWork = unitOfWork;
        }

        #endregion

        #region Actions

        public ResponseServiceSuccessVM<ModeliasScoreCrediticioResultVM> GetScoreCrediticio(string curp, string email, string numeroTelefono, int? currentUserId = 0)
        {
            Cre_ModeliasLog modeliasLogRequest = new Cre_ModeliasLog();
            Cre_ModeliasLog modeliasLogResponse = new Cre_ModeliasLog();
            Cre_ModeliasTransacciones modeliasTransaccion = new  Cre_ModeliasTransacciones();

            Modelias modelias;
            ModeliasConfigurationVM modeliasConfigurationVM;
            ModeliasScoreCrediticioRequestApiVM modeliasScoreCrediticioRequestApiVM;
            ModeliasScoreCrediticioResponseApiVM modeliasScoreCrediticioResponseApiVM = new ModeliasScoreCrediticioResponseApiVM();
            ResponseServiceSuccessVM<ModeliasScoreCrediticioResultVM> responseServiceSuccessVM = new ResponseServiceSuccessVM<ModeliasScoreCrediticioResultVM>();

            string id_log_solicitante = string.Empty,
                   message = string.Empty,
                   errorMessage = string.Empty,
                   responseContent = string.Empty,
                   riskLevel = string.Empty,
                   request_id = string.Empty,
                   logRequest = $"{nameof(curp)}:{curp},{nameof(email)}:{email},{nameof(numeroTelefono)}:{numeroTelefono}";
            int scoreCrediticio = -1;
            bool isSuccesful = false;

            try
            {
                modeliasConfigurationVM = GetModeliasConfigurationVM();
                AddModeliasLog(modeliasLogRequest, string.Format("Request: {0}", logRequest), DateTime.Now, currentUserId);
                _unitOfWork.Commit();

                id_log_solicitante = modeliasLogRequest.Id.ToString();
                modeliasScoreCrediticioRequestApiVM = MapToModeliasScoreCrediticioVM(id_log_solicitante, curp, email, numeroTelefono);
                modelias = new Modelias(modeliasConfigurationVM.ApiKeyModelias, modeliasConfigurationVM.ApiBaseUrlModelias, modeliasConfigurationVM.ApiUrlScore, modeliasConfigurationVM.ApiResponseTimeOut);

                var apiResultVM = modelias.GetScoreCrediticio(modeliasScoreCrediticioRequestApiVM);
                responseContent = apiResultVM.Content;
                if (!apiResultVM.Estatus)
                {
                    riskLevel = "Sin respuesta";
                    message = Resource.Error;
                    errorMessage = Resource.ErrorApi;
                }
                else
                {
                    modeliasScoreCrediticioResponseApiVM = JsonConvert.DeserializeObject<ModeliasScoreCrediticioResponseApiVM>(apiResultVM.Content);
                    if (!string.IsNullOrEmpty(modeliasScoreCrediticioResponseApiVM.error_code))
                    {
                        riskLevel = "ERROR";
                        isSuccesful = false;
                        message = modeliasScoreCrediticioResponseApiVM.message;
                    }
                    else
                    {
                        request_id = modeliasScoreCrediticioResponseApiVM.request_id;
                        scoreCrediticio = modeliasScoreCrediticioResponseApiVM.score;
                        riskLevel = modeliasScoreCrediticioResponseApiVM.risk_level;
                        isSuccesful = true;
                        message = Resource.Successful;
                    }
                }

            }
            catch (Exception ex) 
            {
                message = Resource.Error;
                errorMessage = ex.Message;
                isSuccesful = false;
            }

            var rangoAsignado = MapToRangoAsignado(riskLevel);

            AddModeliasLog(modeliasLogResponse,string.Format("Response: {0}, Error:{1}", responseContent, errorMessage), DateTime.Now,currentUserId);
            AddModeliasTransacciones(modeliasTransaccion,
                string.Format("Score:{0}",scoreCrediticio.ToString()),
                string.Format("Id_Solicitante:{0}", id_log_solicitante),
                string.Format("RangoAsignado:{0}",rangoAsignado.ToString()),
                string.Format("RiskLevel:{0}", riskLevel),
                            1, 
                            DateTime.Now,
                            isSuccesful,
                            currentUserId);
            _unitOfWork.Commit();


            responseServiceSuccessVM.Message = message;
            responseServiceSuccessVM.Success = isSuccesful;
            responseServiceSuccessVM.Value = new ModeliasScoreCrediticioResultVM() 
            { 
                Score = scoreCrediticio,
                RangoAsignado = rangoAsignado,
                Id = request_id
            };

            return responseServiceSuccessVM;
        }

        #endregion

        #region Privates

        #region MapToVm

        public ModeliasScoreCrediticioRequestApiVM MapToModeliasScoreCrediticioVM(string id, 
                                                                                  string curp, 
                                                                                  string email,
                                                                                  string numeroTelefono)
        {
            ModeliasScoreCrediticioRequestApiVM modeliasScoreCrediticioRequestApiVM = new ModeliasScoreCrediticioRequestApiVM
            {
                id = id,
                curp = curp,
                email = email,
                cellphone = numeroTelefono,
                timestamp = DateTime.Now,
                transaction_id = string.Format("T-{0}", id)
        };

            return modeliasScoreCrediticioRequestApiVM;
        }

        public ModeliasConfigurationVM MapToConfiguration(List<Cre_ModeliasConfig> lstConfigs)
        {
            ModeliasConfigurationVM modeliasConfigurationVM = new ModeliasConfigurationVM();

            modeliasConfigurationVM.ApiBaseUrlModelias = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiBaseUrl").Valor;
            modeliasConfigurationVM.ApiKeyModelias = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiKey").Valor;
            modeliasConfigurationVM.ApiUrlScore = lstConfigs.FirstOrDefault(x => x.Nombre == "ApiUrlScore").Valor;
            modeliasConfigurationVM.ApiResponseTimeOut = Convert.ToInt32(lstConfigs.FirstOrDefault(x => x.Nombre == "ApiResponseTimeOut").Valor);

            return modeliasConfigurationVM;
        }
        #endregion

        #region MapToEnum

        public RangoAsignado MapToRangoAsignado(string riskLevel)
        {
            switch (riskLevel)
            {
                case "LOW":
                    return RangoAsignado.Bajo;
                case "MEDIUM":
                    return RangoAsignado.Medio;
                case "HIGH":
                    return RangoAsignado.Alto;
                case "REJECTED":
                    return RangoAsignado.Rechazado;
                case "ERROR":
                    return RangoAsignado.Error;
                default:
                    return RangoAsignado.SinRespuesta;
            }
        }

        #endregion

        #region Configuration
        private ModeliasConfigurationVM GetModeliasConfigurationVM()
        {
            var listConfigurations = _CreModeliasConfigRepository.All.AsNoTracking().ToList();
            return MapToConfiguration(listConfigurations);
        }
        #endregion

        #region LogsTransacciones

        public void AddModeliasLog(Cre_ModeliasLog cre_ModeliasLog, string json,DateTime requestDate,int? userId = 0)
        {
            cre_ModeliasLog.AddModeliasLog(json, requestDate,userId.Value);
            _CreModeliasLogRepository.Add(cre_ModeliasLog);
        }

        public void AddModeliasTransacciones(Cre_ModeliasTransacciones cre_ModeliasTransacciones, 
                                     string referencia1, string referencia2, string referencia3, string referencia4,
                                     int tipo,
                                     DateTime transactionDate,
                                     bool success,
                                     int? userId = 1)
        {
            cre_ModeliasTransacciones.AddMoffinTransaccion(referencia1, referencia2, referencia3, referencia4, success, tipo, userId.Value);
            _CreModeliasTransaccionesRepository.Add(cre_ModeliasTransacciones);
        }

        #endregion

        #endregion

    }

    #region Class

    public class ModeliasConfigurationVM
    {
        public string ApiBaseUrlModelias { get; set; }
        public string ApiKeyModelias { get; set; }
        public string ApiUrlScore { get; set; }
        public int ApiResponseTimeOut { get; set; }
    }

    #endregion

}
