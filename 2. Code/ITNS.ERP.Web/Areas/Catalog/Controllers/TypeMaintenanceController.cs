using ITNS.ERP.Controllers;

using ITNS.ERP.Data.Extensions.Catalog;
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
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class TypeMaintenanceController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<TypeMaintenance> _TypeMaintenanceRepository;
        #endregion

        #region Constructor
        public TypeMaintenanceController(IEntityBaseRepository<TypeMaintenance> TypeMaintenanceRepository,
            IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _TypeMaintenanceRepository = TypeMaintenanceRepository;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> List = new List<GenericCatalogVM>();
            try
            {
                var Data = _TypeMaintenanceRepository.GetAll();
                foreach (var item in Data)
                    List.Add(new GenericCatalogVM(item));
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.actionmenuurl = "/Catalog/TypeMaintenance/index";

            return View(List);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.TypeMaintenance;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/TypeMaintenance/index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

     

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.TypeMaintenance;
            try
            {
                if (_TypeMaintenanceRepository.CodeExists(vm.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    TypeMaintenance NewTypeMaintenance = new TypeMaintenance();
                    NewTypeMaintenance.UpdateTypeMaintenance(vm, CurrentUserId, true);
                    _TypeMaintenanceRepository.Add(NewTypeMaintenance);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/TypeMaintenance/index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            var UpdateTypeMaintenance = _TypeMaintenanceRepository.GetSingle(a => a.Id == Id);
            if (UpdateTypeMaintenance == null)
                return RedirectToAction("Index");

            GenericCatalogVM vm = new GenericCatalogVM(UpdateTypeMaintenance);
            ViewBag.Title = Resource.Edit + " " + Resource.TypeMaintenance + ": " + vm.Name;

            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/TypeMaintenance/index";
            ViewBag.ActionMenuUrl = "/Catalog/TypeMaintenance/index";

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.TypeMaintenance + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var UpdateTypeMaintenance = _TypeMaintenanceRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (UpdateTypeMaintenance == null)
                    return RedirectToAction("Index");

                if (_TypeMaintenanceRepository.CodeExists(vm.Code, vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateTypeMaintenance.UpdateTypeMaintenance(vm, CurrentUserId, false);
                    _TypeMaintenanceRepository.Edit(UpdateTypeMaintenance);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionView = "/Catalog/TypeMaintenance/index";
            ViewBag.ActionMenuUrl = "/Catalog/TypeMaintenance/index";

            return View("Create", vm);
        }
        #endregion
    }
}