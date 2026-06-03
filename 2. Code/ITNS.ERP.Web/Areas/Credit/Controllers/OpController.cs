using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Services;
using System.Web;
using ITNS.ERP.Web.Helpers.Credit;
using System.IO;
using ITNSPDF;
using ITNS.ERP.Services.Credit.STP;
using System.Threading.Tasks;
using System.Data.Entity.Validation;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class OpController : BaseController
    {
        private readonly IEntityBaseRepository<CreDispositivo> _CreDispositivoRepository;
        private readonly IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository;
        private readonly IEntityBaseRepository<CreCancelacionFotoCel> _CreCancelacionFotoCelRepository;
        private readonly IEntityBaseRepository<CreCancelacionCredito> _CreCancelacionCreditoRepository;
        private readonly IEntityBaseRepository<CreBuroInternoCelular> _CreBuroCelularRepository;
        private readonly IEntityBaseRepository<CreBuroInternoPersona> _CreBuroPersonaRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;
        private readonly IEntityBaseRepository<CreComprobantes> _ComprobanteRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<CreParametros> _CreParametrosRepository;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CreReferencias> _ReferenciasRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _notificationServices;
        private readonly IEntityBaseRepository<NotificationTemplate> _NotificationTemplateRepository;
        private readonly ISTPService _STPService;



        public OpController(
            IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CreDispositivo> CreDispositivoRepository
            , IEntityBaseRepository<CreFoliosAutorizacion> CreFoliosAutorizacionRepository
            , IEntityBaseRepository<CreCancelacionFotoCel> CreCancelacionFotoCelRepository
            , IEntityBaseRepository<CreCancelacionCredito> CreCancelacionCreditoRepository
            , IEntityBaseRepository<CreBuroInternoCelular> CreBuroCelularRepository
            , IEntityBaseRepository<CreBuroInternoPersona> CreBuroPersonaRepository
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreProducto> CreProductoRepository
            , IEntityBaseRepository<CreParametros> CreParametrosRepository
            , IEntityBaseRepository<CreComprobantes> ComprobanteRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreReferencias> ReferenciasRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , INotificationServices notificationServices
            , IUnitOfWork unitOfWork
            , IComboBox ComboBoxExtensions
            , IEntityBaseRepository<NotificationTemplate> NotificationTemplateRepository
            , ISTPService STPService


        ) : base(unitOfWork)
        {
            _CreBuroCelularRepository = CreBuroCelularRepository;
            _CreBuroPersonaRepository = CreBuroPersonaRepository;
            _ParameterRepository = ParameterRepository;
            _CreParametrosRepository = CreParametrosRepository;
            _CreClienteRepository = CreClienteRepository;
            _CustomerRepository = CustomerRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CompanyRepository = CompanyRepository;
            _ReferenciasRepository = ReferenciasRepository;
            _ComprobanteRepository = ComprobanteRepository;
            _CreProductoRepository = CreProductoRepository;
            _CreCreditoRepository = CreCreditoRepository;
            _notificationServices = notificationServices;
            _NotificationTemplateRepository = NotificationTemplateRepository;
            _CreCancelacionCreditoRepository = CreCancelacionCreditoRepository;
            _CreCancelacionFotoCelRepository = CreCancelacionFotoCelRepository;
            _CreFoliosAutorizacionRepository = CreFoliosAutorizacionRepository;
            _CreDispositivoRepository = CreDispositivoRepository;
            _STPService = STPService;
        }

        [HttpPost]
        public ActionResult Penalty(string Id)
        {
            var result = new { Folio = 0 };
            if (!string.IsNullOrEmpty(Id))
            {
                int CreditoId = Convert.ToInt32(Id);
                try
                {

                    CreCancelacionCredito cancelacion = new CreCancelacionCredito
                    {
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        CreditoId_FK = CreditoId,
                        MotivoCancelacion = "Castigo a crédito",
                        INEBack = "",
                        INEFront = "",
                        IMEI = ""
                    };
                    _CreCancelacionCreditoRepository.Add(cancelacion);
                    _unitOfWork.Commit();

                    CreFoliosAutorizacion folio = new CreFoliosAutorizacion
                    {
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        SolicitanteId_FK = CurrentUserId,
                        SolicitudId_FK = cancelacion.Id,
                        EstatusAprobacion = EstatusFolioAutorizacion.Pendiente,
                        Tipo = TipoFolioAutorizacion.CastigoCredito
                    };
                    _CreFoliosAutorizacionRepository.Add(folio);

                    _unitOfWork.Commit();

                    result = new { Folio = folio.Id };
                }
                catch (Exception ex) { LogEx(ex); result = new { Folio = 0 }; }
            }

            return Json(result);

        }

        [Authorize(Roles = "Admin")]

        public ActionResult STP()
        {
            List<CreditoSinCLABE> creditos = new List<CreditoSinCLABE>();

            foreach (var credito in _CreCreditoRepository.All.Where(a => a.stpClabe == null))
                creditos.Add(new CreditoSinCLABE { 
                    Id = credito.Id,
                    CreatedDate = credito.Created_Date,
                    Created_User = credito.Created_User,
                    Usuario = credito.Vendedor.FullName,
                    Sucursal = credito.Warehouse.Code + " | " + credito.Warehouse.Name,
                    Estatus = credito.Estatus.ToString(),
                    Cliente = credito.Cliente.NombreCompleto
                });

            return View(creditos);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> STP(List<int> creditos)
        {
            try
            {
                if (creditos != null)
                {
                    foreach (var item in creditos)
                    {
                        var credito = _CreCreditoRepository.All.Where(a => a.Id == item).FirstOrDefault();
                        if (credito != null)
                        {
                            var response = await _STPService.GetCuentaClave(credito.Id, CurrentUserId, CurrentCompanyId);
                            if (response != null)
                            {
                                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                                {
                                    var CLABE = await response.Content.ReadAsStringAsync();
                                    CLABE = CLABE.Replace("\"", "");
                                    credito.stpClabe = CLABE;
                                    _CreCreditoRepository.Edit(credito);
                                    _unitOfWork.Commit();
                                }
                                else
                                {
                                    CreditPOSHelper.LogError("Clave STP no recibida. Crédito " + credito.Id, CurrentUserId, CurrentCompanyId, "Credit.Op.STP");
                                }
                            }
                        }
                    }
                }
            }
            catch (DbEntityValidationException ee)
            {
                CreditPOSHelper.LogError("Op.STP: " + ee.GetEntityValidationErrors(), CurrentUserId, CurrentCompanyId, "Credit.Op.STP");
            }
            catch (Exception ex) { ViewBag.Error = ex.Message + " | " + ex.InnerException?.ToString(); CreditPOSHelper.LogError(ex.Message + " | " + ex.InnerException?.ToString(), CurrentUserId, CurrentCompanyId, "Credit.Op.STP"); }


            return RedirectToAction("STP");
        }

        private void LogEx(Exception ex)
        {
            CreditPOSHelper.LogError(ex.Message, CurrentUserId, CurrentCompanyId);
        }

        public class CreditoSinCLABE
        {
            public int Id { get; set; }
            public DateTime CreatedDate { get; set; }
            public int Created_User { get; set; }
            public string Usuario { get; set; }
            public string Sucursal { get; set; }
            public string Estatus { get; set; }
            public string Cliente { get; set; }
        }

    }
}