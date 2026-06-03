using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Model.Catalog;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class CustomerTypeController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<CustomerType> _CustomerTypeRepository;
        #endregion

        #region Constructor
        public CustomerTypeController(IEntityBaseRepository<CustomerType> CustomerTypeRepository
            , IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _CustomerTypeRepository = CustomerTypeRepository;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> Result = new List<GenericCatalogVM>();
            try
            {
                var Data = _CustomerTypeRepository.GetAll();
                foreach (var item in Data)
                    Result.Add(new GenericCatalogVM(item));
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Catalog/CustomerType/Index";
            return View(Result);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.CustomerType;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/CustomerType/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.CustomerType;
            try
            {
                if (_CustomerTypeRepository.CodeExists(vm.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    CustomerType NewCustomerType = new CustomerType();
                    NewCustomerType.UpdateCustomerType(vm, CurrentCompanyId, CurrentUserId, true);
                    _CustomerTypeRepository.Add(NewCustomerType);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/CustomerType/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            var UpdateCustomerType = _CustomerTypeRepository.FindBy(a => a.Id == Id).FirstOrDefault();
            if (UpdateCustomerType == null)
                return RedirectToAction("Index");

            GenericCatalogVM vm = new GenericCatalogVM(UpdateCustomerType);
            ViewBag.Title = Resource.Edit + " " + Resource.CustomerType + ": " + vm.Name;

            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/CustomerType/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.CustomerType + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var UpdateCType = _CustomerTypeRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (UpdateCType == null)
                    return RedirectToAction("Index");

                if (_CustomerTypeRepository.CodeExists(vm.Code, vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateCType.UpdateCustomerType(vm, CurrentCompanyId, CurrentUserId, false);
                    _CustomerTypeRepository.Edit(UpdateCType);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.ActionMenuUrl = "/Catalog/CustomerType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }
        #endregion
    }
}