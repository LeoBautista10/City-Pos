using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;

namespace ITNS.ERP.Model
{
    public class User : CommonTableTrackingWithId
    {
        public User()
        {
            this.UserRole = new HashSet<UserRole>();
            this.UserCompanyStructure = new HashSet<UserCompanyStructure>();
            this.ParameterCreate = new HashSet<Parameter>();
            this.ParameterUpdate = new HashSet<Parameter>();
            this.CompanyStructure = new HashSet<CompanyStructure>();
            this.Req_Created_User = new HashSet<Requisition>();
            this.Req_Authorized_User = new HashSet<Requisition>();
            this.Provider = new HashSet<Provider>();
            this.Customer = new HashSet<Customer>();
            this.Sa_Created_User = new HashSet<Sale>();
            this.Sa_Authorized_User = new HashSet<Sale>();
            this.Sa_Cancelled_User = new HashSet<Sale>();
            this.Sa_Seller_User = new HashSet<Sale>();
            this.Quotation = new HashSet<Quotation>();
            this.PickingList = new HashSet<PickingList>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
            this.CompanyAuthorizationRange1 = new HashSet<CompanyAuthorizationRange>();
            this.CompanyAuthorizationRange2 = new HashSet<CompanyAuthorizationRange>();
            this.CompanyAuthorizationRange3 = new HashSet<CompanyAuthorizationRange>();
            this.PurchaseOrderHistorical = new HashSet<PurchaseOrderHistorical>();
            this.Reception = new HashSet<Reception>();
            this.Adjust = new HashSet<Adjust>();
            this.Transfer = new HashSet<Transfer>();
            this.ProductionData_Created = new HashSet<ProductionData>();
            this.ProductionData_Modified = new HashSet<ProductionData>();
            this.ProductionData_History_Created = new HashSet<ProductionData_History>();
            this.ProductionData_History_Modified = new HashSet<ProductionData_History>();
            this.DocumentWarehouse = new HashSet<DocumentWarehouse>();
            this.PlanningHead = new HashSet<PlanningHead>();
            this.PPInvoiceHistorical = new HashSet<PPInvoiceHistorical>();
            this.BankTransaction = new HashSet<BankTransaction>();
            this.LaborAndIndirectCosts_Created = new HashSet<LaborAndIndirectCosts>();
            this.LaborAndIndirectCosts_Modified = new HashSet<LaborAndIndirectCosts>();
            this.PlanningClose = new HashSet<PlanningClose>();
            this.ConvertMP = new HashSet<ConvertMP>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.CFDI_InvoiceSeller = new HashSet<CFDI_Invoice>();
            this.MonthlyClosure_Created = new HashSet<MonthlyClosure>();
            this.MonthlyClosure_Modified = new HashSet<MonthlyClosure>();
            this.MaintenanceLog = new HashSet<MaintenanceLog>();
            this.RequestQuotation = new HashSet<RequestQuotation>();
            this.RequestQuotationLog = new HashSet<RequestQuotationLog>();
            this.RQ_MaterialData = new HashSet<RequestQuotationMaterialData>();
            this.RQ_ParamSaleExAdmon_Create = new HashSet<RequestQuotationParametersSalesExpensesAndAdmon>();
            this.RQ_ParamSaleExAdmon_Modified = new HashSet<RequestQuotationParametersSalesExpensesAndAdmon>();
            this.MassTransfer_Created = new HashSet<MassTransfer>();
            this.MassTransfer_Received = new HashSet<MassTransfer>();
            this.MassTransfer_Adjust = new HashSet<MassTransfer>();
            this.MassTransfer_Send = new HashSet<MassTransfer>();
            this.MassTransfer_Reception = new HashSet<MassTransfer>();
            this.Consolidated = new HashSet<Consolidated>();
            this.InventoryCount1 = new HashSet<InventoryCount>();
            this.InventoryCount2 = new HashSet<InventoryCount>();
            this.InventoryCount3 = new HashSet<InventoryCount>();
            this.InventoryCountFinal = new HashSet<InventoryCount>();
            this.PPInvoice_FinishP = new HashSet<PPInvoice>();
            this.SampleApplicationLog = new HashSet<SampleApplicationLog>();
            this.PurchaseOrderExternal = new HashSet<PurchaseOrderExternal>();
            this.CFDI_Manual = new HashSet<CFDI_Manual>();
            this.PPInvoice_Create = new HashSet<PPInvoice>();
            this.HistoricalCreate = new HashSet<Warehouse_Historical>();
            this.HistoricalModify = new HashSet<Warehouse_Historical>(); 
            this.Aut_AssetsTemExist = new HashSet<AssetsTemExist>();  
            this.TransformationMaterial = new HashSet<TransformationMaterial>();
            this.Logistic = new HashSet<Logistic>();
            this.NextAction = new HashSet<NextAction>();
            this.UserInCharge_Parent = new HashSet<UserInCharge>();
            this.UserInCharge_Child = new HashSet<UserInCharge>();
            this.Account = new HashSet<Account>();
            this.SaleProgramLoad = new HashSet<Sale>();
            this.FolioComments = new HashSet<Folios_Comments>();
            this.Technical = new HashSet<Technical>();
            this.UserGroup = new HashSet<UserGroup>(); 
            this.Folios_Diagnostics_Solution = new HashSet<Folios_Diagnostics_Solution>();
            this.PackingBoxLog = new HashSet<PackingBoxLog>();
            this.Folios_Log = new HashSet<Folios_Log>();
            this.Folios = new HashSet<Folios>();
            this.PettyCash = new HashSet<PettyCash>();
            this.PettyCashRequests = new HashSet<PettyCashRequests>();
            this.PettyCashRequestsAutorization = new HashSet<PettyCashRequests>(); 
            this.PettyCashRequest_ExpenseReport = new HashSet<PettyCashRequest_ExpenseReport>();
            this.PettyCashRequest_ExpenseReport_autorization = new HashSet<PettyCashRequest_ExpenseReport>();
            this.PettyCash_MgrExpenseReport_Create = new HashSet<PettyCash_MgrExpenseReport>();
            this.PettyCash_MgrExpenseReport_Authorization = new HashSet<PettyCash_MgrExpenseReport>();
            this.TravelExpensesTickets = new HashSet<TravelExpensesTickets>(); 
            this.Kpi_Expense = new HashSet<Kpi_Expense>();
            this.Kpi_ExpensePO = new HashSet<Kpi_ExpensePO>();
            this.Kpi_ExpenseArt = new HashSet<Kpi_ExpenseArt>(); 
            this.TravelExpenses = new HashSet<TravelExpenses>();
            this.TravelExpensesLog = new HashSet<TravelExpensesLog>();
            this.TravelExpensesExpenseAccount = new HashSet<TravelExpensesExpenseAccount>();
            this.ANP = new HashSet<ANP>();
            this.ANP_LOG = new HashSet<ANP_LOG>(); 
            this.Folios_SpareParts = new HashSet<Folios_SpareParts>();
            this.SA_POS = new HashSet<SA_POS>(); 
            this.POSItems_Denied = new HashSet<POSItems_Denied>();
            this.UserFinancial = new HashSet<UserFinancial>(); 
            this.Arqueos = new HashSet<Arqueos>();
            this.Withdrawal = new HashSet<Withdrawal>();
            this.Inventory = new HashSet<Inventory>();
            this.BoxCut = new HashSet<BoxCut>(); 
            this.InventoryDifference = new HashSet<InventoryDifference>();
            this.InventorySellers = new HashSet<InventorySellers>(); 
            this.PriceList_Log = new HashSet<PriceList_Log>();
            this.FileExtensions = new HashSet<FileExtensions>(); 
            this.BankTransactionAut = new HashSet<BankTransaction>(); 
            #region Credito
            this.Creditos = new HashSet<CreCredito>();
            this.SolicitanteCancelacionCredito = new HashSet<CreFoliosAutorizacion>();
            this.AproboCancelacionCredito = new HashSet<CreFoliosAutorizacion>();
            this.SolicitudesCredito = new HashSet<CreSolicitud>();
            this.CreConvenioComisionTransacciones = new HashSet<CreConvenioComisionTransacciones>();
            this.CreConvenioComisionTransaccionesUserConciliacion = new HashSet<CreConvenioComisionTransacciones>();
            this.CreConvenioComisionTransaccionesUserRevision = new HashSet<CreConvenioComisionTransacciones>();

            this.CreVentaCancelada = new HashSet<Cre_VentaCancelada>(); 
            #endregion 
            this.LogisticOVProgram = new HashSet<LogisticOVProgram>();
            this.SA_POSPayJoyAudit = new HashSet<SA_POSPayJoyAudit>(); 
            this.PreInventorySchedule = new HashSet<PreInventorySchedule>(); 
            this.CustomerCreated = new HashSet<Customer>(); 
            this.LogisticAcuse = new HashSet<LogisticAcuse>();
            this.LogisticAcuseFiles = new HashSet<LogisticAcuseFiles>();
            this.ConvertProductClearance = new HashSet<ConvertProductClearance>(); 
            this.InventoryDifferenceLog = new HashSet<InventoryDifferenceLog>();
            this.ValesCreate = new HashSet<Vales>();
            this.ValesAuthorization = new HashSet<Vales>();
            this.POS_RecargasRegion = new HashSet<POS_RecargasRegion>();
            this.POConsignacionLog = new HashSet<POConsignacionLog>(); 
            this.POSProspectador = new HashSet<SA_POS>();
            this.InventoryAuditorUsers = new HashSet<InventoryAuditorUsers>();
            this.LogisticLog = new HashSet<LogisticLog>();
            this.Coupons = new HashSet<Coupons>();
            this.Maintenance = new HashSet<Maintenance>();
            this.MaintenanceTechnician = new HashSet<MaintenanceTechnician>();
            this.MaintenanceFile = new HashSet<MaintenanceFile>();
            #region AMEX
            this.Trav_Card = new HashSet<Trav_Card>();
            this.Trav_CardManager = new HashSet<Trav_Card>();
            this.Trav_Log = new HashSet<Trav_Log>();
            this.Trav_re_User_Item = new HashSet<Trav_re_User_Item>();
            #endregion

            this.ApiKey = new HashSet<ApiKey>();
        }

        public string Name { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public string CellPhone { get; set; }
        public string Email { get; set; }
        public bool Locked { get; set; }
        public bool LockedCellPhone { get; set; }
        //public bool TwoFactorEnabled { get; set; }
        public string UserImagenPath { get; set; }
        public int Admin_User_TypeId_FK { get; set; }
        public int? WHS_WarehouseId_FK { get; set; }
        public int? Cat_PlazaId_FK { get; set; }
        public int? Cat_ZoneId_FK { get; set; }
        public string CURP { get; set; }
        public string NoEmployee { get; set; }
        public DateTime? LastPasswordUpdate { get; set; }
        public bool PasswordChangeRequired { get; set; } //Only edit by system(SYNC)
        public string FullName
        {
            get
            {
                return string.Format("{0} {1}", this.Name, this.LastName);
            }
        }
        public string SalesClerkId { get; set; }//se usa en POS-Payjoy
        public bool UserBranch { get; set; }
        public virtual User_Type User_Type { get; set; }
        public virtual Plaza Plaza { get; set; }
        public virtual Zone Zone { get; set; }
        public virtual Warehouse Warehouse { get; set; }
        public virtual ICollection<UserRole> UserRole { get; set; }
        public virtual ICollection<BankTransaction> BankTransactionAut { get; set; }
        public virtual ICollection<UserCompanyStructure> UserCompanyStructure { get; set; }
        public virtual ICollection<Parameter> ParameterCreate { get; set;}
        public virtual ICollection<Parameter> ParameterUpdate { get; set; }
        public virtual ICollection<CompanyStructure> CompanyStructure { get; set; }
        public virtual ICollection<Requisition> Req_Created_User { get; set; }
        public virtual ICollection<Requisition> Req_Authorized_User { get; set; }
        public virtual ICollection<Provider> Provider { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<Sale> Sa_Created_User { get; set; }
        public virtual ICollection<Sale> Sa_Authorized_User { get; set; }
        public virtual ICollection<Sale> Sa_Cancelled_User { get; set; }
        public virtual ICollection<Sale> Sa_Seller_User { get; set; }
        public virtual ICollection<Quotation> Quotation { get; set; }
        public virtual ICollection<PickingList> PickingList { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
        public virtual ICollection<CompanyAuthorizationRange> CompanyAuthorizationRange1 { get; set; }
        public virtual ICollection<CompanyAuthorizationRange> CompanyAuthorizationRange2 { get; set; }
        public virtual ICollection<CompanyAuthorizationRange> CompanyAuthorizationRange3 { get; set; }
        public virtual ICollection<PurchaseOrderHistorical> PurchaseOrderHistorical { get; set; }
        public virtual ICollection<Reception> Reception { get; set; }
        public virtual ICollection<Adjust> Adjust { get; set; }
        public virtual ICollection<Transfer> Transfer { get; set; }
        public virtual ICollection<ProductionData> ProductionData_Created { get; set; }
        public virtual ICollection<ProductionData> ProductionData_Modified { get; set; }
        public virtual ICollection<ProductionData_History> ProductionData_History_Created { get; set; }
        public virtual ICollection<ProductionData_History> ProductionData_History_Modified { get; set; }
        public virtual ICollection<DocumentWarehouse> DocumentWarehouse { get; set; }
        public virtual ICollection<PlanningHead> PlanningHead { get; set; }
        public virtual ICollection<PPInvoiceHistorical> PPInvoiceHistorical { get; set; }
        public virtual ICollection<PlanningFinishedProduct> PlanningFinishedProduct_Created { get; set; }
        public virtual ICollection<PlanningFinishedProduct> PlanningFinishedProduct_Authorize { get; set; }
        public virtual ICollection<BankTransaction> BankTransaction { get; set; }
        public virtual ICollection<LaborAndIndirectCosts> LaborAndIndirectCosts_Created { get; set; }
        public virtual ICollection<LaborAndIndirectCosts> LaborAndIndirectCosts_Modified { get; set; }
        public virtual ICollection<PlanningClose> PlanningClose { get; set; }
        public virtual ICollection<ConvertMP> ConvertMP { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_InvoiceSeller { get; set; }
        public virtual ICollection<MonthlyClosure> MonthlyClosure_Created { get; set; }
        public virtual ICollection<MonthlyClosure> MonthlyClosure_Modified { get; set; }
        public virtual ICollection<MaintenanceLog> MaintenanceLog { get; set; }
        public virtual ICollection<RequestQuotation> RequestQuotation { get; set; }
        public virtual ICollection<RequestQuotationLog> RequestQuotationLog { get; set; }
        public virtual ICollection<RequestQuotationMaterialData> RQ_MaterialData { get; set; }
        public virtual ICollection<RequestQuotationParametersSalesExpensesAndAdmon> RQ_ParamSaleExAdmon_Create { get; set; }
        public virtual ICollection<RequestQuotationParametersSalesExpensesAndAdmon> RQ_ParamSaleExAdmon_Modified { get; set; }
        public virtual ICollection<MassTransfer> MassTransfer_Created { get; set; }
        public virtual ICollection<MassTransfer> MassTransfer_Received { get; set; }
        public virtual ICollection<MassTransfer> MassTransfer_Adjust { get; set; }
        public virtual ICollection<MassTransfer> MassTransfer_Send { get; set; }
        public virtual ICollection<MassTransfer> MassTransfer_Reception { get; set; }
        public virtual ICollection<Consolidated> Consolidated { get; set; }
        public virtual ICollection<InventoryCount> InventoryCount1 { get; set; }
        public virtual ICollection<InventoryCount> InventoryCount2 { get; set; }
        public virtual ICollection<InventoryCount> InventoryCount3 { get; set; }
        public virtual ICollection<InventoryCount> InventoryCountFinal { get; set; }
        public virtual ICollection<PPInvoice> PPInvoice_FinishP { get; set; }
        public virtual ICollection<PPInvoice> PPInvoice_Create { get; set; }
        public virtual ICollection<SampleApplicationLog> SampleApplicationLog { get; set; }
        public virtual ICollection<PurchaseOrderExternal> PurchaseOrderExternal { get; set; }
        public virtual ICollection<CFDI_Manual> CFDI_Manual { get; set; }
        public virtual ICollection<Warehouse_Historical> HistoricalCreate { get; set; }
        public virtual ICollection<Warehouse_Historical> HistoricalModify { get; set; }
        
        
        public virtual ICollection<AssetsTemExist> Aut_AssetsTemExist { get; set; }
      
        public   virtual ICollection<TransformationMaterial> TransformationMaterial { get; set; }
        public virtual ICollection<Logistic> Logistic { get; set; }
        public virtual ICollection<NextAction> NextAction { get; set; }
        public virtual ICollection<UserInCharge> UserInCharge_Parent { get; set; }
        public virtual ICollection<UserInCharge> UserInCharge_Child { get; set; }
        public virtual ICollection<Account> Account { get; set; }
        public virtual ICollection<Sale> SaleProgramLoad { get; set; }

        public virtual ICollection<Folios_Comments> FolioComments { get; set; }
        public virtual ICollection<Technical> Technical { get; set; }

        public virtual ICollection<UserGroup> UserGroup { get; set; }
        public virtual ICollection<Folios_Diagnostics_Solution> Folios_Diagnostics_Solution { get; set; }

        public virtual ICollection<PackingBoxLog> PackingBoxLog { get; set; }
        public virtual ICollection<Folios_Log> Folios_Log { get; set; }

        public virtual ICollection<Folios> Folios { get; set; }
        public virtual ICollection<PettyCash> PettyCash { get; set; }
        public virtual ICollection<PettyCashRequests> PettyCashRequests { get; set; }
        public virtual ICollection<PettyCashRequests> PettyCashRequestsAutorization { get; set; }
        public virtual ICollection<PettyCashRequest_ExpenseReport> PettyCashRequest_ExpenseReport { get; set; }
        public virtual ICollection<PettyCashRequest_ExpenseReport> PettyCashRequest_ExpenseReport_autorization { get; set; }
        public virtual ICollection<PettyCash_MgrExpenseReport> PettyCash_MgrExpenseReport_Create { get; set; }
        public virtual ICollection<PettyCash_MgrExpenseReport> PettyCash_MgrExpenseReport_Authorization { get; set; }
        public virtual ICollection<TravelExpensesTickets> TravelExpensesTickets { get; set; }
        public virtual ICollection<Kpi_Expense> Kpi_Expense { get; set; }
        public virtual ICollection<Kpi_ExpensePO> Kpi_ExpensePO { get; set; }
        public virtual ICollection<Kpi_ExpenseArt> Kpi_ExpenseArt { get; set; }
        public virtual ICollection<TravelExpenses> TravelExpenses { get; set; }
        public virtual ICollection<TravelExpensesLog> TravelExpensesLog { get; set; }
        public virtual ICollection<TravelExpensesExpenseAccount> TravelExpensesExpenseAccount { get; set; }
        public virtual ICollection<ANP> ANP { get; set; }
        public virtual ICollection<ANP_LOG> ANP_LOG { get; set; }
        public virtual ICollection<Folios_SpareParts> Folios_SpareParts { get; set; }
        public virtual ICollection<SA_POS> SA_POS { get; set; }
        public virtual ICollection<POSItems_Denied> POSItems_Denied { get; set; }
        public virtual ICollection<UserFinancial> UserFinancial { get; set; }
        public virtual ICollection<Arqueos> Arqueos { get; set; }
        public virtual ICollection<Withdrawal> Withdrawal { get; set; }
        public virtual ICollection<BoxCut> BoxCut { get; set; }
        public virtual ICollection<Inventory> Inventory { get; set; }
        public virtual ICollection<InventoryDifference> InventoryDifference { get; set; }
        public virtual ICollection<InventorySellers> InventorySellers { get; set; }
        public virtual ICollection<PriceList_Log> PriceList_Log { get; set; }
        public virtual ICollection<FileExtensions> FileExtensions { get; set; }

        #region Credito
        public virtual ICollection<CreCredito> Creditos { get; set; }
        public virtual ICollection<CreFoliosAutorizacion> SolicitanteCancelacionCredito { get; set; }
        public virtual ICollection<CreFoliosAutorizacion> AproboCancelacionCredito { get; set; }
        public virtual ICollection<CreSolicitud> SolicitudesCredito { get; set; }
        public virtual ICollection<Cre_VentaCancelada> CreVentaCancelada { get; set; }



        #endregion

        public virtual ICollection<LogisticOVProgram> LogisticOVProgram { get; set; }
        public virtual ICollection<SA_POSPayJoyAudit> SA_POSPayJoyAudit { get; set; }
        public virtual ICollection<PreInventorySchedule> PreInventorySchedule { get; set; }
        public virtual ICollection<Customer> CustomerCreated { get; set; }

        public virtual ICollection<LogisticAcuse> LogisticAcuse { get; set; }
        public virtual ICollection<LogisticAcuseFiles> LogisticAcuseFiles { get; set; }
        public virtual ICollection<ConvertProductClearance> ConvertProductClearance { get; set; }

        public virtual ICollection<InventoryDifferenceLog> InventoryDifferenceLog { get; set; }

        public virtual ICollection<Vales> ValesCreate { get; set; }
        public virtual ICollection<Vales> ValesAuthorization { get; set; }
        public virtual ICollection<POS_RecargasRegion> POS_RecargasRegion { get; set; }
        public virtual ICollection<CreConvenioComisionTransacciones> CreConvenioComisionTransacciones { get; set; }
        public virtual ICollection<CreConvenioComisionTransacciones> CreConvenioComisionTransaccionesUserConciliacion { get; set; }
        public virtual ICollection<CreConvenioComisionTransacciones> CreConvenioComisionTransaccionesUserRevision { get; set; }

        public virtual ICollection<POConsignacionLog> POConsignacionLog { get; set; }
        public virtual ICollection<Kpi_CenterCostExp> Kpi_CenterCostExp { get; set; }
        public virtual ICollection<Kpi_CenterCostExp> Kpi_CenterCostExpCreate { get; set; }


        public virtual ICollection<InventoryAuditorUsers> InventoryAuditorUsers { get; set; }

        public virtual ICollection<SA_POS> POSProspectador { get; set; }
        public virtual ICollection<LogisticLog> LogisticLog { get; set; }
        public virtual ICollection<Coupons> Coupons { get; set; }
        public virtual ICollection<Maintenance> Maintenance { get; set; }
        public virtual ICollection<MaintenanceTechnician> MaintenanceTechnician { get; set; }
        public virtual ICollection<MaintenanceFile> MaintenanceFile { get; set; }

        #region AMEX
        public virtual ICollection<Trav_Card> Trav_Card { get; set; }
        public virtual ICollection<Trav_Card> Trav_CardManager { get; set; }
        public virtual ICollection<Trav_Log> Trav_Log { get; set; }
        public virtual ICollection<Trav_re_User_Item> Trav_re_User_Item { get; set; }
        #endregion

        public virtual ICollection<ApiKey> ApiKey { get; set; }

    }
}
 