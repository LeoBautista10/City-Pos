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
using ITNS.ERP.Data.Extensions.Finance;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using ITNS.ERP.Web.ViewModels.Bank;
using static ITNS.ERP.Services.PolicyServices.Constantes;

namespace ITNS.ERP.Web.Areas.Sync.Controllers
{
    public class PolicyProcessController : BaseController
    {
        #region Properties
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        private readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;
        private readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        private readonly IEntityBaseRepository<SyncPOLDetail> _SyncPOLDetailRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<Policy> _PolicyRepository;
        private readonly IEntityBaseRepository<PolicyItem> _PolicyItemRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<PolicyProcessType> _PolicyProcessTypeRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Reception> _ReceptionRepository;
        private readonly IEntityBaseRepository<ReceptionItem> _ReceptionItemRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<PurchaseOrderItem> _PurchaseOrderItemRepository;

        private readonly IEntityBaseRepository<DocumentWarehouse> _DocumentWarehouseRepository;
        private readonly IEntityBaseRepository<DocumentWarehouseItemLot> _DocumentWarehouseItemLotRepository;

        private readonly IEntityBaseRepository<ReturnDocumentWarehouse> _ReturnDocumentWarehouseRepository;
        private readonly IEntityBaseRepository<ReturnDocumentWarehouseItem> _ReturnDocumentWarehouseItemRepository;

        private readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;

        private readonly IEntityBaseRepository<PlanningHead> _PlanningHeadRepository;
        private readonly IEntityBaseRepository<PlanningClose> _PlanningCloseRepository;

        private readonly IEntityBaseRepository<PPTransactionInvoice> _PPTransactionInvoiceRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;

        private readonly IEntityBaseRepository<CFDI_TransactionInvoice> _TransactionInvoiceRepository;

        private readonly IEntityBaseRepository<Adjust> _AdjustRepository;
        private readonly IEntityBaseRepository<Transfer> _TransferRepository;
        private readonly IEntityBaseRepository<ConvertMP> _ConvertMPRepository;
        private readonly IEntityBaseRepository<BoxCut> _BoxCutRepository;
        private readonly IEntityBaseRepository<Model.PickingList> _PickingListRepository;

        private readonly IEntityBaseRepository<ErrorLog> _ErrorLogRepository;

        private readonly IEntityBaseRepository<ManualPolicy> _ManualPolicyRepository;
        private readonly IEntityBaseRepository<ManualPolicyItem> _ManualPolicyItemRepository;
        private readonly IEntityBaseRepository<POConsignacionLog> _POConsignacionLogRepository;

        protected readonly IComboBox _IComboBox;
        protected readonly PolicyService _IPolicyService;
        #endregion

        #region Constructor 
        public PolicyProcessController(
            IEntityBaseRepository<Company> CompanyRepository
            ,IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository
            , IEntityBaseRepository<SyncPOL> SyncPOLRepository
            ,IEntityBaseRepository<SyncPOLDetail> SyncPOLDetailRepository
            ,IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Account> AccountRepository
            , IEntityBaseRepository<Policy> PolicyRepository
            , IEntityBaseRepository<BoxCut> BoxCutRepository
            , IEntityBaseRepository<PolicyItem> PolicyItemRepository
            ,IEntityBaseRepository<Parameter> ParameterRepository
            ,IEntityBaseRepository<PolicyProcessType> PolicyProcessTypeRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            ,IEntityBaseRepository<Reception> ReceptionRepository
            , IEntityBaseRepository<ReceptionItem> ReceptionItemRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<PurchaseOrderItem> PurchaseOrderItemRepository

            ,IEntityBaseRepository<DocumentWarehouse> DocumentWarehouseRepository
            , IEntityBaseRepository<DocumentWarehouseItemLot> DocumentWarehouseItemLotRepository

            , IEntityBaseRepository<ReturnDocumentWarehouse> ReturnDocumentWarehouseRepository
            , IEntityBaseRepository<ReturnDocumentWarehouseItem> ReturnDocumentWarehouseItemRepository

            , IEntityBaseRepository<BankTransaction> BankTransactionRepository

            , IEntityBaseRepository<PlanningHead> PlanningHeadRepository
            , IEntityBaseRepository<PlanningClose> PlanningCloseRepository

            , IEntityBaseRepository<PPTransactionInvoice> PPTransactionInvoiceRepository
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository

            ,IEntityBaseRepository<CFDI_TransactionInvoice> TransactionInvoiceRepository
            , IEntityBaseRepository<Adjust> AdjustRepository
            , IEntityBaseRepository<Transfer> TransferRepository
            , IEntityBaseRepository<ConvertMP> ConvertMPRepository

            , IEntityBaseRepository<ErrorLog> ErrorLogRepository

            , IEntityBaseRepository<ManualPolicy> ManualPolicyRepository
            , IEntityBaseRepository<ManualPolicyItem> ManualPolicyItemRepository
            , IEntityBaseRepository<Model.PickingList> PickingListRepository
            , IEntityBaseRepository<POConsignacionLog> POConsignacionLogRepository

            , IComboBox IComboBox
            , PolicyService IPolicyService
            ,IUnitOfWork unitOfWork
            ) : base(unitOfWork)
        {
            _PickingListRepository = PickingListRepository;
            _CompanyRepository = CompanyRepository;
            _InvoiceRepository = InvoiceRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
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
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _ReceptionRepository = ReceptionRepository;
            _ReceptionItemRepository = ReceptionItemRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _PurchaseOrderItemRepository = PurchaseOrderItemRepository;
            _BoxCutRepository = BoxCutRepository;
            _DocumentWarehouseRepository = DocumentWarehouseRepository;
            _DocumentWarehouseItemLotRepository = DocumentWarehouseItemLotRepository;

            _ReturnDocumentWarehouseRepository = ReturnDocumentWarehouseRepository;
            _ReturnDocumentWarehouseItemRepository = ReturnDocumentWarehouseItemRepository;

            _BankTransactionRepository = BankTransactionRepository;

            _PlanningHeadRepository = PlanningHeadRepository;
            _PlanningCloseRepository = PlanningCloseRepository;

            _PPTransactionInvoiceRepository = PPTransactionInvoiceRepository;
            _PPInvoiceRepository = PPInvoiceRepository;

            _TransactionInvoiceRepository = TransactionInvoiceRepository;

            _AdjustRepository = AdjustRepository;
            _TransferRepository = TransferRepository;
            _ConvertMPRepository = ConvertMPRepository;

            _ErrorLogRepository = ErrorLogRepository;
            _POConsignacionLogRepository = POConsignacionLogRepository;
            _ManualPolicyRepository = ManualPolicyRepository;

        }
        #endregion

        #region Actions

        public ActionResult Index()
        {
            ViewBag.Result = "";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int process, int Id, int? Optional)
        {
            bool success = false;
            int result = 0;
            try
            {
                result=  _IPolicyService.CreatePolicy(process, Id, CurrentCompanyId, Optional==null?0:Optional.Value);
                if (result > 0)
                    success = true;
            }
            catch { success = false; }

            if (success) 
                ViewBag.Result = Resource.SuccessfullyProcessed + " " + result; 
            else 
                ViewBag.Result = Resource.Error; 

            return View(); 
        }
         

        public ActionResult CreatePolicys()
        {
            int month = DateTime.Now.Month;
            int year = DateTime.Now.Year;

            DateTime DateStart = new DateTime(year, month, 1);
            DateTime DateEnd = DateTime.Now;

            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;

            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.Result = "";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePolicys(int process, DateTime  DateStart, DateTime  DateEnd )
        {
            bool success = false;
            string result = "";
            List<int> ProcessId = new List<int>();
            ViewBag.PolicyProcess = _IComboBox.GetPolicyProcess();
            ViewBag.Result = "";
            ViewBag.DateStart = DateStart;
            ViewBag.DateEnd = DateEnd;
            try
            {
                ProcessId = ItemsToProcess(process, DateStart, DateEnd);
                foreach (var Id in ProcessId)
                {
                    result += _IPolicyService.CreatePolicy(process, Id, CurrentCompanyId) +", ";
                }
                if (result != "")
                    success = true;
            }
            catch { success = false; }

            if (success)
                ViewBag.Result = Resource.SuccessfullyProcessed + " " + result;
            else
                ViewBag.Result = Resource.Error;

            return View();
        }


        public ActionResult ManualPolyce()
        {
            ViewBag.Result = "";
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            BankTransactionVM VM = new BankTransactionVM();
            VM.DateBank = DateTime.Now;
            VM.ExchangeRate = 1;
            return View(VM);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ManualPolyce(BankTransactionVM vm)
        {
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true); 
            ModelState.Clear();

            if (vm.Concept =="" || vm.Concept==null)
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
                        ModelState.AddModelError("DateBank", Resource.ErrorPeriod);
                }
                else
                {
                    DateTime StartDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddMonths(Period.Value * -1);
                    if (Convert.ToDateTime(vm.DateBank) < StartDate)
                        ModelState.AddModelError("DateBank", Resource.ErrorPeriod);
                }

                if (ModelState.IsValid)
                {
                    int count = 1;
                    if (_SyncPOLRepository.GetAll().Any(w => w.Sys_PolicyProcessTypeId_FK == 251))
                         count = _SyncPOLRepository.GetAll().Where(w => w.Sys_PolicyProcessTypeId_FK == 251).Max(s=> s.ReferenceId) + 1;

                    if (vm.PolicyVM.PolicyItems.Sum(s => s.Ammount1) == vm.PolicyVM.PolicyItems.Sum(s => s.Ammount2))
                    {
                        #region Póliza  

                        Policy Policy = new Policy();
                        Policy.Concept = vm.Concept;
                        Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                        Policy.RecordType = 251;
                        Policy.Sys_PolicyProcessTypeId_FK = 251;
                        Policy.OriginalDate =vm.DateBank;

                        List<PolicyItem> PolicyItems = new List<PolicyItem>();
                        foreach (PolicyItemVM PolicyItemVM in vm.PolicyVM.PolicyItems)
                        {
                            PolicyItems.Add(new PolicyItem
                            {
                                Account = PolicyItemVM.Account,
                                Concept = PolicyItemVM.Concept == null ? vm.Concept : PolicyItemVM.Concept,
                                MovementType = PolicyItemVM.Ammount1 != 0 ? 1 : 2,
                                Ammount = PolicyItemVM.Ammount1 != 0 ? PolicyItemVM.Ammount1 : PolicyItemVM.Ammount2
                            });  
                        }
                        Policy.PolicyItems = PolicyItems;


                        int newId = _IPolicyService._Helpers.CreatePolicyWhitTemplate(CurrentCompanyId, Policy, count);
                        if (newId != 0)
                        {
                            return RedirectToAction("Detail", "Accounting", new { id = newId});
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
            ViewBag.Action = "ManualPolyce";
             
            ViewBag.Template = _IComboBox.GetPolicyTemplate(CurrentCompanyId);

            return View("ManualPolyce", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePolicy(BankTransactionVM vm, int? deleteItem)
        {
            ViewBag.Title = Resource.ManualPolicyGeneration;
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
                            MovementType = TipoMovimiento
                        };

                        if (vm.PolicyVM.PolicyItems == null)
                            vm.PolicyVM.PolicyItems = new List<PolicyItemVM>();

                        vm.PolicyVM.PolicyItems.Add(new PolicyItemVM(PolicyItem));
                    }
                }

            }
            catch { }

            vm.PolicyVM.Ammount = vm.PolicyVM.PolicyItems.Sum(s=> s.Ammount1);
            vm.PolicyVM.Ammount2 = vm.PolicyVM.PolicyItems.Sum(s => s.Ammount2);
            vm.PolicyVM.Concept2 = "";
            vm.PolicyVM.Account = "";


            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true); 
             
            return View("ManualPolyce",vm);
        }
         
        public ActionResult Clone(int id)
        {
            ViewBag.Result = "";
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            BankTransactionVM VM = new BankTransactionVM();
            VM.DateBank = DateTime.Now;
            VM.ExchangeRate = 1;

            try
            {
                var pol = _SyncPOLRepository.GetSingle(a => a.Id == id, a => a.SyncPOLDetail);
                VM.DateBank = pol.Record_Original_Date;
                VM.ExchangeRate = pol.ExchangeRate;
                VM.PolicyVM = new PolicyVM(pol, true);
                VM.Concept = pol.Concept;
                VM.Id = id;
                VM.DateBank = DateTime.Now;
                VM.ExchangeRate = 1;
            }
            catch
            { }
            return View("ManualPolyce",VM);
        }

        public ActionResult Edit(int id)
        {
            ViewBag.Result = "";
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            BankTransactionVM VM = new BankTransactionVM();
            VM.DateBank = DateTime.Now;
            VM.ExchangeRate = 1;

            try
            {
                var pol = _SyncPOLRepository.GetSingle(a => a.Id == id, a => a.SyncPOLDetail);
                VM.DateBank = pol.Record_Original_Date;
                VM.ExchangeRate = pol.ExchangeRate;
                VM.PolicyVM = new PolicyVM(pol);
                VM.Concept = pol.Concept;
                VM.Id = id;
            }
            catch
            { }
            return View(VM);
        }
         
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(BankTransactionVM vm)
        {
            ViewBag.Accounts = _IComboBox.GetAccount(CurrentCompanyId, true);
            ModelState.Clear();

            if (vm.Concept == "" || vm.Concept == null)
            {
                ModelState.AddModelError("Concept", Resource.Required);
            }

            try
            {
                var Policy = _SyncPOLRepository.GetSingle(a => a.Id == vm.Id, a => a.SyncPOLDetail);
                if (Policy == null)
                    return RedirectToAction("SyncPOL");

                _IPolicyService._Helpers._CompanyId = CurrentCompanyId;

                if (ModelState.IsValid)
                {  
                    if (vm.PolicyVM.PolicyItems.Sum(s => s.Ammount1) == vm.PolicyVM.PolicyItems.Sum(s => s.Ammount2))
                    {
                        #region Póliza  

                        Policy.Concept = vm.Concept; 
                        Policy.Record_Original_Date = vm.DateBank;
                        Policy.ExchangeRate = vm.ExchangeRate;
                        string UUID = "";

                        List<PolicyItem> PolicyItems = new List<PolicyItem>();
                        var SyncPOLDetail = Policy.SyncPOLDetail.ToList();
                        foreach (var i in SyncPOLDetail)
                        {
                            UUID = i.DETUUID;
                            _SyncPOLDetailRepository.Delete(i);

                        }
                        _unitOfWork.Commit();
                        Policy = _SyncPOLRepository.GetSingle(a => a.Id == vm.Id, a => a.SyncPOLDetail);

                        foreach (PolicyItemVM PolicyItemVM in vm.PolicyVM.PolicyItems)
                        {
                            SyncPOLDetail detail = _IPolicyService._Helpers.CreateDetail(Policy);

                            int _Currency = 1;
                            int SinAfectar = 2;

                            var AccountItemd = _IPolicyService._Helpers.GetAccount(PolicyItemVM.Account);
                            detail.IdCuentaContable = AccountItemd.Id;
                            detail.DETREFERENCIA = PolicyItemVM.Reference;
                            detail.IDEMPRESA = Policy.Cat_CompanyId_FK.ToString().Trim();
                            detail.NOMEMPRESA = Policy.Company.Name;

                            detail.ENCUUID = UUID;
                            detail.DETUUID = UUID; 

                            detail.ENCIDPOLIZA = Policy.Folio.ToString();
                            detail.ENCCLASE = SinAfectar.ToString();
                            detail.ENCCONCEPTO = Policy.Concept;
                            detail.ENCTIPO = Policy.PolicyType.ToString();
                            detail.ENCFECHA = Policy.Record_Original_Date;

                            detail.DETCTACODIGO = PolicyItemVM.Account;
                            detail.DETCTACODIGOCTAACUMULADA = _IPolicyService._Helpers.GetParentAccountString(AccountItemd);

                            detail.DETCTADEMAYOR = Convert.ToInt32(CuentaDeMayor.No).ToString();
                            detail.DETCTATIPO = Convert.ToInt32(CuentaTipo.ActivoAcreedora).ToString();

                            detail.DETIMPORTE = PolicyItemVM.Ammount1 + PolicyItemVM.Ammount2;
                            detail.DETCONCEPTO = detail.ENCCONCEPTO;
                            detail.DETCTANOMBRE = AccountItemd.Description;

                            detail.DETTIPOMOVTO = Convert.ToInt32(PolicyItemVM.MovementType).ToString();

                            detail.DETCTAMONEDA = _Currency.ToString();

                            detail.CargoAbono = Convert.ToInt32(PolicyItemVM.MovementType);

                            Policy.SyncPOLDetail.Add(detail);
                        }
                        Policy.Ammount = Policy.SyncPOLDetail.Where(w => w.DETTIPOMOVTO == "1").Sum(s => s.DETIMPORTE);
                        _SyncPOLRepository.Edit(Policy);
                        _unitOfWork.Commit();

                        return RedirectToAction("Detail", "Accounting", new { id = Policy.Id });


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
            ViewBag.Action = "Edit";

            ViewBag.Template = _IComboBox.GetPolicyTemplate(CurrentCompanyId);

            return View("Edit", vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreatePolicyEdit(BankTransactionVM vm, int? deleteItem)
        {
            ViewBag.Title = Resource.ManualPolicyGeneration;
            ModelState.Clear();
            try
            {
                _IPolicyService._Helpers._CompanyId = CurrentCompanyId;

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
                            MovementType = TipoMovimiento,
                            Reference = vm.PolicyVM.Reference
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

            return View("Edit", vm);
        }
        #endregion
 

        #region Private
          

        private List<int> ItemsToProcess(int PolicyProcessTypeId, DateTime DateStart, DateTime DateEnd)
        {
            List<int> result = new List<int>();

            switch (PolicyProcessTypeId)
            {
                case 100: // Facturacion de cliente  
                    result = _InvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                    && w.Cat_TypeInvoiceId_FK == 1
                    && w.InvoiceStatusId_FK != 9 ).Select(s => s.Id).ToList();
                    break;
                case 101:
                    break;
                case 102:
                    break;
                case 103:
                    break;
                case 104:// Facturacion de cliente anticipo  
                    result = _InvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                    && w.Cat_TypeInvoiceId_FK == 4
                    && w.InvoiceStatusId_FK != 9).Select(s => s.Id).ToList();
                    break;
                case 105: // Facturacion de cliente servicio  
                    result = _InvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                    && w.Cat_TypeInvoiceId_FK == 5
                    && w.InvoiceStatusId_FK != 9).Select(s => s.Id).ToList();
                    break;
                case 106:
                    break;
                case 110:///NC devolucion Cliente 
                    result = _InvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                    && w.Cat_TypeInvoiceId_FK == 3
                    && w.InvoiceStatusId_FK != 9).Select(s => s.Id).ToList();
                    break;
                case 111:
                    break;
                case 112:
                    break;
                case 113:
                    break;
                case 115:
                    break;
                case 120:// Recepcion 
                    result = _ReceptionRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                      && w.Cat_CompanyId_FK == CurrentCompanyId
                      && w.Cancel == false).Select(s => s.Id).ToList();
                    break;
                case 121:
                    break;
                case 122:
                    break;
                case 123:
                    result = _POConsignacionLogRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                      && w.PurchaseOrder.Cat_CompanyId_FK == CurrentCompanyId ).Select(s => s.Id).ToList();
                    break;
                case 124:
                    result = _POConsignacionLogRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                      && w.PurchaseOrder.Cat_CompanyId_FK == CurrentCompanyId).Select(s => s.Id).ToList();
                    break;
                case 125:
                    result = _POConsignacionLogRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                      && w.PurchaseOrder.Cat_CompanyId_FK == CurrentCompanyId).Select(s => s.Id).ToList();
                    break;
                case 126:
                    result = _POConsignacionLogRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                      && w.PurchaseOrder.Cat_CompanyId_FK == CurrentCompanyId).Select(s => s.Id).ToList();
                    break;
                case 130://Vale de almacen
                    result = _DocumentWarehouseRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                      && w.Cat_CompanyId_FK == CurrentCompanyId ).Select(s => s.Id).ToList();
                    break;
                case 131://Vale de regreso
                    result = _ReturnDocumentWarehouseRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                      && w.DocumentWarehouse.Cat_CompanyId_FK == CurrentCompanyId).Select(s => s.Id).ToList();
                    break;
                case 140: ///Corte de Caja 
                    result = _BoxCutRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                     && w.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                     && w.Status == Model.System.enums.Retail.StatusBoxCut.Completo).Select(s => s.Id).ToList();
                    break;
                case 180:
                    break;
                case 190: // Cuenta por Conbrar
                    result = _BankTransactionRepository.GetAll().Where(w => (w.Date_Bank >= DateStart && w.Date_Bank <= DateEnd)
                     && w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                     && w.Cat_TypeTransactionId_FK == 3
                     && w.Bank.Is_PettyCash == false
                     && w.Deposit != 0
                     && w.TransactionInvoice.Count()!=0).Select(s => s.Id).ToList();
                    break; 
                case 200: ///NC Descuento Cliente 
                    result = _InvoiceRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                    && w.Cat_TypeInvoiceId_FK == 2
                    && w.InvoiceStatusId_FK != 9).Select(s => s.Id).ToList();
                    break;
                case 201:
                    break;
                case 210:// Caja Chica
                    result = _BankTransactionRepository.GetAll().Where(w => (w.Date_Bank >= DateStart && w.Date_Bank <= DateEnd)
                    && w.Bank.Is_PettyCash == true && w.Bank.Cat_CompanyId_FK == CurrentCompanyId 
                    && (w.StatusEX  == Model.System.enums.Bank.StatusTransaction.Authorized 
                    || w.StatusEX == Model.System.enums.Bank.StatusTransaction.Deposit)).Select(s => s.Id).ToList();
                    break;
                case 220: // Facturas proveedor
                    result = _PPInvoiceRepository.GetAll().Where(w => w.PP_InvoiceStatusID_FK != 9 && w.CreditNote == false
                    && (w.InvoiceDate >= DateStart && w.InvoiceDate <= DateEnd)
                    && w.Cat_CompanyId_FK == CurrentCompanyId
                    && (w.PPTransactionInvoice.Count()==0
                    || w.PPTransactionInvoice.Any(a => a.BankTransaction.Bank.Is_PettyCash == false))).Select(s => s.Id).ToList();
                    break;
                case 221:
                    break;
                case 222:
                    break;
                case 223:
                    break;
                case 224: //NC de proveedor
                    result = _PPInvoiceRepository.GetAll().Where(w => (w.InvoiceDate >= DateStart && w.InvoiceDate <= DateEnd)
                    && w.CreditNote == true && w.Cat_CompanyId_FK == CurrentCompanyId && w.PP_InvoiceStatusID_FK != 9).Select(s => s.Id).ToList();
                break;
                case 226:
                    break;
                case 230: // Cuenta por pagar
                    result = _BankTransactionRepository.GetAll().Where(w => (w.Date_Bank >= DateStart && w.Date_Bank <= DateEnd)
                     && w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                     && w.Cat_TypeTransactionId_FK == 2
                     && w.Bank.Is_PettyCash == false
                     && w.PPTransactionInvoice.Count() != 0).Select(s => s.Id).ToList();
                    break;
                case 233:
                    break;
                case 234: // Aplicacion de anticipo proveedor
                    result = _BankTransactionRepository.GetAll().Where(w => (w.Date_Bank >= DateStart && w.Date_Bank <= DateEnd)
                       && w.Bank.Cat_CompanyId_FK == CurrentCompanyId
                       && w.Cat_TypeTransactionId_FK == 8
                       && w.Cat_ProviderId_FK != null
                       && w.Bank.Is_PettyCash == false
                       && w.PPTransactionInvoice.Count() != 0).Select(s => s.Id).ToList(); 
                    break;
                case 240: // Traspassos entre bancos
                    result = _BankTransactionRepository.GetAll().Where(w => (w.Date_Bank >= DateStart && w.Date_Bank <= DateEnd)
                        && w.Bank.Cat_CompanyId_FK == CurrentCompanyId 
                        && w.Withdraw !=0
                        && w.Cat_TypeTransactionId_FK == 4 
                        && w.Cat_BankDesId_FK != null).Select(s => s.Id).ToList();
                    break;
                case 250:
                    break;
                case 260:
                    break;
                case 270:
                    break;
                case 310:
                    break;
                case 311:
                    break;
                case 320: 
                    result = _AdjustRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                        && w.Cat_CompanyId_FK == CurrentCompanyId ).Select(s => s.Id).ToList();
                    break;
                case 321:
                    result = _PickingListRepository.GetAll().Where(w => (w.Created_Date >= DateStart && w.Created_Date <= DateEnd)
                        && w.Sale.Cat_CompanyId_FK == CurrentCompanyId
                        && w.ExitInventoryManual == true
                        && w.SA_StatusId_FK != 130).Select(s => s.Id).ToList();
                    break;
                case 410:
                    break;
                case 510:
                    break;
                case 511:
                    break;
                case 512:
                    break;
                case 610:
                    break;
                case 910:
                    break;
                default:
                    break;
            }

            try
            {
                if (result.Count != 0)
                {
                    _SyncPOLDetailRepository.DeleteWhere(w => result.Contains(w.SyncPOL.ReferenceId) && w.SyncPOL.Sys_PolicyProcessTypeId_FK == PolicyProcessTypeId && w.SyncPOL.Cat_CompanyId_FK == CurrentCompanyId);
                    _SyncPOLRepository.DeleteWhere(w => result.Contains(w.ReferenceId) && w.Sys_PolicyProcessTypeId_FK == PolicyProcessTypeId && w.Cat_CompanyId_FK == CurrentCompanyId);
                    _unitOfWork.Commit();
                }
            }
            catch
            {
                return new List<int>();
            }

            return result;
        }


        private int _PolicyItemsCount(int Sys_PolicyProcessTypeId_FK)
        {
            return _SyncPOLRepository.FindBy(a => a.Sys_PolicyProcessTypeId_FK == Sys_PolicyProcessTypeId_FK && a.Cat_CompanyId_FK == CurrentCompanyId && a.ReferenceId > 0).Count();
        }
         

        private string PolicyProcessQuery(double Sys_PolicyProcessTypeId_FK)
        {
            string sql = "";

            //  Movimientos de almacén
            int HistoricalTypeMovementId = WarehouseHistoricalTypeMovement(Sys_PolicyProcessTypeId_FK);

            switch (Sys_PolicyProcessTypeId_FK)
            {

                case -1: //  Corrección de bugs del proceso de creación de pólizas
                    sql = @"UPDATE [Tb_Pol_SyncPOL] SET Concept = CAST(REPLACE(CAST(Concept as NVarchar(MAX)),'Costo de Venta Costo de Venta','Costo de Venta') AS NText)";
                    break;

                case 0: //  Actualizar Pólizas
                    sql = @"UPDATE [Tb_Pol_SyncPOL] SET ReferenceId = @ReferenceId WHERE Id = @Id;";
                    break;

                case 100:   //  Facturas en Pólizas
                case 104:
                case 105:
                    sql = @"SELECT Id,
                    CAST(REPLACE(LEFT([Concept],13), 'Factura','') as int) as Folio, ReferenceId
                    FROM [Tb_Pol_SyncPOL]
                    WHERE [Sys_PolicyProcessTypeId_FK]=" + Sys_PolicyProcessTypeId_FK.ToString() + ";";
                    break;

                case 100.1: //  Facturas
                case 104.1:
                case 105.1:
                    sql = @"SELECT Id, Id as Folio, Id as ReferenceId FROM [Tb_CFDI_Invoice] WHERE Folio = @Folio;";
                    break;

                case 101:
                    sql = @"SELECT Id,
                    CAST(REPLACE(LEFT([Concept],28), 'Costo de Venta Factura','') as int) as Folio, ReferenceId
                    FROM [Tb_Pol_SyncPOL]
                    WHERE [Sys_PolicyProcessTypeId_FK]=101
                    ";
                    break;

                case 101.1: //  Facturas
                    sql = @"SELECT Id, Id as Folio, Id as ReferenceId FROM [Tb_CFDI_Invoice] WHERE Folio = @Folio;";
                    break;


                case 111:   //  Facturas canceladas en Pólizas
                    sql = @"SELECT Id,
                    CAST(REPLACE(LEFT([Concept],7), 'NC','') as int) as Folio, 0 as ReferenceId
                    FROM [Tb_Pol_SyncPOL]
                    WHERE [Sys_PolicyProcessTypeId_FK]=111;
                    ";
                    break;

                case 111.1: //  Factura cancelada
                    sql = @"SELECT 0 as Id, [InvoiceId_NC] as Folio, [InvoiceId_OR]  as ReferenceId FROM [Tb_CFDI_InvoiceRelation] WHERE [InvoiceId_NC] IN 
                    (
                        SELECT Id FROM [Tb_CFDI_Invoice]
                        WHERE Folio = @Folio
                    );";
                    break;


                case 120:   //  Recepción de material
                    sql = @"SELECT Id,
                    CAST(REPLACE(LEFT([Concept],26), 'Recepción material OC','') as int) as Folio, ReferenceId
                    FROM [Tb_Pol_SyncPOL]
                    WHERE [Sys_PolicyProcessTypeId_FK]=120
                    ";
                    break;

                case 120.1:
                case 130.1:
                case 131.1:
                    sql = @"SELECT 0 as Id, Folio, Id as ReferenceId FROM Tb_WHS_Warehouse_LotItem WHERE Folio=@Folio;";
                    break;

                case 130:   //  Vale de almacén
                    sql = @"SELECT Id,
                    CAST(REPLACE(LEFT([Concept],14), 'VALE # VAL','') as int) as Folio, ReferenceId
                    FROM [Tb_Pol_SyncPOL]
                    WHERE [Sys_PolicyProcessTypeId_FK]=130
                    ";
                    break;

                case 131:   //  Regreso de vale de almacén
                    sql = @"SELECT Id,
                    CONVERT(INT, CONVERT(NVARCHAR(100), CAST(REPLACE(CAST(Concept as NVarchar(MAX)),'REGRESO # REG','') AS NText))) as Folio
                    ,ReferenceId
                    FROM [Tb_Pol_SyncPOL]
                    WHERE [Sys_PolicyProcessTypeId_FK]=131
                    AND Concept <> 'REGRESO # System.Data.Entity.DynamicProxies.CompanyStartFolio_98CCED3351F729010E2062A6008286C3CDA63'
                    ";
                    break;

                default:
                    break;

            }
            return sql;
        }

        private int WarehouseHistoricalTypeMovement(double Sys_PolicyProcessTypeId_FK)
        {
            int HistoricalTypeMovementId = 0;
            switch (Sys_PolicyProcessTypeId_FK)
            {
                case 120:
                    HistoricalTypeMovementId = 3;
                    break;
                case 130:
                    HistoricalTypeMovementId = 6;
                    break;
                case 131:
                    HistoricalTypeMovementId = 7;
                    break;
                case 180:
                    HistoricalTypeMovementId = 8;
                    break;
            }
            return HistoricalTypeMovementId;
        }

        private void DeletePolicies(int Sys_PolicyProcessTypeId_FK=0)
        {
            string SQL = "DELETE FROM Tb_Pol_SyncPOLDetail; DELETE FROM Tb_Pol_SyncPOL;";
            if (Sys_PolicyProcessTypeId_FK!=0)
                SQL = "DELETE FROM Tb_Pol_SyncPOLDetail WHERE Sys_SyncPOLId_FK IN (SELECT Id FROM Tb_Pol_SyncPOL WHERE Sys_PolicyProcessTypeId_FK=" + Sys_PolicyProcessTypeId_FK.ToString() + ");DELETE FROM Tb_Pol_SyncPOL WHERE Sys_PolicyProcessTypeId_FK=" + Sys_PolicyProcessTypeId_FK.ToString() + ";";

            UpdateDatabase(SQL);
        }

        private void UpdateLog(int Process, string Message, int Count=0)
        {
            string SQL = "DELETE FROM Tb_Sys_ErrorLog WHERE ControllerName='PolicyProcessController';";
            SQL += "INSERT INTO Tb_Sys_ErrorLog ";
            SQL += "(AppName,ControllerName,ActionName,ProcessId,ReferenceId,ErrorDescription,Created_User,Created_Date) ";
            SQL += "VALUES ";
            SQL += "(";
            SQL += "'ERP','PolicyProcessController','Procesando...'," + Process.ToString() + "," + Count.ToString() +  ",'" + Message + "',1,'" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "'";
            SQL += ");";

            UpdateDatabase(SQL);

        }

        private void ClearLog(int Sys_PolicyProcessTypeId_FK=0)
        {
            string SQL = "DELETE FROM Tb_Sys_ErrorLog ";
            if (Sys_PolicyProcessTypeId_FK!=0)
                SQL += " WHERE ProcessId = " + Sys_PolicyProcessTypeId_FK.ToString();

            UpdateDatabase(SQL);
        }

        private void UpdateDatabase(string SQL)
        {
            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    string ConnectionString = ConfigurationManager.ConnectionStrings["ERPConnection"].ToString();
                    SqlConnection Connection = new SqlConnection(ConnectionString); SqlCommand SqlCommand = new SqlCommand(SQL);
                    Connection.Open(); SqlCommand.Connection = Connection; SqlCommand.ExecuteNonQuery(); Connection.Close();
                    scope.Complete();
                }
            }
            catch { }
        }


        #endregion
         

    }
}