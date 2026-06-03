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
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services.Credit.Info;
using ITNS.ERP.Services.Credit.Services;
using Newtonsoft.Json;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{

    public class AuthController : BaseController
    {
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<SA_POS> _SA_POSRepository;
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
        private readonly Sqids.SqidsEncoder _sqids;
        private readonly IMultiCandadoService _MultiCandadoService;
        private readonly IEntityBaseRepository<CreArticulo> _CreArticuloRepository;
        private readonly IEntityBaseRepository<CreMarca> _CreMarcaRepository;
        private readonly IEntityBaseRepository<CreCandado> _CreCandadoRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly ICreditInvoiceService _CreditInvoiceService;
        private readonly ICreditInfoService _CreditInfoService;






        public AuthController(
            IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<SA_POS> SA_POSRepository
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
            , Sqids.SqidsEncoder sqids
            , IMultiCandadoService MultiCandadoService
            , IEntityBaseRepository<CreArticulo> CreArticuloRepository
            , IEntityBaseRepository<CreMarca> CreMarcaRepository
            , IEntityBaseRepository<CreCandado> CreCandadoRepository
            , IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository
            , IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository
            , ICreditInvoiceService CreditInvoiceService
            , ICreditInfoService CreditInfoService

        ) : base(unitOfWork)
        {
            _CreDispositivoRepository = CreDispositivoRepository;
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
            _SA_POSRepository = SA_POSRepository;
            _WarehouseRepository = WarehouseRepository;
            _sqids = sqids;
            _MultiCandadoService = MultiCandadoService;
            _CreArticuloRepository = CreArticuloRepository;
            _CreMarcaRepository = CreMarcaRepository;
            _CreCandadoRepository = CreCandadoRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _CreditInvoiceService = CreditInvoiceService;
            _CreditInfoService = CreditInfoService;
        }

        public ActionResult Index()
        {
            List<CreFoliosAutorizacionVM> vm = Consulta(null, null, null);
            return View(vm);
        }

        [HttpPost]
        public ActionResult Index(int? StatusId, int? AuthType, int? SucursalId)
        {
            List<CreFoliosAutorizacionVM> vm = Consulta(StatusId, AuthType, SucursalId);
            return View(vm);
        }

        public ActionResult KardexA(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return RedirectToAction("Index");
            }
            int intId = Convert.ToInt32(Id);
            var folio = _CreFoliosAutorizacionRepository.GetSingle(a => a.Id == intId);
            if (folio == null)
            {
                return RedirectToAction("Index");
            }
            CreditKardexVM vm = CreditKardex.Info(folio.CancelacionCredito.CreditoId_FK);
            if (vm == null)
            {
                return RedirectToAction("Index");
            }
            CreCancelacionCreditoVM creCancelacionCreditoVM = null;
            var creCancelacionCredito = _CreCancelacionCreditoRepository.FindBy(a => a.CreditoId_FK == folio.CancelacionCredito.CreditoId_FK).OrderByDescending(a => a.Created_Date).FirstOrDefault();
            if (creCancelacionCredito != null)
            {
                creCancelacionCreditoVM = new CreCancelacionCreditoVM(creCancelacionCredito);
            }
            ViewBag.Action = "Edit";
            vm.EstadoCuenta = CreditHelpers.EstadosCuenta(folio.CancelacionCredito.CreditoId_FK, false, null, string.Empty);
            ViewBag.ImagenesCelular = FolderImagenes(folio.CancelacionCredito.CreditoId_FK, folio.Tipo) + "/ImagenesCelular";
            ViewBag.ImagenesINE = FolderImagenes(folio.CancelacionCredito.CreditoId_FK, folio.Tipo) + "/INE";
            ViewBag.FolioAutorizacion = new CreFoliosAutorizacionVM(folio);
            ViewBag.CancelacionCredito = creCancelacionCreditoVM;
            return View(vm);
        }

        public ActionResult Kardex(string Id)
        {
            var folio = _FolioAutorizacion(Id);
            if (folio == null)
            {
                return RedirectToAction("Index");
            }
            CreditKardexVM vm = CreditKardex.Info(folio.CancelacionCredito.CreditoId_FK);
            if (vm == null)
            {
                return RedirectToAction("Index");
            }
            CreCancelacionCreditoVM creCancelacionCreditoVM = _CancelacionCredito(folio.CancelacionCredito.CreditoId_FK);
            if (creCancelacionCreditoVM == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag.Action = "Edit";
            vm.EstadoCuenta = CreditHelpers.EstadosCuenta(folio.CancelacionCredito.CreditoId_FK, false, null, string.Empty);
            ViewBag.DatosEquipo = DatosEquipo(folio.CancelacionCredito);
            ViewBag.ImagenesCelular = FolderImagenes(folio.CancelacionCredito.CreditoId_FK, folio.Tipo) + "/ImagenesCelular";
            ViewBag.ImagenesINE = FolderImagenes(folio.CancelacionCredito.CreditoId_FK, folio.Tipo) + "/INE";
            ViewBag.FolioAutorizacion = new CreFoliosAutorizacionVM(folio);
            ViewBag.CancelacionCredito = creCancelacionCreditoVM;
            return View(vm);
        }

        public ActionResult DetailA(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return RedirectToAction("Index");
            }
            int intId = Convert.ToInt32(Id);
            var folio = _CreFoliosAutorizacionRepository.GetSingle(a => a.Id == intId);
            if (folio == null)
            {
                return RedirectToAction("Index");
            }
            CreditKardexVM vm = CreditKardex.Info(folio.CancelacionCredito.CreditoId_FK);
            if (vm == null)
            {
                return RedirectToAction("Index");
            }
            CreCancelacionCreditoVM creCancelacionCreditoVM = null;
            var creCancelacionCredito = _CreCancelacionCreditoRepository.FindBy(a => a.CreditoId_FK == folio.CancelacionCredito.CreditoId_FK).OrderByDescending(a => a.Created_Date).FirstOrDefault();
            if (creCancelacionCredito != null)
            {
                creCancelacionCreditoVM = new CreCancelacionCreditoVM(creCancelacionCredito);
            }
            ViewBag.Action = "Detail";
            vm.EstadoCuenta = CreditHelpers.EstadosCuenta(folio.CancelacionCredito.CreditoId_FK, false, null, string.Empty);
            ViewBag.ImagenesCelular = FolderImagenes(folio.CancelacionCredito.CreditoId_FK, folio.Tipo) + "/ImagenesCelular";
            ViewBag.ImagenesINE = FolderImagenes(folio.CancelacionCredito.CreditoId_FK, folio.Tipo) + "/INE";
            ViewBag.FolioAutorizacion = new CreFoliosAutorizacionVM(folio);
            ViewBag.CancelacionCredito = creCancelacionCreditoVM;
            return View("Kardex", vm);
        }

        public ActionResult Detail(string Id)
        {
            var folio = _FolioAutorizacion(Id);
            if (folio == null)
            {
                return RedirectToAction("Index");
            }
            CreditKardexVM vm = CreditKardex.Info(folio.CancelacionCredito.CreditoId_FK);
            if (vm == null)
            {
                return RedirectToAction("Index");
            }
            CreCancelacionCreditoVM creCancelacionCreditoVM = _CancelacionCredito(folio.CancelacionCredito.CreditoId_FK);
            if (creCancelacionCreditoVM == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag.Action = "Detail";
            vm.EstadoCuenta = CreditHelpers.EstadosCuenta(folio.CancelacionCredito.CreditoId_FK, false, null, string.Empty);
            ViewBag.DatosEquipo = DatosEquipo(folio.CancelacionCredito);
            ViewBag.ImagenesCelular = FolderImagenes(folio.CancelacionCredito.CreditoId_FK, folio.Tipo) + "/ImagenesCelular";
            ViewBag.ImagenesINE = FolderImagenes(folio.CancelacionCredito.CreditoId_FK, folio.Tipo) + "/INE";
            ViewBag.FolioAutorizacion = new CreFoliosAutorizacionVM(folio);
            ViewBag.CancelacionCredito = creCancelacionCreditoVM;
            return View("Kardex", vm);
        }

        public ActionResult ApprovalRequest(FormCollection form)
        {
            bool FolioProcesado = false;
            var result = new { status = "error" };

            try
            {
                int SolicitudId = Convert.ToInt32(form["SolicitudId"].ToString());

                var folio = _CreFoliosAutorizacionRepository.All.Where(a => a.Id == SolicitudId && a.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente).FirstOrDefault();

                if (folio != null)
                {
                    var credito = _CreCreditoRepository.All.Where(a => a.Id == folio.CancelacionCredito.CreditoId_FK && a.Activo).FirstOrDefault();

                    if (credito != null)
                    {

                        // Verificar el origen del crédito 

                        if (credito.OrigenCredito == null)
                        {
                            FolioProcesado = CreditoPOS(form);
                        }
                        else
                        {
                            switch (credito.OrigenCredito)
                            {
                                case OrigenCredito.POS:
                                    FolioProcesado = CreditoPOS(form);
                                    break;
                                case OrigenCredito.Financiero:
                                    FolioProcesado = CreditoFinanciero(form);
                                    break;
                            }
                        }
                    }


                }

                if (FolioProcesado)
                {
                    result = new { status = "success" };
                }
                else
                {
                    result = new { status = "error" };
                }

            }
            catch (Exception ex)
            {
                CreditPOSHelper.LogError("Auth.ApprovalRequest: " + ex.Message, CurrentUserId, CurrentCompanyId);
                result = new { status = "error" };
            }

            return Json(result);
        }

        private bool CreditoPOS(FormCollection form)
        {
            bool FolioProcesado = false;
            try
            {

                var dt = DateTime.Now;
                int SolicitudId = Convert.ToInt32(form["SolicitudId"].ToString());
                var Aprobacion = Convert.ToInt32(form["Aprobacion"].ToString());
                var Comentarios = form["Comentarios"].ToString();

                var folio = _CreFoliosAutorizacionRepository.GetSingle(a => a.Id == SolicitudId && a.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente);


                if (folio != null)
                {
                    // Verificar que el origen del crédito está ligado a una venta mediante POS
                    //var credito = _CreCreditoRepository.All.Where(a => a.Id == folio.CancelacionCredito.CreditoId_FK && a.OrigenCredito == OrigenCredito.POS).FirstOrDefault();
                    var credito = _CreCreditoRepository.GetSingle(a => a.Id == folio.CancelacionCredito.CreditoId_FK && a.OrigenCredito == OrigenCredito.POS);
                    if (credito != null)
                    {

                        // El origen del crédito está ligado a una venta mediante POS

                        folio.Modified_Date = dt;
                        folio.Modified_User = CurrentUserId;
                        folio.AproboId_FK = CurrentUserId;
                        folio.EstatusAprobacion = Aprobacion == 1 ? EstatusFolioAutorizacion.Aprobado : EstatusFolioAutorizacion.NoAprobado;
                        folio.FechaAprobacion = dt;
                        folio.CancelacionCredito.ComentariosAprobador = Comentarios;

                        _CreFoliosAutorizacionRepository.Edit(folio);
                        _unitOfWork.Commit();

                        if (folio.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado)
                        {

                            switch (folio.Tipo)
                            {
                                case TipoFolioAutorizacion.CastigoCredito:
                                    /*
                                     * Se procesa directamente el estatus del crédito
                                     */
                                    CreDispositivo dispositivo = null;
                                    var CreDispositivo = credito.Dispositivos.Where(a => a.Estatus == EstatusDispositivo.Activo).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                                    if (CreDispositivo != null)
                                    {
                                        dispositivo = _CreDispositivoRepository.GetSingle(a => a.Id == CreDispositivo.Id);
                                        if (dispositivo != null)
                                        {
                                            dispositivo.Estatus = EstatusDispositivo.Inactivo;
                                            dispositivo.EstatusBloqueo = EstatusBloqueo.Bloqueado;
                                            _CreDispositivoRepository.Edit(dispositivo);
                                            _unitOfWork.Commit();
                                        }
                                    }
                                    //  Cerrar folio de autorización con estatus Terminado
                                    folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                    //  Estatus del crédito se establece como TerminadoCastigado;
                                    credito.Estatus = EstatusCredito.TerminadoCastigado;
                                    credito.Modified_Date = DateTime.Now;
                                    credito.Modified_User = CurrentUserId;
                                    //  Se inactiva el crédito 
                                    credito.Activo = false;
                                    //  Se actualizan registros
                                    _CreCreditoRepository.Edit(credito);
                                    _CreFoliosAutorizacionRepository.Edit(folio);

                                    _unitOfWork.Commit();

                                    FolioProcesado = true;

                                    /*  
                                     *  ----------------------------------------
                                        Operaciones sobre dispositivo y cliente
                                        El equipo se da por perdido
                                        ----------------------------------------
                                    */

                                    if (dispositivo != null)
                                    {
                                        if (!string.IsNullOrEmpty(dispositivo.IMEI1))
                                        {
                                            _MultiCandadoService.Lock(dispositivo.IMEI1, dispositivo.CreditoId_FK, CurrentUserId);
                                        }
                                    }
                                    //  Se ingresa cliente a buró interno
                                    Synchronizer.PosCredit.Program.IngesoPersonaBuroInterno(TipoBloqueoPersona.Administrativo, credito.ClienteId_FK, "Castigo autorizado por " + folio.Aprobo.FullName);
                                    //  Se ingresa equipo a buró interno
                                    Synchronizer.PosCredit.Program.IngesaCelBuroInterno(TipoBloqueoCelular.Administrativo, "", "Castigo autorizado por " + folio.Aprobo.FullName, credito.Dispositivos.FirstOrDefault().IMEI1);


                                    break;

                                case TipoFolioAutorizacion.PagoAnticipado:

                                    int MinutosPagoAnticipado = Helpers.Credit.CreditParams.ParamValueInteger("ParametrosGenerales", "MinutosPagoAnticipado");

                                    credito.VigenciaMontoPagoAutorizado = DateTime.Now.AddMinutes(MinutosPagoAnticipado);
                                    credito.Modified_Date = DateTime.Now;
                                    credito.Modified_User = CurrentUserId;
                                    _CreCreditoRepository.Edit(credito);

                                    folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                    folio.Modified_Date = DateTime.Now;
                                    folio.Modified_User = CurrentUserId;
                                    _CreFoliosAutorizacionRepository.Edit(folio);

                                    _unitOfWork.Commit();

                                    FolioProcesado = true;

                                    break;
                                case TipoFolioAutorizacion.CambioDiaPago:
                                    var creCancelacionCredito = _CreCancelacionCreditoRepository.FindBy(a => a.CreditoId_FK == credito.Id).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                                    //string Dia = credito.CancelacionesCredito.FirstOrDefault().OrderByDescending(x => x.Created_Date).DatosAdicionales;
                                    var PayDay = PayDayChange(credito.Id, creCancelacionCredito.DatosAdicionales, CurrentUserId);

                                    //  Cerrar folio de autorización con estatus Terminado
                                    folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                    credito.NumCambiosFechaPago = credito.NumCambiosFechaPago != null
                                        ? credito.NumCambiosFechaPago + 1
                                        : 1;

                                    _CreFoliosAutorizacionRepository.Edit(folio);

                                    _unitOfWork.Commit();
                                    _MultiCandadoService.Unlock(IMEIByCredit(credito.Id), credito.Id);
                                    FolioProcesado = true;

                                    break;

                            }

                            if (!FolioProcesado)
                            {
                                // ¿Hay una venta asociada a este crédito?
                                var rel = credito.CreSA_POS_Credito.Where(a => a.CreditoId == credito.Id).FirstOrDefault();
                                if (rel == null)
                                {
                                    //  No hay venta asociada. Cancelar crédito
                                    credito.Modified_User = CurrentUserId;
                                    credito.Modified_Date = DateTime.Now;

                                    switch (folio.Tipo)
                                    {
                                        case TipoFolioAutorizacion.CancelacionCredito:
                                            credito.Estatus = EstatusCredito.TerminadoCancelado;
                                            credito.Activo = false;
                                            break;
                                        case TipoFolioAutorizacion.DevolucionCredito:
                                            credito.Estatus = EstatusCredito.TerminadoDevolucion;
                                            credito.Activo = false;
                                            break;
                                    }

                                    _CreCreditoRepository.Edit(credito);

                                    //  Cerrar folio de autorización con estatus Terminado
                                    folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                    folio.Modified_Date = DateTime.Now;
                                    folio.Modified_User = CurrentUserId;
                                    _CreFoliosAutorizacionRepository.Edit(folio);

                                    _unitOfWork.Commit();

                                    FolioProcesado = true;


                                    /*  
                                     *  ----------------------------------------
                                        Operaciones sobre dispositivo
                                        ----------------------------------------
                                    */
                                    DesBloquearCelular(credito.Id);


                                    if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
                                    {
                                        switch (folio.Tipo)
                                        {
                                            case TipoFolioAutorizacion.CancelacionCredito:
                                                _CreditInvoiceService.GenerarTransaccionNotaCreditoCT(credito.Id, CurrentUserWarehouseId, TipoOperacionConvenioComisiones.NotaCreditoCancelacion, CurrentUserId);
                                                break;
                                            case TipoFolioAutorizacion.DevolucionCredito:
                                                _CreditInvoiceService.GenerarTransaccionNotaCreditoCT(credito.Id, CurrentUserWarehouseId, TipoOperacionConvenioComisiones.NotaCreditoDevolucion, CurrentUserId);
                                                break;
                                            case TipoFolioAutorizacion.Swap:
                                                break;
                                        }
                                    }

                                } else
                                {
                                    FolioProcesado = true;
                                }
                            }

                        }
                        else
                        {
                            FolioProcesado = true;
                        }

                    }
                }




            }
            catch (Exception ex)
            {
                CreditPOSHelper.LogError("Auth.CreditoPOS: " + ex.Message, CurrentUserId, CurrentCompanyId);
                FolioProcesado = false;
            }
            return FolioProcesado;


        }

        private bool CreditoFinanciero(FormCollection form)
        {

            bool FolioProcesado = false;

            try
            {

                var dt = DateTime.Now;
                int SolicitudId = Convert.ToInt32(form["SolicitudId"].ToString());
                var Aprobacion = Convert.ToInt32(form["Aprobacion"].ToString());
                var Comentarios = form["Comentarios"].ToString();

                var folio = _CreFoliosAutorizacionRepository.All.Where(a => a.Id == SolicitudId && a.EstatusAprobacion == EstatusFolioAutorizacion.Pendiente).FirstOrDefault();

                if (folio != null)
                {
                    // Verificar que el origen del crédito es puramente financiero 

                    var credito = _CreCreditoRepository.All.Where(a => a.Id == folio.CancelacionCredito.CreditoId_FK && a.OrigenCredito == OrigenCredito.Financiero && a.Activo).FirstOrDefault();

                    if (credito != null)
                    {
                        folio.Modified_Date = dt;
                        folio.Modified_User = CurrentUserId;
                        folio.AproboId_FK = CurrentUserId;
                        folio.EstatusAprobacion = Aprobacion == 1 ? EstatusFolioAutorizacion.Aprobado : EstatusFolioAutorizacion.NoAprobado;
                        folio.FechaAprobacion = dt;
                        folio.CancelacionCredito.ComentariosAprobador = Comentarios;

                        _CreFoliosAutorizacionRepository.Edit(folio);
                        _unitOfWork.Commit();


                        if (folio.EstatusAprobacion == EstatusFolioAutorizacion.Aprobado)
                        {

                            switch (folio.Tipo)
                            {
                                case TipoFolioAutorizacion.CastigoCredito:
                                    /*
                                     * Se procesa directamente el estatus del crédito
                                     */
                                    CreDispositivo dispositivo = null;
                                    var CreDispositivo = credito.Dispositivos.Where(a => a.Estatus == EstatusDispositivo.Activo).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                                    if (CreDispositivo != null)
                                    {
                                        dispositivo = _CreDispositivoRepository.All.Where(a => a.Id == CreDispositivo.Id).FirstOrDefault();
                                        if (dispositivo != null)
                                        {
                                            dispositivo.Estatus = EstatusDispositivo.Inactivo;
                                            dispositivo.EstatusBloqueo = EstatusBloqueo.Bloqueado;
                                            _CreDispositivoRepository.Edit(dispositivo);
                                            _unitOfWork.Commit();
                                        }
                                    }
                                    //  Cerrar folio de autorización con estatus Terminado
                                    folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                    //  Estatus del crédito se establece como TerminadoCastigado;
                                    credito.Estatus = EstatusCredito.TerminadoCastigado;
                                    credito.Modified_Date = DateTime.Now;
                                    credito.Modified_User = CurrentUserId;
                                    //  Se inactiva el crédito 
                                    credito.Activo = false;
                                    //  Se actualizan registros
                                    _CreCreditoRepository.Edit(credito);
                                    _CreFoliosAutorizacionRepository.Edit(folio);

                                    _unitOfWork.Commit();

                                    FolioProcesado = true;

                                    /*  
                                     *  ----------------------------------------
                                        Operaciones sobre dispositivo y cliente
                                        El equipo se da por perdido
                                        ----------------------------------------
                                    */

                                    if (dispositivo != null)
                                    {
                                        if (!string.IsNullOrEmpty(dispositivo.IMEI1))
                                        {
                                            _MultiCandadoService.Lock(dispositivo.IMEI1, dispositivo.CreditoId_FK, CurrentUserId);
                                        }
                                    }
                                    //  Se ingresa cliente a buró interno
                                    Synchronizer.PosCredit.Program.IngesoPersonaBuroInterno(TipoBloqueoPersona.Administrativo, credito.ClienteId_FK, "Castigo autorizado por " + folio.Aprobo.FullName);
                                    //  Se ingresa equipo a buró interno
                                    Synchronizer.PosCredit.Program.IngesaCelBuroInterno(TipoBloqueoCelular.Administrativo, "", "Castigo autorizado por " + folio.Aprobo.FullName, credito.Dispositivos.FirstOrDefault().IMEI1);


                                    break;

                                case TipoFolioAutorizacion.PagoAnticipado:

                                    int MinutosPagoAnticipado = Helpers.Credit.CreditParams.ParamValueInteger("ParametrosGenerales", "MinutosPagoAnticipado");

                                    credito.VigenciaMontoPagoAutorizado = DateTime.Now.AddMinutes(MinutosPagoAnticipado);
                                    credito.Modified_Date = DateTime.Now;
                                    credito.Modified_User = CurrentUserId;
                                    _CreCreditoRepository.Edit(credito);

                                    folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                    folio.Modified_Date = DateTime.Now;
                                    folio.Modified_User = CurrentUserId;
                                    _CreFoliosAutorizacionRepository.Edit(folio);

                                    _unitOfWork.Commit();

                                    FolioProcesado = true;

                                    break;
                                case TipoFolioAutorizacion.CambioDiaPagoFinanciera:
                                    var creCancelacionCredito = _CreCancelacionCreditoRepository.FindBy(a => a.CreditoId_FK == credito.Id).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                                    //string Dia = credito.CancelacionesCredito.FirstOrDefault().OrderByDescending(x => x.Created_Date).DatosAdicionales;
                                    var PayDay = PayDayChange(credito.Id, creCancelacionCredito.DatosAdicionales, CurrentUserId);

                                    //  Cerrar folio de autorización con estatus Terminado
                                    folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                    credito.NumCambiosFechaPago = credito.NumCambiosFechaPago != null
                                        ? credito.NumCambiosFechaPago + 1
                                        : 1;

                                    _CreFoliosAutorizacionRepository.Edit(folio);

                                    _unitOfWork.Commit();
                                    _MultiCandadoService.Unlock(IMEIByCredit(credito.Id), credito.Id);
                                    FolioProcesado = true;

                                    break;

                            }

                            if (!FolioProcesado)
                            {
                                bool IsSwap = false;

                                switch (folio.Tipo)
                                {
                                    case TipoFolioAutorizacion.CancelacionFinanciera:
                                        credito.Estatus = EstatusCredito.TerminadoCancelado;
                                        credito.Activo = false;
                                        break;
                                    case TipoFolioAutorizacion.DevolucionFinanciera:
                                        credito.Estatus = EstatusCredito.TerminadoDevolucion;
                                        credito.Activo = false;
                                        break;
                                    case TipoFolioAutorizacion.SwapFinanciera:
                                        IsSwap = true;
                                        break;
                                }

                                string IMEI = string.Empty;

                                if (IsSwap)
                                {
                                    CreDispositivo equipo = _CreDispositivoRepository.All.Where(a => a.CreditoId_FK == credito.Id && a.Estatus != EstatusDispositivo.Inactivo).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                                    if (equipo != null)
                                    {
                                        equipo.Estatus = EstatusDispositivo.Inactivo;
                                        equipo.Modified_User = CurrentUserId;
                                        equipo.Modified_Date = DateTime.Now;
                                        _CreDispositivoRepository.Edit(equipo);
                                        _unitOfWork.Commit();
                                    }

                                    var Equipo = DatosEquipo(folio.CancelacionCredito);
                                    var Candado = _CreCandadoRepository.All.Where(a => a.Id == Equipo.CandadoId_FK).FirstOrDefault();
                                    IMEI = Equipo.IMEI;

                                    CreDispositivo NuevoEquipo = new CreDispositivo
                                    {
                                        Estatus = EstatusDispositivo.Activo,
                                        EstatusBloqueo = EstatusBloqueo.Desbloqueado,
                                        CreditoId_FK = credito.Id,
                                        Created_Date = DateTime.Now,
                                        Created_User = CurrentUserId,
                                        CandadoId_FK = Equipo.CandadoId_FK,
                                        CelMarca = Equipo.Marca,
                                        CelModelo = Equipo.Modelo,
                                        CelSistemaOperativo = Equipo.SistemaOperativo,
                                        NumSerie = Equipo.IMEI,
                                        IMEI1 = Equipo.IMEI,
                                        TipoCel = Candado.SistemaOperativo,
                                        PrecioLista = Equipo.PrecioVenta,
                                        Propiedad = PropiedadDispositivo.CityCell,
                                        CostoOriginal = Equipo.PrecioVenta,
                                    };
                                    _CreDispositivoRepository.Add(NuevoEquipo);

                                    _unitOfWork.Commit();

                                    //  Cerrar folio de autorización con estatus Terminado
                                    folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                    folio.Modified_Date = DateTime.Now;
                                    folio.Modified_User = CurrentUserId;
                                    _CreFoliosAutorizacionRepository.Edit(folio);


                                    FolioProcesado = true;
                                }
                                else
                                {
                                    credito.Modified_User = CurrentUserId;
                                    credito.Modified_Date = DateTime.Now;
                                    _CreCreditoRepository.Edit(credito);

                                    IMEI = string.Empty;
                                    CreDispositivo equipo = _CreDispositivoRepository.All.Where(a => a.CreditoId_FK == credito.Id && a.Estatus != EstatusDispositivo.Inactivo).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                                    if (equipo != null)
                                    {
                                        IMEI = equipo.IMEI1;
                                        equipo.Estatus = EstatusDispositivo.Inactivo;
                                        equipo.Modified_User = CurrentUserId;
                                        equipo.Modified_Date = DateTime.Now;
                                        _CreDispositivoRepository.Edit(equipo);
                                    }

                                    //  Cerrar folio de autorización con estatus Terminado
                                    folio.EstatusAprobacion = EstatusFolioAutorizacion.Terminado;
                                    folio.Modified_Date = DateTime.Now;
                                    folio.Modified_User = CurrentUserId;
                                    _CreFoliosAutorizacionRepository.Edit(folio);

                                    _unitOfWork.Commit();

                                    FolioProcesado = true;

                                    /*  
                                     *  ----------------------------------------
                                        Operaciones sobre dispositivo
                                        ----------------------------------------
                                    */
                                    if (!string.IsNullOrEmpty(IMEI))
                                    {
                                        DesBloquearCelular(credito.Id, IMEI);
                                    }

                                    if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
                                    {
                                        switch (folio.Tipo)
                                        {
                                            case TipoFolioAutorizacion.CancelacionFinanciera:
                                                _CreditInvoiceService.GenerarTransaccionNotaCreditoCT(credito.Id, CurrentUserWarehouseId, TipoOperacionConvenioComisiones.NotaCreditoCancelacion, CurrentUserId);
                                                break;
                                            case TipoFolioAutorizacion.DevolucionFinanciera:
                                                _CreditInvoiceService.GenerarTransaccionNotaCreditoCT(credito.Id, CurrentUserWarehouseId, TipoOperacionConvenioComisiones.NotaCreditoDevolucion, CurrentUserId);
                                                break;
                                            case TipoFolioAutorizacion.SwapFinanciera:
                                                break;
                                        }
                                    }

                                }


                            }
                        }
                        else
                        {
                            FolioProcesado = true;
                        }

                    }
                }

            }
            catch (Exception ex)
            {
                CreditPOSHelper.LogError("Auth.CreditoFinanciero: " + ex.Message, CurrentUserId, CurrentCompanyId);
                FolioProcesado = false;
            }

            return FolioProcesado;
        }

        public ActionResult FoliosPendientes()
        {
            ViewBag.FoliosPendientes = false;
            try
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                ViewBag.FoliosPendientes = CreditInfo.FoliosAutorizacionPendientes(CurrentUserWarehouseId);
            }
            catch { ViewBag.FoliosPendientes = false; }
            return View();
        }

        public ActionResult HayFoliosPendientes()
        {
            var result = new { FolioPendientes = false };
            try
            {
                ICreditInfoService CreditInfo = new CreditInfoService();
                if (CreditInfo.FoliosAutorizacionPendientes(CurrentUserWarehouseId))
                {
                    result = new { FolioPendientes = true };
                }
            }
            catch { result = new { FolioPendientes = false }; }
            return Json(result);
        }

        private CreDatosArticuloVM DatosEquipo(CreCancelacionCredito Solicitud)
        {
            CreDatosArticuloVM result = null;
            if (!string.IsNullOrEmpty(Solicitud.DatosAdicionales))
            {
                string json = Solicitud.DatosAdicionales;
                try
                {
                    result = JsonConvert.DeserializeObject<CreDatosArticuloVM>(json);
                }
                catch { }
            }
            return result;
        }

        private CreFoliosAutorizacion _FolioAutorizacion(string Id)
        {
            if (string.IsNullOrWhiteSpace(Id))
            {
                return null;
            }
            int intId = Convert.ToInt32(Id);
            return _CreFoliosAutorizacionRepository.GetSingle(a => a.Id == intId);
        }

        private CreCancelacionCreditoVM _CancelacionCredito(int CreditoId)
        {
            CreCancelacionCreditoVM creCancelacionCreditoVM = null;
            var creCancelacionCredito = _CreCancelacionCreditoRepository.FindBy(a => a.CreditoId_FK == CreditoId).OrderByDescending(a => a.Created_Date).FirstOrDefault();
            if (creCancelacionCredito != null)
            {
                creCancelacionCreditoVM = new CreCancelacionCreditoVM(creCancelacionCredito);
                if (creCancelacionCreditoVM != null)
                {
                    var credito = _CreCreditoRepository.All.Where(a => a.Id == creCancelacionCreditoVM.CreditoId_FK).FirstOrDefault();
                    if (credito != null)
                    {
                        if (credito.Producto != null)
                        {
                            var producto = credito.Producto;
                            if (producto.DiasCancelacion != null)
                            {
                                var dias = producto.DiasCancelacion.Value;
                                var dtMax = credito.Created_Date.AddDays(dias);
                                DateTime FechaLimite = new DateTime(dtMax.Year, dtMax.Month, dtMax.Day, 23, 59, 59);
                                creCancelacionCreditoVM.PuedeCancelarse = DateTime.Now > FechaLimite ? false : true;
                            }
                        }
                    }
                }
            }
            return creCancelacionCreditoVM;
        }

        private string FolderImagenes(int CreditoId)
        {
            string Folder = CreditParams.ParamValueString("RutaArchivos", "RutaArchivosCreditoCancelacion");
            Folder = Folder.Replace("[CreditId]", CreditoId.ToString());
            Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
            Folder = Folder.Replace("~", "");
            return Folder;
        }

        private string FolderImagenes(int CreditoId, TipoFolioAutorizacion Tipo)
        {
            string NombreParametro = string.Empty;
            switch (Tipo)
            {
                case TipoFolioAutorizacion.CancelacionCredito:
                case TipoFolioAutorizacion.CancelacionFinanciera:
                    NombreParametro = "RutaArchivosCreditoCancelacion";
                    break;
                case TipoFolioAutorizacion.DevolucionCredito:
                case TipoFolioAutorizacion.DevolucionFinanciera:
                    NombreParametro = "RutaArchivosCreditoDevolucion";
                    break;
                case TipoFolioAutorizacion.Swap:
                case TipoFolioAutorizacion.SwapFinanciera:
                    NombreParametro = "RutaArchivosCreditoSwap";
                    break;
                case TipoFolioAutorizacion.CambioDiaPago:
                case TipoFolioAutorizacion.CambioDiaPagoFinanciera:
                    NombreParametro = "RutaArchivosCreditoCambioDiaPago";
                    break;
            }
            string Folder = CreditParams.ParamValueString("RutaArchivos", NombreParametro);
            Folder = Folder.Replace("[CreditId]", CreditoId.ToString());
            Folder = Folder.Replace("[CompanyId]", CurrentCompanyId.ToString());
            Folder = Folder.Replace("~", "");
            return Folder;
        }

        private bool BloquearCelular(int CreditoId)
        {
            bool result = false;
            try
            {
                //ISafeUEMService safeUEMService = new SafeUEMService();
                //IMultiCandadoService multiCandadoService = new MultiCandadoService();
                ICreditInfoService creditInfoService = new CreditInfoService();
                string imei = creditInfoService.IMEIByCredit(CreditoId).Trim();
                if (!string.IsNullOrEmpty(imei))
                {
                    //safeUEMService.OnlineLock(imei);
                    _MultiCandadoService.Lock(imei, CreditoId);
                    result = true;
                }
            }
            catch { }
            return result;
        }

        private bool DesBloquearCelular(int CreditoId)
        {
            bool result = false;
            try
            {
                ICreditInfoService creditInfoService = new CreditInfoService();
                string imei = creditInfoService.IMEIByCredit(CreditoId).Trim();
                if (!string.IsNullOrEmpty(imei))
                {
                    _MultiCandadoService.Unlock(imei, CreditoId);
                    result = true;
                }
            }
            catch { }
            return result;
        }

        private bool DesBloquearCelular(int CreditoId, string IMEI)
        {
            bool result = false;
            try
            {
                if (!string.IsNullOrEmpty(IMEI))
                {
                    _MultiCandadoService.Unlock(IMEI, CreditoId);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                CreditPOSHelper.LogError("Auth.DesBloquearCelular|Credito: " + CreditoId.ToString() + " | IMEI: " + IMEI + " | " + ex.Message, CurrentUserId, CurrentCompanyId);
                result = false;
            }
            return result;
        }

        private int SA_POS_Id(CreFoliosAutorizacion item, int RetailTypeSaleId_FK, int RetailTypeSwap = 0)
        {
            int result = 0;
            var cc = _CreCancelacionCreditoRepository.FindBy(a => a.CreditoId_FK == item.CancelacionCredito.CreditoId_FK).OrderByDescending(a => a.Created_Date).FirstOrDefault();
            if (cc != null)
            {
                var credito = _CreCreditoRepository.GetSingle(a => a.Id == cc.CreditoId_FK);
                if (credito != null)
                {
                    if (credito.SA_POS != null)
                    {

                        var SA_POS = _SA_POSRepository.FindBy(a => a.Id == credito.SA_POS.Id && a.RetailTypeSaleId_FK == RetailTypeSaleId_FK).FirstOrDefault();
                        if (SA_POS != null)
                        {
                            result = credito.SA_POS.Id;
                        }


                        // Verificar si hay un swap de equipo
                        if (RetailTypeSwap != 0)
                        {
                            var SWAP = _SA_POSRepository.FindBy(a => a.SwapOriginPOSId_FK == credito.SA_POS.Id && a.RetailTypeSaleId_FK == RetailTypeSwap).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                            if (SWAP != null)
                            {
                                //result = SWAP.Id;
                            }
                        }


                    }
                }
            }
            return result;
        }

        public ActionResult Branch()
        {
            List<CreFoliosAutorizacionVM> vm = new List<CreFoliosAutorizacionVM>();
            foreach (var item in _CreFoliosAutorizacionRepository.GetAll().Where(a => a.Solicitante.Warehouse.Id == CurrentUserWarehouseId).OrderByDescending(a => a.Created_Date))
            {
                vm.Add(new CreFoliosAutorizacionVM(item));
            }
            return View(vm);
        }

        public ActionResult Branch(int? StatusId, int? AuthType, int? SucursalId)
        {
            List<CreFoliosAutorizacionVM> vm = new List<CreFoliosAutorizacionVM>();
            foreach (var item in _CreFoliosAutorizacionRepository.FilterBy(StatusId, AuthType, SucursalId).Where(a => a.Solicitante.Warehouse.Id == CurrentUserWarehouseId).OrderByDescending(a => a.Created_Date))
            {
                vm.Add(new CreFoliosAutorizacionVM(item));
            }
            return View(vm);
        }

        private List<CreFoliosAutorizacionVM> Consulta(int? StatusId, int? AuthType, int? SucursalId)
        {
            bool IsAdmin = UserIsAdmin();
            ViewBag.IsAdmin = IsAdmin;
            ViewBag.Refresh = string.Empty;
            List<CreFoliosAutorizacionVM> vm = new List<CreFoliosAutorizacionVM>();
            EstatusFolioAutorizacion _statusId = 0;
            if (StatusId != null)
            {
                _statusId = (EstatusFolioAutorizacion)Enum.ToObject(typeof(EstatusFolioAutorizacion), StatusId);
            }
            TipoFolioAutorizacion _authType = 0;
            if (AuthType != null)
            {
                _authType = (TipoFolioAutorizacion)Enum.ToObject(typeof(TipoFolioAutorizacion), AuthType);
            }

            var RetailTypeSaleId_FK = CreditParams.ParamValueInteger("TipoVenta", "EquipoPropio");

            List<int> Sucursales = new List<int>();


            if (IsAdmin)
            {
                ViewBag.Refresh = CreditParams.ParamValueInteger("ParametrosGenerales", "SegundosActualizacionPantallaFoliosAutorizacion");
                if (SucursalId == null)
                {
                    if (User.IsInRole("CRE_Admin") || User.IsInRole("CRE_MesaCreditos") || User.IsInRole("POS_MesaPajJoy"))
                    {
                        Sucursales = _WarehouseRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId).Select(a => a.Id).ToList();
                    }
                    else
                    {
                        Sucursales = _WarehouseRepository.FindBy(a => a.Cat_PlazaId_FK == CurrentUserPlazaId).Select(a => a.Id).ToList();
                    }
                    Sucursales.Add(CurrentUserWarehouseId);
                }
                else
                {
                    Sucursales.Add((int)SucursalId);
                }
            }
            else
            {
                if (SucursalId == null)
                {
                    Sucursales = _WarehouseRepository.FindBy(a => a.Cat_PlazaId_FK == CurrentUserPlazaId).Select(a => a.Id).ToList();
                    Sucursales.Add(CurrentUserWarehouseId);
                }
                else
                {
                    Sucursales.Add((int)SucursalId);
                }
            }

            var RetailTypeSwap = _RetailTypeSaleRepository.GetSingle(a => a.Code == "SWAP_CT");

            var folios = _CreFoliosAutorizacionRepository.GetAll().Where(
                    a => a.Id != 0
                    && (StatusId == null || a.EstatusAprobacion == _statusId)
                    && (AuthType == null || a.Tipo == _authType)
                ).OrderByDescending(a => a.Created_Date).ToList();

            foreach (var item in folios)
            {
                var CancelacionCredito = item.CancelacionCredito;
                if (CancelacionCredito != null)
                {
                    var Credito = _CreCreditoRepository.FindBy(a => a.Id == CancelacionCredito.CreditoId_FK).FirstOrDefault();
                    if (Credito != null)
                    {
                        if (Sucursales.Contains(Credito.WarehouseId_FK))
                        {
                            RetailTypeSaleId_FK = Credito.RetailTypeSaleId_FK.Value;
                            var _item = new CreFoliosAutorizacionVM(item);
                            _item.Sucursal_Id = Credito.Warehouse.Code;
                            _item.Sucursal = Credito.Warehouse.Name;
                            _item.SA_POS_Id = SA_POS_Id(item, RetailTypeSaleId_FK, RetailTypeSwap.Id);
                            _item.SA_POS_Id_sqid = _sqids.Encode(_item.SA_POS_Id);

                            // Verificar si hay un swap de equipo
                            if (RetailTypeSwap.Id != 0)
                            {
                                var SWAP = _SA_POSRepository.FindBy(a => a.SwapOriginPOSId_FK == _item.SA_POS_Id && a.RetailTypeSaleId_FK == RetailTypeSwap.Id).OrderByDescending(a => a.Created_Date).FirstOrDefault();
                                if (SWAP != null)
                                {
                                    _item.SA_POS_Id = SWAP.Id;
                                    _item.SA_POS_Id_sqid = _sqids.Encode(SWAP.Id);
                                    //result = SWAP.Id;
                                }
                            }


                            vm.Add(_item);
                        }
                    }
                }
            }
            if (IsAdmin)
            {
                IEnumerable<SelectListItem> ListaSucursales = null;
                if (UserIsMesaCreditos())
                {
                    ListaSucursales = SucursalesAsignadas(CurrentCompanyId, true, SucursalId, null);
                }
                else
                {
                    ListaSucursales = SucursalesAsignadas(CurrentCompanyId, true, SucursalId, CurrentUserPlazaId);
                }
                ViewBag.Sucursales = ListaSucursales;
            }
            return vm;
        }

        private bool UserIsAdmin()
        {
            bool result = false;
            if (User.IsInRole("CRE_Admin") || User.IsInRole("CRE_MesaCreditos") || User.IsInRole("CRE_Supevisor") || User.IsInRole("POS_MesaPajJoy"))
            {
                result = true;
            }
            return result;
        }

        private bool UserIsMesaCreditos()
        {
            bool result = false;
            if (User.IsInRole("CRE_Admin") || User.IsInRole("CRE_MesaCreditos") || User.IsInRole("POS_MesaPajJoy"))
            {
                result = true;
            }
            return result;
        }
        private bool PayDayChange(int CreditoId, string Dia, int UserId)
        {
            try
            {
                int diaSemana = int.Parse(Dia.Split('=')[1]);

                var amortizaciones = _CreAmortizacionRepository.GetAll()
                    .Where(x => x.Activo && x.CreditoId_FK == CreditoId)
                    .OrderBy(x => x.Idx)
                    .ToList();

                if (!amortizaciones.Any())
                    return false;

                DateTime fechaBase = CreditPOSHelper.FechaProximaDelDia(
                    diaSemana,
                    amortizaciones.First().FechaVencim.ToString()
                );

                for (int i = 0; i < amortizaciones.Count; i++)
                {
                    var amortizacion = amortizaciones[i];
                    amortizacion.FechaVencim = fechaBase.AddDays(i * 7);
                    amortizacion.Modified_User = UserId;
                    amortizacion.Modified_Date = DateTime.Now;
                }
                _unitOfWork.Commit();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private IEnumerable<SelectListItem> SucursalesAsignadas(int? CompanyId, bool? Active, int? Current, int? PlazaId)
        {

            var Warehouse = _WarehouseRepository
            .FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
                && (Current == null || a.Id == Current)
                && (PlazaId == null || a.Cat_PlazaId_FK == PlazaId)
            );

            foreach (var item in Warehouse.OrderBy(o => o.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString(),
                    Selected = Current == item.Id,
                };
            }

        }
        public string IMEIByCredit(int Credit_Id)
        {
            string result = string.Empty;
            try
            {

                var device = _CreDispositivoRepository.FindBy(a => a.CreditoId_FK == Credit_Id && a.Estatus != EstatusDispositivo.Inactivo)
                    .OrderByDescending(a => a.Created_Date)
                    .FirstOrDefault();
                if (device != null)
                {
                    result = device.IMEI1.Trim();
                    if (result.Contains(','))
                    {
                        result = result.Split(',')[0].Trim();
                    }
                }

            }
            catch (Exception ex) { }
            return result;
        }


        internal class DatosEquipoVM
        {
            public int Id { get; set; }
            public string Codigo { get; set; }
            public int MarcaId_FK { get; set; }
            public string Modelo { get; set; }
            public string SistemaOperativo { get; set; }
            public decimal PrecioVenta { get; set; }
            public int CandadoId_FK { get; set; }
        }

    }
}