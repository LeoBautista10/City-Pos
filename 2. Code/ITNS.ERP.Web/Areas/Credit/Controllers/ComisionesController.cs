using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit;
using ITNS.ERP.Web.ViewModels.Credit;
using ITNS.ERP.Web.ViewModels.Credit.Comisiones;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class ComisionesController : BaseController
    {
        #region Properties
        private readonly IComboBox _ComboBoxExtensions;
        private readonly IEntityBaseRepository<CreConvenioComisionConfig> _CreConvenioComisionConfigRepository;
        private readonly IEntityBaseRepository<CreConvenioComisionTransacciones> _CreConvenioComisionTransaccionesRepository;
        private readonly IEntityBaseRepository<Cre_Socio> _CreSocioRepository;
        private readonly IEntityBaseRepository<CreConvenioComisionConciliacionLog> _CreConvenioComisionConciliacionLogRepository;
        private readonly ICreditInvoiceService _CreditInvoiceService;
        private readonly IConvenioComisionesService _ConvenioComisionesService;


        #endregion

        #region Constructor
        public ComisionesController(
              IEntityBaseRepository<CreConvenioComisionConfig> CreConvenioComisionConfigRepository
            , IEntityBaseRepository<CreConvenioComisionTransacciones> CreConvenioComisionTransaccionesRepository
            , IEntityBaseRepository<Cre_Socio> CreSocioRepository
            , IEntityBaseRepository<CreConvenioComisionConciliacionLog> CreConvenioComisionConciliacionLogRepository
            , IComboBox ComboBoxExtensions
            , IConvenioComisionesService ConvenioComisionesService
            , ICreditInvoiceService CreditInvoiceService
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _CreConvenioComisionConfigRepository = CreConvenioComisionConfigRepository;
            _CreConvenioComisionTransaccionesRepository = CreConvenioComisionTransaccionesRepository;
            _CreSocioRepository = CreSocioRepository;
            _CreConvenioComisionConciliacionLogRepository = CreConvenioComisionConciliacionLogRepository;
            _CreditInvoiceService = CreditInvoiceService;

            _ConvenioComisionesService = ConvenioComisionesService;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions ComisionConfig
        // GET: Credit/Comisiones
        public ActionResult Index()
        {

            ViewBag.Activo = true;
            ViewBag.ConvenioId = 0;
            ViewBag.NombreConvenio = "";
            ViewBag.NombreSocio = "";

            ViewBag.TypeOperacion = Utilities.GetEnumSelectList<TipoOperacionConvenioComisiones>(); ;
            ViewBag.TypeEvento = Utilities.GetEnumSelectList<TipoEventoConvenioComisiones>();
            ViewBag.TypeMonto = Utilities.GetEnumSelectList<TipoMontoConvenioComisiones>();

            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            ViewBag.CreConvenioComisionConfigVM = new CreConvenioComisionConfigCreateVM();
            return View(new List<CreConvenioComisionConfigVM>());
        }
        public ActionResult Index2(int? ConvenioId, int? SocioId)
        {
            if (ConvenioId == null || ConvenioId == 0 || SocioId == null || SocioId == 0)
                return RedirectToAction("Index");

            try
            {
                ViewBag.ConvenioId = ConvenioId;
                ViewBag.SocioId = SocioId;

                ViewBag.Activo = true;

                var ComboBoxExtensions = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
                ViewBag.Convenio = ComboBoxExtensions;
                ViewBag.NombreConvenio = ComboBoxExtensions.FirstOrDefault(x => x.Value == ConvenioId.ToString()).Text;
                ViewBag.NombreSocio = _CreSocioRepository.GetSingle(x => x.Id == SocioId).Name;

                ViewBag.TypeOperacion = Utilities.GetEnumSelectList<TipoOperacionConvenioComisiones>(); ;
                ViewBag.TypeEvento = Utilities.GetEnumSelectList<TipoEventoConvenioComisiones>();
                ViewBag.TypeMonto = Utilities.GetEnumSelectList<TipoMontoConvenioComisiones>();

                ViewBag.CreConvenioComisionConfigVM = new CreConvenioComisionConfigCreateVM();


                var ConvenioComisiones = _CreConvenioComisionConfigRepository
                    .FindBy(x => x.Cre_ConvenioId_FK == ConvenioId && x.Cre_SocioId_FK == SocioId)
                    .AsNoTracking()
                    .ToList()
                    .Select(x => new CreConvenioComisionConfigVM(x));

                return View("Index", ConvenioComisiones);
            }
            catch (Exception)
            {
                return RedirectToAction("Index");
            }

        }

        [HttpPost]
        public ActionResult Index(int? ConvenioId, int? SocioId, TipoOperacionConvenioComisiones? TipoOperacionId, TipoEventoConvenioComisiones? TipoEventoId, TipoMontoConvenioComisiones? TipoMontoId)
        {
            if (ConvenioId == null || SocioId == null)
            { TempData[Resource.Error] = Resource.SelectAgreementPartner; return RedirectToAction("Index"); }

            ViewBag.ConvenioId = ConvenioId;
            ViewBag.SocioId = SocioId;


            var ComboBoxExtensions = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            ViewBag.Convenio = ComboBoxExtensions;
            ViewBag.NombreConvenio = ComboBoxExtensions.FirstOrDefault(x => x.Value == ConvenioId.ToString()).Text;
            ViewBag.NombreSocio = _CreSocioRepository.GetSingle(x => x.Id == SocioId).Name;

            ViewBag.TypeOperacion = Utilities.GetEnumSelectList<TipoOperacionConvenioComisiones>(); ;
            ViewBag.TypeEvento = Utilities.GetEnumSelectList<TipoEventoConvenioComisiones>();
            ViewBag.TypeMonto = Utilities.GetEnumSelectList<TipoMontoConvenioComisiones>();

            ViewBag.CreConvenioComisionConfigVM = new CreConvenioComisionConfigCreateVM();


            var ConvenioComisiones = _CreConvenioComisionConfigRepository
                .FindBy(x => x.Cre_ConvenioId_FK == ConvenioId
                && x.Cre_SocioId_FK == SocioId
                && (!TipoOperacionId.HasValue || x.TipoOperacion == TipoOperacionId)
                && (!TipoEventoId.HasValue || x.TipoEvento == TipoEventoId)
                && (!TipoMontoId.HasValue || x.TipoMonto == TipoMontoId))
                .AsNoTracking()
                .ToList()
                .Select(x => new CreConvenioComisionConfigVM(x));

            return View(ConvenioComisiones);
        }

        [HttpPost]
        public ActionResult Create(CreConvenioComisionConfigCreateVM ComisionConfigVM)
        {
            JsonResultVM result = new JsonResultVM();
            ViewBag.CreConvenioComisionConfigVM = new CreConvenioComisionConfigVM();
            try
            {
                CreConvenioComisionConfig ComisionConfig = new CreConvenioComisionConfig();
                ComisionConfig.AddCreContratosConvenios(ComisionConfigVM, true, CurrentUserId);
                _CreConvenioComisionConfigRepository.Add(ComisionConfig);
                _unitOfWork.Commit();
                result.Estatus = true;
                result.Error = "";

            }
            catch (Exception)
            {
                result.Error = Resource.AnUnexpectedError;
            }

            return Json(result);
        }

        [HttpPost]
        public ActionResult Edit(CreConvenioComisionConfigCreateVM ComisionConfigVM)
        {
            JsonResultVM result = new JsonResultVM();

            var Comision = _CreConvenioComisionConfigRepository.GetSingle(x => x.Id == ComisionConfigVM.Id);
            if (Comision == null)
            {
                return RedirectToAction("Index");
            }
            ViewBag.CreConvenioComisionConfigVM = new CreConvenioComisionConfigVM();
            try
            {
                Comision.AddCreContratosConvenios(ComisionConfigVM, false, CurrentUserId);
                _CreConvenioComisionConfigRepository.Edit(Comision);
                _unitOfWork.Commit();
                result.Estatus = true;
                result.Error = "";

            }
            catch (Exception ex)
            {
                result.Error = Resource.AnUnexpectedError;
            }

            return Json(result);
        }
        public ActionResult ChargeDataEdit(int ComisionId)
        {
            var Comision = _CreConvenioComisionConfigRepository.GetSingle(x => x.Id == ComisionId);
            if (Comision == null)
            {
                return RedirectToAction("Index");
            }

            try
            {
                CreConvenioComisionConfigCreateVM ComisionVM = new CreConvenioComisionConfigCreateVM()
                {
                    Id = Comision.Id,
                    ConvenioId = Comision.Cre_ConvenioId_FK,
                    NombreConvenio = Comision.Cre_Convenio.Name,
                    NombreSocio = Comision.Cre_Socio.Name,
                    TipoOperacion = Comision.TipoOperacion,
                    TipoEvento = Comision.TipoEvento,
                    Descripcion = Comision.Descripcion,
                    TipoMonto = Comision.TipoMonto,
                    Monto = Comision.Monto,
                    Activo = Comision.Activo,
                    SocioId = Comision.Cre_SocioId_FK.Value,

                };
                var jsonData = JsonConvert.SerializeObject(ComisionVM);

                return Json(new JsonResultVM { Estatus = true, Data = jsonData }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception)
            {
                return Json(new JsonResultVM { Estatus = false, Error = Resource.AnUnexpectedError }, JsonRequestBehavior.AllowGet);

            }

        }

        public ActionResult GetSociosForConvenio(int ConvenioId)
        {
            try
            {
                var Socio = _ComboBoxExtensions.GetSocioForConvenio(CurrentCompanyId, true, ConvenioId);
                return Json(Socio);
            }
            catch { return Json(0); }
        }
        #endregion

        #region Actions ComisionTransactions

        public ActionResult Transactions()
        {
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            ViewBag.TypeOperacion = Utilities.GetEnumSelectList<TipoOperacionConvenioComisiones>(); ;
            ViewBag.TypeEvento = Utilities.GetEnumSelectList<TipoEventoConvenioComisiones>();
            ViewBag.TypeMonto = Utilities.GetEnumSelectList<TipoMontoConvenioComisiones>();

            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Transactions";
            ViewBag.ActionMenuOperation = "Detail";
            return View(new List<CreConvenioComisionTransaccionesVM>());
        }

        [HttpPost]
        public ActionResult Transactions(DateTime DateStart, DateTime DateEnd, int? ConvenioId,
            TipoOperacionConvenioComisiones? TypeOperation, TipoEventoConvenioComisiones? TypeEvent,
            TipoMontoConvenioComisiones? TypeAmount, int? CreditoId)
        {
            if (DateStart == null && DateEnd == null)
                return RedirectToAction("Transactions");


            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.TypeOperacion = Utilities.GetEnumSelectList<TipoOperacionConvenioComisiones>(); ;
            ViewBag.TypeEvento = Utilities.GetEnumSelectList<TipoEventoConvenioComisiones>();
            ViewBag.TypeMonto = Utilities.GetEnumSelectList<TipoMontoConvenioComisiones>();

            var ComisionTransacciones = _CreConvenioComisionTransaccionesRepository
                .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date
                && (!ConvenioId.HasValue || x.Cre_ConvenioId_FK == ConvenioId.Value)
                && (!TypeOperation.HasValue || x.TipoOperacion == TypeOperation.Value)
                && (!TypeEvent.HasValue || x.TipoEvento == TypeEvent.Value)
                && (!TypeAmount.HasValue || x.TipoMonto == TypeAmount.Value)
                && (!CreditoId.HasValue || x.Cre_CreditoId_FK == CreditoId.Value))
                .OrderByDescending(x => x.Created_Date)
                .AsNoTracking()
                .ToList()
                .Select(x => new CreConvenioComisionTransaccionesVM(x));



            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Transactions";
            ViewBag.ActionMenuOperation = "Detail";
            return View(ComisionTransacciones);
        }
        #endregion

        #region Actions Test Functions Transactions
        public ActionResult TestFunctionsCommissions()
        {
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.Socio = _CreSocioRepository
            .FindBy(x => x.Cat_CompanyId_FK == CurrentCompanyId)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            })
            .ToList();
            ViewBag.Sucursal = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);


            List<TestFunctionsComisionesVM> TestFunctionsComisiones = new List<TestFunctionsComisionesVM>();
            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionPorEvaluacion });
            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionPorCreditoOtorgado });
            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionPorPagoInicial });
            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionMontoFinanciado });
            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionPagoRecibidoSucursal });
            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionPagoRecibidoFinanciera });

            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionCargoMensual });
            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionSWAP });
            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionPorDevolucion });
            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionPorCancelacion });
            TestFunctionsComisiones.Add(new TestFunctionsComisionesVM { TipoTestFunctionsComisiones = TipoTestFunctionsComisiones.ComisionPorFraude });

            ViewBag.ActionMenuUrl = "/Credit/Comisiones/TestFunctionsCommissions";
            ViewBag.Action = "TestFunctionsCommissions";
            ViewBag.ActionMenuOperation = "Detail";
            return View(TestFunctionsComisiones);
        }

        [HttpPost]
        public ActionResult TestFunctionsCommissions(TipoTestFunctionsComisiones Id, decimal Capital, int ConvenioId, int SocioId, int SucursalId, int CreditoId)
        {

            JsonResultVM result = new JsonResultVM();

            switch (Id)
            {
                case TipoTestFunctionsComisiones.ComisionPorEvaluacion:
                    var CommissionAgreementEvaluation = _ConvenioComisionesService.CommissionAgreementEvaluation(ConvenioId, SocioId, SucursalId, CurrentUserId);
                    if (!CommissionAgreementEvaluation.Success)
                        result.Error = CommissionAgreementEvaluation.Message;

                    break;
                case TipoTestFunctionsComisiones.ComisionPorCreditoOtorgado:
                    var CommissionAgreementGrantedCredit = _ConvenioComisionesService.CommissionForEquipmentSale(CreditoId, CurrentUserId);
                    if (!CommissionAgreementGrantedCredit.Success)
                        result.Error = CommissionAgreementGrantedCredit.Message;
                    break;
                case TipoTestFunctionsComisiones.ComisionPorPagoInicial:
                    var CommissionAgreementInitialPayment = _ConvenioComisionesService.CommissionAgreementInitialPayment(ConvenioId, SocioId, SucursalId, CreditoId, Capital, CurrentUserId);
                    if (!CommissionAgreementInitialPayment.Success)
                        result.Error = CommissionAgreementInitialPayment.Message;
                    break;
                case TipoTestFunctionsComisiones.ComisionMontoFinanciado:
                    var CommissionAgreementFinancedAmount = _ConvenioComisionesService.CommissionAgreementFinancedAmount(ConvenioId, SocioId, SucursalId, CreditoId, Capital, CurrentUserId);
                    if (!CommissionAgreementFinancedAmount.Success)
                        result.Error = CommissionAgreementFinancedAmount.Message;
                    break;
                case TipoTestFunctionsComisiones.ComisionPagoRecibidoSucursal:
                    var CommissionAgreementForReceivedPaymentWarehouse = _ConvenioComisionesService.CommissionAgreementForReceivedPaymentWarehouse(CreditoId, Capital, CurrentUserId);
                    if (!CommissionAgreementForReceivedPaymentWarehouse.Success)
                        result.Error = CommissionAgreementForReceivedPaymentWarehouse.Message;
                    break;

                case TipoTestFunctionsComisiones.ComisionPagoRecibidoFinanciera:
                    var CommissionAgreementForReceivedPaymentFinance = _ConvenioComisionesService.CommissionAgreementForReceivedPaymentFinance(CreditoId, Capital, CurrentUserId);
                    if (!CommissionAgreementForReceivedPaymentFinance.Success)
                        result.Error = CommissionAgreementForReceivedPaymentFinance.Message;
                    break;

                case TipoTestFunctionsComisiones.ComisionCargoMensual:
                    var CommissionAgreementMonthlyCharge = _ConvenioComisionesService.CommissionAgreementMonthlyCharge(ConvenioId, SocioId, SucursalId, CreditoId, CurrentUserId);
                    if (!CommissionAgreementMonthlyCharge.Success)
                        result.Error = CommissionAgreementMonthlyCharge.Message;
                    break;
                case TipoTestFunctionsComisiones.ComisionSWAP:
                    var ComisionConvenioSwap = _ConvenioComisionesService.CommissionAgreementSwap(ConvenioId, SocioId, SucursalId, CreditoId, Capital, CurrentUserId);
                    if (!ComisionConvenioSwap.Success)
                        result.Error = ComisionConvenioSwap.Message;
                    break;
                case TipoTestFunctionsComisiones.ComisionPorDevolucion:
                    var CommissionAgreementRefund = _ConvenioComisionesService.CommissionAgreementRefund(ConvenioId, SocioId, SucursalId, CreditoId, Capital, CurrentUserId);
                    if (!CommissionAgreementRefund.Success)
                        result.Error = CommissionAgreementRefund.Message;
                    break;
                case TipoTestFunctionsComisiones.ComisionPorCancelacion:
                    var CommissionAgreementCancellation = _ConvenioComisionesService.CommissionAgreementCancellation(ConvenioId, SocioId, SucursalId, CreditoId, Capital, CurrentUserId);
                    if (!CommissionAgreementCancellation.Success)
                        result.Error = CommissionAgreementCancellation.Message;
                    break;
                case TipoTestFunctionsComisiones.ComisionPorFraude:
                    var CommissionAgreementFraud = _ConvenioComisionesService.CommissionAgreementFraud(ConvenioId, SocioId, SucursalId, CreditoId, Capital, CurrentUserId);
                    if (!CommissionAgreementFraud.Success)
                        result.Error = CommissionAgreementFraud.Message;
                    break;
                default:
                    break;
            }

            if (!string.IsNullOrWhiteSpace(result.Error))
                return Json(result);

            ViewBag.Errors = result.Error;

            return Json(result = new JsonResultVM { Estatus = true, Error = "" });
        }

        #region Class
        public class TestFunctionsComisionesVM
        {
            public TipoTestFunctionsComisiones TipoTestFunctionsComisiones { get; set; }
        }
        public enum TipoTestFunctionsComisiones
        {
            ComisionPorEvaluacion = 01,
            ComisionPorCreditoOtorgado = 02,
            ComisionPorPagoInicial = 03,
            ComisionMontoFinanciado = 04,
            ComisionPagoRecibidoSucursal = 05,
            ComisionPagoRecibidoFinanciera = 06,
            ComisionCargoMensual = 07,
            ComisionSWAP = 08,
            ComisionPorDevolucion = 09,
            ComisionPorCancelacion = 10,
            ComisionPorFraude = 11,
        }


        #endregion

        #endregion

        #region Actions Comision Reconcile

        public ActionResult Reconcile()
        {
            //_ConvenioComisionesService.ApplyCommissionAgreementMonthlyCharge();

            ViewBag.Socio = GetSociosSelectList(CurrentCompanyId, true);
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.Conciliado = false;

            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Reconcile";
            ViewBag.ActionMenuOperation = "Detail";
            return View();


        }
        public ActionResult ReconcileA(int? SocioId, int? ConvenioId)
        {

            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.Conciliado = false;

            ViewBag.Socio = GetSociosSelectList(CurrentCompanyId, true);
            ViewBag.SocioId = SocioId;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.ConvenioId = ConvenioId;

            var comisiones = _CreConvenioComisionTransaccionesRepository
                .FindBy(x => !x.Conciliado
                && (!SocioId.HasValue || x.Cre_SocioId_FK == SocioId)
                && (!ConvenioId.HasValue || x.Cre_ConvenioId_FK == ConvenioId)
                && x.TipoEvento != TipoEventoConvenioComisiones.CreditoTotal)
                .AsNoTracking()
                .Select(x => new CreConvenioComisionesConciliarDTO
                {
                    FechaCreacion = x.Created_Date,
                    ConvenioId = x.Cre_ConvenioId_FK,
                    Convenio = x.Cre_Convenio.Name,
                    SocioId = x.Cre_SocioId_FK,
                    Socio = x.Cre_Socio.Name,
                    TipoEvento = x.TipoEvento,
                    MontoOperado = x.MontoOperado,
                    UserAutorizaName = x.UserAutorizaConciliacion.Name,
                    UserAutorizaLastName = x.UserAutorizaConciliacion.LastName,
                    FechaConciliacion = x.FechaConciliacion,
                })
                .ToList()
                .GroupBy(x => new { Fecha = x.FechaCreacion.Date, x.ConvenioId, x.SocioId })
                .Select(g => 
                {
                    var First = g.First();
                    var UserAuthorize = $"{First.UserAutorizaName} {First.UserAutorizaLastName}".Trim();
                    string DateAuthorize = First.FechaConciliacion != null
                            ? Utilities.DateFormatViews(g.First(x => x.FechaConciliacion.HasValue).FechaConciliacion.Value)
                            : Resource.NA;

                    return new CreConvenioComisionesConciliarVM
                    {
                        FechaCreacion = g.Key.Fecha.ToString("yyyy-MM-dd"),
                        ConvenioId = First.ConvenioId,
                        Convenio = First.Convenio,
                        SocioId = First.SocioId,
                        Socio = First.Socio,
                        Pago = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado).ToString("C"),
                        Cobro = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado).ToString("C"),
                        Balance = (g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado)
                        - g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado)).ToString("C"),
                        Conciliado = g.Any(x => x.Conciliado),
                        FechaConciliacion = DateAuthorize,
                        UserAutorizaConciliacion = string.IsNullOrWhiteSpace(UserAuthorize)
                        ? Resource.NA
                        : UserAuthorize,
                    };
                })
                .OrderBy(x => DateTime.Parse(x.FechaCreacion))
                .ThenBy(x => x.Convenio)
                .ThenBy(x => x.Socio)
                .ToList();

            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Reconcile";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Reconcile", comisiones);
        }
        public ActionResult ReconcileB()
        {

            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.Conciliado = false;

            ViewBag.Socio = GetSociosSelectList(CurrentCompanyId, true);
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            var comisiones = _CreConvenioComisionTransaccionesRepository
                .FindBy(x => !x.Conciliado && x.TipoEvento != TipoEventoConvenioComisiones.CreditoTotal)
                .AsNoTracking()
                .Select(x => new CreConvenioComisionesConciliarDTO
                {
                    FechaCreacion = x.Created_Date,
                    ConvenioId = x.Cre_ConvenioId_FK,
                    Convenio = x.Cre_Convenio.Name,
                    SocioId = x.Cre_SocioId_FK,
                    Socio = x.Cre_Socio.Name,
                    TipoEvento = x.TipoEvento,
                    MontoOperado = x.MontoOperado,
                    UserAutorizaName = x.UserAutorizaConciliacion.Name,
                    UserAutorizaLastName = x.UserAutorizaConciliacion.LastName,
                    FechaConciliacion = x.FechaConciliacion,
                })
                .ToList()
                .GroupBy(x => new { Fecha = x.FechaCreacion.Date, x.Convenio, x.SocioId })
                .Select(g =>
                {
                    var First = g.First();
                    var UserAuthorize = $"{First.UserAutorizaName} {First.UserAutorizaLastName}".Trim();
                    string DateAuthorize = First.FechaConciliacion != null
                            ? Utilities.DateFormatViews(g.First(x => x.FechaConciliacion.HasValue).FechaConciliacion.Value)
                            : Resource.NA;

                    return new CreConvenioComisionesConciliarVM
                    {
                        FechaCreacion = g.Key.Fecha.ToString("yyyy-MM-dd"),
                        ConvenioId = First.ConvenioId,
                        Convenio = First.Convenio,
                        SocioId = First.SocioId,
                        Socio = First.Socio,
                        Pago = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado).ToString("C"),
                        Cobro = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado).ToString("C"),
                        Balance = (g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado)
                        - g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado)).ToString("C"),
                        Conciliado = g.Any(x => x.Conciliado),
                        FechaConciliacion = DateAuthorize,
                        UserAutorizaConciliacion = string.IsNullOrWhiteSpace(UserAuthorize)
                        ? Resource.NA
                        : UserAuthorize,
                    };
                })
                .OrderBy(x => DateTime.Parse(x.FechaCreacion))
                .ThenBy(x => x.Convenio)
                .ThenBy(x => x.Socio)
                .ToList();

            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Reconcile";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Reconcile", comisiones);
        }

        [HttpPost]
        public ActionResult Reconcile(DateTime DateStart, DateTime DateEnd, int? SocioId, int? ConvenioId, bool Conciliado)
        {
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.Socio = GetSociosSelectList(CurrentCompanyId, true);
            ViewBag.SocioId = SocioId;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.ConvenioId = ConvenioId;

            ViewBag.Conciliado = Conciliado;

            var comisiones = _CreConvenioComisionTransaccionesRepository
                .FindBy(x => x.Conciliado == Conciliado
                && (!SocioId.HasValue || x.Cre_SocioId_FK == SocioId)
                && (!ConvenioId.HasValue || x.Cre_ConvenioId_FK == ConvenioId)
                && DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date
                && x.TipoEvento != TipoEventoConvenioComisiones.CreditoTotal)
                .AsNoTracking()
                .Select(x => new CreConvenioComisionesConciliarDTO
                {
                    FechaCreacion = x.Created_Date,
                    ConvenioId = x.Cre_ConvenioId_FK,
                    Convenio = x.Cre_Convenio.Name,
                    SocioId = x.Cre_SocioId_FK,
                    Socio = x.Cre_Socio.Name,
                    TipoEvento = x.TipoEvento,
                    MontoOperado = x.MontoOperado,
                    UserAutorizaName = x.UserAutorizaConciliacion.Name,
                    UserAutorizaLastName = x.UserAutorizaConciliacion.LastName,
                    FechaConciliacion = x.FechaConciliacion,
                })
                .ToList()
                .GroupBy(x => new { Fecha = x.FechaCreacion.Date, x.ConvenioId, x.SocioId })
                .Select(g =>
                {
                    var First = g.First();
                    var UserAuthorize = $"{First.UserAutorizaName} {First.UserAutorizaLastName}".Trim();
                    string DateAuthorize = First.FechaConciliacion != null
                            ? Utilities.DateFormatViews(g.First(x => x.FechaConciliacion.HasValue).FechaConciliacion.Value)
                            : Resource.NA;

                    return new CreConvenioComisionesConciliarVM
                    {
                        FechaCreacion = g.Key.Fecha.ToString("yyyy-MM-dd"),
                        ConvenioId = First.ConvenioId,
                        Convenio = First.Convenio,
                        SocioId = First.SocioId,
                        Socio = First.Socio,
                        Pago = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado).ToString("C"),
                        Cobro = g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado).ToString("C"),
                        Balance = (g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.CobroServicio).Sum(x => x.MontoOperado)
                        - g.Where(x => x.TipoEvento == TipoEventoConvenioComisiones.PagoComision).Sum(x => x.MontoOperado)).ToString("C"),
                        Conciliado = g.Any(x => x.Conciliado),
                        FechaConciliacion = DateAuthorize,
                        UserAutorizaConciliacion = string.IsNullOrWhiteSpace(UserAuthorize)
                        ? Resource.NA
                        : UserAuthorize,
                    };
                })
                .OrderBy(x => DateTime.Parse(x.FechaCreacion))
                .ThenBy(x => x.Convenio)
                .ThenBy(x => x.Socio)
                .ToList();


            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Reconcile";
            ViewBag.ActionMenuOperation = "Detail";
            return View(comisiones);
        }

        public ActionResult ChargeDataReconcile(string Date, int? SocioId, int? ConvenioId, bool Conciliado)
        {

            if (Date == null || SocioId == null || ConvenioId == null)
                return RedirectToAction("Reconcile");

            try
            {
                DateTime Fecha = DateTime.ParseExact(Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                var ComisionTransacciones = _CreConvenioComisionTransaccionesRepository
                    .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) == Fecha.Date
                    && x.Cre_SocioId_FK == SocioId
                    && x.Cre_ConvenioId_FK == ConvenioId
                    && x.Conciliado == Conciliado
                    && x.TipoEvento != TipoEventoConvenioComisiones.CreditoTotal
                    )
                    .AsNoTracking()
                    .ToList();

                var ComisionTransaccionesVM = new CreConvenioComisionesConciliarChargeTotalVM(ComisionTransacciones);

                return Json(new JsonResultVM { Estatus = true, Data = ComisionTransaccionesVM }, JsonRequestBehavior.AllowGet);


            }
            catch (Exception ex)
            {
                return Json(new JsonResultVM { Estatus = false, Error = Resource.AnUnexpectedError }, JsonRequestBehavior.AllowGet);

            }

        }
        [HttpPost]
        public ActionResult ReconcileTransactions(ReconcileTransactionsVM model)
        {

            if (!model.Ids.Any())
                return RedirectToAction("Reconcile");

            try
            {
                var Transacciones = _CreConvenioComisionTransaccionesRepository
                    .FindBy(x => model.Ids.Contains(x.Id))
                    .ToList();
                Transacciones.ForEach(trx =>
                {
                    trx.Conciliado = true;
                    trx.FechaConciliacion = DateTime.Now;
                    trx.UserAutorizaConciliacionId_FK = CurrentUserId;
                    trx.Modified_Date = DateTime.Now;
                    trx.Modified_User = CurrentUserId;
                });

                CreConvenioComisionConciliacionLog ConvenioComisionConciliacionLog = new CreConvenioComisionConciliacionLog();
                ConvenioComisionConciliacionLog.AddCreConvenioComisionConciliacionLog(
                    $"{Resource.Transaction}Ids:{string.Join(",", model.Ids)}," +
                    $"{Resource.TotalCharge}:{model.TotalCobro}," +
                    $"{Resource.TotalPayment}:{model.TotalPago}," +
                    $"{Resource.Balance}:{model.Balance}," +
                    $"{Resource.Date}:{model.Date}", CurrentUserId);

                _CreConvenioComisionConciliacionLogRepository.Add(ConvenioComisionConciliacionLog);
                _unitOfWork.Commit();
                return Json(new JsonResultVM { Estatus = true });
            }
            catch (Exception)
            {
                return Json(new JsonResultVM { Estatus = false, Error = Resource.AnUnexpectedError });

            }

        }

        #endregion

        #region Action Invoice
        public ActionResult Invoice() //////////////////////////////
        {
            ViewBag.Socio = GetSociosSelectList(CurrentCompanyId, true);
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.Facturado = false;

            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Invoice";
            ViewBag.ActionMenuOperation = "Detail";

            return View();


        }



        public ActionResult InvoicePending()////////////////////////
        {
            if (CurrentCompanyId != 4)
                return RedirectToAction("Invoice");


            DateTime DateStart = DateTime.Now;
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;


            ViewBag.Socio = GetSociosSelectList(CurrentCompanyId, true);
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            var Transacciones = _CreConvenioComisionTransaccionesRepository
                .FindBy(x => x.CreFacturacionSolicitud.Estatus != CreFacturacionEstatus.Generado && TiposOperacionAceptados.Contains(x.TipoOperacion) && x.TipoEvento == TipoEventoConvenioComisiones.CreditoTotal && !x.Cancelada)
                .AsNoTracking()
                .Select(x => new InvoiceDTO
                {
                    Created_Date = x.Created_Date,
                    ConvenioId = x.Cre_ConvenioId_FK,
                    Convenio = x.Cre_Convenio.Name,
                    SocioId = x.Cre_SocioId_FK,
                    Socio = x.Cre_Socio.Name,
                    Revisado = x.Revisado,
                    FechaRevision = x.FechaRevision,
                    UserAutorizaName = x.UserAutorizaRevision.Name,
                    UserAutorizaLastName = x.UserAutorizaRevision.LastName,
                    EstatusFacturacion = x.CreFacturacionSolicitud.Estatus,
                    Cancelada = x.Cancelada
                })
                .ToList()
                .GroupBy(x => new { Fecha = x.Created_Date.Date, x.ConvenioId, x.SocioId })
                .Select(g =>
                {
                    var first = g.First();
                    var nombre = $"{first.UserAutorizaName} {first.UserAutorizaLastName}".Trim();
                    return new InvoiceVM
                    {
                        FechaCreacion = g.Key.Fecha.ToString("yyyy-MM-dd"),
                        ConvenioId = first.ConvenioId,
                        Convenio = first.Convenio,
                        SocioId = first.SocioId,
                        Socio = first.Socio,
                        Revisado = g.All(x => x.Revisado),
                        FechaRevision = g.FirstOrDefault(x => x.FechaRevision.HasValue) != null
                            ? Utilities.DateFormatViews(
                                g.First(x => x.FechaRevision.HasValue).FechaRevision.Value)
                            : Resource.NA,
                        UserAutorizaRevision = string.IsNullOrWhiteSpace(nombre)
                        ? Resource.NA
                        : nombre,
                        EstatusFacturacion =
                        g.All(x => x.EstatusFacturacion != null
                            && x.EstatusFacturacion == CreFacturacionEstatus.Generado)
                            ? CreEstatusFacturacion.Facturadas
                            : g.Any(x => !x.Cancelada && x.EstatusFacturacion != null)
                                ? CreEstatusFacturacion.Pendientes
                                : CreEstatusFacturacion.SinFacturar
                    };
                })
                .OrderBy(x => DateTime.Parse(x.FechaCreacion))
                .ThenBy(x => x.Convenio)
                .ThenBy(x => x.Socio)
                .ToList();

            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Invoice";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Invoice", Transacciones);
        }


        [HttpPost]
        public ActionResult Invoice(DateTime DateStart, DateTime DateEnd, int? SocioId, int? ConvenioId)/////////////////
        {
            if (CurrentCompanyId != 4)
                return RedirectToAction("Invoice");

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.Socio = GetSociosSelectList(CurrentCompanyId, true);
            ViewBag.SocioId = SocioId;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.ConvenioId = ConvenioId;


            var Transacciones = _CreConvenioComisionTransaccionesRepository
                .FindBy(x =>
                    (!SocioId.HasValue || x.Cre_SocioId_FK == SocioId)
                    && (!ConvenioId.HasValue || x.Cre_ConvenioId_FK == ConvenioId)
                    && DbFunctions.TruncateTime(x.Created_Date) >= DateStart.Date
                    && DbFunctions.TruncateTime(x.Created_Date) <= DateEnd.Date
                    && x.TipoEvento == TipoEventoConvenioComisiones.CreditoTotal
                    && TiposOperacionAceptados.Contains(x.TipoOperacion))
                .AsNoTracking()
                .Select(x => new InvoiceDTO
                {
                    Created_Date = x.Created_Date,
                    ConvenioId = x.Cre_ConvenioId_FK,
                    Convenio = x.Cre_Convenio.Name,
                    SocioId = x.Cre_SocioId_FK,
                    Socio = x.Cre_Socio.Name,
                    Revisado = x.Revisado,
                    FechaRevision = x.FechaRevision,
                    UserAutorizaName = x.UserAutorizaRevision.Name,
                    UserAutorizaLastName = x.UserAutorizaRevision.LastName,
                    EstatusFacturacion = x.CreFacturacionSolicitud.Estatus,
                    Cancelada = x.Cancelada

                })
                .ToList()
                .GroupBy(x => new { Fecha = x.Created_Date.Date, x.ConvenioId, x.SocioId })
                .Select(g =>
                {
                    var first = g.First();
                    var nombre = $"{first.UserAutorizaName} {first.UserAutorizaLastName}".Trim();

                    return new InvoiceVM
                    {
                        FechaCreacion = g.Key.Fecha.ToString("yyyy-MM-dd"),
                        ConvenioId = first.ConvenioId,
                        Convenio = first.Convenio,
                        SocioId = first.SocioId,
                        Socio = first.Socio,
                        Revisado = g.All(x => x.Revisado),
                        FechaRevision = g.FirstOrDefault(x => x.FechaRevision.HasValue) != null
                            ? Utilities.DateFormatViews(
                                g.First(x => x.FechaRevision.HasValue).FechaRevision.Value)
                            : Resource.NA,
                        UserAutorizaRevision = string.IsNullOrWhiteSpace(nombre)
                        ? Resource.NA
                        : nombre,
                        EstatusFacturacion =
                        g.Where(x => !x.Cancelada)
                         .All(x => x.EstatusFacturacion == CreFacturacionEstatus.Generado)
                            ? CreEstatusFacturacion.Facturadas
                            : g.Any(x => !x.Cancelada && x.EstatusFacturacion != null)
                                ? CreEstatusFacturacion.Pendientes
                                : CreEstatusFacturacion.SinFacturar
                    };
                })
                .OrderBy(x => DateTime.Parse(x.FechaCreacion))
                .ThenBy(x => x.Convenio)
                .ThenBy(x => x.Socio)
                .ToList();



            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Invoice";
            ViewBag.ActionMenuOperation = "Detail";
            return View(Transacciones);
        }

        public ActionResult ReviewTransactions(string Date, int? PartnerId, int? AgreementId) // ///////
        {
            if (Date == null || PartnerId == null || AgreementId == null)
                return RedirectToAction("Invoice");

            ViewBag.Date = Date;
            ViewBag.SocioId = PartnerId;
            ViewBag.ConvenioId = AgreementId;

            DateTime Fecha = DateTime.ParseExact(Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var Transacciones = _CreConvenioComisionTransaccionesRepository
                .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) == Fecha.Date
                && x.Cre_SocioId_FK == PartnerId
                && x.Cre_ConvenioId_FK == AgreementId
                && x.TipoEvento == TipoEventoConvenioComisiones.CreditoTotal
                && TiposOperacionAceptados.Contains(x.TipoOperacion))
                .AsNoTracking()
                .ToList();

            if (Transacciones == null || !Transacciones.Any())
                return RedirectToAction("Invoice");


            var TransaccionesVM = new ReviewTransactionVM(Transacciones);

            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Invoice";
            ViewBag.ActionMenuOperation = "Detail";

            return View(TransaccionesVM);
        }

        [HttpPost]
        public ActionResult InvoiceTransactions(string Date, int? PartnerId, int? AgreementId)//////////
        {

            if (Date == null || PartnerId == null || AgreementId == null)
                return RedirectToAction("Invoice");

            ViewBag.Date = Date;
            ViewBag.SocioId = PartnerId;
            ViewBag.ConvenioId = AgreementId;

            DateTime Fecha = DateTime.ParseExact(Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var Transacciones = _CreConvenioComisionTransaccionesRepository
                .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) == Fecha.Date
                && x.Cre_SocioId_FK == PartnerId
                && x.Cre_ConvenioId_FK == AgreementId
                && x.TipoEvento == TipoEventoConvenioComisiones.CreditoTotal
                && TiposOperacionAceptados.Contains(x.TipoOperacion))
                .AsNoTracking()
                .ToList();

            if (Transacciones == null || !Transacciones.Any())
                return View();

            var TransaccionesVM = new InvoiceTransactionVM(Transacciones);

            ViewBag.ActionMenuUrl = "/Credit/Comisiones/Invoice";
            ViewBag.ActionMenuOperation = "Detail";

            return View(TransaccionesVM);
        }
        [HttpPost]
        public ActionResult ReviseTransactions(List<int> Ids, string Total, string Date)
        {

            if (!Ids.Any())
                return RedirectToAction("Invoice");

            try
            {
                var Transacciones = _CreConvenioComisionTransaccionesRepository
                    .FindBy(x => Ids.Contains(x.Id))
                    .ToList();
                Transacciones.ForEach(trx =>
                {
                    trx.Revisado = true;
                    trx.FechaRevision = DateTime.Now;
                    trx.UserAutorizaRevisionnId_FK = CurrentUserId;
                    trx.Modified_Date = DateTime.Now;
                    trx.Modified_User = CurrentUserId;
                });

                CreConvenioComisionConciliacionLog TransaccionesVMLog = new CreConvenioComisionConciliacionLog();
                TransaccionesVMLog.AddCreConvenioComisionConciliacionLog(
                    $"{Resource.Transaction}Ids:{string.Join(",", Ids)}," +
                    $"{Resource.Total}:{Total}" +
                   $"{Resource.Date}:{Date}", CurrentUserId);

                _CreConvenioComisionConciliacionLogRepository.Add(TransaccionesVMLog);
                _unitOfWork.Commit();
                return Json(new JsonResultVM { Estatus = true }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new JsonResultVM { Estatus = false, Error = Resource.AnUnexpectedError }, JsonRequestBehavior.AllowGet);

            }

        }

        [HttpPost]
        public ActionResult RequestBilling(List<int> Ids)///
        {
            if (Ids == null || !Ids.Any())
                return Json(new { Estatus = false, Message = Resource.BillingSelectOneTransactionMessage });

            var SolicitudFacturaCT = _CreditInvoiceService.GenerarSolicitudFacturaCT(Ids, CurrentUserId);

            return Json(new { Estatus = SolicitudFacturaCT.Success, Message = SolicitudFacturaCT.Message });
        }

        [HttpPost]
        public ActionResult CancelBilling(List<int> Ids)
        {
            if (Ids == null || !Ids.Any())
                return Json(new { Estatus = false, Message = Resource.CancelSelectOneTransactionMessage });

            var SolicitudFacturaCT = _CreditInvoiceService.GenerarCancelacionFacturaCT(Ids, CurrentUserId);

            return Json(new { Estatus = SolicitudFacturaCT.Success, Message = SolicitudFacturaCT.Message });
        }
        public ActionResult GetExcelInvoiceTransactions(string Date, int? SocioId, int? ConvenioId)
        {
            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add($"{Resource.Status} {Resource.Invoice}", typeof(string));
                dt.Columns.Add($"#{Resource.Transaction2}", typeof(string));
                dt.Columns.Add(Resource.Folio, typeof(string));
                dt.Columns.Add("UUID", typeof(string));
                dt.Columns.Add(Resource.TypeInvoice, typeof(string));
                dt.Columns.Add($"{Resource.Name} {Resource.Document}", typeof(string));
                dt.Columns.Add(Resource.Reference, typeof(string));
                dt.Columns.Add(Resource.Credit, typeof(string));
                dt.Columns.Add(Resource.Transaction2, typeof(string));
                dt.Columns.Add(Resource.Amount, typeof(string));


                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;



                DateTime Fecha = DateTime.ParseExact(Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                var Transacciones = _CreConvenioComisionTransaccionesRepository
                    .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) == Fecha.Date
                    && x.Cre_SocioId_FK == SocioId
                    && x.Cre_ConvenioId_FK == ConvenioId
                    && x.TipoEvento == TipoEventoConvenioComisiones.CreditoTotal
                    && TiposOperacionAceptados.Contains(x.TipoOperacion))
                    .AsNoTracking()
                    .ToList();

                var TransaccionesVM = new InvoiceTransactionVM(Transacciones);

                foreach (var detail in TransaccionesVM.TransaccionesFacturacion)
                {
                    dt.Rows.Add(detail.Estatus,
                        detail.Id,
                        detail.Folio,
                        detail.UUID,
                        string.IsNullOrWhiteSpace(detail.TipoFactura) ? string.Empty : (detail.TipoFactura == "Servicio" ? "Venta" : detail.TipoFactura),
                        detail.NomDocumento,
                        detail.Referencia,
                        detail.CreditoId,
                        detail.Transaccion,
                        detail.Monto);
                }
                string fileName = $"{Resource.Report}_{Resource.Billing}_{Resource.Of2}_{Resource.Transactions}_{DateTime.Now.ToString("yyyy_MM_dd")}";

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));
            }
            catch (Exception e) { return Content("No file name provided"); }
        }


        public ActionResult GetExcelReviewTransactions(string Date, int? SocioId, int? ConvenioId)
        {
            try
            {

                DataTable dt = new DataTable();

                dt.Columns.Add($"{Resource.Status}", typeof(string));
                dt.Columns.Add($"{Resource.Transaction2}", typeof(string));
                dt.Columns.Add(Resource.Amount, typeof(string));


                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;



                DateTime Fecha = DateTime.ParseExact(Date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                var Transacciones = _CreConvenioComisionTransaccionesRepository
                    .FindBy(x => DbFunctions.TruncateTime(x.Created_Date) == Fecha.Date
                    && x.Cre_SocioId_FK == SocioId
                    && x.Cre_ConvenioId_FK == ConvenioId
                    && x.TipoEvento == TipoEventoConvenioComisiones.CreditoTotal
                    && TiposOperacionAceptados.Contains(x.TipoOperacion))
                    .AsNoTracking()
                    .ToList();

                var TransaccionesVM = new ReviewTransactionVM(Transacciones);

                foreach (var detail in TransaccionesVM.TransaccionesRevision)
                {
                    dt.Rows.Add(detail.Revisado ? Resource.Revised : $"{Resource.No} {Resource.Revised}",
                        detail.Transaccion,
                        detail.Monto);
                }
                string fileName = $"{Resource.Report}_{Resource.Review}_{Resource.Of2}_{Resource.Transactions}_{DateTime.Now.ToString("yyyy_MM_dd")}";

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));
            }
            catch (Exception e) { return Content("No file name provided"); }
        }

        #endregion

        private List<SelectListItem> GetSociosSelectList(int CompanyId, bool? Active)
        {
            return _CreSocioRepository
                .FindBy(x => x.Cat_CompanyId_FK == CompanyId &&
                (Active == null || x.Active == Active))
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToList();
        }

        private static readonly TipoOperacionConvenioComisiones[] TiposOperacionAceptados = new[]
        {
            TipoOperacionConvenioComisiones.PorVentaEquipo,
            TipoOperacionConvenioComisiones.RecepcionPagoSucursal,
            TipoOperacionConvenioComisiones.RecepcionPagoFinanciera
        };

        #region PrivateClass
        public class RequestBillingVM
        {
            public int Id { get; set; }
            public TipoOperacionConvenioComisiones TipoOperacion { get; set; }
        }
        public class ReconcileTransactionsVM
        {
            public List<int> Ids { get; set; }
            public decimal TotalCobro { get; set; }
            public decimal TotalPago { get; set; }
            public decimal Balance { get; set; }
            public string Date { get; set; }
        }

        #endregion
    }
}