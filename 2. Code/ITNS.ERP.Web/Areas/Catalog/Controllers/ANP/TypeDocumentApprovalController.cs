using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog.ANP;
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

namespace ITNS.ERP.Web.Areas.Catalog.Controllers.ANP
{
    public class TypeDocumentApprovalController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<TypeDocumentApproval> _TypeDocumentApprovalRepository;
        #endregion
        #region Constructor
        public TypeDocumentApprovalController(
            IEntityBaseRepository<TypeDocumentApproval> TypeDocumentApprovalRepository,
             IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _TypeDocumentApprovalRepository = TypeDocumentApprovalRepository;
        }
        #endregion
        // GET: Catalog/TypeDocumentApproval
        public ActionResult Index()
        {
            ICollection<GenericCatalogVM> lst_ExpeneType = new List<GenericCatalogVM>();

            _TypeDocumentApprovalRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId)
                                  .ToList()
                                  .ForEach(_expenseType => lst_ExpeneType.Add(new GenericCatalogVM(_expenseType)));

            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Catalog, Resource.Type, Resource.DocumentsForApproval);


            return View("Index", lst_ExpeneType);
        }


        public ActionResult Create()
        {
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.New, Resource.Type, Resource.DocumentsForApproval);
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
                    if (_TypeDocumentApprovalRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    TypeDocumentApproval NewTypeDocumentApproval = new TypeDocumentApproval();
                    NewTypeDocumentApproval.UpdateExpenseType(vm, CurrentUserId, CurrentCompanyId, true);
                    _TypeDocumentApprovalRepository.Add(NewTypeDocumentApproval);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.New, Resource.Type, Resource.DocumentsForApproval);
            ViewBag.Action = "Create";
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            GenericCatalogVM vm = new GenericCatalogVM();
            try
            {
                var Data = _TypeDocumentApprovalRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId);

                if (Data == null)
                    return RedirectToAction("Index");
                vm = new GenericCatalogVM(Data);
            }
            catch
            {
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Edit, Resource.Type, Resource.DocumentsForApproval);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GenericCatalogVM vm)
        {
            try
            {
                var Data = _TypeDocumentApprovalRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (Data == null)
                    ModelState.AddModelError("", Resource.NoDataFound);

                if (ModelState.IsValid)
                    if (_TypeDocumentApprovalRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Data.UpdateExpenseType(vm, CurrentUserId, CurrentCompanyId, false);
                    _TypeDocumentApprovalRepository.Edit(Data);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}: {1} {2}", Resource.Edit, Resource.Type, Resource.DocumentsForApproval);
            ViewBag.Action = "Edit";

            return View("Create", vm);
        }


    }
}