using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog.ANP;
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
    public class MissingController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<Missing> _MissingRepository;
        #endregion

        #region Constructor
        public MissingController(
            IEntityBaseRepository<Missing> MissingRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _MissingRepository = MissingRepository;
        }
        #endregion





        // GET: Catalog/Missing

        #region actions


        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_Missing = new List<GenericCatalogVM>();

            _MissingRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_Missing => lst_Missing.Add(new GenericCatalogVM(_Missing)));

            ViewBag.Title = string.Format("{0}: {1}({2})", Resource.Catalog, Resource.Missing, Resource.Label);

            ViewBag.ActionMenuUrl = "/Catalog/Missing/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View("Index", lst_Missing);
        }
        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}({2})", Resource.New, Resource.Missing, Resource.Label);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/Missing/Index";
            ViewBag.ActionMenuOperation = "Write";

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (_MissingRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Missing NewMissing = new Missing();
                    NewMissing.UpdateMissing(vm, CurrentUserId, CurrentCompanyId, true);
                    _MissingRepository.Add(NewMissing);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionMenuUrl = "/Catalog/Missing/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = string.Format("{0}: {1}({2})", Resource.New, Resource.Missing, Resource.Label);
            ViewBag.Action = "Create";
            return View(vm);
        }


        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var Data= _MissingRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}({2})", Resource.Edit, Resource.Missing, Resource.Label);
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/Missing/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var Data = _MissingRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_MissingRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Data.UpdateMissing(vm, CurrentUserId, CurrentCompanyId, false);
                    _MissingRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}({2})", Resource.Edit, Resource.Missing, Resource.Label);
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/Missing/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }


        #endregion

    }
}