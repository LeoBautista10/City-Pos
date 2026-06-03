using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Catalog.PettyCash;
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


namespace ITNS.ERP.Web.Areas.Catalog
{
    public class ContractExceptionServiceController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<ContractExceptionService> _ContractExceptionServiceRepository;
        #endregion
        #region Constructor
        public ContractExceptionServiceController(
            IEntityBaseRepository<ContractExceptionService> ContractExceptionServiceRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _ContractExceptionServiceRepository = ContractExceptionServiceRepository;
        }
        #endregion




        // GET: Catalog/ContractExceptionService
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_ContractException = new List<GenericCatalogVM>();

            _ContractExceptionServiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_contractException => lst_ContractException.Add(new GenericCatalogVM(_contractException)));

            ViewBag.Title = string.Format("{0}: {1}/{2}/{3}", Resource.Catalog, Resource.Service, Resource.Contract, Resource.Exception);


            return View("Index", lst_ContractException);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}/{2}/{3}", Resource.Catalog, Resource.Service, Resource.Contract, Resource.Exception);
            ViewBag.Action = "Create";
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_ContractExceptionServiceRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    ContractExceptionService NewContractExceptionService = new ContractExceptionService();
                    NewContractExceptionService.UpdateExpenseType(vm, CurrentUserId, CurrentCompanyId, true);
                    _ContractExceptionServiceRepository.Add(NewContractExceptionService);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}/{2}/{3}", Resource.Catalog, Resource.Service, Resource.Contract, Resource.Exception);
            ViewBag.Action = "Create";
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var DataContractExceptionService = _ContractExceptionServiceRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataContractExceptionService == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(DataContractExceptionService);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}/{2}/{3}", Resource.Catalog, Resource.Service, Resource.Contract, Resource.Exception);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var DataContractExceptionService = _ContractExceptionServiceRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataContractExceptionService == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_ContractExceptionServiceRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    DataContractExceptionService.UpdateExpenseType(vm, CurrentUserId, CurrentCompanyId, false);
                    _ContractExceptionServiceRepository.Edit(DataContractExceptionService);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}/{2}/{3}", Resource.Catalog, Resource.Service, Resource.Contract, Resource.Exception);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }

    }
}