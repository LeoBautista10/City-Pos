using ExcelDataReader;
using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Extensions.Bank;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Vale;
using ITNS.ERP.Services;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.ProviderP;
using ITNS.ERP.Web.ViewModels.Sync;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Bank.Controllers
{
    public class BankController : BaseController
    {
        #region Properties          
        private readonly IEntityBaseRepository<Model.Vales> _ValesRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<TypeTransaction> _TypeTransactionRepository;
        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CompanySystemAlteration> _CompanySystemAlterationRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<ManualPolicy> _ManualPolicyRepository;
        private readonly IEntityBaseRepository<PolicyItemTemplate> _PolicyItemTemplateRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Department> _DepartmentRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Kpi_CenterCostExp> _Kpi_CenterCostExp;
        private readonly IEntityBaseRepository<sp_GetBankSaldo> _sp_GetBankSaldo;
        private readonly IEntityBaseRepository<Pol_Diario> _Pol_Diario;
        private readonly PolicyService _IPolicyService;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;

        #endregion

        #region Constructor 
        public BankController(
            IEntityBaseRepository<Model.Vales> ValesRepository
            , IEntityBaseRepository<Model.Bank> BankRepository
            , IEntityBaseRepository<TypeTransaction> TypeTransactionRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<BankTransaction> BankTransactionRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<CompanySystemAlteration> CompanySystemAlterationRepository
            , IEntityBaseRepository<SyncPOL> SyncPOLRepository
            , IEntityBaseRepository<Account> AccountRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<ManualPolicy> ManualPolicyRepository
            , IEntityBaseRepository<PolicyItemTemplate> PolicyItemTemplateRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<Department> DepartmentRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Kpi_CenterCostExp> Kpi_CenterCostExp
            , IEntityBaseRepository<sp_GetBankSaldo> sp_GetBankSaldo
            , IEntityBaseRepository<Pol_Diario> Pol_Diario
            , IComboBox IComboBox
            , PolicyService IPolicyService
            , IUnitOfWork unitOfWork
            , INotificationServices NotificationServices
            ) : base(unitOfWork)
        {
            _Pol_Diario = Pol_Diario;
            _Kpi_CenterCostExp = Kpi_CenterCostExp;
            _UserRepository = UserRepository;
            _DepartmentRepository = DepartmentRepository;
            _ValesRepository = ValesRepository;
            _BankRepository = BankRepository;
            _TypeTransactionRepository = TypeTransactionRepository;
            _CompanyRepository = CompanyRepository;
            _BankTransactionRepository = BankTransactionRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _IPolicyService = IPolicyService;
            _AccountRepository = AccountRepository;
            _SyncPOLRepository = SyncPOLRepository;
            _CurrencyRepository = CurrencyRepository;
            _ManualPolicyRepository = ManualPolicyRepository;
            _PolicyItemTemplateRepository = PolicyItemTemplateRepository;
            _ParameterRepository = ParameterRepository;
            _IComboBox = IComboBox;
            _NotificationServices = NotificationServices;
            _CompanySystemAlterationRepository = CompanySystemAlterationRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _sp_GetBankSaldo = sp_GetBankSaldo;
        }
        #endregion

        #region Action

        public ActionResult Index()
        {
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<BankVM> Result = new List<BankVM>();
            try
            {
                foreach (var item in _BankRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && !a.Is_PettyCash).Where(w => w.Active == true))
                    Result.Add(new BankVM(item));

                string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                 + "; Busqueda ; Catalogo Banks;";
                Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");

            }
            catch (Exception e)
            { }

            ViewBag.Currency = _IComboBox.GetCurrency(true);

            return View(Result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int? CurrencyId, bool Active)
        {


            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Detail";

            ICollection<BankVM> Result = new List<BankVM>();
            try
            {
                foreach (var item in _BankRepository.GetBanks(CurrentCompanyId, CurrencyId, false).Where(w => w.Active == Active))
                    Result.Add(new BankVM(item));
            }
            catch { }

            ViewBag.Currency = _IComboBox.GetCurrency(true);

            return View(Result);
        }

        public ActionResult Create()
        {
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Title = Resource.Add + " " + Resource.Bank;
            ViewBag.Action = "Create";


            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            var vm = new BankVM
            {
                AutogenerateCode = ViewBag.AutogenerateFolio = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Banks
            };
            return View("Bank", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BankVM vm)
        {
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                if (vm.AccountNumber != null)
                    if (_BankRepository.AcccountExists(vm.AccountNumber, null, CurrentCompanyId))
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
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.Title = Resource.Add + " " + Resource.Bank;
            ViewBag.Action = "Create";

            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.AutogenerateFolio = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Banks;

            return View("Bank", vm);
        }

        public ActionResult Edit(int Id)
        {
            BankVM vm = new BankVM();
            try
            {
                var Bank = _BankRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId && !a.Is_PettyCash).FirstOrDefault();
                if (Bank == null)
                    return RedirectToAction("Index");

                vm = new BankVM(Bank);
            }
            catch { return RedirectToAction("Index"); }

            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Edit + " " + Resource.Bank + ":" + vm.Name;
            ViewBag.Action = "Edit";

            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.AutogenerateFolio = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Banks;
            return View("Bank", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BankVM vm)
        {
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Edit";

            try
            {
                var Bank = _BankRepository.FindBy(a => a.Id == vm.Id && a.Cat_CompanyId_FK == CurrentCompanyId && !a.Is_PettyCash).FirstOrDefault();
                if (Bank == null)
                    ModelState.AddModelError("", Resource.AnUnexpectedError);

                if (vm.AccountNumber != null)
                    if (_BankRepository.AcccountExists(Bank.AccountNumber, Bank.Id, CurrentCompanyId))
                        ModelState.AddModelError("AccountNumber", Resource.CodeExists);

                if (!Bank.Company.CompanySystemAlteration.AutogenerateFolio_Banks)
                    if (_BankRepository.BankFolioExists(vm.Code, Bank.Id, CurrentCompanyId))
                        ModelState.AddModelError("Code", Resource.CodeExists);

                if (ModelState.IsValid)
                {
                    Bank.UpdateBank(vm, CurrentUserId, false);
                    _unitOfWork.Commit();

                    return RedirectToAction("Index");
                }
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.Edit + " " + Resource.Bank + ":" + vm.Name;
            ViewBag.Action = "Edit";

            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Country = _IComboBox.GetCountry(true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.AutogenerateFolio = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Banks;
            return View("Bank", vm);
        }

        #region Transactions banks
        public ActionResult Transaction(int Id)
        {
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ViewBag.DateStart = DateStart;
            BankTransactionVM vm = new BankTransactionVM();
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Edit";

            ViewBag.Title = Resource.AddTransaction + " " + Resource.Bank + ":" + vm.Name;
            ViewBag.Action = "Transaction";

            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccountCC(CurrentCompanyId, true, true);
            //ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true).ToList();
            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            ViewBag.Template = _IComboBox.GetPolicyTemplate(CurrentCompanyId);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true).Where(w => w.Value != Id + "");
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.BK_CenterCost = User.IsInRole("BK_CenterCost");
            ViewBag.Pol_diario = _IComboBox.GetPolDiario(CurrentCompanyId, true);
            ViewBag.PoliciesDiario = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PoliciesDiario;

            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
                var ManualBank = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.ManualInvoiceBankId_FK ?? 0;
                if (ManualBank == Id)
                {
                    ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true, true);
                }

                if (Period != 0)
                    ViewBag.DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);

                Model.Bank Bank = _BankRepository.FindBy(a => a.Id == Id && a.Cat_CompanyId_FK == CurrentCompanyId && !a.Is_PettyCash).FirstOrDefault();
                if (Bank == null)
                    return RedirectToAction("Index");

                vm = new BankTransactionVM(Bank, PrefixBankTran, true);
                vm.PolicyVM = new PolicyVM();

                Account Account = _AccountRepository.GetSingle(m => m.Id == Bank.Cat_AccountId_FK);
                string CuentaContable = string.Format("{0}{1}{2}{3}"
                , Account.Position1
                , Account.Position2
                , Account.Position3
                , Account.Position4
                );

                PolicyItemVM PI = new PolicyItemVM()
                {
                    Account = CuentaContable,
                    AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description)

                };
                vm.ExchangeRate = Bank.Currency.ExchangeRate;
                vm.PolicyVM.PolicyItems = new List<PolicyItemVM>();
                vm.PolicyVM.PolicyItems.Add(PI);

            }
            catch { return RedirectToAction("Index"); }



            return View("Transaction", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Transaction(BankTransactionVM vm)
        {
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Edit";
            //ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true).Where(w => w.Value != vm.BankId.Value + "");
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Edit";
            ViewBag.Title = Resource.AddTransaction + " " + Resource.Bank + ":" + vm.Name;
            ViewBag.Action = "Transaction";
            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            ViewBag.Template = _IComboBox.GetPolicyTemplate(CurrentCompanyId);
            ViewBag.BK_CenterCost = User.IsInRole("BK_CenterCost");
            ViewBag.Pol_diario = _IComboBox.GetPolDiario(CurrentCompanyId, true);
            ViewBag.PoliciesDiario = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PoliciesDiario;

            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccountCC(CurrentCompanyId, true, true);

            Account ChargeAccountId = new Account(), SubscriptionAccountId = new Account();
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            string Period = _ParameterRepository.GetParameter("SyncPol", "Period");

            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ViewBag.DateStart = DateStart;
            Company Com = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration);
            var PeriodInt = Com.CompanySystemAlteration.PeriodMonth;
            var ManualBank = Com.CompanySystemAlteration.ManualInvoiceBankId_FK ?? 0;
            if (ManualBank == vm.BankId)
            {
                ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true, true);
            }

            if (PeriodInt != 0)
                ViewBag.DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(PeriodInt.Value * -1);

            try
            {
                var Bank = _BankRepository.FindBy(a => a.Id == vm.BankId && a.Cat_CompanyId_FK == CurrentCompanyId && !a.Is_PettyCash).FirstOrDefault();
                var TTransaction = _TypeTransactionRepository.GetSingle(s => s.Id == vm.TypeTransactionId);

                if (ViewBag.PoliciesDiario)
                {
                    if (vm.Pol_diarioId == null)
                        ModelState.AddModelError("Pol_diarioId", Resource.Required);
                }

                if (TTransaction != null)
                {
                    if (Period == "1")
                    {
                        DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                        if (Convert.ToDateTime(vm.DateBank) < StartDate)
                            ModelState.AddModelError("DateBank", Resource.ErrorPeriod);
                    }


                    if (TTransaction.Code == "VAL" || TTransaction.Code == "ANT" || TTransaction.Code == "TRA" || TTransaction.Code == "RET")
                    {
                        if (Bank.Balance < vm.Deposit)
                        {
                            ModelState.AddModelError("Deposit", "No tiene saldo para retirar");
                        }
                    }

                    if (Com.CompanySystemAlteration.Branch)
                    {
                        if (vm.FilePDF == null)
                        {
                            ModelState.AddModelError("FilePDF", Resource.Required);
                        }
                    }

                    if (TTransaction.Code == "VAL")
                    {
                        if (vm.ValeId == null)
                        {
                            ModelState.AddModelError("ValeId", Resource.Required);
                        }
                    }

                    if (TTransaction.Code == "ANT")
                    {
                        if (vm.ProviderId == null)
                        {
                            ModelState.AddModelError("ProviderId", Resource.Required);
                        }
                        if (vm.PurchaseOrderId == null && Com.CompanySystemAlteration.BK_ProviderOCAdvance)
                        {
                            ModelState.AddModelError("PurchaseOrderId", Resource.Required);
                        }
                        if (vm.FilePDF == null)
                        {
                            ModelState.AddModelError("FilePDF", Resource.Required);
                        }
                        if (_CompanySystemAlterationRepository.GetSingle(s => s.Cat_CompanyId_FK == CurrentCompanyId).GeneratePolicies)
                        {
                            if (vm.PolicyVM.PolicyItems.Count() <= 1 && TTransaction.Code == "ANT")
                            {
                                ModelState.AddModelError("", Resource.Policy + " " + Resource.Required);
                            }
                        }
                    }
                    if (TTransaction.Code != "TRA" && TTransaction.Code != "CVD")
                    {
                        if (TTransaction.Code != "CH")
                        {
                            if (TTransaction != null)
                            {
                                if (vm.Deposit != null && vm.Deposit != 0 && TTransaction.Deposit == false)
                                {
                                    if (vm.BalanceBank == 0 || vm.Deposit > vm.BalanceBank)
                                    {
                                        ModelState.AddModelError("BalanceBank", Resource.BankErrorSaldo);
                                    }
                                }
                            }
                            if (ModelState.IsValid)
                            {
                                BankTransaction NewBT = new BankTransaction();
                                NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                                if (TTransaction.Deposit == true)
                                {
                                    ChargeAccountId = _AccountRepository.GetSingle(s => s.Id == Bank.Cat_AccountId_FK);
                                    Bank.Balance = Bank.Balance + vm.Deposit.Value;
                                    vm.Withdraw = 0;
                                }
                                else if (TTransaction.Deposit == false)
                                {
                                    ChargeAccountId = _AccountRepository.GetSingle(s => s.Id == Bank.Cat_AccountId_FK);
                                    Bank.Balance = Bank.Balance - vm.Deposit.Value;
                                    vm.Withdraw = vm.Deposit;
                                    vm.Deposit = 0;
                                }

                                if (vm.FilePDF != null)
                                {

                                    int fileSize = vm.FilePDF.ContentLength;
                                    string fileName = vm.FilePDF.FileName;
                                    string mimeType = vm.FilePDF.ContentType;
                                    System.IO.Stream fileStream = vm.FilePDF.InputStream;


                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + Bank.Id + @"\" + NewBT.Folio + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    vm.FilePDF.SaveAs(FileDirect + fileName);

                                    Bank_File NewFiles = new Bank_File();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewFiles.Comment = fileName;
                                    NewBT.Bank_File.Add(NewFiles);
                                }

                                NewBT.UpdateBankTransaction(vm, CurrentUserId, true);
                                NewBT.Balance = Bank.Balance;
                                NewBT.ExchangeRate = vm.ExchangeRate;
                                Bank.BankTransaction.Add(NewBT);

                                if (vm.ValeId != null && TTransaction.Code == "VAL")
                                {
                                    var v = _ValesRepository.GetSingle(s => s.Id == vm.ValeId);
                                    v.Status = Model.System.enums.Vale.StatusVale.Deposit;
                                    v.Modified_Date = DateTime.Now;
                                    v.Modified_User = CurrentUserId;
                                    _ValesRepository.Edit(v);
                                }


                                _unitOfWork.Commit();

                                if (vm.PolicyVM.PolicyItems.Sum(s => s.Ammount1) == vm.PolicyVM.PolicyItems.Sum(s => s.Ammount2))
                                {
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
                                    string ChargeAccount = _IPolicyService._Helpers.GetAccountString(ChargeAccountId.Id); // pendiente definir cuenta contable


                                    Policy Policy = new Policy();
                                    Policy.Account = ChargeAccount;
                                    Policy.Concept = vm.Concept + " | Folio transacción: " + NewBT.Folio;
                                    Policy.PolicyType = NewBT.TypeTransaction.Deposit ? 1 : 2;
                                    if (TTransaction.Code == "PLA")
                                        Policy.Sys_PolicyProcessTypeId_FK = 610;
                                    else
                                        Policy.Sys_PolicyProcessTypeId_FK = 250;
                                    Policy.OriginalDate = NewBT.Date_Bank;

                                    var Diario = _Pol_Diario.GetSingle(s => s.Cat_CompanyId_FK == CurrentCompanyId && s.Id == vm.Pol_diarioId);
                                    string BankAccount = _IPolicyService._Helpers.GetAccountString(Bank.Cat_AccountId_FK);
                                    List<PolicyItem> PolicyItems = new List<PolicyItem>();
                                    foreach (PolicyItemVM PolicyItemVM in vm.PolicyVM.PolicyItems)
                                    {
                                        PolicyItems.Add(new PolicyItem
                                        {
                                            Account = PolicyItemVM.Account,
                                            Concept = PolicyItemVM.Concept == null ? Policy.Concept : PolicyItemVM.Concept,
                                            MovementType = PolicyItemVM.MovementType,
                                            Ammount = PolicyItemVM.MovementType == 1 ? PolicyItemVM.Ammount1 : PolicyItemVM.Ammount2,
                                            DETDIARIO = PolicyItemVM.Account == BankAccount ? Diario?.Code : ""

                                        });
                                    }
                                    Policy.PolicyItems = PolicyItems;

                                    int newId = _IPolicyService._Helpers.CreatePolicyWhitTemplate(CurrentCompanyId, Policy, NewBT.Id);

                                    if (newId != 0 && TTransaction.Code == "RET")
                                    {
                                        var pol = _SyncPOLRepository.GetSingle(a => a.Id == newId);
                                        if (vm.CC != null)
                                        {
                                            foreach (var i in vm.CC)
                                            {
                                                Kpi_CenterCostExp WD = new Kpi_CenterCostExp();
                                                WD.Date = vm.DateBank;
                                                WD.BK_BankTransactionId_FK = NewBT.Id;
                                                WD.Cat_DepId_FK = i.CostCenterId;
                                                WD.Cat_AccountId_FK = i.IdCuentaContable;
                                                WD.CenterCost = i.CostCenter;
                                                WD.UserId_FK = i.UserId == 0 ? null : i.UserId;
                                                WD.Total = i.Expenses;
                                                WD.PolicyFolio = pol.Folio + "";
                                                WD.Comment = i.Comments;
                                                WD.Created_Date = DateTime.Now;
                                                WD.Created_User = CurrentUserId;
                                                _Kpi_CenterCostExp.Add(WD);
                                            }
                                            _unitOfWork.Commit();
                                        }
                                    }
                                    #endregion
                                }
                                return RedirectToAction("CPDetail", new { Id = NewBT.Id });

                            }
                        }
                        else
                        {
                            if (ModelState.IsValid)
                            {
                                BankTransaction NewBT = new BankTransaction();
                                NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                                if (TTransaction.Deposit == true)
                                {
                                    ChargeAccountId = _AccountRepository.GetSingle(s => s.Id == Bank.Cat_AccountId_FK);
                                    vm.Withdraw = 0;
                                }
                                else if (TTransaction.Deposit == false)
                                {
                                    ChargeAccountId = _AccountRepository.GetSingle(s => s.Id == Bank.Cat_AccountId_FK);
                                    vm.Withdraw = vm.Deposit;
                                    vm.Deposit = 0;
                                }

                                NewBT.UpdateBankTransaction(vm, CurrentUserId, true);
                                NewBT.Balance = Bank.Balance;
                                NewBT.ExchangeRate = vm.ExchangeRate;


                                if (vm.FilePDF != null)
                                {

                                    int fileSize = vm.FilePDF.ContentLength;
                                    string fileName = vm.FilePDF.FileName;
                                    string mimeType = vm.FilePDF.ContentType;
                                    System.IO.Stream fileStream = vm.FilePDF.InputStream;


                                    string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + Bank.Id + @"\" + NewBT.Folio + @"\";

                                    if (!Directory.Exists(FileDirect))
                                    {
                                        Directory.CreateDirectory(FileDirect);
                                    }

                                    vm.FilePDF.SaveAs(FileDirect + fileName);

                                    Bank_File NewFiles = new Bank_File();
                                    NewFiles.Created_User = CurrentUserId;
                                    NewFiles.Created_Date = DateTime.Now;
                                    NewFiles.Name = fileName;
                                    NewFiles.Comment = fileName;
                                    NewBT.Bank_File.Add(NewFiles);
                                }

                                if (vm.ValeId != null && TTransaction.Code == "VAL")
                                {
                                    var v = _ValesRepository.GetSingle(s => s.Id == vm.ValeId);
                                    v.Status = Model.System.enums.Vale.StatusVale.Deposit;
                                    v.Modified_Date = DateTime.Now;
                                    v.Modified_User = CurrentUserId;
                                    _ValesRepository.Edit(v);
                                }

                                Bank.BankTransaction.Add(NewBT);
                                _unitOfWork.Commit();

                                int Sys_PolicyProcessTypeId_FK = 260;
                                _IPolicyService.CreatePolicy(Sys_PolicyProcessTypeId_FK, NewBT.Id, CurrentCompanyId);

                                return RedirectToAction("CPDetail", new { Id = NewBT.Id });
                            }

                        }
                    }
                    else
                    {
                        if (ModelState.IsValid)
                        {
                            var BankDes = _BankRepository.FindBy(a => a.Id == vm.BankDesId).FirstOrDefault();
                            decimal Monto = vm.Deposit.Value * (Bank.Currency.ExchangeRate == 1 ? 1 : vm.ExchangeRate) / (BankDes.Currency.ExchangeRate != 1 ? vm.ExchangeRate : BankDes.Currency.ExchangeRate);

                            if (TTransaction.Code == "CVD")
                            {
                                Monto = vm.CVD_TOTAL;
                            }

                            #region Deposito
                            BankTransaction NewBT = new BankTransaction();
                            NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                            ChargeAccountId = _AccountRepository.GetSingle(s => s.Id == BankDes.Cat_AccountId_FK);
                            BankDes.Balance = BankDes.Balance + Monto;
                            NewBT.ExchangeRate = vm.ExchangeRate;
                            NewBT.UpdateBankTransaction(vm, CurrentUserId, true);
                            NewBT.Deposit = Monto;
                            NewBT.Balance = BankDes.Balance;
                            BankDes.BankTransaction.Add(NewBT);
                            _unitOfWork.Commit();
                            int IdDestino = NewBT.Id;
                            #endregion

                            #region Retiro 
                            NewBT = new BankTransaction();
                            NewBT.Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                            SubscriptionAccountId = _AccountRepository.GetSingle(s => s.Id == Bank.Cat_AccountId_FK);

                            Bank.Balance = Bank.Balance - vm.Deposit.Value;
                            vm.Withdraw = vm.Deposit;
                            NewBT.UpdateBankTransaction(vm, CurrentUserId, true);
                            NewBT.ExchangeRate = vm.ExchangeRate;
                            NewBT.Deposit = 0;
                            NewBT.Balance = Bank.Balance;
                            NewBT.Cat_BankDesId_FK = BankDes.Id;
                            NewBT.BankTrasactionDestinationId_FK = IdDestino;
                            Bank.BankTransaction.Add(NewBT);
                            if (vm.ValeId != null && TTransaction.Code == "VAL")
                            {
                                var v = _ValesRepository.GetSingle(s => s.Id == vm.ValeId);
                                v.Status = Model.System.enums.Vale.StatusVale.Deposit;
                                v.Modified_Date = DateTime.Now;
                                v.Modified_User = CurrentUserId;
                                _ValesRepository.Edit(v);
                            }

                            _unitOfWork.Commit();
                            #endregion 

                            if (vm.FilePDF != null)
                            {

                                int fileSize = vm.FilePDF.ContentLength;
                                string fileName = vm.FilePDF.FileName;
                                string mimeType = vm.FilePDF.ContentType;
                                System.IO.Stream fileStream = vm.FilePDF.InputStream;


                                string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\BK\" + Bank.Id + @"\" + NewBT.Folio + @"\";

                                if (!Directory.Exists(FileDirect))
                                {
                                    Directory.CreateDirectory(FileDirect);
                                }

                                vm.FilePDF.SaveAs(FileDirect + fileName);

                                Bank_File NewFiles = new Bank_File();
                                NewFiles.Created_User = CurrentUserId;
                                NewFiles.Created_Date = DateTime.Now;
                                NewFiles.Name = fileName;
                                NewFiles.Comment = fileName;
                                NewBT.Bank_File.Add(NewFiles);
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
                            decimal Ammount = 0;

                            if (Bank.Currency.ExchangeRate == 1 && BankDes.Currency.ExchangeRate == 1)
                            {
                                Ammount = (NewBT.Deposit + NewBT.Withdraw);
                            }
                            else if (Bank.Currency.ExchangeRate != 1 && BankDes.Currency.ExchangeRate != 1)
                            {
                                Ammount = (NewBT.Deposit + NewBT.Withdraw) * vm.ExchangeRate;
                            }
                            else if (BankDes.Currency.ExchangeRate == 1)
                            {
                                Ammount = (NewBT.Deposit + NewBT.Withdraw) * vm.ExchangeRate;
                            }
                            else
                            {
                                Ammount = (NewBT.Deposit + NewBT.Withdraw) / vm.ExchangeRate;
                            }

                            int Sys_PolicyProcessTypeId_FK = 240;
                            if (TTransaction.Code == "CVD")
                            {
                                Sys_PolicyProcessTypeId_FK = 270;
                            }

                            if (Ammount > 0)
                            {
                                int newId = _IPolicyService.CreatePolicy(Sys_PolicyProcessTypeId_FK, NewBT.Id, CurrentCompanyId);


                            }


                            #endregion

                            return RedirectToAction("CPDetail", new { Id = NewBT.Id });
                        }
                    }
                }
            }
            catch
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            return View("Transaction", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePolicy(BankTransactionVM vm, int? deleteItem)
        {
            DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ViewBag.DateStart = DateStart;
            bool result = false;
            ModelState.Clear();

            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.PolicyType = _IComboBox.GetPolicyType(true);
            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.Provider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.Customer = _IComboBox.GetCustomer(CurrentCompanyId, true);
            ViewBag.Result = result;
            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.Template = _IComboBox.GetPolicyTemplate(CurrentCompanyId);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            ViewBag.BK_CenterCost = User.IsInRole("BK_CenterCost");
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.Pol_diario = _IComboBox.GetPolDiario(CurrentCompanyId, true);
            ViewBag.PoliciesDiario = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PoliciesDiario;
            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;
                var ManualBank = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.ManualInvoiceBankId_FK ?? 0;
                if (ManualBank == vm.BankId)
                {
                    ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true, true);
                }

                if (Period != 0)
                    ViewBag.DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);

                if (vm.TypeTransactionId != 5)
                {
                    if (deleteItem != null)
                    {
                        vm.PolicyVM.PolicyItems.RemoveAt(deleteItem.Value);
                    }
                    else
                    {

                        var items = vm.PolicyVM.PolicyItems;
                        vm.PolicyVM.PolicyItems = null;
                        vm.PolicyVM.PolicyItems = items;

                        int c0 = Convert.ToInt32(vm.PolicyVM.Account);
                        Account Account = _AccountRepository.GetSingle(m => m.Id == c0);
                        string CuentaContable = string.Format("{0}{1}{2}{3}"
                        , Account.Position1
                        , Account.Position2
                        , Account.Position3
                        , Account.Position4
                        );

                        decimal ImporteCargo = Convert.ToDecimal(vm.PolicyVM.Ammount);
                        decimal ImporteAbono = Convert.ToDecimal(vm.PolicyVM.Ammount2);
                        int TipoMovimiento = ImporteCargo > ImporteAbono ? 1 : 2;


                        PolicyItemVM PolicyItem = new PolicyItemVM
                        {
                            Id = vm.PolicyVM.PolicyItems == null ? 1 : vm.PolicyVM.PolicyItems.Count() + 1,
                            Account = CuentaContable,
                            AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description),
                            Ammount = TipoMovimiento == 1 ? ImporteCargo : ImporteAbono,
                            Ammount1 = ImporteCargo,
                            Ammount2 = ImporteAbono,
                            Concept = vm.PolicyVM.Concept2,
                            MovementType = TipoMovimiento
                        };

                        if (vm.PolicyVM.PolicyItems == null)
                            vm.PolicyVM.PolicyItems = new List<PolicyItemVM>();

                        vm.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItem));
                    }
                }
                else
                {
                    if (vm.TemplateId != null)
                    {
                        List<PolicyItemTemplate> PT = _PolicyItemTemplateRepository.GetAll()
                            .Where(w => w.Pol_PolicyTemplateId_FK == vm.TemplateId.Value).ToList();

                        vm.PolicyVM.PolicyItems = new List<PolicyItemVM>();

                        Model.Bank Bank = _BankRepository.FindBy(a => a.Id == vm.BankId).FirstOrDefault();
                        if (Bank == null)
                            return RedirectToAction("Index");

                        vm.PolicyVM = new PolicyVM();

                        Account Account = _AccountRepository.GetSingle(m => m.Id == Bank.Cat_AccountId_FK);
                        string CuentaContable = string.Format("{0}{1}{2}{3}"
                        , Account.Position1
                        , Account.Position2
                        , Account.Position3
                        , Account.Position4
                        );

                        PolicyItemVM PI = new PolicyItemVM()
                        {
                            Account = CuentaContable,
                            AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description)
                        };

                        PI.Ammount2 = decimal.Round((vm.Deposit == null ? 0 : vm.Deposit.Value) * vm.ExchangeRate, 2);
                        PI.Ammount1 = 0;
                        PI.MovementType = 2;

                        decimal PerceAbono = PT.Where(w => w.Type == 1).Sum(s => s.Percent) - PT.Where(w => w.Type == 2).Sum(s => s.Percent);
                        decimal Total = PI.Ammount2 * PT.Where(w => w.Type == 1).Sum(s => s.Percent) / PerceAbono;

                        vm.ExchangeRate = Bank.Currency.ExchangeRate;
                        vm.PolicyVM.PolicyItems = new List<PolicyItemVM>();
                        vm.PolicyVM.PolicyItems.Add(PI);

                        foreach (var TI in PT)
                        {
                            int c0 = Convert.ToInt32(TI.Cat_AccountId_FK);
                            Account = _AccountRepository.GetSingle(m => m.Id == c0);
                            CuentaContable = string.Format("{0}{1}{2}{3}"
                          , Account.Position1
                          , Account.Position2
                          , Account.Position3
                          , Account.Position4
                          );

                            decimal subtotal = ((Total/*vm.Deposit == null ? 0 : vm.Deposit.Value*/) * vm.ExchangeRate) / (decimal)1.16;
                            subtotal = decimal.Round(subtotal, 2, MidpointRounding.AwayFromZero);
                            decimal ImporteCargo = subtotal * (TI.Percent / 100);
                            ImporteCargo = decimal.Round(ImporteCargo, 2, MidpointRounding.AwayFromZero);
                            int TipoMovimiento = TI.Type;

                            if (TI.Type == 1)
                            {
                                PolicyItemVM PolicyItem = new PolicyItemVM
                                {
                                    Id = vm.PolicyVM.PolicyItems == null ? 1 : vm.PolicyVM.PolicyItems.Count() + 1,
                                    Account = CuentaContable,
                                    AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description),
                                    Ammount = ImporteCargo,
                                    Ammount1 = ImporteCargo,
                                    Ammount2 = 0,
                                    Concept = vm.PolicyVM.Concept2,
                                    MovementType = TipoMovimiento
                                };
                                vm.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItem));
                            }
                            else
                            {
                                PolicyItemVM PolicyItem = new PolicyItemVM
                                {
                                    Id = vm.PolicyVM.PolicyItems == null ? 1 : vm.PolicyVM.PolicyItems.Count() + 1,
                                    Account = CuentaContable,
                                    AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description),
                                    Ammount = ImporteCargo,
                                    Ammount1 = 0,
                                    Ammount2 = ImporteCargo,
                                    Concept = vm.PolicyVM.Concept2,
                                    MovementType = TipoMovimiento
                                };
                                vm.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItem));
                            }

                        }

                        decimal Dif = vm.PolicyVM.PolicyItems.Sum(s => s.Ammount2) - vm.PolicyVM.PolicyItems.Sum(s => s.Ammount1);
                        vm.PolicyVM.PolicyItems.Where(s => s.Ammount1 != 0).FirstOrDefault().Ammount1 += Dif;
                    }
                }
            }
            catch { }

            vm.PolicyVM.Ammount = 0;
            vm.PolicyVM.Ammount2 = 0;
            vm.PolicyVM.Concept2 = "";
            vm.PolicyVM.Account = "";


            return View("Transaction", vm);
        }

        public ActionResult TransactionDetail(int Id)
        {
            List<BankTransactionVM> BankTran = new List<BankTransactionVM>();
            string BankName = "";
            decimal BankBalance = 0;
            DateTime DateStart = DateTime.Now.AddMonths(-3);
            DateTime DateEnd = DateTime.Now.AddDays(1);
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            try
            {
                var BankTList = _BankRepository.FindBy(a => a.Id == Id)
                    .SelectMany(s => s.BankTransaction)
                    .Where(w => w.Date_Bank.Value >= DateStart && w.Date_Bank.Value <= DateEnd)
                    .OrderBy(o => o.Date_Bank).ToList();

                foreach (var bt in BankTList)
                {
                    BankName = bt.Bank.Name;
                    BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                }

                BankBalance = _BankRepository.GetSingle(s => s.Id == Id).Balance;

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.BankBalance = BankBalance;
            ViewBag.BankId = Id;
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.Title = Resource.BankTran + " " + Resource.Bank + " " + BankName;
            ViewBag.Action = "TransactionDetail";

            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            return View("TransactionDetail", BankTran);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TransactionDetail(int BankId, int? TypeTransactionId, DateTime StartDate, DateTime EndDate)
        {
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Detail";
            decimal BankBalance = 0;
            List<BankTransactionVM> BankTran = new List<BankTransactionVM>();
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            string BankName = "";
            DateTime DateEnd = EndDate.AddDays(1).AddMinutes(-1);
            try
            {
                //DateTime EndDateD = EndDate.AddDays(1);
                var BankTList = _BankRepository.FindBy(a => a.Id == BankId)
                    .SelectMany(s => s.BankTransaction)
                    .Where(w => (w.Cat_TypeTransactionId_FK == TypeTransactionId || TypeTransactionId == null)
                    && (w.Date_Bank.Value >= StartDate && w.Date_Bank.Value <= DateEnd))
                    .OrderBy(o => o.Date_Bank).ToList();

                foreach (var bt in BankTList)
                {
                    BankName = bt.Bank.Name;
                    BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                }
                BankBalance = _BankRepository.GetSingle(s => s.Id == BankId).Balance;
            }
            catch (Exception e)
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            ViewBag.BankBalance = BankBalance;
            ViewBag.BankId = BankId;
            ViewBag.Title = Resource.AddTransaction + " " + Resource.Bank + ":" + BankName;
            ViewBag.Action = "TransactionDetail";

            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            return View("TransactionDetail", BankTran);
        }

        public ActionResult CPDetail(int Id)
        {
            BankTranDetailVM DetailBT = new BankTranDetailVM();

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
                    if (DetailBT.BT.CXP == true)
                    {
                        item = _SyncPOLRepository.GetSingle(a => (a.Sys_PolicyProcessTypeId_FK == 230 || a.Sys_PolicyProcessTypeId_FK == 231 || a.Sys_PolicyProcessTypeId_FK == 232 || a.Sys_PolicyProcessTypeId_FK == 234)
                                 && a.ReferenceId == Id, a => a.SyncPOLDetail);
                    }
                    else if (DetailBT.BT.CXP == true && DetailBT.BT.Tax == true)
                    {
                        ManualPolicy M = _ManualPolicyRepository.GetSingle(s => s.OriginalReferenceId == Id);
                        if (M != null)
                            item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == M.Sys_PolicyProcessTypeId_FK
                                    && a.ReferenceId == M.OriginalReferenceId, a => a.SyncPOLDetail);
                    }
                }
                else if (BankT.TransactionInvoice.Count != 0)
                {
                    item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == 190 && a.ReferenceId == Id, a => a.SyncPOLDetail);

                    if (item != null)
                        DetailBT.Pol = new SyncPOLVM(item);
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
                            item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == 610
                                    && a.ReferenceId == Id, a => a.SyncPOLDetail);
                    }
                    else if (BankT.TypeTransaction.Code == "CVD")
                    {
                        item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == 270
                                && a.ReferenceId == Id, a => a.SyncPOLDetail);
                    }
                    else if (BankT.TypeTransaction.Code != "TRA")
                    {

                        ManualPolicy M = _ManualPolicyRepository.GetSingle(s => s.OriginalReferenceId == Id);
                        if (M != null)
                            item = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == M.Sys_PolicyProcessTypeId_FK
                                    && a.ReferenceId == M.OriginalReferenceId, a => a.SyncPOLDetail);
                        else
                            item = _SyncPOLRepository.GetSingle(a => (a.Sys_PolicyProcessTypeId_FK == 250 || a.Sys_PolicyProcessTypeId_FK == 234 || a.Sys_PolicyProcessTypeId_FK == 233)
                                    && a.ReferenceId == Id, a => a.SyncPOLDetail);
                    }
                    else
                    {
                        if (BankT.BankTransactionDestinations.Count() != 0)
                        {
                            int IdO = BankT.BankTransactionDestinations.FirstOrDefault().Id;
                            item = _SyncPOLRepository.GetSingle(a => (a.Sys_PolicyProcessTypeId_FK == 240 || a.Sys_PolicyProcessTypeId_FK == 234 || a.Sys_PolicyProcessTypeId_FK == 233)
                                 && a.ReferenceId == IdO, a => a.SyncPOLDetail);
                        }
                        else
                        {
                            item = _SyncPOLRepository.GetSingle(a => (a.Sys_PolicyProcessTypeId_FK == 240 || a.Sys_PolicyProcessTypeId_FK == 234 || a.Sys_PolicyProcessTypeId_FK == 233)
                                 && a.ReferenceId == Id, a => a.SyncPOLDetail);
                        }
                    }

                }
                if (item != null)
                    DetailBT.Pol = new SyncPOLVM(item);


            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            ViewBag.Title = Resource.BankTran + " " + Resource.Bank + " " + BankName;

            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            return View("CPDetail", DetailBT);
        }

        public ActionResult CPDetailBC(int Id)
        {
            BankTranDetailVM DetailBT = new BankTranDetailVM();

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


                decimal MX = _CurrencyRepository.GetExchangeRateOfCurrency(1);
                decimal USD = _CurrencyRepository.GetExchangeRateOfCurrency(2);
                string prefix = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixInvoice);
            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            ViewBag.Title = Resource.BankTran + " " + Resource.Bank + " " + BankName;

            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            return View("CPDetailBC", DetailBT);
        }
        public ActionResult EditTrans(int Id)
        {
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Edit";
            BankTransactionVM BT = new BankTransactionVM();

            string BankName = "";
            try
            {
                BankTransaction BankT = _BankTransactionRepository.GetSingle(a => a.Id == Id,
                    a => a.CFDI_Invoice,
                    a => a.PPTransactionInvoice,
                    a => a.TransactionInvoice
                    );

                BT = new BankTransactionVM(BankT, BankT.Bank.Company.CompanyStartFolio.PrefixBankTran);
                BT.Deposit = BT.Deposit + BT.Withdraw;

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            ViewBag.Title = Resource.BankTran + " " + Resource.Bank + " " + BankName;

            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            return View("EditTrans", BT);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditTrans(BankTransactionVM vm)
        {
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Edit";
            BankTransactionVM BT = new BankTransactionVM();

            string BankName = "";
            try
            {
                BankTransaction BTR = _BankTransactionRepository.GetSingle(s => s.Id == vm.Id.Value);
                if (BTR != null)
                {
                    BTR.Date_Bank = vm.DateBank;
                    BTR.Concept = vm.Concept;
                    BTR.Ch_Cancel = vm.Ch_Cancel;
                    if (vm.Ch_Cancel)
                    {
                        BTR.Date_Concilation = DateTime.Now;
                    }
                    if (BTR.Bank.Cat_CurrencyId_FK != 1)
                    {
                        if (BTR.Bank.Currency.ExchangeRateHistoric.Any(s => s.Created_Date.Date == vm.DateBank))
                            BTR.ExchangeRate = BTR.Bank.Currency.ExchangeRateHistoric.Single(s => s.Created_Date.Date == vm.DateBank).ExchangeRate;
                    }

                    _BankTransactionRepository.Edit(BTR);
                    _unitOfWork.Commit();
                    return RedirectToAction("TransactionDetail", new { Id = BTR.Cat_BankId_FK });
                }

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            ViewBag.Title = Resource.BankTran + " " + Resource.Bank + " " + BankName;

            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            return View("EditTrans", vm);
        }
        #endregion


        #region Report
        public ActionResult ReportCon()
        {
            try
            {
                ViewBag.Saldo = string.Format("{0:c2}", 0);
                ViewBag.FinSaldo = string.Format("{0:c2}", 0);
                ViewBag.StartDateBank = _BankRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId && w.Active == true && w.IB_Date != null).OrderByDescending(o => o.IB_Date.Value).FirstOrDefault().IB_Date.Value.ToString("o");
            }
            catch (Exception e)
            {
            }

            ViewBag.Currency = _IComboBox.GetCurrency(true);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);

            return View();
        }

        [HttpPost]
        public ActionResult ReportCon(DateTime StartDate, DateTime EndDate, int? BankId, int? TypeTransactionId, string Concept, int? CurrencyId)
        {
            List<BankTransactionVM> BankTran = new List<BankTransactionVM>();
            try
            {
                ViewBag.StartDateBank = _BankRepository.GetAll().Where(w =>
                w.Cat_CompanyId_FK == CurrentCompanyId
                && w.Active == true && w.IB_Date != null).OrderByDescending(o => o.IB_Date.Value).FirstOrDefault().IB_Date.Value.ToString("o");

                Dictionary<string, object> Pa = new Dictionary<string, object>
                                    {
                                        {"Id", BankId==null?0:BankId },
                                        { "Date", StartDate.ToString("yyyy-MM-dd")},
                                        {"CurrencyId", CurrencyId==null?0:CurrencyId },
                                    };

                var Saldo = _sp_GetBankSaldo.ExecuteStoreProcedure("sp_GetBankSaldo", Pa);
                decimal SALDO = Saldo.FirstOrDefault().SALDO;
                ViewBag.Saldo = string.Format("{0:c2}", Saldo.FirstOrDefault().SALDO);

                DateTime StartDate2 = StartDate.AddMinutes(-1);
                string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);

                var BankTList = _BankTransactionRepository.FindBy(w =>
                                   w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                                 && (w.Cat_BankId_FK == BankId || BankId == null)
                                 && (w.Bank.Cat_CurrencyId_FK == CurrencyId || CurrencyId == null)
                                 && (w.Cat_TypeTransactionId_FK == TypeTransactionId || TypeTransactionId == null)
                                 && (w.Concept.Contains(Concept) || Concept == null || Concept == "")
                                 && (w.Date_Bank.Value >= StartDate2 && w.Date_Bank.Value <= EndDate))
                                  .OrderBy(o => o.Date_Bank).ToList();

                foreach (var bt in BankTList)
                {
                    BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                }
                ViewBag.FinSaldo = string.Format("{0:c2}", SALDO + (BankTran.Sum(s => s.Deposit.Value - s.Withdraw.Value)));
            }
            catch (Exception e)
            {
            }
            ViewBag.Currency = _IComboBox.GetCurrency(true);

            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);

            return View(BankTran);
        }
        #endregion

        #endregion

        #region MultiDeposit

        public ActionResult MultiDeposit()
        {
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MultiDeposit(HttpPostedFileBase excel, int Bankid, int AccountId, bool BankDeposit)
        {
            ViewBag.ActionMenuUrl = "/Bank/Bank/Index";
            ViewBag.ActionMenuOperation = "Detail";
            ViewBag.Account = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);


            ICollection<BankVM> Result = new List<BankVM>();
            try
            {
                IExcelDataReader reader;
                reader = ExcelReaderFactory.CreateReader(excel.InputStream);

                var conf = new ExcelDataSetConfiguration()
                {
                    ConfigureDataTable = a => new ExcelDataTableConfiguration
                    {
                        UseHeaderRow = true
                    }
                };

                DataSet dataSet = reader.AsDataSet(conf);
                var dataTable = dataSet.Tables[0];
                int Folio = _BankTransactionRepository.BankTransactionNextFolio(_CompanyStartFolioRepository, CurrentCompanyId);
                int count = 0;
                List<BankTransaction> BankTransaction = new List<BankTransaction>();
                Model.Bank Bank = _BankRepository.GetSingle(s => s.Id == Bankid);
                Model.TypeTransaction TypeTransaction = new TypeTransaction();
                foreach (DataRow row in dataTable.Rows)
                {
                    BankTransaction NewBT = new BankTransaction();
                    NewBT.Folio = Folio + count;
                    NewBT.Concept = row.ItemArray[0].ToString(); // Concept;  
                    NewBT.BankReferent = row.ItemArray[1].ToString();
                    if (BankDeposit)
                    {
                        TypeTransaction = _TypeTransactionRepository.GetSingle(s => s.Code == "DEP");
                        NewBT.Deposit = Convert.ToDecimal(row.ItemArray[3].ToString());
                        NewBT.Withdraw = 0;
                        NewBT.Cat_TypeTransactionId_FK = TypeTransaction.Id;
                    }
                    else
                    {
                        TypeTransaction = _TypeTransactionRepository.GetSingle(s => s.Code == "RET");
                        NewBT.Withdraw = Convert.ToDecimal(row.ItemArray[3].ToString());
                        NewBT.Deposit = 0;
                        NewBT.Cat_TypeTransactionId_FK = TypeTransaction.Id;
                    }
                    NewBT.Balance = Bank.Balance;
                    NewBT.Cat_BankId_FK = Bank.Id;
                    NewBT.Concilation = false;
                    NewBT.OperationNumber = "";
                    NewBT.Date_Bank = Convert.ToDateTime(row.ItemArray[2].ToString()); ;
                    NewBT.Ch_Cancel = false;
                    NewBT.Observation = "";

                    NewBT.StatusEX = Model.System.enums.Bank.StatusTransaction.Created;
                    NewBT.Status = Model.System.enums.Bank.StatusTransaction.Authorized;
                    NewBT.Created_User = CurrentUserId;
                    NewBT.Created_Date = DateTime.Now;

                    NewBT.Balance = Bank.Balance;
                    NewBT.ExchangeRate = Bank.Currency.ExchangeRate;

                    BankTransaction.Add(NewBT);
                    count++;
                }
                _BankTransactionRepository.AddRange(BankTransaction);
                _unitOfWork.Commit();

                foreach (var NewBT in BankTransaction)
                {
                    string ChargeAccount = _IPolicyService._Helpers.GetAccountString(Bank.Cat_AccountId_FK);
                    string AbonoAccount = _IPolicyService._Helpers.GetAccountString(AccountId);

                    Policy Policy = new Policy();
                    Policy.Account = ChargeAccount;
                    Policy.Concept = NewBT.Concept + " | Folio transacción: " + NewBT.Folio;
                    Policy.PolicyType = NewBT.TypeTransaction.Deposit ? 1 : 2;
                    Policy.Sys_PolicyProcessTypeId_FK = 250;
                    Policy.OriginalDate = NewBT.Date_Bank;

                    List<PolicyItem> PolicyItems = new List<PolicyItem>();

                    PolicyItems.Add(new PolicyItem
                    {
                        Account = ChargeAccount,
                        Concept = Policy.Concept,
                        MovementType = NewBT.TypeTransaction.Deposit ? 1 : 2,
                        Ammount = NewBT.Deposit + NewBT.Withdraw
                    });

                    PolicyItems.Add(new PolicyItem
                    {
                        Account = AbonoAccount,
                        Concept = Policy.Concept,
                        MovementType = NewBT.TypeTransaction.Deposit ? 2 : 1,
                        Ammount = NewBT.Deposit + NewBT.Withdraw
                    });

                    Policy.PolicyItems = PolicyItems;

                    int newId = _IPolicyService._Helpers.CreatePolicyWhitTemplate(CurrentCompanyId, Policy, NewBT.Id);
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }
            ModelState.AddModelError("", Resource.SuccessfullyProcessed);

            return View(Result);
        }
        #endregion

        #region Ajax

        public ActionResult GetBankForCurrency(int CurrencyId)
        {
            try
            {
                ICollection<SelectListItem> Result = new List<SelectListItem>();
                foreach (var item in _BankRepository.GetAll().Where(w=> w.Cat_CurrencyId_FK == CurrencyId && w.Active ==true && w.Cat_CompanyId_FK==CurrentCompanyId))
                      Result.Add(new SelectListItem { Value = item.Id.ToString(), Text = item.Name});
                return Json(Result);
            }
            catch { return Json(0); }
        }

        public ActionResult GetStateForCountry(int CountryId)
        {
            try
            {
                return Json(_IComboBox.GetState(CountryId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult GetCityForState(int StateId)
        {
            try
            {
                return Json(_IComboBox.GetCity(StateId, true));
            }
            catch { return Json(0); }
        }

        public ActionResult UpdateConcilation(int TransactionId)
        {
            try
            {
                var Bt = _BankTransactionRepository.GetSingle(s => s.Id == TransactionId);

                if (Bt != null)
                {
                    if (Bt.Concilation)
                    {
                        Bt.Concilation = false;
                        Bt.User_ConcilationId_FK = null;
                        Bt.Date_Concilation = null;
                    }
                    else
                    {
                        Bt.Concilation = true;
                        Bt.User_ConcilationId_FK = CurrentUserId;
                        Bt.Date_Concilation = DateTime.Now;
                    }

                    _BankTransactionRepository.Edit(Bt);
                    _unitOfWork.Commit();

                    if (Bt.Bank.Is_layout)
                    {
                        if (Bt.PPTransactionInvoice.Count > 0)
                            if (Bt.PPTransactionInvoice.Any(a => a.PPInvoice.Advance == true))
                            {
                                if (Bt.PPTransactionInvoice.Any(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 30))
                                {
                                    _IPolicyService.CreatePolicy(232, Bt.Id, CurrentCompanyId);
                                }
                                else
                                {
                                    _IPolicyService.CreatePolicy(231, Bt.Id, CurrentCompanyId);
                                }
                            }
                            else
                            if (Bt.PPTransactionInvoice.Any(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 30))
                                _IPolicyService.CreatePolicy(232, Bt.Id, CurrentCompanyId);
                            else
                                _IPolicyService.CreatePolicy(230, Bt.Id, CurrentCompanyId);
                    }
                    return Json(1);
                }
            }
            catch { }
            return Json(0);
        }

        [HttpPost]
        public ActionResult GetTC(DateTime Date, int BankId, int BankDesId)
        {
            try
            {
                if (_BankRepository.GetSingle(s => s.Id == BankId).Cat_CurrencyId_FK != 1)
                {
                    Model.ExchangeRateHistoric EX = _BankRepository.GetSingle(s => s.Id == BankId).Currency.ExchangeRateHistoric.Single(w => w.Created_Date == Date);
                    return Json(EX.ExchangeRate);
                }
                if (_BankRepository.GetSingle(s => s.Id == BankDesId).Cat_CurrencyId_FK != 1)
                {
                    Model.ExchangeRateHistoric EX = _BankRepository.GetSingle(s => s.Id == BankDesId).Currency.ExchangeRateHistoric.Single(w => w.Created_Date == Date);
                    return Json(EX.ExchangeRate);
                }
            }
            catch { }
            return Json(1);
        }


        public ActionResult SendEmail(int Id)
        {
            try
            {
                _NotificationServices.PPInvoiceBankTransaction(Id);
                return Json(1);
            }
            catch { return Json(0); }
        }


        public ActionResult LoadPO(int Cat_ProviderId_FK, int TypeTransactionId)
        {
            ICollection<SelectListItem> Result = new List<SelectListItem>();
            string prefixPO = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixPurchaseOrder);


            try
            {

                foreach (var item in _PurchaseOrderRepository.GetAll()
                              .Where(w => w.Sys_PurchaseStatusId_FK == 24
                              && w.Cat_ProviderId_FK == Cat_ProviderId_FK 
                              && w.Cat_CompanyId_FK == CurrentCompanyId))
                    Result.Add(new SelectListItem { Value = item.Id.ToString(), Text = prefixPO + item.Folio });

            }
            catch
            {
            }
            return Json(Result);
        }

        public ActionResult GetVales(ValeApplyTo ApplyTo)
        {
            return Json(_IComboBox.GetVales(CurrentCompanyId,StatusVale.Authorized, ApplyTo).ToList());
        }

        public ActionResult GetValeData(int ValeId)
        {
            try
            {
                return Json(_ValesRepository.FindBy(a => a.Id == ValeId && a.Cat_CompanyId_FK == CurrentCompanyId && a.Status == StatusVale.Authorized)
                            .Select(a => new { a.Comments, a.Ammount }).FirstOrDefault());
            }
            catch
            {

                return Json(0);
            }

        }
        #endregion

        #region Excel

        public ActionResult GetBankIndex(int? CurrencyId)
        {
            try
            {

                ICollection<BankVM> Result = new List<BankVM>();
                foreach (var item in _BankRepository.GetBanks(CurrentCompanyId, CurrencyId, false))
                    Result.Add(new BankVM(item));

                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Name, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Number, Resource.Account), typeof(string));
                DT.Columns.Add(Resource.ClientCode, typeof(string));
                DT.Columns.Add("Clabe", typeof(string));
                DT.Columns.Add(Resource.Currency, typeof(string));
                DT.Columns.Add(Resource.Bank, typeof(string));
                DT.Columns.Add(Resource.BranchOffice, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Number, Resource.BranchOffice), typeof(string));
                DT.Columns.Add(Resource.Balance2, typeof(string));
                DT.Columns.Add(Resource.Account, typeof(string));
                DT.Columns.Add(Resource.Active, typeof(string));

                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;


                foreach (var item in Result)
                {
                    DT.Rows.Add(
                        item.Name,
                        item.AccountNumber,
                        item.ClientCode,
                        item.Bank_Key,
                        item.CurrencyName,
                        item.Bank_Name,
                        item.BankBranch_Name,
                        item.BankBranch_Number,
                        string.Format("{0:c4}", item.Balance),
                        item.Account,
                        item.Active ? Resource.Yes : Resource.No
                    );
                }


                string fileName = string.Format("{0}_{1}", Resource.Banks, DateTime.Now.ToString("yyyy_MM_dd"));

                var fileBytes = Utilities.DataTableToExcel(DT, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));
            }
            catch (Exception e)
            {
                return Content("An error occurred: " + e.Message);
            }
        }

        public ActionResult GetExcelTransactionDetail(int? BankId, int? TypeTransactionId, DateTime StartDate, DateTime EndDate)
        {
            List<BankTransactionVM> BankTran = new List<BankTransactionVM>();
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            string BankName = "";
            try
            {
                DateTime EndDateD = EndDate.AddDays(1);
                var BankTList = _BankRepository.FindBy(a => a.Id == BankId)
                    .SelectMany(s => s.BankTransaction)
                    .Where(w => (w.Cat_TypeTransactionId_FK == TypeTransactionId || TypeTransactionId == null)
                    && (w.Date_Bank.Value >= StartDate && w.Date_Bank.Value <= EndDateD))
                    .OrderBy(o => o.Date_Bank).ToList();


                foreach (var bt in BankTList)
                {
                    BankName = bt.Bank.Name;
                    BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                }


                DataTable DT = new DataTable();
                DT.Columns.Add(Resource.Folio, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.TypeOf2, Resource.Operation), typeof(string));
                DT.Columns.Add(Resource.Reference, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Bank), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.DateOf, Resource.Capture), typeof(string));
                DT.Columns.Add(Resource.Concept, typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.Amount3, "MXN"), typeof(string));
                DT.Columns.Add(Resource.ExchangeRate, typeof(decimal));
                DT.Columns.Add(Resource.BankDeposit, typeof(decimal));
                DT.Columns.Add(Resource.Bankwithdrawal, typeof(decimal));
                DT.Columns.Add(string.Format("{0} {1}", Resource.User, Resource.Council), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.DateOf, Resource.Council), typeof(string));
                DT.Columns.Add(string.Format("{0} {1}", Resource.DateOf, Resource.Cancellation), typeof(string));


                for (int i = 0; i < DT.Columns.Count; i++)
                    DT.Columns[i].AllowDBNull = true;



                foreach (var item in BankTran)
                {
                    DT.Rows.Add(
                        item.Folio,
                        item.TypeTransactionName,
                        item.BankReferent,
                        item.DateBank.ToShortDateString(),
                        item.CreateDate.ToString(),
                        item.Concept,
                        string.Format("{0:c2}", item.AmountWhenBankInDollars),
                        item.ExchangeRate,
                        item.Deposit,
                        item.Withdraw,
                        item.Concilation == true ? item.UserConcilation : "",
                        item.Concilation == true ? item.DateConcilation.ToString() : "",
                        item.Ch_Cancel == true ? item.DateConcilation.ToString() : ""

                    );
                }
                string fileName = string.Format("{0}_{1}_{2}", Resource.Banks, Resource.Detail, DateTime.Now.ToString("yyyy_MM_dd"));

                var fileBytes = Utilities.DataTableToExcel(DT, fileName, true);

                if (fileBytes == null)
                    return Content("No file name provided");
                else
                    return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", fileName));


            }
            catch (Exception e)
            {
                return Content("An error occurred: " + e.Message);
            }
        }

        #endregion
        //Layout Articulos
        public ActionResult DownloadLayout()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/DepositosMasivos.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "DepositosMasivos.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }



        [HttpPost]
        public ActionResult GetAccountData(string search)
        {
            List<SelectListItem> result = new List<SelectListItem>();
            try
            {
                var Data = _AccountRepository.GetAll().ToList()
                    .Where(w => (w.FullAccount.ToUpper() + "").Contains(search.ToUpper()) 
                    && w.Active == true
                    && w.Cat_CompanyId_FK == CurrentCompanyId 
                    ).Take(50)
                    .Select(s => new SelectListItem
                    {
                        Text = string.Format("{0}-{1}-{2}-{3} | {4}", s.Position1, s.Position2, s.Position3, s.Position4, s.Description)
                       ,Value = s.Id.ToString()
                    }).ToList();

                result = Data;
            }
            catch (Exception e)
            {

            }
            return Json(result);
        }

        #region UnappliedAdvancesReport


        public ActionResult UnappliedAdvancesReport()
        {
            List<BankTransactionVM> BankTran = new List<BankTransactionVM>();
            string BankName = "";
            decimal BankBalance = 0;
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            try
            {
                var BankTList = _BankTransactionRepository.GetAll().Where(w => w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                        && w.Cat_TypeTransactionId_FK == 8
                        && w.Cat_ProviderId_FK != null
                        && w.Bank.Is_PettyCash == false
                        && w.PPTransactionInvoice.Count() == 0).ToList();


                foreach (var bt in BankTList)
                {
                    BankName = bt.Bank.Name;
                    BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                }

                //BankBalance = _BankRepository.GetSingle(s => s.Id == Id).Balance;
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            //ViewBag.BankBalance = BankBalance;
            //ViewBag.BankId = Id;
            ViewBag.ActionMenuUrl = "/Bank/Bank/UnappliedAdvancesReport";
            ViewBag.Title = Resource.UnappliedAdvancesReport;
            ViewBag.Action = "UnappliedAdvancesReport";
            //ViewBag.Bank = _BankRepository.FindBy(f => f.Cat_CurrencyId_FK == CurrencyId && f.Active == true && f.Cat_CompanyId_FK == CurrentCompanyId).Select(s => new SelectListItem { Text = s.Name + " | $" + s.Balance, Value = s.Id + "" }).ToList();

            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId,true);
            ViewBag.Provaider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            return View("UnappliedAdvancesReport", BankTran);
        }


        [HttpPost]
        public ActionResult UnappliedAdvancesReport(int? TypeTransactionId, DateTime StartDate, DateTime EndDate, int? BankId, int? ProvaiderId)
        {
            List<BankTransactionVM> BankTran = new List<BankTransactionVM>();
            string BankName = "";
            decimal BankBalance = 0;
            string PrefixBankTran = _CompanyRepository.CompanyPrefix(CurrentCompanyId, CompanyExtensions.PrefixCompany.PrefixBankTran);
            try
            {
                var BankTList = _BankTransactionRepository.GetAll()
                .Where(w => w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                && (w.Cat_TypeTransactionId_FK == TypeTransactionId || TypeTransactionId == null)
                && ((ProvaiderId == null && w.Cat_ProviderId_FK != null) || (ProvaiderId != null && w.Cat_ProviderId_FK == ProvaiderId))
                && (w.Date_Bank.Value >= StartDate && w.Date_Bank.Value <= EndDate)
                && (BankId == null || w.Bank.Id == BankId)
                && w.Bank.Is_PettyCash == false
                && w.PPTransactionInvoice.Count() == 0)
                .ToList();



                foreach (var bt in BankTList)
                {
                    BankName = bt.Bank.Name;
                    BankTran.Add(new BankTransactionVM(bt, PrefixBankTran));
                }

                //BankBalance = _BankRepository.GetSingle(s => s.Id == Id).Balance;
            }
            catch { ModelState.AddModelError("", Resource.AnUnexpectedError); }

            //ViewBag.BankBalance = BankBalance;
            //ViewBag.BankId = Id;
            ViewBag.ActionMenuUrl = "/Bank/Bank/UnappliedAdvancesReport";
            ViewBag.Title = Resource.UnappliedAdvancesReport;
            ViewBag.Action = "UnappliedAdvancesReport";
            //ViewBag.Bank = _BankRepository.FindBy(f => f.Cat_CurrencyId_FK == CurrencyId && f.Active == true && f.Cat_CompanyId_FK == CurrentCompanyId).Select(s => new SelectListItem { Text = s.Name + " | $" + s.Balance, Value = s.Id + "" }).ToList();

            ViewBag.Bank = _IComboBox.GetBank(CurrentCompanyId, true);
            ViewBag.Provaider = _IComboBox.GetProvider(CurrentCompanyId, true);
            ViewBag.TypeTransaction = _IComboBox.GetTypeTransaction(true);
            ViewBag.ValeApplyTo = _IComboBox.GetValeApplyTo();
            return View("UnappliedAdvancesReport", BankTran);
        }



        #endregion

         
        public ActionResult LoadManualCC()
        {
            List<PolicyItemVM> PolicyItems = new List<PolicyItemVM>();
            List<CostCenterVM> CC = new List<CostCenterVM>();
            try
            {
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase ReclassInvoices = Request.Files[i];
                    IExcelDataReader reader;
                    reader = ExcelReaderFactory.CreateReader(ReclassInvoices.InputStream);

                    var conf = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = a => new ExcelDataTableConfiguration
                        {
                            UseHeaderRow = true
                        }
                    };

                    DataSet dataSet = reader.AsDataSet(conf);
                    var dataTable = dataSet.Tables[0];
                    foreach (DataRow row in dataTable.Rows)
                    {
                        #region poliza

                        string AccountS = row.ItemArray[1].ToString().Replace("-", "");
                        decimal Ammount = Convert.ToDecimal(row.ItemArray[3].ToString());

                        Account Account = _AccountRepository.GetSingle(m => (m.Position1 + m.Position2 + m.Position3 + m.Position4) == AccountS && m.Cat_CompanyId_FK == CurrentCompanyId);
                        string CuentaContable = string.Format("{0}{1}{2}{3}"
                        , Account.Position1
                        , Account.Position2
                        , Account.Position3
                        , Account.Position4
                        );

                        int TipoMovimiento = Ammount < 0 ? 2 : 1;

                        PolicyItemVM PolicyItem = new PolicyItemVM
                        {
                            Id = PolicyItems.Count() + 1,
                            Account = CuentaContable,
                            AccountWithDescription = String.Format("{0} | {1}", CuentaContable, Account.Description),
                            Ammount = Ammount < 0 ? (Ammount * -1) : Ammount,
                            Ammount1 = Ammount > 0 ? (Ammount) : 0,
                            Ammount2 = Ammount < 0 ? (Ammount * -1) : 0,
                            Concept = row.ItemArray[2].ToString(),
                            MovementType = TipoMovimiento
                        };
                        PolicyItems.Add(PolicyItem);

                        #endregion
                        #region Centro de costos 
                        CostCenterVM item = new CostCenterVM();
                        item.CostCenter = row.ItemArray[0].ToString().Trim();
                        item.Expenses = Convert.ToDecimal(row.ItemArray[3].ToString());
                        item.Comments = row.ItemArray[2].ToString();
                        item.IdCuentaContable = Account.Id;
                        item.UserId = 0;
                        item.User = "";

                        int numero = Convert.ToInt32(item.CostCenter);
                        int DepCode = (numero / 1000) * 1000;
                        int UsCode = numero % 1000;

                        string Dep = DepCode + "";
                        string UsNe = UsCode + "";

                        if (_DepartmentRepository.GetAll().Any(a => a.Code == Dep))
                        {
                            var E = _DepartmentRepository.GetAll().Single(a => a.Code == Dep);
                            item.CostCenterId = E.Id;
                            item.Department = E.Name;
                        }
                        if (Account.CenterCost)
                        {
                            if (UsNe != "0")
                                if (_UserRepository.GetAll().Any(a => a.NoEmployee == UsNe))
                                {
                                    var B = _UserRepository.GetAll().Single(a => a.NoEmployee == UsNe);
                                    item.UserId = B.Id;
                                    item.User = B.FullName;

                                }
                            if (item.CostCenterId != 0)
                                CC.Add(item);
                        }
                        #endregion
                    }
                }
            }
            catch
            { }
            return Json (new { CC = CC, PolicyItems  = PolicyItems });
        }
    }
}