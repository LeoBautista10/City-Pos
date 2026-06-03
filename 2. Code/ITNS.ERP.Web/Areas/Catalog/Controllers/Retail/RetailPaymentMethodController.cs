using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.Retail;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class RetailPaymentMethodController : BaseController
    {
        private readonly IEntityBaseRepository<Model.RetailPaymentMethod> _RetailPaymentMethodRepository;
        private readonly IComboBox _IComboBox;
        public RetailPaymentMethodController(
            IEntityBaseRepository<Model.RetailPaymentMethod> RetailPaymentMethodRepository,
            IComboBox IComboBox,
            IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _RetailPaymentMethodRepository = RetailPaymentMethodRepository;
            _IComboBox = IComboBox;
        }

        // GET: Catalog/RetailPaymentMethod
        public ActionResult Index()
        {
            ICollection< RetailPaymentMethodVM> lst_RetailPaymentMethod = new List<RetailPaymentMethodVM>();

            _RetailPaymentMethodRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                          .AsNoTracking()
                                          .ToList()
                                          .ForEach(_RetailPaymentMethod => lst_RetailPaymentMethod.Add(new RetailPaymentMethodVM(_RetailPaymentMethod)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.PaymentMethod);

            ViewBag.ActionMenuUrl = "/Catalog/RetailPaymentMethod/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View( lst_RetailPaymentMethod);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.PaymentMethod);
            ViewBag.Action = "Create";
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.ActionMenuUrl = "/Catalog/RetailPaymentMethod/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RetailPaymentMethodVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_RetailPaymentMethodRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    RetailPaymentMethod NewRetailPaymentMethod = new RetailPaymentMethod();
                    NewRetailPaymentMethod.UpdateRetailPaymentMethod(vm, CurrentUserId, CurrentCompanyId, true);
                    _RetailPaymentMethodRepository.Add(NewRetailPaymentMethod);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.PaymentMethod);
            ViewBag.Action = "Create";
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.ActionMenuUrl = "/Catalog/RetailPaymentMethod/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            RetailPaymentMethodVM vm = new RetailPaymentMethodVM();
            try
            {
                var DataRetailPaymentMethod = _RetailPaymentMethodRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataRetailPaymentMethod == null)
                    return RedirectToAction("Index");
                vm = new RetailPaymentMethodVM(DataRetailPaymentMethod);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.PaymentMethod);
            ViewBag.Action = "Edit";
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.ActionMenuUrl = "/Catalog/RetailPaymentMethod/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RetailPaymentMethodVM vm)
        {
            try
            {
                var DataRetailPaymentMethod = _RetailPaymentMethodRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataRetailPaymentMethod == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_RetailPaymentMethodRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    DataRetailPaymentMethod.UpdateRetailPaymentMethod(vm, CurrentUserId, CurrentCompanyId, false);
                    _RetailPaymentMethodRepository.Edit(DataRetailPaymentMethod);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.PaymentMethod);
            ViewBag.Action = "Edit";
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.ActionMenuUrl = "/Catalog/RetailPaymentMethod/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }

        #region aJAX

        [ValidateAntiForgeryToken]
        public ActionResult GetIdCredito()
        {
            var CreditData = _RetailPaymentMethodRepository.GetSingle(a => a.Code == "CREDITO" && a.Cat_CompanyId_FK==CurrentCompanyId);

            if (CreditData == null)
            {
                RetailPaymentMethodVM NewRPM = new RetailPaymentMethodVM
                {
                    Code = "CREDITO",
                    Name = "A CREDITO",
                    Active = true,
                    RequireReference = false,
                    RequireVoucher = false,
                    TpbRequired = false,
                    FolioIneRequired = false,
                };
                RetailPaymentMethod NewRetailPaymentMethod = new RetailPaymentMethod();
                NewRetailPaymentMethod.UpdateRetailPaymentMethod(NewRPM, CurrentUserId, CurrentCompanyId, true);
                _RetailPaymentMethodRepository.Add(NewRetailPaymentMethod);
                _unitOfWork.Commit();
                return Json(NewRetailPaymentMethod.Id);
            }
            else
                return Json(CreditData.Id);
        }
        #endregion
    }
}