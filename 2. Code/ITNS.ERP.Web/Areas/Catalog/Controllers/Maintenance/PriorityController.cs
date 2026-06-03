using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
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
    public class PriorityController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Priority> _PriorityRepository;
        #endregion

        #region Constructor
        public PriorityController(
            IEntityBaseRepository<Priority> PriorityRepository
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _PriorityRepository = PriorityRepository;
        }
        #endregion


        public ActionResult Index()
        {
            //ViewBag.ActionMenuUrl = "/Catalog/Priority/Index";
            ICollection<PriorityVM> result = new List<PriorityVM>();
            try
            {
                foreach (var item in _PriorityRepository.GetAll())
                    result.Add(new PriorityVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Priority ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }

            catch { }
            //ViewBag.ActionMenuUrl = "/Catalog/Priority/Index";
            //ViewBag.ActionMenuOperation = "Detail";
            return View(result);
        }


        public ActionResult Create()
        {
            //ViewBag.ActionMenuUrl = "/Catalog/Priority/Index";
            //ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Priority;
            ViewBag.Action = "Create";

            return View();

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PriorityVM Model)
        {
           
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Priority;


            try
            {
                if (_PriorityRepository.Exists(Model.Name, Model.Level, null))
                    ModelState.AddModelError("Level", "El nombre o el nivel ya existe.");

                if (ModelState.IsValid)
                {
                    Priority NewItem = new Priority();
                    NewItem.UpdatePriority(Model, CurrentCompanyId, CurrentUserId, true);

                    _PriorityRepository.Add(NewItem);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            //ViewBag.ActionMenuUrl = "/Catalog/Priority/Index";
            //ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Create";

            return View(Model);
        }

        public ActionResult Edit(int Id)
        {
            var data = _PriorityRepository.GetSingle(a => a.Id == Id);
            if (data == null)
                return RedirectToAction("Index");

            PriorityVM Model = new PriorityVM(data);


            ViewBag.Title = Resource.Edit + " " + Resource.Priority + ": " + Model.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            //ViewBag.ActionMenuUrl = "/Catalog/Priority/Index";
            //ViewBag.ActionMenuOperation = "Edit";

            return View("Create", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PriorityVM vm)
        {

            try
            {

                var data = _PriorityRepository.GetSingle(a => a.Id == vm.Id);

                if (data == null)
                    return RedirectToAction("Index");


                if (_PriorityRepository.Exists(vm.Name, vm.Level, vm.Id))
                    ModelState.AddModelError("Name", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    data.UpdatePriority(vm, CurrentCompanyId, CurrentUserId, false);
                    _PriorityRepository.Edit(data);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Title = Resource.Edit + " " + Resource.Priority + ": " + vm.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            //ViewBag.ActionMenuUrl = "/Catalog/Priority/Index";
            //ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }


    }
}