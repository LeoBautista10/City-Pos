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
    public class ObjectMaintenanceController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<ObjectMaintenance> _ObjectMaintenanceRepository;
        #endregion

        #region Constructor
        public ObjectMaintenanceController(IEntityBaseRepository<ObjectMaintenance> ObjectMaintenanceRepository,
            IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _ObjectMaintenanceRepository = ObjectMaintenanceRepository;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> List = new List<GenericCatalogVM>();
            try
            {
                var Data = _ObjectMaintenanceRepository.GetAll();
                foreach (var item in Data)
                   List.Add(new GenericCatalogVM(item));
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.actionmenuurl = "/Catalog/ObjectMaintenance/index";

            return View( List);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.ObjectMaintenance;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/ObjectMaintenance/Create";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

    

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.ObjectMaintenance;
            try
            {
                if (_ObjectMaintenanceRepository.CodeExists(vm.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    ObjectMaintenance NewObjectMaintenance = new ObjectMaintenance();
                    NewObjectMaintenance.UpdateObjectMaintenance(vm, CurrentUserId, true);
                    _ObjectMaintenanceRepository.Add(NewObjectMaintenance);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/ObjectMaintenance/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            var UpdateObjectMaintenance = _ObjectMaintenanceRepository.GetSingle(a => a.Id == Id);
            if (UpdateObjectMaintenance == null)
                return RedirectToAction("Index");

            GenericCatalogVM vm = new GenericCatalogVM(UpdateObjectMaintenance);
            ViewBag.Title = Resource.Edit + " " + Resource.ObjectMaintenance + ": " + vm.Name;

            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/ObjectMaintenance/Index";
            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.ObjectMaintenance + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var UpdateObjectMaintenance = _ObjectMaintenanceRepository.GetSingle(a => a.Id == vm.Id);
                if (UpdateObjectMaintenance == null)
                    return RedirectToAction("Index");

                if (_ObjectMaintenanceRepository.CodeExists(vm.Code, vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateObjectMaintenance.UpdateObjectMaintenance(vm, CurrentUserId, false);
                    _ObjectMaintenanceRepository.Edit(UpdateObjectMaintenance);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionView = "/Catalog/ObjectMaintenance/Index";
            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";

            return View("Create", vm);
        }
        #endregion
    }
}