using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Data.Extensions.Catalog;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class LocationController : BaseController
    {
        #region Propierties
        private readonly IEntityBaseRepository<Model.Location> _LocationRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public LocationController(IEntityBaseRepository<Model.Location> LocationRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base (_unitOfWork)
        {
            _LocationRepository = LocationRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<LocationVM> list = new List<LocationVM>();
            try
            {
                var Data = _LocationRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in Data)
                {
                    list.Add(new LocationVM(item));
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                   + "; Busqueda ; Catalogo  Ubicación ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch {}

            ViewBag.ActionMenuUrl = "/Catalog/Location/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View("Index", list);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Location;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/Location/Create";
            ViewBag.ActionMenuOperation = "Write";
            IEnumerable<int> Wh_MP = new List<int>() { 1 };
            IEnumerable<int> WH_PT = new List<int>() { 2 };
            ViewBag.WarehouseMP = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, Wh_MP, true);
            ViewBag.WarehousePT = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, WH_PT, true);
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(LocationVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Location;
            try
            
            
            {
                if (_LocationRepository.CodeExists(vm.Code,CurrentCompanyId, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);              


                if (ModelState.IsValid)
                {
                    Model.Location newLocation = new Model.Location();
                    newLocation.UpdateLocation(vm, CurrentUserId, CurrentCompanyId, true);
                    _LocationRepository.Add(newLocation);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/Location/Index";
            ViewBag.ActionMenuOperation = "Write";

            IEnumerable<int> Wh_MP = new List<int>() { 1 };
            IEnumerable<int> WH_PT = new List<int>() { 2 };
            ViewBag.WarehouseMP = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, Wh_MP , true);
            ViewBag.WarehousePT = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, WH_PT, true);

            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionView = "/Catalog/Location/Index";
            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";
            LocationVM Model = new LocationVM();

            try
            {
                var updateLocationRepository = _LocationRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateLocationRepository == null)
                    return RedirectToAction("Index");

                Model = new LocationVM(updateLocationRepository);
            }
            catch
            {

                return RedirectToAction("Index");
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Location + ": " + Model.Name;
            ViewBag.Action = "Edit";

            IEnumerable<int> Wh_MP = new List<int>() { 1 };
            IEnumerable<int> WH_PT = new List<int>() { 2 };
            ViewBag.WarehouseMP = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, Wh_MP, true);
            ViewBag.WarehousePT = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, WH_PT, true);


            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(LocationVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Location + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateLocationRepository = _LocationRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateLocationRepository == null)
                    return RedirectToAction("Index");

                if (_LocationRepository.CodeExists(vm.Code,CurrentCompanyId, vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

               

                if (ModelState.IsValid)
                {
                    updateLocationRepository.UpdateLocation(vm, CurrentUserId, CurrentCompanyId, false);
                    _LocationRepository.Edit(updateLocationRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.ActionView = "/Catalog/Location/Index";
            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";

            IEnumerable<int> Wh_MP = new List<int>() { 1 };
            IEnumerable<int> WH_PT = new List<int>() { 2 };
            ViewBag.WarehouseMP = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, Wh_MP, true);
            ViewBag.WarehousePT = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, WH_PT, true);

            return View("Create", vm);
        }
        #endregion
    }
}