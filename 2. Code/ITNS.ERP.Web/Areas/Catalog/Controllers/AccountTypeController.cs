using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Web.Helpers;
using System;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{

    public class AccountTypeController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<AccountType> _AccountTypeRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public AccountTypeController(
            IEntityBaseRepository<AccountType> AccountTypeRepository
            ,IComboBox ComboBoxExtensions
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _AccountTypeRepository = AccountTypeRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
        }
        #endregion

        #region Action        
        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountType/Index";
            ViewBag.AccountItemType = _ComboBoxExtensions.GetAccountItemType(true);
            ICollection<AccountTypeVM> result = new List<AccountTypeVM>();            
            try
            {
                foreach (var item in _AccountTypeRepository.GetItems(CurrentCompanyId, 0))
                    result.Add(new AccountTypeVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                   + "; Busqueda ; Catalogo Tipo Cuenta ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/AccountType/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string AccountItemTypeId)
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountType/Index";
            ViewBag.AccountItemType = _ComboBoxExtensions.GetAccountItemType(true);
            ICollection<AccountTypeVM> result = new List<AccountTypeVM>();
            try
            {
                int AccountItemType = AccountItemTypeId.ToInt32();
                foreach (var item in _AccountTypeRepository.GetItems(CurrentCompanyId, AccountItemType))
                    result.Add(new AccountTypeVM(item));
            }
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/AccountType/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountType/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.AccountType;
            ViewBag.Action = "Create";

            ViewBag.AccountItemType = _ComboBoxExtensions.GetAccountItemType(true);
            return View("AccountType");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AccountTypeVM Model)
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountType/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.AccountType;

            try
            {
                if (_AccountTypeRepository.CodeExists(Model.Code, null, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    AccountType NewItem = new AccountType();
                    NewItem.SetAccountType(Model, CurrentCompanyId, CurrentUserId, true);

                    _AccountTypeRepository.Add(NewItem);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {ModelState.AddModelError("", Resource.AnUnexpectedError);}

            ViewBag.AccountItemType = _ComboBoxExtensions.GetAccountItemType(true);
            ViewBag.ActionMenuUrl = "/Catalog/AccountType/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Create";

            return View("AccountType", Model);
        }

        public ActionResult Edit(int Id)
        {
            var ThisItem = _AccountTypeRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (ThisItem == null)
                return RedirectToAction("Index");

            AccountTypeVM Model = new AccountTypeVM(ThisItem);

            ViewBag.Title = Resource.Edit + " " + Resource.AccountType + ": " + Model.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/AccountType/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.AccountItemType = _ComboBoxExtensions.GetAccountItemType(true);
            return View("AccountType", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AccountTypeVM vm)
        {
            try
            {
                
                var ThisItem = _AccountTypeRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (ThisItem == null)
                    return RedirectToAction("Index");

                if (_AccountTypeRepository.CodeExists(vm.Code,vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    ThisItem.SetAccountType(vm, CurrentCompanyId, CurrentUserId, false);
                    _AccountTypeRepository.Edit(ThisItem);

                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.AccountType + ": " + vm.Name;
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.AccountItemType = _ComboBoxExtensions.GetAccountItemType(true);
            ViewBag.ActionMenuUrl = "/Catalog/AccountType/Edit";
            ViewBag.ActionMenuOperation = "Edit";

            return View("AccountType", vm);
        }

        #endregion

    }
}