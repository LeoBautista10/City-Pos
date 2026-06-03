using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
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

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
   
    public class Classification10Controller : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<Classification_10> _ClassificationRepository;
        #endregion
        #region Constructor
        public Classification10Controller(
            IEntityBaseRepository<Classification_10> ClassificationRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _ClassificationRepository = ClassificationRepository;
        }
        #endregion

        // GET: Catalog/Classification10


        #region actions


        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_Generic = new List<GenericCatalogVM>();

            _ClassificationRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_expenseType => lst_Generic.Add(new GenericCatalogVM(_expenseType)));

            ViewBag.Title = string.Format("{0}: {1}", Resource.Catalog, ViewBag.Classification12);


            return View("Index", lst_Generic);
        }
        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, ViewBag.Classification12);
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
                    if (_ClassificationRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Classification_10 classification = new Classification_10();
                    classification.UpdateClassification10(vm, CurrentUserId, CurrentCompanyId, true);
                    _ClassificationRepository.Add(classification);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.New, ViewBag.Classification12);
            ViewBag.Action = "Create";
            return View(vm);
        }
        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var Data = _ClassificationRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, ViewBag.Classification12);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var Data = _ClassificationRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_ClassificationRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Data.UpdateClassification10(vm, CurrentUserId, CurrentCompanyId, false);
                    _ClassificationRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1}", Resource.Edit, ViewBag.Classification12);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }


        #endregion

    }
}