using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Catalog;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace ITNS.ERP.Web.Areas.Catalog.Controllers
{
    public class ProviderController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<ProviderGroup> _ProviderGroupRepository;
        private readonly IEntityBaseRepository<ProviderLogistic> _ProviderLogisticRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<ProviderItems> _ProviderItemsRepository;
        private readonly IEntityBaseRepository<ProviderAccountExpense> _ProviderAccountExpenseRepository;
        private readonly IEntityBaseRepository<ProviderReciveFrom> _ProviderReciveFromRepository;
        protected readonly IComboBox _IComboBox;

        #endregion

        #region Constructor 
        public ProviderController(
            IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<ProviderGroup> ProviderGroupRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<ProviderLogistic> ProviderLogisticRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<ProviderItems> ProviderItemsRepository
            , IEntityBaseRepository<ProviderAccountExpense> ProviderAccountExpenseRepository
            , IEntityBaseRepository<ProviderReciveFrom> ProviderReciveFromRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _ProviderRepository = ProviderRepository;
            _ProviderGroupRepository = ProviderGroupRepository;
            _IComboBox = IComboBox;
            _CompanyRepository = CompanyRepository;
            _ProviderLogisticRepository = ProviderLogisticRepository;
            _ArticleRepository = ArticleRepository;
            _ProviderItemsRepository = ProviderItemsRepository;
            _ProviderAccountExpenseRepository = ProviderAccountExpenseRepository;
            _ProviderReciveFromRepository = ProviderReciveFromRepository;
        }
        #endregion

        #region Action

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Provider/Index";

            ICollection<ProviderVM> Result = new List<ProviderVM>();
            try
            {
                foreach (var item in _ProviderRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Active==true).OrderBy(a => a.Code))
                    Result.Add(new ProviderVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo Proveedor ;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch { }

            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? CurrencyId, int? GroupId, bool? Foreign, bool Active)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Provider/Index";

            ICollection<ProviderVM> Result = new List<ProviderVM>();
            try
            {
                var Data = _ProviderRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                && (GroupId == null || a.ProviderGroup.FirstOrDefault().Cat_GroupId_FK == GroupId)
                && (Foreign == null || a.Foreign == Foreign)
                && a.Active == Active
                ).OrderBy(a => a.Code);

                foreach (var item in Data)
                    Result.Add(new ProviderVM(item));
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);

            return View(Result);
        }


        public ActionResult GetExcelProvider(int? CurrencyId, int? GroupId, bool? Foreign)
        {
            try
            {
                DataTable dt = new DataTable();

                dt.Columns.Add(Resource.Code, typeof(string));
                dt.Columns.Add(Resource.Name, typeof(string));
                dt.Columns.Add(Resource.RFC, typeof(string));
                dt.Columns.Add(Resource.LegalName, typeof(string));
                dt.Columns.Add(Resource.Currency, typeof(string));
                dt.Columns.Add(Resource.FullAddres, typeof(string));
                dt.Columns.Add(Resource.Account, typeof(string));
                dt.Columns.Add(Resource.PaymentTerm, typeof(string));
                dt.Columns.Add(Resource.Email, typeof(string));
                dt.Columns.Add(string.Format("{0} {1}", Resource.Email, Resource.Notification), typeof(string));
                dt.Columns.Add(Resource.Group, typeof(string));
                dt.Columns.Add(Resource.ExpenseAccount, typeof(string));
                dt.Columns.Add(Resource.Foreign, typeof(string));
                dt.Columns.Add(Resource.Active, typeof(string));
                dt.Columns.Add(Resource.Indirect, typeof(string));
                dt.Columns.Add(Resource.Retention, typeof(string));
                dt.Columns.Add(Resource.Created, typeof(string));
                dt.Columns.Add(Resource.Accounts, typeof(string));

                for (int i = 0; i < dt.Columns.Count; i++)
                    dt.Columns[i].AllowDBNull = true;

                var Data = _ProviderRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                && (CurrencyId == null || a.Cat_CurrencyId_FK == CurrencyId)
                && (GroupId == null || a.ProviderGroup.FirstOrDefault().Cat_GroupId_FK == GroupId)
                && (Foreign == null || a.Foreign == Foreign)
                ).OrderBy(a => a.Code);




                foreach (var item in Data)
                {
                    var detail = new ProviderVM(
                        item
                        );

                    var listAccounts = item.ProviderAccountExpense != null
                        ? item.ProviderAccountExpense
                        .Select(exp => $"{exp.Account.FullAccount}")
                        .ToList()
                        : new List<string>();


                    string accountsString = string.Join("; ", listAccounts);
                    dt.Rows.Add(
                        detail.Code,
                        detail.Name,
                        detail.RFC,
                        detail.LegalName,
                        detail.Currency,
                        detail.FullAddres,
                        detail.Account,
                        detail.PaymentTerm,
                        detail.Email,
                        detail.EmailNotification,
                        detail.Groups,
                        detail.Account_Expense,
                        detail.Foreign == true ? "Si" : "No",
                        detail.Active == true ? "Si" : "No",
                        detail.Indirect == true ? "Si" : "No",
                        detail.Retention == true ? "Si" : "No",
                        detail.Created_Date,
                        accountsString

                     );
                }


                string fileName = string.Format("{0}", Resource.Provider);

                var fileBytes = Utilities.DataTableToExcel(dt, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));


            }
            catch (Exception e) { return Content("No file name provided"); }
        }



        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Catalog/Provider/Index";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.Branch = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.PP_ProviderAccount = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PP_ProviderAccount;

            bool Admin = false;
            if (User.IsInRole("Admin") || User.IsInRole("Contralor"))
                Admin = true;

            ViewBag.EditAccount = Admin;

            ProviderVM vm = new ProviderVM()
            {
                CodeAutogenerate = _CompanyRepository.CodeAutogenerateProvider(CurrentCompanyId)
            };

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Provider;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.PayTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UserInCharge = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.TypeLogistic = _IComboBox.GetTypeLogistic();
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _IComboBox.GetSatTaxRegime(true);
            return View("Provider", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ProviderVM vm)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Provider/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {

                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Contralor"))
                    Admin = true;

                ViewBag.EditAccount = Admin;
                ViewBag.Branch = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
                ViewBag.PP_ProviderAccount = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PP_ProviderAccount;

                if (_ProviderRepository.RfCcExists(vm.RFC, null, CurrentCompanyId))
                    ModelState.AddModelError("RFC", Resource.RFCExists);

                if (vm.Code != "" || vm.Code != null)
                {
                    if (_ProviderRepository.CodeExists(vm.Code, null, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);
                }

                if (vm.RelationToSpecificItems)
                {
                    if (vm.Lst_items != null && !vm.Lst_items.Any(a => a.Selected))
                        ModelState.AddModelError("Lst_items", Resource.LinkAtLeastOneItem);


                }


                if (ModelState.IsValid)
                {
                    vm.Code = vm.CodeAutogenerate ? _ProviderRepository.NextCode(CurrentCompanyId).ToString() : vm.Code;


                    Provider newProvider = new Provider();
                    vm.CompanyId = CurrentCompanyId;
                    newProvider.UpdateProvider(vm, CurrentUserId, true, Admin);

                    if (vm.JsonExpenseAccount != "" && vm.JsonExpenseAccount != null)
                    {
                        var ListItem = new JavaScriptSerializer().
                          Deserialize<List<ProviderExpenseAccountVM>>(vm.JsonExpenseAccount);

                        foreach (var i in ListItem)
                        {
                            ProviderAccountExpense WD = new ProviderAccountExpense();
                            WD.Cat_AccountId_FK = i.Cat_AccountId_FK;
                            WD.Created_User = CurrentUserId;
                            WD.Created_Date = DateTime.Now;
                            newProvider.ProviderAccountExpense.Add(WD);
                        }
                    }

                    _ProviderRepository.Add(newProvider);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Catalog + ": " + Resource.Add + " " + Resource.Provider;
            ViewBag.Action = "Create";
            ViewBag.Return = null;
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.PayTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UserInCharge = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.TypeLogistic = _IComboBox.GetTypeLogistic();
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _IComboBox.GetSatTaxRegime(true);

            return View("Provider", vm);
        }

        public ActionResult Edit(int Id)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Provider/Index";
            ViewBag.ActionMenuOperation = "Edit";

            Provider _Provider = new Provider();

            bool Admin = false;
            if (User.IsInRole("Admin") || User.IsInRole("Contralor"))
                Admin = true;

            ViewBag.EditAccount = Admin;
            ViewBag.Branch = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            ViewBag.PP_ProviderAccount = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PP_ProviderAccount;

            _Provider = _ProviderRepository.GetSingle(a => a.Id == Id);

            ProviderVM vm = new ProviderVM(_Provider)
            {
                CodeAutogenerate = _CompanyRepository.CodeAutogenerateProvider(CurrentCompanyId)
            };
            ViewBag.Title = Resource.Edit + " " + Resource.Provider + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.PayTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UserInCharge = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.TypeLogistic = _IComboBox.GetTypeLogistic();
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _IComboBox.GetSatTaxRegime(true);

            return View("Provider", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ProviderVM vm)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Provider/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {

                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Contralor"))
                    Admin = true;

                ViewBag.EditAccount = Admin;
                ViewBag.Branch = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
                ViewBag.PP_ProviderAccount = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PP_ProviderAccount;

                var updateProvider = _ProviderRepository.GetAll().FirstOrDefault(a => a.Id == vm.Id);

                if (updateProvider == null)
                    return RedirectToAction("Index");

                if (vm.Code != "" || vm.Code != null)
                {
                    if (_ProviderRepository.CodeExists(vm.Code, vm.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);
                }

                if (_ProviderRepository.RfCcExists(vm.RFC, vm.Id, CurrentCompanyId))
                    ModelState.AddModelError("RFC", Resource.RFCExists);


                if (vm.RelationToSpecificItems)
                {
                    if (vm.Lst_items != null && !vm.Lst_items.Any(a => a.Selected))
                        ModelState.AddModelError("Lst_items", Resource.LinkAtLeastOneItem);


                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        if (!vm.ReciveFrom)
                        {
                            var ReciveFrom = _ProviderReciveFromRepository.FindBy(x => x.Cat_ProviderId_FK == vm.Id);
                            if (ReciveFrom != null && ReciveFrom.Any())
                            {
                                foreach (var item in ReciveFrom)
                                {
                                    item.Active = false;
                                    _ProviderReciveFromRepository.Edit(item);
                                }
                            }

                        }

                        vm.Code = vm.CodeAutogenerate ? _ProviderRepository.NextCode(CurrentCompanyId).ToString() : vm.Code;
                        _ProviderGroupRepository.DeleteWhere(a => a.Cat_ProviderId_FK == updateProvider.Id);
                        _ProviderLogisticRepository.DeleteWhere(a => a.Cat_ProviderId_FK == updateProvider.Id);
                        _ProviderItemsRepository.DeleteWhere(a => a.Cat_ProviderId_FK == updateProvider.Id);
                        _ProviderAccountExpenseRepository.DeleteWhere(a => a.Cat_ProviderId_FK == updateProvider.Id);
                        updateProvider.UpdateProvider(vm, CurrentUserId, false, Admin);


                        if (vm.JsonExpenseAccount != "" && vm.JsonExpenseAccount != null)
                        {
                            var ListItem = new JavaScriptSerializer().
                              Deserialize<List<ProviderExpenseAccountVM>>(vm.JsonExpenseAccount);

                            foreach (var i in ListItem)
                            {
                                ProviderAccountExpense WD = new ProviderAccountExpense();
                                WD.Cat_AccountId_FK = i.Cat_AccountId_FK;
                                WD.Created_User = CurrentUserId;
                                WD.Created_Date = DateTime.Now;
                                updateProvider.ProviderAccountExpense.Add(WD);
                            }
                        }


                        _ProviderRepository.Edit(updateProvider);
                        _unitOfWork.Commit();

                        scope.Complete();
                    }

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Edit + " " + Resource.Provider + ": " + vm.Name;
            ViewBag.Action = "Edit";
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.PayTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UserInCharge = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.TypeLogistic = _IComboBox.GetTypeLogistic();
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _IComboBox.GetSatTaxRegime(true);

            return View("Provider", vm);
        }

        public ActionResult Detail(int Id)
        {
            ViewBag.ActionMenuUrl = "/Catalog/Provider/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ProviderVM vm = new ProviderVM();
            try
            {

                bool Admin = false;
                if (User.IsInRole("Admin") || User.IsInRole("Contralor"))
                    Admin = true;

                ViewBag.EditAccount = Admin;
                ViewBag.Branch = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
                ViewBag.PP_ProviderAccount = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.PP_ProviderAccount;

                var _Provider = _ProviderRepository.GetSingle(a => a.Id == Id);

                if (_Provider == null)
                    return RedirectToAction("Index");
                vm = new ProviderVM(_Provider);
            }
            catch { return RedirectToAction("Index"); }

            ViewBag.Title = Resource.Detail + " " + Resource.Provider + ": " + vm.Name;
            ViewBag.Action = "Detail";
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.PayTerm = _IComboBox.GetPaymentTerm(CurrentCompanyId, true);
            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.UserInCharge = _IComboBox.GetUserByCompany(CurrentCompanyId);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Group = _IComboBox.GetGroup(CurrentCompanyId, true);
            ViewBag.TypeLogistic = _IComboBox.GetTypeLogistic();
            ViewBag.Brands = _IComboBox.GetBrands(CurrentCompanyId, true);
            ViewBag.SAT_TaxRegime = _IComboBox.GetSatTaxRegime(true);

            return View("Provider", vm);
        }
        #endregion

        #region Ajax
        [HttpPost]
        public ActionResult GetStatesForCountry(int country)
        {
            return Json(_IComboBox.GetState(country, true));
        }

        [HttpPost]
        public ActionResult GetCitysForState(int state)
        {
            return Json(_IComboBox.GetCity(state, true));
        }

        [HttpPost]
        public ActionResult GetItemsBygroup(int? ProviderId, List<int> Groups)
        {
            ProviderVM providerVM = new ProviderVM();
            try
            {



                ICollection<int> TypeProducts = new List<int>
                {
                    1,//Materia Prima
                    3,//Miceleanos
                    5,//Inderectos
                    4//Servicio
                };
                var items = _ArticleRepository.FindBy(a => Groups.Contains(a.SubGroup.Cat_GroupId_FK) && a.ArticleTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK)) && a.Active);

                List<ProviderItemsVM> lst_ProviderItemsVM = new List<ProviderItemsVM>();
                if (items != null)
                {
                    foreach (var item in items)
                        lst_ProviderItemsVM.Add(new ProviderItemsVM(item));

                    if (ProviderId != null)
                    {
                        var Providerdata = _ProviderRepository.GetSingle(a => a.Id == ProviderId);

                        if (Providerdata != null)
                        {
                            var SelectedItems = Providerdata.ProviderItems.Select(a => a.Cat_ItemId_FK).ToList();

                            foreach (var item in lst_ProviderItemsVM)
                            {
                                if (SelectedItems.Contains(item.ItemId))
                                    item.Selected = true;
                            }
                        }
                    }

                    providerVM.Lst_items = lst_ProviderItemsVM;


                }


            }
            catch (Exception e)
            {

                return Json(0);
            }
            return PartialView("pv_items", providerVM);
        }

        public ActionResult GetDataExpenseAccount(int Id)
        {

            List<ProviderExpenseAccountVM> device = new List<ProviderExpenseAccountVM>();
            try
            {
                foreach (var s in _ProviderAccountExpenseRepository.GetAll().Where(w => w.Cat_ProviderId_FK == Id))
                {
                    device.Add(new ProviderExpenseAccountVM(s));
                }

            }
            catch { }

            return Json(device);
        }


      

        public ActionResult AddReciveFrom(ProviderReciveFromVM vm)
        {
            try
            {
                if (vm.Cat_ProviderId==null)
                    return Json(0);

                if (ModelState.IsValid)
                {
                    ProviderReciveFrom newRecive = new ProviderReciveFrom();

                    newRecive.UpdateReciveFrom(vm, CurrentUserId, true);

                    _ProviderReciveFromRepository.Add(newRecive);

                    _unitOfWork.Commit();

                    return Json(1);

                }
                return Json(0);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult UpdateReciveFrom(ProviderReciveFromVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var Data = _ProviderReciveFromRepository.FindBy(a => a.Cat_ProviderId_FK == vm.Cat_ProviderId).Count();
                    if (Data == 1 && !vm.Active)
                        return Json("-1");

                    var data = _ProviderReciveFromRepository.GetSingle(a =>  a.Id==vm.Id);

                    if (data==null)
                        return Json(0);
                    data.UpdateReciveFrom(vm, CurrentUserId, false);
                    _ProviderReciveFromRepository.Edit(data);

                    _unitOfWork.Commit();

                    return Json(1);
                }
                return Json(0);
            }
            catch (Exception)
            {

                throw;
            }
        }



     
        [HttpPost]
        public ActionResult GetReciveFrom(int Cat_ProviderId)
        {
            try
            {
                var data = _ProviderReciveFromRepository.FindBy(a => a.Cat_ProviderId_FK == Cat_ProviderId && a.Active);
                if (data == null)
                    return Json(0);

                List<ProviderReciveFromVM> lst = new List<ProviderReciveFromVM>();
                foreach (var item in data)
                    lst.Add(new ProviderReciveFromVM(item));

                return Json(lst);
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult getReciveFromEdit(int Id)
        {
            try
            {
                var data = _ProviderReciveFromRepository.GetSingle(a => a.Id == Id);
                if (data == null)
                    return Json(0);

                return Json(new ProviderReciveFromVM(data));

               
            }
            catch
            {
                return Json(0);
            }
        }





        #endregion

        #region Private

        #endregion
    }
}