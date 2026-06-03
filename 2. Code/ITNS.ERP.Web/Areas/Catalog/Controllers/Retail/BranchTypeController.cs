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
    public class BranchTypeController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<BranchType> _BranchTypeRepository;
        #endregion
        #region Constructor
        public BranchTypeController(
            IEntityBaseRepository<BranchType> BranchTypeRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _BranchTypeRepository = BranchTypeRepository;
        }
        #endregion
        // GET: Catalog/BranchType
        #region Actions

        public ActionResult Index()
        {
            ICollection<BranchTypeVM> lst_BranchType = new List<BranchTypeVM>();

            _BranchTypeRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_BranchType => lst_BranchType.Add(new BranchTypeVM(_BranchType)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.BranchType);

            ViewBag.ActionMenuUrl = "/Catalog/BranchType/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View("Index", lst_BranchType);
        }

        public ActionResult Create()
        {

            ViewBag.ActionMenuUrl = "/Catalog/BranchType/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.BranchType);
            ViewBag.Action = "Create";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BranchTypeVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_BranchTypeRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    BranchType NewBranchType = new BranchType();
                    NewBranchType.UpdateBranchType(vm, CurrentUserId, CurrentCompanyId, true);
                    _BranchTypeRepository.Add(NewBranchType);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.BranchType);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/BranchType/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            BranchTypeVM vm = new BranchTypeVM();
            try
            {
                var DataBranchType = _BranchTypeRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataBranchType == null)
                    return RedirectToAction("Index");
                vm = new BranchTypeVM(DataBranchType);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.BranchType);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/BranchType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BranchTypeVM vm)
        {
            try
            {
                var DataBranchType = _BranchTypeRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataBranchType == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_BranchTypeRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    DataBranchType.UpdateBranchType(vm, CurrentUserId, CurrentCompanyId, false);
                    _BranchTypeRepository.Edit(DataBranchType);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.BranchType);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/BranchType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }
        #endregion
    }
}