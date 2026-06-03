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
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class FileExtensionsController : BaseController
    {


        #region Properties
        private readonly IEntityBaseRepository<FileExtensions> _FileExtensionsRepository;
        #endregion

        #region Constructor
        public FileExtensionsController(IEntityBaseRepository<FileExtensions> FileExtensionsRepository,
            IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _FileExtensionsRepository = FileExtensionsRepository;
        }
        #endregion


        // GET: Catalog/FileExtensions
        #region actions

        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_Weekly = new List<GenericCatalogVM>();

            _FileExtensionsRepository.GetAll()
                                  .ToList()
                                  .ForEach(_Weekly => lst_Weekly.Add(new GenericCatalogVM(_Weekly)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.FileExtensions);

            ViewBag.ActionMenuUrl = "/Catalog/FileExtensions/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View("Index", lst_Weekly);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.FileExtensions;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/FileExtensions/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.FileExtensions;
            try
            {
                if (ModelState.IsValid)
                    if (_FileExtensionsRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    FileExtensions NewFileExtensions = new FileExtensions();
                    NewFileExtensions.UpdateFileExtensions(vm, CurrentUserId, CurrentCompanyId, true);
                    _FileExtensionsRepository.Add(NewFileExtensions);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.ActionMenuUrl = "/Catalog/FileExtensions/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.FileExtensions);
            ViewBag.Action = "Create";
            return View("Create", vm);
        }


        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var Data = _FileExtensionsRepository.GetSingle(a => a.Id == Id);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.FileExtensions);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/FileExtensions/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var Data = _FileExtensionsRepository.GetSingle(a => a.Id == vm.Id);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_FileExtensionsRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);


                if (ModelState.IsValid)
                {
                    Data.UpdateFileExtensions(vm, CurrentUserId, CurrentCompanyId, false);
                        _FileExtensionsRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.FileExtensions);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/FileExtensions/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }

        #endregion
    }
}