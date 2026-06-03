using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.Retail;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class TypeDevicesController :  BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<TypeDevices> _TypeDevicesRepository;
    #endregion
    #region Constructor
    public TypeDevicesController(
        IEntityBaseRepository<TypeDevices> TypeDevicesRepository,
         IUnitOfWork unitOfWork) : base(unitOfWork)
    {
        _TypeDevicesRepository = TypeDevicesRepository;
    }
    #endregion
    // GET: Catalog/TypeDevices
    #region Actions

    public ActionResult Index()
    {
        ICollection<GenericCatalogVM> lst_TypeDevices = new List<GenericCatalogVM>();

        _TypeDevicesRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                              .ToList()
                              .ForEach(_TypeDevices => lst_TypeDevices.Add(new GenericCatalogVM(_TypeDevices)));

        ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.TypeDevices);

            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.ActionMenuUrl = "/Catalog/TypeDevices/Index";
            return View("Index", lst_TypeDevices);
    }

    public ActionResult Create()
    {
        ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.TypeDevices);
        ViewBag.Action = "Create";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ActionMenuUrl = "/Catalog/TypeDevices/Index";
            return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(GenericCatalogVM vm)
    {
        try
        {
            if (ModelState.IsValid)
                if (_TypeDevicesRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

            if (ModelState.IsValid)
            {
                TypeDevices NewTypeDevices = new TypeDevices();
                NewTypeDevices.UpdateTypeDevices(vm, CurrentUserId, CurrentCompanyId, true);
                _TypeDevicesRepository.Add(NewTypeDevices);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
        }
        catch
        {

            ModelState.AddModelError("", Resource.AnUnexpectedError);
        }
        ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.TypeDevices);
        ViewBag.Action = "Create";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.ActionMenuUrl = "/Catalog/TypeDevices/Index";
            return View(vm);
    }
    public ActionResult Edit(int Id)
    {
        GenericCatalogVM vm = new GenericCatalogVM();
        try
        {
            var DataTypeDevices = _TypeDevicesRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

            if (DataTypeDevices == null)
                return RedirectToAction("Index");
            vm = new GenericCatalogVM(DataTypeDevices);
        }
        catch
        {
        }
        ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.TypeDevices);
        ViewBag.Action = "Edit";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/TypeDevices/Index";
            return View("Create", vm);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(GenericCatalogVM vm)
    {
        try
        {
            var DataTypeDevices = _TypeDevicesRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
            if (DataTypeDevices == null)
                ModelState.AddModelError("", Resource.NoDataFound);

            if (ModelState.IsValid)
                if (_TypeDevicesRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

            if (ModelState.IsValid)
            {
                DataTypeDevices.UpdateTypeDevices(vm, CurrentUserId, CurrentCompanyId, false);
                _TypeDevicesRepository.Edit(DataTypeDevices);
                _unitOfWork.Commit();
                return RedirectToAction("Index");
            }
        }
        catch (Exception)
        {
            ModelState.AddModelError("", Resource.AnUnexpectedError);
        }
        ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.TypeDevices);
        ViewBag.Action = "Edit";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/TypeDevices/Index";
            return View("Create", vm);
    }
    #endregion
}
}