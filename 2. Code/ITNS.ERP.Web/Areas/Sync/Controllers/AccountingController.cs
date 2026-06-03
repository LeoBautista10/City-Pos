using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Sync;
using ITNS.ERP.Web.ViewModels.Warehouses;
using System;
using System.Collections.Generic;
using System.Transactions;
using System.Web.Mvc;
using System.Linq;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Services;
using System.Collections;
using System.Data.Entity;
using ITNS.ERP.Data;
using ITNS.ERP.Web.ViewModels.Catalog;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.IO;
using System.Data;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel;
using NPOI.XSSF.UserModel;
using ITNS.ERP.Web.ViewModels;

namespace ITNS.ERP.Web.Areas.Sync.Controllers
{
    public class AccountingController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        private readonly IEntityBaseRepository<SyncPOLDetail> _SyncPOLDetailRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<Policy> _PolicyRepository;
        private readonly IEntityBaseRepository<PolicyItem> _PolicyItemRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<PolicyProcessType> _PolicyProcessTypeRepository;
        private readonly IEntityBaseRepository<GeneralAccount> _GeneralAccountRepository;
        private readonly IEntityBaseRepository<Kpi_CenterCostExp> _Kpi_CenterCostExpRepository;
        private readonly IEntityBaseRepository<CompanyGeneralAccount> _CompanyGeneralAccountRepository;
        protected readonly IComboBox _IComboBox;
        protected readonly PolicyService _IPolicyService;
        #endregion

        #region Constructor 
        public AccountingController(
            IEntityBaseRepository<Company> CompanyRepository
            ,IEntityBaseRepository<SyncPOL> SyncPOLRepository
            ,IEntityBaseRepository<SyncPOLDetail> SyncPOLDetailRepository
            ,IEntityBaseRepository<Currency> CurrencyRepository
            ,IEntityBaseRepository<Account> AccountRepository
            ,IEntityBaseRepository<Policy> PolicyRepository
            ,IEntityBaseRepository<PolicyItem> PolicyItemRepository
            ,IEntityBaseRepository<Parameter> ParameterRepository
            ,IEntityBaseRepository<PolicyProcessType> PolicyProcessTypeRepository
            ,IEntityBaseRepository<GeneralAccount> GeneralAccountRepository
            ,IEntityBaseRepository<CompanyGeneralAccount> CompanyGeneralAccountRepository
            , IEntityBaseRepository<Kpi_CenterCostExp> Kpi_CenterCostExpRepository
            , IComboBox IComboBox
            , PolicyService IPolicyService
            ,IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _Kpi_CenterCostExpRepository = Kpi_CenterCostExpRepository;
            _CompanyRepository = CompanyRepository;
            _SyncPOLRepository = SyncPOLRepository;
            _SyncPOLDetailRepository = SyncPOLDetailRepository;
            _CurrencyRepository = CurrencyRepository;
            _AccountRepository = AccountRepository;
            _IComboBox = IComboBox;
            _IPolicyService = IPolicyService;
            _PolicyRepository = PolicyRepository;
            _PolicyItemRepository = PolicyItemRepository;
            _ParameterRepository = ParameterRepository;
            _PolicyProcessTypeRepository = PolicyProcessTypeRepository;
            _GeneralAccountRepository = GeneralAccountRepository;
            _CompanyGeneralAccountRepository = CompanyGeneralAccountRepository;
        }
        #endregion

        #region Actions

        public ActionResult GetExcelPolicies(DateTime? DateStart, DateTime? DateEnd, int? PolicyProcessType, int? TypeDate, int? PolicyType, int? Status, string Search)
        {
            try
            {
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Date+" "+Resource.Policy, typeof(DateTime));
                DT.Columns.Add(Resource.CreatedDate, typeof(DateTime));
                DT.Columns.Add(Resource.PolicyType, typeof(string));
                DT.Columns.Add(Resource.PolicyProcessType, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(double));
                DT.Columns.Add(Resource.Concept, typeof(string));
                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add(Resource.Result+" CompaqI", typeof(string));
                DT.Columns.Add("Total Pesos", typeof(decimal));
                DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));

                decimal MX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                string Prefix = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                var Policies = _SyncPOLRepository.FindBy(
                        a => ((a.Record_Original_Date >= DateStart
                        && a.Record_Original_Date < DbFunctions.AddDays(DateEnd, 1) && TypeDate == 0 && Search == "") ||
                        (a.Created_Date >= DateStart
                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) && TypeDate == 1 && Search == "")
                        || (a.Concept.ToUpper().Contains(Search.ToUpper())
                        || a.Ammount.ToString().Contains(Search.ToUpper())
                        ))
                        && a.ReferenceId > 0
                        && a.Cat_CompanyId_FK == CurrentCompanyId
                        && (PolicyProcessType == null || a.Sys_PolicyProcessTypeId_FK == PolicyProcessType)
                        && (PolicyType == null || a.Cat_PolicyTypeId_FK == PolicyType)
                        && (Status == null || a.Sys_SyncPOLStatusId_FK == Status)
                    ).Distinct().OrderBy(a => a.Record_Original_Date);

                foreach (var item in Policies)
                {
                    SyncPOLVM DataVm = new SyncPOLVM(item, true);
                    DT.Rows.Add(
                        DataVm.Record_Original_Date,
                        DataVm.Created_Date,
                        DataVm.PolicyType,
                        DataVm.ProcessType,
                        DataVm.Folio,
                        DataVm.Concept,
                        DataVm.StatusDescription,
                        DataVm.SyncPOLResult,
                        DataVm.Ammount,
                        DataVm.ExchangeRate
                        
                        ) ;
                }

                string fileName = string.Format("{0}_{1}_{2}", Resource.Policies, DateStart.Value.ToString("yyyy_MM_dd"), DateEnd.Value.ToString("yyyy_MM_dd"));
                var fileBytes = Utilities.DataTableToExcel(DT, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));
            }
            catch
            {
                return Content(Resource.AnUnexpectedError);
            }
        }

        public ActionResult SyncPol()
        {

            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            DateTime DateStart = new DateTime(year, month, 1);
            DateTime DateEnd = DateTime.Now;

            ICollection<SyncPOLVM> Result = new List<SyncPOLVM>();
            try
            { 
            }
            catch (Exception ex) { Utilities.Log(-1, ex, 0); }

            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.PolicyType = _IComboBox.GetPolicyType(true);
            ViewBag.Status = CmbStatus;
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(Result);
        }

        [HttpPost]
        public ActionResult SyncPol(DateTime? DateStart, DateTime? DateEnd, int? PolicyProcessType, int? TypeDate, int? PolicyType, string Search, int? Status)
        {

            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            if (DateStart == null)
                DateStart = new DateTime(year, month, 1);

            if (DateEnd == null)
                DateEnd = DateTime.Now;


            ICollection<SyncPOLVM> Result = new List<SyncPOLVM>();
            try
            {
                
                var DataPol = _SyncPOLRepository.FindBy(
                        a => ((a.Record_Original_Date >= DateStart
                        && a.Record_Original_Date < DbFunctions.AddDays(DateEnd, 1) && TypeDate==0 && Search == "") ||
                        (a.Created_Date >= DateStart
                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) && TypeDate == 1 && Search == "")
                        || ( a.Concept.ToUpper().Contains(Search.ToUpper())
                        || a.Ammount.ToString().Contains(Search.ToUpper())
                        ) )
                        && a.ReferenceId > 0
                        && a.Cat_CompanyId_FK == CurrentCompanyId
                        && (PolicyProcessType == null || a.Sys_PolicyProcessTypeId_FK == PolicyProcessType)
                        && (Status == null || a.Sys_SyncPOLStatusId_FK == Status)
                        && (PolicyType == null || a.Cat_PolicyTypeId_FK == PolicyType)
                          
                    ).Distinct().OrderBy(a => a.Record_Original_Date);


                foreach (var item in DataPol)
                    Result.Add(new SyncPOLVM(item, true));
            }
            catch { }
            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.PolicyType = _IComboBox.GetPolicyType(true);
            ViewBag.Status = CmbStatus;
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            return View(Result);
        }

        public ActionResult GetExcelSyncPolItem(DateTime? DateStart, DateTime? DateEnd, int? PolicyProcessType, string AccountCode, int? Folio, int? ResponsibleUserId)
        {
            try
            {
                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Date + " " + Resource.Policy, typeof(DateTime));
                DT.Columns.Add(Resource.CreatedDate, typeof(DateTime));
                DT.Columns.Add(Resource.PolicyType, typeof(string));
                DT.Columns.Add(Resource.PolicyProcessType, typeof(string));
                DT.Columns.Add(Resource.Folio, typeof(double));
                DT.Columns.Add(Resource.Concept, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Folio, Resource.PO), typeof(string));
                DT.Columns.Add(Resource.Account, typeof(string));
                DT.Columns.Add(Resource.AccountCode, typeof(string));
                DT.Columns.Add(Resource.Status, typeof(string));
                DT.Columns.Add("Total Pesos", typeof(decimal));
                DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT.Columns.Add(Resource.Reference, typeof(string));
                //DT.Columns.Add(Resource.ResponsibleUser,type: typeof(string));

                decimal MX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                string Prefix = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                var SPItem = _SyncPOLDetailRepository
                    .FindBy(
                        a => a.SyncPOL.Record_Original_Date >= DateStart
                        && a.SyncPOL.Record_Original_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.SyncPOL.ReferenceId > 0
                        && a.SyncPOL.Cat_CompanyId_FK == CurrentCompanyId
                        && (PolicyProcessType == null || a.SyncPOL.Sys_PolicyProcessTypeId_FK == PolicyProcessType)
                        && (AccountCode == "" || a.DETCTACODIGO == AccountCode)
                        && (Folio==null|| a.SyncPOL.Folio == Folio)
                    ).OrderBy(a => a.SyncPOL.Record_Original_Date).Distinct();

                foreach (var item in SPItem)
                {
                    SyncPOLVM DataVM = new SyncPOLVM(item, Prefix, USD, MX);
                    DT.Rows.Add(
                        DataVM.Record_Original_Date,
                        DataVM.Created_Date,
                        DataVM.PolicyType,
                        DataVM.ProcessType,
                        DataVM.Folio,
                        DataVM.Concept,
                        DataVM.OperacionFolio,
                        DataVM.Account,
                        DataVM.AccountCode,
                        DataVM.StatusDescription,
                        DataVM.Ammount,
                        DataVM.ExchangeRate,
                        DataVM.DETREFERENCIA

                        );
                }

                string fileName = string.Format("{0}_{1}_{2}", "ERP_" + Resource.Policies + "_" + Resource.Detail, DateStart.Value.ToString("yyyy_MM_dd"), DateEnd.Value.ToString("yyyy_MM_dd"));
                var fileBytes = Utilities.DataTableToExcel(DT, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));
            }
            catch (Exception ex)
            {
                return Content(ex.Message);
            }
        }

        public ActionResult SyncPolItem()
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            DateTime DateStart = new DateTime(year,month,1);
            DateTime DateEnd = DateTime.Now;

            ICollection<SyncPOLVM> Result = new List<SyncPOLVM>();
            try
            { 
            }
            catch (Exception ex) { Utilities.Log(-1, ex, 0); }

            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.AccountCode = _IComboBox.GetAccountValueAccount(CurrentCompanyId, true);
            ViewBag.Users = _IComboBox.GetResponsibleUserId(CurrentCompanyId, true);
            ViewBag.PolicyType = _IComboBox.GetPolicyType(true);

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(Result);
        }

        [HttpPost]
        public ActionResult SyncPolItem(DateTime? DateStart, DateTime? DateEnd, int? PolicyProcessType, string AccountCode, int? Folio, int? ResponsibleUserId, int? PolicyType)
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            if (DateStart==null) 
                DateStart = new DateTime(year, month, 1);

            if (DateEnd==null)
                DateEnd = DateTime.Now;

            ICollection<SyncPOLVM> Result = new List<SyncPOLVM>();
            try
            {
                decimal MX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                string prefix = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);

                var data = _SyncPOLDetailRepository
                    .FindBy(
                        a => a.SyncPOL.Record_Original_Date >= DateStart
                        && a.SyncPOL.Record_Original_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.SyncPOL.ReferenceId > 0
                        && a.SyncPOL.Cat_CompanyId_FK == CurrentCompanyId
                        && (PolicyProcessType == null || a.SyncPOL.Sys_PolicyProcessTypeId_FK == PolicyProcessType)
                        && (AccountCode == "" || a.DETCTACODIGO == AccountCode)
                        && (Folio==null|| a.SyncPOL.Folio == Folio)
                        && (PolicyType == null || a.SyncPOL.Cat_PolicyTypeId_FK == PolicyType)
                        && (ResponsibleUserId == null || a.Account.ResponsibleUserId == ResponsibleUserId)
                    ).OrderBy(a => a.SyncPOL.Record_Original_Date).Distinct();

                foreach (var item in data)
                {
                  
                    Result.Add(new SyncPOLVM(item, prefix, USD, MX));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.AccountCode = _IComboBox.GetAccountValueAccount(CurrentCompanyId, true);
            ViewBag.Users = _IComboBox.GetResponsibleUserId(CurrentCompanyId, true);
            ViewBag.PolicyType = _IComboBox.GetPolicyType(true);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            return View(Result);
        }


        public ActionResult SyncPolItemUser()
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            DateTime DateStart = new DateTime(year, month, 1);
            DateTime DateEnd = DateTime.Now;

            ICollection<SyncPOLVM> Result = new List<SyncPOLVM>();
            try
            {
            }
            catch (Exception ex) { Utilities.Log(-1, ex, 0); }

            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.AccountCode = _IComboBox.GetAccountValueAccount(CurrentCompanyId, true);
            ViewBag.Users = _IComboBox.GetResponsibleUserId(CurrentCompanyId, true).Where(w => w.Value == CurrentUserId + "");

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(Result);
        }

        [HttpPost]
        public ActionResult SyncPolItemUser(DateTime? DateStart, DateTime? DateEnd, int? PolicyProcessType, string AccountCode, int? Folio)
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            if (DateStart == null)
                DateStart = new DateTime(year, month, 1);

            if (DateEnd == null)
                DateEnd = DateTime.Now;

            ICollection<SyncPOLVM> Result = new List<SyncPOLVM>();
            try
            {
                decimal MX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                string prefix = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);

                var data = _SyncPOLDetailRepository
                    .FindBy(
                        a => a.SyncPOL.Record_Original_Date >= DateStart
                        && a.SyncPOL.Record_Original_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.SyncPOL.ReferenceId > 0
                        && a.SyncPOL.Cat_CompanyId_FK == CurrentCompanyId
                        && (PolicyProcessType == null || a.SyncPOL.Sys_PolicyProcessTypeId_FK == PolicyProcessType)
                        && (AccountCode == "" || a.DETCTACODIGO == AccountCode)
                        && (Folio == null || a.SyncPOL.Folio == Folio)
                        && (a.Account.ResponsibleUserId == CurrentUserId)
                    ).OrderBy(a => a.SyncPOL.Record_Original_Date).Distinct();

                foreach (var item in data)
                {

                    Result.Add(new SyncPOLVM(item, prefix, USD, MX));
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.AccountCode = _IComboBox.GetAccountValueAccount(CurrentCompanyId, true);
            ViewBag.Users = _IComboBox.GetResponsibleUserId(CurrentCompanyId, true).Where(w=> w.Value== CurrentUserId+"");
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            return View(Result);
        }

        public ActionResult Detail(int Id)
        { 
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1); 
            ViewBag.DateStart = DateStart; 
            SyncPOLVM Result = new SyncPOLVM();
            try
            {
                decimal MX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                string prefix = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
                var item = _SyncPOLRepository.GetSingle(a => a.Id == Id, a => a.SyncPOLDetail);


                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;

                if(Period!=0)
                    ViewBag.DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                if (item == null)
                    return RedirectToAction("SyncPOL");

                Result = new SyncPOLVM(item, CurrentPortalPURL);
               
            }
            catch
            {
                return RedirectToAction("SyncPOL");
            }

            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Update = CanUpdate();
            ViewBag.IsAdmin = User.IsInRole("Admin");

            return View("SyncPOLDetail", Result);
        }

        public ActionResult PolicyProcess()
        {
            ICollection<PolicyProcessVM> Result = new List<PolicyProcessVM>();
            using (ERPContext context = new ERPContext())
            {
                foreach (var item in _PolicyProcessTypeRepository.GetAll())
                {
                    int Sys_PolicyProcessTypeId_FK = item.Code;
                    int ProcessItemCount = 0; int PolicyItemCount = 0;
                    string policyProcessQuery = PolicyProcessQuery(Sys_PolicyProcessTypeId_FK);
                    if (policyProcessQuery.Trim().Length > 0)
                        ProcessItemCount = context.Database.SqlQuery<int>(policyProcessQuery).FirstOrDefault();

                    PolicyItemCount = _SyncPOLRepository.FindBy(a => a.Sys_PolicyProcessTypeId_FK == Sys_PolicyProcessTypeId_FK && a.ReferenceId>0).Count();

                    Result.Add(new PolicyProcessVM
                    {
                        Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK
                        ,
                        PolicyProcessType = string.Format("{0} | {1}", item.Code,item.Description)
                        ,
                        ProcessItemCount = ProcessItemCount
                        ,
                        PolicyItemCount = PolicyItemCount
                    });
                }
            }

            return View(Result);
        }

        public ActionResult GeneralAccount()
        {
            if (!User.IsInRole("Admin"))
                return RedirectToAction("Index", "Home", new { area = "" });

            List<GeneralAccountVM> vm = new List<GeneralAccountVM>();
            try
            {
                foreach (var item in _GeneralAccountRepository.FindBy(a => a.CompanyGeneralAccount.Where(b => b.Cat_CompanyId_FK == CurrentCompanyId).Any()).OrderBy(c => c.Id))
                    vm.Add(new GeneralAccountVM(item));
            }
            catch { }

            return View(vm);
        }

        public ActionResult CreateGeneralAccount()
        {

            if (!User.IsInRole("Admin"))
                return RedirectToAction("Index", "Home", new { area = "" });

            GeneralAccountVM vm = new GeneralAccountVM();

            ViewBag.Action = "Create";
            ViewBag.Groups = Groups();

            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateGeneralAccount(GeneralAccountVM vm)
        {

            if (!User.IsInRole("Admin"))
                return RedirectToAction("Index", "Home", new { area = "" });

            try
            {

                var record = _GeneralAccountRepository.GetSingle(a => a.Id == vm.GeneralAccountId);

                if (record != null)
                {
                    ModelState.AddModelError("", "El Id ya existe.");
                } else
                {

                    GeneralAccount GeneralAccount = new GeneralAccount();

                    GeneralAccount.SetData(vm, CurrentUserId, true);

                    _GeneralAccountRepository.Add(GeneralAccount);

                    _unitOfWork.Commit();

                    CompanyGeneralAccount CA = new CompanyGeneralAccount();
                    CA.Cat_AccountId_FK = _AccountRepository.GetAll().Where(s => s.Cat_CompanyId_FK == CurrentCompanyId && s.Active == true).FirstOrDefault().Id;
                    CA.Cat_CompanyId_FK = CurrentCompanyId;
                    CA.Sys_GeneralAccountId_FK = GeneralAccount.Id;
                    CA.Created_Date = DateTime.Now;
                    CA.Created_User = CurrentUserId;
                    _CompanyGeneralAccountRepository.Add(CA);
                    _unitOfWork.Commit();

                    return RedirectToAction("GeneralAccount");
                }


            }
            catch (Exception ex) { ModelState.AddModelError("", ex.Message); }

            ViewBag.Action = "Create";
            ViewBag.Groups = Groups();

            return View(vm);

        }

        public ActionResult GeneralAccountDetail(int? GeneralAccountId)
        {

            if (!User.IsInRole("Admin"))
                return RedirectToAction("Index", "Home", new { area = "" });

            if (GeneralAccountId==null)
                RedirectToAction("Index");

            GeneralAccountVM vm = new GeneralAccountVM();
            try
            {
                var GeneralAccount = _GeneralAccountRepository.GetSingle(a => a.Id == GeneralAccountId);

                if (GeneralAccount == null)
                    RedirectToAction("Index");

                vm = new GeneralAccountVM(GeneralAccount);
            }
            catch { RedirectToAction("Index"); }

            ViewBag.Action = "Edit";
            ViewBag.Groups = Groups();

            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GeneralAccountDetail(GeneralAccountVM vm)
        {

            if (!User.IsInRole("Admin"))
                return RedirectToAction("Index", "Home", new { area = "" });

            try
            {
                var GeneralAccount = _GeneralAccountRepository.GetSingle(a => a.Id == vm.GeneralAccountId);

                if (GeneralAccount == null)
                    RedirectToAction("Index");

                var NewId = Convert.ToInt32(vm.NewAccountId);

                bool IsNew = false;
                if (NewId > 0)
                {
                    UpdateCompanyGeneralAccount(vm.GeneralAccountId, -1);
                    _GeneralAccountRepository.DeleteWhere(a => a.Id == vm.GeneralAccountId);
                    _unitOfWork.Commit();

                    GeneralAccount = new GeneralAccount();
                    vm.GeneralAccountId = NewId;
                    IsNew = true;
                }

                vm.AccountId = vm.GeneralAccountId;

                GeneralAccount.SetData(vm, CurrentUserId, IsNew);

                if (IsNew)
                {
                    _GeneralAccountRepository.Add(GeneralAccount);
                } else
                {
                    _GeneralAccountRepository.Edit(GeneralAccount);
                }

                _unitOfWork.Commit();

                if (NewId>0)
                {
                    UpdateCompanyGeneralAccount(-1, NewId);
                    _unitOfWork.Commit();

                }

                return RedirectToAction("GeneralAccount");

            }
            catch (Exception ex) { ModelState.AddModelError("", ex.Message); }

            ViewBag.Action = "Edit";
            ViewBag.Groups = Groups();

            return View(vm);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeletePolicy(int PolicyId)
        {
            try
            {
                int Id = PolicyId;
               var p =  _SyncPOLRepository.GetSingle(a => a.Id == Id);
                _SyncPOLDetailRepository.DeleteWhere(a => a.Sys_SyncPOLId_FK == Id);
                _SyncPOLRepository.DeleteWhere(a => a.Id == Id);
                _Kpi_CenterCostExpRepository.DeleteWhere(a => a.PolicyFolio == p.Folio+"" && a.Account.Cat_CompanyId_FK == p.Cat_CompanyId_FK);
                _unitOfWork.Commit(); 

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Elimino Poliza ; " + p.Folio + " ; "+ p.Concept + " | " + p.Record_Original_Date.ToShortDateString() + " ; ";

                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/Polizas/");

                return RedirectToAction("SyncPol");
            }
            catch { }
            return View("SyncPOLDetail", new { Id = PolicyId });
        }


        [HttpPost] 
        public ActionResult UpdateStatus(int Id)
        {
            try
            { 
                var p = _SyncPOLRepository.GetSingle(a => a.Id == Id);
                p.Status = 100;
                p.Sys_SyncPOLStatusId_FK = 100;
                _unitOfWork.Commit();

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Autoriazda Poliza ; " + p.Folio + " ; " + p.Concept + " | " + p.Record_Original_Date.ToShortDateString() + " ; ";

                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/Polizas/");

                return RedirectToAction("SyncPol");
            }
            catch { }
            return View("SyncPOLDetail", new { Id = Id });
        }
        

        public ActionResult DeleteGenerate_Policy()
        {
            List<DeleteCreatePolicy> Lst = new List<DeleteCreatePolicy>();

            ViewBag.Process = _IComboBox.GetPolicyProcess();
            ViewBag.Action = "ToReadXcel";
            return View("DeleteGenerate_Policy", Lst);
        }

        public ActionResult ToReadXcel(HttpPostedFileBase fileToUpload)
        {
            List<DeleteCreatePolicy> Lst = new List<DeleteCreatePolicy>();
            ViewBag.Process = _IComboBox.GetPolicyProcess();
            try
            {
                string FileExtension = "";
                if (fileToUpload == null)
                    ModelState.AddModelError("", Resource.MustSelectFile);
                else
                {
                    FileExtension = Path.GetExtension(fileToUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                if (ModelState.IsValid)
                {

                    if (fileToUpload != null)
                    {
                        ISheet sheet;
                        if (FileExtension == ".xls")
                        {
                            HSSFWorkbook hssfwb = new HSSFWorkbook(fileToUpload.InputStream); //HSSWorkBook object will read the Excel 97-2000 formats
                            sheet = hssfwb.GetSheet("EliminarCrearPoliza");
                        }
                        else
                        {
                            XSSFWorkbook hssfwb = new XSSFWorkbook(fileToUpload.InputStream); //XSSFWorkBook will read 2007 Excel format 
                            sheet = hssfwb.GetSheet("EliminarCrearPoliza");
                        }

                        for (int row = 1; row < sheet.LastRowNum; row++)
                        {
                        
                            try
                            {
                                if (sheet.GetRow(row) != null) //null is when the row only contains empty cells 
                                {
                                  
                                    int FacturaId = Convert.ToInt32(sheet.GetRow(row).GetCell(0).NumericCellValue);
                                    int FolioFactura = Convert.ToInt32(sheet.GetRow(row).GetCell(1).NumericCellValue);
                                    int PolizaId = Convert.ToInt32(sheet.GetRow(row).GetCell(2).NumericCellValue);
                                    int FolioPoliza = Convert.ToInt32(sheet.GetRow(row).GetCell(3).NumericCellValue);
                                    decimal Total=Convert.ToInt32(sheet.GetRow(row).GetCell(4).NumericCellValue);
                                    DateTime Fecha = Convert.ToDateTime(sheet.GetRow(row).GetCell(5).DateCellValue);
                                    Lst.Add(new DeleteCreatePolicy()
                                    {
                                         FacturaId = FacturaId
                                       , FolioFactura = FolioFactura
                                       , PolizaId =PolizaId
                                       , FolioPoliza = FolioPoliza
                                       , Fecha=Fecha
                                       , Total=Total
                                    });    
                                }
                            }
                            catch (Exception ex)
                            {
                                ModelState.AddModelError("", ex.Message);
                            }
                        }
                    }
                }
            }
            catch 
            {


            }
            ViewBag.Action = "ToReadXcel";
            return View("DeleteGenerate_Policy",Lst);
        }

        [HttpPost]
        public ActionResult DeleteGenerate(List<DeleteCreatePolicy> Lst, int ProcessId)
        {
            ViewBag.Process = _IComboBox.GetPolicyProcess();
            List<DeleteCreatePolicy> LstProces = new List<DeleteCreatePolicy>();
            try
            {
                if (Lst != null)
                {
                    foreach(var item in Lst)
                    {
                        #region Delete
                        _SyncPOLDetailRepository.DeleteWhere(a => a.Sys_SyncPOLId_FK == item.PolizaId);
                        _SyncPOLRepository.DeleteWhere(a => a.Id == item.PolizaId);
                        _unitOfWork.Commit();
                        #endregion

                        #region Create
                        bool success = false;
                        int result = 0;
                        try
                        {
                            result = _IPolicyService.CreatePolicy(ProcessId, item.FacturaId, CurrentCompanyId);
                            if (result > 0)
                                success = true;
                        }
                        catch { success = false; }

                        //if (success)
                        //    ViewBag.Result = result;
                        //else
                        //    ViewBag.Result = -1;
                        #endregion

                        LstProces.Add(new DeleteCreatePolicy(item,(success==true? result:-1)));
                    }

                }
                
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
            ViewBag.Action = "ToReadXcel";
            return View("DeleteGenerate_Policy", LstProces);
        }


        public ActionResult SeeLog()
        {
            List<SelectListItem> FileList = new List<SelectListItem>();
            try
            {

                string URL = (CurrentPathFiles +  CurrentCompanyId + @"\Bitacora\Polizas"); 
                string[] files = Directory.GetFiles(URL);
                foreach (string f in files)
                {
                    FileInfo fi = new FileInfo(f);
                    FileList.Add(new SelectListItem { Text = fi.Name, Value = @"~\Files\" + CurrentCompanyId + @"\Bitacora\Polizas\" + fi.Name });
                    Console.WriteLine(f);  
                }
            }
            catch (Exception e)
            { }

            return View(FileList);
        }
        #endregion

        #region Reporte 

        public ActionResult SyncPOLReqItem()
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            DateTime DateStart = new DateTime(year, month, 1);
            DateTime DateEnd = DateTime.Now;

            ICollection<SyncPOLVM> Result = new List<SyncPOLVM>();
            try
            {
            }
            catch (Exception ex) { Utilities.Log(-1, ex, 0); }

            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess().Where(w=> w.Value=="120" || w.Value == "230" || w.Value == "220").ToList();
            ViewBag.AccountCode = _IComboBox.GetAccountValueAccount(CurrentCompanyId, true);
            ViewBag.Users = _IComboBox.GetResponsibleUserId(CurrentCompanyId, true);
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(Result);
        }

        [HttpPost]
        public ActionResult SyncPOLReqItem(DateTime? DateStart, DateTime? DateEnd, int? PolicyProcessType, string AccountCode, int? Folio, int? ResponsibleUserId)
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            if (DateStart == null)
                DateStart = new DateTime(year, month, 1);

            if (DateEnd == null)
                DateEnd = DateTime.Now;

            ICollection<SyncPOLVM> Result = new List<SyncPOLVM>();
            try
            {
                decimal MX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                string prefix = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);

                var data = _SyncPOLDetailRepository
                    .FindBy(
                        a => a.SyncPOL.Record_Original_Date >= DateStart
                        && a.SyncPOL.Record_Original_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.SyncPOL.ReferenceId > 0
                        && (PolicyProcessType == null || a.SyncPOL.Sys_PolicyProcessTypeId_FK == PolicyProcessType)
                        && (a.SyncPOL.Sys_PolicyProcessTypeId_FK == 120 || a.SyncPOL.Sys_PolicyProcessTypeId_FK == 230 || a.SyncPOL.Sys_PolicyProcessTypeId_FK == 220)
                        && (AccountCode == "" || a.DETCTACODIGO == AccountCode)
                        && (Folio == null || a.SyncPOL.Folio == Folio)
                    ).OrderBy(a => a.SyncPOL.Record_Original_Date).Distinct();

                foreach (var item in data)
                {

                    Result.Add(new SyncPOLVM(item, prefix, USD, MX));
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess().Where(w => w.Value == "120" || w.Value == "230" || w.Value == "220").ToList();
            ViewBag.AccountCode = _IComboBox.GetAccountValueAccount(CurrentCompanyId, true);
            ViewBag.Users = _IComboBox.GetResponsibleUserId(CurrentCompanyId, true);

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            return View(Result);
        }

        #endregion

        #region ASPEN

        public ActionResult SyncPolItemAspen()
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            DateTime DateStart = new DateTime(year, month, 1);
            DateTime DateEnd = DateTime.Now;

            ICollection<SyncPOL_ASPEL_VM> Result = new List<SyncPOL_ASPEL_VM>();
            try
            {
            }
            catch (Exception ex) { Utilities.Log(-1, ex, 0); }

            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.AccountCode = _IComboBox.GetAccountValueAccount(CurrentCompanyId, true);
            ViewBag.Users = _IComboBox.GetResponsibleUserId(CurrentCompanyId, true);

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            return View(Result);
        }

        [HttpPost]
        public ActionResult SyncPolItemAspen(DateTime? DateStart, DateTime? DateEnd, int? PolicyProcessType, string AccountCode, int? Folio)
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            if (DateStart == null)
                DateStart = new DateTime(year, month, 1);

            if (DateEnd == null)
                DateEnd = DateTime.Now;

            ICollection<SyncPOL_ASPEL_VM> Result = new List<SyncPOL_ASPEL_VM>();
            try
            {
                decimal MX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                string prefix = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);

                foreach (var item in _SyncPOLRepository.FindBy(
                        a => a.Record_Original_Date >= DateStart
                        && a.Record_Original_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.ReferenceId > 0
                        && (PolicyProcessType == null || a.Sys_PolicyProcessTypeId_FK == PolicyProcessType)
                    ).OrderBy(a => a.Record_Original_Date).Distinct()) 
                {

                    Result.Add(new SyncPOL_ASPEL_VM(item));
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.AccountCode = _IComboBox.GetAccountValueAccount(CurrentCompanyId, true);
            ViewBag.Users = _IComboBox.GetResponsibleUserId(CurrentCompanyId, true);

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            return View(Result);
        }
        #endregion

        #region Test

        public ActionResult CreatePolicy()
        {

            PolicyVM vm = new PolicyVM();

            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.PolicyType = _IComboBox.GetPolicyType(true);
            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();

            return View(vm);
        }

        [HttpPost]
        public ActionResult CreatePolicy(PolicyVM vm, int? deleteItem)
        {
            bool result = false;
            try
            {
                if (ModelState.IsValid)
                {
                    
                    if (deleteItem!=null)
                        if (Convert.ToInt32(deleteItem)>-1)
                            vm.PolicyItems.RemoveAt(Convert.ToInt32(deleteItem));

                    var items = vm.PolicyItems;
                    vm.PolicyItems = null;
                    vm.PolicyItems = items;

                    int c0 = Convert.ToInt32(vm.Account);
                    Account Account = _AccountRepository.GetSingle(m => m.Id == c0);
                    string CuentaContable = string.Format("{0}{1}{2}{3}"
                    , Account.Position1
                    , Account.Position2
                    , Account.Position3
                    , Account.Position4
                    );

                    decimal ImporteCargo = Convert.ToDecimal(vm.Ammount);
                    decimal ImporteAbono= Convert.ToDecimal(vm.Ammount2);
                    int TipoMovimiento = ImporteCargo > ImporteAbono ? 1 : 2;


                    PolicyItemVM PolicyItem = new PolicyItemVM
                    {
                        Id = vm.PolicyItems == null ? 1 : vm.PolicyItems.Count() + 1,
                        Account = CuentaContable,
                        AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description),
                        Ammount = TipoMovimiento == 1 ? ImporteCargo : ImporteAbono,
                        Ammount1 = ImporteCargo,
                        Ammount2 = ImporteAbono,
                        Concept = vm.Concept2,
                        MovementType = TipoMovimiento
                    };

                    if(vm.PolicyItems==null)
                        vm.PolicyItems = new List<PolicyItemVM>();

                    vm.PolicyItems.Add(new PolicyItemVM(PolicyItem));
                }
            }
            catch { }

            vm.Ammount = 0;
            vm.Ammount2 = 0;
            vm.Concept2 = "";
            vm.Account = "";
            

            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.PolicyType = _IComboBox.GetPolicyType(true);
            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();

            ViewBag.Result = result;
            return View(vm);
        }

        public ActionResult GeneratePolicy(PolicyVM vm)
        {
            bool result = false;
            try
            {
                if (ModelState.IsValid)
                {

                    Policy Policy = new Policy();

                    Policy.Account = vm.Account;
                    Policy.Concept = vm.Concept;
                    Policy.PolicyType = vm.PolicyType;
                    Policy.Sys_PolicyProcessTypeId_FK = vm.Sys_PolicyProcessTypeId_FK;
                    List<PolicyItem> PolicyItems = new List<PolicyItem>();
                    foreach (PolicyItemVM PolicyItemVM in vm.PolicyItems)
                    {
                        PolicyItems.Add(new PolicyItem
                        {
                            Account = PolicyItemVM.Account,
                            Concept = PolicyItemVM.Concept,
                            MovementType = PolicyItemVM.MovementType,
                            Ammount = PolicyItemVM.MovementType == 1 ? PolicyItemVM.Ammount1 : PolicyItemVM.Ammount2
                        });
                    }
                    Policy.PolicyItems = PolicyItems;

                    int newId = _IPolicyService._Helpers.CreatePolicyWhitTemplate(CurrentCompanyId, Policy, -1);

                    if (newId > 0)
                        return RedirectToAction("Detail", new { Id = newId });

                }
            }
            catch { }
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.PolicyType = _IComboBox.GetPolicyType(true);

            ViewBag.Result = result;
            return View("CreatePolicy", vm);

        }

        public ActionResult CreateInvoicePolicy()
        {
            CreateInvoicePolicyVM vm = new CreateInvoicePolicyVM();

            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.PolicyType = _IComboBox.GetPolicyType(true);

            return View(vm);
        }

        [HttpPost]
        public ActionResult CreateInvoicePolicy(CreateInvoicePolicyVM vm)
        {
            bool result = false;
            try
            {
                if (ModelState.IsValid)
                {
                    int InvoiceId = Convert.ToInt32(vm.InvoiceId);
                    int newId = _IPolicyService.CreatePolicy(100,InvoiceId, CurrentCompanyId);

                    if (newId > 0)
                        return RedirectToAction("Detail", new { Id = newId });

                }
            }
            catch { }

            ViewBag.Result = result;
            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            try
            {
                var item = _SyncPOLRepository.GetSingle(a => a.Id == Id, a => a.SyncPOLDetail);
                if (item == null)
                    return View("SyncPOL");


                PolicyVM Result = new PolicyVM(item);
                ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
                ViewBag.PolicyType = _IComboBox.GetPolicyType(true);
                return View("CreatePolicy", Result);
            }
            catch
            {
                return RedirectToAction("SyncPOL");
            }
        }

        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult Update(int DetailId, int DetailAccountId, bool? UpdateAllMatchingRecords)
        {
            Account Account = _AccountRepository.GetSingle(m => m.Id == DetailAccountId);
            if (Account != null)
            {
                string AccountString = _IPolicyService._Helpers.GetAccountString(Account.Id);
                string AccountDescription = Account.Description;
                string ParentAccountDescription = _IPolicyService._Helpers.GetParentAccountString(Account);
                string CurrentAccountString = "";
                int Sys_PolicyProcessTypeId_FK = 0;


                var detail = _SyncPOLDetailRepository.GetSingle(a => a.Id == DetailId);

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                    + "; Cambio de cuenta Poliza ; " + detail.SyncPOL.Folio + "; " + detail.DETCTACODIGO + "  Por : " + AccountString + " ; ";

                if (detail != null)
                {
                    CurrentAccountString = detail.DETCTACODIGO;
                    Sys_PolicyProcessTypeId_FK = detail.SyncPOL.Sys_PolicyProcessTypeId_FK;
                    _update(detail, DetailAccountId, AccountString, AccountDescription, ParentAccountDescription);
                }
                if (UpdateAllMatchingRecords != null)
                {
                    if (UpdateAllMatchingRecords == true) {
                        var items = _SyncPOLDetailRepository.FindBy(a => a.DETCTACODIGO == CurrentAccountString && a.SyncPOL.Sys_PolicyProcessTypeId_FK== Sys_PolicyProcessTypeId_FK);
                        if (items != null)
                            foreach (var item in items)
                                _update(item, DetailAccountId, AccountString, AccountDescription, ParentAccountDescription);
                    }

                }
                _unitOfWork.Commit();


                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/Polizas/");
            }
            return Json(0);
        }


        [HttpPost]
        public ActionResult UpdateDate(int Id, DateTime NewDate)
        {
            var detail = _SyncPOLRepository.GetSingle(a => a.Id == Id);

            string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Cambio de Fecha Poliza ; " + detail.Folio + "; " + detail.Record_Original_Date.ToShortDateString() + "  Por : " + NewDate.ToShortDateString() + " ; ";

            if (detail != null)
            {
                detail.Record_Original_Date = NewDate;
            }
            _unitOfWork.Commit();


            Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/Polizas/");

            return Json(0);
        }

        private void _update(SyncPOLDetail SyncPOLDetail, int Cat_AccountId_FK, string AccountString, string AccountDescription, string ParentAccountDescription)
        {
            SyncPOLDetail.IdCuentaContable = Cat_AccountId_FK;
            SyncPOLDetail.DETCTACODIGO = AccountString;
            SyncPOLDetail.DETCTANOMBRE = AccountDescription;
            SyncPOLDetail.DETCTACODIGOCTAACUMULADA = ParentAccountDescription;
            _SyncPOLDetailRepository.Edit(SyncPOLDetail);
        }

        #endregion

        #region Private

        private string GetParameter(string category, string name)
        {
            string result = "";
            var record = _ParameterRepository.GetSingle(a => a.Category == category && a.Name == name);
            if (record != null)
                result = record.Value.ToString().Trim();

            return result;
        }

        private bool CanUpdate()
        {
            bool result = false;
            string roles = GetParameter("SyncPol", "UpdatePolicy");
            if (roles.Trim().Length>0)
            {
                string[] aRoles = roles.Split(',');
                foreach (var rol in aRoles)
                {
                    if (User.IsInRole(rol.Trim()))
                        result = true;
                }
            }
            return result;
        }

        private string PolicyProcessQuery(int Sys_PolicyProcessTypeId_FK)
        {
            string result = "";
            switch(Sys_PolicyProcessTypeId_FK)
            {
                case 100:
                    result = "SELECT COUNT(Id) as items FROM Tb_CFDI_Invoice WHERE Cat_SAT_TypeDocumentId_FK=1";
                    break;
                default:
                    break;
            }
            return result;
        }

        private string Groups()
        {
            string groups = "";
            var items = _GeneralAccountRepository.GetAll().Select(a => a.Group).Distinct().ToList();
            foreach (var item in items)
                groups += item.Trim() + " ";

            return groups;
        }

        private void UpdateCompanyGeneralAccount(int oldId, int NewId)
        {
            using (ERPContext context = new ERPContext())
            {
                using (SqlConnection openCon = new SqlConnection(ConfigurationManager.ConnectionStrings["ERPConnection"].ToString()))
                {
                    using (SqlCommand updateQuery = new SqlCommand("UPDATE Tb_Cat_CompanyGeneralAccount SET Sys_GeneralAccountId_FK=" + NewId + " WHERE Sys_GeneralAccountId_FK=" + oldId))
                    {
                        updateQuery.Connection = openCon;
                        openCon.Open();
                        updateQuery.ExecuteNonQuery();

                    }
                }
            }
            //    foreach (var item in _CompanyGeneralAccountRepository.FindBy(a => a.Sys_GeneralAccountId_FK == oldId))
            //    {
            //        item.Sys_GeneralAccountId_FK = NewId;
            //        _CompanyGeneralAccountRepository.Edit(item);
            //    }
            //_unitOfWork.Commit();
        }
        private IEnumerable<SelectListItem> CmbStatus
        {
            get
            {
                yield return new SelectListItem { Text = "Póliza generada por el ERP", Value = "100" };
                yield return new SelectListItem { Text = "Póliza creada en ContPAQi", Value = "1" };
                yield return new SelectListItem { Text = "En revisión", Value = "4" };
                yield return new SelectListItem { Text = "Error al crear la póliza en ContPAQi", Value = "3" };
            }
        }
        #endregion
    }
}