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
    public class FinancialController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Financial> _FinancialRepository;
        #endregion
        #region Constructor
        public FinancialController(
            IEntityBaseRepository<Financial> FinancialRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _FinancialRepository = FinancialRepository;
        }
        #endregion
        // GET: Catalog/Financial
        #region Actions

        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_Financial = new List<GenericCatalogVM>();

            _FinancialRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_Financial => lst_Financial.Add(new GenericCatalogVM(_Financial)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.Financial);


            return View("Index", lst_Financial);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.Financial);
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
                    if (_FinancialRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Financial NewFinancial = new Financial();
                    NewFinancial.UpdateFinancial(vm, CurrentUserId, CurrentCompanyId, true);
                    _FinancialRepository.Add(NewFinancial);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.Financial);
            ViewBag.Action = "Create";
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var DataFinancial = _FinancialRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataFinancial == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(DataFinancial);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Financial);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var DataFinancial = _FinancialRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataFinancial == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_FinancialRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    DataFinancial.UpdateFinancial(vm, CurrentUserId, CurrentCompanyId, false);
                    _FinancialRepository.Edit(DataFinancial);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Financial);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
        #endregion
    }
}