using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Web.Helpers;
using System.Collections.Generic;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Linq;
using ITNS.ERP.Localization;
using ITNS.ERP.Data.Extensions.Catalog.PettyCash;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using System;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class DiscountsController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Discounts> _DiscountsRepository;
        

        #endregion
        #region Cosntructor
        public DiscountsController(
       IEntityBaseRepository<Discounts> discountsRepository,
       IUnitOfWork _unitOfWork)
       : base(_unitOfWork)
        {
            
            _DiscountsRepository = discountsRepository;
            
        }
        #endregion
        // GET: Catalog/Discounts
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_ExpeneType = new List<GenericCatalogVM>();

            _DiscountsRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_Discount => lst_ExpeneType.Add(new GenericCatalogVM(_Discount)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.Discount);


            return View("Index", lst_ExpeneType);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.Discount);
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
                    if (_DiscountsRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Discounts NewDiscount = new Discounts();
                    NewDiscount.UpdateDiscounts(vm, CurrentUserId, CurrentCompanyId, true);
                    _DiscountsRepository.Add(NewDiscount);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch(Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.Discount);
            ViewBag.Action = "Create";
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var DataDiscount = _DiscountsRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataDiscount == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(DataDiscount);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Discount);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var DataDiscount = _DiscountsRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataDiscount == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_DiscountsRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    DataDiscount.UpdateDiscounts(vm, CurrentUserId, CurrentCompanyId, false);
                    _DiscountsRepository.Edit(DataDiscount);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch 
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Discount);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
    }
}