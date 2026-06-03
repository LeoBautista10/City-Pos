using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using System;


namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{

    public class AccountItemTypeController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<AccountItemType> _AccountItemTypeRepository;
        #endregion

        #region Constructor
        public AccountItemTypeController(
            IEntityBaseRepository<AccountItemType> AccountItemTypeRepository
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _AccountItemTypeRepository = AccountItemTypeRepository;
        }
        #endregion

        #region Action        
        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";
            ICollection<AccountItemTypeVM> result = new List<AccountItemTypeVM>();
            try
            {
                foreach (var item in _AccountItemTypeRepository.GetAll())
                    result.Add(new AccountItemTypeVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Cuenta ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }

            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.AccountItemType;
            ViewBag.Action = "Create";

            return View("AccountItemType");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AccountItemTypeVM Model)
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.AccountItemType;


            try
            {
                if (_AccountItemTypeRepository.CodeExists(Model.Code, null))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    AccountItemType NewItem = new AccountItemType();
                    NewItem.SetAccountItemType(Model, CurrentCompanyId, CurrentUserId, true);

                    _AccountItemTypeRepository.Add(NewItem);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {ModelState.AddModelError("", Resource.AnUnexpectedError);}

            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Create";

            return View("AccountItemType", Model);
        }

        public ActionResult Edit(int Id)
        {
            var ThisItem = _AccountItemTypeRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (ThisItem == null)
                return RedirectToAction("Index");

            AccountItemTypeVM Model = new AccountItemTypeVM(ThisItem);
            

            ViewBag.Title = Resource.Edit + " " + Resource.AccountItemType + ": " + Model.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            return View("AccountItemType", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AccountItemTypeVM vm)
        {
         
            try
            {
                
                var ThisItem = _AccountItemTypeRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (ThisItem == null)
                    return RedirectToAction("Index");
                

                if (_AccountItemTypeRepository.CodeExists(vm.Code,vm.Id))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    ThisItem.SetAccountItemType(vm, CurrentCompanyId, CurrentUserId, false);
                    _AccountItemTypeRepository.Edit(ThisItem);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }


            ViewBag.Title = Resource.Edit + " " + Resource.AccountItemType + ": " + vm.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/AccountItemType/Edit";
            ViewBag.ActionMenuOperation = "Edit";

            return View("AccountItemType", vm);
        }

        #endregion
        
    }
}