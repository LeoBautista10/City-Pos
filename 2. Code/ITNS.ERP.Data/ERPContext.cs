
using ITNS.ERP.Data.Configurations;
using ITNS.ERP.Data.Configurations.Catalog;
using ITNS.ERP.Data.Configurations.Catalog.Credit;
using ITNS.ERP.Data.Configurations.Credit;
using ITNS.ERP.Data.Configurations.Credit.apis.Bird;
using ITNS.ERP.Data.Configurations.Credit.apis.CirculoCredito;
using ITNS.ERP.Data.Configurations.Credit.apis.Conekta;
using ITNS.ERP.Data.Configurations.Credit.apis.ConektaTarjeta;
using ITNS.ERP.Data.Configurations.Credit.apis.ConketaEfectivo;
using ITNS.ERP.Data.Configurations.Credit.apis.MetaMap;
using ITNS.ERP.Data.Configurations.Credit.apis.MoonFlow;
using ITNS.ERP.Data.Configurations.Credit.apis.OXXOPay;
using ITNS.ERP.Data.Configurations.Credit.apis.STP;
using ITNS.ERP.Data.Configurations.HeyBank.CAAS;
using ITNS.ERP.Data.Configurations.HeyBank.DAAS;
using ITNS.ERP.Data.Configurations.HeyBank.DATR;
using ITNS.ERP.Data.Configurations.HeyBank.TAAS;
using ITNS.ERP.Data.Configurations.HeyBank.VAAS;
using ITNS.ERP.Data.Configurations.Purchases.Requisition;
using ITNS.ERP.Data.Configurations.SampleApplication;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Model.Catalog.Credit;
using ITNS.ERP.Model.Credit;
using ITNS.ERP.Model.Credit.apis.Bird;
using ITNS.ERP.Model.Credit.apis.CirculoCredito;
using ITNS.ERP.Model.Credit.apis.Conekta;
using ITNS.ERP.Model.Credit.apis.ConektaEfectivo;
using ITNS.ERP.Model.Credit.apis.ConektaTarjeta;
using ITNS.ERP.Model.Credit.apis.MetaMap;
using ITNS.ERP.Model.Credit.apis.MoonFlow;
using ITNS.ERP.Model.Credit.apis.OXXOPay;
using ITNS.ERP.Model.Credit.apis.STP;
using ITNS.ERP.Model.HeyBank.CAAS;
using ITNS.ERP.Model.HeyBank.DAAS;
using ITNS.ERP.Model.HeyBank.DATR;
using ITNS.ERP.Model.HeyBank.TAAS;
using ITNS.ERP.Model.HeyBank.VAAS;
using ITNS.ERP.Model.Purchases;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace ITNS.ERP.Data
{
    public class ERPContext : DbContext
    {
        public ERPContext()
            : base("ERPConnection")
        {
        }

        #region Entity Sets

        #region Administration
        public IDbSet<Menu> Menu { get; set; }
        public IDbSet<NotificationTemplate> NotificationTemplate { get; set; }
        public IDbSet<Roles> Roles { get; set; }
        public IDbSet<User> User { get; set; }
        public IDbSet<User_Type> User_Type { get; set; }
        public IDbSet<UserRole> UserRole { get; set; }
        public IDbSet<RoleMenu> RoleMenu { get; set; }
        public IDbSet<UserCompanyStructure> UserCompanyStructure { get; set; }
        public IDbSet<Parameter> Parameter { get; set; }
        public IDbSet<VideoTutorials> VideoTutorials { get; set; }

        public IDbSet<UserInCharge> UserInCharge { get; set; }

        public IDbSet<UserGroup> UserGroup { get; set; }
        public IDbSet<UserFinancial> UserFinancial { get; set; }
        public IDbSet<RolesByTime> RolesByTime { get; set; }
        #endregion

        #region Catalog

        #region Gral
        public IDbSet<AccountGroup> AccountGroup { get; set; }
        public IDbSet<Pol_Diario> Pol_Diario { get; set; }
        public IDbSet<UnitOfMeasure> UnitOfMeasure { get; set; }
        public IDbSet<UnitOfMeasureConversion> UnitOfMeasureConversion { get; set; }
        public IDbSet<UnitOfMeasureConversionByItem> UnitOfMeasureConversionByItem { get; set; }
        public IDbSet<Group> Group { get; set; }
        public IDbSet<SubGroup> SubGroup { get; set; }
        public IDbSet<ThirdGroup> ThirdGroup { get; set; }
        public IDbSet<Type> Type { get; set; }
        public IDbSet<Class> Class { get; set; }
        public IDbSet<TypeProduct> TypeProduct { get; set; }
        public IDbSet<Currency> Currency { get; set; }
        public IDbSet<CurrencyBill> CurrencyBill { get; set; }
        public IDbSet<Location> Location { get; set; }
        public IDbSet<Department> Department { get; set; }
        public IDbSet<PaymentTerms> PaymentTerms { get; set; }
        public IDbSet<Incoterm> Incoterm { get; set; }
        public IDbSet<Country> Country { get; set; }
        public IDbSet<State> State { get; set; }
        public IDbSet<City> City { get; set; }

        public IDbSet<Customer> Customer { get; set; }
        public IDbSet<CustomerBillTo> CustomerBillTo { get; set; }
        public IDbSet<CustomerShipTo> CustomerShipTo { get; set; }
        public IDbSet<ProductSpecification> ProductSpecification { get; set; }
        public IDbSet<Process> Process { get; set; }
        public IDbSet<Machine> Machine { get; set; }
        public IDbSet<Reason> Reason { get; set; }
        public IDbSet<Concept> Concept { get; set; }
        public IDbSet<Account> Account { get; set; }
        public IDbSet<AccountType> AccountType { get; set; }
        public IDbSet<AccountItemType> AccountItemType { get; set; }
        public IDbSet<CreditNoteConcept> CreditNoteConcept { get; set; }
        public IDbSet<LaborAndIndirectCosts> LaborAndIndirectCosts { get; set; }
        public IDbSet<CustomsRegime> CustomsRegime { get; set; }
        public IDbSet<ExchangeRateHistoric> ExchangeRateHistoric { get; set; }
        public IDbSet<TypeMaintenance> TypeMaintenance { get; set; }
        public IDbSet<ObjectMaintenance> ObjectMaintenance { get; set; }
        public IDbSet<LegendInvoice> LegendInvoice { get; set; }
        public IDbSet<TypeRequest> TypeRequest { get; set; }
        public IDbSet<Indicators> Indicators { get; set; }
        public IDbSet<CustomerType> CustomerType { get; set; }
        public IDbSet<SaleType> SaleType { get; set; }
        public IDbSet<AssetClassification> AssetClassification { get; set; }
        public IDbSet<Buyers> Buyers { get; set; }
        public IDbSet<TypeFile> TypeFile { get; set; }
        public IDbSet<CargoShip> CargoShip { get; set; }
        public IDbSet<Naviera> Naviera { get; set; }
        public IDbSet<Region> Region { get; set; }
        public IDbSet<CostCenter> CostCenter { get; set; }
        public IDbSet<InvoicePComment> InvoicePComment { get; set; }
        public IDbSet<ConfigPACS> ConfigPACs { get; set; }
        public IDbSet<AssetsManagers> Responsible { get; set; }

        public IDbSet<PriceList> PriceList { get; set; }
        public IDbSet<PriceListItems> PriceListItems { get; set; }
        public IDbSet<PriceList_Log> PriceList_Log { get; set; }

        public IDbSet<TypeOfAssetDisposal> TypeOfAssetDisposal { get; set; }

        public IDbSet<ApiKey> ApiKey { get; set; }

        public IDbSet<ConfigurationLedgerLMX> ConfigurationLedgerLMX { get; set; }
        #endregion

        #region Article
        public IDbSet<Article> Article { get; set; }
        public IDbSet<ArticleCustomer> ArticleCustomer { get; set; }
        public IDbSet<ArticlePrice> ArticlePrice { get; set; }
        public IDbSet<ArticleProviderAgreement> ArticleProviderAgreement { get; set; }
        public IDbSet<ArticleTypeProduct> ArticleTypeProduct { get; set; }
        public IDbSet<ArticleProductSpecification> ArticleProductSpecification { get; set; }
        public IDbSet<Brand> Brand { get; set; }
        public IDbSet<ArticleImage> ArticleImage { get; set; }
        public IDbSet<ExtraField> ExtraField { get; set; }
        public IDbSet<ArticleExtraField> ArticleExtraField { get; set; }
        public IDbSet<ArticleTaxes> ArticleTaxes { get; set; }
        public IDbSet<ArticleComponent> ArticleComponent { get; set; }
        
        public IDbSet<ArticleSellerCenter> ArticleSellerCenter { get; set; }

        public IDbSet<Classification_1> Classification_1 { get; set; }
        public IDbSet<Classification_2> Classification_2 { get; set; }
        public IDbSet<Classification_3> Classification_3 { get; set; }
        public IDbSet<Classification_4> Classification_4 { get; set; }
        public IDbSet<Classification_5> Classification_5 { get; set; }
        public IDbSet<Classification_6> Classification_6 { get; set; }
        public IDbSet<Classification_7> Classification_7 { get; set; }
        public IDbSet<Classification_8> Classification_8 { get; set; }
        public IDbSet<Classification_9> Classification_9 { get; set; }
        public IDbSet<Classification_10> Classification_10 { get; set; }
        public IDbSet<Classification_11> Classification_11 { get; set; }
        public IDbSet<Classification_12> Classification_12 { get; set; }
        public IDbSet<Classification_13> Classification_13 { get; set; }
        public IDbSet<Classification_14> Classification_14 { get; set; }
        public IDbSet<Classification_15> Classification_15 { get; set; }
        public IDbSet<ArticleFile> ArticleFile { get; set; }
        public IDbSet<BarCodesFromProviders> BarCodesFromProviders { get; set; }
        public IDbSet<ItemBarcodes> ItemBarcodes { get; set; }
        #endregion

        #region Company
        public IDbSet<Company> Company { get; set; }
        public IDbSet<CompanyStructure> CompanyStructure { get; set; }
        public IDbSet<CompanyAuthorizationRange> CompanyAuthorizationRange { get; set; }
        public IDbSet<CompanyStartFolio> CompanyStartFolio { get; set; }
        public IDbSet<CompanySystemAlteration> CompanySystemAlteration { get; set; }
        public IDbSet<CompanyConfigAccount> CompanyConfigAccount { get; set; }
        public IDbSet<CompanyGeneralAccount> CompanyGeneralAccount { get; set; }
        public IDbSet<CompanyDevices> CompanyDevices { get; set; }
        public IDbSet<CompanyLabel> CompanyLabel { get; set; }
        public IDbSet<CompanyConfigPOS> CompanyConfigPOS { get; set; }
        #endregion

        #region Request Quotation Catalogs
        public IDbSet<RQ_Product> RQ_Product { get; set; }
        public IDbSet<RQ_Application> RQ_Application { get; set; }
        public IDbSet<RQ_BusinessType> RQ_BusinessType { get; set; }
        public IDbSet<RQ_DesignBasis> RQ_DesignBasis { get; set; }
        public IDbSet<RQ_AdhesiveBase> RQ_AdhesiveBase { get; set; }
        public IDbSet<RQ_AdhesiveType> RQ_AdhesiveType { get; set; }
        public IDbSet<RQ_TypeSupport> RQ_TypeSupport { get; set; }
        public IDbSet<RQ_AdhesiveArea> RQ_AdhesiveArea { get; set; }
        public IDbSet<RQ_Tolerance> RQ_Tolerance { get; set; }
        public IDbSet<RQ_TypeMarket> RQ_TypeMarket { get; set; }
        public IDbSet<RQ_Presentation> RQ_Presentation { get; set; }
        public IDbSet<RQ_Arrangement> RQ_Arrangement { get; set; }
        public IDbSet<RQ_Packaging> RQ_Packaging { get; set; }
        public IDbSet<RQ_PPAP> RQ_PPAP { get; set; }
        public IDbSet<RQ_LabelIRGSA> RQ_LabelIRGSA { get; set; }
        public IDbSet<RQ_TypeFlooring> RQ_TypeFlooring { get; set; }
        public IDbSet<RQ_TypeBox> RQ_TypeBox { get; set; }
        #endregion

        #region Taxes

        public IDbSet<TaxClass> TaxClass { get; set; }
        public IDbSet<Taxes> Taxes { get; set; }
        public IDbSet<ValueTaxes> ValueTaxes { get; set; }
        #endregion

        #region Maintenance
        public IDbSet<Priority> Priority { get; set; }

        #endregion

        #region CartaPorte
        public IDbSet<IdentificacionVehicular> IdentificacionVehicular { get; set; }
        public IDbSet<Remolques> Remolques { get; set; }
        public IDbSet<Seguros> Seguros { get; set; }
        public IDbSet<TiposFigura> TiposFigura { get; set; }
        public IDbSet<AutoTransporte> AutoTransporte { get; set; }
        #endregion

        #region SellerCenter
        public IDbSet<ExternalConnection> ExternalConnection { get; set; }
        public IDbSet<LogSyncSellerCenter> LogSyncSellerCenter { get; set; }
        public IDbSet<LogSyncSellerCenterItem> LogSyncSellerCenterItem { get; set; }
        #endregion

        #region Provider
        public IDbSet<Provider> Provider { get; set; }
        public IDbSet<ProviderGroup> ProviderGroup { get; set; }
        public IDbSet<ProviderLogistic> ProviderLogistic { get; set; }
        public IDbSet<ProviderItems> ProviderItems { get; set; }
        public IDbSet<ProviderAccountExpense> ProviderAccountExpense { get; set; }
        public IDbSet<ProviderReciveFrom> ProviderReciveFrom { get; set; }
        #endregion

        #region PettyCash
        public IDbSet<ExpenseType> ExpenseType { get; set; }
        #endregion

        #region Service
        public IDbSet<TypeContract> TypeContract { get; set; }
        public IDbSet<TypeServices> TypeServices { get; set; }
        public IDbSet<Channel> Channel { get; set; }
        public IDbSet<ServiceOffice> ServiceOffice { get; set; }
        public IDbSet<Questions> Questions { get; set; }
        public IDbSet<TypeOfTransport> TypeOfTransport { get; set; }
        public IDbSet<ContractExceptionService> ContractExceptionService { get; set; }
        #endregion

        #region ANP
        public IDbSet<TypeDocumentApproval> TypeDocumentApproval { get; set; }
        #endregion

        #region Retail
        public IDbSet<Zone> Zone { get; set; }
        public IDbSet<Division> Division { get; set; }
        public IDbSet<Plaza> Plaza { get; set; }
        public IDbSet<BranchType> BranchType { get; set; }
        public IDbSet<BranchClassification> BranchClassification { get; set; }
        public IDbSet<RetailTypeSale> RetailTypeSale { get; set; }
        public IDbSet<RetailTypeSaleTypeItems> RetailTypeSaleTypeItems { get; set; }
        public IDbSet<RetailPaymentMethod>  RetailPaymentMethod { get; set; }
        public IDbSet<RetailTypeSalePaymentMethods> RetailTypeSalePaymentMethods { get; set; }
        public IDbSet<RetailTypeSaleSpecificItems> RetailTypeSaleSpecificItems { get; set; }
        public IDbSet<RetailTypeSaleFiles> RetailTypeSaleFiles { get; set; }
        public IDbSet<TypeDevices> TypeDevices { get; set; }
        public IDbSet<Financial> Financial { get; set; }
        public IDbSet<Group_SpecialOffer> Group_SpecialOffer { get; set; }
        public IDbSet<Group_SpecialOfferItems> Group_SpecialOfferItems { get; set; }

        public IDbSet<SpecialOffer> SpecialOffer { get; set; }
        public IDbSet<SpecialOfferDays> SpecialOfferDays { get; set; }
        public IDbSet<SpecialOfferItems> SpecialOfferItems { get; set; }
        public IDbSet<SpecialOfferItemsGift> SpecialOfferItemsGift { get; set; }

        public IDbSet<SpecialOfferSpecificCustomers> SpecialOfferSpecificCustomers { get; set; }
        public IDbSet<SpecialOfferSpecificWarehouses> SpecialOfferSpecificWarehouses { get; set; }


        public IDbSet<RetailTypeSaleGroupOne> RetailTypeSaleGroupOne { get; set; }
        public IDbSet<RetailTypeSaleSubGroup> RetailTypeSaleSubGroup { get; set; }
        public IDbSet<RetailTypeSaleSubGroupTwo> RetailTypeSaleSubGroupTwo { get; set; }

        public IDbSet<RetailReasonForCancellation> RetailReasonForCancellation { get; set; }

        public IDbSet<RetailTypeSaleSubGroupTwoDown> RetailTypeSaleSubGroupTwoDown { get; set; }

        public IDbSet<RetailPayWeekly> Weekly { get; set; }
        public IDbSet<RetailDownPaymentPercentages> RetailDownPaymentPercentages { get; set; }
        public IDbSet<RetailCustomerTags> RetailCustomerTags { get; set; }
        public IDbSet<RetailTypeFilesExtensions> RetailTypeFilesExtensions { get; set; }

        public IDbSet<PayJoy_Discount_Tab> PayJoy_Discount_Tab { get; set; }
        public IDbSet<PreInventorySchedule> PreInventorySchedule { get; set; }
        public IDbSet<PreInventoryScheduleGroup2> PreInventoryScheduleGroup2 { get; set; }

        public IDbSet<CellPhoneMinutes> CellPhoneMinutes { get; set; }

        public IDbSet<RetailTypeSaleGroupOneDown> RetailTypeSaleGroupOneDown { get; set; }
        public IDbSet<RetailTypeSaleSubGroupDown> RetailTypeSaleSubGroupDown { get; set; }

        public IDbSet<Retail_DownPaymentRanges> Retail_DownPaymentRanges { get; set; }
        public IDbSet<Retail_DownPRangeFinancial> Retail_DownPRangeFinancial { get; set; }
        public IDbSet<Retail_DownPRangeFinancialWhs> Retail_DownPRangeFinancialWhs { get; set; }
        public IDbSet<RetailCustomerTag_PaymentRenference> RetailCustomerTag_PaymentRenference { get; set; }
        public IDbSet<Retail_FinancialKeys> Retail_FinancialKeys { get; set; }
        public IDbSet<Retail_PayjoyModel> Retail_PayjoyModels { get; set; }
        public IDbSet<Retail_Article_PayjoyModel> Retail_Article_PayjoyModel { get; set; }
        public IDbSet<BranchTypeSales> BranchTypeSales { get; set; }
        public IDbSet<Retail_DownPRangeFinancialModels> Retail_DownPRangeFinancialModels { get; set; }

        public IDbSet<Parameters_LessPago> Parameters_LessPago { get; set; }
        public IDbSet<Parameters_LessPagoGroup> Parameters_LessPagoGroup { get; set; }
        #endregion

        #region manifiesto
        public IDbSet<Discounts> Discounts { get; set; }
        public IDbSet<CustomerDiscount> CustomerDiscounts { get; set; }
        public IDbSet<CustomerDiscountItems> CustomerDiscountItems { get; set; }
        #endregion

        #region Warehouse
        public IDbSet<Missing> Missing { get; set; }
        public IDbSet<BranchSalesWeb> BranchSalesWeb { get; set; }
        public IDbSet<FiscalAddress> FiscalAddress { get; set; }
        #endregion

        #region Vale

        public IDbSet<ClassificationVale> ClassificationVale { get; set; }
        public IDbSet<GroupVale> GroupVale { get; set; }
        #endregion

        #endregion

        #region Warehouse
        public IDbSet<Warehouse> Warehouse { get; set; }
        public IDbSet<WarehouseTypeProduct> WarehouseTypeProduct { get; set; }
        public IDbSet<WarehouseItem> WarehouseItem { get; set; }
        public IDbSet<WarehouseItem_Historical> WarehouseItem_Historical { get; set; }
        public IDbSet<Warehouse_Lot> Warehouse_Lot { get; set; }
        public IDbSet<Warehouse_LotItem> Warehouse_LotItem { get; set; }
        public IDbSet<Warehouse_Historical> Warehouse_Historical { get; set; }
        public IDbSet<Warehouse_Reserved> Warehouse_Reserved { get; set; }
        public IDbSet<Warehouse_Reserved_Historical> Warehouse_Reserved_Historical { get; set; }
        public IDbSet<Warehouse_LotPallet> Warehouse_LotPallet { get; set; }
        public IDbSet<Adjust> Adjust { get; set; }
        public IDbSet<Transfer> Transfer { get; set; }
        public IDbSet<ConvertMP> ConvertMP { get; set; }
        public IDbSet<WarehousePOItem_Historical> WarehousePOItem_Historical { get; set; }
        public IDbSet<Warehouse_Ubication> Warehouse_Ubication { get; set; }
        public IDbSet<WarehouseDevice> WarehouseDevice { get; set; }
        public IDbSet<WarehouseFinancial> WarehouseFinancial { get; set; }

        public IDbSet<CostoSerieLesPago> CostoSerieLesPago { get; set; }

        #region Thicknesses
        public IDbSet<Warehouse_Thicknesses> Warehouse_Thicknesses { get; set; }
        public IDbSet<Warehouse_ThicknessesItem> Warehouse_Thicknesses_Item { get; set; }
        public IDbSet<Warehouse_Thicknesses_Historical> Warehouse_Thicknesses_Historical { get; set; }
        public IDbSet<Warehouse_Thicknesses_ConstantsForChart> Warehouse_Thicknesses_ConstantsForChart { get; set; }
        #endregion

        #region DocumentWarehouse
        public IDbSet<DocumentWarehouse> DocumentWarehouse { get; set; }
        public IDbSet<DocumentWarehouseItem> DocumentWarehouseItem { get; set; }
        public IDbSet<DocumentWarehouseStatus> DocumentWarehouseStatus { get; set; }
        public IDbSet<DocumentWarehouseItemLot> DocumentWarehouseItemLot { get; set; }
        public IDbSet<ReturnDocumentWarehouse> ReturnDocumentWarehouse { get; set; }
        public IDbSet<ReturnDocumentWarehouseItem> ReturnDocumentWarehouseItem { get; set; }
        #endregion

        #region MassTransfer
        public IDbSet<MassTransfer> MassTransfer { get; set; }
        public IDbSet<MassTransferItem> MassTransferItem { get; set; }
        public IDbSet<MassTransferItemSol> MassTransferItemSol { get; set; }
        public IDbSet<MassTransferAdjustment> MassTransferAdjustment { get; set; }
        public IDbSet<MassTransferInvoiceTraslate> MassTransferInvoiceTraslate { get; set; }
        #endregion

        #region Inventory
        public IDbSet<Inventory> Inventory { get; set; }
        public IDbSet<InventoryItem> InventoryItem { get; set; }
        public IDbSet<InventoryCount> InventoryCount { get; set; }
        public IDbSet<InventoryDifference> InventoryDifference { get; set; }
        public IDbSet<InventorySellers> InventorySellers { get; set; }
        public IDbSet<InventoryFile> InventoryFile { get; set; }
        public IDbSet<InventoryWHS_Item> InventoryWHS_Item { get; set; }

        public IDbSet<InventoryDifferenceLog> InventoryDifferenceLog { get; set; }



        public IDbSet<PreInventoryProgram> PreInventoryProgram { get; set; }
        public IDbSet<PreInventoryPorgram_Inventory> PreInventoryPorgram_Inventory { get; set; }
        public IDbSet<InventoryAuditorUsers> InventoryAuditorUsers { get; set; }
        public IDbSet<AuditInventoryGroups> AuditInventoryGroups { get; set; }

        #endregion

        #region Consolidated
        public IDbSet<Consolidated> Consolidated { get; set; }
        public IDbSet<ConsolidatedItem> ConsolidatedItem { get; set; }
        #endregion

        #region TransformationMAterials

        public IDbSet<TransformationMaterial> TransformationMaterial { get; set; }
        public IDbSet<TransformationMaterialItem> TransformationMaterialItem { get; set; }
        public IDbSet<TransformationMaterialItemLot> TransformationMaterialItemLot { get; set; }
        #endregion

        public IDbSet<ConvertProductClearance> ConvertProductClearance { get; set; }

        #endregion

        #region Purchases

        #region Requisition
        public IDbSet<Requisition> Requisition { get; set; }
        public IDbSet<RequisitionItem> RequisitionItem { get; set; }
        public IDbSet<Requisition_ManualArticle> Requisition_ManualArticle { get; set; }
        public IDbSet<RequisitionFile> RequisitionFile { get; set; }
        #endregion

        #region Quotation
        public IDbSet<Quotation> Quotation { get; set; }
        public IDbSet<QuotationProvider> QuotationProvider { get; set; }
        public IDbSet<QuotationFile> QuotationFile { get; set; }
        #endregion

        #region PurchaseOrder
        public IDbSet<PurchaseOrder> PurchaseOrder { get; set; }
        public IDbSet<PurchaseOrderItem> PurchaseOrderItem { get; set; }
        public IDbSet<PurchaseOrderFile> PurchaseOrderFile { get; set; }
        public IDbSet<PurchaseOrderHistorical> PurchaseOrderHistorical { get; set; }
        public IDbSet<PurchaseOrderExternal> PurchaseOrderExternal { get; set; }
        public IDbSet<RegionDestination> RegionDestination { get; set; }
        public IDbSet<PurchaseOrderTaxes> PurchaseOrderTaxes { get; set; }
        #endregion

        #region Complement
        public IDbSet<Complement> Complement { get; set; }
        #endregion

        public IDbSet<SummaryClosedContracts> SummaryClosedContracts { get; set; }
        public IDbSet<POConsignacionLog> POConsignacionLog { get; set; }
        public IDbSet<POConsignacionLogItem> POConsignacionLogItem { get; set; }

        #region ProviderP
        public IDbSet<OperatingExpenseGroup> OperatingExpenseGroup { get; set; }
        #endregion

        #endregion

        #region Sales
        public IDbSet<Sale> Sale { get; set; }
        public IDbSet<SaleItem> SaleItem { get; set; }
        public IDbSet<Sale_ProjectConcept> Sale_ProjectConcept { get; set; }
        public IDbSet<Sale_ProjectConceptItem> Sale_ProjectConceptItem { get; set; }
        public IDbSet<SaleFiles> SaleFiles { get; set; }

        public IDbSet<Sale_InvoiceTo> Sale_InvoiceTo { get; set; }
        public IDbSet<LogisticOVProgram> LogisticOVProgram { get; set; }

        public IDbSet<LogisticAcuse> LogisticAcuse { get; set; }

        public IDbSet<LogisticAcuseFiles> LogisticAcuseFiles { get; set; }

        #region Coupons
        public IDbSet<Coupons> Coupons { get; set; }
        #endregion

        #region POS
        public IDbSet<SA_POS> SA_POS { get; set; }
        public IDbSet<SA_POSItems> SA_POSItems { get; set; }
        public IDbSet<SA_POSItemsLot> SA_POSItemsLot { get; set; }
        public IDbSet<POSItems_Denied> POSItems_Denied { get; set; }
        public IDbSet<SA_POSCreditPayJoy> SA_POSCreditPayJoy { get; set; }
        public IDbSet<SA_POSPaymentsMethod> SA_POSPaymentsMethod { get; set; }
        public IDbSet<SA_POSAuditFiles> SA_POSAuditFiles { get; set; }
        public IDbSet<SA_POSMonthlyPayment> SA_POSMonthlyPayment { get; set; }
        public IDbSet<SA_POSSwap> SA_POSSwapPayJoy { get; set; }
        public IDbSet<SA_POSInvoice> SA_POSInvoice { get; set; }

        public IDbSet<SA_POSPayJoyBalance> SA_POSPayJoyBalance { get; set; }
        public IDbSet<SA_POSPayJoyBalanceItems> SA_POSPayJoyBalanceItems { get; set; }
        public IDbSet<SA_POSPayJoyAudit> SA_POSPayJoyAudit { get; set; }
        public IDbSet<SA_POSPaymentsMethodExtraInfo> SA_POSPaymentsMethodExtraInfo { get; set; }
        public IDbSet<SA_POS_Log> SA_POS_Log { get; set; }

        public IDbSet<SA_POSHitBalance> SA_POSHitBalance { get; set; }

        public IDbSet<SA_POSHitBalanceItems> SA_POSHitBalanceItems { get; set; }

        public IDbSet<SA_POSLocation> SA_POSLocation { get; set; }
        public IDbSet<SA_POSLessPagoBalance> SA_POSLessPagoBalance { get; set; }
        public IDbSet<SA_POSLessPagoBalanceItems> SA_POSLessPagoBalanceItems { get; set; }

        #endregion

        #region ExitNotes
        public IDbSet<ExitNoteItem> ExitNoteItem { get; set; }
        #endregion

        #region PickingList
        public IDbSet<PickingList> PickingList { get; set; }
        public IDbSet<PickingListItem> PickingListItem { get; set; }
        public IDbSet<PickingListItemLot> PickingListItemLot { get; set; }
        public IDbSet<PickingListItem_ProjectGroupItem> PickingListItem_ProjectGroupItem { get; set; }
        //public IDbSet<PickingList_TransferInformation> PickingList_TransferInformation { get; set; }

        public IDbSet<PickingListItemManifiesto> PickingListItemManifiesto { get; set; }
        public IDbSet<PickingItem_DataLabel> PickingItem_DataLabel { get; set; }
        #endregion

        #region Closed
        public IDbSet<Arqueos> Arqueos { get; set; }
        public IDbSet<ArqueoItem> ArqueoItem { get; set; }
        public IDbSet<Withdrawal> Withdrawal { get; set; }
        public IDbSet<BoxCut> BoxCut { get; set; }
        public IDbSet<BoxCutItem> BoxCutItem { get; set; }
        public IDbSet<BoxCutFile> BoxCutFile { get; set; }
        public IDbSet<WithdrawalBill> BoxCutBill { get; set; }
        public IDbSet<BoxCutPOS> BoxCutPOS { get; set; }
        public IDbSet<BoxCutWithdrawal> BoxCutWithdrawal { get; set; }
        public IDbSet<BoxCutTransaction> BoxCutTransaction { get; set; }
        #endregion

        #region Manifiesto
        public IDbSet<Sale_ManifiestoDiscount> Sale_ManifiestoDiscount { get; set; }
        public IDbSet<Sale_ManifiestoDiscountItems> Sale_ManifiestoDiscountItems { get; set; }
        #endregion
        #endregion

        #region Invoice
        public IDbSet<CFDI_TransactionInvoice> CFDI_TransactionInvoice { get; set; }
        public IDbSet<CFDI_Invoice> CFDI_Invoice { get; set; }
        public IDbSet<CFDI_InvoiceItem> CFDI_InvoiceItem { get; set; }
        public IDbSet<CFDI_InvoiceRelation> CFDI_InvoiceRelation { get; set; }
        public IDbSet<CFDI_Manual> CFDI_Manual { get; set; }
        public IDbSet<CFDI_InvoiceItemTaxes> CFDI_InvoiceItemTaxes { get; set; }
        public IDbSet<CFDI_InvoiceTransferInformation> CFDI_InvoiceTransferInformation { get; set; }

        public IDbSet<CFDI_InvoiceTransferInformation_Goods> CFDI_InvoiceTransferInformation_Goods { get; set; }
        public IDbSet<CFDI_InvoiceTransferInformation_Locations> CFDI_InvoiceTransferInformation_Locations { get; set; }
        public IDbSet<CFDI_InvoiceTransferInformation_GoodsIdentificationGuides> CFDI_InvoiceTransferInformation_GoodsIdentificationGuides { get; set; }
        public IDbSet<CFDI_InvoiceTransferInformation_GoodsQuantityTransported> CFDI_InvoiceTransferInformation_GoodsQuantityTransported { get; set; }
        public IDbSet<CFDI_InvoiceTransferInformation_GoodsPedimentos> CFDI_InvoiceTransferInformation_GoodsPedimentos { get; set; }
        public IDbSet<CFDI_InvoiceInvoicesRelated> CFDI_InvoiceReplaces { get; set; }
        public IDbSet<CFDI_CreditNoteExtraInfo> CFDI_CreditNoteExtraInfo { get; set; }
        #endregion

        #region System
        public IDbSet<PurchaseStatus> PurchaseStatus { get; set; }
        public IDbSet<HistoricalTypeMovement> HistoricalTypeMovement { get; set; }
        public IDbSet<GeneralAccount> GeneralAccount { get; set; }
        public IDbSet<ErrorLog> ErrorLog { get; set; }
        public IDbSet<MaintenanceStatus> MaintenanceStatus { get; set; }
        public IDbSet<RequestQuotationStatus> RequestQuotationStatus { get; set; }
        public IDbSet<TypeInvoice> TypeInvoice { get; set; }
        public IDbSet<Sale_Status> Sale_Status { get; set; }
        
        public IDbSet<PolicyType> PolicyType { get; set; }
        public IDbSet<TypeSale> TypeSale { get; set; }
        public IDbSet<TypeTransaction> TypeTransaction { get; set; }
        public IDbSet<MassTransferStatus> MassTransferStatus { get; set; }
        public IDbSet<InventoryStatus> InventoryStatus { get; set; }
        public IDbSet<TypeInventory> TypeInventory { get; set; }
        public IDbSet<AssetsStatus> AssetsStatus { get; set; }
        public IDbSet<TypeLogistic> TypeLogistic { get; set; }
        public IDbSet<Logistic_Status> Logistic_Status { get; set; }
        public IDbSet<TypeField> TypeField { get; set; }
        public IDbSet<ItemTypeTaxes> ItemTypeTaxes { get; set; }
        public IDbSet<TypeInvoiceProvider> TypeInvoiceProvider { get; set; }
        public IDbSet<ContractStatus> ContractStatus { get; set; }
        public IDbSet<TypeCount> TypeCount { get; set; }
        public IDbSet<FoliosStatus> FoliosStatus { get; set; }
        public IDbSet<FoliosSubStatus> FoliosSubStatus { get; set; }
        public IDbSet<TechnicalStatus> TechnicalStatus { get; set; }
        public IDbSet<AppoimentStatus> AppoimentStatus { get; set; }
        public IDbSet<PackingBoxStatus> PackingBoxStatus { get; set; }
        public IDbSet<Transit> Transit { get; set; }
        public IDbSet<TypeProductMassTransfer> TypeProductMassTransfer { get; set; }
        public IDbSet<TypeMassTransfer> TypeMassTransfer { get; set; }

        public IDbSet<GroupDays> GroupDays { get; set; }

        



        #region ANP
        public IDbSet<ANPStatus> ANPStatus { get; set; }
        #endregion

        #region SAT
        public IDbSet<SAT_PaymentMethod> SAT_PaymentMethod { get; set; }
        public IDbSet<SAT_WayToPay> SAT_WayToPay { get; set; }
        public IDbSet<SAT_UseCFDI> SAT_UseCFDI { get; set; }
        public IDbSet<SAT_TypeDocument> SAT_TypeDocument { get; set; }
        public IDbSet<SAT_TypeRelation> SAT_TypeRelation { get; set; }
        public IDbSet<SAT_TaxRegime> SAT_TaxRegime { get; set; }
        public IDbSet<SAT_CustomsUnitMeasurement> SAT_CustomsUnitMeasurement { get; set; }

        public IDbSet<SAT_CE_MotivoTraslado> SAT_CE_MotivoTraslado { get; set; }

        #region Carta Porte
        public IDbSet<SAT_CPorte_CveTransporte> SAT_CPorte_CveTransporte { get; set; }
        public IDbSet<SAT_CPorte_TipoEmbalaje> SAT_CPorte_TipoEmbalaje { get; set; }
        public IDbSet<SAT_CPorte_FiguraTransporte> SAT_CPorte_FiguraTransporte { get; set; }
        public IDbSet<SAT_CPorte_ConfiguracionVehicular> SAT_CPorte_ConfiguracionVehicular { get; set; }
        public IDbSet<SAT_CPorte_SubTipoRemolque> SAT_CPorte_SubTipoRemolque { get; set; }
        public IDbSet<SAT_CPorte_TiposFigura> SAT_CPorte_TiposFigura { get; set; }
        public IDbSet<SAT_CPorte_TipoPermiso> SAT_CPorte_TipoPermiso { get; set; }
        public IDbSet<SAT_CPorte_TipoPermisoClaveTransporte> SAT_CPorte_TipoPermisoClaveTransporte { get; set; }

        public IDbSet<SAT_CPorte_MaterialPeligroso> SAT_CPorte_MaterialPeligroso { get; set; }
        public IDbSet<SAT_CPorte_ClaveTipoCarga> SAT_CPorte_ClaveTipoCarga { get; set; }
        public IDbSet<SAT_CPorte_DocAduaneros> SAT_CPorte_DocAduaneros { get; set; }
        public IDbSet<SAT_CPorte_regimenAduanero> SAT_CPorte_regimenAduanero { get; set; }
        public IDbSet<SAT_CPorte_TipoMateria> SAT_CPorte_TipoMateria { get; set; }



        #endregion
        #endregion
        #endregion

        #region Reception
        public IDbSet<Reception> Reception { get; set; }
        public IDbSet<ReceptionItem> ReceptionItem { get; set; }
        public IDbSet<ReceptionItemItems> ReceptionItemItems { get; set; }
        public IDbSet<ReceptionFile> ReceptionFile { get; set; }
        public IDbSet<ReceptionItemManifiesto> ReceptionItemManifiesto { get; set; }
        public IDbSet<ReceptionFFile> ReceptionFFile { get; set; }
        public IDbSet<ReceptionItem_DataLabel> ReceptionItem_DataLabel { get; set; }
        #endregion

        #region Bank
        public IDbSet<Bank> Bank { get; set; }
        public IDbSet<BankTransaction> BankTransaction { get; set; }
        public IDbSet<Bank_File> Bank_File { get; set; }
        public IDbSet<PettyCash> PettyCash { get; set; }
        public IDbSet<BankTransactionBranch> BankTransactionBranch { get; set; }
        #endregion

        #region ProviderPortal
        public IDbSet<PPInvoice> PPInvoice { get; set; }
        public IDbSet<PPInvoiceFile> PPInvoiceFile { get; set; }
        public IDbSet<PPInvoiceHistorical> PPInvoiceHistorical { get; set; }
        public IDbSet<PPInvoiceStatus> PPInvoiceStatus { get; set; }
        public IDbSet<PPTransactionInvoice> PPTransactionInvoice { get; set; }
        public IDbSet<PPInvoiceCN> PPInvoiceCN { get; set; }
        public IDbSet<PPInvoiceOC> PPInvoiceOC { get; set; }
        public IDbSet<PPInvoice_Return> PPInvoice_Return { get; set; }
        public IDbSet<PPInvoice_ReturnItem> PPInvoice_ReturnItem { get; set; }
        public IDbSet<PPInvoice_ReturnItemLot> PPInvoice_ReturnItemLot { get; set; }
        public IDbSet<PPFactoring> PPFactoring { get; set; }
        public IDbSet<PPTaxs> PPTaxs { get; set; }
        public IDbSet<PPInvoiceAdv> PPInvoiceAdv { get; set; }
        public IDbSet<PPTransactionDevolution> PPTransactionDevolution { get; set; }
        public IDbSet<PPInvoicePIK> PPInvoicePIK { get; set; }
        public IDbSet<PPInvoiceWAR> PPInvoiceWAR { get; set; }
        public IDbSet<PPInvoiceCP> PPInvoiceCP { get; set; }
        public IDbSet<PPInvoiceBranch> PPInvoiceBranch { get; set; }
        #endregion

        #region ProductionData
        public IDbSet<ProductionData> ProductionData { get; set; }
        public IDbSet<ProductionDataArticle> ProductionDataArticle { get; set; }
        public IDbSet<ProductionDataMachine> ProductionDataMachine { get; set; }
        public IDbSet<ProductionData_History> ProductionData_History { get; set; }
        public IDbSet<ProductionData_HistoryArticle> ProductionData_HistoryArticle { get; set; }
        public IDbSet<ProductionData_HistoryMachine> ProductionData_HistoryMachine { get; set; }
        public IDbSet<ProductionDataImages> ProductionDataImages { get; set; }
        #endregion

        #region Planning
        public IDbSet<PlanningMachine> PlanningMachine { get; set; }
        public IDbSet<PlanningMachineRecord> PlanningMachineRecord { get; set; }
        public IDbSet<PlanningMachineRecordExtras> PlanningMachineRecordExtras { get; set; }
        public IDbSet<PlanningFinishedProduct> PlanningFinishedProduct { get; set; }
        public IDbSet<PlanningWeek> PlanningWeek { get; set; }
        public IDbSet<PlanningWeekLog> PlanningWeekLog { get; set; }
        public IDbSet<PlanningHead> PlanningHead { get; set; }
        public IDbSet<PlanningMaterial> PlanningMaterial { get; set; }

        #region Close
        public IDbSet<PlanningClose> PlanningClose { get; set; }
        public IDbSet<PlanningClose_Material> PlanningClose_Material { get; set; }
        public IDbSet<PlanningClose_Machine> PlanningClose_Machine { get; set; }
        public IDbSet<MonthlyClosure> MonthlyClosure { get; set; }
        public IDbSet<MonthlyClosureInvoices> MonthlyClosureInvoices { get; set; }
        #endregion

        #endregion

        #region SyncPOL
        public IDbSet<SyncPOL> SyncPOL { get; set; }
        public IDbSet<SyncPOLDetail> SyncPOLDetail { get; set; }
        public IDbSet<SyncPOLStatus> SyncPOLStatus { get; set; }
        public IDbSet<PolicyProcessType> PolicyProcessType { get; set; }
        #endregion

        #region Finance
        public IDbSet<WinLostHistoryItem> WinLostHistoryItem { get; set; }
        public IDbSet<WinLostHistory> WinLostHistory { get; set; }
        public IDbSet<ExchangeCoverage> ExchangeCoverage { get; set; }
        public IDbSet<CXCCXPHistory> CXCCXPHistory { get; set; }
        #region PettyCash
        public IDbSet<PettyCashRequests> PettyCashRequests { get; set; }
        public IDbSet<PettyCashRequestsFolios> PettyCashRequestsFolios { get; set; }
        public IDbSet<PettyCashRequest_ExpenseReport> PettyCashRequest_ExpenseReport { get; set; }
        public IDbSet<PettyCashRequest_ExpenseReportItems> PettyCashRequest_ExpenseReportItems { get; set; }
        public IDbSet<PettyCashRequest_ExpenseReportFolios> PettyCashRequest_ExpenseReportFolios { get; set; }
        public IDbSet<PettyCash_MgrExpenseReport> PettyCash_MgrExpenseReport { get; set; }
        public IDbSet<PettyCash_MgrExpenseReportItems> PettyCash_MgrExpenseReportItems { get; set; }
        #endregion

        #region TravelExpenses
        public IDbSet<TravelExpenses> TravelExpenses { get; set; }
        public IDbSet<TravelExpensesTickets> TravelExpensesTickets { get; set; }
        public IDbSet<TravelExpensesReservationFiles> TravelExpensesReservationFiles { get; set; }
        public IDbSet<TravelExpensesLog> TravelExpensesLog { get; set; }
        public IDbSet<TravelExpensesExpenseAccount> TravelExpensesExpenseAccount { get; set; }
        public IDbSet<TravelExpensesExpenseAccountItem> TravelExpensesExpenseAccountItem { get; set; }

        #endregion

        #endregion

        #region ManualPolicy
        public IDbSet<ManualPolicy> ManualPolicy { get; set; }
        public IDbSet<ManualPolicyItem> ManualPolicyItem { get; set; }
        #endregion

        #region PolicyTemplate
        public IDbSet<PolicyTemplate> PolicyTemplate { get; set; }
        public IDbSet<PolicyItemTemplate> PolicyItemTemplate { get; set; }
        #endregion

        #region Maintenance
        public IDbSet<Maintenance> Maintenance { get; set; }
        public IDbSet<MaintenanceLog> MaintenanceLog { get; set; }
        public IDbSet<MaintenanceFile> MaintenanceFile { get; set; }
        public IDbSet<MaintenanceTechnician> MaintenanceTechnician { get; set; }
        public IDbSet<MaintenanceLogFile> MaintenanceLogFile { get; set; }
        #endregion

        #region RequestQuotation
        public IDbSet<RequestQuotation> RequestQuotation { get; set; }
        public IDbSet<RequestQuotationLog> RequestQuotationLog { get; set; }
        public IDbSet<RequestQuotationStandardDays> RequestQuotationStandardDays { get; set; }
        public IDbSet<RequestQuotationMaterialData> RequestQuotationMaterialData { get; set; }
        public IDbSet<RequestQuotationMaterialDataMaterial> RequestQuotationMaterialDataMaterial { get; set; }
        public IDbSet<RequestQuotationPurchases> RequestQuotationPurchases { get; set; }
        public IDbSet<RequestQuotationPurchasesItems> RequestQuotationPurchasesItems { get; set; }
        public IDbSet<RequestQuotationFiles> RequestQuotationFiles { get; set; }
        public IDbSet<RequestQuotationEngineer> RequestQuotationEngineer { get; set; }
        public IDbSet<RequestQuotationProcessItem> RequestQuotationProcessItem { get; set; }
        public IDbSet<RequestQuotationProcess> RequestQuotationProcess { get; set; }
        public IDbSet<RequestQuotationProduction> RequestQuotationProduction { get; set; }
        public IDbSet<RequestQuotationPlanning> RequestQuotationPlanning { get; set; }
        public IDbSet<RequestQuotationQuoter> RequestQuotationQuoter { get; set; }
        public IDbSet<RequestQuotationParametersSalesExpensesAndAdmon> RequestQuotationParametersSalesExpensesAndAdmon { get; set; }
        #endregion

        #region SampleApplication
        public IDbSet<SampleApplication> SampleApplication { get; set; }
        public IDbSet<SampleApplicationAdhesive> SampleApplicationAdhesive { get; set; }
        public IDbSet<SampleApplicationEngineer> SampleApplicationEngineer { get; set; }
        public IDbSet<SampleApplicationFile> SampleApplicationFile { get; set; }
        public IDbSet<SampleApplicationLog> SampleApplicationLog { get; set; }
        public IDbSet<SampleApplicationMaterial> SampleApplicationMaterial { get; set; }
        public IDbSet<SampleApplicationProcess> SampleApplicationProcess { get; set; }
        public IDbSet<SampleApplicationStatus> SampleApplicationStatus { get; set; }
        public IDbSet<SampleApplicationTooling> SampleApplicationTooling { get; set; }
        #endregion

        #region KPIS
        public IDbSet<KPIS_Parameters> KPIS_Parameters { get; set; }
        public IDbSet<KPIS_ParametersItems> KPIS_ParametersItems { get; set; }
        public IDbSet<KPIS_Areas> KPIS_Areas { get; set; }
        public IDbSet<Kpi_BranchExpense> Kpi_BranchExpense { get; set; }
        public IDbSet<Kpi_EDR_Log> Kpi_EDR_Log { get; set; }
        #endregion

        #region Insaurce

        public IDbSet<Insaurce> Insaurce { get; set; }
        #endregion

        #region Asset
        public IDbSet<AssetDevaluations> AssetDevaluations { get; set; }
        public IDbSet<Assets> Assets { get; set; }
        public IDbSet<AssetsTemExist> AssetsTemExist { get; set; }
        public IDbSet<AssetsServices> AssetsServices { get; set; }
        public IDbSet<AssetsFile> AssetsFile { get; set; }
        #endregion

        #region Logistic
        public IDbSet<Logistic> Logistic { get; set; }
        public IDbSet<Logistic_File> Logistic_Files { get; set; }
        public IDbSet<Logistic_Destiny> Logistic_Destiny { get; set; }
        public IDbSet<Logistic_DesPik> Logistic_DesPik { get; set; }
        public IDbSet<Logistic_DesTrans> Logistic_DesTrans { get; set; }
        public IDbSet<Logistic_DesOV> Logistic_DesOV { get; set; }
        public IDbSet<LogisticLog> LogisticLog { get; set; }
        #endregion

        #region Logs
        public IDbSet<Log> Log { get; set; }
        public IDbSet<LogItem> LogItem { get; set; }
        #endregion

        #region NextAction
        public IDbSet<NextAction> NextAction { get; set; }
        #endregion

        #region Service
        public IDbSet<Contract> Contract { get; set; }
        public IDbSet<Contract_Contact> Contract_Contact { get; set; }
        public IDbSet<Contract_File> Contract_File { get; set; }
        public IDbSet<Contract_Notification> Contract_Notification { get; set; }
        public IDbSet<Folios> Folios { get; set; }
        public IDbSet<Folios_File> Folios_File { get; set; }
        public IDbSet<Folios_Comments> Folios_Comments { get; set; }

        public IDbSet<Technical> Technical { get; set; }

        public IDbSet<AssignedTechnicians> AssignedTechnicians { get; set; }

        public IDbSet<Contract_Series> Contract_Series { get; set; }

        public IDbSet<Appoiment> Appoiment { get; set; }

        public IDbSet<Appoiment_Folios> Appoiment_Folios { get; set; }
        public IDbSet<Folios_Log> Folios_Log { get; set; }
        public IDbSet<Folios_Diagnostics_Solution> Folios_Diagnostics_Solution { get; set; }

        public IDbSet<Folios_File_Support> Folios_File_Support { get; set; }
        public IDbSet<Folios_Questions_Answer> Folio_Questions_Answer { get; set; }
        public IDbSet<Folios_Breathalyser> Folios_Breathalyser { get; set; }
        public IDbSet<Folios_Log_Breathalyser> Folios_Log_Breathalyser { get; set; }

        public IDbSet<Folios_SpareParts> Folios_SpareParts { get; set; }
        #endregion

        #region Data to sync
        public DbSet<DataToSync> DataToSync { get; set; }
        public DbSet<DataToSyncLog> DataToSyncLog { get; set; }
        #endregion

        #region PackingBox
        public IDbSet<PackingBox> PackingBox { get; set; }
        public IDbSet<PackingBox_File> PackingBox_File { get; set; }
        public IDbSet<PackingBox_PickingItem> PackingBox_PickingItem { get; set; }
        public IDbSet<PackingBox_WarehouseItem> PackingBox_WarehouseItem { get; set; }
        public IDbSet<PackingBox_ShipTo> PackingBox_ShipTo { get; set; }
        public IDbSet<PackingBoxLog> PackingBoxLog { get; set; }
        #endregion

        #region Label
        public IDbSet<Label_Icon> Label_Icon { get; set; }
        public IDbSet<Label_Info> Label_Info { get; set; }
        public IDbSet<Label_Desing> Label_Desing { get; set; }
        public IDbSet<Label_ArtIcon> Label_ArtIcon { get; set; }

        #endregion

        #region Kpi
        public IDbSet<Kpi_Expense> Kpi_Expense { get; set; }
        public IDbSet<Kpi_ExpensePO> Kpi_ExpensePO { get; set; }
        public IDbSet<Kpi_ExpenseArt> Kpi_ExpenseArt { get; set; }
        public IDbSet<Kpi_ExpenseAcount> Kpi_ExpenseAcount { get; set; }
        public IDbSet<Kpi_CenterCostExp> Kpi_CenterCostExp { get; set; }
        #endregion

        #region ANP
        public IDbSet<ANP> ANP { get; set; }
        public IDbSet<ANP_Materials> ANP_Materials { get; set; }
        public IDbSet<ANP_Engineering> ANP_Engineering { get; set; }
        public IDbSet<ANP_Files> ANP_Files { get; set; }
        public IDbSet<ANP_LOG> ANP_LOG { get; set; }
        public IDbSet<ANP_Planning> ANP_Planning { get; set; }
        public IDbSet<ANP_Planning_Machines> ANP_Planning_Machines { get; set; }
        public IDbSet<ANP_Production> ANP_Production { get; set; }
        public IDbSet<ANP_Quality> ANP_Quality { get; set; }
        public IDbSet<ANP_Process> ANP_Process { get; set; }
        public IDbSet<ANP_Process_Machines> ANP_Process_Machines { get; set; }

        #endregion

        #region Prices
        public IDbSet<Tariff> Tariff { get; set; }
        public IDbSet<Import> Import { get; set; }
        public IDbSet<Freight> Freight { get; set; }
        #endregion

        #region Credito
        public IDbSet<CreAccesorios> CreAccesorios { get; set; }
        public IDbSet<CreAmortizacion> CreAmortizacion { get; set; }
        public IDbSet<CreCanalesPublicidad> CreCanalesPublicidad { get; set; }
        public IDbSet<CreCanalPago> CreCanalPago { get; set; }
        public IDbSet<CreCelFotos> CreCelFotos { get; set; }
        public IDbSet<CreCelularEvaluacion> CreCelularEvaluacion { get; set; }
        public IDbSet<CreCliente> CreCliente { get; set; }
        public IDbSet<CreComisiones> CreComisiones { get; set; }
        public IDbSet<CreComprobantes> CreComprobantes { get; set; }
        public IDbSet<CreComprobantesRelacionados> CreComprobantesRelacionados { get; set; }
        public IDbSet<CreConsultaBuro> CreConsultaBuro { get; set; }
        public IDbSet<CreContratos> CreContratos { get; set; }
        public IDbSet<CreCredito> CreCredito { get; set; }
        public IDbSet<CreDispositivo> CreDispositivo { get; set; }
        public IDbSet<CreEvaluacion> CreEvaluacion { get; set; }
        public IDbSet<CreLogLlamadas> CreLogLlamadas { get; set; }
        public IDbSet<CreMensajesRecordatorios> CreMensajesRecordatorios { get; set; }
        public IDbSet<CrePagoAmortizacion> CrePagoAmortizacion { get; set; }
        public IDbSet<CreParametros> CreParametros { get; set; }
        public IDbSet<CreProdComisiones> CreProdComisiones { get; set; }
        public IDbSet<CreProdPlazos> CreProdPlazos { get; set; }
        public IDbSet<CreProducto> CreProducto { get; set; }
        public IDbSet<CrePublicidad> CrePublicidad { get; set; }
        public IDbSet<CreRangoBuro> CreRangoBuro { get; set; }
        public IDbSet<CreReferencias> CreReferencias { get; set; }
        public IDbSet<CreTipoProducto> CreTipoProducto { get; set; }
        public IDbSet<CreOrdenDePago> CreOrdenDePago { get; set; }
        public IDbSet<CreBuroInternoPersona> CreBuroInternoPersona { get; set; }
        public IDbSet<CreBuroInternoCelular> CreBuroInternoCelular { get; set; }
        public IDbSet<CrePlazos> CrePlazos { get; set; }
        public IDbSet<CreFoliosAutorizacion> CreFoliosAutorizacion { get; set; }
        public IDbSet<CreCancelacionCredito> CreCancelacionCredito { get; set; }
        public IDbSet<CreCancelacionFotoCel> CreCancelacionFotoCel { get; set; }
        public IDbSet<CreSA_POS_Credito> CreSAPOSCredito { get; set; }
        public IDbSet<CrePagos> CrePagos{ get; set; }
        public IDbSet<CreHstoriaConsultaBuro> CreHstoriaConsultaBuro { get; set; }
        public IDbSet<CreEvaluacionHistorico> CreEvaluacionHistorico { get; set; }
        public IDbSet<CreEvaluacionHistoricoCelGarantia> CreEvaluacionHistoricoCelGarantia { get; set; }

        public IDbSet<Cre_Notificaciones> Cre_Notificaciones { get; set; }
        public IDbSet<CreCliente_MetaMap> CreClienteMetaMap{ get; set; }

        public IDbSet<CreImagenesAdicionales> CreImagenesAdicionales { get; set; }

        public IDbSet<CreCandadoActivo> CreCandadoActivo { get; set; }

        public IDbSet<CreTipoCandado> CreTipoCandado { get; set; }

        public IDbSet<CreCandado> CreCandado { get; set; }

        public IDbSet<CreArticulo> CreArticulo { get; set; }

        public IDbSet<CreMarca> CreMarca { get; set; }

        public IDbSet<CreArticulo_Candado> CreArticuloCandado { get; set; }

        public IDbSet<CreSolicitud> CreSolicitud { get; set; }

        public IDbSet<CreCodigoPostal> CreCodigoPostal { get; set; }

        public IDbSet<Cre_Inversionista> Cre_Inversionista { get; set; }
        public IDbSet<Cre_Socio> Cre_Socio { get; set; }

        public IDbSet<CreAuditoriaScripts> Cre_AuditoriaScripts { get; set; }
        public IDbSet<CreAuditoriaResultados> Cre_AuditoriaResultados { get; set; }
        public IDbSet<Cre_Convenio> Cre_Convenio { get; set; }
        public IDbSet<CreInversionistaEnConvenio> Cre_InversionistaEnConvenio { get; set; }
        public IDbSet<CreMovimientosCapitalInversionista> Cre_MovimientosCapitalInversionista { get; set; }
        public IDbSet<CreMovimientosCapitalConvenio> Cre_MovimientosCapitalConvenio { get; set; }
        public IDbSet<Cre_SocioConvenios> Cre_SocioConvenios { get; set; }
        public IDbSet<CreContratosConvenios> Cre_ContratosConvenios { get; set; }
        public IDbSet<CreConvenioComisionConfig> Cre_ConvenioComisionConfig { get; set; }
        public IDbSet<CreConvenioComisionTransacciones> Cre_ConvenioComisionTransacciones { get; set; }

        public IDbSet<CreTipoProductoCaracteristica> Cre_TipoProductoCaracteristica { get; set; }
        public IDbSet<CreArticuloCaracteristica> Cre_ArticuloCaracteristica { get; set; }
        public IDbSet<CreArticuloSocio> Cre_ArticuloSocio { get; set; }
        public IDbSet<CreArticuloPrecio> Cre_ArticuloPrecio{ get; set; }
        public IDbSet<CreReestructura> Cre_Reestructura { get; set; }
        public IDbSet<CreConvenioComisionConciliacionLog> Cre_ConvenioComisionConciliacionLog { get; set; }
        public IDbSet<CreEstatusCreditoLog> Cre_EstatusCreditoLog { get; set; }
        public IDbSet<CreReactivacionCreditoLog> Cre_ReactivacionCreditoLog { get; set; }


        public IDbSet<Cre_WorkFlow_Event_Measurement> Cre_WorkFlowEventMeasurement { get; set; }
        public IDbSet<Cre_WorkFlow_Measurement> Cre_WorkFlowMeasurement { get; set; }
        public IDbSet<Cre_WorkFlow_Type> Cre_WorkFlowType { get; set; }
        public IDbSet<Cre_WorkFlow_TypeEvent> Cre_WorkFlowTypeEvent { get; set; }
        public IDbSet<Cre_VentaCancelada> Cre_VentaCancelada { get; set; }
        public IDbSet<CreCatMotivoVentaCancelada> Cre_CatMotivoVentaCancelada { get; set; }
        public IDbSet<CreAppMsgPopup> Cre_AppMsgPopup { get; set; }
        public IDbSet<CreAppMsgToSend> Cre_AppMsgToSend { get; set; }
        public IDbSet<CrePreguntasFrecuentes> Cre_PreguntasFrecuentes { get; set; }

        public IDbSet<Cre_ConektaEfectivoConfig> Cre_ConektaEfectivoConfig { get; set; }
        public IDbSet<Cre_ConektaEfectivoLog> Cre_ConektaEfectivoLog { get; set; }
        public IDbSet<Cre_ConektaEfectivoOrdenDePago> Cre_ConektaEfectivoOrdenDePago { get; set; }
        public IDbSet<Cre_ConektaEfectivoTransacciones> Cre_ConektaEfectivoTransacciones { get; set; }

        public IDbSet<Cre_ConektaTarjetaConfig> Cre_ConektaTarjetaConfig { get; set; }
        public IDbSet<Cre_ConektaTarjetaLog> Cre_ConektaTarjetaLog { get; set; }
        public IDbSet<Cre_ConektaTarjetaOrdenDePago> Cre_ConektaTarjetaOrdenDePago { get; set; }
        public IDbSet<Cre_ConektaTarjetaTransacciones> Cre_ConektaTarjetaTransacciones { get; set; }


        public IDbSet<Cre_OXXOPayConfig> Cre_OXXOPayConfig { get; set; }
        public IDbSet<Cre_OXXOPayLog> Cre_OXXOPayLog { get; set; }
        public IDbSet<Cre_OXXOPayReferencias> Cre_OXXOPayReferencias { get; set; }
        public IDbSet<Cre_OXXOPayTransacciones> Cre_OXXOPayTransacciones { get; set; }

        public IDbSet<CreTemplateCredito> CreTemplateCredito { get; set; }
        public IDbSet<CrePlazosTemplateCredito> CrePlazosTemplateCredito { get; set; }
        public IDbSet<CreArticuloTemplateCredito> CreArticuloTemplateCredito { get; set; }

        public IDbSet<CreAppLog> CreAppLog { get; set; }

        public IDbSet<CrePlazosArticuloTemplateCredito> CrePlazosArticuloTemplateCredito { get; set; }
        public IDbSet<Cre_BirdMensajes> CreBirdMensajes { get; set; }
        public IDbSet<Cre_Dinamico> CreDinamico { get; set; }

        public IDbSet<Cre_DinamicoBeneficios> CreDinamicoBeneficios { get; set; }
        public IDbSet<Cre_DinamicoPuntosRenovacion> CreDinamicoPuntosRenovacion { get; set; }
        public IDbSet<Cre_DinamicoPuntosCreditos> CreDinamicoPuntosCreditos { get; set; }
        public IDbSet<Cre_DinamicoPonderacionCliente> CreDinamicoPonderacionCliente { get; set; }
        public IDbSet<Cre_DinamicoPuntosCliente> CreDinamicoPuntosCliente { get; set; }

        public IDbSet<CreLesPagoCarga> CreLesPagoCarga { get; set; }
        public IDbSet<CreLesPagoCargaDetalle> CreLesPagoCargaDetalle { get; set; }

        public IDbSet<CreFacturacionSolicitud> CreFacturacionSolicitud { get; set; }
        public IDbSet<CreFacturacionDetalleVenta> CreFacturacionDetalleVenta { get; set; }

        public IDbSet<CreValidacionColumna> CreValidacionColumna { get; set; }
        public IDbSet<Cre_ConektaEfectivoReferencias> CreConektaEfectivoReferencias { get; set; }
        public IDbSet<Cre_ConektaTarjetaReferencias> CreConektaTarjetaReferencias { get; set; }


        public IDbSet<CreCanalPagoBanco> CreCanalPagoBanco{ get; set; }

        #endregion

        #region HeyBank
        //DATR
        public IDbSet<HeyBankDATRConfig> HeyBankDATRConfig { get; set; }
        public IDbSet<HeyBankDATRLog> HeyBankDATRLog { get; set; }
        public IDbSet<HeyBankDATRTransacciones> HeyBankDATRTransacciones { get; set; }

        //TAAS
        public IDbSet<HeyBankTAASConfig> HeyBankTAASConfig { get; set; }
        public IDbSet<HeyBankTAASLog> HeyBankTAASLog { get; set; }
        public IDbSet<HeyBankTAASTransacciones> HeyBankTAASTransacciones { get; set; }

        //VAAS
        public IDbSet<HeyBankVAASConfig> HeyBankVAASConfig { get; set; }
        public IDbSet<HeyBankVAASLog> HeyBankVAASLog { get; set; }
        public IDbSet<HeyBankVAASTransacciones> HeyBankVAASTransacciones { get; set; }

        //DAAS
        public IDbSet<HeyBankDAASConfig> HeyBankDAASConfig { get; set; }
        public IDbSet<HeyBankDAASLog> HeyBankDAASLog { get; set; }
        public IDbSet<HeyBankDAASTransacciones> HeyBankDAASTransacciones { get; set; }

        //CAAS
        public IDbSet<HeyBankCAASConfig> HeyBankCAASConfig { get; set; }
        public IDbSet<HeyBankCAASLog> HeyBankCAASLog { get; set; }
        public IDbSet<HeyBankCAASTransacciones> HeyBankCAASTransacciones { get; set; }
        #endregion

        #region Conectores_Credito

        public IDbSet<Cre_BuroCreditoLog> CreBuroCreditoLog { get; set; }
        public IDbSet<Cre_BuroCreditoConfig> CreBuroCreditoConfig { get; set; }
        public IDbSet<Cre_BuroCreditoTransacciones> CreBuroCreditoTransacciones { get; set; }

        public IDbSet<Cre_ConektaLog> CreConektaLog { get; set; }
        public IDbSet<Cre_ConektaConfig> CreConektaConfig { get; set; }
        public IDbSet<Cre_ConektaTransacciones> CreConektaTransacciones { get; set; }

        public IDbSet<Cre_STPLog> CreSTPLog { get; set; }
        public IDbSet<Cre_STPConfig> CreSTPConfig { get; set; }
        public IDbSet<Cre_STPTransacciones> CreSTPTransacciones { get; set; }
        public IDbSet<Cre_STPSolicitudes> CreSTPSolicitudes { get; set; }
        public IDbSet<Cre_STPConciliacion> CreSTPConciliacion { get; set; }
        public IDbSet<Cre_STPHistoricoConsultaConciliacion> CreSTPHistoricoConsultaConciliacion { get; set; }


        public IDbSet<Cre_BirdLog> CreBirdLog { get; set; }
        public IDbSet<Cre_BirdConfig> CreBirdConfig { get; set; }
        public IDbSet<Cre_BirdTransacciones> CreBirdTransacciones { get; set; }

        public IDbSet<Cre_SafeUEMLog> CreSafeUEMLog { get; set; }
        public IDbSet<Cre_SafeUEMConfig> CreSafeUEMConfig { get; set; }
        public IDbSet<Cre_SafeUEMTransacciones> CreSafeUEMTransacciones { get; set; }

        public IDbSet<Cre_CirculoCreditoLog> CreCirculoCreditoLogg { get; set; }
        public IDbSet<Cre_CirculoCreditoConfig> CreCirculoCreditoConfig { get; set; }
        public IDbSet<Cre_CirculoCreditoTransacciones> CreCirculoCreditoTransacciones { get; set; }
        public IDbSet<Cre_Cat_CirculoCredito_TipoCredito> CreCatCirculoCreditoTipoCredito { get; set; }
        public IDbSet<Cre_Cat_CirculoCreditoEstadoCivil> CreCatCirculoCreditoEstadoCivil { get;set;}
        public IDbSet<Cre_Cat_CirculoCreditoFrecuenciaPagos> CreCatCirculoCreditoFrecuenciaPagos { get;set;}
        public IDbSet<Cre_Cat_CirculoCreditoPrevencion> CreCatCirculoCreditoPrevencion { get;set;}
        public IDbSet<Cre_Cat_CirculoCreditoResidencia> CreCatCirculoCreditoResidencia { get;set;}
        public IDbSet<Cre_Cat_CirculoCreditoTipoAsentamiento> CreCatCirculoCreditoTipoAsentamiento { get;set;}
        public IDbSet<Cre_Cat_CirculoCreditoTipoCuenta> CreCatCirculoCreditoTipoCuenta { get;set;}
        public IDbSet<Cre_Cat_CirculoCreditoTipoDomicilio> CreCatCirculoCreditoTipoDomicilio { get;set;}
        public IDbSet<Cre_Cat_CirculoCreditoTipoResponsabilidad> CreCatCirculoCreditoTipoResponsabilidad { get;set;}
        public IDbSet<Cre_Cat_CirculoCreditoUnidadMonetaria> CreCatCirculoCreditoUnidadMonetaria { get;set;}
        public IDbSet<CreCirculoCredito> CreCirculoCredito { get;set;}
        public IDbSet<Cre_CirculoCreditoCAN> CreCirculoCreditoCAN { get;set;}
        public IDbSet<Cre_CirculoCreditoConsulta> CreCirculoCreditoConsulta { get;set;}
        public IDbSet<Cre_CirculoCreditoCreditos> CreCirculoCreditoCreditos { get; set; }
        public IDbSet<Cre_CirculoCreditoDomicilios> CreCirculoCreditoDomicilios { get; set; }
        public IDbSet<Cre_CirculoCreditoEmpleos> CreCirculoCreditoEmpleos { get; set; }
        public IDbSet<CreCirculoCreditoPersona> CreCirculoCreditoPersona { get; set; }
        public IDbSet<Cre_CirculoCreditoScore> CreCirculoCreditoScore { get; set; }
        public IDbSet<Cre_CirculoCreditoScoreRazones> CreCirculoCreditoScoreRazones { get; set; }
        public IDbSet<Cre_Cat_CirculoCreditoRazones> CreCatCirculoCreditoRazones { get; set; }




        public IDbSet<Cre_SMSMasivosLog> CreSMSMasivosLogg { get; set; }
        public IDbSet<Cre_SMSMasivosConfig> CreSMSMasivosConfig { get; set; }
        public IDbSet<Cre_SMSMasivosTransacciones> CreSMSMasivosTransacciones { get; set; }

        public IDbSet<Cre_MoffinLog> CreMoffinLogg { get; set; }
        public IDbSet<Cre_MoffinConfig> CreMoffinConfig { get; set; }
        public IDbSet<Cre_MoffinTransacciones> CreMoffinTransacciones { get; set; }

        public IDbSet<Cre_MetaMapReferencia> CreMetaMapReferencia { get; set; }
        public IDbSet<Cre_MetaMapTransacciones> CreMetaMapTransacciones { get; set; }
        public IDbSet<Cre_MetaMapLog> CreMetaMapLog { get; set; }

        public IDbSet<Cre_SuperCreditosConfig> Cre_SuperCreditosConfig { get; set; }
        public IDbSet<Cre_SuperCreditosLog> Cre_SuperCreditosLog { get; set; }
        public IDbSet<Cre_SuperCreditosTransacciones> Cre_SuperCreditosTransacciones { get; set; }


        public IDbSet<Cre_TrustonicConfig> Cre_TrustonicConfig { get; set; }
        public IDbSet<Cre_TrustonicLog> Cre_TrustonicLog { get; set; }
        public IDbSet<Cre_TrustonicTransacciones> Cre_TrustonicTransacciones { get; set; }

        public IDbSet<Cre_DataCultrConfig> Cre_DataCultrConfig { get; set; }
        public IDbSet<Cre_DataCultrLog> Cre_DataCultrLog { get; set; }
        public IDbSet<Cre_DataCultrTransacciones> Cre_DataCultrTransacciones { get; set; }


        public IDbSet<Cre_MoonFlowConfig> Cre_MoonFlowConfig { get; set; }
        public IDbSet<Cre_MoonFlowLog> Cre_MoonFlowLog { get; set; }
        public IDbSet<Cre_MoonFlowTransacciones> Cre_MoonFlowTransacciones { get; set; }

        public IDbSet<Cre_DataCultrTabletConfig> Cre_DataCultrTabletConfig { get; set; }
        public IDbSet<Cre_DataCultrTabletLog> Cre_DataCultrTabletLog { get; set; }
        public IDbSet<Cre_DataCultrTabletTransacciones> Cre_DataCultrTabletTransacciones { get; set; }

        public IDbSet<Cre_TruoraConfig> Cre_TruoraConfig { get; set; }
        public IDbSet<Cre_TruoraLog> Cre_TruoraLog { get; set; }
        public IDbSet<Cre_TruoraTransacciones> Cre_TruoraTransacciones { get; set; }

        public IDbSet<Cre_PayTriggerConfig> Cre_PayTriggerConfig { get; set; }
        public IDbSet<Cre_PayTriggerLog> Cre_PayTriggerLog { get; set; }
        public IDbSet<Cre_PayTriggerTransacciones> Cre_PayTriggerTransacciones { get; set; }

        public IDbSet<Cre_TruoraReferencia> Cre_TruoraReferencia { get; set; }

        public IDbSet<Cre_KnoxGuardConfig> Cre_KnoxGuardConfig { get; set; }
        public IDbSet<Cre_KnoxGuardLog> Cre_KnoxGuardLog { get; set; }
        public IDbSet<Cre_KnoxGuardTransacciones> Cre_KnoxGuardTransacciones { get; set; }

        public IDbSet<Cre_ConektaCliente> Cre_ConektaCliente { get; set; }
        public IDbSet<Cre_ConektaClienteTarjetas> Cre_ConektaClienteTarjetas { get; set; }

        public IDbSet<Cre_ModeliasConfig> Cre_ModeliasConfig { get; set; }
        public IDbSet<Cre_ModeliasLog> Cre_ModeliasLog { get; set; }
        public IDbSet<Cre_ModeliasTransacciones> Cre_ModeliasTransacciones { get; set; }

        #endregion

        #region System

        public IDbSet<FileExtensions> FileExtensions { get; set; }
        public IDbSet<POS_RecargasRegion> POS_RecargasRegion { get; set; }
        #endregion


        #region Vales
        public IDbSet<Vales> Vales { get; set; }
        public IDbSet<Vales_File> Vales_File { get; set; }
        #endregion

        #region Ecommerce
        public IDbSet<Ecommerce_Cat_Group> Ecommerce_Cat_Group { get; set; }
        public IDbSet<Ecommerce_Cat_SubGroup> Ecommerce_Cat_SubGroup { get; set; }
        public IDbSet<Ecommerce_Cat_ThirdGroup> Ecommerce_Cat_ThirdGroup { get; set; }

        public IDbSet<Ecommerce_Classification_1> Ecommerce_Classification_1 { get; set; }
        public IDbSet<Ecommerce_Classification_2> Ecommerce_Classification_2 { get; set; }
        public IDbSet<Ecommerce_Classification_3> Ecommerce_Classification_3 { get; set; }
        public IDbSet<Ecommerce_Classification_4> Ecommerce_Classification_4 { get; set; }
        public IDbSet<Ecommerce_Classification_5> Ecommerce_Classification_5 { get; set; }
        public IDbSet<Ecommerce_Classification_6> Ecommerce_Classification_6 { get; set; }
        public IDbSet<Ecommerce_Classification_7> Ecommerce_Classification_7 { get; set; }
        public IDbSet<Ecommerce_Classification_8> Ecommerce_Classification_8 { get; set; }
        public IDbSet<Ecommerce_Classification_9> Ecommerce_Classification_9 { get; set; }
        public IDbSet<Ecommerce_Classification_10> Ecommerce_Classification_10 { get; set; }
        public IDbSet<Ecommerce_Classification_11> Ecommerce_Classification_11 { get; set; }
        public IDbSet<Ecommerce_Classification_12> Ecommerce_Classification_12 { get; set; }
        public IDbSet<Ecommerce_Classification_13> Ecommerce_Classification_13 { get; set; }
        public IDbSet<Ecommerce_Classification_14> Ecommerce_Classification_14 { get; set; }
        public IDbSet<Ecommerce_Classification_15> Ecommerce_Classification_15 { get; set; }

        public IDbSet<Ecommerce_Cat_Article> Ecommerce_Cat_Article { get; set; }
        public IDbSet<EcommerceArticleImage> EcommerceArticleImage { get; set; }
        public IDbSet<Ecommerce_GroupLog> Ecommerce_GroupLog { get; set; }
        public IDbSet<Ecommerce_Article_Classification1> Ecommerce_Article_Classification1 { get; set; }



        #endregion

        #region AMEX
        public IDbSet<Trav_Card> Trav_Card { get; set; }
        public IDbSet<Trav_Invoice_File> Trav_Invoice_File { get; set; }
        public IDbSet<Trav_Invoice_Tax> Trav_Invoice_Tax { get; set; }
        public IDbSet<Trav_Invoice> Trav_Invoice { get; set; }
        public IDbSet<Trav_Item> Trav_Item { get; set; }
        public IDbSet<Trav_Log> Trav_Log { get; set; }
        public IDbSet<Trav_re_Invoice_Item> Trav_re_Invoice_Item { get; set; }
        public IDbSet<Trav_re_User_Item> Trav_re_User_Item { get; set; }
        public IDbSet<Trav_TypeExpense> Trav_TypeExpense { get; set; }
        public IDbSet<Trav_PolGroup> Trav_PolGroup { get; set; }
        public IDbSet<Trav_PolItem> Trav_PolItem { get; set; }
        #endregion
        #endregion

        public virtual void Commit()
        {
            base.SaveChanges();
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            #region Administration
            modelBuilder.Configurations.Add(new MenuConfigurations());
            modelBuilder.Configurations.Add(new NotificationTemplateConfigurations());
            modelBuilder.Configurations.Add(new RolesConfigurations());
            modelBuilder.Configurations.Add(new UserConfigurations());
            modelBuilder.Configurations.Add(new User_TypeConfigurations());
            modelBuilder.Configurations.Add(new UserRoleConfigurations());
            modelBuilder.Configurations.Add(new RoleMenuConfigurations());
            modelBuilder.Configurations.Add(new UserCompanyStructureConfigurations());
            modelBuilder.Configurations.Add(new ParameterConfigurations());
            modelBuilder.Configurations.Add(new VideoTutorialsConfigurations());
            modelBuilder.Configurations.Add(new UserInChargeConfigurations());
            modelBuilder.Configurations.Add(new UserGroupConfigurations());
            modelBuilder.Configurations.Add(new UserFinancialConfigurations());
            modelBuilder.Configurations.Add(new RolesByTimeConfigurations());
            #endregion

            #region Catalog

            #region Gral
            modelBuilder.Configurations.Add(new AccountGroupConfigurations());
            modelBuilder.Configurations.Add(new Pol_DiarioConfigurations());
            modelBuilder.Configurations.Add(new GroupConfigurations());
            modelBuilder.Configurations.Add(new SubGroupConfigurations());
            modelBuilder.Configurations.Add(new ThirdGroupConfigurations());
            modelBuilder.Configurations.Add(new TypeWarehouseConfigurations());
            modelBuilder.Configurations.Add(new UnitOfMeasureConfigurations());
            modelBuilder.Configurations.Add(new UnitOfMeasureConversionConfigurations());
            modelBuilder.Configurations.Add(new UnitOfMeasureConversionByItemConfigurations());
            modelBuilder.Configurations.Add(new TypeConfigurations());
            modelBuilder.Configurations.Add(new ClassConfigurations());
            modelBuilder.Configurations.Add(new TypeProductConfigurations());
            modelBuilder.Configurations.Add(new CurrencyConfigurations());
            modelBuilder.Configurations.Add(new CurrencyBillConfigurations());
            modelBuilder.Configurations.Add(new LocationConfigurations());
            modelBuilder.Configurations.Add(new DepartmentConfigurations());
            modelBuilder.Configurations.Add(new PaymentTermsConfigurations());
            modelBuilder.Configurations.Add(new IncotermConfigurations());
            modelBuilder.Configurations.Add(new CountryConfigurations());
            modelBuilder.Configurations.Add(new StateConfigurations());
            modelBuilder.Configurations.Add(new CityConfigurations());

            modelBuilder.Configurations.Add(new CustomerConfigurations());
            modelBuilder.Configurations.Add(new CustomerBillToConfigurations());
            modelBuilder.Configurations.Add(new CustomerShipToConfigurations());
            modelBuilder.Configurations.Add(new ProductSpecificationConfigurations());
            modelBuilder.Configurations.Add(new ProcessConfigurations());
            modelBuilder.Configurations.Add(new MachineConfigurations());
            modelBuilder.Configurations.Add(new ReasonConfigurations());
            modelBuilder.Configurations.Add(new ConceptConfigurations());
            modelBuilder.Configurations.Add(new AccountConfigurations());
            modelBuilder.Configurations.Add(new AccountTypeConfigurations());
            modelBuilder.Configurations.Add(new AccountItemTypeConfigurations());
            modelBuilder.Configurations.Add(new CreditNoteConceptConfigurations());
            modelBuilder.Configurations.Add(new LaborAndIndirectCostsConfigurations());
            modelBuilder.Configurations.Add(new CustomerIMMEXConfigurations());
            modelBuilder.Configurations.Add(new ExchangeRateHistoricConfigurations());
            modelBuilder.Configurations.Add(new TypeMaintenanceConfigurations());
            modelBuilder.Configurations.Add(new ObjectMaintenanceConfigurations());
            modelBuilder.Configurations.Add(new LegendInvoiceConfigurations());
            modelBuilder.Configurations.Add(new TypeRequestConfigurations());
            modelBuilder.Configurations.Add(new IndicatorsConfigurations());
            modelBuilder.Configurations.Add(new CustomerTypeConfigurations());
            modelBuilder.Configurations.Add(new SaleTypeConfigurations());
            modelBuilder.Configurations.Add(new AssetClassificationConfigurations());
            modelBuilder.Configurations.Add(new BuyersConfigurations());
            modelBuilder.Configurations.Add(new TypeFileConfigurations());
            modelBuilder.Configurations.Add(new CargoShipConfigurations());
            modelBuilder.Configurations.Add(new NavieraConfigurations());

            modelBuilder.Configurations.Add(new RegionConfigurations());
            modelBuilder.Configurations.Add(new CostCenterConfigurations());
            modelBuilder.Configurations.Add(new InvoicePCommentConfigurations());
            modelBuilder.Configurations.Add(new ConfigPACSConfigurations());

            modelBuilder.Configurations.Add(new ManagersConfigurations());
            modelBuilder.Configurations.Add(new PriceListConfigurations());
            modelBuilder.Configurations.Add(new PriceListItemsConfigurations());
            modelBuilder.Configurations.Add(new PriceList_LogConfigurations());
            modelBuilder.Configurations.Add(new TypeOfAssetDisposalConfigurations());

            modelBuilder.Configurations.Add(new ApiKeyConfigurations());

            modelBuilder.Configurations.Add(new ConfigurationLedgerLMXConfigurations());
            #endregion

            #region Article
            modelBuilder.Configurations.Add(new ArticleConfigurations());
            modelBuilder.Configurations.Add(new ArticleCustomerConfigurations());
            modelBuilder.Configurations.Add(new ArticlePriceConfigurations());
            modelBuilder.Configurations.Add(new ArticleProviderAgreementConfigurations());
            modelBuilder.Configurations.Add(new ArticleProductSpecificationConfigurations());
            modelBuilder.Configurations.Add(new ArticleTypeProductConfigurations());
            modelBuilder.Configurations.Add(new BrandConfigurations());
            modelBuilder.Configurations.Add(new ArticleImageConfigurations());
            modelBuilder.Configurations.Add(new ArticleExtraFieldConfigurations());
            modelBuilder.Configurations.Add(new ExtraFieldConfiguration());
            modelBuilder.Configurations.Add(new ArticleTaxesConfigurations());
            modelBuilder.Configurations.Add(new ArticleComponentConfigurations());
            modelBuilder.Configurations.Add(new ArticleSellerCenterConfigurations());

            modelBuilder.Configurations.Add(new Classification_1Configurations());
            modelBuilder.Configurations.Add(new Classification_2Configurations());
            modelBuilder.Configurations.Add(new Classification_3Configurations());
            modelBuilder.Configurations.Add(new Classification_4Configurations());
            modelBuilder.Configurations.Add(new Classification_5Configurations());
            modelBuilder.Configurations.Add(new Classification_6Configurations());
            modelBuilder.Configurations.Add(new Classification_7Configurations());
            modelBuilder.Configurations.Add(new Classification_8Configurations());
            modelBuilder.Configurations.Add(new Classification_9Configurations());
            modelBuilder.Configurations.Add(new Classification_10Configurations());
            modelBuilder.Configurations.Add(new Classification_11Configurations());
            modelBuilder.Configurations.Add(new Classification_12Configurations());
            modelBuilder.Configurations.Add(new Classification_13Configurations());
            modelBuilder.Configurations.Add(new Classification_14Configurations());
            modelBuilder.Configurations.Add(new Classification_15Configurations());
            modelBuilder.Configurations.Add(new ArticleFileConfigurations());
            modelBuilder.Configurations.Add(new BarCodesFromProvidersConfigurations());
            modelBuilder.Configurations.Add(new ItemBarcodesConfigurations());

            #endregion

            #region Company
            modelBuilder.Configurations.Add(new CompanyConfigurations());
            modelBuilder.Configurations.Add(new CompanyStructureConfigurations());
            modelBuilder.Configurations.Add(new CompanyAuthorizationRangeConfigurations());
            modelBuilder.Configurations.Add(new CompanyStartFolioConfigurations());
            modelBuilder.Configurations.Add(new CompanySystemAlterationConfigurations());
            modelBuilder.Configurations.Add(new CompanyConfigAccountConfigurations());
            modelBuilder.Configurations.Add(new CompanyGeneralAccountConfigurations());
            modelBuilder.Configurations.Add(new CompanyDevicesConfigurations());
            modelBuilder.Configurations.Add(new CompanyLabelConfigurations());
            modelBuilder.Configurations.Add(new CompanyConfigPOSConfigurations());
            #endregion

            #region Provider
            modelBuilder.Configurations.Add(new ProviderConfigurations());
            modelBuilder.Configurations.Add(new ProviderGroupConfigurations());
            modelBuilder.Configurations.Add(new ProviderLogisticConfigurations());
            modelBuilder.Configurations.Add(new ProviderItemsConfigurations());
            modelBuilder.Configurations.Add(new ProviderAccountExpenseConfiguration());
            modelBuilder.Configurations.Add(new ProviderReciveFromConfigurations());
            #endregion

            #region Request Quotation Catalogs
            modelBuilder.Configurations.Add(new RQ_ProductConfigurations());
            modelBuilder.Configurations.Add(new RQ_ApplicationConfigurations());
            modelBuilder.Configurations.Add(new RQ_BusinessTypeConfigurations());
            modelBuilder.Configurations.Add(new RQ_DesignBasisConfigurations());
            modelBuilder.Configurations.Add(new RQ_AdhesiveBaseConfigurations());
            modelBuilder.Configurations.Add(new RQ_AdhesiveTypeConfigurations());
            modelBuilder.Configurations.Add(new RQ_TypeSupportConfigurations());
            modelBuilder.Configurations.Add(new RQ_AdhesiveAreaConfigurations());
            modelBuilder.Configurations.Add(new RQ_ToleranceConfigurations());
            modelBuilder.Configurations.Add(new RQ_TypeMarketConfigurations());
            modelBuilder.Configurations.Add(new RQ_PresentationConfigurations());
            modelBuilder.Configurations.Add(new RQ_ArrangementConfigurations());
            modelBuilder.Configurations.Add(new RQ_PackagingConfigurations());
            modelBuilder.Configurations.Add(new RQ_PPAPConfigurations());
            modelBuilder.Configurations.Add(new RQ_LabelIRGSAConfigurations());
            modelBuilder.Configurations.Add(new RQ_TypeFlooringConfigurations());
            modelBuilder.Configurations.Add(new RQ_TypeBoxConfigurations());
            #endregion

            #region taxes
            modelBuilder.Configurations.Add(new TaxClassConfigurations());
            modelBuilder.Configurations.Add(new TaxesConfigurations());
            modelBuilder.Configurations.Add(new ValueTaxesConfigurations());
            #endregion

            #region CartaPorte
            modelBuilder.Configurations.Add(new IdentificacionVehicularConfigurations());
            modelBuilder.Configurations.Add(new SegurosConfigurations());
            modelBuilder.Configurations.Add(new RemolquesConfigurations());
            modelBuilder.Configurations.Add(new TiposFiguraConfigurations());
            modelBuilder.Configurations.Add(new AutoTransporteConfigurations());
            #endregion

            #region SellerCenter
            modelBuilder.Configurations.Add(new ExternalConnectionConfigurations());
            modelBuilder.Configurations.Add(new LogSyncSellerCenterConfigurations());
            modelBuilder.Configurations.Add(new LogSyncSellerCenterItemConfigurations());
            #endregion

            #region Service
            modelBuilder.Configurations.Add(new TypeContractConfigurations());
            modelBuilder.Configurations.Add(new TypeServicesConfigurations());
            modelBuilder.Configurations.Add(new ChannelConfigurations());
            modelBuilder.Configurations.Add(new ServiceOfficeConfigurations());
            modelBuilder.Configurations.Add(new QuestionsConfigurations());
            modelBuilder.Configurations.Add(new TypeOfTransportConfigurations());
            modelBuilder.Configurations.Add(new ContractExceptionServiceConfigurations());
            #endregion

            #region ANP
            modelBuilder.Configurations.Add(new TypeDocumentApprovalConfigurations());
            #endregion

            #region PettyCash
            modelBuilder.Configurations.Add(new ExpenseTypeConfigurations());
            #endregion

            #region Retail
            modelBuilder.Configurations.Add(new BranchClassificationConfigurations());
            modelBuilder.Configurations.Add(new BranchTypeConfigurations());
            modelBuilder.Configurations.Add(new RetailTypeSaleConfigurations());
            modelBuilder.Configurations.Add(new RetailPaymentMethodConfiguratiions());
            modelBuilder.Configurations.Add(new RetailTypeSalePaymentMethodsConfigurations());
            modelBuilder.Configurations.Add(new RetailTypeSaleSpecificItemsConfigurations());
            modelBuilder.Configurations.Add(new DivisionConfiguration());
            modelBuilder.Configurations.Add(new ZoneConfiguration());
            modelBuilder.Configurations.Add(new PlazaConfiguration());
            modelBuilder.Configurations.Add(new TypeDevicesConfigurations());
            modelBuilder.Configurations.Add(new FinancialConfigurations());
            modelBuilder.Configurations.Add(new RetailTypeSaleTypeItemsConfigurations());
            modelBuilder.Configurations.Add(new RetailTypeFilesConfigurations());
            modelBuilder.Configurations.Add(new RetailTypeSaleFilesConfigurations());
            modelBuilder.Configurations.Add(new Group_SpecialOfferConfigurations());
            modelBuilder.Configurations.Add(new Group_SpecialOfferItemsConfigurations());
            modelBuilder.Configurations.Add(new SpecialOfferConfigurations());
            modelBuilder.Configurations.Add(new SpecialOfferItemsConfigurations());
            modelBuilder.Configurations.Add(new SpecialOfferDaysConfigurations());
            modelBuilder.Configurations.Add(new SpecialOfferItemsGiftConfigurations());
            modelBuilder.Configurations.Add(new SpecialOfferSpecificWarehousesConfigurations());
            modelBuilder.Configurations.Add(new SpecialOfferSpecificCustomersConfigurations());

            modelBuilder.Configurations.Add(new RetailTypeSaleGroupOneConfigurations());
            modelBuilder.Configurations.Add(new RetailTypeSaleSubGroupConfigurations());
            modelBuilder.Configurations.Add(new RetailTypeSaleSubGroupTwoConfigurations());
            modelBuilder.Configurations.Add(new RetailReasonForCancellationConfigurations());
            modelBuilder.Configurations.Add(new RetailTypeSaleSubGroupTwoDownConfigurations());
            modelBuilder.Configurations.Add(new WeeklyConfigurations());
            modelBuilder.Configurations.Add(new RetailDownPaymentPercentagesConfigurations());
            modelBuilder.Configurations.Add(new RetailCustomerTagsConfigurations());
            modelBuilder.Configurations.Add(new RetailTypeFilesExtensionsConfigurations());

            modelBuilder.Configurations.Add(new PayJoy_Discount_TabConfigurations());
            modelBuilder.Configurations.Add(new PreInventoryScheduleConfigurations());
            modelBuilder.Configurations.Add(new PreInventoryScheduleGroup2Confgurations());

            modelBuilder.Configurations.Add(new CellPhoneMinutesConfigurations());


            modelBuilder.Configurations.Add(new RetailTypeSaleGroupOneDownConfigurations());
            modelBuilder.Configurations.Add(new RetailTypeSaleSubGroupDownConfigurations());
            modelBuilder.Configurations.Add(new RetailDownPaymentRangesConfigurations());
            modelBuilder.Configurations.Add(new Retail_DownPRangeFinancialConfigurations());
            modelBuilder.Configurations.Add(new Retail_DownPRangeFinancialWhsConfigurations());
            modelBuilder.Configurations.Add(new RetailCustomerTag_PRenferenceConfigurations());
            modelBuilder.Configurations.Add(new Reatil_FinancialKeysConfigurations());

            modelBuilder.Configurations.Add(new Retail_PayjoyModelConfigurations());
            modelBuilder.Configurations.Add(new Retail_Article_PayjoyModelConfigurations());
            modelBuilder.Configurations.Add(new BranchTypeSalesConfigurations());
            modelBuilder.Configurations.Add(new Retail_DownPRangeFinancialModelsConfigurations());

            modelBuilder.Configurations.Add(new Parameters_LessPagoConfigurations());
            modelBuilder.Configurations.Add(new Parameters_LessPagoGroupConfigurations());
            #endregion

            #region manifiesto
            modelBuilder.Configurations.Add(new DiscountsConfigurations());
            modelBuilder.Configurations.Add(new CustomerDiscountConfigurations());
            modelBuilder.Configurations.Add(new CustomerDiscountItemsConfigurations());
            #endregion

            #region Warehouse

            modelBuilder.Configurations.Add(new MissingConfigurations());
            modelBuilder.Configurations.Add(new BranchSalesWebConfigurations());
            modelBuilder.Configurations.Add(new FiscalAddressConfigurations());
            #endregion

            #region Maintenance


            modelBuilder.Configurations.Add(new PriorityConfigurations());

            #endregion

            #region Vale
            modelBuilder.Configurations.Add(new ClassificationValeConfigurations());
            modelBuilder.Configurations.Add(new GroupValeConfigurations());
            #endregion

            #region System
            modelBuilder.Configurations.Add(new FileExtensionsConfigurations());
            modelBuilder.Configurations.Add(new POS_RecargasRegionConfigurations());
            #endregion


            #region Ecommerce
            modelBuilder.Configurations.Add(new Ecommerce_Cat_GroupConfigurations());
            modelBuilder.Configurations.Add(new Ecommerce_Cat_SubGroupConfigurations());
            modelBuilder.Configurations.Add(new Ecommerce_Cat_ThirdGroupConfigurations());

            modelBuilder.Configurations.Add(new Ecommerce_Classification_1Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_2Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_3Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_4Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_5Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_6Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_7Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_8Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_9Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_10Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_11Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_12Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_13Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_14Configurations());
            modelBuilder.Configurations.Add(new Ecommerce_Classification_15Configurations());

            modelBuilder.Configurations.Add(new Ecommerce_Cat_ArticleConfigurations());
            modelBuilder.Configurations.Add(new EcommerceArticleImageConfigurations());
            modelBuilder.Configurations.Add(new Ecommerce_GroupLogConfigurations());
            modelBuilder.Configurations.Add(new Ecommerce_Article_Classification1Configurations());


            #endregion

            #endregion

            #region Warehouse
            modelBuilder.Configurations.Add(new WarehouseConfigurations());
            modelBuilder.Configurations.Add(new WarehouseTypeProductConfigurations());
            modelBuilder.Configurations.Add(new WarehouseItemConfigurations());
            modelBuilder.Configurations.Add(new WarehouseItem_HistoricalConfigurations());
            modelBuilder.Configurations.Add(new Warehouse_LotConfigurations());
            modelBuilder.Configurations.Add(new Warehouse_LotItemConfigurations());
            modelBuilder.Configurations.Add(new Warehouse_HistoricalConfigurations());
            modelBuilder.Configurations.Add(new Warehouse_ReservedConfigurations());
            modelBuilder.Configurations.Add(new WarehouseReservedHistoricalConfigurations());
            modelBuilder.Configurations.Add(new AdjustConfigurations());
            modelBuilder.Configurations.Add(new TransferConfigurations());
            modelBuilder.Configurations.Add(new ConvertMPConfigurations());
            modelBuilder.Configurations.Add(new Warehouse_LotPalletConfigurations());
            modelBuilder.Configurations.Add(new WarehousePOItem_HistoricalConfigurations());
            modelBuilder.Configurations.Add(new Warehouse_UbicationConfigurations());
            modelBuilder.Configurations.Add(new WarehouseDeviceConfigurations());
            modelBuilder.Configurations.Add(new WarehouseFinancialConfigurations());

            modelBuilder.Configurations.Add(new CostoSerieLesPagoConfigurations());

            #region DocumentWarehouse
            modelBuilder.Configurations.Add(new DocumentWarehouseConfigurations());
            modelBuilder.Configurations.Add(new DocumentWarehouseItemConfigurations());
            modelBuilder.Configurations.Add(new DocumentWarehouseStatusConfigurations());
            modelBuilder.Configurations.Add(new DocumentWarehouseItemLotConfigurations());
            modelBuilder.Configurations.Add(new ReturnDocumentWarehouseConfigurations());
            modelBuilder.Configurations.Add(new ReturnDocumentWarehouseItemConfigurations());
            #endregion

            #region Thicknesses
            modelBuilder.Configurations.Add(new Warehouse_ThicknessesConfigurations());
            modelBuilder.Configurations.Add(new Warehouse_Thicknesses_ItemConfigurations());
            modelBuilder.Configurations.Add(new Warehouse_Thicknesses_HistoricalConfigurations());
            modelBuilder.Configurations.Add(new Warehouse_Thicknesses_ConstantsForChartConfigurations());
            #endregion

            #region MassTransfer
            modelBuilder.Configurations.Add(new MassTransferConfigurations());
            modelBuilder.Configurations.Add(new MassTransferItemConfigurations());
            modelBuilder.Configurations.Add(new MassTransferItemSolConfigurations());
            modelBuilder.Configurations.Add(new MassTransferAdjustmentConfigurations());
            modelBuilder.Configurations.Add(new MassTransferInvoiceTraslateConfigurations());
            #endregion

            #region Inventory
            modelBuilder.Configurations.Add(new InventoryConfigurations());
            modelBuilder.Configurations.Add(new InventoryItemConfigurations());
            modelBuilder.Configurations.Add(new InventoryCountConfigurations());
            modelBuilder.Configurations.Add(new InventoryDifferenceConfigurations());
            modelBuilder.Configurations.Add(new InventorySellersConfigurations());
            modelBuilder.Configurations.Add(new InventoryFileConfigurations());
            modelBuilder.Configurations.Add(new InventoryWHS_ItemConfiguations());

            modelBuilder.Configurations.Add(new InventoryDifferenceLogConfigurations());

            modelBuilder.Configurations.Add(new PreInventoryProgramConfigurations());
            modelBuilder.Configurations.Add(new PreInventoryPorgram_InventoryConfigurations());
            modelBuilder.Configurations.Add(new InventoryAuditorUsersConfigurations());
            modelBuilder.Configurations.Add(new AuditInventoryGroupsConfigurations());
            #endregion

            #region Consolidated
            modelBuilder.Configurations.Add(new ConsolidatedConfigurations());
            modelBuilder.Configurations.Add(new ConsolidatedItemConfigurations());
            #endregion

            #region TransformationMAterials
            modelBuilder.Configurations.Add(new TransformationMaterialConfigurations());
            modelBuilder.Configurations.Add(new TransformationMaterialItemConfigurations());
            modelBuilder.Configurations.Add(new TransformationMaterialItemLotConfigurations());

            #endregion

            modelBuilder.Configurations.Add(new ConvertProductClearanceConfigurations());
            
            #endregion

            #region Purchases

            #region Requisition
            modelBuilder.Configurations.Add(new RequisitionConfigurations());
            modelBuilder.Configurations.Add(new RequisitionItemConfigurations());
            modelBuilder.Configurations.Add(new Requisition_ManualArticleConfigurations());
            modelBuilder.Configurations.Add(new RequisitionFileConfigurations());
            #endregion

            #region Quotation
            modelBuilder.Configurations.Add(new QuotationConfigurations());
            modelBuilder.Configurations.Add(new QuotationProviderConfigurations());
            modelBuilder.Configurations.Add(new QuotationFileConfigurations());
            #endregion

            #region PurchaseOrder
            modelBuilder.Configurations.Add(new PurchaseOrderConfigurations());
            modelBuilder.Configurations.Add(new PurchaseOrderItemConfigurations());
            modelBuilder.Configurations.Add(new PurchaseOrderFileConfigurations());
            modelBuilder.Configurations.Add(new PurchaseOrderHistoricalConfigurations());
            modelBuilder.Configurations.Add(new PurchaseOrderExternalConfigurations());
            modelBuilder.Configurations.Add(new RegionDestinationConfigurations());
            modelBuilder.Configurations.Add(new PurchaseOrderTaxesConfigurations());
            #endregion
           
            #region Complement
            modelBuilder.Configurations.Add(new ComplementConfigurations());
            #endregion

            modelBuilder.Configurations.Add(new POConsignacionLogItemConfiguration());
            modelBuilder.Configurations.Add(new POConsignacionLogConfiguration());
            modelBuilder.Configurations.Add(new SummaryClosedContractsConfigurations());


            #region ProviderP
            modelBuilder.Configurations.Add(new OperatingExpenseGroupConfigurations());
            #endregion


            #endregion

            #region Sales
            modelBuilder.Configurations.Add(new SaleConfigurations());
            modelBuilder.Configurations.Add(new SaleItemConfigurations());
            modelBuilder.Configurations.Add(new Sale_ProjectConceptConfigurations());
            modelBuilder.Configurations.Add(new Sale_ProjectConceptItemConfigurations());
            modelBuilder.Configurations.Add(new SaleFilesConfigurations());
            modelBuilder.Configurations.Add(new Sale_InvoiceToConfigurations());
            modelBuilder.Configurations.Add(new LogisticOVProgramConfigurations());
            modelBuilder.Configurations.Add(new LogisticAcuseConfigurations());
            modelBuilder.Configurations.Add(new LogisticAcuseFilesConfigurations());

            #region Coupons
            modelBuilder.Configurations.Add(new CouponsConfigurations());
        #endregion

            #region POS
            modelBuilder.Configurations.Add(new SA_POSConfigurations());
            modelBuilder.Configurations.Add(new SA_POSItemsConfigurations());
            modelBuilder.Configurations.Add(new SA_POSItemsLotConfigurations());
            modelBuilder.Configurations.Add(new POSItems_DeniedConfigurations());
            modelBuilder.Configurations.Add(new SA_POSPaymentsMethodConfigurations());
            modelBuilder.Configurations.Add(new SA_POSCreditPayJoyConfigurations());
            modelBuilder.Configurations.Add(new SA_POSAuditFilesConfigurations());
            modelBuilder.Configurations.Add(new SA_POSMonthlyPaymentConfigurations());
            modelBuilder.Configurations.Add(new SA_POSSwapPayJoyConfigurations());
            modelBuilder.Configurations.Add(new SA_POSInvoiceConfigurations());
            modelBuilder.Configurations.Add(new SA_POSPayJoyBalanceConfigurations());
            modelBuilder.Configurations.Add(new SA_POSPayJoyBalanceItemsConfigurations());
            modelBuilder.Configurations.Add(new SA_POSPayJoyAuditConfigurations());
            modelBuilder.Configurations.Add(new SA_POSPaymentsMethodExtraInfoConfigurations());
            modelBuilder.Configurations.Add(new SA_POS_LogConfigurations());
            modelBuilder.Configurations.Add(new SA_POSHitBalanceConfigurations());
            modelBuilder.Configurations.Add(new SA_POSHitBalanceItemsConfigurations());
            modelBuilder.Configurations.Add(new SA_POSLocationConfigurations());
            modelBuilder.Configurations.Add(new SA_POSLessPagoBalanceConfigurations());
            modelBuilder.Configurations.Add(new SA_POSLessPagoBalanceItemsConfigurations());
            #endregion

            #region ExitNotes
            modelBuilder.Configurations.Add(new ExitNoteItemConfigurations());
            #endregion

            #region PickingList
            modelBuilder.Configurations.Add(new PickingListConfigurations());
            modelBuilder.Configurations.Add(new PickingListItemConfigurations());
            modelBuilder.Configurations.Add(new PickingListItemLotConfigurations());
            modelBuilder.Configurations.Add(new PickingListItem_ProjectGroupItemConfigurations());
            modelBuilder.Configurations.Add(new PickingListItemManifiestoConfigurations());
            //modelBuilder.Configurations.Add(new PickingList_TransferInformationConfigurations());
            modelBuilder.Configurations.Add(new PickingItem_DataLabelConfiguration());
            #endregion

            #region Closed
            modelBuilder.Configurations.Add(new ArqueosConfigurations());
            modelBuilder.Configurations.Add(new ArqueoItemConfigurations());
            modelBuilder.Configurations.Add(new WithdrawalConfigurations());
            modelBuilder.Configurations.Add(new BoxCutConfigurations());
            modelBuilder.Configurations.Add(new BoxCutItemConfigurations());
            modelBuilder.Configurations.Add(new BoxCutFileConfigurations());
            modelBuilder.Configurations.Add(new BoxCutBillConfigurations());
            modelBuilder.Configurations.Add(new BoxCutPOSConfigurations());
            modelBuilder.Configurations.Add(new BoxCutWithdrawalConfigurations());
            modelBuilder.Configurations.Add(new BoxCutTransactionConfiguration());
            #endregion

            #region Manifiesto
            modelBuilder.Configurations.Add(new Sale_ManifiestoDiscountConfigrations());
            modelBuilder.Configurations.Add(new Sale_ManifiestoDiscountItemsConfigurations());
             #endregion
        #endregion

           #region Invoice
            modelBuilder.Configurations.Add(new CFDI_InvoiceConfiguration());
            modelBuilder.Configurations.Add(new CFDI_InvoiceItemConfiguration());
            modelBuilder.Configurations.Add(new CFDI_InvoiceRelationConfiguration());
            modelBuilder.Configurations.Add(new CFDI_TransactionInvoiceConfigurations());
            modelBuilder.Configurations.Add(new CFDI_ManualConfigurations());
            modelBuilder.Configurations.Add(new CFDI_InvoiceItemTaxesConfigurations());
            modelBuilder.Configurations.Add(new CFDI_InvoiceTransferInformationConfigurations());
            modelBuilder.Configurations.Add(new CFDI_InvoiceTransferInformation_GoodsConfigurations());
            modelBuilder.Configurations.Add(new CFDI_InvoiceTransferInformation_LocationsConfigurations());
            modelBuilder.Configurations.Add(new CFDI_InvoiceTransferInformation_GoodsIdentificationGuidesConfigurations());
            modelBuilder.Configurations.Add(new CFDI_InvoiceTransferInformation_GoodsPedimentosConfigurations());
            modelBuilder.Configurations.Add(new CFDI_InvoiceTransferInformation_GoodsQuantityTransportedConfigurations());
            modelBuilder.Configurations.Add(new CFDI_InvoiceInvoicesRelatedConfigurations());
            modelBuilder.Configurations.Add(new CFDI_CreditNoteExtraInfoConfigurations());
            #endregion

            #region System
            modelBuilder.Configurations.Add(new PurchaseStatusConfigurations());
            modelBuilder.Configurations.Add(new HistoricalTypeMovementConfigurations());
            modelBuilder.Configurations.Add(new GeneralAccountConfigurations());
            modelBuilder.Configurations.Add(new ErrorLogConfigurations());
            modelBuilder.Configurations.Add(new MaintenanceStatusConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationStatusConfigurations());
            modelBuilder.Configurations.Add(new Sale_StatusConfigurations());
            modelBuilder.Configurations.Add(new TypeInvoiceConfiguration());
            modelBuilder.Configurations.Add(new PolicyTypeConfigurations());
            modelBuilder.Configurations.Add(new TypeSaleConfigurations());
            modelBuilder.Configurations.Add(new TypeTransactionConfigurations());
            modelBuilder.Configurations.Add(new MassTransferStatusConfigurations());
            modelBuilder.Configurations.Add(new InventoryStatusConfigurations());
            modelBuilder.Configurations.Add(new TypeInventoryConfigurations());
            modelBuilder.Configurations.Add(new AssetsStatusConfigurations());
            modelBuilder.Configurations.Add(new TypeLogisticConfigurations());
            modelBuilder.Configurations.Add(new Logistic_StatusConfigurations());
            modelBuilder.Configurations.Add(new TypeFieldConfigurations());
            modelBuilder.Configurations.Add(new ItemTypeTaxesConfigurations());
            modelBuilder.Configurations.Add(new TypeInvoiceProviderConfiguration());
            modelBuilder.Configurations.Add(new ContractStatusConfigurations());
            modelBuilder.Configurations.Add(new TypeCountConfiguration());
            modelBuilder.Configurations.Add(new FoliosStatusConfigurations());
            modelBuilder.Configurations.Add(new FoliosSubStatusConfigurations());
            modelBuilder.Configurations.Add(new TechnicalStatusConfigurations());
            modelBuilder.Configurations.Add(new AppoimentStatusConfigurations());
            modelBuilder.Configurations.Add(new PackingBoxStatusConfiguration());
            modelBuilder.Configurations.Add(new GroupDaysConfigurations());
            

            #region ANP
            modelBuilder.Configurations.Add(new ANPStatusConfigurations());
            #endregion

            #region SAT
            modelBuilder.Configurations.Add(new SAT_TaxRegimeConfigurations());
            modelBuilder.Configurations.Add(new SAT_TypeRelationConfigurations());
            modelBuilder.Configurations.Add(new SAT_TypeDocumentConfiguration());
            modelBuilder.Configurations.Add(new SAT_PaymentMethodConfigurations());
            modelBuilder.Configurations.Add(new SAT_WayToPayConfigurations());
            modelBuilder.Configurations.Add(new SAT_UseCFDIConfigurations());
            modelBuilder.Configurations.Add(new SAT_CustomsUnitMeasurementConfigurations());
            modelBuilder.Configurations.Add(new SAT_CE_MotivoTrasladoConfigurations());
            #region Carta Porte
            modelBuilder.Configurations.Add(new SAT_CPorte_CveTransporteConfiguration());
            modelBuilder.Configurations.Add(new SAT_CPorte_TipoEmbalajeConfigurations());
            modelBuilder.Configurations.Add(new SAT_CPorte_FiguraTransporteConfiguration());
            modelBuilder.Configurations.Add(new SAT_CPorte_ConfiguracionVehicularConfigurations());
            modelBuilder.Configurations.Add(new SAT_CPorte_SubTipoRemolqueConfiguration());
            modelBuilder.Configurations.Add(new SAT_CPorte_TiposFiguraConfiguration());
            modelBuilder.Configurations.Add(new SAT_CPorte_TipoPermisoConfigurations());
            modelBuilder.Configurations.Add(new SAT_CPorte_TipoPermisoClaveTransporteConfigurations());
            modelBuilder.Configurations.Add(new SAT_CPorte_MaterialPeligrosoConfigurations());
            modelBuilder.Configurations.Add(new SAT_CPorte_ClaveTipoCargaConfigurations());

            modelBuilder.Configurations.Add(new SAT_CPorte_DocAduanerosConfigurations());
            modelBuilder.Configurations.Add(new SAT_CPorte_RegimenAduaneroConfigurations());
            modelBuilder.Configurations.Add(new SAT_CPorte_TipoMateriaConfigurations());
            #endregion
            #endregion
            #endregion

            #region Reception
            modelBuilder.Configurations.Add(new ReceptionConfigurations());
            modelBuilder.Configurations.Add(new ReceptionItemConfigurations());
            modelBuilder.Configurations.Add(new ReceptionItemItemsConfigurations());
            modelBuilder.Configurations.Add(new ReceptionFileConfigurations());
            modelBuilder.Configurations.Add(new ReceptionItemManifiestoConfigurations());
            modelBuilder.Configurations.Add(new ReceptionFFileConfigurations());
            modelBuilder.Configurations.Add(new ReceptionItem_DataLabelConfigurations());
            #endregion

            #region Bank
            modelBuilder.Configurations.Add(new BankTransactionConfigurations());
            modelBuilder.Configurations.Add(new BankConfigurations());
            modelBuilder.Configurations.Add(new Bank_FileConfigurations());
            modelBuilder.Configurations.Add(new PettyCashConfigurations());
            modelBuilder.Configurations.Add(new BankTransactionBranchConfigurations());
            #endregion

            #region ProviderPortal
            modelBuilder.Configurations.Add(new PPInvoiceConfigurations());
            modelBuilder.Configurations.Add(new PPInvoiceFileConfigurations());
            modelBuilder.Configurations.Add(new PPInvoiceHistoricalConfigurations());
            modelBuilder.Configurations.Add(new PPInvoiceStatusConfigurations());
            modelBuilder.Configurations.Add(new PPTransactionInvoiceConfiguration());
            modelBuilder.Configurations.Add(new PPInvoiceCNConfigurations());
            modelBuilder.Configurations.Add(new PPInvoiceOCConfigurations());
            modelBuilder.Configurations.Add(new PPInvoice_ReturnConfigurations());
            modelBuilder.Configurations.Add(new PPInvoice_ReturnItemConfigurations());
            modelBuilder.Configurations.Add(new PPInvoice_ReturnItemLotConfigurations());
            modelBuilder.Configurations.Add(new PPFactoringConfigurations());
            modelBuilder.Configurations.Add(new PPTaxsConfigurations());
            modelBuilder.Configurations.Add(new PPInvoiceAdvConfiguration());
            modelBuilder.Configurations.Add(new PPTransactionDevolutionConfigurations());
            modelBuilder.Configurations.Add(new PPInvoicePIKConfigurations());
            modelBuilder.Configurations.Add(new PPInvoiceWARConfigurations());
            modelBuilder.Configurations.Add(new PPInvoiceCPConfigurations());
            modelBuilder.Configurations.Add(new PPInvoiceBranchConfigurations());
            #endregion

            #region ProductionData
            modelBuilder.Configurations.Add(new ProductionDataConfigurations());
            modelBuilder.Configurations.Add(new ProductionDataArticleConfigurations());
            modelBuilder.Configurations.Add(new ProductionDataMachineConfigurations());
            modelBuilder.Configurations.Add(new ProductionData_HistoryConfigurations());
            modelBuilder.Configurations.Add(new ProductionData_HistoryArticleConfigurations());
            modelBuilder.Configurations.Add(new ProductionData_HistoryMachineConfigurations());
            modelBuilder.Configurations.Add(new ProductionDataImagesConfigurations());
            #endregion

            #region Planning
            modelBuilder.Configurations.Add(new PlanningMachineConfigurations());
            modelBuilder.Configurations.Add(new PlanningMachineRecordConfigurations());
            modelBuilder.Configurations.Add(new PlanningMachineRecordExtrasConfigurations());
            modelBuilder.Configurations.Add(new PlanningFinishedProductConfigurations());
            modelBuilder.Configurations.Add(new PlanningWeekConfigurations());
            modelBuilder.Configurations.Add(new PlanningWeekLogConfigurations());
            modelBuilder.Configurations.Add(new PlanningHeadConfigurations());
            modelBuilder.Configurations.Add(new PlanningMaterialConfigurations());

            #region Close
            modelBuilder.Configurations.Add(new PlanningCloseConfigurations());
            modelBuilder.Configurations.Add(new PlanningClose_MaterialConfigurations());
            modelBuilder.Configurations.Add(new PlanningClose_MachineConfigurations());
            modelBuilder.Configurations.Add(new MonthlyClosureConfigurations());
            modelBuilder.Configurations.Add(new MonthlyClosureInvoicesConfigurations());
            #endregion

            #endregion

            #region SyncPOL
            modelBuilder.Configurations.Add(new SyncPOLConfigurations());
            modelBuilder.Configurations.Add(new SyncPOLDetailConfigurations());
            modelBuilder.Configurations.Add(new SyncPOLStatusConfigurations());
            modelBuilder.Configurations.Add(new PolicyProcessTypeConfigurations());
            #endregion

            #region Finance
            modelBuilder.Configurations.Add(new WinLostHistoryConfigurations());
            modelBuilder.Configurations.Add(new WinLostHistoryItemConfigurations());
            modelBuilder.Configurations.Add(new ExchangeCoverageConfigurations());
            modelBuilder.Configurations.Add(new CXCCXPHistoryConfigurations());

            #region PettyCash
            modelBuilder.Configurations.Add(new PettyCashRequestsConfigurations());
            modelBuilder.Configurations.Add(new PettyCashRequestsFoliosConfigurations());
            modelBuilder.Configurations.Add(new PettyCashRequest_ExpenseReportConfigurations());
            modelBuilder.Configurations.Add(new PettyCashRequest_ExpenseReportItemsConfigurations());
            modelBuilder.Configurations.Add(new PettyCashRequest_ExpenseReportFoliosConfigurations());
            modelBuilder.Configurations.Add(new PettyCash_MgrExpenseReportConfigurations());
            modelBuilder.Configurations.Add(new PettyCash_MgrExpenseReportItemsConfigurations());
            #endregion

            #region TravelExpenses
            modelBuilder.Configurations.Add(new TravelExpensesConfigurations());
            modelBuilder.Configurations.Add(new TravelExpensesTicketConfigurations());
            modelBuilder.Configurations.Add(new TravelExpensesReservationFilesConfigurations());
            modelBuilder.Configurations.Add(new TravelExpensesLogConfigurations());
            modelBuilder.Configurations.Add(new TravelExpensesExpenseAccountConfigurations());
            modelBuilder.Configurations.Add(new TravelExpensesExpenseAccountItemConfigurations());
            #endregion

            #endregion

            #region ManualPolicy
            modelBuilder.Configurations.Add(new ManualPolicyConfigurations());
            modelBuilder.Configurations.Add(new ManualPolicyItemConfigurations());
            #endregion

            #region PolicyTemplate
            modelBuilder.Configurations.Add(new PolicyTemplateConfigurations());
            modelBuilder.Configurations.Add(new PolicyItemTemplateConfigurations());
            #endregion

            #region Maintenance
            modelBuilder.Configurations.Add(new MaintenanceConfigurations());
            modelBuilder.Configurations.Add(new MaintenanceLogConfigurations());
            modelBuilder.Configurations.Add(new MaintenanceFileConfigurations());
            modelBuilder.Configurations.Add(new MaintenanceTechnicianConfigurations());
            modelBuilder.Configurations.Add(new MaintenanceLogFileConfigurations());
            #endregion

            #region RequestQuotation
            modelBuilder.Configurations.Add(new RequestQuotationConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationLogConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationStandardDaysConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationMaterialDataConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotation_MaterialDataMaterialConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationPurchasesConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationPurchasesItemsConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationFilesConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotation_EnginnerConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotation_ProcessItemConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotation_ProcessConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationProductionConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationPlanningConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationQuoterConfigurations());
            modelBuilder.Configurations.Add(new RequestQuotationParametersSalesExpensesAndAdmonConfigurations());
            #endregion

            #region SampleApplication
            modelBuilder.Configurations.Add(new SampleApplicationConfigurations());
            modelBuilder.Configurations.Add(new SampleApplicationAdhesiveConfigurations());
            modelBuilder.Configurations.Add(new SampleApplicationEngineerConfigurations());
            modelBuilder.Configurations.Add(new SampleApplicationFileConfigurations());
            modelBuilder.Configurations.Add(new SampleApplicationLogConfigurations());
            modelBuilder.Configurations.Add(new SampleApplicationMaterialConfigurations());
            modelBuilder.Configurations.Add(new SampleApplicationProcessConfigurations());
            modelBuilder.Configurations.Add(new SampleApplicationStatusConfigurations());
            modelBuilder.Configurations.Add(new SampleApplicationToolingConfigurations());
            #endregion

            #region KPIS
            modelBuilder.Configurations.Add(new KPIS_ParametersConfigurations());
            modelBuilder.Configurations.Add(new KPIS_ParametersItemsConfigurations());
            modelBuilder.Configurations.Add(new KPIS_AreasConfigurations());
            modelBuilder.Configurations.Add(new Kpi_BranchExpenseConfigurations());
            #endregion

            #region Asset
            modelBuilder.Configurations.Add(new AssetsConfigurations());
            modelBuilder.Configurations.Add(new AssetDevaluationsConfigurations());
            modelBuilder.Configurations.Add(new AssetsTemExistConfigurations());
            modelBuilder.Configurations.Add(new AssetsServicesConfigurations());
            modelBuilder.Configurations.Add(new AssetsFileConfigurations());
            #endregion
            #region Insaurce

            modelBuilder.Configurations.Add(new InsaurceConfigurations());
            #endregion

            #region Logistic
            modelBuilder.Configurations.Add(new LogisticConfigurations());
            modelBuilder.Configurations.Add(new Logistic_FileConfigurations());
            modelBuilder.Configurations.Add(new Logistic_DestinyConfigurations());
            modelBuilder.Configurations.Add(new Logistic_DesPikConfigurations());
            modelBuilder.Configurations.Add(new Logistic_DesTransConfigurations());
            modelBuilder.Configurations.Add(new Logistic_DesOVConfigurations());
            modelBuilder.Configurations.Add(new LogisticLogConfigurations());
            #endregion

            #region Logs
            modelBuilder.Configurations.Add(new LogConfigurations());
            modelBuilder.Configurations.Add(new LogItemConfigurations());

            #endregion

            #region NextAction
            modelBuilder.Configurations.Add(new NextActionConfigurations());
            #endregion

            #region Services
            modelBuilder.Configurations.Add(new ContractConfigurations());
            modelBuilder.Configurations.Add(new Contract_ContactConfigurations());
            modelBuilder.Configurations.Add(new Contract_FileConfigurations());
            modelBuilder.Configurations.Add(new Contract_NotificationConfigurations());
            modelBuilder.Configurations.Add(new FoliosConfigurations());
            modelBuilder.Configurations.Add(new Folios_FileConfigurations());
            modelBuilder.Configurations.Add(new Folios_CommentsConfigurations());
            modelBuilder.Configurations.Add(new TechnicalConfigurations());
            modelBuilder.Configurations.Add(new AssignedTechniciansConfigurations());
            modelBuilder.Configurations.Add(new Contract_SeriesConfigurations());
            modelBuilder.Configurations.Add(new AppoimentConfigurations());
            modelBuilder.Configurations.Add(new Appoiment_FoliosConfigurations());
            modelBuilder.Configurations.Add(new Folios_LogConfigurations());
            modelBuilder.Configurations.Add(new Folios_Diagnostics_SolutionConfigurations());
            modelBuilder.Configurations.Add(new Folios_File_SupportConfigurations());
            modelBuilder.Configurations.Add(new Folios_Questions_AnswerConfigurations());
            modelBuilder.Configurations.Add(new Folios_BreathalyserConfigurations());
            modelBuilder.Configurations.Add(new Folios_Log_BreathalyserConfigurations());
            modelBuilder.Configurations.Add(new TransitConfigurations());
            modelBuilder.Configurations.Add(new Folios_SparePartsConfigurations());
            modelBuilder.Configurations.Add(new TypeMassTransferConfigurations());
            modelBuilder.Configurations.Add(new TypeProductMassTransferConfigurations());
            #endregion


            #region Data to sync
            modelBuilder.Configurations.Add(new DataToSyncConfigurations());
            modelBuilder.Configurations.Add(new DataToSyncLogConfigurations());
            #endregion

            #region PackingBox
            modelBuilder.Configurations.Add(new PackingBoxConfiguration());
            modelBuilder.Configurations.Add(new PackingBox_FileConfiguration());
            modelBuilder.Configurations.Add(new PackingBox_PickingItemConfiguration());
            modelBuilder.Configurations.Add(new PackingBox_WarehouseItemConfiguration());
            modelBuilder.Configurations.Add(new PackingBox_ShipToConfigurations());
            modelBuilder.Configurations.Add(new PackingBoxLogConfigurations());
            #endregion

            #region Label
            modelBuilder.Configurations.Add(new Label_DesingConfigurations());
            modelBuilder.Configurations.Add(new Label_IconConfigurations());
            modelBuilder.Configurations.Add(new Label_InfoConfigurations());
            modelBuilder.Configurations.Add(new Label_ArtIconConfigurations());
            #endregion

            #region Kpi
            modelBuilder.Configurations.Add(new Kpi_ExpenseConfigurations());
            modelBuilder.Configurations.Add(new Kpi_ExpensePOConfigurations());
            modelBuilder.Configurations.Add(new Kpi_ExpenseArtConfigurations());
            modelBuilder.Configurations.Add(new Kpi_ExpenseAcountConfigurations());
            modelBuilder.Configurations.Add(new Kpi_EDR_LogConfigurations());
            modelBuilder.Configurations.Add(new Kpi_CenterCostExpConfiguration());
            #endregion

            #region ANP
            modelBuilder.Configurations.Add(new ANPConfigurations());
            modelBuilder.Configurations.Add(new ANP_EngineeringConfigurations());
            modelBuilder.Configurations.Add(new ANP_FilesConfigurations());
            modelBuilder.Configurations.Add(new ANP_LOGConfigurations());
            modelBuilder.Configurations.Add(new ANP_MaterialsConfigurations());
            modelBuilder.Configurations.Add(new ANP_Planning_MachinesConfigurations());
            modelBuilder.Configurations.Add(new ANP_PlanningConfigurations());
            modelBuilder.Configurations.Add(new ANP_ProductionConfigurations());
            modelBuilder.Configurations.Add(new ANP_QualityConfigurations());
            modelBuilder.Configurations.Add(new ANP_ProcessConfigurations());
            modelBuilder.Configurations.Add(new ANP_Process_MachinesConfigurations());
            #endregion

            #region Prices
            modelBuilder.Configurations.Add(new TariffConfigurations());
            modelBuilder.Configurations.Add(new ImportConfigurations());
            modelBuilder.Configurations.Add(new FreightConfigurations());
            #endregion

            #region Credito 

            modelBuilder.Configurations.Add(new Cre_AccesoriosConfiguration());
            modelBuilder.Configurations.Add(new Cre_AmortizacionConfiguration());
            modelBuilder.Configurations.Add(new Cre_CanalesPublicidadConfiguration());
            modelBuilder.Configurations.Add(new Cre_CanalPagoConfiguration());
            modelBuilder.Configurations.Add(new Cre_CelFotosConfiguration());
            modelBuilder.Configurations.Add(new Cre_CelularEvaluacionConfiguration());
            modelBuilder.Configurations.Add(new Cre_ClienteConfiguration());
            modelBuilder.Configurations.Add(new Cre_ComisionesConfiguration());
            modelBuilder.Configurations.Add(new Cre_ComprobantesConfiguration());
            modelBuilder.Configurations.Add(new Cre_ComprobantesRelacionadosConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConsultaBuroConfiguration());
            modelBuilder.Configurations.Add(new Cre_ContratosConfiguration());
            modelBuilder.Configurations.Add(new Cre_CreditoConfiguration());
            modelBuilder.Configurations.Add(new Cre_DispositivoConfiguration());
            modelBuilder.Configurations.Add(new Cre_EvaluacionConfiguration());
            modelBuilder.Configurations.Add(new Cre_LogLlamadasConfiguration());
            modelBuilder.Configurations.Add(new Cre_MensajesRecordatoriosConfiguration());
            modelBuilder.Configurations.Add(new Cre_PagoAmortizacionConfiguration());
            modelBuilder.Configurations.Add(new Cre_ParametrosConfiguration());
            modelBuilder.Configurations.Add(new Cre_ProdComisionesConfiguration());
            modelBuilder.Configurations.Add(new Cre_ProdPlazosConfiguration());
            modelBuilder.Configurations.Add(new Cre_ProductoConfiguration());
            modelBuilder.Configurations.Add(new Cre_PublicidadConfiguration());
            modelBuilder.Configurations.Add(new Cre_ProdRangoBuroConfiguration());
            modelBuilder.Configurations.Add(new Cre_ReferenciasConfiguration());
            modelBuilder.Configurations.Add(new Cre_TipoProductoConfiguration());
            modelBuilder.Configurations.Add(new Cre_OrdenDePagoConfiguration());
            modelBuilder.Configurations.Add(new Cre_BuroInternoPersonaConfiguration());
            modelBuilder.Configurations.Add(new Cre_BuroInternoCelularConfiguration());
            modelBuilder.Configurations.Add(new Cre_PlazosConfiguration());
            modelBuilder.Configurations.Add(new Cre_CancelacionCreditoConfiguration());
            modelBuilder.Configurations.Add(new Cre_CancelacionFotoCelConfiguration());
            modelBuilder.Configurations.Add(new Cre_FoliosAutorizacionConfiguration());
            modelBuilder.Configurations.Add(new Cre_SA_POS_CreditoConfiguration());
            modelBuilder.Configurations.Add(new Cre_PagosConfiguration());
            modelBuilder.Configurations.Add(new Cre_HistoriaBuroConfiguration());
            modelBuilder.Configurations.Add(new Cre_EvaluacionHistoricoConfiguration());
            modelBuilder.Configurations.Add(new Cre_EvaluacionHistoricoCelConfiguration());
            modelBuilder.Configurations.Add(new Cre_NotificacionesConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cliente_MetaMapConfigurations());
            modelBuilder.Configurations.Add(new CreImagenesAdicionalesConfiguration());
            modelBuilder.Configurations.Add(new Cre_CandadoActivoConfiguration());
            modelBuilder.Configurations.Add(new Cre_TipoCandadoConfiguration());
            modelBuilder.Configurations.Add(new Cre_CandadoConfiguration());
            modelBuilder.Configurations.Add(new Cre_ArticuloConfiguration());
            modelBuilder.Configurations.Add(new Cre_MarcaConfiguration());
            modelBuilder.Configurations.Add(new Cre_ArticuloCandadoConfiguration());
            modelBuilder.Configurations.Add(new Cre_SolicitudConfiguration());
            modelBuilder.Configurations.Add(new Cre_CodigoPostalConfiguration());
            modelBuilder.Configurations.Add(new Cre_InversionistaConfigurations());
            modelBuilder.Configurations.Add(new Cre_SocioConfigurations());
            modelBuilder.Configurations.Add(new Cre_AuditoriaResultadosConfiguration());
            modelBuilder.Configurations.Add(new Cre_AuditoriaScriptsConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConvenioConfigurations());
            modelBuilder.Configurations.Add(new Cre_InversionistaEnConvenioConfiguration());
            modelBuilder.Configurations.Add(new Cre_MovimientosCapitalConvenioConfiguration());
            modelBuilder.Configurations.Add(new Cre_MovimientosCapitalInversionistaConfiguration());
            modelBuilder.Configurations.Add(new Cre_SocioConveniosConfigurations());
            modelBuilder.Configurations.Add(new CreContratosConveniosConfiguration());
            modelBuilder.Configurations.Add(new CreConvenioComisionConfigConfiguration());
            modelBuilder.Configurations.Add(new CreConvenioComisionTransaccionesConfiguration());
            modelBuilder.Configurations.Add(new Cre_TipoProductoCaracteristicaConfiguration());
            modelBuilder.Configurations.Add(new Cre_ArticuloCaracteristicaConfiguration());
            modelBuilder.Configurations.Add(new Cre_ArticuloSocioConfiguration());
            modelBuilder.Configurations.Add(new Cre_ArticuloPrecioConfiguration());
            modelBuilder.Configurations.Add(new Cre_ReestructuraConfiguration());
            modelBuilder.Configurations.Add(new CreConvenioComisionConciliacionLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_EstatusCreditoLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_ReactivacionCreditoLogConfiguration());

            modelBuilder.Configurations.Add(new Cre_WorkFlow_Event_MeasurementConfiguration());
            modelBuilder.Configurations.Add(new Cre_WorkFlow_MeasurementConfiguration());
            modelBuilder.Configurations.Add(new Cre_WorkFlow_TypeConfiguration());
            modelBuilder.Configurations.Add(new Cre_WorkFlow_TypeEventConfiguration());
            modelBuilder.Configurations.Add(new Cre_VentaCanceladaConfiguration());
            modelBuilder.Configurations.Add(new Cre_CatMotivoVentaCanceladaConfiguration());
            modelBuilder.Configurations.Add(new CreAppMsgPopupConfiguration());
            modelBuilder.Configurations.Add(new CreAppMsgToSendConfiguration());
            modelBuilder.Configurations.Add(new CrePreguntasFrecuentesConfiguration());

            modelBuilder.Configurations.Add(new Cre_ConektaEfectivoConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaEfectivoLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaEfectivoOrdenDePagoConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaEfectivoTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_ConektaTarjetaConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaTarjetaLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaTarjetaOrdenDePagoConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaTarjetaTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_OXXOPayTransaccionesConfiguration());
            modelBuilder.Configurations.Add(new Cre_OXXOPayReferenciasConfiguration());
            modelBuilder.Configurations.Add(new Cre_OXXOPayLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_OXXOPayConfigConfiguration());

            modelBuilder.Configurations.Add(new Cre_TemplateCreditoConfiguration());
            modelBuilder.Configurations.Add(new Cre_PlazosTemplateCreditoConfiguration());
            modelBuilder.Configurations.Add(new Cre_ArticuloTemplateCreditoConfiguration());

            modelBuilder.Configurations.Add(new CreAppLogConfiguration());

            modelBuilder.Configurations.Add(new CrePlazosArticuloTemplateCreditoConfiguration());
            modelBuilder.Configurations.Add(new Cre_BirdMensajesConfiguration());
            modelBuilder.Configurations.Add(new Cre_DinamicoConfiguration());
            modelBuilder.Configurations.Add(new Cre_DinamicoBeneficiosConfiguration());
            modelBuilder.Configurations.Add(new Cre_DinamicoPuntosRenovacionConfiguration());
            modelBuilder.Configurations.Add(new Cre_DinamicoPuntosCreditosConfiguration());
            modelBuilder.Configurations.Add(new Cre_DinamicoPonderacionClienteConfiguration());
            modelBuilder.Configurations.Add(new Cre_DinamicoPuntosClienteConfiguration());

            modelBuilder.Configurations.Add(new Cre_LesPagoCargaConfiguration());
            modelBuilder.Configurations.Add(new Cre_LesPagoCargaDetalleConfiguration());

            modelBuilder.Configurations.Add(new Cre_FacturacionSolicitudConfiguration());
            modelBuilder.Configurations.Add(new Cre_FacturacionDetalleVentaConfiguration());

            modelBuilder.Configurations.Add(new Cre_ValidacionColumnaConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaEfectivoReferenciasConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaTarjetaReferenciasConfiguration());


            modelBuilder.Configurations.Add(new Cre_CanalPagoBancoConfiguration());

            #endregion

            #region HeyBank
            // DATR
            modelBuilder.Configurations.Add(new HeyBankDATRConfigConfiguration());
            modelBuilder.Configurations.Add(new HeyBankDATRLogConfiguration());
            modelBuilder.Configurations.Add(new HeyBankDATRTransaccionesConfiguration());

            // TAAS
            modelBuilder.Configurations.Add(new HeyBankTAASConfigConfiguration());
            modelBuilder.Configurations.Add(new HeyBankTAASLogConfiguration());
            modelBuilder.Configurations.Add(new HeyBankTAASTransaccionesConfiguration());

            //VAAS
            modelBuilder.Configurations.Add(new HeyBankVAASConfigConfiguration());
            modelBuilder.Configurations.Add(new HeyBankVAASLogConfiguration());
            modelBuilder.Configurations.Add(new HeyBankVAASTransaccionesConfiguration());

            //DAAS
            modelBuilder.Configurations.Add(new HeyBankDAASConfigConfiguration());
            modelBuilder.Configurations.Add(new HeyBankDAASLogConfiguration());
            modelBuilder.Configurations.Add(new HeyBankDAASTransaccionesConfiguration());

            //CAAS
            modelBuilder.Configurations.Add(new HeyBankCAASConfigConfiguration());
            modelBuilder.Configurations.Add(new HeyBankCAASLogConfiguration());
            modelBuilder.Configurations.Add(new HeyBankCAASTransaccionesConfiguration());
            #endregion

            #region Conectores_Credito

            modelBuilder.Configurations.Add(new Cre_BuroCreditoLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_BuroCreditoConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_BuroCreditoTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_ConektaLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_STPLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_STPConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_STPTransaccionesConfiguration());
            modelBuilder.Configurations.Add(new Cre_STPSolicitudesConfiguration());
            modelBuilder.Configurations.Add(new Cre_STPConciliacionConfiguration());
            modelBuilder.Configurations.Add(new Cre_STPHistoricoConsultaConciliacionConfiguration());


            modelBuilder.Configurations.Add(new Cre_BirdLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_BirdConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_BirdTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_SafeUEMLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_SafeUEMConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_SafeUEMTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_CirculoCreditoLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_CirculoCreditoConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_CirculoCreditoTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoEstadoCivilConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoFrecuenciaPagosConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoPrevencionConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoResidenciaConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoTipoAsentamientoConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoTipoCreditoConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoTipoCuentaConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoTipoDomicilioConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoTipoResponsabilidadConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoUnidadMonetariaConfiguration());
            modelBuilder.Configurations.Add(new Cre_CirculoCreditoCANConfiguration());
            modelBuilder.Configurations.Add(new Cre_CirculoCreditoConsultaConfiguration());
            modelBuilder.Configurations.Add(new Cre_CirculoCreditoCreditosConfiguration());
            modelBuilder.Configurations.Add(new Cre_CirculoCreditoDomiciliosConfiguration());
            modelBuilder.Configurations.Add(new Cre_CirculoCreditoEmpleosConfiguration());
            modelBuilder.Configurations.Add(new Cre_CirculoCreditoScoreConfiguration());
            modelBuilder.Configurations.Add(new CreCirculoCreditoConfiguration());
            modelBuilder.Configurations.Add(new CreCirculoCreditoPersonaConfiguration());
            modelBuilder.Configurations.Add(new Cre_CirculoCreditoScoreRazonesConfiguration());
            modelBuilder.Configurations.Add(new Cre_Cat_CirculoCreditoRazonesConfiguration());






            modelBuilder.Configurations.Add(new Cre_SMSMasivosLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_SMSMasivosConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_SMSMasivosTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_MoffinLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_MoffinConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_MoffinTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_MetaMapReferenciaConfiguration());
            modelBuilder.Configurations.Add(new Cre_MetaMapTransaccionesConfiguration());
            modelBuilder.Configurations.Add(new Cre_MetaMapLogConfiguration());


            modelBuilder.Configurations.Add(new Cre_SuperCreditosConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_SuperCreditosLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_SuperCreditosTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_TrustonicConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_TrustonicLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_TrustonicTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_DataCultrConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_DataCultrLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_DataCultrTransaccionesConfiguration());


            modelBuilder.Configurations.Add(new Cre_MoonFlowConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_MoonFlowLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_MoonFlowTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_DataCultrTabletConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_DataCultrTabletLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_DataCultrTabletTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_TruoraConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_TruoraLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_TruoraTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_PayTriggerConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_PayTriggerLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_PayTriggerTransaccionesConfiguration());

            modelBuilder.Configurations.Add(new Cre_TruoraReferenciaConfiguration());

            modelBuilder.Configurations.Add(new Cre_KnoxGuardConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_KnoxGuardLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_KnoxGuardTransaccionesConfiguration());


            modelBuilder.Configurations.Add(new Cre_ConektaClienteTarjetasConfiguration());
            modelBuilder.Configurations.Add(new Cre_ConektaClienteConfiguration());

            modelBuilder.Configurations.Add(new Cre_ModeliasConfigConfiguration());
            modelBuilder.Configurations.Add(new Cre_ModeliasLogConfiguration());
            modelBuilder.Configurations.Add(new Cre_ModeliasTransaccionesConfiguration());
            #endregion

            #region Vales
            modelBuilder.Configurations.Add(new ValeConfigurations());
            modelBuilder.Configurations.Add(new Vales_FileConfigurations());
            #endregion

            #region AMEX

            modelBuilder.Configurations.Add(new Trav_CardConfigurations());
            modelBuilder.Configurations.Add(new Trav_Invoice_FileConfigurations());
            modelBuilder.Configurations.Add(new Trav_Invoice_TaxConfigurations());
            modelBuilder.Configurations.Add(new Trav_InvoiceConfigurations());
            modelBuilder.Configurations.Add(new Trav_ItemConfigurations());
            modelBuilder.Configurations.Add(new Trav_LogConfigurations());
            modelBuilder.Configurations.Add(new Trav_re_Invoice_ItemConfigurations());
            modelBuilder.Configurations.Add(new Trav_re_User_ItemConfigurations());
            modelBuilder.Configurations.Add(new Trav_TypeExpenseConfigurations());
            modelBuilder.Configurations.Add(new Trav_PolItemConfigurations());
            modelBuilder.Configurations.Add(new Trav_PolGroupConfigurations());
            #endregion

            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();

    }
}
}
