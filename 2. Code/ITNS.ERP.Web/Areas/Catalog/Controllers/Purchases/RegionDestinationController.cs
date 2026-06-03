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

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.Purchases
{
    public class RegionDestinationController : BaseController
    {

        #region Properties
        private readonly IEntityBaseRepository<RegionDestination> _RegionDestinationRepository;
        #endregion
        #region Constructor
        public RegionDestinationController(
            IEntityBaseRepository<RegionDestination> RegionDestinationRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _RegionDestinationRepository = RegionDestinationRepository;
        }
        #endregion


        // GET: Catalog/RegionDestination
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_ContractException = new List<GenericCatalogVM>();

            _RegionDestinationRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_contractException => lst_ContractException.Add(new GenericCatalogVM(_contractException)));

            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Region, Resource.Destination);


            return View("Index", lst_ContractException);
        }


        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Create, Resource.Region, Resource.Destination);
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
                    if (_RegionDestinationRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    RegionDestination NewRegionDestination = new RegionDestination();
                    NewRegionDestination.UpdateRegionDestination(vm, CurrentUserId, CurrentCompanyId, true);
                    _RegionDestinationRepository.Add(NewRegionDestination);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Create, Resource.Region, Resource.Destination);
            ViewBag.Action = "Create";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var Data = _RegionDestinationRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Edit, Resource.Region, Resource.Destination);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var Data = _RegionDestinationRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_RegionDestinationRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Data.UpdateRegionDestination(vm, CurrentUserId, CurrentCompanyId, false);
                    _RegionDestinationRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Edit, Resource.Region, Resource.Destination);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }

    }
}