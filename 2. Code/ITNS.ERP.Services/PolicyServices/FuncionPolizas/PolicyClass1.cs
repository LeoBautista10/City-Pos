using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace ITNS.ERP.Services.PolicyServices
{
    public class PolicyClass1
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
        public PolicyClass1(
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

        #region Class 1 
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

                #region Validamos si lleva iva o si es imex
                bool HasImmex = false;
                bool IsForeignCustomer = Invoice.Customer.Foreign;
                if (Invoice.Customer.CustomerShipTo != null)
                    HasImmex = Invoice.Customer.CustomerShipTo.FirstOrDefault().TypeOperationId == 1;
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
                Policy.OriginalDate = Invoice.Created_Date;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Subtotal;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                Policy.ExchangeRate = Invoice.ExchangeRate;
                PolicyTemplate.Ammount = Policy.PolicyItems.Where(s => s.MovementType == 1).Sum(sm => sm.Ammount);

                if (customer.Account != null)
                { 
                    string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);  
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount; 
                }

                Policy CV = CreatePolicy101_Policy(Id);

                if (CV != null)
                {
                    foreach (var item in CV.PolicyItems)
                    {
                        Policy.PolicyItems.Add(item);
                    }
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

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString() + (InvoiceAnt.Customer.Foreign != true ? "-1" : "-2");

                if (InvoiceAnt.CFDI_InvoiceItem.Any(a => a.Article.Class.Code == "ALM"))
                {
                    PolicyTemplateCode = PolicyTemplateCode+ "ALM";
                }
                else
                if (InvoiceAnt.CFDI_InvoiceItem.Any(a => a.Article.Class.Code == "FLT"))
                {
                    PolicyTemplateCode = PolicyTemplateCode + "FLT";
                }
                else
                if (InvoiceAnt.CFDI_InvoiceItem.Any(a => a.Article.Class.Code == "MNO"))
                {
                    PolicyTemplateCode = PolicyTemplateCode + "MNO";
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

                if (customer.Account != null)
                {
                    string CustummerAccount = _Helpers.GetAccountString(customer.Cat_AccountId_FK.Value);
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = CustummerAccount;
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
                var creditNoteReturn = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId, a => a.Customer.Account, a => a.Customer.CustomerShipTo, a => a.InvoiceRelationNC.Select(S => S.Invoice_AP));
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

                #region GananciaPerdidaCambiaria

                //var bWinLos = _PolicyProcessTypeRepository.GetSingle(a => a.Id == Policy.Sys_PolicyProcessTypeId_FK && a.SubscriptionAccount == 1);
                //if (bWinLos == null)
                //    return result;

                Sys_PolicyProcessTypeId_FK = 510;

                if (creditNoteReturn.Cat_CurrencyId_FK == 2)
                {
                    string WinConcept = "";
                    string LossConcept = "";
                    DateTime dt = creditNoteReturn.Created_Date;
                    string dtString = dt.ToString();

                    WinConcept = "Ganancia cambiaria al " + dtString + " " + Concept;
                    LossConcept = "Pérdida cambiaria al " + dtString + " " + Concept;

                    WinLoss WinLoss = new WinLoss();

                    int iWinLoss = 0;
                    decimal ValorOriginal = 0;
                    foreach (var I in creditNoteReturn.InvoiceRelationNC.Select(s=> s.Invoice_AP))
                    {
                        ValorOriginal += creditNoteReturn.Total * I.ExchangeRate;
                    }
                    decimal NuevoValor = creditNoteReturn.Total * creditNoteReturn.ExchangeRate;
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

                        var CWin = _Helpers.CustomerPolicy(iWinLoss, Sys_PolicyProcessTypeId_FK, WinLoss, WinConcept, LossConcept, dt, dtString, 1, creditNoteReturn.Customer.Foreign, creditNoteReturn.Customer);

                        if (CWin != null)
                        {
                            foreach (var M in CWin.ManualPolicyItem)
                            {
                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(M.Cat_AccountId_FK),
                                    Ammount = M.Ammount,
                                    MovementType = M.MovementType,
                                    Concept = M.Concept

                                });
                            }
                        }
                    }

                }
                #endregion

                result = _Helpers.CreatePolicyWhitTemplate(creditNoteReturn.Cat_CompanyId_FK, Policy, Id);

                //CreatePolicy101(Id);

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

                result = _Helpers.CancelPolicy(Pol, Sys_PolicyProcessTypeId_FK, "Cancelación Nota de credito " + creditNoteReturn.Folio + " " + type,null);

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

                decimal LastEX = 0;
               var FacturasProveedor = PO.PPInvoiceOC.Where(
              w => !w.PPInvoice.Complement &&
              !w.PPInvoice.Advance &&
              !w.PPInvoice.Pedimento &&
              !w.PPInvoice.CreditNote
              ).ToList();


                foreach (var FAC in FacturasProveedor)
                {
                    _Helpers._REFERENCE += FAC.PPInvoice.InvoiceFolio.ToString() + ", ";
                    LastEX = FAC.PPInvoice.Rate;
                    if (FAC.PPInvoice.WinLostHistoryItem.Count > 0)
                    {
                        LastEX = FAC.PPInvoice.WinLostHistoryItem.OrderByDescending(S => S.Created_Date).FirstOrDefault().ExchangeRate_OR;
                    }
                }

                var monto = _ReceptionItemRepository
                    .FindBy(a =>
                        a.RE_ReceptionId_FK == ReceptionId
                        && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 5)
                    )
                    .Sum(a => a.ToReceive * a.PurchaseOrderItem.UnitCost * (LastEX==0? a.Reception.ExchangeRate: LastEX));

                 

                decimal TasaIVA = Reception.PurchaseOrder.IVA;

                string concept = "Recepción material: ";
                concept += Reception.Folio.ToString();
                concept += " | OC" + PO.Folio.ToString();
                concept += " | " + PO.Provider.Name;
                concept += " | " + PO.Warehouse.Name;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Reception.Cat_CompanyId_FK))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                //if (TasaIVA == 0)
                //    PolicyTemplateCode += "-2";
                //else
                //    PolicyTemplateCode += "-1";


                PolicyTemplateCode += "-2";

                #region cuenta almacen   
                var WarehouseAccountId = 0;
                WarehouseAccountId = Reception.PurchaseOrder.Warehouse.Cat_AccountId_FK; 
                string sCuentaAbono = _Helpers.GetAccountString(WarehouseAccountId);
                #endregion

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
                //Reemplazamos la cuenta de almacen
                if (sCuentaAbono != "")
                    Policy.PolicyItems.Single(s => s.Account == "11110100001" || s.Account == "11110100000").Account = sCuentaAbono;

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
                    folios += f + ", ";

                folios = folios.Substring(0, folios.Length - 2);
                Customer Cus = NewBT.TransactionInvoice.FirstOrDefault().Invoice.Customer;
                Model.Bank BK = _BankRepository.GetSingle(s => s.Id == NewBT.Cat_BankId_FK);
                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                string Concept = "CxC: " + NewBT.Folio.ToString() + " | " + Cus.Name + " | " + folios; // aquí va el número de folio
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                #region Validamos si lleva iva o si es imex
                bool HasImmex = false;
                bool IsForeignCustomer = Cus.Foreign;
                if (Cus.CustomerShipTo != null)
                    HasImmex = Cus.CustomerShipTo.FirstOrDefault().TypeOperationId == 1;
                bool IVA = IsForeignCustomer == false && HasImmex == false;
                #endregion

                #region seleccionamos la plantilla
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();

                if (NewBT.TransactionInvoice.Any(a => a.Invoice.Cat_TypeInvoiceId_FK == 8))
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-4";
                    Ammount = Ammount / (decimal)1.16;
                }
                else if (HasImmex && IsForeignCustomer == false)
                    PolicyTemplateCode = PolicyTemplateCode + "-3";
                else if (IsForeignCustomer)
                    PolicyTemplateCode = PolicyTemplateCode + "-2";
                else
                {
                    PolicyTemplateCode = PolicyTemplateCode + "-1";
                    Ammount = Ammount / (decimal)1.16;
                } 
                #endregion

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = NewBT.Date_Bank;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Created_User = BK.Account.Id;
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                _PolicyDate = NewBT.Date_Bank.Value;

                if (Cus.Account != null)
                {
                    string CustummerAccount = _Helpers.GetAccountString(Cus.Cat_AccountId_FK.Value);
                    Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault().Account = CustummerAccount;
                }

                string Diario = NewBT.Bank.Company.CompanySystemAlteration.Pol_Diario?.Code;

                if (Diario != null && Diario!="")
                {
                    string BKAccount = _Helpers.GetAccountString(BK.Cat_AccountId_FK);
                    Policy.PolicyItems.Where(s => s.Account == BKAccount).FirstOrDefault().DETDIARIO = Diario;
                }

                #region GananciaPerdidaCambiaria

                var bWinLos = _PolicyProcessTypeRepository.GetSingle(a => a.Id == Policy.Sys_PolicyProcessTypeId_FK && a.SubscriptionAccount == 1);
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
                            foreach (var M in CWin.ManualPolicyItem)
                            {
                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(M.Cat_AccountId_FK),
                                    Ammount = M.Ammount,
                                    MovementType = M.MovementType,
                                    Concept = M.Concept

                                });
                            } 
                        }
                    }

                }
                #endregion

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
                var creditNoteReturn = _InvoiceRepository.GetSingle(a => a.Id == CreditNoteId, a => a.InvoiceRelationNC.Select(s => s.Invoice_OR), a => a.InvoiceRelationNC.Select(s => s.Invoice_AP));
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
                }
                #region GananciaPerdidaCambiaria

                //var bWinLos = _PolicyProcessTypeRepository.GetSingle(a => a.Id == Policy.Sys_PolicyProcessTypeId_FK && a.SubscriptionAccount == 1);
                //if (bWinLos == null)
                //    return result;

                Sys_PolicyProcessTypeId_FK = 510;

                if (creditNoteReturn.Cat_CurrencyId_FK == 2)
                {
                    string WinConcept = "";
                    string LossConcept = "";
                    DateTime dt = creditNoteReturn.Created_Date;
                    string dtString = dt.ToString();

                    WinConcept = "Ganancia cambiaria al " + dtString + " " + Concept;
                    LossConcept = "Pérdida cambiaria al " + dtString + " " + Concept;

                    WinLoss WinLoss = new WinLoss();

                    int iWinLoss = 0;
                    decimal ValorOriginal = 0;
                    foreach (var I in creditNoteReturn.InvoiceRelationNC.Select(s => s.Invoice_AP))
                    {
                        if(I!=null)
                        ValorOriginal += creditNoteReturn.Total * I.ExchangeRate;
                    }
                    decimal NuevoValor = creditNoteReturn.Total * creditNoteReturn.ExchangeRate;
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

                        var CWin = _Helpers.CustomerPolicy(iWinLoss, Sys_PolicyProcessTypeId_FK, WinLoss, WinConcept, LossConcept, dt, dtString, 1, creditNoteReturn.Customer.Foreign, creditNoteReturn.Customer);

                        if (CWin != null)
                        {
                            foreach (var M in CWin.ManualPolicyItem)
                            {
                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(M.Cat_AccountId_FK),
                                    Ammount = M.Ammount,
                                    MovementType = M.MovementType,
                                    Concept = M.Concept

                                });
                            }
                        }
                    }

                }
                #endregion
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
            string AccountACEx = "", AccountSBEx="";
            try
            {
                PPInvoice NewInvoice = _PPInvoiceRepository.GetSingle(a => a.Id == Id, i => i.ValueTaxes);
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Rate * ( NewInvoice.Amount + NewInvoice.PPTaxs.Where(w=> w.Retention).Sum(s=> s.Total)-NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total))- NewInvoice.IVA;

                if (!NewInvoice.Complement && !NewInvoice.Provider.Indirect && !NewInvoice.Tax)
                {
                    Ammount = NewInvoice.Rate * (NewInvoice.Amount + NewInvoice.PPTaxs.Where(w => w.Retention).Sum(s => s.Total) - NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total));
                } 
                
                string Concept = "Factura Proveedor: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-2" : "-1"; 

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

                if(NewInvoice.Provider.Account!= null)
                    AccountAC = _Helpers.GetAccountString(NewInvoice.Provider.Account.Id);
                if (NewInvoice.Provider.Account_Expense != null)
                    AccountACEx = _Helpers.GetAccountString(NewInvoice.Provider.Account_Expense.Id);
                if (NewInvoice.SubGroup != null)
                    AccountSBEx = _Helpers.GetAccountString(NewInvoice.SubGroup.Account.Id);


                if (NewInvoice.Provider.Indirect && AccountAC != "")
                {
                    Policy.PolicyItems.Single(s => s.MovementType == 1).Account = "11130100000"; 
                    Policy.PolicyItems.Single(s => s.MovementType == 2).Account = AccountAC;
                    Policy.PolicyItems.Single(s => s.MovementType == 2).Ammount = NewInvoice.Amount* NewInvoice.Rate;
                }
                else if (!NewInvoice.Provider.Indirect && AccountAC != "")
                { 
                    Policy.PolicyItems.Single(s => s.MovementType == 2).Account = AccountAC;
                    Policy.PolicyItems.Single(s => s.MovementType == 2).Ammount = NewInvoice.Amount * NewInvoice.Rate;
                }else
                if (NewInvoice.Pedimento)
                {
                    Policy.PolicyItems.Single(s => s.MovementType == 1).Account = "11110100001";
                    Policy.PolicyItems.Single(s => s.MovementType == 1).Ammount = NewInvoice.Tax_Amount==0? NewInvoice.Amount : NewInvoice.Tax_Amount;
                }

                if (!NewInvoice.Provider.Indirect && NewInvoice.Complement && AccountACEx != "")
                {
                    Policy.PolicyItems.Single(s => s.MovementType == 1).Account = AccountACEx;
                }

                if (NewInvoice.Provider.Code == "1228" || NewInvoice.Provider.Code == "506" || NewInvoice.Provider.Code == "1430" || NewInvoice.Provider.Code == "1567" || NewInvoice.Provider.Code == "1570")
                {
                    if (NewInvoice.Provider.Account != null)
                        AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                    Policy.PolicyItems.Single(s => s.MovementType == 1).Account = "11110100001";
                }

                if (NewInvoice.Tax )
                { 
                    var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.Account = NewInvoice.Cat_CompanyId_FK == 3 ? "11180100000" : "11080100000";
                    PI.Ammount = NewInvoice.IVA * NewInvoice.Rate;
                    Policy.PolicyItems.Add(PI);
                } 

                if (NewInvoice.PPTaxs.Any(w => w.IVA))
                {
                    var po = Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.Account = NewInvoice.Cat_CompanyId_FK==3? "11180100000" : "11080100000";
                    PI.Ammount = NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) * NewInvoice.Rate;
                    Policy.PolicyItems.Add(PI);
                }

                if (NewInvoice.PPTaxs.Any(w => w.Retention && w.Tasa.ToString().Contains("106")))
                {
                    var po = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.Ammount = NewInvoice.PPTaxs.Where(w => w.Retention && w.Tasa.ToString().Contains("106")).Sum(s => s.Total) * NewInvoice.Rate;
                    PI.Account = NewInvoice.Company.Id == 3 ? "21020300000" : "21041100000";
                    Policy.PolicyItems.Add(PI);
                } 
                if (NewInvoice.PPTaxs.Any(w => w.Retention && w.Tasa.ToString().Contains("10")&& !w.Tasa.ToString().Contains("106")))
                {
                    var po = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.Ammount = NewInvoice.PPTaxs.Where(w => w.Retention && w.Tasa.ToString().Contains("10") && !w.Tasa.ToString().Contains("106")).Sum(s => s.Total) * NewInvoice.Rate;
                    PI.Account = NewInvoice.Company.Id == 3 ? "21020200000" : "21041300000";
                    Policy.PolicyItems.Add(PI);
                } 
                if (NewInvoice.PPTaxs.Any(w => w.Retention && w.Tasa.ToString().Contains("4")))
                {
                    var po = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.Ammount = NewInvoice.PPTaxs.Where(w => w.Retention && w.Tasa.ToString().Contains("4")).Sum(s => s.Total) * NewInvoice.Rate;
                    PI.Account = NewInvoice.Company.Id == 3? "21020600000" : "21041000000";
                    Policy.PolicyItems.Add(PI);
                } 
                else if (NewInvoice.PPTaxs.Any(w => w.Retention && w.Tasa.ToString().Contains("125")))
                {
                    var po = Policy.PolicyItems.Where(s => s.MovementType == 2).FirstOrDefault();
                    PolicyItem PI = new PolicyItem();
                    PI.Concept = po.Concept;
                    PI.MovementType = po.MovementType;
                    PI.Id = po.Id;
                    PI.Ammount = NewInvoice.PPTaxs.Where(w => w.Retention && w.Tasa.ToString().Contains("125")).Sum(s => s.Total) * NewInvoice.Rate;
                    PI.Account = NewInvoice.Company.Id == 3 ? "21020200000" :"21041900000";
                    Policy.PolicyItems.Add(PI);
                } 

                PolicyTemplate.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);

                if (Policy.PolicyItems.Any(a => a.Account == "11130100000"))
                {
                    if (NewInvoice.SubGroup != null)
                    {
                        var Account = NewInvoice.SubGroup.Account;
                        string AccountGas = string.Format("{0}{1}{2}{3}", Account.Position1, Account.Position2, Account.Position3, Account.Position4);
                        Policy.PolicyItems.Where(s => s.Account == "11130100000").FirstOrDefault().Account = AccountGas;
                    } 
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
                      Ammount = NewInvoice.Rate * (NewInvoice.Amount + NewInvoice.PPTaxs.Where(w => w.Retention).Sum(s => s.Total) - NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total)) - NewInvoice.IVA;
                     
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

                    if(NewInvoice.Cat_ProviderId_FK== 1467)
                        Policy.PolicyItems.Single(s => s.Account == "52010204005").Account = "52010204003";
                }

                if (Sys_PolicyProcessTypeId_FK == 223 && NewInvoice.Provider.AccountPed != null)
                {
                     AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.AccountPed.Position1, NewInvoice.Provider.AccountPed.Position2, NewInvoice.Provider.AccountPed.Position3, NewInvoice.Provider.AccountPed.Position4);
                    Policy.PolicyItems.Single(s => s.MovementType == 2).Account  = AccountAC;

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
                    PI.Ammount = NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) * NewInvoice.Rate;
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
            string AccountAC = "";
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
                if (NewInvoice.Provider.Indirect)
                {
                    PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-A2" : "-A1";
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);

                }
                else
                {
                    PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-2" : "-1";
                }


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
                if (NewInvoice.Provider.Indirect && AccountAC != "")
                {
                    Policy.PolicyItems.Single(s => s.Account == "21110000000").Account = AccountAC;
                    PolicyTemplate.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);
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

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice), i=> i.Pol_Diario);
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
                decimal Ammount2 = NewBT.Bank.Currency.ExchangeRate == 1 ? (NewBT.Deposit + NewBT.Withdraw) : (NewBT.Deposit + NewBT.Withdraw) * NewBT.ExchangeRate.Value;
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
                if (!NewInvoice.Provider.Indirect)
                {
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);
                    PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-2" : "-1";
                }
                else
                {
                    PolicyTemplateCode += NewInvoice.Provider.Foreign ? "-A2" : "-A1";
                    AccountAC = string.Format("{0}{1}{2}{3}", NewInvoice.Provider.Account.Position1, NewInvoice.Provider.Account.Position2, NewInvoice.Provider.Account.Position3, NewInvoice.Provider.Account.Position4);

                    if (!NewInvoice.Provider.Foreign)
                    {
                        Ammount = (Ammount + Retention)- IVASum;
                    }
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
                PolicyTemplate.Modified_User = NewBT.Bank.Cat_AccountId_FK;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);
                if (NewInvoice.Provider.Indirect && AccountAC != "")
                {
                    Policy.PolicyItems.Single(s => s.MovementType == 1).Account = AccountAC;
                    Policy.PolicyItems.Single(s => s.Account == AccountAC).Ammount = Policy.PolicyItems.Single(s => s.Account == AccountAC).Ammount - Retention;
                    Policy.PolicyItems.Single(s => s.Account == AccountStringBank).Ammount = Policy.PolicyItems.Single(s => s.Account == AccountAC).Ammount;
                }
                else
                {
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = AccountAC;
                }

                //foreach (var item in Policy.PolicyItems)
                //{
                //    item.Ammount = Ammount2;
                //}

                //  Se incluyen las partidas de iva en el asiento contable principal
                if (!NewInvoice.Provider.Foreign && !NewInvoice.Provider.Indirect)
                {
                    decimal iva = 0;

                    if (NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice.Tax)
                        iva = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice.IVA;
                    else
                    {
                        iva = NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.IVA == true).Sum(si => si.Total)) * NewBT.ExchangeRate.Value;
                    }

                    var PolicyItems = _Helpers.TaxItems(iva, Concept, "800-2");
                    foreach (var PolicyItem in PolicyItems)
                        Policy.PolicyItems.Add(PolicyItem);
                }
                else if (NewBT.PPTransactionInvoice.Any(s => s.PPInvoice.PPTaxs.Any(w => w.IVA == true)))
                {
                    decimal iva = 0;
                    iva = NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.IVA == true).Sum(si => si.Total)) * NewBT.ExchangeRate.Value;

                    foreach (var PolicyItem in Policy.PolicyItems)
                        PolicyItem.Ammount += iva; 

                    var PolicyItems = _Helpers.TaxItems(iva, Concept, "800-2");
                    foreach (var PolicyItem in PolicyItems)
                        Policy.PolicyItems.Add(PolicyItem);
                }
                if (NewBT.PPTransactionInvoice.Any(s => s.PPInvoice.Tax))
                {
                    decimal iva = 0;
                    iva = NewBT.PPTransactionInvoice.Where(s => s.PPInvoice.Tax).Sum(s => s.PPInvoice.IVA) * NewBT.ExchangeRate.Value;

                    foreach (var PolicyItem in Policy.PolicyItems)
                        PolicyItem.Ammount += iva;

                    var PolicyItems = _Helpers.TaxItems(iva, Concept, "800-2");
                    foreach (var PolicyItem in PolicyItems)
                        Policy.PolicyItems.Add(PolicyItem);
                }
                 
                if (NewBT.Pol_Diario != null )
                {
                    string BKAccount = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);
                    Policy.PolicyItems.Where(s => s.Account == BKAccount).FirstOrDefault().DETDIARIO = NewBT.Pol_Diario.Code;
                }

                #region GananciaPerdidaCambiaria
                if (NewBT.Bank.Cat_CurrencyId_FK == 2)
                {
                    var bWinLos = _PolicyProcessTypeRepository.GetSingle(a => a.Id == Policy.Sys_PolicyProcessTypeId_FK && a.SubscriptionAccount == 1);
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

                        if (NewInvoice.Provider.Account == null)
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
                            NewBT.Bank.Cat_CompanyId_FK,
                            AccountAC);
                        if (CWin != null)
                        {

                            foreach (var M in CWin.ManualPolicyItem)
                            {
                                Policy.PolicyItems.Add(new PolicyItem
                                {
                                    Account = _Helpers.GetAccountString(M.Cat_AccountId_FK),
                                    Ammount = M.Ammount,
                                    MovementType = M.MovementType,
                                    Concept = M.Concept

                                });
                            }
                            //CWin.OriginalERPOperation = Original_Sys_PolicyProcessTypeId_FK;
                            //_ManualPolicyRepository.Add(CWin);
                            //_unitOfWork.Commit();
                            //if (CWin.Id > 0)
                            //    CreatePolicy510(CWin.Id);  
                        }
                    }
                }

                #endregion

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

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice), i => i.Pol_Diario);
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
                if (NewBT.Pol_Diario != null)
                {
                    string BKAccount = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);
                    Policy.PolicyItems.Where(s => s.Account == BKAccount).FirstOrDefault().DETDIARIO = NewBT.Pol_Diario.Code;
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
        public int CreatePolicy234(int Id, int? Optional)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 234;
            int Original_Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;

            try
            {

                var Fac = _PPInvoiceRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice), i => i.PPTransactionInvoice.Select(s=> s.BankTransaction));
                //if (NewBT == null)
                //    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);
                var NewBT = new BankTransaction();
                var PPTransactionInvoice = new PPTransactionInvoice();
                if (Optional != null)
                {
                    PPTransactionInvoice = Fac.PPTransactionInvoice.Where(w => w.Bk_BankTransactionId_FK == Optional).FirstOrDefault();
                    NewBT = PPTransactionInvoice.BankTransaction;
                }

                decimal Ammount = NewBT.Bank.Currency.ExchangeRate == 1 ? (PPTransactionInvoice.Amount) : (PPTransactionInvoice.Amount) * NewBT.ExchangeRate.Value;
                decimal Retention = NewBT.Bank.Currency.ExchangeRate == 1 ? NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.Retention).Sum(sr => sr.Total)) : NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.Retention).Sum(sr => sr.Total)) * NewBT.ExchangeRate.Value;
                decimal IVASum = NewBT.Bank.Currency.ExchangeRate == 1 ? NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.IVA).Sum(sr => sr.Total) + s.PPInvoice.IVA) : NewBT.PPTransactionInvoice.Sum(s => s.PPInvoice.PPTaxs.Where(w => w.IVA).Sum(sr => sr.Total) + s.PPInvoice.IVA) * NewBT.ExchangeRate.Value;
                string Concept = "Aplicacion Anticipo: " + NewBT.Folio.ToString() + " | " + NewBT.Bank.Name + " " + NewBT.Bank.AccountNumber + " | " + NewBT.PPTransactionInvoice.First().PPInvoice.Provider.Name + " | " + NewBT.Concept;
                int Company = NewBT.Bank.Cat_CompanyId_FK;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, Company))
                    return 0;

                string PolicyTemplateCode = "230-"+ NewBT.Bank.Cat_CurrencyId_FK;//Sys_PolicyProcessTypeId_FK.ToString();
                PPInvoice NewInvoice = NewBT.PPTransactionInvoice.FirstOrDefault().PPInvoice;
                string AccountAC = "";
                string AccountStringBank = NewInvoice.Provider.Cat_AccountANTId_FK == null ? _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountId_FK) : _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountANTId_FK.Value);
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
                if (AccountAC != "")
                {
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().Account = AccountAC;
                    Policy.PolicyItems.Where(s => s.MovementType == 1).FirstOrDefault().DETREFERENCIA = NewBT.Date_Bank.Value.ToShortDateString();
                }

                if (!NewInvoice.Provider.Foreign && !NewInvoice.Provider.Indirect)
                {
                    decimal iva = 0;

                    if (PPTransactionInvoice.PPInvoice.Tax)
                        iva = PPTransactionInvoice.PPInvoice.IVA;
                    else
                    {
                        iva = PPTransactionInvoice.PPInvoice.PPTaxs.Where(w => w.IVA == true).Sum(si => si.Total) * NewBT.ExchangeRate.Value;
                    }

                    var PolicyItems = _Helpers.TaxItems(iva, Concept, "800-2");
                    foreach (var PolicyItem in PolicyItems)
                        Policy.PolicyItems.Add(PolicyItem);
                }
                else if (PPTransactionInvoice.PPInvoice.PPTaxs.Any(w => w.IVA == true))
                {
                    decimal iva = 0;
                    iva = PPTransactionInvoice.PPInvoice.PPTaxs.Where(w => w.IVA == true).Sum(si => si.Total)* NewBT.ExchangeRate.Value;

                     

                    var PolicyItems = _Helpers.TaxItems(iva, Concept, "800-2");
                    foreach (var PolicyItem in PolicyItems)
                        Policy.PolicyItems.Add(PolicyItem);
                }
                if (PPTransactionInvoice.PPInvoice.Tax)
                {
                    decimal iva = 0;
                    iva = PPTransactionInvoice.PPInvoice.IVA * NewBT.ExchangeRate.Value;
                      
                    var PolicyItems = _Helpers.TaxItems(iva, Concept, "800-2");
                    foreach (var PolicyItem in PolicyItems)
                        Policy.PolicyItems.Add(PolicyItem);
                }

                if (NewBT.Pol_Diario != null)
                {
                    string BKAccount = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);
                    Policy.PolicyItems.Where(s => s.Account == BKAccount).FirstOrDefault().DETDIARIO = NewBT.Pol_Diario.Code;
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

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == BTId, i => i.Pol_Diario);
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
                PolicyTemplate.Created_User = NewBT.BankDes.Cat_AccountId_FK;
                PolicyTemplate.Modified_User = NewBT.Bank.Cat_AccountId_FK;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate);

                if (NewBT.Pol_Diario != null )
                {
                    string BKAccount = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);
                    Policy.PolicyItems.Where(s => s.Account == BKAccount).FirstOrDefault().DETDIARIO = NewBT.Pol_Diario.Code;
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

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, i => i.Pol_Diario);
                if (NewBT == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                var ManualPolicy = _ManualPolicyRepository.GetSingle(a => a.OriginalReferenceId == Id);
                if (ManualPolicy == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                int Company = ManualPolicy.Cat_CompanyId_FK;

                Policy Policy = _Helpers.createPolicyFromManual(ManualPolicy);
                Policy.ExchangeRate = NewBT.ExchangeRate.Value;

                if (NewBT.Pol_Diario != null)
                {
                    string BKAccount = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);
                    Policy.PolicyItems.Where(s => s.Account == BKAccount).FirstOrDefault().DETDIARIO = NewBT.Pol_Diario.Code;
                }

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

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == BTId, i => i.Bank.Account, i => i.Pol_Diario);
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
                if (NewBT.Pol_Diario != null)
                {
                    string BKAccount = _Helpers.GetAccountString(NewBT.Bank.Cat_AccountId_FK);
                    Policy.PolicyItems.Where(s => s.Account == BKAccount).FirstOrDefault().DETDIARIO = NewBT.Pol_Diario.Code;
                }
                result = _Helpers.CreatePolicyWhitTemplate(Company, Policy, Id);

            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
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
                        Account = _Helpers.GetAccountString(M.Cat_AccountId_FK) , 
                        Ammount = M.Ammount,
                        MovementType= M.MovementType,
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
                      a => a.TransactionInvoice.Select(s => s.Invoice.Customer), i => i.Pol_Diario);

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

                        var CWin = _Helpers.CustomerPolicy(iWinLoss, Sys_PolicyProcessTypeId_FK, WinLoss, WinConcept, LossConcept, dt, dtString, 1,Cus.Foreign,Cus);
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

                var NewBT = _BankTransactionRepository.GetSingle(a => a.Id == Id, a => a.PPTransactionInvoice.Select(s => s.PPInvoice), i => i.Pol_Diario);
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

                if (PeriodoOpen)
                    DatePolice = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1).AddDays(-1);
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
