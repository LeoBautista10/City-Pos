using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Model.Catalog;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class SaleTypeController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<SaleType> _SaleTypeRepository;
        #endregion

        #region Constructor
        public SaleTypeController(IEntityBaseRepository<SaleType> SaleTypeRepository,
            IUnitOfWork _unitOfWork) : base(_unitOfWork)
        {
            _SaleTypeRepository = SaleTypeRepository;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> List = new List<GenericCatalogVM>();
            try
            {
                var Data = _SaleTypeRepository.GetAll();
                foreach (var item in Data)
                    List.Add(new GenericCatalogVM(item));
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionMenuUrl = "/Catalog/SaleType/Index";

            return View(List);
        }

        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.TypeSale;
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/SaleType/Create";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.TypeSale;
            try
            {
                if (_SaleTypeRepository.CodeExists(vm.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    SaleType NewSaleType = new SaleType();
                    NewSaleType.UpdateSaleType(vm, CurrentCompanyId, CurrentUserId, true);
                    _SaleTypeRepository.Add(NewSaleType);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Catalog/SaleType/Index";
            ViewBag.ActionMenuOperation = "Write";
            return View("Create", vm);
        }

        public ActionResult Edit(int Id)
        {
            var UpdateSaleType = _SaleTypeRepository.FindBy(a => a.Id == Id).FirstOrDefault();
            if (UpdateSaleType == null)
                return RedirectToAction("Index");

            GenericCatalogVM vm = new GenericCatalogVM(UpdateSaleType);
            ViewBag.Title = Resource.Edit + " " + Resource.TypeSale + ": " + vm.Name;

            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Catalog/SaleType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            ViewBag.Title = Resource.Edit + " " + Resource.TypeSale + ": " + vm.Name;
            ViewBag.Action = "Edit";

            try
            {
                var UpdateSaleType = _SaleTypeRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                if (UpdateSaleType == null)
                    return RedirectToAction("Index");

                if (_SaleTypeRepository.CodeExists(vm.Code, vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    UpdateSaleType.UpdateSaleType(vm, CurrentCompanyId, CurrentUserId, false);
                    _SaleTypeRepository.Edit(UpdateSaleType);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.ActionMenuUrl = "/Catalog/SaleType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }
        #endregion
    }
}