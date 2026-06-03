using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Bank;
using ITNS.ERP.Model.System.enums.Finance;
using ITNS.ERP.Services;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.ViewModels.Sync;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Xml.Serialization;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class PettyCashController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<BankTransactionBranch> _BankTransactionBranchRepository;
        private readonly IEntityBaseRepository<TypeTransaction> _TypeTransactionRepository;
        private readonly IEntityBaseRepository<PettyCashRequests> _PettyCashRequestsRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<CompanySystemAlteration> _CompanySystemAlterationRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<ManualPolicy> _ManualPolicyRepository;
        private readonly IEntityBaseRepository<PPTransactionInvoice> _PPTransactionInvoiceRepository;
        private readonly IEntityBaseRepository<PPTransactionDevolution> _PPTransactionDevolutionRepository;
        private readonly IEntityBaseRepository<Bank_File> _Bank_FileRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<SAT_TaxRegime> _SAT_TaxRegime;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IComboBox _ComboBoxExtensions;
        private readonly PolicyService _IPolicyService;
        #endregion

        #region Constructor
        public PettyCashController(
         IEntityBaseRepository<Model.Bank> BankRepository
        , IEntityBaseRepository<BankTransaction> BankTransactionRepository
        , IEntityBaseRepository<BankTransactionBranch> BankTransactionBranchRepository
        , IEntityBaseRepository<SAT_TaxRegime> SAT_TaxRegime
        , IEntityBaseRepository<PettyCashRequests> PettyCashRequestsRepository
        , IEntityBaseRepository<TypeTransaction> TypeTransactionRepository
        , IEntityBaseRepository<SyncPOL> SyncPOLRepository
        , IEntityBaseRepository<Account> AccountRepository
        , IEntityBaseRepository<Currency> CurrencyRepository
        , IEntityBaseRepository<Company> CompanyRepository
        , IEntityBaseRepository<CompanySystemAlteration> CompanySystemAlterationRepository
        , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
        , IEntityBaseRepository<Parameter> ParameterRepository
        , IEntityBaseRepository<ManualPolicy> ManualPolicyRepository
        , IEntityBaseRepository<PPTransactionInvoice> PPTransactionInvoiceRepository
        , IEntityBaseRepository<PPTransactionDevolution> PPTransactionDevolutionRepository
        , IEntityBaseRepository<Bank_File> Bank_FileRepository
        , IEntityBaseRepository<PPInvoice> PPInvoiceRepository
        , IEntityBaseRepository<Provider> ProviderRepository
        , IComboBox ComboBoxExtensions
        , PolicyService IPolicyService
        , IUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _BankTransactionBranchRepository = BankTransactionBranchRepository;
            _BankRepository = BankRepository;
            _SAT_TaxRegime = SAT_TaxRegime;
            _BankTransactionRepository = BankTransactionRepository;
            _TypeTransactionRepository = TypeTransactionRepository;
            _PettyCashRequestsRepository = PettyCashRequestsRepository;
            _CurrencyRepository = CurrencyRepository;
            _CompanyRepository = CompanyRepository;
            _CompanySystemAlterationRepository = CompanySystemAlterationRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _IPolicyService = IPolicyService;
            _ComboBoxExtensions = ComboBoxExtensions;
            _ParameterRepository = ParameterRepository;
            _SyncPOLRepository = SyncPOLRepository;
            _AccountRepository = AccountRepository;
            _ManualPolicyRepository = ManualPolicyRepository;
            _PPTransactionInvoiceRepository = PPTransactionInvoiceRepository;
            _PPTransactionDevolutionRepository = PPTransactionDevolutionRepository;
            _Bank_FileRepository = Bank_FileRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _ProviderRepository = ProviderRepository;
        }

        #endregion

        // GET: Finance/PettyCash
        #region Actions

        #region PettyCash Admin

        public ActionResult Index()
        {
            List<BankVM> lstBanks = new List<BankVM>();
            try
            {
                _BankRepository.FindBy(a =>
                                             a.Cat_CompanyId_FK == CurrentCompanyId &&
                                             a.Is_PettyCash &&
                                             a.Active
                                        )
                              .ToList()
                              .ForEach(bank => lstBanks.Add(new BankVM(bank, true)));
            }
            catch
            {


            }

            ViewBag.ResponsibleUser = _ComboBoxExtensions.GetUserByCompanyAndRol(CurrentCompanyId, "PettyCash_Manager", true);
            ViewBag.Banks = _ComboBoxExtensions.GetBank(CurrentCompanyId, true, 1);

            ViewBag.Status = GetStatus;
            ViewBag.Actions = "Index";
            ViewBag.ActionMenuUrl = "/Finance/PettyCash";
            ViewBag.ActionMenuOperation = "Detail";

            return View(lstBanks);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? PettyCashManagerId, bool? Status)
        {
            List<BankVM> lstBanks = new List<BankVM>();
            try
            {
                _BankRepository.FindBy(a =>
                                             a.Cat_CompanyId_FK == CurrentCompanyId &&
                                             a.Is_PettyCash &&
                                             (PettyCashManagerId == null || a.PettyCash.PettyCashManagerId_FK == PettyCashManagerId) &&
                                             (Status == null || a.Active == Status)
                                        )
                              .ToList()
                              .ForEach(bank => lstBanks.Add(new BankVM(bank)));
            }
            catch
            {
            }

            ViewBag.ResponsibleUser = _ComboBoxExtensions.GetUserByCompanyAndRol(CurrentCompanyId, "PettyCash_Manager", true);
            ViewBag.Banks = _ComboBoxExtensions.GetBank(CurrentCompanyId, true, 1);
            ViewBag.Status = GetStatus;
            ViewBag.Actions = "Index";
            ViewBag.ActionMenuUrl = "/Finance/PettyCash";
            ViewBag.ActionMenuOperation = "Detail";

            return View(lstBanks);
        }
        public ActionResult Create()
        {
            BankVM vm = new BankVM
            {
                Is_PettyCash = true,
                Active = true,
                AutogenerateCode = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Banks
            };
            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.PettyCash);
            ViewBag.Action = "Create";
            GetViewbags();
            ViewBag.ActionMenuUrl = "/Finance/PettyCash";
            ViewBag.ActionMenuOperation = "Write";
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BankVM vm)
        {
            try
            {
                if (ModelState.IsValid)
                    if (vm.AccountNumber != null && _BankRepository.AcccountExists(vm.AccountNumber, null, CurrentCompanyId))
                        ModelState.AddModelError("AccountNumber", Resource.CodeExists);
                var company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                if (ModelState.IsValid)
                {
                    Model.Bank NewBank = new Model.Bank();
                    vm.Balance = 0;
                    vm.Code = company.CompanySystemAlteration.AutogenerateFolio_Banks ? _BankRepository.BankNextFolio(_CompanySystemAlterationRepository, CurrentCompanyId).ToString() : vm.Code;

                    NewBank.UpdateBank(vm, CurrentUserId, true);
                    NewBank.Cat_CompanyId_FK = CurrentCompanyId;
                    _BankRepository.Add(NewBank);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = string.Format("{0} {1}", Resource.New, Resource.PettyCash);
            ViewBag.Action = "Create";
            ViewBag.ActionMenuUrl = "/Finance/PettyCash";
            ViewBag.ActionMenuOperation = "Write";
            GetViewbags();

            return View(vm);
        }

        public ActionResult Edit(int Id)
        {
            var dataBank = _BankRepository.GetSingle(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Is_PettyCash);
            if (dataBank == null)
                return RedirectToAction("Index");
            BankVM vm = new BankVM(dataBank);
            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.PettyCash);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Finance/PettyCash";
            ViewBag.ActionMenuOperation = "Edit";
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BankVM vm)
        {
            try
            {
                if (vm.Id == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                var dataBank = _BankRepository.GetSingle(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Is_PettyCash);
                if (dataBank == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (vm.AccountNumber != null)
                    if (_BankRepository.AcccountExists(dataBank.AccountNumber, dataBank.Id, CurrentCompanyId))
                        ModelState.AddModelError("AccountNumber", Resource.CodeExists);

                if (!dataBank.Company.CompanySystemAlteration.AutogenerateFolio_Banks)
                    if (_BankRepository.BankFolioExists(vm.Code, dataBank.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    dataBank.UpdateBank(vm, CurrentUserId, false);
                    _BankRepository.Edit(dataBank);
                    _unitOfWork.Commit();
                    return RedirectToAction("Index");
                }

            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            GetViewbags();
            ViewBag.Title = string.Format("{0} {1}", Resource.Edit, Resource.PettyCash);
            ViewBag.Action = "Edit";
            ViewBag.ActionMenuUrl = "/Finance/PettyCash";
            ViewBag.ActionMenuOperation = "Edit";

            return View("Create", vm);
        }

        public ActionResult TransactionHistory(int? PettyCashId)
        {
            List<BankTransactionVM> Lst_TransactionVM = new List<BankTransactionVM>();
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;

            try
            {

                if (PettyCashId == null)
                    goto _return;

                _BankTransactionRepository.FindBy(a =>
                                                        a.Created_Date >= DateStart &&
                                                        a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                        a.Bank.Cat_CompanyId_FK == CurrentCompanyId &&
                                                        (a.StatusEX == StatusTransaction.Created  || a.StatusEX == StatusTransaction.PendingToSend )&&
                                                        a.Deposit == 0 &&
                                                       (PettyCashId == null || a.Cat_BankId_FK == PettyCashId)
                                                  )
                                           .ToList()
                                           .ForEach(BankTrasaction => Lst_TransactionVM
                                                                    .Add(new BankTransactionVM(BankTrasaction, CurrentUserId)));
            }
            catch
            {

            }

        _return:

            ViewBag.PettyCashId = PettyCashId;
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Title = string.Format("{0} ({1})", Resource.TransactionHistory, Resource.PettyCash);
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            return View(Lst_TransactionVM);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult TransactionHistory(DateTime DateStart, DateTime DateEnd, int? PettyCashId)
        {
            List<BankTransactionVM> Lst_TransactionVM = new List<BankTransactionVM>();


            try
            {
                _BankTransactionRepository.FindBy(a =>
                                                        a.Created_Date >= DateStart &&
                                                        a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                        a.Bank.Cat_CompanyId_FK == CurrentCompanyId &&
                                                       (PettyCashId == null || a.Cat_BankId_FK == PettyCashId)
                                                  )
                                           .ToList()
                                           .ForEach(BankTrasaction => Lst_TransactionVM
                                                                    .Add(new BankTransactionVM(BankTrasaction, CurrentUserId)));
            }
            catch (Exception e)
            {

            }


            ViewBag.PettyCashId = PettyCashId;
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Title = string.Format("{0} ({1})", Resource.TransactionHistory, Resource.PettyCash);
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            return View(Lst_TransactionVM);
        }


        public ActionResult PendingPettyCash()
        {
            List<BankTransactionVM> Lst_TransactionVM = new List<BankTransactionVM>();
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            ViewBag.PettyCash_Aut = User.IsInRole("PettyCash_Aut");

            try
            {

                _BankTransactionRepository.FindBy(a =>
                                                        a.Created_Date >= DateStart &&
                                                        a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                        a.Bank.Cat_CompanyId_FK == CurrentCompanyId &&
                                                        a.Bank.Is_PettyCash == true &&
                                                        a.StatusEX == StatusTransaction.Created &&
                                                        a.Withdraw != 0
                                                  )
                                           .ToList()
                                           .ForEach(BankTrasaction => Lst_TransactionVM
                                                                    .Add(new BankTransactionVM(BankTrasaction)));
            }
            catch
            {

            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Title = string.Format("{0} ({1})", Resource.PendingAuthorization, Resource.ExpenseVerification);
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            return View(Lst_TransactionVM);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public ActionResult PendingPettyCash(DateTime DateStart, DateTime DateEnd, int? PettyCashId)
        {
            List<BankTransactionVM> Lst_TransactionVM = new List<BankTransactionVM>();
            ViewBag.PettyCash_Aut = User.IsInRole("PettyCash_Aut");
            try
            {
                _BankTransactionRepository.FindBy(a =>
                                                        a.Created_Date >= DateStart &&
                                                        a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                        a.Bank.Cat_CompanyId_FK == CurrentCompanyId &&
                                                        a.Bank.Is_PettyCash == true &&
                                                       (PettyCashId == null || a.Cat_BankId_FK == PettyCashId) &&
                                                        a.StatusEX == StatusTransaction.Created &&
                                                        a.Withdraw != 0
                                                  )
                                           .ToList()
                                           .ForEach(BankTrasaction => Lst_TransactionVM
                                                                    .Add(new BankTransactionVM(BankTrasaction)));
            }
            catch
            {

            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Title = string.Format("{0} ({1})", Resource.PendingAuthorization, Resource.ExpenseVerification);
            ViewBag.PettyCash = _ComboBoxExtensions.GetPettyCash(CurrentCompanyId, true, null);
            ViewBag.Branch = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.Branch;
            return View(Lst_TransactionVM);
        }


        #endregion

        #region AddExpenseForBranch

        public ActionResult CPDetail(int Id)
        {
            ViewBag.ActionMenuOperation = "Detail";
            BankTranDetailVM DetailBT = new BankTranDetailVM();

            ViewBag.PettyCash_Aut = User.IsInRole("PettyCash_Aut");
            ViewBag.EDR = User.IsInRole("Estados de Resultados") || User.IsInRole("Admin") || User.IsInRole("PettyCash_Admin")  ;
            ViewBag.TypeinvoiceProvider = _ComboBoxExtensions.GetTypeinvoiceProviderExpense(true, false).ToList();
            ViewBag.TypeIVA = _ComboBoxExtensions.GetValueTaxesValue(1, 2, true).ToList();

            string BankName = "";
            try
            {
                BankTransaction BankT = _BankTransactionRepository.GetSingle(a => a.Id == Id,
                    a => a.CFDI_Invoice,
                    a => a.PPTransactionInvoice,
                    a => a.TransactionInvoice
                    );

                DetailBT.BT = new BankTransactionVM(BankT, BankT.Bank.Company.CompanyStartFolio.PrefixBankTran);
                DetailBT.BT.Deposit = DetailBT.BT.Deposit + DetailBT.BT.Withdraw;
                foreach (var bt in BankT.PPTransactionInvoice)
                {
                    CXPVM CXPItem = new CXPVM(bt.PPInvoice, false, BankT.Bank.Company.CompanyStartFolio.PrefixBankTran, CurrentPortalPURL);
                    DetailBT.CXP.Add(CXPItem);
                }
                foreach (var bt in BankT.TransactionInvoice)
                {
                    CXCVM CXCItem = new CXCVM(bt.Invoice);
                    DetailBT.CXC.Add(CXCItem);
                }

                decimal MX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                string prefix = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);


                SyncPOL item = new SyncPOL();
                if (BankT.PPTransactionInvoice.Count != 0)
                {
                    item = _SyncPOLRepository.GetSingle(a => (a.Sys_PolicyProcessTypeId_FK == 210)
                                    && a.ReferenceId == Id, a => a.SyncPOLDetail);
                }
                else
                { 
                    item = _SyncPOLRepository.GetSingle(a => (a.Sys_PolicyProcessTypeId_FK == 240 || a.Sys_PolicyProcessTypeId_FK == 234 || a.Sys_PolicyProcessTypeId_FK == 233)
                             && a.Concept.Contains(BankT.Folio + ""), a => a.SyncPOLDetail); 
                }
                if (item != null)
                    DetailBT.Pol = new SyncPOLVM(item);

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Title = Resource.BankTran + " " + Resource.Bank + " " + BankName;

            return View("CPDetail", DetailBT);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CPDetail(BankTranDetailVM vm)
        {
            ViewBag.ActionMenuOperation = "Detail";
            BankTranDetailVM DetailBT = new BankTranDetailVM();
            ViewBag.PettyCash_Aut = User.IsInRole("PettyCash_Aut");
            ViewBag.EDR = User.IsInRole("Estados de Resultados") || User.IsInRole("Admin") || User.IsInRole("PettyCash_Admin");
            ViewBag.TypeinvoiceProvider = _ComboBoxExtensions.GetTypeinvoiceProviderExpense(true, false).ToList();
            ViewBag.TypeIVA = _ComboBoxExtensions.GetValueTaxesValue(1, 2, true).ToList();

            string BankName = "";
            try
            {
                BankTransaction BankT = _BankTransactionRepository.GetSingle(a => a.Id == vm.BT.Id,
                    a => a.CFDI_Invoice,
                    a => a.PPTransactionInvoice,
                    a => a.TransactionInvoice
                    );

                BankT.StatusEX = vm.BT.Authorize.Value;
                BankT.CommentsAuthorization = vm.BT.CommentsAuthorization;
                BankT.UserAuthorizationId_Fk = CurrentUserId;
                BankT.DateAuthorization = DateTime.Now;

                if (vm.BT.Authorize.Value == StatusTransaction.Rejected)
                {
                    foreach (var invo in BankT.PPTransactionInvoice)
                    {
                        invo.PPInvoice.PP_InvoiceStatusID_FK = 9;
                        invo.PPInvoice.Modified_Date = DateTime.Now;
                        invo.PPInvoice.Modified_User = CurrentUserId;

                        PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                        Newlog.Created_Date = DateTime.Now;
                        Newlog.Created_User = CurrentUserId;
                        Newlog.PP_InvoiceStatusID_FK = invo.PPInvoice.PP_InvoiceStatusID_FK;
                        invo.PPInvoice.PPInvoiceHistorical.Add(Newlog);
                    }
                }
                else
                {
                    _IPolicyService.CreatePolicy(210, BankT.Id, CurrentCompanyId);
                    //_IPolicyService.CreatePolicy(230, BankT.Id, CurrentCompanyId);
                }

                _BankTransactionRepository.Edit(BankT);
                _unitOfWork.Commit();

                return RedirectToAction("CPDetail", new { Id = vm.BT.Id });
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            ViewBag.Title = Resource.BankTran + " " + Resource.Bank + " " + BankName;

            return View("CPDetail", DetailBT);
        }

        public ActionResult Transaction(int Id)
        {
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ViewBag.DateStart = DateStart;
            ViewBag.totalInv = 0;
            ViewBag.totalExp = 0;
            BankTransactionVM vm = new BankTransactionVM();
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;

                if (Period != 0)
                    ViewBag.DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);

                Model.Bank Bank = _BankRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Is_PettyCash).FirstOrDefault();
                if (Bank == null)
                    return RedirectToAction("Manager");

                vm = new BankTransactionVM(Bank, PrefixBankTran);

                vm.ExchangeRate = Bank.Currency.ExchangeRate;
                vm.TypeTransactionId = 2;


            }
            catch { return RedirectToAction("Manager"); }

            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Add + " " + Resource.ExpenseVerification + " : " + vm.Name;
            ViewBag.Action = "Transaction";

            ViewBag.Accounts = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true).ToList();
            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction(true);
            ViewBag.Template = _ComboBoxExtensions.GetPolicyTemplate(CurrentCompanyId);
            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true).Where(w => w.Value != Id + "");
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.TypeinvoiceProvider = _ComboBoxExtensions.GetTypeinvoiceProviderExpense(true, false).ToList(); 
            ViewBag.BranchOffice = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            return View("Transaction", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Transaction(BankTransactionVM vm)
        {
            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true).Where(w => w.Value != vm.BankId.Value + "");
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ViewBag.DateStart = DateStart;

            try
            {
                var Bank = _BankRepository.FindBy(a => a.Id == vm.BankId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Is_PettyCash).FirstOrDefault();
                var TTransaction = _TypeTransactionRepository.GetSingle(s => s.Code == "RET");
                vm.TypeTransactionId = 2;

                ViewBag.totalInv = 0;
                ViewBag.totalExp = 0;

                if (vm.ItemsEx?.Count == 0 || vm.ItemsEx == null && vm.SaveAndSend == 1)
                {
                    ModelState.AddModelError("", "Los gastos son obligatorios");
                }
                else
                { 
                    vm.ExchangeRate = Bank.Currency.ExchangeRate;
                    vm.Deposit = vm.ItemsEx == null ? 0 : vm.ItemsEx.Sum(s => s.ExpenseAmount);
                    ViewBag.totalExp = vm.Deposit;
                }
                if (vm.Items?.Count == 0 || vm.Items == null && vm.SaveAndSend == 1)
                {
                    ModelState.AddModelError("", "Las facturas son obligatorios");
                }
                else
                {
                    if(vm.Items!=null)
                    foreach (var invoice in vm.Items)
                    {
                        if (invoice.BranchJson != "" && invoice.BranchJson != null)
                        {
                            var ListItem = new JavaScriptSerializer().
                              Deserialize<List<PPInvoiceBranchVM>>(invoice.BranchJson); 
                            ViewBag.totalInv += ListItem == null ? 0 : ListItem.Sum(s => s.Expenses);
                        }
                    }
                }


                if (ModelState.IsValid)
                {
                    List<int> invid = new List<int>();
                    using (TransactionScope scope = new TransactionScope())
                    {
                        BankTransaction NewBT = new BankTransaction();
                        NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        vm.Withdraw = vm.Deposit;
                        vm.Deposit = 0;
                        NewBT.UpdateBankTransaction(vm, CurrentUserId, true);
                        NewBT.Balance = Bank.Balance;
                        NewBT.ExchangeRate = vm.ExchangeRate;
                        if (vm.SaveAndSend == 0)
                        {
                            NewBT.StatusEX = StatusTransaction.PendingToSend;
                        }
                        else
                        {
                            NewBT.Created_Date = DateTime.Now;
                            NewBT.StatusEX = StatusTransaction.Created;
                        }
                        if (vm.ItemsEx != null)
                        foreach (var Files in vm.ItemsEx)
                        {
                            int fileSize = Files.File.ContentLength;
                            string fileName = Files.File.FileName;
                            string mimeType = Files.File.ContentType;
                            System.IO.Stream fileStream = Files.File.InputStream;

                            string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + Bank.Id + @"\" + NewBT.Folio + @"\";

                            if (!Directory.Exists(FileDirect))
                            {
                                Directory.CreateDirectory(FileDirect);
                            }

                            Files.File.SaveAs(FileDirect + fileName);

                            Bank_File NewFiles = new Bank_File();
                            NewFiles.Created_User = CurrentUserId;
                            NewFiles.Created_Date = DateTime.Now;
                            NewFiles.Name = fileName;
                            NewFiles.Amount = Files.ExpenseAmount;
                            NewFiles.Comment = Files.ExpenseComment;
                            NewFiles.Cat_TypeInvoiceId_FK = Files.TypeInvoiceId;

                            if (Files.BranchJson != "" && Files.BranchJson != null)
                            {
                                var ListItem = new JavaScriptSerializer().
                                  Deserialize<List<PPInvoiceBranchVM>>(Files.BranchJson);
                                foreach (var i in ListItem)
                                {
                                    BankTransactionBranch WD = new BankTransactionBranch();
                                    WD.War_WarehouseId_FK = i.BranchOfficeId;
                                    WD.Expense_Amount = i.Expenses;
                                    NewFiles.BankTransactionBranch.Add(WD);

                                }
                            }
                            NewBT.Bank_File.Add(NewFiles);
                        }


                        Bank.BankTransaction.Add(NewBT);

                        if (vm.Items != null)
                            foreach (var invoice in vm.Items)
                            {
                                PPTransactionInvoice Transaction = new PPTransactionInvoice();
                                PPInvoice NewInvoice = new PPInvoice();
                                NewInvoice.Complement = true;
                                NewInvoice.Third_Parties = false;
                                NewInvoice.Advance = false;
                                NewInvoice.CreditNote = false;
                                NewInvoice.Cat_TypeInvoiceId_FK = invoice.TypeInvoiceId;
                                NewInvoice.Cat_AccountExpense_Id_FK = invoice.ExpenseAccountId;

                                Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == 1);
                                Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);

                                if (invoice.Xml != null)
                                {
                                    byte[] m_Bytes = ReadToEnd(invoice.Xml.InputStream);
                                    Stream stream = new MemoryStream(m_Bytes);
                                    int fileSize = invoice.Xml.ContentLength;
                                    string fileName = invoice.Xml.FileName;
                                    string mimeType = invoice.Xml.ContentType;

                                    if (mimeType == "application/xml" || mimeType == "text/xml")
                                    {
                                        Comprobante40 ds = new Comprobante40();
                                        System.IO.StreamReader fileContent = new System.IO.StreamReader(invoice.Xml.InputStream);
                                        XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                                        ds = (Comprobante40)serial.Deserialize(stream);
                                        Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                                        NewInvoice.AddInvoice(ds, CurrentUserId, true);
                                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                                        NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                        NewInvoice.Cat_ProviderId_FK = invoice.ProviderId;
                                        NewInvoice.Tax = false;
                                        NewInvoice.Tax_Amount = 0;
                                        NewInvoice.IVA = 0;
                                        NewInvoice.PP_InvoiceStatusID_FK = 5;

                                        Provider prov = _ProviderRepository.GetSingle(s => s.Id == invoice.ProviderId);
                                        if (prov.SAT_TaxRegime == null)
                                        {
                                            var taxR = _SAT_TaxRegime.GetSingle(s => s.Code == ds.Emisor.RegimenFiscal);
                                            if (taxR != null)
                                                prov.SAT_TaxRegime_FK = taxR.Id;
                                        }

                                        foreach (var concept in ds.Conceptos)
                                        {
                                            if (concept.Impuestos != null)
                                            {
                                                if (concept.Impuestos.Traslados != null)
                                                    if (concept.Impuestos.Traslados != null)
                                                        foreach (var iva in concept.Impuestos.Traslados)
                                                        {
                                                            PPTaxs PPT = new PPTaxs();
                                                            PPT.IVA = true;
                                                            PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                            PPT.TaxCodeSAT = iva.Impuesto;
                                                            PPT.Retention = false;
                                                            PPT.Total = Convert.ToDecimal(iva.Importe);
                                                            PPT.Created_Date = DateTime.Now;
                                                            PPT.Created_User = 1;
                                                            NewInvoice.PPTaxs.Add(PPT);
                                                        }

                                                if (concept.Impuestos.Retenciones != null)
                                                    foreach (var iva in concept.Impuestos.Retenciones)
                                                    {
                                                        PPTaxs PPT = new PPTaxs();
                                                        PPT.IVA = false;
                                                        PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                        PPT.TaxCodeSAT = iva.Impuesto;
                                                        PPT.Retention = true;
                                                        PPT.Total = Convert.ToDecimal(iva.Importe);
                                                        PPT.Created_Date = DateTime.Now;
                                                        PPT.Created_User = 1;
                                                        NewInvoice.Retention += PPT.Total;

                                                        NewInvoice.PPTaxs.Add(PPT);
                                                    }
                                            }
                                        }

                                        if (ds.Complemento.ImpuestosLocales != null)
                                        {
                                            if (ds.Complemento.ImpuestosLocales.TrasladosLocales != null)
                                            {
                                                PPTaxs PPT = new PPTaxs();
                                                PPT.IVA = false;
                                                PPT.Tasa = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.TasadeTraslado);
                                                PPT.TaxCodeSAT = ds.Complemento.ImpuestosLocales.TrasladosLocales.ImpLocTrasladado;
                                                PPT.Retention = true;
                                                PPT.Total = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.Importe);
                                                PPT.Created_Date = DateTime.Now;
                                                PPT.Created_User = 1;
                                                NewInvoice.PPTaxs.Add(PPT);
                                            }
                                        }
                                    }
                                    System.IO.Stream fileStream = invoice.Xml.InputStream;

                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    invoice.Xml.SaveAs(FileDirect + fileName);

                                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                                }

                                if (invoice.PDF != null)
                                {
                                    int fileSize = invoice.PDF.ContentLength;
                                    string fileName = invoice.PDF.FileName;
                                    string mimeType = invoice.PDF.ContentType;
                                    System.IO.Stream fileStream = invoice.PDF.InputStream;


                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    invoice.PDF.SaveAs(FileDirect + fileName);

                                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                                }

                                if (invoice.Other != null)
                                {

                                    int fileSize = invoice.Other.ContentLength;
                                    string fileName = invoice.Other.FileName;
                                    string mimeType = invoice.Other.ContentType;
                                    System.IO.Stream fileStream = invoice.Other.InputStream;

                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    invoice.Other.SaveAs(FileDirect + fileName);

                                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                                }

                                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                                Newlog.Created_Date = DateTime.Now;
                                Newlog.Created_User = CurrentUserId;
                                Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                                NewInvoice.PPInvoiceHistorical.Add(Newlog);
                                NewInvoice.Created_User = CurrentUserId;
                                NewInvoice.Created_Date = DateTime.Now;

                                if (invoice.BranchJson != "" && invoice.BranchJson != null)
                                {
                                    var ListItem = new JavaScriptSerializer().
                                      Deserialize<List<PPInvoiceBranchVM>>(invoice.BranchJson);
                                    foreach (var i in ListItem)
                                    {
                                        PPInvoiceBranch WD = new PPInvoiceBranch();
                                        WD.War_WarehouseId_FK = i.BranchOfficeId;
                                        WD.Expense_Amount = i.Expenses;
                                        NewInvoice.PPInvoiceBranch.Add(WD);

                                    }
                                }
                                Transaction.Amount = NewInvoice.AmountMXN;
                                Transaction.ExchangeRate = NewInvoice.Rate;
                                Transaction.Bk_BankTransactionId_FK = NewBT.Id;
                                NewInvoice.ToPay = 0;
                                NewInvoice.PPTransactionInvoice.Add(Transaction);
                                _PPInvoiceRepository.Add(NewInvoice);
                                invid.Add(NewInvoice.Id);
                            }

                        _unitOfWork.Commit();
                        scope.Complete();
                    } 

                    return RedirectToAction("TransactionHistory", new { PettyCashId = Bank.Id });
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Add + " " + Resource.ExpenseVerification + " : " + vm.Name;
            ViewBag.Action = "Transaction";

            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction(true);
            ViewBag.Template = _ComboBoxExtensions.GetPolicyTemplate(CurrentCompanyId);
            ViewBag.TypeinvoiceProvider = _ComboBoxExtensions.GetTypeinvoiceProviderExpense(true, false).ToList();
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.BranchOffice = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            return View("Transaction", vm);
        }
         
        public ActionResult TransactionEdit(int Id)
        {
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ViewBag.DateStart = DateStart;
            BankTransactionVM vm = new BankTransactionVM();
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);

            ViewBag.totalInv = 0;
            ViewBag.totalExp = 0;
            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;

                if (Period != 0)
                    ViewBag.DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);

                Model.BankTransaction BankTransaction = _BankTransactionRepository.FindBy(a => a.Id == Id  ).FirstOrDefault();

                if(BankTransaction.StatusEX != StatusTransaction.PendingToSend) 
                    return RedirectToAction("TransactionHistory", new { PettyCashId = BankTransaction.Bank.Id });

                if (BankTransaction == null)
                    return RedirectToAction("TransactionHistory", new { PettyCashId = BankTransaction.Bank.Id });

                vm = new BankTransactionVM(BankTransaction,true);

                ViewBag.totalInv = vm.InvoiceAmount;
                ViewBag.totalExp = vm.DepositMXN;
                vm.TypeTransactionId = 2; 
            }
            catch { return RedirectToAction("Manager"); }

            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Add + " " + Resource.ExpenseVerification + " : " + vm.Name;
            ViewBag.Action = "Transaction";

            ViewBag.Accounts = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true).ToList();
            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction(true);
            ViewBag.Template = _ComboBoxExtensions.GetPolicyTemplate(CurrentCompanyId);
            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true).Where(w => w.Value != Id + "");
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.TypeinvoiceProvider = _ComboBoxExtensions.GetTypeinvoiceProviderExpense(true, false).ToList(); 
            ViewBag.BranchOffice = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TransactionEdit(BankTransactionVM vm)
        {
            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true).Where(w => w.Value != vm.BankId.Value + "");
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ViewBag.DateStart = DateStart;

            try
            {
                var BT = _BankTransactionRepository.FindBy(a => a.Id == vm.Id).FirstOrDefault();
                var TTransaction = _TypeTransactionRepository.GetSingle(s => s.Code == "RET");
                vm.TypeTransactionId = 2;
                ViewBag.totalInv = 0;
                ViewBag.totalExp = 0;

                if (BT.StatusEX != StatusTransaction.PendingToSend)
                    ModelState.AddModelError("", "El gasto no se puede editar");

                if (vm.ItemsEx?.Count == 0 || vm.ItemsEx == null && vm.SaveAndSend == 1)
                {
                    ModelState.AddModelError("", "Los gastos son obligatorios");
                }
                else
                {
                    vm.ExchangeRate = BT.Bank.Currency.ExchangeRate;
                    vm.Deposit = vm.ItemsEx == null ? 0 : vm.ItemsEx.Sum(s => s.ExpenseAmount);
                    ViewBag.totalExp = vm.Deposit;
                }

                if (vm.Items?.Count == 0 || vm.Items == null && vm.SaveAndSend == 1)
                {
                    ModelState.AddModelError("", "Las facturas son obligatorios");
                }
                else
                { 
                    ViewBag.totalInv =  vm.Items == null ? 0 : vm.Items.Sum(s => s.InvoiceAmount);
                }

                if (ModelState.IsValid)
                {
                    List<int> invid = new List<int>();
                    using (TransactionScope scope = new TransactionScope())
                    {
                        vm.Withdraw = vm.Deposit;
                        vm.Deposit = 0;
                        BT.UpdateBankTransaction(vm, CurrentUserId, false);
                        BT.Balance = BT.Bank.Balance;
                        BT.ExchangeRate = vm.ExchangeRate;
                        if (vm.SaveAndSend == 0)
                        {
                            BT.StatusEX = StatusTransaction.PendingToSend;
                        }
                        else
                        {
                            BT.Created_Date = DateTime.Now;
                            BT.StatusEX = StatusTransaction.Created;
                        }
                        if (vm.ItemsEx != null)
                        {
                            var ids = vm.ItemsEx.Where(w => w.Id != 0).Select(s => s.Id);

                            _BankTransactionBranchRepository.DeleteWhere(w => w.Bank_File.BK_BankTransactionId_FK == BT.Id && !ids.Contains(w.Bank_FileId_FK));
                            _Bank_FileRepository.DeleteWhere(w => w.BK_BankTransactionId_FK == BT.Id && !ids.Contains(w.Id));

                            foreach (var Files in vm.ItemsEx.Where(w => w.Id == 0))
                            {
                                int fileSize = Files.File.ContentLength;
                                string fileName = Files.File.FileName;
                                string mimeType = Files.File.ContentType;
                                System.IO.Stream fileStream = Files.File.InputStream;

                                string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + BT.Bank.Id + @"\" + BT.Folio + @"\";

                                if (!Directory.Exists(FileDirect))
                                {
                                    Directory.CreateDirectory(FileDirect);
                                }

                                Files.File.SaveAs(FileDirect + fileName);

                                Bank_File NewFiles = new Bank_File();
                                NewFiles.Created_User = CurrentUserId;
                                NewFiles.Created_Date = DateTime.Now;
                                NewFiles.Name = fileName;
                                NewFiles.Amount = Files.ExpenseAmount;
                                NewFiles.Comment = Files.ExpenseComment;
                                NewFiles.Cat_TypeInvoiceId_FK = Files.TypeInvoiceId;

                                if (Files.BranchJson != "" && Files.BranchJson != null)
                                {
                                    var ListItem = new JavaScriptSerializer().
                                      Deserialize<List<PPInvoiceBranchVM>>(Files.BranchJson);
                                    foreach (var i in ListItem)
                                    {
                                        BankTransactionBranch WD = new BankTransactionBranch();
                                        WD.War_WarehouseId_FK = i.BranchOfficeId;
                                        WD.Expense_Amount = i.Expenses;
                                        NewFiles.BankTransactionBranch.Add(WD);

                                    }
                                }
                                BT.Bank_File.Add(NewFiles);
                            }

                        }
                        else
                        { 
                            _BankTransactionBranchRepository.DeleteWhere(w => w.Bank_File.BK_BankTransactionId_FK == BT.Id);
                            _Bank_FileRepository.DeleteWhere(w => w.BK_BankTransactionId_FK == BT.Id);
                        }

                        if (vm.Items != null)
                        {
                            var ids = vm.Items.Where(w => w.Id != 0).Select(s => s.Id);
                            foreach (var invoice in _PPInvoiceRepository.GetAll().Where(w => w.PPTransactionInvoice.Any(a => a.Bk_BankTransactionId_FK == BT.Id) && !ids.Contains(w.Id)))
                            {
                                invoice.PP_InvoiceStatusID_FK = 9;
                                invoice.Modified_Date = DateTime.Now;
                                invoice.Modified_User = CurrentUserId;

                                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                                Newlog.Created_Date = DateTime.Now;
                                Newlog.Created_User = CurrentUserId;
                                Newlog.PP_InvoiceStatusID_FK = invoice.PP_InvoiceStatusID_FK;
                                invoice.PPInvoiceHistorical.Add(Newlog);
                            }

                            _PPTransactionInvoiceRepository.DeleteWhere(w => w.Bk_BankTransactionId_FK == BT.Id && !ids.Contains(w.PP_InvoiceId_FK));

                            foreach (var invoice in vm.Items.Where(w => w.Id == 0))
                            {
                                PPTransactionInvoice Transaction = new PPTransactionInvoice();
                                PPInvoice NewInvoice = new PPInvoice();
                                NewInvoice.Complement = true;
                                NewInvoice.Third_Parties = false;
                                NewInvoice.Advance = false;
                                NewInvoice.CreditNote = false;
                                NewInvoice.Cat_TypeInvoiceId_FK = invoice.TypeInvoiceId;
                                NewInvoice.Cat_AccountExpense_Id_FK = invoice.ExpenseAccountId;

                                Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == 1);
                                Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);

                                if (invoice.Xml != null)
                                {
                                    byte[] m_Bytes = ReadToEnd(invoice.Xml.InputStream);
                                    Stream stream = new MemoryStream(m_Bytes);
                                    int fileSize = invoice.Xml.ContentLength;
                                    string fileName = invoice.Xml.FileName;
                                    string mimeType = invoice.Xml.ContentType;

                                    if (mimeType == "application/xml" || mimeType == "text/xml")
                                    {
                                        Comprobante40 ds = new Comprobante40();
                                        System.IO.StreamReader fileContent = new System.IO.StreamReader(invoice.Xml.InputStream);
                                        XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                                        ds = (Comprobante40)serial.Deserialize(stream);
                                        Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                                        NewInvoice.AddInvoice(ds, CurrentUserId, true);
                                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                                        NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                        NewInvoice.Cat_ProviderId_FK = invoice.ProviderId;
                                        NewInvoice.Tax = false;
                                        NewInvoice.Tax_Amount = 0;
                                        NewInvoice.IVA = 0;
                                        NewInvoice.PP_InvoiceStatusID_FK = 5;

                                        Provider prov = _ProviderRepository.GetSingle(s => s.Id == invoice.ProviderId);
                                        if (prov.SAT_TaxRegime == null)
                                        {
                                            var taxR = _SAT_TaxRegime.GetSingle(s => s.Code == ds.Emisor.RegimenFiscal);
                                            if (taxR != null)
                                                prov.SAT_TaxRegime_FK = taxR.Id;
                                        }

                                        foreach (var concept in ds.Conceptos)
                                        {
                                            if (concept.Impuestos != null)
                                            {
                                                if (concept.Impuestos.Traslados != null)
                                                    if (concept.Impuestos.Traslados != null)
                                                        foreach (var iva in concept.Impuestos.Traslados)
                                                        {
                                                            PPTaxs PPT = new PPTaxs();
                                                            PPT.IVA = true;
                                                            PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                            PPT.TaxCodeSAT = iva.Impuesto;
                                                            PPT.Retention = false;
                                                            PPT.Total = Convert.ToDecimal(iva.Importe);
                                                            PPT.Created_Date = DateTime.Now;
                                                            PPT.Created_User = 1;
                                                            NewInvoice.PPTaxs.Add(PPT);
                                                        }

                                                if (concept.Impuestos.Retenciones != null)
                                                    foreach (var iva in concept.Impuestos.Retenciones)
                                                    {
                                                        PPTaxs PPT = new PPTaxs();
                                                        PPT.IVA = false;
                                                        PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                        PPT.TaxCodeSAT = iva.Impuesto;
                                                        PPT.Retention = true;
                                                        PPT.Total = Convert.ToDecimal(iva.Importe);
                                                        PPT.Created_Date = DateTime.Now;
                                                        PPT.Created_User = 1;
                                                        NewInvoice.Retention += PPT.Total;

                                                        NewInvoice.PPTaxs.Add(PPT);
                                                    }
                                            }
                                        }

                                        if (ds.Complemento.ImpuestosLocales != null)
                                        {
                                            if (ds.Complemento.ImpuestosLocales.TrasladosLocales != null)
                                            {
                                                PPTaxs PPT = new PPTaxs();
                                                PPT.IVA = false;
                                                PPT.Tasa = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.TasadeTraslado);
                                                PPT.TaxCodeSAT = ds.Complemento.ImpuestosLocales.TrasladosLocales.ImpLocTrasladado;
                                                PPT.Retention = true;
                                                PPT.Total = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.Importe);
                                                PPT.Created_Date = DateTime.Now;
                                                PPT.Created_User = 1;
                                                NewInvoice.PPTaxs.Add(PPT);
                                            }
                                        }
                                    }
                                    System.IO.Stream fileStream = invoice.Xml.InputStream;

                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    invoice.Xml.SaveAs(FileDirect + fileName);

                                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                                }

                                if (invoice.PDF != null)
                                {
                                    int fileSize = invoice.PDF.ContentLength;
                                    string fileName = invoice.PDF.FileName;
                                    string mimeType = invoice.PDF.ContentType;
                                    System.IO.Stream fileStream = invoice.PDF.InputStream;


                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    invoice.PDF.SaveAs(FileDirect + fileName);

                                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                                }

                                if (invoice.Other != null)
                                {

                                    int fileSize = invoice.Other.ContentLength;
                                    string fileName = invoice.Other.FileName;
                                    string mimeType = invoice.Other.ContentType;
                                    System.IO.Stream fileStream = invoice.Other.InputStream;

                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    invoice.Other.SaveAs(FileDirect + fileName);

                                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                                }

                                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                                Newlog.Created_Date = DateTime.Now;
                                Newlog.Created_User = CurrentUserId;
                                Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                                NewInvoice.PPInvoiceHistorical.Add(Newlog);
                                NewInvoice.Created_User = CurrentUserId;
                                NewInvoice.Created_Date = DateTime.Now;

                                if (invoice.BranchJson != "" && invoice.BranchJson != null)
                                {
                                    var ListItem = new JavaScriptSerializer().
                                      Deserialize<List<PPInvoiceBranchVM>>(invoice.BranchJson);
                                    foreach (var i in ListItem)
                                    {
                                        PPInvoiceBranch WD = new PPInvoiceBranch();
                                        WD.War_WarehouseId_FK = i.BranchOfficeId;
                                        WD.Expense_Amount = i.Expenses;
                                        NewInvoice.PPInvoiceBranch.Add(WD);

                                    }
                                }
                                Transaction.Amount = NewInvoice.AmountMXN;
                                Transaction.ExchangeRate = NewInvoice.Rate;
                                Transaction.Bk_BankTransactionId_FK = BT.Id;
                                NewInvoice.ToPay = 0;
                                NewInvoice.PPTransactionInvoice.Add(Transaction);
                                _PPInvoiceRepository.Add(NewInvoice);
                                invid.Add(NewInvoice.Id);
                            }
                        }
                        else
                        {
                            foreach (var invoice in _PPInvoiceRepository.GetAll().Where(w => w.PPTransactionInvoice.Any(a => a.Bk_BankTransactionId_FK == BT.Id)))
                            {
                                invoice.PP_InvoiceStatusID_FK = 9;
                                invoice.Modified_Date = DateTime.Now;
                                invoice.Modified_User = CurrentUserId;

                                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                                Newlog.Created_Date = DateTime.Now;
                                Newlog.Created_User = CurrentUserId;
                                Newlog.PP_InvoiceStatusID_FK = invoice.PP_InvoiceStatusID_FK;
                                invoice.PPInvoiceHistorical.Add(Newlog);
                            }


                        }
                        _unitOfWork.Commit();
                        scope.Complete();
                    }

                    return RedirectToAction("TransactionHistory", new { PettyCashId = BT.Bank.Id });
                } 
               
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Add + " " + Resource.ExpenseVerification + " : " + vm.Name;
            ViewBag.Action = "Transaction";

            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction(true);
            ViewBag.Template = _ComboBoxExtensions.GetPolicyTemplate(CurrentCompanyId);
            ViewBag.TypeinvoiceProvider = _ComboBoxExtensions.GetTypeinvoiceProviderExpense(true, false).ToList();
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true );
            ViewBag.BranchOffice = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            return View(vm);
        }
        #endregion

        #region PettyCash Manager
        public ActionResult Manager()
        {
            List<BankVM> lstBanks = new List<BankVM>();
            try
            {
                // User.IsInRole("PettyCashManager")
                bool Admin = User.IsInRole("Admin");
                int? UserId = null;
                if (!Admin)
                    UserId = CurrentUserId;

                _BankRepository.FindBy(a =>
                                             a.Cat_CompanyId_FK == CurrentCompanyId &&
                                             a.Is_PettyCash &&
                                             a.Active &&
                                            (UserId == null || a.PettyCash.PettyCashManagerId_FK == UserId)
                                        )
                              .ToList()
                              .ForEach(bank => lstBanks.Add(new BankVM(bank)));
            }
            catch (Exception)
            {

            }

            // ViewBag.ResponsibleUser = _ComboBoxExtensions.GetUserByCompanyAndRol(CurrentCompanyId, "PettyCashManager", true);
            ViewBag.Status = GetStatus;
            ViewBag.Actions = "Manager";
            ViewBag.ActionMenuUrl = "/Finance/PettyCash/Manager";
            ViewBag.ActionMenuOperation = "Detail";

            return View(lstBanks);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Manager(bool? Status)
        {
            List<BankVM> lstBanks = new List<BankVM>();
            try
            {
                bool Admin = User.IsInRole("Admin");
                int? UserId = null;
                if (!Admin)
                    UserId = CurrentUserId;

                _BankRepository.FindBy(a =>
                                             a.Cat_CompanyId_FK == CurrentCompanyId &&
                                             a.Is_PettyCash &&
                                             (UserId == null || a.PettyCash.PettyCashManagerId_FK == UserId) &&
                                             (Status == null || a.Active == Status)
                                        )
                              .ToList()
                              .ForEach(bank => lstBanks.Add(new BankVM(bank)));
            }
            catch (Exception)
            {

            }

            //ViewBag.ResponsibleUser = _ComboBoxExtensions.GetUserByCompanyAndRol(CurrentCompanyId, "PettyCashManager", true);
            ViewBag.Status = GetStatus;
            ViewBag.Actions = "Manager";
            ViewBag.ActionMenuUrl = "/Finance/PettyCash/Manager";
            ViewBag.ActionMenuOperation = "Detail";

            return View(lstBanks);
        }


        #endregion

        #endregion

        #region Ajax
         
        [HttpPost] 
        public ActionResult LoadAutPettyCash( int PettyCashId)
        {
            List<BankTransactionVM> Lst_TransactionVM = new List<BankTransactionVM>();
            try
            { 
                _BankTransactionRepository.FindBy(a => 
                                                      a.Bank.Cat_CompanyId_FK == CurrentCompanyId &&
                                                      a.Bank.Is_PettyCash == true &&
                                                      a.Cat_BankId_FK == PettyCashId &&
                                                      a.StatusEX == StatusTransaction.Authorized &&
                                                      a.Withdraw != 0
                                                )
                                         .ToList()
                                         .ForEach(BankTrasaction => Lst_TransactionVM
                                                                  .Add(new BankTransactionVM(BankTrasaction)));
 

                return Json(Lst_TransactionVM);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetDataPettyCashById(int PettyCashId)
        {
            try
            {
                var BankData = _BankRepository.GetSingle(a => a.Id == PettyCashId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Is_PettyCash);

                if (BankData == null)
                    return Json(0);

                return Json(new { BankData.Code, BankData.PettyCash.User.FullName, BankData.PettyCash.CreditLimit });
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ModifyCreditLimit(int PettyCashId, decimal Limit)
        {
            try
            {
                var BankData = _BankRepository.GetSingle(a => a.Id == PettyCashId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Is_PettyCash);

                if (BankData == null)
                    return Json(0);

                //validar limite+gastados
                var vm = new BankVM(BankData);

                decimal Pendientes = (vm.PettyCashVM.BalanceInTechnicians + vm.PettyCashVM.BalanceInDocuments) ?? 0;
                if (Limit < Pendientes)
                    return Json(0);

                BankData.PettyCash.CreditLimit = Limit;
                BankData.PettyCash.Modified_Date = DateTime.Now;
                BankData.PettyCash.Modified_User = CurrentUserId;

                _BankRepository.Edit(BankData);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelPettyCash(int PettyCashId)
        {
            try
            {
                var BankData = _BankRepository.GetSingle(a => a.Id == PettyCashId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Is_PettyCash);

                if (BankData == null)
                    return Json(0);

                var vm = new BankVM(BankData);

                decimal Pendientes = (vm.PettyCashVM.BalanceInTechnicians + vm.PettyCashVM.BalanceInDocuments) ?? 0;
                if (Pendientes > 0)
                    return Json(0);


                BankData.Active = false;
                BankData.PettyCash.Modified_Date = DateTime.Now;
                BankData.PettyCash.Modified_User = CurrentUserId;

                _BankRepository.Edit(BankData);
                _unitOfWork.Commit();
                return Json(1);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        public ActionResult GetDataBank(int BankId)
        {
            try
            {
                var BankData = _BankRepository.GetSingle(a => a.Id == BankId);
                if (BankData == null)
                    return Json(0);

                return Json(new { BankData.Cat_CurrencyId_FK, BankData.ExchangeRate.Value });
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PettyCashDeposit()
        { 
            try
            {
                BankTransaction NewBT_Destination = new BankTransaction();
                BankTransaction NewBT_Origin = new BankTransaction();
                var _BankOriginId = Request.Form["OriginBankId"];
                var _PettyCashId = Request.Form["PettyCashId"];
                var _DepositAmount = Request.Form["DepositAmount"];
                var _DepositDestination = Request.Form["DepositDestination"];
                var _DateBank = Request.Form["DateBank"];
                var _ListAut = Request.Form["ListAut"];
                //var _ExchangeRate = Request.Form["ExchangeRate"];

                List<int> ListIdPAut = new List<int>();

                if(_ListAut != "")
                foreach (var s in _ListAut.Split(','))
                {
                    ListIdPAut.Add(Convert.ToInt32(s));
                }

                if (_PettyCashId == null || _DepositAmount == null || _DepositDestination == null)
                    return Json(0);

                string Comments = Request.Form["Comments"];
                HttpPostedFileBase ReceiptFile = null;
                if (Request.Files.Count >= 1)
                    ReceiptFile = Request.Files[0];

                int? OriginBankId = int.Parse(_BankOriginId);
                DateTime? DateBank = DateTime.Parse(_DateBank);
                //decimal? ExchangeRate = decimal.Parse(_ExchangeRate);

                int? PettyCashId = int.Parse(_PettyCashId);
                decimal? DepositAmount = decimal.Parse(_DepositAmount);
                int? DepositDestination = int.Parse(_DepositDestination);

                if (OriginBankId == null || PettyCashId == null || DepositAmount == null || DepositDestination == null)
                    return Json(1);

                /////////////////////////////////////////////////
                ///EMpieza
                //4=traspaso entre bancos
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    var TypeTransactionData = _TypeTransactionRepository.GetSingle(s => s.Id == 4);
                    var Company = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    var BankOrigin = _BankRepository.GetSingle(a => a.Id == OriginBankId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active && a.Cat_CurrencyId_FK == 1);
                    var BankDes = _BankRepository.GetSingle(a => a.Id == PettyCashId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active && a.Cat_CurrencyId_FK == 1);

                    if (BankOrigin == null || BankDes == null)
                        return Json(0);

                    decimal Monto = DepositAmount.Value;




                    #region Deposito  

                    NewBT_Destination.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    BankTransactionVM TransactionDestianationVM = new BankTransactionVM
                    {
                        Concept = Comments,
                        BankReferent = DateBank.Value.ToShortDateString(),
                        Deposit = DepositAmount,
                        //Balance = (BankDes.Balance + Monto),
                        BankId = BankDes.Id,
                        TypeTransactionId = TypeTransactionData.Id,
                        Concilation = false,
                        OperationNumber = "",
                        DateBank = DateBank.Value,
                        ExchangeRate = 1,
                        Ch_Cancel = false,
                        ProviderId = null,
                        bankIsAPettyCash = true
                    };

                    BankDes.Balance += Monto;
                    TransactionDestianationVM.Balance = BankDes.Balance;

                    NewBT_Destination.UpdateBankTransaction(TransactionDestianationVM, CurrentUserId, true, Company.CompanySystemAlteration.Branch);
                    BankDes.BankTransaction.Add(NewBT_Destination);

                    foreach (var bkt in BankDes.BankTransaction.Where(w => w.StatusEX == StatusTransaction.Authorized && w.Withdraw != 0 && ListIdPAut.Contains(w.Id)))
                    {
                        bkt.StatusEX = StatusTransaction.Deposit;
                        _BankTransactionRepository.Edit(bkt);
                    }

                    if (Request.Files.Count >= 1)
                    {
                        var Files = Request.Files[0];
                        int fileSize = Files.ContentLength;
                        string fileName = Files.FileName;
                        string mimeType = Files.ContentType;
                        System.IO.Stream fileStream = Files.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + BankDes.Id + @"\" + NewBT_Destination.Folio + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        Files.SaveAs(FileDirect + fileName);

                        Bank_File NewFiles = new Bank_File();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewFiles.Amount = 0;
                        NewFiles.Comment = "";
                        NewBT_Destination.Bank_File.Add(NewFiles);
                    }

                    _unitOfWork.Commit();

                    #endregion

                    #region Retiro 

                    NewBT_Origin.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                    BankTransactionVM TransactionOriginVM = new BankTransactionVM
                    {
                        Concept = Comments,
                        BankReferent = DateBank.Value.ToShortDateString(),
                        Deposit = 0,
                        //Balance = (BankOrigin.Balance - Monto),
                        BankId = BankOrigin.Id,
                        TypeTransactionId = TypeTransactionData.Id,
                        Concilation = false,
                        OperationNumber = "",
                        DateBank = DateBank.Value,
                        ExchangeRate = 1,
                        Ch_Cancel = false,
                        ProviderId = null,
                        bankIsAPettyCash = true,
                        Withdraw = DepositAmount
                    };

                    NewBT_Origin.Cat_BankDesId_FK = BankDes.Id;
                    NewBT_Origin.BankTrasactionDestinationId_FK = NewBT_Destination.Id;

                    BankOrigin.Balance -= DepositAmount.Value;
                    TransactionOriginVM.Balance = BankOrigin.Balance;

                    NewBT_Origin.UpdateBankTransaction(TransactionOriginVM, CurrentUserId, true, Company.CompanySystemAlteration.Branch);
                    BankOrigin.BankTransaction.Add(NewBT_Origin);


                    if (Request.Files.Count >= 1)
                    {
                        var Files = Request.Files[0];
                        int fileSize = Files.ContentLength;
                        string fileName = Files.FileName;
                        string mimeType = Files.ContentType;
                        System.IO.Stream fileStream = Files.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + BankOrigin.Id + @"\" + NewBT_Origin.Folio + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        Files.SaveAs(FileDirect + fileName);

                        Bank_File NewFiles = new Bank_File();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewFiles.Amount = 0;
                        NewFiles.Comment = "";
                        NewBT_Origin.Bank_File.Add(NewFiles);
                    }

                    _unitOfWork.Commit();
                    #endregion

                    //////////Termina////////////////////////
                    scope.Complete(); 
                } 
                #region Póliza
                /*
                 *  Póliza Contable
                 *  
                 *  Parámetros enviados a la función:
                 *  
                 *      Id Compañía
                 *      Cuenta contable Cargo
                 *      Cuenta contable Abono
                 *      Importe total de la póliza en moneda nacional
                 *      Concepto de la póliza
                 *      Tipo de póliza: AccountingPolicyType Diario | Egresos | Ingresos | Estadísticas | Orden
                 *      
                 */
                if (NewBT_Destination.Id != 0)
                {
                    int Sys_PolicyProcessTypeId_FK = 240;
                    _IPolicyService.CreatePolicy(Sys_PolicyProcessTypeId_FK, NewBT_Origin.Id, CurrentCompanyId);
                }
                #endregion
                return Json(NewBT_Destination.Id);
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PettyCashRefund()
        {
            try
            {
                BankTransaction NewBT_Destination = new BankTransaction();
                BankTransaction NewBT_Origin = new BankTransaction();
                var _BankDestinyId = Request.Form["DestinyBankId"];
                var _PettyCashId = Request.Form["PettyCashId"];
                var _DepositAmount = Request.Form["Amount"]; 
                var _DateBank = Request.Form["DateBank"]; 

                if (_PettyCashId == null || _DepositAmount == null  )
                    return Json(0);

                string Comments = Request.Form["Comments"];
                HttpPostedFileBase ReceiptFile = null;
                if (Request.Files.Count >= 1)
                    ReceiptFile = Request.Files[0];

                int? DestinyBankId = int.Parse(_BankDestinyId);
                DateTime? DateBank = DateTime.Parse(_DateBank); 

                int? PettyCashId = int.Parse(_PettyCashId);
                decimal? DepositAmount = decimal.Parse(_DepositAmount);
 
                if (DestinyBankId == null || PettyCashId == null || DepositAmount == null   )
                    return Json(1);
                 
                ///EMpieza
                //4=traspaso entre bancos
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    var TypeTransactionData = _TypeTransactionRepository.GetSingle(s => s.Id == 4);
                    var Company = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                    var BankOrigin = _BankRepository.GetSingle(a => a.Id == PettyCashId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active && a.Cat_CurrencyId_FK == 1);
                    var BankDes = _BankRepository.GetSingle(a => a.Id == DestinyBankId  && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active && a.Cat_CurrencyId_FK == 1);

                    if (BankOrigin == null || BankDes == null)
                        return Json(0);

                    decimal Monto = DepositAmount.Value;
                     
                    #region Deposito  

                    NewBT_Destination.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                    BankTransactionVM TransactionDestianationVM = new BankTransactionVM
                    {
                        Concept = Comments,
                        BankReferent = DateBank.Value.ToShortDateString(),
                        Deposit = DepositAmount, 
                        BankId = BankDes.Id,
                        TypeTransactionId = TypeTransactionData.Id,
                        Concilation = false,
                        OperationNumber = "",
                        DateBank = DateBank.Value,
                        ExchangeRate = 1,
                        Ch_Cancel = false,
                        ProviderId = null,
                        bankIsAPettyCash = true
                    };

                    BankDes.Balance += Monto;
                    TransactionDestianationVM.Balance = BankDes.Balance;

                    NewBT_Destination.UpdateBankTransaction(TransactionDestianationVM, CurrentUserId, true, Company.CompanySystemAlteration.Branch);
                    BankDes.BankTransaction.Add(NewBT_Destination);

                    foreach (var bkt in BankDes.BankTransaction.Where(w => w.StatusEX == StatusTransaction.Authorized && w.Withdraw != 0))
                    {
                        bkt.StatusEX = StatusTransaction.Deposit;
                        _BankTransactionRepository.Edit(bkt);
                    }

                    if (Request.Files.Count >= 1)
                    {
                        var Files = Request.Files[0];
                        int fileSize = Files.ContentLength;
                        string fileName = Files.FileName;
                        string mimeType = Files.ContentType;
                        System.IO.Stream fileStream = Files.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + BankDes.Id + @"\" + NewBT_Destination.Folio + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        Files.SaveAs(FileDirect + fileName);

                        Bank_File NewFiles = new Bank_File();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewFiles.Amount = 0;
                        NewFiles.Comment = "";
                        NewBT_Destination.Bank_File.Add(NewFiles);
                    }

                    _unitOfWork.Commit();

                    #endregion

                    #region Retiro 

                    NewBT_Origin.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                    BankTransactionVM TransactionOriginVM = new BankTransactionVM
                    {
                        Concept = Comments,
                        BankReferent = DateBank.Value.ToShortDateString(),
                        Deposit = 0, 
                        BankId = BankOrigin.Id,
                        TypeTransactionId = TypeTransactionData.Id,
                        Concilation = false,
                        OperationNumber = "",
                        DateBank = DateBank.Value,
                        ExchangeRate = 1,
                        Ch_Cancel = false,
                        ProviderId = null,
                        bankIsAPettyCash = true,
                        Withdraw = DepositAmount
                    };

                    NewBT_Origin.Cat_BankDesId_FK = BankDes.Id;
                    NewBT_Origin.BankTrasactionDestinationId_FK = NewBT_Destination.Id;

                    BankOrigin.Balance -= DepositAmount.Value;
                    TransactionOriginVM.Balance = BankOrigin.Balance;

                    NewBT_Origin.UpdateBankTransaction(TransactionOriginVM, CurrentUserId, true, Company.CompanySystemAlteration.Branch);
                    BankOrigin.BankTransaction.Add(NewBT_Origin);


                    if (Request.Files.Count >= 1)
                    {
                        var Files = Request.Files[0];
                        int fileSize = Files.ContentLength;
                        string fileName = Files.FileName;
                        string mimeType = Files.ContentType;
                        System.IO.Stream fileStream = Files.InputStream;

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + BankOrigin.Id + @"\" + NewBT_Origin.Folio + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        Files.SaveAs(FileDirect + fileName);

                        Bank_File NewFiles = new Bank_File();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        NewFiles.Amount = 0;
                        NewFiles.Comment = "";
                        NewBT_Origin.Bank_File.Add(NewFiles);
                    }

                    _unitOfWork.Commit();
                    #endregion

                    //////////Termina////////////////////////
                    scope.Complete();
                }

                #region Póliza
               
                if (NewBT_Destination.Id != 0)
                {
                    int Sys_PolicyProcessTypeId_FK = 240;
                    _IPolicyService.CreatePolicy(Sys_PolicyProcessTypeId_FK, NewBT_Origin.Id, CurrentCompanyId);
                }
                #endregion
                return Json(NewBT_Destination.Id);
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPendingTransactionsByPettyCash(int PettyCashId)
        {
            try
            {
                int? userId = null;

                if (!User.IsInRole("Admin"))
                    userId = CurrentUserId;

                var BankTransaction = _BankTransactionRepository.FindBy(a => a.Cat_BankId_FK == PettyCashId &&
                                                                             a.Bank.Is_PettyCash &&
                                                                             a.Status == StatusTransaction.Created &&
                                                                              a.Bank.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                              a.Bank.Active &&
                                                                              (userId == null || a.Bank.PettyCash.PettyCashManagerId_FK == userId)
                                                                            ).ToList();

                if (BankTransaction == null)
                    return Json(0);

                List<BankTransactionVM> Lst_Transactions = new List<BankTransactionVM>();
                foreach (var item in BankTransaction)
                    Lst_Transactions.Add(new BankTransactionVM(item));


                return PartialView("_pvTbodyPendingTransactions", Lst_Transactions);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SavePedingTransactions(List<PedingTransactionsAut> auts)
        {
            try
            {

                int? userId = null;

                if (!User.IsInRole("Admin"))
                    userId = CurrentUserId;

                using (TransactionScope scope = new TransactionScope())
                {

                    foreach (var trasaction in auts.Where(a => a.Authorized != null).ToList())
                    {
                        var BankTransaction = _BankTransactionRepository.GetSingle(a =>
                                                                                     a.Id == trasaction.TransferId &&
                                                                                     a.Bank.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                                     (userId == null || a.Bank.PettyCash.PettyCashManagerId_FK == userId)
                                                                                  //a => a.PPTransactionInvoice.Select(s => s.PPInvoice)
                                                                                  );
                        if (BankTransaction == null)
                            continue;


                        BankTransaction.Status = trasaction.Authorized == true ? StatusTransaction.Authorized : StatusTransaction.Rejected;
                        BankTransaction.Modified_Date = DateTime.Now;
                        BankTransaction.Modified_User = CurrentUserId;
                        _BankTransactionRepository.Edit(BankTransaction);

                        if (trasaction.Authorized == false)//darle reversa a la trasnsaccion origen y destino
                        {
                            #region Cancel Trasaction Destination

                            SyncPOL SyncPOLData_Destination = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == 240 &&
                                                                                        a.ReferenceId == trasaction.TransferId,
                                                                                        a => a.SyncPOLDetail
                                                                                   );
                            int PolicyId = 0;
                            if (SyncPOLData_Destination != null)
                                PolicyId = _IPolicyService.CreatePolicy(910, SyncPOLData_Destination.Id, CurrentCompanyId);



                            Model.Bank BK = _BankRepository.GetSingle(s => s.Id == BankTransaction.Bank.Id);
                            _PPTransactionInvoiceRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankTransaction.Id);
                            _PPTransactionDevolutionRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankTransaction.Id);
                            //_CFDI_TransactionInvoiceRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankTransaction.Id);
                            _Bank_FileRepository.DeleteWhere(s => s.BK_BankTransactionId_FK == BankTransaction.Id);
                            if (BankTransaction.Cat_TypeTransactionId_FK != 6)
                            {
                                BK.Balance += BankTransaction.Withdraw;
                                BK.Balance -= BankTransaction.Deposit;
                            }
                            else if (BankTransaction.Concilation)
                            {
                                BK.Balance += BankTransaction.Withdraw;
                                BK.Balance -= BankTransaction.Deposit;
                            }

                            #endregion

                            #region Cancel Trasaction Origin
                            var BankTransactionOrigin = BankTransaction.BankTransactionDestinations.FirstOrDefault();

                            if (BankTransactionOrigin == null)
                                continue;

                            SyncPOL SyncPOLData_Origin = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == 240 &&
                                                                                        a.ReferenceId == trasaction.TransferId,
                                                                                        a => a.SyncPOLDetail
                                                                                   );
                            int PolicyOriginId = 0;
                            if (SyncPOLData_Origin != null)
                                PolicyOriginId = _IPolicyService.CreatePolicy(910, SyncPOLData_Destination.Id, CurrentCompanyId);



                            BankTransaction bankTransaction = BankTransaction;
                            Model.Bank BankData = bankTransaction.Bank;//_BankRepository.GetSingle(s => s.Id == BankTransaction.Bank.Id);
                            _PPTransactionInvoiceRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankTransactionOrigin.Id);
                            _PPTransactionDevolutionRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankTransactionOrigin.Id);
                            //_CFDI_TransactionInvoiceRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankTransaction.Id);
                            _Bank_FileRepository.DeleteWhere(s => s.BK_BankTransactionId_FK == BankTransactionOrigin.Id);
                            if (BankTransactionOrigin.Cat_TypeTransactionId_FK != 6)
                            {
                                BankData.Balance += BankTransactionOrigin.Withdraw;
                                BankData.Balance -= BankTransactionOrigin.Deposit;
                            }
                            else if (BankTransactionOrigin.Concilation)
                            {
                                BankData.Balance += BankTransactionOrigin.Withdraw;
                                BankData.Balance -= BankTransactionOrigin.Deposit;
                            }


                            #endregion

                            _BankRepository.Edit(BK);
                            _BankTransactionRepository.Delete(BankTransaction);

                            _BankRepository.Edit(BankData);
                            _BankTransactionRepository.Delete(BankTransactionOrigin);
                        }

                        _unitOfWork.Commit();

                    }
                    scope.Complete();
                }

                return Json(1);
            }
            catch (Exception)
            {


                return Json(0);
            }


        }


        public ActionResult UpdateAut(List<int> InvoicesAut, bool Authorize, string Comment)
        {
            try
            {
                if (InvoicesAut != null)
                {
                    foreach (var Id in InvoicesAut)
                    {
                        BankTransaction BankT = _BankTransactionRepository.GetSingle(a => a.Id == Id,
                                                  a => a.CFDI_Invoice,
                                                  a => a.PPTransactionInvoice,
                                                  a => a.TransactionInvoice
                                                  );

                        BankT.StatusEX = Authorize == true ? StatusTransaction.Authorized : StatusTransaction.Rejected;
                        BankT.CommentsAuthorization = Comment;
                        BankT.UserAuthorizationId_Fk = CurrentUserId;
                        BankT.DateAuthorization = DateTime.Now;

                        if (BankT.StatusEX == StatusTransaction.Rejected)
                        {
                            foreach (var invo in BankT.PPTransactionInvoice)
                            {
                                invo.PPInvoice.PP_InvoiceStatusID_FK = 9;
                                invo.PPInvoice.Modified_Date = DateTime.Now;
                                invo.PPInvoice.Modified_User = CurrentUserId;

                                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                                Newlog.Created_Date = DateTime.Now;
                                Newlog.Created_User = CurrentUserId;
                                Newlog.PP_InvoiceStatusID_FK = invo.PPInvoice.PP_InvoiceStatusID_FK;
                                invo.PPInvoice.PPInvoiceHistorical.Add(Newlog);

                                _IPolicyService.CreatePolicy(226, invo.PPInvoice.Id, CurrentCompanyId);
                            }
                        }
                        else
                        {

                            _IPolicyService.CreatePolicy(210, BankT.Id, CurrentCompanyId);
                            //_IPolicyService.CreatePolicy(230, BankT.Id, CurrentCompanyId);
                        }

                        _BankTransactionRepository.Edit(BankT);
                    }
                    _unitOfWork.Commit();
                }

                return Json(1);
            }
            catch { return Json(0); }
        }


        [HttpPost] 
        public ActionResult DeleteTrans(int Id)
        {
            ViewBag.ActionMenuOperation = "Detail";
            BankTranDetailVM DetailBT = new BankTranDetailVM();
            ViewBag.PettyCash_Aut = User.IsInRole("PettyCash_Aut");
             
            try
            {
                BankTransaction BankT = _BankTransactionRepository.GetSingle(a => a.Id ==  Id,
                    a => a.CFDI_Invoice,
                    a => a.PPTransactionInvoice,
                    a => a.TransactionInvoice
                    );

                BankT.StatusEX = StatusTransaction.Rejected; 
                BankT.UserAuthorizationId_Fk = CurrentUserId;
                BankT.DateAuthorization = DateTime.Now;

                foreach (var invo in BankT.PPTransactionInvoice)
                {
                    invo.PPInvoice.PP_InvoiceStatusID_FK = 9;
                    invo.PPInvoice.Modified_Date = DateTime.Now;
                    invo.PPInvoice.Modified_User = CurrentUserId;

                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.PP_InvoiceStatusID_FK = invo.PPInvoice.PP_InvoiceStatusID_FK;
                    invo.PPInvoice.PPInvoiceHistorical.Add(Newlog);
                }

               var poliza = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id && s.Sys_PolicyProcessTypeId_FK == 210);

                if (poliza != null)
                    _IPolicyService.CreatePolicy(910, poliza.Id,CurrentCompanyId);

                _BankTransactionRepository.Edit(BankT);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); } 

            return Json(0);
        }

        public ActionResult ChangeTypePolicy(int PPInvoiceId, int TypePolicy)
        {
            try
            {
                Bank_File PIN = _Bank_FileRepository.GetSingle(s => s.Id == PPInvoiceId);  
                PIN.Cat_TypeInvoiceId_FK = TypePolicy;
                PIN.Modified_Date = DateTime.Now;
                PIN.Modified_User = CurrentUserId;
                _Bank_FileRepository.Edit(PIN);
                _unitOfWork.Commit();
                return Content("1", "text/plain");
            }
            catch
            {
                return Content("0", "text/plain");
            }

        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult saveNeteoCero( int PettyCashId, string Comments)
        {
            try
            {
                var Bank = _BankRepository.GetSingle(s => s.Id == PettyCashId, p=> p.PettyCashRequest_MgrExpenseReport);
                BankTransaction NewBT  = new BankTransaction();

                if (Bank == null)
                    return Json(0);
                 
                /////////////////////////////////////////////////
                ///EMpieza
                //2=traspaso entre bancos
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {
                    var bankvm = new BankVM(Bank);
                    decimal PendingDeposit = bankvm.PettyCashVM.PendingDeposit;

                    #region Retiro 

                    NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                    BankTransactionVM TransactionOriginVM = new BankTransactionVM
                    {
                        Concept = Comments,
                        BankReferent = DateTime.Now.ToShortDateString(),
                        Withdraw = 0,
                        TypeTransactionId = 3,
                        Concilation = false,
                        OperationNumber = "",
                        DateBank = DateTime.Now,
                        ExchangeRate = 1,
                        Ch_Cancel = false,
                        ProviderId = null,
                        bankIsAPettyCash = true,
                        Deposit = PendingDeposit,
                        BankId = Bank.Id
                    };

                    NewBT.UpdateBankTransaction(TransactionOriginVM, CurrentUserId, true);

                    Bank.Balance =0; 
                    Bank.BankTransaction.Add(NewBT);

                    foreach (var bkt in Bank.BankTransaction.Where(w => w.StatusEX == StatusTransaction.Authorized && w.Withdraw != 0))
                    {
                        bkt.StatusEX = StatusTransaction.Deposit;
                        _BankTransactionRepository.Edit(bkt);
                    }

                    _unitOfWork.Commit();
                    #endregion

                    //////////Termina////////////////////////
                    scope.Complete();
                }
                 
                return Json(NewBT.Id);
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }



        [HttpPost] 
        public ActionResult SaveTypeExpenseIVA(int Id, decimal IVA)
        {
            try
            {
                var Bank = _Bank_FileRepository.GetSingle(s => s.Id == Id);
                BankTransaction NewBT = new BankTransaction();

                if (Bank == null)
                    return Json(0);

                /////////////////////////////////////////////////
                ///EMpieza
                //2=traspaso entre bancos
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {

                    Bank.Wthi_IVA = IVA != 0 ? true : false;
                    Bank.IVA = IVA/100;

                    Bank.Modified_Date = DateTime.Now;
                    Bank.Modified_User = CurrentUserId;
                    _Bank_FileRepository.Edit(Bank);
                    _unitOfWork.Commit();

                    //////////Termina////////////////////////
                    scope.Complete();
                }

                return Json(1);
            }
            catch (Exception e)
            {

                return Json(0);
            }
        }

        #endregion

        #region V2


        public ActionResult TransactionV2(int Id)
        {
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ViewBag.DateStart = DateStart;
            ViewBag.totalInv = 0;
            ViewBag.totalExp = 0;
            BankTransactionVM vm = new BankTransactionVM();
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;

                if (Period != 0)
                    ViewBag.DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);

                Model.Bank Bank = _BankRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId && a.Is_PettyCash).FirstOrDefault();
                if (Bank == null)
                    return RedirectToAction("Manager");

                vm = new BankTransactionVM(Bank, PrefixBankTran);

                vm.ExchangeRate = Bank.Currency.ExchangeRate;
                vm.TypeTransactionId = 2;


            }
            catch { return RedirectToAction("Manager"); }

            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Add + " " + Resource.ExpenseVerification + " : " + vm.Name;
            ViewBag.Action = "Transaction";
            ViewBag.Currency =_ComboBoxExtensions.GetCurrency(true).ToList();
            ViewBag.Accounts = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true).ToList();
            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction(true);
            ViewBag.Template = _ComboBoxExtensions.GetPolicyTemplate(CurrentCompanyId);
            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true).Where(w => w.Value != Id + "");
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.TypeinvoiceProvider = _ComboBoxExtensions.GetTypeinvoiceProviderExpense(true, false).ToList();
            ViewBag.BranchOffice = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            return View("TransactionV2", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TransactionV2(BankTransactionVM vm)
        {
            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true).Where(w => w.Value != vm.BankId.Value + "");
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ViewBag.DateStart = DateStart;

            try
            {
                var Bank = _BankRepository.FindBy(a => a.Id == vm.BankId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Is_PettyCash).FirstOrDefault();
                var TTransaction = _TypeTransactionRepository.GetSingle(s => s.Code == "RET");
                vm.TypeTransactionId = 2;

                ViewBag.totalInv = 0;
                ViewBag.totalExp = 0;

            
                if (vm.Items?.Count == 0 || vm.Items == null && vm.SaveAndSend == 1)
                {
                    ModelState.AddModelError("", "Las facturas son obligatorios");
                }
                else
                {
                    if (vm.Items != null)
                        foreach (var invoice in vm.Items)
                        { 
                            ViewBag.totalInv += invoice.InvoiceAmount;
                            vm.Withdraw += invoice.InvoiceAmount;
                        }
                }


                if (ModelState.IsValid)
                {
                    List<int> invid = new List<int>();
                    using (TransactionScope scope = new TransactionScope())
                    {
                        BankTransaction NewBT = new BankTransaction();
                        NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        vm.Withdraw = vm.Items.Sum(s=> s.InvoiceAmount);
                        vm.Deposit = 0;
                        NewBT.UpdateBankTransaction(vm, CurrentUserId, true);
                        NewBT.Balance = Bank.Balance;
                        NewBT.ExchangeRate = vm.ExchangeRate;
                        if (vm.SaveAndSend == 0)
                        {
                            NewBT.StatusEX = StatusTransaction.PendingToSend;
                        }
                        else
                        {
                            NewBT.StatusEX = StatusTransaction.Created;
                        }  
                        Bank.BankTransaction.Add(NewBT);

                        if (vm.Items != null)
                            foreach (var invoice in vm.Items)
                            {
                                PPTransactionInvoice Transaction = new PPTransactionInvoice();
                                PPInvoice NewInvoice = new PPInvoice();
                                NewInvoice.Complement = true;
                                NewInvoice.Third_Parties = false;
                                NewInvoice.Advance = false;
                                NewInvoice.CreditNote = false;
                                NewInvoice.Cat_TypeInvoiceId_FK = invoice.TypeInvoiceId;
                                NewInvoice.Cat_AccountExpense_Id_FK = invoice.ExpenseAccountId;

                                Currency Curr = _CurrencyRepository.GetSingle(s => s.Id == 1);
                                Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);

                                if (invoice.Xml != null)
                                {
                                    byte[] m_Bytes = ReadToEnd(invoice.Xml.InputStream);
                                    Stream stream = new MemoryStream(m_Bytes);
                                    int fileSize = invoice.Xml.ContentLength;
                                    string fileName = invoice.Xml.FileName;
                                    string mimeType = invoice.Xml.ContentType;

                                    if (mimeType == "application/xml" || mimeType == "text/xml")
                                    {
                                        Comprobante40 ds = new Comprobante40();
                                        System.IO.StreamReader fileContent = new System.IO.StreamReader(invoice.Xml.InputStream);
                                        XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                                        ds = (Comprobante40)serial.Deserialize(stream);
                                        Curr = _CurrencyRepository.GetSingle(s => s.Code == ds.Moneda);
                                        NewInvoice.AddInvoice(ds, CurrentUserId, true);
                                        NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                                        NewInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                                        NewInvoice.Cat_ProviderId_FK = invoice.ProviderId;
                                        NewInvoice.Tax = false;
                                        NewInvoice.Tax_Amount = 0;
                                        NewInvoice.IVA = 0;
                                        NewInvoice.PP_InvoiceStatusID_FK = 5;

                                        Provider prov = _ProviderRepository.GetSingle(s => s.Id == invoice.ProviderId);
                                        if (prov.SAT_TaxRegime == null)
                                        {
                                            var taxR = _SAT_TaxRegime.GetSingle(s => s.Code == ds.Emisor.RegimenFiscal);
                                            if (taxR != null)
                                                prov.SAT_TaxRegime_FK = taxR.Id;
                                        }

                                        foreach (var concept in ds.Conceptos)
                                        {
                                            if (concept.Impuestos != null)
                                            {
                                                if (concept.Impuestos.Traslados != null)
                                                    if (concept.Impuestos.Traslados != null)
                                                        foreach (var iva in concept.Impuestos.Traslados)
                                                        {
                                                            PPTaxs PPT = new PPTaxs();
                                                            PPT.IVA = true;
                                                            PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                            PPT.TaxCodeSAT = iva.Impuesto;
                                                            PPT.Retention = false;
                                                            PPT.Total = Convert.ToDecimal(iva.Importe);
                                                            PPT.Created_Date = DateTime.Now;
                                                            PPT.Created_User = 1;
                                                            NewInvoice.PPTaxs.Add(PPT);
                                                        }

                                                if (concept.Impuestos.Retenciones != null)
                                                    foreach (var iva in concept.Impuestos.Retenciones)
                                                    {
                                                        PPTaxs PPT = new PPTaxs();
                                                        PPT.IVA = false;
                                                        PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                                        PPT.TaxCodeSAT = iva.Impuesto;
                                                        PPT.Retention = true;
                                                        PPT.Total = Convert.ToDecimal(iva.Importe);
                                                        PPT.Created_Date = DateTime.Now;
                                                        PPT.Created_User = 1;
                                                        NewInvoice.Retention += PPT.Total;

                                                        NewInvoice.PPTaxs.Add(PPT);
                                                    }
                                            }
                                        }

                                        if (ds.Complemento.ImpuestosLocales != null)
                                        {
                                            if (ds.Complemento.ImpuestosLocales.TrasladosLocales != null)
                                            {
                                                PPTaxs PPT = new PPTaxs();
                                                PPT.IVA = false;
                                                PPT.Tasa = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.TasadeTraslado);
                                                PPT.TaxCodeSAT = ds.Complemento.ImpuestosLocales.TrasladosLocales.ImpLocTrasladado;
                                                PPT.Retention = true;
                                                PPT.Total = Convert.ToDecimal(ds.Complemento.ImpuestosLocales.TrasladosLocales.Importe);
                                                PPT.Created_Date = DateTime.Now;
                                                PPT.Created_User = 1;
                                                NewInvoice.PPTaxs.Add(PPT);
                                            }
                                        }
                                    }
                                    System.IO.Stream fileStream = invoice.Xml.InputStream;

                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    invoice.Xml.SaveAs(FileDirect + fileName);

                                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                                }
                                else
                                {
                                    Provider prov = _ProviderRepository.GetSingle(s => s.Id == invoice.ProviderId);

                                    NewInvoice.ProviderName = prov.Name;
                                    NewInvoice.ProviderRFC = prov.RFC;
                                    NewInvoice.Cat_ProviderId_FK = prov.Id;
                                    NewInvoice.Cat_CompanyId_FK = Com.Id;
                                    NewInvoice.ClientRFC = Com.RFC;
                                    NewInvoice.TypeCoin = Curr.Code;
                                    NewInvoice.Cat_CurrencyId_FK = Curr.Id;
                                    NewInvoice.Amount = invoice.InvoiceAmount;
                                    NewInvoice.ToPay = invoice.InvoiceAmount;
                                    NewInvoice.Rate = Curr.ExchangeRate;
                                    NewInvoice.LastMonthRate = Curr.ExchangeRate;
                                    NewInvoice.Tax = false;
                                    NewInvoice.AmountMXN = NewInvoice.Amount * NewInvoice.Rate;
                                    NewInvoice.PP_InvoiceStatusID_FK = 1;
                                    NewInvoice.InvoiceDate = Convert.ToDateTime(invoice.InvoiceDateTime);
                                    NewInvoice.Complement =   true ;
                                    NewInvoice.CreditNote = false;
                                    NewInvoice.Tax = false;
                                    NewInvoice.InvoiceFolio = invoice.Folio;
                                    NewInvoice.Retention = 0; 
                                    NewInvoice.Tax_Amount = 0;
                                    NewInvoice.IVA = 0;
                                }
                                if (invoice.PDF != null)
                                {
                                    int fileSize = invoice.PDF.ContentLength;
                                    string fileName = invoice.PDF.FileName;
                                    string mimeType = invoice.PDF.ContentType;
                                    System.IO.Stream fileStream = invoice.PDF.InputStream;


                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    invoice.PDF.SaveAs(FileDirect + fileName);

                                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                                }

                                if (invoice.Other != null)
                                {

                                    int fileSize = invoice.Other.ContentLength;
                                    string fileName = invoice.Other.FileName;
                                    string mimeType = invoice.Other.ContentType;
                                    System.IO.Stream fileStream = invoice.Other.InputStream;

                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\PPortal\" + NewInvoice.ProviderRFC + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    invoice.Other.SaveAs(FileDirect + fileName);

                                    PPInvoiceFile NewFiles = new PPInvoiceFile();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewInvoice.PPInvoiceFile.Add(NewFiles);
                                }

                                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                                Newlog.Created_Date = DateTime.Now;
                                Newlog.Created_User = CurrentUserId;
                                Newlog.PP_InvoiceStatusID_FK = NewInvoice.PP_InvoiceStatusID_FK;
                                NewInvoice.PPInvoiceHistorical.Add(Newlog);
                                NewInvoice.Created_User = CurrentUserId;
                                NewInvoice.Created_Date = DateTime.Now;
                                 
                                Transaction.Amount = NewInvoice.AmountMXN;
                                Transaction.ExchangeRate = NewInvoice.Rate;
                                Transaction.Bk_BankTransactionId_FK = NewBT.Id;
                                NewInvoice.ToPay = 0;
                                NewInvoice.PPTransactionInvoice.Add(Transaction);
                                _PPInvoiceRepository.Add(NewInvoice);
                                invid.Add(NewInvoice.Id);
                            }

                        _unitOfWork.Commit();
                        scope.Complete();
                    }

                    return RedirectToAction("TransactionHistory", new { PettyCashId = Bank.Id });
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.Add + " " + Resource.ExpenseVerification + " : " + vm.Name;
            ViewBag.Action = "Transaction";
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true).ToList();

            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction(true);
            ViewBag.Template = _ComboBoxExtensions.GetPolicyTemplate(CurrentCompanyId);
            ViewBag.TypeinvoiceProvider = _ComboBoxExtensions.GetTypeinvoiceProviderExpense(true, false).ToList();
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.BranchOffice = _ComboBoxExtensions.GetWarehouse(CurrentCompanyId, true);

            return View("TransactionV2", vm);
        }
         
        #endregion

        #region private

        private void GetViewbags()
        {
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Country = _ComboBoxExtensions.GetCountry(true);
            ViewBag.Account = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true);
            ViewBag.ResponsibleUser = _ComboBoxExtensions.GetUserByCompanyAndRol(CurrentCompanyId, "PettyCash_Manager", true);
        }
        public IEnumerable<SelectListItem> GetStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Active, Value = "true" };
                yield return new SelectListItem { Text = Resource.Closed, Value = "false" };
            }
        }
        public static byte[] ReadToEnd(System.IO.Stream stream)
        {
            long originalPosition = 0;

            if (stream.CanSeek)
            {
                originalPosition = stream.Position;
                stream.Position = 0;
            }

            try
            {
                byte[] readBuffer = new byte[4096];

                int totalBytesRead = 0;
                int bytesRead;

                while ((bytesRead = stream.Read(readBuffer, totalBytesRead, readBuffer.Length - totalBytesRead)) > 0)
                {
                    totalBytesRead += bytesRead;

                    if (totalBytesRead == readBuffer.Length)
                    {
                        int nextByte = stream.ReadByte();
                        if (nextByte != -1)
                        {
                            byte[] temp = new byte[readBuffer.Length * 2];
                            Buffer.BlockCopy(readBuffer, 0, temp, 0, readBuffer.Length);
                            Buffer.SetByte(temp, totalBytesRead, (byte)nextByte);
                            readBuffer = temp;
                            totalBytesRead++;
                        }
                    }
                }

                byte[] buffer = readBuffer;
                if (readBuffer.Length != totalBytesRead)
                {
                    buffer = new byte[totalBytesRead];
                    Buffer.BlockCopy(readBuffer, 0, buffer, 0, totalBytesRead);
                }
                return buffer;
            }
            finally
            {
                if (stream.CanSeek)
                {
                    stream.Position = originalPosition;
                }
            }
        }
        public class PedingTransactionsAut
        {
            public int? TransferId { get; set; }
            public bool? Authorized { get; set; }
        }
        #endregion
    }
}