using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using System.Web.Mvc;
using ITNS.ERP.Services;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.TravExp;
using System.Linq;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.TravExp;
using System.Collections.Generic;
using System;
using System.Web;
using ExcelDataReader;
using System.Data;
using Newtonsoft.Json;
using System.Transactions;
using ITNS.ERP.Model.System.enums.TravelExP;
using ITNS.ERP.Synchronizer.valida_cfdi_sat;
using ITNS.ERP.Web.ViewModels.ProviderP;
using System.Xml.Serialization;
using System.IO;
using ITNS.ERP.Services.Notification;
using ITNS.ERP.Web.ViewModels.Sync;
using ITNS.ERP.Web.ViewModels.Bank;

namespace ITNS.ERP.Web.Areas.TravExp.Controllers
{
    public class TravExpenseController : BaseController
    {
        #region Properties 
        private readonly IEntityBaseRepository<Trav_Card> _Trav_CardRepository;
        private readonly IEntityBaseRepository<Trav_Item> _Trav_ItemRepository;
        private readonly IEntityBaseRepository<Trav_re_User_Item> _Trav_re_User_ItemRepository; 
        private readonly IEntityBaseRepository<Trav_Invoice> _Trav_InvoiceRepository;
        private readonly IEntityBaseRepository<Trav_TypeExpense> _Trav_TypeExpenseRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<Trav_PolGroup> _Trav_PolGroupRepository;
        protected readonly IComboBox _IComboBox;
        private readonly INotificationServices _NotificationServices;
        private readonly PolicyService _IPolicyService;
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<Department> _DepartmentRepository;
        private readonly IEntityBaseRepository<Kpi_CenterCostExp> _Kpi_CenterCostExp;
        #endregion

        #region Constructor 
        public TravExpenseController(
              IEntityBaseRepository<Trav_Card> Trav_CardRepository,
              IEntityBaseRepository<Trav_Item> Trav_ItemRepository,
              IEntityBaseRepository<Trav_Invoice> Trav_InvoiceRepository,
              IEntityBaseRepository<User> UserRepository,
              IEntityBaseRepository<PPInvoice> PPInvoiceRepository,
              IEntityBaseRepository<Trav_re_User_Item> Trav_re_User_ItemRepository,
              IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<SyncPOL> SyncPOLRepository
            , IEntityBaseRepository<Account> AccountRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Trav_PolGroup> Trav_PolGroupRepository
            , IEntityBaseRepository<Trav_TypeExpense> Trav_TypeExpenseRepository
            , IEntityBaseRepository<Department> DepartmentRepository
            , IEntityBaseRepository<Kpi_CenterCostExp> Kpi_CenterCostExp
            , IComboBox IComboBox
            , INotificationServices INotificationServices
            , PolicyService IPolicyService
            , IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _Trav_InvoiceRepository = Trav_InvoiceRepository;
            _Trav_CardRepository = Trav_CardRepository;
            _Trav_ItemRepository = Trav_ItemRepository;
            _Trav_re_User_ItemRepository = Trav_re_User_ItemRepository;
            _CurrencyRepository = CurrencyRepository;
            _UserRepository = UserRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _IComboBox = IComboBox;
            _NotificationServices = INotificationServices;
            _SyncPOLRepository = SyncPOLRepository;
            _IPolicyService = IPolicyService;
            _AccountRepository = AccountRepository;
            _CompanyRepository = CompanyRepository;
            _Trav_PolGroupRepository = Trav_PolGroupRepository;
            _Trav_TypeExpenseRepository = Trav_TypeExpenseRepository;
            _DepartmentRepository = DepartmentRepository;
            _Kpi_CenterCostExp = Kpi_CenterCostExp;
        }
        #endregion

        public ActionResult Index()
        {
            ICollection<Trav_ItemVM> result = new List<Trav_ItemVM>();
            try
            {
                DateTime DateStart = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                DateTime DateEnd = DateStart.AddMonths(1).AddDays(-1);
                ViewBag.Status = CbmStatus;
                ViewBag.Card = _IComboBox.GetTravCard(CurrentCompanyId, true);
                bool UserCard = User.IsInRole("Contralor") || User.IsInRole("Admin") ? true : false;
                ViewBag.Contralor = UserCard;

                foreach (var item in _Trav_ItemRepository.GetAll().Where(w =>
                (w.DateBank >= DateStart && w.DateBank <= DateEnd)
                && (UserCard == true || w.Trav_Card.Admin_UserId_FK == CurrentUserId)
                ))
                {
                    var Trav_Card = new Trav_ItemVM(item);

                    result.Add(Trav_Card);
                }
            }
            catch { }
            return View(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(DateTime DateStart, DateTime DateEnd, int? Card, StatusTravelExP? Status)
        {
            ICollection<Trav_ItemVM> result = new List<Trav_ItemVM>();
            ViewBag.Status = CbmStatus;
            ViewBag.Card = _IComboBox.GetTravCard(CurrentCompanyId, true);
            bool UserCard = User.IsInRole("Contralor") || User.IsInRole("Admin") ? true : false;
            ViewBag.Contralor = UserCard;
            try
            {
                foreach (var item in _Trav_ItemRepository.GetAll().Where(w =>
                                     (w.DateBank >= DateStart && w.DateBank <= DateEnd)
                                     && (Card == null || w.Trav_CardId_FK == Card)
                                     && (Status == null || w.Status == Status)
                                     && (UserCard == true || w.Trav_Card.Admin_UserId_FK == CurrentUserId)
                                     ))
                {
                    var Trav_Card = new Trav_ItemVM(item);

                    result.Add(Trav_Card);
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            } 

            return View(result);
        }
        
        public ActionResult Detail(int Id)
        {
            Trav_ItemVM DetailItem = new Trav_ItemVM();
            
            try
            {
                Trav_Item Item = _Trav_ItemRepository.GetSingle(a => a.Id == Id,
                    a => a.Trav_re_Invoice_Item,
                    a => a.Trav_re_User_Item,
                    a => a.Trav_Log
                    );
                 
                ViewBag.TypeExpensesAmx = _IComboBox.GetTravExpenses(CurrentCompanyId, true, Item.Trav_Card.TypeDep);

                DetailItem = new Trav_ItemVM(Item,true, CurrentUserId); 

            }
            catch
            { ModelState.AddModelError("", Resource.AnUnexpectedError); }


            ViewBag.Title = Resource.Detail + " " + Resource.Movement + " " + DetailItem.Folio;
            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId,true);
            ViewBag.Currency = _IComboBox.GetCurrency( true);
            ViewBag.Status = CbmStatusSave;
            ViewBag.Contralor = User.IsInRole("Contralor") || User.IsInRole("Admin")?true:false;
            return View( DetailItem);
        }


        #region ManualPolyce 

        public ActionResult PolControl()
        {
            ViewBag.Result = "";
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Card = _IComboBox.GetTravCard(CurrentCompanyId, true);
            List<PolGroupVM> result = new List<PolGroupVM>();

            try
            { 
                var TravPg = _Trav_PolGroupRepository.GetAll().Where(w => w.DatePolicy.Year == DateTime.Now.Year && w.DatePolicy.Month == DateTime.Now.Month);

                List<int> ids = TravPg.Select(s => s.Id).ToList();

                var list = _SyncPOLRepository.GetAll().Where(w => w.Sys_PolicyProcessTypeId_FK == 280 && ids.Contains(w.ReferenceId)).ToList();

                foreach (var pc in TravPg)
                {
                    result.Add(new PolGroupVM(pc, list));
                }
            }
            catch
            { }
            return View(result);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PolControl(DateTime DateStart, int? Card)
        {
            ViewBag.Result = "";
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Card = _IComboBox.GetTravCard(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            List<PolGroupVM> result = new List<PolGroupVM>();

            try
            {
                var TravPg = _Trav_PolGroupRepository.GetAll().Where(w =>
               w.DatePolicy.Year == DateStart.Year && w.DatePolicy.Month == DateStart.Month &&
               (Card == null || Card == w.Trav_CardId_FK));

                List<int> ids = TravPg.Select(s => s.Id).ToList();

                var list = _SyncPOLRepository.GetAll().Where(w => w.Sys_PolicyProcessTypeId_FK == 280 && ids.Contains(w.ReferenceId)).ToList();

                foreach (var pc in TravPg)
                {
                    result.Add(new PolGroupVM(pc, list));
                }
            }
            catch(Exception e)
            { }
            return View(result);
        } 

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Policy(BankTransactionVM vm)
        {
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ModelState.Clear();

            if (vm.Concept == "" || vm.Concept == null)
            {
                ModelState.AddModelError("Concept", Resource.Required);
            }

            try
            {
                var Period = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId, i => i.CompanySystemAlteration).CompanySystemAlteration.PeriodMonth;


                if (Period == 0)
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    if (Convert.ToDateTime(vm.DateBank) < StartDate)
                        ModelState.AddModelError("", Resource.ErrorPeriod);
                }
                else
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                    if (Convert.ToDateTime(vm.DateBank) < StartDate)
                        ModelState.AddModelError("", Resource.ErrorPeriod);
                }

                if (ModelState.IsValid)
                {

                    if (vm.PolicyVM.PolicyItems.Sum(s => s.Ammount1) == vm.PolicyVM.PolicyItems.Sum(s => s.Ammount2))
                    {
                        #region Póliza  

                        Policy Policy = new Policy();
                        Policy.Concept = vm.Concept;
                        Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                        Policy.RecordType = 280;
                        Policy.Sys_PolicyProcessTypeId_FK = 280;
                        Policy.OriginalDate = vm.DateBank;

                        List<PolicyItem> PolicyItems = new List<PolicyItem>();
                        foreach (PolicyItemVM PolicyItemVM in vm.PolicyVM.PolicyItems)
                        {
                            PolicyItems.Add(new PolicyItem
                            {
                                Account = PolicyItemVM.Account,
                                Concept = PolicyItemVM.Concept,
                                MovementType = PolicyItemVM.MovementType,
                                Ammount = PolicyItemVM.MovementType == 1 ? PolicyItemVM.Ammount1 : PolicyItemVM.Ammount2,
                                DETREFERENCIA = PolicyItemVM.Reference
                            });
                        }
                        Policy.PolicyItems = PolicyItems;


                        int newId = _IPolicyService._Helpers.CreatePolicyWhitTemplate(CurrentCompanyId, Policy, vm.Id.Value);
                        if (newId != 0)
                        {
                            var pol = _SyncPOLRepository.GetSingle(a => a.Id == newId);
                            foreach (var i in vm.CC)
                            {
                                Kpi_CenterCostExp WD = new Kpi_CenterCostExp();
                                WD.Date = Policy.OriginalDate.Value;
                                WD.Cat_DepId_FK = i.CostCenterId;
                                WD.Cat_AccountId_FK = i.IdCuentaContable;
                                WD.CenterCost = i.CostCenter;
                                WD.UserId_FK = i.UserId;
                                WD.Total = i.Expenses;
                                WD.PolicyFolio = pol.Folio + "";
                                WD.Comment = i.Comments;
                                WD.Created_Date = DateTime.Now;
                                WD.Created_User = CurrentUserId;
                                _Kpi_CenterCostExp.Add(WD);
                            }
                            _unitOfWork.Commit();

                            return RedirectToAction("Detail", "Accounting", new { id = newId, Area = "Sync" });
                        }
                        else
                        {
                            ModelState.AddModelError("", Resource.AnUnexpectedError);
                        }

                        #endregion
                    }
                    else
                    {
                        ModelState.AddModelError("", "El cargo y abono deben ser los mismos");
                    }


                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }

            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Action = "Policy";

            ViewBag.Template = _IComboBox.GetPolicyTemplate(CurrentCompanyId);

            return View(vm);
        }
        public ActionResult Policy(int Id)
        {
            ViewBag.Result = "";
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ViewBag.Action = "Policy";
            BankTransactionVM VM = new BankTransactionVM();
            VM.Id = Id;
            VM.DateBank = DateTime.Now;
            VM.ExchangeRate = 1;
            Policy Policy = CreatePolicy280(Id);
            VM.CC = new List<CostCenterVM>();
            VM.CC = CreateCC(Id);

            VM.DateBank = Policy.OriginalDate.Value;
            VM.Concept = Policy.Concept;
            VM.PolicyVM = new PolicyVM(Policy); 
            foreach (var p in VM.PolicyVM.PolicyItems)
            {
                VM.Concept = p.Concept;
                if (p.Account != "")
                    p.AccountWithDescription = _IPolicyService._Helpers.GetAccount(p.Account).Description;
            }

             


            return View(VM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePolicy(BankTransactionVM vm, int? deleteItem)
        {
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.User = _IComboBox.GetCostCenterUser(CurrentCompanyId, true);
            ViewBag.CostCenter = _IComboBox.GetDepartmentCostCenter(CurrentCompanyId, true);
            ModelState.Clear();
            try
            {
                if (deleteItem != null)
                {
                    vm.PolicyVM.PolicyItems.RemoveAt(deleteItem.Value);
                }
                else
                {
                    if (vm.PolicyVM.Account != null)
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
                            Reference = vm.PolicyVM.Reference,
                            MovementType = TipoMovimiento
                        };

                        if (vm.PolicyVM.PolicyItems == null)
                            vm.PolicyVM.PolicyItems = new List<PolicyItemVM>();

                        vm.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItem));
                    }
                }

            }
            catch { }

            vm.PolicyVM.Ammount = 0;
            vm.PolicyVM.Ammount2 = 0;
            vm.PolicyVM.Concept2 = "";
            vm.PolicyVM.Account = "";


            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);

            return View("Policy", vm);
        }

         

        public Policy CreatePolicy280(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 280;
            _IPolicyService._Helpers._CompanyId = CurrentCompanyId;
            Policy Policy = new Policy();
            try
            {
                var group = _Trav_PolGroupRepository.GetSingle(s => s.Id == Id, i => i.Trav_PolItem.Select(e => e.Trav_Item.Trav_re_Invoice_Item));
                Policy.Concept = group.Trav_Card.NoAccount + " | " + group.Trav_Card.Name + " | " + group.DatePolicy.ToString("yyyy-MM");
                Policy.OriginalDate = group.DatePolicy;
                foreach (var item in group.Trav_PolItem)
                {
                    foreach (var fac in item.Trav_Item.Trav_re_Invoice_Item.Select(s => s.Trav_Invoice))
                    {
                        var Rule = fac.TypeRegion == TypeRegion.Foreign ? fac.Trav_TypeExpense.RulesForeign : fac.Trav_TypeExpense.RulesNational;
                        var days = fac.Days == null ? 0:fac.Days.Value;

                        Rule = fac.Trav_TypeExpense.Days ? Rule * days : Rule;

                        bool IVA16 = false, IVA8 = false;
                        if (Rule >= fac.Total || Rule==0)
                        { 
                            if (fac.Trav_Invoice_Tax.Count > 0)
                            {
                                decimal IVa16 = fac.Trav_Invoice_Tax.Where(a => a.IVA).Sum(st => st.Total);
                                decimal InvoiceRate = fac.ExchangeRate;

                                if (fac.Trav_Invoice_Tax.Any(R => R.IVA && R.Tasa.ToString().Contains("16")))
                                    IVA16 = true;
                                else
                                    IVA16 = false;

                                if (fac.Trav_Invoice_Tax.Any(R => R.IVA && R.Tasa.ToString().Contains("8")))
                                    IVA8 = true;
                                else
                                    IVA8 = false;

                                Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == item.Trav_Item.Trav_Card.Cat_CompanyId_FK).FirstOrDefault()
                                                .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 14).Account;
                               
                                if (IVA8 && IVa16 != 0)
                                {
                                      PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == item.Trav_Item.Trav_Card.Cat_CompanyId_FK).FirstOrDefault()
                                                 .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 43).Account;                                   
                                }


                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _IPolicyService._Helpers.GetAccountString(fac.Trav_TypeExpense.Cat_AccountId_FK),
                                    Ammount = Math.Round((fac.Total-IVa16) * fac.ExchangeRate, 2,MidpointRounding.AwayFromZero),
                                    MovementType = 1,
                                    Concept = Policy.Concept,
                                    DETREFERENCIA = item.Trav_Item.Folio.ToString("0000"),
                                    DETUUID = fac.UUID
                                });


                                if (IVa16 != 0)
                                    Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _IPolicyService._Helpers.GetAccountString(PAGADO_A.Id),
                                    Ammount = Math.Round(IVa16 * InvoiceRate , 2,MidpointRounding.AwayFromZero),
                                    MovementType = 1,
                                    Concept = Policy.Concept,
                                    DETREFERENCIA = fac.Folio,
                                    DETUUID = fac.UUID
                                });

                                if ((item.Trav_Item.Total - fac.Total) != 0)
                                    Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _IPolicyService._Helpers.GetAccountString(item.Trav_Item.Trav_Card.Cat_AccountNDId_FK.Value),
                                    Ammount = (item.Trav_Item.Total - fac.Total) * fac.ExchangeRate,
                                    MovementType = 1,
                                    Concept = Policy.Concept,
                                    DETREFERENCIA = item.Trav_Item.Folio.ToString("0000"),
                                    DETUUID = fac.UUID
                                });


                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _IPolicyService._Helpers.GetAccountString(item.Trav_Item.Trav_Card.Cat_AccountId_FK),
                                    Ammount = (item.Trav_Item.Total) * fac.ExchangeRate,
                                    MovementType = 2,
                                    Concept = Policy.Concept,
                                    DETREFERENCIA = item.Trav_Item.Folio.ToString("0000"),
                                    DETUUID = fac.UUID
                                });

                            } 
                        }
                        else
                        {
                            if (fac.Trav_Invoice_Tax.Any(R => R.IVA && R.Tasa.ToString().Contains("16")))
                                IVA16 = true;
                            else
                                IVA16 = false;

                            if (fac.Trav_Invoice_Tax.Any(R => R.IVA && R.Tasa.ToString().Contains("8")))
                                IVA8 = true;
                            else
                                IVA8 = false;

                            decimal IVa16 = fac.Trav_Invoice_Tax.Where(a => a.IVA).Sum(st => st.Tasa);
                            var AmSubtotal =   IVa16!=0? Rule / (1 + IVa16) : Rule;
                            var AmIva = IVa16 != 0 ? AmSubtotal * IVa16 : 0;


                            Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == item.Trav_Item.Trav_Card.Cat_CompanyId_FK).FirstOrDefault()
                                            .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 14).Account;


                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _IPolicyService._Helpers.GetAccountString(fac.Trav_TypeExpense.Cat_AccountId_FK),
                                Ammount = Math.Round(AmSubtotal * fac.ExchangeRate, 2, MidpointRounding.AwayFromZero),
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETREFERENCIA = item.Trav_Item.Folio.ToString("0000"),
                                DETUUID = fac.UUID
                            });

                            if(AmIva !=0)
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _IPolicyService._Helpers.GetAccountString(PAGADO_A.Id),
                                Ammount = Math.Round(AmIva * fac.ExchangeRate, 2, MidpointRounding.AwayFromZero),
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETREFERENCIA = item.Trav_Item.Folio.ToString("0000"),
                                DETUUID = fac.UUID
                            });

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _IPolicyService._Helpers.GetAccountString(fac.Trav_TypeExpense.Cat_AccountNDId_FK.Value),
                                Ammount = (fac.Total-Rule) * fac.ExchangeRate,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETREFERENCIA = item.Trav_Item.Folio.ToString("0000"),
                                DETUUID = fac.UUID
                            });

                            if ((item.Trav_Item.Total - fac.Total) !=0)
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _IPolicyService._Helpers.GetAccountString(item.Trav_Item.Trav_Card.Cat_AccountNDId_FK.Value),
                                Ammount = (item.Trav_Item.Total - fac.Total) * fac.ExchangeRate,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETREFERENCIA = item.Trav_Item.Folio.ToString("0000"),
                                DETUUID = fac.UUID
                            });


                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _IPolicyService._Helpers.GetAccountString(item.Trav_Item.Trav_Card.Cat_AccountId_FK),
                                Ammount = (item.Trav_Item.Total) * fac.ExchangeRate,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETREFERENCIA = item.Trav_Item.Folio.ToString("0000"),
                                DETUUID = fac.UUID
                            });

                        }
                    }
                }
            }
            catch (Exception ex) { _IPolicyService._Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return Policy;

        }



        public List<CostCenterVM> CreateCC(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 280;
            _IPolicyService._Helpers._CompanyId = CurrentCompanyId;
            List<CostCenterVM> CC = new List<CostCenterVM>();
            try
            {
                var group = _Trav_PolGroupRepository.GetSingle(s => s.Id == Id, i => i.Trav_PolItem.Select(e => e.Trav_Item.Trav_re_Invoice_Item));
            
                foreach (var itemPG in group.Trav_PolItem)
                {
                    if (itemPG.Trav_Item.AllCC)
                    {
                        int Code = 0;
                        var Department = _DepartmentRepository.FindBy(a =>  a.Cat_CompanyId_FK == CurrentCompanyId && a.Active ==true && a.Code=="1000").ToList().Where(i=> int.TryParse(i.Code, out Code)).OrderBy(o => o.Code);
                        decimal rep = itemPG.Trav_Item.Total / Department.Count();
                         
                        foreach (var dep in Department)
                        {  
                                #region Centro de costos DueñoTarjeta
                                CostCenterVM item = new CostCenterVM();
                                item.CostCenter = dep.Code;
                                item.Expenses = rep;
                                item.Comments = itemPG.Trav_Item.Folio.ToString("0000")+" | " + itemPG.Trav_Item.Comments;
                                item.IdCuentaContable = itemPG.Trav_Item.Trav_re_Invoice_Item.FirstOrDefault().Trav_Invoice.Trav_TypeExpense.Cat_AccountId_FK;
                                item.CostCenterId = dep.Id;
                                item.Department = dep.Name; 
                                CC.Add(item);
                                #endregion
                  
                        }
                    }
                    else
                    {
                        foreach (var fac in itemPG.Trav_Item.Trav_re_User_Item)
                        {
                            if (fac.Trav_Item.Trav_re_Invoice_Item.Count() != 0)
                            {
                                var cosc = Convert.ToInt32(fac.Trav_Item.Trav_Card.Department.Code);
                                var cosu = Convert.ToInt32(fac.User.NoEmployee);
                                #region Centro de costos DueñoTarjeta
                                CostCenterVM item = new CostCenterVM();
                                item.CostCenter = (cosc + cosu) + "";
                                item.Expenses = fac.Total;
                                item.Comments = fac.Trav_Item.Folio.ToString("0000") + " | " + itemPG.Trav_Item.Comments;
                                item.IdCuentaContable = fac.Trav_Item.Trav_re_Invoice_Item.FirstOrDefault().Trav_Invoice.Trav_TypeExpense.Cat_AccountId_FK;
                                item.CostCenterId = fac.Trav_Item.Trav_Card.Cat_DepartamentId_FK;
                                item.Department = fac.Trav_Item.Trav_Card.Department.Name;
                                item.UserId = fac.Admin_UserId_FK;
                                item.User = fac.User.FullName;

                                CC.Add(item);
                                #endregion
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _IPolicyService._Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return CC;

        }
        #endregion


        #region Ajax
        public ActionResult LoadLayout()
        {
            List<string> result = new List<string>();
            List<Trav_Item> BE = new List<Trav_Item>();
            bool SeendEmail = false;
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
                    using (TransactionScope scope = new TransactionScope())
                    {
                        int? Folio = _Trav_ItemRepository.GetAll().Where(w => w.Trav_Card.Cat_CompanyId_FK == CurrentCompanyId).Count() > 1 ? _Trav_ItemRepository.GetAll().Where(w => w.Trav_Card.Cat_CompanyId_FK == CurrentCompanyId).Max(s => s.Folio) : 0;
                        Folio = Folio == 0 || Folio == null ? 1 : Folio;
                        foreach (DataRow row in dataTable.Rows)
                        {
                            Trav_Item item = new Trav_Item();
                            item.Status = Model.System.enums.TravelExP.StatusTravelExP.Created;
                            item.Folio = Folio.Value;
                            item.Concept = row.ItemArray[2].ToString().Trim();
                            item.DateBank = Convert.ToDateTime(row.ItemArray[1].ToString());
                            item.Total = Convert.ToDecimal(row.ItemArray[3].ToString());
                            item.Comments = row.ItemArray[4].ToString().Trim();

                            item.Created_Date = DateTime.Now;
                            item.Created_User = CurrentUserId;

                            Trav_Log TL = new Trav_Log();
                            TL.Admin_UserId_FK = CurrentUserId;
                            TL.Status = item.Status;
                            TL.Comments = Resource.Created;
                            TL.Created_Date = DateTime.Now;
                            TL.Created_User = CurrentUserId;

                            item.Trav_Log.Add(TL);

                            string NoAccount = row.ItemArray[0].ToString().Replace(" ", "").Replace("-", "").Trim();

                            if (_Trav_CardRepository.GetAll().Any(a => a.NoAccount == NoAccount && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active == true))
                            {
                                var E = _Trav_CardRepository.GetAll().Single(a => a.NoAccount == NoAccount && a.Cat_CompanyId_FK == CurrentCompanyId && a.Active == true);
                                item.Trav_CardId_FK = E.Id;
                                Trav_re_User_Item RE = new Trav_re_User_Item();
                                RE.Admin_UserId_FK = E.Admin_UserId_FK;
                                RE.Total = item.Total;
                                RE.Status = Model.System.enums.TravelExP.TravItemReject.Authorized;
                                item.Trav_re_User_Item.Add(RE);

                                if (_Trav_ItemRepository.GetAll().Any(a => a.Trav_CardId_FK == E.Id && a.Concept == item.Concept && a.Total == item.Total && a.DateBank == item.DateBank))
                                {
                                    result.Add("Existe el mov " + item.Concept + " en la tarjeta No. " + NoAccount);
                                }
                            }
                            else
                            {
                                result.Add("No existe la tarjeta No. " + NoAccount + " en la lista");
                            }
                            if (item.Trav_CardId_FK != 0)
                                BE.Add(item);

                            Folio = Folio + 1;
                        }

                        if (result.Count == 0)
                        {
                            SeendEmail = true;
                            _Trav_ItemRepository.AddRange(BE);
                            _unitOfWork.Commit();
                            scope.Complete();
                        }
                    }

                    if (SeendEmail)
                    {
                        foreach (var items in BE)
                        {
                            _NotificationServices.TA_Notification(items.Id, 1, "");
                        }
                    }

                }
                string jsonData = JsonConvert.SerializeObject(new { Error = result  });
                return Content(jsonData, "text/plain");
            }
            catch (Exception e)
            { 
                result.Add(Resource.Required);
                string jsonData = JsonConvert.SerializeObject(new { Error = result  });
                return Content(jsonData, "text/plain");
            }
        }

        public ActionResult DeleteUser(int Id, int UserID)
        {
          
            try
            {
                var us = _UserRepository.GetSingle(s => s.Id == UserID);
                var userre = _Trav_re_User_ItemRepository.GetSingle(s => s.Admin_UserId_FK == UserID && s.Trav_ItemId_FK == Id);

                _Trav_re_User_ItemRepository.Delete(userre);
                _unitOfWork.Commit();

                var item = _Trav_ItemRepository.GetSingle(s => s.Id == Id, i => i.Trav_re_User_Item);
                var total = item.Total / item.Trav_re_User_Item.Count();

                foreach (var i in item.Trav_re_User_Item)
                {
                    i.Total = total;
                }

                Trav_Log TL = new Trav_Log();
                TL.Status = item.Status;
                TL.Created_Date = DateTime.Now;
                TL.Created_User = CurrentUserId;
                TL.Admin_UserId_FK = CurrentUserId;
                TL.Comments = Resource.Delete + " " + Resource.User + " : " + us.FullName;

                item.Trav_Log.Add(TL);

                _unitOfWork.Commit(); 

            }
            catch
            {
                return Json(0);
            } 
            return Json(1); 
        }
         
        public ActionResult AddUser(int Id, int UserID)
        {

            try
            {
                var us = _UserRepository.GetSingle(s => s.Id == UserID);
                var Trav_Item = _Trav_ItemRepository.GetSingle(s => s.Id == Id);

                Trav_re_User_Item userre = new Trav_re_User_Item();
                userre.Total = 1;
                userre.Admin_UserId_FK = UserID;
                userre.Trav_ItemId_FK = Id;
                userre.Status = Model.System.enums.TravelExP.TravItemReject.Pendding;

                Trav_Log TL = new Trav_Log();
                TL.Status = Trav_Item.Status;
                TL.Created_Date = DateTime.Now;
                TL.Admin_UserId_FK = CurrentUserId;
                TL.Created_User = CurrentUserId;
                TL.Comments = Resource.Add + " " + Resource.User +" : "+ us.FullName;

                Trav_Item.Trav_Log.Add(TL);
                Trav_Item.Trav_re_User_Item.Add(userre);
                 
                _Trav_ItemRepository.Edit(Trav_Item);
                _unitOfWork.Commit();

                var item = _Trav_ItemRepository.GetSingle(s => s.Id == Id, i => i.Trav_re_User_Item);
                var total = item.Total / item.Trav_re_User_Item.Count();

                foreach (var i in item.Trav_re_User_Item)
                {
                    i.Total = total;
                }
                _unitOfWork.Commit();

                _NotificationServices.TA_Notification(Trav_Item.Id, 2, us.Email);

            }
            catch (Exception e)
            {
                return Json(0);
            }
            return Json(1);
        }

        public ActionResult AuthorizeUser(int Id, int UserID, int Aut)
        {

            try
            {
                var userre = _Trav_re_User_ItemRepository.GetSingle(s => s.Admin_UserId_FK == UserID && s.Trav_ItemId_FK == Id, i=> i.Trav_Item);
                userre.Status = Aut == 1 ? Model.System.enums.TravelExP.TravItemReject.Authorized:Model.System.enums.TravelExP.TravItemReject.Rejected;

                Trav_Log TL = new Trav_Log();
                TL.Status = userre.Trav_Item.Status;
                TL.Created_Date = DateTime.Now;
                TL.Admin_UserId_FK = CurrentUserId;
                TL.Created_User = CurrentUserId;
                TL.Comments = Resource.User+" "+userre.User.FullName + " " + (Aut == 1 ? Resource.Authorized: Resource.Rejected);

                userre.Trav_Item.Trav_Log.Add(TL);

                _Trav_re_User_ItemRepository.Edit(userre);
                _unitOfWork.Commit();

                if (userre.Status == TravItemReject.Rejected)
                { 
                    _NotificationServices.TA_Notification(userre.Trav_Item.Id, 3,"");
                }
            }
            catch
            {
                return Json(0);
            }
            return Json(1);
        }
         
        public ActionResult ValidCFDI()
        {
            List<string> result = new List<string>();
            string total = "";

            try
            {
                int ItemId = Convert.ToInt32(Request.Form["ItemId"]);
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.StreamReader fileContent = new System.IO.StreamReader(file.InputStream);
                 
                    List<string> csvData = new List<string>(); 
                    
                        Comprobante40 ds4 = new Comprobante40();
                        XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                        ds4 = (Comprobante40)serial.Deserialize(file.InputStream);

                        decimal subtotal = Convert.ToDecimal(ds4.SubTotal) - Convert.ToDecimal(ds4.Descuento);

                        total = subtotal.ToString();
                        Trav_Item TravItem = _Trav_ItemRepository.GetSingle(s => s.Id == ItemId);

                        if (TravItem.Trav_Card.Company.RFC != ds4.Receptor.Rfc)
                        {
                            result.Add(Resource.FacError1);
                        }

                    if (ds4.Complemento.TimbreFiscalDigital != null)
                        if (ds4.Complemento.TimbreFiscalDigital.UUID != "" && ds4.Complemento.TimbreFiscalDigital.UUID != null)
                        {
                            string UUID = ds4.Complemento.TimbreFiscalDigital.UUID;

                            if (_Trav_InvoiceRepository.Any(a => a.UUID == UUID && a.TravItemReject != TravItemReject.Rejected))
                            {
                                result.Add(Resource.FacError2);
                            }
                            else if (_PPInvoiceRepository.Any(a => a.UUID == UUID && a.PP_InvoiceStatusID_FK != 9))
                            {
                                result.Add(Resource.FacError2);
                            }
                        }
                         

                        if (CurrentConsultaCFDIService)
                        {
                            if (Convert.ToDateTime(ds4.Fecha).Year == DateTime.Now.Year)
                            {
                                ConsultaCFDIServiceClient CFDI = new ConsultaCFDIServiceClient();
                                String Sello = ds4.Sello.Substring((ds4.Sello.Length - 8), 8);
                                string querySend = "?re=" + ds4.Emisor.Rfc + "&rr=" + ds4.Receptor.Rfc + "&tt=" + ds4.Total + "&id=" + ds4.Complemento.TimbreFiscalDigital.UUID + "&fe=" + Sello;
                                Acuse ac = CFDI.Consulta(querySend);

                                if (ac.Estado != "Vigente")
                                {
                                    result.Add(Resource.FacError3 + ac.Estado);
                                }
                            }
                        }
                    } 
                string jsonData = JsonConvert.SerializeObject(new { Error = result, total = total });
                return Content(jsonData, "text/plain");
            }
            catch (Exception e)
            {
                result.Add(Resource.Required);
                string jsonData = JsonConvert.SerializeObject(new { Error = result, total = total });
                return Content(jsonData, "text/plain");
            }
        }

        public ActionResult AddInvoice()
        {
            List<string> result = new List<string>();
            string total = "";

            try
            {

                int ItemId = Convert.ToInt32(Request.Form["ItemId"]);
                bool National = Convert.ToBoolean(Request.Form["National"]);
                bool TypeRegionb = Convert.ToBoolean(Request.Form["TypeRegion"]);
                string Provider = Convert.ToString(Request.Form["Provider"]);
                int CurrencyId = Convert.ToInt32(Request.Form["CurrencyId"]);
                string Folio = Convert.ToString(Request.Form["Folio"]);
                decimal Amount = Convert.ToDecimal(Request.Form["Amount"]==""?"0": Request.Form["Amount"]);
                DateTime InvoiceDateTime = Convert.ToDateTime(Request.Form["InvoiceDateTime"]);
                int TypeInvoiceId = Convert.ToInt32(Request.Form["TypeInvoiceId"]);
                bool TravExpenesCk = Convert.ToBoolean(Request.Form["TravExpenesCk"]);
                string TravExpenesList = Convert.ToString(Request.Form["TravExpenesList"]); 
                int Days = Convert.ToInt32(Request.Form["Days"] == "" ? "0" : Request.Form["Days"]);
                List<Trav_ItemVM> TravExpenesList_Vm = JsonConvert.DeserializeObject<List<Trav_ItemVM>>(TravExpenesList);
                var item = _Trav_ItemRepository.GetSingle(s=> s.Id== ItemId);

                decimal TotalExpenses = item.Total;

                if (TravExpenesCk)
                {
                    if (TravExpenesList_Vm.Count() == 0)
                    {
                        result.Add(Resource.FacError4);
                    }
                    else
                    {
                        TotalExpenses += TravExpenesList_Vm.Sum(s => s.Total);
                    }
                }


                Trav_Invoice TI = new Trav_Invoice();
                TI.Cat_CompanyId_FK = CurrentCompanyId;
                TI.Trav_TypeExpenseId_FK = TypeInvoiceId;
                TI.TravItemReject = TravItemReject.Authorized;
                TI.TypeRegion = TypeRegionb == true ? TypeRegion.National : TypeRegion.Foreign;
                TI.Created_Date = DateTime.Now;
                TI.Created_User = CurrentUserId;
                TI.ExchangeRate = 1;
                TI.Days = Days;

                if (_Trav_TypeExpenseRepository.GetSingle(s => s.Id == TI.Trav_TypeExpenseId_FK).Days)
                { 
                    if(Days ==0)
                        result.Add( Resource.Days+" "+ Resource.Required );
                }

                if (!National)
                {
                    var Curr = _CurrencyRepository.GetSingle(s => s.Id == CurrencyId, i => i.ExchangeRateHistoric);
                    if (Curr.Id != 1)
                    {
                        if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoiceDateTime))
                        {
                            TI.ExchangeRate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoiceDateTime).ExchangeRate;
                        }
                    }

                    TI.Cat_CurrencyId_FK = CurrencyId;
                    TI.ProviderName = Provider;
                    TI.Folio = Folio;
                    TI.Subtotal = Amount;
                    TI.Total = Amount; 
                    TI.InvoiceDate = InvoiceDateTime;

                    if (TI.Total <= (TotalExpenses / (decimal)1.20) || TI.Total >= (TotalExpenses * (decimal)1.20))
                    {
                        result.Add(Resource.FacError5 + string.Format("{0:c2}", TotalExpenses));
                    }
                }

                 
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase file = Request.Files[i];
                    int fileSize = file.ContentLength;
                    string fileName = file.FileName;
                    string mimeType = file.ContentType;
                    System.IO.StreamReader fileContent = new System.IO.StreamReader(file.InputStream);

                    List<string> csvData = new List<string>();
                    if (file.FileName.Contains(".xml"))
                    {
                        Comprobante40 ds4 = new Comprobante40();
                        XmlSerializer serial = new XmlSerializer(typeof(Comprobante40));
                        ds4 = (Comprobante40)serial.Deserialize(file.InputStream);

                        var Curr = _CurrencyRepository.GetSingle(s => s.Code == ds4.Moneda, inc => inc.ExchangeRateHistoric);
                        if (Curr.Id != 1)
                        {
                            if (Curr.ExchangeRateHistoric.Any(a => a.Created_Date == InvoiceDateTime))
                            {
                                TI.ExchangeRate = Curr.ExchangeRateHistoric.Single(a => a.Created_Date == InvoiceDateTime).ExchangeRate;
                            }
                        }

                        TI.Cat_CurrencyId_FK = Curr.Id;
                        TI.ProviderRFC = ds4.Emisor.Rfc;
                        TI.ProviderName = ds4.Emisor.Nombre;
                        TI.Folio = ds4.Folio;
                        TI.UUID = ds4.Complemento.TimbreFiscalDigital.UUID;
                        TI.Subtotal = Convert.ToDecimal(ds4.SubTotal);
                        TI.Total = Convert.ToDecimal(ds4.Total);
                        TI.InvoiceDate = Convert.ToDateTime(ds4.Fecha);

                        if (TI.Total <= (TotalExpenses / (decimal)1.20) || TI.Total >= (TotalExpenses * (decimal)1.20))
                        {
                            result.Add(Resource.FacError5 + string.Format("{0:c2}", TotalExpenses));
                        }

                        foreach (var concept in ds4.Conceptos)
                        {
                            if (concept.Impuestos != null)
                            {
                                if (concept.Impuestos.Traslados != null)
                                    if (concept.Impuestos.Traslados != null)
                                        foreach (var iva in concept.Impuestos.Traslados)
                                        {
                                            Trav_Invoice_Tax PPT = new Trav_Invoice_Tax();
                                            PPT.IVA = true;
                                            PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                            PPT.TaxCodeSAT = iva.Impuesto;
                                            PPT.Retention = false;
                                            PPT.Total = Convert.ToDecimal(iva.Importe);
                                            TI.Trav_Invoice_Tax.Add(PPT);
                                        }

                                if (concept.Impuestos.Retenciones != null)
                                    foreach (var iva in concept.Impuestos.Retenciones)
                                    {
                                        Trav_Invoice_Tax PPT = new Trav_Invoice_Tax();
                                        PPT.IVA = false;
                                        PPT.Tasa = Convert.ToDecimal(iva.TasaOCuota);
                                        PPT.TaxCodeSAT = iva.Impuesto;
                                        PPT.Retention = true;
                                        PPT.Total = Convert.ToDecimal(iva.Importe);
                                        TI.Trav_Invoice_Tax.Add(PPT);
                                    }
                            }
                        } 

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\AMEX\" + item.Trav_Card.NoAccount + @"\" + item.Folio + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        file.SaveAs(FileDirect + fileName);

                        if (TravExpenesCk)
                        {
                            foreach (var travitems in TravExpenesList_Vm)
                            {
                                var item2 = _Trav_ItemRepository.GetSingle(s => s.Id == travitems.Id);
                                FileDirect = CurrentPathFiles + CurrentCompanyId + @"\AMEX\" + item.Trav_Card.NoAccount + @"\" + item2.Folio + @"\";

                                if (!Directory.Exists(FileDirect))
                                {
                                    Directory.CreateDirectory(FileDirect);
                                }

                                file.SaveAs(FileDirect + fileName);
                            }
                        }

                        Trav_Invoice_File NewFiles = new Trav_Invoice_File();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        TI.Trav_Invoice_File.Add(NewFiles);
                    }
                    else
                    {

                        string FileDirect = CurrentPathFiles + CurrentCompanyId + @"\AMEX\" + item.Trav_Card.NoAccount + @"\" + item.Folio + @"\";

                        if (!Directory.Exists(FileDirect))
                        {
                            Directory.CreateDirectory(FileDirect);
                        }

                        file.SaveAs(FileDirect + fileName);

                        if (TravExpenesCk)
                        {
                            foreach (var travitems in TravExpenesList_Vm)
                            {
                                var item2 = _Trav_ItemRepository.GetSingle(s => s.Id == travitems.Id);
                                  FileDirect = CurrentPathFiles + CurrentCompanyId + @"\AMEX\" + item.Trav_Card.NoAccount + @"\" + item2.Folio + @"\";

                                if (!Directory.Exists(FileDirect))
                                {
                                    Directory.CreateDirectory(FileDirect);
                                }

                                file.SaveAs(FileDirect + fileName);
                            }
                        }

                        Trav_Invoice_File NewFiles = new Trav_Invoice_File();
                        NewFiles.Created_User = CurrentUserId;
                        NewFiles.Created_Date = DateTime.Now;
                        NewFiles.Name = fileName;
                        TI.Trav_Invoice_File.Add(NewFiles);
                    }
                }


                if (result.Count() == 0)
                {
                    if (TravExpenesCk)
                    {
                        Trav_re_Invoice_Item TRI = new Trav_re_Invoice_Item();
                        TRI.Total = item.Total;
                        TRI.Trav_Invoice = TI;
                        item.Status = StatusTravelExP.Complete;
                        item.Modified_Date = DateTime.Now;
                        item.Modified_User = CurrentUserId;

                        Trav_Log TL = new Trav_Log();
                        TL.Status = item.Status;
                        TL.Created_Date = DateTime.Now;
                        TL.Admin_UserId_FK = CurrentUserId;
                        TL.Created_User = CurrentUserId;
                        TL.Comments = Resource.Upload + " " + Resource.Invoice + " " + TI.Folio;

                        item.Trav_Log.Add(TL);
                        item.Trav_re_Invoice_Item.Add(TRI);

                        _NotificationServices.TA_Notification(item.Id, 4, "");

                        foreach (var travitems in TravExpenesList_Vm)
                        {
                            var item2 = _Trav_ItemRepository.GetSingle(s => s.Id == travitems.Id);

                            Trav_re_Invoice_Item TRI2 = new Trav_re_Invoice_Item();
                            TRI2.Total = item2.Total;
                            TRI2.Trav_Invoice = TI;
                            item2.Status = StatusTravelExP.Complete;
                            item2.Modified_Date = DateTime.Now;
                            item2.Modified_User = CurrentUserId;

                            Trav_Log TL2 = new Trav_Log();
                            TL2.Status = item2.Status;
                            TL2.Created_Date = DateTime.Now;
                            TL2.Admin_UserId_FK = CurrentUserId;
                            TL2.Created_User = CurrentUserId;
                            TL2.Comments = Resource.Upload + " " + Resource.Invoice + " " + TI.Folio;

                            item2.Trav_Log.Add(TL2);
                            item2.Trav_re_Invoice_Item.Add(TRI2);

                            _NotificationServices.TA_Notification(item2.Id, 4, "");

                        }
                    }
                    else
                    {
                        Trav_re_Invoice_Item TRI = new Trav_re_Invoice_Item();
                        TRI.Total = item.Total;
                        TRI.Trav_Invoice = TI;
                        item.Status = StatusTravelExP.Complete;
                        item.Modified_Date = DateTime.Now;
                        item.Modified_User = CurrentUserId;

                        Trav_Log TL = new Trav_Log();
                        TL.Status = item.Status;
                        TL.Created_Date = DateTime.Now;
                        TL.Admin_UserId_FK = CurrentUserId;
                        TL.Created_User = CurrentUserId;
                        TL.Comments = Resource.Upload + " " + Resource.Invoice + " " + TI.Folio;

                        item.Trav_Log.Add(TL);
                        item.Trav_re_Invoice_Item.Add(TRI);
                        _NotificationServices.TA_Notification(item.Id, 4, "");
                    }
                    _unitOfWork.Commit();
                }

                string jsonData = JsonConvert.SerializeObject(new { Error = result, total = total });
                return Content(jsonData, "text/plain");
            }
            catch (Exception e)
            {
                result.Add(Resource.Required);
                string jsonData = JsonConvert.SerializeObject(new { Error = result, total = total });
                return Content(jsonData, "text/plain");
            }
        }

        public ActionResult RejectInv(int Id)
        {

            try
            {
                var INV = _Trav_InvoiceRepository.GetSingle(s => s.Id == Id, i=> i.Trav_re_Invoice_Item.Select(r=> r.Trav_Item));

                INV.TravItemReject = TravItemReject.Rejected;
                INV.Modified_Date = DateTime.Now;
                INV.Modified_User = CurrentUserId;


                foreach (var item in INV.Trav_re_Invoice_Item)
                {
                    item.Trav_Item.Status = StatusTravelExP.Created;

                    Trav_Log TL = new Trav_Log();
                    TL.Status = item.Trav_Item.Status;
                    TL.Created_Date = DateTime.Now;
                    TL.Created_User = CurrentUserId;
                    TL.Admin_UserId_FK = CurrentUserId;
                    TL.Comments = Resource.Reject + " " + Resource.Invoice + " : " + INV.Folio;

                    item.Trav_Item.Trav_Log.Add(TL);  
                }

                _Trav_InvoiceRepository.Edit(INV);
                _unitOfWork.Commit();

            }
            catch
            {
                return Json(0);
            }
            return Json(1);
        }

        public ActionResult LoadTravExpense(int Id)
        {
            List<Trav_ItemVM> result = new List<Trav_ItemVM>();
            try
            { 
                var Trav_Item = _Trav_ItemRepository.GetSingle(s =>   s.Id == Id);

                var item = _Trav_ItemRepository.GetAll().Where(w => w.Id != Id && w.Trav_CardId_FK == Trav_Item.Trav_CardId_FK && w.Status == StatusTravelExP.Created).ToList();

                foreach (var it in item)
                {
                    result.Add(new Trav_ItemVM(it));
                }

                return Json(result);
            }
            catch
            {
                return Json(0);
            } 
        }

        public ActionResult SaveStatus(int Id, int statusId, string Comment, bool AllCC)
        {

            try
            { 
                var item = _Trav_ItemRepository.GetSingle(s => s.Id == Id, i => i.Trav_re_User_Item);

                item.AllCC = AllCC;
                item.Status = (StatusTravelExP)statusId;
                item.Modified_Date = DateTime.Now;
                item.Modified_User = CurrentUserId;

                Trav_Log TL = new Trav_Log();
                TL.Status = item.Status;
                TL.Created_Date = DateTime.Now;
                TL.Created_User = CurrentUserId;
                TL.Admin_UserId_FK = CurrentUserId;
                TL.Comments = Resource.ChangeStatus +" : "+ Comment;

                item.Trav_Log.Add(TL);

                _unitOfWork.Commit();

            }
            catch
            {
                return Json(0);
            }
            return Json(1);
        }

        //Layout Articulos
        public ActionResult DownloadTravExpenseLayout()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/TravExpenseLayout.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "TravExpenseLayout.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }



        public ActionResult SaveClosed(DateTime DateStartSave)
        { 
            try
            {
                foreach (var tar in _Trav_CardRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId && w.Active == true
                && w.Trav_Item.Any(a=> a.DateBank.Year == DateStartSave.Year && a.DateBank.Month == DateStartSave.Month) && w.Trav_PolGroup.Count()==0))
                {
                    Trav_PolGroup PG = new Trav_PolGroup();

                    PG.Created_Date = DateTime.Now;
                    PG.Created_User = CurrentUserId;
                    PG.DatePolicy = DateStartSave;
                    PG.Trav_CardId_FK = tar.Id;


                    List<Trav_PolItem> PI = _Trav_ItemRepository.GetAll().Where(w => w.Trav_CardId_FK == tar.Id && w.DateBank.Year == DateStartSave.Year && w.DateBank.Month == DateStartSave.Month).ToList()
                        .Select(s => new Trav_PolItem { Trav_ItemId_FK = s.Id }).ToList();
                    PG.Trav_PolItem = PI;

                    _Trav_PolGroupRepository.Add(PG);
                }
                _unitOfWork.Commit();

                return Json(1);
            }
            catch (Exception e)
            {
                return Json(0);
            }
        }
        #endregion

        private IEnumerable<SelectListItem> CbmStatusSave
        {
            get
            {
                yield return new SelectListItem { Text = Resource.Authorized, Value = "2" };
                yield return new SelectListItem { Text = Resource.DeudoresDiversos, Value = "5" };
                yield return new SelectListItem { Text = Resource.NoDeducible, Value = "3" };

            }
        }
        private IEnumerable<SelectListItem> CbmStatus
        {
            get
            {
                yield return new SelectListItem { Text = Resource.New2, Value = "1" };
                yield return new SelectListItem { Text = Resource.Authorized, Value = "2" };
                yield return new SelectListItem { Text = Resource.Complete, Value = "4" };
                yield return new SelectListItem { Text = Resource.NoDeducible, Value = "3" };
                yield return new SelectListItem { Text = Resource.DeudoresDiversos, Value = "5" };

            }
        }
    }
}