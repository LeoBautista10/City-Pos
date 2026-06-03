using ITNS.ERP.Model;
using ITNS.ERP.Model.Credit;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Warehouse : CommonTableTrackingWithId
    {
        public Warehouse()
        {
            this.WarehouseTypeProduct = new HashSet<WarehouseTypeProduct>();
            this.WarehouseItem = new HashSet<WarehouseItem>();
            this.Inventory = new HashSet<Inventory>();
            this.Sale = new HashSet<Sale>();
            this.User = new HashSet<User>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
            this.DocumentWarehouse = new HashSet<DocumentWarehouse>();
            this.Location_PT = new HashSet<Location>();
            this.Location_MP = new HashSet<Location>();
            this.MassTransfer_Start = new HashSet<MassTransfer>();
            this.MassTransfer_End = new HashSet<MassTransfer>();
            this.Consolidated = new HashSet<Consolidated>();
            this.WarehouseRolesInCharge = new HashSet<WarehouseRolesInCharge>();
            this.TransformationMaterial = new HashSet<TransformationMaterial>();
            this.PPInvoice = new HashSet<PPInvoice>();
            this.Logistic_Destiny = new HashSet<Logistic_Destiny>();
            this.LogisticOR = new HashSet<Logistic>();
            this.Warehouse_Ubication = new HashSet<Warehouse_Ubication>();
            this.SA_POS = new HashSet<SA_POS>();
            this.CustomerProspect = new HashSet<Customer>();
            this.POSItems_Denied = new HashSet<POSItems_Denied>();
            this.WarehouseFinancial = new HashSet<WarehouseFinancial>();
            this.WarehouseDevice = new HashSet<WarehouseDevice>();
            this.Arqueos = new HashSet<Arqueos>();
            this.Withdrawal = new HashSet<Withdrawal>();
            this.BoxCut = new HashSet<BoxCut>();
            this.SpecialOfferSpecificWarehouses = new HashSet<SpecialOfferSpecificWarehouses>();
            this.PPInvoiceBranch = new HashSet<PPInvoiceBranch>();
            this.SA_POSPayJoyBalanceItems = new HashSet<SA_POSPayJoyBalanceItems>();
            this.SA_POSPayJoyBalanceItems_DeviceFound = new HashSet<SA_POSPayJoyBalanceItems>();
            this.Retail_DownPRangeFinancialWhs = new HashSet<Retail_DownPRangeFinancialWhs>();
            #region Credito
            this.Creditos = new HashSet<CreCredito>();
            this.SolicitudesCredito = new HashSet<CreSolicitud>();
            this.EvaluacionHistoricos = new HashSet<CreEvaluacionHistorico>();
            this.CreConvenioComisionTransacciones = new HashSet<CreConvenioComisionTransacciones>();
            this.ReestructurasCredito = new HashSet<CreReestructura>();
            this.CreVentaCancelada = new HashSet<Cre_VentaCancelada>();
            this.SolicitudesFacturacionCredito = new HashSet<CreFacturacionSolicitud>();

            #endregion Credito

            this.PreInventoryProgram = new HashSet<PreInventoryProgram>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.BankTransactionBranch = new HashSet<BankTransactionBranch>();
            this.Kpi_BranchExpense = new HashSet<Kpi_BranchExpense>();
            this.Kpi_EDR_Log = new HashSet<Kpi_EDR_Log>();
            this.BranchSalesWeb = new HashSet<BranchSalesWeb>();
            this.Coupons = new HashSet<Coupons>();
            this.BranchTypeSales = new HashSet<BranchTypeSales>();
            this.SA_POSLessPagoBalanceItems = new HashSet<SA_POSLessPagoBalanceItems>();
            this.SA_POSLessPagoBalanceItems_DeviceFound = new HashSet<SA_POSLessPagoBalanceItems>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int Sys_TypeWarehouseId_FK { get; set; }
        public int Cat_AccountId_FK { get; set; }
        public int InitialReceipt { get; set; }
        public int InitialLot { get; set; }
        public bool Active { get; set; }
        public bool DoingInventory { get; set; }

        public int Cat_CityId_FK { get; set; }
        public int? Cat_ProviderId_FK { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public int PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public bool? Logistic { get; set; }
        public bool Inspection { get; set; }
        public decimal? Expense { get; set; }
        public int? Cat_RegionId_FK { get; set; }
        public bool Ubication { get; set; }
        public string TimeZoneId { get; set; }
        public int? Cat_AccountSaleId_FK { get; set; }
        public int? Cat_AccountCustomerId_FK { get; set; }
        public string FullAddres
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City.Name, this.City.State.Abbreviated, this.PostalCode);
            }
        }

        public string FullAddresWithCountry
        {
            get
            {
                return string.Format("{0}, #{1}/{2}, {3} {4}, {5} {6}", this.Street, this.OutdoorNumber, this.Colony, this.City.Name, this.City.State.Name,this.City.State.Country.Name, this.PostalCode);
            }
        }

        public int? Cat_CustomerId_Fk { get; set; }
        public bool QualityCertificate { get; set; }
        public bool OriginCertificate { get; set; }
        public bool IsABreathalyzer { get; set; }
        public decimal Payment { get; set; }

        public string Longitud { get; set; }
        public string Latitud { get; set; }

        public int? Cat_Cre_ConvenioId_FK { get; set; }
        public int? Cre_SocioId_FK { get; set; }

        public int? Cre_TemplateCredito_FK { get; set; }

        #region Branch
        public int? Cat_BranchClassificationId_FK { get; set; }
        public int? Cat_BranchTypeId_FK { get; set; }
        public int? Cat_ZoneId_FK { get; set; }
        public int? Cat_PlazaId_FK { get; set; }
        public int? Cat_DivisionId_FK { get; set; }
        public decimal LimitCash { get; set; }
        public int LimitEqCredential { get; set; }
        public double? POS_NextFolio { get; set; }
        public int? ValueTaxesId_Fk { get; set; }

        public bool SalesWithin_Soriana { get; set; }
        public string SorianaID { get; set; }

        public bool SecondFiscalAddress { get; set; }

        public int? Cat_FiscalAddressId_Fk { get; set; }
        public decimal? Limit_TAE { get; set; }
        public bool NoEDR { get; set; }

        #endregion

        #region PriceList 
        public int? Cat_PriceListId_FK { get; set; }
        public int? Cat_PLSpeecialOfferId_FK { get; set; }
        #endregion
        public virtual Region Region { get; set; }
        public virtual Company Company { get; set; }
        public virtual TypeWarehouse TypeWarehouse { get; set; }
        public virtual Account Account { get; set; }
        public virtual City City { get; set; }
        public virtual Provider Provider { get; set; }
        public virtual Customer  Customer { get; set; }
        public virtual Cre_Convenio Cre_Convenio { get;set; }
        public virtual Cre_Socio Cre_Socio { get; set; }
        public virtual CreTemplateCredito CreTemplateCredito { get; set; }
        public virtual Account AccountSale { get; set; }
        public virtual Account AccountCustomer { get; set; }



        #region branch 

        public virtual BranchClassification BranchClassification { get; set; }
        public virtual BranchType BranchType { get; set; }
        public virtual Zone Zone { get; set; }
        public virtual Division Division { get; set; }
        public virtual Plaza Plaza { get; set; }
        public virtual ValueTaxes ValueTaxes { get; set; }

        public virtual FiscalAddress FiscalAddress { get; set; }
        #endregion

        #region PriceList
        public virtual PriceList  PriceList { get; set; }
        public virtual PriceList SpeecialOffer { get; set; }
        #endregion

        public virtual ICollection<Kpi_EDR_Log> Kpi_EDR_Log { get; set; }
        public virtual ICollection<WarehouseDevice> WarehouseDevice { get; set; }
        public virtual ICollection<WarehouseFinancial> WarehouseFinancial { get; set; }
        public virtual ICollection<Warehouse_Ubication> Warehouse_Ubication { get; set; }
        public virtual ICollection<WarehouseTypeProduct> WarehouseTypeProduct { get; set; }
        public virtual ICollection<WarehouseItem> WarehouseItem { get; set; }
        public virtual ICollection<Inventory> Inventory { get; set; }
        public virtual ICollection<Sale> Sale { get; set; }
        public virtual ICollection<User> User { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
        public virtual ICollection<DocumentWarehouse> DocumentWarehouse { get; set; }
        public virtual ICollection<Location> Location_PT { get; set; }
        public virtual ICollection<Location> Location_MP { get; set; }
        public virtual ICollection<MassTransfer> MassTransfer_Start { get; set; }
        public virtual ICollection<MassTransfer> MassTransfer_End { get; set; }
        public virtual ICollection<Consolidated> Consolidated { get; set; }
        public virtual ICollection<WarehouseRolesInCharge> WarehouseRolesInCharge { get; set; }
        public virtual ICollection<TransformationMaterial> TransformationMaterial { get; set; }
        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        public virtual ICollection<Logistic> LogisticOR { get; set; }
        public virtual ICollection<Logistic_Destiny> Logistic_Destiny { get; set; }
        public virtual ICollection<SA_POS> SA_POS { get; set; }
        public virtual ICollection<Customer> CustomerProspect { get; set; }
        public virtual ICollection<POSItems_Denied> POSItems_Denied { get; set; }
        public virtual ICollection<Arqueos> Arqueos { get; set; }
        public virtual ICollection<Withdrawal> Withdrawal { get; set; }
        public virtual ICollection<BoxCut> BoxCut { get; set; }
        public virtual ICollection<SpecialOfferSpecificWarehouses> SpecialOfferSpecificWarehouses { get; set; }
        public virtual ICollection<PPInvoiceBranch> PPInvoiceBranch { get; set; }
        public virtual ICollection<SA_POSPayJoyBalanceItems> SA_POSPayJoyBalanceItems { get; set; }
        public virtual ICollection<SA_POSPayJoyBalanceItems> SA_POSPayJoyBalanceItems_DeviceFound { get; set; }
        public virtual ICollection<Retail_DownPRangeFinancialWhs> Retail_DownPRangeFinancialWhs { get; set; }
        #region Credito
        public virtual ICollection<CreCredito> Creditos { get; set; }
        public virtual ICollection<CreSolicitud> SolicitudesCredito { get; set; }
        public virtual ICollection<CreEvaluacionHistorico> EvaluacionHistoricos { get; set; }
        public virtual ICollection<CreConvenioComisionTransacciones> CreConvenioComisionTransacciones { get; set; }
        public virtual ICollection<CreReestructura> ReestructurasCredito { get; set; }
        public virtual ICollection<Cre_VentaCancelada> CreVentaCancelada { get; set; }
        public virtual ICollection<CreFacturacionSolicitud> SolicitudesFacturacionCredito { get; set; }


        #endregion

        public virtual ICollection<PreInventoryProgram> PreInventoryProgram { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<BankTransactionBranch> BankTransactionBranch { get; set; }
        public virtual ICollection<Kpi_BranchExpense> Kpi_BranchExpense { get; set; }
        public virtual ICollection<BranchSalesWeb> BranchSalesWeb { get; set; }
        public virtual ICollection<Coupons> Coupons { get; set; }
        public virtual ICollection<BranchTypeSales> BranchTypeSales { get; set; }
        public ICollection<SA_POSLessPagoBalanceItems> SA_POSLessPagoBalanceItems { get; set; }
        public ICollection<SA_POSLessPagoBalanceItems> SA_POSLessPagoBalanceItems_DeviceFound { get; set; }

    }
}
