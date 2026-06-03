using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Web.Helpers;
using System.Linq;
using System.Collections.Generic;
using ITNS.ERP.Web.ViewModels.Catalog.Manifiesto;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Manifiesto;
using ITNS.ERP.Localization;
using System;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class CustomerDiscountsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<Discounts> _DiscountsRepository;
        private readonly IEntityBaseRepository<CustomerDiscount> _CustomerDiscountsRepository;
        private readonly IEntityBaseRepository<CustomerDiscountItems> _CustomerDiscountItemsRepository;
        private readonly IComboBox _ComboBoxExtensions;

        #endregion
        #region Cosntructor
        public CustomerDiscountsController(
           IEntityBaseRepository<Customer> customerRepository,
           IEntityBaseRepository<Discounts> discountsRepository,
           IEntityBaseRepository<CustomerDiscount> CustomerDiscountsRepository,
           IEntityBaseRepository<CustomerDiscountItems> CustomerDiscountItemsRepository,
           IComboBox ComboBoxExtensions,
           IUnitOfWork _unitOfWork): base(_unitOfWork)
            {
                _CustomerRepository = customerRepository;
                _DiscountsRepository = discountsRepository;
                _CustomerDiscountsRepository = CustomerDiscountsRepository;
                _CustomerDiscountItemsRepository = CustomerDiscountItemsRepository;
                _ComboBoxExtensions = ComboBoxExtensions;
            }
        #endregion
        // GET: Catalog/CustomerDiscounts
        public ActionResult Index()
        {
            List<CustomerDiscountsVM> Discounts = new List<CustomerDiscountsVM>();
            _CustomerDiscountsRepository.FindBy(a => a.Customer.Cat_CompanyId_FK == CurrentCompanyId)
                                        .ToList()
                                        .ForEach(item => 
                                                        Discounts.Add(
                                                                        new CustomerDiscountsBuilder()
                                                                            .DataGral(item)
                                                                            .Build()
                                                                      ));
            ViewBag.Title = string.Format("{0} {1}", Resource.Discount, Resource.Customers);
            return View(Discounts);
        }

        public ActionResult Create()
        {
            ViewBag.Action = "Create";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Discounts = _ComboBoxExtensions.GetDiscounts(CurrentCompanyId, true);
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.New, Resource.Discount, Resource.Customer);
            ViewBag.PlaceShipto = _ComboBoxExtensions.GetPlaceShipto();
            return View("Create",new CustomerDiscountsVM() {Active=true });
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CustomerDiscountsVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                if (_CustomerDiscountsRepository.FindBy(a => a.Cat_CustomerId_FK == vm.Cat_CustomerId && a.ApplyTo == vm.ApplyTo).Any())
                {
                    ModelState.AddModelError("", "Este cliente ya tiene configurada descuentos para  " + vm.ApplyTo.ToString());
                    goto _return;
                }


                
                    CustomerDiscount NewCustomerDiscount = new CustomerDiscount();
                    NewCustomerDiscount.AddCustomerDiscount(vm, true, CurrentUserId);
                    _CustomerDiscountsRepository.Add(NewCustomerDiscount);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                
                
            }
            catch(Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            _return:
            ViewBag.Action = "Create";
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.New, Resource.Discount, Resource.Customer);
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Discounts = _ComboBoxExtensions.GetDiscounts(CurrentCompanyId, true);
            ViewBag.PlaceShipto = _ComboBoxExtensions.GetPlaceShipto();
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var Data = _CustomerDiscountsRepository.GetSingle(a => a.Id == Id && a.Customer.Cat_CompanyId_FK==CurrentCompanyId);
            if (Data == null)
                return RedirectToAction("Index");

            var vm = new CustomerDiscountsBuilder().DataGral(Data)
                                                  .WithItems(Data.CustomerDiscountItems.ToList())
                                                  .Build();

            ViewBag.Action = "Edit";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Discounts = _ComboBoxExtensions.GetDiscounts(CurrentCompanyId, null);
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Edit, Resource.Discount, Resource.Customer);
            ViewBag.PlaceShipto = _ComboBoxExtensions.GetPlaceShipto();
            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CustomerDiscountsVM vm)
        {
            try
            {
                if (!ModelState.IsValid)
                    goto _return;

                var CDiscount = _CustomerDiscountsRepository.GetSingle(a => a.Id == vm.Id && 
                                                                            a.Customer.Cat_CompanyId_FK==CurrentCompanyId);
                if (CDiscount == null)
                    return RedirectToAction("Index");

                if (ModelState.IsValid)
                {
                    _CustomerDiscountItemsRepository.DeleteWhere(a => a.Cat_CustomerDiscountId_FK == vm.Id);
                    CDiscount.AddCustomerDiscount(vm, false, CurrentUserId);
                    _CustomerDiscountsRepository.Edit(CDiscount);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }

            }
            catch 
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            _return:
            ViewBag.Title = string.Format("{0} {1} {2}", Resource.Edit, Resource.Discount, Resource.Customer);
            ViewBag.Action = "Edit";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Discounts = _ComboBoxExtensions.GetDiscounts(CurrentCompanyId, null);
            ViewBag.PlaceShipto = _ComboBoxExtensions.GetPlaceShipto();
            return View("Create",vm);
        }
    }
}