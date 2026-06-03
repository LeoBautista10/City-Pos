using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace ITNS.ERP.Services.PolicyServices
{
    public class PolicyClass3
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




        #endregion

        #region Constructor
        public PolicyClass3(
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

        #region Class 3 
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
                decimal Costo = 0;

                foreach (var c in Invoice.CFDI_InvoiceItem)
                {
                    foreach (var pic in c.PickingListItem.PickingListItemLot)
                    {
                        Costo += pic.Quantity * pic.Warehouse_LotItem.Warehouse_Lot.UnitCost;
                    }
                }
                string Concept = " Factura " + Invoice.Folio;
                var customer = _CustomerRepository.FindBy(a => a.Id == Invoice.Cat_CustomerId_FK).FirstOrDefault();
                if (customer != null)
                    Concept += " Cliente " + customer.Name;


                _Helpers._UUID = Invoice.UUID == null ? "" : Invoice.UUID;
                _Helpers._REFERENCE = Invoice.Folio + "";
                #region Validamos si lleva iva o si es imex
                bool HasImmex = false;
                bool IsForeignCustomer = Invoice.Customer.Foreign;
                if (Invoice.Customer.CustomerShipTo != null)
                    HasImmex = Invoice.Customer.CustomerShipTo.FirstOrDefault().TypeOperationId == 1;
                bool IVA = IsForeignCustomer == false && HasImmex == false;
                #endregion

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                Policy Policy = new Policy();
                PolicyTemplate PolicyTemplate = new PolicyTemplate();

                if (Invoice.Cat_CurrencyId_FK == 2 )
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    #region Factura USD
                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = Invoice.Created_Date;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    Policy.ExchangeRate = Invoice.ExchangeRate;
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (customer.AccountUSD != null)
                    {
                        if (customer.AccountUSD.Cat_Account_ParentId_FK != null)
                        {
                            string ParentAccount = _Helpers.GetAccountString(customer.AccountUSD.Cat_Account_ParentId_FK.Value);
                            string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountUSD_Id_FK.Value);
                            int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 35).Cat_AccountId_FK;
                            string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);

                            Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = Invoice.Total;
                            Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                            Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = Ammount - Invoice.Total;
                        }
                    }
                    else
                    if (customer.Account.Cat_Account_ParentId_FK != null)
                    {
                        string ParentAccount = _Helpers.GetAccountString(customer.Account.Cat_Account_ParentId_FK.Value);
                        string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                        int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == Invoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 35).Cat_AccountId_FK;
                        string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);

                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = Invoice.Total;
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = Ammount - Invoice.Total;
                    }
                    #endregion
                }
                else
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-1";

                    #region Factura MXN
                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = Invoice.Created_Date;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    Policy.ExchangeRate = Invoice.ExchangeRate;
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (customer.Account?.Cat_Account_ParentId_FK != null)
                    {
                        string ParentAccount = _Helpers.GetAccountString(customer.Account.Cat_Account_ParentId_FK.Value);
                        string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                    }
                    #endregion
                }
                #endregion

                #region CostoVenta 
                PolicyTemplate PolicyTemplateCV = _Helpers.GetPolicyTemplate("101");
                PolicyTemplateCV.Ammount = Costo;
                var Item = _Helpers.GetPolicyItems(PolicyTemplateCV).ToList();
                foreach (var i in Item)
                {
                    Policy.PolicyItems.Add(i);
                }
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                #endregion

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
                result = _Helpers.CreatePolicyWhitTemplate(Invoice.Cat_CompanyId_FK, Policy, Id);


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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
                return _Helpers.CreatePolicyWhitTemplate(Invoice.Cat_CompanyId_FK, Policy, Id);
            }
            catch (Exception ex)
            {
                _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id);
            }

            return 0;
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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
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
                    else if (AccountString == "11100309999")
                    {
                        PolicyItems.Add(new PolicyItem
                        {
                            Account = AccountString,
                            Concept = ConceptoCostoDeVentas,
                            Ammount = item.RealTotalMan,
                            MovementType = p.Type
                        });
                    }
                    else if (AccountString == "11100402004")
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

                foreach (var items in Policy.PolicyItems)
                {
                    items.Ammount = Math.Round(items.Ammount, 2, MidpointRounding.ToEven);
                }
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);

                foreach (var items in Policy.PolicyItems)
                {
                    items.Concept = Policy.Concept;
                }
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

                _Helpers._UUID = InvoiceAnt.UUID == null ? "" : InvoiceAnt.UUID;
                _Helpers._REFERENCE = InvoiceAnt.Folio.ToString();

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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
                result = _Helpers.CreatePolicyWhitTemplate(InvoiceAnt.Cat_CompanyId_FK, Policy, Id);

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

                _Helpers._UUID = InvoiceAnt.UUID == null ? "" : InvoiceAnt.UUID;
                _Helpers._REFERENCE = InvoiceAnt.Folio.ToString();
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                if (InvoiceAnt.ZeroRate)
                {
                      PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString() +  "-0" + (InvoiceAnt.Cat_CurrencyId_FK == 1 ? "" : "2");
                }
                else
                {
                      PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString() + (InvoiceAnt.Cat_CurrencyId_FK == 1 ? "-1" : "-2");
                }
                 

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
                if (InvoiceAnt.Cat_CurrencyId_FK == 1)
                {
                    if (customer.Account.Cat_Account_ParentId_FK != null)
                    {
                        string ParentAccount = _Helpers.GetAccountString(customer.Account.Cat_Account_ParentId_FK.Value);
                        string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = InvoiceAnt.Total;

                    }
                }
                if (InvoiceAnt.Cat_CurrencyId_FK == 2)
                {

                    if (customer.AccountUSD.Cat_Account_ParentId_FK != null)
                    {
                        string ParentAccount = _Helpers.GetAccountString(customer.AccountUSD.Cat_Account_ParentId_FK.Value);
                        string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountUSD_Id_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = InvoiceAnt.Total;

                        Policy.PolicyItems.FirstOrDefault(s => s.Account != CustummerAccount && s.MovementType == 1).Ammount = (InvoiceAnt.Total * InvoiceAnt.ExchangeRate) - InvoiceAnt.Total;
                        Policy.PolicyItems.FirstOrDefault(s => s.MovementType == 2).Ammount = (InvoiceAnt.Total * InvoiceAnt.ExchangeRate);

                    }
                }

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }

                result = _Helpers.CreatePolicyWhitTemplate(InvoiceAnt.Cat_CompanyId_FK, Policy, Id);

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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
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
            int CreditNoteId = Id;
            try
            {
                var creditNoteReturn = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId, a => a.Customer.CustomerShipTo, a => a.InvoiceRelationNC.Select(S => S.Invoice_AP));
                if (creditNoteReturn == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, creditNoteReturn.Cat_CompanyId_FK))
                    return 0;

                _Helpers._UUID = creditNoteReturn.UUID == null ? "" : creditNoteReturn.UUID;
                _Helpers._REFERENCE = creditNoteReturn.Folio.ToString();

                decimal Ammount = creditNoteReturn.Total;
                decimal Total = creditNoteReturn.Total;
                decimal ExchangeRate = creditNoteReturn.ExchangeRate;


                if (creditNoteReturn.Cat_CurrencyId_FK == 2)
                {
                    Ammount = Ammount * ExchangeRate;
                    Total = Total * ExchangeRate;
                }

                decimal Costo = 0; 

                foreach (var API in _Warehouse_HistoricalRepository.GetAll().Where(w => w.OperationId == creditNoteReturn.Id && w.Sys_HistoricalTypeMovementId_FK == 11))
                {
                    Costo += API.Movement * API.Warehouse_LotItem.Warehouse_Lot.UnitCost; 
                }

                var customer = _CustomerRepository.FindBy(a => a.Id == creditNoteReturn.Cat_CustomerId_FK).FirstOrDefault();
                string Concept = "NOC" + creditNoteReturn.Folio + " | " + creditNoteReturn.Customer.Name;

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                Policy Policy = new Policy();
                PolicyTemplate PolicyTemplate = new PolicyTemplate();

                if (creditNoteReturn.Cat_CurrencyId_FK == 2)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    #region NC USD
                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = creditNoteReturn.Created_Date;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    Policy.ExchangeRate = creditNoteReturn.ExchangeRate;
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                    if (customer.AccountUSD != null)
                    {
                        if (customer.AccountUSD.Cat_Account_ParentId_FK != null)
                        {
                            string ParentAccount = _Helpers.GetAccountString(customer.AccountUSD.Cat_Account_ParentId_FK.Value);
                            string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountUSD_Id_FK.Value);
                            int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == creditNoteReturn.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 35).Cat_AccountId_FK;
                            string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);

                            Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = creditNoteReturn.Total;
                            Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                            Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = Ammount - creditNoteReturn.Total;
                        }
                    }
                    else
                    if (customer.Account.Cat_Account_ParentId_FK != null)
                    {
                        string ParentAccount = _Helpers.GetAccountString(customer.Account.Cat_Account_ParentId_FK.Value);
                        string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                        int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == creditNoteReturn.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 35).Cat_AccountId_FK;
                        string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);

                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = creditNoteReturn.Total;
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = Ammount - creditNoteReturn.Total;
                    }
                    #endregion
                }
                else
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-1";

                    #region NC MXN
                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = creditNoteReturn.Created_Date;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    Policy.ExchangeRate = creditNoteReturn.ExchangeRate;
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (customer.Account.Cat_Account_ParentId_FK != null)
                    {
                        string ParentAccount = _Helpers.GetAccountString(customer.Account.Cat_Account_ParentId_FK.Value);
                        string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);

                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                    }
                    #endregion
                }
                #endregion

                #region CostoVenta 
                PolicyTemplate PolicyTemplateCV = _Helpers.GetPolicyTemplate("101");
                PolicyTemplateCV.Ammount = Costo;
                var Item = _Helpers.GetPolicyItems(PolicyTemplateCV).ToList();
                foreach (var i in Item)
                {
                    Policy.PolicyItems.Add(i);
                    i.MovementType = i.MovementType == 1 ? 2 : 1;
                }
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                #endregion

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }

                result = _Helpers.CreatePolicyWhitTemplate(creditNoteReturn.Cat_CompanyId_FK, Policy, Id);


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
            int Sys_PolicyProcessTypeId_FK = 111;
            int CreditNoteId = Id;
            try
            {
                var creditNoteReturn = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId, a => a.Customer.CustomerShipTo, a => a.InvoiceRelationNC.Select(S => S.Invoice_AP));
                if (creditNoteReturn == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, creditNoteReturn.Cat_CompanyId_FK))
                    return 0;

                _Helpers._UUID = creditNoteReturn.UUID == null ? "" : creditNoteReturn.UUID;
                _Helpers._REFERENCE = creditNoteReturn.Folio.ToString();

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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                }
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);

                result = _Helpers.CreatePolicyWhitTemplate(creditNoteReturn.Cat_CompanyId_FK, Policy, Id);

                CreatePolicy101(Id);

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


                #region periodo
                var Company = _CompanyRepository.GetSingle(s => s.Id == creditNoteReturn.Cat_CompanyId_FK, i => i.CompanySystemAlteration);
                bool PeriodoOpen = Company.CompanySystemAlteration.PeriodMonth == 0 ? false : true;
                DateTime DatePolice = DateTime.Now;

                if (PeriodoOpen && creditNoteReturn.Created_Date.Month != DatePolice.Month)
                    DatePolice = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1);
                #endregion

                if (creditNoteReturn == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, creditNoteReturn.Cat_CompanyId_FK))
                    return 0;

                _Helpers._UUID = creditNoteReturn.UUID == null ? "" : creditNoteReturn.UUID;
                _Helpers._REFERENCE = creditNoteReturn.Folio.ToString();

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

                result = _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación Nota de credito " + creditNoteReturn.Folio + " " + type, DatePolice);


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
                var NewBT = _InvoiceRepository.GetSingle(a => a.Id == Id, a => a.Customer);
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (NewBT.UUID == null || NewBT.UUID=="")
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewBT.Cat_CompanyId_FK))
                    return 0;

                #region periodo
                var Company = _CompanyRepository.GetSingle(s => s.Id == NewBT.Cat_CompanyId_FK, i => i.CompanySystemAlteration);
                bool PeriodoOpen = Company.CompanySystemAlteration.PeriodMonth == 0 ? false : true;
                DateTime DatePolice = DateTime.Now;

                if (PeriodoOpen && NewBT.Created_Date.Month !=DatePolice.Month)
                    DatePolice = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1);
                #endregion

                SyncPOL Police = _SyncPOLRepository.GetSingle(s => s.SyncPOLDetail.Any(a=> a.ENCUUID == NewBT.UUID) && s.Sys_PolicyProcessTypeId_FK == 190);

                return _Helpers.CancelPolicy(Police, Sys_PolicyProcessTypeId_FK, "Cancelación complemento de pago CP" +NewBT.Folio + "", DatePolice);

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

                #region periodo
                var Company = _CompanyRepository.GetSingle(s => s.Id == Invoice.Cat_CompanyId_FK, i => i.CompanySystemAlteration);
                bool PeriodoOpen = Company.CompanySystemAlteration.PeriodMonth == 0 ? false : true;
                DateTime DatePolice = DateTime.Now;

                if (PeriodoOpen && Invoice.Created_Date.Month!= DatePolice.Month)
                    DatePolice = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1);
                #endregion

                SyncPOL Pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id && s.Sys_PolicyProcessTypeId_FK == Lasproccess);
                result = _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación Factura " + Invoice.Folio + " " + type, DatePolice);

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

                var PO = _PurchaseOrderRepository.GetSingle(
                    a => a.Id == Reception.PO_PurchaseOrderId_FK && a.Sys_PurchaseStatusId_FK != 26, 
                    a => a.PPInvoiceOC.Select(s => s.PPInvoice.WinLostHistoryItem));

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

                decimal Ammount = 0;

                var FacturasProveedor = PO.PPInvoiceOC.Where(
                    w => !w.PPInvoice.Complement && 
                    !w.PPInvoice.Advance && 
                    !w.PPInvoice.Pedimento &&
                    !w.PPInvoice.CreditNote
                    ).ToList();

                foreach (var FAC in FacturasProveedor)
                {
                    _Helpers._REFERENCE += FAC.PPInvoice.InvoiceFolio.ToString() + ", ";
                    decimal LastEX = FAC.PPInvoice.Rate;
                    if (FAC.PPInvoice.WinLostHistoryItem.Count > 0)
                    {
                        LastEX = FAC.PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
                    }
                    Ammount = FAC.PPInvoice.Amount * LastEX;
                }

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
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


                string iWinLoss = "120-C";
                decimal GananciaPerdida = Ammount - monto;

                #region Complementaria
                if (GananciaPerdida != 0)
                {
                    if (!PO.OpenPurchaseOrder)
                    {
                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(iWinLoss);
                        PolicyTemplateGP.Ammount = GananciaPerdida;
                        if (PolicyTemplateGP.Ammount < 0)
                        {
                            PolicyTemplateGP.Ammount = PolicyTemplateGP.Ammount * -1;
                        }
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        {
                            if (GananciaPerdida < 0)
                            {
                                i.MovementType = i.MovementType == 1 ? 2 : 1;
                            }
                            Policy.PolicyItems.Add(i);
                        }
                        PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                    }
                }
                #endregion

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }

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

                //PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-2" : "-1";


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


                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }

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

                //#region periodo
                //var Company = _CompanyRepository.GetSingle(s => s.Id == Reception.Cat_CompanyId_FK, i => i.CompanySystemAlteration);
                //bool PeriodoOpen = Company.CompanySystemAlteration.PeriodMonth == 0 ? false : true;
                //DateTime DatePolice = DateTime.Now;

                //if (PeriodoOpen)
                //    DatePolice = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1);
                //#endregion

                SyncPOL Pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id && s.Sys_PolicyProcessTypeId_FK == Lasproccess);
                result = _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación RM " + Pol.Concept, DateTime.Now);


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

                    foreach (var item in Policy.PolicyItems)
                    {
                        item.Concept = Policy.Concept;
                    }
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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
                result = _Helpers.CreatePolicyWhitTemplate(Regreso.DocumentWarehouse.Cat_CompanyId_FK, Policy, Id);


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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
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

                Policy PolicyIVA = new Policy();
                PolicyTemplate PolicyTemplateIVA = _Helpers.GetPolicyTemplate(Sys_PolicyProcessTypeId_FK + "-IVA");
                PolicyIVA.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplateIVA);

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.CFDI_Invoice, a => a.CFDI_Invoice.Customer,
                    a => a.TransactionInvoice.Select(s => s.Invoice.Customer));
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                Customer Cus = NewBT.TransactionInvoice.FirstOrDefault().Invoice.Customer;
                Model.Bank BK = _BankRepository.GetSingle(s => s.Id == NewBT.Cat_BankId_FK);
                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                string Concept = "CxC: " + NewBT.Folio.ToString() + " | " + Cus.Name; // aquí va el número de folio
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                decimal ValorOriginal = 0;
                foreach (var I in NewBT.TransactionInvoice)
                {
                    ValorOriginal += I.Amount * I.Invoice.ExchangeRate;
                }

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;


                _Helpers._UUID = NewBT.CFDI_Invoice == null ? "" : NewBT.CFDI_Invoice.UUID;

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                Policy Policy = new Policy();
                PolicyTemplate PolicyTemplate = new PolicyTemplate();

                if (NewBT.TransactionInvoice.Any(a => a.Invoice.Cat_CurrencyId_FK == BK.Cat_CurrencyId_FK))
                {
                    if (BK.Cat_CurrencyId_FK != 1)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "-2";
                        Policy.Concept = Concept;
                        Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Ingresos);
                        Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                        Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                        Policy.OriginalDate = NewBT.Date_Bank;
                        PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                        PolicyTemplate.Created_User = BK.Account.Id;
                        PolicyTemplate.Ammount = Ammount;
                        PolicyTemplate.Name = Concept;
                        Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                        _Helpers._PolicyDate = NewBT.Date_Bank.Value;
                        if (Cus.AccountUSD != null)
                        {
                            if (Cus.AccountUSD.Cat_Account_ParentId_FK != null)
                            {
                                //Cliente
                                string ParentAccount = _Helpers.GetAccountString(Cus.AccountUSD.Cat_Account_ParentId_FK.Value);
                                string CustummerAccount = _Helpers.GetAccountString(Cus.Cat_AccountUSD_Id_FK.Value);
                                int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 35).Cat_AccountId_FK;
                                string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                                Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewBT.Deposit;
                                Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Deposit;
                                int count = 0;
                                foreach (var I in NewBT.TransactionInvoice)
                                {
                                    if (count == 0)
                                    {
                                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = I.Amount;
                                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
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
                                        NewItem.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                        Policy.PolicyItems.Add(NewItem);
                                    }
                                    count++;

                                    if (I.Invoice.IVA != 0 && I.Invoice.ZeroRate == false)
                                    {
                                        foreach (var iva in PolicyIVA.PolicyItems)
                                        {
                                            iva.Ammount = (I.Amount / (1 + (I.Invoice.IVA / 100))) * (I.Invoice.IVA / 100);
                                            iva.Ammount1 = iva.Ammount;
                                            iva.Ammount2 = iva.Ammount;
                                            iva.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                            Policy.PolicyItems.Add(iva);
                                        }
                                    }
                                }

                                //Banco 
                                string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                                int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                                string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                                Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Deposit;
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Ammount - NewBT.Deposit;

                            }
                        }
                        else
                        if (Cus.Account.Cat_Account_ParentId_FK != null)
                        {
                            //Cliente
                            string ParentAccount = _Helpers.GetAccountString(Cus.Account.Cat_Account_ParentId_FK.Value);
                            string CustummerAccount = _Helpers.GetAccountString(Cus.Cat_AccountId_FK.Value);
                            int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 35).Cat_AccountId_FK;
                            string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                            Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewBT.Deposit;
                            Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                            Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Deposit;
                            int count = 0;
                            foreach (var I in NewBT.TransactionInvoice)
                            {
                                if (count == 0)
                                {
                                    Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = I.Amount;
                                    Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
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
                                    NewItem.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                    Policy.PolicyItems.Add(NewItem);
                                }
                                count++;

                                if (I.Invoice.IVA != 0)
                                {
                                    foreach (var iva in PolicyIVA.PolicyItems)
                                    {
                                        iva.Ammount = (I.Amount / (1 + (I.Invoice.IVA / 100))) * (I.Invoice.IVA / 100);
                                        iva.Ammount1 = iva.Ammount;
                                        iva.Ammount2 = iva.Ammount;
                                        iva.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                        Policy.PolicyItems.Add(iva);
                                    }
                                }
                            }

                            //Banco 
                            string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                            int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                            string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                            Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Deposit;
                            Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Ammount - NewBT.Deposit;

                        }

                        string iWinLoss = "510";
                        decimal GananciaPerdida = Ammount - ValorOriginal;

                        if (GananciaPerdida != 0)
                        {
                            if (GananciaPerdida > 0)
                            {
                                iWinLoss = iWinLoss + "-2";
                            }
                            else
                            {
                                GananciaPerdida = GananciaPerdida * -1;
                                iWinLoss = iWinLoss + "-1";
                            }

                        }
                        #region Ganacia Y Perdida 
                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(iWinLoss);
                        PolicyTemplateGP.Ammount = GananciaPerdida;
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        {
                            Policy.PolicyItems.Add(i);
                        }
                        PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                        #endregion
                    }
                    else
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "-1";

                        Policy.Concept = Concept;
                        Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Ingresos);
                        Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                        Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                        Policy.OriginalDate = NewBT.Date_Bank;
                        PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                        PolicyTemplate.Created_User = BK.Account.Id;
                        PolicyTemplate.Ammount = Ammount;
                        PolicyTemplate.Name = Concept;
                        Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                        _Helpers._PolicyDate = NewBT.Date_Bank.Value;

                        if (Cus.Account?.Cat_Account_ParentId_FK != null)
                        {
                            string ParentAccount = _Helpers.GetAccountString(Cus.Account.Cat_Account_ParentId_FK.Value);
                            string CustummerAccount = _Helpers.GetAccountString(Cus.Cat_AccountId_FK.Value);
                            Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;

                            int count = 0;
                            foreach (var I in NewBT.TransactionInvoice)
                            {
                                if (count == 0)
                                {
                                    Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = I.Amount;
                                    Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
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

                                    NewItem.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                    Policy.PolicyItems.Add(NewItem);


                                }
                                count++;

                                if (I.Invoice.IVA != 0)
                                {
                                    foreach (var iva in PolicyIVA.PolicyItems)
                                    {
                                        iva.Ammount = (I.Amount / (1 + (I.Invoice.IVA / 100))) * (I.Invoice.IVA / 100);
                                        iva.Ammount1 = iva.Ammount;
                                        iva.Ammount2 = iva.Ammount;
                                        iva.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                        Policy.PolicyItems.Add(iva);
                                    }
                                }
                            }
                        }
                        else
                        {
                            int count = 0;
                            foreach (var I in NewBT.TransactionInvoice)
                            {
                                if (count == 0)
                                {
                                    Policy.PolicyItems.Single(s => s.MovementType == 2).Ammount = I.Amount;
                                    Policy.PolicyItems.Single(s => s.MovementType == 2).DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                }
                                else
                                {
                                    PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();

                                    PolicyItem NewItem = new PolicyItem();
                                    NewItem.Ammount1 = Ejm.Ammount1;
                                    NewItem.Ammount2 = Ejm.Ammount2;
                                    NewItem.MovementType = Ejm.MovementType;
                                    NewItem.Account = Ejm.Account;
                                    NewItem.Concept = Ejm.Concept;
                                    NewItem.Ammount = I.Amount;

                                    NewItem.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                    Policy.PolicyItems.Add(NewItem);


                                }
                                count++;

                                if (I.Invoice.IVA != 0)
                                {
                                    foreach (var iva in PolicyIVA.PolicyItems)
                                    {
                                        iva.Ammount = (I.Amount / (1 + (I.Invoice.IVA / 100))) * (I.Invoice.IVA / 100);
                                        iva.Ammount1 = iva.Ammount;
                                        iva.Ammount2 = iva.Ammount;
                                        iva.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                        Policy.PolicyItems.Add(iva);
                                    }
                                }
                            }

                        }
                    }
                }
                else
                {
                    if (BK.Cat_CurrencyId_FK == 1)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "-1";
                        Policy.Concept = Concept;
                        Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Ingresos);
                        Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                        Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                        Policy.OriginalDate = NewBT.Date_Bank;
                        PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                        PolicyTemplate.Created_User = BK.Account.Id;
                        PolicyTemplate.Ammount = Ammount;
                        PolicyTemplate.Name = Concept;
                        Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                        _Helpers._PolicyDate = NewBT.Date_Bank.Value;
                      
                        if (Cus.Account.Cat_Account_ParentId_FK != null)
                        {
                            //Cliente
                            string ParentAccount = _Helpers.GetAccountString(Cus.Account.Cat_Account_ParentId_FK.Value);
                            string CustummerAccount = _Helpers.GetAccountString(Cus.Cat_AccountId_FK.Value);
                            int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 35).Cat_AccountId_FK;
                            string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                            Policy.PolicyItems.Single(s => s.MovementType == 2).Ammount = NewBT.TransactionInvoice.Sum(s=> s.Amount );
                            Policy.PolicyItems.Single(s => s.MovementType == 2).Account = CustummerAccount; 

                            //Agregamos la cuenta complementaria
                            PolicyItem Ejmcomplementaria = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();

                            PolicyItem NewItemComplementAccount = new PolicyItem();
                            NewItemComplementAccount.Ammount1 = Ejmcomplementaria.Ammount1;
                            NewItemComplementAccount.Ammount2 = Ejmcomplementaria.Ammount2;
                            NewItemComplementAccount.MovementType = Ejmcomplementaria.MovementType;
                            NewItemComplementAccount.Account = ComplementAccount;
                            NewItemComplementAccount.Concept = Ejmcomplementaria.Concept;
                            NewItemComplementAccount.Ammount = ValorOriginal - NewBT.TransactionInvoice.Sum(s => s.Amount); 
                            Policy.PolicyItems.Add(NewItemComplementAccount);

                            int count = 0;
                            foreach (var I in NewBT.TransactionInvoice)
                            {
                                if (count == 0)
                                {
                                    Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = I.Amount;
                                    Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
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
                                    NewItem.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                    Policy.PolicyItems.Add(NewItem);
                                }
                                count++;

                                if (I.Invoice.IVA != 0)
                                {
                                    foreach (var iva in PolicyIVA.PolicyItems)
                                    {
                                        iva.Ammount = (I.Amount / (1 + (I.Invoice.IVA / 100))) * (I.Invoice.IVA / 100);
                                        iva.Ammount1 = iva.Ammount;
                                        iva.Ammount2 = iva.Ammount;
                                        iva.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                        Policy.PolicyItems.Add(iva);
                                    }
                                }
                            }

                            //Banco 
                            string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK); 
                            Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Deposit; 

                        }

                        string iWinLoss = "510";
                        decimal GananciaPerdida = Ammount - ValorOriginal;

                        if (GananciaPerdida != 0)
                        {
                            if (GananciaPerdida > 0)
                            {
                                iWinLoss = iWinLoss + "-2";
                            }
                            else
                            {
                                GananciaPerdida = GananciaPerdida * -1;
                                iWinLoss = iWinLoss + "-1";
                            }

                        }
                        #region Ganacia Y Perdida 
                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(iWinLoss);
                        PolicyTemplateGP.Ammount = GananciaPerdida;
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        {
                            Policy.PolicyItems.Add(i);
                        }
                        PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                        #endregion
                    }
                    else
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "-1";

                        Policy.Concept = Concept;
                        Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Ingresos);
                        Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                        Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                        Policy.OriginalDate = NewBT.Date_Bank;
                        PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                        PolicyTemplate.Created_User = BK.Account.Id;
                        PolicyTemplate.Ammount = Ammount;
                        PolicyTemplate.Name = Concept;
                        Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                        _Helpers._PolicyDate = NewBT.Date_Bank.Value;

                        if (Cus.Account.Cat_Account_ParentId_FK != null)
                        {
                            string ParentAccount = _Helpers.GetAccountString(Cus.Account.Cat_Account_ParentId_FK.Value);
                            string CustummerAccount = _Helpers.GetAccountString(Cus.Cat_AccountId_FK.Value);
                            Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;

                            int count = 0;
                            foreach (var I in NewBT.TransactionInvoice)
                            {
                                if (count == 0)
                                {
                                    Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = I.Amount;
                                    Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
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

                                    NewItem.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                    Policy.PolicyItems.Add(NewItem);


                                }
                                count++;

                                if (I.Invoice.IVA != 0)
                                {
                                    foreach (var iva in PolicyIVA.PolicyItems)
                                    {
                                        iva.Ammount = (I.Amount / (1 + (I.Invoice.IVA / 100))) * (I.Invoice.IVA / 100);
                                        iva.Ammount1 = iva.Ammount;
                                        iva.Ammount2 = iva.Ammount;
                                        iva.DETREFERENCIA = I.Invoice.Company.CompanyStartFolio.PrefixInvoice + I.Invoice.Folio;
                                        Policy.PolicyItems.Add(iva);
                                    }
                                }
                            }
                        }
                    }

                }
                #endregion


                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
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
                foreach (var item in creditNoteReturn.InvoiceRelationNC)
                    InvoiceFolio += item.Invoice_OR != null ? item.Invoice_OR.Folio + " " : "";

                string Concept = "NOC" + creditNoteReturn.Folio + " a Factura " + InvoiceFolio;

                var customer = _CustomerRepository.FindBy(a => a.Id == creditNoteReturn.Cat_CustomerId_FK).FirstOrDefault();
                if (customer != null)
                    Concept += " Cliente " + customer.Name;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, creditNoteReturn.Cat_CompanyId_FK))
                    return 0;


                _Helpers._UUID = creditNoteReturn.UUID == null ? "" : creditNoteReturn.UUID;
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                Policy Policy = new Policy();
                PolicyTemplate PolicyTemplate = new PolicyTemplate();
                if (creditNoteReturn.Cat_CurrencyId_FK == 2)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    #region NC USD
                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = creditNoteReturn.Created_Date;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    Policy.ExchangeRate = creditNoteReturn.ExchangeRate;
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (customer.AccountUSD.Cat_Account_ParentId_FK != null)
                    {
                        string ParentAccount = _Helpers.GetAccountString(customer.AccountUSD.Cat_Account_ParentId_FK.Value);
                        string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountUSD_Id_FK.Value);
                        int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == creditNoteReturn.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 35).Cat_AccountId_FK;
                        string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);

                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = creditNoteReturn.Total;
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = Ammount - creditNoteReturn.Total;
                    }
                    else
                    if (customer.Account.Cat_Account_ParentId_FK != null)
                    {
                        string ParentAccount = _Helpers.GetAccountString(customer.Account.Cat_Account_ParentId_FK.Value);
                        string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                        int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == creditNoteReturn.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 35).Cat_AccountId_FK;
                        string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);

                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = creditNoteReturn.Total;
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = Ammount - creditNoteReturn.Total;
                    }
                    #endregion
                }
                else
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-1";

                    #region NC MXN
                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = creditNoteReturn.Created_Date;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    Policy.ExchangeRate = creditNoteReturn.ExchangeRate;
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (customer.Account.Cat_Account_ParentId_FK != null)
                    {
                        string ParentAccount = _Helpers.GetAccountString(customer.Account.Cat_Account_ParentId_FK.Value);
                        string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);

                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                    }
                    #endregion
                }

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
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

                _Helpers._UUID = creditNoteReturn.UUID == null ? "" : creditNoteReturn.UUID;
                #region Validamos si lleva iva o si es imex 
                bool IsForeignCustomer = creditNoteReturn.Customer.Foreign;
                #endregion

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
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
        public int CreatePolicy220(int Id, int Optional = 0)
        {

            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 220;
            int TypeAccountId = 0;
            string TypeAccountAccount = "";
            bool ND = false;

            try
            {
                var NewInvoice = _PPInvoiceRepository.GetSingle(a => a.Id == Id, i => i.ValueTaxes, i=> i.Provider.SAT_TaxRegime);
                var Provider = _ProviderRepository.GetSingle(a => a.Id == NewInvoice.Cat_ProviderId_FK, i => i.SAT_TaxRegime);
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Rate * NewInvoice.Amount;
                decimal Retention = NewInvoice.Rate * NewInvoice.Retention;
                string Concept = "Factura Proveedor: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;
                bool Gastos = false;
                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                _Helpers._UUID = NewInvoice.UUID == null ? "" : NewInvoice.UUID;
                _Helpers._REFERENCE = NewInvoice.InvoiceFolio;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PolicyTemplateCode += NewInvoice.Cat_CurrencyId_FK == 1 ? "-1" : "-2";

                if (NewInvoice.Pedimento)
                {
                    PolicyTemplateCode += "P";
                }
                else
                if (NewInvoice.Provider.Account_Expense != null && NewInvoice.Complement)
                {
                    Gastos = true;
                    PolicyTemplateCode += "G";
                }

                if (NewInvoice.PPTaxs.Count() > 0)
                {
                    Ammount = Ammount - NewInvoice.PPTaxs.Where(a => a.IVA).Sum(s => s.Total * s.PPInvoice.Rate) + NewInvoice.PPTaxs.Where(a => a.Retention).Sum(s => s.Total * s.PPInvoice.Rate); 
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
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);


                if (!Gastos)
                {
                    
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountId_FK);

                    int Com_AccountUSDId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccountUSD = _Helpers.GetAccountString(Com_AccountUSDId);

                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                    if (NewInvoice.Cat_CurrencyId_FK == 2)
                    {
                        if (NewInvoice.Provider.Cat_AccountUSDId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountUSD.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountUSDId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }
                    else if (NewInvoice.Cat_CurrencyId_FK == 3)
                    {
                        if (NewInvoice.Provider.Cat_Account_EURId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountEUR.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_EURId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Account = ComplementAccountEUR;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountEUR).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                }
                else
                {
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountId_FK);
                    string ExpenseAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_Expense_Id_FK.Value);


                    int Com_AccountUSDId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccountUSD = _Helpers.GetAccountString(Com_AccountUSDId);

                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);

                    if (NewInvoice.Cat_CurrencyId_FK == 2)
                    {
                        if (NewInvoice.Provider.Cat_AccountUSDId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountUSD.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountUSDId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }
                    else if (NewInvoice.Cat_CurrencyId_FK == 3)
                    {
                        if (NewInvoice.Provider.Cat_Account_EURId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountEUR.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_EURId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Account = ComplementAccountEUR;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountEUR).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }

                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 6).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;

                    if (NewInvoice.Cat_TypeInvoiceId_FK != null)
                    {
                        switch (NewInvoice.Cat_TypeInvoiceId_FK.Value)
                        {
                            case 1://Producto 
                                break;
                            case 2: //Gastos de importación
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 45).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 3://Fletes con retención
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 46).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 4://Honorarios aduanales
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 47).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 5://Almacenaje
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 48).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 6://Pedimento 
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 53).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 7://Anticipo 
                                break;
                            case 8://Nota de credito 
                                break;
                            case 9://Otro 
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ExpenseAccount;
                                break;
                            case 10://Fletes sin retención 
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 49).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 11://Demoras (Estadias)
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 50).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 12://Honorarios PF
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 52).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 13://Honorarios PM
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 51).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 14://Pago de derechos y aprovechamientos
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 54).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 15://Pago de derechos y aprovechamientos Extras
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 55).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 16://Demoras en Puerto
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 56).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 17://Muestreo
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 57).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 18://Comision Bancaria  en importacion
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 58).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 19://Limpieza del Contenedor
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 59).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 20://Maniobras de Vacio
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 60).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 21://Punto de Inspeccion
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 61).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 22://Reconocimiento aduanero
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 62).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 23://Reconocimiento aduanero
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 63).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 24://Almacenaje PO
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 48).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 25://servicio de maquila
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 64).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 28://Almacenaje y Servicios  Portuarios   
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 72).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 29://No deducible   
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 73).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                ND = true;
                                break;
                            case 31://Servicios Intercompanias   
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 78).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                 
                                break;
                            case 32://Servicio de custodia   
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 79).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;

                                break;
                            case 33://Servicios Intercompanias  105 
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 80).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;

                                break;
                            case 34://Servicios Intercompanias 111  
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 81).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;

                                break;
                            case 35://Servicios Intercompanias 107  
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 82).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;

                                break;
                            case 36://Servicios Logísticos Aduanales 107  
                                TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 83).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount; 
                                break;
                            default:
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ExpenseAccount;
                                break;
                        }
                    }
                }

                if (!ND)
                {
                    foreach (var iva in NewInvoice.PPTaxs.Where(w => w.IVA && w.Tasa != 0))
                    {
                        string polyceIVa = "220-IV";

                        if (iva.Tasa.ToString().Contains("16"))
                        {
                            polyceIVa += "16";
                        }
                        else
                        if (iva.Tasa.ToString().Contains("8"))
                        {
                            polyceIVa += "8";
                        }

                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceIVa);
                        PolicyTemplateGP.Ammount = NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) * NewInvoice.Rate;
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        {
                            Policy.PolicyItems.Add(i);
                        }
                        break;
                    }
                    foreach (var iva in NewInvoice.PPTaxs.Where(w => w.Retention))
                    {
                        string polyceRet = "220-R";

                        if (iva.Tasa.ToString().Contains("106"))
                        {
                            polyceRet += "106";
                            if (Provider.SAT_TaxRegime_FK == 9 || Provider.SAT_TaxRegime_FK == 19)
                            {
                                polyceRet += "-612";
                            }
                        }
                        else
                        if (iva.Tasa.ToString().Contains("10"))
                        {
                            polyceRet += "10";
                            if (Provider.SAT_TaxRegime_FK == 9 || Provider.SAT_TaxRegime_FK == 19)
                            {
                                polyceRet += "-612";
                            }
                        }
                        else
                        if (iva.Tasa.ToString().Contains("4"))
                            polyceRet += "4";
                        else
                        if (iva.Tasa.ToString().Contains("125"))
                            polyceRet += "125";

                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceRet);
                        PolicyTemplateGP.Ammount = iva.Total * NewInvoice.Rate;
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        {
                            Policy.PolicyItems.Add(i);
                        }
                    }
                    foreach (var item in Policy.PolicyItems)
                    {
                        item.Concept = Policy.Concept;
                        item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                    }
                }
                else
                { 
                    var ivas = NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) * NewInvoice.Rate;
                    var Retentions = NewInvoice.PPTaxs.Where(w => w.Retention).Sum(s => s.Total) * NewInvoice.Rate;
                    string ComplementAccount = "";

                    TypeAccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                        .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 73).Cat_AccountId_FK;
                    TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);

                    if (NewInvoice.PPTaxs.Any(w => w.IVA))
                    {
                        var PIE = Policy.PolicyItems.Where(w => w.Account == TypeAccountAccount).FirstOrDefault();
                        PolicyItem PI = new PolicyItem();
                        PI.Account = PIE.Account;
                        PI.Ammount = ivas;
                        PI.Concept = PIE.Concept;
                        PI.MovementType = PIE.MovementType;
                        Policy.PolicyItems.Add(PI);
                    }
                    foreach (var iva in NewInvoice.PPTaxs.Where(w => w.Retention))
                    {
                        string polyceRet = "220-R";

                        if (iva.Tasa.ToString().Contains("106"))
                        {
                            polyceRet += "106";

                            if (NewInvoice.Provider.SAT_TaxRegime.Code == "612")
                            { 
                                polyceRet += "-612"; 
                            }
                        }
                        else
                        if (iva.Tasa.ToString().Contains("10"))
                            polyceRet += "10";
                        else
                        if (iva.Tasa.ToString().Contains("4"))
                            polyceRet += "4";
                        else
                        if (iva.Tasa.ToString().Contains("125"))
                            polyceRet += "125";

                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceRet);
                        PolicyTemplateGP.Ammount = iva.Total * NewInvoice.Rate;
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        { 
                            Policy.PolicyItems.Add(i);
                        }
                    }

                    foreach (var item in Policy.PolicyItems)
                    { 
                        item.Concept = Policy.Concept;
                        if (item.Account != TypeAccountAccount && item.Account != ComplementAccount)
                        item.Ammount = Math.Round(item.Ammount + ivas - Retention, 2, MidpointRounding.ToEven);
                    }
                }
                Policy.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);
                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept; 
                }
                result = _Helpers.CreatePolicyWhitTemplate(NewInvoice.Cat_CompanyId_FK, Policy, Id);
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;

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

                _Helpers._UUID = NewInvoice.UUID;
                _Helpers._REFERENCE = NewInvoice.InvoiceFolio;
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                if (!NewInvoice.Provider.Foreign)
                {
                    Ammount = (Ammount + Retention) / (decimal)1.08;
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

                if (NewInvoice.Provider.AccountAA.Cat_Account_ParentId_FK != null)
                {
                    //Proveedor
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountAA.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_AA_Id_FK.Value);
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                }
                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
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
            int Sys_PolicyProcessTypeId_FK = 220;
            int Sys_PolicyProcessTypeRealId_FK = 224;
            try
            {
                var NewInvoice = _PPInvoiceRepository.GetSingle(a => a.Id == Id, i => i.ValueTaxes, i => i.Provider, i => i.CN_PPInvoice.Select(s=> s.PPInvoice));
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeRealId_FK, Id);

                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Rate * NewInvoice.Amount;
                decimal Retention = NewInvoice.Rate * NewInvoice.Retention;
                string Concept = "NC Proveedor: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;
                bool Gastos = false;
                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeRealId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                _Helpers._UUID = NewInvoice.UUID == null ? "" : NewInvoice.UUID;
                _Helpers._REFERENCE = NewInvoice.InvoiceFolio;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PolicyTemplateCode += NewInvoice.Cat_CurrencyId_FK == 1 ? "-1" : "-2";

                if (NewInvoice.Pedimento)
                {
                    PolicyTemplateCode += "P";
                }
                else
                if (NewInvoice.Provider.Account_Expense != null)
                {
                    Gastos = true;
                    PolicyTemplateCode += "G";
                }

                if (NewInvoice.PPTaxs.Count() > 0)
                {
                    Ammount = Ammount - NewInvoice.PPTaxs.Where(a => a.IVA).Sum(s => s.Total) + NewInvoice.PPTaxs.Where(a => a.Retention).Sum(s => s.Total);
                }

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeRealId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeRealId_FK;
                Policy.OriginalDate = NewInvoice.InvoiceDate;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                Policy.ExchangeRate = NewInvoice.Rate;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);
                if (!Gastos)
                {
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountId_FK);

                    int Com_AccountUSDId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccountUSD = _Helpers.GetAccountString(Com_AccountUSDId);

                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);

                    if (NewInvoice.Cat_CurrencyId_FK == 2)
                    {
                        if (NewInvoice.Provider.Cat_AccountUSDId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountUSD.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountUSDId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }
                    else if (NewInvoice.Cat_CurrencyId_FK == 3)
                    {
                        if (NewInvoice.Provider.Cat_Account_EURId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountEUR.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_EURId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Account = ComplementAccountEUR;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountEUR).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }

                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                }
                else
                {
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountId_FK);
                    string ExpenseAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_Expense_Id_FK.Value);


                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 6).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);


                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = Ammount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ExpenseAccount;

                    int Com_AccountUSDId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccountUSD = _Helpers.GetAccountString(Com_AccountUSDId);

                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);

                    if (NewInvoice.Cat_CurrencyId_FK == 2)
                    {
                        if (NewInvoice.Provider.Cat_AccountUSDId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountUSD.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountUSDId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }
                    else if (NewInvoice.Cat_CurrencyId_FK == 3)
                    {
                        if (NewInvoice.Provider.Cat_Account_EURId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountEUR.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_EURId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Account = ComplementAccountEUR;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountEUR).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }

                    if (Policy.PolicyItems.Any(a => a.Account == ParentAccount))
                    {
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                    }
                }
                foreach (var iva in NewInvoice.PPTaxs.Where(w => w.IVA && w.Tasa != 0))
                {
                    string polyceIVa = "220-IV";

                    if (iva.Tasa.ToString().Contains("16"))
                        polyceIVa += "16";
                    else
                    if (iva.Tasa.ToString().Contains("8"))
                        polyceIVa += "8";

                    PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceIVa);
                    PolicyTemplateGP.Ammount = NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) * NewInvoice.Rate;
                    var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                    foreach (var i in Item)
                    {
                        Policy.PolicyItems.Add(i);
                    }
                    break;
                }
                foreach (var iva in NewInvoice.PPTaxs.Where(w => w.Retention))
                {
                    string polyceRet = "220-R";

                    if (iva.Tasa.ToString().Contains("106"))
                    {
                        polyceRet += "106";
                        if (NewInvoice.Provider.SAT_TaxRegime.Code == "612")
                        {
                            polyceRet += "-612";
                        }
                    }
                    else
                    if (iva.Tasa.ToString().Contains("10"))
                        polyceRet += "10";
                    else
                    if (iva.Tasa.ToString().Contains("4"))
                        polyceRet += "4";
                    else
                    if (iva.Tasa.ToString().Contains("125"))
                        polyceRet += "125";

                    PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceRet);
                    PolicyTemplateGP.Ammount = iva.Total * NewInvoice.Rate;
                    var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                    foreach (var i in Item)
                    {
                        Policy.PolicyItems.Add(i);
                    }
                }
                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                }
                Policy.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);
                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                    item.MovementType = item.MovementType == 1 ? 2 : 1;
                }

                if (NewInvoice.Cat_TypeInvoiceId_FK == 27)
                { 
                    if (NewInvoice.Cat_CurrencyId_FK == 3)
                    {
                        decimal ValorOriginal = NewInvoice.Amount * NewInvoice.CN_PPInvoice.Where(w=> w.PPInvoice.Cat_TypeInvoiceId_FK==26).FirstOrDefault().PPInvoice.Rate;
                        decimal MontoANT = NewInvoice.Amount;
                        PolicyItem NPANT1 = Policy.PolicyItems.FirstOrDefault();
                        PolicyItem NPANT = new PolicyItem();
                        Policy.PolicyItems.Remove(NPANT1);
                        string AccountANT = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountANTEURId_FK.Value);
                        NPANT.Account = AccountANT;
                        NPANT.Ammount = MontoANT;
                        NPANT.Concept = NPANT1.Concept;
                        NPANT.MovementType = 2;
                        Policy.PolicyItems.Add(NPANT);
                        int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 65).Cat_AccountId_FK;
                        string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                        PolicyItem NPEUR = new PolicyItem();
                        NPEUR.Account = ComplementAccountEUR;
                        NPEUR.Concept = NPANT1.Concept;
                        NPEUR.Ammount = ValorOriginal - MontoANT;
                        NPEUR.MovementType = 2;
                        Policy.PolicyItems.Add(NPEUR);
                    }
                    else if (NewInvoice.Cat_CurrencyId_FK == 2)
                    {
                        decimal ValorOriginal = NewInvoice.Amount * NewInvoice.CN_PPInvoice.Where(w => w.PPInvoice.Cat_TypeInvoiceId_FK == 26).FirstOrDefault().PPInvoice.Rate;
                        decimal MontoANT = NewInvoice.Amount;
                        PolicyItem NPANT1 = Policy.PolicyItems.FirstOrDefault();
                        PolicyItem NPANT = new PolicyItem();
                        Policy.PolicyItems.Remove(NPANT1);
                        string AccountANT = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountANTUSAId_FK.Value);
                        NPANT.Account = AccountANT;
                        NPANT.Ammount = MontoANT;
                        NPANT.Concept = NPANT1.Concept;
                        NPANT.MovementType = 2;
                        Policy.PolicyItems.Add(NPANT);
                        int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 66).Cat_AccountId_FK;
                        string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                        PolicyItem NPEUR = new PolicyItem();
                        NPEUR.Account = ComplementAccountEUR;
                        NPEUR.Concept = NPANT1.Concept;
                        NPEUR.Ammount = ValorOriginal - MontoANT;
                        NPEUR.MovementType = 2;
                        Policy.PolicyItems.Add(NPEUR);

                        int Com_AccountUSDId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                        string ComplementAccountUSD = _Helpers.GetAccountString(Com_AccountUSDId);

                        Policy.PolicyItems.Where(w => w.Account == ComplementAccountUSD).FirstOrDefault().Ammount = ValorOriginal - MontoANT; 
                    } 
                }
                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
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

                #region periodo
                var Company = _CompanyRepository.GetSingle(s => s.Id == Invoice.Cat_CompanyId_FK, i => i.CompanySystemAlteration);
                bool PeriodoOpen = Company.CompanySystemAlteration.PeriodMonth == 0 ? false : true;
                DateTime DatePolice = DateTime.Now;

                if (PeriodoOpen && Invoice.InvoiceDate.Value.Month != DatePolice.Month)
                    DatePolice = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1);
                #endregion

                SyncPOL Pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id && Lasproccess.Contains(s.Sys_PolicyProcessTypeId_FK));
                result = _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación" + Pol.Concept, DatePolice);


                Pol = _SyncPOLRepository.GetSingle(s => s.ReferenceId == Id &&  s.Sys_PolicyProcessTypeId_FK== 227);
                if (Pol != null)
                {
                    result = _Helpers.CancelPolicy(Pol, 228, "Cancelación" + Pol.Concept, DatePolice);
                }

                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de reclasificación de factura Proveedor
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy227(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 227;
            try
            {
                var NewInvoice = _PPInvoiceRepository.GetSingle(a => a.Id == Id);
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Amount;
                string Concept = "Reclasificacion Factura: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                _Helpers._UUID = NewInvoice.UUID;
                _Helpers._REFERENCE = NewInvoice.InvoiceFolio;
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString() + "-" + NewInvoice.Cat_CurrencyId_FK;
                  
                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = DateTime.Now;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = NewInvoice.Rate;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);

                if (NewInvoice.Provider.AccountAA.Cat_Account_ParentId_FK != null)
                {
                    //Proveedor
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountAA.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_AA_Id_FK.Value);
                    Policy.PolicyItems.Single(s => s.MovementType == 2).Account = CustummerAccount;
                }

                SyncPOL PI = _SyncPOLRepository.GetSingle(s => s.Sys_PolicyProcessTypeId_FK == 220 && s.ReferenceId == NewInvoice.Id, i => i.SyncPOLDetail);

                if (!PI.SyncPOLDetail.Any(a => a.DETCTACODIGO == "2011226"))
                {
                    Policy.PolicyItems.Single(s => s.MovementType == 1).Account = PI.SyncPOLDetail.Where(w=> w.CargoAbono == 2).FirstOrDefault().DETCTACODIGO;
                }
                 
                if (NewInvoice.Cat_CurrencyId_FK == 2)
                {
                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);

                    PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                    PolicyItem NewItem = new PolicyItem();
                    NewItem.Ammount1 = (NewInvoice.Amount * NewInvoice.Rate)- NewInvoice.Amount;
                    NewItem.Ammount2 = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem.MovementType = 1;
                    NewItem.Account = ComplementAccount;
                    NewItem.Concept = Ejm.Concept;
                    NewItem.Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem.DETREFERENCIA = NewInvoice.InvoiceFolio;
                    Policy.PolicyItems.Add(NewItem);

                    PolicyItem NewItem2 = new PolicyItem();
                    NewItem2.Ammount1 = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem2.Ammount2 = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem2.MovementType = 2;
                    NewItem2.Account = ComplementAccount;
                    NewItem2.Concept = Ejm.Concept;
                    NewItem2.Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem2.DETREFERENCIA = NewInvoice.InvoiceFolio;
                    Policy.PolicyItems.Add(NewItem2);

                }
                if (NewInvoice.Cat_CurrencyId_FK == 3)
                {
                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);

                    PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                    PolicyItem NewItem = new PolicyItem();
                    NewItem.Ammount1 = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem.Ammount2 = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem.MovementType = 1;
                    NewItem.Account = ComplementAccount;
                    NewItem.Concept = Ejm.Concept;
                    NewItem.Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem.DETREFERENCIA = NewInvoice.InvoiceFolio;
                    Policy.PolicyItems.Add(NewItem);

                    PolicyItem NewItem2 = new PolicyItem();
                    NewItem2.Ammount1 = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem2.Ammount2 = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem2.MovementType = 2;
                    NewItem2.Account = ComplementAccount;
                    NewItem2.Concept = Ejm.Concept;
                    NewItem2.Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    NewItem2.DETREFERENCIA = NewInvoice.InvoiceFolio;
                    Policy.PolicyItems.Add(NewItem2);
                }



                //foreach (var iva in NewInvoice.PPTaxs.Where(w => w.IVA && w.Tasa != 0))
                //{
                //    if (!PI.SyncPOLDetail.Any(a => a.DETCTACODIGO == "1080005"))
                //    {
                //        string polyceIVa = "227-IV";
                //        if (iva.Tasa.ToString().Contains("16"))
                //        {
                //            polyceIVa += "16";
                //        }
                //        else
                //        if (iva.Tasa.ToString().Contains("8"))
                //        {
                //            polyceIVa += "8";
                //        }
                //        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceIVa);
                //        PolicyTemplateGP.Ammount = iva.Total * NewInvoice.Rate;
                //        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                //        foreach (var i in Item)
                //        { 
                //            Policy.PolicyItems.Add(i);
                //        }
                //    }
                //}
                //foreach (var iva in NewInvoice.PPTaxs.Where(w => w.Retention))
                //{
                //    if (!PI.SyncPOLDetail.Any(a => a.DETCTACODIGO == "2030017"))
                //    {
                //        string polyceRet = "227-R";

                //        if (iva.Tasa.ToString().Contains("4"))
                //            polyceRet += "4";

                //        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceRet);
                //        PolicyTemplateGP.Ammount = iva.Total * NewInvoice.Rate;
                //        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                //        foreach (var i in Item)
                //        {
                //            Policy.PolicyItems.Add(i);
                //        }
                //    }

                //}

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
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
                decimal Withdraw = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal Retention = NewBT.Bank.Currency.ExchangeRate == 1 ? NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.Retention).Sum(sr => sr.Total)) : NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.Retention).Sum(sr => sr.Total)) * NewBT.ExchangeRate.Value;

                string Concept = "CxP: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                bool RetentionVal = false;
                bool IVA16 = false;
                bool IVA8 = false;
                bool Advance = false;
                decimal ValorOriginal = 0;

                foreach (var fac in NewBT.PPTransactionInvoice)
                {

                    if (NewBT.PPTransactionInvoice.Any(a => a.PPInvoice.Third_Parties == false && a.PPInvoice.PPTaxs.Any(R => R.Retention && R.Tasa.ToString().Contains("4"))))
                        RetentionVal = true;

                    if (NewBT.PPTransactionInvoice.Any(a => a.PPInvoice.Third_Parties==false && a.PPInvoice.PPTaxs.Any(R => R.IVA && R.Tasa.ToString().Contains("16"))))
                        IVA16 = true;

                    if (NewBT.PPTransactionInvoice.Any(a => a.PPInvoice.Third_Parties == false && a.PPInvoice.PPTaxs.Any(R => R.IVA && R.Tasa.ToString().Contains("8"))))
                        IVA8 = true;

                    ValorOriginal += fac.Amount * fac.PPInvoice.Rate;
                }

                Advance = NewBT.PPTransactionInvoice.Any(a => a.PPInvoice.Cat_TypeInvoiceId_FK == 26);

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;
                Provider Prov = _ProviderRepository.GetSingle(s => s.Id == NewInvoice.Cat_ProviderId_FK
                , i => i.AccountANT
                , i => i.Account
                , i => i.AccountEUR
                , i => i.AccountUSD);

                Bank BK = NewBT.Bank;
                #region seleccionamos la plantilla 
                Policy Policy = new Policy();
                PolicyTemplate PolicyTemplate = new PolicyTemplate();
                if (BK.Cat_CurrencyId_FK == 2)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    if (IVA16)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "IV16";
                    }
                    if (IVA8)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "IV8";
                    }
                    if (RetentionVal)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "R";
                    }

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente
                    string ParentAccount = _Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);
                    if (NewInvoice.Provider.Cat_AccountUSDId_FK != null)
                    {
                        ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountUSD.Cat_Account_ParentId_FK.Value);
                        CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountUSDId_FK.Value);
                    }
                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Withdraw;

                    if (Advance)
                    {
                        if (Prov.AccountANT != null)
                        {
                            string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountANTUSAId_FK.Value);
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                            CustummerAccount = AccountANT;
                        }
                        int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 66).Cat_AccountId_FK;
                        string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;
                    }

                    //Banco 
                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                    int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                    string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Withdraw - NewBT.Withdraw;

                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;
                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else if (BK.Cat_CurrencyId_FK == 3)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    if (IVA16)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "IV16";
                    }
                    if (IVA8)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "IV8";
                    }

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente
                    string ParentAccount = _Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);
                    if (NewInvoice.Provider.Cat_Account_EURId_FK != null)
                    {
                        ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountEUR.Cat_Account_ParentId_FK.Value);
                        CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_EURId_FK.Value);
                    }
                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Withdraw;
                    if (!Advance)
                    {
                        int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                        string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;
                    }
                    else
                    {
                        if (Prov.AccountANTEUR != null )
                        {
                            string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountANTEURId_FK.Value);
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                            CustummerAccount = AccountANT;
                        }
                        int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 65).Cat_AccountId_FK;
                        string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;
                    }

                    //Banco 
                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);

                    int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                    string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Withdraw - NewBT.Withdraw;


                    int Com_AccountBKEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 40).Cat_AccountId_FK;
                    string ComplementAccountBKEUR = _Helpers.GetAccountString(Com_AccountBKEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Account = ComplementAccountBKEUR;

                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;

                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-1";

                    if (Advance)
                    {
                        PolicyTemplateCode = PolicyTemplateCode + "A";
                    }
                    else
                    {
                        if (RetentionVal)
                        {
                            PolicyTemplateCode = PolicyTemplateCode + "R";
                            if (IVA8)
                            {
                                PolicyTemplateCode = PolicyTemplateCode + "8";
                            }
                        }
                        else
                        {
                            if (IVA16)
                            {
                                PolicyTemplateCode = PolicyTemplateCode + "IV16";
                            }
                            else
                            if (IVA8)
                            {
                                PolicyTemplateCode = PolicyTemplateCode + "IV8";
                            }
                        }
                    }

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    _Helpers._PolicyDate = NewBT.Date_Bank.Value;

                    string ParentAccount = _Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);

                    if (Advance)
                    {
                        ParentAccount = _Helpers.GetAccountString(Prov.AccountANT.Cat_Account_ParentId_FK.Value);
                        CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountANTId_FK.Value);
                    }

                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Withdraw;

                    if (Policy.PolicyItems.Any(s => s.Account == ParentAccount))
                    {
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;

                        int count = 0;
                        foreach (var I in NewBT.PPTransactionInvoice)
                        {
                            decimal AmmountFac = 0;
                            decimal FacNC = 0;
                            if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                            {
                                foreach (var NC in I.PPInvoice.INV_PPInvoice)
                                {
                                    if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                    {
                                        FacNC += NC.CN_PPInvoice.Amount;
                                    }
                                }
                            }
                            AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                            if (count == 0)
                            {
                                Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                                Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                                NewItem.Ammount = AmmountFac;

                                NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                                Policy.PolicyItems.Add(NewItem);
                            }
                            count++;
                        }
                    }

                }
                #endregion

                DateTime LimitDate = new DateTime(2024, 10, 1);
                #region IVA 

                if (NewBT.PPTransactionInvoice.Any(a => a.PPInvoice.PPTaxs.Count > 0))
                {
                    int count = 0;
                    foreach (var ppinc in NewBT.PPTransactionInvoice)
                    {
                        if (ppinc.PPInvoice.Third_Parties == true && ppinc.PPInvoice.Created_Date < LimitDate)
                        { }
                        else
                        {
                            decimal IVANC = 0;
                            if (ppinc.PPInvoice.INV_PPInvoice.Count() != 0)
                            {
                                foreach (var NC in ppinc.PPInvoice.INV_PPInvoice)
                                {
                                    if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                    {
                                        if (NC.CN_PPInvoice.PPTaxs.Any(a => a.IVA))
                                            IVANC += NC.CN_PPInvoice.PPTaxs.Where(a => a.IVA).Sum(st => st.Total);
                                    }
                                }
                            }
                            decimal IVa16 = ppinc.PPInvoice.PPTaxs.Where(a => a.IVA).Sum(st => st.Total) - IVANC;
                            decimal InvoiceRate = ppinc.PPInvoice.WinLostHistoryItem.Count == 0 ? ppinc.PPInvoice.Rate : ppinc.PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;

                            if (ppinc.PPInvoice.PPTaxs.Any(R => R.IVA && R.Tasa.ToString().Contains("16")))
                                IVA16 = true;
                            else
                                IVA16 = false;

                            if (ppinc.PPInvoice.PPTaxs.Any(R => R.IVA && R.Tasa.ToString().Contains("8")))
                                IVA8 = true;
                            else
                                IVA8 = false;

                            if (IVA16 && IVa16 != 0)
                            {
                                if (count == 0)
                                {
                                    Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault()
                                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 14).Account;
                                    string PAGADO = _Helpers.GetAccountString(PAGADO_A.Id);
                                    if (Policy.PolicyItems.Any(s => s.Account == PAGADO))
                                    {
                                        Policy.PolicyItems.Single(s => s.Account == PAGADO).Ammount = IVa16 * NewBT.ExchangeRate.Value;
                                        Policy.PolicyItems.Single(s => s.Account == PAGADO).DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                    }
                                    else
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = 0;
                                        NewItem.Ammount2 = 0;
                                        NewItem.MovementType = 1;
                                        NewItem.Account = PAGADO;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.ExchangeRate.Value;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);

                                    }
                                    Account ACREDITABLE_A = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault()
                                                            .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 17).Account;
                                    string ACREDITABLE = _Helpers.GetAccountString(ACREDITABLE_A.Id);

                                    if (Policy.PolicyItems.Any(s => s.Account == ACREDITABLE))
                                    {
                                        Policy.PolicyItems.Single(s => s.Account == ACREDITABLE).Ammount = IVa16 * InvoiceRate;
                                        Policy.PolicyItems.Single(s => s.Account == ACREDITABLE).DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                    }
                                    else
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = 0;
                                        NewItem.Ammount2 = 0;
                                        NewItem.MovementType = 2;
                                        NewItem.Account = ACREDITABLE;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.ExchangeRate.Value;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);

                                    }
                                }
                                else
                                {
                                    Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault()
                                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 14).Account;
                                    string PAGADO = _Helpers.GetAccountString(PAGADO_A.Id);
                                    if (Policy.PolicyItems.Any(s => s.Account == PAGADO))
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == PAGADO).FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = Ejm.Ammount1;
                                        NewItem.Ammount2 = Ejm.Ammount2;
                                        NewItem.MovementType = Ejm.MovementType;
                                        NewItem.Account = Ejm.Account;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.ExchangeRate.Value;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);
                                    }
                                    else
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = 0;
                                        NewItem.Ammount2 = 0;
                                        NewItem.MovementType = 1;
                                        NewItem.Account = PAGADO;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.ExchangeRate.Value;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);

                                    }

                                    Account ACREDITABLE_A = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault()
                                                           .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 17).Account;
                                    string ACREDITABLE = _Helpers.GetAccountString(ACREDITABLE_A.Id);

                                    if (Policy.PolicyItems.Any(s => s.Account == ACREDITABLE))
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == ACREDITABLE).FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = Ejm.Ammount1;
                                        NewItem.Ammount2 = Ejm.Ammount2;
                                        NewItem.MovementType = Ejm.MovementType;
                                        NewItem.Account = Ejm.Account;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * InvoiceRate;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);
                                    }
                                    else
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = 0;
                                        NewItem.Ammount2 = 0;
                                        NewItem.MovementType = 2;
                                        NewItem.Account = ACREDITABLE;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.ExchangeRate.Value;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);

                                    }
                                }
                                count++;
                            }
                            if (IVA8 && IVa16 != 0)
                            {
                                if (count == 0)
                                {
                                    Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault()
                                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 43).Account;
                                    string PAGADO = _Helpers.GetAccountString(PAGADO_A.Id);
                                    if (Policy.PolicyItems.Any(s => s.Account == PAGADO))
                                    {
                                        Policy.PolicyItems.Single(s => s.Account == PAGADO).Ammount = IVa16 * NewBT.ExchangeRate.Value;
                                    }
                                    else
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = 0;
                                        NewItem.Ammount2 = 0;
                                        NewItem.MovementType = 1;
                                        NewItem.Account = PAGADO;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.ExchangeRate.Value;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);

                                    }
                                    Account ACREDITABLE_A = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault()
                                                            .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 44).Account;
                                    string ACREDITABLE = _Helpers.GetAccountString(ACREDITABLE_A.Id);

                                    if (Policy.PolicyItems.Any(s => s.Account == ACREDITABLE))
                                    {
                                        Policy.PolicyItems.Single(s => s.Account == ACREDITABLE).Ammount = IVa16 * InvoiceRate;
                                    }
                                    else
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = 0;
                                        NewItem.Ammount2 = 0;
                                        NewItem.MovementType = 2;
                                        NewItem.Account = ACREDITABLE;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.ExchangeRate.Value;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);

                                    }
                                }
                                else
                                {
                                    Account PAGADO_A = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault()
                                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 43).Account;
                                    string PAGADO = _Helpers.GetAccountString(PAGADO_A.Id);
                                    if (Policy.PolicyItems.Any(s => s.Account == PAGADO))
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == PAGADO).FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = Ejm.Ammount1;
                                        NewItem.Ammount2 = Ejm.Ammount2;
                                        NewItem.MovementType = Ejm.MovementType;
                                        NewItem.Account = Ejm.Account;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.ExchangeRate.Value;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);
                                    }
                                    else
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = 0;
                                        NewItem.Ammount2 = 0;
                                        NewItem.MovementType = 1;
                                        NewItem.Account = PAGADO;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.ExchangeRate.Value;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);

                                    }

                                    Account ACREDITABLE_A = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault()
                                                           .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 44).Account;
                                    string ACREDITABLE = _Helpers.GetAccountString(ACREDITABLE_A.Id);

                                    if (Policy.PolicyItems.Any(s => s.Account == ACREDITABLE))
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.Where(s => s.Account == ACREDITABLE).FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = Ejm.Ammount1;
                                        NewItem.Ammount2 = Ejm.Ammount2;
                                        NewItem.MovementType = Ejm.MovementType;
                                        NewItem.Account = Ejm.Account;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * InvoiceRate;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);
                                    }
                                    else
                                    {
                                        PolicyItem Ejm = Policy.PolicyItems.FirstOrDefault();

                                        PolicyItem NewItem = new PolicyItem();
                                        NewItem.Ammount1 = 0;
                                        NewItem.Ammount2 = 0;
                                        NewItem.MovementType = 2;
                                        NewItem.Account = ACREDITABLE;
                                        NewItem.Concept = Ejm.Concept;
                                        NewItem.Ammount = IVa16 * NewBT.ExchangeRate.Value;

                                        NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        Policy.PolicyItems.Add(NewItem);

                                    }
                                }
                                count++;
                            }
                        }
                    }
                }

                if (NewBT.PPTransactionInvoice.Any(a => a.PPInvoice.PPTaxs.Count > 0 && a.PPInvoice.PPTaxs.Any(a2=> a2.Retention)))
                {
                    int count = 0;
                    foreach (var ppinc in NewBT.PPTransactionInvoice)
                    {
                        if (ppinc.PPInvoice.Third_Parties == true && ppinc.PPInvoice.Created_Date < LimitDate)
                        { }
                        else
                        {
                            decimal InvoiceRate = ppinc.PPInvoice.WinLostHistoryItem.Count == 0 ? ppinc.PPInvoice.Rate : ppinc.PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
                            decimal RetentionNC = 0;
                            if (ppinc.PPInvoice.INV_PPInvoice.Count() != 0)
                            {
                                foreach (var NC in ppinc.PPInvoice.INV_PPInvoice)
                                {
                                    if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                    {
                                        if (NC.CN_PPInvoice.PPTaxs.Any(a => a.Retention))
                                            RetentionNC += NC.CN_PPInvoice.PPTaxs.Where(a => a.Retention).Sum(st => st.Total);
                                    }
                                }
                            }

                            if (ppinc.PPInvoice.PPTaxs.Any(r => r.Retention))
                            {
                                decimal Retencion_Inv = ppinc.PPInvoice.PPTaxs.Where(a => a.Retention).Sum(st => st.Total) - RetentionNC;

                                foreach (var re in ppinc.PPInvoice.PPTaxs.Where(a => a.Retention))
                                {
                                    if (Retencion_Inv > re.Total)
                                        Retencion_Inv = re.Total;
                                    if (re.Tasa.ToString().Contains("4"))
                                    {
                                        int ReteAccounId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 38).Cat_AccountId_FK;
                                        string ReteAccount = _Helpers.GetAccountString(ReteAccounId);
                                        if (count == 0 && Policy.PolicyItems.Any(s => s.Account == ReteAccount))
                                        {
                                            Policy.PolicyItems.Single(s => s.Account == ReteAccount).Ammount = Retencion_Inv * NewBT.ExchangeRate.Value;
                                            Policy.PolicyItems.Single(s => s.Account == ReteAccount).DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;

                                            int ReteAccounPagoId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 42).Cat_AccountId_FK;
                                            string ReteAccountPago = _Helpers.GetAccountString(ReteAccounPagoId);
                                            Policy.PolicyItems.Single(s => s.Account == ReteAccountPago).Ammount = Retencion_Inv * InvoiceRate;
                                            Policy.PolicyItems.Single(s => s.Account == ReteAccountPago).DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                        }
                                        else
                                        {
                                            if (Policy.PolicyItems.Any(s => s.MovementType == 1))
                                            {
                                                PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                                                PolicyItem NewItem = new PolicyItem();
                                                NewItem.Ammount1 = Ejm.Ammount1;
                                                NewItem.Ammount2 = Ejm.Ammount2;
                                                NewItem.MovementType = Ejm.MovementType;
                                                NewItem.Account = ReteAccount;
                                                NewItem.Concept = Ejm.Concept;
                                                NewItem.Ammount = Retencion_Inv * NewBT.ExchangeRate.Value;

                                                NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                                Policy.PolicyItems.Add(NewItem);
                                            }

                                            int ReteAccounPagoId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 42).Cat_AccountId_FK;
                                            string ReteAccountPago = _Helpers.GetAccountString(ReteAccounPagoId);

                                            if (Policy.PolicyItems.Any(s => s.MovementType == 2))
                                            {
                                                PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();

                                                PolicyItem NewItem = new PolicyItem();
                                                NewItem.Ammount1 = Ejm.Ammount1;
                                                NewItem.Ammount2 = Ejm.Ammount2;
                                                NewItem.MovementType = Ejm.MovementType;
                                                NewItem.Account = ReteAccountPago;
                                                NewItem.Concept = Ejm.Concept;
                                                NewItem.Ammount = Retencion_Inv * InvoiceRate;

                                                NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                                Policy.PolicyItems.Add(NewItem);
                                            }
                                        }
                                    }
                                    if (re.Tasa.ToString().Contains("125"))
                                    {
                                        int ReteAccounId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 70).Cat_AccountId_FK;
                                        string ReteAccount = _Helpers.GetAccountString(ReteAccounId);
                                        if (Policy.PolicyItems.Any(s => s.MovementType == 1))
                                        {
                                            PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                                            PolicyItem NewItem = new PolicyItem();
                                            NewItem.Ammount1 = Ejm.Ammount1;
                                            NewItem.Ammount2 = Ejm.Ammount2;
                                            NewItem.MovementType = Ejm.MovementType;
                                            NewItem.Account = ReteAccount;
                                            NewItem.Concept = Ejm.Concept;
                                            NewItem.Ammount = Retencion_Inv * NewBT.ExchangeRate.Value;

                                            NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                            Policy.PolicyItems.Add(NewItem);
                                        }

                                        int ReteAccounPagoId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 71).Cat_AccountId_FK;
                                        string ReteAccountPago = _Helpers.GetAccountString(ReteAccounPagoId);

                                        if (Policy.PolicyItems.Any(s => s.MovementType == 2))
                                        {
                                            PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();

                                            PolicyItem NewItem = new PolicyItem();
                                            NewItem.Ammount1 = Ejm.Ammount1;
                                            NewItem.Ammount2 = Ejm.Ammount2;
                                            NewItem.MovementType = Ejm.MovementType;
                                            NewItem.Account = ReteAccountPago;
                                            NewItem.Concept = Ejm.Concept;
                                            NewItem.Ammount = Retencion_Inv * InvoiceRate;

                                            NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                            Policy.PolicyItems.Add(NewItem);
                                        }
                                    }
                                    if (re.Tasa.ToString().Contains("106"))
                                    {

                                        int ReteAccounId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 76).Cat_AccountId_FK;
                                  
                                        int ReteAccounPagoId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 77).Cat_AccountId_FK;

                                        if (re.PPInvoice.Provider.SAT_TaxRegime_FK == 9 || re.PPInvoice.Provider.SAT_TaxRegime_FK == 19)
                                        {
                                            ReteAccounId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 86).Cat_AccountId_FK;

                                            ReteAccounPagoId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 87).Cat_AccountId_FK;
                                        } 
                                        string ReteAccount = _Helpers.GetAccountString(ReteAccounId); 
                                        string ReteAccountPago = _Helpers.GetAccountString(ReteAccounPagoId);

                                        if (Policy.PolicyItems.Any(s => s.MovementType == 1))
                                        {
                                            PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                                            PolicyItem NewItem = new PolicyItem();
                                            NewItem.Ammount1 = Ejm.Ammount1;
                                            NewItem.Ammount2 = Ejm.Ammount2;
                                            NewItem.MovementType = Ejm.MovementType;
                                            NewItem.Account = ReteAccount;
                                            NewItem.Concept = Ejm.Concept;
                                            NewItem.Ammount = Retencion_Inv * NewBT.ExchangeRate.Value;

                                            NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                            Policy.PolicyItems.Add(NewItem);
                                        }

                                        if (Policy.PolicyItems.Any(s => s.MovementType == 2))
                                        {
                                            PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();

                                            PolicyItem NewItem = new PolicyItem();
                                            NewItem.Ammount1 = Ejm.Ammount1;
                                            NewItem.Ammount2 = Ejm.Ammount2;
                                            NewItem.MovementType = Ejm.MovementType;
                                            NewItem.Account = ReteAccountPago;
                                            NewItem.Concept = Ejm.Concept;
                                            NewItem.Ammount = Retencion_Inv * InvoiceRate;

                                            NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                            Policy.PolicyItems.Add(NewItem);
                                        }
                                    }
                                    else
                                    if (re.Tasa.ToString().Contains("10"))
                                    {

                                        int ReteAccounId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 74).Cat_AccountId_FK;

                                        int ReteAccounPagoId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 75).Cat_AccountId_FK;


                                        if (re.PPInvoice.Provider.SAT_TaxRegime_FK == 9 || re.PPInvoice.Provider.SAT_TaxRegime_FK == 19)
                                        {
                                              ReteAccounId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 84).Cat_AccountId_FK;

                                              ReteAccounPagoId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 85).Cat_AccountId_FK;
                                        }
                                        string ReteAccountPago = _Helpers.GetAccountString(ReteAccounPagoId);
                                        string ReteAccount = _Helpers.GetAccountString(ReteAccounId);
                                        if (Policy.PolicyItems.Any(s => s.MovementType == 1))
                                        {
                                            PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();

                                            PolicyItem NewItem = new PolicyItem();
                                            NewItem.Ammount1 = Ejm.Ammount1;
                                            NewItem.Ammount2 = Ejm.Ammount2;
                                            NewItem.MovementType = Ejm.MovementType;
                                            NewItem.Account = ReteAccount;
                                            NewItem.Concept = Ejm.Concept;
                                            NewItem.Ammount = Retencion_Inv * NewBT.ExchangeRate.Value;

                                            NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                            Policy.PolicyItems.Add(NewItem);
                                        }

                                        if (Policy.PolicyItems.Any(s => s.MovementType == 2))
                                        {
                                            PolicyItem Ejm = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();

                                            PolicyItem NewItem = new PolicyItem();
                                            NewItem.Ammount1 = Ejm.Ammount1;
                                            NewItem.Ammount2 = Ejm.Ammount2;
                                            NewItem.MovementType = Ejm.MovementType;
                                            NewItem.Account = ReteAccountPago;
                                            NewItem.Concept = Ejm.Concept;
                                            NewItem.Ammount = Retencion_Inv * InvoiceRate;

                                            NewItem.DETREFERENCIA = ppinc.PPInvoice.InvoiceFolio;
                                            Policy.PolicyItems.Add(NewItem);
                                        }
                                    }
                                }
                                count++;

                            }
                        }
                    }
                }

                #endregion

                #region Ganacia Y Perdida 
                if (BK.Cat_CurrencyId_FK != 1)
                {
                  

                    string iWinLoss = "510";
                    decimal GananciaPerdida = Policy.PolicyItems.Where(s => s.MovementType == 2).Sum(sm => sm.Ammount) - Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (GananciaPerdida != 0)
                    {
                        if (GananciaPerdida < 0)
                        {
                            GananciaPerdida = GananciaPerdida * -1;
                            iWinLoss = iWinLoss + "-2";
                        }
                        else
                        {
                            iWinLoss = iWinLoss + "-1";
                        }

                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(iWinLoss);
                        PolicyTemplateGP.Ammount = GananciaPerdida;
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        {
                            Policy.PolicyItems.Add(i);
                        }
                    }
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                }
                #endregion

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                }
                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

                if (result == 0)
                    return result;
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;
        }

        /// <summary>
        /// Poliza de CXP ANTICIPOS
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy231(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 231;
            int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
            try
            {

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice.Provider));
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal Withdraw = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal ValorOriginal = 0;

                foreach (var fac in NewBT.PPTransactionInvoice)
                {  
                    ValorOriginal += fac.Amount * fac.PPInvoice.Rate;
                }
                string Concept = "CxP ANT: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                string PolicyTemplateCode ="230";
                PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;
                Provider Prov = NewInvoice.Provider;
                Bank BK = NewBT.Bank;
                #region seleccionamos la plantilla 
                Policy Policy = new Policy();
                PolicyTemplate PolicyTemplate = new PolicyTemplate();

                if (BK.Cat_CurrencyId_FK == 2)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";
                      
                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente 
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);
                    
                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Withdraw;

                    if (Prov.AccountANT != null)
                    {
                        string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountANTUSAId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                        CustummerAccount = AccountANT;
                    }
                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 66).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;

                    //Banco 
                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                    int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                    string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Withdraw - NewBT.Withdraw;

                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;
                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else if (BK.Cat_CurrencyId_FK == 3)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";
                     
                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente
                    string ParentAccount = _Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);

                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Withdraw;

                    if (Prov.AccountANTEUR != null)
                    {
                        string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountANTEURId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                        CustummerAccount = AccountANT;
                    }
                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 65).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;

                    //Banco 
                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);

                    int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                    string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Withdraw - NewBT.Withdraw;


                    int Com_AccountBKEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 40).Cat_AccountId_FK;
                    string ComplementAccountBKEUR = _Helpers.GetAccountString(Com_AccountBKEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Account = ComplementAccountBKEUR;

                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;

                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-1A";  

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    _Helpers._PolicyDate = NewBT.Date_Bank.Value;

                    string ParentAccount = _Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);

                    ParentAccount = _Helpers.GetAccountString(Prov.AccountANT.Cat_Account_ParentId_FK.Value);
                    CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountANTId_FK.Value);

                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Withdraw;

                    if (Policy.PolicyItems.Any(s => s.Account == ParentAccount))
                    {
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;

                        int count = 0;
                        foreach (var I in NewBT.PPTransactionInvoice)
                        {
                            decimal AmmountFac = 0;
                            decimal FacNC = 0;
                            if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                            {
                                foreach (var NC in I.PPInvoice.INV_PPInvoice)
                                {
                                    if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                    {
                                        FacNC += NC.CN_PPInvoice.Amount;
                                    }
                                }
                            }
                            AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                            if (count == 0)
                            {
                                Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                                Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                                NewItem.Ammount = AmmountFac;

                                NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                                Policy.PolicyItems.Add(NewItem);
                            }
                            count++;
                        }
                    } 

                } 
                if (BK.Cat_CurrencyId_FK != 1)
                {  
                    string iWinLoss = "510";
                    decimal GananciaPerdida = Policy.PolicyItems.Where(s => s.MovementType == 2).Sum(sm => sm.Ammount) - Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (GananciaPerdida != 0)
                    {
                        if (GananciaPerdida < 0)
                        {
                            GananciaPerdida = GananciaPerdida * -1;
                            iWinLoss = iWinLoss + "-2";
                        }
                        else
                        {
                            iWinLoss = iWinLoss + "-1";
                        }

                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(iWinLoss);
                        PolicyTemplateGP.Ammount = GananciaPerdida;
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        {
                            Policy.PolicyItems.Add(i);
                        }
                    }
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                } 

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                }
                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id); 
                if (result == 0)
                    return result;
                #endregion
            }
            catch
            { }

            return result;
        }
        /// <summary>
        /// Poliza de CXP GARANTIA
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy232(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 232;
            int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
            try
            {

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal Withdraw = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal ValorOriginal = 0;

                foreach (var fac in NewBT.PPTransactionInvoice)
                {
                    ValorOriginal += fac.Amount * fac.PPInvoice.Rate;
                }

                string Concept = "CxP GAR: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                string PolicyTemplateCode = "230";
                PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;
                Provider Prov = NewInvoice.Provider;
                Bank BK = NewBT.Bank; 
                Policy Policy = new Policy();
                PolicyTemplate PolicyTemplate = new PolicyTemplate();

                if (BK.Cat_CurrencyId_FK == 2)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente 
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);

                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Withdraw;

                    if (Prov.AccountWARUSA != null)
                    {
                        string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountWARUSAId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                        CustummerAccount = AccountANT;
                    }
                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 66).Cat_AccountId_FK;
                    string ComplementAccountEUR = "1302999";
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;

                    //Banco 
                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                    int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                    string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Withdraw - NewBT.Withdraw;
                     

                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;
                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else if (BK.Cat_CurrencyId_FK == 3)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente
                    string ParentAccount = _Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);

                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Withdraw;

                    if (Prov.AccountWAREUR != null)
                    {
                        string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountWAREURId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                        CustummerAccount = AccountANT;
                    }
                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 65).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;

                    //Banco 
                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);

                    int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                    string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Withdraw;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Withdraw - NewBT.Withdraw;


                    int Com_AccountBKEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 40).Cat_AccountId_FK;
                    string ComplementAccountBKEUR = _Helpers.GetAccountString(Com_AccountBKEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Account = ComplementAccountBKEUR;

                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;

                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else
                {
                    PolicyTemplateCode = "232-1";

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                    Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    _Helpers._PolicyDate = NewBT.Date_Bank.Value;

                    string ParentAccount = _Helpers.GetAccountString(Prov.AccountWAR.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountWARId_FK.Value);

                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Withdraw;


                    Policy.PolicyItems.Single(s => s.MovementType == 1).Account = CustummerAccount;


                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;

                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }

                if (BK.Cat_CurrencyId_FK != 1)
                {
                    string iWinLoss = "510";
                    decimal GananciaPerdida = Policy.PolicyItems.Where(s => s.MovementType == 2).Sum(sm => sm.Ammount) - Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (GananciaPerdida != 0)
                    {
                        if (GananciaPerdida < 0)
                        {
                            GananciaPerdida = GananciaPerdida * -1;
                            iWinLoss = iWinLoss + "-2";
                        }
                        else
                        {
                            iWinLoss = iWinLoss + "-1";
                        }

                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(iWinLoss);
                        PolicyTemplateGP.Ammount = GananciaPerdida;
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        {
                            Policy.PolicyItems.Add(i);
                        }
                    }
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                }

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                }

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

                if (result == 0)
                    return result;
            }
            catch
            { }

            return result;
        }

        /// <summary>
        /// Poliza de CXP ANTICIPOS
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy233(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 230;
            int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
            try
            {

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionDevolution.Select(s => s.PPInvoice));
                if (NewBT == null)
                    return _Helpers.RecordNotFound(233, Id);

                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal Withdraw = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value; 
                decimal ValorOriginal = 0; 

                foreach (var fac in NewBT.PPTransactionDevolution)
                {
                    _Helpers._REFERENCE += fac.PPInvoice.InvoiceFolio + "";

                    ValorOriginal += NewBT.Deposit * fac.PPInvoice.Rate;
                }

                string Concept = "Devolución ANT: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionDevolution.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(233, Id, Company))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PPInvoice NewInvoice = NewBT.PPTransactionDevolution.FirstOrDefault().PPInvoice;
                Provider Prov = NewInvoice.Provider;
                Bank BK = NewBT.Bank;
                Policy Policy = new Policy();
                PolicyTemplate PolicyTemplate = new PolicyTemplate();
                string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);
                string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);

                string ParentAccount="";

                if (BK.Cat_CurrencyId_FK == 2)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = 233;
                    Policy.Sys_PolicyProcessTypeId_FK = 233;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente 

                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = NewBT.Deposit;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Deposit;

                    if (Prov.AccountANT != null)
                    {
                        string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountANTUSAId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                        CustummerAccount = AccountANT;
                    }
                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 66).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;

                    //Banco 
                    int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                    string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Deposit;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Withdraw - NewBT.Deposit;

                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;
                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else if (BK.Cat_CurrencyId_FK == 3)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = 233;
                    Policy.Sys_PolicyProcessTypeId_FK = 233;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente
                     ParentAccount = _Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);

                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = NewBT.Deposit;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Deposit;

                    if (Prov.AccountANTEUR != null)
                    {
                        string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountANTEURId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                        CustummerAccount = AccountANT;
                    }
                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 65).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;

                    //Banco 
                      BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);

                    int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                    string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Deposit;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Withdraw - NewBT.Deposit;


                    int Com_AccountBKEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 40).Cat_AccountId_FK;
                    string ComplementAccountBKEUR = _Helpers.GetAccountString(Com_AccountBKEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Account = ComplementAccountBKEUR;

                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;

                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-1A";

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = 233;
                    Policy.Sys_PolicyProcessTypeId_FK = 233;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    _Helpers._PolicyDate = NewBT.Date_Bank.Value;

                      ParentAccount = _Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                      CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);

                    ParentAccount = _Helpers.GetAccountString(Prov.AccountANT.Cat_Account_ParentId_FK.Value);
                    CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountANTId_FK.Value);

                      BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Deposit;

                    if (Policy.PolicyItems.Any(s => s.Account == ParentAccount))
                    {
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;

                        int count = 0;
                        foreach (var I in NewBT.PPTransactionInvoice)
                        {
                            decimal AmmountFac = 0;
                            decimal FacNC = 0;
                            if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                            {
                                foreach (var NC in I.PPInvoice.INV_PPInvoice)
                                {
                                    if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                    {
                                        FacNC += NC.CN_PPInvoice.Amount;
                                    }
                                }
                            }
                            AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                            if (count == 0)
                            {
                                Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                                Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                                NewItem.Ammount = AmmountFac;

                                NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                                Policy.PolicyItems.Add(NewItem);
                            }
                            count++;
                        }
                    }

                }

                #region seleccionamos la plantilla  
                if (BK.Cat_CurrencyId_FK != 1)
                {
                    string iWinLoss = "510";
                    decimal GananciaPerdida = Policy.PolicyItems.Where(s => s.MovementType == 2).Sum(sm => sm.Ammount) - Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (GananciaPerdida != 0)
                    {
                        if (GananciaPerdida < 0)
                        {
                            GananciaPerdida = GananciaPerdida * -1;
                            iWinLoss = iWinLoss + "-1";
                        }
                        else
                        {
                            iWinLoss = iWinLoss + "-2";
                        }

                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(iWinLoss);
                        PolicyTemplateGP.Ammount = GananciaPerdida;
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        { 
                            i.MovementType = i.MovementType == 1 ? 2 : 1;
                            Policy.PolicyItems.Add(i);
                        }
                    }
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                }
                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                    item.MovementType = item.MovementType == 1 ? 2 : 1;
                }
                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

                if (result == 0)
                    return result;
                #endregion
            }
            catch (Exception ex)
            { _Helpers.Log(233, ex, Id); }

            return result;
        }

        /// <summary>
        /// Devolucion de CXP GARANTIA
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy234(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 230;
            int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
            try
            { 
                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice));
                if (NewBT == null)
                    return _Helpers.RecordNotFound(234, Id);

                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal Withdraw = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal ValorOriginal = 0;

                _Helpers._CompanyId = NewBT.Bank.Cat_CompanyId_FK;

                foreach (var fac in NewBT.PPTransactionDevolution)
                {
                    _Helpers._REFERENCE += fac.PPInvoice.InvoiceFolio + "";
                    try
                    {
                        if (fac.PPInvoice.PPInvoiceOC != null)
                        {
                            if (fac.PPInvoice.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Any(p => p.PPInvoice.Cat_TypeInvoiceId_FK == 30))
                                ValorOriginal += NewBT.Deposit * fac.PPInvoice.PPInvoiceOC.FirstOrDefault().PurchaseOrder.PPInvoiceOC.Where(p => p.PPInvoice.Cat_TypeInvoiceId_FK == 30).FirstOrDefault().PPInvoice.Rate;
                        }
                        else
                        {
                            ValorOriginal += NewBT.Deposit * fac.PPInvoice.Rate;
                        }
                    }
                    catch
                    {
                        ValorOriginal += NewBT.Deposit * fac.PPInvoice.Rate;
                    }
                }

                string Concept = "Dev GAR: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionDevolution.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                string PolicyTemplateCode = "230";
                PPInvoice NewInvoice = NewBT.PPTransactionDevolution.FirstOrDefault().PPInvoice;
                Provider Prov = NewInvoice.Provider;
                Bank BK = NewBT.Bank;
                Policy Policy = new Policy();
                PolicyTemplate PolicyTemplate = new PolicyTemplate();

                if (BK.Cat_CurrencyId_FK == 2)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = 234;
                    Policy.Sys_PolicyProcessTypeId_FK = 234;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente 
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);

                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = NewBT.Deposit;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Deposit;

                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 66).Cat_AccountId_FK;
                    string ComplementAccountEUR = "1302999";
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;

                    if (Prov.AccountWARUSA != null && NewBT.PPTransactionDevolution.Any(a => a.PPInvoice.Cat_CurrencyId_FK != 1))
                    {
                        string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountWARUSAId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                        CustummerAccount = AccountANT;
                    }
                    else
                    {

                        string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountWARId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = NewBT.PPTransactionDevolution.FirstOrDefault().PPInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                        CustummerAccount = AccountANT;
                        var itemToRemove = Policy.PolicyItems.Single(s => s.Account == ComplementAccountEUR);
                        if (itemToRemove != null)
                            Policy.PolicyItems.Remove(itemToRemove);
                    }
                    //Banco 
                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                    int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                    string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Deposit;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Withdraw - NewBT.Deposit;


                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;
                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else if (BK.Cat_CurrencyId_FK == 3)
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-2";

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = 234;
                    Policy.Sys_PolicyProcessTypeId_FK = 234;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                    //Cliente
                    string ParentAccount = _Helpers.GetAccountString(Prov.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountId_FK);

                    int Com_AccountId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Ammount = NewBT.Deposit;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = ValorOriginal - NewBT.Deposit;

                    if (Prov.AccountWAREUR != null)
                    {
                        string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountWAREURId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;
                        CustummerAccount = AccountANT;
                    }
                    int Com_AccountEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 65).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ComplementAccountEUR;

                    //Banco 
                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);

                    int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                    string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Deposit;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = Withdraw - NewBT.Deposit;


                    int Com_AccountBKEURId = _CompanyRepository.GetAll().Where(s => s.Id == BK.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 40).Cat_AccountId_FK;
                    string ComplementAccountBKEUR = _Helpers.GetAccountString(Com_AccountBKEURId);
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Account = ComplementAccountBKEUR;

                    int count = 0;
                    foreach (var I in NewBT.PPTransactionInvoice)
                    {
                        decimal AmmountFac = 0;
                        decimal FacNC = 0;
                        if (I.PPInvoice.INV_PPInvoice.Count() != 0)
                        {
                            foreach (var NC in I.PPInvoice.INV_PPInvoice)
                            {
                                if (NC.PP_CN_InvoiceId_FK != NC.PP_InvoiceId_FK)
                                {
                                    FacNC += NC.CN_PPInvoice.Amount;
                                }
                            }
                        }
                        AmmountFac = I.PPInvoice.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == NewBT.Id).Sum(s => s.Amount);

                        if (count == 0)
                        {
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = AmmountFac;
                            Policy.PolicyItems.Single(s => s.Account == CustummerAccount).DETREFERENCIA = I.PPInvoice.InvoiceFolio;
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
                            NewItem.Ammount = AmmountFac;

                            NewItem.DETREFERENCIA = I.PPInvoice.InvoiceFolio;
                            Policy.PolicyItems.Add(NewItem);
                        }
                        count++;
                    }

                }
                else
                {
                    PolicyTemplateCode = "232-1";

                    Policy.Concept = Concept;
                    Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Egresos);
                    Policy.RecordType = 234;
                    Policy.Sys_PolicyProcessTypeId_FK = 234;
                    Policy.OriginalDate = NewBT.Date_Bank;
                    PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                    PolicyTemplate.Created_User = BK.Account.Id;
                    PolicyTemplate.Ammount = Ammount;
                    PolicyTemplate.Name = Concept;
                    Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                    _Helpers._PolicyDate = NewBT.Date_Bank.Value;

                    string ParentAccount = _Helpers.GetAccountString(Prov.AccountWAR.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(Prov.Cat_AccountWARId_FK.Value);

                    string BancoAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                    Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = NewBT.Deposit;


                    Policy.PolicyItems.Single(s => s.MovementType == 1).Account = CustummerAccount;

                    if (NewBT.PPTransactionDevolution.Any(a => a.PPInvoice.Cat_CurrencyId_FK != 1) && NewBT.Bank.Cat_CurrencyId_FK == 1)
                    {
                        var TC = NewBT.PPTransactionDevolution.FirstOrDefault().PPInvoice.Currency.ExchangeRateHistoric.Where(w => w.Created_Date == NewBT.Date_Bank).FirstOrDefault().ExchangeRate;
                        string AccountANT = _Helpers.GetAccountString(Prov.Cat_AccountWARUSAId_FK.Value);
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Ammount = NewBT.PPTransactionDevolution.FirstOrDefault().PPInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == CustummerAccount).Account = AccountANT;  
                        string ComplementAccountUSD = "1302999";
                        var item = new PolicyItem();
                        item.Account = ComplementAccountUSD;
                        item.Ammount = NewBT.PPTransactionDevolution.FirstOrDefault().PPInvoice.Amount * TC;
                        item.MovementType = 1;
                        Policy.PolicyItems.Add(item);


                        string iWinLoss = "510";
                        decimal GananciaPerdida = Policy.PolicyItems.Where(s => s.MovementType == 2).Sum(sm => sm.Ammount) - Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                        if (GananciaPerdida != 0)
                        {
                            if (GananciaPerdida < 0)
                            {
                                GananciaPerdida = GananciaPerdida * -1;
                                iWinLoss = iWinLoss + "-1";
                            }
                            else
                            {
                                iWinLoss = iWinLoss + "-2";
                            }

                            PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(iWinLoss);
                            PolicyTemplateGP.Ammount = GananciaPerdida;
                            var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                            foreach (var i in Item)
                            {
                                i.MovementType = i.MovementType == 1 ? 2 : 1;
                                Policy.PolicyItems.Add(i);
                            }
                        }
                        PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                    }

                }
                if (BK.Cat_CurrencyId_FK != 1)
                {
                    string iWinLoss = "510";
                    decimal GananciaPerdida = Policy.PolicyItems.Where(s => s.MovementType == 2).Sum(sm => sm.Ammount) - Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                    if (GananciaPerdida != 0)
                    {
                        if (GananciaPerdida < 0)
                        {
                            GananciaPerdida = GananciaPerdida * -1;
                            iWinLoss = iWinLoss + "-1";
                        }
                        else
                        {
                            iWinLoss = iWinLoss + "-2";
                        }

                        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(iWinLoss);
                        PolicyTemplateGP.Ammount = GananciaPerdida;
                        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                        foreach (var i in Item)
                        {
                            i.MovementType = i.MovementType == 1 ? 2 : 1;
                            Policy.PolicyItems.Add(i);
                        }
                    }
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                }

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                    item.MovementType = item.MovementType == 1 ? 2 : 1;
                }

                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

                if (result == 0)
                    return result;
            }
            catch (Exception ex) 
            { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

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

                string Concept = "Bancos: ";
                Concept += NewBT.TypeTransaction.Deposit ? AccountingPolicyType.Ingresos : AccountingPolicyType.Egresos;
                Concept += " | " + NewBT.Concept + " | Folio " + NewBT.Folio.ToString();

                int Company = NewBT.Bank.Cat_CompanyId_FK;

                decimal Ammount = (NewBT.Deposit + NewBT.Withdraw);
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
                PolicyTemplate.Created_User = NewBT.BankDes.Cat_AccountId_FK;
                PolicyTemplate.Modified_User = NewBT.Bank.Cat_AccountId_FK;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                if (NewBT.Bank.Cat_CurrencyId_FK == 2 || NewBT.BankDes.Cat_CurrencyId_FK == 2)
                {
                    int Com_AccountBKId_USD = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 39).Cat_AccountId_FK;
                    string ComplementAccountBK__USD = _Helpers.GetAccountString(Com_AccountBKId_USD);

                    PolicyItem NewItem = new PolicyItem();
                    NewItem.Ammount1 = 0;
                    NewItem.Ammount2 = 0;
                    NewItem.MovementType = 1;
                    NewItem.Account = ComplementAccountBK__USD;
                    NewItem.Concept = Concept;
                    NewItem.Ammount = ((NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value) - (NewBT.Deposit + NewBT.Withdraw);

                    Policy.PolicyItems.Add(NewItem);

                    NewItem = new PolicyItem();
                    NewItem.Ammount1 = 0;
                    NewItem.Ammount2 = 0;
                    NewItem.MovementType = 2;
                    NewItem.Account = ComplementAccountBK__USD;
                    NewItem.Concept = Concept;
                    NewItem.Ammount = ((NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value) - (NewBT.Deposit + NewBT.Withdraw);

                    Policy.PolicyItems.Add(NewItem);
                }
                if (NewBT.Bank.Cat_CurrencyId_FK == 3 || NewBT.BankDes.Cat_CurrencyId_FK == 3)
                {
                    int Com_AccountBKId_EUR = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 40).Cat_AccountId_FK;
                    string ComplementAccountBK__EUR = _Helpers.GetAccountString(Com_AccountBKId_EUR);

                    PolicyItem NewItem = new PolicyItem();
                    NewItem.Ammount1 = 0;
                    NewItem.Ammount2 = 0;
                    NewItem.MovementType = 1;
                    NewItem.Account = ComplementAccountBK__EUR;
                    NewItem.Concept = Concept;
                    NewItem.Ammount = ((NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value) - (NewBT.Deposit + NewBT.Withdraw);

                    Policy.PolicyItems.Add(NewItem);

                    NewItem = new PolicyItem();
                    NewItem.Ammount1 = 0;
                    NewItem.Ammount2 = 0;
                    NewItem.MovementType = 2;
                    NewItem.Account = ComplementAccountBK__EUR;
                    NewItem.Concept = Concept;
                    NewItem.Ammount = ((NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value) - (NewBT.Deposit + NewBT.Withdraw);

                    Policy.PolicyItems.Add(NewItem);
                }

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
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
                    var ExchangeRate = DesM.Bank.Currency.ExchangeRateHistoric.FirstOrDefault(s => s.Created_Date == Date_Bank).ExchangeRate;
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

                //Banco 
                string BancoAccount = _Helpers.GetAccountString(Bank_AccountUSDId);
                int Com_AccountBKId = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 36).Cat_AccountId_FK;
                string ComplementAccountBK = _Helpers.GetAccountString(Com_AccountBKId);
                Policy.PolicyItems.Single(s => s.Account == BancoAccount).Ammount = AmmountUSD;
                Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK).Ammount = ValorOriginal - AmmountUSD;
                if (NewBT.Bank.Cat_CurrencyId_FK != 1 && NewBT.BankDes.Cat_CurrencyId_FK != 1)
                {
                    PolicyItem Ejem = Policy.PolicyItems.Single(s => s.Account == ComplementAccountBK);
                    PolicyItem NewItem = new PolicyItem();
                    NewItem.Ammount1 = Ejem.Ammount1;
                    NewItem.Ammount2 = Ejem.Ammount1;
                    NewItem.MovementType = Ejem.MovementType == 1 ? 2 : 1;
                    NewItem.Account = Ejem.Account;
                    NewItem.Concept = Ejem.Concept;
                    NewItem.Ammount = ValorOriginalDes - AmmountMXN;
                    Policy.PolicyItems.Add(NewItem);
                }
                if (NewBT.Bank.Cat_CurrencyId_FK == 3 || NewBT.BankDes.Cat_CurrencyId_FK == 3)
                {
                    int Com_AccountBKId_EUR = _CompanyRepository.GetAll().Where(s => s.Id == NewBT.Bank.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 40).Cat_AccountId_FK;
                    string ComplementAccountBK__EUR = _Helpers.GetAccountString(Com_AccountBKId_EUR);
                    foreach (var e in Policy.PolicyItems.Where(s => s.Account == ComplementAccountBK && (s.MovementType == (NewBT.BankDes.Cat_CurrencyId_FK == 3 ? 1 : 2))))
                    {
                        e.Account = ComplementAccountBK__EUR;
                    }
                }

                #region Ganacia Y Perdida 

                string iWinLoss = "510";

                if (GananciaPerdida != 0)
                {
                    if (GananciaPerdida < 0)
                    {
                        GananciaPerdida = GananciaPerdida * -1;
                        iWinLoss = iWinLoss + "-2";
                    }
                    else
                    {
                        iWinLoss = iWinLoss + "-1";
                    }

                    PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(iWinLoss);
                    PolicyTemplateGP.Ammount = GananciaPerdida;
                    var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                    foreach (var i in Item)
                    {
                        Policy.PolicyItems.Add(i);
                    }
                }
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);
                #endregion

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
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
            int result = 1;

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
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = 1;

                //  result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);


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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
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
                var Adjust = _AdjustRepository.GetSingle(a => a.Id == Id, a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article
                , a => a.Warehouse_LotItem.ReceptionItem.Select(s => s.PurchaseOrderItem.PurchaseOrder));
                if (Adjust == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                var _LotItem = Adjust.Warehouse_LotItem;

                PolicyFolio = Adjust.Folio;
                PolicyTotal = Adjust.AverageCost * (Adjust.CurrentQuantity - Adjust.NewQuantity);

                if (PolicyTotal == 0)
                    return _Helpers.ZeroAmmount(Sys_PolicyProcessTypeId_FK, Id);

                int Company = _LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK;


                decimal Ammount = PolicyTotal < 0 ? PolicyTotal * -1 : PolicyTotal;

                string ArtCode = Adjust.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Code;
                string OC = "";
                string CMP = "";
                try
                {
                    var Lot = Adjust.Warehouse_LotItem;
                    //OC = Adjust.Warehouse_LotItem.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio.ToString();
                    while (Lot.WHS_WarehouseLotItem_ParentId_FK != null)
                    {
                        Lot = Lot.Warehouse_LotItem_Parent;

                        if (Lot.ReceptionItem.Count != 0)
                        {
                            OC = Lot.ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Folio.ToString();
                            break;
                        }
                    }

                    Lot = Adjust.Warehouse_LotItem;
                    while (Lot.TransformationMaterialItemLot.Count != 0)
                    {

                        if (Lot.TransformationMaterialItemLot.Count != 0)
                        {
                            CMP = Lot.TransformationMaterialItemLot.FirstOrDefault().TransformationMaterialItem.TransformationMaterial.Folio + "";
                            break;
                        }

                        Lot = Lot.Warehouse_LotItem_Parent;
                    }
                }
                catch
                { }

                string Concept = "Ajuste: " + Adjust.Company.CompanyStartFolio.PrefixAdjust + PolicyFolio.ToString("0000") + " | Art:" + ArtCode + " | " + Adjust.Company.CompanyStartFolio.PrefixPurchaseOrder + OC;  // aquí va el número de folio
                if (CMP != "")
                    Concept += "| CMP" + CMP;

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

                if (PolicyTotal > 0)
                {
                    foreach (var item in Policy.PolicyItems)
                    {
                        item.MovementType = item.MovementType == 1 ? 2 : 1;
                    }
                }

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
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
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.PolicyItems.Single(s => s.MovementType == 1).Account = ChargeAccount;
                Policy.PolicyItems.Single(s => s.MovementType == 2).Account = SubscriptionAccount;

                foreach (var ites in Policy.PolicyItems)
                {
                    ites.Concept = Policy.Concept;
                }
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

                        var CWin = _Helpers.CustomerPolicy(iWinLoss, Sys_PolicyProcessTypeId_FK, WinLoss, WinConcept, LossConcept, dt, dtString, 1, Cus.Foreign,Cus);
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
                    decimal ValorOriginal = (NewBT.Deposit + NewBT.Withdraw) * NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice.Rate;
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

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }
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

                if (PeriodoOpen && Police.Record_Original_Date.Month != DatePolice.Month)
                    DatePolice = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1);
                #endregion

                return _Helpers.CancelPolicy(Police, Sys_PolicyProcessTypeId_FK, "Cancelación " + Police.Concept + "", DatePolice);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(910, ex, Id); }

            return result;
        }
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

        #endregion
    }
}
