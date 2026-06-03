using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Services.PolicyServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using static ITNS.ERP.Services.PolicyServices.Constantes;

namespace ITNS.ERP.Services
{
    public class  PolicyService
    {
        public readonly Helpers _Helpers;
        protected readonly PolicyClass1 _PolicyClass1;
        protected readonly PolicyClass2 _PolicyClass2;
        protected readonly PolicyClass3 _PolicyClass3;
        protected readonly PolicyClass4 _PolicyClass4;
        protected readonly PolicyClass5 _PolicyClass5;
        protected readonly PolicyClass6 _PolicyClass6;
        protected readonly PolicyClass7 _PolicyClass7;
        protected readonly PolicyClass8 _PolicyClass8;
        public readonly IEntityBaseRepository<Company> _CompanyRepository;
        public readonly IEntityBaseRepository<SyncPOL> _SyncPOLRepository;


        #region Constructor
        public PolicyService(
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
            , IEntityBaseRepository<BoxCut> BoxCutRepository
            , IEntityBaseRepository<PickingList> PickingListRepository
            , IEntityBaseRepository<POConsignacionLog> POConsignacionLog
            , IEntityBaseRepository<PickingListItemLot> PickingListItemLotRepository

            )
        { 
            _CompanyRepository = CompanyRepository;
            _SyncPOLRepository = SyncPOLRepository;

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

            _PolicyClass1 = new PolicyClass1(unitOfWork, SyncPOLRepository,
            SyncPOLDetailRepository, PurchaseOrderRepository,
            CurrencyRepository, AccountRepository,
            ParameterRepository, CompanyRepository,
            GeneralAccountRepository, DocumentWarehouseRepository,
            DocumentWarehouseItemLotRepository, ReturnDocumentWarehouseRepository,
            ReturnDocumentWarehouseItemRepository, InvoiceRepository, InvoiceItemRepository,
            ReceptionRepository, ReceptionItemRepository, BankTransactionRepository,
            CustomerRepository, ProviderRepository, PPInvoiceRepository, PPInvoice_ReturnRepository,
            PlanningHeadRepository, PlanningCloseRepository, PolicyProcessTypeRepository, WarehouseRepository,
            Warehouse_LotItemRepository, Warehouse_HistoricalRepository, ErrorLogRepository, TransferRepository, MassTransferRepository, AdjustRepository,
            ConvertMPRepository, ManualPolicyRepository, ManualPolicyItemRepository, BankRepository, PolicyTemplateRepository, TypeTransactionRepository,
            MonthlyClosureInvoicesRepository, MonthlyClosureRepository);

            _PolicyClass2 = new PolicyClass2(unitOfWork, SyncPOLRepository,
            SyncPOLDetailRepository, PurchaseOrderRepository,
            CurrencyRepository, AccountRepository,
            ParameterRepository, CompanyRepository,
            GeneralAccountRepository, DocumentWarehouseRepository,
            DocumentWarehouseItemLotRepository, ReturnDocumentWarehouseRepository,
            ReturnDocumentWarehouseItemRepository, InvoiceRepository, InvoiceItemRepository,
            ReceptionRepository, ReceptionItemRepository, BankTransactionRepository,
            CustomerRepository, ProviderRepository, PPInvoiceRepository, PPInvoice_ReturnRepository,
            PlanningHeadRepository, PlanningCloseRepository, PolicyProcessTypeRepository, WarehouseRepository,
            Warehouse_LotItemRepository, Warehouse_HistoricalRepository, ErrorLogRepository, TransferRepository, MassTransferRepository, AdjustRepository,
            ConvertMPRepository, ManualPolicyRepository, ManualPolicyItemRepository, BankRepository, PolicyTemplateRepository, TypeTransactionRepository,
            MonthlyClosureInvoicesRepository, MonthlyClosureRepository);


            _PolicyClass3 = new PolicyClass3(unitOfWork, SyncPOLRepository,
            SyncPOLDetailRepository, PurchaseOrderRepository,
            CurrencyRepository, AccountRepository,
            ParameterRepository, CompanyRepository,
            GeneralAccountRepository, DocumentWarehouseRepository,
            DocumentWarehouseItemLotRepository, ReturnDocumentWarehouseRepository,
            ReturnDocumentWarehouseItemRepository, InvoiceRepository, InvoiceItemRepository,
            ReceptionRepository, ReceptionItemRepository, BankTransactionRepository,
            CustomerRepository, ProviderRepository, PPInvoiceRepository, PPInvoice_ReturnRepository,
            PlanningHeadRepository, PlanningCloseRepository, PolicyProcessTypeRepository, WarehouseRepository,
            Warehouse_LotItemRepository, Warehouse_HistoricalRepository, ErrorLogRepository, TransferRepository, MassTransferRepository, AdjustRepository,
            ConvertMPRepository, ManualPolicyRepository, ManualPolicyItemRepository, BankRepository, PolicyTemplateRepository, TypeTransactionRepository,
            MonthlyClosureInvoicesRepository, MonthlyClosureRepository);

            _PolicyClass4 = new PolicyClass4(unitOfWork, SyncPOLRepository,
            SyncPOLDetailRepository, PurchaseOrderRepository,
            CurrencyRepository, AccountRepository,
            ParameterRepository, CompanyRepository,
            GeneralAccountRepository, DocumentWarehouseRepository,
            DocumentWarehouseItemLotRepository, ReturnDocumentWarehouseRepository,
            ReturnDocumentWarehouseItemRepository, InvoiceRepository, InvoiceItemRepository,
            ReceptionRepository, ReceptionItemRepository, BankTransactionRepository,
            CustomerRepository, ProviderRepository, PPInvoiceRepository, PPInvoice_ReturnRepository,
            PlanningHeadRepository, PlanningCloseRepository, PolicyProcessTypeRepository, WarehouseRepository,
            Warehouse_LotItemRepository, Warehouse_HistoricalRepository, ErrorLogRepository, TransferRepository, MassTransferRepository, AdjustRepository,
            ConvertMPRepository, ManualPolicyRepository, ManualPolicyItemRepository, BankRepository, PolicyTemplateRepository, TypeTransactionRepository,
            MonthlyClosureInvoicesRepository, MonthlyClosureRepository, AssetDevaluationsRepository,AssetsRepository);


            _PolicyClass5 = new PolicyClass5(unitOfWork, SyncPOLRepository,
            SyncPOLDetailRepository, PurchaseOrderRepository,
            CurrencyRepository, AccountRepository,
            ParameterRepository, CompanyRepository,
            GeneralAccountRepository, DocumentWarehouseRepository,
            DocumentWarehouseItemLotRepository, ReturnDocumentWarehouseRepository,
            ReturnDocumentWarehouseItemRepository, InvoiceRepository, InvoiceItemRepository,
            ReceptionRepository, ReceptionItemRepository, BankTransactionRepository,
            CustomerRepository, ProviderRepository, PPInvoiceRepository, PPInvoice_ReturnRepository,
            PlanningHeadRepository, PlanningCloseRepository, PolicyProcessTypeRepository, WarehouseRepository,
            Warehouse_LotItemRepository, Warehouse_HistoricalRepository, ErrorLogRepository, TransferRepository, MassTransferRepository, AdjustRepository,
            ConvertMPRepository, ManualPolicyRepository, ManualPolicyItemRepository, BankRepository, PolicyTemplateRepository, TypeTransactionRepository,
            MonthlyClosureInvoicesRepository, MonthlyClosureRepository, BoxCutRepository);

            _PolicyClass6 = new PolicyClass6(unitOfWork, SyncPOLRepository,
            SyncPOLDetailRepository, PurchaseOrderRepository,
            CurrencyRepository, AccountRepository,
            ParameterRepository, CompanyRepository,
            GeneralAccountRepository, DocumentWarehouseRepository,
            DocumentWarehouseItemLotRepository, ReturnDocumentWarehouseRepository,
            ReturnDocumentWarehouseItemRepository, InvoiceRepository, InvoiceItemRepository,
            ReceptionRepository, ReceptionItemRepository, BankTransactionRepository,
            CustomerRepository, ProviderRepository, PPInvoiceRepository, PPInvoice_ReturnRepository,
            PlanningHeadRepository, PlanningCloseRepository, PolicyProcessTypeRepository, WarehouseRepository,
            Warehouse_LotItemRepository, Warehouse_HistoricalRepository, ErrorLogRepository, TransferRepository, MassTransferRepository, AdjustRepository,
            ConvertMPRepository, ManualPolicyRepository, ManualPolicyItemRepository, BankRepository, PolicyTemplateRepository, TypeTransactionRepository,
            MonthlyClosureInvoicesRepository, MonthlyClosureRepository, PickingListRepository, POConsignacionLog, PickingListItemLotRepository);

            _PolicyClass7 = new PolicyClass7(unitOfWork, SyncPOLRepository,
            SyncPOLDetailRepository, PurchaseOrderRepository,
            CurrencyRepository, AccountRepository,
            ParameterRepository, CompanyRepository,
            GeneralAccountRepository, DocumentWarehouseRepository,
            DocumentWarehouseItemLotRepository, ReturnDocumentWarehouseRepository,
            ReturnDocumentWarehouseItemRepository, InvoiceRepository, InvoiceItemRepository,
            ReceptionRepository, ReceptionItemRepository, BankTransactionRepository,
            CustomerRepository, ProviderRepository, PPInvoiceRepository, PPInvoice_ReturnRepository,
            PlanningHeadRepository, PlanningCloseRepository, PolicyProcessTypeRepository, WarehouseRepository,
            Warehouse_LotItemRepository, Warehouse_HistoricalRepository, ErrorLogRepository, TransferRepository, MassTransferRepository, AdjustRepository,
            ConvertMPRepository, ManualPolicyRepository, ManualPolicyItemRepository, BankRepository, PolicyTemplateRepository, TypeTransactionRepository,
            MonthlyClosureInvoicesRepository, MonthlyClosureRepository, PickingListRepository, POConsignacionLog, PickingListItemLotRepository);
          
            _PolicyClass8 = new PolicyClass8(unitOfWork, SyncPOLRepository,
          SyncPOLDetailRepository, PurchaseOrderRepository,
          CurrencyRepository, AccountRepository,
          ParameterRepository, CompanyRepository,
          GeneralAccountRepository, DocumentWarehouseRepository,
          DocumentWarehouseItemLotRepository, ReturnDocumentWarehouseRepository,
          ReturnDocumentWarehouseItemRepository, InvoiceRepository, InvoiceItemRepository,
          ReceptionRepository, ReceptionItemRepository, BankTransactionRepository,
          CustomerRepository, ProviderRepository, PPInvoiceRepository, PPInvoice_ReturnRepository,
          PlanningHeadRepository, PlanningCloseRepository, PolicyProcessTypeRepository, WarehouseRepository,
          Warehouse_LotItemRepository, Warehouse_HistoricalRepository, ErrorLogRepository, TransferRepository, MassTransferRepository, AdjustRepository,
          ConvertMPRepository, ManualPolicyRepository, ManualPolicyItemRepository, BankRepository, PolicyTemplateRepository, TypeTransactionRepository,
          MonthlyClosureInvoicesRepository, MonthlyClosureRepository, PickingListRepository, POConsignacionLog, PickingListItemLotRepository);

        }

        #endregion

        public int CreatePolicy(int Sys_PolicyProcessTypeId_FK, int ReferenceId, int CompanyId, int Optional = 0)
        {
            int result = 0;
            try
            {
                var Company = _CompanyRepository.GetSingle(s => s.Id == CompanyId, a => a.CompanySystemAlteration);

                if (Company.CompanySystemAlteration.GeneratePolicies)
                {
                    var record = _SyncPOLRepository.GetSingle(a => a.Sys_PolicyProcessTypeId_FK == Sys_PolicyProcessTypeId_FK && a.ReferenceId == ReferenceId);
                    if (record != null)
                        _Helpers.SaveLog(Sys_PolicyProcessTypeId_FK, "Ya existe una póliza " + ReferenceId + " para el proceso " + Sys_PolicyProcessTypeId_FK + " con fecha " + record.Record_Original_Date.ToString("yyyy-MM-dd hh:mm tt"));

                    if (record == null)
                    {
                        switch (Company.PolicyClass)
                        {
                            case 1: //IRG
                                result = Switch_1(Sys_PolicyProcessTypeId_FK, ReferenceId, Optional);
                                break;
                            case 2:// SICOP
                                result = Switch_2(Sys_PolicyProcessTypeId_FK, ReferenceId, Optional);
                                break;
                            case 3://LMX
                                result = Switch_3(Sys_PolicyProcessTypeId_FK, ReferenceId, Optional);
                                break;
                            case 4:// LVM
                                result = Switch_4(Sys_PolicyProcessTypeId_FK, ReferenceId, Optional);
                                break;
                            case 5://CTY
                                result = Switch_5(Sys_PolicyProcessTypeId_FK, ReferenceId, Optional);
                                break;
                            case 6://ALOE y BON
                                result = Switch_6(Sys_PolicyProcessTypeId_FK, ReferenceId, Optional);
                                break;
                            case 7://IANSA
                                result = Switch_7(Sys_PolicyProcessTypeId_FK, ReferenceId, Optional);
                                break;
                            case 8://LFI
                                result = Switch_8(Sys_PolicyProcessTypeId_FK, ReferenceId, Optional);
                                break;
                            default:
                                result = Switch_1(Sys_PolicyProcessTypeId_FK, ReferenceId, Optional);
                                break;
                        }
                    }
                }
                else
                    return 1;
            }
            catch { result = 0; }

            return result;
        }

        public int Switch_1(int PolicyProcessTypeId, int ReferenceId, int Optional)
        {
            int result = 0;

            switch (PolicyProcessTypeId)
            {
                case 100:
                    result = _PolicyClass1.CreatePolicy100(ReferenceId);
                    break;
                case 101:
                    result = _PolicyClass1.CreatePolicy101(ReferenceId);
                    break;
                case 102:
                    result = _PolicyClass1.CreatePolicy102(ReferenceId);
                    break;
                case 103:
                    result = _PolicyClass1.CreatePolicy103(ReferenceId);
                    break;
                case 104:
                    result = _PolicyClass1.CreatePolicy104(ReferenceId);
                    break;
                case 105:
                    result = _PolicyClass1.CreatePolicy105(ReferenceId);
                    break;
                case 106:
                    result = _PolicyClass1.CreatePolicy106(ReferenceId);
                    break;
                case 110:
                    result = _PolicyClass1.CreatePolicy110(ReferenceId);
                    break;
                case 111:
                    result = _PolicyClass1.CreatePolicy111(ReferenceId);
                    break;
                case 112:
                    result = _PolicyClass1.CreatePolicy112(ReferenceId);
                    break;
                case 113:
                    result = _PolicyClass1.CreatePolicy113(ReferenceId);
                    break;
                case 115:
                    result = _PolicyClass1.CreatePolicy115(ReferenceId);
                    break;
                case 120:
                    result = _PolicyClass1.CreatePolicy120(ReferenceId);
                    break;
                case 121:
                    result = _PolicyClass1.CreatePolicy121(ReferenceId);
                    break;
                case 122:
                    result = _PolicyClass1.CreatePolicy122(ReferenceId);
                    break;
                case 130:
                    result = _PolicyClass1.CreatePolicy130(ReferenceId);
                    break;
                case 131:
                    result = _PolicyClass1.CreatePolicy131(ReferenceId);
                    break;
                case 180:
                    result = _PolicyClass1.CreatePolicy180(ReferenceId);
                    break;
                case 190:
                    result = _PolicyClass1.CreatePolicy190(ReferenceId);
                    break;
                case 200:
                    result = _PolicyClass1.CreatePolicy200(ReferenceId);
                    break;
                case 201:
                    result = _PolicyClass1.CreatePolicy201(ReferenceId);
                    break;
                case 220:
                    result = _PolicyClass1.CreatePolicy220(ReferenceId);
                    break;
                case 221:
                    result = _PolicyClass1.CreatePolicy221(ReferenceId, 221);
                    break;
                case 222:
                    result = _PolicyClass1.CreatePolicy221(ReferenceId, 222);
                    break;
                case 223:
                    result = _PolicyClass1.CreatePolicy221(ReferenceId, 223);
                    break;
                case 224:
                    result = _PolicyClass1.CreatePolicy224(ReferenceId);
                    break;
                case 226:
                    result = _PolicyClass1.CreatePolicy226(ReferenceId);
                    break;
                case 230:
                    result = _PolicyClass1.CreatePolicy230(ReferenceId);
                    break;
                case 233:
                    result = _PolicyClass1.CreatePolicy233(ReferenceId);
                    break;
                case 234:
                    result = _PolicyClass1.CreatePolicy234(ReferenceId, Optional);
                    break;
                case 240:
                    result = _PolicyClass1.CreatePolicy240(ReferenceId);
                    break;
                case 250:
                    result = _PolicyClass1.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 260:
                    result = _PolicyClass1.CreatePolicy260(ReferenceId);
                    break;
                case 310:
                    result = _PolicyClass1.CreatePolicy310(ReferenceId);
                    break;
                case 311:
                    result = _PolicyClass1.CreatePolicy311(ReferenceId);
                    break;
                case 320:
                    result = _PolicyClass1.CreatePolicy320(ReferenceId, Optional);
                    break;
                case 410:
                    result = _PolicyClass1.CreatePolicy410(ReferenceId);
                    break;
                case 510:
                    result = _PolicyClass1.CreatePolicy510(ReferenceId);
                    break;
                case 511:
                    result = _PolicyClass1.CreatePolicy511(ReferenceId);
                    break;
                case 512:
                    result = _PolicyClass1.CreatePolicy512(ReferenceId);
                    break;
                case 610:
                    result = _PolicyClass1.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 910:
                    result = _PolicyClass1.CreatePolicy910(ReferenceId);
                    break;
                default:
                    break;
            }

            return result;
        }

        public int Switch_2(int PolicyProcessTypeId, int ReferenceId, int Optional)
        {
            int result = 0;

            switch (PolicyProcessTypeId)
            {
                case 100:
                case 105:
                    result = _PolicyClass2.CreatePolicy100(ReferenceId);
                    break;
                case 104:
                    result = _PolicyClass2.CreatePolicy104(ReferenceId);
                    break;
                case 260:
                    result = _PolicyClass2.CreatePolicy260(ReferenceId);
                    break;
                case 261:
                    result = _PolicyClass2.CreatePolicy261(ReferenceId);
                    break;
                case 190:
                    result = _PolicyClass2.CreatePolicy190(ReferenceId);
                    break;
                case 220:
                    result = _PolicyClass2.CreatePolicy220(ReferenceId);
                    break;
                case 230:
                    result = _PolicyClass2.CreatePolicy230(ReferenceId);
                    break;
            }

            return result;
        }

        public int Switch_3(int PolicyProcessTypeId, int ReferenceId, int Optional)
        {
            int result = 0;

            switch (PolicyProcessTypeId)
            {
                case 100:
                    result = _PolicyClass3.CreatePolicy100(ReferenceId);
                    break;
                case 101:
                    result = _PolicyClass3.CreatePolicy101(ReferenceId);
                    break;
                case 102:
                    result = _PolicyClass3.CreatePolicy102(ReferenceId);
                    break;
                case 103:
                    result = _PolicyClass3.CreatePolicy103(ReferenceId);
                    break;
                case 104:
                    result = _PolicyClass3.CreatePolicy104(ReferenceId);
                    break;
                case 105:
                    result = _PolicyClass3.CreatePolicy105(ReferenceId);
                    break;
                case 106:
                    result = _PolicyClass3.CreatePolicy106(ReferenceId);
                    break;
                case 110:
                    result = _PolicyClass3.CreatePolicy110(ReferenceId);
                    break;
                case 111:
                    result = _PolicyClass3.CreatePolicy111(ReferenceId);
                    break;
                case 112:
                    result = _PolicyClass3.CreatePolicy112(ReferenceId);
                    break;
                case 113:
                    result = _PolicyClass3.CreatePolicy113(ReferenceId);
                    break;
                case 115:
                    result = _PolicyClass3.CreatePolicy115(ReferenceId);
                    break;
                case 120:
                    result = _PolicyClass3.CreatePolicy120(ReferenceId);
                    break;
                case 121:
                    result = _PolicyClass3.CreatePolicy121(ReferenceId);
                    break;
                case 122:
                    result = _PolicyClass3.CreatePolicy122(ReferenceId);
                    break;
                case 130:
                    result = _PolicyClass3.CreatePolicy130(ReferenceId);
                    break;
                case 131:
                    result = _PolicyClass3.CreatePolicy131(ReferenceId);
                    break;
                case 180:
                    result = _PolicyClass3.CreatePolicy180(ReferenceId);
                    break;
                case 190:
                    result = _PolicyClass3.CreatePolicy190(ReferenceId);
                    break;
                case 200:
                    result = _PolicyClass3.CreatePolicy200(ReferenceId);
                    break;
                case 201:
                    result = _PolicyClass3.CreatePolicy201(ReferenceId);
                    break;
                case 220:
                    result = _PolicyClass3.CreatePolicy220(ReferenceId, Optional);
                    break;
                case 221:
                    result = _PolicyClass3.CreatePolicy221(ReferenceId, 221);
                    break;
                case 222:
                    result = _PolicyClass3.CreatePolicy221(ReferenceId, 222);
                    break;
                case 223:
                    result = _PolicyClass3.CreatePolicy220(ReferenceId);
                    break;
                case 224:
                    result = _PolicyClass3.CreatePolicy224(ReferenceId);
                    break;
                case 226:
                    result = _PolicyClass3.CreatePolicy226(ReferenceId);
                    break;
                case 227:
                    result = _PolicyClass3.CreatePolicy227(ReferenceId);
                    break;
                case 230:
                    result = _PolicyClass3.CreatePolicy230(ReferenceId);
                    break;
                case 231:
                    result = _PolicyClass3.CreatePolicy231(ReferenceId);
                    break;
                case 232:
                    result = _PolicyClass3.CreatePolicy232(ReferenceId);
                    break;
                case 233:
                    result = _PolicyClass3.CreatePolicy233(ReferenceId);
                    break;
                case 234:
                    result = _PolicyClass3.CreatePolicy234(ReferenceId);
                    break;
                case 240:
                    result = _PolicyClass3.CreatePolicy240(ReferenceId);
                    break;
                case 250:
                    result = _PolicyClass3.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 260:
                    result = _PolicyClass3.CreatePolicy260(ReferenceId);
                    break;
                case 270:
                    result = _PolicyClass3.CreatePolicy270(ReferenceId);
                    break;
                case 310:
                    result = _PolicyClass3.CreatePolicy310(ReferenceId);
                    break;
                case 311:
                    result = _PolicyClass3.CreatePolicy311(ReferenceId);
                    break;
                case 320:
                    result = _PolicyClass3.CreatePolicy320(ReferenceId, Optional);
                    break;
                case 410:
                    result = _PolicyClass3.CreatePolicy410(ReferenceId);
                    break;
                case 510:
                    result = _PolicyClass3.CreatePolicy510(ReferenceId);
                    break;
                case 511:
                    result = _PolicyClass3.CreatePolicy511(ReferenceId);
                    break;
                case 512:
                    result = _PolicyClass3.CreatePolicy512(ReferenceId);
                    break;
                case 610:
                    result = _PolicyClass3.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 910:
                    result = _PolicyClass3.CreatePolicy910(ReferenceId);
                    break;
                default:
                    break;
            }

            return result;
        }

        public int Switch_4(int PolicyProcessTypeId, int ReferenceId, int Optional)
        {
            int result = 0;

            switch (PolicyProcessTypeId)
            {
                case 700:
                    result = _PolicyClass4.CreatePolicy700(ReferenceId);
                    break;  
                default:
                    break;
            }

            return result;
        }

        public int Switch_5(int PolicyProcessTypeId, int ReferenceId, int Optional)
        {
            int result = 0;

            switch (PolicyProcessTypeId)
            {
                case 100:
                    result = _PolicyClass5.CreatePolicy100(ReferenceId);
                    break;
                case 101:
                    result = _PolicyClass5.CreatePolicy101(ReferenceId);
                    break;
                case 102:
                    result = _PolicyClass5.CreatePolicy102(ReferenceId);
                    break;
                case 103:
                    result = _PolicyClass5.CreatePolicy103(ReferenceId);
                    break;
                case 104:
                    result = _PolicyClass5.CreatePolicy104(ReferenceId);
                    break;
                case 105:
                    result = _PolicyClass5.CreatePolicy105(ReferenceId);
                    break;
                case 106:
                    result = _PolicyClass5.CreatePolicy106(ReferenceId);
                    break;
                case 110:
                    result = _PolicyClass5.CreatePolicy110(ReferenceId);
                    break;
                case 111:
                    result = _PolicyClass5.CreatePolicy111(ReferenceId);
                    break;
                case 112:
                    result = _PolicyClass5.CreatePolicy112(ReferenceId);
                    break;
                case 113:
                    result = _PolicyClass5.CreatePolicy113(ReferenceId);
                    break;
                case 115:
                    result = _PolicyClass5.CreatePolicy115(ReferenceId);
                    break;
                case 120:
                    result = _PolicyClass5.CreatePolicy120(ReferenceId);
                    break;
                case 121:
                    result = _PolicyClass5.CreatePolicy121(ReferenceId);
                    break;
                case 122:
                    result = _PolicyClass5.CreatePolicy122(ReferenceId);
                    break;
                case 130:
                    result = _PolicyClass5.CreatePolicy130(ReferenceId);
                    break;
                case 131:
                    result = _PolicyClass5.CreatePolicy131(ReferenceId);
                    break;
                case 140:
                    result = _PolicyClass5.CreatePolicy140(ReferenceId);
                    break;
                case 180:
                    result = _PolicyClass5.CreatePolicy180(ReferenceId);
                    break;
                case 190:
                    result = _PolicyClass5.CreatePolicy190(ReferenceId);
                    break;
                case 200:
                    result = _PolicyClass5.CreatePolicy200(ReferenceId);
                    break;
                case 201:
                    result = _PolicyClass5.CreatePolicy201(ReferenceId);
                    break;
                case 210:
                    result = _PolicyClass5.CreatePolicy210(ReferenceId);
                    break;
                case 220:
                    result = _PolicyClass5.CreatePolicy220(ReferenceId);
                    break;
                case 221:
                    result = _PolicyClass5.CreatePolicy221(ReferenceId, 221);
                    break;
                case 222:
                    result = _PolicyClass5.CreatePolicy221(ReferenceId, 222);
                    break;
                case 223:
                    result = _PolicyClass5.CreatePolicy221(ReferenceId, 223);
                    break;
                case 224:
                    result = _PolicyClass5.CreatePolicy224(ReferenceId);
                    break;
                case 226:
                    result = _PolicyClass5.CreatePolicy226(ReferenceId);
                    break;
                case 230:
                    result = _PolicyClass5.CreatePolicy230(ReferenceId);
                    break;
                case 233:
                    result = _PolicyClass5.CreatePolicy233(ReferenceId);
                    break;
                case 234:
                    result = _PolicyClass5.CreatePolicy234(ReferenceId);
                    break;
                case 240:
                    result = _PolicyClass5.CreatePolicy240(ReferenceId);
                    break;
                case 250:
                    result = _PolicyClass5.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 260:
                    result = _PolicyClass5.CreatePolicy260(ReferenceId);
                    break;
                case 270:
                    result = _PolicyClass5.CreatePolicy270(ReferenceId);
                    break;
                case 310:
                    result = _PolicyClass5.CreatePolicy310(ReferenceId);
                    break;
                case 311:
                    result = _PolicyClass5.CreatePolicy311(ReferenceId);
                    break;
                case 320:
                    result = _PolicyClass5.CreatePolicy320(ReferenceId, Optional);
                    break;
                case 410:
                    result = _PolicyClass5.CreatePolicy410(ReferenceId);
                    break;
                case 510:
                    result = _PolicyClass5.CreatePolicy510(ReferenceId);
                    break;
                case 511:
                    result = _PolicyClass5.CreatePolicy511(ReferenceId);
                    break;
                case 512:
                    result = _PolicyClass5.CreatePolicy512(ReferenceId);
                    break;
                case 610:
                    result = _PolicyClass5.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 910:
                    result = _PolicyClass5.CreatePolicy910(ReferenceId);
                    break;
                default:
                    break;
            }

            return result;
        }

        public int Switch_6(int PolicyProcessTypeId, int ReferenceId, int Optional)
        {
            int result = 0;

            switch (PolicyProcessTypeId)
            {
                case 100:
                    result = _PolicyClass6.CreatePolicy100(ReferenceId);
                    break;
                case 101:
                    result = _PolicyClass6.CreatePolicy101(ReferenceId);
                    break;
                case 102:
                    result = _PolicyClass6.CreatePolicy102(ReferenceId);
                    break;
                case 103:
                    result = _PolicyClass6.CreatePolicy103(ReferenceId);
                    break;
                case 104:
                    result = _PolicyClass6.CreatePolicy104(ReferenceId);
                    break;
                case 105:
                    result = _PolicyClass6.CreatePolicy105(ReferenceId);
                    break;
                case 106:
                    result = _PolicyClass6.CreatePolicy106(ReferenceId);
                    break;
                case 110:
                    result = _PolicyClass6.CreatePolicy110(ReferenceId);
                    break;
                case 111:
                    result = _PolicyClass6.CreatePolicy111(ReferenceId);
                    break;
                case 112:
                    result = _PolicyClass6.CreatePolicy112(ReferenceId);
                    break;
                case 113:
                    result = _PolicyClass6.CreatePolicy113(ReferenceId);
                    break;
                case 115:
                    result = _PolicyClass6.CreatePolicy115(ReferenceId);
                    break;
                case 120:
                    result = _PolicyClass6.CreatePolicy120(ReferenceId);
                    break;
                case 121:
                    result = _PolicyClass6.CreatePolicy121(ReferenceId);
                    break;
                case 122:
                    result = _PolicyClass6.CreatePolicy122(ReferenceId);
                    break;
                case 123:
                    result = _PolicyClass6.CreatePolicy123(ReferenceId);
                    break;
                case 124:
                    result = _PolicyClass6.CreatePolicy124(ReferenceId);
                    break;
                case 125:
                    result = _PolicyClass6.CreatePolicy125(ReferenceId);
                    break;
                case 126:
                    result = _PolicyClass6.CreatePolicy126(ReferenceId);
                    break;
                case 130:
                    result = _PolicyClass6.CreatePolicy130(ReferenceId);
                    break;
                case 131:
                    result = _PolicyClass6.CreatePolicy131(ReferenceId);
                    break; 
                case 180:
                    result = _PolicyClass6.CreatePolicy180(ReferenceId);
                    break;
                case 190:
                    result = _PolicyClass6.CreatePolicy190(ReferenceId);
                    break;
                case 200:
                    result = _PolicyClass6.CreatePolicy200(ReferenceId);
                    break;
                case 201:
                    result = _PolicyClass6.CreatePolicy201(ReferenceId);
                    break;
                case 220:
                    result = _PolicyClass6.CreatePolicy220(ReferenceId);
                    break;
                case 221:
                    result = _PolicyClass6.CreatePolicy221(ReferenceId, 221);
                    break;
                case 222:
                    result = _PolicyClass6.CreatePolicy221(ReferenceId, 222);
                    break;
                case 223:
                    result = _PolicyClass6.CreatePolicy221(ReferenceId, 223);
                    break;
                case 224:
                    result = _PolicyClass6.CreatePolicy224(ReferenceId);
                    break;
                case 226:
                    result = _PolicyClass6.CreatePolicy226(ReferenceId);
                    break;
                case 230:
                    result = _PolicyClass6.CreatePolicy230(ReferenceId);
                    break;
                case 233:
                    result = _PolicyClass6.CreatePolicy233(ReferenceId);
                    break;
                case 234:
                    result = _PolicyClass6.CreatePolicy234(ReferenceId);
                    break;
                case 240:
                    result = _PolicyClass6.CreatePolicy240(ReferenceId);
                    break;
                case 250:
                    result = _PolicyClass6.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 260:
                    result = _PolicyClass6.CreatePolicy260(ReferenceId);
                    break; 
                case 310:
                    result = _PolicyClass6.CreatePolicy310(ReferenceId);
                    break;
                case 311:
                    result = _PolicyClass6.CreatePolicy311(ReferenceId);
                    break;
                case 320:
                    result = _PolicyClass6.CreatePolicy320(ReferenceId, Optional);
                    break;
                case 321:
                    result = _PolicyClass6.CreatePolicy321(ReferenceId, Optional);
                    break;
                case 410:
                    result = _PolicyClass6.CreatePolicy410(ReferenceId);
                    break;
                case 510:
                    result = _PolicyClass6.CreatePolicy510(ReferenceId);
                    break;
                case 511:
                    result = _PolicyClass6.CreatePolicy511(ReferenceId);
                    break;
                case 512:
                    result = _PolicyClass6.CreatePolicy512(ReferenceId);
                    break;
                case 610:
                    result = _PolicyClass6.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 910:
                    result = _PolicyClass6.CreatePolicy910(ReferenceId);
                    break;
                default:
                    break;
            }

            return result;
        }

        public int Switch_7(int PolicyProcessTypeId, int ReferenceId, int Optional)
        {
            int result = 0;

            switch (PolicyProcessTypeId)
            {
                case 100:
                    result = _PolicyClass7.CreatePolicy100(ReferenceId);
                    break;
              

                case 104:
                    result = _PolicyClass7.CreatePolicy104(ReferenceId);
                    break;
                case 105:
                    result = _PolicyClass7.CreatePolicy105(ReferenceId);
                    break;
                case 106:
                    result = _PolicyClass7.CreatePolicy106(ReferenceId);
                    break;
                case 110:
                    result = _PolicyClass7.CreatePolicy110(ReferenceId);
                    break;
                case 111:
                    result = _PolicyClass7.CreatePolicy111(ReferenceId);
                    break;
                case 112:
                    result = _PolicyClass7.CreatePolicy112(ReferenceId);
                    break;
                case 113:
                    result = _PolicyClass7.CreatePolicy113(ReferenceId);
                    break;
                case 115:
                    result = _PolicyClass7.CreatePolicy115(ReferenceId);
                    break;
                case 120:
                    result = _PolicyClass7.CreatePolicy120(ReferenceId);
                    break;
                case 121:
                    result = _PolicyClass7.CreatePolicy121(ReferenceId);
                    break;
                case 122:
                    result = _PolicyClass7.CreatePolicy122(ReferenceId);
                    break;
                case 123:
                    result = _PolicyClass7.CreatePolicy123(ReferenceId);
                    break;
                case 130:
                    result = _PolicyClass7.CreatePolicy130(ReferenceId);
                    break;
                case 131:
                    result = _PolicyClass7.CreatePolicy131(ReferenceId);
                    break;
                case 180:
                    result = _PolicyClass7.CreatePolicy180(ReferenceId);
                    break;
                case 190:
                    result = _PolicyClass7.CreatePolicy190(ReferenceId);
                    break;
                case 200:
                    result = _PolicyClass7.CreatePolicy200(ReferenceId);
                    break;
                case 201:
                    result = _PolicyClass7.CreatePolicy201(ReferenceId);
                    break;
                case 220:
                    result = _PolicyClass7.CreatePolicy220(ReferenceId);
                    break;
                case 221:
                    result = _PolicyClass7.CreatePolicy221(ReferenceId, 221);
                    break;
                case 222:
                    result = _PolicyClass7.CreatePolicy221(ReferenceId, 222);
                    break;
                case 223:
                    result = _PolicyClass7.CreatePolicy221(ReferenceId, 223);
                    break;
                case 224:
                    result = _PolicyClass7.CreatePolicy224(ReferenceId);
                    break;
                case 226:
                    result = _PolicyClass7.CreatePolicy226(ReferenceId);
                    break;
                case 230:
                    result = _PolicyClass7.CreatePolicy230(ReferenceId);
                    break;
                case 233:
                    result = _PolicyClass7.CreatePolicy233(ReferenceId);
                    break;
                case 240:
                    result = _PolicyClass7.CreatePolicy240(ReferenceId);
                    break;
                case 250:
                    result = _PolicyClass7.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 260:
                    result = _PolicyClass7.CreatePolicy260(ReferenceId);
                    break;
                case 310:
                    result = _PolicyClass7.CreatePolicy310(ReferenceId);
                    break;
                case 311:
                    result = _PolicyClass7.CreatePolicy311(ReferenceId);
                    break;
                case 320:
                    result = _PolicyClass7.CreatePolicy320(ReferenceId, Optional);
                    break;
                case 321:
                    result = _PolicyClass7.CreatePolicy321(ReferenceId, Optional);
                    break;
                case 410:
                    result = _PolicyClass7.CreatePolicy410(ReferenceId);
                    break;
                case 510:
                    result = _PolicyClass7.CreatePolicy510(ReferenceId);
                    break;
                case 511:
                    result = _PolicyClass7.CreatePolicy511(ReferenceId);
                    break;
                case 512:
                    result = _PolicyClass7.CreatePolicy512(ReferenceId);
                    break;
                case 610:
                    result = _PolicyClass7.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 910:
                    result = _PolicyClass7.CreatePolicy910(ReferenceId);
                    break;
                default:
                    break;
            }

            return result;
        }

        public int Switch_8(int PolicyProcessTypeId, int ReferenceId, int Optional)
        {
            int result = 0;

            switch (PolicyProcessTypeId)
            {
                case 100:
                    result = _PolicyClass8.CreatePolicy100(ReferenceId);
                    break;


                case 104:
                    result = _PolicyClass8.CreatePolicy104(ReferenceId);
                    break;
                case 105:
                    result = _PolicyClass8.CreatePolicy105(ReferenceId);
                    break;
                case 106:
                    result = _PolicyClass8.CreatePolicy106(ReferenceId);
                    break;
                case 110:
                    result = _PolicyClass8.CreatePolicy110(ReferenceId);
                    break;
                case 111:
                    result = _PolicyClass8.CreatePolicy111(ReferenceId);
                    break;
                case 112:
                    result = _PolicyClass8.CreatePolicy112(ReferenceId);
                    break;
                case 113:
                    result = _PolicyClass8.CreatePolicy113(ReferenceId);
                    break;
                case 115:
                    result = _PolicyClass8.CreatePolicy115(ReferenceId);
                    break;
                case 120:
                    result = _PolicyClass8.CreatePolicy120(ReferenceId);
                    break;
                case 121:
                    result = _PolicyClass8.CreatePolicy121(ReferenceId);
                    break;
                case 122:
                    result = _PolicyClass8.CreatePolicy122(ReferenceId);
                    break;
                case 123:
                    result = _PolicyClass8.CreatePolicy123(ReferenceId);
                    break;
                case 130:
                    result = _PolicyClass8.CreatePolicy130(ReferenceId);
                    break;
                case 131:
                    result = _PolicyClass8.CreatePolicy131(ReferenceId);
                    break;
                case 180:
                    result = _PolicyClass8.CreatePolicy180(ReferenceId);
                    break;
                case 190:
                    result = _PolicyClass8.CreatePolicy190(ReferenceId);
                    break;
                case 200:
                    result = _PolicyClass8.CreatePolicy200(ReferenceId);
                    break;
                case 201:
                    result = _PolicyClass8.CreatePolicy201(ReferenceId);
                    break;
                case 220:
                    result = _PolicyClass8.CreatePolicy220(ReferenceId);
                    break;
                case 221:
                    result = _PolicyClass8.CreatePolicy221(ReferenceId, 221);
                    break;
                case 222:
                    result = _PolicyClass8.CreatePolicy221(ReferenceId, 222);
                    break;
                case 223:
                    result = _PolicyClass8.CreatePolicy221(ReferenceId, 223);
                    break;
                case 224:
                    result = _PolicyClass8.CreatePolicy224(ReferenceId);
                    break;
                case 226:
                    result = _PolicyClass8.CreatePolicy226(ReferenceId);
                    break;
                case 230:
                    result = _PolicyClass8.CreatePolicy230(ReferenceId);
                    break;
                case 233:
                    result = _PolicyClass8.CreatePolicy233(ReferenceId);
                    break;
                case 240:
                    result = _PolicyClass8.CreatePolicy240(ReferenceId);
                    break;
                case 250:
                    result = _PolicyClass8.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 260:
                    result = _PolicyClass8.CreatePolicy260(ReferenceId);
                    break;
                case 310:
                    result = _PolicyClass8.CreatePolicy310(ReferenceId);
                    break;
                case 311:
                    result = _PolicyClass8.CreatePolicy311(ReferenceId);
                    break;
                case 320:
                    result = _PolicyClass8.CreatePolicy320(ReferenceId, Optional);
                    break;
                case 321:
                    result = _PolicyClass8.CreatePolicy321(ReferenceId, Optional);
                    break;
                case 410:
                    result = _PolicyClass8.CreatePolicy410(ReferenceId);
                    break;
                case 510:
                    result = _PolicyClass8.CreatePolicy510(ReferenceId);
                    break;
                case 511:
                    result = _PolicyClass8.CreatePolicy511(ReferenceId);
                    break;
                case 512:
                    result = _PolicyClass8.CreatePolicy512(ReferenceId);
                    break;
                case 610:
                    result = _PolicyClass8.ProcessPolicy(PolicyProcessTypeId, ReferenceId);
                    break;
                case 910:
                    result = _PolicyClass8.CreatePolicy910(ReferenceId);
                    break;
                default:
                    break;
            }

            return result;
        }
        #region Funtion

        #endregion


    }
}