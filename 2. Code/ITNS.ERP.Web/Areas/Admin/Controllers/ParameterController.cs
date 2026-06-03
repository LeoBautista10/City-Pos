using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Utilities = ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class ParameterController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        #endregion

        #region Constructor
        public ParameterController(
            IEntityBaseRepository<Parameter> ParameterRepository
            ,IUnitOfWork _unitOfWork
            )
            : base(_unitOfWork)
        {
            _ParameterRepository = ParameterRepository;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Admin/Parameter/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<ParameterVM> result = new List<ParameterVM>();

            try
            {
                foreach (var item in _ParameterRepository.GetAll())
                    result.Add(new ParameterVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
             + "; Busqueda ; Catalogo Parameter;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }

            return View(result);
        }

        public ActionResult Create(bool Admin)
        {
            ViewBag.ActionMenuUrl = "/Admin/Parameter/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.New + " " + Resource.Parameter;
            ViewBag.Action = "Create";

            return View("Parameter");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ParameterVM vm)
        {
            try
            {
                if (_ParameterRepository.ParameterExists(vm.Category, vm.Name))
                    ModelState.AddModelError("", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    if (vm.Encrypt)
                        vm.Value = EncryptionService.Encrypt(vm.Value);

                    Parameter NewParameter = new Parameter();
                    NewParameter.UpdateParameter(vm, CurrentUserId, true);

                    _ParameterRepository.Add(NewParameter);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionMenuUrl = "/Admin/Parameter/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Parameter;
            ViewBag.Action = "Create";

            return View("Parameter", vm);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Admin/Parameter/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ParameterVM vm = new ParameterVM();
            try
            {
                var Parameter = _ParameterRepository.GetSingle(a => a.Id == Id);
                if (Parameter == null)
                    return RedirectToAction("Index");

                vm = new ParameterVM(Parameter);
            }
            catch { }

            ViewBag.Title = Resource.Edit + " " + Resource.Parameter + ": " + vm.Name;
            ViewBag.Action = "Edit";

            return View("Parameter", vm);
        }

        [HttpPost]
        public ActionResult Edit(ParameterVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var EditParameter = _ParameterRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);
                    if (EditParameter == null)
                        return RedirectToAction("Index");

                    if (vm.Encrypt)
                        vm.Value = EncryptionService.Encrypt(vm.Value);

                    EditParameter.UpdateParameter(vm, CurrentUserId, false);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Admin/Parameter/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Edit + " " + Resource.Parameter + ": " + vm.Name;
            ViewBag.Action = "Edit";

            return View("Parameter", vm);
        }
        #endregion
    }
}