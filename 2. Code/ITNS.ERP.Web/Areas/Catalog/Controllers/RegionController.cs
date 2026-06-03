using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq; 
using System.Web.Mvc; 
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Model;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers; 

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class RegionController : BaseController
    {
        // GET: Catalog/Region
        #region Properties
        private readonly IEntityBaseRepository<Region> _RegionRepository;
        #endregion

        #region Constructor
        public RegionController(IEntityBaseRepository<Region> providerController
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _RegionRepository = providerController;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ICollection<RegionVM> result = new List<RegionVM>();
            try
            {
                foreach (var item in _RegionRepository.GetAll())
                    result.Add(new RegionVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
             + "; Busqueda ; Catalogo  Region ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.ActionView = "/Catalog/Region/Index";
            return View(result);
        }


        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Region;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.ActionView = "/Catalog/Region/Index";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RegionVM vm)
        {
            try
            {
                if (_RegionRepository.GetAll().Any(a =>
                      a.Code == vm.Code
                      && (vm.Id == null || a.Id != vm.Id)
                      && a.Cat_CompanyId_FK == CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Region newRegion = new Region();
                    newRegion.UpdateRegion(vm, CurrentUserId, CurrentCompanyId, true);
                    _RegionRepository.Add(newRegion);

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Region;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.ActionView = "/Catalog/Region/Index";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var _Region = _RegionRepository.GetSingle(a => a.Id == Id);
            if (_Region == null)
                return RedirectToAction("Index");

            RegionVM vm = new RegionVM(_Region);
            ViewBag.Title = Resource.Edit + " " + Resource.Region + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/Region/Index";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RegionVM vm)
        {
            try
            {
                var updateRegion = _RegionRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (updateRegion == null)
                    return RedirectToAction("Index");

                if (_RegionRepository.GetAll().Any(a =>
                    a.Code == vm.Code
                    && (vm.Id == null || a.Id != vm.Id)
                    && a.Cat_CompanyId_FK == CurrentCompanyId ) )
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateRegion.UpdateRegion(vm, CurrentUserId, CurrentCompanyId, false);
                    _RegionRepository.Edit(updateRegion);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Region + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/Region/Index";
            return View("Create", vm);
        }

        #endregion
    }
}