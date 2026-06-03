using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.InteropServices;

namespace ITNS.ERP.Services.PolicyServices
{
    public class PolicyClass5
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
        public readonly IEntityBaseRepository<BoxCut> _BoxCutRepository;

        public int _CompanyId { get; set; }
        public string _ChargeAccount { get; set; }
        public string _SubscriptionAccount { get; set; }
        public string _Concept { get; set; }
        public decimal _Ammount { get; set; }
        public int _PolicyType { get; set; }
        public string _UUID { get; set; }
        public string _UUIDS { get; set; }
        public int _RecordType { get; set; }
        public int _ReferenceId { get; set; }
        public DateTime _PolicyDate { get; set; }
        public decimal _ExchangeRate { get; set; }
        public int _Original_Sys_PolicyProcessTypeId_FK { get; set; }



        #endregion

        #region Constructor
        public PolicyClass5(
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
            , IEntityBaseRepository<BoxCut> BoxCutRepository

            )
        {
            _unitOfWork = unitOfWork;
            _BoxCutRepository = BoxCutRepository;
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

        #region Class 5 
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
                var Invoice = _InvoiceRepository.GetSingle(a => a.Id == Id, i => i.Sale);
                if (Invoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                //if(Invoice.Sale?.Sys_TypeSaleId_FK != 5)
                //    return 0;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Invoice.Cat_CompanyId_FK))
                    return 0;

                decimal Ammount = Invoice.Total * Invoice.ExchangeRate;
                decimal Subtotal =  Invoice.SubTotal   * Invoice.ExchangeRate;
                string Concept = " Factura " + Invoice.Folio;
                var customer = _CustomerRepository.FindBy(a => a.Id == Invoice.Cat_CustomerId_FK).FirstOrDefault();
                if (customer != null)
                    Concept += " Cliente " + customer.Name;

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PolicyTemplateCode = PolicyTemplateCode + "-1";
                if (Invoice.PaymentTerms != null)
                {
                    if (Invoice.PaymentTerms.Days == 0)
                        PolicyTemplateCode = PolicyTemplateCode + "C";

                }
                else if (Invoice.SA_POSInvoice.Count != 0)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "C";
                }

                if (Invoice.IVA == 8)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-8";
                }
                else if (Invoice.IVA == 16)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-16";
                }
                #endregion

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = Invoice.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = Invoice.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                _Helpers._REFERENCE = string.Format("{0}-{1}", Invoice.Company.CompanyStartFolio.PrefixInvoice, Invoice.Folio);
                _Helpers._UUID = Invoice.UUID;
                if (customer.Account != null)
                {
                    string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                    if (customer.TypeCustomer == Model.System.enums.Catalogs.TypeCustomer.Prospect || customer.TypeCustomer == Model.System.enums.Catalogs.TypeCustomer.Contact)
                    {
                        int PGAccount = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 1).Cat_AccountId_FK;
                        CustummerAccount = _Helpers.GetAccountString(PGAccount);
                    }
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = Invoice.Total * Invoice.ExchangeRate;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = Invoice.UUID;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Ammount = Invoice.SubTotal * Invoice.ExchangeRate;
                }

                int AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 2).Cat_AccountId_FK;


                int AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 5).Cat_AccountId_FK;


                int AccountDesId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 4).Cat_AccountId_FK;

                Policy.PolicyItems.Add(new PolicyItem
                {
                    Account = _Helpers.GetAccountString(Invoice.IVA == 8 ? AccountIVA8NCId : AccountIVA16NCId),
                    Ammount = _Helpers.Truncate( (Invoice.SubTotal - (Invoice.DiscountAmount==null?0:Invoice.DiscountAmount.Value)) * (Invoice.IVA / 100) * Invoice.ExchangeRate,2),
                    MovementType = 2,
                    Concept = Policy.Concept,
                    DETUUID = Invoice.UUID
                });

                if (Invoice.DiscountAmount != null)
                {
                    if (Invoice.DiscountAmount.Value != 0)
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(AccountDesId),
                            Ammount = _Helpers.Truncate(Invoice.DiscountAmount.Value * Invoice.ExchangeRate, 2),
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETUUID = Invoice.UUID
                        });
                }

                #region CostoVenta 
                decimal Costo = 0;

                foreach (var c in Invoice.CFDI_InvoiceItem)
                {
                    Costo += c.Quantity * c.Article.AverageCost;
                }

                int AccountCostoVId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 14).Cat_AccountId_FK;


                int AccountINVId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 15).Cat_AccountId_FK;

                Policy.PolicyItems.Add(new PolicyItem
                {
                    Account = _Helpers.GetAccountString(AccountCostoVId),
                    Ammount = Costo,
                    MovementType = 1,
                    Concept = Policy.Concept,
                    DETUUID = Invoice.UUID
                });

                Policy.PolicyItems.Add(new PolicyItem
                {
                    Account = _Helpers.GetAccountString(AccountINVId),
                    Ammount = Costo,
                    MovementType = 2,
                    Concept = Policy.Concept,
                    DETUUID = Invoice.UUID
                });

                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                #endregion
                foreach (var c in Policy.PolicyItems)
                {
                    c.DETUUID = Invoice.UUID;
                }
                result = _Helpers.CreatePolicyWhitTemplate(Invoice.Cat_CompanyId_FK, Policy, Id);

                //CreatePolicy101(Id);

                if (result == 0)
                    return result;

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de Costo de venta (Factura y NC)
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy101(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 101;
            try
            {

                var Invoice = _InvoiceRepository.GetSingle(a => a.Id == Id, a => a.Customer.CustomerShipTo,
                    a => a.InvoiceRelationNC.Select(s => s.Invoice_AP.CFDI_InvoiceItem));
                if (Invoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Invoice.Id, Invoice.Cat_CompanyId_FK))
                    return 0;

                #region innicializamos informacion  
                bool IsForeignCustomer = Invoice.Customer.Foreign;
                var costo = Invoice.CFDI_InvoiceItem.Sum(a => a.Quantity * a.AverageCost);

                if (costo < 1)
                    return 0;

                string textoConcepto1 = "Factura: ";
                if (Invoice.Cat_TypeInvoiceId_FK == 3)
                    textoConcepto1 = "NC: ";
                string textoConcepto2 = " | ";
                string concept = textoConcepto1 + Invoice.Folio.ToString() + textoConcepto2 + Invoice.Customer.Name;

                string ConceptoCostoDeVentas = "Costo de Venta " + concept;
                if (ConceptoCostoDeVentas.Length > 100)
                    ConceptoCostoDeVentas.Substring(0, 99);
                #endregion

                #region cuenta almacen   
                var WarehouseAccountId = 0;
                if (Invoice.Cat_TypeInvoiceId_FK != 3)
                    WarehouseAccountId = Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.Cat_AccountId_FK;
                if (Invoice.Cat_TypeInvoiceId_FK == 3)
                    WarehouseAccountId = Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.Cat_AccountId_FK;
                string sCuentaAbono = _Helpers.GetAccountString(WarehouseAccountId);
                #endregion

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                if (Invoice.Cat_TypeInvoiceId_FK == 3)
                {
                    if (IsForeignCustomer)
                        PolicyTemplateCode = PolicyTemplateCode + "-N2";
                    else
                        PolicyTemplateCode = PolicyTemplateCode + "-N1";
                }
                else
                {
                    if (IsForeignCustomer)
                        PolicyTemplateCode = PolicyTemplateCode + "-F2";
                    else
                        PolicyTemplateCode = PolicyTemplateCode + "-F1";
                }
                #endregion

                Policy Policy = new Policy();
                Policy.Concept = ConceptoCostoDeVentas;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = Invoice.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = costo;
                PolicyTemplate.Name = ConceptoCostoDeVentas;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = Invoice.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                //Reemplazamos la cuenta de almacen
                if (sCuentaAbono != "")
                    Policy.PolicyItems.Single(s => s.Account == "11110000000").Account = sCuentaAbono;

                return _Helpers.CreatePolicyWhitTemplate(Invoice.Cat_CompanyId_FK, Policy, Id);
            }
            catch (Exception ex)
            {
                _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id);
            }

            return 0;
        }


        /// <summary>
        /// Poliza de Costo de venta (Factura y NC)
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public Policy CreatePolicy101_Policy(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 101;
            try
            {

                var Invoice = _InvoiceRepository.GetSingle(a => a.Id == Id, a => a.Customer.CustomerShipTo,
                    a => a.InvoiceRelationNC.Select(s => s.Invoice_AP.CFDI_InvoiceItem));
                if (Invoice == null)
                    return null;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Invoice.Id, Invoice.Cat_CompanyId_FK))
                    return null;

                #region innicializamos informacion  
                bool IsForeignCustomer = Invoice.Customer.Foreign;
                var costo = Invoice.CFDI_InvoiceItem.Sum(a => a.Quantity * a.AverageCost);

                if (costo < 1)
                    return null;

                string textoConcepto1 = "Factura: ";
                if (Invoice.Cat_TypeInvoiceId_FK == 3)
                    textoConcepto1 = "NC: ";
                string textoConcepto2 = " | ";
                string concept = textoConcepto1 + Invoice.Folio.ToString() + textoConcepto2 + Invoice.Customer.Name;

                string ConceptoCostoDeVentas = "Costo de Venta " + concept;
                if (ConceptoCostoDeVentas.Length > 100)
                    ConceptoCostoDeVentas.Substring(0, 99);
                #endregion

                #region cuenta almacen   
                var WarehouseAccountId = 0;
                if (Invoice.Cat_TypeInvoiceId_FK != 3)
                    WarehouseAccountId = Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.Cat_AccountId_FK;
                if (Invoice.Cat_TypeInvoiceId_FK == 3)
                    WarehouseAccountId = Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.Cat_AccountId_FK;
                string sCuentaAbono = _Helpers.GetAccountString(WarehouseAccountId);
                #endregion

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                if (Invoice.Cat_TypeInvoiceId_FK == 3)
                {
                    if (IsForeignCustomer)
                        PolicyTemplateCode = PolicyTemplateCode + "-N2";
                    else
                        PolicyTemplateCode = PolicyTemplateCode + "-N1";
                }
                else
                {
                    if (IsForeignCustomer)
                        PolicyTemplateCode = PolicyTemplateCode + "-F2";
                    else
                        PolicyTemplateCode = PolicyTemplateCode + "-F1";
                }
                #endregion

                Policy Policy = new Policy();
                Policy.Concept = ConceptoCostoDeVentas;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = Invoice.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = costo;
                PolicyTemplate.Name = ConceptoCostoDeVentas;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = Invoice.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                //Reemplazamos la cuenta de almacen
                if (sCuentaAbono != "")
                    Policy.PolicyItems.Single(s => s.Account == "11110000000").Account = sCuentaAbono;

                return Policy;
            }
            catch (Exception ex)
            {
                _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id);
            }

            return null;
        }

        /// <summary>
        /// Poliza de costo de venta real (Factura y NC)
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy102(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 102;
            try
            {

                var MonthlyC = _MonthlyClosureInvoicesRepository.GetSingle(a => a.Id == Id, a => a.CFDI_Invoice.Customer,
                                    a => a.MonthlyClosure, a => a.CFDI_Invoice.InvoiceRelationNC.Select(s => s.Invoice_AP.CFDI_InvoiceItem));
                if (MonthlyC == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, MonthlyC.Id, MonthlyC.CFDI_Invoice.Cat_CompanyId_FK))
                    return 0;


                #region innicializamos informacion  
                bool IsForeignCustomer = MonthlyC.CFDI_Invoice.Customer.Foreign;
                var costo = MonthlyC.Difference;

                if (costo < 1 && costo > -1)
                    return 0;

                string textoConcepto1 = "Factura: ";
                if (MonthlyC.CFDI_Invoice.Cat_TypeInvoiceId_FK == 3)
                    textoConcepto1 = "NC: ";
                string textoConcepto2 = " | ";
                string concept = textoConcepto1 + MonthlyC.CFDI_Invoice.Folio.ToString() + textoConcepto2 + MonthlyC.CFDI_Invoice.Customer.Name;

                string ConceptoCostoDeVentas = "Costo de Venta Real" + concept;
                if (ConceptoCostoDeVentas.Length > 100)
                    ConceptoCostoDeVentas.Substring(0, 99);
                #endregion

                #region cuenta almacen   
                var WarehouseAccountId = 0;
                if (MonthlyC.CFDI_Invoice.Cat_TypeInvoiceId_FK != 3)
                    WarehouseAccountId = MonthlyC.CFDI_Invoice.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.Cat_AccountId_FK;
                if (MonthlyC.CFDI_Invoice.Cat_TypeInvoiceId_FK == 3)
                    WarehouseAccountId = MonthlyC.CFDI_Invoice.InvoiceRelationNC.FirstOrDefault().Invoice_AP.CFDI_InvoiceItem.FirstOrDefault().SaleItem.Sale.Warehouse.Cat_AccountId_FK;
                string sCuentaAbono = _Helpers.GetAccountString(WarehouseAccountId);
                #endregion

                #region seleccionamos la plantilla
                string PolicyTemplateCode = "101";

                if (MonthlyC.CFDI_Invoice.Cat_TypeInvoiceId_FK == 3)
                {
                    if (costo < 0)
                    {
                        if (IsForeignCustomer)
                            PolicyTemplateCode += "-F2";
                        else
                            PolicyTemplateCode += "-F1";

                        costo = costo * -1;
                    }
                    else
                    {
                        if (IsForeignCustomer)
                            PolicyTemplateCode += "-N2";
                        else
                            PolicyTemplateCode += "-N1";
                    }

                }
                else
                {
                    if (costo < 0)
                    {
                        if (IsForeignCustomer)
                            PolicyTemplateCode += "-N2";
                        else
                            PolicyTemplateCode += "-N1";

                        costo = costo * -1;
                    }
                    else
                    {
                        if (IsForeignCustomer)
                            PolicyTemplateCode += "-F2";
                        else
                            PolicyTemplateCode += "-F1";
                    }
                }
                #endregion

                Policy Policy = new Policy
                {
                    Concept = ConceptoCostoDeVentas,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = MonthlyC.MonthlyClosure.PolicyDate
                };
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = costo;
                PolicyTemplate.Name = ConceptoCostoDeVentas;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = MonthlyC.CFDI_Invoice.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                //Reemplazamos la cuenta de almacen
                if (sCuentaAbono != "")
                    Policy.PolicyItems.Single(s => s.Account == "11110000000").Account = sCuentaAbono;

                return _Helpers.CreatePolicyWhitTemplate(MonthlyC.CFDI_Invoice.Cat_CompanyId_FK, Policy, Id);
            }
            catch (Exception ex)
            {
                _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id);
            }

            return 0;
        }

        /// <summary>
        /// Poliza de costo de venta periodico
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns> 
        public int CreatePolicy103(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 103;
            //  Verificar si existe la factura
            var item = _MonthlyClosureRepository.GetSingle(a => a.Id == Id);
            if (item == null)
                return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

            string textoConcepto1 = "Periodo: ";
            string textoConcepto2 = " | ";

            string concept = textoConcepto1 + item.Year.ToString() + textoConcepto2 + item.Month.ToString();

            if (concept.Length > 100)
                concept.Substring(0, 99);

            int CompanyId = item.Cat_CompanyId_FK;

            if (_SyncPOLRepository.GetAll().Where(w => w.ReferenceId == item.Id && w.Sys_PolicyProcessTypeId_FK == Sys_PolicyProcessTypeId_FK).Count() == 0)
            {
                string ConceptoCostoDeVentas = "Costo de Venta " + concept;
                if (ConceptoCostoDeVentas.Length > 100)
                    ConceptoCostoDeVentas.Substring(0, 99);

                Policy Policy = new Policy();
                Policy.Concept = ConceptoCostoDeVentas;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = item.PolicyDate;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(Sys_PolicyProcessTypeId_FK + "");
                PolicyTemplate.Name = ConceptoCostoDeVentas;
                List<PolicyItem> PolicyItems = new List<PolicyItem>();
                foreach (var p in PolicyTemplate.PolicyItemTemplate)
                {
                    string AccountString = _Helpers.GetAccountString(p.Cat_AccountId_FK);
                    if (AccountString == "11090200000")
                    {
                        PolicyItems.Add(new PolicyItem
                        {
                            Account = AccountString,
                            Concept = ConceptoCostoDeVentas,
                            Ammount = item.StandardTotalMan,
                            MovementType = p.Type
                        });
                    }
                    else if (AccountString == "11090300000")
                    {
                        PolicyItems.Add(new PolicyItem
                        {
                            Account = AccountString,
                            Concept = ConceptoCostoDeVentas,
                            Ammount = item.StandardTotalMachine,
                            MovementType = p.Type
                        });
                    }
                    else if (AccountString == "51020010099")
                    {
                        PolicyItems.Add(new PolicyItem
                        {
                            Account = AccountString,
                            Concept = ConceptoCostoDeVentas,
                            Ammount = item.RealTotalMan,
                            MovementType = p.Type
                        });
                    }
                    else if (AccountString == "51030014900")
                    {
                        PolicyItems.Add(new PolicyItem
                        {
                            Account = AccountString,
                            Concept = ConceptoCostoDeVentas,
                            Ammount = item.RealTotalMachine,
                            MovementType = p.Type
                        });
                    }
                    else if (AccountString == "51000050000")
                    {
                        int type = 1;
                        decimal ExtraTotal = item.ExtraTotal;
                        if (item.ExtraTotal < 0)
                        {
                            type = 2;
                            ExtraTotal = item.ExtraTotal * -1;
                        }

                        PolicyItems.Add(new PolicyItem
                        {
                            Account = AccountString,
                            Concept = ConceptoCostoDeVentas,
                            Ammount = ExtraTotal,
                            MovementType = type
                        });
                    }
                }

                Policy.PolicyItems = PolicyItems;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);

                return _Helpers.CreatePolicyWhitTemplate(item.Cat_CompanyId_FK, Policy, Id);
            }

            return 0;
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

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString() + (customer.Foreign != true ? "-1" : "-2");

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = InvoiceAnt.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Subtotal;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = InvoiceAnt.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                result = _Helpers.CreatePolicyWhitTemplate(InvoiceAnt.Cat_CompanyId_FK, Policy, Id);


                if (customer.Account != null)
                {
                    string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                }

                foreach (var c in Policy.PolicyItems)
                {
                    c.DETUUID = InvoiceAnt.UUID;
                }
                if (result == 0)
                    return result;

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de Factura de Servicio
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy105(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 105;
            try
            {
                var Invoice = _InvoiceRepository.GetSingle(a => a.Id == Id, i => i.Sale);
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

                if (Invoice.IVA == 8)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-8";
                }
                else if (Invoice.IVA == 16)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-16";
                }
                #endregion

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = Invoice.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Subtotal;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = Invoice.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                _Helpers._REFERENCE = string.Format("{0}-{1}", Invoice.Company.CompanyStartFolio.PrefixInvoice, Invoice.Folio);
                _Helpers._UUID = Invoice.UUID;
                if (customer.Account != null)
                {
                    string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = Invoice.Total * Invoice.ExchangeRate;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = Invoice.UUID;
                }

                int AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 2).Cat_AccountId_FK;


                int AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 5).Cat_AccountId_FK;



                Policy.PolicyItems.Add(new PolicyItem
                {
                    Account = _Helpers.GetAccountString(Invoice.IVA == 8 ? AccountIVA8NCId : AccountIVA16NCId),
                    Ammount = _Helpers.Truncate( Invoice.SubTotal * (Invoice.IVA / 100) * Invoice.ExchangeRate,2),
                    MovementType = 2,
                    Concept = Policy.Concept, 
                    DETUUID= Invoice.UUID
                });

                foreach (var c in Policy.PolicyItems)
                {
                    c.DETUUID = Invoice.UUID;
                }
                result = _Helpers.CreatePolicyWhitTemplate(Invoice.Cat_CompanyId_FK, Policy, Id);
                 
                if (result == 0)
                    return result;

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de costo de venta ajuste
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns> 
        public int CreatePolicy106(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 106;
            try
            {

                var MonthlyC = _MonthlyClosureRepository.GetSingle(a => a.Id == Id);
                if (MonthlyC == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, MonthlyC.Id, MonthlyC.Cat_CompanyId_FK))
                    return 0;


                #region innicializamos informacion   
                var costo = MonthlyC.ExtraTotal;

                if (costo < 1 && costo > -1)
                    return 0;

                string textoConcepto1 = "Ajuste: ";
                string textoConcepto2 = " / ";
                string concept = textoConcepto1 + MonthlyC.Month.ToString() + textoConcepto2 + MonthlyC.Year.ToString();

                string ConceptoCostoDeVentas = "Costo de Venta" + concept;
                if (ConceptoCostoDeVentas.Length > 100)
                    ConceptoCostoDeVentas.Substring(0, 99);
                #endregion

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                if (costo > 0)
                {
                    PolicyTemplateCode += "-1";
                }
                else
                {
                    PolicyTemplateCode += "-2";
                    costo = costo * -1;
                }

                #endregion

                Policy Policy = new Policy
                {
                    Concept = ConceptoCostoDeVentas,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = MonthlyC.PolicyDate
                };
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = costo;
                PolicyTemplate.Name = ConceptoCostoDeVentas;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = 1;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                return _Helpers.CreatePolicyWhitTemplate(MonthlyC.Cat_CompanyId_FK, Policy, Id);
            }
            catch (Exception ex)
            {
                _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id);
            }

            return 0;
        }

        /// <summary>
        /// Poliza de NC Devolucion 
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy110(int Id)
        {

            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 110;
            try
            {
                var Invoice = _InvoiceRepository.GetSingle(a => a.Id == Id, i => i.Sale);
                if (Invoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Invoice.Cat_CompanyId_FK))
                    return 0;

                decimal Ammount = Invoice.Total * Invoice.ExchangeRate;
                decimal Subtotal = Invoice.SubTotal * Invoice.ExchangeRate;
                string Concept = " NC " + Invoice.Folio; 
                var customer = _CustomerRepository.FindBy(a => a.Id == Invoice.Cat_CustomerId_FK).FirstOrDefault();
                if (customer != null)
                    Concept += " Cliente " + customer.Name;

                bool Paid = false;
                foreach (var item in Invoice.InvoiceRelationNC)
                {
                    if (item.Invoice_OR != null)
                    { 
                        if (item.Invoice_OR.InvoiceStatusId_FK == 5 || item.Invoice_OR.InvoiceStatusId_FK == 6)
                            Paid = true;
                    }
                }

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                #endregion

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = Invoice.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Subtotal;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = Invoice.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                _Helpers._REFERENCE = string.Format("{0}-{1}", Invoice.Company.CompanyStartFolio.PrefixCreditNote, Invoice.Folio);
                _Helpers._UUID = Invoice.UUID;
                if (customer.Account != null)
                {
                    string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Ammount = Invoice.Total * Invoice.ExchangeRate;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETUUID = Invoice.UUID;
                }

                int AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 2).Cat_AccountId_FK;


                int AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 5).Cat_AccountId_FK;
                if (Paid)
                {

                    AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                               .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 3).Cat_AccountId_FK;


                    AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 6).Cat_AccountId_FK;
                }


                Policy.PolicyItems.Add(new PolicyItem
                {
                    Account = _Helpers.GetAccountString(Invoice.IVA == 8 ? AccountIVA8NCId : AccountIVA16NCId),
                    Ammount = _Helpers.Truncate( Invoice.SubTotal * (Invoice.IVA / 100) * Invoice.ExchangeRate,2),
                    MovementType = 1,
                    Concept = Policy.Concept,
                    DETUUID = Invoice.UUID
                });

                foreach (var c in Policy.PolicyItems)
                {
                    c.DETUUID = Invoice.UUID;
                }
                result = _Helpers.CreatePolicyWhitTemplate(Invoice.Cat_CompanyId_FK, Policy, Id);

                if (result == 0)
                    return result;

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de cancelacion de factura con NC total
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy111(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 110;
            int CreditNoteId = Id;
            try
            {
                var creditNoteReturn = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId, a => a.Customer.CustomerShipTo, a => a.InvoiceRelationNC.Select(S => S.Invoice_AP));
                if (creditNoteReturn == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, creditNoteReturn.Cat_CompanyId_FK))
                    return 0;

                decimal Ammount = 0;
                decimal Total = creditNoteReturn.Total;
                decimal SubTotal = creditNoteReturn.SubTotal;
                decimal ExchangeRate = creditNoteReturn.ExchangeRate;

                var items = _InvoiceItemRepository.FindBy(a => a.InvoiceId_FK == creditNoteReturn.Id);
                if (items != null)
                    foreach (var item in items)
                        Ammount += item.Amount;

                if (creditNoteReturn.Cat_CurrencyId_FK == 2)
                {
                    Ammount = Ammount * ExchangeRate;
                    Total = Total * ExchangeRate;
                    SubTotal = SubTotal * ExchangeRate;
                }

                bool bIVA = Total != Ammount;
                string Concept = "NOC" + creditNoteReturn.Folio + " | " + creditNoteReturn.Customer.Name;


                #region Validamos si lleva iva o si es imex
                bool HasImmex = false;
                bool IsForeignCustomer = creditNoteReturn.Customer.Foreign;
                if (creditNoteReturn.Customer.CustomerShipTo != null)
                    HasImmex = creditNoteReturn.Customer.CustomerShipTo.FirstOrDefault().TypeOperationId == 1;
                bool IVA = IsForeignCustomer == false && HasImmex == false;
                #endregion

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                if (HasImmex && IsForeignCustomer == false)
                    PolicyTemplateCode = PolicyTemplateCode + "-3";
                else if (IsForeignCustomer)
                    PolicyTemplateCode = PolicyTemplateCode + "-2";
                else
                    PolicyTemplateCode = PolicyTemplateCode + "-1";
                #endregion

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = creditNoteReturn.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = SubTotal;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.OriginalDate = creditNoteReturn.Created_Date;
                Policy.ExchangeRate = creditNoteReturn.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);

                if (creditNoteReturn.Customer.Account != null)
                {
                    string CustummerAccount = _Helpers.GetAccountString(creditNoteReturn.Customer.Cat_AccountId_FK.Value);
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = CustummerAccount;
                }


                Policy CV = CreatePolicy101_Policy(Id);

                if (CV != null)
                {
                    foreach (var item in CV.PolicyItems)
                    {
                        Policy.PolicyItems.Add(item);
                    }
                }


                result = _Helpers.CreatePolicyWhitTemplate(creditNoteReturn.Cat_CompanyId_FK, Policy, Id);

                //CreatePolicy101(Id);

                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de cancelacion de NC (Devolucion y Descuento)
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy112(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 112;
            int CreditNoteId = Id;
            try
            {
                var creditNoteReturn = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId, a => a.Customer.CustomerShipTo, a => a.InvoiceRelationNC.Select(S => S.Invoice_AP));
                if (creditNoteReturn == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, creditNoteReturn.Cat_CompanyId_FK))
                    return 0;

                int Lasproccess = 0;
                string type = "";
                if (creditNoteReturn.Cat_TypeInvoiceId_FK == 2)
                {
                    Lasproccess = 200;
                    type = "(descuento)";
                }
                else
                if (creditNoteReturn.Cat_TypeInvoiceId_FK == 3)
                {
                    Lasproccess = 110;
                    type = "(devolución)";
                }

                SyncPOL Pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id && s.Sys_PolicyProcessTypeId_FK == Lasproccess);

                result = _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación Nota de credito " + creditNoteReturn.Folio + " " + type, null);

                if (Lasproccess == 110)
                {
                    Pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id && s.Sys_PolicyProcessTypeId_FK == 101);
                    _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación Costo Venta NC" + creditNoteReturn.Folio + " " + type, null);
                }

                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza cancelacion de complemento de pago 
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy113(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 113;
            try
            {
                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.CFDI_Invoice, a => a.CFDI_Invoice.Customer,
                    a => a.TransactionInvoice.Select(s => s.Invoice.Customer));
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewBT.Bank.Cat_CompanyId_FK))
                    return 0;

                SyncPOL Police = _SyncPOLRepository.GetSingle(s => s.ReferenceId == NewBT.Id && s.Sys_PolicyProcessTypeId_FK == 190);

                return _Helpers.CancelPolicy(Police, Sys_PolicyProcessTypeId_FK, "Cancelación complemento de pago CP" + (NewBT.CFDI_Invoice == null ? NewBT.Folio : NewBT.CFDI_Invoice.Folio) + "", null);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(113, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de cancelacion de factura (ventas, anticipos y servicio)
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy115(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 115;
            int CreditNoteId = Id;
            try
            {
                var Invoice = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId, a => a.Customer.CustomerShipTo, a => a.InvoiceRelationNC.Select(S => S.Invoice_AP));
                if (Invoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Invoice.Cat_CompanyId_FK))
                    return 0;

                int Lasproccess = 0;
                string type = "";

                if (Invoice.Cat_TypeInvoiceId_FK == 1)
                {
                    Lasproccess = 100;
                    type = "(ventas)";
                }
                else
                if (Invoice.Cat_TypeInvoiceId_FK == 4)
                {
                    Lasproccess = 104;
                    type = "(anticipos)";
                }
                else
                if (Invoice.Cat_TypeInvoiceId_FK == 5)
                {
                    Lasproccess = 105;
                    type = "(servicios)";
                }

                SyncPOL Pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id && s.Sys_PolicyProcessTypeId_FK == Lasproccess);
                result = _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación Factura " + Invoice.Folio + " " + type, null);

                if (Lasproccess == 100)
                {
                    Pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id && s.Sys_PolicyProcessTypeId_FK == 101);
                    _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación Costo Venta FAC" + Invoice.Folio + " " + type, null);
                }

                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de Recepcion de material
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy120(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 120;
            int ReceptionId = Id;
            try
            {
                var Reception = _ReceptionRepository.GetSingle(a => a.Id == ReceptionId);
                if (Reception == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                var PO = _PurchaseOrderRepository.GetSingle(a => a.Id == Reception.PO_PurchaseOrderId_FK);

                if (Reception == null || PO == null)
                    return 0;

                var monto = _ReceptionItemRepository
                    .FindBy(a =>
                        a.RE_ReceptionId_FK == ReceptionId
                        && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 5)
                    )
                    .Sum(a => a.ToReceive * a.PurchaseOrderItem.UnitCost * a.Reception.ExchangeRate);

                decimal TasaIVA = Reception.PurchaseOrder.IVA;

                string concept = "Recepción material: ";
                concept += Reception.Folio.ToString();
                concept += " | OC" + PO.Folio.ToString();
                concept += " | " + PO.Provider.Name;
                concept += " | " + PO.Warehouse.Name;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Reception.Cat_CompanyId_FK))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                //#region cuenta almacen   
                //var WarehouseAccountId = 0;
                //WarehouseAccountId = Reception.PurchaseOrder.Warehouse.Cat_AccountId_FK;
                //string sCuentaAbono = _Helpers.GetAccountString(WarehouseAccountId);
                //#endregion

                /*
                 *  Póliza principal
                 */
                Policy Policy = new Policy();
                Policy.Concept = concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = Reception.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = monto;
                PolicyTemplate.Name = concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = Reception.ExchangeRate;
                ////Reemplazamos la cuenta de almacen
                //if (sCuentaAbono != "")
                //    Policy.PolicyItems.Single(s => s.Account == "11110100001" || s.Account == "11110100000").Account = sCuentaAbono;

                result = _Helpers.CreatePolicyWhitTemplate(Reception.Cat_CompanyId_FK, Policy, Id);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;

        }

        /// <summary>
        /// Poliza de NC-Recepcion de material
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy121(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 121;
            int ReceptionId = Id;
            try
            {
                var Return = _PPInvoice_ReturnRepository.GetSingle(a => a.Id == Id);
                var NewInvoice = _PPInvoiceRepository.GetSingle(a => a.Id == Return.PP_InvoiceId_FK);
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Rate * NewInvoice.Amount;
                decimal Retention = NewInvoice.Rate * NewInvoice.Retention;
                string Concept = "NC Recepcion Proveedor: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-2" : "-1";


                if (!NewInvoice.Provider.Foreign)
                {
                    Ammount = (Ammount + Retention) / (decimal)1.16;
                }

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = NewInvoice.InvoiceDate;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = NewInvoice.Rate;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);


                result = _Helpers.CreatePolicyWhitTemplate(NewInvoice.Cat_CompanyId_FK, Policy, Id);
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;

        }

        /// <summary>
        /// Poliza de cancelacion de Recepcion de material
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy122(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 122;
            int CreditNoteId = Id;
            try
            {

                var Reception = _ReceptionRepository.GetSingle(a => a.Id == Id);
                if (Reception == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Reception.Cat_CompanyId_FK))
                    return 0;


                int Lasproccess = 120;

                SyncPOL Pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id && s.Sys_PolicyProcessTypeId_FK == Lasproccess);
                result = _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación RM " + Pol.Concept, null);


                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de vale de almacen 
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy130(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 130;
            int DocumentWarehouseId = Id;
            try
            {
                var DocumentWarehouse = _DocumentWarehouseRepository.GetSingle(a => a.Id == DocumentWarehouseId);
                if (DocumentWarehouse == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                var registro = _DocumentWarehouseItemLotRepository
                    .FindBy(a =>
                        a.DocumentWarehouseItem.DcW_DocumentWarehouseId_FK == DocumentWarehouseId
                        && a.DocumentWarehouseItem.DocumentWarehouse.Pln_PlanningHeadId_FK == null
                        && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 5)
                    );

                if (registro != null)
                {
                    var total = registro.Sum(a => a.Quantity * a.DocumentWarehouseItem.Article.AverageCost);
                    var ValeId = DocumentWarehouseId;
                    var folioVale = string.Format("{0}{1}"
                        , DocumentWarehouse.Company.CompanyStartFolio.PrefixDocumentWarehouse
                        , DocumentWarehouse.Folio
                        );

                    decimal Ammount = total;
                    string Concept = folioVale;

                    if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, DocumentWarehouse.Cat_CompanyId_FK))
                        return 0;

                    string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                    Policy Policy = new Policy
                    {
                        Concept = Concept,
                        PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                        RecordType = Sys_PolicyProcessTypeId_FK,
                        Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                        OriginalDate = DocumentWarehouse.Created_Date
                    };
                    PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    result = _Helpers.CreatePolicyWhitTemplate(DocumentWarehouse.Cat_CompanyId_FK, Policy, Id);

                }
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;
        }

        /// <summary>
        /// Poliza de vale de regreso
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy131(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 131;
            int NewReturnDWId = Id;
            try
            {
                var Regreso = _ReturnDocumentWarehouseRepository.FindBy(a => a.Id == NewReturnDWId).FirstOrDefault();
                if (Regreso == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                var TotalRegreso = Regreso.ReturnDocumentWarehouseItem
                    .Where(a => a.DocumentWarehouseItemLot.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 5))
                    .Select(a => a.Quantity * a.DocumentWarehouseItemLot.DocumentWarehouseItem.Article.AverageCost)
                    .DefaultIfEmpty(0)
                    .Sum();

                var FolioRegreso = string.Format("{0}{1}"
                    , Regreso.DocumentWarehouse.Company.CompanyStartFolio.PrefixReturnDocumentWarehouse
                    , Regreso.Folio
                    );
                var RegresoId = Regreso.Id;

                decimal Ammount = TotalRegreso;
                string Concept = FolioRegreso;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Regreso.DocumentWarehouse.Cat_CompanyId_FK))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                Policy Policy = new Policy
                {
                    Concept = Concept,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = Regreso.Created_Date
                };
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                result = _Helpers.CreatePolicyWhitTemplate(Regreso.DocumentWarehouse.Cat_CompanyId_FK, Policy, Id);


            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }


        /// <summary>
        /// Poliza de Corte de caja
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy140(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 140;
            try
            {
                var CorteCaja = _BoxCutRepository.FindBy(a => a.Id == Id).FirstOrDefault();
                if (CorteCaja == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);


                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, CorteCaja.Warehouse.Cat_CompanyId_FK))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                Policy Policy = new Policy
                {
                    Concept = "Corte de Caja: " + string.Format("{0}{1}{2}", "1", CorteCaja.Warehouse.Code, CorteCaja.Folio.ToString("D6")) + " " + CorteCaja.Warehouse.Name,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Ingresos),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = CorteCaja.Created_Date
                };

                #region CuentasGenerales
                int AccountPGId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 1).Cat_AccountId_FK;


                int AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 2).Cat_AccountId_FK;


                int AccountIVA8CId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 3).Cat_AccountId_FK;


                int AccountDesId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 4).Cat_AccountId_FK;


                int AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 5).Cat_AccountId_FK;


                int AccountIVA16CId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 6).Cat_AccountId_FK;

                int AccountPajoyCTercerosCId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 7).Cat_AccountId_FK;

                int AccountPaguitosCId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 26).Cat_AccountId_FK;

                int AccountCOBROS_EMPLEADOSId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 27).Cat_AccountId_FK;

                int AccountAPARTADOSId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 28).Cat_AccountId_FK;

                int AccountCREDITOTOTALId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 29).Cat_AccountId_FK;

                int AccountCREDITOTOTALFINACIADOId = _CompanyRepository.GetAll().Where(s => s.Id == CorteCaja.Warehouse.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 31).Cat_AccountId_FK;
                #endregion

                decimal totalFac = 0;
                decimal totalClient = 0;
                decimal totalDescu = 0;
                decimal totalPaguitos = 0;

                decimal totalefv = 0;
                decimal totalefvCorte = 0;
                decimal totalDiferencia = 0;
                decimal totalApartado = 0;
                decimal totalCreditoTotal = 0;
                decimal totalCreditoTotalEQP = 0;

                totalefvCorte = CorteCaja.BoxCutItem.Where(w => w.RetailPaymentMethod.Code == "EFVO" || w.RetailPaymentMethod.Code == "DOLARES").Sum(s => s.Total);

                totalApartado = CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "ABONO").Sum(s => s.SA_POS.Total);

                totalCreditoTotal = CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "SORIANA_CT" || w.SA_POS.POS_Origin?.RetailTypeSale.Code == "SORIANA_CT")
                   .SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                         .Where(w => w.RetailPaymentMethod.Code != "CREDITO")
                          .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                totalCreditoTotal += CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "PAGOCTOTAL" || w.SA_POS.POS_Origin?.RetailTypeSale.Code == "PAGOCTOTAL")
                            .SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                            .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                totalCreditoTotal += CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "PAGPUBCRE" || w.SA_POS.POS_Origin?.RetailTypeSale.Code == "PAGPUBCRE")
                            .SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                            .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                totalCreditoTotal += CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "VTAPUBCRE" || w.SA_POS.POS_Origin?.RetailTypeSale.Code == "VTAPUBCRE")
                            .SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                           .Where(w => w.RetailPaymentMethod.Code != "CREDITO")
                            .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                totalCreditoTotal += CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code == "VTACTOTAL" || w.SA_POS.POS_Origin?.RetailTypeSale.Code == "VTACTOTAL")
                            .SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                           .Where(w => w.RetailPaymentMethod.Code != "CREDITO")
                            .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);

                totalDescu += CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code != "CAN").SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                           .Where(w => w.Cat_TPVId_FK == null && w.RetailPaymentMethod.Code != "CREDITO"
                           && w.RetailPaymentMethod.Code != "EFVO"
                           && w.RetailPaymentMethod.Code != "CLUB_PAGO")
                           .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);


                totalPaguitos = CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code != "CAN").Where(w => w.SA_POS.RetailTypeSale.Code == "CREDITOTEL"
                || w.SA_POS.RetailTypeSale.Code == "PAGOTELCEL").SelectMany(w => w.SA_POS.SA_POSPaymentsMethod)
                           .Where(w => w.Cat_TPVId_FK == null && w.RetailPaymentMethod.Code != "CREDITO")
                           .Sum(s => s.SA_POS.RetailTypeSale.ItsAReturn ? (s.AmountMXN * -1) : s.AmountMXN);


                foreach (var BI in CorteCaja.BoxCutPOS.Where(w => w.SA_POS.RetailTypeSale.Code != "CAN").Where(w => w.SA_POS.SA_POSInvoice != null &&
                (w.SA_POS.RetailTypeSale.Code == "MENUDEO"
                || w.SA_POS.RetailTypeSale.Code == "APARTADO"
                || w.SA_POS.RetailTypeSale.Code == "VTACTOTAL"
                || w.SA_POS.RetailTypeSale.Code == "POSTPAGOTE"
                || w.SA_POS.RetailTypeSale.Code == "PREPAGOTEL"
                || w.SA_POS.RetailTypeSale.Code == "TIEMPOAIRE"
                || w.SA_POS.RetailTypeSale.Code == "VENTACHIPS"
                || w.SA_POS.RetailTypeSale.Code == "SORCONTADO"
                || w.SA_POS.RetailTypeSale.Code == "VTAPUBCRE")).Select(w => w.SA_POS.SA_POSInvoice.CFDI_Invoice).Distinct())
                {
                    if (BI.Customer.Code != "21189" && BI.Customer.Code != "52938" && BI.Customer.Code != "11")
                    {
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(AccountPGId),
                            Ammount = BI.Total * BI.ExchangeRate,
                            MovementType = 2,
                            Concept = Policy.Concept,
                            DETREFERENCIA = string.Format("{0}-{1}", BI.Company.CompanyStartFolio.PrefixInvoice, BI.Folio),
                            DETUUID = BI.UUID
                        });

                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(BI.IVA == 8 ? AccountIVA8NCId : AccountIVA16NCId),
                            Ammount = _Helpers.Truncate(BI.SubTotal * (BI.IVA / 100) * BI.ExchangeRate, 2),
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETREFERENCIA = string.Format("{0}-{1}", BI.Company.CompanyStartFolio.PrefixInvoice, BI.Folio),
                            DETUUID = BI.UUID
                        });

                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(BI.IVA == 8 ? AccountIVA8CId : AccountIVA16CId),
                            Ammount = _Helpers.Truncate(BI.SubTotal * (BI.IVA / 100) * BI.ExchangeRate, 2),
                            MovementType = 2,
                            Concept = Policy.Concept,
                            DETREFERENCIA = string.Format("{0}-{1}", BI.Company.CompanyStartFolio.PrefixInvoice, BI.Folio),
                            DETUUID = BI.UUID
                        });
                        totalFac += BI.Total;
                    }
                }

                foreach (var BI in CorteCaja.BoxCutPOS.Where(w => w.SA_POS.SA_POSInvoice != null && (w.SA_POS.SA_POSInvoice.CFDI_Invoice.Cat_TypeInvoiceId_FK == 2 || w.SA_POS.SA_POSInvoice.CFDI_Invoice.Cat_TypeInvoiceId_FK == 3))
                        .Select(w => w.SA_POS.SA_POSInvoice.CFDI_Invoice).Distinct())
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _Helpers.GetAccountString(AccountPGId),
                        Ammount = BI.Total * BI.ExchangeRate,
                        MovementType = 1,
                        Concept = Policy.Concept,
                        DETREFERENCIA = string.Format("{0}-{1}", BI.Company.CompanyStartFolio.PrefixCreditNote, BI.Folio),
                        DETUUID = BI.UUID
                    });

                    totalFac -= BI.Total;
                }

                foreach (var BI in CorteCaja.BoxCutTransaction)
                {
                    if (BI.BankTransaction.RetailPaymentMethod.Code == "EFVO" || BI.BankTransaction.RetailPaymentMethod.Code == "DOLARES")
                    {
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(BI.BankTransaction.Bank.Cat_AccountId_FK),
                            Ammount = BI.BankTransaction.Deposit,
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETREFERENCIA = BI.BankTransaction.Date_Bank.Value.ToShortDateString()
                        });
                        totalClient += BI.BankTransaction.Deposit;
                        totalefv += BI.BankTransaction.Deposit;
                    }
                    else
                    {
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(BI.BankTransaction.Bank.Cat_AccountId_FK),
                            Ammount = BI.BankTransaction.Deposit,
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETREFERENCIA = BI.BankTransaction.BankReferent
                        });
                        totalClient += BI.BankTransaction.Deposit;
                    }
                }

                if (totalPaguitos != 0)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _Helpers.GetAccountString(AccountPaguitosCId),
                        Ammount = totalPaguitos,
                        MovementType = 2,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "PAGUITOS"
                    });
                }

                if (totalDescu != 0)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _Helpers.GetAccountString(AccountDesId),
                        Ammount = totalDescu,
                        MovementType = 1,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "PAYJOY"
                    });
                }

                if (totalApartado != 0)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _Helpers.GetAccountString(AccountAPARTADOSId),
                        Ammount = totalApartado,
                        MovementType = 2,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "APARTADOS"
                    });
                }

                if (totalefv != totalefvCorte)
                {
                    totalDiferencia = totalefv - totalefvCorte;

                    decimal Diferrencia = System.Math.Abs(totalDiferencia);

                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = totalDiferencia < (decimal)-100 ? _Helpers.GetAccountString(AccountCOBROS_EMPLEADOSId) : _Helpers.GetAccountString(CorteCaja.Warehouse.Cat_AccountId_FK),
                        Ammount = totalDiferencia > 0 ? totalDiferencia : totalDiferencia * -1,
                        MovementType = totalDiferencia > 0 ? 2 : 1,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "DIFERENCIA"
                    });
                }

                if (totalCreditoTotal != 0)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _Helpers.GetAccountString(AccountCREDITOTOTALId),
                        Ammount = totalCreditoTotal,
                        MovementType = 2,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "CREDITO TOTAL"
                    });
                    if (totalCreditoTotalEQP != 0)
                    {
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(AccountCREDITOTOTALFINACIADOId),
                            Ammount = totalCreditoTotalEQP,
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETREFERENCIA = "FINANCIADO"
                        });
                    }
                }

                if ((totalClient - totalFac + totalDescu - totalPaguitos - totalDiferencia - totalApartado - totalCreditoTotal + totalCreditoTotalEQP) > 0)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _Helpers.GetAccountString(AccountPajoyCTercerosCId),
                        Ammount = totalClient - totalFac + totalDescu - totalPaguitos - totalDiferencia - totalApartado - totalCreditoTotal + totalCreditoTotalEQP,
                        MovementType = 2,
                        Concept = Policy.Concept,
                        DETREFERENCIA = "PAYJOY"
                    });
                }

                Policy.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                _Helpers._UUIDS = "";
                foreach (var uuid in Policy.PolicyItems.Where(w => w.DETUUID != "" && w.DETUUID != null).Select(s => s.DETUUID).Distinct())
                {
                    _Helpers._UUIDS += uuid + ",";
                }

                if (Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount) == Policy.PolicyItems.Where(s => s.MovementType == 2).Sum(sm => sm.Ammount))
                {
                    result = _Helpers.CreatePolicyWhitTemplate(CorteCaja.Warehouse.Cat_CompanyId_FK, Policy, Id);

                    var Pol =_SyncPOLRepository.GetSingle(s => s.Id == result);
                    Pol.Status = 4;
                    Pol.Sys_SyncPOLStatusId_FK = 4;
                    _unitOfWork.Commit();
                }
                else
                {
                    result = 0; _Helpers.SaveLog(Sys_PolicyProcessTypeId_FK, "El cargo y abono son diferentes", Id);
                }
                 
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }

        /// <summary>
        /// Poliza de cierre de TIR
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy180(int Id)
        {

            int Sys_PolicyProcessTypeId_FK = 180;
            int result = 0;

            try
            {
                var Cierre = _PlanningCloseRepository.GetSingle(a => a.Id == Id);
                if (Cierre == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                var TotalMaterial = Cierre.TotalMaterial;
                var TotalGif = Cierre.TotalMachine;
                var TotalManoObra = Cierre.TotalMan;
                var TotalPT = Cierre.Total;

                var TIR = string.Format("{0}{1}"
                    , Cierre.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                    , Cierre.PlanningHead.Folio
                    );
                var TIRId = Cierre.Pln_PlanningHeadId_FK;

                decimal Ammount = TotalPT;
                string Concept = "Cierre TIR: " + TIR + " | " + Cierre.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Name;

                int whAccountId = Cierre.PlanningHead.PlanningFinishedProduct.FirstOrDefault().Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_AccountId_FK;
                int Company = Cierre.PlanningHead.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                List<decimal> Values = new List<decimal>();
                Values.Add(TotalPT);
                Values.Add(TotalMaterial);
                Values.Add(TotalManoObra);
                Values.Add(TotalGif);

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PolicyTemplateCode += "-" + whAccountId.ToString();

                Policy Policy = new Policy
                {
                    Concept = Concept,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = Cierre.Created_Date
                };
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = TotalPT;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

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

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.CFDI_Invoice, a => a.CFDI_Invoice.Customer,
                    a => a.TransactionInvoice.Select(s => s.Invoice.Customer));
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                string folios = "";
                var lFolios = NewBT.TransactionInvoice.Select(a => a.Invoice.Folio).ToArray();
                foreach (var f in lFolios)
                {
                    folios += string.Format("{0}{1}", NewBT.Bank.Company.CompanyStartFolio.PrefixInvoice, f) + ", ";
                }

                Customer Cus = NewBT.TransactionInvoice.FirstOrDefault().Invoice.Customer;
                Model.Bank BK = _BankRepository.GetSingle(s => s.Id == NewBT.Cat_BankId_FK);
                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                string Concept = "CxC: " + NewBT.Folio.ToString() + " | " + Cus.Name + " | " + folios; // aquí va el número de folio
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;
                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PolicyTemplateCode = PolicyTemplateCode + "-1";
                #endregion

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Ingresos);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = NewBT.Date_Bank;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Created_User = BK.Account.Id;
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                //_Helpers._UUID = UUID;
                _PolicyDate = NewBT.Date_Bank.Value;
                int count = 0;
                string CustummerAccount = _Helpers.GetAccountString(Cus.Cat_AccountId_FK.Value);


                #region Cuentas IVA
                int AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 2).Cat_AccountId_FK;


                int AccountIVA8CId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 3).Cat_AccountId_FK;


                int AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 5).Cat_AccountId_FK;


                int AccountIVA16CId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 6).Cat_AccountId_FK;
                #endregion

                _Helpers._UUIDS = "";

                foreach (var I in NewBT.TransactionInvoice)
                {
                    _Helpers._UUIDS += I.Invoice.UUID+",";
                    if (Cus.Account != null)
                    {
                        if (count == 0)
                        {
                            Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = CustummerAccount;

                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETREFERENCIA = NewBT.Date_Bank.Value.ToShortDateString();
                            Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                            Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETUUID = I.Invoice.UUID;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = I.Invoice.UUID;

                        }
                        else
                        {
                            PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == CustummerAccount).FirstOrDefault();

                            PolicyItem NewItem = new PolicyItem();
                            NewItem.Ammount1 = Ejm.Ammount1;
                            NewItem.Ammount2 = Ejm.Ammount2;
                            NewItem.MovementType = Ejm.MovementType;
                            NewItem.Account = Ejm.Account;
                            NewItem.Concept = Ejm.Concept;
                            NewItem.Ammount = I.Amount;
                            NewItem.DETUUID = I.Invoice.UUID;
                            NewItem.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                    }

                    if (I.Invoice.IVA == 8)
                    {
                        var iva = _Helpers.Truncate((I.Amount / (1 + (I.Invoice.IVA / 100))) * (I.Invoice.IVA / 100) * I.Invoice.ExchangeRate,2);
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(AccountIVA8NCId),
                            Ammount = iva,
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETUUID = I.Invoice.UUID,
                            DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio
                        });
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(AccountIVA8CId),
                            Ammount = iva,
                            MovementType = 2,
                            Concept = Policy.Concept,
                            DETUUID = I.Invoice.UUID,
                            DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio
                        });
                    }

                    if (I.Invoice.IVA == 16)
                    {
                        var iva = _Helpers.Truncate((I.Amount / (1 + (I.Invoice.IVA / 100))) * (I.Invoice.IVA / 100) * I.Invoice.ExchangeRate,2);
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(AccountIVA16NCId),
                            Ammount = iva,
                            MovementType = 1,
                            Concept = Policy.Concept,
                            DETUUID = I.Invoice.UUID,
                            DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio
                        });
                        Policy.PolicyItems.Add(new PolicyItem
                        {
                            Account = _Helpers.GetAccountString(AccountIVA16CId),
                            Ammount = iva,
                            MovementType = 2,
                            Concept = Policy.Concept,
                            DETUUID = I.Invoice.UUID,
                            DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio
                        });
                    }

                    count++;
                }


                if (NewBT.CFDI_Invoice != null)
                {
                    foreach (var item in Policy.PolicyItems)
                    {
                        item.DETUUID = NewBT.CFDI_Invoice.UUID;
                    }
                }

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);


            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de nota de credito de descuento
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy200(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 200;
            int CreditNoteId = Id;
            try
            {
                var creditNoteReturn = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId, a => a.InvoiceRelationNC.Select(s => s.Invoice_OR));
                if (creditNoteReturn == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                decimal Ammount = creditNoteReturn.SubTotal * creditNoteReturn.ExchangeRate; 

                string InvoiceFolio = "";
                bool Paid = false;
                foreach (var item in creditNoteReturn.InvoiceRelationNC)
                {
                    if (item.Invoice_OR != null)
                    {
                        InvoiceFolio += item.Invoice_OR.Folio + " " ;
                        if(item.Invoice_OR.InvoiceStatusId_FK == 5 || item.Invoice_OR.InvoiceStatusId_FK == 6)
                        Paid =   true;
                    }
                }

                string Concept = "NOC" + creditNoteReturn.Folio + " a Factura " + InvoiceFolio;

                var customer = _CustomerRepository.FindBy(a => a.Id == creditNoteReturn.Cat_CustomerId_FK).FirstOrDefault();
                if (customer != null)
                    Concept += " Cliente " + customer.Name;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, creditNoteReturn.Cat_CompanyId_FK))
                    return 0;

                #region Validamos si lleva iva o si es imex
                bool HasImmex = false;
                bool IsForeignCustomer = creditNoteReturn.Customer.Foreign;
                if (creditNoteReturn.Customer.CustomerShipTo != null)
                    HasImmex = creditNoteReturn.Customer.CustomerShipTo.FirstOrDefault().TypeOperationId == 1;
                bool IVA = IsForeignCustomer == false && HasImmex == false;
                #endregion

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                if (HasImmex && IsForeignCustomer == false)
                    PolicyTemplateCode = PolicyTemplateCode + "-3";
                else if (IsForeignCustomer)
                    PolicyTemplateCode = PolicyTemplateCode + "-2";
                else
                    PolicyTemplateCode = PolicyTemplateCode + "-1";

                #endregion

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = creditNoteReturn.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                if (customer.Account != null)
                {
                    string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Ammount = creditNoteReturn.Total * creditNoteReturn.ExchangeRate;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETUUID = creditNoteReturn.UUID;
                }
                 

                int AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == creditNoteReturn.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 2).Cat_AccountId_FK;


                int AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == creditNoteReturn.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 5).Cat_AccountId_FK;
                if (Paid)
                { 

                    AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == creditNoteReturn.Cat_CompanyId_FK).FirstOrDefault()
                               .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 3).Cat_AccountId_FK;


                    AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == creditNoteReturn.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 6).Cat_AccountId_FK;
                }


                Policy.PolicyItems.Add(new PolicyItem
                {
                    Account = _Helpers.GetAccountString(creditNoteReturn.IVA == 8 ? AccountIVA8NCId : AccountIVA16NCId),
                    Ammount = _Helpers.Truncate(creditNoteReturn.SubTotal * (creditNoteReturn.IVA / 100) * creditNoteReturn.ExchangeRate,2),
                    MovementType = 1,
                    Concept = Policy.Concept,
                    DETUUID = creditNoteReturn.UUID
                });

                foreach (var c in Policy.PolicyItems)
                {
                    c.DETUUID = creditNoteReturn.UUID;
                }

                result = _Helpers.CreatePolicyWhitTemplate(creditNoteReturn.Cat_CompanyId_FK, Policy, Id);

                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de NC de anticipo
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy201(int Id)
        {

            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 201;
            int CreditNoteId = Id;
            try
            {
                var creditNoteReturn = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId, a => a.InvoiceRelationNC);
                int AdvanceID = creditNoteReturn.InvoiceRelationNC.FirstOrDefault().InvoiceId_OR.Value;
                var Advance = _InvoiceRepository.GetSingle(a => a.Id == AdvanceID);

                if (creditNoteReturn == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                decimal Ammount = creditNoteReturn.SubTotal * Advance.ExchangeRate;

                string InvoiceFolio = "";
                foreach (var item in creditNoteReturn.CFDI_InvoiceItem)
                    InvoiceFolio += item.Invoice.Folio + " ";

                string Concept = "NOC" + creditNoteReturn.Folio + " | Facturas: " + InvoiceFolio;

                var customer = _CustomerRepository.FindBy(a => a.Id == creditNoteReturn.Cat_CustomerId_FK).FirstOrDefault();
                if (customer != null)
                    Concept += " | " + customer.Name;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, creditNoteReturn.Cat_CompanyId_FK))
                    return 0;

                #region Validamos si lleva iva o si es imex 
                bool IsForeignCustomer = creditNoteReturn.Customer.Foreign;
                #endregion

                #region seleccionamos la plantilla
                string PolicyTemplateCode = "200";

                if (IsForeignCustomer)
                    PolicyTemplateCode = PolicyTemplateCode + "-2";
                else
                    PolicyTemplateCode = PolicyTemplateCode + "-1";
                #endregion

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = creditNoteReturn.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = Advance.ExchangeRate;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                if (customer.Account != null)
                {
                    string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = CustummerAccount;
                }

                result = _Helpers.CreatePolicyWhitTemplate(creditNoteReturn.Cat_CompanyId_FK, Policy, Id);

                if (result == 0)
                    return result;

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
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
            string AccountACExpense = "";
            try
            {
                PPInvoice NewInvoice = _PPInvoiceRepository.GetSingle(a => a.Id == Id, i => i.ValueTaxes, i => i.AccountExpense);
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);
                if (NewInvoice.Provider == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (NewInvoice.Provider.Foreign == true)
                    return 0;

                if (NewInvoice.Sol_Paid == true)
                    return 0;


                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Rate * 
                    (NewInvoice.Amount 
                    + _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention && !(w.TaxCodeSAT.ToString().Contains("ISH") || w.TaxCodeSAT.ToString().ToLower().Contains("Hospedaje"))).Sum(s => s.Total),2)
                    - _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT.ToString().Contains("ISH") || w.TaxCodeSAT.ToString().ToLower().Contains("Hospedaje"))).Sum(s => s.Total),2)
                    - _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total),2)) 
                    -  NewInvoice.IVA ;

                if (!NewInvoice.Complement && !NewInvoice.Provider.Indirect && !NewInvoice.Tax)
                {
                    Ammount = NewInvoice.Rate * (NewInvoice.Amount + _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention).Sum(s => s.Total),2) - _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total),2));
                }

                string Concept = "Factura Proveedor: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-2" : "-1";
                if (NewInvoice.Complement)
                    PolicyTemplateCode += "G";

                _Helpers._REFERENCE = NewInvoice.InvoiceFolio;
                _Helpers._UUID = NewInvoice.UUID;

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
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);

                if (NewInvoice.Provider.Account != null)
                {
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = AccountAC;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETUUID = NewInvoice.UUID;
                }
                if (NewInvoice.AccountExpense != null)
                {
                    AccountACExpense = string.Format("{0}{1}{2}{3}", NewInvoice.AccountExpense.Position1, NewInvoice.AccountExpense.Position2, NewInvoice.AccountExpense.Position3, NewInvoice.AccountExpense.Position4);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = AccountACExpense;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = NewInvoice.UUID;
                }

                if (NewInvoice.PPTaxs.Any(w => w.IVA))
                {

                    int AccountIVA16Id = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                       .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 8).Cat_AccountId_FK;
                    int AccountIVA8Id = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                       .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 9).Cat_AccountId_FK;

                    var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.DETUUID = NewInvoice.UUID;
                    PI.Account = NewInvoice.PPTaxs.Where(w => w.IVA).FirstOrDefault().Tasa.ToString().Contains("16") ? _Helpers.GetAccountString(AccountIVA16Id) : _Helpers.GetAccountString(AccountIVA8Id);
                    PI.Ammount = _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total),2) * NewInvoice.Rate;
                    Policy.PolicyItems.Add(PI);
                }
                  
                if (NewInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2")))
                {
                    int AccountRetId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                       .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 10).Cat_AccountId_FK;

                    var po = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.DETUUID = NewInvoice.UUID;
                    PI.Account = _Helpers.GetAccountString(AccountRetId);
                    PI.Ammount = _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2")).Sum(s => s.Total),2) * NewInvoice.Rate;
                    Policy.PolicyItems.Add(PI);
                } 

                if (NewInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                {
                    foreach (var Tasa in NewInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")).Select(s => s.Tasa).Distinct())
                    {
                        int AccountRetId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                           .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                        if (Tasa.ToString().Contains(".0125"))
                        {
                            AccountRetId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                             .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;
                        }
                        if (Tasa.ToString().Contains(".100"))
                        {
                            AccountRetId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                             .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 18).Cat_AccountId_FK;
                        }
                        var total = _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1") && w.Tasa == Tasa).Sum(s => s.Total),2);
                        var po = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();
                        PolicyItem PI = new PolicyItem();
                        PI.Concept = po.Concept;
                        PI.MovementType = po.MovementType;
                        PI.Id = po.Id;
                        PI.DETUUID = NewInvoice.UUID;
                        PI.Account = _Helpers.GetAccountString(AccountRetId);
                        PI.Ammount = total * NewInvoice.Rate;
                        Policy.PolicyItems.Add(PI);

                    }
                }
                 
                if (NewInvoice.PPTaxs.Any(w => w.Retention && (w.TaxCodeSAT.ToString().Contains("ISH") || w.TaxCodeSAT.ToString().ToLower().Contains("Hospedaje"))))
                {
                    int AccountRetId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                       .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 21).Cat_AccountId_FK;

                    var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.DETUUID = NewInvoice.UUID;
                    PI.Account = _Helpers.GetAccountString(AccountRetId);
                    PI.Ammount = _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT.ToString().Contains("ISH") || w.TaxCodeSAT.ToString().ToLower().Contains("Hospedaje"))).Sum(s => s.Total),2) * NewInvoice.Rate;
                    Policy.PolicyItems.Add(PI);
                }


                foreach (var item in Policy.PolicyItems)
                {
                    item.DETUUID = NewInvoice.UUID;
                }

                result = _Helpers.CreatePolicyWhitTemplate(NewInvoice.Cat_CompanyId_FK, Policy, Id);
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;

        }  

        /// <summary>
        /// Poliza de Caja chica
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy210(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 210;
            string AccountAC = "";
            string AccountACExpense = "";
            try
            {

                BankTransaction BankTran = _BankTransactionRepository.GetSingle(a => a.Id == Id, i => i.PPTransactionInvoice.Select(s => s.PPInvoice.PPTaxs));
                if (BankTran == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);


                string Concept = "Caja Chica Pasivo: " + BankTran.Folio;

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = BankTran.Date_Bank;
                Policy.ExchangeRate = BankTran.ExchangeRate.Value;

                foreach (var invoiceid in BankTran.PPTransactionInvoice)
                {
                    PPInvoice NewInvoice = _PPInvoiceRepository.GetSingle(a => a.Id == invoiceid.PP_InvoiceId_FK, i => i.ValueTaxes);
                    if (NewInvoice == null)
                        return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);
                    if (NewInvoice.Provider == null)
                        return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                    if (NewInvoice.Provider.Foreign == true)
                        return 0;


                    List<decimal> Values = new List<decimal>();

                    decimal Ammount = NewInvoice.Rate * (NewInvoice.Amount 
                        + _Helpers.Truncate( NewInvoice.PPTaxs.Where(w => w.Retention && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Sum(s => s.Total),2)
                        - _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Sum(s => s.Total), 2)
                        - _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total), 2)) - NewInvoice.IVA;

                    if (!NewInvoice.Complement && !NewInvoice.Provider.Indirect && !NewInvoice.Tax)
                    {
                        Ammount = NewInvoice.Rate * (NewInvoice.Amount + _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention).Sum(s => s.Total),2) - _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total),2));
                    }

                    if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                        return 0;

                    string PolicyTemplateCode = "220";
                    PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-2" : "-1";
                    if (NewInvoice.Complement)
                        PolicyTemplateCode += "G";

                    

                    PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    var PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);

                    if (NewInvoice.Provider.Account != null)
                    {
                        AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                        PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = AccountAC;
                        PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Ammount = NewInvoice.Amount;
                        PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETUUID = NewInvoice.UUID; 
                    }
                    if (NewInvoice.AccountExpense != null)
                    {
                        AccountACExpense = string.Format("{0}{1}{2}{3}", NewInvoice.AccountExpense.Position1, NewInvoice.AccountExpense.Position2, NewInvoice.AccountExpense.Position3, NewInvoice.AccountExpense.Position4);
                        PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = AccountACExpense;
                        PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = NewInvoice.UUID;
                    }

                    if (NewInvoice.PPTaxs.Any(w => w.IVA))
                    {

                        int AccountIVA16Id = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                           .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 8).Cat_AccountId_FK;
                        int AccountIVA8Id = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                           .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 9).Cat_AccountId_FK;

                        var po = PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();
                        PolicyItem PI = new PolicyItem();
                        PI.Concept = Concept;
                        PI.MovementType = po.MovementType;
                        PI.Id = po.Id;
                        PI.DETUUID =   NewInvoice.UUID;
                        PI.Account = NewInvoice.PPTaxs.Where(w => w.IVA).FirstOrDefault().Tasa.ToString().Contains("16") ? _Helpers.GetAccountString(AccountIVA16Id) : _Helpers.GetAccountString(AccountIVA8Id);
                        PI.Ammount = _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total),2) * NewInvoice.Rate;
                        PolicyItems.Add(PI);
                    }

                    if (NewInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2")))
                    {
                        int AccountRetId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                           .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 10).Cat_AccountId_FK;

                        var po = PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();
                        PolicyItem PI = new PolicyItem();
                        PI.Concept = Concept;
                        PI.MovementType = po.MovementType;
                        PI.Id = po.Id;
                        PI.DETUUID =  NewInvoice.UUID;
                        PI.Account = _Helpers.GetAccountString(AccountRetId);
                        PI.Ammount = _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2")).Sum(s => s.Total),2) * NewInvoice.Rate;
                        PolicyItems.Add(PI);
                    }


                    if (NewInvoice.PPTaxs.Any(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))))
                    {
                        int AccountRetId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                           .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 21).Cat_AccountId_FK;

                        var po = PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();
                        PolicyItem PI = new PolicyItem();
                        PI.Concept = Concept;
                        PI.MovementType = po.MovementType;
                        PI.Id = po.Id;
                        PI.DETUUID =  NewInvoice.UUID;
                        PI.Account = _Helpers.GetAccountString(AccountRetId);
                        PI.Ammount = _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Sum(s => s.Total),2) * NewInvoice.Rate;
                        PolicyItems.Add(PI);
                    }

                    if (NewInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                    {
                        foreach (var Tasa in NewInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")).Select(s => s.Tasa).Distinct())
                        {
                            int AccountRetId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                               .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                            if (Tasa.ToString().Contains(".0125"))
                            {
                                AccountRetId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                 .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;
                            }
                            if (Tasa.ToString().Contains(".100"))
                            {
                                AccountRetId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                 .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 18).Cat_AccountId_FK;
                            }
                            var total = _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1") && w.Tasa == Tasa).Sum(s => s.Total),2);
                            var po = PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();
                            PolicyItem PI = new PolicyItem();
                            PI.Concept = po.Concept;
                            PI.MovementType = po.MovementType;
                            PI.Id = po.Id;
                            PI.DETUUID =  NewInvoice.UUID;
                            PI.Account = _Helpers.GetAccountString(AccountRetId);
                            PI.Ammount = total * NewInvoice.Rate;
                            PolicyItems.Add(PI);

                        }
                    }


                    foreach (var pi in PolicyItems)
                    {
                        pi.DETREFERENCIA = NewInvoice.InvoiceFolio;
                        pi.DETUUID = NewInvoice.UUID;
                        Policy.PolicyItems.Add(pi);
                    }
                }

                var CXP = CreatePolicy230_Policy(Id);
                if (CXP != null)
                    foreach (var item in CXP.PolicyItems)
                    {
                        Policy.PolicyItems.Add(item);
                    }

                result = _Helpers.CreatePolicyWhitTemplate(BankTran.Bank.Cat_CompanyId_FK, Policy, Id);
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;

        }

        /// <summary>
        /// Poliza de CXP
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public Policy CreatePolicy230_Policy(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 230;
            int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;

            try
            {

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                if (NewBT == null)
                    return null;

                decimal Ammount = NewBT.PPTransactionInvoice.Sum(s=> s.PPInvoice.Amount * s.PPInvoice.Rate);
                string Concept = "CxP: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;
                string AccountAC = "";
                string AccountStringBank = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);
                if (NewInvoice.Provider.Account != null)
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                _Helpers._REFERENCE = "";

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = NewBT.Date_Bank.Value;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = NewInvoice.Rate;
                PolicyTemplate.Modified_User = NewBT.Bank.Cat_AccountId_FK;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                if (AccountStringBank != "")
                {
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = AccountStringBank;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETREFERENCIA = NewBT.Date_Bank.Value.ToShortDateString();
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETUUID = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice.UUID;
                }

                #region CuentasContables IVA y REtencion 

                int AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 9).Cat_AccountId_FK;


                int AccountIVA8CId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 12).Cat_AccountId_FK;


                int AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 8).Cat_AccountId_FK;


                int AccountIVA16CId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 11).Cat_AccountId_FK;

                int AccountRETNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 10).Cat_AccountId_FK;


                int AccountRETCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 13).Cat_AccountId_FK;



                int AccountRETHotelNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 21).Cat_AccountId_FK;


                int AccountRETHotelCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 25).Cat_AccountId_FK;


                int AccountRETHOSNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 21).Cat_AccountId_FK;


                int AccountRETHOSCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 25).Cat_AccountId_FK;
                #endregion

                #region Cuentas IVA y retencion 
                decimal RetencionOtr = 0, FacInv = 0;
                int count = 0;
                foreach (var Inv in NewBT.PPTransactionInvoice)
                {
                    if ((Inv.Amount * Inv.ExchangeRate) < Inv.PPInvoice.Amount * Inv.ExchangeRate)
                    {

                        FacInv = (1 + Inv.PPInvoice.PPTaxs.Where(w => w.IVA).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s)
                                 - Inv.PPInvoice.PPTaxs.Where(w => w.Retention && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s)
                                  + Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s));
                        RetencionOtr = (Inv.Amount - Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Sum(s => s.Total)) / FacInv;


                        if (count == 0)
                        {
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id);

                            if (Inv.PPInvoice.PPInvoiceFile.Any(a => !a.Name.Contains("xml")) && Inv.PPInvoice.Provider.Foreign == false && Inv.PPInvoice.Provider.AccountEUR != null)
                                Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.AccountEUR.Id);
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = (Inv.Amount * Inv.ExchangeRate);
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = Inv.PPInvoice.UUID;
                        }
                        else
                        {
                            var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                            PolicyItem PI = new PolicyItem();
                            PI.Concept = Concept;
                            PI.MovementType = po.MovementType;
                            PI.Id = po.Id;
                            PI.Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id);

                            if (Inv.PPInvoice.PPInvoiceFile.Any(a => !a.Name.Contains("xml")) && Inv.PPInvoice.Provider.Foreign == false && Inv.PPInvoice.Provider.AccountEUR != null)
                                PI.Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.AccountEUR.Id);
                            PI.Ammount = (Inv.Amount * Inv.ExchangeRate);
                            PI.DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            PI.DETUUID = Inv.PPInvoice.UUID;
                            Policy.PolicyItems.Add(PI);
                        }


                        decimal IVA8 = 0, IVA16 = 0, Retencion = 0;
                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).FirstOrDefault();
                            Retencion += ((RetencionOtr) * (decimal)tax.Tasa);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETNCId),
                                Ammount = Retencion,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETCId),
                                Ammount = Retencion,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).FirstOrDefault();
                            Retencion += ((RetencionOtr) * (decimal)(tax.Tasa > (decimal)0.99 ? tax.Tasa / 100 : tax.Tasa));

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSNCId),
                                Ammount = Retencion,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio,
                                DETUUID = Inv.PPInvoice.UUID
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSCId),
                                Ammount = Retencion,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio,
                                DETUUID = Inv.PPInvoice.UUID
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                        {
                            foreach (var Tasa in Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")).Select(s => s.Tasa).Distinct())
                            {
                                int AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                int AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;

                                if (Tasa.ToString().Contains(".0125"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;
                                }
                                if (Tasa.ToString().Contains(".100"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 18).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 22).Cat_AccountId_FK;
                                }

                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRNCId),
                                    Ammount = ((RetencionOtr) * (decimal)Tasa),
                                    MovementType = 1,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio  
                                });
                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRCId),
                                    Ammount = ((RetencionOtr) * (decimal)Tasa),
                                    MovementType = 2,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio 
                                });

                            }
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("8")))
                        {
                            IVA8 += ((RetencionOtr) * (decimal)0.08);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8NCId),
                                Ammount = IVA8,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8CId),
                                Ammount = IVA8,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("16")))
                        {
                            IVA16 += ((RetencionOtr) * (decimal)0.16);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16NCId),
                                Ammount = IVA16,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16CId),
                                Ammount = IVA16,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        count++;
                    }
                    else
                    {

                        decimal AmmountSubTotal = Inv.ExchangeRate * Inv.PPInvoice.Amount;
                        if (count == 0)
                        {
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id); ;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = AmmountSubTotal;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = Inv.PPInvoice.UUID;
                        }
                        else
                        {
                            var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                            PolicyItem PI = new PolicyItem();
                            PI.Concept = Concept;
                            PI.MovementType = po.MovementType;
                            PI.Id = po.Id;
                            PI.Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id);
                            PI.Ammount = AmmountSubTotal;
                            PI.DETREFERENCIA = Inv.PPInvoice.InvoiceFolio; 
                            PI.DETUUID = Inv.PPInvoice.UUID;  
                            Policy.PolicyItems.Add(PI);
                        }


                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && w.TaxCodeSAT != "ISH"))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2")).FirstOrDefault();
                            var TOTAL = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && w.TaxCodeSAT != "ISH").Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETNCId),
                                Ammount = TOTAL,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETCId),
                                Ammount = TOTAL,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT == "ISH"))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT == "ISH").FirstOrDefault();
                            var TOTAL = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT == "ISH").Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSNCId),
                                Ammount = TOTAL,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSCId),
                                Ammount = TOTAL,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                        {
                            foreach (var Tasa in Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                            {
                                int AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                int AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;

                                if (Tasa.Tasa.ToString().Contains(".0125"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;
                                }
                                if (Tasa.Tasa.ToString().Contains(".100"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 18).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 22).Cat_AccountId_FK;
                                }

                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRNCId),
                                    Ammount = Tasa.Total,
                                    MovementType = 1,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                                });
                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRCId),
                                    Ammount = Tasa.Total,
                                    MovementType = 2,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                                });

                            }
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("8")))
                        {
                            var Total = Inv.PPInvoice.PPTaxs.Where(w => w.IVA && w.Tasa.ToString().Contains("8")).Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8NCId),
                                Ammount = Total,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8CId),
                                Ammount = Total,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("16")))
                        {
                            var Total = Inv.PPInvoice.PPTaxs.Where(w => w.IVA && w.Tasa.ToString().Contains("16")).Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16NCId),
                                Ammount = Total,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16CId),
                                Ammount = Total,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        count++;
                    }
                }
                #endregion 

                _Helpers._UUIDS = "";
                foreach (var uuid in Policy.PolicyItems.Where(w => w.DETUUID != "" && w.DETUUID != null).Select(s => s.DETUUID).Distinct())
                {
                    _Helpers._UUIDS += uuid + ",";
                }


                return Policy;
            }
            catch (Exception ex) { }

            return null;
        }



        /// <summary>
        /// Poliza de Factura de proveedor Honorarios
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="PolicyProcessType">Puede ser importacion(221) o exportacion(222)</param>
        /// <returns></returns>
        public int CreatePolicy221(int Id, int PolicyProcessType)
        {
            int result = 0;
            string AccountAC = "";
            int Sys_PolicyProcessTypeId_FK = PolicyProcessType;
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


                if (NewInvoice.Provider.Account != null)
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);

                if (NewInvoice.Tax && Sys_PolicyProcessTypeId_FK != 223)
                {
                    Values.Add(NewInvoice.Tax_Amount * NewInvoice.Rate);
                    Values.Add(NewInvoice.IVA * NewInvoice.Rate);
                    Values.Add(Ammount);
                }
                else if (NewInvoice.Tax && Sys_PolicyProcessTypeId_FK == 223)
                {
                    Values.Add(NewInvoice.Tax_Amount * NewInvoice.Rate);
                    Values.Add(NewInvoice.IVA * NewInvoice.Rate);
                    Values.Add(Ammount);
                    PolicyTemplateCode += "-TAX";
                }
                else
                if (!NewInvoice.Provider.Foreign && Sys_PolicyProcessTypeId_FK != 223)
                {
                    //Ammount = (Ammount + Retention) / (decimal)1.16;
                    Ammount = NewInvoice.Rate * (NewInvoice.Amount + _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention).Sum(s => s.Total),2) - _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total),2)) - NewInvoice.IVA;

                }

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = NewInvoice.InvoiceDate;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = NewInvoice.Rate;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);

                if (Sys_PolicyProcessTypeId_FK == 221 && AccountAC != "")
                {
                    Policy.PolicyItems.Single(s => s.MovementType == 2).Account = AccountAC;
                }

                if (Sys_PolicyProcessTypeId_FK == 222 && NewInvoice.Provider.AccountAA != null)
                {
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.AccountAA.Position1, NewInvoice.Provider.AccountAA.Position2, NewInvoice.Provider.AccountAA.Position3, NewInvoice.Provider.AccountAA.Position4);
                    Policy.PolicyItems.Single(s => s.MovementType == 2).Account = AccountAC;

                    if (NewInvoice.Cat_ProviderId_FK == 1467)
                        Policy.PolicyItems.Single(s => s.Account == "52010204005").Account = "52010204003";
                }

                if (Sys_PolicyProcessTypeId_FK == 223 && NewInvoice.Provider.AccountPed != null)
                {
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.AccountPed.Position1, NewInvoice.Provider.AccountPed.Position2, NewInvoice.Provider.AccountPed.Position3, NewInvoice.Provider.AccountPed.Position4);
                    Policy.PolicyItems.Single(s => s.MovementType == 2).Account = AccountAC;

                    if (NewInvoice.Cat_ProviderId_FK == 1467 && Policy.PolicyItems.Any(s => s.Account == "52010204002"))
                        Policy.PolicyItems.Single(s => s.Account == "52010204002").Account = "52010204004";
                    if (NewInvoice.Cat_ProviderId_FK == 1616 && Policy.PolicyItems.Any(s => s.Account == "52010204002"))
                        Policy.PolicyItems.Single(s => s.Account == "52010204002").Account = "52010204006";
                }


                if (NewInvoice.PPTaxs.Any(w => w.IVA))
                {
                    var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.Account = "11080100000";
                    PI.Ammount = _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total),2) * NewInvoice.Rate;
                    Policy.PolicyItems.Add(PI);
                }

                result = _Helpers.CreatePolicyWhitTemplate(NewInvoice.Cat_CompanyId_FK, Policy, Id);

            }
            catch (Exception ex)
            {
                result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id);
            }

            return result;

        }

        /// <summary>
        /// Poliza de NC de proveedor
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy224(int Id)
        {

            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 224;
            try
            {
                var NewInvoice = _PPInvoiceRepository.GetSingle(a => a.Id == Id);
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Rate * NewInvoice.Amount;
                decimal Retention = NewInvoice.Rate * NewInvoice.Retention;
                string Concept = "NC Proveedor: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                PolicyTemplateCode += "-1";
                Ammount = NewInvoice.Rate * (NewInvoice.Amount + _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.Retention).Sum(s => s.Total),2) - _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total),2)) - NewInvoice.IVA;


                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = NewInvoice.InvoiceDate;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = NewInvoice.Rate;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);
                if (NewInvoice.Provider.Account != null)
                {
                    string AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = AccountAC;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = NewInvoice.Rate * NewInvoice.Amount;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Ammount = Ammount;
                }


                if (NewInvoice.PPTaxs.Any(w => w.IVA))
                {

                    int AccountIVA16Id = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                       .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 8).Cat_AccountId_FK;
                    int AccountIVA8Id = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                       .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 9).Cat_AccountId_FK;

                    var po = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.Account = NewInvoice.PPTaxs.Where(w => w.IVA).FirstOrDefault().Tasa.ToString().Contains("16") ? _Helpers.GetAccountString(AccountIVA16Id) : _Helpers.GetAccountString(AccountIVA8Id);
                    PI.Ammount = _Helpers.Truncate(NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total),2) * NewInvoice.Rate;
                    Policy.PolicyItems.Add(PI);
                }

                result = _Helpers.CreatePolicyWhitTemplate(NewInvoice.Cat_CompanyId_FK, Policy, Id);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;

        }


        /// <summary>
        /// Poliza de cancelacion de factura Proveedor
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy226(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 226;
            try
            {
                var Invoice = _PPInvoiceRepository.GetSingle(a => a.Id == Id);
                if (Invoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Invoice.Cat_CompanyId_FK))
                    return 0;

                List<int> Lasproccess = new List<int>();
                Lasproccess.Add(220);
                Lasproccess.Add(221);
                Lasproccess.Add(222);
                Lasproccess.Add(223);
                Lasproccess.Add(224);
                Lasproccess.Add(225);

                SyncPOL Pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id && Lasproccess.Contains(s.Sys_PolicyProcessTypeId_FK));
                result = _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación" + Pol.Concept, null);

                if (result == 0)
                    return result;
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
                decimal Retention = NewBT.Bank.Currency.ExchangeRate == 1 ? NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.Retention).Sum(sr => sr.Total)) : NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.Retention).Sum(sr => sr.Total)) * NewBT.ExchangeRate.Value;
                decimal IVASum = NewBT.Bank.Currency.ExchangeRate == 1 ? NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.IVA).Sum(sr => sr.Total) + s.PPInvoice.IVA) : NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.IVA).Sum(sr => sr.Total) + s.PPInvoice.IVA) * NewBT.ExchangeRate.Value;
                string Concept = "CxP: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;
                string AccountAC = "";
                string AccountStringBank = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);
                if (NewInvoice.Provider.Account != null)
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                _Helpers._REFERENCE = "";

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = NewBT.Date_Bank.Value;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = NewInvoice.Rate;
                PolicyTemplate.Modified_User = NewBT.Bank.Cat_AccountId_FK;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                if (AccountStringBank != "")
                {
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = AccountStringBank;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETREFERENCIA = NewBT.Date_Bank.Value.ToShortDateString();
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETUUID = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice.UUID;
                }

                #region CuentasContables IVA y REtencion 

                int AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 9).Cat_AccountId_FK;


                int AccountIVA8CId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 12).Cat_AccountId_FK;


                int AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 8).Cat_AccountId_FK;


                int AccountIVA16CId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 11).Cat_AccountId_FK;

                int AccountRETNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 10).Cat_AccountId_FK;


                int AccountRETCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 13).Cat_AccountId_FK;


                int AccountRETHOSNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 21).Cat_AccountId_FK;


                int AccountRETHOSCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 25).Cat_AccountId_FK;
                #endregion

                #region Cuentas IVA y retencion 
                decimal RetencionOtr = 0, FacInv = 0;
                int count = 0;
                foreach (var Inv in NewBT.PPTransactionInvoice)
                { 
                    if ((Inv.Amount * Inv.ExchangeRate) < Inv.PPInvoice.Amount * Inv.ExchangeRate)
                    {

                        FacInv = (1 + Inv.PPInvoice.PPTaxs.Where(w => w.IVA).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s)
                                 - Inv.PPInvoice.PPTaxs.Where(w => w.Retention && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s)
                                  + Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s));
                        RetencionOtr = (Inv.Amount - Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Sum(s => s.Total)) / FacInv;


                        if (count == 0)
                        {
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id); ;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = (Inv.Amount * Inv.ExchangeRate);
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = Inv.PPInvoice.UUID;
                        }
                        else
                        {
                            var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                            PolicyItem PI = new PolicyItem();
                            PI.Concept = Concept;
                            PI.MovementType = po.MovementType;
                            PI.Id = po.Id;
                            PI.Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id);
                            PI.Ammount = (Inv.Amount * Inv.ExchangeRate);
                            PI.DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            PI.DETUUID = Inv.PPInvoice.UUID;
                            Policy.PolicyItems.Add(PI);
                        }


                        decimal IVA8 = 0, IVA16 = 0, Retencion = 0;
                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).FirstOrDefault();
                            Retencion += ((RetencionOtr) * (decimal)tax.Tasa);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETNCId),
                                Ammount = Retencion,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETCId),
                                Ammount = Retencion,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).FirstOrDefault();
                            Retencion += ((RetencionOtr) * (decimal)(tax.Tasa > (decimal)0.99 ? tax.Tasa / 100 : tax.Tasa));

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSNCId),
                                Ammount = Retencion,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSCId),
                                Ammount = Retencion,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                        {
                            foreach (var Tasa in Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")).Select(s => s.Tasa).Distinct())
                            {
                                int AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                int AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;

                                if (Tasa.ToString().Contains(".0125"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;
                                }
                                if (Tasa.ToString().Contains(".100"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 18).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 22).Cat_AccountId_FK;
                                }

                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRNCId),
                                    Ammount = ((RetencionOtr) * (decimal)Tasa),
                                    MovementType = 1,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                                });
                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRCId),
                                    Ammount = ((RetencionOtr) * (decimal)Tasa),
                                    MovementType = 2,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                                });

                            }
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("8")))
                        {
                            IVA8 += ((RetencionOtr) * (decimal)0.08);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8NCId),
                                Ammount = IVA8,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8CId),
                                Ammount = IVA8,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("16")))
                        {
                            IVA16 += ((RetencionOtr) * (decimal)0.16);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16NCId),
                                Ammount = IVA16,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16CId),
                                Ammount = IVA16,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        count++;
                    }
                    else
                    {

                        decimal AmmountSubTotal = Inv.ExchangeRate * Inv.PPInvoice.Amount;
                        if (count == 0)
                        {
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id);

                            if (Inv.PPInvoice.PPInvoiceFile.Any(a => !a.Name.Contains("xml")) && Inv.PPInvoice.Provider.Foreign == false && Inv.PPInvoice.Provider.AccountEUR != null)
                                Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.AccountEUR.Id);

                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = AmmountSubTotal;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = Inv.PPInvoice.UUID;
                        }
                        else
                        {
                            var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                            PolicyItem PI = new PolicyItem();
                            PI.Concept = Concept;
                            PI.MovementType = po.MovementType;
                            PI.Id = po.Id;

                            PI.Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id);

                            if (Inv.PPInvoice.PPInvoiceFile.Any(a => !a.Name.Contains("xml")) && Inv.PPInvoice.Provider.Foreign == false && Inv.PPInvoice.Provider.AccountEUR != null)
                                PI.Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.AccountEUR.Id);

                            PI.Ammount = AmmountSubTotal;
                            PI.DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            PI.DETUUID = Inv.PPInvoice.UUID;
                            Policy.PolicyItems.Add(PI);
                        }


                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && w.TaxCodeSAT != "ISH"))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2")).FirstOrDefault();
                            var TOTAL = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && w.TaxCodeSAT != "ISH").Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETNCId),
                                Ammount = TOTAL,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETCId),
                                Ammount = TOTAL,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT == "ISH"))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT == "ISH").FirstOrDefault(); 
                            var TOTAL = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT == "ISH").Sum(s => s.Total); 

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSNCId),
                                Ammount = TOTAL,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSCId),
                                Ammount = TOTAL,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                        {
                            foreach (var Tasa in Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                            {
                                int AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                int AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;

                                if (Tasa.Tasa.ToString().Contains(".0125"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;
                                }
                                if (Tasa.Tasa.ToString().Contains(".100"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 18).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 22).Cat_AccountId_FK;
                                }

                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRNCId),
                                    Ammount = Tasa.Total,
                                    MovementType = 1,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                                });
                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRCId),
                                    Ammount = Tasa.Total,
                                    MovementType = 2,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                                });

                            }
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("8")))
                        {
                            var Total = Inv.PPInvoice.PPTaxs.Where(w => w.IVA && w.Tasa.ToString().Contains("8")).Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8NCId),
                                Ammount = Total,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8CId),
                                Ammount = Total,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("16")))
                        {
                            var Total = Inv.PPInvoice.PPTaxs.Where(w => w.IVA && w.Tasa.ToString().Contains("16")).Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16NCId),
                                Ammount = Total,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16CId),
                                Ammount = Total,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        count++;
                    } 
                }
                #endregion

                _Helpers._UUIDS = "";
                foreach (var uuid in Policy.PolicyItems.Where(w => w.DETUUID != "" && w.DETUUID != null).Select(s => s.DETUUID).Distinct())
                {
                    _Helpers._UUIDS += uuid + ",";
                }

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);
                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }


        /// <summary>
        /// Poliza de Apliacion de anticipo
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy234(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 234;
            int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;

            try
            {

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal Retention = NewBT.Bank.Currency.ExchangeRate == 1 ? NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.Retention).Sum(sr => sr.Total)) : NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.Retention).Sum(sr => sr.Total)) * NewBT.ExchangeRate.Value;
                decimal IVASum = NewBT.Bank.Currency.ExchangeRate == 1 ? NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.IVA).Sum(sr => sr.Total) + s.PPInvoice.IVA) : NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.IVA).Sum(sr => sr.Total) + s.PPInvoice.IVA) * NewBT.ExchangeRate.Value;
                string Concept = "Aplicacion Anticipo: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                string PolicyTemplateCode = "230";//Sys_PolicyProcessTypeId_FK.ToString();
                PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;
                string AccountAC = "";
                string AccountStringBank = NewInvoice.Provider.Cat_AccountANTId_FK ==null? "120010000" : _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountANTId_FK.Value);
                if (NewInvoice.Provider.Account != null)
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                _Helpers._REFERENCE = "";

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = NewInvoice.InvoiceDate.Value;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = NewInvoice.Rate;
                PolicyTemplate.Modified_User = NewBT.Bank.Cat_AccountId_FK;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                if (AccountStringBank != "")
                {
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = AccountStringBank;
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETREFERENCIA = NewBT.Date_Bank.Value.ToShortDateString();
                }

                #region CuentasContables IVA y REtencion 

                int AccountIVA8NCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 9).Cat_AccountId_FK;


                int AccountIVA8CId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 12).Cat_AccountId_FK;


                int AccountIVA16NCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 8).Cat_AccountId_FK;


                int AccountIVA16CId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 11).Cat_AccountId_FK;

                int AccountRETNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 10).Cat_AccountId_FK;


                int AccountRETCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 13).Cat_AccountId_FK;


                int AccountRETHOSNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                  .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 21).Cat_AccountId_FK;


                int AccountRETHOSCId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 25).Cat_AccountId_FK;
                #endregion

                #region Cuentas IVA y retencion 
                decimal RetencionOtr = 0, FacInv = 0;
                int count = 0;
                foreach (var Inv in NewBT.PPTransactionInvoice)
                {
                    if ((Inv.Amount * Inv.ExchangeRate) < Inv.PPInvoice.Amount * Inv.ExchangeRate)
                    {

                        FacInv = (1 + Inv.PPInvoice.PPTaxs.Where(w => w.IVA).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s)
                                 - Inv.PPInvoice.PPTaxs.Where(w => w.Retention && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s)
                                  + Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Select(s => (s.Tasa > (decimal)0.99 ? s.Tasa / 100 : s.Tasa)).Distinct().Sum(s => s));
                        RetencionOtr = (Inv.Amount - Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Sum(s => s.Total)) / FacInv;


                        if (count == 0)
                        {
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id); ;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = (Inv.Amount * Inv.ExchangeRate);
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = Inv.PPInvoice.UUID;
                            Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETUUID = Inv.PPInvoice.UUID;
                        }
                        else
                        {
                            var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                            PolicyItem PI = new PolicyItem();
                            PI.Concept = Concept;
                            PI.MovementType = po.MovementType;
                            PI.Id = po.Id;
                            PI.Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id);
                            PI.Ammount = (Inv.Amount * Inv.ExchangeRate);
                            PI.DETUUID = Inv.PPInvoice.UUID;
                            PI.DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(PI);
                        }


                        decimal IVA8 = 0, IVA16 = 0, Retencion = 0;
                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2")).FirstOrDefault();
                            Retencion += ((RetencionOtr) * (decimal)tax.Tasa);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETNCId),
                                Ammount = Retencion,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETCId),
                                Ammount = Retencion,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).FirstOrDefault();
                            Retencion += ((RetencionOtr) * (decimal)(tax.Tasa > (decimal)0.99 ? tax.Tasa / 100 : tax.Tasa));

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSNCId),
                                Ammount = Retencion,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSCId),
                                Ammount = Retencion,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                        {
                            foreach (var Tasa in Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")).Select(s => s.Tasa).Distinct())
                            {
                                int AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                int AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;

                                if (Tasa.ToString().Contains(".0125"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;
                                }
                                if (Tasa.ToString().Contains(".100"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 18).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 22).Cat_AccountId_FK;
                                }

                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRNCId),
                                    Ammount = ((RetencionOtr) * (decimal)Tasa),
                                    MovementType = 1,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                                });
                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRCId),
                                    Ammount = ((RetencionOtr) * (decimal)Tasa),
                                    MovementType = 2,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                                });

                            }
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("8")))
                        {
                            IVA8 += ((RetencionOtr) * (decimal)0.08);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8NCId),
                                Ammount = IVA8,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8CId),
                                Ammount = IVA8,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("16")))
                        {
                            IVA16 += ((RetencionOtr) * (decimal)0.16);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16NCId),
                                Ammount = IVA16,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16CId),
                                Ammount = IVA16,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        count++;
                    }
                    else
                    {
                        decimal AmmountSubTotal = Inv.ExchangeRate * Inv.PPInvoice.Amount;
                       
                        if (count == 0)
                        {
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id); ;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = AmmountSubTotal;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETUUID = Inv.PPInvoice.UUID;
                            Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().DETUUID = Inv.PPInvoice.UUID;
                        }
                        else
                        {
                            var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                            PolicyItem PI = new PolicyItem();
                            PI.Concept = Concept;
                            PI.MovementType = po.MovementType;
                            PI.Id = po.Id;
                            PI.Account = _Helpers.GetAccountString(Inv.PPInvoice.Provider.Account.Id);
                            PI.Ammount = AmmountSubTotal;
                            PI.DETUUID = Inv.PPInvoice.UUID;
                            PI.DETREFERENCIA = Inv.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(PI);
                        }


                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2")).FirstOrDefault();
                            var TOTAL = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("2") && !(w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETNCId),
                                Ammount = TOTAL,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETCId),
                                Ammount = TOTAL,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))))
                        {
                            var tax = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).FirstOrDefault();
                            var TOTAL = Inv.PPInvoice.PPTaxs.Where(w => w.Retention && (w.TaxCodeSAT == "ISH" || w.TaxCodeSAT.ToLower().Contains("hospedaje"))).Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSNCId),
                                Ammount = TOTAL,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountRETHOSCId),
                                Ammount = TOTAL,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                        {
                            foreach (var Tasa in Inv.PPInvoice.PPTaxs.Where(w => w.Retention && w.TaxCodeSAT.ToString().Contains("1")))
                            {
                                int AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                int AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                   .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;

                                if (Tasa.Tasa.ToString().Contains(".0125"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 20).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 24).Cat_AccountId_FK;
                                }
                                if (Tasa.Tasa.ToString().Contains(".100"))
                                {
                                    AccountRetISRNCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 18).Cat_AccountId_FK;

                                    AccountRetISRCId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                     .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 22).Cat_AccountId_FK;
                                }

                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRNCId),
                                    Ammount = Tasa.Total,
                                    MovementType = 1,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                                });
                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(AccountRetISRCId),
                                    Ammount = Tasa.Total,
                                    MovementType = 2,
                                    Concept = Policy.Concept,
                                    DETUUID = Inv.PPInvoice.UUID,
                                    DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                                });

                            }
                        }

                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("8")))
                        {
                            var Total = Inv.PPInvoice.PPTaxs.Where(w => w.IVA && w.Tasa.ToString().Contains("8")).Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8NCId),
                                Ammount = Total,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA8CId),
                                Ammount = Total,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        if (Inv.PPInvoice.PPTaxs.Any(w => w.IVA && w.Tasa.ToString().Contains("16")))
                        {
                            var Total = Inv.PPInvoice.PPTaxs.Where(w => w.IVA && w.Tasa.ToString().Contains("16")).Sum(s => s.Total);

                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16NCId),
                                Ammount = Total,
                                MovementType = 2,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                            Policy.PolicyItems.Add(new PolicyItem
                            {
                                Account = _Helpers.GetAccountString(AccountIVA16CId),
                                Ammount = Total,
                                MovementType = 1,
                                Concept = Policy.Concept,
                                DETUUID = Inv.PPInvoice.UUID,
                                DETREFERENCIA = Inv.PPInvoice.InvoiceFolio
                            });
                        }
                        count++;
                    }
                }
                #endregion

                _Helpers._UUIDS = "";
                foreach (var uuid in Policy.PolicyItems.Where(w => w.DETUUID != "" && w.DETUUID != null).Select(s => s.DETUUID).Distinct())
                {
                    _Helpers._UUIDS += uuid + ",";
                }

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);
                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de Anticipo proveedores  
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy233(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 233;
            int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;

            try
            {

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal Retention = NewBT.Bank.Currency.ExchangeRate == 1 ? NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.Retention) : NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.Retention) * NewBT.ExchangeRate.Value;
                string Concept = "ANT PROV | " + NewBT.Folio.ToString() + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;
                string AccountStringBank = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);
                string AccountAC = "";
                if (NewInvoice.Provider.Indirect)
                {
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                }
                PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-2" : "-1";

                if (!NewInvoice.Provider.Foreign)
                {
                    Ammount = (Ammount + Retention) / (decimal)1.16;
                }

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
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                if (NewInvoice.Provider.Indirect && AccountAC != "")
                {
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = AccountAC;
                }

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de Traspasos de bancos
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy240(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 240;
            int result = 0;
            int BTId = Id;
            try
            {
                decimal ExchangeRate = 0;

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == BTId);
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

                var DestinoFolio = _BankTransactionRepository.GetSingle(s => s.Cat_BankId_FK == NewBT.Cat_BankDesId_FK
               && s.Bank.Cat_CompanyId_FK == NewBT.Bank.Cat_CompanyId_FK
               && s.Deposit == NewBT.Withdraw
               && s.Concept == NewBT.Concept
               && s.Cat_TypeTransactionId_FK == 4
               && DbFunctions.DiffDays(s.Date_Bank, NewBT.Date_Bank) == 0); 

                string Concept = "Bancos: ";
                Concept += NewBT.TypeTransaction.Deposit ? AccountingPolicyType.Ingresos : AccountingPolicyType.Egresos;
                Concept += " | Folio Retiro " + NewBT.Folio.ToString();
                Concept += " | Folio Deposito " + DestinoFolio.Folio.ToString(); 

                int Company = NewBT.Bank.Cat_CompanyId_FK;

                decimal Ammount = (NewBT.Deposit + NewBT.Withdraw) * ExchangeRate;
                if (NewBT.Bank.Currency.ExchangeRate == 1)
                {
                    Ammount = (NewBT.Deposit + NewBT.Withdraw);
                }

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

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
                Policy.ExchangeRate = ExchangeRate;
                PolicyTemplate.Created_User = NewBT.BankDes != null ? NewBT.BankDes.Cat_AccountId_FK : NewBT.BankTransactionDestinations.FirstOrDefault().Bank.Cat_AccountId_FK;
                PolicyTemplate.Modified_User = NewBT.Bank.Cat_AccountId_FK;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;
        }

        /// <summary>
        /// Otros Movimientos en Bancos
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy250(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 250;
            int result = 0;
            try
            {

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id);
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                var ManualPolicy = _ManualPolicyRepository.GetSingle(a => a.OriginalReferenceId == Id);
                if (ManualPolicy == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                int Company = ManualPolicy.Cat_CompanyId_FK;

                Policy Policy = _Helpers.createPolicyFromManual(ManualPolicy);
                Policy.ExchangeRate = NewBT.ExchangeRate.Value;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

            }

            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;
        }

        /// <summary>
        /// Poliza de cheques bancos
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

                string Concept = "Bancos: Cheques";
                Concept += " | " + NewBT.Concept + " | Folio " + NewBT.Folio.ToString();

                int Company = NewBT.Bank.Cat_CompanyId_FK;

                decimal Ammount = (NewBT.Deposit + NewBT.Withdraw) * ExchangeRate;
                if (NewBT.Bank.Currency.ExchangeRate == 1)
                {
                    Ammount = (NewBT.Deposit + NewBT.Withdraw);
                    Ammount = (Ammount) / (decimal)1.16;
                }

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
        /// Poliza de cambio de divisa
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy270(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 270;
            int result = 0;
            int BTId = Id;
            string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

            try
            {
                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == BTId);
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                PolicyTemplateCode = Sys_PolicyProcessTypeId_FK + "-" + (NewBT.Bank.Cat_CurrencyId_FK != 1 ? "2" : "1");

                string Concept = "Bancos CVD: ";
                Concept += NewBT.TypeTransaction.Deposit ? AccountingPolicyType.Ingresos : AccountingPolicyType.Egresos;
                Concept += " | " + NewBT.Concept + " | Folio " + NewBT.Folio.ToString();

                //int Company = NewBT.Bank.Cat_CompanyId_FK;

                decimal AmmountMXN = 0;
                decimal AmmountUSD = 0;
                decimal ValorOriginal = 0;
                decimal ValorOriginalDes = 0;
                decimal GananciaPerdida = 0;// Ammount - ValorOriginal;
                int Bank_AccountUSDId = 0;
                int Bank_AccountMXNId = 0;

                if (NewBT.Bank.Cat_CurrencyId_FK != 1 && NewBT.BankDes.Cat_CurrencyId_FK != 1)
                {
                    BankTransaction DesM = NewBT.BankDes.BankTransaction.Single(s => s.BankReferent == NewBT.BankReferent && s.Concept == NewBT.Concept);
                    DateTime Date_Bank = Convert.ToDateTime(DesM.Date_Bank.Value);
                    var ExchangeRate = DesM.Bank.Currency.ExchangeRateHistoric.FirstOrDefault(s => s.Created_Date == Date_Bank).ExchangeRate;
                    if (ExchangeRate < 0)
                        ExchangeRate = ExchangeRate * -1;
                    AmmountUSD = (NewBT.Deposit + NewBT.Withdraw);
                    AmmountMXN = (DesM.Deposit + DesM.Withdraw);
                    ValorOriginal = AmmountUSD * (NewBT.Bank.Currency.ExchangeRateHistoric.FirstOrDefault(s => s.Created_Date == Date_Bank).ExchangeRate);
                    ValorOriginalDes = AmmountMXN * ExchangeRate;
                    GananciaPerdida = ValorOriginal - ValorOriginalDes;
                    Bank_AccountUSDId = NewBT.Bank.Cat_AccountId_FK;
                    Bank_AccountMXNId = NewBT.BankDes.Cat_AccountId_FK;
                }
                else
                if (NewBT.Bank.Cat_CurrencyId_FK == 2 || NewBT.Bank.Cat_CurrencyId_FK == 3)
                {
                    BankTransaction DesM = NewBT.BankDes.BankTransaction.FirstOrDefault(s => s.BankReferent == NewBT.BankReferent && s.Concept == NewBT.Concept);
                    AmmountUSD = (NewBT.Deposit + NewBT.Withdraw);
                    AmmountMXN = (DesM.Deposit + DesM.Withdraw);
                    ValorOriginal = AmmountUSD * NewBT.ExchangeRate.Value;
                    GananciaPerdida = ValorOriginal - AmmountMXN;
                    Bank_AccountUSDId = NewBT.Bank.Cat_AccountId_FK;
                    Bank_AccountMXNId = NewBT.BankDes.Cat_AccountId_FK;
                }
                else
                {
                    BankTransaction DesM = NewBT.BankDes.BankTransaction.FirstOrDefault(s => s.BankReferent == NewBT.BankReferent && s.Concept == NewBT.Concept);
                    DateTime Date_Bank = Convert.ToDateTime(DesM.Date_Bank.Value);
                    var ExchangeRate = NewBT.ExchangeRate.Value;
                    AmmountMXN = (NewBT.Deposit + NewBT.Withdraw);
                    AmmountUSD = (DesM.Deposit + DesM.Withdraw);
                    ValorOriginal = AmmountUSD * ExchangeRate;
                    GananciaPerdida = AmmountMXN - ValorOriginal;
                    Bank_AccountUSDId = NewBT.BankDes.Cat_AccountId_FK;
                    Bank_AccountMXNId = NewBT.Bank.Cat_AccountId_FK;
                }


                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewBT.Bank.Cat_CompanyId_FK))
                    return 0;

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = NewBT.TypeTransaction.Deposit ? Convert.ToInt32(AccountingPolicyType.Ingresos) : Convert.ToInt32(AccountingPolicyType.Egresos);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.PolicyType = NewBT.TypeTransaction.Deposit ? 1 : 2;
                Policy.OriginalDate = NewBT.Date_Bank.Value;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = AmmountMXN;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = NewBT.ExchangeRate.Value;
                PolicyTemplate.Created_User = Bank_AccountMXNId;
                PolicyTemplate.Modified_User = Bank_AccountUSDId; // NewBT.BankDes.Cat_AccountId_FK;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);


                result = _Helpers.CreatePolicyWhitTemplate(NewBT.Bank.Cat_CompanyId_FK, Policy, Id);

            }
            catch (Exception ex)
            { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }

        /// <summary>
        ///poliza de  Transferencia entre Almacenes
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy310(int Id)
        {

            int LotItem = 0;
            int Warehouse = 0;
            decimal Quantity = 0;

            int Sys_PolicyProcessTypeId_FK = 310;
            int result = 0;

            decimal PolicyTotal = 0;
            int PolicyFolio = 0;
            int PolicyId = Id;

            try
            {
                var NewTransfer = _TransferRepository.GetSingle(a => a.Id == Id);
                if (NewTransfer == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                int almacenOrigen = NewTransfer.WHS_Start_WarehouseLotItemId_FK;
                int almacenDestino = NewTransfer.WHS_End_WarehouseLotItemId_FK;
                int abono = NewTransfer.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Warehouse.Cat_AccountId_FK;
                int cargo = NewTransfer.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Warehouse.Cat_AccountId_FK;

                decimal cantidad = NewTransfer.Quantity;
                decimal CostoPromedio = NewTransfer.Warehouse_LotItem_End.Warehouse_Lot.WarehouseItem.Article.AverageCost;


                PolicyFolio = NewTransfer.Folio;
                Quantity = cantidad;
                LotItem = almacenOrigen;
                Warehouse = almacenDestino;

                var Historical = _Warehouse_HistoricalRepository.GetSingle(a => a.OperationId == NewTransfer.Id && a.Sys_HistoricalTypeMovementId_FK == 5);
                if (Historical != null)
                    CostoPromedio = Historical.CurrentAverageCost;

                PolicyTotal = CostoPromedio * cantidad;

                if (PolicyTotal <= 0)
                    return _Helpers.ZeroAmmount(Sys_PolicyProcessTypeId_FK, Id);

                /*
                 *  Póliza Contable 310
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

                int Company = NewTransfer.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;


                int ChargeAccountId = cargo; int SubscriptionAccountId = abono;
                decimal Ammount = PolicyTotal;    // aquí va el importe  
                string ChargeAccount = _Helpers.GetAccountString(ChargeAccountId); // cuenta contable
                string SubscriptionAccount = _Helpers.GetAccountString(SubscriptionAccountId); // cuenta contable

                var Destino = _AccountRepository.GetSingle(a => a.Id == ChargeAccountId).Description;
                var Origen = _AccountRepository.GetSingle(a => a.Id == SubscriptionAccountId).Description;
                string Concept = "Transferencia: " + PolicyFolio.ToString() + " | De " + Origen + " a " + Destino;  // aquí va el número de folio

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                #endregion

                Policy Policy = new Policy
                {
                    Concept = Concept,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = NewTransfer.Created_Date
                };
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = 1;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                Policy.PolicyItems.Single(s => s.Account == "11110000000" && s.MovementType == 1).Account = ChargeAccount;
                Policy.PolicyItems.Single(s => s.Account == "11110000000" && s.MovementType == 2).Account = SubscriptionAccount;

                result = _Helpers.CreatePolicyWhitTemplate(NewTransfer.Cat_CompanyId_FK, Policy, Id);


            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }

        /// <summary>
        ///poliza de  Transferencia entre Almacenes Masivo
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy311(int Id)
        {

            int LotItem = 0;
            int Warehouse = 0;
            decimal Quantity = 0;

            int Sys_PolicyProcessTypeId_FK = 311;
            int result = 0;

            decimal PolicyTotal = 0;
            int PolicyFolio = 0;
            int PolicyId = Id;

            try
            {
                var MT = _MassTransferRepository.GetSingle(a => a.Id == Id);
                if (MT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                int almacenOrigen = MT.WHS_Start_WarehouseId_FK;
                int almacenDestino = MT.WHS_End_WarehouseId_FK;
                int abono = MT.Warehouse_Start.Cat_AccountId_FK;
                int cargo = MT.Warehouse_End.Cat_AccountId_FK;


                foreach (var item in MT.MassTransferItem)
                {
                    var Indirect = item.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                    if (!Indirect)
                    {
                        decimal _Quantity = item.RealQuantity;
                        decimal AverageCost = item.Warehouse_LotItem_Start.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                        var Historical = _Warehouse_HistoricalRepository
                            .GetSingle(a =>
                                a.OperationId == MT.Id
                                && a.Sys_HistoricalTypeMovementId_FK == 17
                                && a.WHS_WarehouseLotItemId_FK == item.WHS_Start_WarehouseLotItemId_FK
                            );
                        if (Historical != null)
                            AverageCost = Historical.CurrentAverageCost;

                        PolicyTotal += _Quantity * AverageCost;
                    }
                }

                PolicyFolio = MT.Folio;
                LotItem = almacenOrigen;
                Warehouse = almacenDestino;

                if (PolicyTotal <= 0)
                    return _Helpers.ZeroAmmount(Sys_PolicyProcessTypeId_FK, Id);

                /*
                 *  Póliza Contable 310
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

                int Company = MT.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;


                int ChargeAccountId = cargo; int SubscriptionAccountId = abono;
                decimal Ammount = PolicyTotal;    // aquí va el importe  
                string ChargeAccount = _Helpers.GetAccountString(ChargeAccountId); // cuenta contable
                string SubscriptionAccount = _Helpers.GetAccountString(SubscriptionAccountId); // cuenta contable

                var Destino = _AccountRepository.GetSingle(a => a.Id == ChargeAccountId).Description;
                var Origen = _AccountRepository.GetSingle(a => a.Id == SubscriptionAccountId).Description;
                string Concept = "Transferencia Masiva: " + PolicyFolio.ToString() + " | De " + Origen + " a " + Destino;  // aquí va el número de folio

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                #endregion

                Policy Policy = new Policy
                {
                    Concept = Concept,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = MT.Received_Date
                };
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = 1;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                Policy.PolicyItems.Single(s => s.Account == "11110000000" && s.MovementType == 1).Account = ChargeAccount;
                Policy.PolicyItems.Single(s => s.Account == "11110000000" && s.MovementType == 2).Account = SubscriptionAccount;

                result = _Helpers.CreatePolicyWhitTemplate(MT.Cat_CompanyId_FK, Policy, Id);


            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }

        /// <summary>
        /// poliza de ajuste de almacen
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy320(int Id, int Origin)
        {
            int Sys_PolicyProcessTypeId_FK = 320;
            int result = 0;

            decimal PolicyTotal = 0;
            int PolicyFolio = 0;
            int PolicyId = Id;

            try
            {
                var Adjust = _AdjustRepository.GetSingle(a => a.Id == Id, a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article);
                if (Adjust == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                var _LotItem = Adjust.Warehouse_LotItem;

                PolicyFolio = Adjust.Folio;
                PolicyTotal = Adjust.AverageCost * (Adjust.CurrentQuantity - Adjust.NewQuantity);

                if (PolicyTotal == 0)
                    return _Helpers.ZeroAmmount(Sys_PolicyProcessTypeId_FK, Id);

                int Company = _LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK;
                int ChargeAccountId = 0;
                int SubscriptionAccountId = 0;
                if (PolicyTotal > 0)
                {
                    SubscriptionAccountId = _LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_AccountId_FK;

                    if (Adjust.National)
                        ChargeAccountId = 3207; //5100 010 0000 -> Costo Nacional
                    else
                        ChargeAccountId = 3208; //5100 020 0000 -> Costo Exportación
                }
                else
                {
                    PolicyTotal *= -1;
                    ChargeAccountId = _LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_AccountId_FK;

                    if (Adjust.National)
                        SubscriptionAccountId = 3207; //5100 010 0000 -> Costo Nacional
                    else
                        SubscriptionAccountId = 3208; //5100 020 0000 -> Costo Exportación
                }

                decimal Ammount = PolicyTotal;    // aquí va el importe 
                string ChargeAccount = _Helpers.GetAccountString(ChargeAccountId); // cuenta contable
                string SubscriptionAccount = _Helpers.GetAccountString(SubscriptionAccountId); // cuenta contable

                var Origen = _AccountRepository.GetSingle(a => a.Id == ChargeAccountId).Description;
                var Destino = _AccountRepository.GetSingle(a => a.Id == SubscriptionAccountId).Description;

                string Concept = "Ajuste: " + PolicyFolio.ToString() + " | " + Origen + " - " + Destino;  // aquí va el número de folio
                switch (Origin)
                {
                    case 2://MassTransfer
                        Concept = "Ajuste Transferencia Masiva: " + PolicyFolio.ToString() + " | " + Origen + " - " + Destino;  // aquí va el número de folio
                        break;
                    case 3://Do Inventory 
                        Concept = "Ajuste Inventario Físico: " + PolicyFolio.ToString() + " | " + Origen + " - " + Destino;  // aquí va el número de folio
                        break;
                }



                /*
                 *  Póliza Contable 320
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


                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                //_RecordType = Sys_PolicyProcessTypeId_FK;
                //_CompanyId = Company;
                //_ChargeAccount = ChargeAccount;
                //_SubscriptionAccount = SubscriptionAccount;
                //_Ammount = Ammount;
                //_Concept = Concept;
                //_ReferenceId = Id;
                //_PolicyDate = Adjust.Created_Date;

                //result = CreatePolicy();
                #region seleccionamos la plantilla
                string PolicyTemplateCode = "310";
                #endregion

                Policy Policy = new Policy
                {
                    Concept = Concept,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = Adjust.Created_Date
                };
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = 1;
                Policy.PolicyItems.Single(s => s.MovementType == 1).Account = ChargeAccount;
                Policy.PolicyItems.Single(s => s.MovementType == 2).Account = SubscriptionAccount;

                result = _Helpers.CreatePolicyWhitTemplate(Adjust.Cat_CompanyId_FK, Policy, Id);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }

        /// <summary>
        /// Poliza de conversion de MP
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy410(int Id)
        {

            int Sys_PolicyProcessTypeId_FK = 410;
            int result = 0;

            decimal PolicyTotal = 0;
            int PolicyFolio = 0;
            int PolicyId = Id;

            try
            {
                var NewConvert = _ConvertMPRepository.GetSingle(a => a.Id == Id);
                if (NewConvert == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                var _LotItem = _Warehouse_LotItemRepository.GetSingle(a => a.Id == NewConvert.WHS_Start_WarehouseLotItemId_FK, a => a.Warehouse_Lot.WarehouseItem.Article);

                PolicyFolio = NewConvert.Folio;
                var CostoPromedio = _LotItem.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                var Historical = _Warehouse_HistoricalRepository.GetSingle(a => a.OperationId == NewConvert.Id && a.Sys_HistoricalTypeMovementId_FK == 9);
                if (Historical != null)
                    CostoPromedio = Historical.CurrentAverageCost;

                PolicyTotal = CostoPromedio * NewConvert.Quantity;

                if (PolicyTotal <= 0)
                    return _Helpers.ZeroAmmount(Sys_PolicyProcessTypeId_FK, Id);

                int Company = _LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK;
                int ChargeAccountId = _LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_AccountId_FK; int SubscriptionAccountId = _LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_AccountId_FK;
                decimal Ammount = PolicyTotal;    // aquí va el importe  
                string ChargeAccount = _Helpers.GetAccountString(ChargeAccountId); // cuenta contable
                string SubscriptionAccount = _Helpers.GetAccountString(SubscriptionAccountId); // cuenta contable

                var Origen = _AccountRepository.GetSingle(a => a.Id == ChargeAccountId).Description;
                var Destino = _AccountRepository.GetSingle(a => a.Id == SubscriptionAccountId).Description;
                string Concept = "Conversión MP: " + PolicyFolio.ToString() + " | " + Origen + " - " + Destino;  // aquí va el número de folio


                /*
                 *  Póliza Contable 410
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


                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                //_RecordType = Sys_PolicyProcessTypeId_FK;
                //_CompanyId = Company;
                //_ChargeAccount = ChargeAccount;
                //_SubscriptionAccount = SubscriptionAccount;
                //_Ammount = Ammount;
                //_Concept = Concept;
                //_ReferenceId = Id;
                //_PolicyDate = NewConvert.Created_Date;

                //result = CreatePolicy();
                #region
                string PolicyTemplateCode = "310";
                #endregion

                Policy Policy = new Policy
                {
                    Concept = Concept,
                    PolicyType = Convert.ToInt32(AccountingPolicyType.Diario),
                    RecordType = Sys_PolicyProcessTypeId_FK,
                    Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK,
                    OriginalDate = NewConvert.Created_Date
                };
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = 1;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                Policy.PolicyItems.Single(s => s.MovementType == 1).Account = ChargeAccount;
                Policy.PolicyItems.Single(s => s.MovementType == 2).Account = SubscriptionAccount;

                result = _Helpers.CreatePolicyWhitTemplate(NewConvert.Cat_CompanyId_FK, Policy, Id);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }

        /// <summary>
        /// Poliza de Ganancia y perdida
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy510(int Id)
        {

            int Sys_PolicyProcessTypeId_FK = 510;
            int result = 0;

            int PolicyId = Id;

            try
            {
                var item = _ManualPolicyRepository.GetSingle(a => a.Id == Id);
                if (item == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                ManualPolicyItem oChargeAccount = item.ManualPolicyItem.Where(a => a.MovementType == 1).FirstOrDefault();
                ManualPolicyItem oSubscriptionAccount = item.ManualPolicyItem.Where(a => a.MovementType == 2).FirstOrDefault();

                int Company = item.Cat_CompanyId_FK;
                int ChargeAccountId = oChargeAccount.Cat_AccountId_FK;
                int SubscriptionAccountId = oSubscriptionAccount.Cat_AccountId_FK;

                decimal Ammount = item.Ammount;    // aquí va el importe 
                string Concept = item.Concept;
                string ChargeAccount = _Helpers.GetAccountString(ChargeAccountId); // cuenta contable
                string SubscriptionAccount = _Helpers.GetAccountString(SubscriptionAccountId); // cuenta contable


                /*
                 *  Póliza Contable 510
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

                if (Ammount <= 0)
                    return _Helpers.ZeroAmmount(Sys_PolicyProcessTypeId_FK, Id);


                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                //_RecordType = Sys_PolicyProcessTypeId_FK;
                //_CompanyId = Company;
                //_ChargeAccount = ChargeAccount;
                //_SubscriptionAccount = SubscriptionAccount;
                //_Ammount = Ammount;
                //_Concept = Concept;
                //_ReferenceId = Id;
                //_PolicyDate = item.Created_Date;

                //result = CreatePolicy();

                #region
                string PolicyTemplateCode = "310";
                #endregion

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = item.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = 1;
                foreach (var M in item.ManualPolicyItem)
                {
                    Policy.PolicyItems.Add(new PolicyItem
                    {
                        Account = _Helpers.GetAccountString(M.Cat_AccountId_FK),
                        Ammount = M.Ammount,
                        MovementType = M.MovementType,
                        Concept = M.Concept

                    });

                }
                //Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                //Policy.PolicyItems.Single(s => s.MovementType == 1).Account = ChargeAccount;
                //Policy.PolicyItems.Single(s => s.MovementType == 2).Account = SubscriptionAccount;

                result = _Helpers.CreatePolicyWhitTemplate(item.Cat_CompanyId_FK, Policy, Id);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }

        /// <summary>
        /// Poliza de Ganancia y perdida CXC
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy511(int Id)
        {

            int Sys_PolicyProcessTypeId_FK = 510;
            int result = 0;
            try
            {
                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.CFDI_Invoice, a => a.CFDI_Invoice.Customer,
                      a => a.TransactionInvoice.Select(s => s.Invoice.Customer));

                string folios = "";
                var lFolios = NewBT.TransactionInvoice.Select(a => a.Invoice.Folio).ToArray();
                foreach (var f in lFolios)
                    folios += f + ", ";

                folios = folios.Substring(0, folios.Length - 2);
                Customer Cus = NewBT.TransactionInvoice.FirstOrDefault().Invoice.Customer;
                string Concept = "CxC: " + NewBT.Folio.ToString() + " | " + Cus.Name + " | " + folios; // aquí va el número de folio

                #region GananciaPerdidaCambiaria

                var bWinLos = _PolicyProcessTypeRepository.GetSingle(a => a.Id == 190 && a.SubscriptionAccount == 1);
                if (bWinLos == null)
                    return result;

                Sys_PolicyProcessTypeId_FK = 510;

                if (NewBT.Bank.Cat_CurrencyId_FK == 2)
                {
                    string WinConcept = "";
                    string LossConcept = "";
                    DateTime dt = NewBT.Date_Bank.Value;
                    string dtString = dt.ToString();

                    WinConcept = "Ganancia cambiaria al " + dtString + " " + Concept;
                    LossConcept = "Pérdida cambiaria al " + dtString + " " + Concept;

                    WinLoss WinLoss = new WinLoss();

                    int iWinLoss = 0;
                    decimal ValorOriginal = 0;
                    foreach (var I in NewBT.TransactionInvoice)
                    {
                        ValorOriginal += I.Amount * I.Invoice.ExchangeRate;
                    }

                    decimal NuevoValor = (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                    decimal GananciaPerdida = NuevoValor - ValorOriginal;

                    if (GananciaPerdida != 0)
                    {
                        if (GananciaPerdida > 0)
                        {
                            iWinLoss = 1;
                            WinLoss.Customers.Win = GananciaPerdida;
                        }
                        else
                        {
                            iWinLoss = -1;
                            WinLoss.Customers.Loss = GananciaPerdida;
                        }

                        var CWin = _Helpers.CustomerPolicy(iWinLoss, Sys_PolicyProcessTypeId_FK, WinLoss, WinConcept, LossConcept, dt, dtString, 1, Cus.Foreign, Cus);
                        if (CWin != null)
                        {
                            _ManualPolicyRepository.Add(CWin);
                            _unitOfWork.Commit();
                            if (CWin.Id > 0)
                                CreatePolicy510(CWin.Id);
                        }
                    }

                }
                #endregion
            }
            catch { }
            return result;

        }

        /// <summary>
        /// Poliza de Ganancia y perdida CXP
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy512(int Id)
        {

            int Sys_PolicyProcessTypeId_FK = 510;
            int result = 0;
            string AccountAC = "";
            try
            {

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;

                string Concept = "CxP: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                #region GananciaPerdidaCambiaria
                if (NewBT.Bank.Cat_CurrencyId_FK == 2)
                {
                    var bWinLos = _PolicyProcessTypeRepository.GetSingle(a => a.Id == 230 && a.SubscriptionAccount == 1);
                    if (bWinLos == null)
                        return result;

                    if (NewBT.CFDI_Invoice != null)
                        Sys_PolicyProcessTypeId_FK = 510;


                    string WinConcept = "";
                    string LossConcept = "";
                    DateTime dt = NewBT.Date_Bank.Value;
                    string dtString = dt.ToString();

                    WinConcept = "Ganancia cambiaria al " + dtString + " " + Concept;
                    LossConcept = "Pérdida cambiaria al " + dtString + " " + Concept;

                    WinLoss WinLoss = new WinLoss();

                    int iWinLoss = 0;
                    decimal ValorOriginal = NewBT.PPTransactionInvoice.Sum(s => s.Amount * s.PPInvoice.Rate); //(NewBT.Deposit + NewBT.Withdraw) * NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice.Rate;
                    decimal NuevoValor = (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                    decimal GananciaPerdida = ValorOriginal - NuevoValor;

                    if (GananciaPerdida != 0)
                    {
                        if (GananciaPerdida > 0)
                        {
                            iWinLoss = 1;
                            WinLoss.Providers.Win = GananciaPerdida;
                        }
                        else
                        {
                            iWinLoss = -1;
                            WinLoss.Providers.Loss = GananciaPerdida;
                        }

                        if (!NewInvoice.Provider.Indirect)
                        {
                            //2109-010-0000 ->PROVEEDORES DIVERSOS NACIONALES
                            //2109-020-0000 ->PROVEEDORES DIVERSOS EXTRANJEROS
                            AccountAC = NewInvoice.Provider.Foreign ? "21090200000" : "21090100000";
                        }
                        else
                        {
                            AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                        }

                        var CWin = _Helpers.ProviderPolicy(iWinLoss,
                            Sys_PolicyProcessTypeId_FK,
                            WinLoss,
                            WinConcept,
                            LossConcept,
                            dt,
                            dtString,
                            1,
                            AccountAC);
                        if (CWin != null)
                        {
                            CWin.OriginalERPOperation = 230;
                            _ManualPolicyRepository.Add(CWin);
                            _unitOfWork.Commit();
                            if (CWin.Id > 0)
                                return CreatePolicy510(CWin.Id);
                        }
                    }
                }

                #endregion
            }
            catch { }
            return result;

        }
        /// <summary>
        /// Poliza de cuentas de gastos
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy610(int Id)
        {
            int Sys_PolicyProcessTypeId_FK = 610;
            int result = 0;
            try
            {


                var ManualPolicy = _ManualPolicyRepository.GetSingle(a => a.OriginalReferenceId == Id);
                if (ManualPolicy == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                int Company = ManualPolicy.Cat_CompanyId_FK;
                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                Policy Policy = _Helpers.createPolicyFromManual(ManualPolicy);
                Policy.ExchangeRate = 1;

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);


            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;
        }

        /// <summary>
        /// Poliza cancelacion de asiento
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy910(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 910;
            try
            {

                SyncPOL Police = _SyncPOLRepository.GetSingle(s => s.Id == Id);


                #region periodo
                var Company = _CompanyRepository.GetSingle(s => s.Id == Police.Cat_CompanyId_FK, i => i.CompanySystemAlteration);
                bool PeriodoOpen = Company.CompanySystemAlteration.PeriodMonth == 0 ? false : true;
                DateTime DatePolice = DateTime.Now;

                //if (PeriodoOpen)
                //    DatePolice = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1);
                #endregion

                return _Helpers.CancelPolicy(Police, Sys_PolicyProcessTypeId_FK, "Cancelación " + Police.Concept + "", DatePolice);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(910, ex, Id); }

            return result;
        }
        #endregion

        public int ProcessPolicy(int Sys_PolicyProcessTypeId_FK, int Id)
        {
            int result = 0;
            try
            {
                var ManualPolicy = _ManualPolicyRepository.GetSingle(a => a.OriginalReferenceId == Id);
                if (ManualPolicy == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                int Company = ManualPolicy.Cat_CompanyId_FK;
                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                Policy Policy = _Helpers.createPolicyFromManual(ManualPolicy);

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;
        }
    }
}
