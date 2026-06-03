using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace ITNS.ERP.Services.PolicyServices
{
    public class PolicyClass4
    {
        protected readonly IUnitOfWork _unitOfWork;
        protected readonly Helpers _Helpers;

        #region Properties
        public readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;
        public readonly IEntityBaseRepository<SyncPOLDetail> _SyncPOLDetailRepository;
        public readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        public readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        public readonly IEntityBaseRepository<Account> _AccountRepository;
        public readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        public readonly IEntityBaseRepository<Company> _CompanyRepository;
        public readonly IEntityBaseRepository<GeneralAccount> _GeneralAccountRepository;

        public readonly IEntityBaseRepository<DocumentWarehouse> _DocumentWarehouseRepository;
        public readonly IEntityBaseRepository<DocumentWarehouseItemLot> _DocumentWarehouseItemLotRepository;

        public readonly IEntityBaseRepository<ReturnDocumentWarehouse> _ReturnDocumentWarehouseRepository;
        public readonly IEntityBaseRepository<ReturnDocumentWarehouseItem> _ReturnDocumentWarehouseItemRepository;

        public readonly IEntityBaseRepository<CFDI_Invoice> _InvoiceRepository;
        public readonly IEntityBaseRepository<CFDI_InvoiceItem> _InvoiceItemRepository;

        public readonly IEntityBaseRepository<Reception> _ReceptionRepository;
        public readonly IEntityBaseRepository<ReceptionItem> _ReceptionItemRepository;

        public readonly IEntityBaseRepository<BankTransaction> _BankTransactionRepository;

        public readonly IEntityBaseRepository<Customer> _CustomerRepository;

        public readonly IEntityBaseRepository<Provider> _ProviderRepository;
        public readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        public readonly IEntityBaseRepository<PPInvoice_Return> _PPInvoice_ReturnRepository;

        public readonly IEntityBaseRepository<PlanningHead> _PlanningHeadRepository;
        public readonly IEntityBaseRepository<PlanningClose> _PlanningCloseRepository;

        public readonly IEntityBaseRepository<PolicyProcessType> _PolicyProcessTypeRepository;

        public readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        public readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        public readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;

        public readonly IEntityBaseRepository<Transfer> _TransferRepository;
        public readonly IEntityBaseRepository<MassTransfer> _MassTransferRepository;
        public readonly IEntityBaseRepository<Adjust> _AdjustRepository;
        public readonly IEntityBaseRepository<ConvertMP> _ConvertMPRepository;

        public readonly IEntityBaseRepository<ErrorLog> _ErrorLogRepository;
        public readonly IEntityBaseRepository<ManualPolicy> _ManualPolicyRepository;
        public readonly IEntityBaseRepository<ManualPolicyItem> _ManualPolicyItemRepository;

        public readonly IEntityBaseRepository<Model.Bank> _BankRepository;

        public readonly IEntityBaseRepository<PolicyTemplate> _PolicyTemplateRepository;

        public readonly IEntityBaseRepository<TypeTransaction> _TypeTransactionRepository;
        public readonly IEntityBaseRepository<MonthlyClosureInvoices> _MonthlyClosureInvoicesRepository;
        public readonly IEntityBaseRepository<MonthlyClosure> _MonthlyClosureRepository;

        public readonly IEntityBaseRepository<AssetDevaluations> _AssetDevaluationsRepository;
        public readonly IEntityBaseRepository<Assets> _AssetsRepository;



        #endregion

        #region Constructor
        public PolicyClass4(
            IUnitOfWork unitOfWork
            , IEntityBaseRepository<SyncPOL> SyncPOLRepository
            , IEntityBaseRepository<SyncPOLDetail> SyncPOLDetailRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Account> AccountRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<GeneralAccount> GeneralAccountRepository
            , IEntityBaseRepository<DocumentWarehouse> DocumentWarehouseRepository
            , IEntityBaseRepository<DocumentWarehouseItemLot> DocumentWarehouseItemLotRepository

            , IEntityBaseRepository<ReturnDocumentWarehouse> ReturnDocumentWarehouseRepository
            , IEntityBaseRepository<ReturnDocumentWarehouseItem> ReturnDocumentWarehouseItemRepository

            , IEntityBaseRepository<CFDI_Invoice> InvoiceRepository
            , IEntityBaseRepository<CFDI_InvoiceItem> InvoiceItemRepository

            , IEntityBaseRepository<Reception> ReceptionRepository
            , IEntityBaseRepository<ReceptionItem> ReceptionItemRepository

            , IEntityBaseRepository<BankTransaction> BankTransactionRepository

            , IEntityBaseRepository<Customer> CustomerRepository

            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , IEntityBaseRepository<PPInvoice_Return> PPInvoice_ReturnRepository

            , IEntityBaseRepository<PlanningHead> PlanningHeadRepository
            , IEntityBaseRepository<PlanningClose> PlanningCloseRepository

            , IEntityBaseRepository<PolicyProcessType> PolicyProcessTypeRepository

            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<ErrorLog> ErrorLogRepository

            , IEntityBaseRepository<Transfer> TransferRepository
            , IEntityBaseRepository<MassTransfer> MassTransferRepository
            , IEntityBaseRepository<Adjust> AdjustRepository
            , IEntityBaseRepository<ConvertMP> ConvertMPRepository

             , IEntityBaseRepository<ManualPolicy> ManualPolicyRepository
             , IEntityBaseRepository<ManualPolicyItem> ManualPolicyItemRepository

            , IEntityBaseRepository<Model.Bank> BankRepository

            , IEntityBaseRepository<PolicyTemplate> PolicyTemplateRepository

            , IEntityBaseRepository<TypeTransaction> TypeTransactionRepository
            , IEntityBaseRepository<MonthlyClosureInvoices> MonthlyClosureInvoicesRepository
            , IEntityBaseRepository<MonthlyClosure> MonthlyClosureRepository
            , IEntityBaseRepository<AssetDevaluations> AssetDevaluationsRepository
            , IEntityBaseRepository<Assets> AssetsRepository

            )
        {
            _unitOfWork = unitOfWork;
            _SyncPOLRepository = SyncPOLRepository;
            _SyncPOLDetailRepository = SyncPOLDetailRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _CurrencyRepository = CurrencyRepository;
            _AccountRepository = AccountRepository;
            _ParameterRepository = ParameterRepository;
            _CompanyRepository = CompanyRepository;
            _GeneralAccountRepository = GeneralAccountRepository;
            _DocumentWarehouseRepository = DocumentWarehouseRepository;
            _DocumentWarehouseItemLotRepository = DocumentWarehouseItemLotRepository;

            _ReturnDocumentWarehouseRepository = ReturnDocumentWarehouseRepository;
            _ReturnDocumentWarehouseItemRepository = ReturnDocumentWarehouseItemRepository;

            _InvoiceRepository = InvoiceRepository;
            _InvoiceItemRepository = InvoiceItemRepository;
            _ReceptionRepository = ReceptionRepository;
            _ReceptionItemRepository = ReceptionItemRepository;

            _BankTransactionRepository = BankTransactionRepository;

            _CustomerRepository = CustomerRepository;

            _ProviderRepository = ProviderRepository;
            _PPInvoiceRepository = PPInvoiceRepository;
            _PPInvoice_ReturnRepository = PPInvoice_ReturnRepository;

            _PlanningHeadRepository = PlanningHeadRepository;
            _PlanningCloseRepository = PlanningCloseRepository;


            _PolicyProcessTypeRepository = PolicyProcessTypeRepository;

            _WarehouseRepository = WarehouseRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;

            _TransferRepository = TransferRepository;
            _MassTransferRepository = MassTransferRepository;
            _AdjustRepository = AdjustRepository;
            _ConvertMPRepository = ConvertMPRepository;

            _ErrorLogRepository = ErrorLogRepository;

            _ManualPolicyRepository = ManualPolicyRepository;
            _ManualPolicyItemRepository = ManualPolicyItemRepository;

            _BankRepository = BankRepository;

            _PolicyTemplateRepository = PolicyTemplateRepository;

            _TypeTransactionRepository = TypeTransactionRepository;
            _MonthlyClosureInvoicesRepository = MonthlyClosureInvoicesRepository;
            _MonthlyClosureRepository = MonthlyClosureRepository;
            _AssetDevaluationsRepository = AssetDevaluationsRepository;
            _AssetsRepository = AssetsRepository;

            _Helpers = new Helpers(unitOfWork,
                   SyncPOLRepository,
                   SyncPOLDetailRepository,
                   AccountRepository,
                   ParameterRepository,
                   PolicyProcessTypeRepository,
                   PolicyTemplateRepository,
                   ErrorLogRepository,
                   ManualPolicyRepository,
                   ManualPolicyItemRepository,
                   CompanyRepository);
        }

        #endregion

        #region Class 4 
        /// <summary>
        /// Poliza de Activo Fijo
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy700(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 700;
            try
            {
                var Invoice = _AssetDevaluationsRepository.GetSingle(a => a.Id == Id, i=> i.Assets.Article, i=> i.Assets.AssetDevaluations);
                if (Invoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Invoice.Assets.Article.Cat_CompanyId_FK))
                    return 0;

                var Account = _AssetDevaluationsRepository.GetAll()
                    .Where(w => w.Month == Invoice.Month && w.Year == Invoice.Year)
                    .Select(s => s.Assets.Cat_AccountId_FK).ToList().Distinct();

                foreach (var a in Account)
                {
                    var AF = _AssetDevaluationsRepository.GetAll()
                    .Where(w => w.Month == Invoice.Month && w.Year == Invoice.Year && w.Assets.Cat_AccountId_FK == a && w.DateApplication != null).ToList();

                    string Concept = "Periodo:" + Invoice.Month + "-" + Invoice.Year + " " + AF.FirstOrDefault().Assets.Article.SubGroup.Name;
                    _Helpers._REFERENCE = Invoice.Month + "-" + Invoice.Year;
                    _Helpers._PolicyDate = new DateTime(Invoice.Year, Invoice.Month, 1).AddMonths(1);

                    string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                    Policy Policy = new Policy();
                    PolicyTemplate PolicyTemplate = new PolicyTemplate();

                    #region Activo MXN
                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = new DateTime(Invoice.Year, Invoice.Month, 1).AddMonths(1);
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Ammount = AF.Sum(s => s.Devaluation);
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = new List<PolicyItem>();

                    #region Depresiacion
                    string CustummerAccount = _Helpers.GetAccountString(a);
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = Concept;
                    PI.Ammount = PolicyTemplate.Ammount;
                    PI.MovementType = 2;
                    PI.Account = CustummerAccount;
                    Policy.PolicyItems.Add(PI);
                    #endregion

                    foreach (var item in AF)
                    {
                        #region Depresiacion
                        CustummerAccount = _Helpers.GetAccountString(item.Assets.Article.SubGroup.Cat_AccountId_FK.Value);
                        PolicyItem PIA = new PolicyItem();
                        PIA.Concept = Concept;
                        PIA.Ammount = item.Devaluation;
                        PIA.MovementType = 1;
                        PIA.Account = CustummerAccount;
                        PIA.DETREFERENCIA = item.Assets.LabelNumber;
                        Policy.PolicyItems.Add(PIA);
                        #endregion
                    }
                    Policy.ExchangeRate = 1;
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    #endregion 

                    result = _Helpers.CreatePolicyWhitTemplate(Invoice.Assets.Article.Cat_CompanyId_FK, Policy, AF.FirstOrDefault().Id);
                    
                }
                if (result == 0)
                    return result;

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }
        #endregion
    }
}
