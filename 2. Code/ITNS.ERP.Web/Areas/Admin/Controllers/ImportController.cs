using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Extensions;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM;
using ITNS.ERP.Web.ViewModels.Production.ProductionData;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Localization;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Production;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Web;
using System.Web.Mvc;
using System.Collections.Generic;
using ITNS.ERP.Web.Validations.Catalog;
using FluentValidation;
using ITNS.ERP.Data.Extensions.Catalog;
using ITNS.ERP.Web.Validations.Production.ProductionData;
using ITNS.ERP.Web.ViewModels.Bank;
using ITNS.ERP.Web.Validations.Bank;
using ITNS.ERP.Data.Extensions.Bank;
using Group = ITNS.ERP.Model.Group;
using System.Web.WebPages;
using ITNS.ERP.Web.ViewModels.Admin.CI;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Web.ViewModels.Sales;
using ITNS.ERP.Web.Validations.Sales;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Sales;
using ITNS.ERP.Data.Extensions.Sales;
using ITNS.ERP.Web.Validations.Admin.CI;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Text;
using ITNS.ERP.Web.ViewModels.Asset;
using ITNS.ERP.Web.Validations;
using ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Asset;
using ITNS.ERP.Web.ViewModels.Admin;
using ITNS.ERP.Web.Validations.Admin;
using System.Security.Cryptography;
using ITNS.ERP.Web.Identity;
using Microsoft.AspNet.Identity;
using ITNS.ERP.Web.ViewModels.Warehouses;
using ITNS.ERP.Web.Validations.Warehouses;
using ITNS.ERP.Services;
using ITNS.ERP.Web.ViewModels.Invoice.InvoiceTaxDirect;
using ITNS.ERP.Web.ViewModels.Invoice.CI;
using ITNS.ERP.Model.System.enums.TaxesConfig;
using ITNS.ERP.Web.ViewModels.Invoice;
using ITNS.ERP.Web.ViewModels.ProviderP.CI;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class ImportController : BaseController
    {
        #region Properties
       

        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotRepository;
        private readonly IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository;
        private readonly IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository;
        private readonly IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository;
        private readonly IEntityBaseRepository<Article> _ArticlelRepository;
        private readonly IEntityBaseRepository<ProductionData> _ProductionDataRepository;
        private readonly IEntityBaseRepository<ProductionDataArticle> _ProductionDataArticleRepository;
        private readonly IEntityBaseRepository<ProductionDataMachine> _ProductionDataMachineRepository;
        private readonly IEntityBaseRepository<Customer> _CustomerRepository;
        private readonly IEntityBaseRepository<CustomerBillTo> _CustomerBillToRepository;
        private readonly IEntityBaseRepository<CustomerShipTo> _CustomerShipToRepository;
        private readonly IEntityBaseRepository<Provider> _ProviderRepository;
        private readonly IEntityBaseRepository<Machine> _MachineRepository;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IEntityBaseRepository<Group> _GroupRepository;
        private readonly IEntityBaseRepository<Currency> _CurrencyRepository;
        private readonly IEntityBaseRepository<Model.Type> _TypeRepository;
        private readonly IEntityBaseRepository<Class> _ClassRepository;
        private readonly IEntityBaseRepository<SubGroup> _SubGroupRepository;
        private readonly IEntityBaseRepository<TypeProduct> _TypeProductRepository;
        private readonly IEntityBaseRepository<ProductSpecification> _ProductSpecificationRepository;
        private readonly IEntityBaseRepository<Process> _ProcessRepository;
        private readonly IEntityBaseRepository<PaymentTerms> _PaymentTermsRepository;
        private readonly IEntityBaseRepository<SAT_PaymentMethod> _SAT_PaymentMethodRepository;
        private readonly IEntityBaseRepository<SAT_WayToPay> _SAT_WayToPayRepository;
        private readonly IEntityBaseRepository<SAT_UseCFDI> _SAT_UseCFDIRepository;
        private readonly IEntityBaseRepository<Incoterm> _IncotermRepository;
        private readonly IEntityBaseRepository<User> _UserRepository;
        private readonly IEntityBaseRepository<Account> _AccountRepository;
        private readonly IEntityBaseRepository<Country> _CountryRepository;
        private readonly IEntityBaseRepository<State> _StateRepository;
        private readonly IEntityBaseRepository<City> _CityRepository;
        private readonly IEntityBaseRepository<CustomsRegime> _CustomsRegimeRepository;
        private readonly IEntityBaseRepository<LegendInvoice> _LegendInvoiceRepository;
        private readonly IEntityBaseRepository<ProviderGroup> _ProviderGroupRepository;
        private readonly IEntityBaseRepository<AccountType> _AccountTypeRepository;
        private readonly IEntityBaseRepository<PolicyProcessType> _PolicyProcessTypeRepository;
        private readonly IEntityBaseRepository<Location> _LocationRepository;
        private readonly IEntityBaseRepository<Model.Bank> _BankRepository;
        private readonly IEntityBaseRepository<SAT_CustomsUnitMeasurement> _SAT_CustomsUnitMeasurementRepository;
        private readonly IEntityBaseRepository<Brand> _BrandRepository;
        private readonly IEntityBaseRepository<CustomerType> _CustomerTypeRepository;
        private readonly IEntityBaseRepository<Sale> _SaleRepository;
        private readonly IEntityBaseRepository<SaleItem> _SaleItemRepository;
        private readonly IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository;
        private readonly IEntityBaseRepository<SPGetCityId> _SPGetCityIdRepository;
        private readonly IEntityBaseRepository<ExternalConnection> _SellerCenterRepository;
        private readonly IEntityBaseRepository<Parameter> _ParameterRepository;
        private readonly IEntityBaseRepository<SAT_TaxRegime> _SAT_TaxRegimeRespository;
        private readonly IEntityBaseRepository<ArticleSellerCenter> _ArticleSellerCenterRepository;
        private readonly IEntityBaseRepository<ArticleTypeProduct> _ArticleTypeProductRepository;
        private readonly IEntityBaseRepository<Company> _CompanyRepository;
        private readonly IEntityBaseRepository<ArticleComponent> _ArticleComponentRepository;
        private readonly IEntityBaseRepository<Classification_1> _Classification1Repository;
        private readonly IEntityBaseRepository<Classification_2> _Classification2Repository;
        private readonly IEntityBaseRepository<Classification_3> _Classification3Repository;
        private readonly IEntityBaseRepository<Classification_4> _Classification4Repository;
        private readonly IEntityBaseRepository<Classification_5> _Classification5Repository;
        private readonly IEntityBaseRepository<Classification_6> _Classification6Repository;
        private readonly IEntityBaseRepository<Classification_7> _Classification7Repository;
        private readonly IEntityBaseRepository<Classification_8> _Classification8Repository;
        private readonly IEntityBaseRepository<Classification_9> _Classification9Repository;
        private readonly IEntityBaseRepository<Classification_10> _Classification10Repository;
        private readonly IEntityBaseRepository<Classification_11> _Classification11Repository;
        private readonly IEntityBaseRepository<Classification_12> _Classification12Repository;
        private readonly IEntityBaseRepository<Classification_13> _Classification13Repository;
        private readonly IEntityBaseRepository<Classification_14> _Classification14Repository;
        private readonly IEntityBaseRepository<Classification_15> _Classification15Repository;
        private readonly IEntityBaseRepository<Department> _DepartmentRepository;
        private readonly IEntityBaseRepository<AssetClassification> _AssetClassificationRepository;
        private readonly IEntityBaseRepository<Assets> _AssetsRepository;
        private readonly IEntityBaseRepository<AssetsManagers> _AssetsManagersRepository;
        private readonly IEntityBaseRepository<UserRole> _UserRoleRepository;
        private readonly IEntityBaseRepository<UserCompanyStructure> _UserCompanyStructureRepository;
        private readonly IEntityBaseRepository<CompanyStructure> _CompanyStructureRepository;
        private readonly IEntityBaseRepository<Roles> _RolesRepository;
        private readonly IEntityBaseRepository<ThirdGroup> _ThirdGroupRepository;
        private readonly IEntityBaseRepository<TypeWarehouse> _TypeWarehouseRepository;
        private readonly IEntityBaseRepository<BranchClassification> _BranchClassificationRepository;
        private readonly IEntityBaseRepository<BranchType> _BranchTypeRepository;
        private readonly IEntityBaseRepository<Zone> _ZoneRepository;
        private readonly IEntityBaseRepository<Plaza> _PlazaRepository;
        private readonly IEntityBaseRepository<Division> _DivisionRepository;
        private readonly IEntityBaseRepository<PriceList> _PriceListRepository;
        private readonly IEntityBaseRepository<SpecialOffer> _SpecialOfferRepository;
        private readonly IEntityBaseRepository<Model.Adjust> _AdjustRepository;
        private readonly IEntityBaseRepository<CFDI_Invoice> _CFDI_InvoiceRepository;
        private readonly IEntityBaseRepository<ValueTaxes> _ValueTaxesRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        protected readonly IComboBox _IComboBox;
        private readonly IEntityBaseRepository<CompanySystemAlteration> _CompanySystemAlterationRepository;
        private readonly PolicyService _IPolicyService;
        #endregion

        #region Constructor 
        public ImportController(
            IEntityBaseRepository<Warehouse> WarehouseRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemRepository
            , IEntityBaseRepository<Warehouse_Lot> Warehouse_LotRepository
            , IEntityBaseRepository<Warehouse_LotItem> Warehouse_LotItemRepository
            , IEntityBaseRepository<Warehouse_Reserved> Warehouse_ReservedRepository
            , IEntityBaseRepository<Warehouse_Historical> Warehouse_HistoricalRepository
            , IEntityBaseRepository<Article> ArticlelRepository
            , IEntityBaseRepository<ProductionData> ProductionDataRepository
            , IEntityBaseRepository<ProductionDataArticle> ProductionDataArticleRepository
            , IEntityBaseRepository<ProductionDataMachine> ProductionDataMachineRepository
            , IEntityBaseRepository<Customer> CustomerRepository
            , IEntityBaseRepository<CustomerBillTo> CustomerBillToRepository
            , IEntityBaseRepository<CustomerShipTo> CustomerShipToRepository
            , IEntityBaseRepository<Provider> ProviderRepository
            , IEntityBaseRepository<Machine> MachineRepository
            , IEntityBaseRepository<UnitOfMeasure> UnitOfMeasureRepository
            , IEntityBaseRepository<Group> GroupRepository
            , IEntityBaseRepository<Currency> CurrencyRepository
            , IEntityBaseRepository<Model.Type> TypeRepository
            , IEntityBaseRepository<Class> ClassRepository
            , IEntityBaseRepository<SubGroup> SubGroupRepository
            , IEntityBaseRepository<TypeProduct> TypeProductRepository
            , IEntityBaseRepository<ProductSpecification> ProductSpecificationRepository
            , IEntityBaseRepository<Process> ProcessRepository
            , IEntityBaseRepository<PaymentTerms> PaymentTermsRepository
            , IEntityBaseRepository<SAT_PaymentMethod> SAT_PaymentMethodRepository
            , IEntityBaseRepository<SAT_WayToPay> SAT_WayToPayRepository
            , IEntityBaseRepository<SAT_UseCFDI> SAT_UseCFDIRepository
            , IEntityBaseRepository<Incoterm> IncotermRepository
            , IEntityBaseRepository<User> UserRepository
            , IEntityBaseRepository<Account> AccountRepository
            , IEntityBaseRepository<Country> CountryRepository
            , IEntityBaseRepository<State> StateRepository
            , IEntityBaseRepository<City> CityRepository
            , IEntityBaseRepository<CustomsRegime> CustomsRegimeRepository
            , IEntityBaseRepository<LegendInvoice> LegendInvoiceRepository
            , IEntityBaseRepository<ProviderGroup> ProviderGroupRepository
            , IEntityBaseRepository<AccountType> AccountTypeRepository
            , IEntityBaseRepository<PolicyProcessType> PolicyProcessTypeRepository
            , IEntityBaseRepository<Location> LocationRepository
            , IEntityBaseRepository<Model.Bank> BankRepository
            , IEntityBaseRepository<SAT_CustomsUnitMeasurement> SAT_CustomsUnitMeasurementRepository
            , IEntityBaseRepository<Brand> BrandRepository
            , IEntityBaseRepository<CustomerType> CustomerTypeRepository
            , IEntityBaseRepository<Company> CompanyRepository
            , IEntityBaseRepository<Sale> SaleRepository
            , IEntityBaseRepository<SaleItem> SaleItemRepository
            , IEntityBaseRepository<Parameter> ParameterRepository
            , IEntityBaseRepository<CompanyStartFolio> CompanyStartFolioRepository
            , IEntityBaseRepository<SPGetCityId> SPGetCityIdRepository
            , IEntityBaseRepository<ExternalConnection> SellerCenterRepository
            , IEntityBaseRepository<SAT_TaxRegime> SAT_TaxRegimeRespository
            , IEntityBaseRepository<ArticleSellerCenter> ArticleSellerCenterRepository
            , IEntityBaseRepository<ArticleTypeProduct> ArticleTypeProductRepository,
            IEntityBaseRepository<ArticleComponent> ArticleComponentRepository
            , IEntityBaseRepository<Classification_1> Classification1Repository
            , IEntityBaseRepository<Classification_2> Classification2Repository
            , IEntityBaseRepository<Classification_3> Classification3Repository
            , IEntityBaseRepository<Classification_4> Classification4Repository
            , IEntityBaseRepository<Classification_5> Classification5Repository
            , IEntityBaseRepository<Classification_6> Classification6Repository
            , IEntityBaseRepository<Classification_7> Classification7Repository
            , IEntityBaseRepository<Classification_8> Classification8Repository
            , IEntityBaseRepository<Classification_9> Classification9Repository
            , IEntityBaseRepository<Classification_10> Classification10Repository
            , IEntityBaseRepository<Classification_11> Classification11Repository
            , IEntityBaseRepository<Classification_12> Classification12Repository
            , IEntityBaseRepository<Classification_13> Classification13Repository
            , IEntityBaseRepository<Classification_14> Classification14Repository
            , IEntityBaseRepository<Classification_15> Classification15Repository
            , IEntityBaseRepository<Department> DepartmentRepository
            , IEntityBaseRepository<AssetClassification> AssetClassificationRepository
            , IEntityBaseRepository<Assets> AssetsRepository
            , IEntityBaseRepository<AssetsManagers> AssetsManagersRepository
            , IEntityBaseRepository<UserRole> UserRoleRepository
            , IEntityBaseRepository<UserCompanyStructure> UserCompanyStructureRepository
            , IEntityBaseRepository<CompanyStructure> CompanyStructureRepository
            , IEntityBaseRepository<Roles> RolesRepository
            , IEntityBaseRepository<ThirdGroup> ThirdGroupRepository
            , IEntityBaseRepository<TypeWarehouse> TypeWarehouseRepository
            , IEntityBaseRepository<BranchClassification> BranchClassificationRepository
            , IEntityBaseRepository<BranchType> BranchTypeRepository
            , IEntityBaseRepository<Zone> ZoneRepository
            , IEntityBaseRepository<Plaza> PlazaRepository
            , IEntityBaseRepository<Division> DivisionRepository
            , IEntityBaseRepository<PriceList> PriceListRepository
            , IEntityBaseRepository<SpecialOffer> SpecialOfferRepository
            , IEntityBaseRepository<Adjust> AdjustRepository
            , IEntityBaseRepository<CFDI_Invoice> CFDI_InvoiceRepository
            , IEntityBaseRepository<ValueTaxes> ValueTaxesRepository
            , IEntityBaseRepository<CompanySystemAlteration> CompanySystemAlterationRepository
            , IEntityBaseRepository<PPInvoice> PPInvoiceRepository
            , PolicyService IPolicyService
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {
            _PPInvoiceRepository = PPInvoiceRepository;
            _SaleRepository = SaleRepository;
            _SaleItemRepository = SaleItemRepository;
            _ParameterRepository = ParameterRepository;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _Warehouse_LotRepository = Warehouse_LotRepository;
            _Warehouse_LotItemRepository = Warehouse_LotItemRepository;
            _Warehouse_ReservedRepository = Warehouse_ReservedRepository;
            _Warehouse_HistoricalRepository = Warehouse_HistoricalRepository;
            _ArticlelRepository = ArticlelRepository;
            _ProductionDataRepository = ProductionDataRepository;
            _ProductionDataArticleRepository = ProductionDataArticleRepository;
            _ProductionDataMachineRepository = ProductionDataMachineRepository;
            _CustomerRepository = CustomerRepository;
            _CustomerBillToRepository = CustomerBillToRepository;
            _CustomerShipToRepository = CustomerShipToRepository;
            _ProviderRepository = ProviderRepository;
            _MachineRepository = MachineRepository;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _GroupRepository = GroupRepository;
            _CurrencyRepository = CurrencyRepository;
            _TypeRepository = TypeRepository;
            _ClassRepository = ClassRepository;
            _SubGroupRepository = SubGroupRepository;
            _TypeProductRepository = TypeProductRepository;
            _ProductSpecificationRepository = ProductSpecificationRepository;
            _ProcessRepository = ProcessRepository;
            _PaymentTermsRepository = PaymentTermsRepository;
            _SAT_PaymentMethodRepository = SAT_PaymentMethodRepository;
            _SAT_WayToPayRepository = SAT_WayToPayRepository;
            _SAT_UseCFDIRepository = SAT_UseCFDIRepository;
            _IncotermRepository = IncotermRepository;
            _UserRepository = UserRepository;
            _AccountRepository = AccountRepository;
            _CountryRepository = CountryRepository;
            _StateRepository = StateRepository;
            _CityRepository = CityRepository;
            _CustomsRegimeRepository = CustomsRegimeRepository;
            _LegendInvoiceRepository = LegendInvoiceRepository;
            _ProviderGroupRepository = ProviderGroupRepository;
            _AccountTypeRepository = AccountTypeRepository;
            _PolicyProcessTypeRepository = PolicyProcessTypeRepository;
            _LocationRepository = LocationRepository;
            _BankRepository = BankRepository;
            _IComboBox = IComboBox;
            _IPolicyService = IPolicyService;
            _SAT_CustomsUnitMeasurementRepository = SAT_CustomsUnitMeasurementRepository;
            _BrandRepository = BrandRepository;
            _CustomerTypeRepository = CustomerTypeRepository;
            _CompanyRepository = CompanyRepository;
            _CompanyStartFolioRepository = CompanyStartFolioRepository;
            _SPGetCityIdRepository = SPGetCityIdRepository;
            _SellerCenterRepository = SellerCenterRepository;
            _SAT_TaxRegimeRespository = SAT_TaxRegimeRespository;
            _ArticleSellerCenterRepository = ArticleSellerCenterRepository;
            _ArticleTypeProductRepository = ArticleTypeProductRepository;
            _ArticleComponentRepository = ArticleComponentRepository;
            _Classification1Repository = Classification1Repository;
            _Classification2Repository = Classification2Repository;
            _Classification3Repository = Classification3Repository;
            _Classification4Repository = Classification4Repository;
            _Classification5Repository = Classification5Repository;
            _Classification6Repository = Classification6Repository;
            _Classification7Repository = Classification7Repository;
            _Classification8Repository = Classification8Repository;
            _Classification9Repository = Classification9Repository;
            _Classification10Repository = Classification10Repository;
            _Classification11Repository = Classification11Repository;
            _Classification12Repository = Classification12Repository;
            _Classification13Repository = Classification13Repository;
            _Classification14Repository = Classification14Repository;
            _Classification15Repository = Classification15Repository;
            _DepartmentRepository = DepartmentRepository;
            _AssetClassificationRepository = AssetClassificationRepository;
            _AssetsRepository = AssetsRepository;
            _AssetsManagersRepository = AssetsManagersRepository;
            _UserRoleRepository = UserRoleRepository;
            _UserCompanyStructureRepository = UserCompanyStructureRepository;
            _CompanyStructureRepository = CompanyStructureRepository;
            _RolesRepository = RolesRepository;
            _ThirdGroupRepository = ThirdGroupRepository;
            _TypeWarehouseRepository = TypeWarehouseRepository;
            _BranchClassificationRepository = BranchClassificationRepository;
            _BranchTypeRepository = BranchTypeRepository;
            _ZoneRepository = ZoneRepository;
            _PlazaRepository = PlazaRepository;
            _DivisionRepository = DivisionRepository;
            _PriceListRepository = PriceListRepository;
            _SpecialOfferRepository = SpecialOfferRepository;
            _AdjustRepository = AdjustRepository;
            _CFDI_InvoiceRepository = CFDI_InvoiceRepository;
            _ValueTaxesRepository = ValueTaxesRepository;
            _CompanySystemAlterationRepository = CompanySystemAlterationRepository;
        }
        #endregion

        #region Actions

        public ActionResult CI()
        {
            ViewBag.ActionMenuUrl = "/Admin/Import/CI";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Init = true;
            ViewBag.Success = false;
            ViewBag.TotslInsert = 0;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CI(int? Warehouse, DateTime? Date, HttpPostedFileBase fileToUpload)
        {
            ViewBag.ActionMenuUrl = "/Admin/Import/CI";

            //if (Warehouse == null)
            //    ModelState.AddModelError("", Resource.SelectAWarehouse);

            if (Date == null)
                ModelState.AddModelError("", Resource.SelectDate);

            string FileExtension = "";
            if (fileToUpload == null)
                ModelState.AddModelError("", Resource.YouMustSelectAFile);
            else
            {
                FileExtension = Path.GetExtension(fileToUpload.FileName);

                if (FileExtension != ".xls" && FileExtension != ".xlsx")
                    ModelState.AddModelError("", Resource.ExcelError);
            }
            ViewBag.Init = false;
            ViewBag.Success = false;
            ViewBag.TotslInsert = 0;
            int Folio = _Warehouse_LotItemRepository.NextFolio();
            List<CI_InventoryVM> lst_dataCI = new List<CI_InventoryVM>();
            if (fileToUpload != null)
            {

                ISheet sheet;
                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(fileToUpload.InputStream); //HSSWorkBook object will read the Excel 97-2000 formats
                    sheet = hssfwb.GetSheet("CI");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(fileToUpload.InputStream); //XSSFWorkBook will read 2007 Excel format 
                    sheet = hssfwb.GetSheet("CI");
                }
                HashSet<string> noSerieSet = new HashSet<string>();

                string WHSCOde = "";
                
                if(Warehouse!=null)
                {
                  var   _Warehouse =  _WarehouseRepository.GetSingle(a => a.Id == Warehouse && a.Cat_CompanyId_FK == CurrentCompanyId);

                    if (_Warehouse == null)
                        ModelState.AddModelError("", "ALmacen no econtrado");
                    else
                        WHSCOde = _Warehouse.Code;
                }
                int LastRowIndex = sheet.LastRowNum + 1;
                for (int row = 2; row < LastRowIndex; row++)
                {
                    double Index = 0;
                    try
                    {

                        if (sheet.GetRow(row) != null) //null is when the row only contains empty cells 
                        {
                            Index = sheet.GetRow(row).GetCell(1).NumericCellValue;

                            if (Index == 0)
                                break;

                            string CodeW = ValidateText(sheet.GetRow(row).GetCell(2));
                            string Code = ValidateText(sheet.GetRow(row).GetCell(3));
                            int Lot = Convert.ToInt32(sheet.GetRow(row).GetCell(4).NumericCellValue);
                            decimal Quantity = Convert.ToDecimal(sheet.GetRow(row).GetCell(5).NumericCellValue);
                            decimal UnitCost = Convert.ToDecimal(sheet.GetRow(row).GetCell(6).NumericCellValue);
                            string Shelf = ValidateText(sheet.GetRow(row).GetCell(7));
                            string _ExpirationDate =ValidateText( sheet.GetRow(row).GetCell(8));



                            //DateTime ExpirationDate = sheet.GetRow(row).GetCell(8).DateCellValue;
                            string NoSerie = ValidateText(sheet.GetRow(row).GetCell(9));
                            decimal BoxAverangeWeight = Convert.ToDecimal(sheet.GetRow(row).GetCell(10).NumericCellValue);

                            if (!string.IsNullOrEmpty(NoSerie.Trim()))
                            {
                                if (noSerieSet.Contains(NoSerie.Trim()))
                                {
                                    ModelState.AddModelError("", string.Format("CI, index => {0}, EL No.Serie está duplicado", Index));
                                    continue;
                                }
                                else
                                {
                                    noSerieSet.Add(NoSerie.Trim());
                                }
                            }
                            DateTime? ExpirationDateValue = null;
                            if (!string.IsNullOrEmpty(_ExpirationDate) && !string.IsNullOrWhiteSpace(_ExpirationDate))
                            {
                                try
                                {
                                    DateTime.TryParse(_ExpirationDate, out DateTime resultDate);

                                    if (resultDate.Date.ToString() != "01/01/0001 12:00:00 a. m.")
                                        ExpirationDateValue = resultDate;
                                }
                                catch (Exception)
                                { 
                                }
                                
                            }

                            if(!string.IsNullOrEmpty(CodeW))
                            {
                                if(CodeW.Length==1)
                                    CodeW = "00" + CodeW;
                                

                                if (CodeW.Length<3)
                                    CodeW = "0" + CodeW;

                            }
                                                      var DataItem = _ArticlelRepository.GetSingle(x => x.Code == Code && x.Cat_CompanyId_FK == CurrentCompanyId);
                            if (DataItem!=null)
                            {
                                if (Quantity > 1 && DataItem.Serialized)
                                    ModelState.AddModelError("", "Index: " + Index + ", Error: " + Resource.Serailizedproduct);

                                if (string.IsNullOrEmpty(NoSerie.Trim()) && DataItem.Serialized)
                                    ModelState.AddModelError("", "Index: " + Index + ", Error: " + Resource.SerialNumber);
                            }

                            



                            if (UnitCost == 0 || UnitCost < 0)
                                ModelState.AddModelError("", "Index: " + Index + ", Error: " + Resource.UnitCostGreatherThanZero);
                            
                            if (Quantity == 0)
                                ModelState.AddModelError("", "Index: " + Index + ", Error: " + Resource.QuantityGreatherThanZero);



                            lst_dataCI.Add(new CI_InventoryVM()
                            {
                                Index = int.Parse(Index.ToString()),
                                ItemCode= Code,
                                //Article = Article,
                                Lot = Lot,
                                Quantity = Quantity,
                                UnitCost = UnitCost,
                                Shelf = Shelf,
                                ExpirationDate = ExpirationDateValue,
                                NoSerie = DataItem.Serialized?(NoSerie.Trim()).Replace(" ",""):null,
                                BoxAverangeWeight = BoxAverangeWeight,
                                //Warehouse= WarehouseModel,
                                WarehouseCode = (string.IsNullOrEmpty(CodeW) || string.IsNullOrWhiteSpace(CodeW)) ? WHSCOde : CodeW

                            }) ; 

                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Index: " + Index + ", Error: " + e.Message);
                    }
                }
            }


            if (!ModelState.IsValid)
                goto _return;

            #region SearchIds

            foreach (var itemG in lst_dataCI.GroupBy(a=>a.ItemCode))
            {
                Model.Article Article = _ArticlelRepository.GetSingle(a => a.Code == itemG.Key && a.Cat_CompanyId_FK == CurrentCompanyId);


              
                foreach (var item in lst_dataCI.Where(a=>a.ItemCode==itemG.Key).AsParallel())
                {
                    if (Article == null)
                    {
                       // ModelState.AddModelError("", string.Format("Index=> {0} articulo no encontrado en la db {1}", item.Index, itemG.Key));

                    }
                    else
                        item.ItemId = Article.Id;
                    
                }
                
            }

            foreach (var itemG in lst_dataCI.GroupBy(a => a.WarehouseCode))
            {


               var  WarehouseData = _WarehouseRepository.GetSingle(a => a.Code == itemG.Key && a.Cat_CompanyId_FK == CurrentCompanyId);



                foreach (var item in lst_dataCI.Where(a => a.WarehouseCode == itemG.Key).AsParallel())
                {
                    if (WarehouseData == null)
                        ModelState.AddModelError("", string.Format("Index=> {0} almacen no encontrado en la db {1}", item.Index, itemG.Key));
                    else
                        item.WarehouseId = WarehouseData.Id;

                }

            }




            #endregion

            if (ModelState.IsValid)
            {
                List<WarehouseItem> lstWSH_Items = new List<WarehouseItem>();


                foreach (var item_CI in lst_dataCI.Where(a=>a.ItemId!=null && a.WarehouseId!=null).GroupBy(a => new { a.WarehouseId, a.ItemId }))
                {
                    foreach (var item in lst_dataCI.Where(a => a.ItemId == item_CI.Key.ItemId && a.WarehouseId == item_CI.Key.WarehouseId))
                    {
                        var WarehouseItemDta = _WarehouseItemRepository.GetSingle(a => a.WHS_WarehouseId_FK == item.WarehouseId.Value && a.Cat_ArticleId_FK == item.ItemId.Value);

                        if (WarehouseItemDta != null)
                            continue;

                        if (lstWSH_Items.Where(a => a.WHS_WarehouseId_FK == item_CI.Key.WarehouseId && a.Cat_ArticleId_FK == item_CI.Key.ItemId).Count() > 0)
                            continue;

                        lstWSH_Items.Add(new WarehouseItem()
                        {
                            WHS_WarehouseId_FK = item_CI.Key.WarehouseId.Value,
                            Cat_ArticleId_FK = item_CI.Key.ItemId.Value,
                            Quantity = 0,
                            Active = true,
                            Created_User = CurrentUserId,
                            Created_Date = Date.Value
                        });


                    }
              

                }

                if (lstWSH_Items.Count > 0)
                {

                    _WarehouseItemRepository.AddRange(lstWSH_Items);

                    _unitOfWork.Commit();
                }




                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 10, 0)))
                {
                    try
                    {
                        List<Warehouse_Lot> LST_LOTS = new List<Warehouse_Lot>();
                        foreach (var item_CI in lst_dataCI.AsParallel())
                        {
                            try
                            {
                                if (item_CI.ItemId == null)
                                {
                                    ModelState.AddModelError("", "NO se guardo este inventario, no se encontro el articulo con codigo " + item_CI.ItemCode);
                                    continue;
                                }
                                #region WarehouseItem

                                var WarehouseItem = _WarehouseItemRepository.GetSingle(a => a.WHS_WarehouseId_FK == item_CI.WarehouseId && a.Cat_ArticleId_FK == item_CI.ItemId);
                                //if (WarehouseItem == null)
                                //{
                                //    ModelState.AddModelError("", "xxssxw");
                                //    break;
                                //WarehouseItem = new WarehouseItem()
                                //{
                                //    WHS_WarehouseId_FK = item_CI.WarehouseId.Value 
                                //    ,
                                //    Cat_ArticleId_FK =item_CI.ItemId.Value 
                                //    ,
                                //    Quantity = item_CI.Quantity
                                //    ,
                                //    Active = true
                                //    ,
                                //    Created_User = CurrentUserId
                                //    ,
                                //    Created_Date = Date.Value
                                //};

                                //_WarehouseItemRepository.Add(WarehouseItem);

                                //_unitOfWork.Commit();
                                //}
                                //else
                                //{
                                var NewQuantity = WarehouseItem.Quantity + item_CI.Quantity;
                                WarehouseItem.ChangeQuantityWarehouseItem(NewQuantity, CurrentUserId);
                                //}
                                #endregion

                                #region Lot an LotItem

                                Warehouse_Lot NewLot = new Warehouse_Lot()
                                {
                                    //WHS_WarehouseItemId_FK = WarehouseItem.Id,
                                    WHS_WarehouseItemId_FK= WarehouseItem.Id,///item_CI.WarehouseId.Value,
                                    Lot = item_CI.Lot,
                                    TemporaryImport = false,
                                    UnitCost = item_CI.UnitCost,
                                    IntegratedCost = true,
                                    Created_User = CurrentUserId,
                                    Created_Date = Date.Value,
                                };

                                Warehouse_LotItem NewLotItem = new Warehouse_LotItem()
                                {
                                    WHS_WarehouseLotId_FK = NewLot.Id,
                                    Folio = Folio,
                                    Quantity = item_CI.Quantity,
                                    CurrentQuantity = item_CI.Quantity,
                                    ExpireDate = item_CI.ExpirationDate,
                                    Shelf = item_CI.Shelf,
                                    Finished = false,
                                    Created_User = CurrentUserId,
                                    Created_Date = Date.Value,
                                    NoSerie = item_CI.NoSerie,
                                    BoxAverangeWeight= item_CI.BoxAverangeWeight

                                };

                                //bool Exists = _Warehouse_LotItemRepository.FindBy(a => a.NoSerie == item_CI.NoSerie && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId).Any();
                                //if (Exists)
                                //{
                                //    ModelState.AddModelError("", item_CI.NoSerie + ": la serie ya existe" );
                                //    continue;
                                //}
                                //else
                                //{




                                //}



                                #endregion

                                decimal CurrentAverageCost = WarehouseItem.Article.AverageCost;
                                #region AverageCost

                                //decimal CurrentAverageCost = WarehouseItem.Article.AverageCost;

                                //decimal AllCurrentQuantity = _Warehouse_LotItemRepository
                                //    .FindBy(a =>
                                //        a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == WarehouseItem.Cat_ArticleId_FK
                                //        && a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                //        && a.Warehouse_Lot.IntegratedCost == true
                                //    )
                                //    .Select(a => a.CurrentQuantity)
                                //    .DefaultIfEmpty(0)
                                //    .Sum();

                                //decimal Reserved = _Warehouse_ReservedRepository
                                //    .FindBy(a =>
                                //        a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == WarehouseItem.Cat_ArticleId_FK
                                //        && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId
                                //        && a.Warehouse_LotItem.Warehouse_Lot.IntegratedCost == true
                                //    )
                                //    .Select(a => a.Quantity)
                                //    .DefaultIfEmpty(0)
                                //    .Sum();

                                //decimal RealAllCurrentQuantity = AllCurrentQuantity + Reserved - item_CI.Quantity;
                                //decimal CurrentCallAverageCost = WarehouseItem.Article.AverageCost * RealAllCurrentQuantity;

                                //var AverageCost = item_CI.UnitCost * item_CI.Quantity;
                                //decimal _quntity = (RealAllCurrentQuantity + item_CI.Quantity);
                                //_quntity = (_quntity == 0 ? 1 : _quntity);

                                //decimal NewAverageCost = (AverageCost + CurrentCallAverageCost) / _quntity;

                                //WarehouseItem.Article.AverageCost = NewAverageCost;
                                //WarehouseItem.Article.Modified_User = CurrentUserId;
                                //WarehouseItem.Article.Modified_Date = DateTime.Now;

                                //_ArticlelRepository.Edit(WarehouseItem.Article);
                                WarehouseItem.Article.AverageCost = item_CI.UnitCost;
                                #endregion

                                #region Historical

                                var GeneralQuantity = WarehouseItem.Quantity - item_CI.Quantity;
                                Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                NewHistorical.AddWarehouseHistorical(NewLotItem, 12, 0, 0, item_CI.Quantity, true, CurrentUserId, 0, GeneralQuantity, CurrentAverageCost, WarehouseItem.Article.AverageCost);
                                NewHistorical.Created_Date = Date.Value;

                                if (NewLotItem.Warehouse_Historical == null)
                                {
                                    NewLotItem.Warehouse_Historical = new List<Warehouse_Historical>();
                                }
                                NewLotItem.Warehouse_Historical.Add(NewHistorical);

                                NewLot.Warehouse_LotItem.Add(NewLotItem);

                                /////////////////_Warehouse_LotRepository.Add(NewLot);
                                LST_LOTS.Add(NewLot);

                                //_Warehouse_HistoricalRepository.Add(NewHistorical);

                                //_unitOfWork.Commit();

                                #endregion

                                Folio++;
                            }
                            catch (Exception ex)
                            {

                                ModelState.AddModelError("", "Index: " + item_CI.Index + ", Error: " + ex.Message);
                            }

                        }


                        if (LST_LOTS.Count > 0)
                        {
                            ModelState.AddModelError("", "Cantidad de registos guardados en la DB => " + LST_LOTS.Count);
                            ViewBag.TotslInsert = LST_LOTS.Count;
                            _Warehouse_LotRepository.AddRange(LST_LOTS);
                            _unitOfWork.Commit();
                        }
                        //if (ModelState.IsValid)
                        //{
                        scope.Complete();
                        ViewBag.Success = true;
                        //}
                    }
                    catch (Exception ex)
                    {

                        ModelState.AddModelError("", " Error: " + ex.Message);
                    }
               
                }

            }





            _return:
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            return View();
        }


        public ActionResult SI()
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/SI";
            //ViewBag.ActionMenuOperation = "Write";

            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);
            ViewBag.Init = true;
            ViewBag.Success = false;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SI(int? Warehouse, DateTime? Date, HttpPostedFileBase fileToUpload)
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/SI";
             
            if (Date == null)
                ModelState.AddModelError("", Resource.SelectDate);

            string FileExtension = "";
            if (fileToUpload == null)
                ModelState.AddModelError("", Resource.YouMustSelectAFile);
            else
            {
                FileExtension = Path.GetExtension(fileToUpload.FileName);

                if (FileExtension != ".xls" && FileExtension != ".xlsx")
                    ModelState.AddModelError("", Resource.ExcelError);
            }
            ViewBag.Init = false;
            ViewBag.Success = false;

            var _Warehouse = _WarehouseRepository.GetSingle(a => a.Id == Warehouse); 
            List<CI_InventoryVM> lst_dataCI = new List<CI_InventoryVM>();
            if (fileToUpload != null)
            {

                ISheet sheet;
                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(fileToUpload.InputStream); //HSSWorkBook object will read the Excel 97-2000 formats
                    sheet = hssfwb.GetSheet("CI");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(fileToUpload.InputStream); //XSSFWorkBook will read 2007 Excel format 
                    sheet = hssfwb.GetSheet("CI");
                }
                HashSet<string> noSerieSet = new HashSet<string>();
                for (int row = 2; row < sheet.LastRowNum; row++)
                {
                    double Index = 0;
                    try
                    {

                        if (sheet.GetRow(row) != null) //null is when the row only contains empty cells 
                        {
                            Index = sheet.GetRow(row).GetCell(1).NumericCellValue;

                            if (Index == 0)
                                break;

                            string CodeW = ValidateText(sheet.GetRow(row).GetCell(2));
                            string Code = ValidateText(sheet.GetRow(row).GetCell(3));
                            int Lot = Convert.ToInt32(sheet.GetRow(row).GetCell(4).NumericCellValue);
                            decimal Quantity = Convert.ToDecimal(sheet.GetRow(row).GetCell(5).NumericCellValue);
                            decimal UnitCost = Convert.ToDecimal(sheet.GetRow(row).GetCell(6).NumericCellValue);
                            string Shelf = ValidateText(sheet.GetRow(row).GetCell(7));
                            DateTime ExpirationDate = sheet.GetRow(row).GetCell(8).DateCellValue;
                            string NoSerie = ValidateText(sheet.GetRow(row).GetCell(9));

                            if (!string.IsNullOrEmpty(NoSerie))
                            {
                                if (noSerieSet.Contains(NoSerie))
                                {
                                    ModelState.AddModelError("", string.Format("CI, index => {0}, EL No.Serie está duplicado", Index));
                                    //continue;
                                }
                                else
                                {
                                    noSerieSet.Add(NoSerie);
                                }
                            }
                            DateTime? ExpirationDateValue = null;
                            string DateToValidate = ExpirationDate.Date.ToString();
                            if (DateToValidate == "01/01/0001 12:00:00 a. m.")
                                ExpirationDateValue = null;
                            else
                                ExpirationDateValue = ExpirationDate;
                             
                            Model.Article Article = _ArticlelRepository.GetSingle(a => a.Code == Code && a.Cat_CompanyId_FK == CurrentCompanyId);
                            Model.Warehouse WarehouseModel = new Warehouse();
                            List<Model.Warehouse_LotItem> lotItems = new List<Warehouse_LotItem>();
                            if (!string.IsNullOrEmpty(CodeW))
                            {
                                if (CodeW.Length == 1)
                                    CodeW = "00" + CodeW;
                                 
                                if (CodeW.Length < 3)
                                    CodeW = "0" + CodeW; 
                            }
                            if (CodeW!=null && CodeW != "")
                               WarehouseModel = _WarehouseRepository.GetSingle(a => a.Code == CodeW && a.Cat_CompanyId_FK == CurrentCompanyId);
                            else
                                WarehouseModel = _WarehouseRepository.GetSingle(a => a.Id == Warehouse && a.Cat_CompanyId_FK == CurrentCompanyId);
                            
                            if (Article == null)
                                ModelState.AddModelError("", "Index: " + Index + ", Error: " + Resource.CodeDontExists);
                            if (WarehouseModel == null)
                                ModelState.AddModelError("", "Index: " + Index + ", Error: No se encontro el código de almacen");
                            else
                            {

                                  lotItems = _Warehouse_LotItemRepository.FindBy(
                                                 a => a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == Article.Id &&
                                                 (NoSerie == "" || a.NoSerie.Contains(NoSerie)) &&
                                                 a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CurrentCompanyId &&
                                                 a.Finished == false &&  
                                                 //a.Warehouse_Lot.Lot == Lot &&
                                                 a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseModel.Id
                                                 ).Include(a => a.Warehouse_Lot.WarehouseItem.Article).ToList();

                                if (lotItems == null || lotItems.Count() == 0)
                                    ModelState.AddModelError("", "Index: " + Index + ", Error: No se encontro el stock del articulo en el almacen");
                                else
                                    UnitCost = lotItems.FirstOrDefault().Warehouse_Lot.UnitCost;
                            } 
                              if (Quantity == 0)
                                ModelState.AddModelError("", "Index: " + Index + ", Error: " + Resource.QuantityGreatherThanZero);


                            lst_dataCI.Add(new CI_InventoryVM()
                            {
                                Index = int.Parse(Index.ToString()),
                                Warehouse = WarehouseModel,
                                Article = Article,
                                Lot = Lot,
                                Quantity = Quantity,
                                UnitCost = UnitCost,
                                Shelf = Shelf,
                                ExpirationDate = ExpirationDateValue,
                                NoSerie = NoSerie,
                                LotItem= lotItems
                            });

                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Index: " + Index + ", Error: " + e.Message);
                    }
                }
            }

            if (ModelState.IsValid)
            { 
                using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(1, 0, 0)))
                {
                    foreach (var item_CI in lst_dataCI.AsParallel())
                    {
                        try
                        {
                            bool Sum = false;
                            decimal Movement = item_CI.Quantity;
                            decimal RemainingMovement = 0;

                            foreach (var LotAdjust in item_CI.LotItem)
                            {

                                decimal CurrentMovement = 0, NewCurrentQuantity = 0; ;
                                int Folio = _AdjustRepository.NextFolio(_CompanyRepository, CurrentCompanyId);
                                decimal AverageCost = LotAdjust.Warehouse_Lot.WarehouseItem.Article.AverageCost;

                                if (!Sum)
                                {
                                    if (RemainingMovement > 0)
                                    {
                                        Movement = RemainingMovement;
                                        RemainingMovement = 0;
                                    }

                                    decimal RestanteTentativo = (Movement - LotAdjust.CurrentQuantity);
                                    if (RestanteTentativo <= 0)
                                    {

                                        CurrentMovement = Movement;
                                        RemainingMovement = 0;
                                    }
                                    else
                                    {
                                        CurrentMovement = Movement - RestanteTentativo;
                                        RemainingMovement = RestanteTentativo;

                                    }

                                    NewCurrentQuantity = LotAdjust.CurrentQuantity - CurrentMovement;

                                }
                                else
                                {
                                    CurrentMovement = Movement;
                                    NewCurrentQuantity = LotAdjust.CurrentQuantity + CurrentMovement;
                                    RemainingMovement = 0;
                                }
                                Adjust NewAdjust = new Adjust();
                                NewAdjust.AddAdjust(Folio, LotAdjust, true, AverageCost, NewCurrentQuantity, CurrentCompanyId, CurrentUserId);
                                if (Date != null)
                                    NewAdjust.Created_Date = Date.Value;
                                _AdjustRepository.Add(NewAdjust);

                                _unitOfWork.Commit();

                                #region Warehouse_Historical

                                Warehouse_Historical NewHistorical = new Warehouse_Historical();
                                NewHistorical.AddWarehouseHistorical(LotAdjust, 4, NewAdjust.Id, LotAdjust.CurrentQuantity, CurrentMovement, Sum, CurrentUserId, NewAdjust.Folio, LotAdjust.Warehouse_Lot.WarehouseItem.Quantity, AverageCost, AverageCost);
                                if(Date!=null)
                                NewHistorical.Created_Date = Date.Value;
                                _Warehouse_HistoricalRepository.Add(NewHistorical);

                                #endregion

                                #region Update LotItem and WarehouseItem

                                var WarehouseItem = LotAdjust.Warehouse_Lot.WarehouseItem;
                                if (Sum)
                                    WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity + CurrentMovement, CurrentUserId);
                                else
                                    WarehouseItem.ChangeQuantityWarehouseItem(WarehouseItem.Quantity - CurrentMovement, CurrentUserId);


                                LotAdjust.UpdateWarehouseLotItemValue(NewCurrentQuantity, CurrentUserId);

                                _unitOfWork.Commit();

                                #endregion

                                #region Policy

                                bool Indirect = LotAdjust.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(a => a.Sys_TypeProductId_FK == 5);
                                if (!Indirect)
                                {
                                    int ERPOperation = 320;
                                    _IPolicyService.CreatePolicy(ERPOperation, NewAdjust.Id, CurrentCompanyId);
                                }
                                #endregion

                                _unitOfWork.Commit();



                                if (Sum || RemainingMovement == 0)
                                    break;
                            }

                        }
                        catch (Exception ex)
                        {

                            ModelState.AddModelError("", "Index: " + item_CI.Index + ", Error: " + ex.Message);
                        }

                    } 
                    scope.Complete();
                    ViewBag.Success = true; 
                }

            } 
            ViewBag.Warehouse = _IComboBox.GetWarehouse(CurrentCompanyId, true);

            return View();
        }
     
        //Item
        public ActionResult CIArticles()
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/CIArticles";
            //ViewBag.ActionMenuOperation = "Write";
            ViewBag.Init = true;
            ViewBag.Success = false;
            ViewBag.Title = Resource.InitialCharge + " " + Resource.Articles;

            ViewBag.Action = "CIArticles";
            return View();
        }


        private static ISheet GetSheetByNames(IWorkbook workbook, params string[] possibleNames)
        {
            for (int i = 0; i < workbook.NumberOfSheets; i++)
            {
                var sheet = workbook.GetSheetAt(i);
                if (possibleNames.Any(name =>
                    string.Equals(sheet.SheetName, name, StringComparison.OrdinalIgnoreCase)))
                {
                    return sheet;
                }
            }

            return null;
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CIArticles(HttpPostedFileBase uploadFile)
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/Item";
            ViewBag.Init = false;
            ViewBag.Action = "CIArticles";
            try
            {
                ViewBag.Success = false;
                string FileExtension = "";
                if (uploadFile == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(uploadFile.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }
                List<ArticleVM> List_Article = new List<ArticleVM>();
                List<ArticleAgreementVM> List_Provider = new List<ArticleAgreementVM>();
                List<ArticlePriceVM> List_Price = new List<ArticlePriceVM>();


                ISheet sheet_Class;
                ISheet sheet_TypeArticle;
                ISheet sheet_Group1;
                ISheet sheet_Group2;
                ISheet sheet_Group3;
                ISheet sheet_TercerGroup;
                ISheet sheet_Specifications;
                ISheet sheet_Brand;
                ISheet sheet_Article;
                ISheet sheet_Proveedores;
                ISheet sheet_ListaPrecios;
                ISheet sheet_Classification1;
                ISheet sheet_Classification2;
                ISheet sheet_Classification3;
                ISheet sheet_Classification4;
                ISheet sheet_Classification5;
                ISheet sheet_Classification6;
                ISheet sheet_Classification7;
                ISheet sheet_Classification8;
                ISheet sheet_Classification9;
                ISheet sheet_Classification10;
                ISheet sheet_Classification11;
                ISheet sheet_Classification12;
                ISheet sheet_Classification13;
                ISheet sheet_Classification14;
                ISheet sheet_Classification15;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(uploadFile.InputStream);
                    sheet_Class = GetSheetByNames(hssfwb, "Clases", "Classes");
                    sheet_TypeArticle = GetSheetByNames(hssfwb, "Tipos_articulo", "Article_Types"); //hssfwb.GetSheet("Tipos_articulo");
                    sheet_Group1 = GetSheetByNames(hssfwb, "Grupo1", "Groups"); //hssfwb.GetSheet("Grupo1");
                    sheet_Group2 = GetSheetByNames(hssfwb, "Grupo2", "Subgroups"); //hssfwb.GetSheet("Grupo2");
                    sheet_Group3 = GetSheetByNames(hssfwb, "Grupo3", "Thirdgroup"); // hssfwb.GetSheet("Grupo3");
                    sheet_TercerGroup = hssfwb.GetSheet("TercerGrupo");
                    sheet_Specifications = GetSheetByNames(hssfwb, "Especificacion", "Specification");  //hssfwb.GetSheet("Especificacion");
                    sheet_Brand = GetSheetByNames(hssfwb, "Marca", "Brand");// hssfwb.GetSheet("Marca");
                    sheet_Article = GetSheetByNames(hssfwb, "Articulo", "Article");// hssfwb.GetSheet("Articulo");
                    sheet_Proveedores = GetSheetByNames(hssfwb, "Convenios", "Agreement");//  hssfwb.GetSheet("Convenios");
                    sheet_ListaPrecios = GetSheetByNames(hssfwb, "Lista_precios", "List_Prices");//  hssfwb.GetSheet("Lista_precios");
                    sheet_Classification1 = hssfwb.GetSheet("Clasif1");
                    sheet_Classification2 = hssfwb.GetSheet("Clasif2");
                    sheet_Classification3 = hssfwb.GetSheet("Clasif3");
                    sheet_Classification4 = hssfwb.GetSheet("Clasif4");
                    sheet_Classification5 = hssfwb.GetSheet("Clasif5");
                    sheet_Classification6 = hssfwb.GetSheet("Clasif6");
                    sheet_Classification7 = hssfwb.GetSheet("Clasif7");
                    sheet_Classification8 = hssfwb.GetSheet("Clasif8");
                    sheet_Classification9 = hssfwb.GetSheet("Clasif9");
                    sheet_Classification10 = hssfwb.GetSheet("Clasif10");
                    sheet_Classification11 = hssfwb.GetSheet("Clasif11");
                    sheet_Classification12 = hssfwb.GetSheet("Clasif12");
                    sheet_Classification13 = hssfwb.GetSheet("Clasif13");
                    sheet_Classification14 = hssfwb.GetSheet("Clasif14");
                    sheet_Classification15 = hssfwb.GetSheet("Clasif15");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(uploadFile.InputStream);
                    sheet_Class = GetSheetByNames(hssfwb, "Clases", "Classes");
                    sheet_TypeArticle = GetSheetByNames(hssfwb, "Tipos_articulo", "Article_Types"); //hssfwb.GetSheet("Tipos_articulo");
                    sheet_Group1 = GetSheetByNames(hssfwb, "Grupo1", "Groups"); //hssfwb.GetSheet("Grupo1");
                    sheet_Group2 = GetSheetByNames(hssfwb, "Grupo2", "Subgroups"); //hssfwb.GetSheet("Grupo2");
                    sheet_Group3 = GetSheetByNames(hssfwb, "Grupo3", "Thirdgroup"); //hssfwb.GetSheet("Grupo3");
                    sheet_TercerGroup = hssfwb.GetSheet("TercerGrupo");
                    sheet_Specifications = GetSheetByNames(hssfwb, "Especificacion", "Specification");  //hssfwb.GetSheet("Especificacion");
                    sheet_Brand = GetSheetByNames(hssfwb, "Marca", "Brand");// hssfwb.GetSheet("Marca");
                    sheet_Article = GetSheetByNames(hssfwb, "Articulo", "Article");// hssfwb.GetSheet("Articulo");
                    sheet_Proveedores = GetSheetByNames(hssfwb, "Convenios", "Agreement");//  hssfwb.GetSheet("Convenios");
                    sheet_ListaPrecios = GetSheetByNames(hssfwb, "Lista_precios", "List_Prices");//  hssfwb.GetSheet("Lista_precios");
                    sheet_Classification1 = hssfwb.GetSheet("Clasif1");
                    sheet_Classification2 = hssfwb.GetSheet("Clasif2");
                    sheet_Classification3 = hssfwb.GetSheet("Clasif3");
                    sheet_Classification4 = hssfwb.GetSheet("Clasif4");
                    sheet_Classification5 = hssfwb.GetSheet("Clasif5");
                    sheet_Classification6 = hssfwb.GetSheet("Clasif6");
                    sheet_Classification7 = hssfwb.GetSheet("Clasif7");
                    sheet_Classification8 = hssfwb.GetSheet("Clasif8");
                    sheet_Classification9 = hssfwb.GetSheet("Clasif9");
                    sheet_Classification10 = hssfwb.GetSheet("Clasif10");
                    sheet_Classification11 = hssfwb.GetSheet("Clasif11");
                    sheet_Classification12 = hssfwb.GetSheet("Clasif12");
                    sheet_Classification13 = hssfwb.GetSheet("Clasif13");
                    sheet_Classification14 = hssfwb.GetSheet("Clasif14");
                    sheet_Classification15 = hssfwb.GetSheet("Clasif15");
                }




                #region Class Article
                List<GenericCatalogVM> List_ArticleCLass = new List<GenericCatalogVM>();
                if (sheet_Class != null)
                    for (int ArticleCLass_row = 1; ArticleCLass_row < sheet_Class.LastRowNum + 1; ArticleCLass_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Class.GetRow(ArticleCLass_row) != null)
                            {


                                string Index_txt = ValidateText(sheet_Class.GetRow(ArticleCLass_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);
                                string _Code = ValidateText(sheet_Class.GetRow(ArticleCLass_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Class.GetRow(ArticleCLass_row).GetCell(2));
                                string _Description = ValidateText(sheet_Class.GetRow(ArticleCLass_row).GetCell(3));

                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };

                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clase-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);


                                List_ArticleCLass.Add(Verify);
                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clase-> Index:: " + _Index + ", " + e.Message);
                        }


                    }




                #endregion

                #region TypeArticle

                List<GenericCatalogVM> List_TypeArticle = new List<GenericCatalogVM>();
                if (sheet_TypeArticle != null)
                    for (int TypeArticle_Row = 1; TypeArticle_Row < sheet_TypeArticle.LastRowNum + 1; TypeArticle_Row++)
                    {
                        int _Index = 0;
                        string _Description = "";
                        try
                        {
                            if (sheet_TypeArticle.GetRow(TypeArticle_Row) != null)
                            {


                                string Index_txt = ValidateText(sheet_TypeArticle.GetRow(TypeArticle_Row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_TypeArticle.GetRow(TypeArticle_Row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;

                                string _Name = ValidateText(sheet_TypeArticle.GetRow(TypeArticle_Row).GetCell(2));
                                _Description = ValidateText(sheet_TypeArticle.GetRow(TypeArticle_Row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true,

                                };

                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Tipos_Articulo-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_TypeArticle.Add(Verify);
                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Tipos_Articulo-> Index: " + _Index + ", " + e.Message);
                        }

                    }



                #endregion

                #region Gruop
                List<ArticleGroupVM> List_Group = new List<ArticleGroupVM>();
                if (sheet_Group1 != null)
                    for (int Groups_row = 1; Groups_row < sheet_Group1.LastRowNum + 1; Groups_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Group1.GetRow(Groups_row) != null)
                            {


                                string Index_txt = ValidateText(sheet_Group1.GetRow(Groups_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);



                                string _Code = ValidateText(sheet_Group1.GetRow(Groups_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Group1.GetRow(Groups_row).GetCell(2));
                                string _Description = ValidateText(sheet_Group1.GetRow(Groups_row).GetCell(3));


                                ArticleGroupVM Verify = new ArticleGroupVM()
                            {
                                Index = _Index,
                                Code = _Code,
                                Name = _Name,
                                Description = _Description,
                                Active = true,
                                 SuggestPriceOnRequest=false,
                            };



                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();




                                ArticleGroupVMValidator Validator = new ArticleGroupVMValidator(true);
                            var Result = Validator.Validate(Verify);


                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Grupo-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Group.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Grupo-> Index: " + _Index + ", " + e.Message);
                        }

                    }



                #endregion

                #region SubGrupo
                List<SubGroupVM> List_SubGroup = new List<SubGroupVM>();
                if (sheet_Group2 != null)
                    for (int SubGroups_Row = 1; SubGroups_Row < sheet_Group2.LastRowNum + 1; SubGroups_Row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Group2.GetRow(SubGroups_Row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Group2.GetRow(SubGroups_Row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Group2.GetRow(SubGroups_Row).GetCell(2));
                                if (_Code == null || _Code == "")
                                    break;
                                string _GroupCode = ValidateText(sheet_Group2.GetRow(SubGroups_Row).GetCell(1));
                                string _Name = ValidateText(sheet_Group2.GetRow(SubGroups_Row).GetCell(3));

                                string _Description = ValidateText(sheet_Group2.GetRow(SubGroups_Row).GetCell(4));




                                SubGroupVM Verify = new SubGroupVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Group = _GroupCode,
                                    Description = _Description,
                                    Active = true
                                };

                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "SubGrupo-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_SubGroup.Add(Verify);
                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "SubGrupo-> Index:: " + _Index + ", " + e.Message);
                        }

                    }


                #endregion

                #region TercerGrupo

                List<ThirdGroupVM> List_ThirdGroup = new List<ThirdGroupVM>();
                if (sheet_Group3!=null)
                {
                    for (int ThirdGroup_Row = 1; ThirdGroup_Row < sheet_Group3.LastRowNum+1; ThirdGroup_Row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Group3.GetRow(ThirdGroup_Row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Group3.GetRow(ThirdGroup_Row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;
                                _Index = Convert.ToInt32(Index_txt);

                                string _Code = ValidateText(sheet_Group3.GetRow(ThirdGroup_Row).GetCell(2));
                                if (_Code == null || _Code == "")
                                    break;
                                string _GroupCode = ValidateText(sheet_Group3.GetRow(ThirdGroup_Row).GetCell(1));
                                string _Name = ValidateText(sheet_Group3.GetRow(ThirdGroup_Row).GetCell(3));

                                string _Description = ValidateText(sheet_Group3.GetRow(ThirdGroup_Row).GetCell(4));

                                ThirdGroupVM Verify = new ThirdGroupVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    SubGroup = _GroupCode,
                                    Description = _Description,
                                    Active = true,
                                    Auditoria=false,
                                    Result=false,
                                    PreInventory=false
                                };

                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "TercerGrupo-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_ThirdGroup.Add(Verify);


                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "SubGrupo-> Index:: " + _Index + ", " + e.Message);
                        }
                    }
                }


                #endregion


                //#region TercerGrupo
                //List<ThirdGroupVM> List_ThirdGroup = new List<ThirdGroupVM>();
                //if (sheet_TercerGroup != null)
                //    for (int ThirdGroups_Row = 1; ThirdGroups_Row < sheet_TercerGroup.LastRowNum + 1; ThirdGroups_Row++)
                //    {
                //        int _Index = 0;
                //        try
                //        {
                //            if (sheet_TercerGroup.GetRow(ThirdGroups_Row) != null)
                //            {
                //                string Index_txt = ValidateText(sheet_TercerGroup.GetRow(ThirdGroups_Row).GetCell(0));
                //                if (Index_txt == "" || Index_txt == null)
                //                    break;

                //                _Index = Convert.ToInt32(Index_txt);


                //                string _Code = ValidateText(sheet_TercerGroup.GetRow(ThirdGroups_Row).GetCell(2));
                //                if (_Code == null || _Code == "")
                //                    break;
                //                string _GroupCode = ValidateText(sheet_TercerGroup.GetRow(ThirdGroups_Row).GetCell(1));
                //                string _Name = ValidateText(sheet_TercerGroup.GetRow(ThirdGroups_Row).GetCell(3));

                //                string _Description = ValidateText(sheet_TercerGroup.GetRow(ThirdGroups_Row).GetCell(4));




                //                ThirdGroupVM Verify = new ThirdGroupVM()
                //                {
                //                    Index = _Index,
                //                    Code = _Code,
                //                    Name = _Name,
                //                    SubGroup = _GroupCode,
                //                    Description = _Description,
                //                    Active = true
                //                };

                //                var Utility = Verify.GetNames();
                //                var GetNow = Verify.GetType().GetProperties();

                //                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                //                var Result = Validator.Validate(Verify);

                //                foreach (var item in Result.Errors)
                //                    ModelState.AddModelError("", "Tercer Grupo-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                //                List_ThirdGroup.Add(Verify);
                //            }
                //        }
                //        catch (Exception e)
                //        {
                //            ModelState.AddModelError("", "Tercer Grupo-> Index:: " + _Index + ", " + e.Message);
                //        }

                //    }

                //#endregion

                #region Specification
                List<GenericCatalogVM> List_Specification = new List<GenericCatalogVM>();
                if (sheet_Specifications != null)
                    for (int Specifications_Row = 1; Specifications_Row < sheet_Specifications.LastRowNum + 1; Specifications_Row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Specifications.GetRow(Specifications_Row) == null)
                                continue;




                            string Index_txt = ValidateText(sheet_Specifications.GetRow(Specifications_Row).GetCell(0));
                            if (Index_txt == "" || Index_txt == null)
                                break;

                            _Index = Convert.ToInt32(Index_txt);


                            string _Code = ValidateText(sheet_Specifications.GetRow(Specifications_Row).GetCell(1));
                            if (_Code == null || _Code == "")
                                break;
                            string _Name = ValidateText(sheet_Specifications.GetRow(Specifications_Row).GetCell(2));
                            string _Description = ValidateText(sheet_Specifications.GetRow(Specifications_Row).GetCell(3));



                            GenericCatalogVM Verify = new GenericCatalogVM()
                            {
                                Index = _Index,
                                Code = _Code,
                                Name = _Name,
                                Description = _Description,
                                Active = true
                            };

                            var Utility = Verify.GetNames();
                            var GetNow = Verify.GetType().GetProperties();

                            GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Especificacion-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_Specification.Add(Verify);


                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Especificacion-> Index: " + _Index + ", " + e.Message);
                        }

                    }


                #endregion

                #region Brand
                List<BrandVM> List_brand = new List<BrandVM>();

                if (sheet_Brand != null)
                    for (int Brand_row = 1; Brand_row < sheet_Brand.LastRowNum + 1; Brand_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Brand.GetRow(Brand_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Brand.GetRow(Brand_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Brand.GetRow(Brand_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Brand.GetRow(Brand_row).GetCell(2));
                                string _Description = ValidateText(sheet_Brand.GetRow(Brand_row).GetCell(3));


                                BrandVM Verify = new BrandVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                BrandVMValidator Validator = new BrandVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Marca-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_brand.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Marca-> Index: " + _Index + ", " + e.Message);
                        }


                    }


                #endregion

                #region Classification1
                List<GenericCatalogVM> List_Classification1 = new List<GenericCatalogVM>();

                if (sheet_Classification1 != null)
                    for (int Classification1_row = 1; Classification1_row < sheet_Classification1.LastRowNum + 1; Classification1_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification1.GetRow(Classification1_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification1.GetRow(Classification1_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification1.GetRow(Classification1_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification1.GetRow(Classification1_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification1.GetRow(Classification1_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 1-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification1.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 1-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification2
                List<GenericCatalogVM> List_Classification2 = new List<GenericCatalogVM>();

                if (sheet_Classification2 != null)
                    for (int Classification2_row = 1; Classification2_row < sheet_Classification2.LastRowNum + 1; Classification2_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification2.GetRow(Classification2_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification2.GetRow(Classification2_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification2.GetRow(Classification2_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification2.GetRow(Classification2_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification2.GetRow(Classification2_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 2-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification2.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 2-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification3
                List<GenericCatalogVM> List_Classification3 = new List<GenericCatalogVM>();

                if (sheet_Classification3 != null)
                    for (int Classification3_row = 1; Classification3_row < sheet_Classification3.LastRowNum + 1; Classification3_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification3.GetRow(Classification3_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification3.GetRow(Classification3_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification3.GetRow(Classification3_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification3.GetRow(Classification3_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification3.GetRow(Classification3_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 3-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification3.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 3-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification4
                List<GenericCatalogVM> List_Classification4 = new List<GenericCatalogVM>();

                if (sheet_Classification4 != null)
                    for (int Classification4_row = 1; Classification4_row < sheet_Classification4.LastRowNum + 1; Classification4_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification4.GetRow(Classification4_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification4.GetRow(Classification4_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification4.GetRow(Classification4_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification4.GetRow(Classification4_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification4.GetRow(Classification4_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 4-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification4.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 4-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification5
                List<GenericCatalogVM> List_Classification5 = new List<GenericCatalogVM>();

                if (sheet_Classification5 != null)
                    for (int Classification5_row = 1; Classification5_row < sheet_Classification5.LastRowNum + 1; Classification5_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification5.GetRow(Classification5_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification5.GetRow(Classification5_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification5.GetRow(Classification5_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification5.GetRow(Classification5_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification5.GetRow(Classification5_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 5-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification5.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 5-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification6
                List<GenericCatalogVM> List_Classification6 = new List<GenericCatalogVM>();

                if (sheet_Classification6 != null)
                    for (int Classification6_row = 1; Classification6_row < sheet_Classification6.LastRowNum + 1; Classification6_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification6.GetRow(Classification6_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification6.GetRow(Classification6_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification6.GetRow(Classification6_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification6.GetRow(Classification6_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification6.GetRow(Classification6_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 6-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification6.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 6-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification7
                List<GenericCatalogVM> List_Classification7 = new List<GenericCatalogVM>();

                if (sheet_Classification7 != null)
                    for (int Classification7_row = 1; Classification7_row < sheet_Classification7.LastRowNum + 1; Classification7_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification7.GetRow(Classification7_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification7.GetRow(Classification7_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification7.GetRow(Classification7_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification7.GetRow(Classification7_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification7.GetRow(Classification7_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 7-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification7.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 7-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification8
                List<GenericCatalogVM> List_Classification8 = new List<GenericCatalogVM>();

                if (sheet_Classification8 != null)
                    for (int Classification8_row = 1; Classification8_row < sheet_Classification8.LastRowNum + 1; Classification8_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification8.GetRow(Classification8_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification8.GetRow(Classification8_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification8.GetRow(Classification8_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification8.GetRow(Classification8_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification8.GetRow(Classification8_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 8-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification8.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 8-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification9
                List<GenericCatalogVM> List_Classification9 = new List<GenericCatalogVM>();

                if (sheet_Classification9 != null)
                    for (int Classification9_row = 1; Classification9_row < sheet_Classification9.LastRowNum + 1; Classification9_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification9.GetRow(Classification9_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification9.GetRow(Classification9_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification9.GetRow(Classification9_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification9.GetRow(Classification9_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification9.GetRow(Classification9_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 9-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification9.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 9-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification10
                List<GenericCatalogVM> List_Classification10 = new List<GenericCatalogVM>();

                if (sheet_Classification10 != null)
                    for (int Classification10_row = 1; Classification10_row < sheet_Classification10.LastRowNum + 1; Classification10_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification10.GetRow(Classification10_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification10.GetRow(Classification10_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification10.GetRow(Classification10_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification10.GetRow(Classification10_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification10.GetRow(Classification10_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 10-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification10.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 10-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification11
                List<GenericCatalogVM> List_Classification11 = new List<GenericCatalogVM>();

                if (sheet_Classification11 != null)
                    for (int Classification11_row = 1; Classification11_row < sheet_Classification11.LastRowNum + 1; Classification11_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification11.GetRow(Classification11_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification11.GetRow(Classification11_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification11.GetRow(Classification11_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification11.GetRow(Classification11_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification11.GetRow(Classification11_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 11-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification11.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 11-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification12
                List<GenericCatalogVM> List_Classification12 = new List<GenericCatalogVM>();

                if (sheet_Classification12 != null)
                    for (int Classification12_row = 1; Classification12_row < sheet_Classification12.LastRowNum + 1; Classification12_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification12.GetRow(Classification12_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification12.GetRow(Classification12_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification12.GetRow(Classification12_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification12.GetRow(Classification12_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification12.GetRow(Classification12_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 12-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification12.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 12-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification13
                List<GenericCatalogVM> List_Classification13 = new List<GenericCatalogVM>();

                if (sheet_Classification13 != null)
                    for (int Classification13_row = 1; Classification13_row < sheet_Classification13.LastRowNum + 1; Classification13_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification13.GetRow(Classification13_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification13.GetRow(Classification13_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification13.GetRow(Classification13_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification13.GetRow(Classification13_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification13.GetRow(Classification13_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 13-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification13.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 13-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification14
                List<GenericCatalogVM> List_Classification14 = new List<GenericCatalogVM>();

                if (sheet_Classification14 != null)
                    for (int Classification14_row = 1; Classification14_row < sheet_Classification14.LastRowNum + 1; Classification14_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification14.GetRow(Classification14_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification14.GetRow(Classification14_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification14.GetRow(Classification14_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification14.GetRow(Classification14_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification14.GetRow(Classification14_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 14-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification14.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 14-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification15
                List<GenericCatalogVM> List_Classification15 = new List<GenericCatalogVM>();

                if (sheet_Classification15 != null)
                    for (int Classification15_row = 1; Classification15_row < sheet_Classification15.LastRowNum + 1; Classification15_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification15.GetRow(Classification15_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification15.GetRow(Classification15_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification15.GetRow(Classification15_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification15.GetRow(Classification15_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification15.GetRow(Classification15_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 15-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification15.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 15-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Provider
                List<ArticleAgreementVM> VerifyProviders = new List<ArticleAgreementVM>();
                if (sheet_Proveedores != null)
                    for (int row = 3; row < sheet_Proveedores.LastRowNum + 1; row++)
                    {
                        string ArticleCode = "";
                        int Index = 0;
                        try
                        {
                            if (sheet_Proveedores.GetRow(row) != null)
                            {


                                string Index_txt = ValidateText(sheet_Proveedores.GetRow(row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                Index = Convert.ToInt32(Index_txt);

                                ArticleCode = ValidateText(sheet_Proveedores.GetRow(row).GetCell(1));
                                if (ArticleCode == null || ArticleCode == "")
                                    break;

                                string _Provider = ValidateText(sheet_Proveedores.GetRow(row).GetCell(2));
                                string _Currency = ValidateText(sheet_Proveedores.GetRow(row).GetCell(3));
                                decimal _UnitCost = Convert.ToDecimal(sheet_Proveedores.GetRow(row).GetCell(4).NumericCellValue);
                                int _Expires = Convert.ToInt32(sheet_Proveedores.GetRow(row).GetCell(5).NumericCellValue);
                                DateTime _StartDate = sheet_Proveedores.GetRow(row).GetCell(6).DateCellValue;
                                DateTime _EndDate = sheet_Proveedores.GetRow(row).GetCell(7).DateCellValue;
                                int _Active = Convert.ToInt32(sheet_Proveedores.GetRow(row).GetCell(8).NumericCellValue);

                                var ProviderName = _ProviderRepository.GetSingle(a => a.Code == _Provider && a.Cat_CompanyId_FK == CurrentCompanyId);
                                var CurrencyName = _CurrencyRepository.GetSingle(a => a.Code == _Currency);

                                ArticleAgreementVM Verify = new ArticleAgreementVM()
                                {
                                    Index = Index,
                                    Code = _Provider,
                                    ArticleCode = ArticleCode,
                                    ProviderId = ProviderName?.Id,
                                    CurrencyId = CurrencyName?.Id,
                                    Cost = _UnitCost,
                                    Expire = _Expires == 1 ? true : false,
                                    StartDate = _StartDate,
                                    EndDate = _EndDate,
                                    Active = _Active == 1 ? true : false
                                };

                                var Utility = Verify.GetUtility();
                                var GetNow = Verify.GetType().GetProperties();

                                ArticleAgreementVMValidator Validator = new ArticleAgreementVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Convenios ->Index " + Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Provider.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Convenios-> Index " + Index + ": " + e.Message);
                        }
                    }
                #endregion

                #region PriceList
                if (sheet_ListaPrecios != null)
                    for (int row = 3; row < sheet_ListaPrecios.LastRowNum + 1; row++)
                    {
                        string ArticleCode = "";
                        int Index = 0;
                        try
                        {
                            if (sheet_ListaPrecios.GetRow(row) != null)
                            {
                                string Index_txt = ValidateText(sheet_ListaPrecios.GetRow(row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                Index = Convert.ToInt32(Index_txt);


                                ArticleCode = ValidateText(sheet_ListaPrecios.GetRow(row).GetCell(1));
                                if (ArticleCode == null || ArticleCode == "")
                                    break;

                                string _Name = sheet_ListaPrecios.GetRow(row).GetCell(2).StringCellValue;
                                string _Currency = sheet_ListaPrecios.GetRow(row).GetCell(3).StringCellValue;
                                decimal _Price = Convert.ToDecimal(sheet_ListaPrecios.GetRow(row).GetCell(4).NumericCellValue);
                                int _Active = Convert.ToInt32(sheet_ListaPrecios.GetRow(row).GetCell(5).NumericCellValue);

                                var CurrencyName = _CurrencyRepository.GetSingle(a => a.Code == _Currency);

                                ArticlePriceVM Verify = new ArticlePriceVM()
                                {
                                    Id = -1,
                                    ArticleCode = ArticleCode,
                                    Active = _Active == 1 ? true : false,
                                    Name = _Name,
                                    CurrencyId = CurrencyName?.Id,
                                    Price = _Price
                                };

                                var Utility = Verify.GetDataUtilities();
                                var GetNow = Verify.GetType().GetProperties();

                                ArticlePriceVMValidator Validator = new ArticlePriceVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Lista_Precios -> Index " + Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Price.Add(Verify);
                            }
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", "Lista_Precios->Index " + Index + ": " + ex.Message);
                        }
                    }


                #endregion

                //Alta catalogos
                if (ModelState.IsValid)
                {
                    #region Article_Class

                    try
                    {
                        foreach (var item in List_ArticleCLass)
                        {
                            
                            

                            bool Exists = _ClassRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Class AddArticleClass = new Class();
                                AddArticleClass.UpdateArticleClass(item, CurrentUserId, CurrentCompanyId, true);
                                _ClassRepository.Add(AddArticleClass);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                    #endregion

                    #region TypeArticle
                    try
                    {
                        foreach (var item in List_TypeArticle)
                        {
                            
                            if (!_TypeRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any())
                            {
                                Model.Type AddArticleType = new Model.Type();
                                AddArticleType.UpdateArticleType(item, CurrentUserId, CurrentCompanyId, true);
                                _TypeRepository.Add(AddArticleType);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", e.Message);
                    }
                    #endregion

                    #region Gruop
                    try
                    {
                        foreach (var item in List_Group)
                        {
                            bool Exists = _GroupRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Group AddGroup = new Group();
                                AddGroup.UpdateArticleGroup(item, CurrentUserId, CurrentCompanyId, true);

                                _GroupRepository.Add(AddGroup);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region SubGrupo
                    try
                    {
                        foreach (var itemKey in List_SubGroup.GroupBy(a=>a.Group))

                        {
                            var SearchGroup = _GroupRepository.GetSingle(a => a.Code == itemKey.Key && a.Cat_CompanyId_FK == CurrentCompanyId);

                            if (SearchGroup == null)
                            {
                                ModelState.AddModelError("", string.Format("Subgrupos,el grupo especificado: {0}, no fue posible localizarlo en la Base de datos ", itemKey.Key));
                                continue;
                            }

                            
                            foreach (var item in List_SubGroup.Where(a => a.Group == itemKey.Key))
                            {
                            bool Exists = _SubGroupRepository.FindBy(a => a.Code == item.Code && a.Cat_GroupId_FK == SearchGroup.Id).Any();
                            if (!Exists)
                            {
                                SubGroup New_SubGroup = new SubGroup();
                                item.GroupId = SearchGroup?.Id;
                                New_SubGroup.UpdateArticleSubGroup(item, CurrentUserId, CurrentCompanyId, true);
                                _SubGroupRepository.Add(New_SubGroup);
                                _unitOfWork.Commit();
                            }
                            }                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                    #endregion


                    #region Tercer Grupo

                    try
                    {
                        foreach (var itemKey in List_ThirdGroup.GroupBy(a => a.SubGroup))

                        {
                            var SearchGroup = _SubGroupRepository.GetSingle(a => a.Code == itemKey.Key && a.Cat_CompanyId_FK == CurrentCompanyId);

                            if (SearchGroup == null)
                            {
                                ModelState.AddModelError("", string.Format("Tercer Grupo,el grupo especificado: {0}, no fue posible localizarlo en la Base de datos ", itemKey.Key));
                                continue;
                            }


                            foreach (var item in List_ThirdGroup.Where(a => a.SubGroup == itemKey.Key))
                            {
                                bool Exists = _ThirdGroupRepository.FindBy(a => a.Code == item.Code && a.Cat_SubGroupId_FK == SearchGroup.Id).Any();
                                if (!Exists)
                                {
                                    ThirdGroup New_SubGroup = new ThirdGroup();
                                    item.SubGroupId = SearchGroup?.Id;
                                    New_SubGroup.UpdateArticleThirdGroup(item, CurrentUserId, CurrentCompanyId, true);
                                    _ThirdGroupRepository.Add(New_SubGroup);
                                    
                                    _unitOfWork.Commit();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }


                    #endregion

                    #region Specification
                    try
                    {
                        foreach (var item in List_Specification)
                        {
                           

                            if (!_ProductSpecificationRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any())
                            {

                                ProductSpecification New_ProductSpecification = new ProductSpecification
                                {
                                    Code = item.Code,
                                    Name = item.Name,
                                    Description = item.Description,
                                    Active = true,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId,
                                    Cat_CompanyId_FK = CurrentCompanyId
                                };

                                _ProductSpecificationRepository.Add(New_ProductSpecification);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                    #endregion

                    #region Brand
                    try
                    {
                        foreach (var item in List_brand)
                        {
                         
                            bool Exists = _BrandRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Brand New_Brand = new Brand();
                                New_Brand.UpdateBrand(item, CurrentUserId, CurrentCompanyId, true);


                                _BrandRepository.Add(New_Brand);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                    #endregion

                    #region Classification 1
                    try
                    {
                        foreach (var item in List_Classification1)
                        {
                         
                            bool Exists = _Classification1Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_1 newClassification1 = new Classification_1();
                                newClassification1.UpdateClassification1(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification1Repository.Add(newClassification1);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 2
                    try
                    {
                        foreach (var item in List_Classification2)
                        {
                          
                            bool Exists = _Classification2Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_2 newClassification2 = new Classification_2();
                                newClassification2.UpdateClassification2(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification2Repository.Add(newClassification2);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 3
                    try
                    {
                        foreach (var item in List_Classification3)
                        {
                          
                            bool Exists = _Classification3Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_3 newClassification3 = new Classification_3();
                                newClassification3.UpdateClassification3(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification3Repository.Add(newClassification3);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 4
                    try
                    {
                        foreach (var item in List_Classification4)
                        {
                           
                            bool Exists = _Classification4Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_4 newClassification4 = new Classification_4();
                                newClassification4.UpdateClassification4(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification4Repository.Add(newClassification4);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 5
                    try
                    {
                        foreach (var item in List_Classification5)
                        {
                          
                            bool Exists = _Classification5Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_5 newClassification5 = new Classification_5();
                                newClassification5.UpdateClassification5(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification5Repository.Add(newClassification5);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 6
                    try
                    {
                        foreach (var item in List_Classification6)
                        {

                            bool Exists = _Classification6Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_6 newClassification6 = new Classification_6();
                                newClassification6.UpdateClassification6(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification6Repository.Add(newClassification6);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 7
                    try
                    {
                        foreach (var item in List_Classification7)
                        {

                            bool Exists = _Classification7Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_7 newClassification7 = new Classification_7();
                                newClassification7.UpdateClassification7(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification7Repository.Add(newClassification7);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 8
                    try
                    {
                        foreach (var item in List_Classification8)
                        {

                            bool Exists = _Classification8Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_8 newClassification8 = new Classification_8();
                                newClassification8.UpdateClassification8(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification8Repository.Add(newClassification8);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 9
                    try
                    {
                        foreach (var item in List_Classification9)
                        {

                            bool Exists = _Classification9Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_9 newClassification9 = new Classification_9();
                                newClassification9.UpdateClassification9(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification9Repository.Add(newClassification9);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 10
                    try
                    {
                        foreach (var item in List_Classification10)
                        {

                            bool Exists = _Classification10Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_10 newClassification10 = new Classification_10();
                                newClassification10.UpdateClassification10(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification10Repository.Add(newClassification10);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 11
                    try
                    {
                        foreach (var item in List_Classification11)
                        {

                            bool Exists = _Classification11Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_11 newClassification11 = new Classification_11();
                                newClassification11.UpdateClassification11(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification11Repository.Add(newClassification11);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 12
                    try
                    {
                        foreach (var item in List_Classification12)
                        {

                            bool Exists = _Classification12Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_12 newClassification12 = new Classification_12();
                                newClassification12.UpdateClassification12(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification12Repository.Add(newClassification12);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 13
                    try
                    {
                        foreach (var item in List_Classification13)
                        {

                            bool Exists = _Classification13Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_13 newClassification13 = new Classification_13();
                                newClassification13.UpdateClassification13(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification13Repository.Add(newClassification13);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 14
                    try
                    {
                        foreach (var item in List_Classification14)
                        {

                            bool Exists = _Classification14Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_14 newClassification14 = new Classification_14();
                                newClassification14.UpdateClassification14(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification14Repository.Add(newClassification14);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 15
                    try
                    {
                        foreach (var item in List_Classification15)
                        {

                            bool Exists = _Classification15Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_15 newClassification15 = new Classification_15();
                                newClassification15.UpdateClassification15(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification15Repository.Add(newClassification15);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion
                }

                #region Articles
                for (int row = 3; row < sheet_Article.LastRowNum + 1; row++)
                {
                    string _Code = "", _Name = "";
                    int Index = 0;
                    try
                    {
                        if (sheet_Article.GetRow(row) != null)
                        {
                            string Index_txt = ValidateText(sheet_Article.GetRow(row).GetCell(0));
                            if (Index_txt == "" || Index_txt == null)
                                break;

                            Index = Convert.ToInt32(Index_txt);

                            _Code = ValidateText(sheet_Article.GetRow(row).GetCell(1));
                            if (_Code == null || _Code == "")
                                break;
                            _Name = ValidateText(sheet_Article.GetRow(row).GetCell(2));
                            string _NameUS = ValidateText(sheet_Article.GetRow(row).GetCell(3));
                            decimal _AverageCost = Convert.ToDecimal(sheet_Article.GetRow(row).GetCell(4).NumericCellValue);
                            int _Active = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(5).NumericCellValue);
                            string _Description = ValidateText(sheet_Article.GetRow(row).GetCell(6));
                            string _DescriptionUS = ValidateText(sheet_Article.GetRow(row).GetCell(7));
                            string _SATCode = ValidateText(sheet_Article.GetRow(row).GetCell(8));
                            string _SATDescription = ValidateText(sheet_Article.GetRow(row).GetCell(9));
                            int _Inventory = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(10).NumericCellValue);
                            int _Lot = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(11).NumericCellValue);
                            int _Serialize = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(12).NumericCellValue);
                            int _Expires = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(13).NumericCellValue);
                            string _UnitOfMeasure = ValidateText(sheet_Article.GetRow(row).GetCell(14));
                            string _Type = ValidateText(sheet_Article.GetRow(row).GetCell(15));
                            string _Class = ValidateText(sheet_Article.GetRow(row).GetCell(16));
                            string Classification1 = ValidateText(sheet_Article.GetRow(row).GetCell(17));
                            string Classification2 = ValidateText(sheet_Article.GetRow(row).GetCell(18));
                            string Classification3 = ValidateText(sheet_Article.GetRow(row).GetCell(19));
                            string Classification4 = ValidateText(sheet_Article.GetRow(row).GetCell(20));
                            string Classification5 = ValidateText(sheet_Article.GetRow(row).GetCell(21));
                            string Classification6 = ValidateText(sheet_Article.GetRow(row).GetCell(22));
                            string Classification7 = ValidateText(sheet_Article.GetRow(row).GetCell(23));
                            string Classification8 = ValidateText(sheet_Article.GetRow(row).GetCell(24));
                            string Classification9 = ValidateText(sheet_Article.GetRow(row).GetCell(25));
                            string Classification10 = ValidateText(sheet_Article.GetRow(row).GetCell(26));
                            string Classification11 = ValidateText(sheet_Article.GetRow(row).GetCell(27));
                            string Classification12 = ValidateText(sheet_Article.GetRow(row).GetCell(28));
                            string Classification13 = ValidateText(sheet_Article.GetRow(row).GetCell(29));
                            string Classification14 = ValidateText(sheet_Article.GetRow(row).GetCell(30));
                            string Classification15 = ValidateText(sheet_Article.GetRow(row).GetCell(31));
                            string _Group = ValidateText(sheet_Article.GetRow(row).GetCell(32));
                            string _SubGroup = ValidateText(sheet_Article.GetRow(row).GetCell(33));
                            string _ThirdGroup = ValidateText(sheet_Article.GetRow(row).GetCell(34));
                            string _ProductType = ValidateText(sheet_Article.GetRow(row).GetCell(35));


                            string _ProductSpecification = ValidateText(sheet_Article.GetRow(row).GetCell(36));
                            string _Warehouse = ValidateText(sheet_Article.GetRow(row).GetCell(37));

                            string TarifFraction = ValidateText(sheet_Article.GetRow(row).GetCell(38));
                            string SATCustomsUM_Id = ValidateText(sheet_Article.GetRow(row).GetCell(39));
                            string UM_Equivalent = ValidateText(sheet_Article.GetRow(row).GetCell(40));
                            decimal? StandartMeasurement = null;

                            if (!string.IsNullOrEmpty(UM_Equivalent))
                                StandartMeasurement = decimal.Parse(UM_Equivalent);

                            string Brand = ValidateText(sheet_Article.GetRow(row).GetCell(41));
                            int IsAsset = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(42) == null ? 0.00 : sheet_Article.GetRow(row).GetCell(42).NumericCellValue);
                            string Acount = ValidateText(sheet_Article.GetRow(row).GetCell(43));
                            string UPC = ValidateText(sheet_Article.GetRow(row).GetCell(44));
                            string _Gift = ValidateText(sheet_Article.GetRow(row).GetCell(45));
                            bool Gift = false;

                            if (!string.IsNullOrEmpty(_Gift))
                                Gift = int.Parse(_Gift) == 1;


                            string ExtraInput1 = ValidateText(sheet_Article.GetRow(row).GetCell(46));
                            string ExtraInput2 = ValidateText(sheet_Article.GetRow(row).GetCell(47));

                            int ArtForBox = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(48) == null ? 0 : sheet_Article.GetRow(row).GetCell(48).NumericCellValue);
                            decimal Volume = Convert.ToDecimal(sheet_Article.GetRow(row).GetCell(49) == null ? 0.00 : sheet_Article.GetRow(row).GetCell(49).NumericCellValue);
                            decimal Weight = Convert.ToDecimal(sheet_Article.GetRow(row).GetCell(50) == null ? 0.00 : sheet_Article.GetRow(row).GetCell(50).NumericCellValue);
                            string ConditionWarehouse = ValidateText(sheet_Article.GetRow(row).GetCell(51));
                            string _LotProvider = ValidateText(sheet_Article.GetRow(row).GetCell(52));
                            bool LotProvider = false;
                            if (!string.IsNullOrEmpty(_LotProvider))
                                LotProvider = int.Parse(_LotProvider) == 1;
                            string _Packaging = ValidateText(sheet_Article.GetRow(row).GetCell(53));
                            int _expirationDay = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(54) == null ? 0 : sheet_Article.GetRow(row).GetCell(54).NumericCellValue);
                            bool Packaging = false;
                            if (!string.IsNullOrEmpty(_Packaging))
                                Packaging = int.Parse(_Packaging) == 1;

                            //string Classification1 = ValidateText(sheet_Article.GetRow(row).GetCell(38));
                            //string Classification2 = ValidateText(sheet_Article.GetRow(row).GetCell(39));
                            //string Classification3 = ValidateText(sheet_Article.GetRow(row).GetCell(40));
                            //string Classification4 = ValidateText(sheet_Article.GetRow(row).GetCell(41));
                            //string Classification5 = ValidateText(sheet_Article.GetRow(row).GetCell(42));


                            var UMName = _UnitOfMeasureRepository.GetSingle(a => a.Name.ToUpper() == _UnitOfMeasure.ToUpper()) ;
                            var TypeName = _TypeRepository.GetSingle(a => a.Code == _Type && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var ClassName = _ClassRepository.GetSingle(a => a.Code == _Class && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var GroupName = _GroupRepository.GetSingle(a => a.Code == _Group && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var SubGroupName = _SubGroupRepository.GetSingle(a => a.Code == _SubGroup && a.Group.Code == _Group && a.Cat_CompanyId_FK == CurrentCompanyId);

                            int? ThirdGroups = null;
                            if (!string.IsNullOrEmpty(_ThirdGroup))
                            {
                                ThirdGroups = _ThirdGroupRepository.GetSingle(a => a.Code == _ThirdGroup && a.SubGroup.Code == _SubGroup && a.Cat_CompanyId_FK == CurrentCompanyId)?.Id;

                                if(ThirdGroups==null)
                                    ModelState.AddModelError("", string.Format("Articulo->Index {0}:  no se ha podido encontrar el tercer grupo {1} con el subgrupo {2}", Index ,_ThirdGroup,_SubGroup ));
                            }

                            var ProductTypeName = _TypeProductRepository.GetSingle(a => a.Name == _ProductType);

                            var ProductSpecificationName = _ProductSpecificationRepository.GetSingle(a => a.Code == _ProductSpecification && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var WareHouseName = _WarehouseRepository.GetSingle(a => a.Code == _Warehouse && a.Cat_CompanyId_FK == CurrentCompanyId);

                            if (WareHouseName == null)
                            {
                                ModelState.AddModelError("", "Article=> Almacen no existe");
                                continue;
                            }


                            var SATCustomsUM = _SAT_CustomsUnitMeasurementRepository.GetSingle(a => a.Description == SATCustomsUM_Id);
                            var _Brand = _BrandRepository.GetSingle(a => a.Code == Brand && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification1 = _Classification1Repository.GetSingle(a => a.Code == Classification1 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification2 = _Classification2Repository.GetSingle(a => a.Code == Classification2 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification3 = _Classification3Repository.GetSingle(a => a.Code == Classification3 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification4 = _Classification4Repository.GetSingle(a => a.Code == Classification4 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification5 = _Classification5Repository.GetSingle(a => a.Code == Classification5 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification6 = _Classification6Repository.GetSingle(a => a.Code == Classification6 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification7 = _Classification7Repository.GetSingle(a => a.Code == Classification7 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification8 = _Classification8Repository.GetSingle(a => a.Code == Classification8 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification9 = _Classification9Repository.GetSingle(a => a.Code == Classification9 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification10 = _Classification10Repository.GetSingle(a => a.Code == Classification10 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification11 = _Classification11Repository.GetSingle(a => a.Code == Classification11 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification12 = _Classification12Repository.GetSingle(a => a.Code == Classification12 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification13 = _Classification13Repository.GetSingle(a => a.Code == Classification13 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification14 = _Classification14Repository.GetSingle(a => a.Code == Classification14 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification15 = _Classification15Repository.GetSingle(a => a.Code == Classification15 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            ICollection<int> SpecificationId = new List<int>();
                            if (ProductSpecificationName != null)
                                SpecificationId.Add(ProductSpecificationName.Id);

                            ICollection<int> WarehouseId = new List<int> { WareHouseName.Id };
                            int? ProductTypeId = null;

                            if (ProductTypeName == null && (_ProductType.ToLower() == "compra-venta"))
                                ProductTypeId = -5;
                            else
                                ProductTypeId = (ProductTypeName?.Id);

                            int? AccountId = null;

                            if (ProductTypeName != null && (_ProductType.ToLower() == "indirecto") && !string.IsNullOrEmpty(Acount))
                            {
                                var Account = Acount.Split('-');

                                string Position1 = "", Position2 = "", Position3 = "", Position4 = "";

                                switch (Account.Length)
                                {
                                    case 1:
                                        Position1 = Account[0];

                                        break;
                                    case 2:
                                        Position1 = Account[0];
                                        Position2 = Account[1];
                                        break;
                                    case 3:
                                        Position1 = Account[0];
                                        Position2 = Account[1];
                                        Position3 = Account[2];
                                        break;
                                    case 4:
                                        Position1 = Account[0];
                                        Position2 = Account[1];
                                        Position3 = Account[2];
                                        Position4 = Account[3];
                                        break;
                                    default:
                                        break;

                                }


                                //string Position1 = xxx[0], Position2 = xxx[1], Position3 = xxx[2], Position4 = xxx[3];


                                var AccontData = _AccountRepository.FindBy(a => a.Position1 == Position1
                                  && (string.IsNullOrEmpty(Position2) || a.Position2 == Position2)
                                  && (string.IsNullOrEmpty(Position3) || a.Position3 == Position3)
                                  && (string.IsNullOrEmpty(Position4) || a.Position4 == Position4)
                                  && a.Cat_CompanyId_FK == CurrentCompanyId
                                    );

                                if (AccontData != null)
                                    AccountId = AccontData.FirstOrDefault().Id;

                            }



                            ArticleVM Verify = new ArticleVM()
                            {
                                Index = Index,
                                Code = _Code,
                                Name = _Name,
                                NameUS = _NameUS,
                                AverageCost = _AverageCost,
                                Active = (_Active == 1),
                                Description = _Description,
                                DescriptionUS = _DescriptionUS,
                                SAT_ProdServ_Key = _SATCode,
                                SAT_ProdServ_KeyDescription = _SATDescription,
                                Inventory = (_Inventory == 1),
                                Lot = (_Lot == 1),
                                Serialized = (_Serialize == 1),
                                Expire = (_Expires == 1),
                                UnitOfMeasureId = UMName?.Id,
                                TypeId = TypeName?.Id,
                                ClassId = ClassName?.Id,
                                GroupId = GroupName?.Id,
                                SubgroupId = SubGroupName?.Id,
                                //TypeProducts = ProductTypeName?.Name,
                                TypeProduct = ProductTypeId,
                                ProductSpecificationIds = SpecificationId,
                                WarehouseIds = WarehouseId,
                                TariffFraction = TarifFraction,
                                SAT_CustomsUnitOfMeasureId = SATCustomsUM?.Id,
                                StandardMeasurement = StandartMeasurement,
                                BrandId = _Brand?.Id,
                                IsAsset = (IsAsset == 1),
                                AccountId = AccountId,
                                UPC = UPC,
                                Gift = Gift,
                                ArtForBox = ArtForBox,
                                Volume = Volume,
                                Weight = Weight,
                                ConditionWarehouse = ConditionWarehouse,
                                LotProvider = LotProvider,
                                Packaging = Packaging,
                                Classification_1 = _Classification1?.Id,
                                Classification_2 = _Classification2?.Id,
                                Classification_3 = _Classification3?.Id,
                                Classification_4 = _Classification4?.Id,
                                Classification_5 = _Classification5?.Id,
                                Classification_6 = _Classification6?.Id,
                                Classification_7 = _Classification7?.Id,
                                Classification_8 = _Classification8?.Id,
                                Classification_9 = _Classification9?.Id,
                                Classification_10 = _Classification10?.Id,
                                Classification_11 = _Classification11?.Id,
                                Classification_12 = _Classification12?.Id,
                                Classification_13 = _Classification13?.Id,
                                Classification_14 = _Classification14?.Id,
                                Classification_15 = _Classification15?.Id,
                                ThirdgroupId = ThirdGroups,
                                ExpirationDays= _expirationDay
                                //CodeAutogenerate = _CompanyRepository.GetSingle(x => x.Id == CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Article
                            };

                            var Utility = Verify.GetDataName();
                            var GetNow = Verify.GetType().GetProperties();

                            ArticleVMValidator Validator = new ArticleVMValidator();
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Articulo-> Index " + Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_Article.Add(Verify);
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Articulo -> Index " + Index + ": " + e.Message);
                    }
                }
                #endregion
                var Duplicated = List_Provider.Select(a => new { a.Index, a.ProviderId }).ToList();

                foreach (var item in List_Provider)
                {
                    if (List_Provider.Where(a => a.ProviderId == item.ProviderId).Count() > 1)
                        ModelState.AddModelError("", Resource.CantRepeatProvider + " " + Resource.ProviderCode + ": " + item.Code + " index " + item.Index);
                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(1, 0, 0)))
                    {


                        #region Article
                        try
                        {


                            var duplicatedCodes = List_Article
                                        .GroupBy(x => x.Code)
                                        .Where(g => g.Count() > 1)
                                        .Select(g => g.Key)
                                        .ToList();

                            if (duplicatedCodes.Any())
                            {
                                ModelState.AddModelError(
                                    "",
                                    "Existen artículos repetidos: " +
                                    string.Join(", ", duplicatedCodes)
                                );
                                return View();
                            }


                            var articlesToAdd = new List<Article>();
                            var company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
                            int nextFolioCounter = _ArticlelRepository.ArticleNextFolio(_CompanySystemAlterationRepository, CurrentCompanyId);

                            foreach (var Info_Gral in List_Article.AsParallel())
                            {
                                try
                                {
                                    Info_Gral.AgreementItem = List_Provider.Where(a => a.ArticleCode == Info_Gral.Code).ToList();

                                    var listPrice = List_Price.Where(a => a.ArticleCode == Info_Gral.Code).ToList();

                                    if (listPrice != null)
                                    {
                                        for (int i = 0; i < listPrice.Count; i++)
                                            listPrice[i].Index = i;
                                    }

                                    if (listPrice.Count > 0)
                                        Info_Gral.PriceItem = Lst_PricesIndex(listPrice);

                                    Article Add = new Article();

                                     Info_Gral.Code = company.CompanySystemAlteration.AutogenerateFolio_Article ? (nextFolioCounter++).ToString() : Info_Gral.Code;
                             
                                    //if (company.CompanySystemAlteration.AutogenerateFolio_Article)
                                    //{
                                    //    Info_Gral.Code = (nextFolioCounter++).ToString(); // Asegura que cada iteración tenga un código diferente
                                    //}
                                    Add.UpdateArticle(Info_Gral, CurrentCompanyId, CurrentUserId, true);

                                    bool Exists = _ArticlelRepository.FindBy(a => a.Code == Info_Gral.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                                    if (Exists)
                                    {
                                        ModelState.AddModelError("", Info_Gral.Code + ": " + Resource.ArticleExists);
                                        continue;
                                    }
                                    else
                                    {
                                        articlesToAdd.Add(Add);
                                    }
                                }
                                catch (Exception e)
                                {
                                    ModelState.AddModelError("", e.Message + " " + Info_Gral.Code + " este codigo no se guardo");
                                }
                            }

                            _ArticlelRepository.AddRange(articlesToAdd);
                            _unitOfWork.Commit();
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", e.Message);
                        }

                        #endregion
                        ViewBag.Success = true;
                        Scope.Complete();

                    }
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);

            }

            return View();
        }




        public ActionResult CIArticlesV2()
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/CIArticles";
            //ViewBag.ActionMenuOperation = "Write";
            ViewBag.Title = Resource.InitialCharge + " " + Resource.Articles;

            ViewBag.Init = true;
            ViewBag.Success = false;
            ViewBag.Action = "CIArticlesV2";
            return View("CIArticles");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CIArticlesV2(HttpPostedFileBase uploadFile)
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/Item";
            ViewBag.Init = false;
            ViewBag.Action = "CIArticlesV2";
            try
            {
                ViewBag.Success = false;
                string FileExtension = "";
                if (uploadFile == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(uploadFile.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }
                List<ArticleVM> List_Article = new List<ArticleVM>();
                List<ArticleAgreementVM> List_Provider = new List<ArticleAgreementVM>();
                List<ArticlePriceVM> List_Price = new List<ArticlePriceVM>();


                ISheet sheet_Class;
                ISheet sheet_TypeArticle;
                ISheet sheet_Groups;
                ISheet sheet_SubGroups;
                ISheet sheet_Specifications;
                ISheet sheet_Brand;
                ISheet sheet_Article;
                ISheet sheet_Proveedores;
                ISheet sheet_ListaPrecios;
                ISheet sheet_Classification1;
                ISheet sheet_Classification2;
                ISheet sheet_Classification3;
                ISheet sheet_Classification4;
                ISheet sheet_Classification5;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(uploadFile.InputStream);
                    sheet_Class = hssfwb.GetSheet("Clases");
                    sheet_TypeArticle = hssfwb.GetSheet("Tipos_articulo");
                    sheet_Groups = hssfwb.GetSheet("Grupos");
                    sheet_SubGroups = hssfwb.GetSheet("Subgrupos");
                    sheet_Specifications = hssfwb.GetSheet("Especificacion");
                    sheet_Brand = hssfwb.GetSheet("Marca");
                    sheet_Article = hssfwb.GetSheet("Articulo");
                    sheet_Proveedores = hssfwb.GetSheet("Convenios");
                    sheet_ListaPrecios = hssfwb.GetSheet("Lista_precios");
                    sheet_Classification1 = hssfwb.GetSheet("Clasif1");
                    sheet_Classification2 = hssfwb.GetSheet("Clasif2");
                    sheet_Classification3 = hssfwb.GetSheet("Clasif3");
                    sheet_Classification4 = hssfwb.GetSheet("Clasif4");
                    sheet_Classification5 = hssfwb.GetSheet("Clasif5");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(uploadFile.InputStream);
                    sheet_Class = hssfwb.GetSheet("Clases");
                    sheet_TypeArticle = hssfwb.GetSheet("Tipos_articulo");
                    sheet_Groups = hssfwb.GetSheet("Grupos");
                    sheet_SubGroups = hssfwb.GetSheet("Subgrupos");
                    sheet_Specifications = hssfwb.GetSheet("Especificacion");
                    sheet_Brand = hssfwb.GetSheet("Marca");
                    sheet_Article = hssfwb.GetSheet("Articulo");
                    sheet_Proveedores = hssfwb.GetSheet("Convenios");
                    sheet_ListaPrecios = hssfwb.GetSheet("Lista_precios");
                    sheet_Classification1 = hssfwb.GetSheet("Clasif1");
                    sheet_Classification2 = hssfwb.GetSheet("Clasif2");
                    sheet_Classification3 = hssfwb.GetSheet("Clasif3");
                    sheet_Classification4 = hssfwb.GetSheet("Clasif4");
                    sheet_Classification5 = hssfwb.GetSheet("Clasif5");
                }




                #region Class Article
                List<GenericCatalogVM> List_ArticleCLass = new List<GenericCatalogVM>();
                if (sheet_Class != null)
                    for (int ArticleCLass_row = 1; ArticleCLass_row < sheet_Class.LastRowNum + 1; ArticleCLass_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Class.GetRow(ArticleCLass_row) != null)
                            {


                                string Index_txt = ValidateText(sheet_Class.GetRow(ArticleCLass_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);
                                string _Code = ValidateText(sheet_Class.GetRow(ArticleCLass_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Class.GetRow(ArticleCLass_row).GetCell(2));
                                string _Description = ValidateText(sheet_Class.GetRow(ArticleCLass_row).GetCell(3));

                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };

                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clase-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);


                                List_ArticleCLass.Add(Verify);
                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clase-> Index:: " + _Index + ", " + e.Message);
                        }


                    }




                #endregion

                #region TypeArticle

                List<GenericCatalogVM> List_TypeArticle = new List<GenericCatalogVM>();
                if (sheet_TypeArticle != null)
                    for (int TypeArticle_Row = 1; TypeArticle_Row < sheet_TypeArticle.LastRowNum + 1; TypeArticle_Row++)
                    {
                        int _Index = 0;
                        string _Description = "";
                        try
                        {
                            if (sheet_TypeArticle.GetRow(TypeArticle_Row) != null)
                            {


                                string Index_txt = ValidateText(sheet_TypeArticle.GetRow(TypeArticle_Row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_TypeArticle.GetRow(TypeArticle_Row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;

                                string _Name = ValidateText(sheet_TypeArticle.GetRow(TypeArticle_Row).GetCell(2));
                                _Description = ValidateText(sheet_TypeArticle.GetRow(TypeArticle_Row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true,

                                };

                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Tipos_Articulo-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_TypeArticle.Add(Verify);
                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Tipos_Articulo-> Index: " + _Index + ", " + e.Message);
                        }

                    }



                #endregion

                #region Gruop
                List<ArticleGroupVM> List_Group = new List<ArticleGroupVM>();
                if (sheet_Groups != null)
                    for (int Groups_row = 1; Groups_row < sheet_Groups.LastRowNum + 1; Groups_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Groups.GetRow(Groups_row) != null)
                            {


                                string Index_txt = ValidateText(sheet_Groups.GetRow(Groups_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);



                                string _Code = ValidateText(sheet_Groups.GetRow(Groups_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Groups.GetRow(Groups_row).GetCell(2));
                                string _Description = ValidateText(sheet_Groups.GetRow(Groups_row).GetCell(3));


                                ArticleGroupVM Verify = new ArticleGroupVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true,
                                    SuggestPriceOnRequest = false,
                                };



                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();




                                ArticleGroupVMValidator Validator = new ArticleGroupVMValidator(true);
                                var Result = Validator.Validate(Verify);


                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Grupo-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Group.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Grupo-> Index: " + _Index + ", " + e.Message);
                        }

                    }



                #endregion

                #region SubGrupo
                List<SubGroupVM> List_SubGroup = new List<SubGroupVM>();
                if (sheet_SubGroups != null)
                    for (int SubGroups_Row = 1; SubGroups_Row < sheet_SubGroups.LastRowNum + 1; SubGroups_Row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_SubGroups.GetRow(SubGroups_Row) != null)
                            {
                                string Index_txt = ValidateText(sheet_SubGroups.GetRow(SubGroups_Row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_SubGroups.GetRow(SubGroups_Row).GetCell(2));
                                if (_Code == null || _Code == "")
                                    break;
                                string _GroupCode = ValidateText(sheet_SubGroups.GetRow(SubGroups_Row).GetCell(1));
                                string _Name = ValidateText(sheet_SubGroups.GetRow(SubGroups_Row).GetCell(3));

                                string _Description = ValidateText(sheet_SubGroups.GetRow(SubGroups_Row).GetCell(4));




                                SubGroupVM Verify = new SubGroupVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Group = _GroupCode,
                                    Description = _Description,
                                    Active = true
                                };

                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "SubGrupo-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_SubGroup.Add(Verify);
                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "SubGrupo-> Index:: " + _Index + ", " + e.Message);
                        }

                    }


                #endregion

                #region Specification
                List<GenericCatalogVM> List_Specification = new List<GenericCatalogVM>();
                if (sheet_Specifications != null)
                    for (int Specifications_Row = 1; Specifications_Row < sheet_Specifications.LastRowNum + 1; Specifications_Row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Specifications.GetRow(Specifications_Row) == null)
                                continue;




                            string Index_txt = ValidateText(sheet_Specifications.GetRow(Specifications_Row).GetCell(0));
                            if (Index_txt == "" || Index_txt == null)
                                break;

                            _Index = Convert.ToInt32(Index_txt);


                            string _Code = ValidateText(sheet_Specifications.GetRow(Specifications_Row).GetCell(1));
                            if (_Code == null || _Code == "")
                                break;
                            string _Name = ValidateText(sheet_Specifications.GetRow(Specifications_Row).GetCell(2));
                            string _Description = ValidateText(sheet_Specifications.GetRow(Specifications_Row).GetCell(3));



                            GenericCatalogVM Verify = new GenericCatalogVM()
                            {
                                Index = _Index,
                                Code = _Code,
                                Name = _Name,
                                Description = _Description,
                                Active = true
                            };

                            var Utility = Verify.GetNames();
                            var GetNow = Verify.GetType().GetProperties();

                            GenericCatalogVMValidator Validator = new GenericCatalogVMValidator(true);
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Especificacion-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_Specification.Add(Verify);


                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Especificacion-> Index: " + _Index + ", " + e.Message);
                        }

                    }


                #endregion

                #region Brand
                List<BrandVM> List_brand = new List<BrandVM>();

                if (sheet_Brand != null)
                    for (int Brand_row = 1; Brand_row < sheet_Brand.LastRowNum + 1; Brand_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Brand.GetRow(Brand_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Brand.GetRow(Brand_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Brand.GetRow(Brand_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Brand.GetRow(Brand_row).GetCell(2));
                                string _Description = ValidateText(sheet_Brand.GetRow(Brand_row).GetCell(3));


                                BrandVM Verify = new BrandVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                BrandVMValidator Validator = new BrandVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Marca-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_brand.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Marca-> Index: " + _Index + ", " + e.Message);
                        }


                    }


                #endregion

                #region Classification1
                List<GenericCatalogVM> List_Classification1 = new List<GenericCatalogVM>();

                if (sheet_Classification1 != null)
                    for (int Classification1_row = 1; Classification1_row < sheet_Classification1.LastRowNum + 1; Classification1_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification1.GetRow(Classification1_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification1.GetRow(Classification1_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification1.GetRow(Classification1_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification1.GetRow(Classification1_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification1.GetRow(Classification1_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 1-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification1.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 1-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification2
                List<GenericCatalogVM> List_Classification2 = new List<GenericCatalogVM>();

                if (sheet_Classification2 != null)
                    for (int Classification2_row = 1; Classification2_row < sheet_Classification2.LastRowNum + 1; Classification2_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification2.GetRow(Classification2_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification2.GetRow(Classification2_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification2.GetRow(Classification2_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification2.GetRow(Classification2_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification2.GetRow(Classification2_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 2-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification2.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 2-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification3
                List<GenericCatalogVM> List_Classification3 = new List<GenericCatalogVM>();

                if (sheet_Classification3 != null)
                    for (int Classification3_row = 1; Classification3_row < sheet_Classification3.LastRowNum + 1; Classification3_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification3.GetRow(Classification3_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification3.GetRow(Classification3_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification3.GetRow(Classification3_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification3.GetRow(Classification3_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification3.GetRow(Classification3_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 3-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification3.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 3-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification4
                List<GenericCatalogVM> List_Classification4 = new List<GenericCatalogVM>();

                if (sheet_Classification4 != null)
                    for (int Classification4_row = 1; Classification4_row < sheet_Classification4.LastRowNum + 1; Classification4_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification4.GetRow(Classification4_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification4.GetRow(Classification4_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification4.GetRow(Classification4_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification4.GetRow(Classification4_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification4.GetRow(Classification4_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 4-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification4.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 4-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Classification5
                List<GenericCatalogVM> List_Classification5 = new List<GenericCatalogVM>();

                if (sheet_Classification5 != null)
                    for (int Classification5_row = 1; Classification5_row < sheet_Classification5.LastRowNum + 1; Classification5_row++)
                    {
                        int _Index = 0;
                        try
                        {
                            if (sheet_Classification5.GetRow(Classification5_row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Classification5.GetRow(Classification5_row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                _Index = Convert.ToInt32(Index_txt);


                                string _Code = ValidateText(sheet_Classification5.GetRow(Classification5_row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                string _Name = ValidateText(sheet_Classification5.GetRow(Classification5_row).GetCell(2));
                                string _Description = ValidateText(sheet_Classification5.GetRow(Classification5_row).GetCell(3));


                                GenericCatalogVM Verify = new GenericCatalogVM()
                                {
                                    Index = _Index,
                                    Code = _Code,
                                    Name = _Name,
                                    Description = _Description,
                                    Active = true
                                };


                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                GenericCatalogVMValidator Validator = new GenericCatalogVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Clasificacion 5-> Index: " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Classification5.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Clasificacion 5-> Index: " + _Index + ", " + e.Message);
                        }


                    }



                #endregion

                #region Provider
                List<ArticleAgreementVM> VerifyProviders = new List<ArticleAgreementVM>();
                if (sheet_Proveedores != null)
                    for (int row = 3; row < sheet_Proveedores.LastRowNum + 1; row++)
                    {
                        string ArticleCode = "";
                        int Index = 0;
                        try
                        {
                            if (sheet_Proveedores.GetRow(row) != null)
                            {


                                string Index_txt = ValidateText(sheet_Proveedores.GetRow(row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                Index = Convert.ToInt32(Index_txt);

                                ArticleCode = ValidateText(sheet_Proveedores.GetRow(row).GetCell(1));
                                if (ArticleCode == null || ArticleCode == "")
                                    break;

                                string _Provider = ValidateText(sheet_Proveedores.GetRow(row).GetCell(2));
                                string _Currency = ValidateText(sheet_Proveedores.GetRow(row).GetCell(3));
                                decimal _UnitCost = Convert.ToDecimal(sheet_Proveedores.GetRow(row).GetCell(4).NumericCellValue);
                                int _Expires = Convert.ToInt32(sheet_Proveedores.GetRow(row).GetCell(5).NumericCellValue);
                                DateTime _StartDate = sheet_Proveedores.GetRow(row).GetCell(6).DateCellValue;
                                DateTime _EndDate = sheet_Proveedores.GetRow(row).GetCell(7).DateCellValue;
                                int _Active = Convert.ToInt32(sheet_Proveedores.GetRow(row).GetCell(8).NumericCellValue);

                                var ProviderName = _ProviderRepository.GetSingle(a => a.Code == _Provider && a.Cat_CompanyId_FK == CurrentCompanyId);
                                var CurrencyName = _CurrencyRepository.GetSingle(a => a.Code == _Currency);

                                ArticleAgreementVM Verify = new ArticleAgreementVM()
                                {
                                    Index = Index,
                                    Code = _Provider,
                                    ArticleCode = ArticleCode,
                                    ProviderId = ProviderName?.Id,
                                    CurrencyId = CurrencyName?.Id,
                                    Cost = _UnitCost,
                                    Expire = _Expires == 1 ? true : false,
                                    StartDate = _StartDate,
                                    EndDate = _EndDate,
                                    Active = _Active == 1 ? true : false
                                };

                                var Utility = Verify.GetUtility();
                                var GetNow = Verify.GetType().GetProperties();

                                ArticleAgreementVMValidator Validator = new ArticleAgreementVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Convenios ->Index " + Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Provider.Add(Verify);

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", "Convenios-> Index " + Index + ": " + e.Message);
                        }
                    }
                #endregion

                #region PriceList
                if (sheet_ListaPrecios != null)
                    for (int row = 3; row < sheet_ListaPrecios.LastRowNum + 1; row++)
                    {
                        string ArticleCode = "";
                        int Index = 0;
                        try
                        {
                            if (sheet_ListaPrecios.GetRow(row) != null)
                            {
                                string Index_txt = ValidateText(sheet_ListaPrecios.GetRow(row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;

                                Index = Convert.ToInt32(Index_txt);


                                ArticleCode = ValidateText(sheet_ListaPrecios.GetRow(row).GetCell(1));
                                if (ArticleCode == null || ArticleCode == "")
                                    break;

                                string _Name = sheet_ListaPrecios.GetRow(row).GetCell(2).StringCellValue;
                                string _Currency = sheet_ListaPrecios.GetRow(row).GetCell(3).StringCellValue;
                                decimal _Price = Convert.ToDecimal(sheet_ListaPrecios.GetRow(row).GetCell(4).NumericCellValue);
                                int _Active = Convert.ToInt32(sheet_ListaPrecios.GetRow(row).GetCell(5).NumericCellValue);

                                var CurrencyName = _CurrencyRepository.GetSingle(a => a.Code == _Currency);

                                ArticlePriceVM Verify = new ArticlePriceVM()
                                {
                                    Id = -1,
                                    ArticleCode = ArticleCode,
                                    Active = _Active == 1 ? true : false,
                                    Name = _Name,
                                    CurrencyId = CurrencyName?.Id,
                                    Price = _Price
                                };

                                var Utility = Verify.GetDataUtilities();
                                var GetNow = Verify.GetType().GetProperties();

                                ArticlePriceVMValidator Validator = new ArticlePriceVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Lista_Precios -> Index " + Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Price.Add(Verify);
                            }
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", "Lista_Precios->Index " + Index + ": " + ex.Message);
                        }
                    }


                #endregion

                //Alta catalogos
                if (ModelState.IsValid)
                {
                    #region Article_Class

                    try
                    {
                        foreach (var item in List_ArticleCLass)
                        {



                            bool Exists = _ClassRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Class AddArticleClass = new Class();
                                AddArticleClass.UpdateArticleClass(item, CurrentUserId, CurrentCompanyId, true);
                                _ClassRepository.Add(AddArticleClass);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                    #endregion

                    #region TypeArticle
                    try
                    {
                        foreach (var item in List_TypeArticle)
                        {

                            if (!_TypeRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any())
                            {
                                Model.Type AddArticleType = new Model.Type();
                                AddArticleType.UpdateArticleType(item, CurrentUserId, CurrentCompanyId, true);
                                _TypeRepository.Add(AddArticleType);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", e.Message);
                    }
                    #endregion

                    #region Gruop
                    try
                    {
                        foreach (var item in List_Group)
                        {
                            bool Exists = _GroupRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Group AddGroup = new Group();
                                AddGroup.UpdateArticleGroup(item, CurrentUserId, CurrentCompanyId, true);

                                _GroupRepository.Add(AddGroup);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region SubGrupo
                    try
                    {
                        foreach (var itemKey in List_SubGroup.GroupBy(a => a.Group))

                        {
                            var SearchGroup = _GroupRepository.GetSingle(a => a.Code == itemKey.Key && a.Cat_CompanyId_FK == CurrentCompanyId);

                            if (SearchGroup == null)
                            {
                                ModelState.AddModelError("", string.Format("Subgrupos,el grupo especificado: {0}, no fue posible localizarlo en la Base de datos ", itemKey.Key));
                                continue;
                            }


                            foreach (var item in List_SubGroup.Where(a => a.Group == itemKey.Key))
                            {
                                bool Exists = _SubGroupRepository.FindBy(a => a.Code == item.Code && a.Cat_GroupId_FK == SearchGroup.Id).Any();
                                if (!Exists)
                                {
                                    SubGroup New_SubGroup = new SubGroup();
                                    item.GroupId = SearchGroup?.Id;
                                    New_SubGroup.UpdateArticleSubGroup(item, CurrentUserId, CurrentCompanyId, true);
                                    _SubGroupRepository.Add(New_SubGroup);
                                    _unitOfWork.Commit();
                                }
                            }









                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                    #endregion

                    #region Specification
                    try
                    {
                        foreach (var item in List_Specification)
                        {


                            if (!_ProductSpecificationRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any())
                            {

                                ProductSpecification New_ProductSpecification = new ProductSpecification
                                {
                                    Code = item.Code,
                                    Name = item.Name,
                                    Description = item.Description,
                                    Active = true,
                                    Created_Date = DateTime.Now,
                                    Created_User = CurrentUserId,
                                    Cat_CompanyId_FK = CurrentCompanyId
                                };

                                _ProductSpecificationRepository.Add(New_ProductSpecification);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                    #endregion

                    #region Brand
                    try
                    {
                        foreach (var item in List_brand)
                        {

                            bool Exists = _BrandRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Brand New_Brand = new Brand();
                                New_Brand.UpdateBrand(item, CurrentUserId, CurrentCompanyId, true);


                                _BrandRepository.Add(New_Brand);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }
                    #endregion

                    #region Classification 1
                    try
                    {
                        foreach (var item in List_Classification1)
                        {

                            bool Exists = _Classification1Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_1 newClassification1 = new Classification_1();
                                newClassification1.UpdateClassification1(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification1Repository.Add(newClassification1);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 2
                    try
                    {
                        foreach (var item in List_Classification2)
                        {

                            bool Exists = _Classification2Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_2 newClassification2 = new Classification_2();
                                newClassification2.UpdateClassification2(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification2Repository.Add(newClassification2);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 3
                    try
                    {
                        foreach (var item in List_Classification3)
                        {

                            bool Exists = _Classification3Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_3 newClassification3 = new Classification_3();
                                newClassification3.UpdateClassification3(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification3Repository.Add(newClassification3);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 4
                    try
                    {
                        foreach (var item in List_Classification4)
                        {

                            bool Exists = _Classification4Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_4 newClassification4 = new Classification_4();
                                newClassification4.UpdateClassification4(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification4Repository.Add(newClassification4);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion

                    #region Classification 5
                    try
                    {
                        foreach (var item in List_Classification5)
                        {

                            bool Exists = _Classification5Repository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                            if (!Exists)
                            {
                                Classification_5 newClassification5 = new Classification_5();
                                newClassification5.UpdateClassification5(item, CurrentUserId, CurrentCompanyId, true);

                                _Classification5Repository.Add(newClassification5);
                                _unitOfWork.Commit();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", ex.Message);
                    }

                    #endregion
                }

                #region Articles
                for (int row = 3; row < sheet_Article.LastRowNum + 1; row++)
                {
                    string _Code = "", _Name = "";
                    int Index = 0;
                    try
                    {
                        if (sheet_Article.GetRow(row) != null)
                        {
                            string Index_txt = ValidateText(sheet_Article.GetRow(row).GetCell(0));
                            if (Index_txt == "" || Index_txt == null)
                                break;

                            Index = Convert.ToInt32(Index_txt);

                            _Code = ValidateText(sheet_Article.GetRow(row).GetCell(1));
                            if (_Code == null || _Code == "")
                                break;
                            _Name = ValidateText(sheet_Article.GetRow(row).GetCell(2));
                            string _NameUS = ValidateText(sheet_Article.GetRow(row).GetCell(3));
                            decimal _AverageCost = Convert.ToDecimal(sheet_Article.GetRow(row).GetCell(4).NumericCellValue);
                            int _Active = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(5).NumericCellValue);
                            string _Description = ValidateText(sheet_Article.GetRow(row).GetCell(6));
                            string _DescriptionUS = ValidateText(sheet_Article.GetRow(row).GetCell(7));
                            string _SATCode = ValidateText(sheet_Article.GetRow(row).GetCell(8));
                            string _SATDescription = ValidateText(sheet_Article.GetRow(row).GetCell(9));
                            int _Inventory = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(10).NumericCellValue);
                            int _Lot = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(11).NumericCellValue);
                            int _Serialize = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(12).NumericCellValue);
                            int _Expires = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(13).NumericCellValue);
                            string _UnitOfMeasure = ValidateText(sheet_Article.GetRow(row).GetCell(14));
                            string _Type = ValidateText(sheet_Article.GetRow(row).GetCell(15));
                            string _Class = ValidateText(sheet_Article.GetRow(row).GetCell(16));
                            string Classification1 = ValidateText(sheet_Article.GetRow(row).GetCell(17));
                            string Classification2 = ValidateText(sheet_Article.GetRow(row).GetCell(18));
                            string Classification3 = ValidateText(sheet_Article.GetRow(row).GetCell(19));
                            string Classification4 = ValidateText(sheet_Article.GetRow(row).GetCell(20));
                            string Classification5 = ValidateText(sheet_Article.GetRow(row).GetCell(21));
                            string _Group = ValidateText(sheet_Article.GetRow(row).GetCell(22));
                            string _SubGroup = ValidateText(sheet_Article.GetRow(row).GetCell(23));
                            string _ProductType = ValidateText(sheet_Article.GetRow(row).GetCell(24));


                            string _ProductSpecification = ValidateText(sheet_Article.GetRow(row).GetCell(25));
                            string _Warehouse = ValidateText(sheet_Article.GetRow(row).GetCell(26));

                            string TarifFraction = ValidateText(sheet_Article.GetRow(row).GetCell(27));
                            string SATCustomsUM_Id = ValidateText(sheet_Article.GetRow(row).GetCell(28));
                            string UM_Equivalent = ValidateText(sheet_Article.GetRow(row).GetCell(29));
                            decimal? StandartMeasurement = null;

                            if (!string.IsNullOrEmpty(UM_Equivalent))
                                StandartMeasurement = decimal.Parse(UM_Equivalent);

                            string Brand = ValidateText(sheet_Article.GetRow(row).GetCell(30));
                            int IsAsset = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(31) == null ? 0.00 : sheet_Article.GetRow(row).GetCell(31).NumericCellValue);
                            string Acount = ValidateText(sheet_Article.GetRow(row).GetCell(32));
                            string UPC = ValidateText(sheet_Article.GetRow(row).GetCell(33));
                            string _Gift = ValidateText(sheet_Article.GetRow(row).GetCell(34));
                            bool Gift = false;

                            if (!string.IsNullOrEmpty(_Gift))
                                Gift = int.Parse(_Gift) == 1;


                            string ExtraInput1 = ValidateText(sheet_Article.GetRow(row).GetCell(35));
                            string ExtraInput2 = ValidateText(sheet_Article.GetRow(row).GetCell(36));

                            int ArtForBox = Convert.ToInt32(sheet_Article.GetRow(row).GetCell(37) == null ? 0 : sheet_Article.GetRow(row).GetCell(37).NumericCellValue);
                            decimal Volume = Convert.ToDecimal(sheet_Article.GetRow(row).GetCell(38) == null ? 0.00 : sheet_Article.GetRow(row).GetCell(38).NumericCellValue);
                            decimal Weight = Convert.ToDecimal(sheet_Article.GetRow(row).GetCell(39) == null ? 0.00 : sheet_Article.GetRow(row).GetCell(39).NumericCellValue);
                            string ConditionWarehouse = ValidateText(sheet_Article.GetRow(row).GetCell(40));
                            string _LotProvider = ValidateText(sheet_Article.GetRow(row).GetCell(41));
                            bool LotProvider = false;
                            if (!string.IsNullOrEmpty(_LotProvider))
                                LotProvider = int.Parse(_LotProvider) == 1;
                            string _Packaging = ValidateText(sheet_Article.GetRow(row).GetCell(42));
                            bool Packaging = false;
                            if (!string.IsNullOrEmpty(_Packaging))
                                Packaging = int.Parse(_Packaging) == 1;

                            //string Classification1 = ValidateText(sheet_Article.GetRow(row).GetCell(38));
                            //string Classification2 = ValidateText(sheet_Article.GetRow(row).GetCell(39));
                            //string Classification3 = ValidateText(sheet_Article.GetRow(row).GetCell(40));
                            //string Classification4 = ValidateText(sheet_Article.GetRow(row).GetCell(41));
                            //string Classification5 = ValidateText(sheet_Article.GetRow(row).GetCell(42));


                            var UMName = _UnitOfMeasureRepository.GetSingle(a => a.Name == _UnitOfMeasure);
                            var TypeName = _TypeRepository.GetSingle(a => a.Code == _Type && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var ClassName = _ClassRepository.GetSingle(a => a.Code == _Class && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var GroupName = _GroupRepository.GetSingle(a => a.Code == _Group && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var SubGroupName = _SubGroupRepository.GetSingle(a => a.Code == _SubGroup && a.Group.Code == _Group && a.Cat_CompanyId_FK == CurrentCompanyId);

                            var ProductTypeName = _TypeProductRepository.GetSingle(a => a.Name == _ProductType);

                            var ProductSpecificationName = _ProductSpecificationRepository.GetSingle(a => a.Code == _ProductSpecification && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var WareHouseName = _WarehouseRepository.GetSingle(a => a.Code == _Warehouse && a.Cat_CompanyId_FK == CurrentCompanyId);

                            if (WareHouseName == null)
                            {
                                ModelState.AddModelError("", "Article=> Almacen no existe");
                                continue;
                            }


                            var SATCustomsUM = _SAT_CustomsUnitMeasurementRepository.GetSingle(a => a.Description == SATCustomsUM_Id);
                            var _Brand = _BrandRepository.GetSingle(a => a.Code == Brand && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification1 = _Classification1Repository.GetSingle(a => a.Code == Classification1 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification2 = _Classification2Repository.GetSingle(a => a.Code == Classification2 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification3 = _Classification3Repository.GetSingle(a => a.Code == Classification3 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification4 = _Classification4Repository.GetSingle(a => a.Code == Classification4 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            var _Classification5 = _Classification5Repository.GetSingle(a => a.Code == Classification5 && a.Cat_CompanyId_FK == CurrentCompanyId);
                            ICollection<int> SpecificationId = new List<int>();
                            if (ProductSpecificationName != null)
                                SpecificationId.Add(ProductSpecificationName.Id);

                            ICollection<int> WarehouseId = new List<int> { WareHouseName.Id };
                            int? ProductTypeId = null;

                            if (ProductTypeName == null && (_ProductType.ToLower() == "compra-venta"))
                                ProductTypeId = -5;
                            else
                                ProductTypeId = (ProductTypeName?.Id);

                            int? AccountId = null;

                            if (ProductTypeName != null && (_ProductType.ToLower() == "indirecto") && !string.IsNullOrEmpty(Acount))
                            {
                                var Account = Acount.Split('-');

                                string Position1 = "", Position2 = "", Position3 = "", Position4 = "";

                                switch (Account.Length)
                                {
                                    case 1:
                                        Position1 = Account[0];

                                        break;
                                    case 2:
                                        Position1 = Account[0];
                                        Position2 = Account[1];
                                        break;
                                    case 3:
                                        Position1 = Account[0];
                                        Position2 = Account[1];
                                        Position3 = Account[2];
                                        break;
                                    case 4:
                                        Position1 = Account[0];
                                        Position2 = Account[1];
                                        Position3 = Account[2];
                                        Position4 = Account[3];
                                        break;
                                    default:
                                        break;

                                }


                                //string Position1 = xxx[0], Position2 = xxx[1], Position3 = xxx[2], Position4 = xxx[3];


                                var AccontData = _AccountRepository.FindBy(a => a.Position1 == Position1
                                  && (string.IsNullOrEmpty(Position2) || a.Position2 == Position2)
                                  && (string.IsNullOrEmpty(Position3) || a.Position3 == Position3)
                                  && (string.IsNullOrEmpty(Position4) || a.Position4 == Position4)
                                  && a.Cat_CompanyId_FK == CurrentCompanyId
                                    );

                                if (AccontData != null)
                                    AccountId = AccontData.FirstOrDefault().Id;

                            }



                            ArticleVM Verify = new ArticleVM()
                            {
                                Index = Index,
                                Code = _Code,
                                Name = _Name,
                                NameUS = _NameUS,
                                AverageCost = _AverageCost,
                                Active = (_Active == 1),
                                Description = _Description,
                                DescriptionUS = _DescriptionUS,
                                SAT_ProdServ_Key = _SATCode,
                                SAT_ProdServ_KeyDescription = _SATDescription,
                                Inventory = (_Inventory == 1),
                                Lot = (_Lot == 1),
                                Serialized = (_Serialize == 1),
                                Expire = (_Expires == 1),
                                UnitOfMeasureId = UMName?.Id,
                                TypeId = TypeName?.Id,
                                ClassId = ClassName?.Id,
                                GroupId = GroupName?.Id,
                                SubgroupId = SubGroupName?.Id,
                                //TypeProducts = ProductTypeName?.Name,
                                TypeProduct = ProductTypeId,
                                ProductSpecificationIds = SpecificationId,
                                WarehouseIds = WarehouseId,
                                TariffFraction = TarifFraction,
                                SAT_CustomsUnitOfMeasureId = SATCustomsUM?.Id,
                                StandardMeasurement = StandartMeasurement,
                                BrandId = _Brand?.Id,
                                IsAsset = (IsAsset == 1),
                                AccountId = AccountId,
                                UPC = UPC,
                                Gift = Gift,
                                ArtForBox = ArtForBox,
                                Volume = Volume,
                                Weight = Weight,
                                ConditionWarehouse = ConditionWarehouse,
                                LotProvider = LotProvider,
                                Packaging = Packaging,
                                Classification_1 = _Classification1?.Id,
                                Classification_2 = _Classification2?.Id,
                                Classification_3 = _Classification3?.Id,
                                Classification_4 = _Classification4?.Id,
                                Classification_5 = _Classification5?.Id
                            };

                            var Utility = Verify.GetDataName();
                            var GetNow = Verify.GetType().GetProperties();

                            ArticleVMValidator Validator = new ArticleVMValidator();
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Articulo-> Index " + Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_Article.Add(Verify);
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Articulo -> Index " + Index + ": " + e.Message);
                    }
                }
                #endregion
                var Duplicated = List_Provider.Select(a => new { a.Index, a.ProviderId }).ToList();

                foreach (var item in List_Provider)
                {
                    if (List_Provider.Where(a => a.ProviderId == item.ProviderId).Count() > 1)
                        ModelState.AddModelError("", Resource.CantRepeatProvider + " " + Resource.ProviderCode + ": " + item.Code + " index " + item.Index);
                }

                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(1, 0, 0)))
                    {


                        #region Article
                        try
                        {
                            foreach (var Info_Gral in List_Article.AsParallel())
                            {

                                try
                                {


                                    Info_Gral.AgreementItem = List_Provider.Where(a => a.ArticleCode == Info_Gral.Code).ToList();

                                    var listPrice = List_Price.Where(a => a.ArticleCode == Info_Gral.Code).ToList();

                                    if (listPrice != null)
                                    {
                                        for (int i = 0; i < listPrice.Count; i++)
                                            listPrice[i].Index = i;
                                    }

                                    if (listPrice.Count > 0)
                                        Info_Gral.PriceItem = Lst_PricesIndex(listPrice);

                                    Article Add = new Article();
                                    Add.UpdateArticle(Info_Gral, CurrentCompanyId, CurrentUserId, true);

                                    //bool Exists = _ArticlelRepository.FindBy(a => a.Code == Info_Gral.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                                    bool Exists = _ArticlelRepository.FindBy(a => a.Name == Info_Gral.Name && a.Cat_CompanyId_FK == CurrentCompanyId).Any();


                                    if (Exists)
                                    {
                                        ModelState.AddModelError("", Info_Gral.Code + ": " + Resource.ArticleExists);
                                        continue;
                                    }
                                    else
                                    {
                                        string uniqueCode = GenerateUniqueCode();
                                        Add.Code = uniqueCode;
                                        _ArticlelRepository.Add(Add);
                                        _unitOfWork.Commit();
                                    }
                                }
                                catch (Exception e)
                                {

                                    ModelState.AddModelError("", e.Message + " " + Info_Gral.Code + " este codigo no se guardo");
                                }
                            }


                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", e.Message);
                        }

                        #endregion
                        ViewBag.Success = true;
                        Scope.Complete();

                    }
                }
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);

            }

            return View("CIArticles");
        }
        

        //private string GenerateUniqueCode()
        //{

        //    string latestCode = _ArticlelRepository
        //        .OrderByDescending(a => a.Code)
        //        .Select(a => a.Code)
        //        .FirstOrDefault();

        //    if (!string.IsNullOrEmpty(latestCode))
        //    {

        //        string numericPart = latestCode.Substring(3); 
        //        if (int.TryParse(numericPart, out int numericValue))
        //        {

        //            numericValue++;
        //            return "AF" + numericValue.ToString("{0:D4}");
        //        }
        //    }


        //    return "AF0309";
        //}


        private string GenerateUniqueCode()
        {
      
            string format = "AF{0:D4}"; 

 
            var existingCodes = _ArticlelRepository
                .FindBy(a => a.Code.StartsWith("AF"))
                .Select(a => a.Code)
                .ToList(); 

          
            int maxNumericValue = 0;
            foreach (var code in existingCodes)
            {
                if (int.TryParse(code.Substring(2), out int numericValue))
                {
                    maxNumericValue = Math.Max(maxNumericValue, numericValue);
                }
            }

            maxNumericValue++;
            return string.Format(format, maxNumericValue);
        }



        public ActionResult CIWarehouse()
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/CIArticles";
            //ViewBag.ActionMenuOperation = "Write";
            ViewBag.Init = true;
            ViewBag.Success = false;
            ViewBag.Title = Resource.InitialCharge + " " + Resource.Warehouse;

            ViewBag.Action = "CIWarehouse";
            return View("GenericViewIC");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CIWarehouse(HttpPostedFileBase fileUpload)
        {
            try
            {
                string FileExtension = "";
                if (fileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(fileUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                if (fileUpload != null)
                {
                    List<WarehouseVM> List_Warehouse = new List<WarehouseVM>();
                    ISheet sheet_Warehouse;

                    if (FileExtension == ".xls")
                    {
                        HSSFWorkbook hssfwb = new HSSFWorkbook(fileUpload.InputStream);
                        sheet_Warehouse = hssfwb.GetSheet("Warehouse");

                    }
                    else
                    {
                        XSSFWorkbook hssfwb = new XSSFWorkbook(fileUpload.InputStream);
                        sheet_Warehouse = hssfwb.GetSheet("Warehouse");
                    }

                     for (int row = 1; row < sheet_Warehouse.LastRowNum+1; row++)
                        {
                        string _Code = "", _Name = "";
                        int Index = 0;
                        try
                        {
                            if (sheet_Warehouse.GetRow(row) != null)
                            {
                                string Index_txt = ValidateText(sheet_Warehouse.GetRow(row).GetCell(0));
                                if (Index_txt == "" || Index_txt == null)
                                    break;
                                Index = Convert.ToInt32(Index_txt);

                                _Code = ValidateText(sheet_Warehouse.GetRow(row).GetCell(1));
                                if (_Code == null || _Code == "")
                                    break;
                                _Name = ValidateText(sheet_Warehouse.GetRow(row).GetCell(2));
                                string _TypeWarehouse = ValidateText(sheet_Warehouse.GetRow(row).GetCell(3));
                                string _Account = ValidateText(sheet_Warehouse.GetRow(row).GetCell(4));
                                int _ReceptionInitial = Convert.ToInt32(sheet_Warehouse.GetRow(row).GetCell(5).NumericCellValue);
                                int _LoteInitial = Convert.ToInt32(sheet_Warehouse.GetRow(row).GetCell(6).NumericCellValue);
                                string _DoInventory = ValidateText(sheet_Warehouse.GetRow(row).GetCell(7));
                                bool DoInventory = false;
                                if (!string.IsNullOrEmpty(_DoInventory))
                                    DoInventory = int.Parse(_DoInventory) == 1;
                                string _City = ValidateText(sheet_Warehouse.GetRow(row).GetCell(8));
                                string _State = ValidateText(sheet_Warehouse.GetRow(row).GetCell(9));
                                string _Country = ValidateText(sheet_Warehouse.GetRow(row).GetCell(10));
                                string _Street = ValidateText(sheet_Warehouse.GetRow(row).GetCell(11));
                                string _OutNumber = ValidateText(sheet_Warehouse.GetRow(row).GetCell(12));
                                string _InteriorNumber = ValidateText(sheet_Warehouse.GetRow(row).GetCell(13));
                                string _Colony = ValidateText(sheet_Warehouse.GetRow(row).GetCell(14));
                                int _PostalCode = Convert.ToInt32(sheet_Warehouse.GetRow(row).GetCell(15).NumericCellValue);
                                string _PhoneNumber = ValidateText(sheet_Warehouse.GetRow(row).GetCell(16));

                                string _Logistic = ValidateText(sheet_Warehouse.GetRow(row).GetCell(17));
                                bool Logistic = false;
                                if (!string.IsNullOrEmpty(_Logistic))
                                    Logistic = int.Parse(_Logistic) == 1;

                                string _Inspection = ValidateText(sheet_Warehouse.GetRow(row).GetCell(18));
                                bool Inspection = false;
                                if (!string.IsNullOrEmpty(_Inspection))
                                    Inspection = int.Parse(_Inspection) == 1;

                                string _Ubication = ValidateText(sheet_Warehouse.GetRow(row).GetCell(19));
                                bool Ubication = false;
                                if (!string.IsNullOrEmpty(_Ubication))
                                    Ubication = int.Parse(_Ubication) == 1;

                                string _CertificateQuality = ValidateText(sheet_Warehouse.GetRow(row).GetCell(20));
                                bool CertificateQuality = false;
                                if (!string.IsNullOrEmpty(_CertificateQuality))
                                    CertificateQuality = int.Parse(_CertificateQuality) == 1;

                                string _CertificateOrigin = ValidateText(sheet_Warehouse.GetRow(row).GetCell(21));
                                bool CertificateOrigin = false;
                                if (!string.IsNullOrEmpty(_CertificateOrigin))
                                    CertificateOrigin = int.Parse(_CertificateOrigin) == 1;

                                string _Breathalyser = ValidateText(sheet_Warehouse.GetRow(row).GetCell(22));
                                bool Breathalyser = false;
                                if (!string.IsNullOrEmpty(_Breathalyser))
                                    Breathalyser = int.Parse(_Breathalyser) == 1;

                                string _ClassificationBranch = ValidateText(sheet_Warehouse.GetRow(row).GetCell(23));
                                string _TypeBranch = ValidateText(sheet_Warehouse.GetRow(row).GetCell(24));
                                string _TypeProduct = ValidateText(sheet_Warehouse.GetRow(row).GetCell(25));
                                string _Zona = ValidateText(sheet_Warehouse.GetRow(row).GetCell(26));
                                string _Plaza = ValidateText(sheet_Warehouse.GetRow(row).GetCell(27));
                                string _Division = ValidateText(sheet_Warehouse.GetRow(row).GetCell(28));
                                decimal _LimitCash = Convert.ToDecimal(sheet_Warehouse.GetRow(row).GetCell(29) == null ? 0.00 : sheet_Warehouse.GetRow(row).GetCell(29).NumericCellValue);
                                int _Devices = Convert.ToInt32(sheet_Warehouse.GetRow(row).GetCell(30).NumericCellValue);
                                //decimal _Payment = Convert.ToDecimal(sheet_Warehouse.GetRow(row).GetCell(28) == null ? 0.00 : sheet_Warehouse.GetRow(row).GetCell(28).NumericCellValue);
                                string _PriceList = ValidateText(sheet_Warehouse.GetRow(row).GetCell(31));
                                string _PriceListOffer = ValidateText(sheet_Warehouse.GetRow(row).GetCell(32));
                                string _TimeZone = ValidateText(sheet_Warehouse.GetRow(row).GetCell(33));


                                var TypeWarehouse = _TypeWarehouseRepository.GetSingle(a => a.Name == _TypeWarehouse.Trim());
                                var Account = _AccountRepository.GetSingle(a => a.Description == _Account && a.Cat_CompanyId_FK == CurrentCompanyId);
                                var City = _CityRepository.GetSingle(a => a.Name == _City);
                                var State = _StateRepository.GetSingle(a => a.Name == _State);
                                var Country = _CountryRepository.GetSingle(a => a.Name == _Country);
                                var BranchCalssification = _BranchClassificationRepository.GetSingle(a=>a.Name== _ClassificationBranch && a.Cat_CompanyId_FK == CurrentCompanyId);
                                var BranchType = _BranchTypeRepository.GetSingle(a => a.Name == _TypeBranch && a.Cat_CompanyId_FK == CurrentCompanyId);
                                var Zone = _ZoneRepository.GetSingle(a=>a.Name==_Zona && a.Cat_CompanyId_FK == CurrentCompanyId);
                                var Plaza = _PlazaRepository.GetSingle(a=>a.Name==_Plaza && a.Cat_CompanyId_FK == CurrentCompanyId);
                                var Divison = _DivisionRepository.GetSingle(a => a.Name == _Division && a.Cat_CompanyId_FK == CurrentCompanyId);
                                var PriceList = _PriceListRepository.GetSingle(a=>a.Name==_PriceList && a.Cat_CompanyId_FK == CurrentCompanyId);
                                var PriceListOffer = _SpecialOfferRepository.GetSingle(a => a.Name == _PriceListOffer && a.Cat_CompanyId_FK == CurrentCompanyId );
                                var TypeProduct = _TypeProductRepository.GetSingle(a => a.Name == _TypeProduct);
                                ICollection<int> ProductsIds = new List<int> { TypeProduct.Id };
                                

                                WarehouseVM Verify = new WarehouseVM()
                                {
                                    Index = Index,
                                    Code = _Code,
                                    Name = _Name,
                                    TypeWarehouseId = TypeWarehouse.Id,
                                    AccountId = Account.Id,
                                    InitialReceipt = _ReceptionInitial,
                                    InitialLot = _LoteInitial,
                                    DoingInventory = DoInventory,
                                    CityId = City.Id,
                                    StateId=State.Id,
                                    CountryId=Country.Id,
                                    Street = _Street,
                                    OutdoorNumber = _OutNumber,
                                    InteriorNumber = _InteriorNumber,
                                    Colony = _Colony,
                                    PostalCode = _PostalCode,
                                    PhoneNumber = _PhoneNumber,
                                    Logistic = Logistic,
                                    Inspection = Inspection,
                                    Ubication = Ubication,
                                    QualityCertificate = CertificateQuality,
                                    OriginCertificate = CertificateOrigin,
                                    IsABreathalyzer = Breathalyser,
                                    BranchClassificationId = BranchCalssification.Id,
                                    BranchTypeId = BranchType.Id,
                                    ZonaId = Zone.Id,
                                    PlazaId = Plaza.Id,
                                    DivisionId = Divison.Id,
                                    LimitCash = _LimitCash,
                                    LimitEqCredential = _Devices,
                                    Cat_PriceListId = PriceList.Id,
                                    Cat_PLSpeecialOfferId = PriceListOffer.Id,
                                    TimeZoneId = _TimeZone,
                                    TypeProductIds= ProductsIds


                                };

                                var Utility = Verify.GetDataName();
                                var GetNow = Verify.GetType().GetProperties();

                                WarehouseVMValidator Validator = new WarehouseVMValidator();
                                var Result = Validator.Validate(Verify);


                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Almacen-> Index " + Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_Warehouse.Add(Verify);


                            }

                        }
                        catch (Exception e)
                        {

                            ModelState.AddModelError("", "Articulo -> Index " + Index + ": " + e.Message);
                        }
                    }



                }


            }
            catch (Exception ex)
            {

                ModelState.AddModelError("", ex.Message);
            }







            return View("GenericViewIC");
        }

        public ActionResult Customer()
        {
            ViewBag.ActionMenuUrl = "/Admin/Import/Customer";
            ViewBag.ActionMenuOperation = "Write";
            ViewBag.init = true;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Customer(HttpPostedFileBase FileUpload)
        {
            ViewBag.ActionMenuUrl = "/Admin/Import/Customer";
            ViewBag.ActionMenuOperation = "Write";

            ViewBag.init = false;
            bool ReemplazarbicacionError = true;
            try
            {
                char tab = '\u0009';
                string FileExtension = "";
                if (FileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(FileUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                if (FileUpload != null)
                {
                    List<CustomerVM> List_Information = new List<CustomerVM>();
                    List<CustomerShipToVM> List_ShipTo = new List<CustomerShipToVM>();

                    #region Preparing data
                    ISheet sheet_Informacion;
                    ISheet sheet_Direccion;

                    if (FileExtension == ".xls")
                    {
                        HSSFWorkbook hssfwb = new HSSFWorkbook(FileUpload.InputStream);
                        sheet_Informacion = GetSheetByNames(hssfwb, "Informacion", "Information");
                        sheet_Direccion = GetSheetByNames(hssfwb, "Direcciones_Entrega", "Delivery_Address");
                    }
                    else
                    {
                        XSSFWorkbook hssfwb = new XSSFWorkbook(FileUpload.InputStream);
                        sheet_Informacion = GetSheetByNames(hssfwb, "Informacion", "Information");
                        sheet_Direccion = GetSheetByNames(hssfwb, "Direcciones_Entrega", "Delivery_Address");
                    }
                    #endregion

                    #region Information

                    var CompanyData = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);

                    for (int row = 2; row <= sheet_Informacion.LastRowNum; row++)
                    {
                        int Index = 0;
                        try
                        {
                            if (sheet_Informacion.GetRow(row) != null)
                            {

                                if (sheet_Informacion.GetRow(row).GetCell(0) == null)
                                    continue;

                                //Information
                                Index = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(0).NumericCellValue);



                                string CustomerCode = ValidateText(sheet_Informacion.GetRow(row).GetCell(1));


                                if (CustomerCode == null || CustomerCode == "")
                                    break;

                                string _Name = ValidateText(sheet_Informacion.GetRow(row).GetCell(2));
                                int _Active = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(3).NumericCellValue);
                                int _Foreign = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(4).NumericCellValue);
                                int _Factoring = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(5).NumericCellValue);
                                string _UserInCharge = ValidateText(sheet_Informacion.GetRow(row).GetCell(6));
                                string _CreditDays = ValidateText(sheet_Informacion.GetRow(row).GetCell(7));
                                string _PaymentMethod = ValidateText(sheet_Informacion.GetRow(row).GetCell(8));
                                string _WayToPay = ValidateText(sheet_Informacion.GetRow(row).GetCell(9));
                                string _CFDIUse = ValidateText(sheet_Informacion.GetRow(row).GetCell(10));
                                string _Currency = ValidateText(sheet_Informacion.GetRow(row).GetCell(11));
                                string _Incoterm = ValidateText(sheet_Informacion.GetRow(row).GetCell(12));
                                int _InvoiceType = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(13).NumericCellValue);
                                int _Suspended = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(14).NumericCellValue);

                                //Account information
                                string _Account = ValidateText(sheet_Informacion.GetRow(row).GetCell(15));

                                //Address
                                string _Country = ValidateText(sheet_Informacion.GetRow(row).GetCell(16));
                                string _State = ValidateText(sheet_Informacion.GetRow(row).GetCell(17));
                                string _City = ValidateText(sheet_Informacion.GetRow(row).GetCell(18));
                                string _Street = ValidateText(sheet_Informacion.GetRow(row).GetCell(19));
                                string _OutdoorNumber = ValidateText(sheet_Informacion.GetRow(row).GetCell(20));
                                string _InternalNumber = ValidateText(sheet_Informacion.GetRow(row).GetCell(21));
                                string _ReferenceStreet = ValidateText(sheet_Informacion.GetRow(row).GetCell(22));
                                string _Colony = ValidateText(sheet_Informacion.GetRow(row).GetCell(23));
                                string _ZipCode = ValidateText(sheet_Informacion.GetRow(row).GetCell(24));
                                string _Phone = ValidateText(sheet_Informacion.GetRow(row).GetCell(25));
                                string _Email = ValidateText(sheet_Informacion.GetRow(row).GetCell(26));
                                string _ContactName = ValidateText(sheet_Informacion.GetRow(row).GetCell(27));

                                //Logitics Info
                                string Contact_PhoneLogitics = ValidateText(sheet_Informacion.GetRow(row).GetCell(28));
                                string Contact_ContactInfoLogitics = ValidateText(sheet_Informacion.GetRow(row).GetCell(29));
                                string Contact_EmailLogitics = ValidateText(sheet_Informacion.GetRow(row).GetCell(30));

                                //Accounting Info
                                string Contact_PhoneAccounting = ValidateText(sheet_Informacion.GetRow(row).GetCell(31));
                                string Contact_ContactAccounting = ValidateText(sheet_Informacion.GetRow(row).GetCell(32));
                                string Contact_EmailAccounting = ValidateText(sheet_Informacion.GetRow(row).GetCell(33));

                                //Bill To
                                string _RFC = ValidateText(sheet_Informacion.GetRow(row).GetCell(34));
                                string _LegalName = ValidateText(sheet_Informacion.GetRow(row).GetCell(35));
                                string Bill_Country = ValidateText(sheet_Informacion.GetRow(row).GetCell(36));
                                string Bill_State = ValidateText(sheet_Informacion.GetRow(row).GetCell(37));
                                string Bill_City = ValidateText(sheet_Informacion.GetRow(row).GetCell(38));
                                string Bill_Street = ValidateText(sheet_Informacion.GetRow(row).GetCell(39));
                                string Bill_OutdoorNumber = ValidateText(sheet_Informacion.GetRow(row).GetCell(40));
                                string Bill_InternalNumber = ValidateText(sheet_Informacion.GetRow(row).GetCell(41));
                                string Bill_ReferenceStreet = ValidateText(sheet_Informacion.GetRow(row).GetCell(42));
                                string Bill_Colony = ValidateText(sheet_Informacion.GetRow(row).GetCell(43));
                                string Bill_ZipCode = ValidateText(sheet_Informacion.GetRow(row).GetCell(44));


                                //Search for necessary data


                                _Country = _Country.Replace(tab.ToString(), "");
                                _State = _State.Replace(tab.ToString(), "");
                                _City = _City.Replace(tab.ToString(), "");

                                Bill_Country = Bill_Country.Replace(tab.ToString(), "");
                                Bill_State = Bill_State.Replace(tab.ToString(), "");
                                Bill_City = Bill_City.Replace(tab.ToString(), "");

                                var ManagerSearch = _UserRepository.GetSingle(a => a.UserName == _UserInCharge.Trim());
                                var CreditDaysSearch = _PaymentTermsRepository.GetSingle(a => a.Code == _CreditDays.Trim());
                                var PaymentMethodSearch = _SAT_PaymentMethodRepository.GetSingle(a => a.Code == _PaymentMethod.Trim());
                                var WayToPaySearch = _SAT_WayToPayRepository.GetSingle(a => a.Name == _WayToPay.Trim());
                                var CFDISearch = _SAT_UseCFDIRepository.GetSingle(a => a.Code == _CFDIUse.Trim());
                                var CurrencySearch = _CurrencyRepository.GetSingle(a => a.Code == _Currency.Trim());
                                var IncotermSearch = _IncotermRepository.GetSingle(a => a.Code == _Incoterm.Trim());
                                var AccountSearch = _AccountRepository.GetSingle(a => a.Description == _Account.Trim());
                                var CountrySearch = _CountryRepository.GetSingle(a => a.Name == _Country.Trim());
                                var StateSearch = _StateRepository.GetSingle(a => a.Name == _State.Trim());
                                var CitySearch = _CityRepository.GetSingle(a => a.Name == _City.Trim());
                                var Bill_CountrySearch = _CountryRepository.GetSingle(a => a.Name == Bill_Country.Trim());
                                var Bill_StateSearch = _StateRepository.GetSingle(a => a.Name == Bill_State.Trim());
                                var Bill_CitySearch = _CityRepository.GetSingle(a => a.Name == Bill_City.Trim());


                                //credit Limit
                                int CreditLimnit = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(45).NumericCellValue);
                                double? ValueCreditLimit = 0, CreditUse = 0;
                                if (CreditLimnit != 0)
                                {
                                    ValueCreditLimit = sheet_Informacion.GetRow(row).GetCell(46).NumericCellValue;
                                    CreditUse = sheet_Informacion.GetRow(row).GetCell(47).NumericCellValue;
                                }



                                string TypeCustomerCode = ValidateText(sheet_Informacion.GetRow(row).GetCell(48));

                                int? TypeCustomer = string.IsNullOrEmpty(TypeCustomerCode) ? null : _CustomerTypeRepository.FindBy(a => a.Code == TypeCustomerCode).FirstOrDefault()?.Id;
                                int _SendmailExternal = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(49).NumericCellValue);
                                int _Notifi_cxc = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(50).NumericCellValue);
                                string _TaxRegimenFiscal= ValidateText(sheet_Informacion.GetRow(row).GetCell(51));

                                var taxRegimen = _SAT_TaxRegimeRespository.GetSingle(a => a.Code == _TaxRegimenFiscal);

                                
                                CustomerVM Verify = new CustomerVM()
                                {
                                    Index = Index,
                                    Code = CustomerCode,
                                    Cat_CompanyId = CurrentCompanyId,
                                    Name = _Name,
                                    Active = _Active == 1,
                                    Foreign = _Foreign == 1,
                                    Factoring = _Factoring == 1,
                                    Admin_UserManagerId = ManagerSearch?.Id,
                                    Cat_PaymentTermsId = CreditDaysSearch?.Id,
                                    Cat_SAT_PaymentMethodId = PaymentMethodSearch?.Id,
                                    Cat_SAT_WayToPayId = WayToPaySearch?.Id,
                                    Cat_SAT_UseCFDIId = CFDISearch?.Id,
                                    Cat_CurrencyId = CurrencySearch?.Id,
                                    Cat_IncotermId = IncotermSearch?.Id,
                                    ReportES_IN = _InvoiceType == 1 ? true : false,
                                    Suspended = _Suspended == 1 ? true : false,
                                    AccountId = AccountSearch?.Id,
                                    Cat_CountryId = CountrySearch == null && ReemplazarbicacionError ? CompanyData.City.State.Cat_CountryId_FK : CountrySearch.Id,
                                    Cat_StateId = StateSearch == null && ReemplazarbicacionError ? CompanyData.City.Cat_StateId_FK : StateSearch.Id,
                                    Cat_CityId = CitySearch == null && ReemplazarbicacionError ? CompanyData.Cat_CityId_FK : CitySearch.Id,
                                    Street = _Street,
                                    OutdoorNumber = _OutdoorNumber,
                                    InteriorNumber = _InternalNumber,
                                    ReferenceStreet = _ReferenceStreet,
                                    Colony = _Colony,
                                    PostalCode = _ZipCode,
                                    PhoneNumber = _Phone,
                                    Email = _Email,
                                    Contact_Name = _ContactName,
                                    PhoneNumberLogistics = Contact_PhoneLogitics,
                                    Contact_NameLogistics = Contact_ContactInfoLogitics,
                                    EmailLogistics = Contact_EmailLogitics,
                                    PhoneNumberAccounting = Contact_PhoneAccounting,
                                    Contact_NameAccounting = Contact_ContactAccounting,
                                    EmailAccounting = Contact_EmailAccounting,
                                    RFC = _RFC,
                                    CreditLimit = CreditLimnit == 1,
                                    CreditLimitValue = decimal.Parse((ValueCreditLimit == null ? 1 : ValueCreditLimit.Value).ToString()),
                                    InsuranceCompanyCredit= decimal.Parse((ValueCreditLimit == null ? 1 : ValueCreditLimit.Value).ToString()),
                                    CreditUsed = decimal.Parse((ValueCreditLimit == null ? 1 : (CreditUse != null ? CreditUse.Value : 0)).ToString()),
                                    CustomerTypeId = TypeCustomer,
                                    ExternalEmailSend = (_SendmailExternal == 1),
                                    CXC_Expired = (_Notifi_cxc == 1),
                                    SAT_TaxRegimeId= taxRegimen?.Id,
                                    CustomerBillTo = new CustomerBillToVM()
                                    {
                                        Index = Index,
                                        Code = CustomerCode,
                                        RFC = _RFC,
                                        LegalName = _LegalName,
                                        //Cat_CountryId = Bill_CountrySearch?.Id,
                                        //Cat_StateId = Bill_StateSearch?.Id,
                                        //Cat_CityId = Bill_CitySearch?.Id,
                                        Cat_CountryId = Bill_CountrySearch == null && ReemplazarbicacionError ? CompanyData.City.State.Cat_CountryId_FK : Bill_CountrySearch.Id,
                                        Cat_StateId = Bill_StateSearch == null && ReemplazarbicacionError ? CompanyData.City.Cat_StateId_FK : Bill_StateSearch.Id,
                                        Cat_CityId = Bill_CitySearch == null && ReemplazarbicacionError ? CompanyData.Cat_CityId_FK : Bill_CitySearch.Id,
                                        Street = Bill_Street,
                                        OutdoorNumber = Bill_OutdoorNumber,
                                        InteriorNumber = Bill_InternalNumber,
                                        ReferenceStreet = Bill_ReferenceStreet,
                                        Colony = Bill_Colony,
                                        PostalCode = Bill_ZipCode
                                    }
                                };

                                var Utility = Verify.GetNames();
                                var GetNow = Verify.GetType().GetProperties();

                                CustomerVMValidator Validator = new CustomerVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Index " + Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);




                                List_Information.Add(Verify);
                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", Resource.Information + " Index " + Index + ": " + e.Message);
                        }
                    }
                    #endregion

                    #region Ship Addresses
                    for (int row = 3; row < sheet_Direccion.LastRowNum; row++)
                    {
                        int Index = 0;


                        try
                        {
                            if (sheet_Direccion.GetRow(row) != null)
                            {

                                Index = Convert.ToInt32(sheet_Direccion.GetRow(row).GetCell(0).NumericCellValue);
                                string CustomerCode = ValidateText(sheet_Direccion.GetRow(row).GetCell(1));
                                if (CustomerCode == null || CustomerCode == "")
                                    break;
                                string _Name = ValidateText(sheet_Direccion.GetRow(row).GetCell(2));
                                string _TypeOperation = ValidateText(sheet_Direccion.GetRow(row).GetCell(3));
                                string _TaxId = ValidateText(sheet_Direccion.GetRow(row).GetCell(4));
                                string _InvoiceLegend = sheet_Direccion.GetRow(row).GetCell(5).StringCellValue;
                                string _Country = sheet_Direccion.GetRow(row).GetCell(6).StringCellValue;
                                string _State = sheet_Direccion.GetRow(row).GetCell(7).StringCellValue;
                                string _City = sheet_Direccion.GetRow(row).GetCell(8).StringCellValue;
                                string _Street = sheet_Direccion.GetRow(row).GetCell(9).StringCellValue;
                                string _OutdoorNumber = ValidateText(sheet_Direccion.GetRow(row).GetCell(10));
                                string _InternalNumber = ValidateText(sheet_Direccion.GetRow(row).GetCell(11));
                                string _ReferenceStreet = sheet_Direccion.GetRow(row).GetCell(12).StringCellValue;
                                string _Colony = sheet_Direccion.GetRow(row).GetCell(13).StringCellValue;
                                string _ZipCode = ValidateText(sheet_Direccion.GetRow(row).GetCell(14));
                                string _Phone = ValidateText(sheet_Direccion.GetRow(row).GetCell(15));
                                int _Active = Convert.ToInt32(sheet_Direccion.GetRow(row).GetCell(16).NumericCellValue);

                                _Country = _Country.Replace(tab.ToString(), "");
                                _State = _State.Replace(tab.ToString(), "");
                                _City = _City.Replace(tab.ToString(), "");

                                var LegendSearch = _LegendInvoiceRepository.GetSingle(a => a.Name == _InvoiceLegend.Trim());
                                var OperationSearch = _CustomsRegimeRepository.GetSingle(a => a.Name == _TypeOperation.Trim());
                                var CountrySearch = _CountryRepository.GetSingle(a => a.Name == _Country.Trim());
                                var StateSearch = _StateRepository.GetSingle(a => a.Name == _State.Trim());
                                var CitySearch = _CityRepository.GetSingle(a => a.Name == _City.Trim());

                                CustomerShipToVM Verify = new CustomerShipToVM()
                                {
                                    Index = Index,
                                    Code = CustomerCode,
                                    Name = _Name,
                                    TypeOperationId = OperationSearch?.Id,
                                    RFC = _TaxId,
                                    LegendInvoiceId = LegendSearch?.Id,
                                    //Cat_CountryId = CountrySearch?.Id,
                                    //Cat_StateId = StateSearch?.Id,
                                    //Cat_CityId = CitySearch?.Id,
                                    Cat_CountryId = CountrySearch == null && ReemplazarbicacionError ? CompanyData.City.State.Cat_CountryId_FK : CountrySearch.Id,
                                    Cat_StateId = StateSearch == null && ReemplazarbicacionError ? CompanyData.City.Cat_StateId_FK : StateSearch.Id,
                                    Cat_CityId = CitySearch == null && ReemplazarbicacionError ? CompanyData.Cat_CityId_FK : CitySearch.Id,
                                    Street = _Street,
                                    OutdoorNumber = _OutdoorNumber,
                                    InteriorNumber = _InternalNumber,
                                    ReferenceStreet = _ReferenceStreet,
                                    Colony = _Colony,
                                    PostalCode = _ZipCode,
                                    Phones = _Phone,
                                    Active = _Active == 1
                                };

                                var Utility = Verify.GetShipToNames();
                                var GetNow = Verify.GetType().GetProperties();

                                CustomerShipToVMValidator Validator = new CustomerShipToVMValidator();
                                var Result = Validator.Validate(Verify);

                                foreach (var item in Result.Errors)
                                    ModelState.AddModelError("", "Index " + Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                                List_ShipTo.Add(Verify);
                            }
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", Resource.DeliveryAddresses + " Index " + Index + ": " + ex.Message);
                        }
                    }
                    #endregion


                    #region Saving
                    if (ModelState.IsValid)
                    {
                        using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                        {
                            try
                            {
                                foreach (var InfoGral in List_Information)
                                {
                                    InfoGral.CustomerShipTo = List_ShipTo.Where(a => a.Code == InfoGral.Code).ToList();


                                    //if (List_ShipTo == null || List_ShipTo.Count == 0)
                                    //{
                                    //    ModelState.AddModelError("", Resource.DeliveryAddresses + " " + Resource.NotFound + " " + Resource.DataNoUploaded);
                                    //    break;
                                    //}

                                    Customer AddCustomer = new Customer();
                                    AddCustomer.UpdateCustomer(InfoGral, CurrentUserId, true);

                                    AddCustomer.CreditLimit = InfoGral.CreditLimit;
                                    AddCustomer.CreditLimitValue = InfoGral.CreditLimit ? InfoGral.CreditLimitValue : 0;
                                    AddCustomer.CreditUsed = InfoGral.CreditUsed;
                                    AddCustomer.InsuranceCompanyCredit= InfoGral.CreditLimit ? InfoGral.InsuranceCompanyCredit : 0;

                                    CustomerBillTo AddBill = new CustomerBillTo();
                                    AddBill.UpdateCustomerBillTo(InfoGral.CustomerBillTo, CurrentUserId, AddCustomer.Id, true);

                                    CustomerShipTo AddShip = new CustomerShipTo();
                                    AddShip.NewCustomerShipTo(InfoGral, AddCustomer.Id, CurrentUserId);

                                    bool Exists = _CustomerRepository.GetAll().Where(a => a.Code == InfoGral.Code).Any();
                                    if (Exists)
                                    {
                                        ModelState.AddModelError("", Resource.CustomerCode + ": " + InfoGral.Code + ", " + Resource.CodeExists);
                                        continue;
                                    }
                                    else if (_CustomerRepository.RFCExists(AddCustomer.RFC, AddCustomer.Id, CurrentCompanyId))
                                    {
                                        ModelState.AddModelError("", Resource.CustomerCode + ": " + InfoGral.Code + ", " + Resource.RFCExists);
                                        continue;
                                    }
                                    else
                                    {
                                        _CustomerRepository.Add(AddCustomer);
                                        _CustomerBillToRepository.Add(AddBill);
                                        _CustomerShipToRepository.Add(AddShip);

                                        _unitOfWork.Commit();
                                    }
                                }

                                Scope.Complete();
                            }
                            catch (Exception e)
                            {
                                ModelState.AddModelError("", Resource.Save + " " + e.Message);
                            }


                        }
                    }
                    #endregion

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View();
        }

        public ActionResult Provider()
        {
            ViewBag.ActionMenuUrl = "/Admin/Import/Provider";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Provider(HttpPostedFileBase fileUpload)
        {
            ViewBag.ActionMenuUrl = "/Admin/Import/Provider";
            ViewBag.ActionMenuOperation = "Write";

            try
            {
                string FileExtension = "";
                if (fileUpload == null)
                {
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                    return View();
                }
                else
                {
                    FileExtension = Path.GetExtension(fileUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                List<ProviderVM> List_Provider = new List<ProviderVM>();

                #region Preparing data
                ISheet sheet_Informacion;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(fileUpload.InputStream);
                    sheet_Informacion = GetSheetByNames(hssfwb, "Informacion", "Information");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(fileUpload.InputStream);
                    sheet_Informacion = GetSheetByNames(hssfwb, "Informacion", "Information");
                }
                #endregion

                #region Information
                for (int row = 3; row < sheet_Informacion.LastRowNum; row++)
                {
                    int Index = 0;
                    try
                    {

                        if (sheet_Informacion.GetRow(row) != null)
                        {
                            //Informacion
                            //Index = 
                            var indexVal = ValidateText(sheet_Informacion.GetRow(row).GetCell(0));

                            if (indexVal != "")
                                Index = int.Parse(indexVal);
                            else
                                break;

                            string ProviderCode = ValidateText(sheet_Informacion.GetRow(row).GetCell(1));
                            if (ProviderCode == null || ProviderCode == "")
                                break;


                            string _Name = ValidateText(sheet_Informacion.GetRow(row).GetCell(2));
                            string _RFC = ValidateText(sheet_Informacion.GetRow(row).GetCell(3));
                            string _LegalName = ValidateText(sheet_Informacion.GetRow(row).GetCell(4));
                            string _PaymentTerms = ValidateText(sheet_Informacion.GetRow(row).GetCell(5));
                            string _Currency = ValidateText(sheet_Informacion.GetRow(row).GetCell(6));
                            string _Manager = ValidateText(sheet_Informacion.GetRow(row).GetCell(7));
                            string _Group = ValidateText(sheet_Informacion.GetRow(row).GetCell(8));
                            int _Active = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(9).NumericCellValue);
                            int _Foreign = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(10).NumericCellValue);
                            int _Indirect = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(11).NumericCellValue);
                            int _Retention = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(12).NumericCellValue);
                            int _Factoring = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(13).NumericCellValue);

                            //Account info
                            string _AccountingAccount = ValidateText(sheet_Informacion.GetRow(row).GetCell(14)).Trim();
                            string _ExpensesAccount = ValidateText(sheet_Informacion.GetRow(row).GetCell(15));
                            int _AduanalAgent = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(16).NumericCellValue);
                            string _AduanalAccount = ValidateText(sheet_Informacion.GetRow(row).GetCell(17));
                            string _PedimentAccount = ValidateText(sheet_Informacion.GetRow(row).GetCell(18));

                            //Fiscal address
                            string Fiscal_Country = ValidateText(sheet_Informacion.GetRow(row).GetCell(19));
                            string Fiscal_State = ValidateText(sheet_Informacion.GetRow(row).GetCell(20));
                            string Fiscal_City = ValidateText(sheet_Informacion.GetRow(row).GetCell(21));
                            string Fiscal_Street = ValidateText(sheet_Informacion.GetRow(row).GetCell(22));
                            string Fiscal_OutdoorNumber = ValidateText(sheet_Informacion.GetRow(row).GetCell(23));
                            string Fiscal_InternalNumber = ValidateText(sheet_Informacion.GetRow(row).GetCell(24));
                            string Fiscal_Colony = ValidateText(sheet_Informacion.GetRow(row).GetCell(25));
                            string Fiscal_ZipCode = ValidateText(sheet_Informacion.GetRow(row).GetCell(26));
                            string Fiscal_ReferenceStreet = ValidateText(sheet_Informacion.GetRow(row).GetCell(27));
                            string Fiscal_Phone = ValidateText(sheet_Informacion.GetRow(row).GetCell(28));

                            //Shipping Address
                            string Ship_Name = ValidateText(sheet_Informacion.GetRow(row).GetCell(29));
                            string Ship_Country = ValidateText(sheet_Informacion.GetRow(row).GetCell(30));
                            string Ship_State = ValidateText(sheet_Informacion.GetRow(row).GetCell(31));
                            string Ship_City = ValidateText(sheet_Informacion.GetRow(row).GetCell(32));
                            string Ship_Street = ValidateText(sheet_Informacion.GetRow(row).GetCell(33));
                            string Ship_OutdoorNumber = ValidateText(sheet_Informacion.GetRow(row).GetCell(34));
                            string Ship_InternalNumber = ValidateText(sheet_Informacion.GetRow(row).GetCell(35));
                            string Ship_Colony = ValidateText(sheet_Informacion.GetRow(row).GetCell(36));
                            string ShipZIpCOde = ValidateText(sheet_Informacion.GetRow(row).GetCell(37));

                            int? Ship_ZipCode = null; //(ShipZIpCOde!""? Convert.ToInt32(ShipZIpCOde):null);
                            if (!ShipZIpCOde.IsEmpty())
                                Ship_ZipCode = int.Parse(ShipZIpCOde);


                            string Ship_ReferenceStreet = ValidateText(sheet_Informacion.GetRow(row).GetCell(38));
                            string Ship_Phone = ValidateText(sheet_Informacion.GetRow(row).GetCell(39));

                            //Contact Info
                            string Contact_Phone = ValidateText(sheet_Informacion.GetRow(row).GetCell(40));
                            string Contact_ContactInfo = ValidateText(sheet_Informacion.GetRow(row).GetCell(41));
                            string Contact_Email = ValidateText(sheet_Informacion.GetRow(row).GetCell(42));


                            //Logitics Info
                            string Contact_PhoneLogitics = ValidateText(sheet_Informacion.GetRow(row).GetCell(43));
                            string Contact_ContactInfoLogitics = ValidateText(sheet_Informacion.GetRow(row).GetCell(44));
                            string Contact_EmailLogitics = ValidateText(sheet_Informacion.GetRow(row).GetCell(45));

                            //Accounting Info
                            string Contact_PhoneAccounting = ValidateText(sheet_Informacion.GetRow(row).GetCell(46));
                            string Contact_ContactAccounting = ValidateText(sheet_Informacion.GetRow(row).GetCell(47));
                            string Contact_EmailAccounting = ValidateText(sheet_Informacion.GetRow(row).GetCell(48));

                            //Account Payment
                            string Account_MXN = ValidateText(sheet_Informacion.GetRow(row).GetCell(49));
                            string Account_USD = ValidateText(sheet_Informacion.GetRow(row).GetCell(50));
                            string Account_EUR = ValidateText(sheet_Informacion.GetRow(row).GetCell(51));

                            string Position1 = "", Position2 = "", Position3 = "", Position4 = "";

                            if (_AccountingAccount != "")
                            {
                                int i = 0;
                                foreach (var item in _AccountingAccount.Split('-'))
                                {

                                    switch (i)
                                    {
                                        case 0:
                                            Position1 = item.Trim();
                                            break;
                                        case 1:
                                            Position2 = item.Trim();
                                            break;
                                        case 2:
                                            Position3 = item.Trim();
                                            break;
                                        case 3:
                                            Position4 = item.Trim();
                                            break;
                                    }
                                    i++;
                                }
                            }

                            var Search_AccountingAccount = _AccountRepository.GetSingle(a => a.Position1 == Position1 && a.Position2 == Position2 && a.Position3 == Position3 && a.Position4 == Position4);

                            //Search for necessary data
                            var Search_PaymentTerms = _PaymentTermsRepository.GetSingle(a => a.Code == _PaymentTerms.Trim());
                            var Search_Currency = _CurrencyRepository.GetSingle(a => a.Code == _Currency.Trim());
                            var Search_Manager = _UserRepository.GetSingle(a => a.UserName == _Manager.Trim());
                            var Search_Group = _GroupRepository.FindBy(a => a.Code == _Group.Trim());

                            var Search_ExpensesAccount = _AccountRepository.GetSingle(a => a.Description == _ExpensesAccount.Trim());


                            string AA_Position1 = "", AA_Position2 = "", AA_Position3 = "", AA_Position4 = "";

                            if (_AduanalAccount != "")
                            {
                                int i = 0;
                                foreach (var item in _AduanalAccount.Split('-'))
                                {

                                    switch (i)
                                    {
                                        case 0:
                                            AA_Position1 = item.Trim();
                                            break;
                                        case 1:
                                            AA_Position2 = item.Trim();
                                            break;
                                        case 2:
                                            AA_Position3 = item.Trim();
                                            break;
                                        case 3:
                                            AA_Position4 = item.Trim();
                                            break;
                                    }
                                    i++;
                                }
                            }

                            var Search_AduanalAccount = _AccountRepository.GetSingle(a => a.Position1 == AA_Position1 && a.Position2 == AA_Position2 && a.Position3 == AA_Position3 && a.Position4 == AA_Position4);

                            //var Search_AduanalAccount = _AccountRepository.GetSingle(a => a.Description == _AduanalAccount.Trim());

                            string PA_Position1 = "", PA_Position2 = "", PA_Position3 = "", PA_Position4 = "";

                            if (_PedimentAccount != "")
                            {
                                int i = 0;
                                foreach (var item in _PedimentAccount.Split('-'))
                                {

                                    switch (i)
                                    {
                                        case 0:
                                            PA_Position1 = item.Trim();
                                            break;
                                        case 1:
                                            PA_Position2 = item.Trim();
                                            break;
                                        case 2:
                                            PA_Position3 = item.Trim();
                                            break;
                                        case 3:
                                            PA_Position4 = item.Trim();
                                            break;
                                    }
                                    i++;
                                }
                            }
                            var Search_PedimentAccount = _AccountRepository.GetSingle(a => a.Position1 == PA_Position1 && a.Position2 == PA_Position2 && a.Position3 == PA_Position3 && a.Position4 == PA_Position4);
                            //var Search_PedimentAccount = _AccountRepository.GetSingle(a => a.Description == _PedimentAccount.Trim());
                            var Search_FiscalCountry = _CountryRepository.GetSingle(a => a.Name == Fiscal_Country.Trim());
                            var search_FiscalState = _StateRepository.GetSingle(a => a.Name == Fiscal_State.Trim());
                            var Search_FiscalCity = _CityRepository.GetSingle(a => a.Name == Fiscal_City.Trim());
                            var Search_ShipCountry = _CountryRepository.GetSingle(a => a.Name == Ship_Country.Trim());
                            var Search_ShipState = _StateRepository.GetSingle(a => a.Name == Ship_State.Trim());
                            var Search_ShipCity = _CityRepository.GetSingle(a => a.Name == Ship_City.Trim());

                            ProviderVM Verify = new ProviderVM()
                            {
                                CompanyId = CurrentCompanyId,
                                Index = Index,
                                Code = ProviderCode,
                                Name = _Name,
                                RFC = _RFC,
                                LegalName = _LegalName,
                                PaymentTermId = Search_PaymentTerms?.Id,
                                CurrencyId = Search_Currency?.Id,
                                UserInChargeId = Search_Manager?.Id,
                                GroupIds = Search_Group?.Select(a => a.Id).ToList(),
                                //LogisticIds = Search_Group?.Select(a => a.Id).ToList(),
                                Active = _Active == 1,
                                Foreign = _Foreign == 1,
                                Indirect = _Indirect == 1,
                                Retention = _Retention == 1,
                                Factoring = _Factoring == 1,
                                AccountId = Search_AccountingAccount?.Id,
                                Account_ExpenseId = Search_ExpensesAccount?.Id,
                                CustomsBroker = _AduanalAgent == 1,
                                AccountAAId = Search_AduanalAccount?.Id,
                                AccountPedId = Search_PedimentAccount?.Id,
                                CountryId = Search_FiscalCountry?.Id,
                                StateId = search_FiscalState?.Id,
                                CityId = Search_FiscalCity?.Id,
                                Street = Fiscal_Street,
                                OutdoorNumber = Fiscal_OutdoorNumber,
                                InteriorNumber = Fiscal_InternalNumber,
                                Colony = Fiscal_Colony,
                                PostalCode = Fiscal_ZipCode,
                                ReferenceStreet = Fiscal_ReferenceStreet,
                                PhoneNumber = Fiscal_Phone,
                                Shipto_Name_Address = Ship_Name,
                                Shipto_CountryId = Search_ShipCountry?.Id,
                                Shipto_StateId = Search_ShipState?.Id,
                                Shipto_Cat_CityId = Search_ShipCity?.Id,
                                Shipto_Street = Ship_Street,
                                Shipto_OutdoorNumber = Ship_OutdoorNumber,
                                Shipto_InteriorNumber = Ship_InternalNumber,
                                Shipto_Colony = Ship_Colony,
                                Shipto_PostalCode = Ship_ZipCode,
                                Shipto_ReferenceStreet = Ship_ReferenceStreet,
                                Shipto_PhoneNumber = Ship_Phone,
                                Contact = Contact_ContactInfo,
                                Email = Contact_Email,
                                PhoneNumberLogistics = Contact_PhoneLogitics,
                                Contact_NameLogistics = Contact_ContactInfoLogitics,
                                EmailLogistics = Contact_EmailLogitics,
                                PhoneNumberAccounting = Contact_PhoneAccounting,
                                Contact_NameAccounting = Contact_ContactAccounting,
                                EmailAccounting = Contact_EmailAccounting,
                                AccountToPaid_MXN = Account_MXN,
                                AccountToPaid_USD = Account_USD,
                                AccountToPaid_EUR = Account_EUR
                        };
                            var Utility = Verify.GetDataUtility();
                            var GetNow = Verify.GetType().GetProperties();

                            ProviderVMValidator Validator = new ProviderVMValidator();
                            var Result = Validator.Validate(Verify);


                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Index " + Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_Provider.Add(Verify);
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Index " + Index + ": " + e.Message);
                    }
                }
                #endregion

                foreach (var item in List_Provider)
                {


                    bool Exists = _ProviderRepository.FindBy(a => a.Code == item.Code && a.Cat_CompanyId_FK == CurrentCompanyId).Any();
                    if (Exists)
                        ModelState.AddModelError("", "Index " + item.Index + ": " + item.Code + ", " + Resource.CodeExists + " " + Resource.DataNoUploaded);

                    if (_ProviderRepository.RfCcExists(item.RFC, null, CurrentCompanyId))
                        ModelState.AddModelError("", "Index " + item.Index + ": " + item.Code + ", " + Resource.RFCExists + " " + Resource.DataNoUploaded);


                }

                #region Saving

                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        try
                        {
                            foreach (var item in List_Provider)
                            {
                                Provider AddProvider = new Provider();
                                AddProvider.UpdateProvider(item, CurrentUserId, true, true);

                                _ProviderRepository.Add(AddProvider);
                                _unitOfWork.Commit();
                            }

                            Scope.Complete();
                        }

                        catch (Exception e)
                        {
                            ModelState.AddModelError("", Resource.SavingError + ": " + e.Message);
                        }

                    }
                }
                #endregion
            }

            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View();
        }

        public ActionResult ArticleType()
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/GenericCatalog";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ArticleType(HttpPostedFileBase FileUpload)
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/GenericCatalog";
            try
            {
                string FileExtension = "";
                if (FileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(FileUpload.FileName);
                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                List<GenericCatalogVM> List_Generic = new List<GenericCatalogVM>();

                #region Prepaging data
                ISheet sheet_Catalog;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(FileUpload.InputStream);
                    sheet_Catalog = hssfwb.GetSheet("Catalogo");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(FileUpload.InputStream);
                    sheet_Catalog = hssfwb.GetSheet("Catalogo");
                }
                #endregion

                #region Catalog Information
                for (int row = 3; row < sheet_Catalog.LastRowNum; row++)
                {
                    int _Index = 0;
                    string _Description = "";
                    try
                    {
                        if (sheet_Catalog.GetRow(row) != null)
                        {
                            _Index = Convert.ToInt32(sheet_Catalog.GetRow(row).GetCell(0).NumericCellValue);
                            string _Code = ValidateText(sheet_Catalog.GetRow(row).GetCell(1));
                            if (_Code == null || _Code == "")
                                break;
                            string _Name = sheet_Catalog.GetRow(row).GetCell(2).StringCellValue;
                            _Description = sheet_Catalog.GetRow(row).GetCell(3).StringCellValue;
                            int _Active = Convert.ToInt32(sheet_Catalog.GetRow(row).GetCell(4).NumericCellValue);

                            GenericCatalogVM Verify = new GenericCatalogVM()
                            {
                                Index = _Index,
                                Code = _Code,
                                Name = _Name,
                                Description = _Description,
                                Active = _Active == 1 ? true : false
                            };

                            var Utility = Verify.GetNames();
                            var GetNow = Verify.GetType().GetProperties();

                            GenericCatalogVMValidator Validator = new GenericCatalogVMValidator();
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Index " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_Generic.Add(Verify);
                        }


                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Index: " + _Index + ", " + e.Message);
                    }
                }
                #endregion

                #region Save
                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        try
                        {
                            foreach (var item in List_Generic)
                            {
                                Model.Type AddArticleType = new Model.Type();
                                AddArticleType.UpdateArticleType(item, CurrentUserId, CurrentCompanyId, true);

                                bool Exists = _TypeRepository.GetAll().Where(a => a.Code == item.Code).Any();
                                if (Exists)
                                {
                                    ModelState.AddModelError("", "Index " + item.Index + ": " + item.Code + " " + Resource.CodeExists);
                                    break;
                                }
                                else
                                {
                                    _TypeRepository.Add(AddArticleType);
                                    _unitOfWork.Commit();
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", e.Message);
                        }
                        Scope.Complete();
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View();
        }

        public ActionResult Sales()
        {
            //ViewBag.ActionMenuUrl = "Admin/Import/Sales";
            ViewBag.CountSalesSave = 0;
            ViewBag.CountNotSalesSave = 0;
            ViewBag.ItWasSentToSave = false;
            ViewBag.init = true;
            return View();
        }

        [HttpPost]

        [ValidateAntiForgeryToken]
        public ActionResult Sales(HttpPostedFileBase FileUpload)
        {
            int CountSalesSave = 0, CountNotSalesSave = 0;

            string FileExtension = "";
            if (FileUpload == null)
                ModelState.AddModelError("", Resource.YouMustSelectAFile);
            else
            {
                FileExtension = Path.GetExtension(FileUpload.FileName);

                if (FileExtension != ".xls" && FileExtension != ".xlsx")
                    ModelState.AddModelError("", Resource.ExcelError);
            }

            List<SaleVM> List_Sales = new List<SaleVM>();

            List<SaleItemVM> List_Sale_Item = new List<SaleItemVM>();

            List<CustomerShipToVM> List_CustomerShipTo = new List<CustomerShipToVM>();

            List<Sale_InvoiceToVM> List_SaleInvoiceTo = new List<Sale_InvoiceToVM>();

            #region Preparing data
            ISheet sheet_Informacion;

            ISheet sheet_IformationItem;

            ISheet sheet_CustomerShipTo;

            ISheet sheet_SaleInvoiceTo;


            if (FileExtension == ".xls")
            {
                HSSFWorkbook hssfwb = new HSSFWorkbook(FileUpload.InputStream);
                sheet_Informacion = hssfwb.GetSheet("Ventas");
                sheet_IformationItem = hssfwb.GetSheet("Articulos");
                sheet_CustomerShipTo = hssfwb.GetSheet("Enviar a");
                sheet_SaleInvoiceTo = hssfwb.GetSheet("Facturar a");
            }
            else
            {
                XSSFWorkbook hssfwb = new XSSFWorkbook(FileUpload.InputStream);
                sheet_Informacion = hssfwb.GetSheet("Ventas");
                sheet_IformationItem = hssfwb.GetSheet("Articulos");
                sheet_CustomerShipTo = hssfwb.GetSheet("Enviar a");
                sheet_SaleInvoiceTo = hssfwb.GetSheet("Facturar a");
            }
            #endregion

            #region  Ventas
            for (int row = 2; row < sheet_Informacion.LastRowNum + 1; row++)
            {
                int _Index = 0;
                try
                {
                    if (sheet_Informacion.GetRow(row) == null)
                        break;

                    string IndexTemp = ValidateText(sheet_Informacion.GetRow(row).GetCell(0));
                    if (string.IsNullOrEmpty(IndexTemp))
                        continue;

                    _Index = int.Parse(IndexTemp);

                    string _Code = ValidateText(sheet_Informacion.GetRow(row).GetCell(1));

                    if (_Code == "")
                        continue;

                    string _WarehouseCode = sheet_Informacion.GetRow(row).GetCell(2).StringCellValue;
                    string _customerName = ValidateText(sheet_Informacion.GetRow(row).GetCell(3));
                    string _currencyCode = ValidateText(sheet_Informacion.GetRow(row).GetCell(4));
                    string _CustomerPuurchaseOrder = ValidateText(sheet_Informacion.GetRow(row).GetCell(8));
                    string _InternalObservation = ValidateText(sheet_Informacion.GetRow(row).GetCell(9));
                    string _ObservationCustomer = ValidateText(sheet_Informacion.GetRow(row).GetCell(10));
                    string _Incoterm = ValidateText(sheet_Informacion.GetRow(row).GetCell(6));
                    DateTime? _RequiredDate = sheet_Informacion.GetRow(row).GetCell(7).DateCellValue;


                    SaleVM sale = new SaleVM
                    {
                        FolioUploadCI = _Code
                    };


                    int _ZeroRate = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(11).NumericCellValue);
                    int _DaysCredit = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(5).NumericCellValue);
                    int _FromSellerCenter = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(12).NumericCellValue);

                    string _SellerCenter = ValidateText(sheet_Informacion.GetRow(row).GetCell(13));

                    if (_FromSellerCenter == 1) { 
                    if (string.IsNullOrEmpty(_SellerCenter))
                        ModelState.AddModelError("", string.Format("venta, index => {0},  El Seller Center es requerido.", _Index));
                    else
                    {
                        var SellerCenter = _SellerCenterRepository.GetSingle(a => a.Name == _SellerCenter && a.Active && a.Cat_CompanyId_FK == CurrentCompanyId);


                        if (SellerCenter == null)
                        {
                            ModelState.AddModelError("", String.Format("Venta, Index  => {0}, El seller center {1}, No existe en la base de datos", _Index, _SellerCenter));
                            continue;
                        }
                        else
                            sale.SellerCenterId = SellerCenter.Id;

                    }
                }

                        int? _IncotermId = _IncotermRepository.GetSingle(a => a.Code == _Incoterm)?.Id;
                        int? _CustomerId = _CustomerRepository.GetSingle(a => a.Name == _customerName)?.Id;
                        int? _CurrencyId = _CurrencyRepository.GetSingle(a => a.Code == _currencyCode)?.Id;
                        int? _WarehouseId = _WarehouseRepository.GetSingle(a => a.Code == _WarehouseCode)?.Id;
                        int? _DaysCreditId = _PaymentTermsRepository.GetSingle(a => a.Days == _DaysCredit)?.Id;

                    sale = new SaleVM()
                    {
                        FolioNomenclatura = _Code,
                        WHS_WarehouseId = _WarehouseId,
                        CustomerId = _CustomerId,
                        CurrencyId = _CurrencyId,
                        PaymentTermId = _DaysCreditId,
                        IncotermId = _IncotermId,
                        CommitmentDate = _RequiredDate,
                        PurchaseOrder = _CustomerPuurchaseOrder,
                        Observations = _InternalObservation,
                        ObservationsForCustomer = _ObservationCustomer,
                        ZeroRate = _ZeroRate == 1,
                        FromSellerCenter = _FromSellerCenter == 1,
                        SellerCenterId = sale.SellerCenterId
                    };
                        List_Sales.Add(sale);
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", "Ventas, Index => " + _Index + ", " + e.Message);

                }
            }


            #region  Articulos

            for (int row = 2; row < sheet_IformationItem.LastRowNum + 1; row++)
            {
                int _Index = 0;
                try
                {
                    if (sheet_IformationItem.GetRow(row) != null)
                    {


                        string _Code = ValidateText(sheet_IformationItem.GetRow(row).GetCell(0));

                        if (string.IsNullOrEmpty(_Code))
                            continue;

                        string _ArticleCode = ValidateText(sheet_IformationItem.GetRow(row).GetCell(1));
                        string _comments = ValidateText(sheet_IformationItem.GetRow(row).GetCell(4));
                        DateTime? _RequiredDate = sheet_IformationItem.GetRow(row).GetCell(2).DateCellValue;

                      

                        int _Produce = Convert.ToInt32(sheet_IformationItem.GetRow(row).GetCell(3).NumericCellValue);
                        int? _Amount = Convert.ToInt32(sheet_IformationItem.GetRow(row).GetCell(5).NumericCellValue);
                        decimal? _UnitPrice = Convert.ToDecimal(sheet_IformationItem.GetRow(row).GetCell(6).NumericCellValue);
                        //int? _ArticleId = _ArticlelRepository.GetSingle(a => a.Code == _ArticleCode)?.Id;

                        int? ItemId = null;
                        int? ItemUMId = null;
                        
                        var sale = List_Sales.Where(a => a.FolioNomenclatura == _Code).FirstOrDefault();
                        if(sale.FromSellerCenter && sale.SellerCenterId != null)
                        {
                           var item= _ArticleSellerCenterRepository.FindBy(a => a.SellerCenterId_FK == sale.SellerCenterId && a.SKU == _ArticleCode).FirstOrDefault();
                            if (item == null)
                            {
                                ModelState.AddModelError("", string.Format("Articulos, Index=> {0}, no se ha encotrado el producto con el codigo proporcionado", _ArticleCode));
                                continue;
                            }

                            ItemId = item.ArticleId_Fk;
                            ItemUMId = item.Article.Cat_UnitOfMeasureId_FK;
                        }
                        else
                        {
                            Article article = _ArticlelRepository.GetSingle(a => a.Code == _ArticleCode);

                            if (article == null)
                            {
                                ModelState.AddModelError("", string.Format("Articulos, Index=> {0}, no se ha encotrado el producto con el codigo proporcionado", _ArticleCode));
                                continue;
                            }
                            ItemId = article.Id;
                            ItemUMId = article.Cat_UnitOfMeasureId_FK;

                        }

                       

                        List_Sale_Item.Add(new SaleItemVM()
                        {

                            OVFolio = _Code,
                            ArticleId = ItemId, //article.Id,
                            UnitOfMeasureId = ItemUMId,//article.Cat_UnitOfMeasureId_FK,
                            Comments = _comments,
                            Produce = _Produce == 1,
                            Amount = _Amount,
                            UnitPrice = _UnitPrice,
                            RequiredDate = _RequiredDate


                        });

                    }
                }
                catch (Exception e)
                {
                    ModelState.AddModelError("",string.Format( "Ventas, Index=> {0}, {1}",_Index ,e.Message));

                }
            }
            #endregion

            #region  Enviar a                            

            for (int row = 2; row < sheet_CustomerShipTo.LastRowNum + 1; row++)
            {

                int _Index = 0;
                try
                {
                    if (sheet_CustomerShipTo.GetRow(row) != null)
                    {
                        _Index = Convert.ToInt32(sheet_CustomerShipTo.GetRow(row).GetCell(0).NumericCellValue);
                        string _Code = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(1));
                        string _NameLegal = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(2));
                        string _Country = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(3));
                        string _State = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(4));
                        string _City = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(5));
                        string _Street = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(6));
                        string _OutdoorNumber = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(7));
                        string _InternalNumber = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(8));
                        string _ZipCode = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(9));
                        string _Colony = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(10));
                        string _ReferenceStreet = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(11));
                        string _Phone = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(12));
                        string _SellerCenter = ValidateText(sheet_CustomerShipTo.GetRow(row).GetCell(13));


                        if (string.IsNullOrEmpty(_Code))
                            break;

                        //int? _SellerCenterId = _SellerCenterRepository.GetSingle(a => a.Name == _SellerCenter && a.Active)?.Id;

                        CustomerShipToVM customerShipTo = new CustomerShipToVM()
                        {
                            Code = _Code,
                            Name = _NameLegal,
                            Country = _Country,
                            State = _State,
                            City = _City,
                            Street = _Street,
                            OutdoorNumber = _OutdoorNumber,
                            InteriorNumber = _InternalNumber,
                            PostalCode = _ZipCode,
                            Colony = _Colony,
                            ReferenceStreet = _ReferenceStreet,
                            Phones = _Phone,
                            //   SellerCenterId = _SellerCenterId,
                            // SellerCenter= _SellerCenter,


                        };


                        Dictionary<string, object> Po = new Dictionary<string, object>
                        {
                            { "State", _State },
                            { "City", _City }
                        };
                        SPGetCityId CityId = _SPGetCityIdRepository.ExecuteStoreProcedure("sp_GetCityID", Po).FirstOrDefault();


                        if (CityId != null && CityId.Id != null)
                        {
                            customerShipTo.Cat_CityId = CityId.Id;
                            var CityyData = _CityRepository.GetSingle(a => a.Id == CityId.Id);

                            if (CityyData != null)
                            {
                                customerShipTo.Cat_CountryId = CityyData.State.Cat_CountryId_FK;
                                customerShipTo.Cat_StateId = CityyData.Cat_StateId_FK;
                            }


                        }

                        List_CustomerShipTo.Add(customerShipTo);

                    }

                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", string.Format("enviar a, Index=> {0}, {1}", _Index, e.Message));

                }
            }


            #endregion
            

            #region  Facturar a

            for (int row = 2; row < sheet_SaleInvoiceTo.LastRowNum; row++)
            {

                int _Index = 0;
                try
                {
                    if (sheet_SaleInvoiceTo.GetRow(row) == null)
                        continue;
                    
                        string IndexTemp = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(0));

                        if (string.IsNullOrEmpty(IndexTemp))
                            continue;

                        _Index = Convert.ToInt32(IndexTemp);
                        string _FolioSale = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(1));
                        string _NameLegal = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(2));
                        string _RFC = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(3));
                        string _Country = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(4));
                        string _State = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(5));
                        string _City = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(6));
                        string _WayToPay = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(7));
                        string _PaymentMethod = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(8));
                        string _CFDIUse = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(9));
                        string _TaxRegime = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(10));
                        string _Street = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(11));
                        string _OutdoorNumber = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(12));
                        string _InternalNumber = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(13));
                        string _ZipCode = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(14));
                        string _Colony = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(15));
                        string _ReferenceStreet = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(16));
                        string _Phone = ValidateText(sheet_SaleInvoiceTo.GetRow(row).GetCell(17));


                        if (_FolioSale == "")
                            continue;

                        //int _RFC = Convert.ToInt32(sheet_SaleInvoiceTo.GetRow(row).GetCell(3).NumericCellValue);

                        int? _WayToPayId = _SAT_WayToPayRepository.GetSingle(a => a.Name == _WayToPay)?.Id;
                        int? _PaymentMethodId = _SAT_PaymentMethodRepository.GetSingle(a => a.Name == _PaymentMethod)?.Id;
                        int? _CFDIUseId = _SAT_UseCFDIRepository.GetSingle(a => a.Description == _CFDIUse)?.Id;
                        int? _TaxRegimeId = _SAT_TaxRegimeRespository.GetSingle(a => a.Name == _TaxRegime)?.Id;



                        Sale_InvoiceToVM SaleInvoiceTo = new Sale_InvoiceToVM()
                        {
                            Folio = _FolioSale,
                            LegalName = _NameLegal,
                            RFC = _RFC,
                            SAT_WayToPayId = _WayToPayId,
                            SAT_PaymentMethodId = _PaymentMethodId,
                            SAT_UseCfdiId = _CFDIUseId,
                            SAT_TaxRegimeId = _TaxRegimeId,
                            Street = _Street,
                            OutdoorNumber = _OutdoorNumber,
                            InteriorNumber = _InternalNumber,
                            PostalCode = _ZipCode,
                            Colony = _Colony,
                            ReferenceStreet = _ReferenceStreet,
                            Phone = _Phone

                        };

                        Dictionary<string, object> Pa = new Dictionary<string, object>
                        {
                            { "State", _State },
                            { "City", _City }
                        };
                        SPGetCityId CityId = _SPGetCityIdRepository.ExecuteStoreProcedure("sp_GetCityID", Pa).FirstOrDefault();



                        if (CityId != null && CityId.Id != null)
                        {
                            SaleInvoiceTo.Cat_CityId = CityId.Id;
                            var CityData = _CityRepository.GetSingle(a => a.Id == CityId.Id);

                            if (CityData != null)
                            {
                                SaleInvoiceTo.Cat_CountryId = CityData.State.Cat_CountryId_FK;
                                SaleInvoiceTo.Cat_StateId = CityData.Cat_StateId_FK;
                            }
                        }

                        //Validator InvoiceTo

                        //var Utility = SaleInvoiceTo.GetSale_InvoiceToNames();
                        //var GetNow = SaleInvoiceTo.GetType().GetProperties();

                        //Sale_InvoiceToVMValidator Validator = new Sale_InvoiceToVMValidator();
                        //var Result = Validator.Validate(SaleInvoiceTo);

                        //foreach (var item in Result.Errors)
                        //    ModelState.AddModelError("", "Index " + _Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                        List_SaleInvoiceTo.Add(SaleInvoiceTo);


                    

                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", string.Format("Facturar a, Index=> {0}, {1}", _Index, e.Message));

                }
            }


            ///VALIDATOR VENTAS

            #endregion


           

            foreach (var item in List_Sales)
            {
                if (_SaleRepository.FindBy(a => a.PurchaseOrder == item.PurchaseOrder).Any())
                    continue;

                var SaleItems = List_Sale_Item.Where(a => a.OVFolio == item.FolioNomenclatura).ToList();
                if (item.SaleItemVM == null)
                    item.SaleItemVM = new List<SaleItemVM>();

                item.SaleItemVM = SaleItems;

                /*
                if (item.FromSellerCenter == false)
                    break;*/


                if (item.FromSellerCenter == false)
                    continue;

                    var InvoiceTo = List_SaleInvoiceTo.Where(a => a.Folio == item.FolioNomenclatura).FirstOrDefault();
                    var customerShipTo = List_CustomerShipTo.Where(a => a.Code == item.FolioNomenclatura).FirstOrDefault();

                    if (InvoiceTo == null)
                        ModelState.AddModelError("",string.Format("Facturar a, Folio venta=> {0}, Esta venta no cuenta con datos de Facturación. Favor de agregar ", item.FolioNomenclatura ));
                    else
                    {
                        if (item.Sale_InvoiceToVM == null)
                            item.Sale_InvoiceToVM = new Sale_InvoiceToVM();

                        item.Sale_InvoiceToVM = InvoiceTo;
                    }

                    if (customerShipTo == null)
                        ModelState.AddModelError("", string.Format("Enviar a, Folio venta=> {0}, Esta venta no cuenta con datos de Envio, Favor de agregar ", item.FolioNomenclatura));
                    else
                    {
                        if (item.CustomerShipToVM == null)
                            item.CustomerShipToVM = new CustomerShipToVM();

                        customerShipTo.SellerCenterId = item.SellerCenterId;


                        item.CustomerShipToVM = customerShipTo;
                    }

                

            }


            foreach (var item in List_Sales)
            {

                var Utility = item.GetNames();
                var GetNow = item.GetType().GetProperties();

                SaleVMValidator Validator = new SaleVMValidator();
                var Result = Validator.Validate(item);

                foreach (var error in Result.Errors)
                {
                    try
                    {
                        if (error.PropertyName.Contains('.'))
                        {
                            string VM_name = error.PropertyName.Split('.')[0].ToString();

                            ModelState.AddModelError("", (VM_name == "CustomerShipToVM" ? "Enviar a " : "Facturar a ") + "Folio: " + item.FolioNomenclatura + ": " + Utility[error.PropertyName.Split('.')[1].ToString()] + ", " + error.ErrorMessage);
                        }
                        else
                            ModelState.AddModelError("", "Venta, Folio => " + item.FolioNomenclatura + ": " + Utility[error.PropertyName] + ", " + error.ErrorMessage);
                    }
                    catch (Exception e)
                    {


                    }

                }


            }

            #region Save
            if (ModelState.IsValid)
            {
                using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {


                    foreach (var item in List_Sales)
                    {
                        try
                        {
                            if (item.FromSellerCenter && _SaleRepository.FindBy(a =>a.SellerId_FK==item.SellerCenterId &&  a.PurchaseOrder == item.PurchaseOrder).Any())
                            {
                                CountNotSalesSave++;
                                ModelState.AddModelError("", String.Format("OC {0} existente en la DB, no guardado", item.PurchaseOrder));
                                continue;
                            }


                            var DataCustomer = _CustomerRepository.GetSingle(a => a.Id == item.CustomerId);
                            decimal ExchangeRate = _CurrencyRepository.GetExchangeRateOfCurrency(item.CurrencyId.Value);

                            int Folio = _SaleRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                            Sale NewSale = new Sale();

                            item.Folio = Folio;
                            item.LastExchangeRate = DateTime.Now;
                            item.ExchangeRate = ExchangeRate;
                            item.IVA = 16;


                            #region Add Shipto
                            item.CustomerShipToVM.Cat_CustomerId = DataCustomer.Id;

                            CustomerShipTo AddShipTo = new CustomerShipTo();


                            AddShipTo.UpdateCustomerShipTo(item.CustomerShipToVM, CurrentUserId, true);
                            AddShipTo.Cat_CustomerId_FK = DataCustomer.Id;
                            AddShipTo.SellerCenterId_FK = item.SellerCenterId;
                            // item.FromSellerCenter = true;                    
                            AddShipTo.Active = true;
                            _CustomerShipToRepository.Add(AddShipTo);
                            _unitOfWork.Commit();

                            #endregion

                            item.CustomerShipToId = AddShipTo.Id;

                            #region Add InvoiceTo

                            Sale_InvoiceTo sale_InvoiceTo = new Sale_InvoiceTo
                            {
                                RFC = item.Sale_InvoiceToVM.RFC,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                            };

                            if (sale_InvoiceTo.RFC.Trim() != "XAXX010101000" && sale_InvoiceTo.RFC.Trim() != "XEXX010101000")
                            {
                                sale_InvoiceTo.LegalName = item.Sale_InvoiceToVM.LegalName;
                                sale_InvoiceTo.Phone = item.Sale_InvoiceToVM.Phone;
                                sale_InvoiceTo.Street = item.Sale_InvoiceToVM.Address4;
                                sale_InvoiceTo.OutdoorNumber = item.Sale_InvoiceToVM.Address4;
                                sale_InvoiceTo.Colony = item.Sale_InvoiceToVM.Address4;
                                sale_InvoiceTo.Address4 = item.Sale_InvoiceToVM.Address4;
                                sale_InvoiceTo.ReferenceStreet = item.Sale_InvoiceToVM.ReferenceStreet;
                                sale_InvoiceTo.PostalCode = item.Sale_InvoiceToVM.PostalCode;
                                sale_InvoiceTo.City = item.Sale_InvoiceToVM.City;
                                sale_InvoiceTo.State = item.Sale_InvoiceToVM.State;
                                sale_InvoiceTo.Cat_CityId_FK = item.Sale_InvoiceToVM.Cat_CityId;


                                sale_InvoiceTo.SAT_PaymentMethodId_FK = item.Sale_InvoiceToVM.SAT_PaymentMethodId;
                                sale_InvoiceTo.SAT_TaxRegime_FK = item.Sale_InvoiceToVM.SAT_TaxRegimeId;

                                sale_InvoiceTo.SAT_UseCfdiId_FK = item.Sale_InvoiceToVM.SAT_UseCfdiId;
                                sale_InvoiceTo.SAT_WayToPayId_FK = item.Sale_InvoiceToVM.SAT_WayToPayId;

                            }


                            if (NewSale.Sale_InvoiceTo == null)
                                NewSale.Sale_InvoiceTo = new Sale_InvoiceTo();

                            NewSale.Sale_InvoiceTo = sale_InvoiceTo;

                            #endregion



                            //if (!DataCustomer.Company.CompanySystemAlteration.CounterSale)
                            //  item.SellerId = DataCustomer.Admin_UserManagerId_FK;

                            NewSale.NewSale(item, Folio, ExchangeRate, CurrentUserId, true, CurrentCompanyId);
                            NewSale.ProfitPercentage = 0;
                            NewSale.AutCreditLimit = item.AutCreditLimit;
                            NewSale.SA_StatusId_FK = 2;


                            _SaleRepository.Add(NewSale);
                            _unitOfWork.Commit();

                            CountSalesSave++;
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", string.Format("Venta Folio => {0}, {1} al tratar de guardar la venta", item.PurchaseOrder, Resource.AnUnexpectedError));
                            CountNotSalesSave++;
                        }
                    }
                    Scope.Complete();
                }
            }
            #endregion
            ////////////

            ViewBag.CountSalesSave = CountSalesSave;
            ViewBag.CountNotSalesSave = CountNotSalesSave;
            ViewBag.ItWasSentToSave = true;

            return View();
        }
        

        public ActionResult SingleLineSales()
        {
            ViewBag.Title = string.Format("{0}",Resource.Sales);
            ViewBag.Action = "SingleLineSales";
            ViewBag.FileName = "Layout_ventas_solo_lineas";
            return View("GenericViewIC");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SingleLineSales(HttpPostedFileBase FileUpload)
        {
            
            try
            {
                string FileExtension = "";
                if (FileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(FileUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                if(ModelState.IsValid)
                    SaveSale(FileUpload,false);



            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}", Resource.Sales);
            ViewBag.Action = "SingleLineSales";
            ViewBag.FileName = "Layout_ventas_solo_lineas";
            return View("GenericViewIC");
        }

        public ActionResult SingleLineSalesDecorval()
        {
            ViewBag.Title = string.Format("{0}", Resource.Sales);
            ViewBag.Action = "SingleLineSalesDecorval";
            ViewBag.FileName = "Layout_ventas_solo_lineas";
            return View("GenericViewIC");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SingleLineSalesDecorval(HttpPostedFileBase FileUpload)
        {

            try
            {
                string FileExtension = "";
                if (FileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(FileUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                if (ModelState.IsValid)
                    SaveSale(FileUpload,true);



            }
            catch (Exception e)
            {

                ModelState.AddModelError("", Resource.AnUnexpectedError);
            }
            ViewBag.Title = string.Format("{0}", Resource.Sales);
            ViewBag.Action = "SingleLineSalesDecorval";
            ViewBag.FileName = "Layout_ventas_solo_lineas";
            return View("GenericViewIC");
        }



        public ActionResult ArticleClass()
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/ArticleClass";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult ArticleClass(HttpPostedFileBase FileUpload)
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/ArticleClass";
            try
            {
                string FileExtension = "";
                if (FileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(FileUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                List<GenericCatalogVM> List_ArticleCLass = new List<GenericCatalogVM>();

                #region Preparing data
                ISheet sheet_Informacion;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(FileUpload.InputStream);
                    sheet_Informacion = hssfwb.GetSheet("Informacion");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(FileUpload.InputStream);
                    sheet_Informacion = hssfwb.GetSheet("Informacion");
                }
                #endregion

                #region Catalog Information
                for (int row = 3; row < sheet_Informacion.LastRowNum; row++)
                {
                    int _Index = 0;
                    try
                    {
                        if (sheet_Informacion.GetRow(row) != null)
                        {
                            _Index = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(0).NumericCellValue);
                            string _Code = ValidateText(sheet_Informacion.GetRow(row).GetCell(1));
                            if (_Code == null || _Code == "")
                                break;
                            string _Name = sheet_Informacion.GetRow(row).GetCell(2).StringCellValue;
                            string _Description = sheet_Informacion.GetRow(row).GetCell(3).StringCellValue;
                            int _Active = Convert.ToInt32(sheet_Informacion.GetRow(row).GetCell(4).NumericCellValue);

                            GenericCatalogVM Verify = new GenericCatalogVM()
                            {
                                Index = _Index,
                                Code = _Code,
                                Name = _Name,
                                Description = _Description,
                                Active = _Active == 1 ? true : false
                            };

                            var Utility = Verify.GetNames();
                            var GetNow = Verify.GetType().GetProperties();

                            GenericCatalogVMValidator Validator = new GenericCatalogVMValidator();
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Index " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_ArticleCLass.Add(Verify);
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Index: " + _Index + ", " + e.Message);
                    }
                }
                #endregion

                #region Saving
                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope())
                    {
                        try
                        {
                            foreach (var item in List_ArticleCLass)
                            {
                                Class AddArticleClass = new Class();
                                AddArticleClass.UpdateArticleClass(item, CurrentUserId, CurrentCompanyId, true);

                                bool Exists = _ClassRepository.GetAll().Where(a => a.Code == item.Code).Any();
                                if (Exists)
                                {
                                    ModelState.AddModelError("", "Index " + item.Index + ": " + item.Code + " " + Resource.CodeExists);
                                    break;
                                }
                                else
                                {
                                    _ClassRepository.Add(AddArticleClass);
                                    _unitOfWork.Commit();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", ex.Message);
                        }
                        Scope.Complete();
                    }
                }
                #endregion
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View();
        }

        public ActionResult ArticleGroup()
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/ArticleGroup";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ArticleGroup(HttpPostedFileBase fileUpload)
        {
            //ViewBag.ActionMenuUrl = "/Admin/Import/ArticleGroup";
            try
            {
                string FileExtension = "";
                if (fileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(fileUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                List<GenericCatalogVM> List_Group = new List<GenericCatalogVM>();

                #region Preparing data
                ISheet sheet_Catalogo;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(fileUpload.InputStream);
                    sheet_Catalogo = hssfwb.GetSheet("Catalogo");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(fileUpload.InputStream);
                    sheet_Catalogo = hssfwb.GetSheet("Catalogo");
                }
                #endregion

                #region Catalog Information
                for (int row = 3; row < sheet_Catalogo.LastRowNum; row++)
                {
                    int _Index = 0;
                    try
                    {
                        if (sheet_Catalogo.GetRow(row) != null)
                        {
                            _Index = Convert.ToInt32(sheet_Catalogo.GetRow(row).GetCell(0).NumericCellValue);
                            string _Code = ValidateText(sheet_Catalogo.GetRow(row).GetCell(1));
                            if (_Code == null || _Code == "")
                                break;
                            string _Name = sheet_Catalogo.GetRow(row).GetCell(2).StringCellValue;
                            string _Description = sheet_Catalogo.GetRow(row).GetCell(3).StringCellValue;
                            int _Active = Convert.ToInt32(sheet_Catalogo.GetRow(row).GetCell(4).NumericCellValue);

                            GenericCatalogVM Verify = new GenericCatalogVM()
                            {
                                Index = _Index,
                                Code = _Code,
                                Name = _Name,
                                Description = _Description,
                                Active = _Active == 1 ? true : false
                            };

                            var Utility = Verify.GetNames();
                            var GetNow = Verify.GetType().GetProperties();

                            GenericCatalogVMValidator Validator = new GenericCatalogVMValidator();
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Index " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_Group.Add(Verify);
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Index: " + _Index + ", " + e.Message);
                    }
                }
                #endregion

                #region Saving
                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope())
                    {
                        try
                        {
                            foreach (var item in List_Group)
                            {
                                Group AddGroup = new Group();
                                AddGroup.UpdateArticleGroup(item, CurrentUserId, CurrentCompanyId, true);

                                bool Exists = _GroupRepository.GetAll().Where(a => a.Code == item.Code).Any();
                                if (Exists)
                                {
                                    ModelState.AddModelError("", "Index " + item.Index + ": " + item.Code + " " + Resource.CodeExists);
                                    break;
                                }
                                else
                                {
                                    _GroupRepository.Add(AddGroup);
                                    _unitOfWork.Commit();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", ex.Message);
                        }
                        Scope.Complete();
                    }
                }
                #endregion
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View();
        }

        public ActionResult ArticleSubgroup()
        {
            //ViewBag.ActionMenuUrl = "Admin/Import/ArticleSubgroup";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ArticleSubgroup(HttpPostedFileBase fileUpload)
        {
            //ViewBag.ActionMenuUrl = "Admin/Import/ArticleSubgroup";
            try
            {
                string FileExtension = "";
                if (fileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(fileUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                List<SubGroupVM> List_SubGroup = new List<SubGroupVM>();

                #region Preparing data
                ISheet sheet_Catalogo;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(fileUpload.InputStream);
                    sheet_Catalogo = hssfwb.GetSheet("Catalogo");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(fileUpload.InputStream);
                    sheet_Catalogo = hssfwb.GetSheet("Catalogo");
                }
                #endregion

                #region Catalog Information
                for (int row = 3; row < sheet_Catalogo.LastRowNum; row++)
                {
                    int _Index = 0;
                    try
                    {
                        if (sheet_Catalogo.GetRow(row) != null)
                        {
                            _Index = Convert.ToInt32(sheet_Catalogo.GetRow(row).GetCell(0).NumericCellValue);
                            string _Code = ValidateText(sheet_Catalogo.GetRow(row).GetCell(1));
                            if (_Code == null || _Code == "")
                                break;
                            string _Name = sheet_Catalogo.GetRow(row).GetCell(2).StringCellValue;
                            string _GroupCode = ValidateText(sheet_Catalogo.GetRow(row).GetCell(3));
                            string _Description = sheet_Catalogo.GetRow(row).GetCell(4).StringCellValue;
                            int _Active = Convert.ToInt32(sheet_Catalogo.GetRow(row).GetCell(5).NumericCellValue);

                            var SearchGroup = _GroupRepository.GetSingle(a => a.Code == _GroupCode);

                            SubGroupVM Verify = new SubGroupVM()
                            {
                                Index = _Index,
                                Code = _Code,
                                Name = _Name,
                                GroupId = SearchGroup?.Id,
                                Description = _Description,
                                Active = _Active == 1 ? true : false
                            };

                            var Utility = Verify.GetNames();
                            var GetNow = Verify.GetType().GetProperties();

                            GenericCatalogVMValidator Validator = new GenericCatalogVMValidator();
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Index " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_SubGroup.Add(Verify);
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Index: " + _Index + ", " + e.Message);
                    }
                }
                #endregion

                #region Saving
                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope())
                    {
                        try
                        {
                            foreach (var item in List_SubGroup)
                            {
                                SubGroup AddSubGroup = new SubGroup();
                                AddSubGroup.UpdateArticleSubGroup(item, CurrentUserId, CurrentCompanyId, true);

                                bool Exists = _SubGroupRepository.GetAll().Where(a => a.Code == item.Code).Any();
                                if (Exists)
                                {
                                    ModelState.AddModelError("", "Index " + item.Index + ": " + item.Code + " " + Resource.CodeExists);
                                    break;
                                }
                                else
                                {
                                    _SubGroupRepository.Add(AddSubGroup);
                                    _unitOfWork.Commit();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", ex.Message);
                        }
                        Scope.Complete();
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }

            return View();
        }

        public ActionResult Process()
        {
            ViewBag.MenuActionUrl = "/Admin/Import/Process";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Process(HttpPostedFileBase fileUpload)
        {
            ViewBag.MenuActionUrl = "/Admin/Import/Process";
            ViewBag.ActionMenuOperation = "Write";
            try
            {
                string FileExtension = "";
                if (fileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(fileUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                List<ProcessVM> List_Process = new List<ProcessVM>();

                #region Preparing data
                ISheet sheet_Catalogo;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(fileUpload.InputStream);
                    sheet_Catalogo = hssfwb.GetSheet("Catalogo");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(fileUpload.InputStream);
                    sheet_Catalogo = hssfwb.GetSheet("Catalogo");
                }
                #endregion

                #region Catalog Information
                for (int row = 3; row < sheet_Catalogo.LastRowNum; row++)
                {
                    int _Index = 0;
                    try
                    {
                        if (sheet_Catalogo.GetRow(row) != null)
                        {
                            _Index = Convert.ToInt32(sheet_Catalogo.GetRow(row).GetCell(0).NumericCellValue);
                            string _Code = ValidateText(sheet_Catalogo.GetRow(row).GetCell(1));
                            if (_Code == null || _Code == "")
                                break;
                            string _Name = sheet_Catalogo.GetRow(row).GetCell(2).StringCellValue;
                            string _Description = sheet_Catalogo.GetRow(row).GetCell(3).StringCellValue;
                            int _Active = Convert.ToInt32(sheet_Catalogo.GetRow(row).GetCell(4).NumericCellValue);

                            ProcessVM Verify = new ProcessVM()
                            {
                                Index = _Index,
                                Code = _Code,
                                Name = _Name,
                                Description = _Description,
                                Active = _Active == 1 ? true : false
                            };

                            var Utility = Verify.GetName();
                            var GetNow = Verify.GetType().GetProperties();

                            ProcessVMValidator Validator = new ProcessVMValidator();
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Index " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_Process.Add(Verify);
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Index: " + _Index + ", " + e.Message);
                    }
                }
                #endregion

                #region Saving
                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope())
                    {
                        try
                        {
                            foreach (var item in List_Process)
                            {
                                Process AddProcess = new Process();
                                AddProcess.SetData(item, CurrentCompanyId, CurrentUserId, true);

                                bool Exists = _ProcessRepository.GetAll().Where(a => a.Code == item.Code).Any();
                                if (Exists)
                                {
                                    ModelState.AddModelError("", "Index " + item.Index + ": " + item.Code + " " + Resource.CodeExists);
                                    break;
                                }
                                else
                                {
                                    _ProcessRepository.Add(AddProcess);
                                    _unitOfWork.Commit();
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", ex.Message);
                        }
                        Scope.Complete();
                    }
                }
                #endregion
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View();
        }

        public ActionResult Account()
        {
            ViewBag.ActionMenuUrl = "/Admin/Import/Account";
            ViewBag.ActionMenuOperation = "Write";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Account(HttpPostedFileBase fileupload)
        {
            ViewBag.ActionMenuUrl = "/Admin/Import/Account";
            ViewBag.ActionMenuOperation = "Write";
            try
            {
                string FileExtension = "";
                if (fileupload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(fileupload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                List<AccountVM> List_Account = new List<AccountVM>();

                #region Preparging data
                ISheet Sheet_Account;
                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(fileupload.InputStream);
                    Sheet_Account = hssfwb.GetSheet("Cuenta_Contable");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(fileupload.InputStream);
                    Sheet_Account = hssfwb.GetSheet("Cuenta_Contable");
                }
                #endregion

                #region Accounting account information
                for (int row = 3; row < Sheet_Account.LastRowNum; row++)
                {
                    int _Index = 0;
                    try
                    {
                        if (Sheet_Account.GetRow(row) == null)
                            continue;

                        if (Sheet_Account.GetRow(row).GetCell(0) == null || Sheet_Account.GetRow(row).GetCell(0).ToString() =="")
                            continue;

                        _Index = Convert.ToInt32(ValidateText(Sheet_Account.GetRow(row).GetCell(0)));
                        string _PositionOne = ValidateText(Sheet_Account.GetRow(row).GetCell(1));
                        if (_PositionOne == null || _PositionOne == "")
                            break;
                        string _PositionTwo = ValidateText(Sheet_Account.GetRow(row).GetCell(2));
                        string _PositionThree = ValidateText(Sheet_Account.GetRow(row).GetCell(3));
                        string _Name = ValidateText(Sheet_Account.GetRow(row).GetCell(4));
                        string _AccountType = ValidateText(Sheet_Account.GetRow(row).GetCell(5));
                        string _ConcentraterAccount = ValidateText(Sheet_Account.GetRow(row).GetCell(6));
                        int _AccountNature = Convert.ToInt32(ValidateText(Sheet_Account.GetRow(row).GetCell(7)));
                        string _AgregadorSAT = ValidateText(Sheet_Account.GetRow(row).GetCell(8));
                            int _MajorAccount = Convert.ToInt32(ValidateText(Sheet_Account.GetRow(row).GetCell(9)));
                            int _Affectable = Convert.ToInt32(ValidateText(Sheet_Account.GetRow(row).GetCell(10)));
                            int _Active = Convert.ToInt32(ValidateText(Sheet_Account.GetRow(row).GetCell(11)));

                            string _Account = _PositionOne + "-" + _PositionTwo + "-" + _PositionThree;
                            var SearchAccountType = _AccountTypeRepository.GetSingle(a => a.Name == _AccountType);
                            var SearchConcentrateAccount = _AccountRepository.GetSingle(a => a.Description == _ConcentraterAccount);
                            var SearchNature = _AccountRepository.GetSingle(a => a.Nature == _AccountNature);

                            AccountVM Verify = new AccountVM()
                            {
                                Index = _Index,
                                Position1 = _PositionOne,
                                Position2 = _PositionTwo,
                                Position3 = _PositionThree,
                                Account = _Account,
                                Description = _Name,
                                Cat_AccountType_ParentId_FK = SearchAccountType?.Id,
                                Cat_Account_ParentId_FK = SearchConcentrateAccount?.Id,
                                Nature = SearchNature.Nature,
                                AgrSat = _AgregadorSAT,
                                CtaMayor = _MajorAccount,
                                Affectable = _Affectable == 1,
                                Active = _Active == 1
                            };

                            var Utility = Verify.GetNames();
                            var GetNow = Verify.GetType().GetProperties();

                            AccountVMValidator Validator = new AccountVMValidator();
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Index " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_Account.Add(Verify);
                        
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Index " + _Index + ": " + ex.Message);
                    }
                }
                #endregion

                #region Saving
                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope())
                    {
                        try
                        {
                            List<Account> AddAccountList = new List<Account>();
                            foreach (var item in List_Account)
                            {
                                Account AddAccount = new Account();
                                AddAccount.SetAccount(item, CurrentCompanyId, CurrentUserId, true);

                                string AccountString = item.Account.Replace("-", "");
                                bool Exists = _AccountRepository.AccountExists(AccountString, null, CurrentCompanyId);
                                if (Exists)
                                {
                                    ModelState.AddModelError("", "Index " + item.Index + ": " + item.Description + " " + Resource.CodeExists);
                                    break;
                                }
                                else
                                {
                                    AddAccountList.Add(AddAccount);
                                }
                            }
                            _AccountRepository.AddRange(AddAccountList);
                            _unitOfWork.Commit();
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", Resource.SavingError + ": " + e.Message);
                        }
                        Scope.Complete();
                    }
                }
                #endregion
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View();
        }

        public ActionResult InvoiceLegend()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InvoiceLegend(HttpPostedFileBase fileupload)
        {
            try
            {
                string FileExtension = "";
                if (fileupload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(fileupload.FileName);
                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                List<LegendInvoiceVM> List_LegendInvoice = new List<LegendInvoiceVM>();

                #region Prepaging data
                ISheet sheet_Catalog;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(fileupload.InputStream);
                    sheet_Catalog = hssfwb.GetSheet("Leyenda");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(fileupload.InputStream);
                    sheet_Catalog = hssfwb.GetSheet("Leyenda");
                }
                #endregion

                #region Invoice Legend information
                for (int row = 3; row < sheet_Catalog.LastRowNum; row++)
                {
                    int _Index = 0;
                    string _Code = "";
                    try
                    {
                        if (sheet_Catalog.GetRow(row) != null)
                        {
                            _Index = Convert.ToInt32(sheet_Catalog.GetRow(row).GetCell(0).NumericCellValue);
                            _Code = ValidateText(sheet_Catalog.GetRow(row).GetCell(1));
                            if (_Code == null || _Code == "")
                                break;
                            string _Name = sheet_Catalog.GetRow(row).GetCell(2).StringCellValue;
                            string _Legend = sheet_Catalog.GetRow(row).GetCell(3).StringCellValue;
                            string _TaxProvision = sheet_Catalog.GetRow(row).GetCell(4).StringCellValue;
                            string _Rule = sheet_Catalog.GetRow(row).GetCell(5).StringCellValue;
                            int _Active = Convert.ToInt32(sheet_Catalog.GetRow(row).GetCell(6).NumericCellValue);

                            LegendInvoiceVM Verify = new LegendInvoiceVM()
                            {
                                Index = _Index,
                                Code = _Code,
                                Name = _Name,
                                Description = _Legend,
                                TaxProvision = _TaxProvision,
                                Rule = _Rule,
                                Active = _Active == 1 ? true : false
                            };

                            var Utility = Verify.GetNames();
                            var GetNow = Utility.GetType().GetProperties();

                            LegendInvoiceVMValidator Validator = new LegendInvoiceVMValidator();
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Index " + _Index + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_LegendInvoice.Add(Verify);
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Index " + _Index + ": " + ex.Message);
                    }
                }
                #endregion

                #region Saving
                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope())
                    {
                        try
                        {
                            foreach (var item in List_LegendInvoice)
                            {
                                LegendInvoice AddLegend = new LegendInvoice();
                                AddLegend.UpdateLegentInvoice(item, CurrentUserId, true, CurrentCompanyId);

                                bool Exists = _LegendInvoiceRepository.GetAll().Where(a => a.Code == item.Code).Any();
                                if (Exists)
                                {
                                    ModelState.AddModelError("", "Index " + item.Index + ": " + item.Code + ", " + Resource.CodeExists);
                                    break;
                                }
                                else
                                {
                                    _LegendInvoiceRepository.Add(AddLegend);
                                    _unitOfWork.Commit();
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", Resource.SavingError + ": " + e.Message);
                        }
                        Scope.Complete();
                    }
                }
                #endregion
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View();
        }

  
        public ActionResult Bank()
        {
            ViewBag.MenuActionUrl = "/Admin/Import/Bank";
            ViewBag.ActionMenuOperation = "Write";

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Bank(HttpPostedFileBase FileUpload)
        {
            try
            {
                string FileExtension = "";
                if (FileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(FileUpload.FileName);

                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                List<BankVM> List_Bank = new List<BankVM>();

                #region Preparing Data
                ISheet sheet_Information;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(FileUpload.InputStream);
                    sheet_Information = hssfwb.GetSheet("Informacion");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(FileUpload.InputStream);
                    sheet_Information = hssfwb.GetSheet("Informacion");
                }
                #endregion

                #region Bank Information
                for (int row = 3; row < sheet_Information.LastRowNum; row++)
                {
                    string _InternalNumber = "", _ReferenceStreet = "";
                    int _Index = 0;
                    try
                    {
                        if (sheet_Information.GetRow(row) != null)
                        {
                            _Index = Convert.ToInt32(sheet_Information.GetRow(row).GetCell(0).NumericCellValue);
                            //Information
                            string _Code = ValidateText(sheet_Information.GetRow(row).GetCell(1));
                            string _Name = ValidateText(sheet_Information.GetRow(row).GetCell(2));
                            
                            if (_Name == null || _Name == "")
                                break;
                            double _AccountNumber = sheet_Information.GetRow(row).GetCell(3).NumericCellValue;
                            double _CustomerNumber = sheet_Information.GetRow(row).GetCell(4).NumericCellValue;
                            string _Clabe = sheet_Information.GetRow(row).GetCell(5).StringCellValue;
                            string _Currency = sheet_Information.GetRow(row).GetCell(6).StringCellValue;
                            string _Account = sheet_Information.GetRow(row).GetCell(7).StringCellValue;
                            int _Active = Convert.ToInt32(sheet_Information.GetRow(row).GetCell(8).NumericCellValue);
                            int _IsBridge = Convert.ToInt32(sheet_Information.GetRow(row).GetCell(9).NumericCellValue);
                            string _RFC = ValidateText(sheet_Information.GetRow(row).GetCell(10));
                            string _Bank = sheet_Information.GetRow(row).GetCell(11).StringCellValue;
                            string _BranchOffice = sheet_Information.GetRow(row).GetCell(12).StringCellValue;
                            string _BranchNumber = ValidateText(sheet_Information.GetRow(row).GetCell(13));
                            //Address
                            string _Country = sheet_Information.GetRow(row).GetCell(14).StringCellValue;
                            string _State = sheet_Information.GetRow(row).GetCell(15).StringCellValue;
                            string _City = sheet_Information.GetRow(row).GetCell(16).StringCellValue;
                            string _Street = sheet_Information.GetRow(row).GetCell(17).StringCellValue;
                            string _OutdoorNumber = ValidateText(sheet_Information.GetRow(row).GetCell(18));
                            _InternalNumber = ValidateText(sheet_Information.GetRow(row).GetCell(19));
                            string _Colony = sheet_Information.GetRow(row).GetCell(20).StringCellValue;
                            string _ZipCode = ValidateText(sheet_Information.GetRow(row).GetCell(21));
                            _ReferenceStreet = ValidateText(sheet_Information.GetRow(row).GetCell(22));
                            string _Phone = ValidateText(sheet_Information.GetRow(row).GetCell(23));
                            //Search for necessary info
                            var Search_Currency = _CurrencyRepository.GetSingle(a => a.Name == _Currency);
                            var Search_Account = _AccountRepository.GetSingle(a => a.Description == _Account);
                            var Search_Country = _CountryRepository.GetSingle(a => a.Name == _Country);
                            var Search_State = _StateRepository.GetSingle(a => a.Name == _State);
                            var Search_City = _CityRepository.GetSingle(a => a.Name == _City);

                            BankVM Verify = new BankVM()
                            {
                                Index = _Index,
                                Code= _Code,
                                Name = _Name,
                                AccountNumber = _AccountNumber.ToString(),
                                ClientCode = _CustomerNumber.ToString(),
                                Bank_Key = _Clabe.ToString(),
                                CurrencyId = Search_Currency?.Id,
                                AccountId = Search_Account?.Id,
                                Active = _Active == 1 ? true : false,
                                Is_bridge = _IsBridge == 1 ? true : false,
                                Is_layout = false,
                                Bank_RFC = _RFC,
                                Bank_Name = _Bank,
                                BankBranch_Name = _BranchOffice,
                                BankBranch_Number = _BranchNumber,
                                CountryId = Search_Country?.Id,
                                StateId = Search_State?.Id,
                                CityId = Search_City?.Id,
                                Street = _Street,
                                OutdoorNumber = _OutdoorNumber,
                                InteriorNumber = _InternalNumber,
                                Colony = _Colony,
                                PostalCode = _ZipCode,
                                ReferenceStreet = _ReferenceStreet,
                                PhoneNumber = _Phone,
                                AutogenerateCode=_CompanyRepository.GetSingle(x=>x.Id==CurrentCompanyId).CompanySystemAlteration.AutogenerateFolio_Banks
                            };

                            var Utility = Verify.GetNames();
                            var GetNow = Utility.GetType().GetProperties();

                            BankVMValidator Validator = new BankVMValidator();
                            var Result = Validator.Validate(Verify);

                            foreach (var item in Result.Errors)
                                ModelState.AddModelError("", "Index " + _Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                            List_Bank.Add(Verify);
                        }
                    }
                    catch (Exception e)
                    {
                        ModelState.AddModelError("", "Index " + _Index + ": " + e.Message);
                    }
                }
                #endregion

                #region Save
                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                    {
                        try
                        {
                            var company = _CompanyRepository.GetSingle(a => a.Id == CurrentCompanyId);
                            foreach (var item in List_Bank)
                            {
                                Model.Bank AddBank = new Model.Bank();
                                item.Balance = 0;
                                item.Code = company.CompanySystemAlteration.AutogenerateFolio_Banks ? _BankRepository.BankNextFolio(_CompanySystemAlterationRepository, CurrentCompanyId).ToString() : item.Code;
                                AddBank.UpdateBank(item, CurrentUserId, true);
                                AddBank.Cat_CompanyId_FK = CurrentCompanyId;

                                bool Exists = _BankRepository.AcccountExists(item.AccountNumber, null, CurrentCompanyId);
                                if (Exists)
                                {
                                    ModelState.AddModelError("", "Index " + item.Index + ": " + Resource.CodeExists);
                                    break;
                                }
                                else
                                {
                                    _BankRepository.Add(AddBank);
                                    _unitOfWork.Commit();
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", Resource.SavingError + ": " + e.Message);
                        }
                        Scope.Complete();
                    }
                }
                #endregion
            }
            catch (Exception e)
            {
                ModelState.AddModelError("", e.Message);
            }

            return View();
        }


    
       
        public ActionResult ItemKits()
        {
            ViewBag.Title = string.Format("{0} KITS", Resource.InitialCharge);
            ViewBag.Action = "ItemKits";
            ViewBag.FileName = "Layout_Articulo_kits";
            return View("GenericViewIC");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ItemKits(HttpPostedFileBase FileUpload)
        {
            try
            {
                string FileExtension = "";
                if (FileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(FileUpload.FileName);
                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }

                List<ItemKitsVM> Lst_ItemKits = new List<ItemKitsVM>();

                #region Prepaging data
                ISheet sheet_ItemSellerCenter;

                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(FileUpload.InputStream);
                    sheet_ItemSellerCenter = hssfwb.GetSheet("KIT-Articulo");
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(FileUpload.InputStream);
                    sheet_ItemSellerCenter = hssfwb.GetSheet("KIT-Articulo");
                }
                #endregion

                #region get Info
                for (int row = 2; row < sheet_ItemSellerCenter.LastRowNum+1; row++)
                {
                    int _Index = 0;
                    string _ItemCodeKit = "";
                    try
                    {
                        if (sheet_ItemSellerCenter.GetRow(row) != null)
                        {
                            string indx = ValidateText(sheet_ItemSellerCenter.GetRow(row).GetCell(0));

                            if (string.IsNullOrEmpty(indx))
                                break;

                            _Index = int.Parse(indx);
                            _ItemCodeKit = ValidateText(sheet_ItemSellerCenter.GetRow(row).GetCell(1));
                            if (string.IsNullOrEmpty(_ItemCodeKit))
                                break;


                            string _itemCode = ValidateText(sheet_ItemSellerCenter.GetRow(row).GetCell(2));
                            string _QuantityString = ValidateText(sheet_ItemSellerCenter.GetRow(row).GetCell(3));
                            decimal _Quantity = string.IsNullOrEmpty(_QuantityString) ? -1 : decimal.Parse(_QuantityString);



                            ItemKitsVM Verify = new ItemKitsVM()
                            {
                                Index = _Index,
                                KitCode = _ItemCodeKit,
                                ItemCode=_itemCode,
                                Quantity=_Quantity,

                            };

                            Lst_ItemKits.Add(Verify);


                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Index " + _Index + ": " + ex.Message);
                    }
                }
                #endregion

                ///Get ids FK
                if (Lst_ItemKits != null)
                {
                    foreach (var kitCode in Lst_ItemKits.GroupBy(a => a.KitCode))
                    {
                        var kitCodeData = _ArticlelRepository.GetSingle(a => a.Code == kitCode.Key);

                        if (kitCodeData == null)
                            continue;

                        foreach (var item in Lst_ItemKits.Where(a => a.KitCode == kitCode.Key).ToList().AsParallel())
                            item.KitId = kitCodeData.Id;

                    }

                    foreach (var itemCode in Lst_ItemKits.GroupBy(a => a.ItemCode))
                    {
                        var ItemData = _ArticlelRepository.GetSingle(a => a.Code == itemCode.Key);

                        if (ItemData == null)
                            continue;

                        foreach (var item in Lst_ItemKits.Where(a => a.ItemCode == itemCode.Key))
                        {
                            item.ItemId = ItemData.Id;
                            item.ItemCost = ItemData.AverageCost;
                        }
                    }

                   

                }

                //validations 

                foreach (var item in Lst_ItemKits)
                {
                    var Utility = item.GetValueName();
                    var GetNow = Utility.GetType().GetProperties();

                    ItemKitsVMVAlidator Validator = new ItemKitsVMVAlidator();
                    var Result = Validator.Validate(item);

                    foreach (var err in Result.Errors)
                        ModelState.AddModelError("", "Index " + item.Index + Utility[err.PropertyName] + ", " + err.ErrorMessage);

                }

                #region Saving


                if (ModelState.IsValid)
                {
                    using (TransactionScope Scope = new TransactionScope())
                    {
                        try
                        {
                            foreach (var itemKit in Lst_ItemKits.GroupBy(a=>a.KitId))
                            {

                               
                                #region Add Component
                        
                                   

                                var ItemsForKit = Lst_ItemKits.Where(a => a.KitId == itemKit.Key);
                                    if (ItemsForKit.Count() > 0)
                                    {

                                    _ArticleComponentRepository.DeleteWhere(w => w.Parent_ArticleId_FK == itemKit.Key);
                                    _unitOfWork.Commit();

                                    decimal Cost = 0;
                                    var ItemParent = _ArticlelRepository.GetSingle(a => a.Id == itemKit.Key);

                                    foreach (var item in ItemsForKit)
                                        {

                                        ArticleComponent AC = new ArticleComponent
                                        {
                                            Soon_ArticleId_FK = item.ItemId.Value,
                                            Price = item.ItemCost,
                                            Quantity = item.Quantity,
                                            Created_Date = DateTime.Now,
                                            Created_User = CurrentUserId
                                        };
                                        Cost += (item.ItemCost*item.Quantity.Value);
                                        ItemParent.ParentArticleComponent.Add(AC);
                                        }

                                        ItemParent.AverageCost = Cost;

                                    _ArticlelRepository.Edit(ItemParent);
                                    _unitOfWork.Commit();
                                }

                                #endregion


                          

                            }
                        }
                        catch (Exception e)
                        {
                            ModelState.AddModelError("", Resource.SavingError + ": " + e.Message);
                        }
                        Scope.Complete();
                    }
                }
                #endregion
            }
            catch (Exception)
            {

                throw;
            }

            ViewBag.Title = string.Format("{0} KITS", Resource.InitialCharge);
            ViewBag.Action = "ItemKits";
            ViewBag.FileName = "Layout_Articulo_kits";
            return View("GenericViewIC");
        }




        public ActionResult Invoices()
        {
            ViewBag.Title = string.Format("{0}", Resource.Invoices);
            ViewBag.Action = "Invoices";
            ViewBag.FileName = "Layout_Facturas";
            return View("GenericViewIC");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Invoices(HttpPostedFileBase FileUpload)
        {
            try
            {
                string FileExtension = "";
                if (FileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(FileUpload.FileName);
                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }


                #region Prepaging data
                ISheet sheet_Invoices;


                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(FileUpload.InputStream);
                    sheet_Invoices = hssfwb.GetSheetAt(0);
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(FileUpload.InputStream);
                    sheet_Invoices = hssfwb.GetSheetAt(0);
                }

                List<InvoiceCIVM> lstInvoices = new List<InvoiceCIVM>();
                for (int row = 1; row < sheet_Invoices.LastRowNum + 1; row++)
                {
                    int _Index = 0;

                    try
                    {
                        if (sheet_Invoices.GetRow(row) == null)
                            continue;

                        string indx = ValidateText(sheet_Invoices.GetRow(row).GetCell(0));

                        if (string.IsNullOrEmpty(indx))
                            break;

                        _Index = int.Parse(indx);
                        string UUID = ValidateText(sheet_Invoices.GetRow(row).GetCell(1));
                        string Customer = ValidateText(sheet_Invoices.GetRow(row).GetCell(2));
                        string Currency = ValidateText(sheet_Invoices.GetRow(row).GetCell(3));
                        string ExchangeRate = ValidateText(sheet_Invoices.GetRow(row).GetCell(4));
                        string Total = ValidateText(sheet_Invoices.GetRow(row).GetCell(5));
                        string IVA = ValidateText(sheet_Invoices.GetRow(row).GetCell(6));
                        string PaymentTerms = ValidateText(sheet_Invoices.GetRow(row).GetCell(7));
                        string WayToPay = ValidateText(sheet_Invoices.GetRow(row).GetCell(8));
                        string PayMethod = ValidateText(sheet_Invoices.GetRow(row).GetCell(9));
                        string PurchaseOrder = ValidateText(sheet_Invoices.GetRow(row).GetCell(10));
                        string Comments = ValidateText(sheet_Invoices.GetRow(row).GetCell(11));
                        string CretedUser = ValidateText(sheet_Invoices.GetRow(row).GetCell(12));
                        string dateInvoice = ValidateText(sheet_Invoices.GetRow(row).GetCell(13));

                        decimal _iva = 0;
                        if (!string.IsNullOrEmpty(IVA))
                            _iva = decimal.Parse(IVA);

                        string WayToPayCode = "";
                        if (!string.IsNullOrEmpty(WayToPay))
                        {
                            var waytopayChar = WayToPay.Split('-');
                            WayToPayCode = waytopayChar[0];
                        }

                        InvoiceCIVM invoiceCIVM = new InvoiceCIVM()
                        {
                            Index = _Index,
                            UUID = UUID.Trim(),
                            Customer = Customer.Trim(),
                            CreatedUser = CretedUser.Trim(),
                            Currency = Currency,
                            ExchangeRate = decimal.Parse(ExchangeRate),
                            IVA = _iva,
                            PaymentTerms = PaymentTerms,
                            WayToPay = WayToPayCode,
                            PayMethod = PayMethod,
                            //SubTotal = decimal.Parse(SubTotal),
                            Total = decimal.Parse(Total),
                            Comments = Comments,
                            PurchaseOrder = PurchaseOrder,
                        };

                        DateTime.TryParse(dateInvoice, out DateTime InvoiceDate);
                        invoiceCIVM.InvoiceDate = InvoiceDate;



                        lstInvoices.Add(invoiceCIVM);
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Index " + _Index + ": " + ex.Message);
                    }
                }
                #endregion

                if (!ModelState.IsValid)
                    goto _return;
                #region Get ids
                var customer = lstInvoices.Select(a => a.Customer).Distinct().ToList();
                foreach (var CustomerRFC in customer)
                {
                    var Customer = _CustomerRepository.GetSingle(a => a.Code == CustomerRFC && a.Cat_CompanyId_FK == CurrentCompanyId);
                    if (Customer == null)
                    {
                        ModelState.AddModelError("", string.Format("CLiente no localizado=> " + CustomerRFC));
                        continue;
                    }

                    foreach (var item in lstInvoices.Where(a => a.Customer == CustomerRFC))
                    {
                        item.CustomerId = Customer.Id;
                        item.CustomerForeign = Customer.Foreign;
                        item.Cat_SAT_UseCFDIId = Customer.Cat_SAT_UseCFDIId_FK;
                        if(Customer.CustomerShipTo.Count()!=0)
                            item.ShiptoId = Customer.CustomerShipTo.FirstOrDefault().Id ;

                    }
                }

                foreach (var CurrencyCode in lstInvoices.GroupBy(a => a.Currency))
                {
                    var Currency = _CurrencyRepository.GetSingle(a => a.Code == CurrencyCode.Key);
                    if (Currency == null)
                    {
                        ModelState.AddModelError("", string.Format("Moneda no localizado=> " + CurrencyCode.Key));
                        continue;
                    }

                    foreach (var item in lstInvoices.Where(a => a.Currency == CurrencyCode.Key))
                        item.CurrencyId = Currency.Id;
                }

                foreach (var PaymentTermsCode in lstInvoices.GroupBy(a => a.PaymentTerms))
                {
                    int Days = int.Parse(PaymentTermsCode.Key);
                    var PaymentTerms = _PaymentTermsRepository.GetSingle(a => a.Days == Days);
                    if (PaymentTerms == null)
                    {
                        ModelState.AddModelError("", string.Format("Terminos de pago no localizado=> " + PaymentTermsCode.Key));
                        continue;
                    }

                    foreach (var item in lstInvoices.Where(a => a.PaymentTerms == PaymentTermsCode.Key))
                        item.Cat_PaymentTermsId = PaymentTerms.Id;
                }

                foreach (var WayToPayCode in lstInvoices.GroupBy(a => a.WayToPay))
                {
                    var WayToPay = _SAT_WayToPayRepository.GetSingle(a => a.Code == WayToPayCode.Key);
                    if (WayToPay == null)
                    {
                        ModelState.AddModelError("", string.Format("Forma de pago no localizado=> " + WayToPayCode.Key));
                        continue;
                    }

                    foreach (var item in lstInvoices.Where(a => a.WayToPay == WayToPayCode.Key))
                        item.Cat_SAT_WayToPayId = WayToPay.Id;
                }

                foreach (var PaymentMethodCode in lstInvoices.GroupBy(a => a.PayMethod))
                {
                    var PaymentMethod = _SAT_PaymentMethodRepository.GetSingle(a => a.Code == PaymentMethodCode.Key);
                    if (PaymentMethod == null)
                    {
                        ModelState.AddModelError("", string.Format("Metodo de pago no localizado=> " + PaymentMethodCode.Key));
                        continue;
                    }

                    foreach (var item in lstInvoices.Where(a => a.PayMethod == PaymentMethodCode.Key))
                        item.Cat_SAT_PaymentMethodId= PaymentMethod.Id;
                }

                foreach (var userName in lstInvoices.GroupBy(a => a.CreatedUser))
                {
                    var UserData = _UserRepository.GetSingle(a => a.UserName == userName.Key);
                    if (UserData == null)
                    {
                        ModelState.AddModelError("", string.Format("usuario no localizado=> " + userName.Key));
                        continue;
                    }

                    foreach (var item in lstInvoices.Where(a => a.CreatedUser == userName.Key))
                        item.CreatedUserId = UserData.Id;
                }

                int ClassTax = (int)eClassTaxes.Trasladado, Tax = (int)eTaxes.IVA;
                foreach (var taxValue in lstInvoices.GroupBy(a => a.IVA))
                {
                    
                    var TaxData = _ValueTaxesRepository.GetSingle(a =>a.TaxClassId_FK== ClassTax && a.TaxesId_FK==Tax &&  a.Value == taxValue.Key);
                    if (TaxData == null)
                    {
                        ModelState.AddModelError("", string.Format("Impuesto no localizado=> " + taxValue.Key));
                        continue;
                    }

                    foreach (var item in lstInvoices.Where(a => a.IVA == taxValue.Key))
                    {
                        item.ValueTaxesId = TaxData.Id;
                        item.TaxData = TaxData;
                    }
                }


                #endregion

                var ItemToInvoice = _ArticlelRepository.GetSingle(a => a.Name == "CI_Invoice" && a.Cat_CompanyId_FK == CurrentCompanyId);
                if (ItemToInvoice == null)
                    ModelState.AddModelError("", "Producto para facturar no se encontro en la db, agregar producto con codigo CI_Invoice");

                if (!ModelState.IsValid)
                    goto _return;


                List<Model.CFDI_Invoice> LstNewInvoices = new List<CFDI_Invoice>();
                int StarFolioInvoice = _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CurrentCompanyId).Invoice;
                int FOlioStart = _CFDI_InvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CurrentCompanyId && a.Folio < StarFolioInvoice)
                                                        .Select(a => a.Folio)
                                                        .DefaultIfEmpty(0)
                                                        .Max()+1;



                foreach(var cfd in lstInvoices)
                {
                    CFDI_Invoice NewInvoice = new CFDI_Invoice()
                    {
                        Cat_CompanyId_FK = CurrentCompanyId,
                        CurrentCfdiVersion = CurrentCfdiVersion,
                        Folio = FOlioStart,
                    };


                    decimal UnitPrice = cfd.Total.Value, TaxValues=0, AMount=0;

                    if( ItemToInvoice.Sys_TypeTaxeId_FK == 2)//Impuesto incluido
                    {
                         TaxValues = (cfd.Total - (cfd.Total / ((cfd.IVA / 100) + 1)))??0;
                        UnitPrice = (cfd.Total - TaxValues).Value;
                        AMount = cfd.Total.Value;
                        
                    }


                    InvoiceTaxDirectVM vm = new InvoiceTaxDirectVM()
                    {
                        IVA = cfd.IVA,
                        CustomerId = cfd.CustomerId,
                        CurrencyId = cfd.CurrencyId,
                        ExchangeRate = cfd.ExchangeRate,
                        Comments = cfd.Comments,
                        PurchaseOrder = cfd.PurchaseOrder,
                        Cat_PaymentTermsId = cfd.Cat_PaymentTermsId,
                        Cat_SAT_UseCFDIId = cfd.Cat_SAT_UseCFDIId,
                        Cat_SAT_WayToPayId = cfd.Cat_SAT_WayToPayId,
                        Cat_SAT_PaymentMethodId = cfd.Cat_SAT_PaymentMethodId,
                        ValueTaxesId = cfd.ValueTaxesId,
                        Lst_Items = new List<ViewModels.Invoice.InvoicePOSVM>() {
                        new InvoicePOSVM(){
                            ToInvoice=true,
                                Items=new List<InvoiceItemVM>(){
                                    new InvoiceItemVM(){
                                    QuantityToBeSupplied=1,
                                    Importe=cfd.Total,
                                    Impuesto=TaxValues,
                                    Sys_TypeTaxeId=2,
                                    UnitPrice=cfd.Total,
                                    ImpuestoUnitario=TaxValues,
                                    IVA=TaxValues,
                                    ArticleId=ItemToInvoice.Id,

                                    }
                                }
                            }
                        }
                    };
                    NewInvoice.NewInvoice(vm, cfd.CreatedUserId, cfd.TaxData);
                    NewInvoice.UUID = cfd.UUID;
                    NewInvoice.ThisInvoiceHasAnyTransferInvoice = false;
                    NewInvoice.RetentionAmount = 0;
                    NewInvoice.Cat_CustomerShipToId_FK = cfd.ShiptoId;

                    foreach (var item in NewInvoice.CFDI_InvoiceItem.Where(w => w.UnitPrice < 0))
                    {
                        NewInvoice.Cat_TypeInvoiceId_FK = 2;
                        NewInvoice.Cat_SAT_TypeDocumentId_FK = 2;
                        NewInvoice.Cat_SAT_TypeRelationId_FK = 1;
                        item.Amount = item.Amount * -1;
                        item.UnitPrice= item.UnitPrice * -1;
                        NewInvoice.ToPay = NewInvoice.ToPay * -1;
                        NewInvoice.Total = NewInvoice.Total * -1;
                        NewInvoice.SubTotal = NewInvoice.SubTotal * -1;
                    }


                    LstNewInvoices.Add(NewInvoice);
                    FOlioStart++;

                }

                if (lstInvoices.Count > 0)
                {
                    _CFDI_InvoiceRepository.AddRange(LstNewInvoices);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", e.Message);
            }

            _return:

            ViewBag.Title = string.Format("{0}", Resource.Invoices);
            ViewBag.Action = "Invoices";
            ViewBag.FileName = "Layout_Facturas";
            return View("GenericViewIC");
        }


        public ActionResult InvoicesPP()
        {
            ViewBag.Title = string.Format("{0} |  {1}", Resource.Invoices, Resource.Provider);
            ViewBag.Action = "InvoicesPP";
            ViewBag.FileName = "Layout_FacturasProveedor";
            return View("GenericViewIC");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InvoicesPP(HttpPostedFileBase FileUpload)
        {
            try
            {
                string FileExtension = "";
                if (FileUpload == null)
                    ModelState.AddModelError("", Resource.YouMustSelectAFile);
                else
                {
                    FileExtension = Path.GetExtension(FileUpload.FileName);
                    if (FileExtension != ".xls" && FileExtension != ".xlsx")
                        ModelState.AddModelError("", Resource.ExcelError);
                }


                #region Prepaging data
                ISheet sheet_Invoices;


                if (FileExtension == ".xls")
                {
                    HSSFWorkbook hssfwb = new HSSFWorkbook(FileUpload.InputStream);
                    sheet_Invoices = hssfwb.GetSheetAt(0);
                }
                else
                {
                    XSSFWorkbook hssfwb = new XSSFWorkbook(FileUpload.InputStream);
                    sheet_Invoices = hssfwb.GetSheetAt(0);
                }

                List<InvoicePPCIVM> lstInvoices = new List<InvoicePPCIVM>();
                for (int row = 1; row < sheet_Invoices.LastRowNum + 1; row++)
                {
                    int _Index = 0;

                    try
                    {
                        if (sheet_Invoices.GetRow(row) == null)
                            continue;

                        string indx = ValidateText(sheet_Invoices.GetRow(row).GetCell(0));

                        if (string.IsNullOrEmpty(indx))
                            break;

                        _Index = int.Parse(indx); 
                        string Folio = ValidateText(sheet_Invoices.GetRow(row).GetCell(1));
                        string RFCProvider = ValidateText(sheet_Invoices.GetRow(row).GetCell(2));
                        string ProviderName = ValidateText(sheet_Invoices.GetRow(row).GetCell(3));
                        string Currency = ValidateText(sheet_Invoices.GetRow(row).GetCell(4));
                        string ExchangeRate = ValidateText(sheet_Invoices.GetRow(row).GetCell(5));
                        string Total = ValidateText(sheet_Invoices.GetRow(row).GetCell(6));
                        string ToPay = ValidateText(sheet_Invoices.GetRow(row).GetCell(7));
                        string InvoiceDate = ValidateText(sheet_Invoices.GetRow(row).GetCell(8));
                        string UUID = ValidateText(sheet_Invoices.GetRow(row).GetCell(9));
                        string Gasto = ValidateText(sheet_Invoices.GetRow(row).GetCell(10));
                        string NC = ValidateText(sheet_Invoices.GetRow(row).GetCell(11));
                        string TipoComprobante = ValidateText(sheet_Invoices.GetRow(row).GetCell(12));
                        string IVAP = ValidateText(sheet_Invoices.GetRow(row).GetCell(13));
                        string IVA = ValidateText(sheet_Invoices.GetRow(row).GetCell(14));
                        string RetencionP = ValidateText(sheet_Invoices.GetRow(row).GetCell(15));
                        string Retencion = ValidateText(sheet_Invoices.GetRow(row).GetCell(16));
                        string Pedimento = ValidateText(sheet_Invoices.GetRow(row).GetCell(17));

                        decimal _iva = 0;
                        decimal _Retencion = 0;
                        double _InvoiceDate = 0;
                        bool _Gasto = false;
                        bool _NC = false;
                        bool _Pedimento = false;

                        if (!string.IsNullOrEmpty(IVA))
                            _iva = decimal.Parse(IVA);

                        if (!string.IsNullOrEmpty(Retencion))
                            _Retencion = decimal.Parse(Retencion);

                        if (!string.IsNullOrEmpty(Gasto))
                            _Gasto = Gasto == "0" ? false : true; 
                        if (!string.IsNullOrEmpty(NC))
                            _NC = NC == "0" ? false : true;
                        if (!string.IsNullOrEmpty(Pedimento))
                            _Pedimento = Pedimento == "0" ? false : true;

                        if (!string.IsNullOrEmpty(InvoiceDate))
                            _InvoiceDate = double.Parse(InvoiceDate);


                        InvoicePPCIVM invoiceCIVM = new InvoicePPCIVM()
                        {
                            Index = _Index,
                            Folio = Folio.Trim(),
                            RFCProvider = RFCProvider.Trim(),
                            ProviderName = ProviderName.Trim(),
                            Currency = Currency,
                            ExchangeRate = decimal.Parse(ExchangeRate),
                            Total = decimal.Parse(Total),
                            ToPay = decimal.Parse(ToPay),
                            UUID = UUID,
                            Gasto = _Gasto,
                            NC = _NC,
                            Pedimento = _Pedimento,
                            TipoComprobante = TipoComprobante,
                            IVAP = IVAP,
                            IVA = _iva,
                            Retencion = _Retencion,
                            PPInvoice = new PPInvoice()
                        };
                        DateTime dateTime = DateTime.FromOADate(_InvoiceDate); 
                        invoiceCIVM.InvoiceDate = dateTime;



                        lstInvoices.Add(invoiceCIVM);
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Index " + _Index + ": " + ex.Message);
                    }
                }
                #endregion

                if (!ModelState.IsValid)
                    goto _return;
                #region Get ids
                var ProviderL = lstInvoices.Select(a => a.RFCProvider).Distinct().ToList();
                foreach (var RFCProvider in ProviderL)
                {
                    var Provider = _ProviderRepository.GetSingle(a => a.RFC == RFCProvider && a.Cat_CompanyId_FK == CurrentCompanyId);
                    if (Provider == null)
                    {
                        ModelState.AddModelError("", string.Format("Proveedor no localizado=> " + RFCProvider));
                        continue;
                    }

                    foreach (var item in lstInvoices.Where(a => a.RFCProvider == RFCProvider))
                    {
                        item.PPInvoice = new PPInvoice();
                        item.PPInvoice.Cat_ProviderId_FK = Provider.Id;
                        item.PPInvoice.ProviderRFC = Provider.RFC;
                        item.PPInvoice.ProviderName = Provider.Name; 
                    }
                }

                foreach (var CurrencyCode in lstInvoices.GroupBy(a => a.Currency))
                {
                    var CurrencyGet = _CurrencyRepository.GetSingle(a => a.Code == CurrencyCode.Key);
                    if (CurrencyGet == null)
                    {
                        ModelState.AddModelError("", string.Format("Moneda no localizado=> " + CurrencyCode.Key));
                        continue;
                    }

                    foreach (var item in lstInvoices.Where(a => a.Currency == CurrencyCode.Key))
                    {
                        item.PPInvoice.Cat_CurrencyId_FK = CurrencyGet.Id;
                        item.PPInvoice.TypeCoin = CurrencyGet.Code;
                    }
                }
                   
                #endregion 

                if (!ModelState.IsValid)
                    goto _return;


                List<Model.PPInvoice> LstNewInvoices = new List<PPInvoice>();

                Company Comp = _CompanyRepository.GetSingle(s => s.Id == CurrentCompanyId);
                foreach (var cfd in lstInvoices)
                { 
                    cfd.PPInvoice.Cat_CompanyId_FK = CurrentCompanyId;
                    cfd.PPInvoice.InvoiceFolio = cfd.Folio;
                    cfd.PPInvoice.ClientRFC = Comp.RFC;
                    cfd.PPInvoice.ProviderRFC = cfd.RFCProvider;
                    cfd.PPInvoice.ProviderName = cfd.ProviderName;
                    cfd.PPInvoice.TypeCoin = cfd.Currency;
                    cfd.PPInvoice.LastMonthRate = cfd.ExchangeRate;
                    cfd.PPInvoice.Rate = cfd.ExchangeRate;
                    cfd.PPInvoice.Amount = cfd.Total;
                    cfd.PPInvoice.ToPay = cfd.ToPay.Value;
                    cfd.PPInvoice.AmountMXN = cfd.Total * cfd.ExchangeRate;
                    cfd.PPInvoice.InvoiceDate = cfd.InvoiceDate;
                    cfd.PPInvoice.UUID = cfd.UUID;
                    cfd.PPInvoice.PP_InvoiceStatusID_FK = 2;
                    cfd.PPInvoice.InvoiceDate = cfd.InvoiceDate;
                    cfd.PPInvoice.Complement = cfd.Gasto;
                    cfd.PPInvoice.CreditNote = cfd.NC;
                    cfd.PPInvoice.Tax = false;
                    cfd.PPInvoice.IVA = 0;
                    cfd.PPInvoice.Tax_Amount = 0;
                    cfd.PPInvoice.Retention = 0;
                    cfd.PPInvoice.Pedimento = cfd.Pedimento;
                    cfd.PPInvoice.Created_Date = DateTime.Now;
                    cfd.PPInvoice.Created_User = CurrentUserId;

                    if (cfd.IVA != 0)
                    {
                        PPTaxs PT = new PPTaxs();
                        PT.Retention = false;
                        PT.IVA = true;
                        PT.Tasa = Convert.ToDecimal(cfd.IVAP) > 100 ? Convert.ToDecimal(cfd.IVAP) / 1 : Convert.ToDecimal(cfd.IVAP);
                        PT.Total = cfd.IVA.Value;
                        PT.TaxCodeSAT = "002";
                        PT.Created_Date = DateTime.Now;
                        PT.Created_User = CurrentUserId;
                        cfd.PPInvoice.PPTaxs.Add(PT);
                    }

                    if (cfd.Retencion != 0)
                    {
                        PPTaxs PT = new PPTaxs();
                        PT.Retention = true;
                        PT.IVA = false;
                        PT.Tasa = Convert.ToDecimal(cfd.RetencionP) > 100 ? Convert.ToDecimal(cfd.RetencionP) / 1 : Convert.ToDecimal(cfd.IVAP);
                        PT.Total = cfd.Retencion.Value;
                        PT.TaxCodeSAT = "002";
                        PT.Created_Date = DateTime.Now;
                        PT.Created_User = CurrentUserId;
                        cfd.PPInvoice.PPTaxs.Add(PT);
                    }

                    PPInvoiceHistorical PH = new PPInvoiceHistorical();
                    PH.Comments = "Carga inicial";
                    PH.Created_Date = DateTime.Now;
                    PH.Created_User = CurrentUserId;
                    PH.PP_InvoiceStatusID_FK = cfd.PPInvoice.PP_InvoiceStatusID_FK;
                    cfd.PPInvoice.PPInvoiceHistorical.Add(PH);

                    LstNewInvoices.Add(cfd.PPInvoice); 

                }

                if (lstInvoices.Count > 0)
                {
                    _PPInvoiceRepository.AddRange(LstNewInvoices);
                    _unitOfWork.Commit();
                }
            }
            catch (Exception e)
            {

                ModelState.AddModelError("", e.Message);
            }

        _return:

            ViewBag.Title = string.Format("{0} |  {1}", Resource.Invoices, Resource.Provider);
            ViewBag.Action = "InvoicesPP";
            ViewBag.FileName = "Layout_FacturasProveedor";
            return View("GenericViewIC");
        }

        #region DownloadLayouts
        public ActionResult DownloadCI_Inventory()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout CI.xlsx";
                string FullPath = Server.MapPath(FilePath);
                if (System.IO.File.Exists(FullPath))
                {
                    byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                    return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout CI.xlsx");
                }
                else
                    return Content(Resource.NoDataFound);
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        public ActionResult DownloadBOM()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout BOM.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout BOM.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        //Layout Articulos
        public ActionResult DownloadArticleLayout()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout Articulos.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout Articulos.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DownloadCustomer()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout Clientes.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout Clientes.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DownloadProvider()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout_Proveedores.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout_Proveedores.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DownloadType()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout TipoArticulo.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout TipoArticulo.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DownloadClass()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout Clase.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout Clase.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DownloadGroup()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout Grupo.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout Grupo.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DownLoadSubGroup()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout Subgrupo.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout Subgrupo.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        //proceso, cuenta, leyenda fac, maquina y banco
        public ActionResult DownloadProcess()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout Procesos.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout Procesos.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DownloadAccount()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout CuentaContable.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout CuentaContable.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DownloadInvLegend()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout LeyendaFactura.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout LeyendaFactura.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DownloadMachine()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout Maquinas.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout Maquinas.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DownloadBankLayout()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout Bancos.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout Bancos.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        public ActionResult DownloadSale()
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/Layout_Ventas.xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, "Layout_Ventas.xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }

        public ActionResult DowloadFileGenericViews(string NameFile )
        {
            try
            {
                string DefaultFolder = "~/App_Data";
                string FilePath = DefaultFolder + "/"+ NameFile + ".xlsx";
                string FullPath = Server.MapPath(FilePath);
                byte[] FileBytes = System.IO.File.ReadAllBytes(FullPath);
                return File(FileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, NameFile+".xlsx");
            }
            catch
            {
                return Content("No file name provided");
            }
        }
        #endregion

        #endregion

        #region Public
        public List<ArticlePriceVM> Lst_PricesIndex(List<ArticlePriceVM> lst)
        {
            if (lst.Count >= 6)
            {
                if (lst.Count > 6)
                {
                    while (6 < lst.Count)
                        lst.Remove(lst.Where(a => a.Index == lst.Max(b => b.Index)).FirstOrDefault());
                }

                return lst;
            }

            lst.Add(new ArticlePriceVM()
            {
                Index = lst.Max(a => a.Index) + 1,
                Active = false,
                Id = -1
            });

            return Lst_PricesIndex(lst);
        }

        public string ValidateText(ICell Value)
        {
            if (Value == null)
                return "";

            if (Value.CellType == CellType.Numeric)
                return Value.NumericCellValue.ToString();
            else
                return Value.StringCellValue;
        }

        #endregion

        #region Private 
        public void SaveSale(HttpPostedFileBase FileUpload, bool takePriceFromFKSellercenter)
        {
            string FileExtension = "";
            if (FileUpload == null)
                ModelState.AddModelError("", Resource.YouMustSelectAFile);
            else
            {
                FileExtension = Path.GetExtension(FileUpload.FileName);

                if (FileExtension != ".xls" && FileExtension != ".xlsx")
                    ModelState.AddModelError("", Resource.ExcelError);
            }

            List<SaleVM> List_Sales = new List<SaleVM>();

            #region Preparing data
            ISheet sheet_Sales;



            if (FileExtension == ".xls")
            {
                HSSFWorkbook hssfwb = new HSSFWorkbook(FileUpload.InputStream);
                sheet_Sales = hssfwb.GetSheet("Ventas");

            }
            else
            {
                XSSFWorkbook hssfwb = new XSSFWorkbook(FileUpload.InputStream);
                sheet_Sales = hssfwb.GetSheet("Ventas");

            }
            #endregion

            #region Processing Data
            for (int row = 3; row < sheet_Sales.LastRowNum + 1; row++)
            {
                int _Index = 0;
                try
                {
                    if (sheet_Sales.GetRow(row) == null)
                        break;

                    string IndexTemp = ValidateText(sheet_Sales.GetRow(row).GetCell(0));
                    if (string.IsNullOrEmpty(IndexTemp))
                        continue;

                    _Index = int.Parse(IndexTemp);

                    #region SAle Data
                    string _Code = ValidateText(sheet_Sales.GetRow(row).GetCell(1));

                    if (_Code == "")
                        continue;

                    string _WarehouseCode = ValidateText(sheet_Sales.GetRow(row).GetCell(2));
                    string _customerName = ValidateText(sheet_Sales.GetRow(row).GetCell(3));
                    string _currencyCode = ValidateText(sheet_Sales.GetRow(row).GetCell(4));
                    string _CustomerPuurchaseOrder = ValidateText(sheet_Sales.GetRow(row).GetCell(8));
                    string _InternalObservation = ValidateText(sheet_Sales.GetRow(row).GetCell(9));
                    string _ObservationCustomer = ValidateText(sheet_Sales.GetRow(row).GetCell(10));
                    string _Incoterm = ValidateText(sheet_Sales.GetRow(row).GetCell(6));
                    DateTime? _RequiredDateGral = sheet_Sales.GetRow(row).GetCell(7).DateCellValue;


                    SaleVM sale = new SaleVM();

                    int _ZeroRate = Convert.ToInt32(sheet_Sales.GetRow(row).GetCell(11).NumericCellValue);
                    int _DaysCredit = Convert.ToInt32(sheet_Sales.GetRow(row).GetCell(5).NumericCellValue);
                    int _FromSellerCenter = Convert.ToInt32(sheet_Sales.GetRow(row).GetCell(12).NumericCellValue);

                    string _SellerCenter = ValidateText(sheet_Sales.GetRow(row).GetCell(13));
                    string _createDatestring = ValidateText(sheet_Sales.GetRow(row).GetCell(14));

                    DateTime? _createDate = DateTime.Now;
                    if (sheet_Sales.GetRow(row).GetCell(14).CellType == CellType.String)
                        _createDate = DateTime.Parse(_createDatestring);
                    else
                        _createDate = sheet_Sales.GetRow(row).GetCell(14).DateCellValue;

                    //DateTime? _createDate = sheet_Sales.GetRow(row).GetCell(14).DateCellValue; //string.IsNullOrEmpty(_createDatestring) ? DateTime.Now : DateTime.Parse(_createDatestring);


                    int? _IncotermId = _IncotermRepository.GetSingle(a => a.Code == _Incoterm)?.Id;

                    int? _CurrencyId = _CurrencyRepository.GetSingle(a => a.Code == _currencyCode)?.Id;
                    int? _WarehouseId = _WarehouseRepository.GetSingle(a => a.Code == _WarehouseCode && a.Cat_CompanyId_FK == CurrentCompanyId)?.Id;
                    int? _DaysCreditId = _PaymentTermsRepository.GetSingle(a => a.Days == _DaysCredit)?.Id;

                    sale = new SaleVM()
                    {
                        FolioNomenclatura = _Code,
                        WHS_WarehouseId = _WarehouseId,

                        CurrencyId = _CurrencyId,
                        PaymentTermId = _DaysCreditId,
                        IncotermId = _IncotermId,
                        CommitmentDate = _RequiredDateGral,
                        PurchaseOrder = _CustomerPuurchaseOrder,
                        Observations = _InternalObservation,
                        ObservationsForCustomer = _ObservationCustomer,
                        ZeroRate = _ZeroRate == 1,
                        FromSellerCenter = _FromSellerCenter == 1,
                        SellerCenterId = sale.SellerCenterId
                    };


                    if (_FromSellerCenter == 1)
                    {
                        if (string.IsNullOrEmpty(_SellerCenter))
                            ModelState.AddModelError("", string.Format("venta, index => {0},  El Seller Center es requerido.", _Index));
                        else
                        {
                            var SellerCenter = _SellerCenterRepository.GetSingle(a => a.Code == _SellerCenter && a.Active && a.Cat_CompanyId_FK == CurrentCompanyId);


                            if (SellerCenter == null)
                            {
                                ModelState.AddModelError("", String.Format("Venta, Index  => {0}, El seller center {1}, No existe en la base de datos", _Index, _SellerCenter));
                                continue;
                            }
                            else
                            {
                                sale.SellerCenterId = SellerCenter.Id;
                                sale.CustomerId = SellerCenter.CustomerId_FK;
                            }

                        }
                    }
                    else
                    {
                        int? _CustomerId = _CustomerRepository.GetSingle(a => a.Name == _customerName && a.Cat_CompanyId_FK == CurrentCompanyId)?.Id;

                        sale.CustomerId = _CustomerId;
                    }



                    #endregion

                    #region Sale Items

                    List<SaleItemVM> lst_SaleItems = new List<SaleItemVM>();



                    string _ArticleCode = ValidateText(sheet_Sales.GetRow(row).GetCell(15));
                    DateTime? _RequiredDate = sheet_Sales.GetRow(row).GetCell(16).DateCellValue;
                    int _Produce = Convert.ToInt32(sheet_Sales.GetRow(row).GetCell(17).NumericCellValue);
                    string _comments = ValidateText(sheet_Sales.GetRow(row).GetCell(18));





                    int? _Amount = Convert.ToInt32(sheet_Sales.GetRow(row).GetCell(19).NumericCellValue);
                    decimal? _UnitPrice = Convert.ToDecimal(sheet_Sales.GetRow(row).GetCell(20).NumericCellValue);
                    //int? _ArticleId = _ArticlelRepository.GetSingle(a => a.Code == _ArticleCode)?.Id;

                    int? ItemId = null;
                    int? ItemUMId = null;

                    SaleItemVM GiftItem = new SaleItemVM();
                    bool addGift = false;
                    if (sale.FromSellerCenter && sale.SellerCenterId != null)
                    {
                        var item = _ArticleSellerCenterRepository.FindBy(
                                                                        a => a.SellerCenterId_FK == sale.SellerCenterId &&
                                                                        a.SKU == _ArticleCode && a.Article.Cat_CompanyId_FK == CurrentCompanyId
                                                                        ).Include(a => a.Article_gift).FirstOrDefault();
                        if (item == null)
                        {
                            ModelState.AddModelError("", string.Format("Articulos, Index=> {0}, no se ha encotrado el producto con el codigo proporcionado", _ArticleCode));
                            continue;
                        }

                        ItemId = item.ArticleId_Fk;
                        ItemUMId = item.Article.Cat_UnitOfMeasureId_FK;

                        if (takePriceFromFKSellercenter)
                        {
                            _UnitPrice = item.Price;
                        }

                        if (item.Article_gift != null)
                        {
                            GiftItem = new SaleItemVM()
                            {

                                OVFolio = _Code,
                                ArticleId = item.Gift_ArticleId_FK, //article.Id,
                                UnitOfMeasureId = item.Article_gift.Cat_UnitOfMeasureId_FK,// ItemUMId,//article.Cat_UnitOfMeasureId_FK,
                                Comments = "Regalo",
                                Produce = false,
                                Amount = 1,
                                UnitPrice = 0.00001m,
                                RequiredDate = _RequiredDate
                            };

                            addGift = true;
                        }
                    }
                    else
                    {
                        Article article = _ArticlelRepository.GetSingle(a => a.Code == _ArticleCode && a.Cat_CompanyId_FK == CurrentCompanyId);

                        if (article == null)
                        {
                            ModelState.AddModelError("", string.Format("Articulos, Index=> {0}, no se ha encotrado el producto con el codigo proporcionado", _ArticleCode));
                            continue;
                        }
                        ItemId = article.Id;
                        ItemUMId = article.Cat_UnitOfMeasureId_FK;

                    }



                    lst_SaleItems.Add(new SaleItemVM()
                    {

                        OVFolio = _Code,
                        ArticleId = ItemId, //article.Id,
                        UnitOfMeasureId = ItemUMId,//article.Cat_UnitOfMeasureId_FK,
                        Comments = _comments,
                        Produce = _Produce == 1,
                        Amount = _Amount,
                        UnitPrice = _UnitPrice,
                        RequiredDate = _RequiredDate


                    });

                    if (addGift)
                        lst_SaleItems.Add(GiftItem);

                    sale.SaleItemVM = lst_SaleItems;
                    #endregion

                    #region Sale Shipto
                    string _NameShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(21));
                    string _CountryShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(22));
                    string _StateShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(23));
                    string _CityShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(24));
                    string _StreetShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(25));
                    string _OutdoorNumberShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(26));
                    string _InternalNumberShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(27));
                    string _ZipCodeShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(28));
                    string _ColonyShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(29));
                    string _ReferenceStreetShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(30));
                    string _PhoneShipto = ValidateText(sheet_Sales.GetRow(row).GetCell(31));




                    CustomerShipToVM customerShipTo = new CustomerShipToVM()
                    {
                        Name = _NameShipto,
                        Country = _CountryShipto,
                        State = _StateShipto,
                        City = _CityShipto,
                        Street = _StreetShipto,
                        OutdoorNumber = _OutdoorNumberShipto,
                        InteriorNumber = _InternalNumberShipto,
                        PostalCode = _ZipCodeShipto,
                        Colony = _ColonyShipto,
                        ReferenceStreet = _ReferenceStreetShipto,
                        Phones = _PhoneShipto,
                        SellerCenterId = sale.SellerCenterId
                        //   SellerCenterId = _SellerCenterId,
                        // SellerCenter= _SellerCenter,


                    };


                    Dictionary<string, object> Po = new Dictionary<string, object>
                        {
                            { "State", _StateShipto },
                            { "City", _CityShipto }
                        };
                    SPGetCityId CityId = _SPGetCityIdRepository.ExecuteStoreProcedure("sp_GetCityID", Po).FirstOrDefault();


                    if (CityId != null && CityId.Id != null)
                    {
                        customerShipTo.Cat_CityId = CityId.Id;
                        var CityyData = _CityRepository.GetSingle(a => a.Id == CityId.Id);

                        if (CityyData != null)
                        {
                            customerShipTo.Cat_CountryId = CityyData.State.Cat_CountryId_FK;
                            customerShipTo.Cat_StateId = CityyData.Cat_StateId_FK;
                        }


                    }

                    sale.CustomerShipToVM = customerShipTo;

                    #endregion

                    #region Sale InvoiceTo

                    string _NameLegal = ValidateText(sheet_Sales.GetRow(row).GetCell(32));
                    string _RFC = ValidateText(sheet_Sales.GetRow(row).GetCell(33));
                    string _CountryInvoice = ValidateText(sheet_Sales.GetRow(row).GetCell(34));
                    string _StateInvoice = ValidateText(sheet_Sales.GetRow(row).GetCell(35));
                    string _CityInvoice = ValidateText(sheet_Sales.GetRow(row).GetCell(36));
                    string _WayToPay = ValidateText(sheet_Sales.GetRow(row).GetCell(37));
                    string _PaymentMethod = ValidateText(sheet_Sales.GetRow(row).GetCell(38));
                    string _CFDIUse = ValidateText(sheet_Sales.GetRow(row).GetCell(39));
                    string _TaxRegime = ValidateText(sheet_Sales.GetRow(row).GetCell(40));
                    string _StreetInvoice = ValidateText(sheet_Sales.GetRow(row).GetCell(41));
                    string _OutdoorNumberInvoice = ValidateText(sheet_Sales.GetRow(row).GetCell(42));
                    string _InternalNumberInvoice = ValidateText(sheet_Sales.GetRow(row).GetCell(43));
                    string _ZipCodeInvoice = ValidateText(sheet_Sales.GetRow(row).GetCell(44));
                    string _ColonyInvoice = ValidateText(sheet_Sales.GetRow(row).GetCell(45));
                    string _ReferenceStreetInvoice = ValidateText(sheet_Sales.GetRow(row).GetCell(46));
                    string _PhoneInvoice = ValidateText(sheet_Sales.GetRow(row).GetCell(47));



                    //int _RFC = Convert.ToInt32(sheet_SaleInvoiceTo.GetRow(row).GetCell(3).NumericCellValue);

                    int? _WayToPayId = _SAT_WayToPayRepository.GetSingle(a => a.Name == _WayToPay)?.Id;
                    int? _PaymentMethodId = _SAT_PaymentMethodRepository.GetSingle(a => a.Name == _PaymentMethod)?.Id;
                    int? _CFDIUseId = _SAT_UseCFDIRepository.GetSingle(a => a.Description == _CFDIUse)?.Id;
                    int? _TaxRegimeId = _SAT_TaxRegimeRespository.GetSingle(a => a.Name == _TaxRegime)?.Id;



                    Sale_InvoiceToVM SaleInvoiceTo = new Sale_InvoiceToVM()
                    {

                        LegalName = _NameLegal,
                        RFC = _RFC,
                        SAT_WayToPayId = _WayToPayId,
                        SAT_PaymentMethodId = _PaymentMethodId,
                        SAT_UseCfdiId = _CFDIUseId,
                        SAT_TaxRegimeId = _TaxRegimeId,
                        Street = _StreetInvoice,
                        OutdoorNumber = _OutdoorNumberInvoice,
                        InteriorNumber = _InternalNumberInvoice,
                        PostalCode = _ZipCodeInvoice,
                        Colony = _ColonyInvoice,
                        ReferenceStreet = _ReferenceStreetInvoice,
                        Phone = _PhoneInvoice

                    };

                    Dictionary<string, object> Pa = new Dictionary<string, object>
                        {
                            { "State", _StateInvoice },
                            { "City", _CityInvoice }
                        };
                    SPGetCityId CityIdShipto = _SPGetCityIdRepository.ExecuteStoreProcedure("sp_GetCityID", Pa).FirstOrDefault();



                    if (CityIdShipto != null && CityIdShipto.Id != null)
                    {
                        SaleInvoiceTo.Cat_CityId = CityIdShipto.Id;
                        var CityData = _CityRepository.GetSingle(a => a.Id == CityIdShipto.Id);

                        if (CityData != null)
                        {
                            SaleInvoiceTo.Cat_CountryId = CityData.State.Cat_CountryId_FK;
                            SaleInvoiceTo.Cat_StateId = CityData.Cat_StateId_FK;
                        }
                    }
                    sale.Sale_InvoiceToVM = SaleInvoiceTo;
                    //Validator InvoiceTo

                    //var Utility = SaleInvoiceTo.GetSale_InvoiceToNames();
                    //var GetNow = SaleInvoiceTo.GetType().GetProperties();

                    //Sale_InvoiceToVMValidator Validator = new Sale_InvoiceToVMValidator();
                    //var Result = Validator.Validate(SaleInvoiceTo);

                    //foreach (var item in Result.Errors)
                    //    ModelState.AddModelError("", "Index " + _Index + ": " + Utility[item.PropertyName] + ", " + item.ErrorMessage);

                    #endregion

                    List_Sales.Add(sale);





                }
                catch (Exception e)
                {
                    ModelState.AddModelError("", "Ventas, Index => " + _Index + ", " + e.Message);

                }
            }



            ///Unificar datos
            List<SaleVM> lstSale = new List<SaleVM>();

            ////List_Sales.GroupBy(a => a.FolioNomenclatura).ToList().ForEach(saleData =>
            ////{
            ////    SaleVM SaleOnly = new SaleVM();
            ////    var SaleItemVM = new List<SaleItemVM>();

            ////    foreach (var saleItem in List_Sales.Where(a => a.FolioNomenclatura == saleData.Key))// && a.SaleItemVM!=null && a.SaleItemVM.Count>0))
            ////        SaleItemVM.Add(saleItem.SaleItemVM.FirstOrDefault());

            ////});

            foreach (var saleData in List_Sales.GroupBy(a => a.FolioNomenclatura))
            {
                SaleVM SaleOnly = new SaleVM();
                //SaleOnly = List_Sales.FirstOrDefault(a => a.FolioNomenclatura == saleData.Key);
                var SaleItemVM = new List<SaleItemVM>();

                foreach (var saleItem in List_Sales.Where(a => a.FolioNomenclatura == saleData.Key))// && a.SaleItemVM!=null && a.SaleItemVM.Count>0))
                    foreach (var item in saleItem.SaleItemVM)
                        SaleItemVM.Add(item);

                SaleOnly = List_Sales.Where(a => a.FolioNomenclatura == saleData.Key).FirstOrDefault();
                SaleOnly.SaleItemVM = SaleItemVM;

                lstSale.Add(SaleOnly);
            }


            ///validar datos 
            ///

            foreach (var item in lstSale)
            {

                var Utility = item.GetNames();
                var GetNow = item.GetType().GetProperties();

                SaleVMValidator Validator = new SaleVMValidator();
                var Result = Validator.Validate(item);

                foreach (var error in Result.Errors)
                {
                    try
                    {
                        if (error.PropertyName.Contains('.'))
                        {
                            string VM_name = error.PropertyName.Split('.')[0].ToString();
                                ModelState.AddModelError("", (VM_name == "CustomerShipToVM" ? "Enviar a " : "Facturar a ") + "Folio: " + item.FolioNomenclatura + ": " + Utility[error.PropertyName.Split('.')[1].ToString()] + ", " + error.ErrorMessage);
                            
                                
                        }
                        else
                            ModelState.AddModelError("", "Venta, Folio => "  + item.FolioNomenclatura + ": " + Utility[error.PropertyName] + ", " + error.ErrorMessage);
                    }
                    catch (Exception e)
                    {
                        

                    }

                }


            }

            #endregion

            #region Save
            if (ModelState.IsValid)
            {
                using (TransactionScope Scope = new TransactionScope(TransactionScopeOption.RequiresNew, new TimeSpan(0, 5, 0)))
                {


                    foreach (var item in lstSale)
                    {
                        try
                        {

                            if (item.FromSellerCenter)
                            {
                                var SaleExist = _SaleRepository.FindBy(a => a.SellerId_FK == item.SellerCenterId && a.PurchaseOrder == item.PurchaseOrder).Any();

                                if (SaleExist)
                                {
                                    ModelState.AddModelError("", String.Format("OC {0} existente en la DB, no guardado", item.PurchaseOrder));
                                    continue;
                                }
                            }


                            //var DataCustomer = _CustomerRepository.GetSingle(a => a.Id == item.CustomerId);
                            decimal ExchangeRate = _CurrencyRepository.GetExchangeRateOfCurrency(item.CurrencyId.Value);

                            int Folio = _SaleRepository.NextFolio(_CompanyStartFolioRepository, CurrentCompanyId);

                            Sale NewSale = new Sale();

                            item.Folio = Folio;
                            item.LastExchangeRate = DateTime.Now;
                            item.ExchangeRate = ExchangeRate;
                            item.IVA = 16;


                            #region Add Shipto
                            item.CustomerShipToVM.Cat_CustomerId = item.CustomerId;// DataCustomer.Id;

                            CustomerShipTo AddShipTo = new CustomerShipTo();


                            AddShipTo.UpdateCustomerShipTo(item.CustomerShipToVM, CurrentUserId, true);
                            AddShipTo.Cat_CustomerId_FK = item.CustomerId.Value;//DataCustomer.Id;
                            AddShipTo.SellerCenterId_FK = item.SellerCenterId;

                            // item.FromSellerCenter = true;                    
                            AddShipTo.Active = true;
                            _CustomerShipToRepository.Add(AddShipTo);
                            _unitOfWork.Commit();

                            #endregion

                            item.CustomerShipToId = AddShipTo.Id;

                            #region Add InvoiceTo

                            Sale_InvoiceTo sale_InvoiceTo = new Sale_InvoiceTo
                            {
                                RFC = item.Sale_InvoiceToVM.RFC,
                                Created_Date = DateTime.Now,
                                Created_User = CurrentUserId,
                            };

                            if (sale_InvoiceTo.RFC.Trim() != "XAXX010101000" && sale_InvoiceTo.RFC.Trim() != "XEXX010101000")
                            {
                                sale_InvoiceTo.LegalName = item.Sale_InvoiceToVM.LegalName;
                                sale_InvoiceTo.Phone = item.Sale_InvoiceToVM.Phone;
                                sale_InvoiceTo.Street = item.Sale_InvoiceToVM.Address4;
                                sale_InvoiceTo.OutdoorNumber = item.Sale_InvoiceToVM.Address4;
                                sale_InvoiceTo.Colony = item.Sale_InvoiceToVM.Address4;
                                sale_InvoiceTo.Address4 = item.Sale_InvoiceToVM.Address4;
                                sale_InvoiceTo.ReferenceStreet = item.Sale_InvoiceToVM.ReferenceStreet;
                                sale_InvoiceTo.PostalCode = item.Sale_InvoiceToVM.PostalCode;
                                sale_InvoiceTo.City = item.Sale_InvoiceToVM.City;
                                sale_InvoiceTo.State = item.Sale_InvoiceToVM.State;
                                sale_InvoiceTo.Cat_CityId_FK = item.Sale_InvoiceToVM.Cat_CityId;


                                sale_InvoiceTo.SAT_PaymentMethodId_FK = item.Sale_InvoiceToVM.SAT_PaymentMethodId;
                                sale_InvoiceTo.SAT_TaxRegime_FK = item.Sale_InvoiceToVM.SAT_TaxRegimeId;

                                sale_InvoiceTo.SAT_UseCfdiId_FK = item.Sale_InvoiceToVM.SAT_UseCfdiId;
                                sale_InvoiceTo.SAT_WayToPayId_FK = item.Sale_InvoiceToVM.SAT_WayToPayId;

                            }


                            if (NewSale.Sale_InvoiceTo == null)
                                NewSale.Sale_InvoiceTo = new Sale_InvoiceTo();

                            NewSale.Sale_InvoiceTo = sale_InvoiceTo;

                            #endregion



                            //if (!DataCustomer.Company.CompanySystemAlteration.CounterSale)
                            //  item.SellerId = DataCustomer.Admin_UserManagerId_FK;

                            NewSale.NewSale(item, Folio, ExchangeRate, CurrentUserId, true, CurrentCompanyId);
                            NewSale.SellerId_FK = item.SellerId;
                            NewSale.ProfitPercentage = 0;
                            NewSale.AutCreditLimit = item.AutCreditLimit;
                            NewSale.SA_StatusId_FK = 2;


                                _SaleRepository.Add(NewSale);
                            _unitOfWork.Commit();

                            //CountSalesSave++;
                        }
                        catch (DbEntityValidationException dbEx)
                        {
                            var sb = new StringBuilder();
                            foreach (var validationErrors in dbEx.EntityValidationErrors)
                            {
                                foreach (var validationError in validationErrors.ValidationErrors)
                                {
                                    sb.AppendLine(string.Format("Property: {0} Error: {1}",
                                    validationError.PropertyName, validationError.ErrorMessage));
                                }
                            }
                            throw new Exception(sb.ToString(), dbEx);
                        }
                        //catch (Exception e)
                        //{

                        //    //ModelState.AddModelError("", string.Format("Venta Folio => {0}, {1} al tratar de guardar la venta", item.PurchaseOrder, Resource.AnUnexpectedError));
                        //    ////CountNotSalesSave++;
                        //}
                    }
                    Scope.Complete();
                }
            }
            #endregion


        }


       
        #endregion
    }

}
#endregion



