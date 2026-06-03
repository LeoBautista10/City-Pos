using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class WeeklyController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<RetailPayWeekly> _WeeklyRepository;
        #endregion

        #region Constructor
        public WeeklyController(IEntityBaseRepository<RetailPayWeekly> WeeklyRepository,
            IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _WeeklyRepository = WeeklyRepository;
        }
        #endregion


        #region Actions
        // GET: Catalog/Weekly
  

        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_Weekly = new List<GenericCatalogVM>();

            _WeeklyRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_Weekly => lst_Weekly.Add(new GenericCatalogVM(_Weekly)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, Resource.Week);

            ViewBag.ActionMenuUrl = "/Catalog/Weekly/Index";
            ViewBag.ActionMenuOperation = "Detail";

            return View("Index", lst_Weekly);
        }



        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Week;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/Weekly/Index";
            ViewBag.TypeCode = "number";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Week;
            try
            {
                if (ModelState.IsValid)
                    if (_WeeklyRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    RetailPayWeekly NewWeekly = new RetailPayWeekly();
                    NewWeekly.UpdateWeekly(vm, CurrentUserId, CurrentCompanyId, true);
                    _WeeklyRepository.Add(NewWeekly);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.ActionView = "/Catalog/TypeMaintenance/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = string.Format("{0}: {1}", Resource.New, Resource.Week);
            ViewBag.Action = "Create";
            ViewBag.TypeCode = "number";
            return View("Create", vm);
        }


        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var Data = _WeeklyRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Week);
            ViewBag.Action = "Edit";
            ViewBag.TypeCode = "number";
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
                var Data = _WeeklyRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_WeeklyRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Data.UpdateWeekly(vm, CurrentUserId, CurrentCompanyId, false);
                    _WeeklyRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, Resource.Week);
            ViewBag.Action = "Edit";
            ViewBag.TypeCode = "number";
            ViewBag.ActionMenuUrl = "/Catalog/Missing/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }



        #endregion


    }
}