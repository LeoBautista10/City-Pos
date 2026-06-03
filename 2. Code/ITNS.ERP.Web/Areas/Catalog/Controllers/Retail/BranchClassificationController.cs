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
    public class BranchClassificationController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<BranchClassification> _BranchClassificationRepository;
        #endregion
        #region Constructor
        public BranchClassificationController(
            IEntityBaseRepository<BranchClassification> BranchClassificationRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _BranchClassificationRepository = BranchClassificationRepository;
        }
        #endregion
        // GET: Catalog/BranchClassification
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_ExpeneType = new List<GenericCatalogVM>();

            _BranchClassificationRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_BranchClassification => lst_ExpeneType.Add(new GenericCatalogVM(_BranchClassification)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.BranchClassification);


            return View("Index", lst_ExpeneType);
        }

        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.BranchClassification2);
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
                    if (_BranchClassificationRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    BranchClassification NewBranchClassification = new BranchClassification();
                    NewBranchClassification.UpdateBranchClassification(vm, CurrentUserId, CurrentCompanyId, true);
                    _BranchClassificationRepository.Add(NewBranchClassification);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.BranchClassification2);
            ViewBag.Action = "Create";
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var DataBranchClassification = _BranchClassificationRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (DataBranchClassification == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(DataBranchClassification);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.BranchClassification2);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var DataBranchClassification = _BranchClassificationRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (DataBranchClassification == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_BranchClassificationRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    DataBranchClassification.UpdateBranchClassification(vm, CurrentUserId, CurrentCompanyId, false);
                    _BranchClassificationRepository.Edit(DataBranchClassification);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.BranchClassification2);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
    }
}