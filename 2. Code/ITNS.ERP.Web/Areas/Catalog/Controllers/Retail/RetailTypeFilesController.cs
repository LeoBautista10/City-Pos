using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.Retail;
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

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class RetailTypeFilesController : BaseController
    {
        // GET: Catalog/RetailTypeFiles
        #region Properties
        private readonly IEntityBaseRepository<RetailTypeFiles> _RetailTypeFilesRepository;
        private readonly IEntityBaseRepository<Model.RetailTypeFilesExtensions> _RetailTypeFilesExtensionsRepository;
        protected readonly IComboBox _IComboBox;
        #endregion
        #region Constructor
        public RetailTypeFilesController(
            IEntityBaseRepository<RetailTypeFiles> RetailTypeFilesRepository,
              IEntityBaseRepository<Model.RetailTypeFilesExtensions> RetailTypeFilesExtensionsRepository,
              IComboBox IComboBox
            , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _RetailTypeFilesRepository = RetailTypeFilesRepository;
            _RetailTypeFilesExtensionsRepository = RetailTypeFilesExtensionsRepository;
            _IComboBox = IComboBox;
        }
        #endregion
        // GET: Catalog/RetailTypeFiles
        #region Actions

        public ActionResult Index()
        {
            ICollection<RetailTypeFilesVM> lst_RetailTypeFiles = new List<RetailTypeFilesVM>();

            _RetailTypeFilesRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_RetailTypeFiles => lst_RetailTypeFiles.Add(new RetailTypeFilesVM(_RetailTypeFiles)));

            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Type, Resource.Files);

            ViewBag.ActionMenuUrl = "/Catalog/RetailTypeFiles/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lst_RetailTypeFiles);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.New, Resource.Type, Resource.Files);
            ViewBag.Action = "Create";
            ViewBag.Extensions = _IComboBox.GetFileExtensions(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Catalog/RetailTypeFiles/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RetailTypeFilesVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_RetailTypeFilesRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    RetailTypeFiles NewRetailTypeFiles = new RetailTypeFiles();
                    NewRetailTypeFiles.UpdateRetailTypeFiles(NewRetailTypeFiles, vm, CurrentUserId, CurrentCompanyId, true);
                    _RetailTypeFilesRepository.Add(NewRetailTypeFiles);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.New, Resource.Type, Resource.Files);
            ViewBag.Extensions = _IComboBox.GetFileExtensions(CurrentCompanyId, true);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/RetailTypeFiles/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            RetailTypeFilesVM vm = new RetailTypeFilesVM();
            try
            {
                var DataRetailTypeFiles = _RetailTypeFilesRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataRetailTypeFiles == null)
                    return RedirectToAction("Index");
                vm = new RetailTypeFilesVM(DataRetailTypeFiles);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Edit, Resource.Type, Resource.Files);
            ViewBag.Action = "Edit";
            ViewBag.Extensions = _IComboBox.GetFileExtensions(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Catalog/RetailTypeFiles/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RetailTypeFilesVM vm)
        {
            try
            {
                var DataRetailTypeFiles = _RetailTypeFilesRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataRetailTypeFiles == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_RetailTypeFilesRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    _RetailTypeFilesExtensionsRepository.DeleteWhere(a => a.RetailTypeFilesId_FK == DataRetailTypeFiles.Id);

                    DataRetailTypeFiles.UpdateRetailTypeFiles(DataRetailTypeFiles, vm, CurrentUserId, CurrentCompanyId, false);
                    _RetailTypeFilesRepository.Edit(DataRetailTypeFiles);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Edit, Resource.Type, Resource.Files);
            ViewBag.Action = "Edit";
            ViewBag.Extensions = _IComboBox.GetFileExtensions(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Catalog/RetailTypeFiles/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }
        #endregion
    }
}