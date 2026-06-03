using ITNS.ERP.Data;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit.apis.MoonFlow;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ITNS.ERP.Web.Api.Controllers.Creditos
{
    [RoutePrefix("api/Creditos/MoonFlow")]
    public class MoonFlowController : BaseAPIController
    {
        #region Properties
        private readonly IMoonFlowService _MoonFlowService;
        private readonly IEntityBaseRepository<Cre_MoonFlowConfig> _CreMoonFlowConfigRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepositoy;
        #endregion

        #region Constructor
        public MoonFlowController(
              IMoonFlowService MoonFlowService
            , IEntityBaseRepository<Cre_MoonFlowConfig> CreMoonFlowConfigRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepositoy
            , IUnitOfWork unitOfWork) :base(unitOfWork)
        {
            _CreMoonFlowConfigRepository = CreMoonFlowConfigRepository;
            _MoonFlowService = MoonFlowService;
            _CreClienteRepositoy = CreClienteRepositoy;
        }
        #endregion

        #region Config

        [HttpGet]
        [Route("GetConfig")]
        public async Task<HttpResponseMessage> GetCreParametros()
        {
            try
            {
                var DataConfig = _CreMoonFlowConfigRepository.All.ToList();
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

                Cre_MoonFlowConfig Config = new Cre_MoonFlowConfig
                {
                    Nombre = Nombre,
                    Valor = Valor,
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,

                };
                _CreMoonFlowConfigRepository.Add(Config);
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

                var DataConfig = _CreMoonFlowConfigRepository.GetSingle(x => x.Id == ConfigId);
                DataConfig.Nombre = Nombre;
                DataConfig.Valor = Valor;
                DataConfig.Modified_User = CurrentUserId;
                DataConfig.Modified_Date = DateTime.Now;

                _CreMoonFlowConfigRepository.Edit(DataConfig);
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
                var config = _CreMoonFlowConfigRepository.GetSingle(x => x.Id == ConfigId);

                _CreMoonFlowConfigRepository.Delete(config);
                _unitOfWork.Commit();

                return Request.CreateResponse(HttpStatusCode.OK);

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion

        #region Actions

        #region GET
        [HttpGet]
        [Route("ViewAPIBatchProcessStatus")]
        public async Task<HttpResponseMessage> ViewAPIBatchProcessStatus(string ApiBatchProcessId)
        {
            try
            {
                var response = _MoonFlowService.ViewAPIBatchProcessStatus(ApiBatchProcessId, CurrentUserId);
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpGet]
        [Route("TipoTotalClientes")]
        public async Task<HttpResponseMessage> TipoTotalClientes(TypeTotalClientes Tipo)
        {
            try
            {
                int? Total = null;
                switch (Tipo)
                {
                    case TypeTotalClientes.TotalClientes:
                        Total = _CreClienteRepositoy.GetAll().Count();
                        break;
                    case TypeTotalClientes.TotalClientesConCredito:
                        Total = _CreClienteRepositoy.GetAll().Where(x => x.Creditos.Any()).Count();
                        break;
                    case TypeTotalClientes.TotalClientesActivosTiempoRetraso:
                        Total = _CreClienteRepositoy.GetAll().Where(x=>x.Creditos.Any(c=>c.Estatus ==EstatusCredito.ActivoEnTiempo || c.Estatus == EstatusCredito.ActivoRetraso)).Count();
                        break;
                    case TypeTotalClientes.TotalClientesTerminadoPagado:
                        Total = _CreClienteRepositoy.GetAll().Where(x => x.Creditos.Any(c => c.Estatus == EstatusCredito.TerminadoCorrecto)).Count();
                        break;
                    case TypeTotalClientes.TotalClientesNoActivosTiempoRtraso:
                        Total = _CreClienteRepositoy.GetAll().Where(x => x.Creditos.Any(c => c.Estatus != EstatusCredito.ActivoEnTiempo && c.Estatus != EstatusCredito.ActivoRetraso)).Count();
                        break;
                    case TypeTotalClientes.TotalClientesConCreditosInactivos:
                        Total = _CreClienteRepositoy.GetAll().Where(x => x.Creditos.All(c => c.Activo == false)).Count();
                        break;
                    default:
                        break;
                }
                return Request.CreateResponse(HttpStatusCode.OK, Total);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion

        #region POST

        [HttpPost]
        [Route("ManageClientB2C")]
        public async Task<HttpResponseMessage> ManageClientB2C(int ClienteId, bool? Active = null, bool? Deleted = null, bool? SendEmail = false)
        {
            try
            {
                var ManageClientB2C = _MoonFlowService.ManageClientB2C(ClienteId,CurrentUserId,Active,Deleted,SendEmail);
                return Request.CreateResponse(HttpStatusCode.OK, ManageClientB2C);

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPost]
        [Route("ManageClientB2CMassive")]
        public async Task<HttpResponseMessage> ManageClientB2CMassive()
        {
            try
            {
                using (ERPContext context = new ERPContext())
                {
                    _MoonFlowService.ManageClientB2CMassive(context);
                    return Request.CreateResponse(HttpStatusCode.OK, "Test");
                }

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPost]
        [Route("ManagePaymentOrderRecordB2C")]
        public async Task<HttpResponseMessage> ManagePaymentOrderRecordB2C(int AmortizacionId, bool? Deleted = false, bool SendEmail = false)
        {
            try
            {
                var ManagePaymentOrderRecordsB2C = _MoonFlowService.ManagePaymentOrderRecordB2C(AmortizacionId,CurrentUserId,Deleted,SendEmail);
                return Request.CreateResponse(HttpStatusCode.OK, ManagePaymentOrderRecordsB2C);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPost]
        [Route("ManagePaymentOrderRecordsB2C")]
        public async Task<HttpResponseMessage> ManagePaymentOrderRecordsB2C(int ClienteId, bool? Deleted = false, bool SendEmail = false)
        {
            try
            {
                var ManagePaymentOrderRecordsB2C = _MoonFlowService.ManagePaymentOrderRecordsB2C(ClienteId, CurrentUserId, Deleted, SendEmail);
                return Request.CreateResponse(HttpStatusCode.OK, ManagePaymentOrderRecordsB2C);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPost]
        [Route("ManagePaymentOrderRecordsB2CMassive")]
        public async Task<HttpResponseMessage> ManagePaymentOrderRecordsB2CMassive()
        {
            try
            {
                using (ERPContext context = new ERPContext())
                {
                    _MoonFlowService.ManagePaymentOrderRecordsB2CMassive(context);
                    return Request.CreateResponse(HttpStatusCode.OK, "Test");
                }

            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        [HttpPost]
        [Route("ProccessMoonFlowCreditos")]
        public async Task<HttpResponseMessage> ProccessMoonFlowCreditos()
        {
            try
            {
                using (ERPContext _context = new ERPContext())
                {
                    IMoonFlowService MoonFlow = new MoonFlowService();
                    MoonFlow.ProccessMoonFlowCreditos(_context);
                    return Request.CreateResponse(HttpStatusCode.OK, true);
                }
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }
        #endregion

        #region Delete

        [HttpDelete]
        [Route("DeleteManageClientB2CMassive")]
        public async Task<HttpResponseMessage> DeleteManageClientB2CMassive()
        {
            try
            {
                var response = _MoonFlowService.DeleteManageClientB2CMassive();
                return Request.CreateResponse(HttpStatusCode.OK, response);
            }
            catch (Exception ex)
            {
                return Request.CreateErrorResponse(HttpStatusCode.BadRequest, $"{ex.Message}");
            }
        }

        #endregion

        #endregion

        #region Enums
        public enum TypeTotalClientes
        {
            TotalClientes = 01,
            TotalClientesActivosTiempoRetraso = 02,
            TotalClientesTerminadoPagado = 03,
            TotalClientesNoActivosTiempoRtraso = 04,
            TotalClientesConCredito = 05,
            TotalClientesConCreditosInactivos = 06,
        }
        #endregion
    }
}
