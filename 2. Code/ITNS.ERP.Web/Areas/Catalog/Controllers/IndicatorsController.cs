using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class IndicatorsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Indicators> _IndicatorsRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public IndicatorsController(
            IEntityBaseRepository<Indicators> IndicatorsRepository
            , IComboBox ComboBoxExtensions
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _IndicatorsRepository = IndicatorsRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        // GET: Catalog/Indicatos
        public ActionResult Index()
        {
            List<IndicatorsVM> vm = new List<IndicatorsVM>();
            var Indicators = _IndicatorsRepository.GetAll();
                if (Indicators != null)
                {
                    foreach(var Indicator in Indicators)
                    {
                        vm.Add(new IndicatorsVM(Indicator));
                    }

                    string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                      + "; Busqueda ; Catalogo  Indicador ;";
                    Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

                }

            return View("Index",vm);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.New + " " + Resource.Indicator;
            ViewBag.Area = _ComboBoxExtensions.GetAreasKPIS();
            return View(new IndicatorsVM() { Active = true });

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IndicatorsVM vm)
        {

            if (ModelState.IsValid)
            {

                Indicators NewIndicator = new Indicators();

                NewIndicator.UpdateIndicators(vm, CurrentUserId, true,CurrentCompanyId);
                _IndicatorsRepository.Add(NewIndicator);
                _unitOfWork.Commit();

                return RedirectToAction("Index");
            }
            ViewBag.Area = _ComboBoxExtensions.GetAreasKPIS();
            ViewBag.Title = Resource.New + " " + Resource.Indicator;
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            IndicatorsVM vm=null;
            try
            {
                var Data = _IndicatorsRepository.GetSingle(a => a.Id == Id);
                if (Data == null)
                    return RedirectToAction("Index");
                vm = new IndicatorsVM(Data);
            }
            catch 
            {
                ModelState.AddModelError("",Resource.AnUnexpectedError);
            }
            ViewBag.Area = _ComboBoxExtensions.GetAreasKPIS();
            ViewBag.Title = Resource.Edit + " " + Resource.Indicator;
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(IndicatorsVM vm)
        {
            try
            {
                Indicators indicators = null;

                if (vm != null && vm.Id != null)
                    indicators = _IndicatorsRepository.GetSingle(a => a.Id == vm.Id);

                if (indicators == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    indicators.UpdateIndicators(vm, CurrentUserId, false,CurrentCompanyId);
                    _IndicatorsRepository.Edit(indicators);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

                
            }
            catch 
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);   
            }
            ViewBag.Title = Resource.Edit + " " + Resource.Indicator;
            ViewBag.Area = _ComboBoxExtensions.GetAreasKPIS();
            return View("Create", vm);

        }
        #endregion

    }
}