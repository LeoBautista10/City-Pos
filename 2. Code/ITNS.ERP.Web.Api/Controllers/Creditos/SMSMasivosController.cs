using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/SMSMasivos")]

    public class SMSMasivosController : BaseAPIController
    {
        #region Prperties
        private readonly ISMSMasivosService _SMSMasivosService;
        private readonly IEntityBaseRepository<Cre_SMSMasivosConfig> _CreSMSMasivosConfigRepository;
        #endregion

        #region Constructor

        public SMSMasivosController(
              ISMSMasivosService SMSMasivosService
            , IEntityBaseRepository<Cre_SMSMasivosConfig> CreSMSMasivosConfigRepository
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _SMSMasivosService = SMSMasivosService;
            _CreSMSMasivosConfigRepository = CreSMSMasivosConfigRepository;
        }
        #endregion

        #region Actions

        #region Config

        [HttpGet]
        [Route("GetConfig")]
        public async Task<HttpResponseMessage> GetCreParametros()
        {
            try
            {
                var DataConfig = _CreSMSMasivosConfigRepository.All.ToList();
                return Request.CreateResponse(HttpStatusCode.OK, DataConfig);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        [HttpPost]
        [Route("AddConfig")]
        public async Task<HttpResponseMessage> AddConfig(string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                Cre_SMSMasivosConfig Config = new Cre_SMSMasivosConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreSMSMasivosConfigRepository.Add(Config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPut]
        [Route("EditConfig")]
        public async Task<HttpResponseMessage> EditConfig(int ConfigId, string Nombre, string Valor, bool Encrypt)
        {
            try
            {
                if (Encrypt)
                    Valor = EncryptionService.Encrypt(Valor);

                var DataConfig = _CreSMSMasivosConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;
                DataConfig.Modified_User = CurrentUserId;
                DataConfig.Modified_Date = DateTime.Now;

                _CreSMSMasivosConfigRepository.Edit(DataConfig);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpDelete]
        [Route("DeleteConfig")]
        public async Task<HttpResponseMessage> DeleteConfig(int ConfigId)
        {
            try
            {
                var config = _CreSMSMasivosConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreSMSMasivosConfigRepository.Delete(config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion


        /// <summary>
        /// Devuelve la cantidad de créditos disponibles en SMSMasivos.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("CheckCreditsSMS")]
        public async Task<HttpResponseMessage> CheckCreditsSMS()
        {
            try
            {
                var response = _SMSMasivosService.CheckCreditsSMS(CurrentUserId);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Genera un reporte de entregas de mensajes SMS masivos.
        /// </summary>
        /// <param name="StartDate">Example: 2024-10-18 00:00:00</param>
        /// <param name="EndDate">Example:2024-10-18 23:59:59</param>
        /// <returns></returns>
        [HttpGet]
        [Route("DeliveryReport")]
        public async Task<HttpResponseMessage> DeliveryReport(string StartDate, string EndDate)
        {
            try
            {
                var response = _SMSMasivosService.DeliveryReport(StartDate, EndDate, CurrentUserId);
                if (response == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.InternalServerError}:{nameof(response)}:{response}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene una lista de todas las agendas creadas.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("GetAgenda")]
        public async Task<HttpResponseMessage> GetAgenda()
        {
            try
            {
                var response = _SMSMasivosService.GetAgendas(CurrentUserId);
                if (response == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.InternalServerError}:{nameof(response)}:{response}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Obtienes todos los contactos de una agenda especifica.
        /// </summary>
        /// <param name="List_Key"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("GetContactsByAgenda")]
        public async Task<HttpResponseMessage> GetContactsByAgenda(string List_Key)
        {
            try
            {
                var response = _SMSMasivosService.GetContactsByAgenda(List_Key, CurrentUserId);
                if (response == null)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{Resource.InternalServerError}:{nameof(response)}:{response}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Envía un código SMS de 6 dígitos al cliente especificado y lo almacena.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="CreditoId"></param>
        /// <param name="ActiveSandBox"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCodeSMS")]
        public async Task<HttpResponseMessage> SendCodeSMS(string TelCliente, int CreditoId, bool ActiveSandBox = true)
        {
            try
            {
                var response = _SMSMasivosService.SendCodeSMS(TelCliente, CreditoId, CurrentUserId, ActiveSandBox);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }


        /// <summary>
        /// Envía un código OTP por SMS o llamada al cliente especificado
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="VigenciaSMS"></param>
        /// <param name="Voice"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCodeSMSOTPRecord")]
        public async Task<HttpResponseMessage> SendCodeSMSOTPRecord(string TelCliente, DateTime VigenciaSMS, bool Voice)
        {
            try
            {
                var response = _SMSMasivosService.ProcessingCodeSMSOTPRecord(TelCliente, VigenciaSMS, Voice, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Reenvía un código OTP por SMS o llamada al cliente especificado
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="VigenciaSMS"></param>
        /// <param name="Voice"></param>
        /// <param name="ResetCode"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCodeSMSOTPResend")]
        public async Task<HttpResponseMessage> SendCodeSMSOTPResend(string TelCliente, DateTime VigenciaSMS, bool Voice,bool ResetCode)
        {
            try
            {
                var response = _SMSMasivosService.ProcessingCodeSMSOTResend(TelCliente, VigenciaSMS, Voice, CurrentUserId, ResetCode);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Valida si el código OTP ingresado por el cliente es correcto y aún está vigente.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="CodeSMS"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCodeSMSOTPCheck")]
        public async Task<HttpResponseMessage> SendCodeSMSOTPCheck(string TelCliente, string CodeSMS)
        {
            try
            {
                var response = _SMSMasivosService.ValidateCodeSMSOTP(TelCliente, CodeSMS, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Restablece el número de celular de un cliente en caso de que ya haya sido validado previamente
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="CreditoId"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCodeSMSOTPReset")]
        public async Task<HttpResponseMessage> SendCodeSMSOTPReset(string TelCliente, string CreditoId)
        {
            try
            {
                var response = _SMSMasivosService.ProcessingCodeSMSOTPReset(TelCliente, CreditoId, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Envía un código de 6 dígitos al cliente especificado a través de SMS (por defecto) o llamada. 
        /// Para enviar el código por llamada, establecer el parámetro "Voice" en true.
        /// Esta función automáticamente envía o reenvía un SMS o llamada si el código ha vencido o se encuentra vigente.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="CreditoId"></param>
        /// <param name="Voice"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCodeSMSOTP")]
        public async Task<HttpResponseMessage> SendCodeSMSOTP(string TelCliente, int CreditoId, bool Voice )
        {
            try
            {
                var response = _SMSMasivosService.SendCodeSMSOTP(TelCliente, CreditoId, CurrentUserId, Voice);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }

                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Valida el código SMS asociado a un crédito específico.
        /// </summary>
        /// <param name="CreditoId"></param>
        /// <param name="CodeSMS"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ValidateCodeSMS")]
        public async Task<HttpResponseMessage> ValidateCodeSMS(int CreditoId, string CodeSMS)
        {
            try
            {
                var response = _SMSMasivosService.ValidateCodeSMS(CreditoId, CodeSMS, CurrentUserId);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        /// <summary>
        /// Envía un mensaje SMS de expiración de un crédito a un cliente específico.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="CreditoId"></param>
        /// <param name="ActiveSandBox"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCreditExpiredSMS")]
        public async Task<HttpResponseMessage> SendCreditExpiredSMS(string TelCliente, int CreditoId, bool ActiveSandBox = true)
        {
            try
            {
                var response = _SMSMasivosService.SendCreditExpiredSMS(TelCliente, CreditoId, CurrentUserId, ActiveSandBox);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        /// <summary>
        /// Envía un mensaje SMS de recordatorio de pago de crédito a un cliente específico.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="CreditoId"></param>
        /// <param name="ActiveSandBox"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendPaymentReminderSMS")]
        public async Task<HttpResponseMessage> SendPaymentReminderSMS(string TelCliente, int CreditoId, bool ActiveSandBox = true)
        {
            try
            {
                var response = _SMSMasivosService.SendPaymentReminderSMS(TelCliente, CreditoId, CurrentUserId, ActiveSandBox);
                var contentString = response.Content.ReadAsStringAsync();
                var value = contentString.Result.Trim('"');
                if (response.StatusCode != HttpStatusCode.OK)
                {
                    return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{value}");
                }
                return Request.CreateResponse(HttpStatusCode.OK, value);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }


        /// <summary>
        /// Envia un mensaje SMS personalizado a un celular de un cliente especifico.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="Message"></param>
        /// <param name="ActiveSandBox"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCustomMessageSMS")]
        public async Task<HttpResponseMessage> SendCustomMessageSMS(string TelCliente, string Message, bool ActiveSandBox = true)
        {
            try
            {
                var response = _SMSMasivosService.SendCustomMessageSMS(TelCliente, Message, CurrentUserId, ActiveSandBox);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, false);

                return Request.CreateResponse(HttpStatusCode.OK, true);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Envia un mensaje SMS personalizado de vox a un celular de un cliente especifico.
        /// </summary>
        /// <param name="TelCliente"></param>
        /// <param name="Message"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("SendCustomVoiceMessageSMS")]
        public async Task<HttpResponseMessage> SendCustomVoiceMessageSMS(string TelCliente, string Message)
        {
            try
            {
                var response = _SMSMasivosService.SendCustomVoiceMessageSMS(TelCliente, Message, CurrentUserId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, false);

                return Request.CreateResponse(HttpStatusCode.OK, true);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Crea una nueva agenda para envíos de SMS.
        /// </summary>
        /// <param name="NameAgenda"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateAgendaSMS")]
        public async Task<HttpResponseMessage> CreateAgendaSMS(string NameAgenda)
        {
            try
            {
                var response = _SMSMasivosService.CreateAgendaSMS(NameAgenda, CurrentUserId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, false);

                return Request.CreateResponse(HttpStatusCode.OK, true);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Agrega o actualiza un contacto en una agenda especifica.
        /// </summary>
        /// <param name="list_key"></param>
        /// <param name="TelCliente"></param>
        /// <param name="Name"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddContactSMS")]
        public async Task<HttpResponseMessage> AddContactSMS(string list_key, string TelCliente, string Name)
        {
            try
            {
                var response = _SMSMasivosService.AddContactSMS(list_key, TelCliente, Name, CurrentUserId);
                if (response == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, response);

                return Request.CreateResponse(HttpStatusCode.OK, response);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Cambia el nombre de una agenda existente mediante su ListKey.
        /// </summary>
        /// <param name="NewName"></param>
        /// <param name="ListKey"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("AgendaChangeName")]
        public async Task<HttpResponseMessage> AgendaChangeName(string NewName, string ListKey)
        {
            try
            {
                var response = _SMSMasivosService.AgendaChangeName(NewName, ListKey, CurrentUserId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, false);

                return Request.CreateResponse(HttpStatusCode.OK, true);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Elimina una agenda existente mediante su ListKey.
        /// </summary>
        /// <param name="ListKey"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("DeleteAgenda")]
        public async Task<HttpResponseMessage> DeleteAgenda(string ListKey)
        {
            try
            {
                var response = _SMSMasivosService.DeleteAgenda(ListKey, CurrentUserId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, false);

                return Request.CreateResponse(HttpStatusCode.OK, true);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Elimina un contacto en una agenda especifica.
        /// </summary>
        /// <param name="ListKey"></param>
        /// <param name="TelCliente"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("DeleteContactByAgenda")]
        public async Task<HttpResponseMessage> DeleteContactByAgenda(string ListKey ,string TelCliente)
        {
            try
            {
                var response = _SMSMasivosService.DeleteContactByAgenda(ListKey, TelCliente, CurrentUserId);
                if (!response)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, false);

                return Request.CreateResponse(HttpStatusCode.OK, true);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion

    }
}
