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
using ITNS.ERP.Web.ViewModels;
using ITNS.ERP.Web.ViewModels.Credit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Credit.Controllers
{
    public class ConvenioeInversionistasController : BaseController
    {
        #region Properties
        private readonly IComboBox _ComboBoxExtensions;
        private readonly IConvenioeInversionistasService _ConvenioeInversionistasService;
        private readonly IEntityBaseRepository<Cre_Convenio> _CreConvenioRepository;
        private readonly IEntityBaseRepository<Cre_Inversionista> _CreInversionistaRepository;
        private readonly IEntityBaseRepository<CreInversionistaEnConvenio> _CreInversionistaEnConvenioRepository;
        private readonly IEntityBaseRepository<CreMovimientosCapitalConvenio> _CreMovimientosCapitalConvenioRepository;
        private readonly IEntityBaseRepository<CreMovimientosCapitalInversionista> _CreMovimientosCapitalInversionistaRepository;
        private readonly IEntityBaseRepository<CreContratosConvenios> _CreContratosConveniosRepository;

        private readonly IContratosService _ContratosService;

        #endregion

        #region Constructor
        public ConvenioeInversionistasController(
              IComboBox ComboBoxExtensions
            , IContratosService ContratosService
            , IConvenioeInversionistasService ConvenioeInversionistasService
            , IEntityBaseRepository<Cre_Convenio> CreConvenioRepository
            , IEntityBaseRepository<Cre_Inversionista> CreInversionistaRepository
            , IEntityBaseRepository<CreInversionistaEnConvenio> CreInversionistaEnConvenioRepository
            , IEntityBaseRepository<CreMovimientosCapitalConvenio> CreMovimientosCapitalConvenioRepository
            , IEntityBaseRepository<CreMovimientosCapitalInversionista> CreMovimientosCapitalInversionistaRepository
            , IEntityBaseRepository<CreContratosConvenios> CreContratosConveniosRepository
            , IUnitOfWork unitOfWork) :base(unitOfWork)
        {
            _ComboBoxExtensions = ComboBoxExtensions;
            _CreInversionistaEnConvenioRepository = CreInversionistaEnConvenioRepository;
            _CreInversionistaRepository = CreInversionistaRepository;
            _CreConvenioRepository = CreConvenioRepository;
            _ConvenioeInversionistasService = ConvenioeInversionistasService;
            _CreMovimientosCapitalConvenioRepository = CreMovimientosCapitalConvenioRepository;
            _CreMovimientosCapitalInversionistaRepository = CreMovimientosCapitalInversionistaRepository;
            _CreContratosConveniosRepository = CreContratosConveniosRepository;

            _ContratosService = ContratosService;
        }
        #endregion

        #region Actions
        // GET: Credit/ConvenioeInversionistas
        public ActionResult Index()
        {

            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.ConvenioId = "$0.00";
            ViewBag.CapitalDisponibleConvenio = "$0.00";
            ViewBag.CapitalConvenioFraude = "$0.00";
            ViewBag.CapitalConvenioEnCreditos = "$0.00";
            ViewBag.CapitalTotalConvenio = "$0.00";
            ViewBag.btnCreate = false;
            ViewBag.ConvenioUpdateVM = new CreConvenioeInversionistaUpdateVM();

            return View(new List<CreConvenioeInversionistaVM>());
        }
        public ActionResult IndexConvenio(int? ConvenioId)
        {

            if (ConvenioId == null)
                return RedirectToAction("Index");

            ViewBag.ConvenioId = ConvenioId;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.btnCreate = true;


            var CreConvenio = _CreInversionistaEnConvenioRepository
                .FindBy(x => x.Cre_ConvenioId_FK == ConvenioId)
                .AsNoTracking()
                .ToList()
                .Select(x => new CreConvenioeInversionistaVM(x, ConvenioId.Value));


            var firstConvenio = CreConvenio.FirstOrDefault();

            if (firstConvenio != null)
            {
                ViewBag.CapitalTotalConvenio = firstConvenio.CapitalTotalConvenio;
                ViewBag.CapitalDisponibleConvenio = firstConvenio.CapitalDisponibleConvenio;
                ViewBag.CapitalConvenioFraude = firstConvenio.CapitalConvenioFraude;
                ViewBag.CapitalConvenioEnCreditos = firstConvenio.CapitalConvenioEnCreditos;
            }
            else
            {
                ViewBag.CapitalTotalConvenio = "$0.00";
                ViewBag.CapitalDisponibleConvenio = "$0.00";
                ViewBag.CapitalConvenioFraude = "$0.00";
                ViewBag.CapitalConvenioEnCreditos = "$0.00";
            }

            return View("Index",CreConvenio);
        }

        [HttpPost]
        public ActionResult Index(int? ConvenioId)
        {
            if (ConvenioId == null)
                return RedirectToAction("Index");

            ViewBag.ConvenioId = ConvenioId;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.btnCreate = true;


            var CreConvenio = _CreInversionistaEnConvenioRepository
                .FindBy(x => x.Cre_ConvenioId_FK == ConvenioId)
                .AsNoTracking()
                .ToList()
                .Select(x => new CreConvenioeInversionistaVM(x,ConvenioId.Value));


            var firstConvenio = CreConvenio.FirstOrDefault();

            if (firstConvenio != null)
            {
                ViewBag.CapitalTotalConvenio = firstConvenio.CapitalTotalConvenio;
                ViewBag.CapitalDisponibleConvenio = firstConvenio.CapitalDisponibleConvenio;
                ViewBag.CapitalConvenioFraude = firstConvenio.CapitalConvenioFraude;
                ViewBag.CapitalConvenioEnCreditos = firstConvenio.CapitalConvenioEnCreditos;
            }
            else
            {
                ViewBag.CapitalTotalConvenio = "$0.00";
                ViewBag.CapitalDisponibleConvenio = "$0.00";
                ViewBag.CapitalConvenioFraude = "$0.00";
                ViewBag.CapitalConvenioEnCreditos = "$0.00";
            }
            return View(CreConvenio);
        }

        public ActionResult Create(int? Id)
        {
            if (Id == 0 || Id == null)
                return RedirectToAction("Index");

            ViewBag.Title =$"{Resource.Investors} {Resource.Available}";
            ViewBag.Action = "Create";
            ViewBag.ConvenioId = Id;



            var InversionistaEnConvenio = _CreInversionistaEnConvenioRepository
                .GetAll()
                .Where(x => x.Cre_ConvenioId_FK == Id)
                .Select(x=>x.Cre_InversionistaId_FK)
                .ToList();

            var ListInversionistas = _CreInversionistaRepository
                .All
                .Where(x => x.Cat_CompanyId_FK == CurrentCompanyId)
                .Where(x=> !InversionistaEnConvenio.Contains(x.Id))
                .ToList()
                .Select(x => new CreInversionitasVM(x, Id.Value))
                .ToList();

            if (ListInversionistas.Count <= 0)
            {
                TempData["ErrorMessage"] = "Todos los inversionistas se han agregado al convenio";
                return RedirectToAction("IndexConvenio", new { ConvenioId = Id });
            }
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            return View("Create", ListInversionistas);
        }

        [HttpPost]
        public ActionResult Create(List<CreInversionitasVM> InversionitasVM)
        {
            ViewBag.Title = $"{Resource.Investors} {Resource.Available}";
            ViewBag.Action = "Create";
            int? ConvenioId = null;
            try
            {
                ConvenioId = InversionitasVM.FirstOrDefault().ConvenioId;

                if (!InversionitasVM.Any(a => a.IsSelected))
                {
                    ViewBag.ConvenioId = ConvenioId;
                    ModelState.AddModelError("", Resource.ThereMustBeAtLeastOneItemSelected);
                    return View("Create", InversionitasVM);
                }
                List<CreInversionistaEnConvenio> ListCreInversionistaEnConvenio = new List<CreInversionistaEnConvenio>();

                var InversionitasIsSelected = InversionitasVM.Where(x => x.IsSelected).ToList();

                foreach (var Inversionista in InversionitasIsSelected)
                {
                    CreInversionistaEnConvenio CreInversionistaEnConvenio = new CreInversionistaEnConvenio()
                    {
                        Cre_ConvenioId_FK = Inversionista.ConvenioId,
                        Cre_InversionistaId_FK = Inversionista.Id,
                        CapitalInversionista = 0,
                        PorcentajeParticipacion = 0,

                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId,
                    };
                    ListCreInversionistaEnConvenio.Add(CreInversionistaEnConvenio);
                }

                _CreInversionistaEnConvenioRepository.AddRange(ListCreInversionistaEnConvenio);
                _unitOfWork.Commit();
                return RedirectToAction("IndexConvenio", new { ConvenioId = ConvenioId });

            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.ConvenioId = ConvenioId;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            return View("Create", InversionitasVM);

        }

        public ActionResult ContributeCapital(int Id)
        {
            ViewBag.Title = Resource.Contribute + " " + Resource.Capital;

            CreConvenioeInversionistaUpdateVM Model = new CreConvenioeInversionistaUpdateVM();
            int? ConvenioId = null;
            try
            {
                var updateConvenio = _CreInversionistaEnConvenioRepository.GetSingle(x => x.Id == Id);
                if (updateConvenio == null)
                    return RedirectToAction("Index");

                ConvenioId = updateConvenio.Cre_ConvenioId_FK;


                Model = new CreConvenioeInversionistaUpdateVM(updateConvenio)
                {
                    Capital = 0,
                };
            }
            catch
            {
                return RedirectToAction("Index");
            }
            ViewBag.ConvenioId = ConvenioId;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.Action = "ContributeCapital";
            return View(Model);
        }



        [HttpPost]
        public ActionResult ContributeCapital(decimal CapitalContribute, int ConvenioeInversionistaId,string Descripcion)
        {
            ConvenioInversionistaResultadoVM result = new ConvenioInversionistaResultadoVM();

            int? ConvenioId = null;
            try
            {

                var updateInversionistaEnConvenio = _CreInversionistaEnConvenioRepository
                    .GetSingle(a => a.Id == ConvenioeInversionistaId);

                if (updateInversionistaEnConvenio == null) 
                {
                    result.Error = $"{Resource.Investor} {Resource.In} {Resource.Agreement} {Resource.NotFound}";
                    return Json(result);
                }
                ConvenioId = updateInversionistaEnConvenio.Cre_ConvenioId_FK;
                if (ModelState.IsValid)
                {

                    updateInversionistaEnConvenio.CapitalInversionista = updateInversionistaEnConvenio.CapitalInversionista + CapitalContribute;

                    if (updateInversionistaEnConvenio.Cre_Convenio.CapitalTotalConvenio == null)
                    {
                        updateInversionistaEnConvenio.Cre_Convenio.CapitalTotalConvenio = CapitalContribute;
                        updateInversionistaEnConvenio.Cre_Convenio.CapitalDisponibleConvenio = CapitalContribute;

                        updateInversionistaEnConvenio.Cre_Convenio.Modified_User = CurrentUserId;
                        updateInversionistaEnConvenio.Cre_Convenio.Modified_Date = DateTime.Now;
                    }
                    else
                    {
                        updateInversionistaEnConvenio.Cre_Convenio.CapitalTotalConvenio = updateInversionistaEnConvenio.Cre_Convenio.CapitalTotalConvenio + CapitalContribute;
                        updateInversionistaEnConvenio.Cre_Convenio.CapitalDisponibleConvenio = updateInversionistaEnConvenio.Cre_Convenio.CapitalDisponibleConvenio + CapitalContribute;

                        updateInversionistaEnConvenio.Cre_Convenio.Modified_User = CurrentUserId;
                        updateInversionistaEnConvenio.Cre_Convenio.Modified_Date = DateTime.Now;
                    }
                    updateInversionistaEnConvenio.Modified_User = CurrentUserId;
                    updateInversionistaEnConvenio.Modified_Date = DateTime.Now;

                    CreMovimientosCapitalInversionista MovimientosCapitalInversionista = new CreMovimientosCapitalInversionista();

                    MovimientosCapitalInversionista.AddMovimientosCapitalInversionistaConvenio(
                        updateInversionistaEnConvenio.Cre_ConvenioId_FK,
                        updateInversionistaEnConvenio.Cre_InversionistaId_FK,
                        TipoMovimientoConvenio.Abono,
                        OrigenMovimientoConvenio.AportacionCapital,
                        CapitalContribute,
                        Descripcion,
                        CurrentUserId);

                    _CreMovimientosCapitalInversionistaRepository.Add(MovimientosCapitalInversionista);
                    _CreInversionistaEnConvenioRepository.Edit(updateInversionistaEnConvenio);
                    _unitOfWork.Commit();
                    _ConvenioeInversionistasService.CalculateParticipation(updateInversionistaEnConvenio.Cre_ConvenioId_FK);
                    SaveContract(updateInversionistaEnConvenio.Cre_ConvenioId_FK);
                    return Json(result = new ConvenioInversionistaResultadoVM { Estatus = true, Error = "" });
                }
            }
            catch { result.Error = Resource.AnUnexpectedError; }
            ViewBag.ConvenioId = ConvenioId;
            return Json(result);
        }

        public ActionResult WithdrawCapital(int Id)
        {
            ViewBag.Title = Resource.Bankwithdrawal + " " + Resource.Capital;

            CreConvenioeInversionistaUpdateVM Model = new CreConvenioeInversionistaUpdateVM();
            int? ConvenioId = null;

            try
            {
                var updateInversionistaEnConvenio = _CreInversionistaEnConvenioRepository.GetSingle(x => x.Id == Id);
                if (updateInversionistaEnConvenio == null)
                    return RedirectToAction("Index");

                ConvenioId = updateInversionistaEnConvenio.Cre_ConvenioId_FK;


                Model = new CreConvenioeInversionistaUpdateVM(updateInversionistaEnConvenio)
                {
                    Capital = 0,
                };
            }
            catch
            {
                return RedirectToAction("Index");
            }

            ViewBag.ConvenioId = ConvenioId;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.Action = "WithdrawCapital";
            return View(Model);
        }

        [HttpPost]
        public ActionResult WithdrawCapital(decimal CapitalContribute, int ConvenioeInversionistaId, string Descripcion)
        {
            ConvenioInversionistaResultadoVM result = new ConvenioInversionistaResultadoVM();
            int? ConvenioId = null;

            try
            {
                var updateConvenio = _CreInversionistaEnConvenioRepository
                    .GetSingle(a => a.Id == ConvenioeInversionistaId);

                if (updateConvenio == null)
                {
                    result.Error = $"{Resource.Investor} {Resource.In} {Resource.Agreement} {Resource.NotFound}";
                    return Json(result);
                }
                ConvenioId = updateConvenio.Cre_ConvenioId_FK;
                if (ModelState.IsValid)
                {
                    //decimal MontoMaximoDisponibleRetirar = updateConvenio.Cre_Convenio.CapitalDisponibleConvenio >= updateConvenio.CapitalInversionista ?
                    //    updateConvenio.CapitalInversionista * (updateConvenio.PorcentajeParticipacion / 100)
                    //    : updateConvenio.Cre_Convenio.CapitalDisponibleConvenio.Value * (updateConvenio.PorcentajeParticipacion / 100);

                    decimal MontoMaximoDisponibleRetirar = Math.Round(updateConvenio.Cre_Convenio.CapitalDisponibleConvenio.Value * (updateConvenio.PorcentajeParticipacion / 100),2);

                    bool CheckMontoMaximoDisponibleRetirar = MontoMaximoDisponibleRetirar < CapitalContribute;
                    if (CheckMontoMaximoDisponibleRetirar)
                    {
                        ViewBag.ConvenioId = updateConvenio.Cre_ConvenioId_FK;
                        result.Error = $"{Resource.MaximumAvailableCapitalAmountToWithdraw}: {MontoMaximoDisponibleRetirar.ToString("C")}";
                        return Json(result);
                    }
                    var CheckCapitalTotalAgreement = _ConvenioeInversionistasService.CheckCapitalTotalAgreement(updateConvenio.Cre_ConvenioId_FK, CapitalContribute);
                    result.Error = CheckCapitalTotalAgreement.Message;

                    if (CheckCapitalTotalAgreement.Success)
                    {
                        var CheckCapitalInvestorAgreement = _ConvenioeInversionistasService.CheckCapitalInvestorAgreement(updateConvenio.Id, CapitalContribute);
                        if (!CheckCapitalInvestorAgreement.Success)
                        {
                            ViewBag.ConvenioId = updateConvenio.Cre_ConvenioId_FK;
                            result.Error = CheckCapitalInvestorAgreement.Message;
                            return Json(result);
                        }
                        updateConvenio.CapitalInversionista = updateConvenio.CapitalInversionista - CapitalContribute;

                        updateConvenio.Cre_Convenio.CapitalTotalConvenio = updateConvenio.Cre_Convenio.CapitalTotalConvenio - CapitalContribute;

                        var CheckCapitalAvailabilityAgreement = _ConvenioeInversionistasService.CheckCapitalAvailabilityAgreement(updateConvenio.Cre_ConvenioId_FK, CapitalContribute);
                        if (!CheckCapitalAvailabilityAgreement.Success)
                        {
                            result.Error = CheckCapitalAvailabilityAgreement.Message;
                            return Json(result);
                        }

                        updateConvenio.Cre_Convenio.CapitalDisponibleConvenio = updateConvenio.Cre_Convenio.CapitalDisponibleConvenio - CapitalContribute;

                        updateConvenio.Modified_User = CurrentUserId;
                        updateConvenio.Modified_Date = DateTime.Now;


                        CreMovimientosCapitalInversionista MovimientosCapitalInversionista = new CreMovimientosCapitalInversionista();

                        MovimientosCapitalInversionista.AddMovimientosCapitalInversionistaConvenio(
                            updateConvenio.Cre_ConvenioId_FK,
                            updateConvenio.Cre_InversionistaId_FK,
                            TipoMovimientoConvenio.Cargo,
                            OrigenMovimientoConvenio.RetiroCapital,
                            CapitalContribute,
                            Descripcion,
                            CurrentUserId);

                        _CreInversionistaEnConvenioRepository.Edit(updateConvenio);
                        _CreMovimientosCapitalInversionistaRepository.Add(MovimientosCapitalInversionista);
                        _unitOfWork.Commit();
                        _ConvenioeInversionistasService.CalculateParticipation(updateConvenio.Cre_ConvenioId_FK);
                        SaveContract(updateConvenio.Cre_ConvenioId_FK);
                        return Json(result = new ConvenioInversionistaResultadoVM {Estatus = true ,Error=""});
                    }
                    else
                    {
                        ViewBag.ConvenioId = updateConvenio.Cre_ConvenioId_FK;
                        return Json(result);
                    }

                }
            }
            catch { result.Error =  Resource.AnUnexpectedError; }
            return Json(result);
        }


        public ActionResult Agreements()
        {
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/Credit/ConvenioeInversionistas/Agreements";
            ViewBag.ActionMenuOperation = "Detail";
            return View(new List<CreConvenioVM>());
        }
        [HttpPost]
        public ActionResult Agreements(int? ConvenioId)
        {
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            var CreConvenio = _CreConvenioRepository
                .FindBy(x => !ConvenioId.HasValue || x.Id == ConvenioId)
                .AsNoTracking()
                .ToList()
                .Select(x => new CreConvenioVM(x));

            ViewBag.ActionMenuUrl = "/Credit/ConvenioeInversionistas/Agreements";
            ViewBag.ActionMenuOperation = "Detail";
            return View(CreConvenio);
        }


        public ActionResult MovementsAgreement()
        {
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/Credit/ConvenioeInversionistas/MovementsAgreement";
            ViewBag.ActionMenuOperation = "Detail";
            return View(new List<CreMovimientosCapitalConvenioVM>());
        }
        [HttpPost]
        public ActionResult MovementsAgreement(int? ConvenioId)
        {
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            var CreMovimientosConvenio = _CreMovimientosCapitalConvenioRepository
                .FindBy(x => !ConvenioId.HasValue || x.Cre_ConvenioId_FK == ConvenioId)
                .OrderByDescending(x => x.Created_Date)
                .AsNoTracking()
                .ToList()
                .Select(x => new CreMovimientosCapitalConvenioVM(x));

            ViewBag.ActionMenuUrl = "/Credit/ConvenioeInversionistas/MovementsAgreement";
            ViewBag.ActionMenuOperation = "Detail";
            return View(CreMovimientosConvenio);
        }

        public ActionResult MovementsInvestor()
        {
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.Inversionista = _ComboBoxExtensions.GetInversionistas(CurrentCompanyId, true);

            ViewBag.ActionMenuUrl = "/Credit/ConvenioeInversionistas/MovementsInvestor";
            ViewBag.ActionMenuOperation = "Detail";
            return View(new List<CreMovimientosCapitalInversionistaVM>());
        }

        [HttpPost]
        public ActionResult MovementsInvestor(int? ConvenioId , int? InversionistaId)
        {
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.Inversionista = _ComboBoxExtensions.GetInversionistas(CurrentCompanyId, true);

            var CreMovimientosInversionistas = _CreMovimientosCapitalInversionistaRepository
                .FindBy(x => (ConvenioId == null || x.Cre_ConvenioId_FK == ConvenioId) &&
                            (InversionistaId == null || x.Cre_InversionistaId_FK == InversionistaId))
                .OrderByDescending(x => x.Created_Date)
                .AsNoTracking()
                .ToList()
                .Select(x => new CreMovimientosCapitalInversionistaVM(x));



            ViewBag.ActionMenuUrl = "/Credit/ConvenioeInversionistas/MovementsInvestor";
            ViewBag.ActionMenuOperation = "Detail";
            return View(CreMovimientosInversionistas);
        }


        
        public ActionResult ContractAgreement(int ConvenioId)
        {
            ViewBag.ConvenioId = ConvenioId;

            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.Inversionista = _ComboBoxExtensions.GetInversionistas(CurrentCompanyId, true);

            var ContratosConvenios = _CreContratosConveniosRepository
                .FindBy(x => x.Cre_ConvenioId_FK == ConvenioId)
                .OrderByDescending(X=>X.Created_Date)
                .AsNoTracking()
                .ToList()
                .Select(x => new CreContratosConveniosVM(x));

            return View(ContratosConvenios);
        }
        public ActionResult ShowPdf(int ID)
        {
            string FullPath = _ContratosService.FullPathContratoConvenio(ID,CurrentCompanyId);
            if (FullPath == null)
            {
                FullPath = "";
            }
            return Json(new { url = FullPath });
        }

        #region Actions Test Functions Transactions
        public ActionResult TestFunctionsAgreement()
        {
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);

            List<TestFunctionsConvenioVM> TestFunctionsConvenio = new List<TestFunctionsConvenioVM>();
            TestFunctionsConvenio.Add(new TestFunctionsConvenioVM { TipoTestFunctionsConvenios = TipoTestFunctionsConvenios.PagoFraude });
            TestFunctionsConvenio.Add(new TestFunctionsConvenioVM { TipoTestFunctionsConvenios = TipoTestFunctionsConvenios.PagoCapital });
            TestFunctionsConvenio.Add(new TestFunctionsConvenioVM { TipoTestFunctionsConvenios = TipoTestFunctionsConvenios.DevolucionCredito });
            TestFunctionsConvenio.Add(new TestFunctionsConvenioVM { TipoTestFunctionsConvenios = TipoTestFunctionsConvenios.OtorgacionCredito });
            TestFunctionsConvenio.Add(new TestFunctionsConvenioVM { TipoTestFunctionsConvenios = TipoTestFunctionsConvenios.CancelacionCredito });
            TestFunctionsConvenio.Add(new TestFunctionsConvenioVM { TipoTestFunctionsConvenios = TipoTestFunctionsConvenios.Fraude });
            ViewBag.ActionMenuUrl = "/Credit/ConvenioeInversionistas/TestFunctionsAgreement";
            ViewBag.Action = "TestFunctionsAgreement";
            ViewBag.ActionMenuOperation = "Detail";
            return View(TestFunctionsConvenio);
        }

        [HttpPost]
        public ActionResult TestFunctionsAgreement(TipoTestFunctionsConvenios Id,decimal Capital,int ConvenioId)
        {
            ConvenioInversionistaResultadoVM result = new ConvenioInversionistaResultadoVM();

            switch (Id)
            {
                case TipoTestFunctionsConvenios.PagoFraude:
                    var PagoFraude = _ConvenioeInversionistasService.PaymentFraud(ConvenioId, Capital, CurrentUserId);
                    if (!PagoFraude.Success)
                    result.Error = PagoFraude.Message;
                    break;
                case TipoTestFunctionsConvenios.PagoCapital:
                    var PagoCapital =  _ConvenioeInversionistasService.PaymentCapital(ConvenioId, Capital, CurrentUserId);
                    if (!PagoCapital.Success)
                    result.Error = PagoCapital.Message;
                    break;
                case TipoTestFunctionsConvenios.DevolucionCredito:
                    var DevolucionCredito = _ConvenioeInversionistasService.ReturnCapitalInCredits(ConvenioId, Capital, CurrentUserId);
                    if (!DevolucionCredito.Success)
                    result.Error = DevolucionCredito.Message;
                    break;
                case TipoTestFunctionsConvenios.OtorgacionCredito:
                    var OtorgacionCredito = _ConvenioeInversionistasService.GrantCapitalInCredits(ConvenioId, Capital, CurrentUserId);
                    if (!OtorgacionCredito.Success)
                    result.Error = OtorgacionCredito.Message;
                    break;
                case TipoTestFunctionsConvenios.CancelacionCredito:
                    var CancelacionCredito = _ConvenioeInversionistasService.CancellationCapitalInCredits(ConvenioId, Capital, CurrentUserId);
                    if (!CancelacionCredito.Success)
                    result.Error = CancelacionCredito.Message;
                    break;
                case TipoTestFunctionsConvenios.Fraude:
                    var Fraude = _ConvenioeInversionistasService.FraudInCredits(ConvenioId, Capital, CurrentUserId);
                    if (!Fraude.Success)
                    result.Error = Fraude.Message;
                    break;
                default:
                    break;
            }

            if (!string.IsNullOrWhiteSpace(result.Error))
                return Json(result);

            ViewBag.Errors = result.Error;

            return Json(result = new ConvenioInversionistaResultadoVM { Estatus = true, Error = "" });
        }
        #endregion

        #endregion

        #region Private
        private void SaveContract(int ConvenioId)
        {
            var Contrato = _ContratosService.ContratoConvenio(ConvenioId, this, "/Areas/Credit/Views/Shared/PDFContratoConvenio.cshtml");
            var RutaArchivos = CreditFolderPaths.ValorParametro("RutaArchivos", "RutaArchivosConvenio");
            RutaArchivos = RutaArchivos.Replace("[CompanyId]", CurrentCompanyId.ToString());
            RutaArchivos = RutaArchivos.Replace("[ConvenioId]", ConvenioId.ToString());
            Directory.CreateDirectory(Server.MapPath(RutaArchivos));
            string fullPath = Server.MapPath(RutaArchivos + $"/{Contrato.NombrePDF}");
            CreditPOSHelper.CopyStream(Contrato.PDFResult.GetPdfStream(), fullPath);
            SaveContractTable(ConvenioId, Contrato.NombrePDF);
        }
        private void SaveContractTable(int ConvenioId, string NombrePDF)
        {
            CreContratosConvenios ContratosConvenios = new CreContratosConvenios();
            ContratosConvenios.AddCreContratosConvenios(NombrePDF, ConvenioId, CurrentUserId);
            _CreContratosConveniosRepository.Add(ContratosConvenios);
            _unitOfWork.Commit();
        }
        #endregion

        #region Class
        public class ConvenioInversionistaResultadoVM
        {
            public bool Estatus { get; set; }
            public string Error { get; set; }
        }
        #endregion 

        #region Private

        #endregion

    }
}