using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.Retail;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Catalog.Retail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Retail
{
    public class RetailReasonForCancellationController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<RetailReasonForCancellation> _RetailReasonForCancellationRepository;
        #endregion
        #region Constructor
        public RetailReasonForCancellationController(
            IEntityBaseRepository<RetailReasonForCancellation> RetailReasonForCancellationRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _RetailReasonForCancellationRepository = RetailReasonForCancellationRepository;
        }
        #endregion

        #region Actions

        // GET: Catalog/RetailReasonForCancellation
        public ActionResult Index()
        {
            ICollection<RetailReasonForCancellationVM> lst_RetailReason = new List<RetailReasonForCancellationVM>();

            _RetailReasonForCancellationRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_BranchType => lst_RetailReason.Add(new RetailReasonForCancellationVM(_BranchType)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.ReasonForCancellation);

            ViewBag.ActionMenuUrl = "/Catalog/RetailReasonForCancellation/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lst_RetailReason);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.ExpenseType);
            ViewBag.Action = "Create";
            ViewBag.TypeOperation_CancelReason = GetTypeOperation_CancelReason;
            ViewBag.ActionMenuUrl = "/Catalog/RetailReasonForCancellation/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(RetailReasonForCancellationVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_RetailReasonForCancellationRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    RetailReasonForCancellation NewRetailReasonForCancellation = new RetailReasonForCancellation();
                    NewRetailReasonForCancellation.UpdateRetailReasonForCancellation(vm, CurrentUserId, CurrentCompanyId, true);
                    _RetailReasonForCancellationRepository.Add(NewRetailReasonForCancellation);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.ExpenseType);
            ViewBag.Action = "Create";
            ViewBag.TypeOperation_CancelReason = GetTypeOperation_CancelReason;
            ViewBag.ActionMenuUrl = "/Catalog/RetailReasonForCancellation/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            RetailReasonForCancellationVM vm = new RetailReasonForCancellationVM();
            try
            {
                var DataExpenseType = _RetailReasonForCancellationRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataExpenseType == null)
                    return RedirectToAction("Index");
                vm = new RetailReasonForCancellationVM(DataExpenseType);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.ExpenseType);
            ViewBag.Action = "Edit";
            ViewBag.TypeOperation_CancelReason = GetTypeOperation_CancelReason;
            ViewBag.ActionMenuUrl = "/Catalog/RetailReasonForCancellation/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(RetailReasonForCancellationVM vm)
        {
            try
            {
                var DataExpenseType = _RetailReasonForCancellationRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataExpenseType == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_RetailReasonForCancellationRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    DataExpenseType.UpdateRetailReasonForCancellation(vm, CurrentUserId, CurrentCompanyId, false);
                    _RetailReasonForCancellationRepository.Edit(DataExpenseType);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.ExpenseType);
            ViewBag.Action = "Edit";
            ViewBag.TypeOperation_CancelReason = GetTypeOperation_CancelReason;
            ViewBag.ActionMenuUrl = "/Catalog/RetailReasonForCancellation/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }
        #endregion
        #region Private

        private IEnumerable<SelectListItem> GetTypeOperation_CancelReason
        {
            get
            {
                yield return new SelectListItem { Text =TypeOperation_CancelReason.Swap.ToString(), Value = ((int)TypeOperation_CancelReason.Swap).ToString() };
                yield return new SelectListItem { Text = Resource.Cancellation, Value = ((int)TypeOperation_CancelReason.Cancelacion).ToString() };
                yield return new SelectListItem { Text =Resource.Devolution , Value = ((int)TypeOperation_CancelReason.Devolucion).ToString() };
                yield return new SelectListItem { Text = "Retiro", Value = ((int)TypeOperation_CancelReason.Retiro).ToString() };
            }
        }

        #endregion
    }
}