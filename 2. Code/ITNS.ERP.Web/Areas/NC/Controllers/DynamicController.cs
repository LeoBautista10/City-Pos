using FluentValidation;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Credit.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Credit;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.NC;
using ITNS.ERP.Web.Validations.NC;
using ITNS.ERP.Web.ViewModels.NC.Dynamic;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.NC.Controllers
{
    public class DynamicController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Cre_Dinamico> _CreDinamicoRepository;
        private readonly IEntityBaseRepository<Cre_DinamicoBeneficios> _CreDinamicoBeneficiosRepository;
        private readonly IEntityBaseRepository<Cre_DinamicoPuntosRenovacion> _CreDinamicoPuntosRenovacionRepository;
        private readonly IEntityBaseRepository<Cre_DinamicoPuntosCreditos> _CreDinamicoPuntosCreditosRepository;
        private readonly IEntityBaseRepository<Cre_DinamicoPonderacionCliente> _CreDinamicoPonderacionClienteRepository;
        private readonly IEntityBaseRepository<Cre_DinamicoPuntosCliente> _CreDinamicoPuntosClienteRepository;

        private readonly IPonderacionService _PonderacionService;
        private readonly IComboBox _ComboBoxExtensions;

        #endregion

        #region Constructor
        public DynamicController(
              IEntityBaseRepository<Cre_Dinamico> CreDinamicoRepository
            , IEntityBaseRepository<Cre_DinamicoBeneficios> CreDinamicoBeneficiosRepository
            , IEntityBaseRepository<Cre_DinamicoPuntosRenovacion> CreDinamicoPuntosRenovacionRepository
            , IEntityBaseRepository<Cre_DinamicoPuntosCreditos> CreDinamicoPuntosCreditosRepository
            , IEntityBaseRepository<Cre_DinamicoPonderacionCliente> CreDinamicoPonderacionClienteRepository
            , IEntityBaseRepository<Cre_DinamicoPuntosCliente> CreDinamicoPuntosClienteRepository
            , IPonderacionService PonderacionService
            , IComboBox ComboBoxExtensions
            , IUnitOfWork unitOfWork
        ) : base(unitOfWork)
        {
            _CreDinamicoRepository = CreDinamicoRepository;
            _CreDinamicoBeneficiosRepository = CreDinamicoBeneficiosRepository;
            _CreDinamicoPuntosRenovacionRepository = CreDinamicoPuntosRenovacionRepository;
            _CreDinamicoPuntosCreditosRepository = CreDinamicoPuntosCreditosRepository;
            _CreDinamicoPonderacionClienteRepository = CreDinamicoPonderacionClienteRepository;
            _CreDinamicoPuntosClienteRepository = CreDinamicoPuntosClienteRepository;
            _PonderacionService = PonderacionService;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Dynamic
        // GET: NC/Dynamic
        public ActionResult Index()
        {
            ViewBag.Disabled = false;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            return View();
        }

        public ActionResult IndexA(string Redirect, int? ConvenioId, int? SocioId)
        {
            if (!string.IsNullOrWhiteSpace(Redirect))
                return RedirectToAction("Index");

            ViewBag.Disabled = true;

            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            if (ConvenioId == null || ConvenioId == 0 || SocioId == null || SocioId == 0)
            { TempData[Resource.Error] = Resource.SelectAgreementPartner; return RedirectToAction("Index"); }

            ViewBag.SocioId = SocioId;

            DynamicVM Ponderacion = new DynamicVM();
            var DataCreDynamic = _CreDinamicoRepository.FindBy(x => x.Cre_SocioId_FK == SocioId && x.Cre_ConvenioId_FK == ConvenioId).FirstOrDefault();

            if (DataCreDynamic == null)
                _PonderacionService.CreateFullConfigurationPonderacion(ConvenioId.Value, SocioId.Value, CurrentUserId);

            Ponderacion = new DynamicVM(_CreDinamicoRepository.FindBy(x => x.Cre_SocioId_FK == SocioId && x.Cre_ConvenioId_FK == ConvenioId)
                .Include(x => x.Cre_Socio)
                .Include(x => x.Cre_Convenio)
                .FirstOrDefault());


            return View("Index", Ponderacion);
        }

        [HttpPost]
        public ActionResult Index(string Redirect, int? ConvenioId, int? SocioId)
        {
            if (!string.IsNullOrWhiteSpace(Redirect))
                return RedirectToAction("Index");

            ViewBag.Disabled = true;

            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            if (ConvenioId == null || ConvenioId == 0 || SocioId == null || SocioId == 0)
            { TempData[Resource.Error] = Resource.SelectAgreementPartner; return RedirectToAction("Index"); }

            ViewBag.SocioId = SocioId;

            DynamicVM Ponderacion = new DynamicVM();
            var DataCreDynamic = _CreDinamicoRepository.FindBy(x => x.Cre_SocioId_FK == SocioId && x.Cre_ConvenioId_FK == ConvenioId).FirstOrDefault();

            if (DataCreDynamic == null)
                _PonderacionService.CreateFullConfigurationPonderacion(ConvenioId.Value, SocioId.Value, CurrentUserId);

            Ponderacion = new DynamicVM(_CreDinamicoRepository.FindBy(x => x.Cre_SocioId_FK == SocioId && x.Cre_ConvenioId_FK == ConvenioId)
                .Include(x => x.Cre_Socio)
                .Include(x => x.Cre_Convenio)
                .FirstOrDefault());


            return View(Ponderacion);
        }

        [HttpPost]
        public ActionResult SaveDynamic(DynamicVM DynamicVM)
        {
            ViewBag.Disabled = true;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            ViewBag.SocioId = DynamicVM.SocioId;

            if (DynamicVM.Total != 100.00m)
                ModelState.AddModelError("Total", Resource.TotalWeightingIncorrectMessage);


            if (ModelState.IsValid)
            {
                try
                {
                    var DataDynamic = _CreDinamicoRepository.GetSingle(x => x.Id == DynamicVM.Id);
                    DataDynamic.UpdateCreDynamic(DynamicVM, CurrentUserId);
                    _CreDinamicoRepository.Edit(DataDynamic);
                    _unitOfWork.Commit();

                    TempData[Resource.Successful] = Resource.ChangesSuccessfullySaved;
                    return RedirectToAction("IndexA", new { ConvenioId = DynamicVM.ConvenioId, SocioId = DynamicVM.SocioId });

                }
                catch (Exception)
                {
                    TempData[Resource.Error] = Resource.AnUnexpectedError;
                    return View("Index", DynamicVM);
                }
            }
            else { { TempData[Resource.Error] = $"{Resource.InvalidData}"; } }


            return View("Index", DynamicVM);

        }

        #endregion

        #region Benefits
        public ActionResult Benefits()
        {
            ViewBag.Disabled = false;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            return View();
        }
        public ActionResult BenefitsA(string Redirect, int? ConvenioId, int? SocioId)
        {
            if (!string.IsNullOrWhiteSpace(Redirect))
                return RedirectToAction("Benefits");

            ViewBag.Disabled = true;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            if (ConvenioId == null || ConvenioId == 0 || SocioId == null || SocioId == 0)
            { TempData[Resource.Error] = Resource.SelectAgreementPartner; return RedirectToAction("Benefits"); }

            ViewBag.SocioId = SocioId;


            var DataDynamicBenefits = _CreDinamicoBeneficiosRepository
                .FindBy(x => x.Cre_Dinamico.Cre_SocioId_FK == SocioId
                 && x.Cre_Dinamico.Cre_ConvenioId_FK == ConvenioId)
                .AsNoTracking()
                .ToList()
                .Select(x => new DynamicBenefitsVM(x))
                .ToList();

            if (!DataDynamicBenefits.Any())
            { TempData[Resource.Error] = $"{Resource.NoDataFound}"; return RedirectToAction("Benefits"); }


            return View("Benefits", DataDynamicBenefits);
        }
        [HttpPost]
        public ActionResult Benefits(string Redirect, int? ConvenioId, int? SocioId)
        {
            if (!string.IsNullOrWhiteSpace(Redirect))
                return RedirectToAction("Benefits");

            ViewBag.Disabled = true;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            if (ConvenioId == null || ConvenioId == 0 || SocioId == null || SocioId == 0)
            { TempData[Resource.Error] = Resource.SelectAgreementPartner; return RedirectToAction("Benefits"); }

            ViewBag.SocioId = SocioId;


            var DataDynamicBenefits = _CreDinamicoBeneficiosRepository
                .FindBy(x => x.Cre_Dinamico.Cre_SocioId_FK == SocioId
                 && x.Cre_Dinamico.Cre_ConvenioId_FK == ConvenioId)
                .AsNoTracking()
                .ToList()
                .Select(x => new DynamicBenefitsVM(x))
                .ToList();

            if (!DataDynamicBenefits.Any())
            { TempData[Resource.Error] = $"{Resource.NoDataFound}"; return RedirectToAction("Benefits"); }



            return View(DataDynamicBenefits);
        }
        [HttpPost]
        public ActionResult SaveBenefits(List<DynamicBenefitsVM> DynamicBenefitsVM)
        {

            var FisrtDynamicBenefitsVM = DynamicBenefitsVM.FirstOrDefault();
            string zeroValueMessage = Resource.AllValuesAfterZeroMustBeZero;
            string pointsZeroMessage = $"{Resource.MustBe}: 0";

            bool ceroEncontrado = false;

            for (int i = 0; i < DynamicBenefitsVM.Count; i++)
            {
                var valorActual = DynamicBenefitsVM[i].Valor;
                var EngancheActual = DynamicBenefitsVM[i].Enganche;
                var InteresesActual = DynamicBenefitsVM[i].Intereses;

                if (i == 0 && valorActual == 0)
                {
                    ModelState.AddModelError($"[{i}].Valor", Resource.FirstValueCannotBeZero); break;
                }


                if (ceroEncontrado)
                {
                    if (valorActual != 0)
                        ModelState.AddModelError($"[{i}].Valor", zeroValueMessage);
                    if (EngancheActual != 0)
                        ModelState.AddModelError($"[{i}].Enganche", pointsZeroMessage);
                    if (InteresesActual != 0)
                        ModelState.AddModelError($"[{i}].Intereses", pointsZeroMessage);
                }
                else
                {
                    if (i > 0 && valorActual != 0 && valorActual <= DynamicBenefitsVM[i - 1].Valor)
                        ModelState.AddModelError($"[{i}].Valor", $"{Resource.TheValueMustBeGreaterThan} {DynamicBenefitsVM[i - 1].Valor}");

                    if (valorActual == 0)
                        ceroEncontrado = true;

                    if (valorActual == 0 && EngancheActual != 0)
                        ModelState.AddModelError($"[{i}].Enganche", pointsZeroMessage);
                    if (valorActual == 0 && InteresesActual != 0)
                        ModelState.AddModelError($"[{i}].Intereses", pointsZeroMessage);
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var convenioId = FisrtDynamicBenefitsVM.ConvenioId;
                    var socioId = FisrtDynamicBenefitsVM.SocioId;

                    var IdsDynamicBenefitsVM = DynamicBenefitsVM.Select(x => x.Id).ToList();

                    var DataDynamicBenefits = _CreDinamicoBeneficiosRepository
                        .FindBy(x => IdsDynamicBenefitsVM.Contains(x.Id))
                        .ToList();

                    DataDynamicBenefits.UpdateCreDynamicBenefits(DynamicBenefitsVM, CurrentUserId);

                    foreach (var DataDynamicBenefit in DataDynamicBenefits)
                    {
                        _CreDinamicoBeneficiosRepository.Edit(DataDynamicBenefit);
                    }

                    _unitOfWork.Commit();

                    TempData[Resource.Successful] = Resource.ChangesSuccessfullySaved;
                    return RedirectToAction("BenefitsA", new { ConvenioId = FisrtDynamicBenefitsVM.ConvenioId, SocioId = FisrtDynamicBenefitsVM.SocioId });

                }
                catch (Exception ex)
                {
                    TempData[Resource.Error] = Resource.AnUnexpectedError;
                    return View("Benefits", DynamicBenefitsVM);
                }

            }
            else { { TempData[Resource.Error] = $"{Resource.InvalidData}"; } }

            ViewBag.Disabled = true;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true, FisrtDynamicBenefitsVM.ConvenioId);
            ViewBag.SocioId = FisrtDynamicBenefitsVM.SocioId;

            return View("Benefits", DynamicBenefitsVM);

        }

        #endregion

        #region RenewalPoints

        public ActionResult RenewalPoints()
        {
            ViewBag.Disabled = false;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            return View();
        }
        public ActionResult RenewalPointsA(string Redirect, int? ConvenioId, int? SocioId)
        {
            if (!string.IsNullOrWhiteSpace(Redirect))
                return RedirectToAction("RenewalPoints");

            ViewBag.Disabled = true;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            if (ConvenioId == null || ConvenioId == 0 || SocioId == null || SocioId == 0)
            { TempData[Resource.Error] = Resource.SelectAgreementPartner; return RedirectToAction("RenewalPoints"); }

            ViewBag.SocioId = SocioId;


            var DataDynamicRenewalPoints = _CreDinamicoPuntosRenovacionRepository
                .FindBy(x => x.Cre_Dinamico.Cre_SocioId_FK == SocioId
                 && x.Cre_Dinamico.Cre_ConvenioId_FK == ConvenioId)
                .AsNoTracking()
                .ToList()
                .Select(x => new DynamicRenewalPointsVM(x))
                .ToList();

            if (!DataDynamicRenewalPoints.Any())
            { TempData[Resource.Error] = $"{Resource.NoDataFound}"; return RedirectToAction("RenewalPoints"); }



            return View("RenewalPoints", DataDynamicRenewalPoints);
        }

        [HttpPost]
        public ActionResult RenewalPoints(string Redirect, int? ConvenioId, int? SocioId)
        {
            if (!string.IsNullOrWhiteSpace(Redirect))
                return RedirectToAction("RenewalPoints");

            ViewBag.Disabled = true;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            if (ConvenioId == null || ConvenioId == 0 || SocioId == null || SocioId == 0)
            { TempData[Resource.Error] = Resource.SelectAgreementPartner; return RedirectToAction("RenewalPoints"); }

            ViewBag.SocioId = SocioId;


            var DataDynamicRenewalPoints = _CreDinamicoPuntosRenovacionRepository
                .FindBy(x => x.Cre_Dinamico.Cre_SocioId_FK == SocioId
                 && x.Cre_Dinamico.Cre_ConvenioId_FK == ConvenioId)
                .AsNoTracking()
                .ToList()
                .Select(x => new DynamicRenewalPointsVM(x))
                .ToList();

            if (!DataDynamicRenewalPoints.Any())
            { TempData[Resource.Error] = $"{Resource.NoDataFound}"; return RedirectToAction("RenewalPoints"); }



            return View(DataDynamicRenewalPoints);
        }


        [HttpPost]
        public ActionResult SaveRenewalPoints(List<DynamicRenewalPointsVM> DynamicRenewalPointsVM)
        {

            var FisrtDynamicRenewalPointsVM = DynamicRenewalPointsVM.FirstOrDefault();

            string zeroValueMessage = Resource.AllValuesAfterZeroMustBeZero;
            string pointsZeroMessage = $"{Resource.MustBe}: 0";

            bool ceroEncontrado = false;

            for (int i = 0; i < DynamicRenewalPointsVM.Count; i++)
            {
                var valorActual = DynamicRenewalPointsVM[i].Valor;
                var puntosActual = DynamicRenewalPointsVM[i].Puntos;

                if (i == 0 && valorActual == 0)
                {
                    ModelState.AddModelError($"[{i}].Valor", Resource.FirstValueCannotBeZero); break;
                }
                if (ceroEncontrado)
                {
                    if (valorActual != 0)
                        ModelState.AddModelError($"[{i}].Valor", zeroValueMessage);

                    if (puntosActual != 0)
                        ModelState.AddModelError($"[{i}].Puntos", pointsZeroMessage);

                }
                else
                {
                    if (i > 0 && valorActual != 0 && valorActual <= DynamicRenewalPointsVM[i - 1].Valor)
                        ModelState.AddModelError($"[{i}].Valor", $"{Resource.TheValueMustBeGreaterThan} {DynamicRenewalPointsVM[i - 1].Valor}");

                    if (valorActual == 0)
                        ceroEncontrado = true;

                    if (valorActual == 0 && puntosActual != 0)
                        ModelState.AddModelError($"[{i}].Puntos", pointsZeroMessage);

                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var convenioId = FisrtDynamicRenewalPointsVM.ConvenioId;
                    var socioId = FisrtDynamicRenewalPointsVM.SocioId;

                    var IdsDynamicRenewalPointsVM = DynamicRenewalPointsVM.Select(x => x.Id).ToList();

                    var DataRenewalPoints = _CreDinamicoPuntosRenovacionRepository
                        .FindBy(x => IdsDynamicRenewalPointsVM.Contains(x.Id))
                        .ToList();

                    DataRenewalPoints.UpdateCreDynamicRenewalPoints(DynamicRenewalPointsVM, CurrentUserId);

                    foreach (var DataRenewalPoint in DataRenewalPoints)
                    {
                        _CreDinamicoPuntosRenovacionRepository.Edit(DataRenewalPoint);
                    }

                    _unitOfWork.Commit();

                    TempData[Resource.Successful] = Resource.ChangesSuccessfullySaved;
                    return RedirectToAction("RenewalPointsA", new { ConvenioId = FisrtDynamicRenewalPointsVM.ConvenioId, SocioId = FisrtDynamicRenewalPointsVM.SocioId });

                }
                catch (Exception ex)
                {
                    TempData[Resource.Error] = Resource.AnUnexpectedError;
                    return View("RenewalPoints", DynamicRenewalPointsVM);
                }

            }
            else { { TempData[Resource.Error] = $"{Resource.InvalidData}"; } }


            ViewBag.Disabled = true;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true, FisrtDynamicRenewalPointsVM.ConvenioId);
            ViewBag.SocioId = FisrtDynamicRenewalPointsVM.SocioId;

            return View("RenewalPoints", DynamicRenewalPointsVM);

        }
        #endregion

        #region CreditPoints

        public ActionResult CreditPoints()
        {
            ViewBag.Disabled = false;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            return View();
        }

        public ActionResult CreditPointsA(string Redirect, int? ConvenioId, int? SocioId)
        {
            if (!string.IsNullOrWhiteSpace(Redirect))
                return RedirectToAction("CreditPoints");

            ViewBag.Disabled = true;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            if (ConvenioId == null || ConvenioId == 0 || SocioId == null || SocioId == 0)
            { TempData[Resource.Error] = Resource.SelectAgreementPartner; return RedirectToAction("CreditPoints"); }

            ViewBag.SocioId = SocioId;


            var DataDynamicCreditPoints = _CreDinamicoPuntosCreditosRepository
                .FindBy(x => x.Cre_Dinamico.Cre_SocioId_FK == SocioId
                 && x.Cre_Dinamico.Cre_ConvenioId_FK == ConvenioId)
                .AsNoTracking()
                .ToList()
                .Select(x => new DynamicCreditPointsVM(x))
                .ToList();

            if (!DataDynamicCreditPoints.Any())
            { TempData[Resource.Error] = $"{Resource.NoDataFound}"; return RedirectToAction("CreditPoints"); }



            return View("CreditPoints", DataDynamicCreditPoints);
        }

        [HttpPost]
        public ActionResult CreditPoints(string Redirect, int? ConvenioId, int? SocioId)
        {
            if (!string.IsNullOrWhiteSpace(Redirect))
                return RedirectToAction("CreditPoints");

            ViewBag.Disabled = true;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true);
            if (ConvenioId == null || ConvenioId == 0 || SocioId == null || SocioId == 0)
            { TempData[Resource.Error] = Resource.SelectAgreementPartner; return RedirectToAction("CreditPoints"); }

            ViewBag.SocioId = SocioId;


            var DataDynamicCreditPoints = _CreDinamicoPuntosCreditosRepository
                .FindBy(x => x.Cre_Dinamico.Cre_SocioId_FK == SocioId
                 && x.Cre_Dinamico.Cre_ConvenioId_FK == ConvenioId)
                .AsNoTracking()
                .ToList()
                .Select(x => new DynamicCreditPointsVM(x))
                .ToList();

            if (!DataDynamicCreditPoints.Any())
            { TempData[Resource.Error] = $"{Resource.NoDataFound}"; return RedirectToAction("CreditPoints"); }



            return View(DataDynamicCreditPoints);
        }


        [HttpPost]
        public ActionResult SaveCreditPoints(List<DynamicCreditPointsVM> DynamicCreditPointsVM)
        {

            var FisrtDynamicCreditPointsVM = DynamicCreditPointsVM.FirstOrDefault();

            if (ModelState.IsValid)
            {
                try
                {
                    var convenioId = FisrtDynamicCreditPointsVM.ConvenioId;
                    var socioId = FisrtDynamicCreditPointsVM.SocioId;

                    var IdsDynamicCreditPointsVM = DynamicCreditPointsVM.Select(x => x.Id).ToList();

                    var DataCreditPoints = _CreDinamicoPuntosCreditosRepository
                        .FindBy(x => IdsDynamicCreditPointsVM.Contains(x.Id))
                        .ToList();

                    DataCreditPoints.UpdateCreDynamicCreditPoints(DynamicCreditPointsVM, CurrentUserId);

                    foreach (var DataCreditPoint in DataCreditPoints)
                    {
                        _CreDinamicoPuntosCreditosRepository.Edit(DataCreditPoint);
                    }

                    _unitOfWork.Commit();

                    TempData[Resource.Successful] = Resource.ChangesSuccessfullySaved;
                    return RedirectToAction("CreditPointsA", new { ConvenioId = FisrtDynamicCreditPointsVM.ConvenioId, SocioId = FisrtDynamicCreditPointsVM.SocioId });

                }
                catch (Exception ex)
                {
                    TempData[Resource.Error] = Resource.AnUnexpectedError;
                    return View("CreditPoints", DynamicCreditPointsVM);
                }

            }
            else { { TempData[Resource.Error] = $"{Resource.InvalidData}"; } }


            ViewBag.Disabled = true;
            ViewBag.Convenio = _ComboBoxExtensions.GetConvenios(CurrentCompanyId, true, FisrtDynamicCreditPointsVM.ConvenioId);
            ViewBag.SocioId = FisrtDynamicCreditPointsVM.SocioId;

            return View("CreditPoints", DynamicCreditPointsVM);

        }
        #endregion

        #region ClientWeighting

        public ActionResult ClientWeighting()
        {

            var DataClientWeightingts = _CreDinamicoPonderacionClienteRepository
                .All
                .AsNoTracking()
                .ToList()
                .Select(x => new DynamicClientWeightingVM(x))
                .ToList();

            if (!DataClientWeightingts.Any())
            { TempData[Resource.Error] = $"{Resource.NoDataFound}"; return View(); }

            return View(DataClientWeightingts);
        }


        [HttpPost]
        public ActionResult SaveClientWeighting(List<DynamicClientWeightingVM> DynamiClientWeightingsVM)
        {

            var FisrtDynamiClientWeightingsVM = DynamiClientWeightingsVM.FirstOrDefault();

            if (FisrtDynamiClientWeightingsVM.TotalPonderacion != 100.00m)
                ModelState.AddModelError("[" + 0 + "].TotalPonderacion", Resource.TotalWeightingIncorrectMessage);

            if (ModelState.IsValid)
            {
                try
                {


                    var IdsDynamiClientWeightingsVM = DynamiClientWeightingsVM.Select(x => x.Id).ToList();

                    var DataClientWeightings = _CreDinamicoPonderacionClienteRepository
                        .FindBy(x => IdsDynamiClientWeightingsVM.Contains(x.Id))
                        .ToList();

                    DataClientWeightings.UpdateDynamicClientWeighting(DynamiClientWeightingsVM, CurrentUserId);

                    foreach (var DataClientWeighting in DataClientWeightings)
                    {
                        _CreDinamicoPonderacionClienteRepository.Edit(DataClientWeighting);
                    }

                    _unitOfWork.Commit();

                    TempData[Resource.Successful] = Resource.ChangesSuccessfullySaved;
                    return RedirectToAction("ClientWeighting");

                }
                catch (Exception)
                {
                    TempData[Resource.Error] = Resource.AnUnexpectedError;
                    return View("ClientWeighting", DynamiClientWeightingsVM);
                }

            }
            else { { TempData[Resource.Error] = $"{Resource.InvalidData}"; } }

            return View("ClientWeighting", DynamiClientWeightingsVM);

        }
        #endregion

        #region ClientPoints

        public ActionResult ClientPoints()
        {
            ViewBag.Disabled = false;
            ViewBag.Criterio = Utilities.GetEnumSelectList<CriterioEvaluacionCliente>();
            return View();
        }
        public ActionResult ClientPointsA(string Redirect, CriterioEvaluacionCliente? CriterioId)
        {
            if (!string.IsNullOrWhiteSpace(Redirect))
                return RedirectToAction("ClientPoints");

            ModelState.Clear();

            ViewBag.Disabled = true;
            ViewBag.Criterio = Utilities.GetEnumSelectList<CriterioEvaluacionCliente>(CriterioId);


            var criteriosConRangos = new List<CriterioEvaluacionCliente>
            {
                CriterioEvaluacionCliente.Edad,
                CriterioEvaluacionCliente.IngresosSemanal,
                CriterioEvaluacionCliente.AntiguedadLaboral
            };

            var DataClientPoints = _CreDinamicoPuntosClienteRepository
                .FindBy(x => !CriterioId.HasValue || x.Cre_PonderacionCliente.Tipo == CriterioId)
                .AsNoTracking()
                .GroupBy(x => x.Cre_PonderacionCliente.Tipo)
                .ToList()
                .Select(g => new DynamicClientPointsGroupVM
                {
                    Criterio = g.Key,
                    CriterioValor = (int)g.Key,
                    CriterioNombre = Utilities.GetDisplayName(g.Key),

                    IsRango = criteriosConRangos.Contains(g.Key),
                    TipoDato = g.FirstOrDefault().TipoValor.ToString(),
                    Items = g.Select(x => new DynamicClientPointsVM(x)).ToList()
                })
                .ToList();

            if (!DataClientPoints.Any())
            { TempData[Resource.Error] = $"{Resource.NoDataFound}"; return RedirectToAction("ClientPoints"); }



            return View("ClientPoints",DataClientPoints);
        }


        [HttpPost]
        public ActionResult ClientPoints(string Redirect, CriterioEvaluacionCliente? CriterioId)
        {
            if (!string.IsNullOrWhiteSpace(Redirect))
                return RedirectToAction("ClientPoints");

            ViewBag.Disabled = true;
            ViewBag.Criterio = Utilities.GetEnumSelectList<CriterioEvaluacionCliente>();


            var criteriosConRangos = new List<CriterioEvaluacionCliente>
            {
                CriterioEvaluacionCliente.Edad,
                CriterioEvaluacionCliente.IngresosSemanal,
                CriterioEvaluacionCliente.AntiguedadLaboral
            };

            var DataClientPoints = _CreDinamicoPuntosClienteRepository
                .FindBy(x => !CriterioId.HasValue || x.Cre_PonderacionCliente.Tipo == CriterioId)
                .AsNoTracking()
                .GroupBy(x => x.Cre_PonderacionCliente.Tipo)
                .ToList()
                .Select(g => new DynamicClientPointsGroupVM
                {
                    Criterio = g.Key,
                    CriterioValor = (int)g.Key,
                    CriterioNombre = Utilities.GetDisplayName(g.Key),

                    IsRango = criteriosConRangos.Contains(g.Key),
                    TipoDato = g.FirstOrDefault().TipoValor.ToString(),
                    Items = g.Select(x => new DynamicClientPointsVM(x)).ToList()
                })
                .ToList();

            if (!DataClientPoints.Any())
            { TempData[Resource.Error] = $"{Resource.NoDataFound}"; return RedirectToAction("ClientPoints"); }



            return View(DataClientPoints);
        }


        [HttpPost]
        public ActionResult SaveClientPoints(List<DynamicClientPointsGroupVM> DynamicClientPointsGroupVM, CriterioEvaluacionCliente? CriterioId)
        {

            ViewBag.Criterio = Utilities.GetEnumSelectList<CriterioEvaluacionCliente>(CriterioId);
            ViewBag.Disabled = true;


            string zeroValueMessage = Resource.AllValuesAfterZeroMustBeZero;
            string pointsZeroMessage = $"{Resource.MustBe}: 0";


            for (int g = 0; g < DynamicClientPointsGroupVM.Count; g++)
            {
                var grupo = DynamicClientPointsGroupVM[g];

                switch (grupo.TipoDato?.ToLower())
                {
                    case "int":
                        ValidateIntGroup(grupo, g);
                        break;

                    case "decimal":
                        ValidateDecimalGroup(grupo, g);
                        break;

                    case "string":
                        ValidateStringGroup(grupo, g);
                        break;

                }
            }
            if (ModelState.IsValid)
            {
                try
                {
                    var IdsDynamicClientPointsGroupVM = DynamicClientPointsGroupVM
                        .SelectMany(x => x.Items)
                        .Select(item => item.Id)
                        .ToList();

                    var DataClientPoints = _CreDinamicoPuntosClienteRepository
                        .FindBy(x => IdsDynamicClientPointsGroupVM.Contains(x.Id))
                        .ToList();

                    DataClientPoints.UpdateDynamicClientPoints(DynamicClientPointsGroupVM.SelectMany(x => x.Items).ToList(), CurrentUserId);

                    foreach (var DataClientPoint in DataClientPoints)
                    {
                        _CreDinamicoPuntosClienteRepository.Edit(DataClientPoint);
                    }

                    _unitOfWork.Commit();

                    TempData[Resource.Successful] = Resource.ChangesSuccessfullySaved;
                    return RedirectToAction("ClientPointsA", new { CriterioId = CriterioId});
                }
                catch (Exception ex)
                {
                    TempData[Resource.Error] = Resource.AnUnexpectedError;
                    return View("ClientPoints", DynamicClientPointsGroupVM);
                }

            }
            else { { TempData[Resource.Error] = $"{Resource.InvalidData}"; } }


            ViewBag.Disabled = true;
            return View("ClientPoints", DynamicClientPointsGroupVM);

        }
        #endregion

        #region Privates
        private void ValidateIntGroup(DynamicClientPointsGroupVM grupo, int groupIndex)
        {
            string pointsZeroMessage = $"{Resource.MustBe}: 0";
            bool valorAnteriorVacio = false; 

            for (int i = 0; i < grupo.Items.Count; i++)
            {
                var item = grupo.Items[i];
                decimal valorActual;

                
                if (i == 0 && grupo.Criterio != CriterioEvaluacionCliente.DependientesEconomicos)
                {
                    if (string.IsNullOrWhiteSpace(item.Valor))
                    {
                        ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", $"{Resource.FirstValueCannotBeZero} o {Resource.Empty}");
                        break;
                    }

                    if (!decimal.TryParse(item.Valor.Trim(), out valorActual) || valorActual == 0)
                    {
                        ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", $"{Resource.FirstValueCannotBeZero} o {Resource.Empty}");
                        break;
                    }
                }
                else
                {
                    if (valorAnteriorVacio)
                    {
                        if (!string.IsNullOrWhiteSpace(item.Valor))
                            ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", Resource.AllValuesAfterAnEmptyFieldMustRemainEmpty);

                        var puntosActual = item.Puntos ?? 0;
                        if (puntosActual != 0)
                            ModelState.AddModelError($"[{groupIndex}].Items[{i}].Puntos", pointsZeroMessage);

                        continue;
                    }

                    if (!decimal.TryParse(item.Valor?.Trim(), out valorActual))
                    {
                        if (string.IsNullOrWhiteSpace(item.Valor))
                        {
                            valorAnteriorVacio = true;

                            var puntosActual = item.Puntos ?? 0;
                            if (puntosActual != 0)
                                ModelState.AddModelError($"[{groupIndex}].Items[{i}].Puntos", pointsZeroMessage);

                            continue;
                        }

                        ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", Resource.TheValueIsNotValid);
                        continue;
                    }
                }


                if (i > 0 && !valorAnteriorVacio)
                {
                    decimal valorAnterior;
                    if (decimal.TryParse(grupo.Items[i - 1].Valor?.Trim(), out valorAnterior))
                    {
                        if (valorActual <= valorAnterior)
                            ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", $"{Resource.TheValueMustBeGreaterThan} {valorAnterior}");
                    }
                }
            }
        }

        private void ValidateDecimalGroup(DynamicClientPointsGroupVM grupo, int groupIndex)
        {
            string pointsZeroMessage = $"{Resource.MustBe}: 0";
            bool valorAnteriorVacio = false; 

            for (int i = 0; i < grupo.Items.Count; i++)
            {
                var item = grupo.Items[i];
                decimal valorActual;

                if (i == 0)
                {
                    if (string.IsNullOrWhiteSpace(item.Valor))
                    {
                        ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", $"{Resource.FirstValueCannotBeZero} o {Resource.Empty}");
                        break;
                    }

                    if (!decimal.TryParse(item.Valor.Trim(), out valorActual) || valorActual == 0m)
                    {
                        ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", $"{Resource.FirstValueCannotBeZero} o {Resource.Empty}");
                        break;
                    }
                }
                else
                {
                    if (valorAnteriorVacio)
                    {
                        if (!string.IsNullOrWhiteSpace(item.Valor))
                            ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", Resource.AllValuesAfterAnEmptyFieldMustRemainEmpty);

                        var puntosActual = item.Puntos ?? 0;
                        if (puntosActual != 0)
                            ModelState.AddModelError($"[{groupIndex}].Items[{i}].Puntos", pointsZeroMessage);

                        continue;
                    }

                    if (!decimal.TryParse(item.Valor?.Trim(), out valorActual))
                    {
                        if (string.IsNullOrWhiteSpace(item.Valor))
                        {
                            valorAnteriorVacio = true;

                            var puntosActual = item.Puntos ?? 0;
                            if (puntosActual != 0)
                                ModelState.AddModelError($"[{groupIndex}].Items[{i}].Puntos", pointsZeroMessage);

                            continue;
                        }

                        ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", Resource.TheValueIsNotValid);
                        continue;
                    }
                }

                if (i > 0 && !valorAnteriorVacio)
                {
                    decimal valorAnterior;
                    if (decimal.TryParse(grupo.Items[i - 1].Valor?.Trim(), out valorAnterior))
                    {
                        if (valorActual <= valorAnterior)
                            ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", $"{Resource.TheValueMustBeGreaterThan} {valorAnterior}");
                    }
                }
            }
        }
        private void ValidateStringGroup(DynamicClientPointsGroupVM grupo, int groupIndex)
        {
            string EmptyValueMessage = Resource.AllValuesAfterAnEmptyFieldMustRemainEmpty;
            string pointsZeroMessage = $"{Resource.MustBe}: 0";
            bool nullEncontrado = false;

            for (int i = 0; i < grupo.Items.Count; i++)
            {
                var item = grupo.Items[i];
                var valorActual = item.Valor?.Trim(); 
                var puntosActual = item.Puntos ?? 0;

                if (i == 0 && string.IsNullOrEmpty(valorActual))
                {
                    ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", Resource.TheFirstValueCannotBeEmpty);
                    break;
                }

                if (nullEncontrado)
                {
                    if (!string.IsNullOrEmpty(valorActual))
                        ModelState.AddModelError($"[{groupIndex}].Items[{i}].Valor", EmptyValueMessage);

                    if (puntosActual != 0)
                        ModelState.AddModelError($"[{groupIndex}].Items[{i}].Puntos", pointsZeroMessage);
                }
                else
                {
                    if (string.IsNullOrEmpty(valorActual))
                        nullEncontrado = true;

                    if (string.IsNullOrEmpty(valorActual) && puntosActual != 0)
                        ModelState.AddModelError($"[{groupIndex}].Items[{i}].Puntos", pointsZeroMessage);
                }
            }
        }
        #endregion

        public ActionResult GetSociosForConvenio(int ConvenioId)
        {
            try
            {
                var Socio = _ComboBoxExtensions.GetSocioForConvenio(CurrentCompanyId, true, ConvenioId);

                return Json(Socio);
            }
            catch { return Json(0); }
        }
    }

}