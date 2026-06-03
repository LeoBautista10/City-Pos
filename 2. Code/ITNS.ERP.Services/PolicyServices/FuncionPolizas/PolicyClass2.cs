using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace ITNS.ERP.Services.PolicyServices
{
    public class PolicyClass2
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

        public int _CompanyId { get; set; }
        public string _ChargeAccount { get; set; }
        public string _SubscriptionAccount { get; set; }
        public string _Concept { get; set; }
        public decimal _Ammount { get; set; }
        public int _PolicyType { get; set; }
        public string _UUID { get; set; }
        public int _RecordType { get; set; }
        public int _ReferenceId { get; set; }
        public DateTime _PolicyDate { get; set; }
        public decimal _ExchangeRate { get; set; }
        public int _Original_Sys_PolicyProcessTypeId_FK { get; set; }



        #endregion

        #region Constructor
        public PolicyClass2(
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

        #region Class 2

        /// <summary>
        /// Poliza de factura de ventas
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy100(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 100;
            try
            {
                var Invoice = _InvoiceRepository.GetSingle(a => a.Id == Id);
                if (Invoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Invoice.Cat_CompanyId_FK))
                    return 0;

                decimal Ammount = Invoice.Total * Invoice.ExchangeRate;
                decimal Subtotal = Invoice.SubTotal * Invoice.ExchangeRate;
                string Concept = " Factura " + Invoice.Folio;
                var customer = _CustomerRepository.FindBy(a => a.Id == Invoice.Cat_CustomerId_FK).FirstOrDefault();
                if (customer != null)
                    Concept += " Cliente " + customer.Name;

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                if (!Invoice.Retention)
                    PolicyTemplateCode += "-1";
                #endregion

                Policy Policy = new Policy
                {
                    Concept = Concept,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = Invoice.Created_Date
                };

                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Subtotal;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = Invoice.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                string CustomerAccount = "";
                if (Invoice.Customer.Cat_AccountId_FK != null)
                {
                    CustomerAccount = string.Format("{0}{1}{2}{3}"
                        , Invoice.Customer.Account.Position1
                        , Invoice.Customer.Account.Position2
                        , Invoice.Customer.Account.Position3
                        , Invoice.Customer.Account.Position4
                    );

                    Policy.PolicyItems.Single(s => s.Account == "11040010000").Account = CustomerAccount;
                }

                result = _Helpers.CreatePolicyWhitTemplate(Invoice.Cat_CompanyId_FK, Policy, Id);
                  
                if (result == 0)
                    return result;

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de Factura de anticipo
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy104(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 104;
            int CreditNoteId = Id;
            try
            {
                var InvoiceAnt = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId);
                if (InvoiceAnt == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                decimal Ammount = InvoiceAnt.Total * InvoiceAnt.ExchangeRate;
                decimal Subtotal = InvoiceAnt.SubTotal * InvoiceAnt.ExchangeRate;

                string Concept = " Factura " + InvoiceAnt.Folio;

                var customer = _CustomerRepository.FindBy(a => a.Id == InvoiceAnt.Cat_CustomerId_FK).FirstOrDefault();
                if (customer != null)
                    Concept += " Cliente " + customer.Name;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, InvoiceAnt.Cat_CompanyId_FK))
                    return 0;

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString() + "-1";

                if (InvoiceAnt.Retention)
                    PolicyTemplateCode += "R";
                #endregion

                Policy Policy = new Policy
                {
                    Concept = Concept,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = InvoiceAnt.Created_Date
                };

                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Subtotal;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = InvoiceAnt.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                string CustomerAccount = "";
                if (InvoiceAnt.Customer.Cat_AccountId_FK != null)
                {
                    CustomerAccount = string.Format("{0}{1}{2}{3}"
                        , InvoiceAnt.Customer.Account.Position1
                        , InvoiceAnt.Customer.Account.Position2
                        , InvoiceAnt.Customer.Account.Position3
                        , InvoiceAnt.Customer.Account.Position4
                    );

                    Policy.PolicyItems.Single(s => s.Account == "11040010000").Account = CustomerAccount;
                }

                result = _Helpers.CreatePolicyWhitTemplate(InvoiceAnt.Cat_CompanyId_FK, Policy, Id);

                if (result == 0)
                    return result;

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de cuentas por cobrar
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy190(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 190;

            try
            {
                var NewBT = _BankTransactionRepository
                    .GetSingle(a =>
                        a.Id == Id
                        , a => a.CFDI_Invoice
                        , a => a.CFDI_Invoice.Customer
                        , a => a.TransactionInvoice.Select(s => s.Invoice.Customer)
                    );

                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                string folios = "";
                var lFolios = NewBT.TransactionInvoice.Select(a => a.Invoice.Folio).ToArray();
                foreach (var f in lFolios)
                    folios += f + ", ";

                folios = folios.Substring(0, folios.Length - 2);
                Customer Cus = NewBT.TransactionInvoice.FirstOrDefault().Invoice.Customer;
                Model.Bank BK = _BankRepository.GetSingle(s => s.Id == NewBT.Cat_BankId_FK);
                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                string Concept = "CxC: " + NewBT.Folio.ToString() + " | " + Cus.Name + " | " + folios; // aquí va el número de folio
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                var _Retention = NewBT.TransactionInvoice.Any(a => a.Invoice.Retention);
                var _NoRetention = NewBT.TransactionInvoice.Any(a => !a.Invoice.Retention);

                var IVA = NewBT.TransactionInvoice.FirstOrDefault().Invoice.IVA;

                #region Seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                if (_NoRetention)
                {
                    PolicyTemplateCode += "-1";
                }
                else
                {
                    PolicyTemplateCode += "-103";
                    decimal RetentionRate = NewBT.TransactionInvoice.FirstOrDefault(a => a.Invoice.Retention == true).Invoice.RetentionRate.Value;
                    Ammount /= ((IVA - RetentionRate) / 100 + 1);
                    Ammount = Math.Round(Ammount, 2);
                }

                #endregion

                Policy Policy = new Policy
                {
                    Concept = Concept,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = NewBT.Date_Bank
                };

                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Created_User = BK.Account.Id;
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                _PolicyDate = NewBT.Date_Bank.Value;

                #region Change Accounts

                string CustomerAccount = "";
                var _Customer = NewBT.TransactionInvoice.FirstOrDefault().Invoice.Customer;
                if (_Customer != null && _Customer.Cat_AccountId_FK != null)
                {
                    CustomerAccount = string.Format("{0}{1}{2}{3}"
                        , _Customer.Account.Position1
                        , _Customer.Account.Position2
                        , _Customer.Account.Position3
                        , _Customer.Account.Position4
                    );

                    Policy.PolicyItems.Single(s => s.Account == "11040010000").Account = CustomerAccount;
                }

                string BankAccount = string.Format("{0}{1}{2}{3}"
                        , NewBT.Bank.Account.Position1
                        , NewBT.Bank.Account.Position2
                        , NewBT.Bank.Account.Position3
                        , NewBT.Bank.Account.Position4
                    );
                Policy.PolicyItems.Single(s => s.Account == "11020010000").Account = BankAccount;

                #endregion

                if (_Retention && _NoRetention)
                {
                    #region Retention
                    decimal RetentionRate = NewBT.TransactionInvoice.FirstOrDefault(a => a.Invoice.Retention == true).Invoice.RetentionRate.Value;
                    decimal Amount_Retention = NewBT.TransactionInvoice.Where(a => a.Invoice.Retention == true).Sum(a => a.Amount);
                    Amount_Retention /= ((IVA - RetentionRate) / 100 + 1);
                    PolicyTemplate = _Helpers.GetPolicyTemplate("190-103");
                    PolicyTemplate.Ammount = Amount_Retention;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    if (_Customer != null && _Customer.Cat_AccountId_FK != null)
                        Policy.PolicyItems.Single(s => s.Account == "11040010000").Account = CustomerAccount;

                    Policy.PolicyItems.Single(s => s.Account == "11020010000").Account = BankAccount;

                    var Result_Retention = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);
                    #endregion

                    #region No Retention
                    decimal Amount_NoRetention = NewBT.TransactionInvoice.Where(a => a.Invoice.Retention != true).Sum(a => a.Amount);
                    Amount_NoRetention /= (IVA / 100 + 1);
                    PolicyTemplate = _Helpers.GetPolicyTemplate("190-1");
                    PolicyTemplate.Ammount = Amount_NoRetention;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    if (_Customer != null && _Customer.Cat_AccountId_FK != null)
                        Policy.PolicyItems.Single(s => s.Account == "11040010000").Account = CustomerAccount;

                    Policy.PolicyItems.Single(s => s.Account == "11020010000").Account = BankAccount;

                    var Result_NoRetention = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id, true);
                    #endregion

                    return 1;
                }
                else
                    result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de cheques bancos sin cobrar
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy260(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 260;
            int result = 0;
            int BTId = Id;
            try
            {
                decimal ExchangeRate = 0;

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == BTId, i => i.Bank.Account);
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (NewBT.ExchangeRate != null)
                    ExchangeRate = Convert.ToDecimal(NewBT.ExchangeRate);

                if (ExchangeRate == 0)
                {
                    var TransactionInvoice = NewBT.TransactionInvoice.Where(a => a.Bk_BankTransactionId_FK == BTId).FirstOrDefault();
                    if (TransactionInvoice != null)
                        ExchangeRate = TransactionInvoice.ExchangeRate;
                }

                if (ExchangeRate == 0)
                    ExchangeRate = 1;

                string Concept = "Bancos: Cheques sin cobrar";
                Concept += " | " + NewBT.Concept + " | Folio " + NewBT.Folio.ToString();

                int Company = NewBT.Bank.Cat_CompanyId_FK;

                decimal Ammount = (NewBT.Deposit + NewBT.Withdraw) * ExchangeRate;


                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;
                string AccountBank = string.Format("{0}{1}{2}{3}", NewBT.Bank.Account.Position1, NewBT.Bank.Account.Position2, NewBT.Bank.Account.Position3, NewBT.Bank.Account.Position4);

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = NewBT.TypeTransaction.Deposit ? Convert.ToInt32(AccountingPolicyType.Ingresos) : Convert.ToInt32(AccountingPolicyType.Egresos);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.PolicyType = NewBT.TypeTransaction.Deposit ? 1 : 2;
                Policy.OriginalDate = NewBT.Date_Bank.Value;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                PolicyTemplate.Modified_User = NewBT.Bank.Cat_AccountId_FK;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.PolicyItems.Single(s => s.Account == "11020010000").Account = AccountBank;

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;
        }

        /// <summary>
        /// Poliza de cheques bancos cobrados
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy261(int Id)
        {
            {
                int result = 0;
                int Sys_PolicyProcessTypeId_FK = 261;
                int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;

                try
                {

                    var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                    if (NewBT == null)
                        return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                    decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                    decimal Retention = NewBT.Bank.Currency.ExchangeRate == 1 ? NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.Retention) : NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.Retention) * NewBT.ExchangeRate.Value;
                    string Concept = "CxP Cheque Cobrado: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                    int Company = NewBT.Bank.Cat_CompanyId_FK;


                    if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                        return 0;

                    string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                    PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;
                    if (!NewInvoice.Provider.Foreign)
                    {
                        Ammount = (Ammount + Retention) / (decimal)1.16;
                    }

                    string AccountAC = "";
                    string AccountStringBank = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);

                    Policy Policy = new Policy();
                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = NewBT.Date_Bank.Value;
                    PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.ExchangeRate = NewInvoice.Rate;
                    PolicyTemplate.Modified_User = NewBT.Bank.Cat_AccountId_FK;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    if (AccountAC != "")
                    {
                        Policy.PolicyItems.Single(s => s.Account == "21029990000").Account = AccountAC;
                        Policy.PolicyItems.Single(s => s.Account == AccountAC).Ammount = Policy.PolicyItems.Single(s => s.Account == AccountAC).Ammount - Retention;
                        Policy.PolicyItems.Single(s => s.Account == AccountStringBank).Ammount = Policy.PolicyItems.Single(s => s.Account == AccountAC).Ammount;
                    }

                    result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

                    if (result == 0)
                        return result;
                }
                catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

                return result;
            }

        }


        /// <summary>
        /// Poliza de Factura de proveedor
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy220(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 220;
            string AccountAC = "";
            string Expense = "";
            try
            {
                var NewInvoice = _PPInvoiceRepository.GetSingle(a => a.Id == Id);
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Rate * NewInvoice.Amount;
                decimal Retention = NewInvoice.Rate * NewInvoice.Retention;
                string Concept = "Factura Proveedor: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                if (!NewInvoice.Provider.Foreign)
                {
                    Ammount = (Ammount + Retention) / (decimal)1.16;
                }
                PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-A2" : "-A1";
                if (NewInvoice.Provider.Account != null)
                {
                    if (NewInvoice.Provider.Account.Position1 != "0000")
                    {
                        AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                    }
                }
                if (NewInvoice.Provider.Account_Expense != null)
                {
                    PolicyTemplateCode = "220-AG1";
                    Expense = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account_Expense.Position1, NewInvoice.Provider.Account_Expense.Position2, NewInvoice.Provider.Account_Expense.Position3, NewInvoice.Provider.Account_Expense.Position4);

                }

                if (NewInvoice.Provider.Retention)
                {
                    PolicyTemplateCode += "R";
                }

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = NewInvoice.InvoiceDate;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                Policy.ExchangeRate = NewInvoice.Rate;
                PolicyTemplate.Name = Concept;
                if (NewInvoice.Provider.Retention)
                    Policy.PolicyItems = _Helpers.GetPolicyItemsRetention_2(PolicyTemplate, Retention);
                else
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);
                if (AccountAC != "")
                {
                    Policy.PolicyItems.Single(s => s.Account == "21029990000").Account = AccountAC;
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);
                }
                if (Expense != "")
                {
                    Policy.PolicyItems.Single(s => s.Account == "61009990000").Account = Expense;
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);
                }

                result = _Helpers.CreatePolicyWhitTemplate(NewInvoice.Cat_CompanyId_FK, Policy, Id);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;

        }

        /// <summary>
        /// Poliza de CXP
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy230(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 230;
            int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;

            try
            {
                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal Retention = NewBT.Bank.Currency.ExchangeRate == 1 ? NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.Retention) : NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.Retention) * NewBT.ExchangeRate.Value;
                string Concept = "CxP: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;
                string AccountAC = "";
                string AccountStringBank = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);

                Ammount = Ammount + Retention;

                if (Retention > 0)
                    PolicyTemplateCode += "-101";
                else
                    PolicyTemplateCode += "-A1";

                Policy Policy = new Policy
                {
                    Concept = Concept,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = NewBT.Date_Bank.Value
                };
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = NewInvoice.Rate;
                PolicyTemplate.Modified_User = NewBT.Bank.Cat_AccountId_FK;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                #region Change Accounts

                var _Provider = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice.Provider;
                string Provider_Account = string.Format("{0}{1}{2}{3}"
                        , _Provider.Account.Position1
                        , _Provider.Account.Position2
                        , _Provider.Account.Position3
                        , _Provider.Account.Position4
                    );

                string BankAccount = string.Format("{0}{1}{2}{3}"
                        , NewBT.Bank.Account.Position1
                        , NewBT.Bank.Account.Position2
                        , NewBT.Bank.Account.Position3
                        , NewBT.Bank.Account.Position4
                    );

                Policy.PolicyItems.Single(s => s.Account == "11020010000").Account = BankAccount;
                Policy.PolicyItems.Single(s => s.Account == "21029990000").Account = Provider_Account;

                #endregion

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }
        #endregion
    }
}
