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
using ITNS.ERP.Services.Credit.Pago;
using ITNS.ERP.Services;
using System.Web;
using ITNS.ERP.Web.Helpers.Credit;
using System.IO;
using ITNSPDF;
using ITNS.ERP.Services.Credit.Info;
using System.Data.Entity;
using ITNS.ERP.Services.Credit.Services;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{


    public class PaymentController : BaseController
    {
        private readonly IPagoServices _PagoServices;
        private readonly IEntityBaseRepository<CreCliente> _CreClienteRepository;
        private readonly IEntityBaseRepository<CreCredito> _CreCreditoRepository;
        private readonly IEntityBaseRepository<CreAmortizacion> _CreAmortizacionRepository;
        private readonly IEntityBaseRepository<CreFoliosAutorizacion> _CreFoliosAutorizacionRepository;
        private readonly IEntityBaseRepository<CreCancelacionCredito> _CreCancelacionCreditoRepository;

        private readonly IEntityBaseRepository<CrePagos> _CrePagosRepository;
        private readonly IEntityBaseRepository<CrePagoAmortizacion> _CrePagoAmortizacionRepository;

        private readonly ICreditInfoService _CreditInfoService;
        private readonly ICreditInvoiceService _CreditInvoiceService;


        public PaymentController( IUnitOfWork unitOfWork
            , IPagoServices PagoServices
            , IEntityBaseRepository<CreCredito> CreCreditoRepository
            , IEntityBaseRepository<CreCliente> CreClienteRepository
            , IEntityBaseRepository<CreAmortizacion> CreAmortizacionRepository
            , IEntityBaseRepository<CreFoliosAutorizacion> CreFoliosAutorizacionRepository
            , IEntityBaseRepository<CreCancelacionCredito> CreCancelacionCreditoRepository

            , IEntityBaseRepository<CrePagos> CrePagosRepository
            , IEntityBaseRepository<CrePagoAmortizacion> CrePagoAmortizacionRepository

            , ICreditInfoService CreditInfoService
            , ICreditInvoiceService CreditInvoiceService


        ) : base(unitOfWork)
        {
            _PagoServices = PagoServices;
            _CreCreditoRepository = CreCreditoRepository;
            _CreClienteRepository = CreClienteRepository;
            _CreAmortizacionRepository = CreAmortizacionRepository;
            _CreCancelacionCreditoRepository = CreCancelacionCreditoRepository;
            _CreFoliosAutorizacionRepository = CreFoliosAutorizacionRepository;

            _CrePagosRepository = CrePagosRepository;
            _CrePagoAmortizacionRepository = CrePagoAmortizacionRepository;

            _CreditInfoService = CreditInfoService;
            _CreditInvoiceService = CreditInvoiceService;

        }

        public ActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Admin, Cre_Pagos")]
        public ActionResult Create(string Id = "")
        {
            ViewBag.Id = Id;
            ViewBag.Error = string.Empty;
            ViewBag.Days = 0;
            CreCreditoVM vm = new CreCreditoVM();
            CreEstadoCuentaVM EstadoCuenta = null;
            vm.Id = 0;
            vm.NombreCliente = string.Empty;
            vm.TelefonoCliente = string.Empty;
            vm.DireccionCliente = string.Empty;
            vm.PagoPendienteCantidad = 0;
            vm.PagoPendienteSemana = 0;
            if (!string.IsNullOrEmpty(Id))
            {
                int _Id = Convert.ToInt32(Id);
                var credito = _CreCreditoRepository.FindBy(a => a.Id == _Id).FirstOrDefault();
                if (credito != null)
                {
                    vm = new CreCreditoVM(credito);
                    ICreditInfoService CreditInfo = new CreditInfoService();
                    if (CreditInfo.CantidadMaximoPagoExcedida(_Id))
                    {
                        ViewBag.Error = "Este crédito ha llegado al máximo de pagos permitidos en un día.";
                    }
                    else
                    {
                        var PagoPendiente = CreditInfo.SiguienteAmortizacionPendiente(_Id);
                        if (PagoPendiente != null)
                        {
                            vm.PagoPendienteCantidad = (PagoPendiente.SaldoPendienteCapital + PagoPendiente.SaldoPendienteIntereses).NoDecimals();
                            vm.PagoPendienteSemana = (int)PagoPendiente.Idx;
                        }
                        if (!credito.Activo)
                        {
                            ViewBag.Error = "El crédito está inactivo. No se pueden recibir pagos.";
                        }
                        else
                        {
                            switch (credito.Estatus)
                            {
                                case EstatusCredito.ActivoEnTiempo:
                                case EstatusCredito.ActivoRetraso:

                                    DateTime FechaMinimaPago = Convert.ToDateTime(credito.FechaActivacionCredito);

                                    var PrimeraAmortizacionPendiente = _CreAmortizacionRepository.All.Where(a => a.Activo && a.CreditoId_FK == credito.Id && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).OrderBy(a => a.FechaVencim).FirstOrDefault();
                                    if (PrimeraAmortizacionPendiente != null)
                                    {
                                        FechaMinimaPago = PrimeraAmortizacionPendiente.FechaVencim;
                                    }

                                    DateTime dt = DateTime.Now;
                                    DateTime start = new DateTime(FechaMinimaPago.Year, FechaMinimaPago.Month, FechaMinimaPago.Day, 0, 0, 0);
                                    DateTime end = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                                    TimeSpan difference = end - start;
                                    ViewBag.Days = difference.Days;

                                    EstadoCuenta = Helpers.Credit.CreditHelpers.EstadosCuenta(credito.Id, false, null, string.Empty);


                                    break;
                                default:
                                    ViewBag.Error = "El crédito tiene estatus " + credito.Estatus.ToString() + ". No se pueden recibir pagos.";
                                    break;
                            }

                        }

                    }

                }
                else
                {
                    ViewBag.Error = "Crédito no encontrado.";
                }
            }
            ViewBag.EstadoCuenta = EstadoCuenta;
            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Cre_Pagos")]
        public ActionResult Save(FormCollection form)
        {

            if (form["credito"] == null || form["cantidad"] == null || form["FechaPago"] == null || form["CanalPago"] == null)
                return RedirectToAction("Index");

            ViewBag.PagoRegistrado = false;

            decimal SaldoInicial = 0;
            decimal SaldoFinal = 0;
            decimal PagoAplicado = 0;

            ViewBag.SaldoInicial = 0;
            ViewBag.SaldoFinal = 0;
            ViewBag.PagoAplicado = 0;
            ViewBag.Credito = 0;

            try
            {
                if (form["credito"] != null && form["cantidad"] != null && form["FechaPago"] != null  && form["CanalPago"] != null)
                {
                    int Credito = Convert.ToInt32(form["credito"].ToString());
                    var creditoInicial = _CreCreditoRepository.All.Where(a => a.Id == Credito).AsNoTracking().FirstOrDefault();
                    ICreditInfoService CreditInfo = new CreditInfoService();
                    SaldoInicial = CreditInfo.SaldoPendiente(Credito);
                    decimal Cantidad = Convert.ToDecimal(form["cantidad"].ToString());
                    int CanalPago = Convert.ToInt32(form["CanalPago"].ToString());
                    DateTime FechaPago = Convert.ToDateTime(form["FechaPago"].ToString());
                    var PagoId = _PagoServices.RegistrarPagoManual(Credito, Cantidad, CanalPago, CurrentUserId, FechaPago);
                    bool PagoRegistrado = PagoId != 0;
                    var creditoFinal = _CreCreditoRepository.All.Where(a => a.Id == Credito).AsNoTracking().FirstOrDefault();
                    SaldoFinal = CreditInfo.SaldoPendiente(Credito);
                    PagoAplicado = SaldoInicial - SaldoFinal;

                    ViewBag.SaldoInicial = SaldoInicial;
                    ViewBag.SaldoFinal = SaldoFinal;
                    ViewBag.PagoAplicado = PagoAplicado;
                    ViewBag.PagoRegistrado = PagoRegistrado;
                    ViewBag.Credito = Credito;

                    CT_RegisterPayTransaction(Credito, _CreditInfoService.IdVentaAsociada(Credito), Cantidad, CanalPago, PagoId);

                }
            }
            catch (Exception ex)
            {
                LogEx(ex);
                ViewBag.PagoRegistrado = false;
            }
            return View();


        }

        #region InAdvance

        public ActionResult InAdvance(string Id = "", string Phone = "", string Credit = "")
        {
            ViewBag.Id = 0;
            ViewBag.Days = 0;
            ViewBag.Error = string.Empty;
            CreEstadoCuentaVM EstadoCuenta = null;
            CreCreditoVM vm = new CreCreditoVM();
            vm = SearchCustomer(Credit, Phone, Id);
            ViewBag.EstatusCredito = "Activo en Tiempo, Activo Retraso";
            if (vm != null)
            {

                // Verificar que se haya llegado al máximimo de pago permitido en un mismo día
                ICreditInfoService CreditInfo = new CreditInfoService();
                var PagoPendiente = CreditInfo.SiguienteAmortizacionPendiente(vm.Id);
                if (PagoPendiente != null)
                {
                    vm.PagoPendienteCantidad = (PagoPendiente.SaldoPendienteCapital + PagoPendiente.SaldoPendienteIntereses).NoDecimals();
                    vm.PagoPendienteSemana = (int)PagoPendiente.Idx;
                }
                if (!vm.Activo)
                {
                    ViewBag.Error = "El crédito está inactivo. No se pueden recibir pagos.";
                }
                else
                {
                    switch (vm.Credito_Estatus)
                    {
                        case EstatusCredito.ActivoEnTiempo:
                        case EstatusCredito.ActivoRetraso:

                            ViewBag.Id = vm.Id;
                            DateTime FechaMinimaPago = Convert.ToDateTime(vm.FechaActivacion);

                            var PrimeraAmortizacionPendiente = _CreAmortizacionRepository.All.Where(a => a.Activo && a.CreditoId_FK == vm.Id && (a.SaldoPendienteCapital > 0 || a.SaldoPendienteIntereses > 0)).OrderBy(a => a.FechaVencim).FirstOrDefault();
                            if (PrimeraAmortizacionPendiente != null)
                            {
                                FechaMinimaPago = PrimeraAmortizacionPendiente.FechaVencim;
                            }

                            DateTime dt = DateTime.Now;
                            DateTime start = new DateTime(FechaMinimaPago.Year, FechaMinimaPago.Month, FechaMinimaPago.Day, 0, 0, 0);
                            DateTime end = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
                            TimeSpan difference = end - start;
                            ViewBag.Days = difference.Days;

                            EstadoCuenta = Helpers.Credit.CreditHelpers.EstadosCuenta(vm.Id, false, null, string.Empty);


                            break;
                        default:
                            ViewBag.Error = "El crédito tiene estatus " + vm.Credito_Estatus.ToString() + ". No se pueden recibir pagos.";
                            break;
                    }

                }

            }
            else
            {
                if (!string.IsNullOrEmpty(Id) || !string.IsNullOrEmpty(Phone) || !string.IsNullOrEmpty(Credit))
                {
                    ViewBag.Error = "Crédito no encontrado.";
                }
            }
            ViewBag.EstadoCuenta = EstadoCuenta;
            return View(vm);
        }

        [HttpPost]
        public ActionResult CreateRequest(FormCollection form)
        {
            if (form["credito"] == null || form["cantidad"] == null || form["motivo"] == null)
                return RedirectToAction("Index");

            ViewBag.Folio = 0;
            ViewBag.Error = string.Empty;
            ViewBag.Mensaje = string.Empty;
            ViewBag.FolioAutorizacionId = null;
            CreFoliosAutorizacion folio = null;

            try
            {
                if (form["credito"] != null && form["cantidad"] != null && form["motivo"] != null)
                {
                    int CreditoId = Convert.ToInt32(form["credito"].ToString());

                    var credito = _CreCreditoRepository.All.Where(a => a.Id == CreditoId).FirstOrDefault();
                    if (credito != null)
                    {

                        credito.MontoPagoAutorizado = Convert.ToDecimal(form["cantidad"].ToString());
                        credito.VigenciaMontoPagoAutorizado = null;
                        _CreCreditoRepository.Edit(credito);
                        _unitOfWork.Commit();

                        CreCancelacionCredito cancelacion = new CreCancelacionCredito
                        {
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId,
                            CreditoId_FK = CreditoId,
                            IMEI = string.Empty,
                            MotivoCancelacion = form["motivo"].ToString(),
                            INEBack = string.Empty,
                            INEFront = string.Empty
                        };
                        _CreCancelacionCreditoRepository.Add(cancelacion);
                        _unitOfWork.Commit();

                        folio = new CreFoliosAutorizacion
                        {
                            Created_Date = DateTime.Now,
                            Created_User = CurrentUserId,
                            SolicitanteId_FK = CurrentUserId,
                            SolicitudId_FK = cancelacion.Id,
                            EstatusAprobacion = EstatusFolioAutorizacion.Pendiente,
                            Tipo = TipoFolioAutorizacion.PagoAnticipado
                        };
                        _CreFoliosAutorizacionRepository.Add(folio);

                        _unitOfWork.Commit();

                        ViewBag.Mensaje = "Se generó el folio " + folio.Id + " para revisión en mesa de control.";

                    }

                }
            }
            catch (Exception ex)
            {
                LogEx(ex);
                ViewBag.Folio = 0;
                ViewBag.Error = "Se presentó un error inesperado.";
            }

            if (folio != null)
            {
                ViewBag.FolioAutorizacionId = folio.Id.ToString();
            }

            return View();


        }

        #endregion

        #region CancelPayment

        [Authorize(Roles = "Admin, Cre_Pagos")]
        public ActionResult Cancel(int? Id)
        {
            ViewBag.Id = Id;
            Helpers.Credit.CreditKardexVM vm = null;
            if (Id != null) {
                //// Identificar la amortización a la que debe cancelarse el pago
                //var amortizacion = _CreAmortizacionRepository.All.Where(a => Id == Id.Value).FirstOrDefault();
                //if (amortizacion != null)
                //{
                //    // Identficar los registros en PagoAmortizacion 
                //    List<int> amortizacionId = new List<int>();
                //    amortizacionId = _CrePagoAmortizacionRepository.All.Where(a => a.AmortizacionId_FK == Id).Select(a => a.AmortizacionId_FK).ToList();
                //}

                vm = Helpers.Credit.CreditKardex.Info(Id.Value);
                vm.EstadoCuenta = Helpers.Credit.CreditHelpers.EstadosCuenta(Id.Value, false, null, string.Empty);

                //var pago = _CrePagosRepository.All.Where(a => a.Id == Id.Value).FirstOrDefault();
                //if (pago != null)
                //{
                //    List<int> amortizacionId = new List<int>();
                //    amortizacionId = pago.PagosAmortizacion.Where(a => a.PagoId_FK == pago.Id).Select(a => a.AmortizacionId_FK).ToList();
                //    var amortizaciones = _CreAmortizacionRepository.All.Where(a => amortizacionId.Contains(a.Id));

                //    vm = Helpers.Credit.CreditKardex.Info(pago.CreditoId_FK);
                //    vm.EstadoCuenta = Helpers.Credit.CreditHelpers.EstadosCuenta(pago.CreditoId_FK, false, null, string.Empty);
                //}

            }

            return View(vm);
        }

        [HttpPost]
        [Authorize(Roles = "Admin, Cre_Pagos")]
        public ActionResult DoCancel(int PagoId)
        {
            var pago = _CrePagosRepository.All.Where(a => a.Id == PagoId).FirstOrDefault();
            if (pago != null)
            {
                List<int> amortizacionId = new List<int>();
                var pagosAmortizacion = pago.PagosAmortizacion.Where(a => a.PagoId_FK == pago.Id).ToList();
                if (pagosAmortizacion.Count > 0)
                {
                    amortizacionId = pagosAmortizacion.Where(a => a.PagoId_FK == pago.Id).Select(a => a.AmortizacionId_FK).ToList();
                    var amortizaciones = _CreAmortizacionRepository.All.Where(a => amortizacionId.Contains(a.Id)).ToList();

                    foreach(var am in amortizaciones)
                    {
                        am.SaldoPendienteCapital = am.Capital;
                        am.SaldoPendienteIntereses = am.Intereses;
                        am.Activo = true;
                        _CreAmortizacionRepository.Edit(am);
                    }

                    _unitOfWork.Commit();

                    amortizaciones = _CreAmortizacionRepository.All.Where(a => a.CreditoId_FK == pago.CreditoId_FK).ToList();

                    var CapitalPagado = amortizaciones.Sum(a => a.Capital) - amortizaciones.Sum(a => a.SaldoPendienteCapital);
                    var InteresPagado = amortizaciones.Sum(a => a.Intereses) - amortizaciones.Sum(a => a.SaldoPendienteIntereses);

                    var credito = _CreCreditoRepository.All.Where(a => a.Id == pago.CreditoId_FK).FirstOrDefault();
                    if (credito != null)
                    {
                        credito.CapitalPagado = CapitalPagado;
                        credito.InteresPagado = InteresPagado;
                        _CreCreditoRepository.Edit(credito);
                    }

                    _unitOfWork.Commit();

                    foreach (var pa in pagosAmortizacion)
                    {
                        //pa.MontoPago = 0;
                        //pa.FechaPago = new DateTime(1970, 1, 1);
                        _CrePagoAmortizacionRepository.Delete(pa);
                    }

                    _unitOfWork.Commit();

                    _CrePagosRepository.Delete(pago);

                    _unitOfWork.Commit();


                    var x = 0;
                }


            }
            return RedirectToAction("Cancel", new { Id = pago.CreditoId_FK });
        }


        #endregion

        private bool CT_RegisterPayTransaction(int CreditId_FK, int SA_POSId_FK, decimal Monto, int CanalPago, int PagoId)
        {
            bool result = true;

            if (_CreditInfoService.ParamValueBoolean("Operacion", "RegistrarTransacciones") == true)
            {
                try
                {
                    CanalPago _CanalPago = (CanalPago)Enum.Parse(typeof(CanalPago), CanalPago.ToString());
                    var ServiceResponse = _CreditInvoiceService.GenerarTransaccionPagoManual(CreditId_FK, SA_POSId_FK, Monto, _CanalPago, CurrentUserId, PagoId);
                    result = ServiceResponse.Success;
                    if (!result)
                    {
                        Helpers.Credit.CreditPOSHelper.LogError(ServiceResponse.Message, CurrentUserId, CurrentCompanyId, "NC.PagoController.CT_RegisterPayTransaction");
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                    Helpers.Credit.CreditPOSHelper.LogError(ex.Message + ", " + ex.StackTrace, CurrentUserId, CurrentCompanyId, "NC.PagoController.CT_RegisterPayTransaction");
                }
            }

            return result;
        }


        private CreCreditoVM SearchCustomer(string CreditId, string PhoneNumber = "", string CURP = "")
        {
            CreCliente cliente = null;
            CreCredito credito = null;
            CreCreditoVM vm = null;

            int _CreditId = 0;

            if (!string.IsNullOrEmpty(CURP))
            {
                cliente = _CreClienteRepository.GetSingle(a => a.CURP == CURP);
            }
            if (!string.IsNullOrEmpty(PhoneNumber))
            {
                cliente = _CreClienteRepository.GetSingle(a => a.Telefono == PhoneNumber);
            }
            if (!string.IsNullOrEmpty(CreditId))
            {
                _CreditId = Convert.ToInt32(CreditId);
                credito = _CreCreditoRepository.GetSingle(a => a.Id == _CreditId);
            }
            if (credito == null && cliente != null)
            {
                credito = _CreCreditoRepository.GetSingle(a => a.Activo && a.Cliente == cliente);
            }

            if (credito != null)
            {
                vm = new CreCreditoVM(credito);
            }

            return vm;

        }

        private void LogEx(Exception ex)
        {
            CreditPOSHelper.LogError(ex.Message, CurrentUserId, CurrentCompanyId, "Credit.Payment");
        }
    }
}