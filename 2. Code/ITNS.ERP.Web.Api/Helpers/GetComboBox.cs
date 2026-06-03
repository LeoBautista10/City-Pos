using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;

using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Api.Helpers
{
    #region Interfaces
    // operations to expose
    public interface IComboBox
    {
        #region Admin
        IEnumerable<SelectListItem> GetCompany(bool? Active);
        IEnumerable<SelectListItem> GetCompanyStructure(int? CompanyId);
        IEnumerable<SelectListItem> GetUserCompany(int UserId);
        IEnumerable<SelectListItem> GetUserByCompany(int companyId);
        IEnumerable<SelectListItem> GetRoles();
        #endregion

        #region Catalog

        IEnumerable<SelectListItem> GetLocation(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetTypeInvoice();
        IEnumerable<SelectListItem> GetLocationForUser(int CompanyId, int UserId, bool? Active);
        IEnumerable<SelectListItem> GetDepartment(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetAssetClassification(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetAssetStatus();
        IEnumerable<SelectListItem> GetAssetStatusService();
        IEnumerable<SelectListItem> GetDepartmentByLocation(int LocationId, bool? Active, int UserId);
        IEnumerable<SelectListItem> GetDepartmentByLocationForUser(int CompanyId, int LocationId, int UserId, bool? Active);
        IEnumerable<SelectListItem> GetGroup(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetUnitOfMeasure(bool? Active);
        IEnumerable<SelectListItem> GetUnitOfMeasureOnlyCode(bool? Active);
        IEnumerable<SelectListItem> GetArticle(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArticleSE(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArticleByTypeProduct(int? CompanyId, IEnumerable<int> TypeProductIds, bool? Active);
        IEnumerable<SelectListItem> GetArticleByGroup(int GroupId, bool? Active);
        IEnumerable<SelectListItem> GetType(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetClass(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetSubGroup(int? GroupId, bool? Active);
        IEnumerable<SelectListItem> GetTypeProduct(bool? Active);
        IEnumerable<SelectListItem> GetTypeWarehouse(bool? Active);
        IEnumerable<SelectListItem> GetCurrency(bool? Active);
        IEnumerable<SelectListItem> GetPaymentTerm(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetPaymentMethod(bool? Active);
        IEnumerable<SelectListItem> GetWayToPay(bool? Active);
        IEnumerable<SelectListItem> GetWayToPayCXC(bool? Active);
        IEnumerable<SelectListItem> GetUsoCFDI(bool? Active);
        IEnumerable<SelectListItem> GetCountry(bool? Active);
        IEnumerable<SelectListItem> GetState(int? CountryId, bool? Active);
        IEnumerable<SelectListItem> GetCity(int? StateId, bool? Active);
        IEnumerable<SelectListItem> GetCustomer(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetSellerByCustomer(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCustomerFac(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetIncoterm(bool? Active );
        IEnumerable<SelectListItem> GetCustomerShipTo(int CustomerId, bool? Active);
        IEnumerable<SelectListItem> GetArticlesForCompanyWarehouse(bool? Active, int TypeProduct, int WarehouseId);
        IEnumerable<SelectListItem> GetConversionsUnitMeasurement(int? Base_UnitOfMeasureId, bool? Active);
        IEnumerable<SelectListItem> GetWarehouse(int? CompanyId, bool? Active, bool? ValidDoingInventory = null);
        IEnumerable<SelectListItem> GetWarehouseItem(int WarehouseId, bool? Active, bool WithExistence);
        IEnumerable<SelectListItem> GetWarehouseByTypeProduct(int? CompanyId, IEnumerable<int> TypeProduct, bool? Active);
        IEnumerable<SelectListItem> GetProvider(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetProviderRet(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetProviderFac(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArticleForCustomer(int CustomerId, int WHS_WarehouseId);
        IEnumerable<SelectListItem> GetProductSpecification(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCustomAgent(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetTypeTransaction(bool? Active);
        IEnumerable<SelectListItem> GetTypeTransaction_Deposit(bool? Active, bool? Deposit);
        IEnumerable<SelectListItem> GetWarehouseByTypeWareHouse(int? CompanyId, int TypeWareHouse, bool? Active, bool ValidDoingInventory = false);
        IEnumerable<SelectListItem> GetBank(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetProcess(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetMachine(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetMachineByProcess(int ProcessId, bool? Active);
        IEnumerable<SelectListItem> GetStatusPPInvoice();
        IEnumerable<SelectListItem> GetConcept(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCreditNoteConcept(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetReason(int? CompanyId, int Group, bool? Active);
        IEnumerable<SelectListItem> GetAccount(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetAccountValueAccount(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetPolicyType(bool? Active);
        IEnumerable<SelectListItem> GetAccountItemType(bool? Active);
        IEnumerable<SelectListItem> GetAccountType(bool? Active);
        IEnumerable<SelectListItem> GetPolicyProcess();
        IEnumerable<SelectListItem> GetAccountingAccounts(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetTypeOperation(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetPolicyTemplate(int CompanyId, bool VisibleForUser = true);
        IEnumerable<SelectListItem> GetTypeMaintenance(bool? Active);
        IEnumerable<SelectListItem> GetObjectMaintenance(bool? Active);
        IEnumerable<SelectListItem> GetLegendForInvoice(bool? Active);
        IEnumerable<SelectListItem> GetValueTaxes(int ClassId, int TaxId, bool? Active);
        IEnumerable<SelectListItem> GetTaxClass(int ClassId, bool? Active);
        IEnumerable<SelectListItem> GetTax(int TaxId, bool? Active);
        IEnumerable<SelectListItem> GetTypeRequest(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCustomerType(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetBrands(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetBuyers(int CompanyId, bool? Active);
        #endregion

        #region Request Quotation Catalogs
        //IEnumerable<SelectListItem> GetRQ_Product(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_Application(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_BusinessType(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_DesignBasis(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_AdhesiveBase(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_AdhesiveType(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_TypeSupport(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_AdhesiveArea(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_Tolerance(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_TypeMarket(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_Presentation(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_Arrangement(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_Packaging(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_PPAP(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_LabelIRGSA(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_TypeFlooring(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRQ_TypeBox(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetDepartamentReturn(int status);

        #endregion

        #region System
        IEnumerable<SelectListItem> GetHistoricalTypeMovement();
        IEnumerable<SelectListItem> GetAreasKPIS();
        IEnumerable<SelectListItem> GetUnitMeasureCustoms(bool Active);
        IEnumerable<SelectListItem> GetSaleStatus(int Group);
        IEnumerable<SelectListItem> GetSatTaxRegime(bool? Active);
        #endregion

        #region PO external
        IEnumerable<SelectListItem> Get_PO_external(int CompanyId, bool? Active, bool? Used, int? months = null);
        #endregion

        #region Asset 
        IEnumerable<SelectListItem> GetDeregister();
        IEnumerable<SelectListItem> GetAsset(int CompanyId);
        #endregion
    }
    #endregion

    #region Services

    public class GetComboBox : IComboBox
    {
        #region Properties
        private readonly IEntityBaseRepository<User> _User;
        private readonly IEntityBaseRepository<Roles> _Roles;
        private readonly IEntityBaseRepository<Company> _Company;
        private readonly IEntityBaseRepository<CompanyStructure> _CompanyStructure;
        private readonly IEntityBaseRepository<UserCompanyStructure> _UserCompanyStructure;
        private readonly IEntityBaseRepository<Location> _Location;
        private readonly IEntityBaseRepository<Department> _Department;
        private readonly IEntityBaseRepository<Group> _Group;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasure;
        private readonly IEntityBaseRepository<Article> _Article;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IEntityBaseRepository<Model.Type> _TypeRepository;
        private readonly IEntityBaseRepository<Class> _ClassRepository;
        private readonly IEntityBaseRepository<Group> _GroupRepository;
        private readonly IEntityBaseRepository<SubGroup> _SubGroupRepository;
        private readonly IEntityBaseRepository<TypeProduct> _TypeProductRepository;
        private readonly IEntityBaseRepository<TypeWarehouse> _TypeWarehouseRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<HistoricalTypeMovement> _HistoricalTypeMovementRepository;
        private readonly IEntityBaseRepository<PaymentTerms> _PaymentTermRepository;
        private readonly IEntityBaseRepository<Country> _CountryRepository;
        private readonly IEntityBaseRepository<State> _StateRepository;
        private readonly IEntityBaseRepository<City> _CityRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CustomerShipTo> _CustomerShipToRepository;
        private readonly IEntityBaseRepository<Incoterm> _IncotermRepository;
        private readonly IEntityBaseRepository<SAT_UseCFDI> _SAT_UseCFDIRepository;
        private readonly IEntityBaseRepository<SAT_WayToPay> _SAT_WayToPayRepository;
        private readonly IEntityBaseRepository<SAT_PaymentMethod> _SAT_PaymentMethodRepository;
        private readonly IEntityBaseRepository<Customer> _Customerepository;
        private readonly IEntityBaseRepository<UnitOfMeasureConversion> _ConversionWeightUnitsRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<ArticleCustomer> _ArticleCustomerRepository;
        private readonly IEntityBaseRepository<ProductSpecification> _ProductSpecificationRepository;
        private readonly IEntityBaseRepository<TypeTransaction> _TypeTransactionRepository;
        private readonly IEntityBaseRepository<Bank> _BankRepository;
        private readonly IEntityBaseRepository<Process> _ProcessRepository;
        private readonly IEntityBaseRepository<Machine> _MachineRepository;
        private readonly IEntityBaseRepository<PPInvoiceStatus> _PPInvoiceStatusRepository;
        private readonly IEntityBaseRepository<Concept> _ConceptRepository;
        private readonly IEntityBaseRepository<CreditNoteConcept> _CreditNoteConceptRepository;
        private readonly IEntityBaseRepository<Reason> _ReasonRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<PolicyType> _PolicyTypeRepository;
        private readonly IEntityBaseRepository<AccountItemType> _AccountItemTypeRepository;
        private readonly IEntityBaseRepository<AccountType> _AccountTypeRepository;
        private readonly IEntityBaseRepository<PolicyProcessType> _PolicyProcessTypeRepository;
        private readonly IEntityBaseRepository<CustomsRegime> _CustomsRegime;
        private readonly IEntityBaseRepository<PolicyTemplate> _PolicyTemplate;
        private readonly IEntityBaseRepository<TypeMaintenance> _TypeMaintenance;
        private readonly IEntityBaseRepository<ObjectMaintenance> _ObjectMaintenance;
        private readonly IEntityBaseRepository<LegendInvoice> _LegendInvoiceRepository;
        private readonly IEntityBaseRepository<TypeInvoice> _TypeInvoiceRepository;
        private readonly IEntityBaseRepository<RQ_Application> _RQ_ApplicationRepository;
        private readonly IEntityBaseRepository<RQ_BusinessType> _RQ_BusinessTypeRepository;
        private readonly IEntityBaseRepository<RQ_DesignBasis> _RQ_DesignBasisRepository;
        private readonly IEntityBaseRepository<RQ_AdhesiveBase> _RQ_AdhesiveBaseRepository;
        private readonly IEntityBaseRepository<RQ_AdhesiveType> _RQ_AdhesiveTypeRepository;
        private readonly IEntityBaseRepository<RQ_TypeSupport> _RQ_TypeSupportRepository;
        private readonly IEntityBaseRepository<RQ_AdhesiveArea> _RQ_AdhesiveAreaRepository;
        private readonly IEntityBaseRepository<RQ_Tolerance> _RQ_ToleranceRepository;
        private readonly IEntityBaseRepository<RQ_TypeMarket> _RQ_TypeMarketRepository;
        private readonly IEntityBaseRepository<RQ_Presentation> _RQ_PresentationRepository;
        private readonly IEntityBaseRepository<RQ_Arrangement> _RQ_ArrangementRepository;
        private readonly IEntityBaseRepository<RQ_Packaging> _RQ_PackagingRepository;
        private readonly IEntityBaseRepository<RQ_PPAP> _RQ_PPAPRepository;
        private readonly IEntityBaseRepository<RQ_LabelIRGSA> _RQ_LabelIRGSARepository;
        private readonly IEntityBaseRepository<RQ_TypeFlooring> _RQ_TypeFlooringRepository;
        private readonly IEntityBaseRepository<RQ_TypeBox> _RQ_TypeBoxRepository;
        private readonly IEntityBaseRepository<ValueTaxes> _ValuesTaxesRepository;
        private readonly IEntityBaseRepository<TaxClass> _TaxClassRepository;
        private readonly IEntityBaseRepository<Taxes> _TaxesResporitory;
        private readonly IEntityBaseRepository<TypeRequest> _TypeRequestRepository;
        private readonly IEntityBaseRepository<KPIS_Areas> _KPIS_AreasRepository;
        private readonly IEntityBaseRepository<PurchaseOrderExternal> _PurchaseOrderExternalRepository;
        private readonly IEntityBaseRepository<SAT_CustomsUnitMeasurement> _SAT_CustomsUnitMeasurement;
        private readonly IEntityBaseRepository<CustomerType> _CustomerTypeRepository;
        private readonly IEntityBaseRepository<Sale_Status> _SaleStatusRepo;
        private readonly IEntityBaseRepository<AssetClassification> _AssetClassification;
        private readonly IEntityBaseRepository<AssetsStatus> _AssetsStatus;
        private readonly IEntityBaseRepository<Brand> _BrandRepository;
        private readonly IEntityBaseRepository<Buyers> _BuyerRepository;
        private readonly IEntityBaseRepository<Assets> _AssetsRepository;
        private readonly IEntityBaseRepository<SAT_TaxRegime> _SAT_TaxRegimeRepository;
        #endregion

        #region Constructor

        public GetComboBox(
            IEntityBaseRepository<User> User
            , IEntityBaseRepository<Roles> Roles
            , IEntityBaseRepository<Company> Company
            , IEntityBaseRepository<CompanyStructure> CompanyStructure
            , IEntityBaseRepository<UserCompanyStructure> UserCompanyStructure
            , IEntityBaseRepository<Location> Location
            , IEntityBaseRepository<Department> Department
            , IEntityBaseRepository<Group> Group
            , IEntityBaseRepository<UnitOfMeasure> UnitOfMeasure
            , IEntityBaseRepository<Article> Article
            , IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository
            , IEntityBaseRepository<Model.Type> TypeRepository
            , IEntityBaseRepository<Class> ClassRepository
            , IEntityBaseRepository<Group> GroupRepository
            , IEntityBaseRepository<SubGroup> SubGroupRepository
            , IEntityBaseRepository<TypeProduct> TypeProductRepository
            , IEntityBaseRepository<TypeWarehouse> TypeWarehouseRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<HistoricalTypeMovement> HistoricalTypeMovementRepository
            , IEntityBaseRepository<Country> CountryRepository
            , IEntityBaseRepository<State> StateRepository
            , IEntityBaseRepository<City> CityRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<CustomerShipTo> CustomerShipToRepository
            , IEntityBaseRepository<Incoterm> IncotermRepository
            , IEntityBaseRepository<SAT_UseCFDI> SAT_UseCFDIRepository
            , IEntityBaseRepository<SAT_WayToPay> SAT_WayToPayRepository
            , IEntityBaseRepository<SAT_PaymentMethod> SAT_PaymentMethodRepository
            , IEntityBaseRepository<Customer> Customerepository
            , IEntityBaseRepository<PaymentTerms> PaymentTermRepository
            , IEntityBaseRepository<UnitOfMeasureConversion> ConversionWeightUnits
            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<ArticleCustomer> ArticleCustomerRepository
            , IEntityBaseRepository<ProductSpecification> ProductSpecificationRepository
            , IEntityBaseRepository<TypeTransaction> TypeTransactionRepository
            , IEntityBaseRepository<Bank> BankRepository
            , IEntityBaseRepository<Process> ProcessRepository
            , IEntityBaseRepository<Machine> MachineRepository
            , IEntityBaseRepository<PPInvoiceStatus> PPInvoiceStatusRepository
            , IEntityBaseRepository<Concept> ConceptRepository
            , IEntityBaseRepository<CreditNoteConcept> CreditNoteConceptRepository
            , IEntityBaseRepository<Reason> ReasonRepository
            , IEntityBaseRepository<Account> AccountRepository
            , IEntityBaseRepository<PolicyType> PolicyTypeRepository
            , IEntityBaseRepository<AccountItemType> AccountItemTypeRepository
            , IEntityBaseRepository<AccountType> AccountTypeRepository
            , IEntityBaseRepository<PolicyProcessType> PolicyProcessTypeRepository
            , IEntityBaseRepository<CustomsRegime> CustomsRegime
            , IEntityBaseRepository<PolicyTemplate> PolicyTemplate
            , IEntityBaseRepository<TypeMaintenance> TypeMaintenance
            , IEntityBaseRepository<ObjectMaintenance> ObjectMaintenance
            , IEntityBaseRepository<LegendInvoice> LegendInvoiceRepository
            , IEntityBaseRepository<TypeInvoice> TypeInvoiceRepository
            //,IEntityBaseRepository<RQ_Product> RQ_ProductRepository
            , IEntityBaseRepository<RQ_Application> RQ_ApplicationRepository
            , IEntityBaseRepository<RQ_BusinessType> RQ_BusinessTypeRepository
            , IEntityBaseRepository<RQ_DesignBasis> RQ_DesignBasisRepository
            , IEntityBaseRepository<RQ_AdhesiveBase> RQ_AdhesiveBaseRepository
            , IEntityBaseRepository<RQ_AdhesiveType> RQ_AdhesiveTypeRepository
            , IEntityBaseRepository<RQ_TypeSupport> RQ_TypeSupportRepository
            , IEntityBaseRepository<RQ_AdhesiveArea> RQ_AdhesiveAreaRepository
            , IEntityBaseRepository<RQ_Tolerance> RQ_ToleranceRepository
            , IEntityBaseRepository<RQ_TypeMarket> RQ_TypeMarketRepository
            , IEntityBaseRepository<RQ_Presentation> RQ_PresentationRepository
            , IEntityBaseRepository<RQ_Arrangement> RQ_ArrangementRepository
            , IEntityBaseRepository<RQ_Packaging> RQ_PackagingRepository
            , IEntityBaseRepository<RQ_PPAP> RQ_PPAPRepository
            , IEntityBaseRepository<RQ_LabelIRGSA> RQ_LabelIRGSARepository
            , IEntityBaseRepository<RQ_TypeFlooring> RQ_TypeFlooringRepository
            , IEntityBaseRepository<RQ_TypeBox> RQ_TypeBoxRepository
            , IEntityBaseRepository<ValueTaxes> ValuesTaxesRepository
            , IEntityBaseRepository<TaxClass> TaxClassRepository
            , IEntityBaseRepository<Taxes> TaxesResporitory
            , IEntityBaseRepository<TypeRequest> TypeRequestRepository
            , IEntityBaseRepository<KPIS_Areas> KPIS_AreasRepository
            , IEntityBaseRepository<PurchaseOrderExternal> PurchaseOrderExternalRepository
            , IEntityBaseRepository<SAT_CustomsUnitMeasurement> SAT_CustomsUnitMeasurement
            , IEntityBaseRepository<CustomerType> CustomerTypeRepository
            , IEntityBaseRepository<Sale_Status> SaleStatusRepo
            , IEntityBaseRepository<AssetClassification> AssetClassification
            , IEntityBaseRepository<AssetsStatus> AssetsStatus
            , IEntityBaseRepository<Brand> BrandRepository
            , IEntityBaseRepository<Assets> AssetsRepository
            , IEntityBaseRepository<Buyers> BuyerRepository
            , IEntityBaseRepository<SAT_TaxRegime> SAT_TaxRegimeRepository
            )
        {
            _User = User;
            _Roles = Roles;
            _Company = Company;
            _CompanyStructure = CompanyStructure;
            _UserCompanyStructure = UserCompanyStructure;
            _Location = Location;
            _Department = Department;
            _Group = Group;
            _UnitOfMeasure = UnitOfMeasure;
            _Article = Article;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _TypeRepository = TypeRepository;
            _ClassRepository = ClassRepository;
            _GroupRepository = GroupRepository;
            _SubGroupRepository = SubGroupRepository;
            _TypeProductRepository = TypeProductRepository;
            _TypeWarehouseRepository = TypeWarehouseRepository;
            _CurrencyRepository = CurrencyRepository;
            _HistoricalTypeMovementRepository = HistoricalTypeMovementRepository;
            _CountryRepository = CountryRepository;
            _StateRepository = StateRepository;
            _CityRepository = CityRepository;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _CustomerRepository = CustomerRepository;
            _CustomerShipToRepository = CustomerShipToRepository;
            _IncotermRepository = IncotermRepository;
            _SAT_UseCFDIRepository = SAT_UseCFDIRepository;
            _SAT_WayToPayRepository = SAT_WayToPayRepository;
            _SAT_PaymentMethodRepository = SAT_PaymentMethodRepository;
            _Customerepository = Customerepository;
            _PaymentTermRepository = PaymentTermRepository;
            _ConversionWeightUnitsRepository = ConversionWeightUnits;
            _ProviderRepository = ProviderRepository;
            _ArticleCustomerRepository = ArticleCustomerRepository;
            _ProductSpecificationRepository = ProductSpecificationRepository;
            _TypeTransactionRepository = TypeTransactionRepository;
            _BankRepository = BankRepository;
            _ProcessRepository = ProcessRepository;
            _MachineRepository = MachineRepository;
            _PPInvoiceStatusRepository = PPInvoiceStatusRepository;
            _ConceptRepository = ConceptRepository;
            _CreditNoteConceptRepository = CreditNoteConceptRepository;
            _ReasonRepository = ReasonRepository;
            _AccountRepository = AccountRepository;
            _PolicyTypeRepository = PolicyTypeRepository;
            _AccountItemTypeRepository = AccountItemTypeRepository;
            _AccountTypeRepository = AccountTypeRepository;
            _PolicyProcessTypeRepository = PolicyProcessTypeRepository;
            _CustomsRegime = CustomsRegime;
            _PolicyTemplate = PolicyTemplate;
            _TypeMaintenance = TypeMaintenance;
            _ObjectMaintenance = ObjectMaintenance;
            _LegendInvoiceRepository = LegendInvoiceRepository;
            _TypeInvoiceRepository = TypeInvoiceRepository;
            //_RQ_ProductRepository = RQ_ProductRepository;
            _RQ_ApplicationRepository = RQ_ApplicationRepository;
            _RQ_BusinessTypeRepository = RQ_BusinessTypeRepository;
            _RQ_DesignBasisRepository = RQ_DesignBasisRepository;
            _RQ_AdhesiveBaseRepository = RQ_AdhesiveBaseRepository;
            _RQ_AdhesiveTypeRepository = RQ_AdhesiveTypeRepository;
            _RQ_TypeSupportRepository = RQ_TypeSupportRepository;
            _RQ_AdhesiveAreaRepository = RQ_AdhesiveAreaRepository;
            _RQ_ToleranceRepository = RQ_ToleranceRepository;
            _RQ_TypeMarketRepository = RQ_TypeMarketRepository;
            _RQ_PresentationRepository = RQ_PresentationRepository;
            _RQ_ArrangementRepository = RQ_ArrangementRepository;
            _RQ_PackagingRepository = RQ_PackagingRepository;
            _RQ_PPAPRepository = RQ_PPAPRepository;
            _RQ_LabelIRGSARepository = RQ_LabelIRGSARepository;
            _RQ_TypeFlooringRepository = RQ_TypeFlooringRepository;
            _RQ_TypeBoxRepository = RQ_TypeBoxRepository;
            _ValuesTaxesRepository = ValuesTaxesRepository;
            _TaxClassRepository = TaxClassRepository;
            _TaxesResporitory = TaxesResporitory;
            _TypeRequestRepository = TypeRequestRepository;
            _KPIS_AreasRepository = KPIS_AreasRepository;
            _PurchaseOrderExternalRepository = PurchaseOrderExternalRepository;
            _SAT_CustomsUnitMeasurement = SAT_CustomsUnitMeasurement;
            _CustomerTypeRepository = CustomerTypeRepository;
            _SaleStatusRepo = SaleStatusRepo;
            _AssetClassification = AssetClassification;
            _AssetsStatus = AssetsStatus;
            _BrandRepository = BrandRepository;
            _AssetsRepository = AssetsRepository;
            _BuyerRepository = BuyerRepository;
            _SAT_TaxRegimeRepository = SAT_TaxRegimeRepository;
        }

        #endregion

        #region Admin

        public IEnumerable<SelectListItem> GetCompany(bool? Active)
        {
            foreach (var item in _Company.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCompanyStructure(int? CompanyId)
        {
            var CompanyStructure = _CompanyStructure
                .FindBy(a => (CompanyId == null || a.Cat_CompanyId_FK == CompanyId))
                .OrderBy(a => a.Cat_CompanyId_FK)
                .ThenBy(a => a.Location.Name)
                .ThenBy(a => a.Department.Name);


            foreach (var item in CompanyStructure)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.Company.Name, item.Location.Name, item.Department.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetUserCompany(int UserId)
        {
            var UserCompanies = _UserCompanyStructure
                .FindBy(a => a.Admin_UserId_FK == UserId)
                .GroupBy(a => a.CompanyStructure.Cat_CompanyId_FK)
                .Select(a => a.Key);

            foreach (var item in _Company.FindBy(a => UserCompanies.Contains(a.Id) && a.Active))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetUserByCompany(int companyId)
        {
            var UserIds = _UserCompanyStructure.FindBy(a => a.CompanyStructure.Cat_CompanyId_FK == companyId).GroupBy(a => a.Admin_UserId_FK).Select(a => a.Key).ToList();

            foreach (var item in _User.FindBy(a => UserIds.Contains(a.Id)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.FullName)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRoles()
        {
            foreach (var item in _Roles.GetAll().OrderBy(a => a.Name))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        #endregion

        #region Catalog

        public IEnumerable<SelectListItem> GetPolicyProcess()
        {
            foreach (var item in _PolicyProcessTypeRepository.GetAll())
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeInvoice()
        {
            foreach (var item in _TypeInvoiceRepository.GetAll())
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetAccountType(bool? Active)
        {
            var Items = _AccountTypeRepository.FindBy(a =>
                (Active == null || a.Active == Active)
            );

            foreach (var item in Items)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetAccountItemType(bool? Active)
        {
            var Items = _AccountItemTypeRepository.FindBy(a =>
                (Active == null || a.Active == Active)
            );

            foreach (var item in Items)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }



        public IEnumerable<SelectListItem> GetPolicyType(bool? Active)
        {
            var Items = _PolicyTypeRepository.FindBy(a =>
                (Active == null || a.Active == Active)
            );

            foreach (var item in Items)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetLocation(int? CompanyId, bool? Active)
        {
            var Locations = _Location.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Locations)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetLocationForUser(int CompanyId, int UserId, bool? Active)
        {
            var LocationsIds = _UserCompanyStructure
                .FindBy(a => a.Admin_UserId_FK == UserId)
                .GroupBy(a => a.CompanyStructure.Cat_LocationId_FK)
                .Select(a => a.Key);

            var Locations = _Location.FindBy(a =>
                a.Cat_CompanyId_FK == CompanyId
                && LocationsIds.Contains(a.Id)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Locations)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetDepartment(int? CompanyId, bool? Active)
        {
            var Department = _Department.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Department)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetAssetClassification(int? CompanyId, bool? Active)
        {
            var AssetClassification = _AssetClassification.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in AssetClassification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetDepartmentByLocation(int LocationId, bool? Active, int UserId)
        {
            var dataUser = _User.GetSingle(a => a.Id == UserId).UserCompanyStructure.Select(a => a.Cat_CompanyStructureId_FK).FirstOrDefault();

            var Department = _CompanyStructure.FindBy(a =>
                a.Cat_LocationId_FK == LocationId
                && (Active == null || a.Active == Active)
            );

            bool firtsSelect = true, select = true;
            foreach (var item in Department)
            {
                if (firtsSelect)
                {
                    select = item.Cat_DepartmentId_FK == dataUser ? true : false;
                    if (select)
                        firtsSelect = false;
                }
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Department.Code, item.Department.Name)
                    ,
                    Value = item.Cat_DepartmentId_FK.ToString()
                    ,
                    Selected = select
                };
                select = false;
            }
        }

        public IEnumerable<SelectListItem> GetDepartmentByLocationForUser(int CompanyId, int LocationId, int UserId, bool? Active)
        {


            var DepartmentIds = _UserCompanyStructure
                .FindBy(a => a.Admin_UserId_FK == UserId && a.CompanyStructure.Cat_CompanyId_FK == CompanyId)
                .GroupBy(a => a.CompanyStructure.Cat_DepartmentId_FK)
                .Select(a => a.Key);

            var Department = _CompanyStructure.FindBy(a =>
                a.Cat_LocationId_FK == LocationId
                && a.Cat_CompanyId_FK == CompanyId
                && DepartmentIds.Contains(a.Cat_DepartmentId_FK)
                && (Active == null || a.Active == Active)
            );

            bool firtsSelect = true, select = true;

            foreach (var item in Department)
            {
                if (firtsSelect)
                {
                    select = item.Cat_DepartmentId_FK == DepartmentIds.First() ? true : false;
                    if (select)
                        firtsSelect = false;
                }

                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Department.Code, item.Department.Name)
                    ,
                    Value = item.Cat_DepartmentId_FK.ToString()
                    ,
                    Selected = select
                };
                select = false;
            }
        }

        public IEnumerable<SelectListItem> GetGroup(int? CompanyId, bool? Active)
        {
            var Group = _Group.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Group)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetUnitOfMeasure(bool? Active)
        {
            var UnitOfMeasure = _UnitOfMeasure.FindBy(a => (Active == null || a.Active == Active));

            foreach (var item in UnitOfMeasure)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetUnitOfMeasureOnlyCode(bool? Active)
        {
            var UnitOfMeasure = _UnitOfMeasure.FindBy(a => (Active == null || a.Active == Active));

            foreach (var item in UnitOfMeasure)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }


        public IEnumerable<SelectListItem> GetArticle(int? CompanyId, bool? Active)
        {
            var Article = _Article
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                );

            foreach (var item in Article)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArticleSE(int? CompanyId, bool? Active)
        {
            var Article = _Article
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && a.ArticleTypeProduct.Any(s => s.Sys_TypeProductId_FK == 4)
                    && a.ArticleTypeProduct.Count == 1
                    && (Active == null || a.Active == Active)
                );

            foreach (var item in Article)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArticleByTypeProduct(int? CompanyId, IEnumerable<int> TypeProductIds, bool? Active)
        {
            var Article = _Article
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && a.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK))
                );

            foreach (var item in Article)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArticleByGroup(int GroupId, bool? Active)
        {
            var Article = _Article
                .FindBy(a =>
                    a.SubGroup.Cat_GroupId_FK == GroupId
                    && (Active == null || a.Active == Active)
                );

            foreach (var item in Article)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArticlesForCompanyWarehouse(bool? Active, int TypeProduct, int WarehouseId)
        {
            var data = _WarehouseItemRepository.FindBy(
                a => a.WHS_WarehouseId_FK == WarehouseId &&
                a.Warehouse.Sys_TypeWarehouseId_FK == 1 &&
                a.Article.Active && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProduct) &&
                (Active == null || a.Article.Active == Active)
                );

            //foreach (var item in _Article
            //   .FindBy(a => 
            //   (Active==null || a.Active == Active) 
            //   && a.Article_TypeProduct.Any(b=>b.Cat_TypeProductId_FK== TypeProduct) && a.Cat_CompanyId_FK==CompanyId))

            foreach (var item in data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Article.Code, item.Article.Name)
                    ,
                    Value = item.Cat_ArticleId_FK.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetType(int CompanyId, bool? Active)
        {
            foreach (var item in _TypeRepository.FindBy(a => (Active == null || a.Active == Active) && a.Cat_CompanyId_FK == CompanyId))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetClass(int CompanyId, bool? Active)
        {
            foreach (var item in _ClassRepository.FindBy(a => (Active == null || a.Active == Active) && a.Cat_CompanyId_FK == CompanyId))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetSubGroup(int? GroupId, bool? Active)
        {
            foreach (var item in _SubGroupRepository
                .FindBy(a =>
                    (Active == null || a.Active == Active)
                    && (GroupId == null || a.Cat_GroupId_FK == GroupId)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeProduct(bool? Active)
        {
            yield return new SelectListItem { Text = Resource.RawMaterial, Value = "1" };
            yield return new SelectListItem { Text = Resource.FinishedProduct, Value = "2" };
            yield return new SelectListItem { Text = Resource.Miscellaneous, Value = "3" };
            yield return new SelectListItem { Text = Resource.Service, Value = "4" };
            yield return new SelectListItem { Text = Resource.Indirect, Value = "5" };

            //foreach (var item in _TypeProductRepository.FindBy(a => (Active == null || a.Active == Active)))
            //{
            //    yield return new SelectListItem
            //    {
            //        Text = string.Format("{0}", item.Name)
            //        ,
            //        Value = item.Id.ToString()
            //    };
            //}
        }

        public IEnumerable<SelectListItem> GetTypeWarehouse(bool? Active)
        {
            foreach (var item in _TypeWarehouseRepository.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCurrency(bool? Active)
        {
            foreach (var item in _CurrencyRepository.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCountry(bool? Active)
        {
            foreach (var item in _CountryRepository.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetState(int? CountryId, bool? Active)
        {
            foreach (var item in _StateRepository.FindBy(a => (Active == null || a.Active == Active)
                                                              && (CountryId == null || a.Cat_CountryId_FK == CountryId)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCity(int? StateId, bool? Active)
        {
            foreach (var item in _CityRepository.FindBy(a => (Active == null || a.Active == Active)
                                                             && (StateId == null || a.Cat_StateId_FK == StateId)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCustomerShipTo(int CustomerId, bool? Active)
        {
            foreach (var item in _CustomerShipToRepository.FindBy(a => (Active == null || a.Active == Active) && a.Cat_CustomerId_FK == CustomerId))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetIncoterm(bool? Active)
        {
            foreach (var item in _IncotermRepository.FindBy(a => (Active == null || a.Active == Active) ))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} - {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetPaymentMethod(bool? Active)
        {
            foreach (var item in _SAT_PaymentMethodRepository.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetWayToPay(bool? Active)
        {
            foreach (var item in _SAT_WayToPayRepository.FindBy(a => (Active == null || a.Active == Active)).OrderBy(a => a.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetWayToPayCXC(bool? Active)
        {
            foreach (var item in _SAT_WayToPayRepository.FindBy(a => (Active == null || a.Active == Active) && (a.Code == "01" || a.Code == "02" || a.Code == "03")).OrderBy(a => a.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetUsoCFDI(bool? Active)
        {

            foreach (var item in _SAT_UseCFDIRepository.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetPaymentTerm(int CompanyId, bool? Active)
        {
            var PaymentTerms = _PaymentTermRepository
                .FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                    && (Active == null || a.Active == Active)
                )
                .OrderBy(a => a.Days);

            foreach (var item in PaymentTerms)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCustomer(int? CompanyId, bool? Active)
        {
            var Customer = _Customerepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && a.InternalCustomerCompany == null
                );

            foreach (var item in Customer)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetSellerByCustomer(int? CompanyId, bool? Active)
        {

            var Customer = _Customerepository
              .FindBy(a =>
                  (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                  && (Active == null || a.Active == Active)
                  && a.InternalCustomerCompany == null
              );

            foreach (var item in Customer.GroupBy(a => new { a.Admin_UserManagerId_FK, a.User.Name, a.User.LastName }))
            {
                yield return new SelectListItem { Text = string.Format("{0} {1}", item.Key.Name, item.Key.LastName), Value = item.Key.Admin_UserManagerId_FK.ToString() };
            }

        }
        public IEnumerable<SelectListItem> GetCustomerFac(int? CompanyId, bool? Active)
        {
            var Customer = _Customerepository
                .FindBy(a =>
                    a.Factoring == true
                    && (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && a.InternalCustomerCompany == null
                );

            foreach (var item in Customer)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetConversionsUnitMeasurement(int? Base_UnitOfMeasureId, bool? Active)
        {
            var DataConversionUM = _ConversionWeightUnitsRepository.FindBy(a => (Active == null || a.Active == Active) && (Base_UnitOfMeasureId == null || a.UM_Base_UnitOfMeasureId_FK == Base_UnitOfMeasureId));
            foreach (var item in DataConversionUM)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.UM_Convert_UnitOfMeasure.Name, item.UM_Convert_UnitOfMeasure.Name)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.UM_Base_UnitOfMeasureId_FK == Base_UnitOfMeasureId && item.UM_Convert_UnitOfMeasureId_FK == Base_UnitOfMeasureId ? true : false
                };
            }
        }

        public IEnumerable<SelectListItem> GetWarehouse(int? CompanyId, bool? Active, bool? ValidDoingInventory)
        {
            ValidDoingInventory = ValidDoingInventory == false ? null : ValidDoingInventory;




            var Warehouse = _WarehouseRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && (ValidDoingInventory == null || a.DoingInventory != ValidDoingInventory)
                );

            foreach (var item in Warehouse)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetWarehouseItem(int WarehouseId, bool? Active, bool WithExistence)
        {
            var WarehouseItem = _WarehouseItemRepository
                .FindBy(a =>
                    a.WHS_WarehouseId_FK == WarehouseId
                    && (Active == null || a.Active == Active)
                    && (WithExistence == false || a.Quantity > 0)
                );

            foreach (var item in WarehouseItem)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2} --- {3}", item.Article.Code, item.Article.Name, item.Article.UnitOfMeasure.Code, item.Quantity)
                    ,
                    Value = item.Cat_ArticleId_FK.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetWarehouseByTypeWareHouse(int? CompanyId, int TypeWarehouse, bool? Active, bool ValidDoingInventory = false)
        {
            var Warehouse = _WarehouseRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && a.Sys_TypeWarehouseId_FK == TypeWarehouse
                    && (Active == null || a.Active == Active)
                    && a.DoingInventory == ValidDoingInventory
                );

            foreach (var item in Warehouse)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetWarehouseByTypeProduct(int? CompanyId, IEnumerable<int> TypeProduct, bool? Active)
        {
            var Warehouse = _WarehouseRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && a.WarehouseTypeProduct.Any(b => TypeProduct.Contains(b.Sys_TypeProductId_FK))
                    && (Active == null || a.Active == Active)
                );

            foreach (var item in Warehouse)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetProvider(int? CompanyId, bool? Active)
        {
            var Provider = _ProviderRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Provider)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetProviderRet(int? CompanyId, bool? Active)
        {
            var Provider = _ProviderRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && a.Retention == true
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Provider)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetProviderFac(int? CompanyId, bool? Active)
        {
            var Provider = _ProviderRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && a.Factoring == true
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Provider)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArticleForCustomer(int CustomerId, int WHS_WarehouseId)
        {

            var CustomerArticleIds = _ArticleCustomerRepository
                .FindBy(a => a.Cat_CustomerId_FK == CustomerId)
                .GroupBy(a => a.ArticlePrice.Cat_ArticleId_FK)
                .Select(a => a.Key);

            var Articles = _WarehouseItemRepository
                .FindBy(a => CustomerArticleIds.Contains(
                        a.Cat_ArticleId_FK) &&
                        a.WHS_WarehouseId_FK == WHS_WarehouseId &&
                        a.Article.Active &&
                        a.Article.ArticleTypeProduct
                        .Any(
                                b => b.Sys_TypeProductId_FK == 2 ||
                                b.Sys_TypeProductId_FK == 3));



            foreach (var item in Articles)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Article.Code, item.Article.Name)
                    ,
                    Value = item.Cat_ArticleId_FK.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetProductSpecification(int? CompanyId, bool? Active)
        {
            var ProductSpecification = _ProductSpecificationRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in ProductSpecification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCustomAgent(int? CompanyId, bool? Active)
        {
            //_CustomAgentRepository.FindBy(a =>
            var CustomAgent = _ProviderRepository.FindBy(a =>
                 (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                 && (Active == null || a.Active == Active)
                 && a.CustomsBroker
            //&& a.RFC!= "MTS190729KT7"
            );

            foreach (var item in CustomAgent)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeTransaction(bool? Active)
        {
            foreach (var item in _TypeTransactionRepository.FindBy(a => (Active == null || a.Active == Active)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeTransaction_Deposit(bool? Active, bool? Deposit)
        {
            foreach (var item in _TypeTransactionRepository.FindBy(a => (Active == null || a.Active == Active) && a.Deposit == Deposit))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetBank(int? CompanyId, bool? Active)
        {
            var CustomAgent = _BankRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in CustomAgent)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Name, item.Currency.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetProcess(int? CompanyId, bool? Active)
        {
            var Process = _ProcessRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Process)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetMachine(int? CompanyId, bool? Active)
        {
            var Machine = _MachineRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Machine)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetMachineByProcess(int ProcessId, bool? Active)
        {
            var Machine = _MachineRepository.FindBy(a =>
                a.Cat_ProcessId_FK == ProcessId
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Machine)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetConcept(int? CompanyId, bool? Active)
        {
            var Concept = _ConceptRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                );

            foreach (var item in Concept)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCreditNoteConcept(int? CompanyId, bool? Active)
        {
            var Concept = _CreditNoteConceptRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                );

            foreach (var item in Concept)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetReason(int? CompanyId, int Group, bool? Active)
        {
            var Reason = _ReasonRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && a.Group == Group
                );

            foreach (var item in Reason)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetAccount(int? CompanyId, bool? Active)
        {
            var Account = _AccountRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && a.Cat_Account_ParentId_FK != null
                    && a.CtaMayor > 0
                );

            foreach (var item in Account)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}-{2}-{3} | {4}", item.Position1, item.Position2, item.Position3, item.Position4, item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetAccountValueAccount(int? CompanyId, bool? Active)
        {
            var Account = _AccountRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && a.Cat_Account_ParentId_FK != null
                    && a.CtaMayor > 0
                );

            foreach (var item in Account)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}-{2}-{3} | {4}", item.Position1, item.Position2, item.Position3, item.Position4, item.Description)
                    ,
                    Value = string.Format("{0}{1}{2}{3}", item.Position1, item.Position2, item.Position3, item.Position4)
                };
            }
        }

        public IEnumerable<SelectListItem> GetAccountingAccounts(int? CompanyId, bool? Active)
        {
            var Account = _AccountRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && a.CtaMayor > 0
                );

            foreach (var item in Account)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}-{2}-{3} | {4}", item.Position1, item.Position2, item.Position3, item.Position4, item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeOperation(int CompanyId, bool? Active)
        {
            var TypeOperation = _CustomsRegime.FindBy(a =>
                a.Cat_CompanyId_FK == CompanyId
                && (Active == null || a.Active == Active)
            );

            foreach (var item in TypeOperation)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetPolicyTemplate(int CompanyId, bool VisibleForUser = true)
        {
            var TypeOperation = _PolicyTemplate.FindBy(a =>
                a.Cat_CompanyId_FK == CompanyId && a.IsRecurrent == VisibleForUser);

            foreach (var item in TypeOperation)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeMaintenance(bool? Active)
        {
            var TypeMaintenance = _TypeMaintenance.FindBy(a =>
                (Active == null || a.Active == Active)
            );

            foreach (var item in TypeMaintenance)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetObjectMaintenance(bool? Active)
        {
            var ObjectMaintenance = _ObjectMaintenance.FindBy(a =>
                (Active == null || a.Active == Active)
            );

            foreach (var item in ObjectMaintenance)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetLegendForInvoice(bool? Active)
        {
            var ObjectMaintenance = _LegendInvoiceRepository.FindBy(a =>
                (Active == null || a.Active == Active)
            );

            foreach (var item in ObjectMaintenance)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetValueTaxes(int ClassId, int TaxId, bool? Active)
        {
            var ObjectMaintenance = _ValuesTaxesRepository.FindBy(a =>
                (Active == null || a.Active == Active) && a.TaxClassId_FK == ClassId && a.TaxesId_FK == TaxId
            );

            foreach (var item in ObjectMaintenance)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}%", item.TaxClass.Name, item.Taxes.Name, item.Value)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTaxClass(int ClassId, bool? Active)
        {
            var Data = _TaxClassRepository.GetAll().OrderBy(a => a.Created_User);

            foreach (var item in Data.GroupBy(a => new { a.Id, a.Name }))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Key.Name),
                    Value = item.Key.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTax(int TaxId, bool? Active)
        {
            var Data = _TaxesResporitory.GetAll().OrderBy(a => a.Created_User);

            foreach (var item in Data.GroupBy(a => new { a.Id, a.Name }))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Key.Name),
                    Value = item.Key.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeRequest(int CompanyId, bool? Active)
        {
            var Data = _TypeRequestRepository.GetAll().OrderBy(a => a.Created_User);

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCustomerType(int CompanyId, bool? Active)
        {
            var Data = _CustomerTypeRepository.GetAll().OrderBy(a => a.Created_User);

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetBrands(int CompanyId, bool? Active)
        {
            var Brands = _BrandRepository.FindBy(a =>
                                               a.Cat_CompanyId_FK == CompanyId
                                               && (Active == null || a.Active == Active)
                                              );

            foreach (var item in Brands)
            {
                yield return new SelectListItem
                {
                    Text = item.Name
                    ,
                    Value = item.Id.ToString()
                };
            }


        }

        public IEnumerable<SelectListItem> GetBuyers(int CompanyId, bool? Active)
        {
            var Brands = _BuyerRepository.FindBy(a =>
                                               a.Cat_CompanyId_FK == CompanyId
                                               && (Active == null || a.Active == Active)
                                              );

            foreach (var item in Brands)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        #endregion

        #region Request Quotation Catalogs

        //public IEnumerable<SelectListItem> GetRQ_Product(int? CompanyId, bool? Active)
        //{
        //    var RQ_Product = _RQ_ProductRepository.FindBy(a =>
        //        (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
        //        && (Active == null || a.Active == Active)
        //    );

        //    foreach (var item in RQ_Product)
        //    {
        //        yield return new SelectListItem
        //        {
        //            Text = string.Format("{0} | {1}", item.Code, item.Name)
        //            ,Value = item.Id.ToString()
        //        };
        //    }
        //}

        public IEnumerable<SelectListItem> GetRQ_Application(int? CompanyId, bool? Active)
        {
            var RQ_Application = _RQ_ApplicationRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_Application)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_BusinessType(int? CompanyId, bool? Active)
        {
            var RQ_BusinessType = _RQ_BusinessTypeRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_BusinessType)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_DesignBasis(int? CompanyId, bool? Active)
        {
            var RQ_DesignBasis = _RQ_DesignBasisRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_DesignBasis)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_AdhesiveBase(int? CompanyId, bool? Active)
        {
            var RQ_AdhesiveBase = _RQ_AdhesiveBaseRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_AdhesiveBase)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_AdhesiveType(int? CompanyId, bool? Active)
        {
            var RQ_AdhesiveType = _RQ_AdhesiveTypeRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_AdhesiveType)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_TypeSupport(int? CompanyId, bool? Active)
        {
            var RQ_TypeSupport = _RQ_TypeSupportRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_TypeSupport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_AdhesiveArea(int? CompanyId, bool? Active)
        {
            var RQ_AdhesiveArea = _RQ_AdhesiveAreaRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_AdhesiveArea)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_Tolerance(int? CompanyId, bool? Active)
        {
            var RQ_Tolerance = _RQ_ToleranceRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_Tolerance)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_TypeMarket(int? CompanyId, bool? Active)
        {
            var RQ_TypeMarket = _RQ_TypeMarketRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_TypeMarket)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_Presentation(int? CompanyId, bool? Active)
        {
            var RQ_Presentation = _RQ_PresentationRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_Presentation)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_Arrangement(int? CompanyId, bool? Active)
        {
            var RQ_Arrangement = _RQ_ArrangementRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_Arrangement)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_Packaging(int? CompanyId, bool? Active)
        {
            var RQ_Packaging = _RQ_PackagingRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_Packaging)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_PPAP(int? CompanyId, bool? Active)
        {
            var RQ_PPAP = _RQ_PPAPRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_PPAP)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_LabelIRGSA(int? CompanyId, bool? Active)
        {
            var RQ_LabelIRGSA = _RQ_LabelIRGSARepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_LabelIRGSA)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_TypeFlooring(int? CompanyId, bool? Active)
        {
            var RQ_TypeFlooring = _RQ_TypeFlooringRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_TypeFlooring)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRQ_TypeBox(int? CompanyId, bool? Active)
        {
            var RQ_TypeBox = _RQ_TypeBoxRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in RQ_TypeBox)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetDepartamentReturn(int Status)
        {
            //1=Material, 2=Purchases, 3=Engineer, 4=Process 5=Production, 6=Planning 7=Qouter
            switch (Status)
            {
                case 2:
                    yield return new SelectListItem { Text = Resource.Sales, Value = "1" };
                    break;
                case 3:
                    yield return new SelectListItem { Text = Resource.Sales, Value = "1" };
                    yield return new SelectListItem { Text = Resource.Purchases, Value = "2" };
                    break;
                case 4:
                    yield return new SelectListItem { Text = Resource.Sales, Value = "1" };
                    yield return new SelectListItem { Text = Resource.Purchases, Value = "2" };
                    yield return new SelectListItem { Text = Resource.Engineer, Value = "3" };
                    break;
                case 5:
                    yield return new SelectListItem { Text = Resource.Sales, Value = "1" };
                    yield return new SelectListItem { Text = Resource.Purchases, Value = "2" };
                    yield return new SelectListItem { Text = Resource.Engineer, Value = "3" };
                    yield return new SelectListItem { Text = Resource.Process, Value = "4" };
                    break;
                case 6:
                    yield return new SelectListItem { Text = Resource.Sales, Value = "1" };
                    yield return new SelectListItem { Text = Resource.Purchases, Value = "2" };
                    yield return new SelectListItem { Text = Resource.Engineer, Value = "3" };
                    yield return new SelectListItem { Text = Resource.Process, Value = "4" };
                    yield return new SelectListItem { Text = Resource.Production, Value = "5" };
                    //yield return new SelectListItem { Text = Resource.Planning, Value = "5" };
                    break;
                case 7:
                    yield return new SelectListItem { Text = Resource.Sales, Value = "1" };
                    yield return new SelectListItem { Text = Resource.Purchases, Value = "2" };
                    yield return new SelectListItem { Text = Resource.Engineer, Value = "3" };
                    yield return new SelectListItem { Text = Resource.Process, Value = "4" };
                    yield return new SelectListItem { Text = Resource.Production, Value = "5" };
                    yield return new SelectListItem { Text = Resource.Planning, Value = "6" };
                    break;
            }
        }

        #endregion

        #region System

        public IEnumerable<SelectListItem> GetHistoricalTypeMovement()
        {
            var HistoricalTypeMovement = _HistoricalTypeMovementRepository.GetAll();

            foreach (var item in HistoricalTypeMovement)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetStatusPPInvoice()
        {
            var PPInvoiceStatus = _PPInvoiceStatusRepository.GetAll();

            foreach (var item in PPInvoiceStatus)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetAreasKPIS()
        {
            var PPInvoiceStatus = _KPIS_AreasRepository.GetAll();

            foreach (var item in PPInvoiceStatus)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetUnitMeasureCustoms(bool Active)
        {
            var unitMeasurements = _SAT_CustomsUnitMeasurement.FindBy(a => a.Active == Active);

            foreach (var item in unitMeasurements)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }

        }

        public IEnumerable<SelectListItem> GetSaleStatus(int Group)
        {
            var SaleStatus = _SaleStatusRepo.GetAll().Where(a => a.Group == Group);

            foreach (var item in SaleStatus)
            {
                yield return new SelectListItem
                {
                    Text = item.Name
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetSatTaxRegime(bool? Active)
        {
            var SAT_TaxRegime = _SAT_TaxRegimeRepository.FindBy(a =>
              (Active == null || a.Active == Active)
          );



            foreach (var item in SAT_TaxRegime)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        #endregion

        #region PO external
        public IEnumerable<SelectListItem> Get_PO_external(int CompanyId, bool? Active, bool? Used, int? Months = null)
        {
            DateTime DateSelect = DateTime.Now;
            //if (Months != null)
            //   DateSelect= DateSelect.AddMonths(-Months.Value);

            var purchaseOrdersExterneal = _PurchaseOrderExternalRepository.FindBy(a =>
                a.Cat_CompanyId_FK == CompanyId
               && (Active == null || a.Active == Active)
               && (Used == null || a.Used == Used)
               && (Months == null || a.Modified_Date >= DbFunctions.AddMonths(DateSelect, -Months.Value))
           );

            //DbFunctions.AddDays(DateEnd, 1)

            foreach (var item in purchaseOrdersExterneal)
            {
                if (Used == true && Months != null)
                {
                    if (item.PurchaseOrders.Any())
                    {
                        var PO = item.PurchaseOrders.Where(a => a.Sys_PurchaseStatusId_FK == 24 && a.PO_ParentId_FK == null).FirstOrDefault();
                        if (PO != null)
                        {
                            yield return new SelectListItem
                            {
                                Text = string.Format("{0}{1}", PO.Company.CompanyStartFolio.PrefixPurchaseOrder, PO.Folio)
                            ,
                                Value = PO.Id.ToString()
                            };
                        }
                    }
                }
                else
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0}", item.Folio)
                        ,
                        Value = item.Id.ToString()
                    };
                }

            }
        }
        #endregion

        #region Asset 
        public IEnumerable<SelectListItem> GetDeregister()
        {
            List<int> Deregister = new List<int>();
            Deregister.Add(3);
            Deregister.Add(4);
            Deregister.Add(5);
            Deregister.Add(6);
            Deregister.Add(7);

            foreach (var item in _AssetsStatus.GetAll().Where(w => Deregister.Contains(w.Id)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetAssetStatus()
        {
            foreach (var item in _AssetsStatus.GetAll())
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetAssetStatusService()
        {
            List<int> Deregister = new List<int>();
            Deregister.Add(11);
            Deregister.Add(12);
            Deregister.Add(13);
            Deregister.Add(10);

            foreach (var item in _AssetsStatus.GetAll().Where(w => Deregister.Contains(w.Id)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetAsset(int CompanyId)
        {
            foreach (var item in _AssetsRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CompanyId &&
            (w.Sys_AssetsStatusId_FK == 1 || w.Sys_AssetsStatusId_FK == 2 || w.Sys_AssetsStatusId_FK == 9)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Name, item.LabelNumber)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        #endregion
    }

    #endregion
}