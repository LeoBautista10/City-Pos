using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Model;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Data.Extensions.Catalog;
using System.Data.Entity.Validation;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class InvoicePCommentController : BaseController
    {
        // GET: Catalog/InvoicePComment
        #region Properties
        private readonly IEntityBaseRepository<InvoicePComment> _InvoicePCommentRepository;
        #endregion

        #region Constructor
        public InvoicePCommentController(IEntityBaseRepository<InvoicePComment> providerController
            , IUnitOfWork _iunitOfWork) : base(_iunitOfWork)
        {
            _InvoicePCommentRepository = providerController;
        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> result = new List<GenericCatalogVM>();
            try
            {
                foreach (var item in _InvoicePCommentRepository.GetAll())
                    result.Add(new GenericCatalogVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
             + "; Busqueda ; Catalogo  InvoicePComment ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            //ViewBag.ActionView = "/Catalog/InvoicePComment/Index";
            return View(result);
        }


        public ActionResult Create()
        {
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Comments + " " + Resource.Invoice + " " + Resource.Provider;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            //ViewBag.ActionView = "/Catalog/InvoicePComment/Index";
            return View("InvoicePComment");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GenericCatalogVM vm)
        {
            try
            {
                if (_InvoicePCommentRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    InvoicePComment newInvoicePComment = new InvoicePComment();
                    newInvoicePComment.UpdateInvoicePComment(vm, CurrentUserId, CurrentCompanyId, true);
                    _InvoicePCommentRepository.Add(newInvoicePComment);

                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Comments + " " + Resource.Invoice + " " + Resource.Provider;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            //ViewBag.ActionView = "/Catalog/InvoicePComment/Index";
            return View("InvoicePComment", vm);
        }

        public ActionResult Edit(int Id)
        {
            var _InvoicePComment = _InvoicePCommentRepository.GetSingle(a => a.Id == Id);
            if (_InvoicePComment == null)
                return RedirectToAction("Index");

            GenericCatalogVM vm = new GenericCatalogVM(_InvoicePComment);
            ViewBag.Title = Resource.Edit + " " + Resource.Comments + " " + Resource.Invoice + " " + Resource.Provider;
            ViewBag.Action = "Edit";
            //ViewBag.ActionView = "/Catalog/InvoicePComment/Index";
            return View("InvoicePComment", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var updateInvoicePComment = _InvoicePCommentRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (updateInvoicePComment == null)
                    return RedirectToAction("Index");

                if (_InvoicePCommentRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    updateInvoicePComment.UpdateInvoicePComment(vm, CurrentUserId, CurrentCompanyId, true);
                    _InvoicePCommentRepository.Edit(updateInvoicePComment);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Comments + " " + Resource.Invoice + " " + Resource.Provider;
            ViewBag.Action = "Edit";
            //ViewBag.ActionView = "/Catalog/InvoicePComment/Index";
            return View("InvoicePComment", vm);
        }

        #endregion
    }
}