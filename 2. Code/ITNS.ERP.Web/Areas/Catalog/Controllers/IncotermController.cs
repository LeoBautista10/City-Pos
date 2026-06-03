using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Model;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Data.Extensions.Catalog;
using System.Data.Entity.Validation;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class IncotermController : BaseController
    {
        // GET: Catalog/Incoterm
        #region Properties
        private readonly IEntityBaseRepository<Incoterm> _incotermRepository;
        #endregion

        #region Constructor
        public IncotermController(IEntityBaseRepository<Incoterm> providerController
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _incotermRepository = providerController;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ICollection<IncotermVM> result = new List<IncotermVM>();
            try
            {
                foreach (var item in _incotermRepository.GetAll())
                    result.Add(new IncotermVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
             + "; Busqueda ; Catalogo  Incoterm ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.ActionView = "/Catalog/Incoterm/Index";
            return View(result);
        }


        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Incoterm;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.ActionView = "/Catalog/Incoterm/Index";
            return View("Incoterm");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IncotermVM vm)
        {
            try
            {
                if (_incotermRepository.CodeExists(vm.Code, null,CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Incoterm newIncoterm = new Incoterm();
                    newIncoterm.UpdateIncoterm(vm, CurrentUserId, true,CurrentCompanyId);
                    _incotermRepository.Add(newIncoterm);

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Incoterm;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.ActionView = "/Catalog/Incoterm/Index";
            return View("Incoterm", vm);
        }

        public ActionResult Edit(int Id)
        {
            var _Incoterm = _incotermRepository.GetSingle(a => a.Id == Id  );
            if (_Incoterm == null)
                return RedirectToAction("Index");

            IncotermVM vm = new IncotermVM(_Incoterm);
            ViewBag.Title = Resource.Edit + " " + Resource.Incoterm + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/Incoterm/Index";
            return View("Incoterm", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(IncotermVM vm)
        {
            try
            {
                var updateIncoterm = _incotermRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id  );

                if (updateIncoterm == null)
                    return RedirectToAction("Index");

                if (_incotermRepository.CodeExists(vm.Code, vm.Id,CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateIncoterm.UpdateIncoterm(vm, CurrentUserId, true,CurrentCompanyId);
                    _incotermRepository.Edit(updateIncoterm);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Incoterm + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/Incoterm/Index";
            return View("Incoterm", vm);
        }

        #endregion
    }
}