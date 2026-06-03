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
using ITNS.ERP.Services.Credit.Info;
using Newtonsoft.Json;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class CancelController : BaseController
    {
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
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

        ICreditInfoService CreditInfo = new CreditInfoService();

        public CancelController(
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
            , IEntityBaseRepository<Warehouse> WarehouseRepository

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
            _WarehouseRepository = WarehouseRepository;
        }

        public ActionResult Index()
        {
            ViewBag.TipoFolio = (int)TipoFolioAutorizacion.CancelacionCredito;
            ViewBag.CurrentCompanyId = CurrentCompanyId;
            ViewBag.CurrentUserId = CurrentUserId;
            ViewBag.TipoFolio = (int)TipoFolioAutorizacion.CancelacionCredito;
            return View();
        }

        [HttpPost]
        public ActionResult CURP(CreClienteCreditosVM vm)
        {
            if (vm.CURP != null)
            {
                var cliente = _CreClienteRepository.GetSingle(a => a.CURP == vm.CURP);
                if (cliente != null)
                {
                    vm.Cliente = new CreClienteVM(cliente);
                    foreach (var credito in _CreCreditoRepository.FindBy(a => a.Cliente.CURP == vm.CURP).OrderByDescending(a => a.Created_Date))
                    {
                        int dias = 0;
                        if (credito.Producto.DiasDevolucion != null)
                        {
                            dias = (int)credito.Producto.DiasDevolucion;
                        }
                        var dtMax = credito.Created_Date.AddDays(dias);
                        DateTime FechaLimite = new DateTime(dtMax.Year, dtMax.Month, dtMax.Day, 23, 59, 59);
                        var FolioAutorizacion = CreditInfo.FolioAutorizacion(credito.Id);
                        if (FolioAutorizacion != null)
                        {
                            int folio = FolioAutorizacion.Id;
                        }
                        CreCreditoVM CreCreditoVM = new CreCreditoVM(credito);
                        CreCreditoVM.TextoStatus = CreditInfo.TextoEstatusCredito(credito.Id);
                        vm.Creditos.Add(CreCreditoVM);
                    }
                }
            }
            return View(vm);
        }

        public ActionResult CURPA(string Id, string Phone, string Credit)
        {

            if (string.IsNullOrWhiteSpace(Id) && string.IsNullOrWhiteSpace(Phone) && string.IsNullOrWhiteSpace(Credit))
            {
                return RedirectToAction("Index");
            }

            CreClienteCreditosVM vm = null ;

            try
            {
                ViewBag.FolioAutorizacion = new CreFoliosAutorizacionVM();

                CreCredito _credito = null;
                CreCliente cliente = null;

                if (!string.IsNullOrEmpty(Credit))
                {
                    int CreditId = Convert.ToInt32(Credit);
                    _credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditId && a.WarehouseId_FK == CurrentUserWarehouseId && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado));
                    if (_credito != null)
                    {
                        cliente = _CreClienteRepository.GetSingle(a=>a.Id == _credito.ClienteId_FK);
                    }
                }

                if (cliente == null)
                {
                    if (!string.IsNullOrEmpty(Id))
                    {
                        cliente = _CreClienteRepository.GetSingle(
                            a => a.CURP.Trim() == Id.Trim());
                    }

                    if (!string.IsNullOrEmpty(Phone))
                    {
                        cliente = _CreClienteRepository.GetSingle(
                           a => a.Telefono.Trim() == Phone.Trim());
                    }
                }


                if (cliente != null)
                {
                    vm = new CreClienteCreditosVM();
                    vm.CURP = cliente.CURP;
                    vm.Cliente = new CreClienteVM(cliente);

                    if (_credito != null)
                    {
                        CreCreditoVM CreCreditoVM = new CreCreditoVM(_credito);
                        var FolioAutorizacion = CreditInfo.FolioAutorizacion(_credito.Id);
                        if (FolioAutorizacion != null)
                        {
                            ViewBag.FolioAutorizacion = new CreFoliosAutorizacionVM(_CreFoliosAutorizacionRepository.GetSingle(a => a.Id == FolioAutorizacion.Id && a.Tipo == TipoFolioAutorizacion.CancelacionCredito));
                            CreCreditoVM.FolioAutorizacion = FolioAutorizacion.Id;
                            CreCreditoVM.FolioAutorizacionEstatus = FolioAutorizacion.EstatusAprobacion;

                            CreCreditoVM.FolioAutorizacion_Id = FolioAutorizacion.Id;
                            CreCreditoVM.FolioAutorizacion_Estatus = FolioAutorizacion.EstatusAprobacion;
                            CreCreditoVM.FolioAutorizacion_Tipo = FolioAutorizacion.Tipo;
                        }
                        CreCreditoVM.PuedeCancelarse = CreditInfo.PuedeCancelarse(_credito.Id);
                        CreCreditoVM.PuedeDevolverse = CreditInfo.PuedeDevolverse(_credito.Id);
                        CreCreditoVM.TextoStatus = CreditInfo.TextoEstatusCredito(_credito.Id);
                        vm.Creditos.Add(CreCreditoVM);

                    } else
                    {
                        foreach (var credito in _CreCreditoRepository.FindBy(a => a.Cliente.CURP == cliente.CURP && a.WarehouseId_FK == CurrentUserWarehouseId && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado)).OrderByDescending(a => a.Created_Date))
                        {
                            CreCreditoVM CreCreditoVM = new CreCreditoVM(credito);
                            var FolioAutorizacion = CreditInfo.FolioAutorizacion(credito.Id);
                            if (FolioAutorizacion != null)
                            {
                                ViewBag.FolioAutorizacion = new CreFoliosAutorizacionVM(_CreFoliosAutorizacionRepository.GetSingle(a => a.Id == FolioAutorizacion.Id && a.Tipo == TipoFolioAutorizacion.CancelacionCredito));
                                CreCreditoVM.FolioAutorizacion = FolioAutorizacion.Id;
                                CreCreditoVM.FolioAutorizacionEstatus = FolioAutorizacion.EstatusAprobacion;

                                CreCreditoVM.FolioAutorizacion_Id = FolioAutorizacion.Id;
                                CreCreditoVM.FolioAutorizacion_Estatus = FolioAutorizacion.EstatusAprobacion;
                                CreCreditoVM.FolioAutorizacion_Tipo = FolioAutorizacion.Tipo;
                            }
                            CreCreditoVM.PuedeCancelarse = CreditInfo.PuedeCancelarse(credito.Id);
                            CreCreditoVM.PuedeDevolverse = CreditInfo.PuedeDevolverse(credito.Id);
                            CreCreditoVM.TextoStatus = CreditInfo.TextoEstatusCredito(credito.Id);
                            vm.Creditos.Add(CreCreditoVM);
                        }

                    }

                }

            }
            catch { }

            return View(vm);
        }

        public ActionResult CURP(string Id, string Phone, string Credit)
        {

            if (string.IsNullOrWhiteSpace(Id) && string.IsNullOrWhiteSpace(Phone) && string.IsNullOrWhiteSpace(Credit))
            {
                return RedirectToAction("Index");
            }

            CreClienteCreditosVM vm = null;
            ViewBag.FolioAutorizacion = new CreFoliosAutorizacionVM();

            try
            {
                int wh = CurrentUserWarehouseId;

                vm = CreditPOSHelper.BusquedaCliente(Id, Phone, Credit, CurrentUserId, CurrentCompanyId);

                if (vm != null)
                {
                    //  Buscar crédito activo
                    var credito_activo = vm.Creditos.OrderByDescending(a => a.Created_Date).FirstOrDefault(a => a.Activo && a.EstatusCredito == EstatusCredito.ActivoEnTiempo || a.EstatusCredito == EstatusCredito.ActivoRetraso || a.EstatusCredito == EstatusCredito.PreAutorizado);
                    if (credito_activo != null)
                    {
                        int FolioAutorizacionId = Convert.ToInt32(credito_activo.FolioAutorizacion);
                        ViewBag.FolioAutorizacion = new CreFoliosAutorizacionVM(_CreFoliosAutorizacionRepository.FindBy(a => a.Id == FolioAutorizacionId && a.Tipo == TipoFolioAutorizacion.CancelacionCredito).OrderByDescending(a => a.Created_Date).FirstOrDefault());
                        vm.Creditos = new List<CreCreditoVM>();
                        vm.Creditos.Add(credito_activo);
                    }
                }
            }
            catch { vm = null; }

            return View(vm);
        }

        [HttpPost]
        public ActionResult Search(string Id, string Phone, string Credit)
        {

            object result = new { 
                Cliente = new { 
                    Id = 1, 
                    NombreCompleto = "Prueba", 
                    DireccionCompleta = "Esta es una prueba",
                    Creditos = new[]
                    {
                        new
                        {
                            Id = 650,
                            Created_Date = "2025-04-28 00:00:00",
                            TextoStatus = "Lorem ipsum dolor sit amet"
                        }
                    }
                } 
            };

            return Json(result);
        }




        #region Cliente

        public ActionResult CreditA(string Id) {
            if (string.IsNullOrWhiteSpace(Id)) {
                return RedirectToAction("Index");
            }
            int CreditoId = Convert.ToInt32(Id);
            var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado));
            if (credito == null) {
                return RedirectToAction("Index");
            }
            CreCreditoVM CreCreditoVM = new CreCreditoVM(credito);
            CreCreditoVM.TextoStatus = CreditInfo.TextoEstatusCredito(credito.Id);
            CreCreditoVM.FechaActivacion = CreditInfo.FechaActivacion(credito.Id);
            CreCreditoVM.TotalPagado = CreditInfo.TotalPagado(credito.Id);
            CreCreditoVM.SaldoPendiente = CreditInfo.SaldoPendiente(credito.Id);
            ViewBag.FolioAutorizacion = new CreFoliosAutorizacion();
            var FolioAutorizacion = CreditInfo.FolioAutorizacion(credito.Id);
            if (FolioAutorizacion != null)
            {
                CreCreditoVM.FolioAutorizacion = FolioAutorizacion.Id;
                ViewBag.FolioAutorizacion = FolioAutorizacion;
            }
            var producto = _CreProductoRepository.GetSingle(a => a.Id == credito.ProductoId_FK);
            ViewBag.Credito = CreCreditoVM;
            ViewBag.ProductoCredito = new CreProductoVM(producto);
            ViewBag.EstadoCuenta = CreditHelpers.EstadosCuenta(CreditoId, false, null, string.Empty);
            return View();
        }

        public ActionResult Credit(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return RedirectToAction("Index");
            }

            ViewBag.Error = string.Empty;

            Helpers.Credit.CreditKardexVM vm = null;

            int CreditoId = Convert.ToInt32(Id);

            if (CreditPOSHelper.ExisteFolioAutorizacionPendiente(CreditoId))
            {
                ViewBag.Error = "Este crédito ya tiene un folio de autorización en mesa de control.";
            } else
            {
                var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId && (a.Estatus == EstatusCredito.PreAutorizado || a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso));
                if (credito != null)
                {
                    //return RedirectToAction("Index");
                    vm = Helpers.Credit.CreditKardex.Info(CreditoId);
                    vm.EstadoCuenta = Helpers.Credit.CreditHelpers.EstadosCuenta(CreditoId, false, null, string.Empty);
                    CreEstatusCreditoVM CreEstatusCreditoVM = new CreEstatusCreditoVM();

                    ICreditInfoService CreditInfo = new CreditInfoService();

                    CreEstatusCreditoVM.Id = credito.Id;
                    CreEstatusCreditoVM.Credito_Estatus = credito.Estatus;
                    CreEstatusCreditoVM.FolioAutorizacion_Estatus = vm.FolioAutorizacion_Estatus;
                    CreEstatusCreditoVM.FolioAutorizacion_Id = vm.FolioAutorizacion_Id;
                    CreEstatusCreditoVM.FolioAutorizacion_Tipo = vm.FolioAutorizacion_Tipo;
                    CreEstatusCreditoVM.PuedeCancelarse = CreditInfo.PuedeCancelarse(credito.Id);
                    CreEstatusCreditoVM.PuedeDevolverse = CreditInfo.PuedeDevolverse(credito.Id);

                    ViewBag.CreEstatusCreditoVM = CreEstatusCreditoVM;
                }

            }




            return View(vm);
        }

        public ActionResult Detail(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return RedirectToAction("Index");
            }
            int CreditoId = Convert.ToInt32(Id);

            var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId);

            Helpers.Credit.CreditKardexVM vm = Helpers.Credit.CreditKardex.Info(CreditoId);
            if (vm == null)
            {
                return RedirectToAction("Index");
            }
            vm.Modulo = "Detail.Query";

            var folio = _CreFoliosAutorizacionRepository.FindBy(a => a.CancelacionCredito.CreditoId_FK == CreditoId).OrderByDescending(a => a.Created_Date).FirstOrDefault();
            if (folio != null)
            {
                vm.FolioAutorizacion_Id = folio.Id;
                vm.FolioAutorizacion_Fecha = folio.Created_Date;
                if (folio.Aprobo != null)
                {
                    vm.FolioAutorizacion_SolicitadoPor = folio.Aprobo.FullName;
                }
                vm.FolioAutorizacion_Estatus = folio.EstatusAprobacion;
                vm.FolioAutorizacion_Tipo = folio.Tipo;
            }

            vm.EstadoCuenta = Helpers.Credit.CreditHelpers.EstadosCuenta(CreditoId, false, null, string.Empty);

            return View(vm);
        }

        public ActionResult INE(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return RedirectToAction("Index");
            }
            int CreditoId = Convert.ToInt32(Id);
            var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado));
            if (credito == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.CURP = credito.Cliente.CURP;
            ViewBag.CreditoId = credito.Id.ToString();
            ViewBag.CreditoActivo = credito.FechaActivacionCredito != null;
            ViewBag.NombreCliente = credito.Cliente.NombreCompleto;
            return View();
        }

        [HttpPost]
        public ActionResult INE(string CreditoId, string CURP, string CreditoActivo, string NombreCliente, string IMEI, int TipoFolio)
        {
            if (string.IsNullOrWhiteSpace(CreditoId))
            {
                return RedirectToAction("Index");
            }

            ViewBag.CURP = CURP;
            ViewBag.CreditoId = CreditoId.ToString();
            ViewBag.CreditoActivo = CreditoActivo != null;
            ViewBag.NombreCliente = NombreCliente;
            ViewBag.IMEI = IMEI;
            ViewBag.TipoFolio = TipoFolio;
            ViewBag.BasePath = Server.MapPath("/");
            ViewBag.CurrentCompanyId = CurrentCompanyId;
            ViewBag.CurrentUserId = CurrentUserId;
            return View();
        }

        public ActionResult IMEI(FormCollection form)
        {
            string Id = string.Empty;

            if (form["CreditoId"] != null) {
                Id = form["CreditoId"].ToString().Trim();
            }

            if (string.IsNullOrWhiteSpace(Id))
            {
                return RedirectToAction("Index");
            }
            int CreditoId = Convert.ToInt32(Id);
            var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId && (a.Estatus == EstatusCredito.ActivoEnTiempo || a.Estatus == EstatusCredito.ActivoRetraso || a.Estatus == EstatusCredito.PreAutorizado));
            if (credito == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag.CURP = credito.Cliente.CURP;
            ViewBag.CreditoId = credito.Id.ToString();

            ViewBag.CreditoActivo = credito.FechaActivacionCredito != null;
            ViewBag.NombreCliente = credito.Cliente.NombreCompleto;


            ViewBag.ine_frontBase64 = form["ine_frontBase64"].ToString().Trim();
            ViewBag.ine_backBase64 = form["ine_backBase64"].ToString().Trim();
            ViewBag.selfieBase64 = form["selfieBase64"].ToString().Trim();
            ViewBag.motivo_cancelacion = form["motivo_cancelacion"].ToString().Trim();
            ViewBag.BasePath = Server.MapPath("/");

            int TipoFolio = 0;
            if (form["TipoFolio"] != null)
            {
                TipoFolio = Convert.ToInt32(form["TipoFolio"].ToString().Trim());
            }

            ViewBag.TipoFolio = TipoFolio;


            //ViewBag.ExitConfirm = "¿Salir del proceso de cancelación?";
            //ViewBag.ExitUrl = "/Credit/Cancel";
            //ViewBag.ExitText = "Cancelar Crédito";
            //ViewBag.Controller = "Cancel";



            return View();
        }

        public FileContentResult TicketPDF(string Id)
        {
            CreTicketCancelacionCreditoVM vm = new CreTicketCancelacionCreditoVM();
            try
            {
                if (!string.IsNullOrEmpty(Id))
                {
                    int CreditoId = Convert.ToInt32(Id);
                    var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId);
                    var rel = credito.CreSA_POS_Credito.Where(a => a.CreditoId == CreditoId).FirstOrDefault();
                    var folio = _CreFoliosAutorizacionRepository.FindBy(a => a.CancelacionCredito.CreditoId_FK == CreditoId && a.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado).FirstOrDefault();
                    var _Company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                    var PlantillaCancelacion = CreditParams.ParamValueString("CancelacionCredito", "CancelacionCreditoEquipo");

                    if (credito!=null)
                    {
                        vm.CreditoId = credito.Id;
                        vm.NombreCliente = credito.Cliente.NombreCompleto;
                        vm.EstatusCredito = credito.Estatus.ToString();
                        vm.MontoCredito = credito.TotalCredito;
                        vm.SaldoPendiente = (credito.TotalCapital - credito.CapitalPagado) + (credito.TotalIntereses - credito.InteresPagado);
                        vm.TotalPagado = credito.CapitalPagado + credito.InteresPagado;

                        var wh = credito.Warehouse;

                        vm.BranchOffice = wh.Name;
                        vm.BranchOfficeClasificationCode = wh.BranchClassification.Code;
                        vm.BranchOfficeCode = wh.Code;
                        vm.BranchOfficeAddres = wh.FullAddres;
                        vm.BranchOfficeCity = wh.City.Name;
                        vm.BranchOfficePhone = wh.PhoneNumber;


                    }

                    if (_Company != null)
                    {
                        vm.RFC = _Company.RFC;
                        vm.CompanyAddres = _Company.FullAddres;
                        vm.CompanyCity = _Company.City.Name;
                        vm.CompanyColony = _Company.Colony;
                    }

                    if (rel != null)
                    {
                        vm.BranchOffice = rel.SA_POS.Warehouse.Name;
                        vm.BranchOfficeClasificationCode = rel.SA_POS.Warehouse.BranchClassification.Code;
                        vm.BranchOfficeCode = rel.SA_POS.Warehouse.Code;
                        vm.BranchOfficeAddres = rel.SA_POS.Warehouse.FullAddres;
                        vm.BranchOfficeCity = rel.SA_POS.Warehouse.City.Name;
                        vm.BranchOfficePhone = rel.SA_POS.Warehouse.PhoneNumber;

                        var equipo = rel.SA_POS.SA_POSItems.FirstOrDefault(a => a.SA_POSId_FK == rel.SA_POSId);

                        if (equipo != null)
                        {
                            vm.DatosEquipoCancelado = equipo.Article.GetFullName_POS;
                        }

                    }

                    if (folio != null)
                    {
                        var FechaCancelacion = folio.FechaAprobacion.Value;
                        var NombreOperador = folio.Solicitante.FullName;
                        vm.Folio = folio.Id.ToString();
                        vm.FechaCancelacion = folio.FechaAprobacion.Value.ToString("dd/MM/yyyy");
                        vm.NombreOperador = folio.Solicitante.FullName;
                    }

                    vm.HtmlContent = PlantillaCancelacion.ReplacePlaceholders(vm);

                }

            }
            catch { }
            PDFResult Builder;
            Builder = new PDFResult(this, "TicketPDF", vm, true, 550, 120, 0, 0, 3, 3);
            vm.PDFResult = Builder;
            return vm.PDFResult.GetTicket();
        }

        [HttpPost]
        public ActionResult SimpleApprovalRequest(FormCollection form)
        {

            var result = new { folio = 0, fecha = string.Empty };

            try
            {
                var CreditoId = Convert.ToInt32(form["CreditoId"].ToString());
                string Folder = CreditFolderPaths.CreditCancelFolder(CurrentCompanyId, CreditoId);


                CreCancelacionCredito cancelacion = new CreCancelacionCredito
                {
                    Created_Date = DateTime.Now,
                    Created_User = CurrentUserId,
                    CreditoId_FK = Convert.ToInt32(form["CreditoId"].ToString()),
                    IMEI = form["IMEI"].ToString(),
                    MotivoCancelacion = form["motivo_cancelacion"].ToString()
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
                    Tipo = TipoFolioAutorizacion.CancelacionCredito
                };
                _CreFoliosAutorizacionRepository.Add(folio);

                _unitOfWork.Commit();

                result = new { folio = folio.Id, fecha = folio.Created_Date.ToString("dd/MM/yyy HH:mm:ss") };

            }
            catch (Exception ex)
            {
                result = new { folio = 0, fecha = string.Empty };
            }


            return Json(result);
        }

        [HttpPost]
        public ActionResult ApprovalRequestA(FormCollection form, HttpPostedFileBase[] FotoCelular, HttpPostedFileBase INEFront, HttpPostedFileBase INEBack, HttpPostedFileBase selfie) {

            var result = new { folio = 0, dispositivo = 0, fecha = string.Empty };

            try
            {
                var IMEI = form["IMEI"].ToString();
                var CreditoId = Convert.ToInt32(form["CreditoId"].ToString());


                if (CreditInfo.IMEIValido(IMEI, CreditoId))
                {

                    result = new { folio = 0, dispositivo = 1, fecha = string.Empty };

                    string Folder = CreditFolderPaths.CreditCancelFolder(CurrentCompanyId, CreditoId);
                    string FolderINE = Folder + "/INE";
                    string FolderImagenesCelular = Folder + "/ImagenesCelular";

                    if (INEFront != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        string FilePath = FolderINE + "/" + INEFront.FileName;
                        string fullPath = Server.MapPath(FilePath);
                        INEFront.SaveAs(fullPath);
                    }

                    if (INEBack != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        string FilePath = FolderINE + "/" + INEBack.FileName;
                        string fullPath = Server.MapPath(FilePath);
                        INEBack.SaveAs(fullPath);
                    }

                    if (selfie != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        string FilePath = FolderINE + "/" + selfie.FileName;
                        string fullPath = Server.MapPath(FilePath);
                        selfie.SaveAs(fullPath);
                    }

                    CreCancelacionCredito cancelacion = new CreCancelacionCredito
                    {
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        CreditoId_FK = Convert.ToInt32(form["CreditoId"].ToString()),
                        IMEI = form["IMEI"].ToString(),
                        INEBack = INEBack.FileName,
                        INEFront = INEFront.FileName,
                        Selfie = selfie.FileName,
                        MotivoCancelacion = form["motivo_cancelacion"].ToString()
                    };
                    _CreCancelacionCreditoRepository.Add(cancelacion);
                    _unitOfWork.Commit();

                    foreach (var archivo in FotoCelular)
                    {
                        if (archivo != null)
                        {

                            Directory.CreateDirectory(Server.MapPath(FolderImagenesCelular));
                            string FilePath = FolderImagenesCelular + "/" + archivo.FileName;
                            string fullPath = Server.MapPath(FilePath);
                            archivo.SaveAs(fullPath);

                            CreCancelacionFotoCel foto = new CreCancelacionFotoCel
                            {
                                CancelacionCreditoId_FK = cancelacion.Id,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                Foto = archivo.FileName,
                            };
                            _CreCancelacionFotoCelRepository.Add(foto);
                        }
                    }



                    CreFoliosAutorizacion folio = new CreFoliosAutorizacion
                    {
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        SolicitanteId_FK = CurrentUserId,
                        SolicitudId_FK = cancelacion.Id,
                        EstatusAprobacion = EstatusFolioAutorizacion.Pendiente,
                        Tipo = TipoFolioAutorizacion.CancelacionCredito
                    };
                    _CreFoliosAutorizacionRepository.Add(folio);

                    _unitOfWork.Commit();

                    result = new { folio = folio.Id, dispositivo = 1, fecha = folio.Created_Date.ToString("dd/MM/yyy HH:mm:ss") };

                }


            }
            catch 
            {
                result = new { folio = 0, dispositivo = 0, fecha = string.Empty };
            }


            return Json(result);
        }

        [HttpPost]
        public ActionResult ApprovalRequest(FormCollection form, HttpPostedFileBase[] FotoCelular, HttpPostedFileBase INEFront, HttpPostedFileBase INEBack, HttpPostedFileBase selfie)
        {
            ViewBag.Error = string.Empty;
            ViewBag.Mensaje = string.Empty;
            ViewBag.FolioAutorizacionId = null;
            CreFoliosAutorizacion folio = null;
            try
            {
                //  http://localhost:59785/Credit/Cancel/CreditA/66
                //  IMEI puede ser nulo. Es el caso de créditos que no se han activado (sin registro relacionado en POS)
                var IMEI = form["IMEI"] == null? string.Empty : form["IMEI"].ToString();
                var CreditoId = form["CreditoId"] == null ? 0 : Convert.ToInt32(form["CreditoId"].ToString());
                var MotivoCancelacion = form["motivo_cancelacion"] == null ? string.Empty : form["motivo_cancelacion"].ToString().PadRight(499).Substring(0, 499).TrimEnd();

                CreCancelacionCredito cancelacion = null;

                if (CreditPOSHelper.ExisteFolioAutorizacionPendiente(CreditoId))
                {
                    ViewBag.Error = "Este crédito ya tiene un folio de autorización en mesa de control.";
                } else
                {
                    string Folder = CreditFolderPaths.CreditCancelFolder(CurrentCompanyId, CreditoId);
                    string FolderINE = Folder + "/INE";
                    string FolderImagenesCelular = Folder + "/ImagenesCelular";

                    string INEFrontFileName = string.Empty;
                    string INEBackFileName = string.Empty;
                    string selfieFileName = string.Empty;

                    //if (INEFront != null)
                    //{
                    //    INEFrontFileName = INEFront.FileName;
                    //    Directory.CreateDirectory(Server.MapPath(FolderINE));
                    //    string FilePath = FolderINE + "/" + INEFront.FileName;
                    //    string fullPath = Server.MapPath(FilePath);
                    //    INEFront.SaveAs(fullPath);
                    //}

                    //if (INEBack != null)
                    //{
                    //    INEBackFileName = INEBack.FileName;
                    //    Directory.CreateDirectory(Server.MapPath(FolderINE));
                    //    string FilePath = FolderINE + "/" + INEBack.FileName;
                    //    string fullPath = Server.MapPath(FilePath);
                    //    INEBack.SaveAs(fullPath);
                    //}

                    //if (selfie != null)
                    //{
                    //    selfieFileName = selfie.FileName;
                    //    Directory.CreateDirectory(Server.MapPath(FolderINE));
                    //    string FilePath = FolderINE + "/" + selfie.FileName;
                    //    string fullPath = Server.MapPath(FilePath);
                    //    selfie.SaveAs(fullPath);
                    //}


                    if (form["ine_frontBase64"] != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        INEFrontFileName = GuardarImagenBase64(form["ine_frontBase64"].ToString(), FolderINE);
                    }

                    if (form["ine_backBase64"] != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        INEBackFileName = GuardarImagenBase64(form["ine_backBase64"].ToString(), FolderINE);
                    }

                    if (form["selfieBase64"] != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        selfieFileName = GuardarImagenBase64(form["selfieBase64"].ToString(), FolderINE);
                    }

                    cancelacion = new CreCancelacionCredito
                    {
                        IMEI = IMEI,
                        CreditoId_FK = CreditoId,
                        Selfie = selfieFileName,
                        INEBack = INEBackFileName,
                        Created_Date = DateTime.Now,
                        INEFront = INEFrontFileName,
                        Created_User = CurrentUserId,
                        MotivoCancelacion = MotivoCancelacion
                    };

                    _CreCancelacionCreditoRepository.Add(cancelacion);
                    _unitOfWork.Commit();

                    if (!string.IsNullOrEmpty(IMEI))
                    {
                        if (CreditInfo.IMEIValido(IMEI, CreditoId))
                        {
                            if (FotoCelular != null)
                            {
                                foreach (var archivo in FotoCelular)
                                {
                                    if (archivo != null)
                                    {

                                        Directory.CreateDirectory(Server.MapPath(FolderImagenesCelular));
                                        string FilePath = FolderImagenesCelular + "/" + archivo.FileName;
                                        string fullPath = Server.MapPath(FilePath);
                                        archivo.SaveAs(fullPath);

                                        CreCancelacionFotoCel foto = new CreCancelacionFotoCel
                                        {
                                            CancelacionCreditoId_FK = cancelacion.Id,
                                            Created_Date = DateTime.Now,
                                            Created_User = CurrentUserId,
                                            Foto = archivo.FileName,
                                        };
                                        _CreCancelacionFotoCelRepository.Add(foto);
                                    }
                                }
                            }
                        }
                    }

                    folio = new CreFoliosAutorizacion
                    {
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        SolicitanteId_FK = CurrentUserId,
                        SolicitudId_FK = cancelacion.Id,
                        EstatusAprobacion = EstatusFolioAutorizacion.Pendiente,
                        Tipo = TipoFolioAutorizacion.CancelacionCredito
                    };

                    _CreFoliosAutorizacionRepository.Add(folio);
                    _unitOfWork.Commit();

                    ViewBag.Mensaje = "Se generó el folio " + folio.Id + " para revisión en mesa de control.";

                }



            }
            catch(Exception ex) { ViewBag.Error = "Se presentó un error inesperado."; CreditPOSHelper.LogError(ex.Message, CurrentUserId, CurrentCompanyId);  }

            if (folio != null)
            {
                ViewBag.FolioAutorizacionId = folio.Id.ToString();
            }


            return View();

        }


        [HttpPost]
        public ActionResult SwapDeviceRequest(FormCollection form, HttpPostedFileBase[] FotoCelularSwap, HttpPostedFileBase SwapINEFront, HttpPostedFileBase SwapINEBack)
        {

            var result = new { folio = 0, fecha = string.Empty };

            try
            {
                var IMEI = form["SwapDeviceIMEI"].ToString();
                var CreditoId = Convert.ToInt32(form["CreditoId"].ToString());

                var dispositivo = _CreDispositivoRepository.GetSingle(a => a.IMEI1 == IMEI && a.CreditoId_FK == CreditoId);
                if (dispositivo!=null)
                {

                    string Folder = CreditFolderPaths.CreditCancelFolder(CurrentCompanyId, CreditoId);
                    string FolderINE = Folder + "/INE";
                    string FolderImagenesCelular = Folder + "/ImagenesCelular";

                    if (SwapINEFront != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        string FilePath = FolderINE + "/" + SwapINEFront.FileName;
                        string fullPath = Server.MapPath(FilePath);
                        SwapINEFront.SaveAs(fullPath);
                    }

                    if (SwapINEBack != null)
                    {
                        Directory.CreateDirectory(Server.MapPath(FolderINE));
                        string FilePath = FolderINE + "/" + SwapINEBack.FileName;
                        string fullPath = Server.MapPath(FilePath);
                        SwapINEBack.SaveAs(fullPath);
                    }


                    CreCancelacionCredito cancelacion = new CreCancelacionCredito
                    {
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        CreditoId_FK = CreditoId,
                        IMEI = IMEI,
                        INEBack = SwapINEBack.FileName,
                        INEFront = SwapINEFront.FileName,
                        MotivoCancelacion = "SWAP"
                    };
                    _CreCancelacionCreditoRepository.Add(cancelacion);
                    _unitOfWork.Commit();

                    foreach (var archivo in FotoCelularSwap)
                    {
                        if (archivo != null)
                        {

                            Directory.CreateDirectory(Server.MapPath(FolderImagenesCelular));
                            string FilePath = FolderImagenesCelular + "/" + archivo.FileName;
                            string fullPath = Server.MapPath(FilePath);
                            archivo.SaveAs(fullPath);

                            CreCancelacionFotoCel foto = new CreCancelacionFotoCel
                            {
                                CancelacionCreditoId_FK = cancelacion.Id,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                                Foto = archivo.FileName,
                            };
                            _CreCancelacionFotoCelRepository.Add(foto);
                        }
                    }

                    CreFoliosAutorizacion folio = new CreFoliosAutorizacion
                    {
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                        SolicitanteId_FK = CurrentUserId,
                        SolicitudId_FK = cancelacion.Id,
                        EstatusAprobacion = EstatusFolioAutorizacion.Pendiente,
                        Tipo = TipoFolioAutorizacion.Swap
                    };
                    _CreFoliosAutorizacionRepository.Add(folio);

                    _unitOfWork.Commit();

                    result = new { folio = folio.Id, fecha = folio.Created_Date.ToString("dd/MM/yyy HH:mm:ss") };
                }


            }
            catch (Exception ex)
            {
                result = new { folio = 0, fecha = string.Empty };
            }


            return Json(result);
        }

        public ActionResult CheckRequest(int FolioAutorizacion) {
            var result = new { fecha = string.Empty, estatus = string.Empty, comentarios = string.Empty, aprobador = string.Empty };
            var folio = _CreFoliosAutorizacionRepository.GetSingle(a => a.Id == FolioAutorizacion);
            if (folio != null) {
                if (folio.FechaAprobacion != null) {
                    result = new { 
                        fecha = Convert.ToDateTime(folio.FechaAprobacion).ToString("dd/MM/yyyy"), 
                        estatus = folio.EstatusAprobacion.ToString() ,
                        comentarios = folio.CancelacionCredito.ComentariosAprobador,
                        aprobador = folio.Aprobo.FullName
                    };
                }
            }
            return Json(result);
        }

        public ActionResult Steps(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return RedirectToAction("Index");
            }
            int CreditoId = Convert.ToInt32(Id);
            var credito = _CreCreditoRepository.GetSingle(a => a.Id == CreditoId);
            if (credito == null)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpPost]
        public ActionResult IMEICredito(FormCollection form)
        {
            var result = new { dispositivo = 0 };
            try
            {
                var IMEI = form["IMEI"].ToString();
                var CreditoId = Convert.ToInt32(form["CreditoId"].ToString());
                if (CreditInfo.IMEIValido(IMEI, CreditoId))
                {
                    result = new { dispositivo = 1 };
                }
            }
            catch
            {
                result = new { dispositivo = 0 };
            }
            return Json(result);
        }

        #endregion

        #region Celulares

        public ActionResult Devices()
        {
            List<CreBuroInternoCelularVM> data = new List<CreBuroInternoCelularVM>();
            foreach (var item in _CreBuroCelularRepository.GetAll().OrderByDescending(a=>a.Created_Date))
            {
                data.Add(new CreBuroInternoCelularVM(item));
            }
            ViewBag.EstatusEnBuro = 0;
            return View(data);
        }

        [HttpPost]
        public ActionResult Devices(int estatus_en_buro = 0)
        {
            if (estatus_en_buro == 0)
            {
                return RedirectToAction("Devices");
            }

            var Tipo = (TipoEstatusBuroCelular)Enum.ToObject(typeof(TipoEstatusBuroCelular), estatus_en_buro);

            List<CreBuroInternoCelularVM> data = new List<CreBuroInternoCelularVM>();
            foreach (var item in _CreBuroCelularRepository.FindBy(a => a.EstatusBuro == Tipo).OrderByDescending(a=>a.Created_Date))
            {
                data.Add(new CreBuroInternoCelularVM(item));

            }
            ViewBag.EstatusEnBuro = estatus_en_buro;
            return View(data);
        }

        public ActionResult AddDevice()
        {
            return View();
        }
    
        [HttpPost]
        public ActionResult AddDevice(FormCollection form)
        {
            CreBuroInternoCelular celular = new CreBuroInternoCelular();
            try
            {

                //int TipoCelular = Convert.ToInt32(form["TipoCelular"].ToString());

                DateTime dt = DateTime.Now;
                var NumCelular = form["Numero"].ToString();

                var cliente = _CreClienteRepository.GetSingle(a => a.Telefono == NumCelular);

                celular.NumCelular = form["Numero"].ToString();
                celular.ComentarioIngreso = form["ComentarioIngreso"].ToString();
                celular.EstatusBuro = TipoEstatusBuroCelular.EnBuro;
                celular.TipoBloqueo = TipoBloqueoCelular.Administrativo;
                celular.IMEI1 = form["IMEI1"].ToString();
                celular.IMEI2 = form["IMEI2"].ToString();
                celular.Marca = form["Marca"].ToString();
                celular.Modelo = form["Modelo"].ToString();
                celular.Tipo = form["TipoCelular"].ToString();
                celular.ClienteId_FK = cliente.Id;
                celular.Cliente = cliente;
                celular.Ingreso = dt;
                celular.UserIngreso  = CurrentUserId;
                celular.Created_Date = dt;
                celular.Created_User = CurrentUserId;
                
                _CreBuroCelularRepository.Add(celular);
                _unitOfWork.Commit();
            }
            catch(Exception ex) { }

            return RedirectToAction("Devices");
        }

        [HttpPost]
        public ActionResult LiberarCelular(string Id, string Comentario)
        {
            var result = new { Estatus = TipoEstatusBuroCelular.EnBuro.ToString(), FechaSalida = string.Empty };
            int intId = Convert.ToInt32(Id);
            var cliente = _CreBuroCelularRepository.GetSingle(a => a.Id == intId);
            if (cliente != null)
            {
                DateTime dt = DateTime.Now;
                cliente.EstatusBuro = TipoEstatusBuroCelular.Liberado;
                cliente.Liberacion = dt;
                cliente.UserLiberacion = CurrentUserId;
                cliente.ComentarioLiberacion = string.IsNullOrWhiteSpace(Comentario) ? " " : Comentario;
                _CreBuroCelularRepository.Edit(cliente);
                _unitOfWork.Commit();
                result = new { Estatus = TipoEstatusBuroCelular.Liberado.ToString(), FechaSalida = dt.ToString("dd/MM/yyyy") };
            }
            return Json(result);
        }

        [HttpPost]
        public ActionResult BuscarCelulares(string tipo, string valor)
        {
            List<CreClienteVM> vm = new List<CreClienteVM>();
            foreach (var cliente in _CreClienteRepository.FindBy(a => a.Telefono == valor))
            {
                vm.Add(new CreClienteVM(cliente));
            }
            return Json(vm);
        }


        [HttpPost]
        public ActionResult AgregarCelular(string ClienteId, string Comentario, bool Bloqueo)
        {
            DateTime dt = DateTime.Now;
            var result = new { Estatus = false };
            int intId = Convert.ToInt32(ClienteId);
            var cliente = _CreBuroPersonaRepository.GetSingle(a => a.ClienteId_FK == intId);

            if (cliente != null)
            {
                cliente.ComentarioIngreso = string.IsNullOrWhiteSpace(Comentario) ? " " : Comentario;
                cliente.TipoBloqueo = TipoBloqueoPersona.Automatico;
                if (Bloqueo)
                {
                    cliente.TipoBloqueo = TipoBloqueoPersona.Administrativo;
                }
                cliente.Ingreso = dt;
                cliente.UserIngreso = CurrentUserId;
                cliente.Modified_User = CurrentUserId;
                cliente.Modified_Date = dt;
                cliente.EstatusBuro = TipoEstatusBuroPersona.EnBuro;
                cliente.Liberacion = null;
                cliente.ComentarioLiberacion = " ";
                cliente.UserLiberacion = null;
                _CreBuroPersonaRepository.Edit(cliente);
                _unitOfWork.Commit();
                result = new { Estatus = true };
            }
            else
            {
                cliente = new CreBuroInternoPersona();
                cliente.ComentarioIngreso = string.IsNullOrEmpty(Comentario) ? " " : Comentario;
                cliente.TipoBloqueo = TipoBloqueoPersona.Automatico;
                if (Bloqueo)
                {
                    cliente.TipoBloqueo = TipoBloqueoPersona.Administrativo;
                }
                cliente.ClienteId_FK = intId;
                cliente.Ingreso = dt;
                cliente.UserIngreso = CurrentUserId;
                cliente.Created_User = CurrentUserId;
                cliente.Created_Date = dt;
                cliente.EstatusBuro = TipoEstatusBuroPersona.EnBuro;
                _CreBuroPersonaRepository.Add(cliente);
                _unitOfWork.Commit();
                result = new { Estatus = true };
            }
            return Json(result);
        }

        #endregion

        private string GuardarImagenBase64(string ImageSrc, string Folder)
        {
            string NombreArchivo = string.Empty;
            try
            {
                var img = Helpers.Utilities.Base64ToImage(ImageSrc);
                NombreArchivo = Guid.NewGuid().ToString() + ".jpg";
                string FilePath = Folder + "/" + NombreArchivo;
                string fullPath = Server.MapPath(FilePath);
                img.Save(fullPath);
            }
            catch { }
            return NombreArchivo;

        }

    }
}