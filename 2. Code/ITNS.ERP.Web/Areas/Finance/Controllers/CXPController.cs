
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Data.Extensions.Finance;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Web.ConsultaCFDI;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Finance.Cost;
using ITNS.ERP.Web.ViewModels.Sync;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web.Mvc;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Utilities = ITNS.ERP.Web.Helpers.Utilities;
using System.Globalization;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Model.System.enums.Vale;

namespace ITNS.ERP.Web.Areas.Finance.Controllers
{
    public class CXPController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<PPInvoiceFile> _PPInvoiceFileRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<ManualPolicy> _ManualPolicyRepository;
        private readonly IEntityBaseRepository<PPTransactionInvoice> _PPTransactionInvoiceRepository;
        private readonly IEntityBaseRepository<PPTransactionDevolution> _PPTransactionDevolutionRepository;
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<PPInvoiceHistorical> _PPInvoiceHistoricalRepository;
        private readonly IEntityBaseRepository<CXCCXPHistory> _CXCCXPHistoryRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<InvoicePComment> _InvoicePCommentRepository;
        private readonly IEntityBaseRepository<CFDI_TransactionInvoice> _CFDI_TransactionInvoiceRepository;
        private readonly IEntityBaseRepository<Bank_File> _Bank_FileRepository;
        private readonly IEntityBaseRepository<BoxCutTransaction> _BoxCutTransactionRepository;
        private readonly IEntityBaseRepository<Kpi_CenterCostExp> _Kpi_CenterCostExpRepository;
        private readonly IEntityBaseRepository<Pol_Diario> _Pol_Diario;
        private readonly IEntityBaseRepository<Model.Vales> _ValesRepository;
        private readonly PolicyService _IPolicyService;
        protected readonly IComboBox _ComboBoxExtensions;
        private readonly INotificationServices _NotificationServices;
        #endregion

        #region Constructor
        public CXPController(
             IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceRepository
            , IEntityBaseRepository<CFDI_TransactionInvoice> CFDI_TransactionInvoiceRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Model.Bank> BankRepository
            , IEntityBaseRepository<BoxCutTransaction> BoxCutTransactionRepository
            , IEntityBaseRepository<PPInvoiceFile> PPInvoiceFileRepository
            , IEntityBaseRepository<BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<Account> AccountRepository
            , IEntityBaseRepository<ManualPolicy> ManualPolicyRepository
            , IEntityBaseRepository<SyncPOL> SyncPOLRepository
            , IEntityBaseRepository<PPTransactionInvoice> PPTransactionInvoiceRepository
            , IEntityBaseRepository<PPTransactionDevolution> PPTransactionDevolutionRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<PPInvoiceHistorical> PPInvoiceHistoricalRepository
            , IEntityBaseRepository<CXCCXPHistory> CXCCXPHistoryRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<InvoicePComment> InvoicePCommentRepository
            , IEntityBaseRepository<Bank_File> Bank_FileRepository
            , IEntityBaseRepository<Kpi_CenterCostExp> Kpi_CenterCostExpRepository
            , IEntityBaseRepository<Pol_Diario> Pol_Diario
            , IEntityBaseRepository<Model.Vales> ValesRepository
            , IComboBox ComboBoxExtensions
            , PolicyService IPolicyService
            , IUnitOfWork _iunitOfWork
            , INotificationServices NotificationServices
            ) : base(_iunitOfWork)
        {
            _Pol_Diario = Pol_Diario;
            _Kpi_CenterCostExpRepository = Kpi_CenterCostExpRepository;
            _BoxCutTransactionRepository = BoxCutTransactionRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _CurrencyRepository = CurrencyRepository;
            _CompanyRepository = CompanyRepository;
            _ComboBoxExtensions = ComboBoxExtensions;
            _BankRepository = BankRepository;
            _PPInvoiceFileRepository = PPInvoiceFileRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _IPolicyService = IPolicyService;
            _AccountRepository = AccountRepository;
            _ManualPolicyRepository = ManualPolicyRepository;
            _PPTransactionInvoiceRepository = PPTransactionInvoiceRepository;
            _PPTransactionDevolutionRepository = PPTransactionDevolutionRepository;
            _SyncPOLRepository = SyncPOLRepository;
            _ParameterRepository = ParameterRepository;
            _PPInvoiceHistoricalRepository = PPInvoiceHistoricalRepository;
            _CXCCXPHistoryRepository = CXCCXPHistoryRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _InvoicePCommentRepository = InvoicePCommentRepository;
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;
            _CFDI_TransactionInvoiceRepository = CFDI_TransactionInvoiceRepository;
            _Bank_FileRepository = Bank_FileRepository;
            _NotificationServices = NotificationServices;
            _ValesRepository = ValesRepository;
        }
        #endregion

        #region Actions
        public ActionResult Index()
        {
            try
            {
                ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            }
            catch
            {
            }
            ViewBag.ActionView = "/Finance/CXP/Index";
            ViewBag.User = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            return View(new CXPFilterVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(CXPFilterVM vm)
        {
            ICollection<CXPVM> InvoiceVM = new List<CXPVM>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.User = _ComboBoxExtensions.GetUserByCompany(CurrentCompanyId);
            try
            {
                List<int> InvoiceStatusID = new List<int>();
                InvoiceStatusID.Add(1);
                InvoiceStatusID.Add(2);
                InvoiceStatusID.Add(4);
                InvoiceStatusID.Add(6);
                InvoiceStatusID.Add(11);
                InvoiceStatusID.Add(12);

                foreach (var item in _PPInvoiceRepository.GetInvoiceForCurrency(CurrentCompanyId, vm.cmbCurrencyId, InvoiceStatusID, vm.cmbProviderId).Where(w => w.PP_InvoiceStatusID_FK != 7 && (vm.CreatedById == null || w.Created_User == vm.CreatedById))
                    .Where(w => !w.Provider.ProviderGroup.Select(g => g.Group.Code).Contains("OE")))
                {
                    CXPVM itemCXP = new CXPVM(item, vm.ReceptionDate, "", CurrentPortalPURL);
                    if (itemCXP.CreditNote)
                    {
                        itemCXP.Amount = item.ToPay * -1;
                        itemCXP.ExchangeRate = item.Rate * -1;
                        itemCXP.AmountER = item.ToPay * item.Rate * -1;
                    }
                    vm.CXPVM.Add(itemCXP);
                }

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Catalogo CXP;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");



            }
            catch { }
            ViewBag.ActionView = "/Finance/CXP/Index";
            return View(vm);
        }

        public ActionResult Program()
        {
            try
            {
                ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
                ViewBag.InovicePComment = _ComboBoxExtensions.GetInovicePComment(CurrentCompanyId, true);
                ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice().Where(w => w.Value == "2" || w.Value == "4" || w.Value == "12");
            }
            catch
            {
            }
            ViewBag.ActionView = "/Finance/CXP/Program";
            return View(new CXPFilterVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Program(CXPFilterVM vm)
        {
            ICollection<CXPVM> InvoiceVM = new List<CXPVM>();
            List<PPInvoice> Result = new List<PPInvoice>();
            List<int> InvoiceStatusID = new List<int>();
            InvoiceStatusID.Add(2);
            InvoiceStatusID.Add(4);
            InvoiceStatusID.Add(12);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.InovicePComment = _ComboBoxExtensions.GetInovicePComment(CurrentCompanyId, true);
            ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice().Where(w => w.Value == "2" || w.Value == "4" || w.Value == "12");
            try
            {


                if (vm.ReceptionDate)
                {
                    Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                         (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value) &&
                                         (vm.cmbProviderId == null || a.Cat_ProviderId_FK == vm.cmbProviderId.Value) &&
                                         (vm.StatusInvoiceCP == null || a.PP_InvoiceStatusID_FK == vm.StatusInvoiceCP.Value) &&
                                         (a.Created_Date >= vm.StartDate && a.Created_Date <= DbFunctions.AddDays(vm.EndDate, 1)) &&
                                          a.PP_InvoiceStatusID_FK != 9 &&
                                         InvoiceStatusID.Contains(a.PP_InvoiceStatusID_FK)).OrderByDescending(a => a.Created_Date).ToList();
                }
                else
                {
                    Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                         (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value) &&
                                         (vm.cmbProviderId == null || a.Cat_ProviderId_FK == vm.cmbProviderId.Value) &&
                                         (vm.StatusInvoiceCP == null || a.PP_InvoiceStatusID_FK == vm.StatusInvoiceCP.Value) &&
                                         (a.InvoiceDate >= vm.StartDate && a.InvoiceDate <= DbFunctions.AddDays(vm.EndDate, 1)) &&
                                          a.PP_InvoiceStatusID_FK != 9 &&
                                         InvoiceStatusID.Contains(a.PP_InvoiceStatusID_FK)).OrderByDescending(a => a.Created_Date).ToList();
                }

                foreach (var item in Result)
                    vm.CXPVM.Add(new CXPVM(item, vm.ReceptionDate, "", CurrentPortalPURL));

            }
            catch (Exception e)
            { }
            ViewBag.ActionView = "/Finance/CXP/Program";
            return View(vm);
        }

        public ActionResult Conciliation()
        {
            try
            {
                ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
                ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction_Deposit(true, false);
                ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice().Where(w => w.Value == "4" || w.Value == "5" || w.Value == "6" || w.Value == "11");
            }
            catch
            {
            }
            ViewBag.ActionView = "/Finance/CXP/Conciliation";
            return View(new CXPFilterVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Conciliation(CXPFilterVM vm)
        {
            ICollection<CXPVM> InvoiceVM = new List<CXPVM>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice().Where(w => w.Value == "4" || w.Value == "5" || w.Value == "6" || w.Value == "11");
            ViewBag.TypeTransaction = _ComboBoxExtensions.GetTypeTransaction_Deposit(true, false);
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            try
            {
                if (_CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId).CompanySystemAlteration.CXP_Autorization)
                {
                    List<int> InvoiceStatusID = new List<int>();
                    InvoiceStatusID.Add(5);
                    InvoiceStatusID.Add(6);
                    InvoiceStatusID.Add(11);

                    List<PPInvoice> Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                          (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value) &&
                                          (vm.cmbProviderId == null || a.Cat_ProviderId_FK == vm.cmbProviderId.Value) &&
                                          (a.PrograminDate >= vm.StartDate && a.PrograminDate <= DbFunctions.AddDays(vm.EndDate, 1)) &&
                                           a.PP_InvoiceStatusID_FK != 9 &&
                                          (a.PP_InvoiceStatusID_FK == vm.StatusInvoiceCP.Value || vm.StatusInvoiceCP == null) &&
                                          InvoiceStatusID.Contains(a.PP_InvoiceStatusID_FK)).OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var item in Result)
                        vm.CXPVM.Add(new CXPVM(item, vm.ReceptionDate, PrefixBankTran, CurrentPortalPURL, true));
                }
                else
                {
                    List<int> InvoiceStatusID = new List<int>();
                    InvoiceStatusID.Add(4);
                    InvoiceStatusID.Add(5);
                    InvoiceStatusID.Add(6);

                    List<PPInvoice> Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                          (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value) &&
                                          (vm.cmbProviderId == null || a.Cat_ProviderId_FK == vm.cmbProviderId.Value) &&
                                          (a.PrograminDate >= vm.StartDate && a.PrograminDate <= DbFunctions.AddDays(vm.EndDate, 1)) &&
                                           a.PP_InvoiceStatusID_FK != 9 &&
                                          (a.PP_InvoiceStatusID_FK == vm.StatusInvoiceCP.Value || vm.StatusInvoiceCP == null) &&
                                          InvoiceStatusID.Contains(a.PP_InvoiceStatusID_FK)).OrderByDescending(a => a.Created_Date).ToList();

                    foreach (var item in Result)
                        vm.CXPVM.Add(new CXPVM(item, vm.ReceptionDate, PrefixBankTran, CurrentPortalPURL, true));
                }

            }
            catch { }
            ViewBag.ActionView = "/Finance/CXP/Conciliation";
            return View(vm);
        }

        public ActionResult TransactionDetail()
        {
            ViewBag.ActionMenuUrl = "/Finance/CXP/TransactionDetail";
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            try
            {

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            CXPFilterVM vm = new CXPFilterVM();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TransactionDetail(CXPFilterVM vm)
        {

            ViewBag.ActionMenuUrl = "/Finance/CXP/TransactionDetail";
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);
            try
            {

                List<PPInvoice> Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                      (a.PPTransactionInvoice.Any(s => s.BankTransaction.Date_Bank >= vm.StartDate && s.BankTransaction.Date_Bank <= DbFunctions.AddDays(vm.EndDate, 1))) &&
                                      (a.PP_InvoiceStatusID_FK == 5 || a.PP_InvoiceStatusID_FK == 6) &&
                                      (a.Cat_ProviderId_FK == vm.ProviderID || vm.ProviderID == null) &&
                                      a.Provider.Foreign == false &&
                                      a.PP_InvoiceStatusID_FK != 9 &&
                                      (a.Cat_CurrencyId_FK == vm.cmbCurrencyId || vm.cmbCurrencyId == null))
                                      .Include(s => s.Currency.ExchangeRateHistoric)
                                      .Include(s => s.Provider)
                                      .OrderByDescending(a => a.Created_Date).ToList();
                List<int> PliProcess = new List<int>();
                PliProcess.Add(220);
                PliProcess.Add(221);
                PliProcess.Add(222);
                PliProcess.Add(2223);
                foreach (var item in Result)
                {
                    CXPVM re = new CXPVM(item, vm.ReceptionDate, PrefixBankTran, USD_exchange, CurrentPortalPURL);
                    var pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == item.Id && PliProcess.Contains(s.Sys_PolicyProcessTypeId_FK));

                    if (pol != null)
                        if (pol.SyncPOLDetail.SingleOrDefault(s => s.DETCTACODIGO == "11080100000") != null)
                            re.IVA = pol.SyncPOLDetail.Single(s => s.DETCTACODIGO == "11080100000").DETIMPORTE;

                    vm.CXPVM.Add(re);
                }

                ViewBag.Paying = vm.CXPVM.Where(w => w.BankTransaction.Count > 0).Sum(s => s.AmountER);
                ViewBag.Pending = vm.CXPVM.Where(w => w.BankTransaction.Count == 0).Sum(s => s.AmountER);
            }
            catch (Exception e)
            {
            }

            return View(vm);
        }

        public ActionResult Diot()
        {
            ViewBag.ActionMenuUrl = "/Finance/CXP/Diot";
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            try
            {

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            CXPFilterVM vm = new CXPFilterVM();

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Diot(CXPFilterVM vm)
        {

            ViewBag.ActionMenuUrl = "/Finance/CXP/Diot";
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            Currency USD_exchange = _CurrencyRepository.GetSingle(s => s.Id == 2, s => s.ExchangeRateHistoric);

            try
            {

                List<PPInvoice> Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                      (a.PPTransactionInvoice.Any(s => s.BankTransaction.Date_Bank >= vm.StartDate && s.BankTransaction.Date_Bank <= DbFunctions.AddDays(vm.EndDate, 1))) &&
                                      (a.PP_InvoiceStatusID_FK == 5 || a.PP_InvoiceStatusID_FK == 6) &&
                                      (a.Cat_ProviderId_FK == vm.ProviderID || vm.ProviderID == null) &&
                                      a.Provider.Foreign == false &&
                                       a.PP_InvoiceStatusID_FK != 9 &&
                                      (a.Cat_CurrencyId_FK == vm.cmbCurrencyId || vm.cmbCurrencyId == null))

                                      .Include(s => s.Currency.ExchangeRateHistoric)
                                      .Include(s => s.Provider)
                                      .OrderByDescending(a => a.Created_Date).ToList();

                List<int> PliProcess = new List<int>
                {
                    220,
                    221,
                    222,
                    2223
                };

                foreach (var item in Result)
                {
                    CXPVM re = new CXPVM(item, vm.ReceptionDate, PrefixBankTran, USD_exchange, CurrentPortalPURL);
                    var pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == item.Id && PliProcess.Contains(s.Sys_PolicyProcessTypeId_FK));

                    if (pol != null)
                        if (pol.SyncPOLDetail.SingleOrDefault(s => s.DETCTACODIGO == "11080100000") != null)
                            re.R_IVA = pol.SyncPOLDetail.Single(s => s.DETCTACODIGO == "11080100000").DETIMPORTE;

                    if (item.Pedimento == true)
                    {
                        decimal RTotalPediment = re.R_Subtotal_MX;
                        re.R_IVA_MX *= item.Rate;
                        re.R_Subtotal = 0;
                        re.R_Subtotal_MX = 0;
                        re.R_Total = re.R_IVA_MX;
                        re.R_Total_MX = re.R_Subtotal_MX + re.R_IVA_MX;
                        vm.CXPVM.Add(re);

                        if (item.Receptions != null && item.Receptions.Count > 0)
                        {
                            var Total = item.Receptions.Sum(a => a.ReceptionItem.Sum(b => b.PurchaseOrderItem.UnitCost * b.ToReceive));

                            foreach (var item2 in item.Receptions)
                            {
                                decimal Subtotal = item2.ReceptionItem.Sum(a => a.ToReceive * a.PurchaseOrderItem.UnitCost);

                                CXPVM CXP_Item = new CXPVM()
                                {
                                    ProviderRFC = item2.PurchaseOrder.Provider.Foreign ? "XEXX010101000" : item2.PurchaseOrder.Provider.RFC,
                                    Provider = item2.PurchaseOrder.Provider.Name,
                                    R_IVA = 0,
                                    R_IVA_MX = ((Subtotal / Total) * RTotalPediment) * item.Rate,
                                    R_Subtotal = 0,
                                    R_Total = RTotalPediment * (Subtotal / Total),
                                    R_Subtotal_MX = 0,
                                    R_Total_MX = (RTotalPediment * (Subtotal / Total)) * item.Rate
                                };

                                vm.CXPVM.Add(CXP_Item);
                            }
                        }
                    }
                    else
                    {
                        vm.CXPVM.Add(re);
                    }


                }
                vm.CXPDiotVM.AddRange(vm.CXPVM.Select(s => new { s.ProviderRFC, s.Provider, s.R_IVA_MX, s.R_Total_MX, s.R_Subtotal_MX })
                    .GroupBy(g => new { g.ProviderRFC, g.Provider })
                    .Select(s => new CXPDiotVM
                    {
                        RFC = s.Max(m => m.ProviderRFC)
                                        ,
                        Name = s.Max(m => m.Provider)
                                        ,
                        SubTotal = s.Sum(m => m.R_Subtotal_MX)
                                        ,
                        IVA = s.Sum(m => m.R_IVA_MX)
                                        ,
                        Total = s.Sum(m => m.R_Total_MX)

                    }
                    ));

                ViewBag.Paying = vm.CXPVM.Where(w => w.BankTransaction.Count > 0).Sum(s => s.AmountER);
                ViewBag.Pending = vm.CXPVM.Where(w => w.BankTransaction.Count == 0).Sum(s => s.AmountER);
            }
            catch (Exception e)
            {

            }

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PayInvoice(CXPFilterVM vm)
        {
            ViewBag.ActionMenuUrl = "/Finance/CXP/Conciliation";
            ViewBag.Accounts = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true).ToList();

            ViewBag.Pol_diario = _ComboBoxExtensions.GetPolDiario(CurrentCompanyId, true);
            ViewBag.PoliciesDiario = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PoliciesDiario;

            List<CXPVM> Invoices = new List<CXPVM>();
            List<PPInvoice> Result = new List<PPInvoice>();
            try
            {
                Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);

                if (vm.InvoiceList != null)
                {
                    List<string> Invoice = vm.InvoiceList.Split(',').ToList();
                    if (vm.Warranty)
                    {
                        Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                              && a.WarrantyPaid != 0
                                              && Invoice.Contains(a.Id + "")).OrderByDescending(a => a.Created_Date).ToList();
                    }
                    else
                    {
                        Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                              && (a.PP_InvoiceStatusID_FK == 4 || a.PP_InvoiceStatusID_FK == 6 || a.PP_InvoiceStatusID_FK == 11)
                                              && Invoice.Contains(a.Id + "")).OrderByDescending(a => a.Created_Date).ToList();
                    }

                    if (Result.Any(a => a.Cat_TypeInvoiceId_FK == 30))
                        vm.Warranty = true;


                    vm.cmbCurrencyId = Result.FirstOrDefault().Cat_CurrencyId_FK;
                    vm.NoLimitCXP = Result.FirstOrDefault().Provider.NoLimitCXP;
                    vm.Tax = Result.Any(a => a.Tax == true);
                    vm.PolicyProcess = Com.PolicyClass;

                    foreach (var item in Result)
                        Invoices.Add(new CXPVM(item, CurrentPortalPURL));
                    if (vm.Warranty)
                    {
                        if (Result.Any(a => a.Cat_TypeInvoiceId_FK == 30))
                        {
                            vm.BKT.Deposit = Result.Sum(m => m.ToPay);
                            vm.BKT.ExchangeRate = Result.FirstOrDefault().Currency.ExchangeRate;
                        }
                        else
                        {
                            vm.BKT.Deposit = Result.Sum(m => m.WarrantyPaid);
                            vm.BKT.ExchangeRate = Result.FirstOrDefault().WCurrency.ExchangeRate;
                        }
                    }
                    else
                    {
                        vm.BKT.Deposit = Result.Sum(m => m.ToPay);
                        vm.BKT.ExchangeRate = Result.FirstOrDefault().Currency.ExchangeRate;
                    }


                    if (vm.Tax && Com.PolicyClass != 3)
                    {
                        if (vm.BKT.PolicyVM.PolicyItems == null)
                            vm.BKT.PolicyVM.PolicyItems = new List<PolicyItemVM>();
                        Provider PROV = Result.FirstOrDefault().Provider;
                        decimal IVA = 0;
                        if (vm.Tax)
                        {
                            IVA += Result.Sum(s => s.IVA);
                            if (!PROV.Foreign)
                            {
                                decimal IVA_NT = 0;
                                IVA_NT = (Result.Where(w => w.Tax == false).SelectMany(s => s.PPTaxs).Where(w => w.IVA == true).Sum(s => s.Total));
                                IVA += IVA_NT;
                            }
                        }

                        PolicyItemVM PolicyItemBANK = new PolicyItemVM
                        {
                            Id = vm.BKT.PolicyVM.PolicyItems == null ? 1 : vm.BKT.PolicyVM.PolicyItems.Count() + 1,
                            Account = "",
                            AccountWithDescription = String.Format("{0} | {1}", "", ""),
                            Ammount2 = Result.Sum(s => s.Amount),
                            Concept = vm.BKT.PolicyVM.Concept2,
                            MovementType = 2
                        };
                        PolicyItemVM PolicyItemPROV = new PolicyItemVM
                        {
                            Id = vm.BKT.PolicyVM.PolicyItems == null ? 1 : vm.BKT.PolicyVM.PolicyItems.Count() + 1,
                            Account = _IPolicyService._Helpers.GetAccountString(PROV.Account.Id),
                            AccountWithDescription = String.Format("{0} | {1}", _IPolicyService._Helpers.GetAccountString(PROV.Account.Id), PROV.Account.Description),
                            Ammount1 = Result.Sum(s => s.Amount),
                            Concept = vm.BKT.PolicyVM.Concept2,
                            MovementType = 1
                        };

                        Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == CurrentCompanyId).FirstOrDefault()
                            .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 14).Account;
                        string PAGADO = _IPolicyService._Helpers.GetAccountString(PAGADO_A.Id);

                        PolicyItemVM PolicyItemIVA = new PolicyItemVM
                        {
                            Id = vm.BKT.PolicyVM.PolicyItems == null ? 1 : vm.BKT.PolicyVM.PolicyItems.Count() + 1,
                            Account = PAGADO,
                            AccountWithDescription = String.Format("{0} | {1}", PAGADO, PAGADO_A.Description),
                            Ammount1 = decimal.Round(IVA, 2),
                            Concept = vm.BKT.PolicyVM.Concept2,
                            MovementType = 1
                        };

                        Account ACREDITABLE_A = _CompanyRepository.GetAll().Where(s => s.Id == CurrentCompanyId).FirstOrDefault()
                            .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 17).Account;
                        string ACREDITABLE = _IPolicyService._Helpers.GetAccountString(ACREDITABLE_A.Id);
                        PolicyItemVM PolicyItemIVAAcreditado = new PolicyItemVM
                        {
                            Id = vm.BKT.PolicyVM.PolicyItems == null ? 1 : vm.BKT.PolicyVM.PolicyItems.Count() + 1,
                            Account = ACREDITABLE,
                            AccountWithDescription = String.Format("{0} | {1}", ACREDITABLE, ACREDITABLE_A.Description),
                            Ammount2 = decimal.Round(IVA, 2),
                            Concept = vm.BKT.PolicyVM.Concept2,
                            MovementType = 2
                        };

                        vm.BKT.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItemBANK));
                        vm.BKT.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItemPROV));
                        vm.BKT.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItemIVA));
                        vm.BKT.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItemIVAAcreditado));
                    }
                }
                else
                {
                    return RedirectToAction("Conciliation");
                }
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            vm.CXPVM = Invoices;
            vm.BKT.DateBank = DateTime.Now; 
            
            ViewBag.Bank = _BankRepository.FindBy(f => !f.Is_PettyCash && f.Active == true && f.Cat_CompanyId_FK == CurrentCompanyId).Select(s => new SelectListItem { Text = s.Name + " | $" + s.Balance, Value = s.Id + "" }).ToList();

            ModelState.Clear();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePolicy(CXPFilterVM vm, int? deleteItem)
        {
            ViewBag.ActionMenuUrl = "/Finance/CXP/Conciliation";
            ViewBag.Pol_diario = _ComboBoxExtensions.GetPolDiario(CurrentCompanyId, true);
            ViewBag.PoliciesDiario = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PoliciesDiario;
            ModelState.Clear();
            try
            {
                Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                if (deleteItem != null)
                {
                    vm.BKT.PolicyVM.PolicyItems.RemoveAt(deleteItem.Value);
                }
                else
                {

                    var items = vm.BKT.PolicyVM.PolicyItems;
                    vm.BKT.PolicyVM.PolicyItems = null;
                    vm.BKT.PolicyVM.PolicyItems = items;

                    int c0 = Convert.ToInt32(vm.BKT.PolicyVM.Account);
                    Account Account = _AccountRepository.GetSingle(m => m.Id == c0);
                    string CuentaContable = string.Format("{0}{1}{2}{3}"
                    , Account.Position1
                    , Account.Position2
                    , Account.Position3
                    , Account.Position4
                    );

                    decimal ImporteCargo = Convert.ToDecimal(vm.BKT.PolicyVM.Ammount);
                    decimal ImporteAbono = Convert.ToDecimal(vm.BKT.PolicyVM.Ammount2);
                    int TipoMovimiento = ImporteCargo > ImporteAbono ? 1 : 2;


                    PolicyItemVM PolicyItem = new PolicyItemVM
                    {
                        Id = vm.BKT.PolicyVM.PolicyItems == null ? 1 : vm.BKT.PolicyVM.PolicyItems.Count() + 1,
                        Account = CuentaContable,
                        AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description),
                        Ammount = TipoMovimiento == 1 ? ImporteCargo : ImporteAbono,
                        Ammount1 = ImporteCargo,
                        Ammount2 = ImporteAbono,
                        Concept = vm.BKT.PolicyVM.Concept2,
                        MovementType = TipoMovimiento
                    };

                    if (vm.BKT.PolicyVM.PolicyItems == null)
                        vm.BKT.PolicyVM.PolicyItems = new List<PolicyItemVM>();

                    vm.BKT.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItem));
                }

                //if (vm.InvoiceList != null)
                //{
                //    List<string> Invoice = vm.InvoiceList.Split(',').ToList();

                //    List<PPInvoice> Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                //                            && (a.PP_InvoiceStatusID_FK == 4 || a.PP_InvoiceStatusID_FK == 6)
                //                            && Invoice.Contains(a.Id + "")).OrderByDescending(a => a.Created_Date).ToList();

                //    vm.Tax = Result.Any(a => a.Tax == true);
                //    vm.PolicyProcess = Com.PolicyClass;

                //    foreach (var item in Result)
                //        vm.CXPVM.Add(new CXPVM(item, CurrentPortalPURL)); 
                //}
            }
            catch { }

            vm.BKT.PolicyVM.Ammount = 0;
            vm.BKT.PolicyVM.Ammount2 = 0;
            vm.BKT.PolicyVM.Concept2 = "";
            vm.BKT.PolicyVM.Account = "";


            ViewBag.ActionMenuUrl = "/Finance/CXP/Conciliation";
            ViewBag.Accounts = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true).ToList();
            int CurrencyId = vm.CXPVM.FirstOrDefault().CurrencyId.Value;
            ViewBag.Bank = _BankRepository.FindBy(f =>   !f.Is_PettyCash && f.Active == true && f.Cat_CompanyId_FK == CurrentCompanyId).Select(s => new SelectListItem { Text = s.Name + " | $" + s.Balance, Value = s.Id + "" }).ToList();

            return View("PayInvoice", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConcilationInvoice(CXPFilterVM vm)
        {
            ViewBag.ActionMenuUrl = "/Finance/CXP/Conciliation";
            try
            {
                Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
                ViewBag.Pol_diario = _ComboBoxExtensions.GetPolDiario(CurrentCompanyId, true);
                ViewBag.PoliciesDiario = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PoliciesDiario;
                using (TransactionScope scope = new TransactionScope())
                {
                    Model.Bank BK = _BankRepository.GetSingle(s => s.Id == vm.BKT.BankId, s => s.Account);
                    List<PPInvoice> Result = new List<PPInvoice>();
                    if (vm.InvoiceList != null)
                    {
                        List<string> Invoice = vm.InvoiceList.Split(',').ToList();
                        if (vm.Warranty)
                            Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                  && a.WarrantyPaid != 0
                                                  && Invoice.Contains(a.Id + "")).Include(s => s.Provider.Account).OrderByDescending(a => a.Created_Date).ToList();
                        else
                            Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                                  && (a.PP_InvoiceStatusID_FK == 4 || a.PP_InvoiceStatusID_FK == 6 || a.PP_InvoiceStatusID_FK == 11)
                                                  && Invoice.Contains(a.Id + "")).Include(s => s.Provider.Account).OrderByDescending(a => a.Created_Date).ToList();

                        vm.Tax = Result.Any(a => a.Tax == true);
                        vm.PolicyProcess = Com.PolicyClass;
                        //foreach (var item in Result)
                        //{
                        //    vm.CXPVM.Add(new CXPVM(item, CurrentPortalPURL));
                        //}

                    }
                    if (ViewBag.PoliciesDiario)
                    {
                        if (vm.BKT.Pol_diarioId == null)
                            ModelState.AddModelError("BKT.Pol_diarioId", Resource.Required);
                    }
                    if (Period == 0)
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                        if (Convert.ToDateTime(vm.BKT.DateBank) < StartDate)
                            ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                    }
                    else
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                        if (Convert.ToDateTime(vm.BKT.DateBank) < StartDate)
                            ModelState.AddModelError("InvoiceDateTime", Resource.ErrorPeriod);
                    }
                    if (BK != null)
                    {
                        if (vm.BKT.Deposit != null && vm.BKT.Deposit != 0)
                        {

                            if (BK.Balance == 0 || vm.BKT.Deposit > BK.Balance)
                            {
                                ModelState.AddModelError("BKT.BankId", Resource.BankErrorSaldo);
                            }
                        }
                        if (BK.Currency.ExchangeRate != 1)
                        {
                            if (vm.BKT.ExchangeRate < 1)
                            {
                                ModelState.AddModelError("BKT.ExchangeRate", Resource.Required);
                            }

                        }
                    }
                    else
                    {
                        ModelState.AddModelError("BKT.BankId", Resource.Required);
                    }
                    if (ModelState.IsValid)
                    {
                        BankTransaction NewBT = new BankTransaction();
                        NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                        BK.Balance = BK.Balance - vm.BKT.Deposit.Value;
                        if (BK.Cat_CurrencyId_FK != vm.CXPVM.FirstOrDefault().CurrencyId)
                        {
                            vm.BKT.Withdraw = vm.BKT.Deposit*vm.BKT.ExchangeRate;
                        }
                        else
                        { 
                            vm.BKT.Withdraw = vm.BKT.Deposit;
                        }
                        vm.BKT.Deposit = 0;
                        NewBT.UpdateBankTransaction(vm.BKT, CurrentUserId, true);
                        NewBT.Cat_TypeTransactionId_FK = 2;
                        NewBT.Cat_AccountId_FK = null;
                        NewBT.ExchangeRate = BK.Currency.ExchangeRate == 1 ? 1 : vm.BKT.ExchangeRate;
                        NewBT.Balance = BK.Balance;
                        if (vm.BKT.FilePDF != null)
                        {

                            int fileSize = vm.BKT.FilePDF.ContentLength;
                            string fileName = vm.BKT.FilePDF.FileName;
                            string mimeType = vm.BKT.FilePDF.ContentType;
                            System.IO.Stream fileStream = vm.BKT.FilePDF.InputStream;


                            string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + BK.Id + @"\" + NewBT.Folio + @"\";

                            if (!Directory.Exists(FileDirect))
                            {
                                Directory.CreateDirectory(FileDirect);
                            }

                            vm.BKT.FilePDF.SaveAs(FileDirect + fileName);

                            Bank_File NewFiles = new Bank_File();
                            NewFiles.Created_User = CurrentUserId;
                            NewFiles.Created_Date = DateTime.Now;
                            NewFiles.Name = fileName;
                            NewFiles.Comment = fileName;
                            NewBT.Bank_File.Add(NewFiles);
                        }


                        BK.BankTransaction.Add(NewBT);
                        _BankRepository.Edit(BK);
                        _unitOfWork.Commit();

                        foreach (var inv in Result)
                        {
                            decimal ToPay = vm.CXPVM.Single(s => s.InvoiceId == inv.Id).ToPay;

                            PPTransactionInvoice Tinv = new PPTransactionInvoice();
                            Tinv.Bk_BankTransactionId_FK = NewBT.Id;
                            Tinv.PP_InvoiceId_FK = inv.Id;
                            Tinv.Amount = ToPay;
                            if (BK.Cat_CurrencyId_FK != vm.CXPVM.FirstOrDefault().CurrencyId)
                            {
                                Tinv.ExchangeRate = vm.BKT.ExchangeRate;
                            }
                            else
                            {
                                Tinv.ExchangeRate = BK.Currency.ExchangeRate == 1 ? 1 : vm.BKT.ExchangeRate;
                            }
                            Tinv.Warranty = vm.Warranty;
                            inv.PPTransactionInvoice.Add(Tinv);
                            if (vm.Warranty)
                            {
                                if (inv.Cat_TypeInvoiceId_FK != 30)
                                {
                                    inv.WarrantyPaid = inv.WarrantyPaid - vm.BKT.Withdraw.Value;
                                    if (inv.WarrantyPaid < 0)
                                        inv.WarrantyPaid = 0;
                                }
                                else
                                {
                                    inv.ToPay = inv.ToPay - vm.BKT.Withdraw.Value;
                                    if (inv.ToPay < 0)
                                        inv.ToPay = 0;
                                    inv.PP_InvoiceStatusID_FK = inv.ToPay == 0 ? 5 : 6;
                                }
                            }
                            else
                            {
                                inv.ToPay = inv.ToPay - ToPay;
                                if (inv.ToPay < 0)
                                    inv.ToPay = 0;
                                inv.PP_InvoiceStatusID_FK = inv.ToPay == 0 ? 5 : 6;
                            }
                            inv.Modified_Date = DateTime.Now;
                            inv.Modified_User = CurrentUserId;

                            PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                            Newlog.Created_Date = DateTime.Now;
                            Newlog.Created_User = CurrentUserId;
                            Newlog.PP_InvoiceStatusID_FK = inv.PP_InvoiceStatusID_FK;
                            Newlog.Comments = Resource.BK_assigned + " : " + string.Format("{0}{1}", inv.Company.CompanyStartFolio.PrefixBankTran, NewBT.Folio);
                            inv.PPInvoiceHistorical.Add(Newlog);
                        }
                        _unitOfWork.Commit();

                        if (vm.Tax && Com.PolicyClass != 3)
                        {
                            #region Póliza

                            string BankAccount = _IPolicyService._Helpers.GetAccountString(BK.Account.Id); // pendiente definir cuenta contable
                            vm.BKT.PolicyVM.PolicyItems[0].Account = BankAccount;

                            var CWin = CustomerPolicy(230, vm);
                            CWin.OriginalReferenceId = NewBT.Id;
                            CWin.OriginalERPOperation = 230;
                            _ManualPolicyRepository.Add(CWin);
                            _unitOfWork.Commit();

                            Policy Policy = new Policy();
                            Policy.Concept = CWin.Concept;
                            Policy.PolicyType = 2;
                            Policy.Sys_PolicyProcessTypeId_FK = 230;
                            Policy.OriginalDate = NewBT.Date_Bank;

                            List<PolicyItem> PolicyItems = new List<PolicyItem>(); 
                            var Diario = _Pol_Diario.GetSingle(s => s.Cat_CompanyId_FK == CurrentCompanyId && s.Id == vm.BKT.Pol_diarioId);
                          
                            foreach (PolicyItemVM PolicyItemVM in vm.BKT.PolicyVM.PolicyItems)
                            {
                                PolicyItems.Add(new PolicyItem
                                {
                                    Account = PolicyItemVM.Account,
                                    Concept = PolicyItemVM.Concept,
                                    MovementType = PolicyItemVM.MovementType,
                                    Ammount = PolicyItemVM.MovementType == 1 ? PolicyItemVM.Ammount1 : PolicyItemVM.Ammount2,
                                    DETDIARIO = PolicyItemVM.Account == BankAccount ? Diario?.Code : ""
                                });
                            }
                            Policy.PolicyItems = PolicyItems;

                            int newId = _IPolicyService._Helpers.CreatePolicyWhitTemplate(CurrentCompanyId, Policy, NewBT.Id);

                            #endregion
                        }
                        else
                        {
                            #region Póliza

                            decimal Ammount = NewBT.Deposit + NewBT.Withdraw;
                            int newId = 0;
                            if (Ammount > 0)
                            {
                                if (!_BankRepository.GetSingle(s => s.Id == vm.BKT.BankId).Is_layout)
                                {
                                    if (vm.Warranty)
                                    {
                                        newId = _IPolicyService.CreatePolicy(232, NewBT.Id, CurrentCompanyId);
                                    }
                                    else if (NewBT.PPTransactionInvoice.Any(a => a.PPInvoice.Advance == true))
                                    {
                                        newId = _IPolicyService.CreatePolicy(231, NewBT.Id, CurrentCompanyId);
                                    }
                                    else
                                    {
                                        newId = _IPolicyService.CreatePolicy(230, NewBT.Id, CurrentCompanyId);
                                    }
                                }
                            }
                            #endregion
                        }

                        scope.Complete();
                        return RedirectToAction("CPDetail", "Bank", new { Area = "Bank", ID = NewBT.Id });
                    }
                }
            }
            catch (Exception e)
            {
            }

            ViewBag.Accounts = _ComboBoxExtensions.GetAccount(CurrentCompanyId, true).ToList();
            int CurrencyId = vm.CXPVM.FirstOrDefault().CurrencyId.Value;
            ViewBag.Bank = _BankRepository.FindBy(f =>  !f.Is_PettyCash && f.Active == true && f.Cat_CompanyId_FK == CurrentCompanyId).Select(s => new SelectListItem { Text = s.Name + " | $" + s.Balance, Value = s.Id + "" }).ToList();

            return View("PayInvoice", vm);
        }

        public ActionResult CancelCXP()
        {
            try
            {
            }
            catch (Exception e)
            {
            }

            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true);
            //ViewBag.ActionMenuUrl = "/Finance/CXP/CancelCXP";  

            return View("CancelCXP");
        }

        [HttpPost]
        public ActionResult CancelCXP(DateTime StartDate, DateTime EndDate, int? BankId)
        {
            List<BankTransactionVM> BankTran = new List<BankTransactionVM>();
            try
            {
                string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);

                var BankTList = _BankTransactionRepository.FindBy(
                                    w => (w.CFDI_InvoiceId_FK == null || w.CFDI_Invoice.UUID == null)
                                  && w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                                  && (w.Cat_BankId_FK == BankId || BankId == null)
                                  && (w.Date_Bank.Value >= StartDate && w.Date_Bank.Value <= EndDate))
                                  .OrderBy(o => o.Date_Bank).ToList();

                foreach (var bt in BankTList)
                {
                    BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                }
            }
            catch (Exception e)
            {
            }

            ViewBag.Bank = _ComboBoxExtensions.GetBank(CurrentCompanyId, true);
            //ViewBag.ActionMenuUrl = "/Finance/CXP/CancelCXP";

            return View("CancelCXP", BankTran);
        }

        public ActionResult CXPProfitAndLost()
        {
            ViewBag.MenuActionUrl = "Finance/CXP/CXPProfitAndLost";
            ICollection<CXCProfitAndLossVM> Result = new List<CXCProfitAndLossVM>();

            try
            {
                DateTime DateStart = DateTime.Now.AddMonths(-1);
                DateTime DateEnd = DateTime.Now.AddMonths(2);

                foreach (var item in _BankTransactionRepository.GetProfitAndLostPP(DateStart, DateEnd, null, CurrentCompanyId))
                {
                    if (item.PPTransactionInvoice.Count > 0)
                    {
                        foreach (var item2 in item.PPTransactionInvoice)
                            Result.Add(new CXCProfitAndLossVM(item2));
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CXPProfitAndLost(DateTime DateStart, DateTime DateEnd, int? ProviderId)
        {
            ViewBag.MenuActionUrl = "Finance/CXP/CXPProfitAndLost";
            ICollection<CXCProfitAndLossVM> Result = new List<CXCProfitAndLossVM>();

            try
            {
                foreach (var item in _BankTransactionRepository.GetProfitAndLostPP(DateStart, DateEnd, ProviderId, CurrentCompanyId))
                {
                    if (item.PPTransactionInvoice.Count > 0)
                    {
                        foreach (var item2 in item.PPTransactionInvoice)
                            Result.Add(new CXCProfitAndLossVM(item2));
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);

            return View(Result);
        }

        public ActionResult HistoricsCXP()
        {
            try
            {
                ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            }
            catch
            {
            }
            ViewBag.ActionView = "/Finance/CXP/Index";
            return View(new CXPFilterVM());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult HistoricsCXP(CXPFilterVM vm)
        {
            ICollection<CXPVM> InvoiceVM = new List<CXPVM>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            try
            {
                List<int> InvoiceStatusID = new List<int>();
                InvoiceStatusID.Add(1);
                InvoiceStatusID.Add(2);
                InvoiceStatusID.Add(4);

                foreach (var item in _CXCCXPHistoryRepository.GetAll().Where(w => w.Created_Date == vm.StartDate && w.PP_InvoceId_FK != null).Where(w2 =>
                     w2.PPInvoice.Cat_CompanyId_FK == CurrentCompanyId
                     && (w2.PPInvoice.Cat_ProviderId_FK == vm.cmbProviderId || vm.cmbProviderId == null)
                     && (w2.PPInvoice.Cat_CurrencyId_FK == vm.cmbCurrencyId || vm.cmbCurrencyId == null)
                ))
                {
                    CXPVM itemCXP = new CXPVM(item, vm.ReceptionDate, CurrentPortalPURL);
                    if (itemCXP.CreditNote)
                    {
                        itemCXP.Amount = item.ToPaid * -1;
                        itemCXP.ExchangeRate = item.ExchangeRate * -1;
                        itemCXP.AmountER = item.ToPaid * item.ExchangeRate * -1;
                    }
                    vm.CXPVM.Add(itemCXP);
                }


            }
            catch { }
            ViewBag.ActionView = "/Finance/CXP/Index";
            return View(vm);
        }

        public ActionResult ReportConCP()
        {
            try
            {
                ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            }
            catch
            {
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportConCP(DateTime DateStart, DateTime DateEnd, int? Currency, int? Provider, int Received)
        {
            ICollection<ReportConCPVM> vm = new List<ReportConCPVM>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            try
            {

                var data = _BankTransactionRepository.GetAll().Where(w => (w.Date_Bank >= DateStart && w.Date_Bank <= DateEnd)
                && (Currency == null || w.Bank.Cat_CurrencyId_FK == Currency)
                && (Provider == null || w.PPTransactionInvoice.Any(a => a.PPInvoice.Cat_ProviderId_FK == Provider))
                && w.PPTransactionInvoice.Count() > 0
                && w.PPTransactionInvoice.Where(wp => wp.PPInvoice.SAT_PaymentMethod == "" || wp.PPInvoice.SAT_PaymentMethod == null || wp.PPInvoice.SAT_PaymentMethod == "PUE").Count() != w.PPTransactionInvoice.Count()
                );

                foreach (var m in data)
                {
                    vm.Add(new ReportConCPVM(m));
                }

                if (Received == 1)
                    vm = vm.Where(w => !w.Invoice.Any(a => a.Complement == true)).ToList();
                if (Received == 2)
                    vm = vm.Where(w => w.Invoice.Any(a => a.Complement == true)).ToList();

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Reporte Concilacion | complemento;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }
            return View(vm);
        }

        public ActionResult ReportInvCP()
        {
            try
            {
                ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
                ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            }
            catch
            {
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportInvCP(DateTime DateStart, DateTime DateEnd, int? Currency, int? Provider, int Received)
        {
            ICollection<ReportConCPVM> vm = new List<ReportConCPVM>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            try
            {

                var data = _BankTransactionRepository.GetAll().Where(w => (w.Date_Bank >= DateStart && w.Date_Bank <= DateEnd)
                && (Currency == null || w.Bank.Cat_CurrencyId_FK == Currency)
                && (Provider == null || w.PPTransactionInvoice.Any(a => a.PPInvoice.Cat_ProviderId_FK == Provider))
                && w.PPTransactionInvoice.Count() > 0
                && w.PPTransactionInvoice.Where(wp => wp.PPInvoice.SAT_PaymentMethod == "" || wp.PPInvoice.SAT_PaymentMethod == null || wp.PPInvoice.SAT_PaymentMethod == "PUE").Count() != w.PPTransactionInvoice.Count()
                );

                foreach (var m in data)
                {
                    vm.Add(new ReportConCPVM(m));
                }

                if (Received == 1)
                    vm = vm.Where(w => !w.Invoice.Any(a => a.Complement == true)).ToList();
                if (Received == 2)
                    vm = vm.Where(w => w.Invoice.Any(a => a.Complement == true)).ToList();


                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
               + "; Busqueda ; Reporte Concilacion | complemento;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            }
            catch { }
            return View(vm);
        }
        #endregion

        #region Ajax

        [HttpPost]
        public ActionResult CancelCXP_BK(int Id)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    BankTransaction BankT =
                        _BankTransactionRepository.GetSingle(w => w.Id == Id, a => a.Bank,
                        a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                    var BTM = new BankTransactionVM(BankT, "");

                    if (BTM.CXP == true)
                    {
                        foreach (var PPI in BankT.PPTransactionInvoice)
                        {
                            PPInvoice PPIn = _PPInvoiceRepository.GetSingle(s => s.Id == PPI.PP_InvoiceId_FK);
                            if (PPIn.Amount > BankT.Withdraw)
                            {
                                PPIn.ToPay += BankT.Withdraw;
                            }
                            else
                            {
                                PPIn.ToPay = PPIn.Amount;
                            }
                            PPIn.PP_InvoiceStatusID_FK = PPIn.ToPay == PPIn.Amount ? 4 : 6;
                            _PPInvoiceRepository.Edit(PPIn);
                        }
                    }
                    if (BTM.CXC == true)
                    {
                        foreach (var PPI in BankT.TransactionInvoice)
                        {
                            CFDI_Invoice PPIn = _CFDI_InvoiceRepository.GetSingle(s => s.Id == PPI.CFDI_InvoiceId_FK);
                            PPIn.ToPay = PPIn.ToPay + PPI.Amount;

                            if (PPIn.ToPay < 0)
                            {
                                var total = PPIn.ToPay;
                                PPIn.ToPay = total * -1;
                            }
                            if (PPIn.ToPay > PPIn.Total)
                                PPIn.ToPay = PPIn.Total;

                            if (PPIn.ToPay >= PPIn.Total)
                                PPIn.InvoiceStatusId_FK = 1;
                            else
                                PPIn.InvoiceStatusId_FK = 6;
                             
                            _CFDI_InvoiceRepository.Edit(PPIn);
                        }
                    }


                    #region Obtenemos la poliza
                    SyncPOL item = new SyncPOL();
                    SyncPOL item2 = new SyncPOL();
                    if (BTM.CXC == true)
                    {
                        item = _SyncPOLRepository.GetSingle(a => (a.Sys_PolicyProcessTypeId_FK == 190)
                                 && a.ReferenceId == Id, a => a.SyncPOLDetail);
                    }
                    else
                   if (BTM.CXP == true && BTM.Tax == false)
                    {
                        item = _SyncPOLRepository.GetSingle(a => (a.Sys_PolicyProcessTypeId_FK == 230 || a.Sys_PolicyProcessTypeId_FK == 231 || a.Sys_PolicyProcessTypeId_FK == 232)
                                 && a.ReferenceId == Id, a => a.SyncPOLDetail);
                    }
                    else if (BTM.CXP == true && BTM.Tax == true)
                    {
                        ManualPolicy M = _ManualPolicyRepository.GetSingle(s => s.OriginalReferenceId == Id);
                        if (M != null)
                            item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == M.Sys_PolicyProcessTypeId_FK
                                    && a.ReferenceId == M.OriginalReferenceId, a => a.SyncPOLDetail);
                        else
                            item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == 250
                                    && a.ReferenceId == Id, a => a.SyncPOLDetail);
                    }
                    else
                    {
                        if (BankT.TypeTransaction.Code == "PLA")
                        {
                            ManualPolicy M = _ManualPolicyRepository.GetSingle(s => s.OriginalReferenceId == Id);
                            if (M != null)
                                item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == M.Sys_PolicyProcessTypeId_FK
                                        && a.ReferenceId == M.OriginalReferenceId, a => a.SyncPOLDetail);
                            else
                                item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == 250
                                        && a.ReferenceId == Id, a => a.SyncPOLDetail);
                        }
                        else if (BankT.TypeTransaction.Code != "TRA")
                        {
                            ManualPolicy M = _ManualPolicyRepository.GetSingle(s => s.OriginalReferenceId == Id);
                            if (M != null)
                                item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == M.Sys_PolicyProcessTypeId_FK
                                        && a.ReferenceId == M.OriginalReferenceId, a => a.SyncPOLDetail);
                            else
                                item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == 250
                                        && a.ReferenceId == Id, a => a.SyncPOLDetail);
                        }
                        else
                        {
                            item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == 240
                                     && a.ReferenceId == Id, a => a.SyncPOLDetail);
                        }

                    }


                    int PolicyId = 0;
                    if (item != null)
                    {
                        PolicyId = _IPolicyService.CreatePolicy(910, item.Id, CurrentCompanyId);
                    }

                    #endregion

                    Model.Bank BK = _BankRepository.GetSingle(s => s.Id == BankT.Bank.Id);

                    _BoxCutTransactionRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankT.Id);
                    _PPTransactionInvoiceRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankT.Id);
                    _PPTransactionDevolutionRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankT.Id);
                    _CFDI_TransactionInvoiceRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankT.Id);
                    _Bank_FileRepository.DeleteWhere(s => s.BK_BankTransactionId_FK == BankT.Id);
                    _Kpi_CenterCostExpRepository.DeleteWhere(s => s.BK_BankTransactionId_FK == BankT.Id);

                    if (BankT.Cat_TypeTransactionId_FK == 4)
                    {
                        BankTransaction BankTO;
                        if (BankT.BankTrasactionDestinationId_FK != null)
                        {
                            BankTO = _BankTransactionRepository.GetSingle(w => w.Id == BankT.BankTrasactionDestinationId_FK, a => a.Bank,
                              a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                        }
                        else
                        {
                            BankTO = _BankTransactionRepository.GetSingle(w => w.BankTrasactionDestinationId_FK == Id, a => a.Bank,
                              a => a.PPTransactionInvoice.Select(s => s.PPInvoice));

                        }

                        if (BankTO != null)
                        {
                            _BoxCutTransactionRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankTO.Id);
                            _PPTransactionInvoiceRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankTO.Id);
                            _PPTransactionDevolutionRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankTO.Id);
                            _CFDI_TransactionInvoiceRepository.DeleteWhere(s => s.Bk_BankTransactionId_FK == BankTO.Id);
                            _Bank_FileRepository.DeleteWhere(s => s.BK_BankTransactionId_FK == BankTO.Id);
                            _Kpi_CenterCostExpRepository.DeleteWhere(s => s.BK_BankTransactionId_FK == BankTO.Id);


                            var itemO = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == 240
                                     && a.ReferenceId == BankTO.Id, a => a.SyncPOLDetail);
                            int PolicyIdO = 0;
                            if (itemO != null)
                            {
                                PolicyIdO = _IPolicyService.CreatePolicy(910, itemO.Id, CurrentCompanyId);
                            }

                            _BankTransactionRepository.Delete(BankTO);
                        }

                    }

                    if (BankT.Cat_TypeTransactionId_FK != 6)
                    {
                        BK.Balance += BankT.Withdraw;
                        BK.Balance -= BankT.Deposit;
                    }
                    else if (BankT.Concilation)
                    {
                        BK.Balance += BankT.Withdraw;
                        BK.Balance -= BankT.Deposit;
                    }
                    if (BankT.Val_ValeId_FK != null)
                    {
                        Vales val = _ValesRepository.GetSingle(s => s.Id == BankT.Val_ValeId_FK);
                        val.Status = StatusVale.Authorized;
                        val.Modified_Date = DateTime.Now;
                        val.Modified_User = CurrentUserId;
                        _ValesRepository.Edit(val);
                    }


                    _BankRepository.Edit(BK);
                    _BankTransactionRepository.Delete(BankT);
                    _unitOfWork.Commit();
                    scope.Complete();

                    return Json(true);
                }
            }
            catch (Exception e)
            {
                return Json(false);
            }

            //ViewBag.ActionMenuUrl = "/Finance/CXP/CancelCXP";

        }

        public ActionResult UpdateProgram(DateTime ProgramDate, List<int> Invoices)
        {
            try
            {
                if (Invoices != null)
                {
                    foreach (var Id in Invoices)
                    {
                        PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == Id);
                        Invoice.PrograminDate = ProgramDate;
                        Invoice.PP_InvoiceStatusID_FK = 4;
                        Invoice.Modified_Date = DateTime.Now;
                        Invoice.Modified_User = CurrentUserId;

                        PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                        Newlog.Created_Date = DateTime.Now;
                        Newlog.Created_User = CurrentUserId;
                        Newlog.PP_InvoiceStatusID_FK = Invoice.PP_InvoiceStatusID_FK;
                        Invoice.PPInvoiceHistorical.Add(Newlog);

                        _PPInvoiceRepository.Edit(Invoice);
                        _unitOfWork.Commit();
                    }
                }


                return Json(1);
            }
            catch { return Json(0); }
        }

        public ActionResult GetBanks(int CurrencyId)
        {
            List<SelectListItem> BankList = new List<SelectListItem>();
            try
            {
                BankList = _BankRepository
                            .FindBy(f => f.Cat_CurrencyId_FK == CurrencyId
                                        && f.Active == true
                                        && f.Cat_CompanyId_FK == CurrentCompanyId).OrderBy(o => o.Orderby)
                            .Select(s =>
                            new SelectListItem
                            {
                                Text = s.Name + " | $" + s.Balance,
                                Value = s.Id + ""
                            }
                            ).ToList();
            }
            catch { }
            return Json(BankList);
        }

        public ActionResult GetBankTansaction(int InvoiceId, int CurrencyId, decimal Amount)
        {
            List<BankTransactionVM> BankTran = new List<BankTransactionVM>();
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            Currency currency = _CurrencyRepository.GetSingle(s => s.Id == CurrencyId);
            PPInvoice pPInvoice = _PPInvoiceRepository.GetSingle(s => s.Id == InvoiceId);
            DateTime Today = DateTime.Now.AddYears(-1);
            try
            {
                if (currency.Code == "MXN" || currency.Code == "USD")
                {
                    List<BankTransaction> BK = _BankTransactionRepository.FindBy(f => f.Bank.Cat_CurrencyId_FK == CurrencyId
                                                                && f.Bank.Active == true
                                                                && f.Bank.Cat_CompanyId_FK == CurrentCompanyId
                                                                && (f.Cat_ProviderId_FK == pPInvoice.Cat_ProviderId_FK && f.Cat_ProviderId_FK != null)
                                                                && f.Withdraw != 0
                                                                && (f.TypeTransaction.Code == "RET" ||
                                                                  f.TypeTransaction.Code == "CH" ||
                                                                  f.TypeTransaction.Code == "ANT")
                                                                && f.PPTransactionInvoice.Sum(s => s.Amount) < f.Withdraw
                                                                && f.Date_Bank > Today
                                                                ).ToList();
                    foreach (var bt in BK)
                    {
                        BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                    }

                    List<BankTransaction> BKNew = _BankTransactionRepository.FindBy(f => f.Bank.Cat_CurrencyId_FK == CurrencyId
                                                              && f.Bank.Active == true
                                                              && f.Bank.Cat_CompanyId_FK == CurrentCompanyId
                                                              && (f.Cat_ProviderId_FK == pPInvoice.Cat_ProviderId_FK && f.Cat_ProviderId_FK != null)
                                                              && f.Withdraw != 0
                                                                && (f.TypeTransaction.Code == "RET" ||
                                                                  f.TypeTransaction.Code == "CH" ||
                                                                  f.TypeTransaction.Code == "ANT")
                                                              && f.PPTransactionInvoice.Count == 0
                                                                && f.Date_Bank > Today
                                                              ).ToList();

                    foreach (var bt in BKNew)
                    {
                        BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                    }
                }
                else
                {
                    List<BankTransaction> BK = _BankTransactionRepository.FindBy(f =>
                                                                    (f.Bank.Cat_CurrencyId_FK == CurrencyId || f.Bank.Currency.Code == "USD")
                                                                && f.Bank.Active == true
                                                                && f.Bank.Cat_CompanyId_FK == CurrentCompanyId
                                                                && f.Withdraw != 0
                                                                && (f.TypeTransaction.Code == "RET" ||
                                                                  f.TypeTransaction.Code == "CH")
                                                                && f.PPTransactionInvoice.Sum(s => s.Amount) < f.Withdraw
                                                                && f.Date_Bank > Today
                                                                ).ToList();
                    foreach (var bt in BK)
                    {
                        BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                    }

                    List<BankTransaction> BKNew = _BankTransactionRepository.FindBy(f =>
                                                                 (f.Bank.Cat_CurrencyId_FK == CurrencyId || f.Bank.Currency.Code == "USD")
                                                              && f.Bank.Active == true
                                                              && f.Bank.Cat_CompanyId_FK == CurrentCompanyId
                                                              && f.Withdraw != 0
                                                              && (f.TypeTransaction.Code == "RET" ||
                                                                  f.TypeTransaction.Code == "CH")
                                                              && f.PPTransactionInvoice.Count == 0
                                                              && f.Date_Bank > Today
                                                              ).ToList();

                    foreach (var bt in BKNew)
                    {
                        BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                    }

                }
            }
            catch { }
            return Json(BankTran);
        }

        public ActionResult ConcilationInvoiceSelect(int InvoiceId, int BankTransactionId)
        {
            PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == InvoiceId, i => i.Currency.ExchangeRateHistoric);
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            BankTransaction BankTransaction = _BankTransactionRepository.GetSingle(s => s.Id == BankTransactionId);
            decimal Amount = BankTransaction.Withdraw - BankTransaction.PPTransactionInvoice.Sum(s => s.Amount);
            try
            {
                if (Invoice.Cat_CurrencyId_FK != BankTransaction.Bank.Cat_CurrencyId_FK)
                {
                    decimal INVExchange = Invoice.Currency.ExchangeRateHistoric.Single(s => s.Created_Date == BankTransaction.Date_Bank).ExchangeRate;
                    decimal BankExchange = BankTransaction.ExchangeRate.Value;

                    decimal OtherCurrencyExchange = BankExchange / INVExchange;
                    decimal OtherCurrency = Amount * OtherCurrencyExchange;

                    PPTransactionInvoice Tinv = new PPTransactionInvoice();
                    Tinv.Bk_BankTransactionId_FK = BankTransaction.Id;
                    Tinv.PP_InvoiceId_FK = Invoice.Id;
                    Tinv.Amount = Invoice.ToPay > OtherCurrency ? Amount : (Invoice.ToPay / OtherCurrencyExchange);
                    Tinv.ExchangeRate = BankTransaction.Bank.Cat_CurrencyId_FK == Invoice.Cat_CurrencyId_FK ? 1 : BankTransaction.ExchangeRate.Value;

                    Invoice.PPTransactionInvoice.Add(Tinv);
                    Invoice.ToPay = Invoice.ToPay - OtherCurrency;
                    if (Invoice.ToPay < 0)
                        Invoice.ToPay = 0;

                    Invoice.PP_InvoiceStatusID_FK = Invoice.ToPay == 0 ? 5 : 6;
                    Invoice.Modified_Date = DateTime.Now;
                    Invoice.Modified_User = CurrentUserId;

                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.Comments = Resource.BK_assigned + " : " + string.Format("{0}{1}", PrefixBankTran, BankTransaction.Folio);
                    Newlog.PP_InvoiceStatusID_FK = Invoice.PP_InvoiceStatusID_FK;
                    Invoice.PPInvoiceHistorical.Add(Newlog);

                    _PPInvoiceRepository.Edit(Invoice);
                    _unitOfWork.Commit();
                    if (Invoice.Company.PolicyClass == 1)
                        _IPolicyService.CreatePolicy(234, Invoice.Id, CurrentCompanyId, BankTransaction.Id);
                    else
                    if (Invoice.Company.PolicyClass == 5)
                        _IPolicyService.CreatePolicy(234, BankTransaction.Id, CurrentCompanyId);

                    return Content("1", "text/plain");
                }
                else
                {
                    PPTransactionInvoice Tinv = new PPTransactionInvoice();
                    Tinv.Bk_BankTransactionId_FK = BankTransaction.Id;
                    Tinv.PP_InvoiceId_FK = Invoice.Id;
                    Tinv.Amount = Invoice.ToPay > Amount ? Amount : Invoice.ToPay;
                    Tinv.ExchangeRate = BankTransaction.Bank.Cat_CurrencyId_FK == Invoice.Cat_CurrencyId_FK ? 1 : Invoice.Currency.ExchangeRate;

                    Invoice.PPTransactionInvoice.Add(Tinv);
                    Invoice.ToPay = Invoice.ToPay - Amount;
                    if (Invoice.ToPay < 0)
                        Invoice.ToPay = 0;

                    Invoice.PP_InvoiceStatusID_FK = Invoice.ToPay == 0 ? 5 : 6;
                    Invoice.Modified_Date = DateTime.Now;
                    Invoice.Modified_User = CurrentUserId;

                    PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                    Newlog.Created_Date = DateTime.Now;
                    Newlog.Created_User = CurrentUserId;
                    Newlog.Comments = Resource.BK_assigned + " : " + string.Format("{0}{1}", PrefixBankTran, BankTransaction.Folio);
                    Newlog.PP_InvoiceStatusID_FK = Invoice.PP_InvoiceStatusID_FK;
                    Invoice.PPInvoiceHistorical.Add(Newlog);

                    _PPInvoiceRepository.Edit(Invoice);
                    _unitOfWork.Commit();
                    if (Invoice.Company.PolicyClass == 1)
                        _IPolicyService.CreatePolicy(234, Invoice.Id, CurrentCompanyId, BankTransaction.Id);
                    else
                    if (Invoice.Company.PolicyClass == 5)
                        _IPolicyService.CreatePolicy(234, BankTransaction.Id, CurrentCompanyId );

                    return Content("1", "text/plain");
                }
            }
            catch
            {
                return Content("0", "text/plain");
            }
        }

        public ActionResult ValidationInvoice(string InvoiceList)
        {
            List<string> Error = new List<string>();
            string jsonData = "";
            try
            {
                List<string> Invoice = InvoiceList.Split(',').ToList();
                List<PPInvoice> Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                                       && (a.PP_InvoiceStatusID_FK == 4 || a.PP_InvoiceStatusID_FK == 6 || a.PP_InvoiceStatusID_FK == 11)
                                       && Invoice.Contains(a.Id + "")).OrderByDescending(a => a.Created_Date).ToList();

                if (Result.Select(s => new { s.Cat_CurrencyId_FK, s.Cat_ProviderId_FK }).Distinct().Count() > 1)
                {
                    Error.Add("Solo se pueden conciliar facturas del mismo proveedor y moneda ");
                }
                if (CurrentConsultaCFDIService)
                {
                    foreach (var i in Result)
                    {
                        if (i.UUID != "" && i.UUID != null)
                        {
                            if (i.InvoiceDate.Value.Year == DateTime.Now.Year)
                            {
                                ConsultaCFDIServiceClient CFDI = new ConsultaCFDIServiceClient();
                                string querySend = "?re=" + i.ProviderRFC + "&rr=" + i.ClientRFC + "&tt=" + i.Amount + "&id=" + i.UUID;
                                Acuse ac = CFDI.Consulta(querySend);

                                if (ac.Estado != "Vigente")
                                {
                                    Error.Add("La factura " + i.InvoiceFolio + " no cumple los requerimientos del SAT. " + ac.Estado);
                                }
                            }
                        }
                    }
                }

                if (Error.Count > 0)
                    return Json(new { success = 0, Error = Error });
                else
                    return Json(new { success = 1, Error = jsonData });
            }
            catch
            { }
            return Json(new { success = 0, Error = jsonData });
        }

        [HttpPost]
        public ActionResult GetTC(DateTime Date, int CurrencyId)
        {
            try
            {
                if (CurrencyId != 1)
                {
                    Model.ExchangeRateHistoric EX = _CurrencyRepository.GetSingle(s => s.Id == CurrencyId).ExchangeRateHistoric.Single(w => w.Created_Date == Date);
                    return Json(EX.ExchangeRate);
                }

            }
            catch { }
            return Json(1);
        }

        public ActionResult EditComment(int InvoceId, int Id, string Comment, int? InovicePComment)
        {
            try
            {
                var PP = _PPInvoiceHistoricalRepository.GetSingle(s => s.Id == Id);
                string Com = "";
                if (InovicePComment != null)
                {
                    var IPC = _InvoicePCommentRepository.GetSingle(s => s.Id == InovicePComment);
                    Com = IPC.Name;
                }
                if (PP != null)
                {
                    PP.Comments = Comment + " " + Com;
                    _PPInvoiceHistoricalRepository.Edit(PP);
                }
                else
                {
                    var PPInv = _PPInvoiceRepository.GetSingle(s => s.Id == InvoceId);
                    PPInvoiceHistorical PPlog = new PPInvoiceHistorical();
                    PPlog.Comments = Comment + " " + Com;
                    PPlog.Created_Date = DateTime.Now;
                    PPlog.Created_User = CurrentUserId;
                    PPlog.PP_InvoiceStatusID_FK = 2;
                    PPInv.PPInvoiceHistorical.Add(PPlog);
                    _PPInvoiceRepository.Edit(PPInv);
                }
                _unitOfWork.Commit();
                return Json(1);
            }
            catch
            { }

            return Json(0);
        }

        #region Manejo de archivos 

        public FileResult DownloadFile(int ID)
        {
            PPInvoiceFile InvoiceFile = _PPInvoiceFileRepository.GetAll().Where(m => m.Id == ID).FirstOrDefault();
            if (InvoiceFile != null)
            {
                string FileDirect = CurrentPathFiles + CurrentCompanyId + "/PPortal/" + InvoiceFile.PPInvoice.ProviderRFC + "/";

                if (System.IO.File.Exists(FileDirect + InvoiceFile.Name))
                {
                    byte[] fileBytes = System.IO.File.ReadAllBytes(FileDirect + InvoiceFile.Name);
                    string fileName = InvoiceFile.Name;
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
                }
            }
            return null;
        }
        #endregion
        #endregion

        #region Report
        public ActionResult ReportInvoice()
        {
            List<SelectListItem> Type = new List<SelectListItem>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice();
            ViewBag.Invoice = Type;
            ICollection<RepCXCInvVM> InvoiceVM = new List<RepCXCInvVM>();
            try
            {
                Type.Add(new SelectListItem() { Value = "1", Text = Resource.Payment });
                Type.Add(new SelectListItem() { Value = "2", Text = Resource.Pending2 });
                ViewBag.Invoice = Type;

                DateTime Start = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime End = Start.AddMonths(1).AddDays(-1);
                var inv = _PPInvoiceRepository.GetAll().Where(w => (w.InvoiceDate >= Start && w.InvoiceDate <= End)
                    && w.PP_InvoiceStatusID_FK != 9
                    && w.Advance == false
                    && w.TipoDeComprobante != "P"
                    && w.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var i in inv)
                    InvoiceVM.Add(new RepCXCInvVM(i));

            }
            catch
            {
            }
            ViewBag.ActionView = "/Finance/CXP/Index";
            return View(InvoiceVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportInvoice(DateTime Start, DateTime End, int? cmbProviderId, int? cmbCurrencyId, int? cmbInvoiceId, int? cmbStatusId, int Product, int PurchaseOrder)
        {
            List<SelectListItem> Type = new List<SelectListItem>();
            ICollection<RepCXCInvVM> InvoiceVM = new List<RepCXCInvVM>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Status = _ComboBoxExtensions.GetStatusPPInvoice();
            ViewBag.Invoice = Type;
            try
            {
                Type.Add(new SelectListItem() { Value = "1", Text = Resource.Payment });
                Type.Add(new SelectListItem() { Value = "2", Text = Resource.Pending2 });
                ViewBag.Invoice = Type;

                var inv = _PPInvoiceRepository.GetAll()
                    .Where(w => (w.InvoiceDate >= Start && w.InvoiceDate <= End)
                    && w.Cat_CompanyId_FK == CurrentCompanyId
                    && w.PP_InvoiceStatusID_FK != 9
                    && w.TipoDeComprobante != "P"
                    && (w.Cat_ProviderId_FK == cmbProviderId || cmbProviderId == null)
                    && (w.Cat_CurrencyId_FK == cmbCurrencyId || cmbCurrencyId == null)
                    && (w.PP_InvoiceStatusID_FK == cmbStatusId || cmbStatusId == null)
                    && ((PurchaseOrder == 1 && w.PPInvoiceOC.Count == 0) || (PurchaseOrder == 2 && w.PPInvoiceOC.Count != 0) || PurchaseOrder == 0)
                    && ((Product == 1 && w.Complement == false && w.CreditNote == false && w.Tax == false && w.Third_Parties == false)
                    || (Product == 2 && w.Complement == true || w.CreditNote == true || w.Tax == true || w.Third_Parties == true)
                    || Product == 0)
                    && ((cmbInvoiceId == null)
                    && w.Advance == false
                    || (w.PPTransactionInvoice.Count > 0 && cmbInvoiceId == 1)
                    || (w.PPTransactionInvoice.Count == 0 && cmbInvoiceId == 2)));

                foreach (var i in inv)
                    InvoiceVM.Add(new RepCXCInvVM(i));
            }
            catch { }
            ViewBag.ActionView = "/Finance/CXP/Index";
            return View(InvoiceVM);
        }

        public ActionResult ReportInvRec()
        {
            List<SelectListItem> Type = new List<SelectListItem>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.PurchaseOrder = 1;
            ICollection<ReportInvRec> InvoiceVM = new List<ReportInvRec>();
            try
            {
                DateTime Start = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime End = Start.AddMonths(1).AddDays(-1);
                var inv = _PPInvoiceRepository.GetAll().Where(w => (w.InvoiceDate >= Start && w.InvoiceDate <= End)
                    && w.PP_InvoiceStatusID_FK != 9
                    && w.Pedimento == false
                    && w.TipoDeComprobante != "P"
                    && (w.Provider.Cat_Account_Expense_Id_FK == null)
                    && w.Cat_CompanyId_FK == CurrentCompanyId);
                foreach (var i in inv)
                {
                    InvoiceVM.Add(new ReportInvRec(i, _SyncPOLRepository.GetAll()));
                }

            }
            catch
            {
            }
            ViewBag.ActionView = "/Finance/CXP/Index";
            return View(InvoiceVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportInvRec(DateTime Start, DateTime End, int? cmbProviderId, int? cmbCurrencyId, int Product, int PurchaseOrder)
        {
            List<SelectListItem> Type = new List<SelectListItem>();
            ICollection<ReportInvRec> InvoiceVM = new List<ReportInvRec>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.PurchaseOrder = PurchaseOrder;

            try
            {
                var inv = _PPInvoiceRepository.GetAll()
                    .Where(w => (w.InvoiceDate >= Start && w.InvoiceDate <= End)
                    && w.Cat_CompanyId_FK == CurrentCompanyId
                    && w.PP_InvoiceStatusID_FK != 9
                    && w.TipoDeComprobante != "P"
                    && ((PurchaseOrder == 1 && w.PPInvoiceOC.Count == 0) || (PurchaseOrder == 2 && w.PPInvoiceOC.Count != 0) || PurchaseOrder == 0)
                    && ((Product == 1 && w.Complement == false && w.CreditNote == false && w.Tax == false && w.Advance == false && w.Third_Parties == false && w.Pedimento == false)
                    || (Product == 2 && w.Complement == true || w.CreditNote == true || w.Tax == true || w.Advance == true || w.Third_Parties == true || w.Pedimento == true)
                    || Product == 0)
                    && (w.Cat_ProviderId_FK == cmbProviderId || cmbProviderId == null)
                    && (w.Cat_CurrencyId_FK == cmbCurrencyId || cmbCurrencyId == null));

                foreach (var i in inv)
                {
                    InvoiceVM.Add(new ReportInvRec(i, _SyncPOLRepository.GetAll()));
                }



                //if (Product == 1)
                //    InvoiceVM = InvoiceVM.Where(w => w.Complement == false && w.CreditNote == false && w.Tax == false).ToList();
                //if (Product == 2)
                //    InvoiceVM = InvoiceVM.Where(w => (w.Complement == true || w.Tax == true) && w.CreditNote == false).ToList();
            }
            catch { }
            ViewBag.ActionView = "/Finance/CXP/Index";
            return View(InvoiceVM);
        }

        public ActionResult ReportWeek()
        {
            //ViewBag.ActionMenuUrl = "/Finance/CXP/ReportWeek";
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Paying = 0;
            ViewBag.Pending = 0;
            try
            {

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }
            CXPFilterVM vm = new CXPFilterVM();

            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportWeek(CXPFilterVM vm)
        {
            //ViewBag.ActionMenuUrl = "/Finance/CXP/ReportWeek";
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            try
            {
                #region Obtenemos el mes
                DateTime ToDay = DateTime.Now;
                int Week = numeroSemana(ToDay);
                DateTime Monday = FirstDateOfWeek(ToDay.Year, Week, CultureInfo.CurrentCulture).AddDays(1);
                DateTime Sunday = Monday.AddDays(6);
                for (int i = 1; i < 5; i++)
                {
                    DateWeek DW = new DateWeek();
                    switch (i)
                    {
                        case 1:
                            DW.position = 1;
                            vm.week1 = string.Format("{0} - {1}", Monday.ToShortDateString(), Sunday.ToShortDateString());
                            break;
                        case 2:
                            DW.position = 2;
                            vm.week2 = string.Format("{0} - {1}", Monday.ToShortDateString(), Sunday.ToShortDateString());
                            break;
                        case 3:
                            DW.position = 3;
                            vm.week3 = string.Format("{0} - {1}", Monday.ToShortDateString(), Sunday.ToShortDateString());
                            break;
                        case 4:
                            DW.position = 4;
                            vm.week4 = string.Format("{0} - {1}", Monday.ToShortDateString(), Sunday.ToShortDateString());
                            break;
                    }
                    DW.Monday = Monday;
                    DW.Sunday = Sunday;
                    Monday = Sunday.AddDays(1);
                    Sunday = Monday.AddDays(6);
                    vm.DateWeek.Add(DW);
                }
                #endregion

                if (vm.Invoice == 0 || vm.Invoice == 1)
                {
                    List<PPInvoice> Result = _PPInvoiceRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                            (vm.cmbProviderId == null || a.Cat_ProviderId_FK == vm.cmbProviderId.Value) &&
                                                                            (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value)
                                                                            && a.CreditNote == false
                                                                            && !a.Provider.ProviderGroup.Select(g => g.Group.Code).Contains("OE")
                                                                            && (a.PP_InvoiceStatusID_FK != 9
                                                                            && a.PP_InvoiceStatusID_FK != 10
                                                                            && a.PP_InvoiceStatusID_FK != 5
                                                                            && a.PP_InvoiceStatusID_FK != 13
                                                                            && a.PP_InvoiceStatusID_FK != 3
                                                                            && a.PP_InvoiceStatusID_FK != 15))
                                                                            .OrderByDescending(a => a.InvoiceDate).ToList();

                    foreach (var item in Result)
                    {
                        CXPVM c = new CXPVM(item, true);
                        c.position = c.LimitPaymentDate > vm.DateWeek.Max(w => w.Sunday) ? 5 :
                                vm.DateWeek.Where(w => c.LimitPaymentDate >= w.Monday && c.LimitPaymentDate <= w.Sunday).Count() != 0 ?
                                vm.DateWeek.Single(w => c.LimitPaymentDate >= w.Monday && c.LimitPaymentDate <= w.Sunday).position :
                                0;
                        if (c.ComplementF == false && c.PurchaseOrderList.Count != 0)
                            vm.CXPVM.Add(c);
                        else
                        if (c.ComplementF == true)
                            vm.CXPVM.Add(c);
                    }
                }

                if (vm.Product != 2 && vm.Received == 0 && (vm.Invoice == 0 || vm.Invoice == 2))
                {
                    DateTime StartYear = new DateTime(2021, 1, 1);
                    List<PurchaseOrder> ResultPO = _PurchaseOrderRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                                            (vm.cmbProviderId == null || a.Cat_ProviderId_FK == vm.cmbProviderId.Value) &&
                                                                            (vm.cmbCurrencyId == null || a.Quotation.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value)
                                                                            && (a.Sys_PurchaseStatusId_FK == 24)
                                                                            && !a.Provider.ProviderGroup.Select(g => g.Group.Code).Contains("OE")
                                                                            && a.Created_Date >= StartYear
                                                                            && a.PPInvoiceOC.Where(s => s.PPInvoice.Complement == false).Count() == 0
                                                                            )
                                                                            .OrderByDescending(a => a.Created_Date).ToList();
                    foreach (var item in ResultPO)
                    {
                        CXPVM c = new CXPVM(item);
                        c.position = c.LimitPaymentDate > vm.DateWeek.Max(w => w.Sunday) ? 5 :
                            vm.DateWeek.Where(w => c.LimitPaymentDate >= w.Monday && c.LimitPaymentDate <= w.Sunday).Count() != 0 ?
                            vm.DateWeek.Single(w => c.LimitPaymentDate >= w.Monday && c.LimitPaymentDate <= w.Sunday).position : 0;
                        vm.CXPVM.Add(c);
                    }
                }


                if (vm.Product == 1)
                    vm.CXPVM = vm.CXPVM.Where(w => w.ComplementF == false && w.CreditNote == false && w.Tax == false && w.Advance == false && w.Third_Parties == false).ToList();
                if (vm.Product == 2)
                    vm.CXPVM = vm.CXPVM.Where(w => (w.ComplementF == true || w.Tax == true || w.Advance == true || w.Third_Parties == true) && w.CreditNote == false).ToList();

                if (vm.Received == 1)
                    vm.CXPVM = vm.CXPVM.Where(w => w.ReceptionDateList.Count() == 0 && (w.ComplementF == false && w.CreditNote == false && w.Tax == false && w.Advance == false && w.Third_Parties == false)).ToList();
                if (vm.Received == 2)
                    vm.CXPVM = vm.CXPVM.Where(w => w.ReceptionDateList.Count() != 0 && (w.ComplementF == false && w.CreditNote == false && w.Tax == false && w.Advance == false && w.Third_Parties == false)).ToList();

                if (vm.Saled == 1)
                    vm.CXPVM = vm.CXPVM.Where(w => w.OVid == null).ToList();
                if (vm.Saled == 2)
                    vm.CXPVM = vm.CXPVM.Where(w => w.OVid != null).ToList();

                if (vm.ATD == 1)
                    vm.CXPVM = vm.CXPVM.Where(w => w.ATD == null).ToList();
                if (vm.ATD == 2)
                    vm.CXPVM = vm.CXPVM.Where(w => w.ATD != null).ToList();
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View(vm);
        }
        #endregion
        private Policy NewSyn(SyncPOL pol)
        {
            Policy SP = new Policy();

            return SP;
        }
        private ManualPolicy CustomerPolicy(int ERPProcessId, CXPFilterVM vm)
        {
            ManualPolicy Policy = new ManualPolicy();
            string For = "TAX PROVEEDORES: ";
            try
            {
                decimal Ammount = 0;

                Ammount = Math.Abs(vm.BKT.Withdraw.Value);
                //  Encabezado póliza
                Policy.Ammount = Ammount;
                Policy.Cat_CompanyId_FK = CurrentCompanyId;
                Policy.Cat_PolicyType_Id_FK = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.Concept = For + vm.BKT.Concept;
                Policy.Created_Date = vm.BKT.DateBank;
                Policy.Created_User = CurrentUserId;
                Policy.Sys_PolicyProcessTypeId_FK = ERPProcessId;


                List<ManualPolicyItem> PolicyItems = new List<ManualPolicyItem>();
                _IPolicyService._Helpers._CompanyId = CurrentCompanyId;
                foreach (PolicyItemVM PolicyItemVM in vm.BKT.PolicyVM.PolicyItems)
                {
                    PolicyItems.Add(new ManualPolicyItem
                    {
                        Cat_AccountId_FK = _IPolicyService._Helpers.GetAccount(PolicyItemVM.Account).Id,
                        Concept = PolicyItemVM.Concept,
                        MovementType = PolicyItemVM.MovementType,
                        Ammount = PolicyItemVM.MovementType == 1 ? PolicyItemVM.Ammount1 : PolicyItemVM.Ammount2,
                        Created_Date = DateTime.Now,
                        Created_User = CurrentUserId
                    });
                }
                Policy.ManualPolicyItem = PolicyItems;
            }
            catch { Policy = new ManualPolicy(); }

            return Policy;
        }

        #region AutProgram

        public ActionResult AutProgram()
        {
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);

            List<PPInvoice> Result = new List<PPInvoice>();
            CXPFilterVM vm = new CXPFilterVM();
            try
            {
                Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                             (a.PrograminDate >= vm.StartDate && a.PrograminDate <= DbFunctions.AddDays(vm.EndDate, 1)) &&
                                                          (a.PP_InvoiceStatusID_FK == 4 || a.PP_InvoiceStatusID_FK == 11)).OrderByDescending(a => a.PrograminDate).ToList();

                foreach (var item in Result)
                    vm.CXPVM.Add(new CXPVM(item, false, "", CurrentPortalPURL));
            }
            catch
            {
            }
            //ViewBag.ActionView = "/Finance/CXP/Program";
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AutProgram(CXPFilterVM vm)
        {
            ICollection<CXPVM> InvoiceVM = new List<CXPVM>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            try
            {
                List<PPInvoice> Result = new List<PPInvoice>();

                Result = _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                         (vm.cmbCurrencyId == null || a.Cat_CurrencyId_FK == vm.cmbCurrencyId.Value) &&
                                                         (vm.cmbProviderId == null || a.Cat_ProviderId_FK == vm.cmbProviderId.Value) &&
                                                         (a.PrograminDate >= vm.StartDate && a.PrograminDate <= DbFunctions.AddDays(vm.EndDate, 1)) &&
                                                         (a.PP_InvoiceStatusID_FK == 4 || a.PP_InvoiceStatusID_FK == 11)).OrderByDescending(a => a.PrograminDate).ToList();

                foreach (var item in Result)
                    vm.CXPVM.Add(new CXPVM(item, false, "", CurrentPortalPURL));

            }
            catch (Exception e)
            { }
            //ViewBag.ActionView = "/Finance/CXP/Program";
            return View(vm);
        }

        public ActionResult UpdateAut(List<int> InvoicesAut, List<int> InvoicesRe)
        {
            try
            {
                if (InvoicesAut != null)
                {
                    foreach (var Id in InvoicesAut)
                    {
                        PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == Id);
                        if (Invoice.PP_InvoiceStatusID_FK == 4)
                        {
                            Invoice.PP_InvoiceStatusID_FK = 11;
                            Invoice.Modified_Date = DateTime.Now;
                            Invoice.Modified_User = CurrentUserId;

                            PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                            Newlog.Created_Date = DateTime.Now;
                            Newlog.Created_User = CurrentUserId;
                            Newlog.PP_InvoiceStatusID_FK = Invoice.PP_InvoiceStatusID_FK;
                            Invoice.PPInvoiceHistorical.Add(Newlog);

                            _PPInvoiceRepository.Edit(Invoice);
                            _unitOfWork.Commit();
                        }
                    }
                }

                if (InvoicesRe != null)
                {
                    foreach (var Id in InvoicesRe)
                    {
                        PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == Id);
                        if (Invoice.PP_InvoiceStatusID_FK == 4)
                        {
                            Invoice.PP_InvoiceStatusID_FK = 12;
                            Invoice.Modified_Date = DateTime.Now;
                            Invoice.Modified_User = CurrentUserId;

                            PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                            Newlog.Created_Date = DateTime.Now;
                            Newlog.Created_User = CurrentUserId;
                            Newlog.PP_InvoiceStatusID_FK = Invoice.PP_InvoiceStatusID_FK;
                            Invoice.PPInvoiceHistorical.Add(Newlog);

                            _PPInvoiceRepository.Edit(Invoice);
                            _unitOfWork.Commit();
                        }
                    }
                }

                return Json(1);
            }
            catch { return Json(0); }
        }


        public ActionResult CancelAut(int Id)
        {
            try
            {
                PPInvoice Invoice = _PPInvoiceRepository.GetSingle(s => s.Id == Id);

                Invoice.PP_InvoiceStatusID_FK = 12;
                Invoice.Modified_Date = DateTime.Now;
                Invoice.Modified_User = CurrentUserId;

                PPInvoiceHistorical Newlog = new PPInvoiceHistorical();
                Newlog.Created_Date = DateTime.Now;
                Newlog.Created_User = CurrentUserId;
                Newlog.PP_InvoiceStatusID_FK = Invoice.PP_InvoiceStatusID_FK;
                Invoice.PPInvoiceHistorical.Add(Newlog);

                _PPInvoiceRepository.Edit(Invoice);
                _unitOfWork.Commit();

                return Json(1);
            }
            catch { return Json(0); }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DowLoadPDF(string InvoicesAut)
        {
            List<string> PDF = new List<string>();
            try
            {
                List<string> InvoicesAuts = InvoicesAut.Split(',').ToList();
                if (InvoicesAuts.Count() > 0)
                {
                    byte[] mergedPdf = null;

                    List<byte[]> pdf = new List<byte[]>();

                    foreach (var Ids in _PPInvoiceRepository.GetAll().Where(w => InvoicesAuts.Contains(w.Id + "")).OrderBy(o => o.Cat_ProviderId_FK))
                    {
                        List<PPInvoiceFile> InvoiceFileList = _PPInvoiceFileRepository.GetAll().Where(m => m.PP_InvoiceId_FK == Ids.Id && m.Name.Contains(".pdf")).ToList();

                        foreach (var InvoiceFile in InvoiceFileList)
                        {
                            if (InvoiceFile != null)
                            {

                                string FileDirect = "";

                                if (InvoiceFile.PPInvoice.FromPortalP)
                                {
                                    FileDirect = CurrentPortalPDic + InvoiceFile.PPInvoice.ProviderRFC + "/" + InvoiceFile.Name;
                                }
                                else
                                {
                                    FileDirect = CurrentPathFiles + CurrentCompanyId + "/PPortal/" + InvoiceFile.PPInvoice.ProviderRFC + "/" + InvoiceFile.Name;
                                }

                                if (System.IO.File.Exists(FileDirect) == true)
                                {
                                    PDF.Add(FileDirect);
                                }
                            }
                        }
                    }

                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (Document document = new Document())
                        {
                            using (PdfCopy copy = new PdfCopy(document, ms))
                            {
                                document.Open();
                                foreach (var file in PDF)
                                {
                                    try
                                    {
                                        using (var reader = new PdfReader(file))
                                        {
                                            copy.AddDocument(reader);
                                        }
                                    }
                                    catch (Exception e)
                                    {

                                    }
                                }
                                document.Close();
                            }
                        }
                        mergedPdf = ms.ToArray();
                        return File(mergedPdf, "application/pdf");
                    }
                }
            }
            catch (Exception e)
            {/* return Json(e.InnerException+" "+ e.StackTrace + " " + PDF);*/ }

            return Json(0);
        }
        #endregion

        #region Monex 
        public ActionResult Monex()
        {
            try
            {
                ViewBag.Bank = _BankRepository.GetAll().Where(w => w.Is_layout).ToList().Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1}", s.Name, s.Currency.Code),
                    Value = s.Id + ""
                }).ToList();
            }
            catch
            {
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Monex(MonexVM vm)
        {
            try
            {
                ViewBag.Bank = _BankRepository.GetAll().Where(w => w.Is_layout).ToList().Select(s => new SelectListItem
                {
                    Text = string.Format("{0} | {1}", s.Name, s.Currency.Code),
                    Value = s.Id + ""
                }).ToList();

                foreach (var i in _BankTransactionRepository.GetAll().Where(w => w.Cat_BankId_FK == vm.cmbBankId &&
                (w.Date_Bank >= vm.StartDate && w.Date_Bank <= DbFunctions.AddDays(vm.EndDate, 1)) &&
                w.Concilation == false &&
                !(w.PPTransactionInvoice.Any(s => s.PPInvoice.Provider.ProviderGroup.Select(g => g.Group.Code).Contains("OM"))) &&
                w.PPTransactionInvoice.Count != 0))
                {
                    switch (i.Bank.Cat_CurrencyId_FK)
                    {
                        case 1:
                            vm.MonexSPEIVM.Add(new MonexListVM(i, 1));
                            break;
                        case 2:
                            if (i.PPTransactionInvoice.Any(a => a.PPInvoice.Provider.Foreign))
                            {
                                vm.MonexTRANVM.Add(new MonexListVM(i, 3));
                            }
                            else
                            {
                                vm.MonexSPIDVM.Add(new MonexListVM(i, 2));
                            }
                            break;
                        case 3:
                            vm.MonexTRANVM.Add(new MonexListVM(i, 3));
                            break;
                    }
                }

            }
            catch (Exception e)
            {
            }
            return View(vm);
        }
        #endregion

        #region Helpers
        public static DateTime FirstDateOfWeek(int year, int weekOfYear, System.Globalization.CultureInfo ci)
        {
            DateTime jan1 = new DateTime(year, 1, 1);
            int daysOffset = (int)ci.DateTimeFormat.FirstDayOfWeek - (int)jan1.DayOfWeek;
            DateTime firstWeekDay = jan1.AddDays(daysOffset);
            int firstWeek = ci.Calendar.GetWeekOfYear(jan1, ci.DateTimeFormat.CalendarWeekRule, ci.DateTimeFormat.FirstDayOfWeek);
            if ((firstWeek <= 1 || firstWeek >= 52) && daysOffset >= -3)
            {
                weekOfYear -= 1;
            }
            return firstWeekDay.AddDays(weekOfYear * 7);
        }
        int numeroSemana(DateTime time)
        {
            DayOfWeek day = CultureInfo.InvariantCulture.Calendar.GetDayOfWeek(time);
            if (day >= DayOfWeek.Monday && day <= DayOfWeek.Wednesday)
            {
                time = time.AddDays(3);
            }
            return CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(time, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }
        #endregion



        #region POVEEDOR GASTOS


        public ActionResult ReportProviderExpense()
        {
            List<SelectListItem> Type = new List<SelectListItem>();
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.PurchaseOrder = 1;
            ICollection<ReportInvRec> InvoiceVM = new List<ReportInvRec>();
            string NameProv = "";
            try
            {
                DateTime Start = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime End = Start.AddMonths(1).AddDays(-1);

                var invoices = _PPInvoiceRepository.GetAll()
                    .Where(w => (w.InvoiceDate >= Start && w.InvoiceDate <= End)
                        && w.PP_InvoiceStatusID_FK != 9
                        && w.Pedimento == false
                        && w.TipoDeComprobante != "P"
                        //&& (w.Provider.Cat_Account_Expense_Id_FK == null)
                        && w.Cat_CompanyId_FK == CurrentCompanyId).ToList();


                foreach (var invoice in invoices)
                {
                    InvoiceVM.Add(new ReportInvRec(invoice, _SyncPOLRepository.GetAll()));
                }


                var purchaseOrders = _PurchaseOrderRepository.GetPurchaseOrders(Start, End, CurrentCompanyId, null, null, null, null, null, false, CurrentUserId).ToList();

                var PO = purchaseOrders.Where(x => (x.Received == null || x.Received == true) && x.Sys_PurchaseStatusId_FK != 4 && x.Sys_PurchaseStatusId_FK != 26 && x.PurchaseOrderItem.Any(b => !b.Hidden)
                && (x.PPInvoiceOC.Any(i => i.PPInvoice.Cat_TypeInvoiceId_FK != 1) || x.PPInvoiceOC == null || x.PPInvoiceOC.Count() == 0)).ToList();

                foreach (var order in PO)
                {
                    var report = new ReportInvRec
                    {
                        PO_FolioS = string.Format("{0}{1}", order.Company.CompanyStartFolio.PrefixPurchaseOrder, order.Folio),
                        PO_Date = order.Created_Date,
                        Prov_Name = order.Provider.Name,
                        Inv_Folio = null,
                        Inv_Total = order.Total,
                        Rec_Folio = null,
                        Rec_Date = null,
                        Rec_Total = 0,
                        PO_Total = order.Total,
                        OperationDate = order.Created_Date,
                        Observations = order.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations
                    };

                    InvoiceVM.Add(report);
                }

                var ValeDta = _ValesRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId
                  && (a.Created_Date >= Start && a.Created_Date <= End) && a.Status != (StatusVale.Canceled) && a.Status != (StatusVale.Rejected))
                     .AsNoTracking().ToList();


                foreach (var item in ValeDta)
                {

                    switch (item.ApplyTo)
                    {
                        case ValeApplyTo.PurchaseOrder:
                            NameProv = Resource.Provider + ": " + item.PurchaseOrder?.Provider?.Name;
                            break;
                        case ValeApplyTo.SaleOrder:
                            NameProv = Resource.Customer + ": " + item.PickingList?.Sale?.Customer?.Name;
                            break;
                        case ValeApplyTo.None:
                            break;
                    }

                    var report = new ReportInvRec
                    {
                        PO_FolioS = string.Format("{0}{1:D4}", item.Company.CompanyStartFolio.PrefixVoucher, item.Folio),
                        PO_Date = null,
                        Prov_Name = NameProv,
                        Inv_Folio = null,
                        Inv_Total = item.Ammount,
                        Rec_Folio = null,
                        Rec_Date = null,
                        Rec_Total = 0,
                        PO_Total = item.Ammount,
                        OperationDate = item.Created_Date,
                        Inv_Status = StatusText(item.Status),
                        Observations = item.Comments
                    };

                    InvoiceVM.Add(report);
                }

            }
            catch (Exception ex)
            {

            }
            ViewBag.cmbPurchaseOrder = cmbListPurchaseOrder;
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.ActionView = "/Finance/CXP/Index";
            return View(InvoiceVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReportProviderExpense(DateTime Start, DateTime End, int? cmbProviderId, int? cmbCurrencyId, int Product, int? cmbPurchaseOrder, int? cmbCustomerId)
        {
            List<SelectListItem> Type = new List<SelectListItem>();
            ICollection<ReportInvRec> InvoiceVM = new List<ReportInvRec>();
            string NameProv = "";
            ViewBag.Currency = _ComboBoxExtensions.GetCurrency(true);
            ViewBag.Provider = _ComboBoxExtensions.GetProvider(CurrentCompanyId, true, true);
            ViewBag.PurchaseOrder = cmbPurchaseOrder;
            //voy a crear una exten siuon pARA REDUCIR CODIGO
            try
            {
                if (cmbPurchaseOrder == 3)
                {
                    bool? ArticleService = null;
                    if (Product == 1)
                        ArticleService = true;
                    if (Product == 2)
                        ArticleService = false;
                    // Obtener órdenes de compra
                    var purchaseOrders = _PurchaseOrderRepository.GetPurchaseOrders(Start, End, CurrentCompanyId, cmbProviderId, null, null, null, null, false, CurrentUserId).ToList();

                    var PO = purchaseOrders.Where(x => x.Sys_PurchaseStatusId_FK != 4 && x.Sys_PurchaseStatusId_FK != 26 && x.PurchaseOrderItem.Any(b => !b.Hidden)
                     && (x.PPInvoiceOC.Any(i => i.PPInvoice.Cat_TypeInvoiceId_FK != 1) || x.PPInvoiceOC == null || x.PPInvoiceOC.Count() == 0)
                     && (cmbCurrencyId == null || x.Provider.Cat_CurrencyId_FK == cmbCurrencyId)
                     && (ArticleService == null || x.ArticleService == ArticleService)
                     && (x.Received == null || x.Received == true)
                   ).ToList();


                    foreach (var order in PO)
                    {
                        var report = new ReportInvRec
                        {
                            PO_FolioS = string.Format("{0}{1}", order.Company.CompanyStartFolio.PrefixPurchaseOrder, order.Folio),
                            PO_Date = order.Created_Date,
                            Prov_Name = order.Provider.Name,
                            Inv_Folio = null,
                            Inv_Total = order.Total,
                            Rec_Folio = null,
                            Rec_Date = null,
                            Rec_Total = 0,
                            PO_Total = order.Total,
                            OperationDate = order.Created_Date,
                            Observations = order.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations
                        };

                        InvoiceVM.Add(report);
                    }
                }
                if (cmbPurchaseOrder == 4)
                {
                    // Obtener Vales
                    var ValeDta = _ValesRepository.FindBy(a =>
                                                       a.Created_Date >= Start &&
                                                       a.Created_Date < DbFunctions.AddDays(End, 1) &&
                                                       a.Status != StatusVale.Canceled && a.Status != StatusVale.Rejected &&
                                                       a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                       (a.Cat_ProviderId_FK == cmbProviderId || cmbProviderId == null) &&
                                                       (cmbCustomerId == null || a.PickingList.Sale.Cat_CustomerId_FK == cmbCustomerId)
                                                       )
                                          .AsNoTracking();


                    foreach (var item in ValeDta)
                    {

                        switch (item.ApplyTo)
                        {
                            case ValeApplyTo.PurchaseOrder:
                                NameProv = Resource.Provider + ": " + item.PurchaseOrder?.Provider?.Name;
                                break;
                            case ValeApplyTo.SaleOrder:
                                NameProv = Resource.Customer + ": " + item.PickingList?.Sale?.Customer?.Name;
                                break;
                            case ValeApplyTo.None:
                                break;
                        }

                        var report = new ReportInvRec
                        {
                            PO_FolioS = string.Format("{0}{1:D4}", item.Company.CompanyStartFolio.PrefixVoucher, item.Folio),
                            PO_Date = null,
                            Prov_Name = NameProv,
                            Inv_Folio = null,
                            Inv_Total = item.Ammount,
                            Rec_Folio = null,
                            Rec_Date = null,
                            Rec_Total = 0,
                            PO_Total = item.Ammount,
                            OperationDate = item.Created_Date,
                            Inv_Status = StatusText(item.Status),
                            Observations = item.Comments
                        };

                        InvoiceVM.Add(report);
                    }

                }
                if (cmbPurchaseOrder == 0 || cmbPurchaseOrder == null)
                {
                    bool? ArticleService = null;
                    if (Product == 1)
                        ArticleService = true;
                    if (Product == 2)
                        ArticleService = false;
                    // Obtener órdenes de compra
                    var purchaseOrders = _PurchaseOrderRepository.GetPurchaseOrders(Start, End, CurrentCompanyId, cmbProviderId, null, null, null, null, false, CurrentUserId).ToList();


                    var PO = purchaseOrders.Where(x => x.Sys_PurchaseStatusId_FK != 4 && x.Sys_PurchaseStatusId_FK != 26 && x.PurchaseOrderItem.Any(b => !b.Hidden)
                      && (x.PPInvoiceOC.Any(i => i.PPInvoice.Cat_TypeInvoiceId_FK != 1) || x.PPInvoiceOC == null || x.PPInvoiceOC.Count() == 0)
                      && (cmbCurrencyId == null || x.Provider.Cat_CurrencyId_FK == cmbCurrencyId)
                      && (ArticleService == null || x.ArticleService == ArticleService)
                      && (x.Received == null || x.Received == true)
                    ).ToList();

                    foreach (var order in PO)
                    {
                        var report = new ReportInvRec
                        {
                            PO_FolioS = string.Format("{0}{1}", order.Company.CompanyStartFolio.PrefixPurchaseOrder, order.Folio),
                            PO_Date = order.Created_Date,
                            Prov_Name = order.Provider.Name,
                            Inv_Folio = null,
                            Inv_Total = order.Total,
                            Rec_Folio = null,
                            Rec_Date = null,
                            Rec_Total = 0,
                            PO_Total = order.Total,
                            OperationDate = order.Created_Date,
                            Observations = order.Quotation.RequisitionItem.FirstOrDefault().Requisition.Observations
                        };

                        InvoiceVM.Add(report);
                    }
                    // Obtener Vales
                    var ValeDta = _ValesRepository.FindBy(a =>
                                                      (a.Created_Date >= Start &&
                                                       a.Created_Date < DbFunctions.AddDays(End, 1)) &&
                                                       a.Cat_CompanyId_FK == CurrentCompanyId &&
                                                       (a.PurchaseOrder.Cat_ProviderId_FK == cmbProviderId || cmbProviderId == null) &&
                                                       (cmbCustomerId == null || a.PickingList.Sale.Cat_CustomerId_FK == cmbCustomerId)
                                                       )
                                          .AsNoTracking().ToList();


                    foreach (var item in ValeDta)
                    {

                        switch (item.ApplyTo)
                        {
                            case ValeApplyTo.PurchaseOrder:
                                NameProv = Resource.Provider + ": " + item.PurchaseOrder?.Provider?.Name;
                                break;
                            case ValeApplyTo.SaleOrder:
                                NameProv = Resource.Customer + ": " + item.PickingList?.Sale?.Customer?.Name;
                                break;
                            case ValeApplyTo.None:
                                break;
                        }

                        var report = new ReportInvRec
                        {
                            PO_FolioS = string.Format("{0}{1:D4}", item.Company.CompanyStartFolio.PrefixVoucher, item.Folio),
                            PO_Date = null,
                            Prov_Name = NameProv,
                            Inv_Folio = null,
                            Inv_Total = item.Ammount,
                            Rec_Folio = null,
                            Rec_Date = null,
                            Rec_Total = 0,
                            PO_Total = item.Ammount,
                            OperationDate = item.Created_Date,
                            Inv_Status = StatusText(item.Status),
                            Observations = item.Comments
                        };

                        InvoiceVM.Add(report);
                    }
                    var inv = _PPInvoiceRepository.GetAll()
                        .Where(w => (w.InvoiceDate >= Start && w.InvoiceDate <= End)
                        && w.Cat_CompanyId_FK == CurrentCompanyId
                        && w.PP_InvoiceStatusID_FK != 9
                        && w.TipoDeComprobante != "P"
                        //&& w.Cat_TypeInvoiceId_FK==1
                        && w.Pedimento == false
                        && ((Product == 1 && w.Complement == false && w.CreditNote == false && w.Tax == false && w.Advance == false && w.Third_Parties == false && w.Pedimento == false)
                        || (Product == 2 && w.Complement == true || w.CreditNote == true || w.Tax == true || w.Advance == true || w.Third_Parties == true || w.Pedimento == true)
                        || Product == 0)
                        && (w.Cat_ProviderId_FK == cmbProviderId || cmbProviderId == null)
                        && (w.Cat_CurrencyId_FK == cmbCurrencyId || cmbCurrencyId == null));

                    foreach (var i in inv)
                    {
                        InvoiceVM.Add(new ReportInvRec(i, _SyncPOLRepository.GetAll()));
                    }
                    ViewBag.PurchaseOrder = 1;
                }
                else
                {
                    var inv = _PPInvoiceRepository.GetAll()
                  .Where(w => (w.InvoiceDate >= Start && w.InvoiceDate <= End)
                  && w.Cat_CompanyId_FK == CurrentCompanyId
                  && w.PP_InvoiceStatusID_FK != 9
                  && w.TipoDeComprobante != "P"
                  && ((cmbPurchaseOrder == 1 && w.Cat_TypeInvoiceId_FK != 1 && w.PPInvoiceOC.Count == 0 && w.PP_InvoiceStatusID_FK != 9 && w.PP_InvoiceStatusID_FK != 13 && w.TipoDeComprobante != "P")
                  || (cmbPurchaseOrder == 2 && w.PPInvoiceOC.Count != 0 && w.PP_InvoiceStatusID_FK != 9 && w.PP_InvoiceStatusID_FK != 13 && w.TipoDeComprobante != "P"))
                  && ((Product == 1 && w.Complement == false && w.CreditNote == false && w.Tax == false && w.Advance == false && w.Third_Parties == false && w.Pedimento == false)
                  || (Product == 2 && w.Complement == true || w.CreditNote == true || w.Tax == true || w.Advance == true || w.Third_Parties == true || w.Pedimento == true)
                  || Product == 0)
                  && (w.Cat_ProviderId_FK == cmbProviderId || cmbProviderId == null)
                  && (w.Cat_CurrencyId_FK == cmbCurrencyId || cmbCurrencyId == null)
                   );

                    foreach (var i in inv)
                    {
                        InvoiceVM.Add(new ReportInvRec(i, _SyncPOLRepository.GetAll()));
                    }
                }



                //if (Product == 1)
                //    InvoiceVM = InvoiceVM.Where(w => w.Complement == false && w.CreditNote == false && w.Tax == false).ToList();
                //if (Product == 2)
                //    InvoiceVM = InvoiceVM.Where(w => (w.Complement == true || w.Tax == true) && w.CreditNote == false).ToList();
            }
            catch { }
            ViewBag.cmbPurchaseOrder = cmbListPurchaseOrder;
            ViewBag.Customer = _ComboBoxExtensions.GetCustomer(CurrentCompanyId, true);
            ViewBag.ActionView = "/Finance/CXP/Index";
            return View(InvoiceVM);
        }




        #endregion


        #region Private 
        private IEnumerable<SelectListItem> cmbListPurchaseOrder
        {
            get
            {
                //yield return new SelectListItem { Text = Resource.Full, Value = "0" };
                yield return new SelectListItem { Text = Resource.Invoice + " Sin OC", Value = "1" };
                yield return new SelectListItem { Text = Resource.Invoice + " Con OC", Value = "2" };
                yield return new SelectListItem { Text = "Solo " + Resource.PurchaseOrder, Value = "3" };
                yield return new SelectListItem { Text = "Vale ", Value = "4" };

            }
        }

        private string StatusText(StatusVale id)
        {
            switch (id)
            {
                case StatusVale.Created:
                    return Resource.Created;
                case StatusVale.Authorized:
                    return Resource.Authorized;
                case StatusVale.Rejected:
                    return Resource.Rejected;
                case StatusVale.Deposit:
                    return Resource.BankDeposit;
                case StatusVale.Canceled:
                    return Resource.Cancelled;
                default:
                    return "";
            }
        }
        #endregion


        public ActionResult SendEmailCPNotification(int Id)
        {
            try
            {
                _NotificationServices.PPInvoiceCPNotification(Id);
                return Json(1);
            }
            catch { return Json(0); }
        }
    }
}