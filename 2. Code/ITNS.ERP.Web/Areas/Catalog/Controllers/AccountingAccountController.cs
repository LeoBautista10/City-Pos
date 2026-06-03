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
using ExcelDataReader;
using System.IO;
using System.Web;
using System.Data;
using ITNS.ERP.Synchronizer;
using System.Configuration;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class AccountingAccountController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<AccountType> _AccountTypeRepository;
        private readonly IEntityBaseRepository<AccountItemType> _AccountItemTypeRepository;
        private readonly IEntityBaseRepository<SPAccountBalance> _SPAccountBalanceRepository;
        private readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public AccountingAccountController(
            IEntityBaseRepository<Account> AccountRepository
            , IEntityBaseRepository<AccountType> AccountTypeRepository
            , IEntityBaseRepository<AccountItemType> AccountItemTypeRepository
            , IEntityBaseRepository<SPAccountBalance> SPAccountBalanceRepository
            , IComboBox ComboBoxExtensions
            , IUnitOfWork _unitOfWork)
            : base(_unitOfWork)
        {
            _AccountRepository = AccountRepository;
            _AccountTypeRepository = AccountTypeRepository;
            _AccountItemTypeRepository = AccountItemTypeRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _SPAccountBalanceRepository = SPAccountBalanceRepository;
        }
        #endregion

        #region Action        
        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            ViewBag.AccountItemType = _ComboBoxExtensions.GetAccountType(true);
            ICollection<AccountVM> result = new List<AccountVM>();            
            try
            {
                foreach (var item in _AccountRepository.GetItems(CurrentCompanyId, 0))
                    result.Add(new AccountVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Busqueda ; Catalogo Tipo Cuenta ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string AccountItemTypeId)
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            ViewBag.AccountItemType = _ComboBoxExtensions.GetAccountType(true);
            ICollection<AccountVM> result = new List<AccountVM>();
            try
            {
                int AccountItemType = AccountItemTypeId.ToInt32();
                foreach (var item in _AccountRepository.GetItems(CurrentCompanyId, AccountItemType))
                    result.Add(new AccountVM(item));
            }
            
            catch { }
            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            ViewBag.ActionMenuOperation = "Detail";
            return View(result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.AccountingAccount;
            ViewBag.Action = "Create";
            ViewBag.NatureType = Nature;
            ViewBag.AccountType = _ComboBoxExtensions.GetAccountType(true);
            ViewBag.Users = _ComboBoxExtensions.GetResponsibleUserId(CurrentCompanyId, true);
            ViewBag.Accounts = _ComboBoxExtensions.GetAccountingAccounts(CurrentCompanyId, true);
            ViewBag.AccountItemType = _ComboBoxExtensions.GetAccountItemType(true);
            ViewBag.AccountGroup = _ComboBoxExtensions.GetAccountGroup(CurrentCompanyId, true);

            return View("AccountingAccount");

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AccountVM Model)
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.AccountingAccount;

            try
            {
                foreach (var modelValue in ModelState.Values)
                {
                    modelValue.Errors.Clear();
                }

                string AccountString = ""; 
                        AccountString = Model.Position1+Model.Position2 + Model.Position3 + Model.Position4; 

                if(AccountString=="")
                    ModelState.AddModelError("Account", Resource.Required);

                if (_AccountRepository.AccountExists(AccountString, null,CurrentCompanyId))
                    ModelState.AddModelError("", Resource.CodeExists);

                if (Model.Description == "" || Model.Description == null)
                    ModelState.AddModelError("Description", Resource.Required);

                //if (Model.Cat_AccountType_ParentId_FK == null)
                //    ModelState.AddModelError("Cat_AccountType_ParentId_FK", Resource.Required);

                if (Model.Cat_Account_ParentId_FK == null)
                    ModelState.AddModelError("Cat_Account_ParentId_FK", Resource.Required);

                if (Model.Nature == 0)
                    ModelState.AddModelError("Nature", Resource.Required);


                if (ModelState.IsValid)
                {
                    Account NewItem = new Account();
                    NewItem.SetAccount(Model, CurrentCompanyId, CurrentUserId, true);
                    _AccountRepository.Add(NewItem);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex) { ModelState.AddModelError("", Resource.AnUnexpectedError); Utilities.Log(9000, ex, 0); }

            ViewBag.AccountType = _ComboBoxExtensions.GetAccountType(true);
            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Action = "Create";
            ViewBag.NatureType = Nature;
            ViewBag.AccountType = _ComboBoxExtensions.GetAccountType(true);
            ViewBag.Accounts = _ComboBoxExtensions.GetAccountingAccounts(CurrentCompanyId, true);
            ViewBag.Users = _ComboBoxExtensions.GetResponsibleUserId(CurrentCompanyId, true);
            ViewBag.AccountGroup = _ComboBoxExtensions.GetAccountGroup(CurrentCompanyId, true);

            return View("AccountingAccount", Model);
        }

        public ActionResult Edit(int Id)
        {
            var ThisItem = _AccountRepository.GetAll().FirstOrDefault(a => a.Id == Id);
            if (ThisItem == null)
                return RedirectToAction("Index");

            AccountVM Model = new AccountVM(ThisItem);

            ViewBag.Title = Resource.Edit + " " + Resource.AccountingAccount + ": " + Model.Description.TrimEnd(); 
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.NatureType = Nature;
            ViewBag.AccountType = _ComboBoxExtensions.GetAccountType(true);
            ViewBag.Accounts = _ComboBoxExtensions.GetAccountingAccounts(CurrentCompanyId,true);
            ViewBag.Users = _ComboBoxExtensions.GetResponsibleUserId(CurrentCompanyId, true);
            ViewBag.AccountGroup = _ComboBoxExtensions.GetAccountGroup(CurrentCompanyId, true);
            return View("AccountingAccount", Model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(AccountVM Model)
        {
            try
            {
                var ThisItem = _AccountRepository.GetAll().FirstOrDefault(a => a.Id == Model.Id);
                if (ThisItem == null)
                    return RedirectToAction("Index");
                foreach (var modelValue in ModelState.Values)
                {
                    modelValue.Errors.Clear();
                }

                string AccountString = "";
                AccountString = Model.Position1 + Model.Position2 + Model.Position3 + Model.Position4;

                if (AccountString == "")
                    ModelState.AddModelError("Account", Resource.Required);
                  
                if (Model.Description == "" || Model.Description == null)
                    ModelState.AddModelError("Description", Resource.Required);

                //if (Model.Cat_AccountType_ParentId_FK == null)
                //    ModelState.AddModelError("Cat_AccountType_ParentId_FK", Resource.Required);

                if (Model.Cat_Account_ParentId_FK == null)
                    ModelState.AddModelError("Cat_Account_ParentId_FK", Resource.Required);

                if (Model.Nature == 0)
                    ModelState.AddModelError("Nature", Resource.Required);


                if (ModelState.IsValid)
                {
                    ThisItem.SetAccount(Model, CurrentCompanyId, CurrentUserId, false);
                    _AccountRepository.Edit(ThisItem);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                } 
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.AccountingAccount + ": " + Model.Description.TrimEnd();
            ViewBag.Icon = "fa fa-pencil";
            ViewBag.Action = "Edit";

            ViewBag.NatureType = Nature;
            ViewBag.AccountType = _ComboBoxExtensions.GetAccountType(true);
            ViewBag.Accounts = _ComboBoxExtensions.GetAccountingAccounts(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Users = _ComboBoxExtensions.GetResponsibleUserId(CurrentCompanyId, true);
            ViewBag.AccountGroup = _ComboBoxExtensions.GetAccountGroup(CurrentCompanyId, true);

            return View("AccountingAccount", Model);
        }

        public ActionResult UploadCatalog()
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            ViewBag.ActionMenuOperation = "Edit";
            return View();
        }

        #endregion

        #region AJAX

        [HttpPost]
        public ActionResult UploadCatalog(HttpPostedFileBase excel)
        {
            string result = "";
            string filePath = "";
            try
            {
                if (excel != null)
                {
                    var InputFileName = Path.GetFileName(excel.FileName);
                    if (InputFileName.Length > 0)
                    {
                        string[] aExtensions = { ".xls", ".xlsx" };
                        if (ExtensionIsValid(aExtensions, InputFileName))
                        {
                            var ServerSavePath = HttpRuntime.CodegenDir;
                            if (Directory.Exists(ServerSavePath))
                            {
                                filePath = ServerSavePath + @"\" + InputFileName;
                                excel.SaveAs(filePath);
                            }
                        }
                        else
                        {
                            result = "Error: Archivo inválido.";
                        }
                    }
                }
                if (result == "")
                {
                    if (filePath != "")
                    {
                        string Connection = ConfigurationManager.ConnectionStrings["ERPConnection"].ToString();

                        if (User.IsInRole("Admin"))
                            Program.UpdateAccountingAccountCatalog(filePath, CurrentCompanyId, Connection);

                        result = "Proceso terminado.";
                    }
                    else
                    {
                        result = "Error: No se recibió ningún archivo.";
                    }
                }
            }
            catch (Exception ex) { result = "Error: " + ex.Message; }

            return Json(result);
        }

        [HttpPost]
        public ActionResult CheckUpdateStatus(DateTime dt)
        {
            ViewBag.ActionMenuUrl = "/Catalog/AccountingAccount/Index";
            double items = _AccountRepository.GetAll().Where(a => a.Created_Date >= dt || a.Modified_Date >= dt).Count();
            return Json(items.ToString());
        }

        #endregion

        #region Private
        private IEnumerable<SelectListItem> Nature
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Debtor, Value = 1.ToString() }; 
                yield return new SelectListItem { Text = Resource.Creditor, Value = 2.ToString() };
            }
        }
        private IEnumerable<SelectListItem> Affectable
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Yes, Value = 1.ToString() };
                yield return new SelectListItem { Text = Resource.No, Value = 0.ToString() };
            }
        }
        private bool ExtensionIsValid(string[] ext, string fileName)
        {
            for (var i = 0; i < ext.Length; i++)
                if (fileName.Contains(ext[i]))
                    return true;

            return false;
        }
        #endregion
    }
}