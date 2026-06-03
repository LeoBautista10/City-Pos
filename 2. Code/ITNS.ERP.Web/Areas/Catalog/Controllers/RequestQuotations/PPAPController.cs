using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.RequestQuotations;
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

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.RequestQuotations
{
    public class PPAPController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<RQ_PPAP> _PPAPRepository;
        #endregion
        #region Constructor
        public PPAPController(
            IEntityBaseRepository<RQ_PPAP> PPAPRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _PPAPRepository = PPAPRepository;
        }
        #endregion
        // GET: Catalog/PAPP
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_ExpeneType = new List<GenericCatalogVM>();

            _PPAPRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_expenseType => lst_ExpeneType.Add(new GenericCatalogVM(_expenseType)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.PPAP);
            ViewBag.ActionMenuUrl = "/Catalog/PPAP/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View("Index", lst_ExpeneType);
        }


        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.PPAP);
            ViewBag.Action = "Create";
            //ViewBag.ActionMenuUrl = "/Catalog/PPAP/Index";
            //ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_PPAPRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    RQ_PPAP PPAP = new RQ_PPAP();
                    PPAP.UpdatePPAP(vm, CurrentUserId, CurrentCompanyId, true);
                    _PPAPRepository.Add(PPAP);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.PPAP);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/PPAP/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var Data = _PPAPRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.PPAP);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/PPAP/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var Data = _PPAPRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_PPAPRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Data.UpdatePPAP(vm, CurrentUserId, CurrentCompanyId, false);
                    _PPAPRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.PPAP);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/PPAP/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }
    }
}