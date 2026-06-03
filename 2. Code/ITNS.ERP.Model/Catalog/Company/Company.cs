using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog.Credit;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class Company : CommonTableTrackingWithId
    {
        public Company()
        {
            this.CompanyStructure = new HashSet<CompanyStructure>();
            this.CompanyGeneralAccount = new HashSet<CompanyGeneralAccount>();
            this.CompanyDevices = new HashSet<CompanyDevices>();

            this.Warehouse = new HashSet<Warehouse>();
            this.Requisition = new HashSet<Requisition>();
            this.Quotation = new HashSet<Quotation>();
            this.Sale = new HashSet<Sale>();
            this.SA_POSPayJoyBalance = new HashSet<SA_POSPayJoyBalance>();
            this.PurchaseOrder = new HashSet<PurchaseOrder>();
            this.PPInvoice = new HashSet<PPInvoice>();
            this.Adjust = new HashSet<Adjust>();
            this.Transfer = new HashSet<Transfer>();
            this.ProductionData = new HashSet<ProductionData>();
            this.PlanningHead = new HashSet<PlanningHead>();
            this.DocumentWarehouse = new HashSet<DocumentWarehouse>();
            this.SyncPOL = new HashSet<SyncPOL>();
            this.ConvertMP = new HashSet<ConvertMP>();
            this.CFDI_Invoice = new HashSet<CFDI_Invoice>();
            this.MonthlyClosure = new HashSet<MonthlyClosure>();
            this.ManualPolicy = new HashSet<ManualPolicy>();
            this.PolicyTemplate = new HashSet<PolicyTemplate>();
            this.Maintenance = new HashSet<Maintenance>();
            this.RequestQuotation = new HashSet<RequestQuotation>();
            this.PPInvoice_Return = new HashSet<PPInvoice_Return>();
            this.MassTransfer = new HashSet<MassTransfer>();
            this.Consolidated = new HashSet<Consolidated>();
            this.PurchaseOrderExternals = new HashSet<PurchaseOrderExternal>();
            this.ExchangeCoverage = new HashSet<ExchangeCoverage>();
            #region Catalogs
            this.Article = new HashSet<Article>();
            this.Class = new HashSet<Class>();
            this.Group = new HashSet<Group>();
            this.SubGroup = new HashSet<SubGroup>();
            this.Type = new HashSet<Type>();
            this.Location = new HashSet<Location>();
            this.Department = new HashSet<Department>();
            this.PaymentTerms = new HashSet<PaymentTerms>(); 
            this.Provider = new HashSet<Provider>();
            this.Customer = new HashSet<Customer>();
            this.ProductSpecification = new HashSet<ProductSpecification>();
            this.Bank = new HashSet<Bank>();
            this.Process = new HashSet<Process>();
            this.Machine = new HashSet<Machine>();
            this.Reason = new HashSet<Reason>();
            this.Concept = new HashSet<Concept>();
            this.Account = new HashSet<Account>();
            this.AccountType = new HashSet<AccountType>();
            this.AccountItemType = new HashSet<AccountItemType>();
            this.CreditNoteConcept = new HashSet<CreditNoteConcept>();
            this.CustomsRegime = new HashSet<CustomsRegime>();
            this.LegendInvoice = new HashSet<LegendInvoice>();
            this.KPIS_Parameters = new HashSet<KPIS_Parameters>();
            this.Indicators = new HashSet<Indicators>();
            this.CFDI_Manual = new HashSet<CFDI_Manual>();
            this.Brands = new HashSet<Brand>();
            this.Buyers = new HashSet<Buyers>();
            this.TypeFile = new HashSet<TypeFile>();
            this.CargoShip = new HashSet<CargoShip>();
            this.ExternalConnection = new HashSet<ExternalConnection>();
            this.CostCenter = new HashSet<CostCenter>();

            #region CartaPorte
            this.IdentificacionVehicular = new HashSet<IdentificacionVehicular>();
            this.Seguros = new HashSet<Seguros>();
            this.Remolques = new HashSet<Remolques>();
            this.TiposFigura = new HashSet<TiposFigura>();
            this.AutoTransporte = new HashSet<AutoTransporte>();
            #endregion

            this.ConfigPACS = new HashSet<ConfigPACS>();
            this.AssetsManagers = new HashSet<AssetsManagers>();
        

            #region Retail
            this.BranchClassification= new HashSet<BranchClassification>();
            this.BranchType = new HashSet<BranchType>();
            this.RetailTypeSale = new HashSet<RetailTypeSale>();
            this.RetailPaymentMethod=new HashSet<RetailPaymentMethod>();
            this.SA_POS = new HashSet<SA_POS>();
            this.Group_SpecialOffer = new HashSet<Group_SpecialOffer>();
            this.SpecialOffer = new HashSet<SpecialOffer>();
            this.PriceList = new HashSet<PriceList>();
            this.RetailReasonForCancellation = new HashSet<RetailReasonForCancellation>();
            this.Weekly = new HashSet<RetailPayWeekly>();
            this.Retail_DownPaymentRanges = new HashSet<Retail_DownPaymentRanges>();
            this.Retail_DownPRangeFinancial = new HashSet<Retail_DownPRangeFinancial>();
            this.Retail_PayjoyModel = new HashSet<Retail_PayjoyModel>();
            #endregion

            this.Discounts = new HashSet<Discounts>();

            this.RegionDestination = new HashSet<RegionDestination>();
            this.Pol_Diario = new HashSet<Pol_Diario>();
            this.OperatingExpenseGroup = new HashSet<OperatingExpenseGroup>();
            this.ApiKey = new HashSet<ApiKey>();
            #endregion

            #region Request Quotation Catalogs
            this.RQ_Product = new HashSet<RQ_Product>();
            this.RQ_Application = new HashSet<RQ_Application>();
            this.RQ_BusinessType = new HashSet<RQ_BusinessType>();
            this.RQ_DesignBasis = new HashSet<RQ_DesignBasis>();
            this.RQ_AdhesiveBase = new HashSet<RQ_AdhesiveBase>();
            this.RQ_AdhesiveType = new HashSet<RQ_AdhesiveType>();
            this.RQ_TypeSupport = new HashSet<RQ_TypeSupport>();
            this.RQ_AdhesiveArea = new HashSet<RQ_AdhesiveArea>();
            this.RQ_Tolerance = new HashSet<RQ_Tolerance>();
            this.RQ_TypeMarket = new HashSet<RQ_TypeMarket>();
            this.RQ_Presentation = new HashSet<RQ_Presentation>();
            this.RQ_Arrangement = new HashSet<RQ_Arrangement>();
            this.RQ_Packaging = new HashSet<RQ_Packaging>();
            this.RQ_PPAP = new HashSet<RQ_PPAP>();
            this.RQ_LabelIRGSA = new HashSet<RQ_LabelIRGSA>();
            this.RQ_TypeFlooring = new HashSet<RQ_TypeFlooring>();
            this.RQ_TypeBox = new HashSet<RQ_TypeBox>();
            #endregion
            this.SummaryClosedContracts = new HashSet<SummaryClosedContracts>();
            this.Assets = new HashSet<Assets>();
            this.AssetClassification = new HashSet<AssetClassification>();
            this.Naviera = new HashSet<Naviera>();
            this.TransformationMaterial = new HashSet<TransformationMaterial>();
            this.ExtraField = new HashSet<ExtraField>();
            this.Roles = new HashSet<Roles>();
            this.Region = new HashSet<Region>();
            this.LogSyncSellerCenter = new HashSet<LogSyncSellerCenter>();


            this.Classification_1 = new HashSet<Classification_1>();
            this.Classification_2 = new HashSet<Classification_2>();
            this.Classification_3 = new HashSet<Classification_3>();
            this.Classification_4 = new HashSet<Classification_4>();
            this.Classification_5 = new HashSet<Classification_5>();

            this.Classification_6 = new HashSet<Classification_6>();
            this.Classification_7 = new HashSet<Classification_7>();
            this.Classification_8 = new HashSet<Classification_8>();
            this.Classification_9 = new HashSet<Classification_9>();
            this.Classification_10 = new HashSet<Classification_10>();

            this.Classification_11 = new HashSet<Classification_11>();
            this.Classification_12 = new HashSet<Classification_12>();
            this.Classification_13 = new HashSet<Classification_13>();
            this.Classification_14 = new HashSet<Classification_14>();
            this.Classification_15 = new HashSet<Classification_15>();


            this.TypeContract = new HashSet<TypeContract>();
            this.Contract = new HashSet<Contract>();
            this.InvoicePComment = new HashSet<InvoicePComment>();
            this.CompanyLabel = new HashSet<CompanyLabel>();

            this.Folios = new HashSet<Folios>();
            this.TypeServices = new HashSet<TypeServices>();
            this.Channel = new HashSet<Channel>();

            this.Technical = new HashSet<Technical>();
            this.ServiceOffice = new HashSet<ServiceOffice>();

            this.Appoiment = new HashSet<Appoiment>();
            this.PettyCashRequests = new HashSet<PettyCashRequests>();
            this.ExpenseTypes = new HashSet<ExpenseType>();
            this.PettyCashRequest_ExpenseReport = new HashSet<PettyCashRequest_ExpenseReport>();
            this.PettyCashRequest_MgrExpenseReport = new HashSet<PettyCash_MgrExpenseReport>();
            this.TypeOfTransport = new HashSet<TypeOfTransport>();
            this.ContractExceptionService = new HashSet<ContractExceptionService>();

            this.TravelExpenses = new HashSet<TravelExpenses>();
            this.Log = new HashSet<Log>();
            this.Zone = new HashSet<Zone>();
            this.Division = new HashSet<Division>();
            this.Plaza = new HashSet<Plaza>();
            this.Insaurce = new HashSet<Insaurce>();

            #region ANP

            this.TypeDocumentApproval = new HashSet<TypeDocumentApproval>();
            this.ANP = new HashSet<ANP>();

            #endregion

            #region DataToSync
            this.DataToSync = new HashSet<Model.DataToSync>();
            this.DataToSyncLog = new HashSet<DataToSyncLog>();
            #endregion

            this.POSItems_Denied = new HashSet<POSItems_Denied>();
            this.TypeDevices = new HashSet<TypeDevices>();
            this.Financial = new HashSet<Financial>();


            
            this.SampleApplication = new HashSet<SampleApplication>();
            this.ThirdGroup= new HashSet<ThirdGroup>();


            this.Missing = new HashSet<Missing>();
            this.FileExtensions = new HashSet<FileExtensions>();

            #region Credito
            this.ClientesCredito = new HashSet<CreCliente>();
            this.ProductosCredito = new HashSet<CreProducto>();
            this.Creditos = new HashSet<CreCredito>();

            this.Cre_Notificaciones = new HashSet<Cre_Notificaciones>();
            this.SolicitudesCredito = new HashSet<CreSolicitud>();
            this.Cre_Socio = new HashSet<Cre_Socio>();
            this.Cre_Inversionista = new HashSet<Cre_Inversionista>();
            this.Cre_Convenio = new HashSet<Cre_Convenio>();
            this.Cre_WorkFlowType = new HashSet<Cre_WorkFlow_Type>(); 
            this.Cre_WorkFlowTypeEvent = new HashSet<Cre_WorkFlow_TypeEvent>();
            this.TemplatesCredito = new HashSet<CreTemplateCredito>();
            this.SolicitudFacturacionCredito = new HashSet<CreFacturacionSolicitud>();
            #endregion

            this.PayJoy_Discount_Tab = new HashSet<PayJoy_Discount_Tab >();
            this.PreInventorySchedule = new HashSet<PreInventorySchedule>();

            this.Coupons = new HashSet<Coupons>();
            this.CellPhoneMinutes = new HashSet<CellPhoneMinutes>();
            this.ConvertProductClearance = new HashSet<ConvertProductClearance>();
            this.Vales = new HashSet<Vales>();
            this.ClassificationVale = new HashSet<ClassificationVale>();
            this.GroupVale = new HashSet<GroupVale>();
            this.Kpi_EDR_Log= new HashSet<Kpi_EDR_Log>();
            this.FiscalAddress = new HashSet<FiscalAddress>();
            this.SA_POSHitBalance = new HashSet<SA_POSHitBalance>();

            this.Parameters_LessPago = new HashSet<Parameters_LessPago>();
            this.Priority = new HashSet<Priority>();
            this.BarCodesFromProviders = new HashSet<BarCodesFromProviders>();
            this.SA_POSLessPagoBalance = new HashSet<SA_POSLessPagoBalance>();
            this.AccountGroup = new HashSet<AccountGroup>();


            #region Ecommerce

            this.Ecommerce_Cat_Group = new HashSet<Ecommerce_Cat_Group>();
            this.Ecommerce_Cat_SubGroup = new HashSet<Ecommerce_Cat_SubGroup>();
            this.Ecommerce_Cat_ThirdGroup = new HashSet<Ecommerce_Cat_ThirdGroup>();

            this.Ecommerce_Classification_1 = new HashSet<Ecommerce_Classification_1>();
            this.Ecommerce_Classification_2 = new HashSet<Ecommerce_Classification_2>();
            this.Ecommerce_Classification_3 = new HashSet<Ecommerce_Classification_3>();
            this.Ecommerce_Classification_4 = new HashSet<Ecommerce_Classification_4>();
            this.Ecommerce_Classification_5 = new HashSet<Ecommerce_Classification_5>();
            this.Ecommerce_Classification_6 = new HashSet<Ecommerce_Classification_6>();
            this.Ecommerce_Classification_7 = new HashSet<Ecommerce_Classification_7>();
            this.Ecommerce_Classification_8 = new HashSet<Ecommerce_Classification_8>();
            this.Ecommerce_Classification_9 = new HashSet<Ecommerce_Classification_9>();
            this.Ecommerce_Classification_10 = new HashSet<Ecommerce_Classification_10>();
            this.Ecommerce_Classification_11 = new HashSet<Ecommerce_Classification_11>();
            this.Ecommerce_Classification_12 = new HashSet<Ecommerce_Classification_12>();
            this.Ecommerce_Classification_13 = new HashSet<Ecommerce_Classification_13>();
            this.Ecommerce_Classification_14 = new HashSet<Ecommerce_Classification_14>();
            this.Ecommerce_Classification_15 = new HashSet<Ecommerce_Classification_15>();

            this.Ecommerce_Cat_Article = new HashSet<Ecommerce_Cat_Article>();

            this.Ecommerce_GroupLog = new HashSet<Ecommerce_GroupLog>();


            #endregion

            #region Amex
            this.Trav_TypeExpense = new HashSet<Trav_TypeExpense>();
            this.Trav_Card = new HashSet<Trav_Card>();
            this.Trav_Invoice = new HashSet<Trav_Invoice>(); 
            #endregion
            this.ConfigurationLedgerLMX = new HashSet<ConfigurationLedgerLMX>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string RFC { get; set; }
        public string LegalName { get; set; }
        public string Prefix { get; set; }
        public string FolioImmex { get; set; }
        public int Cat_CityId_FK { get; set; }
        public string Street { get; set; }
        public string OutdoorNumber { get; set; }
        public string InteriorNumber { get; set; }
        public string ReferenceStreet { get; set; }
        public string Colony { get; set; }
        public string PostalCode { get; set; }
        public string PhoneNumber { get; set; }
        public bool Active { get; set; }
        public int PolicyClass { get; set; }
        public string LogoUrl { get; set; }
        public string ColorPDF { get; set; }
        public string FullAddres
        {
            get
            {
                return string.Format("{0} {1} {2}, {3} {4}, {5}", this.Street, this.OutdoorNumber, this.Colony, this.City.Name, this.City.State.Abbreviated, this.PostalCode);
            }
        }

        public string PasswordSAT { get; set; }
        public string UserNamePac { get; set; }
        public string UserPasswordPac { get; set; }
        public string FileName_Cer { get; set; }
        public string FileName_Key { get; set; }
        public string Compaqi_Key { get; set; }
        public string Ticket_Key { get; set; }
        public int InvoicePDF { get; set; }
        public int? SAT_TaxRegimeId_FK { get; set; }
        #region Colors
        public string HeaderBackGroundColor { get; set; }
        public string OptionsBackGroundColor { get; set; }
        public string HomeIconSectionBackGroundColor { get; set; }
        public string HomeIconForeColor { get; set; }
        public string BodyBackgroundColor { get; set; }
        #endregion

     


        public virtual City City { get; set; }
        public virtual CompanyStartFolio CompanyStartFolio { get; set; }
        public virtual CompanySystemAlteration CompanySystemAlteration { get; set; }
        public virtual CompanyConfigAccount CompanyConfigAccount { get; set; }
        public virtual CompanyAuthorizationRange CompanyAuthorizationRange { get; set; }
        public virtual CompanyConfigPOS CompanyConfigPOS { get; set; }
        public virtual ICollection<CompanyStructure> CompanyStructure { get; set; }
        public virtual ICollection<CompanyGeneralAccount> CompanyGeneralAccount { get; set; }
        public virtual ICollection<CompanyDevices> CompanyDevices { get; set; }


        public virtual ICollection<Warehouse> Warehouse { get; set; }
        public virtual ICollection<Requisition> Requisition { get; set; }
        public virtual ICollection<Quotation> Quotation { get; set; }
        public virtual ICollection<PurchaseOrder> PurchaseOrder { get; set; }
        public virtual ICollection<Reception> Reception { get; set; }
        
        public virtual ICollection<PPInvoice> PPInvoice { get; set; }
        
        public virtual ICollection<Adjust> Adjust { get; set; }
        public virtual ICollection<Transfer> Transfer { get; set; }
        public virtual ICollection<ConvertMP> ConvertMP { get; set; }
        public virtual ICollection<ProductionData> ProductionData { get; set; }
        public virtual ICollection<PlanningHead> PlanningHead { get; set; }
        public virtual ICollection<DocumentWarehouse> DocumentWarehouse { get; set; }
        public virtual ICollection<SyncPOL> SyncPOL { get; set; }
        public virtual ICollection<CFDI_Invoice> CFDI_Invoice { get; set; }
        public virtual ICollection<MonthlyClosure> MonthlyClosure { get; set; }
        public virtual ICollection<ManualPolicy> ManualPolicy { get; set; }
        public virtual ICollection<PolicyTemplate> PolicyTemplate { get; set; }
        public virtual ICollection<Maintenance> Maintenance { get; set; }
        public virtual ICollection<RequestQuotation> RequestQuotation { get; set; }
        public virtual ICollection<PPInvoice_Return> PPInvoice_Return { get; set; }
        public virtual ICollection<MassTransfer> MassTransfer { get; set; }
        public virtual ICollection<Consolidated> Consolidated { get; set; }
        public virtual ICollection<PurchaseOrderExternal> PurchaseOrderExternals { get; set; }
        public virtual ICollection<CFDI_Manual> CFDI_Manual { get; set; }

        public virtual ICollection<ExchangeCoverage> ExchangeCoverage { get; set; }

        #region Catalogs
        public virtual ICollection<Article> Article { get; set; }
        public virtual ICollection<Class> Class { get; set; }
        public virtual ICollection<Group> Group { get; set; }
        public virtual ICollection<SubGroup> SubGroup { get; set; }
        public virtual ICollection<Type> Type { get; set; }
        public virtual ICollection<Location> Location { get; set; }
        public virtual ICollection<Department> Department { get; set; }
        public virtual ICollection<PaymentTerms> PaymentTerms { get; set; }
        public virtual ICollection<Provider> Provider { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<ProductSpecification> ProductSpecification { get; set; }
        public virtual ICollection<Bank> Bank { get; set; }
        public virtual ICollection<Process> Process { get; set; }
        public virtual ICollection<Machine> Machine { get; set; }
        public virtual ICollection<Reason> Reason { get; set; }
        public virtual ICollection<Concept> Concept { get; set; }
        public virtual ICollection<Account> Account { get; set; }
        public virtual ICollection<AccountType> AccountType { get; set; }
        public virtual ICollection<AccountItemType> AccountItemType { get; set; }
        public virtual ICollection<CreditNoteConcept> CreditNoteConcept { get; set; }
        public virtual ICollection<CustomsRegime> CustomsRegime { get; set; }
        public virtual ICollection<LegendInvoice> LegendInvoice { get; set; }
        public virtual ICollection<KPIS_Parameters> KPIS_Parameters { get; set; }
        public virtual ICollection<Indicators> Indicators { get; set; }
        public virtual ICollection<Brand> Brands { get; set; }
        public virtual ICollection<Buyers> Buyers { get; set; }
        public virtual ICollection<TypeFile> TypeFile { get; set; }
        public virtual ICollection<CargoShip> CargoShip { get; set; }
        public virtual ICollection<ExternalConnection> ExternalConnection { get; set; }
        public virtual ICollection<LogSyncSellerCenter> LogSyncSellerCenter { get; set; }
        public virtual ICollection<CostCenter> CostCenter { get; set; }

        #region CartaPorte

        public virtual ICollection<IdentificacionVehicular> IdentificacionVehicular { get; set; }
        public virtual ICollection<Seguros> Seguros { get; set; }
        public virtual ICollection<Remolques> Remolques { get; set; }
        public virtual ICollection<TiposFigura> TiposFigura { get; set; }
        public virtual ICollection<AutoTransporte> AutoTransporte { get; set; }
        #endregion
        public virtual ICollection<ConfigPACS> ConfigPACS { get; set; }
        public virtual ICollection<AssetsManagers> AssetsManagers { get; set; }
        public virtual ICollection<ExpenseType> ExpenseTypes { get; set; }
    

        #region Retail
        public virtual ICollection<BranchClassification> BranchClassification { get; set; }
        public virtual ICollection<BranchType> BranchType { get; set; }
        public virtual ICollection<RetailTypeSale> RetailTypeSale { get; set; }
        public virtual ICollection<RetailPaymentMethod> RetailPaymentMethod { get; set; }
        public virtual ICollection<RetailTypeFiles> RetailTypeFiles { get; set; }
        public virtual ICollection<Group_SpecialOffer> Group_SpecialOffer { get; set; }
        public virtual ICollection<SpecialOffer> SpecialOffer { get; set; }
        public virtual ICollection<PriceList> PriceList { get; set; }
        public virtual ICollection<RetailReasonForCancellation> RetailReasonForCancellation { get; set; }
        public virtual ICollection<RetailPayWeekly> Weekly { get; set; }

        public virtual ICollection<Retail_DownPaymentRanges> Retail_DownPaymentRanges { get; set; }
        public virtual ICollection<Retail_DownPRangeFinancial> Retail_DownPRangeFinancial { get; set; }
        public virtual ICollection<Retail_PayjoyModel> Retail_PayjoyModel { get; set; }
        #endregion
        public virtual ICollection<Discounts> Discounts { get; set; }
        public virtual ICollection<RegionDestination> RegionDestination { get; set; }

        public virtual ICollection<Pol_Diario> Pol_Diario { get; set; }

        public virtual ICollection<OperatingExpenseGroup> OperatingExpenseGroup { get; set; }
        public virtual ICollection<ApiKey> ApiKey { get; set; }
        #endregion

        #region Request Quotation Catalogs
        public virtual ICollection<RQ_Product> RQ_Product { get; set; }
        public virtual ICollection<RQ_Application> RQ_Application { get; set; }
        public virtual ICollection<RQ_BusinessType> RQ_BusinessType { get; set; }
        public virtual ICollection<RQ_DesignBasis> RQ_DesignBasis { get; set; }
        public virtual ICollection<RQ_AdhesiveBase> RQ_AdhesiveBase { get; set; }
        public virtual ICollection<RQ_AdhesiveType> RQ_AdhesiveType { get; set; }
        public virtual ICollection<RQ_TypeSupport> RQ_TypeSupport { get; set; }
        public virtual ICollection<RQ_AdhesiveArea> RQ_AdhesiveArea { get; set; }
        public virtual ICollection<RQ_Tolerance> RQ_Tolerance { get; set; }
        public virtual ICollection<RQ_TypeMarket> RQ_TypeMarket { get; set; }
        public virtual ICollection<RQ_Presentation> RQ_Presentation { get; set; }
        public virtual ICollection<RQ_Arrangement> RQ_Arrangement { get; set; }
        public virtual ICollection<RQ_Packaging> RQ_Packaging { get; set; }
        public virtual ICollection<RQ_PPAP> RQ_PPAP { get; set; }
        public virtual ICollection<RQ_LabelIRGSA> RQ_LabelIRGSA { get; set; }
        public virtual ICollection<RQ_TypeFlooring> RQ_TypeFlooring { get; set; }
        public virtual ICollection<RQ_TypeBox> RQ_TypeBox { get; set; }
        //public virtual ICollection<CauseRejection> RQ_CauseRejection { get; set; }
        #endregion


        public virtual ICollection<Assets> Assets { get; set; }
        public virtual ICollection<AssetClassification> AssetClassification { get; set; }
        public virtual ICollection<SummaryClosedContracts> SummaryClosedContracts { get; set; }
        public virtual ICollection<Naviera> Naviera { get; set; } 

        public virtual ICollection<TransformationMaterial> TransformationMaterial { get; set; }
        public virtual ICollection<ExtraField> ExtraField { get; set; }
        public virtual ICollection<Roles> Roles { get; set; }
        public virtual ICollection<Region> Region { get; set; }


        public virtual ICollection<Classification_1> Classification_1 { get; set; }
        public virtual ICollection<Classification_2> Classification_2 { get; set; }
        public virtual ICollection<Classification_3> Classification_3 { get; set; }
        public virtual ICollection<Classification_4> Classification_4 { get; set; }
        public virtual ICollection<Classification_5> Classification_5 { get; set; }
        public virtual ICollection<Classification_6> Classification_6 { get; set; }
        public virtual ICollection<Classification_7> Classification_7 { get; set; }
        public virtual ICollection<Classification_8> Classification_8 { get; set; }
        public virtual ICollection<Classification_9> Classification_9 { get; set; }
        public virtual ICollection<Classification_10> Classification_10 { get; set; }
        public virtual ICollection<Classification_11> Classification_11 { get; set; }
        public virtual ICollection<Classification_12> Classification_12 { get; set; }
        public virtual ICollection<Classification_13> Classification_13 { get; set; }
        public virtual ICollection<Classification_14> Classification_14 { get; set; }
        public virtual ICollection<Classification_15> Classification_15 { get; set; }
        public virtual ICollection<Contract> Contract { get; set; }
        public virtual ICollection<TypeContract> TypeContract { get; set; }
        public virtual ICollection<InvoicePComment> InvoicePComment { get; set; }
        public virtual ICollection<CompanyLabel> CompanyLabel { get; set; }
        public virtual ICollection<Folios> Folios { get; set; }
        public virtual ICollection<TypeServices> TypeServices { get; set; }
        public virtual ICollection<Channel> Channel { get; set; }
        public virtual ICollection<Technical> Technical { get; set; }
        public virtual ICollection<ServiceOffice> ServiceOffice { get; set; }
        public virtual ICollection<Appoiment> Appoiment { get; set; }
   
        public virtual ICollection<Questions> Questions { get; set; }
        public virtual ICollection<PettyCashRequests> PettyCashRequests { get; set; }
        public virtual ICollection<PettyCashRequest_ExpenseReport> PettyCashRequest_ExpenseReport { get; set; }
        public virtual ICollection<PettyCash_MgrExpenseReport> PettyCashRequest_MgrExpenseReport { get; set; }
        public virtual ICollection<TypeOfTransport> TypeOfTransport { get; set; }
        public virtual ICollection<ContractExceptionService> ContractExceptionService { get; set; }
        public virtual ICollection<TravelExpenses> TravelExpenses { get; set; }
        public virtual ICollection<Log> Log { get; set; }
        public virtual ICollection<Zone> Zone { get; set; }
        public virtual ICollection<Division> Division { get; set; }
        public virtual ICollection<Plaza> Plaza { get; set; }
        public virtual ICollection<Insaurce> Insaurce { get; set; }
        public virtual ICollection<AccountGroup> AccountGroup { get; set; }

        #region Sales/Pos
        public virtual ICollection<Sale> Sale { get; set; }
        public virtual ICollection<SA_POS> SA_POS { get; set; }
        public virtual ICollection<SA_POSPayJoyBalance> SA_POSPayJoyBalance { get; set; }
        public virtual ICollection<POSItems_Denied> POSItems_Denied { get; set; }

        public virtual ICollection<PayJoy_Discount_Tab > PayJoy_Discount_Tab { get; set; }
        public virtual ICollection<PreInventorySchedule> PreInventorySchedule { get; set; }

        public virtual ICollection<Coupons> Coupons { get; set; }
        public virtual ICollection<CellPhoneMinutes> CellPhoneMinutes { get; set; }
        public virtual ICollection<SA_POSHitBalance> SA_POSHitBalance { get; set; }
        public ICollection<SA_POSLessPagoBalance> SA_POSLessPagoBalance { get; set; }
        #endregion

        #region ANP


        public virtual ICollection<TypeDocumentApproval> TypeDocumentApproval { get; set; }
        public virtual ICollection<ANP> ANP { get; set; }

        #endregion

        #region DataToSync
        public virtual ICollection<Model.DataToSync> DataToSync { get; set; }
        public virtual ICollection<DataToSyncLog> DataToSyncLog { get; set; }
        #endregion

        

        
        public virtual ICollection<TypeDevices> TypeDevices { get; set; }
        public virtual ICollection<Financial> Financial { get; set; }

        public virtual ICollection<SampleApplication> SampleApplication { get; set; }
        
        public virtual ICollection<ThirdGroup> ThirdGroup { get; set; }

        public virtual ICollection<Missing> Missing { get; set; }
        public virtual ICollection<FileExtensions> FileExtensions { get; set; }

        public virtual ICollection<ConvertProductClearance> ConvertProductClearance { get; set; }
        public virtual ICollection<Vales> Vales { get; set; }

        public virtual ICollection<ClassificationVale> ClassificationVale { get; set; }
        public virtual ICollection<GroupVale> GroupVale { get; set; }
        public virtual ICollection<Kpi_EDR_Log> Kpi_EDR_Log { get; set; }
        public virtual ICollection<FiscalAddress> FiscalAddress { get; set; }
        public virtual ICollection<Parameters_LessPago> Parameters_LessPago { get; set; }
        public virtual ICollection<Priority> Priority { get; set; }
        public virtual SAT_TaxRegime SAT_TaxRegime { get; set; }
        public virtual ICollection<BarCodesFromProviders> BarCodesFromProviders { get; set; }
        public ICollection<ConfigurationLedgerLMX> ConfigurationLedgerLMX { get; set; }

        #region Credito
        public virtual ICollection<CreCredito> Creditos { get; set; }
        public virtual ICollection<CreProducto> ProductosCredito { get; set; }
        public virtual ICollection<CreCliente> ClientesCredito { get; set; }

        public virtual ICollection<Cre_Notificaciones> Cre_Notificaciones { get; set; }
        public virtual ICollection<CreSolicitud> SolicitudesCredito { get; set; }
        public virtual ICollection<Cre_Socio> Cre_Socio { get; set; }
        public virtual ICollection<Cre_Inversionista> Cre_Inversionista { get; set; }
        public virtual ICollection<Cre_Convenio> Cre_Convenio { get; set; }
        public virtual ICollection<Cre_WorkFlow_Type> Cre_WorkFlowType { get; set; }
        public virtual ICollection<Cre_WorkFlow_TypeEvent> Cre_WorkFlowTypeEvent { get; set; }
        public virtual ICollection<CreTemplateCredito> TemplatesCredito{ get; set; }
        public virtual ICollection<CreFacturacionSolicitud> SolicitudFacturacionCredito { get; set; }


        #endregion


        #region Ecommerce

        public virtual ICollection<Ecommerce_Cat_Group> Ecommerce_Cat_Group { get; set; }
        public virtual ICollection<Ecommerce_Cat_SubGroup> Ecommerce_Cat_SubGroup { get; set; }
        public virtual ICollection<Ecommerce_Cat_ThirdGroup> Ecommerce_Cat_ThirdGroup { get; set; }

        public virtual ICollection<Ecommerce_Classification_1> Ecommerce_Classification_1 { get; set; }

        public virtual ICollection<Ecommerce_Classification_2> Ecommerce_Classification_2 { get; set; }

        public virtual ICollection<Ecommerce_Classification_3> Ecommerce_Classification_3 { get; set; }

        public virtual ICollection<Ecommerce_Classification_4> Ecommerce_Classification_4 { get; set; }

        public virtual ICollection<Ecommerce_Classification_5> Ecommerce_Classification_5 { get; set; }

        public virtual ICollection<Ecommerce_Classification_6> Ecommerce_Classification_6 { get; set; }

        public virtual ICollection<Ecommerce_Classification_7> Ecommerce_Classification_7 { get; set; }

        public virtual ICollection<Ecommerce_Classification_8> Ecommerce_Classification_8 { get; set; }

        public virtual ICollection<Ecommerce_Classification_9> Ecommerce_Classification_9 { get; set; }

        public virtual ICollection<Ecommerce_Classification_10> Ecommerce_Classification_10 { get; set; }

        public virtual ICollection<Ecommerce_Classification_11> Ecommerce_Classification_11 { get; set; }

        public virtual ICollection<Ecommerce_Classification_12> Ecommerce_Classification_12 { get; set; }

        public virtual ICollection<Ecommerce_Classification_13> Ecommerce_Classification_13 { get; set; }

        public virtual ICollection<Ecommerce_Classification_14> Ecommerce_Classification_14 { get; set; }

        public virtual ICollection<Ecommerce_Classification_15> Ecommerce_Classification_15 { get; set; }

        public virtual ICollection<Ecommerce_Cat_Article> Ecommerce_Cat_Article { get; set; }
        public virtual ICollection<Ecommerce_GroupLog> Ecommerce_GroupLog { get; set; }
        #endregion

        #region Amex
        public virtual ICollection<Trav_TypeExpense> Trav_TypeExpense { get; set; }
        public virtual ICollection<Trav_Card> Trav_Card { get; set; }
        public virtual ICollection<Trav_Invoice> Trav_Invoice { get; set; }

        #endregion
    }
}
