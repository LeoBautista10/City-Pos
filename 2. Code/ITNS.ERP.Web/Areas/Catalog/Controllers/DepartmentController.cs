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
    public class DepartmentController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.Department> _DepartmentRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public DepartmentController(IEntityBaseRepository<Model.Department> DepartmentRepository,
            IComboBox ComboBoxExtensions, IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _DepartmentRepository = DepartmentRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> list = new List<GenericCatalogVM>();
            try
            {
                var Data = _DepartmentRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var item in Data)
                {
                    list.Add(new GenericCatalogVM(item));
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
              + "; Busqueda ; Catalogo  Departamento ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.ActionMenuUrl = "/Catalog/Department/Index";
          
            return View(list);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Department;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ActionMenuUrl = "/Catalog/Department/Index";
            

            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Department;
            try
            {
                if (_DepartmentRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Model.Department newDepartment = new Model.Department();
                    newDepartment.UpdateDepartment(vm, CurrentUserId, CurrentCompanyId, true);
                    _DepartmentRepository.Add(newDepartment);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.Action = "Create";


            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ActionMenuUrl = "/Catalog/Department/Index";
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            var updateDepartmentRepository = _DepartmentRepository.GetAll().FirstOrDefault(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (updateDepartmentRepository == null)
                return RedirectToAction("Index");

            GenericCatalogVM vm = new GenericCatalogVM(updateDepartmentRepository);
            ViewBag.Title = Resource.Edit + " " + Resource.Department + ": " + vm.Name;

            ViewBag.Action = "Edit";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/Department/Index";

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.Department + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var updateDepartmentRepository = _DepartmentRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (updateDepartmentRepository == null)
                    return RedirectToAction("Index");

                if (_DepartmentRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateDepartmentRepository.UpdateDepartment(vm, CurrentUserId, CurrentCompanyId, false);
                    _DepartmentRepository.Edit(updateDepartmentRepository);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/Department/Index";

            return View("Create", vm);
        }
        #endregion
    }
}