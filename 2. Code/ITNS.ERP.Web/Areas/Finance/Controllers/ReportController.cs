using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services; 
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Finance.Report;
using ITNSPDF;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;
using System.Web.UI;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class ReportController : BaseController
    {
        #region Properties

        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<ManualPolicy> _ManualPolicyRepository;
        private readonly IEntityBaseRepository<WinLostHistory> _WinLostHistoryRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<SPAccountBalance> _SPAccountBalanceRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _UnitOfMeasureConversionRepository;
        private readonly IEntityBaseRepository<Article> _ArticleRepository;
        private readonly IEntityBaseRepository<SummaryClosedContracts> _SummaryClosedContractsRepository;
        private readonly IEntityBaseRepository<PurchaseOrderExternal> _PurchaseOrderExternalRepository;
        private readonly IEntityBaseRepository<ConfigurationLedgerLMX> _ConfigurationLedgerLMXRepository;
        private readonly IEntityBaseRepository<OperatingExpenseGroup> _OperatingExpenseGroupConfiguration;
        private readonly PolicyService _IPolicyService;
        protected readonly IComboBox _ComboBoxExtensions;
        #endregion

        #region Constructor
        public ReportController(
             IEntityBaseRepository<CFDI_Invoice> InvoiceRepository,
             IEntityBaseRepository<PPInvoice> PPInvoiceRepository,
             IEntityBaseRepository<Model.Bank> BankRepository,
             IEntityBaseRepository<Currency> CurrencyRepository,
             IEntityBaseRepository<ManualPolicy> ManualPolicyRepository,
             IEntityBaseRepository<WinLostHistory> WinLostHistoryRepository
            , IEntityBaseRepository<BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<SPAccountBalance> SPAccountBalanceRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<UnitOfMeasureConversion> UnitOfMeasureConversionRepository
            , IEntityBaseRepository<Article> ArticleRepository
            , IEntityBaseRepository<SummaryClosedContracts> SummaryClosedContractsRepository
            , IEntityBaseRepository<PurchaseOrderExternal> PurchaseOrderExternalRepository
            , IEntityBaseRepository<ConfigurationLedgerLMX> ConfigurationLedgerLMXRepository
            , IEntityBaseRepository<OperatingExpenseGroup> OperatingExpenseGroupConfiguration
            , IComboBox ComboBoxExtensions
            , PolicyService IPolicyService
            , IUnitOfWork _iunitOfWork
            ) : base(_iunitOfWork)
        {
            _InvoiceRepository = InvoiceRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _BankRepository = BankRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _CurrencyRepository = CurrencyRepository;
            _ManualPolicyRepository = ManualPolicyRepository;
            _IPolicyService = IPolicyService;
            _WinLostHistoryRepository = WinLostHistoryRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _CompanyRepository = CompanyRepository;
            _SPAccountBalanceRepository = SPAccountBalanceRepository;
            _ParameterRepository = ParameterRepository;
            _CustomerRepository = CustomerRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _UnitOfMeasureConversionRepository = UnitOfMeasureConversionRepository;
            _ArticleRepository = ArticleRepository;
            _SummaryClosedContractsRepository = SummaryClosedContractsRepository;
            _PurchaseOrderExternalRepository = PurchaseOrderExternalRepository;
            _ConfigurationLedgerLMXRepository = ConfigurationLedgerLMXRepository;
            _OperatingExpenseGroupConfiguration = OperatingExpenseGroupConfiguration;
        }
        #endregion

        #region Actions 
        public ActionResult Index()
        {
            //ViewBag.ActionMenuUrl = "/Finance/CXC/TransactionDetail";
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            ReportWLFilter vm = new ReportWLFilter();
            try
            {
                vm.ExchangeRate = _CurrencyRepository.GetSingle(s => s.Id == 2).ExchangeRate;
                ViewBag.ExchangeRate = vm.ExchangeRate;

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo Report;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ReportWLFilter vm)
        {
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            try
            {
                try
                {
                    ViewBag.ExchangeRate = _CurrencyRepository.GetAll().Where(s => s.Id == 2)
                        .SelectMany(s => s.ExchangeRateHistoric)
                        .Where(w => w.Created_Date == vm.EndDate)
                        .FirstOrDefault().ExchangeRate;
                    vm.ExchangeRate = ViewBag.ExchangeRate;
                }
                catch
                {
                    ViewBag.ExchangeRate = vm.ExchangeRate;
                }

                DateTime EndDate = vm.EndDate.AddDays(1);
                var objet = _WinLostHistoryRepository.GetSingle(s => s.DateEnd.Year == vm.EndDate.Year
                                                         && s.DateEnd.Month == vm.EndDate.Month);
                if (objet == null)
                {
                    List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                            && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5)
                                                                            && a.Created_Date <= EndDate
                                                                            && a.Cat_CurrencyId_FK != 1
                                                                            && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6))
                                                                            .OrderByDescending(a => a.Created_Date).ToList();


                    List<PPInvoice> ResultPP = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                            && (a.CreditNote == false)
                                                                            && a.InvoiceDate <= EndDate
                                                                            && a.Cat_CurrencyId_FK != 1
                                                                            && (a.PP_InvoiceStatusID_FK == 1 ||
                                                                            a.PP_InvoiceStatusID_FK == 2 ||
                                                                            a.PP_InvoiceStatusID_FK == 6))
                                                                            .OrderByDescending(a => a.InvoiceDate).ToList();

                    List<Model.Bank> ResultBank = _BankRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                           && a.Is_bridge == false
                                                                          && a.Cat_CurrencyId_FK != 1)
                                                                          .OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var item in Result)
                        vm.ReportWL.Add(new ReportWL(item, vm.ExchangeRate));

                    foreach (var item in ResultPP)
                        vm.ReportWLPP.Add(new ReportWL(item, vm.ExchangeRate));

                    foreach (var item in ResultBank)
                        vm.ReportWLBank.Add(new ReportWL(item, vm.ExchangeRate, vm.EndDate));
                }
                else
                {
                    ModelState.AddModelError("", Resource.ErrorWinLoss);
                }

            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View(vm);
        }

        public ActionResult WLHistory()
        {
            //ViewBag.ActionMenuUrl = "/Finance/CXC/TransactionDetail"; 
            List<WLHistoryVM> vm = new List<WLHistoryVM>();
            try
            {
                var WinLoss = _WinLostHistoryRepository.GetAll().Where(a => a.WinLostHistoryItem.Any(b => b.PPInvoice.Cat_CompanyId_FK == CurrentCompanyId));
                foreach (var wl in WinLoss)
                {
                    vm.Add(new WLHistoryVM(wl));
                }
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            return View(vm);
        }
        public ActionResult WLHistoryDetail(int Id)
        {
            //ViewBag.ActionMenuUrl = "/Finance/CXC/TransactionDetail";
            WLHistoryVM WLH = new WLHistoryVM();
            try
            {
                var WinLoss = _WinLostHistoryRepository.GetAll().Where(s => s.Id == Id && s.WinLostHistoryItem.Any(t => t.PPInvoice.Cat_CompanyId_FK == CurrentCompanyId)).FirstOrDefault();
                WLH = new WLHistoryVM(WinLoss);

                foreach (var wl in WinLoss.WinLostHistoryItem)
                {
                    WLH.WLHistoryItemVM.Add(new WLHistoryItemVM(wl));
                }
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            return View(WLH);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult BankDetail(int BankId, DateTime DateEnd)
        {
            List<BankTransactionVM> BankTran = new List<BankTransactionVM>();

            DateTime StartDate = new DateTime(DateEnd.Year, DateEnd.Month, 1);
            DateTime EndDateSaldo = new DateTime(DateEnd.Year, DateEnd.Month, 1).AddDays(-1);

            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            string BankName = "";
            try
            {
                var BankTSaldo = _BankRepository.FindBy(a => a.Id == BankId)
                    .SelectMany(s => s.BankTransaction)
                    .Where(w => (w.Date_Bank.Value <= EndDateSaldo))
                    .OrderBy(o => o.Date_Bank).ToList();

                BankTransactionVM Saldo = new BankTransactionVM();

                Saldo.Folio = "0000";
                Saldo.BankReferent = EndDateSaldo.ToShortDateString();
                Saldo.DateBank = EndDateSaldo;
                Saldo.Concept = "Saldo a:" + EndDateSaldo.ToShortDateString();
                Saldo.Deposit = BankTSaldo.Sum(s => s.Deposit - s.Withdraw);
                Saldo.DepositMXN = BankTSaldo.Sum(s => (s.Deposit - s.Withdraw) * s.ExchangeRate);
                Saldo.Withdraw = 0;
                BankTran.Add(Saldo);

                var BankTList = _BankRepository.FindBy(a => a.Id == BankId)
                     .SelectMany(s => s.BankTransaction)
                     .Where(w => (w.Date_Bank.Value >= StartDate && w.Date_Bank.Value <= DateEnd))
                     .OrderBy(o => o.Date_Bank).ToList();

                foreach (var bt in BankTList)
                {
                    BankName = bt.Bank.Name;
                    BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                }

                ViewBag.BankId = BankId;
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Title = Resource.Add + "Transacción Banco: " + BankName;


            return View("BankDetail", BankTran);
        }

        public ActionResult AccountBalance()
        {
            ICollection<SPAccountBalanceVM> Result = new List<SPAccountBalanceVM>();
            ViewBag.Users = _ComboBoxExtensions.GetResponsibleUserId(CurrentCompanyId, true);

            try
            {
                Dictionary<string, object> Pa = new Dictionary<string, object>();
                Pa.Add("EndDate", DateTime.Now);
                List<SPAccountBalance> R = _SPAccountBalanceRepository.ExecuteStoreProcedure("sp_GetSaldoAccount", Pa).ToList();

                foreach (var item in R)
                    Result.Add(new SPAccountBalanceVM(item));
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AccountBalance(DateTime DateEnd, int? UsersId)
        {
            ICollection<SPAccountBalanceVM> Result = new List<SPAccountBalanceVM>();
            ViewBag.Users = _ComboBoxExtensions.GetResponsibleUserId(CurrentCompanyId, true);

            try
            {
                Dictionary<string, object> Pa = new Dictionary<string, object>();
                Pa.Add("EndDate", DateEnd);
                if (UsersId != null)
                    Pa.Add("UsersId", UsersId);

                List<SPAccountBalance> R = _SPAccountBalanceRepository.ExecuteStoreProcedure("sp_GetSaldoAccount", Pa).ToList();

                foreach (var item in R)
                    Result.Add(new SPAccountBalanceVM(item));
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View(Result);
        }

        public ActionResult CustomerWallet()
        {
            ICollection<CustomerWalletVM> Result = new List<CustomerWalletVM>();
            ViewBag.ActionMenuUrl = "/Finance/Report/CustomerWallet";

            try
            {
                foreach (var item in _CustomerRepository.GetWallet(CurrentCompanyId, null, null, null, null))
                    Result.Add(new CustomerWalletVM(item));
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Seller = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CustomerWallet(int? CustomerId, int? SellerId, int? WayToPay, int? Currency)
        {
            ICollection<CustomerWalletVM> Result = new List<CustomerWalletVM>();
            ViewBag.ActionMenuUrl = "/Finance/Report/CustomerWallet";

            try
            {
                foreach (var item in _CustomerRepository.GetWallet(CurrentCompanyId, CustomerId, SellerId, WayToPay, Currency))
                    Result.Add(new CustomerWalletVM(item));
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, null);
            ViewBag.Seller = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            ViewBag.WayToPay = _ComboBoxExtensions.GetWayToPay(true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);

            return View(Result);
        }
        #endregion

        #region Lamex
        public ActionResult Revaluation()
        {
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true).Where(w => w.Value != "1");
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            ReportWLFilter vm = new ReportWLFilter();
            try
            {
                vm.ExchangeRate = _CurrencyRepository.GetSingle(s => s.Id == 2).ExchangeRate;
                ViewBag.ExchangeRate = vm.ExchangeRate;

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Revaluation(ReportWLFilter vm)
        {
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true).Where(w => w.Value != "1");
            try
            {


                DateTime EndDate = vm.EndDate.AddDays(1);
                var objet = _WinLostHistoryRepository.GetSingle(s => s.DateEnd.Year == vm.EndDate.Year
                                                            && s.CurrencyId_FK == vm.Currency
                                                         && s.DateEnd.Month == vm.EndDate.Month);


                if (objet == null)
                {

                    #region Invoice


                    List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                            && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5)
                                                                            && a.Created_Date < EndDate
                                                                            && a.Cat_CurrencyId_FK == vm.Currency
                                                                            && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6))
                                                                            .OrderByDescending(a => a.Created_Date).ToList();

                    List<PPInvoice> ResultPP = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                            && (a.CreditNote == false)
                                                                            && a.InvoiceDate < EndDate
                                                                            && a.Cat_CurrencyId_FK == vm.Currency
                                                                            && a.ToPay != 0
                                                                            && (a.PP_InvoiceStatusID_FK == 1 ||
                                                                            a.PP_InvoiceStatusID_FK == 2 ||
                                                                            a.PP_InvoiceStatusID_FK == 4 ||
                                                                            a.PP_InvoiceStatusID_FK == 6 ||
                                                                            a.PP_InvoiceStatusID_FK == 11))
                                                                            .OrderByDescending(a => a.InvoiceDate).ToList();
                    foreach (var item in Result)
                        vm.ReportWL.Add(new ReportWL(item, vm.ExchangeRate));

                    foreach (var item in ResultPP)
                        vm.ReportWLPP.Add(new ReportWL(item, vm.ExchangeRate));
                    #endregion

                    #region NC

                    List<CFDI_Invoice> ResultCNC = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                            && (a.Cat_TypeInvoiceId_FK == 2)
                                                                            && a.Created_Date < EndDate
                                                                            && a.Cat_CurrencyId_FK == vm.Currency
                                                                            && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6))
                                                                            .OrderByDescending(a => a.Created_Date).ToList();

                    List<PPInvoice> ResultPPNC = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                            && (a.CreditNote == true)
                                                                            && a.InvoiceDate < EndDate
                                                                            && a.Cat_CurrencyId_FK == vm.Currency
                                                                            && (a.PP_InvoiceStatusID_FK == 1 ||
                                                                            a.PP_InvoiceStatusID_FK == 2 ||
                                                                            a.PP_InvoiceStatusID_FK == 4 ||
                                                                            a.PP_InvoiceStatusID_FK == 6 ||
                                                                            a.PP_InvoiceStatusID_FK == 11))
                                                                            .OrderByDescending(a => a.InvoiceDate).ToList();
                    foreach (var item in ResultCNC)
                        vm.ReportWL.Add(new ReportWL(item, vm.ExchangeRate));

                    foreach (var item in ResultPPNC)
                        vm.ReportWLPP.Add(new ReportWL(item, vm.ExchangeRate));
                    #endregion

                    Dictionary<string, object> Pa = new Dictionary<string, object>();
                    Pa.Add("EndDate", EndDate);
                    List<SPAccountBalance> R = _SPAccountBalanceRepository.ExecuteStoreProcedure("sp_GetSaldoAccount", Pa).ToList();

                    if (vm.Currency == 2)
                    {
                        #region Bank
                        vm.Bank = R.Where(w => w.Account == "102-2001" || w.Account == "102-2002" || w.Account == "102-2003").Sum(s => s.Balance);
                        vm.Bank_MXN = vm.Bank * vm.ExchangeRate;
                        vm.BANK_Closed = vm.Bank_MXN - vm.Bank;
                        vm.BANK_PreClosed = R.Where(w => w.Account == "102-2999").Sum(s => s.Balance);
                        vm.BANK_Revaluation = vm.BANK_Closed - vm.BANK_PreClosed;
                        #endregion 

                        #region client 
                        vm.Client = R.Where(w => w.Account.Contains("103-2") && w.Account != "103-2999").Sum(s => s.Balance);
                        vm.Client_MXN = vm.Client * vm.ExchangeRate;
                        vm.Client_Closed = vm.Client_MXN - vm.Client;
                        vm.Client_PreClosed = R.Where(w => w.Account == "103-2999").Sum(s => s.Balance);
                        vm.Client_Revaluation = vm.Client_Closed - vm.Client_PreClosed;
                        #endregion

                        #region Prov
                        vm.Prov = R.Where(w => w.Account.Contains("201-2") && w.Account != "201-2999" && w.Account != "201-2038" && w.Account != "201-2998").Sum(s => s.Balance);
                        vm.Prov_MXN = vm.Prov * vm.ExchangeRate;
                        vm.Prov_Closed = vm.Prov_MXN - vm.Prov;
                        vm.Prov_PreClosed = R.Where(w => w.Account == "201-2999").Sum(s => s.Balance);
                        vm.Prov_Revaluation = vm.Prov_PreClosed - vm.Prov_Closed;
                        #endregion
                    }
                    else
                    {
                        #region Bank
                        vm.Bank = R.Where(w => w.Account == "102-2004").Sum(s => s.Balance);
                        vm.Bank_MXN = vm.Bank * vm.ExchangeRate;
                        vm.BANK_Closed = vm.Bank_MXN - vm.Bank;
                        vm.BANK_PreClosed = R.Where(w => w.Account == "102-2998").Sum(s => s.Balance);
                        vm.BANK_Revaluation = vm.BANK_Closed - vm.BANK_PreClosed;
                        #endregion 

                        #region Prov
                        vm.Prov = R.Where(w => w.Account == "201-2038").Sum(s => s.Balance);
                        vm.Prov_MXN = vm.Prov * vm.ExchangeRate;
                        vm.Prov_Closed = vm.Prov_MXN - vm.Prov;
                        vm.Prov_PreClosed = R.Where(w => w.Account == "201-2998").Sum(s => s.Balance);
                        vm.Prov_Revaluation = vm.Prov_PreClosed - vm.Prov_Closed;
                        #endregion

                    }

                }
                else
                {
                    ModelState.AddModelError("", Resource.ErrorWinLoss);
                }

            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveRevaluation(ReportWLFilter vm)
        {
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true).Where(w => w.Value != "1");
            try
            {


                DateTime EndDate = vm.EndDate.AddDays(1);
                var objet = _WinLostHistoryRepository.GetSingle(s => s.DateEnd.Year == vm.EndDate.Year
                                                            && s.CurrencyId_FK == vm.Currency
                                                         && s.DateEnd.Month == vm.EndDate.Month);
                if (objet == null)
                {
                    WinLostHistory WL = new WinLostHistory();
                    WL.Created_Date = DateTime.Now;
                    WL.Created_User = CurrentUserId;
                    WL.Win_Customer = vm.Win_C;
                    WL.Lost_Customer = vm.Lost_C;
                    WL.Win_Provider = vm.Win_P;
                    WL.Lost_Provider = vm.Lost_P;
                    WL.DateEnd = vm.EndDate;
                    WL.CurrencyId_FK = vm.Currency;
                    WL.ExchangeRate = vm.ExchangeRate;

                    #region ChangeExchangeRate

                    List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                     && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5)
                                                                     && a.Created_Date < EndDate
                                                                     && a.Cat_CurrencyId_FK == vm.Currency
                                                                     && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6))
                                                                     .OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var r in Result)
                    {
                        WinLostHistoryItem WLI = new WinLostHistoryItem();
                        WLI.CFDI_InvoiceId_FK = r.Id;
                        WLI.ExchangeRate_OR = r.ExchangeRate;
                        WLI.ExchangeRate_New = vm.ExchangeRate;
                        WLI.Amount_USD = r.ToPay;
                        WLI.Amount_MXN = WLI.Amount_USD * WLI.ExchangeRate_OR;
                        WLI.Amount_COM = WLI.Amount_USD * WLI.ExchangeRate_New;
                        WLI.Amount_Dif = WLI.Amount_COM - WLI.Amount_MXN;
                        WLI.Created_Date = r.Created_Date;
                        WLI.Created_User = CurrentUserId;
                        if (WLI.Amount_Dif != 0)
                            WL.WinLostHistoryItem.Add(WLI);

                        r.LastMonthExchangeRate = r.ExchangeRate;
                        r.ExchangeRate = vm.ExchangeRate;
                        _InvoiceRepository.Edit(r);
                    }


                    List<PPInvoice> ResultPP = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                            && (a.CreditNote == false)
                                                                            && a.InvoiceDate < EndDate
                                                                            && a.Cat_CurrencyId_FK == vm.Currency
                                                                             && (a.PP_InvoiceStatusID_FK == 1 ||
                                                                            a.PP_InvoiceStatusID_FK == 2 ||
                                                                            a.PP_InvoiceStatusID_FK == 4 ||
                                                                            a.PP_InvoiceStatusID_FK == 6 ||
                                                                            a.PP_InvoiceStatusID_FK == 11))
                                                                            .OrderByDescending(a => a.InvoiceDate.Value).ToList();

                    foreach (var r in ResultPP)
                    {
                        WinLostHistoryItem WLI = new WinLostHistoryItem();
                        WLI.PP_InvoiceId_FK = r.Id;
                        WLI.ExchangeRate_OR = r.Rate;
                        WLI.ExchangeRate_New = vm.ExchangeRate;
                        WLI.Amount_USD = r.ToPay;
                        WLI.Amount_MXN = WLI.Amount_USD * WLI.ExchangeRate_OR;
                        WLI.Amount_COM = WLI.Amount_USD * WLI.ExchangeRate_New;
                        WLI.Amount_Dif = WLI.Amount_MXN - WLI.Amount_COM;
                        WLI.Created_Date = r.InvoiceDate.Value;
                        WLI.Created_User = CurrentUserId;
                        if (WLI.Amount_Dif != 0)
                            WL.WinLostHistoryItem.Add(WLI);

                        r.LastMonthRate = r.Rate;
                        r.Rate = vm.ExchangeRate;
                        _PPInvoiceRepository.Edit(r);
                    }


                    List<CFDI_Invoice> ResultNC = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                     && (a.Cat_TypeInvoiceId_FK == 2  )
                                                     && a.Created_Date < EndDate
                                                     && a.Cat_CurrencyId_FK == vm.Currency
                                                     && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6))
                                                     .OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var r in ResultNC)
                    {
                        WinLostHistoryItem WLI = new WinLostHistoryItem();
                        WLI.CFDI_InvoiceId_FK = r.Id;
                        WLI.ExchangeRate_OR = r.ExchangeRate;
                        WLI.ExchangeRate_New = vm.ExchangeRate;
                        WLI.Amount_USD = r.ToPay;
                        WLI.Amount_MXN = WLI.Amount_USD * WLI.ExchangeRate_OR;
                        WLI.Amount_COM = WLI.Amount_USD * WLI.ExchangeRate_New;
                        WLI.Amount_Dif = WLI.Amount_MXN - WLI.Amount_COM;
                        WLI.Created_Date = r.Created_Date;
                        WLI.Created_User = CurrentUserId;
                        if (WLI.Amount_Dif != 0)
                            WL.WinLostHistoryItem.Add(WLI);

                        r.LastMonthExchangeRate = r.ExchangeRate;
                        r.ExchangeRate = vm.ExchangeRate;
                        _InvoiceRepository.Edit(r);
                    }


                    List<PPInvoice> ResultPPNC = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                            && (a.CreditNote == true)
                                                                            && a.InvoiceDate < EndDate
                                                                            && a.Cat_CurrencyId_FK == vm.Currency
                                                                            && (a.PP_InvoiceStatusID_FK == 1 ||
                                                                            a.PP_InvoiceStatusID_FK == 2 ||
                                                                            a.PP_InvoiceStatusID_FK == 4 ||
                                                                            a.PP_InvoiceStatusID_FK == 6 ||
                                                                            a.PP_InvoiceStatusID_FK == 11))
                                                                            .OrderByDescending(a => a.InvoiceDate.Value).ToList();

                    foreach (var r in ResultPPNC)
                    {
                        WinLostHistoryItem WLI = new WinLostHistoryItem();
                        WLI.PP_InvoiceId_FK = r.Id;
                        WLI.ExchangeRate_OR = r.Rate;
                        WLI.ExchangeRate_New = vm.ExchangeRate;
                        WLI.Amount_USD = r.ToPay;
                        WLI.Amount_MXN = WLI.Amount_USD * WLI.ExchangeRate_OR;
                        WLI.Amount_COM = WLI.Amount_USD * WLI.ExchangeRate_New;
                        WLI.Amount_Dif = WLI.Amount_COM - WLI.Amount_MXN;
                        WLI.Created_Date = r.InvoiceDate.Value;
                        WLI.Created_User = CurrentUserId;
                        if (WLI.Amount_Dif != 0)
                            WL.WinLostHistoryItem.Add(WLI);

                        r.LastMonthRate = r.Rate;
                        r.Rate = vm.ExchangeRate;
                        _PPInvoiceRepository.Edit(r);
                    }

                    _WinLostHistoryRepository.Add(WL);
                    _unitOfWork.Commit();

                    #endregion
                }
                else
                {
                    ModelState.AddModelError("", Resource.ErrorWinLoss);
                }

            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View("Revaluation", vm);
        }

        public ActionResult LegderByPO(DateTime? DateStart_i, DateTime? DateEnd_i, int? Article, int? PurchaseOrder, bool FromHistorics = false)
        {

            List<Legder> Lst_Data = new List<Legder>();
            List<int> StatusLedger = new List<int>();
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            if (DateEnd_i != null && DateEnd_i != null)
            {
                DateStart = DateStart_i.Value;
                DateEnd = DateEnd_i.Value.AddDays(1);
                if (FromHistorics)
                    StatusLedger.Add(1);
                else
                    StatusLedger.Add(2);

            }
            var ConfigLedgerVM = GetConfigLedger();

            ViewBag.ClosedContract = StatusLedger;

            try
            {
                var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateStart, DateEnd, CurrentCompanyId, null, null, null, 24, null).ToList();


                data = data.Where(a =>
                                    a.PO_External &&
                                    (Article == null || a.PurchaseOrderItem.Any(b => b.Cat_ArticleId_FK == Article)) &&
                                    (PurchaseOrder == null || a.Id == PurchaseOrder)
                                   ).OrderBy(a => a.Folio).ToList();



                foreach (var item in data)
                {
                    var UOMConversion = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);
                    Lst_Data.Add(new Legder(item, UOMConversion, null, CurrentPortalPURL, ConfigLedgerVM));
                }
                //
                //ViewBag.PurchaseOrders = GetPO(data);
            }
            catch
            {
            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, new List<int> { 1, 3, 5 }, true);
            ViewBag.ContractStatus = GetContractStatus;
            List<int> TypeProducts = new List<int>
            {
                1,//Materia Prima
                3,//Miceleanos
                5//Inderectos
            };

            ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);
            ViewBag.Brands = _ComboBoxExtensions.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);





            return View(Lst_Data);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LegderByPO(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Provider, int? Currency, int? Article, int? PurchaseOrder, List<int> StatusContract, int? Brand, int? Group, int? Buyer, string PO_Folio)
        {
            List<Legder> Lst_Data = new List<Legder>();

            try
            {
                var ConfigLedgerVM = GetConfigLedger();

                bool? ClosedContractVal = null;


                var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, null, 24, ClosedContractVal, PurchaseOrder)
                                                    .Where(a =>
                                                                (Warehouse == null || a.WHS_WarehouseId_FK == Warehouse) &&
                                                                a.PO_External &&
                                                                // a.Received !=null &&  

                                                                (Article == null || a.PurchaseOrderItem.Any(b => b.Cat_ArticleId_FK == Article)) &&
                                                                (Brand == null || a.PurchaseOrderItem.Any(b => b.Article.Cat_BrandId_FK == Brand)) &&
                                                                (Group == null || a.PurchaseOrderItem.Any(b => b.Article.SubGroup.Cat_GroupId_FK == Group)) &&
                                                                (Buyer == null || a.PurchaseOrderItem.Any(b => b.Cat_BuyerId_FK == Buyer))
                                                                //(PurchaseOrder == null || a.Id == PurchaseOrder)
                                                                ).OrderBy(a => a.Folio).ToList();

                foreach (PurchaseOrder item in data.AsParallel())
                {
                    var UOM_COnversion = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);

                    Lst_Data.Add(new Legder(item, UOM_COnversion, Article, CurrentPortalPURL, ConfigLedgerVM));
                }


                if (StatusContract != null && StatusContract.Count > 0)
                    Lst_Data = Lst_Data.Where(a => StatusContract.Contains(a.StatusLedger)).AsParallel().ToList();


                //ViewBag.PurchaseOrders = GetPO(data);
            }
            catch (Exception e)
            {

            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, new List<int> { 1, 3, 5 }, true);
            List<int> TypeProducts = new List<int>
            {
                1,//Materia Prima
                2,//PT
                
            };

            ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);
            ViewBag.GroupArticle = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.ClosedContract = StatusContract;
            ViewBag.ContractStatus = GetContractStatus;
            ViewBag.Brands = _ComboBoxExtensions.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.PurchaseOrder = PurchaseOrder;
            ViewBag.Po_Folio = PO_Folio;

            return View(Lst_Data);
        }

        public ActionResult HistoricsClosedLedger()
        {
            List<Ledger_SummaryClosedContractsVM> lst_ledger_SummaryClosed = new List<Ledger_SummaryClosedContractsVM>();
            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;
            try
            {
                var data = _SummaryClosedContractsRepository.FindBy(a =>
                 a.Created_Date >= DateStart
                 && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                ).Include(a => a.PurchaseOrderExternal)
                .Include(b => b.UnitOfMeasureConversion)
                .Include(c => c.Currency)
                .Include(d => d.Article)
                .Include(d => d.PurchaseOrderExternal.PurchaseOrder.Select(s => s.PPInvoiceOC.Select(s2 => s2.PPInvoice.PPTransactionInvoice.Select(s3 => s3.BankTransaction))))
                ;


                foreach (var item in data)
                    lst_ledger_SummaryClosed.Add(new Ledger_SummaryClosedContractsVM(item));



            }
            catch
            {


            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            List<int> TypeProducts = new List<int>
            {
                1,//Materia Prima
                3,//Miceleanos
                5//Inderectos
            };
            ViewBag.PurchaseOrders = new List<SelectListItem>();
            ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);
            return View(lst_ledger_SummaryClosed);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HistoricsClosedLedger(DateTime DateStart, DateTime DateEnd, int? Provider, int? Currency, int? Article, int? Buyer, int? PurchaseOrder)
        {
            List<Ledger_SummaryClosedContractsVM> lst_ledger_SummaryClosed = new List<Ledger_SummaryClosedContractsVM>();

            try
            {
                List<SummaryClosedContracts> data = null;
                if (PurchaseOrder != null)
                {
                    data = _SummaryClosedContractsRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                    a.PurchaseOrderExternal.PurchaseOrders.Any(b => b.PurchaseOrderItem.Any(c => c.PO_PurchaseOrderId_FK == PurchaseOrder)))
                        .Include(a => a.PurchaseOrderExternal)
                .Include(b => b.UnitOfMeasureConversion)
                .Include(c => c.Currency)
                .Include(d => d.Article)
                .Include(d => d.PurchaseOrderExternal.PurchaseOrder.Select(s => s.PPInvoiceOC.Select(s2 => s2.PPInvoice.PPTransactionInvoice.Select(s3 => s3.BankTransaction))))
                .OrderBy(a => a.Created_Date)
                .ToList();
                    goto ProcessData;
                }

                data = _SummaryClosedContractsRepository.FindBy(a =>
                a.Created_Date >= DateStart
                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                && a.Cat_CompanyId_FK == CurrentCompanyId
                && (Currency == null || a.PO_CurrencyId_FK == Currency)
                && (Article == null || a.ArticleId_FK == Article)
                && (Buyer == null || a.PurchaseOrderExternal.PurchaseOrders.Any(b => b.PurchaseOrderItem.Any(c => c.Cat_BuyerId_FK == Buyer)))
                && (Provider == null || a.PurchaseOrderExternal.PurchaseOrders.Any(b => b.Cat_ProviderId_FK == Provider))
               ).Include(a => a.PurchaseOrderExternal)
               .Include(b => b.UnitOfMeasureConversion)
               .Include(c => c.Currency)
               .Include(d => d.Article)
               .Include(d => d.PurchaseOrderExternal.PurchaseOrder.Select(s => s.PPInvoiceOC.Select(s2 => s2.PPInvoice.PPTransactionInvoice.Select(s3 => s3.BankTransaction))))
               .OrderBy(a => a.Created_Date)
               .ToList();

            ProcessData:
                foreach (var item in data)
                    lst_ledger_SummaryClosed.Add(new Ledger_SummaryClosedContractsVM(item));
            }
            catch
            {


            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            List<int> TypeProducts = new List<int>
            {
                1,//Materia Prima
                3,//Miceleanos
                5//Inderectos
            };

            ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);
            ViewBag.PurchaseOrders = new List<SelectListItem>();
            return View(lst_ledger_SummaryClosed);
        }

        public ActionResult LegderByPOSimplified()
        {
            List<Legder> Lst_Data = new List<Legder>();

            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;

            try
            {
                var ConfigLedgerVM = GetConfigLedger();

                var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateStart, DateTime.Now, CurrentCompanyId, null, null, null, 24, null).ToList();




                //foreach (PurchaseOrder item in data)
                //    Lst_Data.Add(new Legder(item,

                //        _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK),
                //        null,
                //         CurrentPortalPURL,
                //        true)

                //       );

                foreach (var item in data)
                {
                    var UOMConversion = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);
                    Lst_Data.Add(new Legder(item, UOMConversion, null, CurrentPortalPURL, ConfigLedgerVM));
                }

                ViewBag.PurchaseOrders = GetPO(data);
            }
            catch (Exception)
            {


            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, new List<int> { 1, 3, 5 }, true);
            ViewBag.ContractStatus = GetContractStatus;
            List<int> TypeProducts = new List<int>
            {
                1,//Materia Prima
                3,//Miceleanos
                5//Inderectos
            };
            ViewBag.Brands = _ComboBoxExtensions.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);

            ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);
            ViewBag.Action = "LegderByPOSimplified";
            ViewBag.ExpenseGroups = GetExpenseGroups();
            return View(Lst_Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LegderByPOSimplified(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Provider, int? Currency, int? Article, int? PurchaseOrder, List<int> StatusContract, int? Brand, int? Group, int? Buyer, bool? OnlyPOWithComments)
        {
            List<Legder> Lst_Data = new List<Legder>();

           
                var ConfigLedgerVM = GetConfigLedger();


                var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, null, 24, null, PurchaseOrder)
                                                    .Where(a =>
                                                                (Warehouse == null || a.WHS_WarehouseId_FK == Warehouse) &&
                                                                a.PO_External &&
                                                                (Article == null || a.PurchaseOrderItem.Any(b => b.Cat_ArticleId_FK == Article)) &&
                                                                 (Brand == null || a.PurchaseOrderItem.Any(b => b.Article.Cat_BrandId_FK == Brand)) &&
                                                                (Group == null || a.PurchaseOrderItem.Any(b => b.Article.SubGroup.Cat_GroupId_FK == Group)) &&
                                                                (Buyer == null || a.PurchaseOrderItem.Any(b => b.Cat_BuyerId_FK == Buyer)) &&
                                                                (PurchaseOrder == null || a.Id == PurchaseOrder)
                                                                ).OrderBy(a => a.Folio).ToList();

                //foreach (PurchaseOrder item in data.AsParallel())
                //    Lst_Data.Add(new Legder(item,
                //    _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK),
                //    Article,CurrentPortalPURL, true
                //    )
                //   );

                foreach (var item in data)
                {
                    var UOMConversion = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);
                    Lst_Data.Add(new Legder(item, UOMConversion, null, CurrentPortalPURL, ConfigLedgerVM));
                }

                if (StatusContract != null && StatusContract.Count > 0)
                    Lst_Data = Lst_Data.Where(a => StatusContract.Contains(a.StatusLedger)).AsParallel().ToList();

                if (OnlyPOWithComments == true)
                    Lst_Data = Lst_Data.Where(a => a.AnyCommentsReject == true).AsParallel().ToList();


                ViewBag.PurchaseOrders = GetPO(data);
           

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, new List<int> { 1, 3, 5 }, true);
            List<int> TypeProducts = new List<int>
            {
                1,//Materia Prima
                2,//PT
                
            };

            ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);
            ViewBag.GroupArticle = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.ContractStatus = GetContractStatus;
            ViewBag.ClosedContract = StatusContract;
            ViewBag.Brands = _ComboBoxExtensions.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Action = "LegderByPOSimplified";
            ViewBag.ExpenseGroups = GetExpenseGroups();
            return View(Lst_Data);
        }

        public ActionResult LegderByPOSimplifiedForSellers()
        {
            List<Legder> Lst_Data = new List<Legder>();

            DateTime DateStart = DateTime.Now.AddMonths(-1);
            DateTime DateEnd = DateTime.Now;

            try
            {
                var ConfigLedgerVM = GetConfigLedger();


                var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateStart, DateTime.Now, CurrentCompanyId, null, null, null, 24, null).ToList();

                foreach (var item in data)
                {
                    var UOMConversion = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);
                    Lst_Data.Add(new Legder(item, UOMConversion, null, CurrentPortalPURL, ConfigLedgerVM));
                }


                //foreach (PurchaseOrder item in data)
                //    Lst_Data.Add(new Legder(item,
                //        _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK), null, CurrentPortalPURL, true)

                //       );

                ViewBag.PurchaseOrders = GetPO(data);
            }
            catch (Exception e)
            {


            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, new List<int> { 1, 3, 5 }, true);
            ViewBag.ContractStatus = GetContractStatus;
            List<int> TypeProducts = new List<int>
            {
                1,//Materia Prima
                3,//Miceleanos
                5//Inderectos
            };
            ViewBag.Brands = _ComboBoxExtensions.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);
            ViewBag.ExpenseGroups = GetExpenseGroups();
            ViewBag.Action = "LegderByPOSimplifiedForSellers";

            return View("LegderByPOSimplified", Lst_Data);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LegderByPOSimplifiedForSellers(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Provider, int? Currency, int? Article, int? PurchaseOrder, List<int> StatusContract, int? Brand, int? Group, int? Buyer)
        {
            List<Legder> Lst_Data = new List<Legder>();

            try
            {

                var ConfigLedgerVM = GetConfigLedger();


                var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, null, 24, null, PurchaseOrder)
                                                    .Where(a =>
                                                                (Warehouse == null || a.WHS_WarehouseId_FK == Warehouse) &&
                                                                a.PO_External &&
                                                                (Article == null || a.PurchaseOrderItem.Any(b => b.Cat_ArticleId_FK == Article)) &&
                                                                 (Brand == null || a.PurchaseOrderItem.Any(b => b.Article.Cat_BrandId_FK == Brand)) &&
                                                                (Group == null || a.PurchaseOrderItem.Any(b => b.Article.SubGroup.Cat_GroupId_FK == Group)) &&
                                                                (Buyer == null || a.PurchaseOrderItem.Any(b => b.Cat_BuyerId_FK == Buyer))
                                                                ).OrderBy(a => a.Folio).ToList();
                foreach (var item in data)
                {
                    var UOMConversion = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);
                    Lst_Data.Add(new Legder(item, UOMConversion, Article, CurrentPortalPURL, ConfigLedgerVM));
                }







                if (StatusContract != null && StatusContract.Count > 0)
                    Lst_Data = Lst_Data.Where(a => StatusContract.Contains(a.StatusLedger)).AsParallel().ToList();



                ViewBag.PurchaseOrders = GetPO(data);
            }
            catch (Exception e)
            {

            }

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Warehouse = _ComboBoxExtensions.GetWarehouseByTypeProduct(CurrentCompanyId, new List<int> { 1, 3, 5 }, true);
            List<int> TypeProducts = new List<int>
            {
                1,//Materia Prima
                2,//PT
                
            };

            ViewBag.Article = GetArticlesByGroupTypePurchase(TypeProducts);
            ViewBag.GroupArticle = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.ContractStatus = GetContractStatus;
            ViewBag.ClosedContract = StatusContract;
            ViewBag.Brands = _ComboBoxExtensions.GetBrands(CurrentCompanyId, true);
            ViewBag.Buyers = _ComboBoxExtensions.GetBuyers(CurrentCompanyId, true, false);
            ViewBag.Group = _ComboBoxExtensions.GetGroup(CurrentCompanyId, true);
            ViewBag.Action = "LegderByPOSimplifiedForSellers";
            ViewBag.ExpenseGroups = GetExpenseGroups();
            return View("LegderByPOSimplified", Lst_Data);
        }

        public ActionResult PrintLedger(DateTime DateStart, DateTime DateEnd, int? Warehouse, int? Provider, int? Currency, int? Article, string PurchaseOrder, string StatusContract, int? Buyer)
        {
            List<Legder> Lst_Data = new List<Legder>();

            try
            {
                bool? ClosedContractVal = null;
                List<int> Pos = new List<int>();
                if (!string.IsNullOrEmpty(PurchaseOrder))
                {
                    List<string> _poss = JsonConvert.DeserializeObject<List<string>>(PurchaseOrder);

                    foreach (var item in _poss)
                        Pos.Add(int.Parse(item));

                    Pos = Pos.Distinct().ToList();
                }

                var data = _PurchaseOrderRepository.GetPurchaseOrders_Ex(DateStart, DateEnd, CurrentCompanyId, Provider, Currency, null, 24, ClosedContractVal)
                                                    .Where(a =>
                                                                (Warehouse == null || a.WHS_WarehouseId_FK == Warehouse) &&
                                                                a.PO_External &&
                                                                // a.Received !=null &&  
                                                                (Buyer == null || a.PurchaseOrderItem.Any(b => b.Cat_BuyerId_FK == Buyer)) &&
                                                                (Article == null || a.PurchaseOrderItem.Any(b => b.Cat_ArticleId_FK == Article)) &&
                                                                (Pos.Count == 0 || Pos.Contains(a.Id))
                                                                ).OrderBy(a => a.Folio).ToList();

                foreach (PurchaseOrder item in data)
                    Lst_Data.Add(new Legder(item,
                    _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, item.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK),
                    Article
                    , CurrentPortalPURL
                    , GetConfigLedger()
                    )
                   );





                if (StatusContract != null && StatusContract != "")
                {
                    List<int> _status = JsonConvert.DeserializeObject<List<int>>(StatusContract);
                    if (_status != null && _status.Count > 0)
                        Lst_Data = Lst_Data.Where(a => _status.Contains(a.StatusLedger)).AsParallel().ToList();
                }


                var builder = new PDFResult(this, "PrintLedger", Lst_Data, true, "");

                return builder.GetPdf();
            }
            catch (Exception e)
            { return RedirectToAction("LegderByPO"); }

            //return View(Lst_Data);

        }
        #endregion

        #region Pólizas
        public ActionResult WinLossPolicies(string PolicyData)
        {

            int i = 0;  //  Cantidad de pólizas generadas
            int ERPProcessId = 510; //  Id del proceso en el ERP
            ViewBag.Error = false;  //  Resultado final (true | false)

            try
            {

                WinLoss WinLoss = JsonConvert.DeserializeObject<WinLoss>(PolicyData);
                if (WinLoss != null)
                {
                    string WinConcept = "";
                    string LossConcept = "";
                    DateTime dt = WinLoss.DateTime;
                    string dtString = dt.ToString();

                    WinConcept = "Ganancia cambiaria al " + dtString;
                    LossConcept = "Pérdida cambiaria al " + dtString;

                    /*
                     *  Clientes
                     */

                    //  Ganancia
                    if ((WinLoss.Customers.Win + WinLoss.Customers.N_Win) != 0)
                    {
                        var CWin = CustomerPolicy(1, ERPProcessId, WinLoss, WinConcept, LossConcept, dt, dtString);
                        if (CWin != null)
                        {
                            i++;
                            _ManualPolicyRepository.Add(CWin);
                        }
                    }
                    //  Pérdida
                    if ((WinLoss.Customers.Loss + WinLoss.Customers.N_Loss) != 0)
                    {

                        var CLoss = CustomerPolicy(-1, ERPProcessId, WinLoss, WinConcept, LossConcept, dt, dtString);
                        if (CLoss != null)
                        {
                            i++;
                            _ManualPolicyRepository.Add(CLoss);
                        }
                    }

                    /*
                     *  Proveedores
                     */

                    //  Ganancia
                    if ((WinLoss.Providers.Win + WinLoss.Providers.N_Win) != 0)
                    {

                        var PWin = ProviderPolicy(1, ERPProcessId, WinLoss, WinConcept, LossConcept, dt, dtString);
                        if (PWin != null)
                        {
                            i++;
                            _ManualPolicyRepository.Add(PWin);
                        }
                    }

                    //  Pérdida
                    if ((WinLoss.Providers.Loss + WinLoss.Providers.N_Loss) != 0)
                    {
                        var PLoss = ProviderPolicy(-1, ERPProcessId, WinLoss, WinConcept, LossConcept, dt, dtString);
                        if (PLoss != null)
                        {
                            i++;
                            _ManualPolicyRepository.Add(PLoss);
                        }
                    }

                    /*
                     *  Bancos
                     */
                    foreach (var Bank in WinLoss.Banks)
                    {
                        //  Ganancia o pérdida definida en Bank.win
                        var PBank = BankPolicy(Bank.win, ERPProcessId, Bank, WinConcept, LossConcept, dt, dtString, WinLoss.ExchangeRate);
                        if (PBank != null)
                        {
                            i++;
                            _ManualPolicyRepository.Add(PBank);
                        }
                    }

                    WinLostHistory WL = new WinLostHistory();
                    WL.Created_Date = DateTime.Now;
                    WL.Created_User = CurrentUserId;
                    WL.Win_Customer = (WinLoss.Customers.Win + WinLoss.Customers.N_Win);
                    WL.Lost_Customer = (WinLoss.Customers.Loss + WinLoss.Customers.N_Loss);
                    WL.Win_Provider = (WinLoss.Providers.Win + WinLoss.Providers.N_Win);
                    WL.Lost_Provider = (WinLoss.Providers.Loss + WinLoss.Providers.N_Loss);
                    WL.DateEnd = WinLoss.DateTime;
                    WL.ExchangeRate = WinLoss.ExchangeRate;

                    #region ChangeExchangeRate

                    List<CFDI_Invoice> Result = _InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                     && (a.Cat_TypeInvoiceId_FK == 1 || a.Cat_TypeInvoiceId_FK == 4 || a.Cat_TypeInvoiceId_FK == 5)
                                                                     && a.Created_Date <= WinLoss.DateTime
                                                                     && a.Cat_CurrencyId_FK != 1
                                                                     && (a.InvoiceStatusId_FK == 1 || a.InvoiceStatusId_FK == 6))
                                                                     .OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var r in Result)
                    {
                        WinLostHistoryItem WLI = new WinLostHistoryItem();
                        WLI.CFDI_InvoiceId_FK = r.Id;
                        WLI.ExchangeRate_OR = r.ExchangeRate;
                        WLI.ExchangeRate_New = WinLoss.ExchangeRate;
                        WLI.Amount_USD = r.ToPay;
                        WLI.Amount_MXN = WLI.Amount_USD * WLI.ExchangeRate_OR;
                        WLI.Amount_COM = WLI.Amount_USD * WLI.ExchangeRate_New;
                        WLI.Amount_Dif = WLI.Amount_COM - WLI.Amount_MXN;
                        WLI.Created_Date = DateTime.Now;
                        WLI.Created_User = CurrentUserId;
                        if (WLI.Amount_Dif != 0)
                            WL.WinLostHistoryItem.Add(WLI);

                        r.LastMonthExchangeRate = r.ExchangeRate;
                        r.ExchangeRate = WinLoss.ExchangeRate;
                        _InvoiceRepository.Edit(r);
                    }


                    List<PPInvoice> ResultPP = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                                            && (a.CreditNote == false)
                                                                            && a.InvoiceDate <= WinLoss.DateTime
                                                                            && a.Cat_CurrencyId_FK != 1
                                                                            && (a.PP_InvoiceStatusID_FK == 1 ||
                                                                            a.PP_InvoiceStatusID_FK == 2 ||
                                                                            a.PP_InvoiceStatusID_FK == 5 ||
                                                                            a.PP_InvoiceStatusID_FK == 6 ||
                                                                        a.PP_InvoiceStatusID_FK == 11))
                                                                            .OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var r in ResultPP)
                    {
                        WinLostHistoryItem WLI = new WinLostHistoryItem();
                        WLI.PP_InvoiceId_FK = r.Id;
                        WLI.ExchangeRate_OR = r.Rate;
                        WLI.ExchangeRate_New = WinLoss.ExchangeRate;
                        WLI.Amount_USD = r.ToPay;
                        WLI.Amount_MXN = WLI.Amount_USD * WLI.ExchangeRate_OR;
                        WLI.Amount_COM = WLI.Amount_USD * WLI.ExchangeRate_New;
                        WLI.Amount_Dif = WLI.Amount_MXN - WLI.Amount_COM;
                        WLI.Created_Date = DateTime.Now;
                        WLI.Created_User = CurrentUserId;
                        if (WLI.Amount_Dif != 0)
                            WL.WinLostHistoryItem.Add(WLI);

                        r.LastMonthRate = r.Rate;
                        r.Rate = WinLoss.ExchangeRate;
                        _PPInvoiceRepository.Edit(r);
                    }

                    //List<Model.Bank> ResultBank = _BankRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                    //                                                       && a.Is_bridge == false
                    //                                                      && a.Cat_CurrencyId_FK != 1)
                    //                                                      .OrderByDescending(a => a.Created_Date).ToList();
                    foreach (var r in WinLoss.Banks)
                    {
                        WinLostHistoryItem WLI = new WinLostHistoryItem();
                        WLI.Cat_BankId_FK = r.id;
                        WLI.ExchangeRate_OR = WinLoss.ExchangeRate;
                        WLI.ExchangeRate_New = WinLoss.ExchangeRate;
                        WLI.Amount_USD = r.AmountUSD;
                        WLI.Amount_MXN = r.AmountToDay;
                        WLI.Amount_COM = r.AmountCap;
                        WLI.Amount_Dif = r.value;
                        WLI.Created_Date = DateTime.Now;
                        WLI.Created_User = CurrentUserId;

                        if (WLI.Amount_Dif != 0)
                            WL.WinLostHistoryItem.Add(WLI);

                    }
                    #endregion

                    _WinLostHistoryRepository.Add(WL);
                    _unitOfWork.Commit();

                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = true;
                Utilities.Log(ERPProcessId, ex, 0);
            }

            /*
             *  Si no hay error y se guardaron los registros en la tabla de pólizas manuales
             *  Crear asientos contables definitivos
             *          Parámetros de entrada
             *              i:              cantidad de los útlimos registros creados
             *              ERPProcessId:    Id del proceso del ERP que origina el asiento contables
             *              
             *          Valor de salida
             *              true | false
             */

            if (!ViewBag.Error && i > 0)
                ViewBag.Error = CreatePolicies(i, ERPProcessId);

            return View();
        }

        private ManualPolicy CustomerPolicy(int WinOrLoss, int ERPProcessId, WinLoss WinLoss, string WinConcept, string LossConcept, DateTime dt, string dtString)
        {
            //  Clientes

            _IPolicyService._Helpers._CompanyId = CurrentCompanyId;
            string For = "CLIENTES: ";
            WinConcept = For + WinConcept;
            LossConcept = For + LossConcept;

            ManualPolicy Policy = new ManualPolicy();

            try
            {
                decimal Ammount = 0;
                switch (WinOrLoss)
                {
                    case 1:
                        //  Ganancia
                        Ammount = Math.Abs(WinLoss.Customers.Win + WinLoss.Customers.N_Win);
                        //  Encabezado póliza
                        Policy.Ammount = Ammount;
                        Policy.Cat_CompanyId_FK = CurrentCompanyId;
                        Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.Concept = WinConcept;
                        Policy.Created_Date = dt;
                        Policy.Created_User = CurrentUserId;
                        Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;
                        //  Cargo
                        if (WinLoss.Customers.Win != 0)
                        {
                            Policy.ManualPolicyItem.Add(new ManualPolicyItem
                            {
                                Ammount = WinLoss.Customers.Win,
                                Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("11040200000").Id,
                                Concept = WinConcept,
                                ManualPolicy_Id_FK = Policy.Id,
                                MovementType = 1,
                                Created_Date = dt,
                                Created_User = CurrentUserId
                            });
                        }
                        if (WinLoss.Customers.N_Win != 0)
                        {
                            Policy.ManualPolicyItem.Add(new ManualPolicyItem
                            {
                                Ammount = WinLoss.Customers.N_Win,
                                Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("11040100000").Id,
                                Concept = WinConcept,
                                ManualPolicy_Id_FK = Policy.Id,
                                MovementType = 1,
                                Created_Date = dt,
                                Created_User = CurrentUserId
                            });
                        }

                        //  Crédito / Abono
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("54000200004").Id,
                            Concept = WinConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 2,
                            Created_Date = dt,
                            Created_User = CurrentUserId
                        });

                        break;

                    case -1:
                        //  Pérdida
                        Ammount = Math.Abs(WinLoss.Customers.Loss + WinLoss.Customers.N_Loss);
                        //  Encabezado póliza
                        Policy.Ammount = Ammount;
                        Policy.Cat_CompanyId_FK = CurrentCompanyId;
                        Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.Concept = LossConcept;
                        Policy.Created_Date = dt;
                        Policy.Created_User = CurrentUserId;
                        Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;
                        //  Cargo
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("54010300004").Id,
                            Concept = LossConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 1,
                            Created_Date = dt,
                            Created_User = CurrentUserId
                        });
                        //  Crédito / Abono
                        if (WinLoss.Customers.Loss != 0)
                        {
                            Policy.ManualPolicyItem.Add(new ManualPolicyItem
                            {
                                Ammount = WinLoss.Customers.Loss,
                                Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("11040200000").Id,
                                Concept = LossConcept,
                                ManualPolicy_Id_FK = Policy.Id,
                                MovementType = 2,
                                Created_Date = dt,
                                Created_User = CurrentUserId
                            });
                        }
                        if (WinLoss.Customers.N_Loss != 0)
                        {
                            Policy.ManualPolicyItem.Add(new ManualPolicyItem
                            {
                                Ammount = WinLoss.Customers.N_Loss,
                                Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("11040100000").Id,
                                Concept = LossConcept,
                                ManualPolicy_Id_FK = Policy.Id,
                                MovementType = 2,
                                Created_Date = dt,
                                Created_User = CurrentUserId
                            });
                        }
                        break;

                    default:

                        break;

                }


            }
            catch { Policy = new ManualPolicy(); }

            return Policy;
        }

        private ManualPolicy ProviderPolicy(int WinOrLoss, int ERPProcessId, WinLoss WinLoss, string WinConcept, string LossConcept, DateTime dt, string dtString)
        {
            //  Proveedores

            _IPolicyService._Helpers._CompanyId = CurrentCompanyId;
            string For = "PROVEEDORES: ";
            WinConcept = For + WinConcept;
            LossConcept = For + LossConcept;

            ManualPolicy Policy = new ManualPolicy();

            try
            {
                decimal Ammount = 0;
                switch (WinOrLoss)
                {
                    case 1:
                        //  Ganancia
                        Ammount = Math.Abs(WinLoss.Providers.Win + WinLoss.Providers.N_Win);
                        //  Encabezado póliza
                        Policy.Ammount = Ammount;
                        Policy.Cat_CompanyId_FK = CurrentCompanyId;
                        Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.Concept = WinConcept;
                        Policy.Created_Date = dt;
                        Policy.Created_User = CurrentUserId;
                        Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;
                        //  Cargo
                        if (WinLoss.Providers.Win != 0)
                        {
                            Policy.ManualPolicyItem.Add(new ManualPolicyItem
                            {
                                Ammount = WinLoss.Providers.Win,
                                Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("21090200000").Id,
                                Concept = WinConcept,
                                ManualPolicy_Id_FK = Policy.Id,
                                MovementType = 1,
                                Created_Date = dt,
                                Created_User = CurrentUserId
                            });
                        }
                        if (WinLoss.Providers.N_Win != 0)
                        {
                            Policy.ManualPolicyItem.Add(new ManualPolicyItem
                            {
                                Ammount = WinLoss.Providers.N_Win,
                                Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("21090100000").Id,
                                Concept = WinConcept,
                                ManualPolicy_Id_FK = Policy.Id,
                                MovementType = 1,
                                Created_Date = dt,
                                Created_User = CurrentUserId
                            });
                        }

                        //  Abono / Crédito
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("54000200004").Id,
                            Concept = WinConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 2,
                            Created_Date = dt,
                            Created_User = CurrentUserId
                        });

                        break;

                    case -1:
                        //  Pérdida
                        Ammount = Math.Abs(WinLoss.Providers.Loss + WinLoss.Providers.N_Loss);
                        //  Encabezado póliza
                        Policy.Ammount = Ammount;
                        Policy.Cat_CompanyId_FK = CurrentCompanyId;
                        Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.Concept = LossConcept;
                        Policy.Created_Date = dt;
                        Policy.Created_User = CurrentUserId;
                        Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;
                        //  Cargo
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("54010300004").Id,
                            Concept = LossConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 1,
                            Created_Date = dt,
                            Created_User = CurrentUserId
                        });
                        //  Crédito / Abono
                        if (WinLoss.Providers.Loss != 0)
                        {
                            Policy.ManualPolicyItem.Add(new ManualPolicyItem
                            {
                                Ammount = WinLoss.Providers.Loss,
                                Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("21090200000").Id,
                                Concept = LossConcept,
                                ManualPolicy_Id_FK = Policy.Id,
                                MovementType = 2,
                                Created_Date = dt,
                                Created_User = CurrentUserId
                            });
                        }
                        if (WinLoss.Providers.N_Loss != 0)
                        {
                            Policy.ManualPolicyItem.Add(new ManualPolicyItem
                            {
                                Ammount = WinLoss.Providers.N_Loss,
                                Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("21090100000").Id,
                                Concept = LossConcept,
                                ManualPolicy_Id_FK = Policy.Id,
                                MovementType = 2,
                                Created_Date = dt,
                                Created_User = CurrentUserId
                            });
                        }
                        break;

                    default:

                        break;

                }


            }
            catch { Policy = new ManualPolicy(); }

            return Policy;
        }

        private ManualPolicy BankPolicy(bool WinOrLoss, int ERPProcessId, Banks Bank, string WinConcept, string LossConcept, DateTime dt, string dtString, decimal ExchangeRate)
        {
            //  Bancos

            _IPolicyService._Helpers._CompanyId = CurrentCompanyId;
            string For = "BANCOS: ";
            WinConcept = For + WinConcept;
            LossConcept = For + LossConcept;

            ManualPolicy Policy = new ManualPolicy();

            decimal Ammount = Math.Abs(Bank.value);

            BankTransaction BT = new BankTransaction();
            BT.Date_Bank = dt;
            BT.Created_User = CurrentUserId;
            BT.Created_Date = DateTime.Now;
            BT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

            var _bank = _BankRepository.GetSingle(a => a.Id == Bank.id);
            if (_bank == null)
                return new ManualPolicy();

            try
            {
                switch (WinOrLoss)
                {
                    case true:
                        //  Ganancia
                        //  Encabezado póliza
                        BT.BankReferent = "Ganancia";
                        BT.Concept = WinConcept;
                        BT.Deposit = Ammount / ExchangeRate;
                        BT.ExchangeRate = ExchangeRate;
                        BT.Cat_TypeTransactionId_FK = 3;

                        Policy.Ammount = Ammount;
                        Policy.Cat_CompanyId_FK = CurrentCompanyId;
                        Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.Concept = WinConcept;
                        Policy.Created_Date = dt;
                        Policy.Created_User = CurrentUserId;
                        Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;
                        //  Cargo
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = _bank.Cat_AccountId_FK,
                            Concept = WinConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 1,
                            Created_Date = dt,
                            Created_User = CurrentUserId
                        });
                        //  Crédito / Abono
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("54000200004").Id,
                            Concept = WinConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 2,
                            Created_Date = dt,
                            Created_User = CurrentUserId
                        });

                        break;

                    case false:
                        //  Pérdida
                        //  Encabezado póliza
                        BT.BankReferent = "Perdida";
                        BT.Concept = LossConcept;
                        BT.Withdraw = Ammount / ExchangeRate;
                        BT.ExchangeRate = ExchangeRate;
                        BT.Cat_TypeTransactionId_FK = 2;

                        Policy.Ammount = Ammount;
                        Policy.Cat_CompanyId_FK = CurrentCompanyId;
                        Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.Concept = LossConcept;
                        Policy.Created_Date = dt;
                        Policy.Created_User = CurrentUserId;
                        Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;
                        //  Cargo
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount("54010300004").Id,
                            Concept = LossConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 1,
                            Created_Date = dt,
                            Created_User = CurrentUserId
                        });
                        //  Crédito / Abono
                        Policy.ManualPolicyItem.Add(new ManualPolicyItem
                        {
                            Ammount = Ammount,
                            Cat_AccountId_FK = _bank.Cat_AccountId_FK,
                            Concept = LossConcept,
                            ManualPolicy_Id_FK = Policy.Id,
                            MovementType = 2,
                            Created_Date = dt,
                            Created_User = CurrentUserId
                        });
                        break;

                    default:

                        break;

                }
                _bank.BankTransaction.Add(BT);
                _unitOfWork.Commit();
            }
            catch { Policy = new ManualPolicy(); }

            return Policy;
        }

        private bool CreatePolicies(int n, int ERPProcessId)
        {
            /*
             *  Creación de asientos contables definitivos
             *  Se buscan los n registros más recientes creados en la tabla de pólizas manuales
             *  
             *  Parámetros enviados al servicio de creación de pólizas:
             *  
             *      Id del proceso del ERP que genera el asiento contable
             *      Id del registro original en la tabla de pólizas manuales
             *      
             *  Por cada registro enviado se evalúa el valor obtenido
             *  
             *      Si el valor obtenido es > 0 significa que el asiento contable se generó con éxito 
             *      y se incrementa el valor de la variable policies
             *      
             *      Al final se compara el valor de la variable policies contra la variable n
             *      para determinar si todos los registros generaron un asiento contable.
             *      
             *  Valor de regreso
             *      true | false
             */

            int policies = 0;
            bool hasError = false;

            try
            {
                foreach (var item in _ManualPolicyRepository.GetAll().OrderByDescending(a => a.Id).Select(a => a.Id).Take(n).ToList())
                    if (_IPolicyService.CreatePolicy(ERPProcessId, item, CurrentCompanyId) != 0)
                        policies++;
            }
            catch (Exception ex)
            {
                hasError = true;
                Utilities.Log(ERPProcessId, ex, 0);
            }

            if (policies < n)
                hasError = true;

            return hasError;
        }
        #endregion

        #region Period
        public ActionResult Period()
        {
            PeriodVM vm = new PeriodVM();
            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
                DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                vm.PeriodActual = StartDate.ToShortDateString();
                vm.PeriodClosed = Period.Value;
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Period(PeriodVM vm)
        {
            try
            {

                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration);
                Period.CompanySystemAlteration.PeriodMonth = vm.PeriodClosed;
                _CompanyRepository.Edit(Period);
                _unitOfWork.Commit();

                DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                vm.PeriodActual = StartDate.ToShortDateString();
                vm.PeriodClosed = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth.Value;
                ModelState.AddModelError("", Resource.ChangesSuccessfullySaved);
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View(vm);
        }
        #endregion

        #region Ajax
        public ActionResult SummaryClosedContracts(int Id, bool Special = false)
        {
            try
            {
                var data = _PurchaseOrderRepository.GetSingle(a => a.Id == Id && a.PO_External && a.PurchaseOrderExternal.SummaryClosedContracts.Count() == 0);


                if (data == null)
                    return Json(0);


                var ConfigLedgerVM = GetConfigLedger();

         
                    var UOMConversion = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);
                var Legder = new Legder(data, UOMConversion, null, CurrentPortalPURL, ConfigLedgerVM);

                //Facturas(documentos cfdi)
                List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };

                List<ValidationClose_Ledger> error = new List<ValidationClose_Ledger>();


                foreach (var PoItem in Legder.LegderItems)
                {
                    var Cfdis = PoItem.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP));

                    var CfdisP = PoItem.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9);

                    decimal RemainingInventory = PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse);
                    decimal PendingReceivable = Cfdis.Sum(a => a.Charged);

                    decimal Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (PoItem.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN) + PoItem.FinancingCost + PoItem.Total_MarineInsurance + PoItem.ValuePOExchangeCoverage);
                    //Profit = Cfdis.Sum(a => a.SubTotal_MXN) == 0 ? 0 : Profit;
                    decimal ProfitPertsentage = (Profit / (Cfdis.Sum(a => a.TotalMNX) == 0 ? 1 : Cfdis.Sum(a => a.TotalMNX)));
                    decimal ProfitKG = (Profit / (PoItem.AmountWarehouse == 0 ? 1 : PoItem.AmountWarehouse));

                    decimal QuantitySold = PoItem.AmountWarehouse - (PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse));

                    if (Special && RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 && !Legder.ThisContractIsClosed)
                    {

                    }
                    else
                    {
                        if (RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 &&
                                                PoItem.FechaPagoProveedor != null && (PoItem.FechaUltimaVenta.AddMonths(1) < DateTime.Now) && !Legder.ThisContractIsClosed)
                        {
                            //se realizara la OP

                        }
                        else
                        {
                            error.Add(
                                        new ValidationClose_Ledger()
                                        {
                                            Article = PoItem.Article,
                                            Contract = Legder.PrefixFolio,
                                            QuantityWarehouseKG = RemainingInventory,
                                            Quanityt_PendingReceivable = PendingReceivable,

                                        });

                        }
                    }
                }

                if (error.Count > 0)
                    return Json(error);

                return Json(new { status = 1, msj = (data.PurchaseOrderExternal.Sys_StatusId_FK == 104 ? data.PurchaseOrderExternal.CommentsReject_ClosePO : "") });

            }
            catch
            {
            }
            return Json(1);
        }

        public ActionResult Save_SummaryClosedContracts(int Id, bool Close, string Coments, bool Special = false)
        {
            try
            {
                if (!Close && string.IsNullOrEmpty(Coments))
                    return Json(0);

                var data = _PurchaseOrderRepository.GetSingle(a => a.Id == Id && a.PO_External && a.PurchaseOrderExternal.SummaryClosedContracts.Count() == 0);


                if (data == null)
                    return Json(0);

                data.PurchaseOrderExternal.CommentsReject_ClosePO = Coments;

                if (!Close)
                {
                    data.PurchaseOrderExternal.Sys_StatusId_FK = 104;
                    data.PurchaseOrderExternal.DateReject_ClosePO = DateTime.Now;
                    data.PurchaseOrderExternal.UserReject_ClosePO = CurrentUserId;
                    _PurchaseOrderExternalRepository.Edit(data.PurchaseOrderExternal);
                    _unitOfWork.Commit();
                    return Json(1);
                }
                else
                {
                    data.PurchaseOrderExternal.DateReject_ClosePO = DateTime.Now;
                    data.PurchaseOrderExternal.UserReject_ClosePO = CurrentUserId;
                    _PurchaseOrderExternalRepository.Edit(data.PurchaseOrderExternal);
                }




                //var UM = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);

                //Legder Legder = new Legder(data, UM, null, CurrentPortalPURL);

                var ConfigLedgerVM = GetConfigLedger();


                var UOMConversion = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, data.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);
                var Legder = new Legder(data, UOMConversion, null, CurrentPortalPURL, ConfigLedgerVM);


                //Facturas(documentos cfdi)
                List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };

                List<object> error = new List<object>();


                foreach (var PoItem in Legder.LegderItems)
                {
                    var Cfdis = PoItem.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP));

                    var CfdisP = PoItem.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9);

                    var cfdiAdvance = PoItem.Items.Where(a => a.TypeOperationOP == 13).Sum(a => a.TotalMNX);

                    decimal RemainingInventory = PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse);
                    decimal PendingReceivable = Cfdis.Sum(a => a.Charged);

                    decimal Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (PoItem.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN) + PoItem.FinancingCost + PoItem.Total_MarineInsurance + PoItem.ValuePOExchangeCoverage);
                    //Profit = Cfdis.Sum(a => a.SubTotal_MXN) == 0 ? 0 : Profit;
                    decimal ProfitPertsentage = (Profit / (Cfdis.Sum(a => a.TotalMNX) == 0 ? 1 : Cfdis.Sum(a => a.TotalMNX)));
                    decimal ProfitKG = (Profit / (PoItem.AmountWarehouse == 0 ? 1 : PoItem.AmountWarehouse));

                    decimal QuantitySold = PoItem.AmountWarehouse - (PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse));


                    if (Special && RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 && !Legder.ThisContractIsClosed)
                    {

                    }
                    else
                    {
                        if (RemainingInventory <= 0 && PendingReceivable <= 0 && cfdiAdvance == 0 && QuantitySold > 0 && PoItem.FechaPagoProveedor != null && (PoItem.FechaUltimaVenta.AddMonths(1) < DateTime.Now) && !Legder.ThisContractIsClosed)
                        {
                            //se realizara la OP

                        }
                        else
                        {
                            error.Add(
                                        new
                                        {
                                            CfdiAdvance = cfdiAdvance,
                                            Article = PoItem.Article,
                                            Contract = Legder.PrefixFolio,
                                            QuantityWarehouseKG = RemainingInventory,
                                            Quanityt_PendingReceivable = PendingReceivable
                                        });
                        }
                    }

                }

                if (error.Count > 0)
                    return Json(error);


                foreach (var PoItem in Legder.LegderItems)
                {
                    var Cfdis = PoItem.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP));
                    var CfdisP = PoItem.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12 || a.TypeOperationOP == 9);
                    var cfdiAdvance = PoItem.Items.Where(a => a.TypeOperationOP == 13).Sum(a => a.TotalMNX);

                    decimal RemainingInventory = PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse);
                    //decimal PendingReceivable = Cfdis.Sum(a => a.Charged);

                    //decimal Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (PoItem.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN) + PoItem.FinancingCost + PoItem.Total_MarineInsurance + PoItem.ValuePOExchangeCoverage);
                    //Profit = Cfdis.Sum(a => a.SubTotal_MXN) == 0 ? 0 : Profit;
                    //decimal ProfitPertsentage = (Profit / (Cfdis.Sum(a => a.TotalMNX) == 0 ? 1 : Cfdis.Sum(a => a.TotalMNX)));
                    //decimal ProfitKG = (Profit / (PoItem.AmountWarehouse == 0 ? 1 : PoItem.AmountWarehouse));

                    //decimal QuantitySold = PoItem.AmountWarehouse - (PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse));


                    SummaryClosedContracts summaryClosedContracts = new SummaryClosedContracts
                    {
                        Cat_CompanyId_FK = CurrentCompanyId,
                        //compras
                        PurchaseOrderExternalId_FK = Legder.PO_ExternalId.Value,
                        ArticleId_FK = PoItem.ArticleId,
                        PO_CurrencyId_FK = Legder.CurrencyId,
                        PO_ExchangeRate = Legder.ExchangeRate,
                        PO_UnitMeasurementId_FK = PoItem.UnitMeasurement_Id.Value,//Unidad de medida, conversion
                        PO_Quantity = PoItem.AmountWarehouse,//PoItem.Amount;
                        PO_Total = PoItem.Total,
                        PO_SubtotalMXN = PoItem.SubtotalMXN,
                        PO_TaxMXN = PoItem.TotalIVA_MXN,
                        PO_TotalMXN = PoItem.TotalMXN,

                        //Ventas
                        LastSaleDate = PoItem.FechaUltimaVenta,
                        DateLastPaidSale = PoItem.DateLastPaidSale,
                        ProfitEstimated = PoItem.EstimatedProfit,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId

                    };


                    if (PoItem.FechaUltimaVenta.ToShortDateString() == "01/01/0001")
                        summaryClosedContracts.LastSaleDate = DateTime.Now;




                    if (summaryClosedContracts.DateLastPaidSale.ToShortDateString() == "01/01/0001")
                        summaryClosedContracts.DateLastPaidSale = DateTime.Now;


                    summaryClosedContracts.SaleCurrency_USD = PoItem.TotalInvoice_USD;//**/
                    summaryClosedContracts.TotalSales_USD_Weighted = PoItem.TotalInvoice_USD_Weighted;//**/Ponderado

                    summaryClosedContracts.SaleCurrency_EUR = PoItem.TotalInvoice_EUR;//**/
                    summaryClosedContracts.TotalSales_EUR_Weighted = PoItem.TotalInvoice_EUR_Weighted; //**/
                    summaryClosedContracts.SaleCurrency_MXN = Cfdis.Sum(a => a.TotalMNX);//**/
                    summaryClosedContracts.TotalSales_MXN = Cfdis.Sum(a => a.TotalMNX) - PoItem.Total_NC_MXN;//**/
                    summaryClosedContracts.NumberOfSales = PoItem.TotalSalesMade;
                    summaryClosedContracts.TotalSalesPaidFull = PoItem.TotalSalesPaidFull;
                    summaryClosedContracts.NumberPaidSales = PoItem.NumberPaidSales;
                    summaryClosedContracts.AverageCollectionDays = PoItem.AveragePayDays; //**/

                    summaryClosedContracts.CostKG = PoItem.UnitCostMNXKG;
                    summaryClosedContracts.CostTotalKG = (PoItem.UnitCostMNXKG * PoItem.AmountWarehouse);
                    summaryClosedContracts.WeightedSalPriceKGMXN = Cfdis.Sum(a => a.SubTotal_MXN) / (Cfdis.Sum(a => (a.Amount)) == 0 ? 1 : Cfdis.Sum(a => (a.Amount))) * -1;


                    summaryClosedContracts.Utility_percentage = PoItem.ProfitPertsentage;// ProfitPertsentage;
                    summaryClosedContracts.Utility_Money = PoItem.Profit;// Profit;
                    summaryClosedContracts.UtilityKG = PoItem.ProfitKG;//ProfitKG;


                    summaryClosedContracts.SaleQuantity = PoItem.QuantitySold; //QuantitySold;
                    summaryClosedContracts.Invoiced = Cfdis.Sum(a => a.TotalMNX);
                    summaryClosedContracts.Adjustment = PoItem.Total_AdjustmentInventory;//**/
                    summaryClosedContracts.RemainingInventory = RemainingInventory;

                    //entradas 
                    summaryClosedContracts.Income_SubtotalMXN = Cfdis.Sum(a => a.SubTotal_MXN);
                    summaryClosedContracts.Income_TaxMXN = Cfdis.Sum(a => a.TotalIVA_MXN);
                    summaryClosedContracts.Income_TotalMXN = Cfdis.Sum(a => a.TotalMNX);

                    

                    //Otros Gastos
                    summaryClosedContracts.OE_SubtotalMXN = CfdisP.Sum(a => a.SubTotal_MXN);
                    summaryClosedContracts.OE_TaxMXN = CfdisP.Sum(a => a.TotalIVA_MXN);
                    summaryClosedContracts.OE_TotalMXN = CfdisP.Sum(a => a.TotalMNX);

                    //Seguro maritomo
                    summaryClosedContracts.MI_SubtotalMXN = PoItem.SubTotal_MarineInsurance;
                    summaryClosedContracts.MI_TaxMXN = (PoItem.SubTotal_MarineInsurance - PoItem.Total_MarineInsurance);
                    summaryClosedContracts.MI_TotalMXN = PoItem.Total_MarineInsurance;
                    //Costo de financiamiento
                    summaryClosedContracts.FinanceIn = PoItem.FinanceCostIn;
                    summaryClosedContracts.FinanceOut = PoItem.FinanceCostOut;
                    summaryClosedContracts.FC_SubtotalMXN = PoItem.FinancingCost;
                    summaryClosedContracts.FC_TaxMXN = 0;
                    summaryClosedContracts.FC_TotalMXN = PoItem.FinancingCost;


                    summaryClosedContracts.LossGain_Money = PoItem.ValuePOExchangeCoverage;

                    summaryClosedContracts.Created_Date = DateTime.Now;
                    summaryClosedContracts.Created_User = CurrentUserId;

                    ///seguro de credito
                    summaryClosedContracts.CreditInsurance_SubtotalMXN = PoItem.SubTotal_CreditInsure;
                    summaryClosedContracts.CreditInsurance_TaxMXN = PoItem.Total_CreditInsure - PoItem.SubTotal_CreditInsure;
                    summaryClosedContracts.CreditInsurance_TotalMXN = PoItem.Total_CreditInsure;


                    //costo de distribucion
                    summaryClosedContracts.ValorKG_Mxn = ConfigLedgerVM.DistributionCost;
                    summaryClosedContracts.DistributionCost_SubtotalMXN = PoItem.SubtotalDistributionCost;
                    summaryClosedContracts.DistributionCost_TaxMXN = 0;
                    summaryClosedContracts.DistributionCost_TotalMXN = PoItem.DistributionCost;

                    _SummaryClosedContractsRepository.Add(summaryClosedContracts);


                }

                data.PurchaseOrderExternal.Sys_StatusId_FK = 105;
                data.PurchaseOrderExternal.Modified_Date = DateTime.Now;
                data.Modified_User = CurrentUserId;
                _PurchaseOrderExternalRepository.Edit(data.PurchaseOrderExternal);
                _unitOfWork.Commit();
            }
            catch (Exception e)
            {


                return Json(0);
            }
            return Json(1);
        }

        public ActionResult AuthorizeLedger(int Id, bool Authorize, bool Special = false)
        {
            try
            {
                var dataPO = _PurchaseOrderRepository.GetSingle(a => a.Id == Id && a.PO_External && a.PurchaseOrderExternal.SummaryClosedContracts.Count() == 0);

                if (dataPO == null)
                    return Json(0);


                var UM = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(dataPO.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, dataPO.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);

                Legder Legder = new Legder(dataPO, UM, null, CurrentPortalPURL, GetConfigLedger());


                //Facturas(documentos cfdi)
                List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };

                List<ValidationClose_Ledger> error = new List<ValidationClose_Ledger>();


                foreach (var PoItem in Legder.LegderItems)
                {
                    var Cfdis = PoItem.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP));

                    var CfdisP = PoItem.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12);

                    decimal RemainingInventory = PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse);
                    decimal PendingReceivable = Cfdis.Sum(a => a.Charged);

                    decimal Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (PoItem.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN) + PoItem.FinancingCost + PoItem.Total_MarineInsurance + PoItem.ValuePOExchangeCoverage);
                    Profit = Cfdis.Sum(a => a.SubTotal_MXN) == 0 ? 0 : Profit;
                    decimal ProfitPertsentage = (Profit / (Cfdis.Sum(a => a.TotalMNX) == 0 ? 1 : Cfdis.Sum(a => a.TotalMNX)));
                    decimal ProfitKG = (Profit / (PoItem.AmountWarehouse == 0 ? 1 : PoItem.AmountWarehouse));

                    decimal QuantitySold = PoItem.AmountWarehouse - (PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse));

                    if (Special && RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 && !Legder.ThisContractIsClosed)
                    {

                    }
                    else
                    {
                        if (RemainingInventory <= 0 && PendingReceivable <= 0 && QuantitySold > 0 && PoItem.FechaPagoProveedor != null && (PoItem.FechaUltimaVenta.AddMonths(1) < DateTime.Now) && !Legder.ThisContractIsClosed)
                        {
                            //se realizara la OP

                        }
                        else
                        {
                            error.Add(
                                        new ValidationClose_Ledger()
                                        {
                                            Article = PoItem.Article,
                                            Contract = Legder.PrefixFolio,
                                            QuantityWarehouseKG = RemainingInventory,
                                            Quanityt_PendingReceivable = PendingReceivable
                                        });
                        }
                    }

                }

                if (error.Count > 0)
                    return Json(error);

                dataPO.PurchaseOrderExternal.Sys_StatusId_FK = 103;
                dataPO.PurchaseOrderExternal.IsAuthorizedToClose = Authorize;
                dataPO.PurchaseOrderExternal.Date_AuthorizedToClose = DateTime.Now;
                dataPO.PurchaseOrderExternal.UserId_AuthorizedToClose = CurrentUserId;

                _PurchaseOrderExternalRepository.Edit(dataPO.PurchaseOrderExternal);
                _unitOfWork.Commit();
                return Json(1);

            }
            catch
            {

                return Json(0);
            }

        }

        public ActionResult Save_SummaryClosedContractsSpecial(int Id)
        {
            try
            {
                var dataPO = _PurchaseOrderRepository.GetSingle(a => a.Id == Id && a.PO_External && a.PurchaseOrderExternal.SummaryClosedContracts.Count() == 0);


                if (dataPO == null)
                    return Json(0);

                dataPO.PurchaseOrderExternal.IsAuthorizedToClose = true;
                dataPO.PurchaseOrderExternal.Date_AuthorizedToClose = DateTime.Now;
                dataPO.PurchaseOrderExternal.UserId_AuthorizedToClose = CurrentUserId;

                _PurchaseOrderExternalRepository.Edit(dataPO.PurchaseOrderExternal);

                var UM = _UnitOfMeasureConversionRepository.GetEquivalentUMConversions(dataPO.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Convert_UnitOfMeasureId_FK, dataPO.PurchaseOrderItem.FirstOrDefault().UnitOfMeasureConversion.UM_Base_UnitOfMeasureId_FK);

                Legder Legder = new Legder(dataPO, UM, null, CurrentPortalPURL, GetConfigLedger());


                //Facturas(documentos cfdi)
                List<int> CFDI_key = new List<int>() { 2, 3, 4, 6, 7, 8 };

                foreach (var PoItem in Legder.LegderItems)
                {
                    var Cfdis = PoItem.Items.Where(a => CFDI_key.Contains(a.TypeOperationOP));
                    var CfdisP = PoItem.Items.Where(a => a.TypeOperationOP == 11 || a.TypeOperationOP == 12);

                    decimal RemainingInventory = PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse);
                    decimal PendingReceivable = Cfdis.Sum(a => a.Charged);

                    decimal Profit = Cfdis.Sum(a => a.SubTotal_MXN) + (PoItem.SubtotalMXN + CfdisP.Sum(a => a.SubTotal_MXN) + PoItem.FinancingCost + PoItem.Total_MarineInsurance + PoItem.ValuePOExchangeCoverage);
                    Profit = Cfdis.Sum(a => a.SubTotal_MXN) == 0 ? 0 : Profit;
                    decimal ProfitPertsentage = (Profit / (Cfdis.Sum(a => a.TotalMNX) == 0 ? 1 : Cfdis.Sum(a => a.TotalMNX)));
                    decimal ProfitKG = (Profit / (PoItem.AmountWarehouse == 0 ? 1 : PoItem.AmountWarehouse));

                    decimal QuantitySold = PoItem.AmountWarehouse - (PoItem.AmountWarehouse + PoItem.Items.Sum(a => a.Amount_Warehouse));


                    SummaryClosedContracts summaryClosedContracts = new SummaryClosedContracts
                    {
                        Cat_CompanyId_FK = CurrentCompanyId,
                        //compras
                        PurchaseOrderExternalId_FK = Legder.PO_ExternalId.Value,
                        ArticleId_FK = PoItem.ArticleId,
                        PO_CurrencyId_FK = Legder.CurrencyId,
                        PO_ExchangeRate = Legder.ExchangeRate,
                        PO_UnitMeasurementId_FK = PoItem.UnitMeasurement_Id.Value,//Unidad de medida, conversion
                        PO_Quantity = PoItem.AmountWarehouse,//PoItem.Amount;
                        PO_Total = PoItem.Total,
                        PO_SubtotalMXN = PoItem.SubtotalMXN,
                        PO_TaxMXN = PoItem.TotalIVA_MXN,
                        PO_TotalMXN = PoItem.TotalMXN,

                        //Ventas
                        LastSaleDate = DateTime.Now
                    };

                    summaryClosedContracts.DateLastPaidSale = DateTime.Now;
                    summaryClosedContracts.SaleCurrency_USD = 0;
                    summaryClosedContracts.TotalSales_USD_Weighted = 0;

                    summaryClosedContracts.SaleCurrency_EUR = 0;
                    summaryClosedContracts.TotalSales_EUR_Weighted = 0;
                    summaryClosedContracts.SaleCurrency_MXN = 0;
                    summaryClosedContracts.TotalSales_MXN = 0;
                    summaryClosedContracts.NumberOfSales = 0;
                    summaryClosedContracts.TotalSalesPaidFull = 0;
                    summaryClosedContracts.NumberPaidSales = 0;
                    summaryClosedContracts.AverageCollectionDays = 0;

                    summaryClosedContracts.CostKG = 0;
                    summaryClosedContracts.CostTotalKG = 0;
                    summaryClosedContracts.WeightedSalPriceKGMXN = 0;


                    summaryClosedContracts.Utility_percentage = 0;
                    summaryClosedContracts.Utility_Money = 0;
                    summaryClosedContracts.UtilityKG = 0;


                    summaryClosedContracts.SaleQuantity = 0;
                    summaryClosedContracts.Invoiced = 0;
                    summaryClosedContracts.Adjustment = 0;
                    summaryClosedContracts.RemainingInventory = 0;

                    //entradas 
                    summaryClosedContracts.Income_SubtotalMXN = 0;
                    summaryClosedContracts.Income_TaxMXN = 0;
                    summaryClosedContracts.Income_TotalMXN = 0;



                    //Otros Gastos
                    summaryClosedContracts.OE_SubtotalMXN = 0;
                    summaryClosedContracts.OE_TaxMXN = 0;
                    summaryClosedContracts.OE_TotalMXN = 0;

                    //Gastos especificos
                    summaryClosedContracts.MI_SubtotalMXN = 0;
                    summaryClosedContracts.MI_TaxMXN = 0;
                    summaryClosedContracts.MI_TotalMXN = 0;

                    summaryClosedContracts.FC_SubtotalMXN = 0;
                    summaryClosedContracts.FC_TaxMXN = 0;
                    summaryClosedContracts.FC_TotalMXN = 0;


                    summaryClosedContracts.LossGain_Money = 0;

                    summaryClosedContracts.Created_Date = DateTime.Now;
                    summaryClosedContracts.Created_User = CurrentUserId;

                    ///seguro de credito
                    summaryClosedContracts.CreditInsurance_SubtotalMXN = 0;
                    summaryClosedContracts.CreditInsurance_TaxMXN = 0;
                    summaryClosedContracts.CreditInsurance_TotalMXN = 0;

                    _SummaryClosedContractsRepository.Add(summaryClosedContracts);

                    _unitOfWork.Commit();
                }
                return Json(1);
            }
            catch (Exception)
            {

                return Json(0);
            }
        }

        [HttpPost]
        public ActionResult GetPOData(string search)
        {
            List<SelectListItem> result = new List<SelectListItem>();
            try
            {
                var Data = _PurchaseOrderRepository.GetAll().Where(w => (w.Folio + "").Contains(search)
                    && w.Sys_PurchaseStatusId_FK == 24
                    //&& (w.Received != true || w.Logistic.Count != 0)
                    ).ToList()
                    .Select(s => new SelectListItem
                    {
                        Text = string.Format("{0}{1}", s.Company.CompanyStartFolio.PrefixPurchaseOrder, s.Folio)
                            ,
                        Value = s.Id.ToString()
                    }).Take(30).ToList();

                result = Data;
            }
            catch (Exception e)
            {

            }
            return Json(result);
        }
        #endregion

        #region Private

        public IEnumerable<SelectListItem> GetArticlesByGroupTypePurchase(List<int> TypeProducts)
        {

            ICollection<SelectListItem> Result = new List<SelectListItem>();



            var Article = _ArticleRepository
                .FindBy(a =>
                     // a.SubGroup.Cat_GroupId_FK == _Group.Id
                     a.Cat_CompanyId_FK == CurrentCompanyId
                    && a.ArticleTypeProduct.Any(b => TypeProducts.Contains(b.Sys_TypeProductId_FK))
                    && a.Active
                );



            foreach (var item in Article)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                    ,
                    Value = item.Id.ToString()

                };
            }



        }

        public IEnumerable<SelectListItem> GetPO(List<PurchaseOrder> po)
        {

            if (po != null)
            {
                foreach (var item in po)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixPurchaseOrder, item.Folio)
                 ,
                        Value = item.Id.ToString()

                    };
                }
            }
        }


        private IEnumerable<SelectListItem> GetContractStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Operation, Value = 100.ToString() };
                yield return new SelectListItem { Text = Resource.Sold, Value = 101.ToString() };
                yield return new SelectListItem { Text = Resource.ReadyToClose, Value = 102.ToString() };
                yield return new SelectListItem { Text = Resource.Authorized, Value = 103.ToString() };
                yield return new SelectListItem { Text = "Autorizacion Denegada", Value = 104.ToString() };
                yield return new SelectListItem { Text = Resource.Closed, Value = 105.ToString() };

            }
        }


        public class ValidationClose_Ledger
        {
            public string Contract { get; set; }
            public string Article { get; set; }
            public decimal QuantityWarehouseKG { get; set; }
            public decimal Quanityt_PendingReceivable { get; set; }
        }

        
        public ConfigurationLedgerLMXVM GetConfigLedger()
        {
            ConfigurationLedgerLMX ConfigLedger = _ConfigurationLedgerLMXRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId);
            ConfigurationLedgerLMXVM ConfigLedgerVM = new ConfigurationLedgerLMXVM();

            if (ConfigLedger != null)
                ConfigLedgerVM = new ConfigurationLedgerLMXVM(ConfigLedger);

            return ConfigLedgerVM;
        }

        [OutputCache(Duration = 360, VaryByParam = "*", Location = OutputCacheLocation.Server)]
        private IEnumerable<GenericCatalogVM> GetExpenseGroups()
        {

            return _OperatingExpenseGroupConfiguration.FindBy(a => a.Active && a.Cat_CompanyId_FK == CurrentCompanyId)
                                                                      .OrderBy(a=>a.Code)
                                                                      .AsNoTracking()
                                                                      .ToList()
                                                                      .Select(a => new GenericCatalogVM(a));
         
        }
        #endregion
    }
}