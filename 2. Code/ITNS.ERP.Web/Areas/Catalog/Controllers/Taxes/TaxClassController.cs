using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.ViewModels.Catalog.Taxes;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Data.Extensions.Catalog;
using System;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Taxes
{
    public class TaxClassController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<TaxClass> _TaxClassRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public TaxClassController(
            IEntityBaseRepository<TaxClass> TaxClassRepository,
            IComboBox ComboBoxExtensions,
            IUnitOfWork _UnitofWork) : base(_UnitofWork) 
        {
            _TaxClassRepository = TaxClassRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        // GET: Catalog/TaxClass
        public ActionResult Index()
        {
            ICollection<TaxClassVM> TC_List = new List<TaxClassVM>();

            try
            {
                var Data = _TaxClassRepository.GetAll();
                foreach (var item in Data)
                {
                    TC_List.Add(new TaxClassVM(item));

                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Busqueda ; Catalogo TaxClass;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            //ViewBag.ActionMenuUrl = "Catalog/TaxClass/Index";
            //ViewBag.ActionMenuOperation = "Detail";

            return View("Index", TC_List);
        }

        public ActionResult Create()
        {
            ViewBag.Title = ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.TaxClass;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/TaxClass/Create";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TaxClassVM vm)
        {
            ViewBag.Title = ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.TaxClass;

            try
            {
                if (_TaxClassRepository.CodeExists(vm.Code, null))
                    ModelState.AddModelError("", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    TaxClass newTaxClass = new TaxClass();
                    newTaxClass.UpdateTaxClass(vm, CurrentUserId, true);
                    _TaxClassRepository.Add(newTaxClass);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/TaxClass/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            var updateTaxClassRep = _TaxClassRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (updateTaxClassRep == null)
                return RedirectToAction("Index");

            TaxClassVM vm = new TaxClassVM(updateTaxClassRep);
            ViewBag.Title = Resource.Edit + " " + Resource.TaxClass + ": " + vm.Name;

            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/TaxClass/Index";
            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TaxClassVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.TaxClass + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateTaxClassRep = _TaxClassRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                if (updateTaxClassRep == null)
                    return RedirectToAction("Index");

                if (_TaxClassRepository.CodeExists(vm.Code, vm.Id))
                    ModelState.AddModelError("", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateTaxClassRep.UpdateTaxClass(vm, CurrentUserId, false);
                    _TaxClassRepository.Edit(updateTaxClassRep);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.ActionView = "/Catalog/TaxClass/Index";
            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";

            return View("Create", vm);
        }
        #endregion
    }
}