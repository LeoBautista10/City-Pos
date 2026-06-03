using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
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
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ItemSpecificationController : BaseController
    {
        // GET: Catalog/ItemSpecification
     
        #region Properties
        private readonly IEntityBaseRepository<ProductSpecification> _ProductSpecificationRepository;
        #endregion

        #region Constructor
        public ItemSpecificationController(IEntityBaseRepository<ProductSpecification> ProductSpecificationRepository
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _ProductSpecificationRepository = ProductSpecificationRepository;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> result = new List<GenericCatalogVM>();
            try
            {
                foreach (var item in _ProductSpecificationRepository.GetAll())
                    result.Add(new GenericCatalogVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                     + "; Busqueda ; Catalogo  Especificación Articulo ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.ActionView = "/Catalog/ItemSpecification/Index";
            return View(result);


        }


        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.ProductSpecification;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/ItemSpecification/Index";
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            try
            {
                if (_ProductSpecificationRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    ProductSpecification newProductSpecification = new ProductSpecification();
                    newProductSpecification.UpdateProductSpecifications(vm, CurrentUserId,CurrentCompanyId, true);
                    _ProductSpecificationRepository.Add(newProductSpecification);

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.ProductSpecification;
            ViewBag.Action = "Create";
            ViewBag.ActionView = "/Catalog/ItemSpecification/Index";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var _ProductSpecification = _ProductSpecificationRepository.GetSingle(a => a.Id == Id);
            if (_ProductSpecificationRepository == null)
                return RedirectToAction("Index");

            GenericCatalogVM vm = new GenericCatalogVM(_ProductSpecification);
            ViewBag.Title = Resource.Edit + " " + Resource.ProductSpecification + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/ItemSpecification/Index";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var updateIncoterm = _ProductSpecificationRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (updateIncoterm == null)
                    return RedirectToAction("Index");

                if (_ProductSpecificationRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateIncoterm.UpdateProductSpecifications(vm, CurrentUserId, CurrentCompanyId, false);
                    _ProductSpecificationRepository.Edit(updateIncoterm);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.ProductSpecification + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.ActionView = "/Catalog/ItemSpecification/Index";
            return View("Create", vm);
        }

        #endregion
    }
}