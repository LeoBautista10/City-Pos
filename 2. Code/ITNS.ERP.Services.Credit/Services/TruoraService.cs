using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.Credit.Helpers;
using ITNS.ERP.Services.Credit.ViewModels.Truora;
using ITNS.ERP.Services.Credit.Helpers.Truora;
using ITNS.ERP.Services.Credit.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.IO;
using System.Drawing.Imaging;

namespace ITNS.ERP.Services.Credit.Services
{
    public interface ITruoraService
    {
        TruoraGenerateProcessResponseVM GenerateProcessValidationQR(TruoraGenerateProcessParamsVM truoraGenerateProcessParamsVM);
        TruoraProcessResultVM GetProcessResult(string processId);
        byte[] DownloadFile(string url);
        void WebhookProcessTruora(string Jwt, int userId = 1);
        List<TruoraMediaProcessResultVM> GetMediaByProcess(string processId);
        //TruoraValidationApiResponseVM GetValidationResult(string validationId);
    }
    public class TruoraService : ITruoraService
    {
        #region Properties

        private readonly IEntityBaseRepository<Cre_TruoraConfig> _TruoraConfig;
        private readonly IEntityBaseRepository<Cre_TruoraLog> _TruoraLog;
        private readonly IEntityBaseRepository<Cre_TruoraTransacciones> _TruoraTransacciones;
        private readonly IEntityBaseRepository<Cre_TruoraReferencia> _TruoraReferencia;

        protected readonly IUnitOfWork _unitOfWork;

        private const string MIDPrefix = "MID";

        #endregion

        #region Constructor

        public TruoraService(IEntityBaseRepository<Cre_TruoraConfig> TruoraConfig
                             , IEntityBaseRepository<Cre_TruoraLog> TruoraLog
                             , IEntityBaseRepository<Cre_TruoraTransacciones> TruoraTransacciones
                             , IEntityBaseRepository<Cre_TruoraReferencia> TruoraReferencia
                             , IUnitOfWork unitOfWork)
        {
            _TruoraConfig = TruoraConfig;
            _TruoraLog = TruoraLog;
            _TruoraTransacciones = TruoraTransacciones;
            _TruoraReferencia = TruoraReferencia;
            _unitOfWork = unitOfWork;
        }
        #endregion

        #region Actions

        public TruoraProcessResultVM GetProcessResult(string processId)
        {
            TruoraProcessResultVM truoraProcessResultVM = new TruoraProcessResultVM();
            truoraProcessResultVM.EstatusVerificacion = (int)TruoraProcessValidationStatus.Unknown;
            truoraProcessResultVM.ProcessId = processId;

            try
            {
                if (string.IsNullOrWhiteSpace(processId))
                {
                    return truoraProcessResultVM;
                }

                Cre_TruoraReferencia creTruoraReferencia = _TruoraReferencia.GetSingle(x => x.ProcessId == processId);

                if (creTruoraReferencia == null)
                {
                    return truoraProcessResultVM;
                }

                if (string.IsNullOrWhiteSpace(creTruoraReferencia.ProcessStatus))
                {
                    truoraProcessResultVM.EstatusVerificacion = (int)TruoraProcessValidationStatus.Pending;
                    return truoraProcessResultVM;
                }

                TruoraProcessValidationStatus processValidationStatus = ConvertStatusValidation(creTruoraReferencia.ProcessStatus);

                switch (processValidationStatus)
                {
                    case TruoraProcessValidationStatus.Pending:
                        truoraProcessResultVM.EstatusVerificacion = (int)processValidationStatus;
                        break;
                    case TruoraProcessValidationStatus.Success:
                        var result = GetProcessInfo(creTruoraReferencia.ProcessId, null,creTruoraReferencia?.ProcessDetail);
                        if (result != null)
                        {
                            truoraProcessResultVM.EstatusVerificacion = result.EstatusVerificacion;
                            truoraProcessResultVM.DocumentResult = result.DocumentResult;
                        }

                        break;
                    case TruoraProcessValidationStatus.Failure:
                        truoraProcessResultVM.EstatusVerificacion = (int)processValidationStatus;
                        break;
                    default:
                        truoraProcessResultVM.EstatusVerificacion = (int)processValidationStatus;
                        break;
                }
            }
            catch (Exception ex)
            {
                Utilities.LogError(string.Format("Truora.GetProcessResult: {0}|{1}|{2}",processId,ex.Message,ex.StackTrace),1,1);
            }

            return truoraProcessResultVM;
        }

        public TruoraGenerateProcessResponseVM GenerateProcessValidationQR(TruoraGenerateProcessParamsVM truoraGenerateProcessParamsVM)
        {
            Cre_TruoraReferencia cre_TruoraReferencia = new Cre_TruoraReferencia();
            TruoraGenerateProcessResponseVM truoraGenerateProcessResponseVM = new TruoraGenerateProcessResponseVM();
            TruoraTokenResponseVM truoraTokenResponseVM = null;
            TruoraConfigurationsVM truoraConfigurations = GetTruoraConfigurations();

            byte[] qrProccessUrl = null;
            string flowId = string.Empty,
                   urlRedirection = string.Empty,
                   urlProcess = string.Empty;

            if (truoraGenerateProcessParamsVM == null)
            {
                return truoraGenerateProcessResponseVM;
            }

            urlRedirection = truoraConfigurations.ApiKeyUrlRedirection;

            switch (truoraGenerateProcessParamsVM.TruoraGenerateProcessType)
            {
                case TruoraGenerateProcessType.CustomerOnboarding:
                    flowId = truoraConfigurations.FlowIdCustomerOnboarding;
                    truoraTokenResponseVM = GenerateKeyValidationApi(truoraConfigurations, TruoraKeyType.web, TruoraCountryCode.MX, TruoraGrant.digital_identity, urlRedirection, flowId);
                    break;
                case TruoraGenerateProcessType.SalesConfirmation:
                    flowId = truoraConfigurations.FlowIdSalesConfirmation;
                    truoraTokenResponseVM = GenerateKeyValidationApi(truoraConfigurations, TruoraKeyType.web, TruoraCountryCode.MX, TruoraGrant.digital_identity, urlRedirection, flowId);
                    break;
                default:
                    break;
            }

            if (truoraTokenResponseVM != null)
            {
                urlProcess = string.Format("{0}{1}", truoraConfigurations.ApiBaseIdentityProcessUrl, truoraTokenResponseVM.ApiKey);

                qrProccessUrl = GenerateQR(urlProcess, truoraConfigurations.QRProcessURLWidth, truoraConfigurations.QRProcessURLHeight);

                truoraGenerateProcessResponseVM.ProcessId = truoraTokenResponseVM.ProcessId;
                truoraGenerateProcessResponseVM.UrlProcess = urlProcess;
                truoraGenerateProcessResponseVM.Base64QrProcess = Convert.ToBase64String(qrProccessUrl);

                cre_TruoraReferencia.AddTruoraReferencia(truoraTokenResponseVM.ProcessId, TruoraProcessValidationStatus.Created.ToString(), DateTime.Now, 1, true);
                _TruoraReferencia.Add(cre_TruoraReferencia);
                _unitOfWork.Commit();
            }

            return truoraGenerateProcessResponseVM;
        }

        public void WebhookProcessTruora(string Jwt,int userId = 1)
        {
            Cre_TruoraLog cre_TruoraLog = new Cre_TruoraLog();
            Cre_TruoraTransacciones cre_TruoraTransacciones = new Cre_TruoraTransacciones();
            TruoraWebhookResponseVM truoraWebhookResponseVM;
            TruoraConfigurationsVM truoraConfigurationsVM;
            string payload = string.Empty,message = string.Empty;
            bool isSuccessful = false;
            DateTime dateTime = DateTime.Now;

            try
            {
                if (string.IsNullOrEmpty(Jwt))
                {
                    isSuccessful = false;
                    return;
                }
                else
                {
                    truoraConfigurationsVM = GetTruoraConfigurations();
                    payload = JWTDecodePayload(Jwt, truoraConfigurationsVM.ApiWebhookProcessSignedKey);

                    if (!string.IsNullOrEmpty(payload))
                    {
                        truoraWebhookResponseVM = JsonConvert.DeserializeObject<TruoraWebhookResponseVM>(payload);

                        var webhookEvent = truoraWebhookResponseVM?.events.FirstOrDefault(x => ConvertWebhookType(x.event_type) == TruoraWebhookEventType.identity_process);

                        if (webhookEvent != null)
                        {
                            ProcessWebhookEvent(webhookEvent);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                message = string.Format("|Error: {0}|{1}",ex.Message,ex.StackTrace);
                isSuccessful = false;
            }

            cre_TruoraLog.AddTruoraLog(string.Format("Webhook: {0}{1}",Jwt, message), dateTime, 1);
            cre_TruoraTransacciones.AddTruoraTransaccion(string.Empty, string.Empty, string.Empty, string.Empty, userId, 1, isSuccessful, dateTime);

            _TruoraLog.Add(cre_TruoraLog);
            _TruoraTransacciones.Add(cre_TruoraTransacciones);

            _unitOfWork.Commit();

        }

        public byte[] DownloadFile(string url)
        {
            return DownloadUrlFile(url);
        }


        public List<TruoraMediaProcessResultVM> GetMediaByProcess(string processId)
        {
            string flowId = string.Empty,
                   salesConfirmationUrl = string.Empty,
                   ineFrenteUrl = string.Empty,
                   ineReversoUrl = string.Empty;

            List<TruoraMediaProcessResultVM> truoraMediaProcessResultVM = new List<TruoraMediaProcessResultVM>();

            try
            {
                TruoraConfigurationsVM truoraConfigurations = GetTruoraConfigurations();
                string jsonProcessDetail = GetJsonProcessDetail(TruoraProcessDetailSource.Api, processId);

                var truoraProcessResponseVM = JsonConvert.DeserializeObject<TruoraProcessApiResponseVM>(jsonProcessDetail);

                if (truoraProcessResponseVM != null)
                {
                    if (truoraConfigurations.FlowIdCustomerOnboarding == truoraProcessResponseVM.flow_id)
                    {
                        var documenValidationResult = truoraProcessResponseVM?.validations?.FirstOrDefault(x => x.type == TruoraValidationType.document_validation.GetDisplayName());

                        if (documenValidationResult != null)
                        {
                            truoraMediaProcessResultVM.Add(new TruoraMediaProcessResultVM(TruoraMediaImageType.INEFrente, documenValidationResult.front_image));
                            truoraMediaProcessResultVM.Add(new TruoraMediaProcessResultVM(TruoraMediaImageType.INEReverso, documenValidationResult.reverse_image));
                        }
                    }
                    else if (truoraConfigurations.FlowIdSalesConfirmation == truoraProcessResponseVM.flow_id)
                    {
                        string mediaId = truoraProcessResponseVM.last_finished_step?.verification_output?.outputs?
                            .FirstOrDefault(x => !string.IsNullOrEmpty(x?.value) && x.value.StartsWith(MIDPrefix))?.value ?? string.Empty;

                        if (!string.IsNullOrEmpty(mediaId))
                        {
                            string mediaApiResult = GetMediaResultApi(mediaId);

                            if (!string.IsNullOrEmpty(mediaApiResult))
                            {
                                TruoraMediaApiResponseVM truoraMediaApiResponseVM = JsonConvert.DeserializeObject<TruoraMediaApiResponseVM>(mediaApiResult);
                                salesConfirmationUrl = truoraMediaApiResponseVM.url;

                                truoraMediaProcessResultVM.Add(new TruoraMediaProcessResultVM(TruoraMediaImageType.SalesConfirmation, salesConfirmationUrl));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.LogError(string.Format("Truora.GetMediaByProcess: {0}|{1}|{2}", processId, ex.Message, ex.StackTrace), 1, 1);
            }



            return truoraMediaProcessResultVM;
        }

        #endregion

        #region Privates

        private TruoraProcessResultVM GetProcessInfo(string processId, TruoraProcessDetailSource? truoraProcessDetailSource, string jsonProcessInMemory = null)
        {
            TruoraProcessResultVM truoraProcessResultVM = new TruoraProcessResultVM();
            string jsonProcessDetail = string.Empty;
            truoraProcessResultVM.EstatusVerificacion = (int)TruoraProcessValidationStatus.Unknown;
            truoraProcessResultVM.DocumentResult = new TruoraDocumentResultVM();
            TruoraProcessApiResponseVM truoraValidationResponseVM;

            try
            {
                if (string.IsNullOrWhiteSpace(processId))
                {
                    return truoraProcessResultVM;
                }
                else
                {
                    jsonProcessDetail = jsonProcessInMemory ?? GetJsonProcessDetail(truoraProcessDetailSource, processId);
                    
                    if (!string.IsNullOrWhiteSpace(jsonProcessDetail))
                    {
                        truoraValidationResponseVM = JsonConvert.DeserializeObject<TruoraProcessApiResponseVM>(jsonProcessDetail);
                        if (truoraValidationResponseVM != null)
                        {
                            truoraProcessResultVM.EstatusVerificacion = (int)ConvertStatusValidation(truoraValidationResponseVM?.status);
                            var documenValidationResult = truoraValidationResponseVM?.validations?.FirstOrDefault(x => x.type == TruoraValidationType.document_validation.GetDisplayName());
                            if (documenValidationResult != null)
                            {
                                truoraProcessResultVM.DocumentResult = GetDocumentDetails(documenValidationResult.details.document_details, truoraProcessResultVM.DocumentResult);
                                truoraProcessResultVM.DocumentResult.IneFrente = documenValidationResult.front_image;
                                truoraProcessResultVM.DocumentResult.IneReverso = documenValidationResult.reverse_image;
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                truoraProcessResultVM.EstatusVerificacion = (int)TruoraProcessValidationStatus.Unknown;
            }

            return truoraProcessResultVM;
        }

        private byte[] DownloadUrlFile(string url)
        {
            byte[] file = null;
            Truora truora;
            try
            {
                if (string.IsNullOrWhiteSpace(url))
                {
                    file = null;
                }

                truora = new Truora(null, null, null);

                file = truora.DownloadFile(url);
            }
            catch (Exception)
            {
                file = null;
            }

            return file;
        }

        private byte[] GenerateQR(string content, int width, int height)
        {
            byte[] bmpBytes = null;
            var test1 = new ZXing.BarcodeWriter();
            test1.Format = ZXing.BarcodeFormat.QR_CODE;
            test1.Options.Width = width;
            test1.Options.Height = height;

            var qrWriter = test1.Write(content);

            using (var ms = new MemoryStream())
            {
                qrWriter.Save(ms, ImageFormat.Png);
                bmpBytes = ms.ToArray();
            }
            return bmpBytes;
        }

        private TruoraTokenResponseVM GenerateKeyValidationApi(TruoraConfigurationsVM truoraConfigurations, TruoraKeyType truoraKeyType, TruoraCountryCode countryCode, TruoraGrant truoraGrant, string urlRedirection, string flowId,int userId=1)
        {
            TruoraTokenResponseVM truoraTokenResponseVM = new TruoraTokenResponseVM();
            Truora truora;
            Cre_TruoraLog truoraLogRequest = new Cre_TruoraLog();
            Cre_TruoraLog truoraLogResponse = new Cre_TruoraLog();
            Cre_TruoraTransacciones truoraTransacciones = new Cre_TruoraTransacciones();

            string endpointUrl = string.Empty, contentResponse = string.Empty, message = string.Empty;
            bool isSuccessful = false;

            try
            {
                endpointUrl = truoraConfigurations.ApiUrlGenerateToken;

                truora = new Truora(truoraConfigurations.ApiKey, truoraConfigurations.ApiBaseAccountUrl, endpointUrl);
                var generateTokenVM = ProcessGenerateTokenKey(truoraKeyType.ToString(), truoraConfigurations.ApiKeyVersion, countryCode.ToString()
                                                             , truoraGrant.GetDisplayName(), urlRedirection, flowId);
                var response = truora.GenerateTokenKey(generateTokenVM);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    contentResponse = response.Content;
                    var jsonResponse = JsonConvert.DeserializeObject<TruoraGenerateTokenApiResponseVM>(contentResponse);

                    var payload = JWTGetPayload(jsonResponse.api_key);
                    var jsonPayload = JsonConvert.DeserializeObject<TruoraPayloadTokenApiResponseVM>(payload);

                    var jsonAdditionalData = JsonConvert.DeserializeObject<TruoraPayloadTokenAdditionalDataApiResponseVM>(jsonPayload.additional_data);

                    truoraTokenResponseVM.ProcessId = jsonAdditionalData.process_id;
                    truoraTokenResponseVM.ApiKey = jsonResponse.api_key;
                    isSuccessful = true;
                }

            }
            catch (Exception ex)
            {
                message = string.Format("|Error: {0}|{1}", ex.Message, ex.StackTrace);
                truoraTokenResponseVM = null;
            }

            truoraLogResponse.AddTruoraLog(string.Format("{0}{1}",contentResponse,message), DateTime.Now, userId);
            truoraTransacciones.AddTruoraTransaccion(truoraKeyType.ToString(), truoraTokenResponseVM.ProcessId, null, null, userId, (int)TruoraMethods.GenerateKey, isSuccessful, DateTime.Now);

            _TruoraLog.Add(truoraLogResponse);
            _TruoraTransacciones.Add(truoraTransacciones);

            _unitOfWork.Commit();

            return truoraTokenResponseVM;
        }

        private string GetProcessResultApi(string processId, int userId = 1)
        {
            TruoraConfigurationsVM truoraConfigurations;
            Truora truora;
            Cre_TruoraLog truoraLogRequest = new Cre_TruoraLog();
            Cre_TruoraLog truoraLogResponse = new Cre_TruoraLog();
            Cre_TruoraTransacciones truoraTransacciones = new Cre_TruoraTransacciones();

            string endpointUrl = string.Empty, 
                   contentResponse = string.Empty,
                   apiUrlBaseIdentity = string.Empty,
                   message = string.Empty;
            bool isSuccessful = false;

            try
            {
                truoraConfigurations = GetTruoraConfigurations();
                apiUrlBaseIdentity = truoraConfigurations.ApiBaseIdentityUrl;
                endpointUrl = truoraConfigurations.ApiUrlProcessResult;

                truora = new Truora(truoraConfigurations.ApiKey, apiUrlBaseIdentity, endpointUrl);

                var response = truora.GetProcessResult(processId);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    contentResponse = response.Content;
                    isSuccessful = true;
                }

            }
            catch (Exception ex)
            {
                message = string.Format("|Error:{0}",ex.Message);
            }

            truoraLogResponse.AddTruoraLog(string.Format("{0}{1}",contentResponse,message), DateTime.Now, userId);
            truoraTransacciones.AddTruoraTransaccion(processId,null, null, null, userId, (int)TruoraMethods.ProcessResult, isSuccessful, DateTime.Now);

            _TruoraLog.Add(truoraLogResponse);
            _TruoraTransacciones.Add(truoraTransacciones);

            _unitOfWork.Commit();

            return contentResponse;
        }

        private string GetMediaResultApi(string mediaId, int userId = 1)
        {
            TruoraConfigurationsVM truoraConfigurations;
            Truora truora;
            Cre_TruoraLog truoraLogRequest = new Cre_TruoraLog();
            Cre_TruoraLog truoraLogResponse = new Cre_TruoraLog();
            Cre_TruoraTransacciones truoraTransacciones = new Cre_TruoraTransacciones();

            string endpointUrl = string.Empty,
                   contentResponse = string.Empty,
                   apiUrlBaseFlows = string.Empty,
                   message = string.Empty;
            bool isSuccessful = false;

            try
            {
                truoraConfigurations = GetTruoraConfigurations();
                apiUrlBaseFlows = truoraConfigurations.ApiBaseFlowsUrl;
                endpointUrl = truoraConfigurations.ApiUrlMediaResult;

                truora = new Truora(truoraConfigurations.ApiKey, apiUrlBaseFlows, endpointUrl);

                var response = truora.GetMediaResult(mediaId);
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    contentResponse = response.Content;
                    isSuccessful = true;
                }

            }
            catch (Exception ex)
            {
                message = string.Format("|Error:{0}", ex.Message);
            }

            truoraLogResponse.AddTruoraLog(string.Format("{0}{1}", contentResponse, message), DateTime.Now, userId);
            truoraTransacciones.AddTruoraTransaccion(mediaId, null, null, null, userId, (int)TruoraMethods.ProcessResult, isSuccessful, DateTime.Now);

            _TruoraLog.Add(truoraLogResponse);
            _TruoraTransacciones.Add(truoraTransacciones);

            _unitOfWork.Commit();

            return contentResponse;
        }

        private TruoraValidationApiResponseVM<T> GetValidationResult<T>(string validationId,bool showDetails,int userId = 1)
        {
            TruoraValidationApiResponseVM<T> truoraValidationResponseVM = new TruoraValidationApiResponseVM<T>();
            TruoraConfigurationsVM truoraConfigurations;
            Truora truora;
            Cre_TruoraLog truoraLogRequest = new Cre_TruoraLog();
            Cre_TruoraLog truoraLogResponse = new Cre_TruoraLog();
            Cre_TruoraTransacciones truoraTransacciones = new Cre_TruoraTransacciones();

            string endpointUrl = string.Empty, contentResponse = string.Empty, message = string.Empty;
            bool isSuccessful = false;

            try
            {
                truoraConfigurations = GetTruoraConfigurations();
                endpointUrl = GetConfiguration("ApiUrlValidationResult")?.Valor;

                truora = new Truora(truoraConfigurations.ApiKey, truoraConfigurations.ApiBaseChecksUrl, endpointUrl);

                var response = truora.GetValidationResult(validationId,showDetails);

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    contentResponse = response.Content;
                    truoraValidationResponseVM = JsonConvert.DeserializeObject<TruoraValidationApiResponseVM<T>>(contentResponse);
                    isSuccessful = true;
                }

            }
            catch (Exception ex)
            {
                message = ex.Message;
                truoraValidationResponseVM = null;
            }

            truoraLogResponse.AddTruoraLog(contentResponse, DateTime.Now, userId);
            truoraTransacciones.AddTruoraTransaccion(validationId, null, null, null, userId, (int)TruoraMethods.ValidationResult, isSuccessful, DateTime.Now);

            _TruoraLog.Add(truoraLogResponse);
            _TruoraTransacciones.Add(truoraTransacciones);

            _unitOfWork.Commit();

            return truoraValidationResponseVM;
        }

        private TruoraGenerateTokenApiRequestVM ProcessGenerateTokenKey(string keyType, string apiKeyVersion, string country, string grant, string urlRedirect, string flowId)
        {
            TruoraGenerateTokenApiRequestVM truoraGenerateTokenRequestVM = new TruoraGenerateTokenApiRequestVM();

            truoraGenerateTokenRequestVM.key_type = keyType;
            truoraGenerateTokenRequestVM.api_key_version = apiKeyVersion;
            truoraGenerateTokenRequestVM.country = country;
            truoraGenerateTokenRequestVM.grant = grant;
            truoraGenerateTokenRequestVM.redirect_url = urlRedirect;
            truoraGenerateTokenRequestVM.flow_id = flowId;

            return truoraGenerateTokenRequestVM;
        }

        private TruoraConfigurationsVM GetTruoraConfigurations()
        {
            TruoraConfigurationsVM truoraConfigurations = new TruoraConfigurationsVM();

            var listConfigurations = _TruoraConfig.All.AsNoTracking().OrderBy(x => x.Id).ToList();

            truoraConfigurations.ApiUrlProcessResult = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiUrlProcessResult").Valor;
            truoraConfigurations.ApiUrlValidationResult = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiUrlValidationResult").Valor;
            truoraConfigurations.ApiUrlGenerateToken = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiUrlGenerateToken").Valor;
            truoraConfigurations.ApiKeyUrlRedirection = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiKeyUrlRedirection").Valor;
            truoraConfigurations.ApiKeyVersion = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiKeyVersion").Valor;
            truoraConfigurations.FlowIdCustomerOnboarding = listConfigurations.FirstOrDefault(x => x.Nombre == "FlowIdCustomerOnboarding").Valor;
            truoraConfigurations.FlowIdSalesConfirmation = listConfigurations.FirstOrDefault(x => x.Nombre == "FlowIdSalesConfirmation").Valor;
            truoraConfigurations.ApiKey = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiKey").Valor;
            truoraConfigurations.ApiWebhookProcessSignedKey = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiWebhookProcessSignedKey").Valor;
            truoraConfigurations.QRProcessURLWidth = Convert.ToInt32(listConfigurations.FirstOrDefault(x => x.Nombre == "QRProcessUrlWidth").Valor);
            truoraConfigurations.QRProcessURLHeight = Convert.ToInt32(listConfigurations.FirstOrDefault(x => x.Nombre == "QRProcessUrlHeight").Valor);
            truoraConfigurations.ApiBaseIdentityUrl = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiBaseIdentityUrl").Valor;
            truoraConfigurations.ApiBaseIdentityProcessUrl = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiBaseIdentityProcessUrl").Valor;
            truoraConfigurations.ApiBaseAccountUrl = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiBaseAccountUrl").Valor;
            truoraConfigurations.ApiBaseValidationsUrl = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiBaseValidationsUrl").Valor;
            truoraConfigurations.ApiBaseChecksUrl = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiBaseChecksUrl").Valor;
            truoraConfigurations.ApiBaseFlowsUrl = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiBaseFlowsUrl")?.Valor;
            truoraConfigurations.ApiUrlMediaResult = listConfigurations.FirstOrDefault(x => x.Nombre == "ApiUrlMediaResult")?.Valor;

            return truoraConfigurations;
        }

        private Cre_TruoraConfig GetConfiguration(string name)
        {
            return _TruoraConfig.GetSingle(x => x.Nombre == name);
        }

        private string JWTDecodePayload(string token, string signin)
        {
            string json = null;
            try
            {
                json = Jose.JWT.Decode(token,Encoding.UTF8.GetBytes(signin));
            }
            catch (Exception ex)
            {
                json = null;
            }
            return json;
        }

        private string JWTDecodePayload(string token)
        {
            string json = null;
            try
            {
                json = Jose.JWT.Decode(token);
            }
            catch (Exception ex)
            {
                json = null;
            }
            return json;
        }

        private string JWTGetPayload(string token)
        {
            string json = null;
            try
            {
                json = Jose.JWT.Payload(token);
            }
            catch (Exception ex)
            {
                json = null;
            }
            return json;
        }

        private TruoraDocumentResultVM GetDocumentDetails(TruoraDocumentDetailsVM documentDetailsResponseVM,TruoraDocumentResultVM truoraDocumentResultVM= null)
        {
            if (truoraDocumentResultVM == null)
            {
                truoraDocumentResultVM = new TruoraDocumentResultVM();
            }

            if (documentDetailsResponseVM != null)
            {
                if (documentDetailsResponseVM?.mexico_document != null)
                {
                    truoraDocumentResultVM.NumeroIne = documentDetailsResponseVM?.mexico_document?.elector_key;
                    truoraDocumentResultVM.CURP = documentDetailsResponseVM?.document_number;
                    truoraDocumentResultVM.Nombres = documentDetailsResponseVM?.name;
                    truoraDocumentResultVM.Apellidos = documentDetailsResponseVM?.last_name;
                    truoraDocumentResultVM.ApellidoPaterno = documentDetailsResponseVM?.first_last_name;
                    truoraDocumentResultVM.ApellidoMaterno = documentDetailsResponseVM?.second_last_name;
                    truoraDocumentResultVM.FechaNacimiento = documentDetailsResponseVM.date_of_birth;
                    truoraDocumentResultVM.FechaEmision = documentDetailsResponseVM.issue_date;
                    truoraDocumentResultVM.FechaExipracion = documentDetailsResponseVM.expiration_date;
                    truoraDocumentResultVM.Sexo = GetGender(ConvertGender(documentDetailsResponseVM?.gender));
                    truoraDocumentResultVM.Direccion = documentDetailsResponseVM?.residence_address;
                    truoraDocumentResultVM.CodigoPostal = documentDetailsResponseVM?.postal_code;
                }
            }

            return truoraDocumentResultVM;
        }

        
         private TruoraProcessValidationStatus ConvertStatusValidation(string value)
        {
            return Enum.TryParse<TruoraProcessValidationStatus>(value, ignoreCase: true, out var result)
                ? result
                : TruoraProcessValidationStatus.Unknown;
        }

        private TruoraWebhookEventType ConvertWebhookType(string value)
        {
            return Enum.TryParse<TruoraWebhookEventType>(value, ignoreCase: true, out var result)
                ? result
                : TruoraWebhookEventType.Unknown;
        }

        private TruoraGender ConvertGender(string value)
        {
            return Enum.TryParse<TruoraGender>(value, ignoreCase: true, out var result)
                ? result
                : TruoraGender.Unknown;
        }


        private void ProcessWebhookEvent(TruoraWebhookEventApiVM truoraWebhookEventApiVM)
        {
            if (truoraWebhookEventApiVM == null || truoraWebhookEventApiVM?.data_object == null)
            {
                return;
            }

            string processId = string.Empty,
                   processStatus = string.Empty,
                   jsonProcessDetail = null;
            Cre_TruoraReferencia creTruoraReferencia = null;
            TruoraWebhookEventObjectDataApiVM truoraWebhookEventObjectData = null;
            TruoraProcessValidationStatus truoraProcessValidationStatus = TruoraProcessValidationStatus.Unknown;
            TruoraWebhookEventType eventType = ConvertWebhookType(truoraWebhookEventApiVM.event_type);

            switch (eventType)
            {
                case TruoraWebhookEventType.identity_process:
                    truoraWebhookEventObjectData = truoraWebhookEventApiVM?.data_object;
                    processId = truoraWebhookEventObjectData?.process_id;
                    processStatus = truoraWebhookEventObjectData?.status;
                    creTruoraReferencia = _TruoraReferencia.GetSingle(x => x.ProcessId == processId);

                    if (creTruoraReferencia == null)
                    {
                        return;
                    }

                    truoraProcessValidationStatus = ConvertStatusValidation(processStatus);

                    if (truoraProcessValidationStatus == TruoraProcessValidationStatus.Success)
                    {
                        jsonProcessDetail = GetJsonProcessDetail(TruoraProcessDetailSource.Api,processId);
                        if (string.IsNullOrWhiteSpace(jsonProcessDetail))
                        {
                            processStatus = TruoraProcessValidationStatus.Failure.ToString();
                        }
                    }

                    creTruoraReferencia.AddTruoraReferencia(processId, processStatus, DateTime.Now, 1, false,jsonProcessDetail);

                    _unitOfWork.Commit();
                    break;
                case TruoraWebhookEventType.Unknown:
                    break;
                default:
                    break;
            }

        }

        private string GetJsonProcessDetail(TruoraProcessDetailSource? truoraProcessDetailSource,string processId)
        {
            string jsonDetail = null;

            if (string.IsNullOrWhiteSpace(processId) || !truoraProcessDetailSource.HasValue)
            {
                return null;
            }

            switch (truoraProcessDetailSource)
            {
                case TruoraProcessDetailSource.Database:
                    var creTruoraReferencia = _TruoraReferencia.GetSingle(x => x.ProcessId == processId);
                    if (creTruoraReferencia != null && !string.IsNullOrWhiteSpace(creTruoraReferencia?.ProcessDetail))
                    {
                        jsonDetail = creTruoraReferencia?.ProcessDetail;
                    }
                    break;
                case TruoraProcessDetailSource.Api:
                    jsonDetail = GetProcessResultApi(processId);
                    break;
                default:
                    break;
            }

            return jsonDetail;
        }

        private string GetGender(TruoraGender truoraGender)
        {
            string gender = string.Empty;

            switch (truoraGender)
            {
                case TruoraGender.male:
                    gender = "H";
                    break;
                case TruoraGender.female:
                    gender = "M";
                    break;
                default:
                    gender = null;
                    break;
            }

            return gender;
        }

        #endregion
    }

    #region Class
    public class TruoraConfigurationsVM
    {
        public string ApiBaseChecksUrl { get; set; }
        public string ApiBaseIdentityUrl { get; set; }
        public string ApiBaseIdentityProcessUrl { get; set; }
        public string ApiBaseAccountUrl { get; set; }
        public string ApiBaseValidationsUrl { get; set; }
        public string ApiDocumentsBaseUrl { get; set; }
        public string ApiBaseFlowsUrl { get; set; }
        public string ApiUrlGenerateToken { get; set; }
        public string ApiUrlValidationResult { get; set; }
        public string ApiUrlProcessResult { get; set; }
        public string ApiUrlCreateValidation { get; set; }
        public string ApiUrlMediaResult { get; set; }
        public string ApiKey { get; set; }
        public string ApiWebhookProcessSignedKey { get; set; }
        public string FlowIdCustomerOnboarding { get; set; }
        public string FlowIdSalesConfirmation { get; set; }
        public string ApiKeyVersion { get; set; }
        public string ApiKeyUrlRedirection { get; set; }
        public int QRProcessURLWidth { get; set; }
        public int QRProcessURLHeight { get; set; }


    }
    #endregion


}
