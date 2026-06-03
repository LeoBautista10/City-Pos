using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Model.Catalog;
using ITNS.ERP.Model.Catalog.Credit;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Model.System.enums.Catalogs;
using ITNS.ERP.Model.System.enums.Retail;
using ITNS.ERP.Model.System.enums.Sales;
using ITNS.ERP.Model.System.enums.TaxesConfig;
using ITNS.ERP.Model.System.enums.Vale;
using NPOI.SS.Formula;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;


namespace ITNS.ERP.Web.Helpers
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
        IEnumerable<SelectListItem> GetUserByCompanyAndRol(int companyId, int roleId);
        IEnumerable<SelectListItem> GetUserByCompanyAndRol(int CompanyId, string Role, bool? SystemRole);
        IEnumerable<SelectListItem> GetRoles();
        IEnumerable<SelectListItem> GetRoles(bool? System,int? CompanyId);
        IEnumerable<SelectListItem> GetUser(int? CompanyId);
        IEnumerable<SelectListItem> GetUserSellers(int CompanyId);
        IEnumerable<SelectListItem> GetUserSellersAndSupervisor(int? CompanyId, int BranchId);
        #endregion

        #region Catalog

        IEnumerable<SelectListItem> GetCompanyDevices(int Company, bool Active, bool? InputOrOutPut);//Input=true  output=false
        IEnumerable<SelectListItem> GetLocation(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetTypeInvoice();
        IEnumerable<SelectListItem> GetResponsibleUserId(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetLocationForUser(int CompanyId, int UserId, bool? Active);
        IEnumerable<SelectListItem> GetDepartment(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetDepartmentCostCenter(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetAssetClassification(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetAssetStatus();
        IEnumerable<SelectListItem> GetAssetStatusService();
        IEnumerable<SelectListItem> GetDepartmentByLocation(int LocationId, bool? Active, int UserId);
        IEnumerable<SelectListItem> GetDepartmentByLocationForUser(int CompanyId, int LocationId, int UserId, bool? Active);
        IEnumerable<SelectListItem> GetGroup(int? CompanyId, bool? Active, bool? Audit=null);
        IEnumerable<SelectListItem> GetGroupEcommerce(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetPolDiario(int? CompanyId, bool? Active );
        IEnumerable<SelectListItem> GetGroup(List<int> CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetSubGroupL(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetSubGroupPP(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetUnitOfMeasure(bool? Active);
        IEnumerable<SelectListItem> GetUnitOfMeasureOnlyCode(bool? Active);
        IEnumerable<SelectListItem> GetArticle(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArticle(int? CompanyId, bool? Active, bool? FixedAssetOnly);
        IEnumerable<SelectListItem> GetArticleIsSerailized(int? CompanyId, bool? Active, bool IsSerialized);
        IEnumerable<SelectListItem> GetArticleSE(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArticleByTypeProduct(int? CompanyId, IEnumerable<int> TypeProductIds, bool? Active);
        IEnumerable<SelectListItem> GetArticleByTypeProduct(int? CompanyId, IEnumerable<int> TypeProductIds, bool? Active, bool? Serie);
        IEnumerable<SelectListItem> GetArticleByGroup(int GroupId, bool? Active);
        IEnumerable<SelectListItem> GetArticleByGroup(List< int> GroupIds, bool? Active);
        IEnumerable<SelectListItem> GetArticleBySubGroup(int GroupId, bool? Active, bool RequireThirGroup);
        IEnumerable<SelectListItem> GetType(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetClass(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetSubGroup(int? GroupId, bool? Active);
        IEnumerable<SelectListItem> GetSubGroupEcommerce(int? GroupId, bool? Active);
        IEnumerable<SelectListItem> GetThirdGroup(int CompanyId, int GroupId, bool? Active);
        IEnumerable<SelectListItem> GetThirdGroupEcommerce(int CompanyId, int GroupId, bool? Active);
        IEnumerable<SelectListItem> GetThirdGroup(int CompanyId, List<int> GroupId, bool? Active);
        IEnumerable<SelectListItem> GetTypeProduct(bool? Active);
        IEnumerable<SelectListItem> GetTypeWarehouse(bool? Active);
        IEnumerable<SelectListItem> GetCurrency(bool? Active);
        IEnumerable<SelectListItem> GetTypeinvoiceProvider(bool? Active);
        IEnumerable<SelectListItem> GetTypeinvoiceProviderExpense(bool? Active, bool? NoExpense);
        IEnumerable<SelectListItem> GetTypeinvoiceProviderNC(bool? Active);
        IEnumerable<SelectListItem> GetAdvanceInvoicePP(int CompanyId);
        IEnumerable<SelectListItem> GetPaymentTerm(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetPaymentMethod(bool? Active);
        IEnumerable<SelectListItem> GetPaymentMethodByCode(bool? Active);
        IEnumerable<SelectListItem> GetWayToPay(bool? Active);
        IEnumerable<SelectListItem> GetWayToPayByCode(bool? Active);
        IEnumerable<SelectListItem> GetWayToPayCXC(bool? Active);
        IEnumerable<SelectListItem> GetUsoCFDI(bool? Active);
        IEnumerable<SelectListItem> GetCountry(bool? Active);
        IEnumerable<SelectListItem> GetTypeField(bool? Active);
        IEnumerable<SelectListItem> GetState(int? CountryId, bool? Active);
        IEnumerable<SelectListItem> GetCity(int? StateId, bool? Active);
        IEnumerable<SelectListItem> GetCustomer(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCustomerWithProspects(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCustomer(int? CompanyId, bool? Active, bool HideInPOS);
        IEnumerable<SelectListItem> GetCustomerMay(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetSellerByCustomer(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCustomerFac(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetIncoterm(bool? Active );
        IEnumerable<SelectListItem> GetCustomerShipTo(int CustomerId,bool? Active);
        IEnumerable<SelectListItem> GetArticlesForCompanyWarehouse(bool? Active, int TypeProduct, int WarehouseId);
        IEnumerable<SelectListItem> GetItemsForCompanyWarehouseTypeSale(int? CompanyId,  int WarehouseId, int TypeSaleId);

        IEnumerable<SelectListItem> GetConversionsUnitMeasurement(int? Base_UnitOfMeasureId, bool? Active);
        IEnumerable<SelectListItem> GetConversionsUnitMeasurement(int ItemId, int Base_UnitOfMeasureId, bool? Active);
        IEnumerable<SelectListItem> GetWarehouse(int? CompanyId, bool? Active,bool? ValidDoingInventory=null, int? Plazaid = null, int? Zoneid = null,int? Warehouseid_Unique=null, bool? SalesWithInSoriana = null);
        IEnumerable<SelectListItem> GetWarehouseBytypeBranch(int? CompanyId, bool? Active, bool? ValidDoingInventory, int? Plazaid = null,  string  Branchtypeid = "");
        IEnumerable<SelectListItem> GetWarehouseBytypeBranch(int? CompanyId, bool? Active, bool? ValidDoingInventory, int? Plazaid = null, List<string> BranchtypeCodes=null);

        IEnumerable<SelectListItem> GetWarehouse(int? CompanyId, bool? Active,int? SelectDefault_WarehouseId, bool? ValidDoingInventory = null);
        IEnumerable<SelectListItem> GetWarehouseItem(int WarehouseId, bool? Active, bool WithExistence);

        IEnumerable<SelectListItem> GetWarehousCredencials(int CompanyId);

        IEnumerable<SelectListItem> GetWarehouseByTypeProduct(int? CompanyId, IEnumerable<int> TypeProduct, bool? Active);
        IEnumerable<SelectListItem> GetWarehouseBySocio(int? CompanyId, bool? Active, int? SocioId, bool? ValidDoingInventory = null);
        IEnumerable<SelectListItem> GetProvider(int? CompanyId, bool? Active,bool? IssuesInvoice=null);
        IEnumerable<SelectListItem> GetProviderCarrier(int? CompanyId, bool? Active, bool? IssuesInvoice = null);

        IEnumerable<SelectListItem> GetProviderRet(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetProviderFac(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetProviderServFlet(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArticleForCustomer(int CustomerId,int WHS_WarehouseId);
        IEnumerable<SelectListItem> GetArticleForCustomerMay(int CustomerId, int WHS_WarehouseId);
        IEnumerable<SelectListItem> GetProductSpecification(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCustomAgent(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetTypeTransaction( bool? Active, bool Vale= false);
        IEnumerable<SelectListItem> GetTypeTransaction_Deposit(bool? Active,bool? Deposit);
        IEnumerable<SelectListItem> GetWarehouseByTypeWareHouse(int? CompanyId, int TypeWareHouse, bool? Active, bool ValidDoingInventory = false);
        IEnumerable<SelectListItem> GetBank(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetBank(int? CompanyId, bool? Active, int CurrencyId);
        IEnumerable<SelectListItem> GetPettyCash(int CompanyId, bool? Active, int? PettyCashManagerId);
        IEnumerable<SelectListItem> GetExpenseType(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetProcess(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetMachine(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetMachineByProcess(int ProcessId, bool? Active);
        IEnumerable<SelectListItem> GetStatusPPInvoice();
        IEnumerable<SelectListItem> GetStatusPPInvoiceAdvance();
        IEnumerable<SelectListItem> GetConcept(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCreditNoteConcept(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetReason(int? CompanyId, int Group, bool? Active);
        IEnumerable<SelectListItem> GetAccount(int? CompanyId, bool? Active );
        IEnumerable<SelectListItem> GetAccountCC(int? CompanyId, bool? Active, bool? CC);
        IEnumerable<SelectListItem> GetAccountValueAccount(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetPolicyType(bool? Active);
        IEnumerable<SelectListItem> GetAccountItemType(bool? Active);
        IEnumerable<SelectListItem> GetAccountType(bool? Active);
        IEnumerable<SelectListItem> GetPolicyProcess();
        IEnumerable<SelectListItem> GetAccountingAccounts(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetAccountGroup(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetTypeOperation(bool? Active);
        IEnumerable<SelectListItem> GetPolicyTemplate(int CompanyId, bool VisibleForUser=true);
        IEnumerable<SelectListItem> GetTypeMaintenance(bool? Active);
        IEnumerable<SelectListItem> GetObjectMaintenance(bool? Active);
        IEnumerable<SelectListItem> GetLegendForInvoice(bool? Active);
        IEnumerable<SelectListItem> GetValueTaxes(int ClassId, int TaxId, bool? Active);
        IEnumerable<SelectListItem> GetValueTaxesValue(int ClassId, int TaxId, bool? Active);
        IEnumerable<SelectListItem> GetValueTaxes(eClassTaxes ClassId, eTaxes? TaxId, bool? Active);
        IEnumerable<SelectListItem> GetValueTaxes(eClassTaxes ClassId, eTaxes TaxId, bool? Active, decimal SelectedValueDefault);
        IEnumerable<SelectListItem> GetTaxClass(int ClassId, bool? Active);
        IEnumerable<SelectListItem> GetTax(int TaxId, bool? Active);
        IEnumerable<SelectListItem> GetTypeRequest(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCustomerType(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetBrands(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetBuyers(int CompanyId, bool? Active,bool? Foreign);
        IEnumerable<SelectListItem> GetCargoShip(int CompanyId, bool? Active,bool? Type);
        IEnumerable<SelectListItem> GetTypeFile(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetPOLogistic(int CompanyId, bool in_use);
        IEnumerable<SelectListItem> GetNaviera(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetAutoTransporte(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetIdentificacionVehicular(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetSeguro(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRegion(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetTruck(int CompanyId, bool? Active, int? Region);
        IEnumerable<SelectListItem> GetRemolque(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetTiposFiguraTransporte(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetSellerCenters(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetGifts(int CompanyId, bool? Active); 
        IEnumerable<SelectListItem> GetCostCenter(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetCostCenterUser(int CompanyId, bool? Active); 

        IEnumerable<SelectListItem> GetPricesList(int CompanyId, bool? Active, bool? Mayoreo, bool? IsThisAPriceList);

        IEnumerable<SelectListItem> GetArt_Classification_1(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_2(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_3(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_4(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_5(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_6(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_7(int CompanyId, bool? Active);

        IEnumerable<SelectListItem> GetArt_Classification_8(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_9(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_10(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_11(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_12(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_13(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_14(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_Classification_15(int CompanyId, bool? Active);

        IEnumerable<SelectListItem> GetArt_E_Classification_1(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_2(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_3(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_4(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_5(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_6(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_7(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_8(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_9(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_10(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_11(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetArt_E_Classification_12(int CompanyId, bool? Active);


        IEnumerable<SelectListItem> GetInovicePComment(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetContractStatus();
        IEnumerable<SelectListItem> GetTypeContract(int companyId, bool? Active);
        IEnumerable<SelectListItem> GetTypeCount(bool? Active);
        

        //IEnumerable<SelectListItem> GetTypeCount(bool? Active);
        
        IEnumerable<SelectListItem> GetChannel(int companyId, bool? Active);
        IEnumerable<SelectListItem> GetTypeServices(int companyId, bool? Active);

        IEnumerable<SelectListItem> GetaAssetManagers(int companyId, bool? Active);

        IEnumerable<SelectListItem> GetUserByRole(int CompanyId);
        IEnumerable<SelectListItem> GetUserByRole(int CompanyId, string Name);

        IEnumerable<SelectListItem> GetGroupbyUser(int? CompanyId, bool? Active, int? user);



        IEnumerable<SelectListItem> GetGroupbyUser(int? CompanyId, bool? Active, int? user,int? SelectDefault_Id);
        IEnumerable<SelectListItem> GetLabel_Desing();
        IEnumerable<SelectListItem> GetTypeOfTransport(int? CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetContractExceptionService(int? CompanyId, bool? Active);

        IEnumerable<SelectListItem> GetFileExtensions(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRegionDestination(int CompanyId, bool? Active);

        IEnumerable<SelectListItem> GetPriority(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetBarCodesFromProviders(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetExpenseGroups(int CompanyId, bool? Active);

        #region Retail
        IEnumerable<SelectListItem> GetRetailTypeSale(int CompanyId, bool? Active, bool IsRol_Pos_Retiro, bool IsRol_Pos_Admin_Retiro, bool? SalesWithInSoriana = null, List<int> SpecificTypeSales = null);
        IEnumerable<SelectListItem> GetRetailTypeSale(int CompanyId, bool? Active, string SPecificCodes, bool SelectFirtsItem = true);
        //IEnumerable<SelectListItem> GetRetailTypeSale(int CompanyId, bool? Active, string SPecificCode);
        IEnumerable<SelectListItem> GetRetailTypeSale2(int CompanyId, bool? Active, bool IsRol_Pos_Retiro, bool IsRol_Pos_Admin_Retiro, bool? SalesWithInSoriana = null, List<int> SpecificTypeSales = null);
        IEnumerable<SelectListItem> GetRetailTypeSaleSkipCodes(int CompanyId, bool? Active, List<string> SkipCodes);
        IEnumerable<SelectListItem> GetRetailTypeSaleCodes(int CompanyId, bool? Active, List<string> SkipCodes);
        IEnumerable<SelectListItem> GetRetailPaymentMethod(int CompanyId, bool? Active, bool WithOutCode = true);
        IEnumerable<SelectListItem> GetRetailPaymentMethodBC(int CompanyId, bool? Active, bool WithOutCode = true);
        IEnumerable<SelectListItem> GetRetailTypeFiles(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetTypeDevices(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetFinancial();
        IEnumerable<SelectListItem> Get_GroupSpecialOffer(int CompanyId, bool? IsItAGiftGroup, bool? Active);
        IEnumerable<SelectListItem> GetRetailReasonForCancellation(int CompanyId, TypeOperation_CancelReason typeOP,bool? Active);
        IEnumerable<SelectListItem> GetRetailPayWeekly(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetRetail_DownPaymentRanges(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetFinancialKeys(int CompanyId, FinancialCompanies Financial, bool? Active);
        IEnumerable<SelectListItem> GetRetail_PayjoyModel(int CompanyId, bool? Active);
        #endregion


        #region Branch
        IEnumerable<SelectListItem> GetDivision(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetZone(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetPlaza(int CompanyId, bool? Active, int ZoneId = 0);

        IEnumerable<SelectListItem> GetPlaza(int? CompanyId, bool? Active, int? SelectDefault_WarehouseId, int ZoneId = 0);
        IEnumerable<SelectListItem> GetBranchClassification(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetBranchType(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetTPvsByBranchId(int CompanyId, int BranchId);

        IEnumerable<SelectListItem> GetCreArticle(bool Active);

        IEnumerable<SelectListItem> GetSellersByBranch(int? CompanyId, bool? Active, int? BranchId);
        IEnumerable<SelectListItem> GetFiscalAddress(int CompanyId, bool? Active);

        #endregion

        #region Manifiesto
        IEnumerable<SelectListItem> GetDiscounts(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetPlaceShipto();
        #endregion

        #region Credit
        IEnumerable<SelectListItem> GetInversionistas(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetSocioForInversionista(int CompanyId, bool? Active,int? InversionistaId);
        IEnumerable<SelectListItem> GetConvenios(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetConvenios(int CompanyId, bool? Active, int? selectedValue = null);
        IEnumerable<SelectListItem> GetSocioForConvenio(int CompanyId, bool? Active, int? ConvenioId);

        IEnumerable<SelectListItem> GetWorkFlowType(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetWorkFlowTypeEvent(int CompanyId, bool? Active);

        IEnumerable<SelectListItem> GetRetailTypeSaleForSoriana(int CompanyId, bool? Active, int? CurrentItem = 0);

        IEnumerable<SelectListItem> GetTemplateCredito(int? CompanyId, bool? Active, int? CurrentItem = 0);

        IEnumerable<SelectListItem> GetProductosCredito(int? CompanyId, bool? Active, int? CurrentItem = 0);

        #endregion

        #region Vale 
        IEnumerable<SelectListItem> GetClassificationVale(int CompanyId, bool? Active);
        IEnumerable<SelectListItem> GetGroupVale(int CompanyId, bool? Active);
        #endregion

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
        IEnumerable<SelectListItem> GetTypeLogistic();
        IEnumerable<SelectListItem> GetLogisticStatus();
        IEnumerable<SelectListItem> GetTypeTaxesinArticle();
        IEnumerable<SelectListItem> GetSatTaxRegime(bool? Active);
        IEnumerable<SelectListItem> GetFoliosStatus();
        IEnumerable<SelectListItem> GetAppoimentStatus(int? Id);

        IEnumerable<SelectListItem> GetTransit(bool? Active);
        IEnumerable<SelectListItem> GetTypeMassTransfer(bool? Active);

        IEnumerable<SelectListItem> GetGroupDays();
        IEnumerable<SelectListItem> GetTypeSales(int CompanyId);
        IEnumerable<SelectListItem> GetLanguages();
        IEnumerable<SelectListItem> GetSAT_TypeRelation(bool? Active, List<string> GetOnly);
        #region CartaPorte
        IEnumerable<SelectListItem> GetPermissionType(bool? Active);
        IEnumerable<SelectListItem> GetVehicleConfiguration(bool? Active);
        IEnumerable<SelectListItem> GetTypesFigure(bool? Active);
        IEnumerable<SelectListItem> GetTypeTrailer(bool? Active);
        IEnumerable<SelectListItem> GetCveTransporte(bool? Active);
        IEnumerable<SelectListItem> GetPackagingType(bool? Active);
        IEnumerable<SelectListItem> GetHazardousWaste(bool? Active);

        IEnumerable<SelectListItem> GetCporteRegimenAduanero(bool? Active, bool? Import, bool? Export);
        IEnumerable<SelectListItem> GetCPorte_TipoMateria(bool? Active);
        IEnumerable<SelectListItem> GetCPorteDocAduaneros(bool? Active);

        

        #endregion
        #endregion

        #region PO external
        IEnumerable<SelectListItem> Get_PO_external(int CompanyId, bool? Active, bool? Used, int? months=null);
        IEnumerable<SelectListItem> Get_PO_INC(int CompanyId, bool? Active, bool? Used, int? months = null);
        #endregion

        #region Asset 
        IEnumerable<SelectListItem> GetDeregister();
        IEnumerable<SelectListItem> GetAsset(int CompanyId);
        IEnumerable<SelectListItem> GetTypeDeregister();
        #endregion

        #region Service
        IEnumerable<SelectListItem> GetWarehouseItemForLot(int WarehouseId);
        IEnumerable<SelectListItem> GetTechnicalForOffice(int? OfficeId, int companyId);
        IEnumerable<SelectListItem> GetServicesOffice(int companyId, bool? Active, bool? IsBreathalyser);
        IEnumerable<SelectListItem> GetFolio(int? Id, int? user);
        IEnumerable<SelectListItem> GetAppoimentStatus();
        IEnumerable<SelectListItem> GetTicketByTechnical(int? StateId, int? StatusId, int? UserId);
        IEnumerable<SelectListItem> GetOrderSale(int companyId, int? CustomerId, int? StatusId);

        //IEnumerable<SelectListItem> GetSerial(int? companyId); // validar nueva referenciaienu
        #endregion

        #region ANP

        IEnumerable<SelectListItem> GetSamples();
        IEnumerable<SelectListItem> GetTypeDocumentApproval(int companyId, bool? Active);
        IEnumerable<SelectListItem> GetStatusANP();
        IEnumerable<SelectListItem> GetDepartamentReturnANP(int status);
        #endregion
        #region Vale 
        IEnumerable<SelectListItem> GetValeApplyTo();
        IEnumerable<SelectListItem> GetVales(int CompanyId, StatusVale Status, ValeApplyTo ApplyTo);
        IEnumerable<SelectListItem> GetVales(int CompanyId, StatusVale Status, int? ProviderOrCustomerId, ValeApplyTo ApplyTo);
        #endregion

        #region TravExpense

        IEnumerable<SelectListItem> GetTravCard(int companyId, bool? Active);
        IEnumerable<SelectListItem> GetTravExpenses(int companyId, bool? Active, ITNS.ERP.Model.System.enums.TravelExP.TypeDep Dep);
        #endregion

    }
    #endregion

    #region Services

    public class GetComboBox : IComboBox
    {
        #region Properties
        private readonly IEntityBaseRepository<Trav_TypeExpense> _Trav_TypeExpense;

        private readonly IEntityBaseRepository<Trav_Card> _Trav_Card;
        private readonly IEntityBaseRepository<Vales> _Vales;
        private readonly IEntityBaseRepository<Logistic_Status> _Logistic_Status;
        private readonly IEntityBaseRepository<User> _User;
        private readonly IEntityBaseRepository<Roles> _Roles;
        private readonly IEntityBaseRepository<Company> _Company;
        private readonly IEntityBaseRepository<CompanyStructure> _CompanyStructure;
        private readonly IEntityBaseRepository<UserCompanyStructure> _UserCompanyStructure;
        private readonly IEntityBaseRepository<Location> _Location;
        private readonly IEntityBaseRepository<Department> _Department;
        private readonly IEntityBaseRepository<Group> _Group;
        private readonly IEntityBaseRepository<Pol_Diario> _Diario;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasure;
        private readonly IEntityBaseRepository<Article> _Article;
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository;
        private readonly IEntityBaseRepository<WarehouseFinancial> _WarehouseFinancialRepository;
        private readonly IEntityBaseRepository<UnitOfMeasure> _UnitOfMeasureRepository;
        private readonly IEntityBaseRepository<Model.Type> _TypeRepository;
        private readonly IEntityBaseRepository<Class> _ClassRepository;
        private readonly IEntityBaseRepository<Group> _GroupRepository;
        private readonly IEntityBaseRepository<SubGroup> _SubGroupRepository;
        private readonly IEntityBaseRepository<ThirdGroup> _ThirdGroupRepository;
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
        private readonly IEntityBaseRepository<AccountGroup> _AccountGroupRepository;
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
        private readonly IEntityBaseRepository<TypeLogistic> _TypeLogisticRepository;
        private readonly IEntityBaseRepository<CargoShip> _CargoShipRepository;
        private readonly IEntityBaseRepository<TypeFile> _TypeFileRepository;
        private readonly IEntityBaseRepository<PurchaseOrder> _PurchaseOrderRepository;
        private readonly IEntityBaseRepository<Naviera> _NavieraRepository;
        private readonly IEntityBaseRepository<TypeField> _TypeFieldRepository;
        private readonly IEntityBaseRepository<CompanyDevices> _CompanyDevices;
        private readonly IEntityBaseRepository<ItemTypeTaxes> _ItemTypeTaxesRepository;
        private readonly IEntityBaseRepository<TypeInvoiceProvider> _TypeInvoiceProviderRepository;
        private readonly IEntityBaseRepository<AutoTransporte> _AutoTransporteRepository;
        private readonly IEntityBaseRepository<IdentificacionVehicular> _IdentificacionVehicularRepository;
        private readonly IEntityBaseRepository<Seguros> _SegurosRepository;
        private readonly IEntityBaseRepository<Remolques> _RemolquesRepository;
        private readonly IEntityBaseRepository<TiposFigura> _TiposFiguraRepository;
        private readonly IEntityBaseRepository<PPInvoice> _PPInvoiceRepository;
        private readonly IEntityBaseRepository<Region> _RegionRepository;
        private readonly IEntityBaseRepository<PriceList> _PriceListRepository;
        private readonly IEntityBaseRepository<ExternalConnection> _sellercenterRepository;
        private readonly IEntityBaseRepository<SAT_TaxRegime> _SAT_TaxRegimeRepository;

        private readonly IEntityBaseRepository<SAT_CPorte_TipoPermiso> _SAT_CPorte_TipoPermisoRepository;
        private readonly IEntityBaseRepository<SAT_CPorte_ConfiguracionVehicular> _SAT_CPorte_ConfiguracionVehicularRepository;
        private readonly IEntityBaseRepository<SAT_CPorte_TiposFigura> _SAT_CPorte_TiposFiguraRepository;
        private readonly IEntityBaseRepository<SAT_CPorte_SubTipoRemolque> _SAT_CPorte_SubTipoRemolqueRepository;
        private readonly IEntityBaseRepository<CostCenter> _CostCenterRepository;
        private readonly IEntityBaseRepository<SAT_CPorte_CveTransporte> _SAT_CPorte_CveTransporteRepository;
        private readonly IEntityBaseRepository<SAT_CPorte_TipoEmbalaje> _SAT_CPorte_TipoEmbalajeRepository;
        private readonly IEntityBaseRepository<SAT_CPorte_MaterialPeligroso> _SAT_CPorte_MaterialPeligrosoRepository;

        private readonly IEntityBaseRepository<Classification_1> _Classification_1Repository;
        private readonly IEntityBaseRepository<Classification_2> _Classification_2Repository;
        private readonly IEntityBaseRepository<Classification_3> _Classification_3Repository;
        private readonly IEntityBaseRepository<Classification_4> _Classification_4Repository;
        private readonly IEntityBaseRepository<Classification_5> _Classification_5Repository;

        private readonly IEntityBaseRepository<Classification_6> _Classification_6Repository;
        private readonly IEntityBaseRepository<Classification_7> _Classification_7Repository;
        private readonly IEntityBaseRepository<Classification_8> _Classification_8Repository;
        private readonly IEntityBaseRepository<Classification_9> _Classification_9Repository;
        private readonly IEntityBaseRepository<Classification_10> _Classification_10Repository;
        private readonly IEntityBaseRepository<Classification_11> _Classification_11Repository;
        private readonly IEntityBaseRepository<Classification_12> _Classification_12Repository;
        private readonly IEntityBaseRepository<Classification_13> _Classification_13Repository;
        private readonly IEntityBaseRepository<Classification_14> _Classification_14Repository;
        private readonly IEntityBaseRepository<Classification_15> _Classification_15Repository;

        private readonly IEntityBaseRepository<InvoicePComment> _InvoicePCommentRepository;

        private readonly IEntityBaseRepository<ContractStatus> _ContractStatusRepository;
        private readonly IEntityBaseRepository<TypeContract> _TypeContractRepository;
        private readonly IEntityBaseRepository<TypeCount> _TypeCountRepository;

        private readonly IEntityBaseRepository<Contract> _ContractbySerialRepository;
        private readonly IEntityBaseRepository<WarehouseItem> _WarehouseItemsRepository;

        private readonly IEntityBaseRepository<Warehouse_LotItem> _WarehouseItemsForLotRepository;
        private readonly IEntityBaseRepository<Channel> _GetChannelRepository;
        private readonly IEntityBaseRepository<TypeServices> _TypeServicesRepository;

        private readonly IEntityBaseRepository<FoliosStatus> _FoliosStatusRepository;

        private readonly IEntityBaseRepository<ServiceOffice> _ServiceOfficeRepository;

        private readonly IEntityBaseRepository<Technical> _TechnicalRepository;

        private readonly IEntityBaseRepository<AssetsManagers> _AssetsManagersRepository;

        private readonly IEntityBaseRepository<UserGroup> _UserGroupRepository;

        private readonly IEntityBaseRepository<Folios> _FoliosRepository;
        private readonly IEntityBaseRepository<AssignedTechnicians> _AssignedTechniciansRepository;
        private readonly IEntityBaseRepository<AppoimentStatus> _AppoimentStatusRepository;
        private readonly IEntityBaseRepository<Label_Desing> _Label_DesingRepository;
        private readonly IEntityBaseRepository<Model.ExpenseType> _ExpenseTypeRepository;

        private readonly IEntityBaseRepository<Model.TypeOfTransport> _TypeOfTransportRepository;
        private readonly IEntityBaseRepository<Model.ContractExceptionService> _ContractExceptionServiceRepository;

        private readonly IEntityBaseRepository<Model.Transit> _TransitRepository;

        private readonly IEntityBaseRepository<Model.SampleApplication> _SampleApplicationRepository;
        private readonly IEntityBaseRepository<Model.TypeDocumentApproval> _TypeDocumentApprovalRepository;
        private readonly IEntityBaseRepository<Model.ANPStatus> _ANPStatusRepository;

        private readonly IEntityBaseRepository<Model.Sale> _SaleRepository;
        private readonly IEntityBaseRepository<RetailTypeSale> _RetailTypeSaleRepository;
        private readonly IEntityBaseRepository<RetailPaymentMethod> _RetailPaymentMethodRepository;
        private readonly IEntityBaseRepository<RetailTypeFiles> _RetailTypeFilesRepository;
        private readonly IEntityBaseRepository<Group_SpecialOffer> _Group_SpecialOfferRepository;
        private readonly IEntityBaseRepository<RetailReasonForCancellation> _RetailReasonForCancellationRepository;
        private readonly IEntityBaseRepository<RetailPayWeekly> _RetailPayWeeklyRepository;

        private readonly IEntityBaseRepository<Zone> _ZoneRepository;
        private readonly IEntityBaseRepository<Division> _DivisionRepository;
        private readonly IEntityBaseRepository<Plaza> _PlazaRepository;
        private readonly IEntityBaseRepository<BranchClassification> _BranchClassificationRepository;
        private readonly IEntityBaseRepository<BranchType> _BranchTypeRepository;
        private readonly IEntityBaseRepository<TypeDevices> _TypeDevicesRepository;
        private readonly IEntityBaseRepository<Financial> _FinancialRepository;
        private readonly IEntityBaseRepository<TypeMassTransfer> _TypeMassTransferRepository;
        private readonly IEntityBaseRepository<GroupDays> _GroupDaysRepository;
        private readonly IEntityBaseRepository<SAT_CPorte_regimenAduanero> _SAT_CPorte_regimenAduaneroRepository;
        private readonly IEntityBaseRepository<SAT_CPorte_DocAduaneros> _SAT_CPorte_DocAduanerosRepository;
        private readonly IEntityBaseRepository<SAT_CPorte_TipoMateria> _SAT_CPorte_TipoMateriaRepository;

        private readonly IEntityBaseRepository<FileExtensions> _FileExtensionsRepository;
        private readonly IEntityBaseRepository<Discounts> _DiscountsRepository;
        private readonly IEntityBaseRepository<User> _UserSeller;
        private readonly IEntityBaseRepository<CreArticulo> _CreArticuloRepository;
        private readonly IEntityBaseRepository<Cre_Inversionista> _Cre_InversionistaRepository;
        private readonly IEntityBaseRepository<Cre_Socio> _Cre_SocioRepository;
        private readonly IEntityBaseRepository<Cre_Convenio> _Cre_ConvenioRepository;
        private readonly IEntityBaseRepository<Retail_DownPaymentRanges> _Retail_DownPaymentRangesRepository;
        private readonly IEntityBaseRepository<TypeOfAssetDisposal> _TypeOfAssetDisposalRepository;
        private readonly IEntityBaseRepository<ClassificationVale> _ClassificationValeRepository;
        private readonly IEntityBaseRepository<Cre_WorkFlow_Type> _Cre_WorkFlowTypeRepository;
        private readonly IEntityBaseRepository<Cre_WorkFlow_TypeEvent> _Cre_WorkFlowTypeEventRepository;
        private readonly IEntityBaseRepository<GroupVale> _GroupValeRepository;

        private readonly IEntityBaseRepository<Retail_FinancialKeys> _Retail_FinancialKeysRepository;
        private readonly IEntityBaseRepository<FiscalAddress> _FiscalAddressRepository;
        private readonly IEntityBaseRepository<Retail_PayjoyModel> _Retail_PayjoyModelRepository;

        private readonly IEntityBaseRepository<CreTemplateCredito> _TemplateCreditoRepository;
        private readonly IEntityBaseRepository<RegionDestination> _RegionDestinationRepository;
        private readonly IEntityBaseRepository<SAT_TypeRelation> _SAT_TypeRelationRepository;


        private readonly IEntityBaseRepository<Ecommerce_Cat_Group> _GroupEcommerce;
        private readonly IEntityBaseRepository<Ecommerce_Cat_SubGroup> _Group2Ecommerce;
        private readonly IEntityBaseRepository<Ecommerce_Cat_ThirdGroup> _Group3Ecommerce;

        private readonly IEntityBaseRepository<Ecommerce_Classification_1> _e_Classification_1Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_2> _e_Classification_2Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_3> _e_Classification_3Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_4> _e_Classification_4Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_5> _e_Classification_5Repository;

        private readonly IEntityBaseRepository<Ecommerce_Classification_6> _e_Classification_6Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_7> _e_Classification_7Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_8> _e_Classification_8Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_9> _e_Classification_9Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_10> _e_Classification_10Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_11> _e_Classification_11Repository;
        private readonly IEntityBaseRepository<Ecommerce_Classification_12> _e_Classification_12Repository;
        private readonly IEntityBaseRepository<Priority> _PriorityRepository;
        private readonly IEntityBaseRepository<BarCodesFromProviders> _BarCodesFromProvidersRepository;
        private readonly IEntityBaseRepository<OperatingExpenseGroup>_ExpenseGroupsRepository;

        private readonly IEntityBaseRepository<CreProducto> _CreProductoRepository;

        #endregion

        #region Constructor

        public GetComboBox(
            IEntityBaseRepository<Vales> Vales
            , IEntityBaseRepository<User> User
            , IEntityBaseRepository<Trav_TypeExpense> Trav_TypeExpense
            , IEntityBaseRepository<AccountGroup> AccountGroup
            , IEntityBaseRepository<Trav_Card> Trav_Card
            , IEntityBaseRepository<TypeDevices> TypeDevicesRepository
            , IEntityBaseRepository<Financial> FinancialRepository
            , IEntityBaseRepository<Logistic_Status> Logistic_Status
            , IEntityBaseRepository<PPInvoice> PPInvoice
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
            , IEntityBaseRepository<WarehouseFinancial> WarehouseFinancialRepository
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
            , IEntityBaseRepository<TypeLogistic> TypeLogisticRepository
            , IEntityBaseRepository<CargoShip> CargoShipRepository
            , IEntityBaseRepository<TypeFile> TypeFileRepository
            , IEntityBaseRepository<PurchaseOrder> PurchaseOrderRepository
            , IEntityBaseRepository<Naviera> NavieraRepository
            , IEntityBaseRepository<TypeField> TypeFieldRepository
            , IEntityBaseRepository<CompanyDevices> CompanyDevices
            , IEntityBaseRepository<ItemTypeTaxes> ItemTypeTaxesRepository
            , IEntityBaseRepository<TypeInvoiceProvider> TypeInvoiceProviderRepository
            , IEntityBaseRepository<AutoTransporte> AutoTransporteRepository
            , IEntityBaseRepository<Seguros> SegurosRepository
            , IEntityBaseRepository<Remolques> RemolquesRepository
            , IEntityBaseRepository<TiposFigura> TiposFiguraRepository
            , IEntityBaseRepository<Region> RegionRepository
            , IEntityBaseRepository<ExternalConnection> SellerCenterRepository
            , IEntityBaseRepository<IdentificacionVehicular> IdentificacionVehicularRepository
            , IEntityBaseRepository<SAT_CPorte_TipoPermiso> SAT_CPorte_TipoPermisoRepository
            , IEntityBaseRepository<SAT_CPorte_ConfiguracionVehicular> SAT_CPorte_ConfiguracionVehicularRepository
            , IEntityBaseRepository<SAT_CPorte_TiposFigura> SAT_CPorte_TiposFiguraRepository
            , IEntityBaseRepository<SAT_CPorte_SubTipoRemolque> SAT_CPorte_SubTipoRemolqueRepository
            , IEntityBaseRepository<SAT_CPorte_CveTransporte> SAT_CPorte_CveTransporteRepository
            , IEntityBaseRepository<SAT_TaxRegime> SAT_TaxRegimeRepository
            , IEntityBaseRepository<SAT_CPorte_TipoEmbalaje> SAT_CPorte_TipoEmbalajeRepository
            , IEntityBaseRepository<SAT_CPorte_MaterialPeligroso> SAT_CPorte_MaterialPeligrosoRepository
            , IEntityBaseRepository<CostCenter> CostCenterRepository
            , IEntityBaseRepository<Classification_1> Classification_1Repository
            , IEntityBaseRepository<Classification_2> Classification_2Repository
            , IEntityBaseRepository<Classification_3> Classification_3Repository
            , IEntityBaseRepository<Classification_4> Classification_4Repository
            , IEntityBaseRepository<Classification_5> Classification_5Repository
            , IEntityBaseRepository<Classification_6> Classification_6Repository
            , IEntityBaseRepository<Classification_7> Classification_7Repository
            , IEntityBaseRepository<Classification_8> Classification_8Repository
            , IEntityBaseRepository<Classification_9> Classification_9Repository
            , IEntityBaseRepository<Classification_10> Classification_10Repository
            , IEntityBaseRepository<Classification_11> Classification_11Repository
            , IEntityBaseRepository<Classification_12> Classification_12Repository
            , IEntityBaseRepository<Classification_13> Classification_13Repository
            , IEntityBaseRepository<Classification_14> Classification_14Repository
            , IEntityBaseRepository<Classification_15> Classification_15Repository
            , IEntityBaseRepository<InvoicePComment> InvoicePCommentRepository
            , IEntityBaseRepository<ContractStatus> ContractStatus_Repository
            , IEntityBaseRepository<TypeContract> TypeContractRepository
            , IEntityBaseRepository<TypeCount> TypeCountRepository
            , IEntityBaseRepository<Contract> ContractbySerialRepository
            , IEntityBaseRepository<WarehouseItem> WarehouseItemsRepository
            , IEntityBaseRepository<Warehouse_LotItem> WarehouseItemsForLotRepository
            , IEntityBaseRepository<Channel> GetChannelRepository
            , IEntityBaseRepository<TypeServices> TypeServicesRepository
            , IEntityBaseRepository<FoliosStatus> FoliosStatusRepository
            , IEntityBaseRepository<ServiceOffice> ServiceOfficeRepository
            , IEntityBaseRepository<Technical> TechnicalRepository
            , IEntityBaseRepository<AssetsManagers> AssetsManagersRepository
            , IEntityBaseRepository<UserGroup> UserGroupRepository
            , IEntityBaseRepository<Folios> FoliosRepository
            , IEntityBaseRepository<AssignedTechnicians> AssignedTechniciansRepository
            , IEntityBaseRepository<AppoimentStatus> AppoimentStatusRepository
            , IEntityBaseRepository<Label_Desing> Label_DesingRepository
            , IEntityBaseRepository<Model.ExpenseType> ExpenseTypeRepository
            , IEntityBaseRepository<Model.TypeOfTransport> TypeOfTransportRepository
            , IEntityBaseRepository<Model.ContractExceptionService> ContractExceptionServiceRepository
            , IEntityBaseRepository<Model.Transit> TransitRepository
            , IEntityBaseRepository<Model.SampleApplication> SampleApplicationRepository
            , IEntityBaseRepository<Model.TypeDocumentApproval> TypeDocumentApprovalRepository
            , IEntityBaseRepository<Model.ANPStatus> ANPStatusRepository
            , IEntityBaseRepository<Model.Sale> SaleRepository
            , IEntityBaseRepository<RetailTypeSale> RetailTypeSaleRepository
            , IEntityBaseRepository<RetailPaymentMethod> RetailPaymentMethodRepository
            , IEntityBaseRepository<RetailTypeFiles> RetailTypeFilesRepository
            , IEntityBaseRepository<RetailPayWeekly> RetailPayWeeklyRepository
            , IEntityBaseRepository<Zone> ZoneRepository
            , IEntityBaseRepository<Plaza> PlazaRepository
            , IEntityBaseRepository<Division> DivisionRepository
            , IEntityBaseRepository<BranchClassification> BranchClassificationRepository
            , IEntityBaseRepository<BranchType> BranchTypeRepository
            , IEntityBaseRepository<ThirdGroup> ThirdGroupRepository
            , IEntityBaseRepository<TypeMassTransfer> TypeMassTransferRepository
             , IEntityBaseRepository<GroupDays> GroupDaysRepository
            , IEntityBaseRepository<Group_SpecialOffer> Group_SpecialOfferRepository
            , IEntityBaseRepository<SAT_CPorte_regimenAduanero> SAT_CPorte_regimenAduaneroRepository
            , IEntityBaseRepository<SAT_CPorte_DocAduaneros> SAT_CPorte_DocAduanerosRepository
            , IEntityBaseRepository<SAT_CPorte_TipoMateria> SAT_CPorte_TipoMateriaRepository
            , IEntityBaseRepository<RetailReasonForCancellation> RetailReasonForCancellationRepository
            , IEntityBaseRepository<PriceList> PriceListRepository
            , IEntityBaseRepository<FileExtensions> FileExtensionsRepository
            , IEntityBaseRepository<User> UserSeller
            , IEntityBaseRepository<Discounts> DiscountsRepository
            , IEntityBaseRepository<CreArticulo> CreArticuloRepository
            , IEntityBaseRepository<Cre_Inversionista> Cre_InversionistaRepository
            , IEntityBaseRepository<Cre_Socio> Cre_SocioRepository
            , IEntityBaseRepository<Cre_Convenio> Cre_ConvenioRepository
            , IEntityBaseRepository<TypeOfAssetDisposal> TypeOfAssetDisposalRepository
            , IEntityBaseRepository<Retail_DownPaymentRanges> Retail_DownPaymentRangesRepository
            , IEntityBaseRepository<ClassificationVale> ClassificationValeRepository
            , IEntityBaseRepository<Cre_WorkFlow_Type> CreWorkFlowTypeRepository
            , IEntityBaseRepository<Cre_WorkFlow_TypeEvent> CreWorkFlowTypeEventRepository
            , IEntityBaseRepository<GroupVale> GroupValeRepository
            , IEntityBaseRepository<Retail_FinancialKeys> Retail_FinancialKeysRepository
            , IEntityBaseRepository<FiscalAddress> FiscalAddressRepository
            , IEntityBaseRepository<Retail_PayjoyModel> Retail_PayjoyModelRepository
            , IEntityBaseRepository<CreTemplateCredito> TemplateCreditoRepository
            , IEntityBaseRepository<RegionDestination> RegionDestinationRepository
            , IEntityBaseRepository<SAT_TypeRelation> SAT_TypeRelationRepository
            , IEntityBaseRepository<Pol_Diario> Diario

            , IEntityBaseRepository<Ecommerce_Cat_Group> GroupEcommerce
            , IEntityBaseRepository<Ecommerce_Cat_SubGroup> Group2Ecommerce
            , IEntityBaseRepository<Ecommerce_Cat_ThirdGroup> Group3Ecommerce

            , IEntityBaseRepository<Ecommerce_Classification_1> e_Classification_1Repository
            , IEntityBaseRepository<Ecommerce_Classification_2> e_Classification_2Repository
            , IEntityBaseRepository<Ecommerce_Classification_3> e_Classification_3Repository
            , IEntityBaseRepository<Ecommerce_Classification_4> e_Classification_4Repository
            , IEntityBaseRepository<Ecommerce_Classification_5> e_Classification_5Repository
            , IEntityBaseRepository<Ecommerce_Classification_6> e_Classification_6Repository
            , IEntityBaseRepository<Ecommerce_Classification_7> e_Classification_7Repository
            , IEntityBaseRepository<Ecommerce_Classification_8> e_Classification_8Repository
            , IEntityBaseRepository<Ecommerce_Classification_9> e_Classification_9Repository
            , IEntityBaseRepository<Ecommerce_Classification_10> e_Classification_10Repository
            , IEntityBaseRepository<Ecommerce_Classification_11> e_Classification_11Repository
            , IEntityBaseRepository<Ecommerce_Classification_12> e_Classification_12Repository
            , IEntityBaseRepository<Priority> PriorityRepository
            , IEntityBaseRepository<BarCodesFromProviders> BarCodesFromProvidersRepository

            , IEntityBaseRepository<OperatingExpenseGroup> ExpenseGroupsRepository

            , IEntityBaseRepository<CreProducto> CreProductoRepository
            )
        {
            _AccountGroupRepository = AccountGroup;
            _Trav_TypeExpense = Trav_TypeExpense;
            _Trav_Card = Trav_Card;
            _Vales = Vales;
            _PriceListRepository = PriceListRepository;
            _TypeMassTransferRepository = TypeMassTransferRepository;
            _TypeDevicesRepository = TypeDevicesRepository;
            _FinancialRepository = FinancialRepository;
            _Label_DesingRepository = Label_DesingRepository;
            _TypeCountRepository = TypeCountRepository;
            _PPInvoiceRepository = PPInvoice;
            _TypeInvoiceProviderRepository = TypeInvoiceProviderRepository;
            _TypeFieldRepository = TypeFieldRepository;
            _Logistic_Status = Logistic_Status;
            _NavieraRepository = NavieraRepository;
            _PurchaseOrderRepository = PurchaseOrderRepository;
            _TypeFileRepository = TypeFileRepository;
            _CargoShipRepository = CargoShipRepository;
            _TypeLogisticRepository = TypeLogisticRepository;
            _User = User;
            _Roles = Roles;
            _Company = Company;
            _CompanyStructure = CompanyStructure;
            _UserCompanyStructure = UserCompanyStructure;
            _Location = Location;
            _Department = Department;
            _Group = Group;
            _Diario = Diario;
            _UnitOfMeasure = UnitOfMeasure;
            _Article = Article;
            _WarehouseRepository = WarehouseRepository;
            _WarehouseItemRepository = WarehouseItemRepository;
            _WarehouseFinancialRepository = WarehouseFinancialRepository;
            _UnitOfMeasureRepository = UnitOfMeasureRepository;
            _TypeRepository = TypeRepository;
            _ClassRepository = ClassRepository;
            _GroupRepository = GroupRepository;
            _SubGroupRepository = SubGroupRepository;
            _ThirdGroupRepository = ThirdGroupRepository;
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
            _CompanyDevices = CompanyDevices;
            _ItemTypeTaxesRepository = ItemTypeTaxesRepository;
            _AutoTransporteRepository = AutoTransporteRepository;
            _IdentificacionVehicularRepository = IdentificacionVehicularRepository;
            _SegurosRepository = SegurosRepository;
            _RemolquesRepository = RemolquesRepository;
            _TiposFiguraRepository = TiposFiguraRepository;
            _SAT_CPorte_TipoPermisoRepository = SAT_CPorte_TipoPermisoRepository;
            _SAT_CPorte_ConfiguracionVehicularRepository = SAT_CPorte_ConfiguracionVehicularRepository;
            _SAT_CPorte_TiposFiguraRepository = SAT_CPorte_TiposFiguraRepository;
            _SAT_CPorte_SubTipoRemolqueRepository = SAT_CPorte_SubTipoRemolqueRepository;
            _SAT_CPorte_CveTransporteRepository = SAT_CPorte_CveTransporteRepository;
            _SAT_CPorte_TipoEmbalajeRepository = SAT_CPorte_TipoEmbalajeRepository;
            _RegionRepository = RegionRepository;
            _sellercenterRepository = SellerCenterRepository;
            _SAT_TaxRegimeRepository = SAT_TaxRegimeRepository;
            _CostCenterRepository = CostCenterRepository;
            _Classification_1Repository = Classification_1Repository;
            _Classification_2Repository = Classification_2Repository;
            _Classification_3Repository = Classification_3Repository;
            _Classification_4Repository = Classification_4Repository;
            _Classification_5Repository = Classification_5Repository;
            _Classification_6Repository = Classification_6Repository;
            _Classification_7Repository = Classification_7Repository;
            _Classification_8Repository = Classification_8Repository;
            _Classification_9Repository = Classification_9Repository;
            _Classification_10Repository = Classification_10Repository;
            _Classification_11Repository = Classification_11Repository;
            _Classification_12Repository = Classification_12Repository;
            _Classification_13Repository = Classification_13Repository;
            _Classification_14Repository = Classification_14Repository;
            _Classification_15Repository = Classification_15Repository;
            _InvoicePCommentRepository = InvoicePCommentRepository;
            _ContractStatusRepository = ContractStatus_Repository;
            _TypeContractRepository = TypeContractRepository;
            _ContractbySerialRepository = ContractbySerialRepository;
            _WarehouseItemsRepository = WarehouseItemsRepository;
            _WarehouseItemsForLotRepository = WarehouseItemsForLotRepository;
            _GetChannelRepository = GetChannelRepository;
            _TypeServicesRepository = TypeServicesRepository;
            _FoliosStatusRepository = FoliosStatusRepository;
            _ServiceOfficeRepository = ServiceOfficeRepository;
            _TechnicalRepository = TechnicalRepository;
            _AssetsManagersRepository = AssetsManagersRepository;
            _UserGroupRepository = UserGroupRepository;
            _FoliosRepository = FoliosRepository;
            _AssignedTechniciansRepository = AssignedTechniciansRepository;
            _SAT_CPorte_MaterialPeligrosoRepository = SAT_CPorte_MaterialPeligrosoRepository;
            _AppoimentStatusRepository = AppoimentStatusRepository;
            _ExpenseTypeRepository = ExpenseTypeRepository;
            _TypeOfTransportRepository = TypeOfTransportRepository;
            _ContractExceptionServiceRepository = ContractExceptionServiceRepository;
            _TransitRepository = TransitRepository;
            _SampleApplicationRepository = SampleApplicationRepository;


            _TypeDocumentApprovalRepository = TypeDocumentApprovalRepository;
            _ANPStatusRepository = ANPStatusRepository;
            _SaleRepository = SaleRepository;
            _RetailTypeSaleRepository = RetailTypeSaleRepository;
            _RetailPaymentMethodRepository = RetailPaymentMethodRepository;
            _RetailTypeFilesRepository = RetailTypeFilesRepository;
            _RetailReasonForCancellationRepository = RetailReasonForCancellationRepository;
            _RetailPayWeeklyRepository = RetailPayWeeklyRepository;

            _ZoneRepository = ZoneRepository;
            _DivisionRepository = DivisionRepository;
            _PlazaRepository = PlazaRepository;
            _BranchClassificationRepository = BranchClassificationRepository;
            _BranchTypeRepository = BranchTypeRepository;
            _GroupDaysRepository = GroupDaysRepository;
            _Group_SpecialOfferRepository = Group_SpecialOfferRepository;
            _SAT_CPorte_regimenAduaneroRepository = SAT_CPorte_regimenAduaneroRepository;
            _SAT_CPorte_DocAduanerosRepository = SAT_CPorte_DocAduanerosRepository;
            _SAT_CPorte_TipoMateriaRepository = SAT_CPorte_TipoMateriaRepository;
            _FileExtensionsRepository = FileExtensionsRepository;
            _UserSeller = UserSeller;
            _DiscountsRepository = DiscountsRepository;
            _CreArticuloRepository = CreArticuloRepository;
            _Cre_InversionistaRepository = Cre_InversionistaRepository;
            _Cre_SocioRepository = Cre_SocioRepository;
            _Cre_ConvenioRepository = Cre_ConvenioRepository;
            _TypeOfAssetDisposalRepository = TypeOfAssetDisposalRepository;
            _Retail_DownPaymentRangesRepository = Retail_DownPaymentRangesRepository;
            _ClassificationValeRepository = ClassificationValeRepository;
            _Cre_WorkFlowTypeRepository = CreWorkFlowTypeRepository;
            _Cre_WorkFlowTypeEventRepository = CreWorkFlowTypeEventRepository;
            _GroupValeRepository = GroupValeRepository;

            _Retail_FinancialKeysRepository = Retail_FinancialKeysRepository;
            _FiscalAddressRepository = FiscalAddressRepository;

            _Retail_PayjoyModelRepository = Retail_PayjoyModelRepository;

            _TemplateCreditoRepository = TemplateCreditoRepository;
            _RegionDestinationRepository = RegionDestinationRepository;
            _SAT_TypeRelationRepository = SAT_TypeRelationRepository;

            _GroupEcommerce = GroupEcommerce;
            _Group2Ecommerce = Group2Ecommerce;
            _Group3Ecommerce = Group3Ecommerce;

            _e_Classification_1Repository = e_Classification_1Repository;
            _e_Classification_2Repository = e_Classification_2Repository;
            _e_Classification_3Repository = e_Classification_3Repository;
            _e_Classification_4Repository = e_Classification_4Repository;
            _e_Classification_5Repository = e_Classification_5Repository;
            _e_Classification_6Repository = e_Classification_6Repository;
            _e_Classification_7Repository = e_Classification_7Repository;
            _e_Classification_8Repository = e_Classification_8Repository;
            _e_Classification_9Repository = e_Classification_9Repository;
            _e_Classification_10Repository = e_Classification_10Repository;
            _e_Classification_11Repository = e_Classification_11Repository;
            _e_Classification_12Repository = e_Classification_12Repository;
            _PriorityRepository = PriorityRepository;
            _BarCodesFromProvidersRepository = BarCodesFromProvidersRepository;

            _ExpenseGroupsRepository = ExpenseGroupsRepository;

            _CreProductoRepository = CreProductoRepository;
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
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCompanyStructure(int? CompanyId)
        {
            var CompanyStructure = _CompanyStructure
                .FindBy(
                a => (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && a.Company.Active)

                .OrderBy(a => a.Cat_CompanyId_FK)
                .ThenBy(a => a.Location.Name)
                .ThenBy(a => a.Department.Name);


            foreach (var item in CompanyStructure)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.Company.Name, item.Location.Name, item.Department.Name)
                    , Value = item.Id.ToString()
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
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetResponsibleUserId(int? CompanyId, bool? Active)
        {
            var usersData = _User.FindBy(w => w.UserCompanyStructure.Any(a => a.CompanyStructure.Cat_CompanyId_FK == CompanyId))
                            .AsNoTracking()
                            .ToList();

            foreach (var item in usersData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} {1}", item.Name, item.LastName)

                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetUserByCompany(int companyId)
        {
            var UserIds = _UserCompanyStructure.FindBy(a => a.CompanyStructure.Cat_CompanyId_FK == companyId)
                                                .GroupBy(a => a.Admin_UserId_FK)
                                                .Select(a => a.Key)
                                                .ToList();
            var UsersData = _User.FindBy(a => UserIds.Contains(a.Id))
                                .AsNoTracking()
                                .ToList();

            foreach (var item in UsersData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.FullName)
                    , Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetUserByCompanyAndRol(int companyId, int roleId)
        {
            var UserIds = _UserCompanyStructure.FindBy(a => a.CompanyStructure.Cat_CompanyId_FK == companyId)
                                                .GroupBy(a => a.Admin_UserId_FK)
                                                .Select(a => a.Key)
                                                .ToList();
            var usersData = _User.FindBy(a => UserIds.Contains(a.Id) && a.UserRole.Any(s => s.Admin_RoleId_FK == roleId))
                                 .AsNoTracking()
                                 .ToList();

            foreach (var item in usersData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.FullName)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetUserByCompanyAndRol(int CompanyId, string Role, bool? SystemRole)
        {


            int? RolId = _Roles.GetSingle(a => a.Name == Role && (SystemRole == null || a.System == true))?.Id;


            if (RolId == null)
                yield return new SelectListItem
                {
                    Text = string.Format("{0}:{1}, {2}, contactate al admin", Resource.Role, Role, Resource.NoDataFound)
                   ,
                    Value = "-1"
                };

            var UserIds = _UserCompanyStructure.FindBy(a => a.CompanyStructure.Cat_CompanyId_FK == CompanyId)
                                        .GroupBy(a => a.Admin_UserId_FK)
                                        .Select(a => a.Key)
                                        .ToList();

            var UsersData = _User.FindBy(a => UserIds.Contains(a.Id) && a.UserRole.Any(s => s.Admin_RoleId_FK == RolId))
                                .AsNoTracking()
                                .ToList();


            foreach (var item in UsersData)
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
            var RolesData = _Roles.GetAll()
                                  .OrderBy(a => a.Name)
                                  .AsNoTracking()
                                  .ToList();
            foreach (var item in RolesData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetRoles(bool? System, int? CompanyId)
        {
            var RolesData = _Roles.FindBy(a => (System == null || a.System == System) &&
                                               (CompanyId == null || a.CompanyId_FK == CompanyId))
                                  .OrderBy(a => a.Name)
                                  .AsNoTracking()
                                  .ToList();

            foreach (var item in RolesData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetUser(int? CompanyId)
        {
            var users = _User.GetAll()
                .Where(a => (CompanyId == null || a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CompanyId)))
                .AsNoTracking()
                .ToList(); // Se realiza la carga de los usuarios en memoria

            var userIdsInTechnical = _TechnicalRepository.GetAll()
                .Select(t => t.UserId_Fk)
                .ToList(); // Se obtienen los Id de usuario en la tabla Tb_Sv_Technical

            var filteredUsers = users.Where(a => !userIdsInTechnical.Contains(a.Id))
                                    .OrderBy(a => a.Name);//here

            foreach (var item in users)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} {1}", item.Name, item.LastName),
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetCompanyDevices(int Company, bool Active, bool? InputOrOutPut)
        {
            var Devices = _CompanyDevices.FindBy(a => a.CompanyId_FK == Company &&
                                                      a.Active == Active &&
                                                      (InputOrOutPut == null || a.IsItInputOrOutput == InputOrOutPut))
                                        .AsNoTracking()
                                        .ToList();

            bool Firts = true;
            foreach (var item in Devices)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                    , Selected = Firts,
                };
                Firts = false;
            }
        }

        public IEnumerable<SelectListItem> GetUserSellers(int CompanyId)
        {


            var data = _User.FindBy(a =>
                                        a.UserRole.Any(b => b.Role.Name == "Ventas" || b.Role.Name == "POS_Vendedor" || b.Role.Name == "Ventas_Autorizacion") &&
                                        a.Locked != true &&
                                        a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CompanyId)
                                    )
                            .AsNoTracking()
                            .ToList();

            foreach (var item in data)
                yield return new SelectListItem { Text = item.FullName, Value = item.Id.ToString() };


        }


        public IEnumerable<SelectListItem> GetUserSellersAndSupervisor(int? CompanyId, int BranchId)
        {

            var PlazaId = _WarehouseRepository.GetSingle(x => x.Id == BranchId).Cat_PlazaId_FK;

            DateTime DateSelect = DateTime.Now;


            var data = _User.FindBy(a =>
                (a.UserRole.Any(b => b.Role.Name == "POS_Vendedor") &&
                 a.WHS_WarehouseId_FK == BranchId &&
                 a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CompanyId)) ||
                (a.UserRole.Any(b => b.Role.Name == "POS_Supervisor") &&
                 a.Warehouse.Cat_PlazaId_FK == PlazaId) &&
                 a.Locked != true
                 ).AsNoTracking().ToList();


            var _data = _User.FindBy(a =>
                    a.Locked == true &&
                    a.Modified_Date >= DbFunctions.AddMonths(DateSelect, -1) &&
                    a.UserRole.Any(b => b.Role.Name == "POS_Vendedor" || b.Role.Name == "POS_Supervisor") &&
                    a.WHS_WarehouseId_FK == BranchId &&
                    a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CompanyId)
                    ).AsNoTracking().ToList();


            var unionData = data.Union(_data).ToList();


            foreach (var item in unionData)
                yield return new SelectListItem { Text = item.FullName, Value = item.Id.ToString() };


        }




        #endregion

        #region Catalog

        public IEnumerable<SelectListItem> GetLabel_Desing()
        {
            foreach (var item in _Label_DesingRepository.GetAll())
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.TemplateName)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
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

        public IEnumerable<SelectListItem> GetTypeField(bool? Active)
        {
            var Items = _TypeFieldRepository.FindBy(a =>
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
                    , Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetNaviera(int CompanyId, bool? Active)
        {
            var Locations = _NavieraRepository.FindBy(a =>
                (a.Cat_CompanyId_FK == CompanyId)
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
        public IEnumerable<SelectListItem> GetTypeDevices(int CompanyId, bool? Active)
        {
            var Locations = _TypeDevicesRepository.FindBy(a =>
                (a.Cat_CompanyId_FK == CompanyId)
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
        public IEnumerable<SelectListItem> GetFinancial()
        {

          
                yield return new SelectListItem { Text = FinancialCompanies.PayJoy.GetDisplayName(), Value = ((int)FinancialCompanies.PayJoy).ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.CreditoTotal.GetDisplayName(), Value = ((int)FinancialCompanies.CreditoTotal).ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.AmigoPaguito.GetDisplayName(), Value = ((int)FinancialCompanies.AmigoPaguito).ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.LessPago.GetDisplayName(), Value = ((int)FinancialCompanies.LessPago).ToString() };
                yield return new SelectListItem { Text = FinancialCompanies.Otros.GetDisplayName(), Value = ((int)FinancialCompanies.Otros).ToString() };
            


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
                    , Value = item.Id.ToString()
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
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetDepartmentCostCenter(int? CompanyId, bool? Active)
        {
            var Department = _Department.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            ).OrderBy(o => o.Code);

            int Code = 0;
            foreach (var item in Department)
            {
                if (int.TryParse(item.Code, out Code))
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.Name),
                        Value = item.Id.ToString()
                    };
                }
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
                    , Value = item.Cat_DepartmentId_FK.ToString()
                    , Selected = select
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
                if (firtsSelect) {
                    select = item.Cat_DepartmentId_FK == DepartmentIds.First() ? true : false;
                    if (select)
                        firtsSelect = false;
                }

                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Department.Code, item.Department.Name)
                    , Value = item.Cat_DepartmentId_FK.ToString()
                    , Selected = select
                };
                select = false;
            }
        }

        public IEnumerable<SelectListItem> GetGroup(int? CompanyId, bool? Active, bool? Audit = null)
        {
            var Group = _Group.FindBy(a =>
                                        (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                                        (Active == null || a.Active == Active) &&
                                        (Audit == null || a.Auditoria == Audit)
                                    )
                                .AsNoTracking()
                                .ToList();

            foreach (var item in Group)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetGroupEcommerce(int? CompanyId, bool? Active)
        {
            var Group = _GroupEcommerce.FindBy(a =>
                                        (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                                        (Active == null || a.Active == Active) 
                                    )
                                .AsNoTracking()
                                .ToList();

            foreach (var item in Group)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

      
        public IEnumerable<SelectListItem> GetPolDiario(int? CompanyId, bool? Active )
        {
            var Diario = _Diario.FindBy(a =>
                                        (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                                        (Active == null || a.Active == Active)
                                    )
                                .AsNoTracking()
                                .ToList();

            foreach (var item in Diario)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }


        public IEnumerable<SelectListItem> GetGroup(List<int> CompanyId, bool? Active)
        {
            var Group = _Group.FindBy(a =>
                 CompanyId.Contains(a.Cat_CompanyId_FK)
                && (Active == null || a.Active == Active)
            ).ToList();

            foreach (var item in Group)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} - {1} | {2}", item.Company.Code, item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetSubGroupL(int? CompanyId, bool? Active)
        {
            var Group = _Group.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Group)
            {
                foreach (var sitem in item.SubGroup.Where(w => Active == null || w.Active == Active))
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1} - {2}", item.Name, sitem.Code, sitem.Name)
                    ,
                        Value = sitem.Id.ToString()
                    };
                }
            }
        }
        public IEnumerable<SelectListItem> GetSubGroupPP(int? CompanyId, bool? Active)
        {
            var Group = _Group.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
            );

            foreach (var item in Group)
            {
                foreach (var sitem in item.SubGroup.Where(w => Active == null || w.Active == Active && w.Cat_AccountId_FK != null))
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} - {1} | {2}", sitem.Code, sitem.Name, sitem.Account.Position1 + "-" + sitem.Account.Position2 + "-" + sitem.Account.Position3)
                    ,
                        Value = sitem.Id.ToString()
                    };
                }
            }
        }

        public IEnumerable<SelectListItem> GetUnitOfMeasure(bool? Active)
        {
            var UnitOfMeasure = _UnitOfMeasure.FindBy(a => (Active == null || a.Active == Active))
                                              .AsNoTracking()
                                              .ToList();

            foreach (var item in UnitOfMeasure)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetUnitOfMeasureOnlyCode(bool? Active)
        {
            var UnitOfMeasure = _UnitOfMeasure.FindBy(a => (Active == null || a.Active == Active))
                                              .AsNoTracking()
                                              .ToList();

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
            var Article = _Article.FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                )
                .Include(a => a.UnitOfMeasure)
                .AsNoTracking()
                .ToList();




            if (_Company.GetSingle(s => s.Id == CompanyId).CompanySystemAlteration.Branch)
            {
                foreach (var item in Article)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Code, item.GetFullName_POS)
                        ,
                        Value = item.Id.ToString()
                    };
                }
            }
            else
            {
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



        }

        public IEnumerable<SelectListItem> GetArticle(int? CompanyId, bool? Active, bool? FixedAssetOnly)
        {
            var Article = _Article
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && (FixedAssetOnly == null || a.IsAsset == FixedAssetOnly)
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

        public IEnumerable<SelectListItem> GetArticleIsSerailized(int? CompanyId, bool? Active, bool IsSerialized)
        {
            var Article = _Article
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && a.Serialized == IsSerialized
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
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArticleByTypeProduct(int? CompanyId, IEnumerable<int> TypeProductIds, bool? Active)
        {
            var Article = _Article.FindBy(a =>
                                        (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                                        (Active == null || a.Active == Active) &&
                                        a.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)))
                                 .AsNoTracking()
                                 .ToList();

            foreach (var item in Article)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.Code, item.Name, item.UnitOfMeasure.Code)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArticleByTypeProduct(int? CompanyId, IEnumerable<int> TypeProductIds, bool? Active, bool? Serie)
        {
            var Article = _Article.FindBy(a =>
                                                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                                                (Serie == null || a.Serialized == Serie) &&
                                                (Active == null || a.Active == Active) &&
                                                a.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK))
                                                )
                                    .AsNoTracking()
                                    .ToList();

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
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArticleByGroup(List<int> GroupIds, bool? Active)
        {
            var Article = _Article
                .FindBy(a => GroupIds.Contains(a.SubGroup.Cat_GroupId_FK)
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



        public IEnumerable<SelectListItem> GetArticleBySubGroup(int SubGroupId, bool? Active, bool RequireThirGroup)
        {
            var Article = _Article.FindBy(a => a.Cat_SubgroupId_FK == SubGroupId &&
                                               (Active == null || a.Active == Active) &&
                                               (RequireThirGroup == false || a.Cat_ThirdGroupId_FK != null))
                                  .AsNoTracking()
                                  .ToList();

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

            foreach (var item in data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Article.Code, item.Article.Name)
                    , Value = item.Cat_ArticleId_FK.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetItemsForCompanyWarehouseTypeSale(int? CompanyId, int WarehouseId, int TypeSaleId)///POS
        {
            //(int? CompanyId, IEnumerable<int> TypeProduct, int WarehouseId, int TypeSaleId);
            var GetTypeSale = _RetailTypeSaleRepository.GetSingle(a => a.Id == TypeSaleId && a.Cat_CompanyId_FK == CompanyId && a.Active);

            if (GetTypeSale == null)
                yield return new SelectListItem();


            List<int> TypeProductIds = new List<int>();
            bool? Serial = null, SpecificItems = null;

            if (GetTypeSale.RetailTypeSaleTypeItems != null)
            {
                foreach (var TypeItem in GetTypeSale.RetailTypeSaleTypeItems.Select(a => a.RetailTypeItems).ToList())
                {
                    switch (TypeItem)
                    {
                        case TypeItems.AllProducts:
                            TypeProductIds.Add(2);
                            TypeProductIds.Add(4);
                            break;
                        case TypeItems.ProductLot:
                            TypeProductIds.Add(2);
                            Serial = false;
                            break;
                        case TypeItems.ProductSerial:
                            TypeProductIds.Add(2);
                            Serial = true;
                            break;
                        case TypeItems.Services:
                            TypeProductIds.Add(4);
                            Serial = false;
                            break;
                    }
                }
                TypeProductIds = TypeProductIds.Distinct().ToList();
            }




            IEnumerable<int> SpecificItemsId = new List<int>();

            SpecificItems = GetTypeSale.RetailTypeSaleSpecificItems.Any();
            if (SpecificItems == true)
                SpecificItemsId = GetTypeSale.RetailTypeSaleSpecificItems.Select(a => a.Cat_ItemId_FK).ToList();

            var WarehouseItems = _WarehouseItemsRepository.FindBy(a => a.Warehouse.Cat_CompanyId_FK == CompanyId &&
                                                                     a.Active &&
                                                                     a.WHS_WarehouseId_FK == WarehouseId &&
                                                                     a.Article.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK)) &&
                                                                     (Serial == null || a.Article.Serialized == Serial) &&
                                                                     (SpecificItemsId.Count() == 0 || SpecificItemsId.Contains(a.Cat_ArticleId_FK))
                                                                     );


            var GroupSeries = new SelectListGroup() { Name = "Series" };
            var GroupItems = new SelectListGroup() { Name = "Productos" };
            var GroupServices = new SelectListGroup() { Name = "Servicios" };

            //servicio

            foreach (var item in WarehouseItems.Where(a => !a.Article.Serialized && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == 4)).ToList())
            {

                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}-{2}-{3}-{4}-{5}-{6}-{7}-{8}",
                                        item.Article.Code,
                                        item.Article.Name,
                                        item.Article.Description,
                                        "Atibuto1",
                                        "C1",
                                        item.Article.Cat_Brand?.Name,
                                        "Modelo",
                                        item.Article.UPC,
                                        string.Format("Disp-{0}", Resource.Yes)
                                        ),
                    Value = item.Id.ToString(),
                    Group = GroupServices
                };
                continue;

            }

            //seriales 

            foreach (var item in WarehouseItems.Where(a => a.Article.Serialized))
            {
                if (item.Quantity <= 0)
                {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0}-{1}-{2}-{3}-{4}-{5}-{6}-{7}-{8}",
                                                                item.Article.Code,
                                                                item.Article.Name,
                                                                item.Article.Description,
                                                                "Atibuto1",
                                                                "C1",
                                                                item.Article.Cat_Brand?.Name,
                                                                "Modelo",
                                                                item.Article.UPC,
                                                                string.Format("Disp-{0}", 0)
                                                                ),
                        Value = item.Id.ToString(),
                        Group = GroupSeries
                    };
                }
                else
                {
                    foreach (var serieLot in item.Warehouse_Lot)
                    {
                        foreach (var serie in serieLot.Warehouse_LotItem.Where(a => a.Quantity > 0 && !a.Finished))
                        {
                            yield return new SelectListItem
                            {
                                Text = string.Format("{0}-{1}-{2}-{3}-{4}-{5}-{6}-{7}-{8}-{9}",
                                             item.Article.Code,
                                             item.Article.Name,
                                             item.Article.Description,
                                             "Atibuto1",
                                             "C1",
                                             item.Article.Cat_Brand?.Name,
                                             "Modelo",
                                             serie.NoSerie,
                                             item.Article.UPC,
                                             string.Format("Disp-{0:N0}", serie.CurrentQuantity)
                                             ),
                                Value = serie.Id.ToString(),
                                Group = GroupSeries
                            };
                        }
                    }
                }

            }

            //compra venta no seriales 

            foreach (var item in WarehouseItems.Where(a => a.Article.Serialized == false && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 4)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}-{2}-{3}-{4}-{5}-{6}-{7}-{8}",
                                         item.Article.Code,
                                         item.Article.Name,
                                         item.Article.Description,
                                         "Atibuto1",
                                         "C1",
                                         item.Article.Cat_Brand?.Name,
                                         "Modelo",
                                         item.Article.UPC,
                                         string.Format("Disp-{0:N0}", item.Quantity)
                                         ),
                    Value = item.Id.ToString(),
                    Group = GroupItems
                };
            }


        }
        public IEnumerable<SelectListItem> GetType(int CompanyId, bool? Active)
        {
            var TypesData = _TypeRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && (Active == null || a.Active == Active))
                                            .AsNoTracking()
                                            .ToList();
            foreach (var item in TypesData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetClass(int CompanyId, bool? Active)
        {
            var ClassData = _ClassRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && (Active == null || a.Active == Active))
                                            .AsNoTracking()
                                            .ToList();
            foreach (var item in ClassData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetSubGroup(int? GroupId, bool? Active)
        {
            var SubGroupData = _SubGroupRepository.FindBy(a =>
                                                                (Active == null || a.Active == Active) &&
                                                                (GroupId == null || a.Cat_GroupId_FK == GroupId))
                                                  .AsNoTracking()
                                                  .ToList();
            foreach (var item in SubGroupData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetSubGroupEcommerce(int? GroupId, bool? Active)
        {
            var SubGroupData = _Group2Ecommerce.FindBy(a =>
                                                                (Active == null || a.Active == Active) &&
                                                                (GroupId == null || a.Ecommerce_Cat_GroupId_FK == GroupId))
                                                  .AsNoTracking()
                                                  .ToList();
            foreach (var item in SubGroupData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        
        public IEnumerable<SelectListItem> GetThirdGroup(int CompanyId, int GroupId, bool? Active)
        {
            var ThirtdGroupData = _ThirdGroupRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && a.Cat_SubGroupId_FK == GroupId && (Active == null || a.Active == Active))
                                                    .AsNoTracking()
                                                    .ToList();
            foreach (var item in ThirtdGroupData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetThirdGroupEcommerce(int CompanyId, int GroupId, bool? Active)
        {
            var ThirtdGroupData = _Group3Ecommerce.FindBy(a => a.Cat_CompanyId_FK == CompanyId && a.Ecommerce_Cat_SubGroupId_FK == GroupId && (Active == null || a.Active == Active))
                                                    .AsNoTracking()
                                                    .ToList();
            foreach (var item in ThirtdGroupData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetThirdGroup(int CompanyId, List<int> GroupId, bool? Active)
        {
            var ThirdGroupData = _ThirdGroupRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                        (Active == null || a.Active == Active) &&
                                                        (GroupId.Count == 0 || GroupId.Contains(a.Cat_SubGroupId_FK)))
                                                    .AsNoTracking()
                                                    .ToList();

            foreach (var item in ThirdGroupData)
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
            yield return new SelectListItem { Text = Resource.kit, Value = "7" };
            yield return new SelectListItem { Text = Resource.Trading, Value = "-5" };
            yield return new SelectListItem { Text = string.Format("{0} {1}", Resource.Indirect, Resource.Billable), Value = "-6" };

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
            var TypeWarehouseData = _TypeWarehouseRepository.FindBy(a => (Active == null || a.Active == Active))
                                                           .AsNoTracking()
                                                           .ToList();


            foreach (var item in TypeWarehouseData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCurrency(bool? Active)
        {
            var CurrencyData = _CurrencyRepository.FindBy(a => (Active == null || a.Active == Active))
                                                  .AsNoTracking()
                                                  .ToList();
            foreach (var item in CurrencyData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetTypeinvoiceProvider(bool? Active)
        {
            var TypeInvoiceProviderData = _TypeInvoiceProviderRepository.FindBy(a => (Active == null || a.Active == Active))
                                                                        .AsNoTracking()
                                                                        .ToList();

            foreach (var item in TypeInvoiceProviderData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeinvoiceProviderExpense(bool? Active, bool? NoExpense)
        {
            var TypeInvoiceData = _TypeInvoiceProviderRepository.FindBy(a => (Active == null || a.Active == Active) &&
                                                                             (NoExpense == null || a.NoExpense == NoExpense))
                                                                .AsNoTracking()
                                                                .ToList();

            foreach (var item in TypeInvoiceData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeinvoiceProviderNC(bool? Active)
        {
            foreach (var item in _TypeInvoiceProviderRepository.FindBy(a => (Active == null || a.Active == Active) && (a.Id == 8 || a.Id == 27)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetAdvanceInvoicePP(int CompanyId)
        {
            foreach (var item in _PPInvoiceRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId
            && a.Cat_TypeInvoiceId_FK == 26
            && a.PP_InvoiceStatusID_FK != 9
            && a.INV_PPInvoice.Count == 0))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.InvoiceFolio, item.ProviderName)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCountry(bool? Active)
        {
            bool firts = true;
            var CountryData = _CountryRepository.FindBy(a => (Active == null || a.Active == Active)).AsNoTracking().ToList();
            foreach (var item in CountryData)
            {

                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                    , Selected = firts
                };
                firts = false;
            }
        }

        public IEnumerable<SelectListItem> GetState(int? CountryId, bool? Active)
        {
            var StateData = _StateRepository.FindBy(a => (Active == null || a.Active == Active)
                                                                && (CountryId == null || a.Cat_CountryId_FK == CountryId))
                                            .AsNoTracking()
                                            .ToList();
            foreach (var item in StateData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCity(int? StateId, bool? Active)
        {
            var CityData = _CityRepository.FindBy(a => (Active == null || a.Active == Active)
                                                               && (StateId == null || a.Cat_StateId_FK == StateId))
                                        .AsNoTracking()
                                        .ToList();
            foreach (var item in CityData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.SAT_Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCustomerShipTo(int CustomerId, bool? Active)
        {
            var CUstomerData = _CustomerShipToRepository.FindBy(a => (Active == null || a.Active == Active) && a.Cat_CustomerId_FK == CustomerId)
                                                        .AsNoTracking()
                                                        .ToList();
            foreach (var item in CUstomerData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetIncoterm(bool? Active)
        {
            var IncvotermData = _IncotermRepository.FindBy(a => (Active == null || a.Active == Active))
                .AsNoTracking().
                ToList();
            foreach (var item in IncvotermData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} - {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetPaymentMethod(bool? Active)
        {
            var PaytermData = _SAT_PaymentMethodRepository.FindBy(a => (Active == null || a.Active == Active))
                .AsNoTracking().ToList();
            foreach (var item in PaytermData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetPaymentMethodByCode(bool? Active)
        {
            var PaymentMethodData = _SAT_PaymentMethodRepository.FindBy(a => (Active == null || a.Active == Active))
                                                               .AsNoTracking()
                                                               .ToList();
            foreach (var item in PaymentMethodData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Code.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetWayToPay(bool? Active)
        {
            var WayToPayData = _SAT_WayToPayRepository.FindBy(a => (Active == null || a.Active == Active))
                                                      .OrderBy(a => a.Code)
                                                      .AsNoTracking()
                                                      .ToList();
            foreach (var item in WayToPayData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetWayToPayByCode(bool? Active)
        {
            var WayToPayData = _SAT_WayToPayRepository.FindBy(a => (Active == null || a.Active == Active))
                                                      .OrderBy(a => a.Code)
                                                      .AsNoTracking()
                                                      .ToList();
            foreach (var item in WayToPayData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Code.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetWayToPayCXC(bool? Active)
        {
            var WayToPayData = _SAT_WayToPayRepository.FindBy(a => (Active == null || a.Active == Active))
                                                     .OrderBy(a => a.Code)
                                                     .AsNoTracking()
                                                     .ToList();
            foreach (var item in WayToPayData)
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
            var UsoCFDI = _SAT_UseCFDIRepository.FindBy(a => (Active == null || a.Active == Active))
                                                .AsNoTracking()
                                                .ToList();

            foreach (var item in UsoCFDI)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Description)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetPaymentTerm(int CompanyId, bool? Active)
        {
            var PaymentTerms = _PaymentTermRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                (Active == null || a.Active == Active)
                                                             )
                                                     .OrderBy(a => a.Days)
                                                     .AsNoTracking()
                                                     .ToList();

            foreach (var item in PaymentTerms)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCustomer(int? CompanyId, bool? Active)
        {
            var Customer = _Customerepository.FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                    (Active == null || a.Active == Active) &&
                    a.InternalCustomerCompany == null &&
                    a.TypeCustomer == Model.System.enums.Catalogs.TypeCustomer.Customer
                ).AsNoTracking().ToList();

            foreach (var item in Customer)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCustomerWithProspects(int? CompanyId, bool? Active)
        {
            var Customer = _Customerepository.FindBy(a =>
                                                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                                                    (Active == null || a.Active == Active) &&
                                                    a.InternalCustomerCompany == null)
                                            .AsNoTracking()
                                            .ToList();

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

        public IEnumerable<SelectListItem> GetCustomer(int? CompanyId, bool? Active, bool HideInPOS)
        {
            var Customer = _Customerepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && a.InternalCustomerCompany == null
                    && a.TypeCustomer == Model.System.enums.Catalogs.TypeCustomer.Customer
                ).AsNoTracking().ToList();

            foreach (var item in Customer)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                    , Disabled = (item.HideInPOS == HideInPOS)
                };
            }
        }


        public IEnumerable<SelectListItem> GetCustomerMay(int? CompanyId, bool? Active)
        {
            var Customer = _Customerepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && a.InternalCustomerCompany == null
                    && a.Mayoreo == true
                    && a.PriceList != null).AsNoTracking().ToList();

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
                  && a.TypeCustomer == Model.System.enums.Catalogs.TypeCustomer.Customer
              ).GroupBy(a => new { a.Admin_UserManagerId_FK, a.User.Name, a.User.LastName }).AsNoTracking().ToList();

            foreach (var item in Customer)//Customer.GroupBy(a => new { a.Admin_UserManagerId_FK, a.User.Name, a.User.LastName }))
            {
                yield return new SelectListItem { Text = string.Format("{0} {1}", item.Key.Name, item.Key.LastName), Value = item.Key.Admin_UserManagerId_FK.ToString() };
            }

        }
        public IEnumerable<SelectListItem> GetCustomerFac(int? CompanyId, bool? Active)
        {
            var Customer = _Customerepository.FindBy(a =>
                                                        a.Factoring == true
                                                        && (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                                                        && (Active == null || a.Active == Active)
                                                        && a.InternalCustomerCompany == null
                                                        && a.TypeCustomer == Model.System.enums.Catalogs.TypeCustomer.Customer)
                                            .AsNoTracking()
                                            .ToList();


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
            var DataConversionUM = _ConversionWeightUnitsRepository.FindBy(a =>
                                                                                a.UnitOfMeasureConversionByItem == null &&
                                                                                (Active == null || a.Active == Active) &&
                                                                                (Base_UnitOfMeasureId == null || a.UM_Base_UnitOfMeasureId_FK == Base_UnitOfMeasureId))

                                                                    .AsNoTracking()
                                                                    .ToList();
            foreach (var item in DataConversionUM)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.UM_Convert_UnitOfMeasure.Code, item.UM_Convert_UnitOfMeasure.Name)
                    , Value = item.Id.ToString()
                    , Selected = item.UM_Base_UnitOfMeasureId_FK == Base_UnitOfMeasureId && item.UM_Convert_UnitOfMeasureId_FK == Base_UnitOfMeasureId
                };
            }
        }
        public IEnumerable<SelectListItem> GetConversionsUnitMeasurement(int ItemId, int Base_UnitOfMeasureId, bool? Active)
        {
            var DataConversionUM = _ConversionWeightUnitsRepository.FindBy(a =>
                                                                               a.UnitOfMeasureConversionByItem == null &&
                                                                               a.UM_Base_UnitOfMeasureId_FK == Base_UnitOfMeasureId &&
                                                                               (Active == null || a.Active == Active))


                                                                   .AsNoTracking()
                                                                   .ToList();

            var DataConversionUm2 = _ConversionWeightUnitsRepository.FindBy(a =>
                                                                                a.UnitOfMeasureConversionByItem.Cat_ItemId_FK == ItemId &&
                                                                                a.UM_Base_UnitOfMeasureId_FK == Base_UnitOfMeasureId &&
                                                                                (Active == null || a.Active == Active))


                                                                   .AsNoTracking()
                                                                   .ToList();

            var Ums = DataConversionUM.Union(DataConversionUm2);


            foreach (var item in Ums)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.UM_Convert_UnitOfMeasure.Code, item.UM_Convert_UnitOfMeasure.Name)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.UM_Base_UnitOfMeasureId_FK == Base_UnitOfMeasureId && item.UM_Convert_UnitOfMeasureId_FK == Base_UnitOfMeasureId
                };
            }
        }

        public IEnumerable<SelectListItem> GetWarehouse(int? CompanyId, bool? Active, int? SelectDefault_WarehouseId, bool? ValidDoingInventory)
        {
            ValidDoingInventory = ValidDoingInventory == false ? null : ValidDoingInventory;




            var Warehouse = _WarehouseRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && (ValidDoingInventory == null || a.DoingInventory != ValidDoingInventory)
                ).AsNoTracking()
                                            .ToList();

            foreach (var item in Warehouse.OrderBy(o => o.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                    , Selected = (SelectDefault_WarehouseId != null && SelectDefault_WarehouseId != 0 && (item.Id == SelectDefault_WarehouseId.Value))
                };
            }
        }

        public IEnumerable<SelectListItem> GetWarehouse(int? CompanyId, bool? Active, bool? ValidDoingInventory, int? Plazaid, int? Zoneid, int? Warehouseid_Unique, bool? SalesWithInSoriana = null)
        {
            ValidDoingInventory = ValidDoingInventory == false ? null : ValidDoingInventory;

            var Warehouse = _WarehouseRepository.FindBy(a =>
                                                            (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                                                            && (Active == null || a.Active == Active)
                                                            && (Plazaid == 0 || Plazaid == null || a.Cat_PlazaId_FK == Plazaid)
                                                            && (Zoneid == 0 || Zoneid == null || a.Cat_ZoneId_FK == Zoneid)
                                                            && (ValidDoingInventory == null || a.DoingInventory != ValidDoingInventory)
                                                            && (Warehouseid_Unique == null || a.Id == Warehouseid_Unique)
                                                            && (SalesWithInSoriana == null || a.SalesWithin_Soriana == SalesWithInSoriana.Value)
                                                            )
                                                .AsNoTracking()
                                                .ToList();

            foreach (var item in Warehouse.OrderBy(o => o.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString(),
                    Selected = Warehouseid_Unique != null,
                };
            }
        }


        public IEnumerable<SelectListItem> GetWarehouseBytypeBranch(int? CompanyId, bool? Active, bool? ValidDoingInventory, int? Plazaid, string BranchtypeCode)
        {
            ValidDoingInventory = ValidDoingInventory == false ? null : ValidDoingInventory;

            var Warehouse = _WarehouseRepository.FindBy(a =>
                                                            (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                                                            && (Active == null || a.Active == Active)
                                                            && (Plazaid == 0 || Plazaid == null || a.Cat_PlazaId_FK == Plazaid)
                                                            && (BranchtypeCode == "" || BranchtypeCode == null || a.BranchType.Code == BranchtypeCode)
                                                            && (ValidDoingInventory == null || a.DoingInventory != ValidDoingInventory)
                                                        )
                                                .AsNoTracking()
                                                .ToList();

            foreach (var item in Warehouse.OrderBy(o => o.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetWarehouseBytypeBranch(int? CompanyId, bool? Active, bool? ValidDoingInventory, int? Plazaid, List<string> BranchtypeCodes)
        {
            ValidDoingInventory = ValidDoingInventory == false ? null : ValidDoingInventory;

            if (BranchtypeCodes == null)
                BranchtypeCodes = new List<string>();

            var Warehouse = _WarehouseRepository.FindBy(a =>
                                                            (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                                                            && (Active == null || a.Active == Active)
                                                            && (Plazaid == 0 || Plazaid == null || a.Cat_PlazaId_FK == Plazaid)
                                                            && (BranchtypeCodes.Count == 0 || BranchtypeCodes.Contains(a.BranchType.Code))
                                                            && (ValidDoingInventory == null || a.DoingInventory != ValidDoingInventory))
                                                  .AsNoTracking()
                                                  .ToList();

            foreach (var item in Warehouse.OrderBy(o => o.Code))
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
                    , Value = item.Cat_ArticleId_FK.ToString()
                };
            }
        }


        public IEnumerable<SelectListItem> GetWarehousCredencials(int CompanyId)

        {
            var WarehouseItemFinancial = _WarehouseFinancialRepository
                .FindBy(a =>
                    a.Warehouse.Cat_CompanyId_FK == CompanyId

                ).ToList();

            foreach (var item in WarehouseItemFinancial)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Credential)
                    ,
                    Value = item.WHS_WarehouseId_FK.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetWarehouseByTypeWareHouse(int? CompanyId, int TypeWarehouse, bool? Active, bool ValidDoingInventory = false)
        {
            var Warehouse = _WarehouseRepository.FindBy(a =>
                                                            (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                                                            && a.Sys_TypeWarehouseId_FK == TypeWarehouse
                                                            && (Active == null || a.Active == Active)
                                                            && a.DoingInventory == ValidDoingInventory
                                                    ).AsNoTracking().ToList();

            foreach (var item in Warehouse.OrderBy(o => o.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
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

            foreach (var item in Warehouse.OrderBy(o => o.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetWarehouseBySocio(int? CompanyId, bool? Active, int? SocioId, bool? ValidDoingInventory)
        {
            ValidDoingInventory = ValidDoingInventory == false ? null : ValidDoingInventory;




            var Warehouse = _WarehouseRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && (ValidDoingInventory == null || a.DoingInventory != ValidDoingInventory)
                    && (SocioId == null || a.Cre_SocioId_FK == SocioId)
                );

            foreach (var item in Warehouse.OrderBy(o => o.Code))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()

                };
            }
        }

        public IEnumerable<SelectListItem> GetProvider(int? CompanyId, bool? Active, bool? IssuesInvoice)
        {
            var Provider = _ProviderRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
                && (IssuesInvoice == null || a.IssueInvoices == IssuesInvoice.Value)
            );

            foreach (var item in Provider)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetProviderCarrier(int? CompanyId, bool? Active, bool? Carrier)
        {
            var Provider = _ProviderRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
                && (Carrier == null || a.Carrier == Carrier.Value)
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
        public IEnumerable<SelectListItem> GetProviderServFlet(int? CompanyId, bool? Active)
        {
            var Provider = _ProviderRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && a.ProviderGroup.Any(w => w.Group.Code == "FLE")
                && (Active == null || a.Active == Active)
            ).ToList();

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
                .FindBy(a =>
                CustomerArticleIds.Contains(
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
                    , Value = item.Cat_ArticleId_FK.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArticleForCustomerMay(int CustomerId, int WHS_WarehouseId)
        {

            var CustomerArticleIds = _CustomerRepository
                .FindBy(a => a.Id == CustomerId).SelectMany(s => s.PriceList.PriceListItems.Select(sa => sa.Cat_ItemId_FK));

            var Articles = _WarehouseItemRepository
                .FindBy(a =>
                CustomerArticleIds.Contains(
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
                    , Value = item.Id.ToString()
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
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeTransaction(bool? Active, bool Vale = false)
        {
            foreach (var item in _TypeTransactionRepository.FindBy(a =>
            (Active == null || a.Active == Active)
            && ((a.Code != "VAL" && Vale == false) || Vale == true)))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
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
            var BanksData = _BankRepository.FindBy(a =>
                (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                && (Active == null || a.Active == Active)
                //&& a.Balance>0
                && a.Is_PettyCash == false
            ).OrderBy(o => o.Orderby);

            foreach (var item in BanksData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Name, item.Currency.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetBank(int? CompanyId, bool? Active, int CurrencyId)
        {
            var BanksData = _BankRepository.FindBy(a =>
               (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
               && (Active == null || a.Active == Active)
               //&& a.Balance > 0
               && a.Is_PettyCash == false && a.Cat_CurrencyId_FK == CurrencyId
            ).OrderBy(o => o.Orderby);

            foreach (var item in BanksData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Name, item.Currency.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetPettyCash(int CompanyId, bool? Active, int? PettyCashManagerId)
        {
            var PettyCashData = _BankRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                            a.Is_PettyCash &&
                                                            (Active == null || a.Active == Active) &&
                                                            (PettyCashManagerId == null || a.PettyCash.PettyCashManagerId_FK == PettyCashManagerId)
                                                        ).ToList();

            foreach (var item in PettyCashData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.PettyCash.User.FullName),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetExpenseType(int CompanyId, bool? Active)
        {
            var PettyCashData = _ExpenseTypeRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                             (Active == null || a.Active == Active)
                                                            ).ToList();

            foreach (var item in PettyCashData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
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
                    , Value = item.Id.ToString()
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
                    , Value = item.Id.ToString()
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
                    , Value = item.Id.ToString()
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
                    , Value = item.Id.ToString()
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
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetAccount(int? CompanyId, bool? Active)
        {
            var Account = _AccountRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    //&& a.Cat_Account_ParentId_FK != null
                    && a.CtaMayor > 0
                );

            foreach (var item in Account)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}-{2}-{3} | {4}", item.Position1, item.Position2, item.Position3, item.Position4, item.Description)
                    , Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetAccountCC(int? CompanyId, bool? Active, bool? cc)
        {
            var Account = _AccountRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active)
                    && (cc == null || a.CenterCost == cc)
                    //&& a.Cat_Account_ParentId_FK != null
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
                    , Value = string.Format("{0}{1}{2}{3}", item.Position1, item.Position2, item.Position3, item.Position4)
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
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetAccountGroup(int? CompanyId, bool? Active)
        {
            var Account = _AccountGroupRepository
                .FindBy(a =>
                    (CompanyId == null || a.Cat_CompanyId_FK == CompanyId)
                    && (Active == null || a.Active == Active) 
                );

            foreach (var item in Account)
            {
                yield return new SelectListItem
                {
                    Text =  item.Name
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeOperation(bool? Active)
        {
            /*var TypeOperation = _CustomsRegime.FindBy(a =>
                a.Cat_CompanyId_FK == CompanyId
                && (Active == null || a.Active == Active)
            );*/

            var TypeOperation = _CustomsRegime.FindBy(a =>
                (Active == null || a.Active == Active)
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
            ).Select(a => new { a.Code, a.Id, a.Name });

            foreach (var item in TypeMaintenance)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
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
                    , Value = item.Id.ToString()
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
                (Active == null || a.Active == Active)
                && (a.TaxClassId_FK == ClassId || ClassId == 0)
                && (a.TaxesId_FK == TaxId || TaxId == 0)
            ).OrderBy(a => a.Value);

            foreach (var item in ObjectMaintenance)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}{3:0.00}{4}", item.TaxClass.Name, item.Taxes.Name, item.Label, item.Value, (item.Percentage ? "%" : ""))
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetValueTaxesValue(int ClassId, int TaxId, bool? Active)
        {
            var ObjectMaintenance = _ValuesTaxesRepository.FindBy(a =>
                (Active == null || a.Active == Active)
                && (a.TaxClassId_FK == ClassId || ClassId == 0)
                && (a.TaxesId_FK == TaxId || TaxId == 0)
            ).OrderBy(a => a.Value);

            foreach (var item in ObjectMaintenance)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}{1:0.00}{2}", item.Label, item.Value, (item.Percentage ? "%" : ""))
                    ,
                    Value = item.Value.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetValueTaxes(eClassTaxes ClassId, eTaxes? TaxId, bool? Active)
        {
            int _ClassId = (int)ClassId;
            int? _TaxId = null;

            if (TaxId != null)
                _TaxId = (int)TaxId;

            var ObjectMaintenance = _ValuesTaxesRepository.FindBy(a =>
                (Active == null || a.Active == Active)
                && a.TaxClassId_FK == _ClassId
                && (_TaxId == null || a.TaxesId_FK == _TaxId)
            ).AsNoTracking();

            foreach (var item in ObjectMaintenance)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}{3:0.00}{4}", item.TaxClass.Name, item.Taxes.Name, item.Label, item.Value, (item.Percentage ? "%" : ""))
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetValueTaxes(eClassTaxes ClassId, eTaxes TaxId, bool? Active, decimal SelectedValueDefault)
        {
            int _ClassId = (int)ClassId;
            int _TaxId = (int)TaxId;

            var ObjectMaintenance = _ValuesTaxesRepository.FindBy(a =>
                (Active == null || a.Active == Active)
                && a.TaxClassId_FK == _ClassId
                && a.TaxesId_FK == _TaxId
            );

            foreach (var item in ObjectMaintenance)
            {
                var xxx = (item.Value.Equals(SelectedValueDefault));
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}{3:0.00}{4}", item.TaxClass.Name, item.Taxes.Name, item.Label, item.Value, (item.Percentage ? "%" : ""))
                    ,
                    Value = item.Id.ToString()
                    , Selected = (item.Value.Equals(SelectedValueDefault))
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
            var Data = _TypeRequestRepository.GetAll().OrderBy(a => a.Code);

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCustomerType(int CompanyId, bool? Active)
        {
            var Data = _CustomerTypeRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
            (Active == null || a.Active == Active)
            );

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetBrands(int CompanyId, bool? Active)
        {
            var Brands = _BrandRepository.FindBy(a =>
                                               a.Cat_CompanyId_FK == CompanyId
                                               && (Active == null || a.Active == Active)
                                              ).ToList();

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

        public IEnumerable<SelectListItem> GetBuyers(int CompanyId, bool? Active, bool? Foreign = false)
        {
            var Brands = _BuyerRepository.FindBy(a =>
                                               a.Cat_CompanyId_FK == CompanyId
                                               && (Active == null || a.Active == Active)
                                               && (Foreign == null || a.Foreign == Foreign)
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

        public IEnumerable<SelectListItem> GetAutoTransporte(int CompanyId, bool? Active) {
            var AutoTrasporte = _AutoTransporteRepository.FindBy(a =>
                                                   a.Cat_CompanyId_FK == CompanyId
                                                   && (Active == null || a.Active == Active)
                                                  );

            foreach (var item in AutoTrasporte)
            {
                yield return new SelectListItem
                {
                    Selected = AutoTrasporte.Count() == 1,
                    Text = string.Format("{0} | {1} | {2}", item.Description, item.NumPermiso, item.SAT_CPorte_TipoPermiso.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }

        }
        public IEnumerable<SelectListItem> GetIdentificacionVehicular(int CompanyId, bool? Active) {
            var IdentificacionVehicular = _IdentificacionVehicularRepository.FindBy(a =>
                                                 a.Cat_CompanyId_FK == CompanyId
                                                 && (Active == null || a.Active == Active)
                                                );

            foreach (var item in IdentificacionVehicular)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1} | {2} | {3}", item.Code, item.Name, item.Placa, item.AnioModelo)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetSeguro(int CompanyId, bool? Active) {
            var Seguro = _SegurosRepository.FindBy(a =>
                                                 a.Cat_CompanyId_FK == CompanyId
                                                 && (Active == null || a.Active == Active)
                                                );

            foreach (var item in Seguro)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1} | {2}-{3} | {4}-{2}", item.AseguraCarga, item.PolizaCarga,
                    item.AseguraRespCivil, item.PolizaRespCivil, item.AseguraMedAmbiente, item.PolizaMedAmbiente)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetRegion(int CompanyId, bool? Active)
        {
            var Seguro = _RegionRepository.FindBy(a =>
                                                 a.Cat_CompanyId_FK == CompanyId
                                                 && (Active == null || a.Active == Active)
                                                );

            foreach (var item in Seguro)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetPricesList(int CompanyId, bool? Active, bool? Mayoreo, bool? IsThisAPriceList)
        {
            var Seguro = _PriceListRepository.FindBy(a =>
                                                 a.Cat_CompanyId_FK == CompanyId
                                                 && (Active == null || a.Active == Active)
                                                 && (IsThisAPriceList == null || a.IsThisAPriceList == IsThisAPriceList)
                                                 && (Mayoreo == null || a.POSMayoreo == Mayoreo)
                                                );

            foreach (var item in Seguro)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Folio, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetTruck(int CompanyId, bool? Active, int? RegionId)
        {
            var Seguro = _IdentificacionVehicularRepository.FindBy(a =>
                                                 a.Cat_CompanyId_FK == CompanyId
                                                 && (Active == null || a.Active == Active)
                                                 && (RegionId == null || a.Cat_RegionId_FK == RegionId)
                                                );

            foreach (var item in Seguro)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}-{2}", item.Code, item.Name, item.Region.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetRemolque(int CompanyId, bool? Active) {
            var Remolque = _RemolquesRepository.FindBy(a =>
                                                    a.Cat_CompanyId_FK == CompanyId
                                                    && (Active == null || a.Active == Active)
                                                   ).Include(a => a.SAT_CPorte_SubTipoRemolque);

            foreach (var item in Remolque)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1} | {2}", item?.SAT_CPorte_SubTipoRemolque.Code, item?.SAT_CPorte_SubTipoRemolque.Description, item.Placa)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetTiposFiguraTransporte(int CompanyId, bool? Active) {
            var TiposFigura = _TiposFiguraRepository.FindBy(a =>
                                                       a.Cat_CompanyId_FK == CompanyId
                                                       && (Active == null || a.Active == Active)
                                                      );

            foreach (var item in TiposFigura)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.NombreFigura)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetSellerCenters(int CompanyId, bool? Active)
        {
            var SellerCenters = _sellercenterRepository.FindBy(a =>
                                                                   a.Cat_CompanyId_FK == CompanyId
                                                                   && (Active == null || a.Active == Active)
                                                                  )
                                                     .AsNoTracking()
                                                     .ToList();

            foreach (var item in SellerCenters)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetGifts(int CompanyId, bool? Active)
        {
            List<int> TypeProductIds = new List<int>() { 2, 3, 7 };
            var SellerCenters = _Article.FindBy(a =>
                                                       a.Cat_CompanyId_FK == CompanyId
                                                       && a.ArticleTypeProduct.Any(b => TypeProductIds.Contains(b.Sys_TypeProductId_FK))
                                                       && a.Gift == true
                                                       && (Active == null || a.Active == Active)
                                                      );

            foreach (var item in SellerCenters)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArt_Classification_1(int CompanyId, bool? Active)
        {
            var Classification = _Classification_1Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetArt_Classification_2(int CompanyId, bool? Active)
        {
            var Classification = _Classification_2Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();


            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_3(int CompanyId, bool? Active)
        {
            var Classification = _Classification_3Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();


            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_4(int CompanyId, bool? Active)
        {
            var Classification = _Classification_4Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                        (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_5(int CompanyId, bool? Active)
        {
            var Classification = _Classification_5Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                         (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();



            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_6(int CompanyId, bool? Active)
        {
            var Classification = _Classification_6Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                        (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_7(int CompanyId, bool? Active)
        {
            var Classification = _Classification_7Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_8(int CompanyId, bool? Active)
        {
            var Classification = _Classification_8Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                        (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_9(int CompanyId, bool? Active)
        {
            var Classification = _Classification_9Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active)
                                                                    ).AsNoTracking()
                                                                    .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_10(int CompanyId, bool? Active)
        {
            var Classification = _Classification_10Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                             .AsNoTracking()
                                                             .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_11(int CompanyId, bool? Active)
        {
            var Classification = _Classification_11Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                        (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_12(int CompanyId, bool? Active)
        {
            var Classification = _Classification_12Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                        (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_13(int CompanyId, bool? Active)
        {
            var Classification = _Classification_13Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                        (Active == null || a.Active == Active))
                                                                .AsNoTracking()
                                                                .ToList();


            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_14(int CompanyId, bool? Active)
        {
            var Classification = _Classification_14Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_Classification_15(int CompanyId, bool? Active)
        {
            var Classification = _Classification_15Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                        (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_1(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_1Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_2(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_2Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_3(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_3Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_4(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_4Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_5(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_5Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_6(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_6Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_7(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_7Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_8(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_8Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_9(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_9Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_10(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_10Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_11(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_11Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetArt_E_Classification_12(int CompanyId, bool? Active)
        {
            var Classification = _e_Classification_12Repository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                    (Active == null || a.Active == Active))
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

  public IEnumerable<SelectListItem> GetBarCodesFromProviders(int CompanyId, bool? Active)
        {
            
            var Classification = _BarCodesFromProvidersRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                  (Active == null || a.Active == Active))
                                                          .AsNoTracking()
                                                          .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Code)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }




        public IEnumerable<SelectListItem> GetInovicePComment(int CompanyId, bool? Active)
        {
            var Classification = _InvoicePCommentRepository.FindBy(a =>
                                                                        (a.Cat_CompanyId_FK == CompanyId)
                                                                        && (Active == null || a.Active == Active)
                                                                    )
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in Classification)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetContractStatus()
        {
            foreach (var item in _ContractStatusRepository.GetAll())
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetTypeContract(int CompanyId, bool? Active)
        {
            var TypeContractStructure = _TypeContractRepository
                .FindBy(a => (a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active))
                .OrderBy(a => a.Cat_CompanyId_FK);


            foreach (var item in TypeContractStructure)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Name, item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetTypeCount(bool? Active)
        {
            var TypeContractStructure = _TypeCountRepository
                .FindBy(a => (Active == null || a.Active == Active));


            foreach (var item in TypeContractStructure)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }



        public IEnumerable<SelectListItem> GetChannel(int CompanyId, bool? Active)
        {
            var Channel = _GetChannelRepository.FindBy(a => (
                a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
            );

            foreach (var item in Channel)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetTypeServices(int CompanyId, bool? Active)
        {
            var TypeService = _TypeServicesRepository.FindBy(a => (
                a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
            );

            foreach (var item in TypeService)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }




        public IEnumerable<SelectListItem> GetaAssetManagers(int CompanyId, bool? Active)
        {
            var TypeService = _AssetsManagersRepository.FindBy(a => (
                a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
            ).AsNoTracking()
                                                            .ToList();

            foreach (var item in TypeService)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetUserByRole(int CompanyId)
        {
            var userRole = _User.FindBy(a =>
                                            a.UserRole.Any(b => b.Role.Name == "Ventas" || b.Role.Name == "Vendedor" || b.Role.Name == "Ventas_Autorizacion") &&
                                            a.Locked != true &&
                                            a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CompanyId)
                                        ).ToList();

            foreach (var item in userRole)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.FullName)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetUserByRole(int CompanyId,string Name)
        {
            var userRole = _User.FindBy(a =>
                                            a.UserRole.Any(b => b.Role.Name == Name) &&
                                            a.Locked != true &&
                                            a.UserCompanyStructure.Any(b => b.CompanyStructure.Cat_CompanyId_FK == CompanyId)
                                        ).ToList();

            foreach (var item in userRole)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.FullName)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetGroupbyUser(int? CompanyId, bool? Active, int? user)
        {
            var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == user && z.Group.Cat_CompanyId_FK == CompanyId)?.Admin_UserId_FK;


            var groups = _Group.FindBy(a =>
                                        (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                                        (Active == null || a.Active == Active) &&
                                        (users == null || a.UserGroup.Any(b => b.Admin_UserId_FK == users)))
                                .AsNoTracking()
                                .ToList();



            foreach (var item in groups)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetGroupbyUser(int? CompanyId, bool? Active, int? user, int? SelectDefault_Id)
        {
            var users = _UserGroupRepository.GetSingle(z => z.Admin_UserId_FK == user && z.Group.Cat_CompanyId_FK == CompanyId)?.Admin_UserId_FK;


            var groups = _Group.FindBy(a =>
                                        (CompanyId == null || a.Cat_CompanyId_FK == CompanyId) &&
                                        (Active == null || a.Active == Active) &&
                                        (users == null || a.UserGroup.Any(b => b.Admin_UserId_FK == users)))
                                .AsNoTracking()
                                .ToList();



            foreach (var item in groups)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString(),
                    Selected = (SelectDefault_Id != null && SelectDefault_Id != 0 && item.Id == SelectDefault_Id.Value)
                };
            }
        }



        public IEnumerable<SelectListItem> GetTypeOfTransport(int? CompanyId, bool? Active)
        {
            var TypeOfTransport = _TypeOfTransportRepository.FindBy(a => (
                a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
            );

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }




        public IEnumerable<SelectListItem> GetContractExceptionService(int? CompanyId, bool? Active)
        {
            var TypeOfTransport = _ContractExceptionServiceRepository.FindBy(a => (
                a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
            );

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetZone(int CompanyId, bool? Active)
        {
            var TypeOfTransport = _ZoneRepository.FindBy(a => (
                a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
            );

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetDivision(int CompanyId, bool? Active)
        {
            var TypeOfTransport = _DivisionRepository.FindBy(a => (
                a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
            ).AsNoTracking()
                                                            .ToList();

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetPlaza(int CompanyId, bool? Active, int ZoneId = 0)
        {
            var TypeOfTransport = _PlazaRepository.FindBy(a => (
                a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
                 && (ZoneId == 0 || a.Warehouse.Any(s => s.Cat_ZoneId_FK == ZoneId))
            ).AsNoTracking()
                                                            .ToList();

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetPlaza(int? CompanyId, bool? Active, int? SelectDefault_WarehouseId, int ZoneId = 0)
        {
            var TypeOfTransport = _PlazaRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
                && (ZoneId == 0 || a.Warehouse.Any(s => s.Cat_ZoneId_FK == ZoneId))
           ).AsNoTracking()
                                                            .ToList();

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = $"{item.Code} | {item.Name}",
                    Value = item.Id.ToString(),
                    Selected = (SelectDefault_WarehouseId != null && SelectDefault_WarehouseId != 0 && item.Id == SelectDefault_WarehouseId.Value)
                };
            }
        }




        public IEnumerable<SelectListItem> GetBranchType(int CompanyId, bool? Active)
        {
            var TypeOfTransport = _BranchTypeRepository.FindBy(a => (
                a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
            ).AsNoTracking().ToList();

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTPvsByBranchId(int CompanyId, int BranchId)
        {
            var BranchData = _WarehouseRepository.GetSingle(a =>
                                                                    a.Cat_CompanyId_FK == CompanyId &&
                                                                    a.Id == BranchId &&
                                                                    a.Active
                                                                    );
            var TPVs = BranchData.WarehouseDevice.ToList();

            foreach (var item in TPVs)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Device.Name),
                    Value = item.Cat_DeviceId_FK.ToString(),
                    Selected = (TPVs.Count == 1)
                };
            }
        }









        public IEnumerable<SelectListItem> GetBranchClassification(int CompanyId, bool? Active)
        {
            var TypeOfTransport = _BranchClassificationRepository.FindBy(a => (
                a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
            ).AsNoTracking().ToList();

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> Get_GroupSpecialOffer(int CompanyId, bool? IsItAGiftGroup, bool? Active)
        {
            ///IsItAGiftGroup= //Grupo Regalo=True Grupo Promocion =false
            var GroupSpecialOfferData = _Group_SpecialOfferRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) &&
               (IsItAGiftGroup == null || a.IsItAGiftGroup == IsItAGiftGroup) &&
        (Active == null || a.Active == Active)
           ).AsNoTracking().ToList();

            foreach (var item in GroupSpecialOfferData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetRetailReasonForCancellation(int CompanyId, TypeOperation_CancelReason typeOP, bool? Active)
        {
            var TypeOfTransport = _RetailReasonForCancellationRepository.FindBy(a =>
               a.Cat_CompanyId_FK == CompanyId &&
               a.TypeOperation_CancelReason == typeOP &&
               (Active == null || a.Active == Active)
           ).AsNoTracking().ToList();

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetRetailPayWeekly(int CompanyId, bool? Active)
        {
            var TypeOfTransport = _RetailPayWeeklyRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).AsNoTracking().ToList();

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetFileExtensions(int CompanyId, bool? Active)
        {
            var TypeOfTransport = _FileExtensionsRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).AsNoTracking().ToList();

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetExpenseGroups(int CompanyId, bool? Active)
        {
            var Data = _ExpenseGroupsRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).AsNoTracking().ToList();

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRegionDestination(int CompanyId, bool? Active)
        {
            var Data = _RegionDestinationRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).AsNoTracking().ToList();

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetPriority(int CompanyId, bool? Active)
        {
            var Data = _PriorityRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).AsNoTracking().ToList();

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }


        public IEnumerable<SelectListItem> GetRetail_DownPaymentRanges(int CompanyId, bool? Active)
        {
            var TypeOfTransport = _Retail_DownPaymentRangesRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && 
                                                                                        (Active == null || a.Active == Active)
                                                                      ).AsNoTracking()
                                                                      .ToList();

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Min,item.Max),
                    Value = item.Id.ToString()
                };
            }
        }
       public IEnumerable<SelectListItem> GetFinancialKeys(int CompanyId, FinancialCompanies Financial, bool? Active)
        {
            var FinancialKeysData = _Retail_FinancialKeysRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && a.Financial == Financial && (Active == null || a.Active == Active))
                                                                    .AsNoTracking()
                                                                    .ToList();

            foreach (var item in FinancialKeysData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} ({1})", item.Credential, item.CredentialId),
                    Value = item.Id.ToString(),
                };
            }
        }
        public IEnumerable<SelectListItem> GetClassificationVale(int CompanyId, bool? Active)
        {
            var TypeOfTransport = _ClassificationValeRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).AsNoTracking().ToList();

            foreach (var item in TypeOfTransport)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetGroupVale(int CompanyId, bool? Active)
        {
            var data = _GroupValeRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).ToList();

            foreach (var item in data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRetail_PayjoyModel(int CompanyId, bool? Active)
        {
            var PayJoyModelsData = _Retail_PayjoyModelRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && 
                                                            (Active == null || a.Active == Active))
                                                    .AsNoTracking()
                                                    .ToList();

            foreach (var item in PayJoyModelsData)
            {
                yield return new SelectListItem
                {
                    Text =  item.Code,
                    Value = item.Id.ToString()
                };
            }
        }

        #endregion

        #region Credit
        public IEnumerable<SelectListItem> GetInversionistas(int CompanyId, bool? Active)
        {
            var Data = _Cre_InversionistaRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).ToList();

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetSocioForInversionista(int CompanyId, bool? Active, int? InversionistaId)
        {
            var Data = _Cre_SocioRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active) 
               //&& 
               //(InversionistaId==null || a.Cre_InversionistaId_Fk== InversionistaId)
           ).ToList();

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetConvenios(int CompanyId, bool? Active)
        {
            var Data = _Cre_ConvenioRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).ToList();

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetConvenios(int CompanyId, bool? Active, int? selectedValue = null)
        {
            var Data = _Cre_ConvenioRepository.FindBy(a =>
                a.Cat_CompanyId_FK == CompanyId && (Active == null || a.Active == Active)
            ).ToList();

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = item.Name,
                    Value = item.Id.ToString(),
                    Selected = selectedValue.HasValue && item.Id == selectedValue.Value
                };
            }
        }
        public IEnumerable<SelectListItem> GetSocioForConvenio(int CompanyId, bool? Active, int? ConvenioId)
        {
            var Data = _Cre_SocioRepository.FindBy(a => 
               a.Cat_CompanyId_FK == CompanyId && 
               (Active == null || a.Active == Active)&& 
           (ConvenioId == null || a.Cre_SocioConvenios.Any(b=>b.Cat_Cre_ConvenioId_FK== ConvenioId))
           ).AsNoTracking().ToList();

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }


        public IEnumerable<SelectListItem> GetWorkFlowType(int CompanyId, bool? Active)
        {
            var Data = _Cre_WorkFlowTypeRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).ToList();

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetWorkFlowTypeEvent(int CompanyId, bool? Active)
        {
            var Data = _Cre_WorkFlowTypeEventRepository.FindBy(a => (
               a.Cat_CompanyId_FK == CompanyId) && (Active == null || a.Active == Active)
           ).ToList();

            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetRetailTypeSaleForSoriana(int CompanyId, bool? Active, int? CurrentItem = 0)
        {


            var RetailTypeSale = _RetailTypeSaleRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                   (Active == null || a.Active == Active) &&
                                                                   a.ShowPOS &&
                                                                   (a.IsTheSaleInSoriana == true)
                                                                   )

                                                           .ToList().OrderBy(a => a.Order);

            foreach (var item in RetailTypeSale)
            {


                yield return new SelectListItem
                {
                    Text = item.Name
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == CurrentItem
                };

            }
        }

        public IEnumerable<SelectListItem> GetTemplateCredito(int? CompanyId, bool? Active, int? CurrentItem = 0)
        {


            var Templates = _TemplateCreditoRepository.FindBy(a => (CompanyId == null || a.CompanyId_FK == CompanyId) &&
                                                                   (Active == null || a.Active == Active)) 
                                                           .ToList().OrderBy(a => a.Id);

            foreach (var item in Templates)
            {


                yield return new SelectListItem
                {
                    Text = item.Name
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == CurrentItem
                };

            }
        }

        public IEnumerable<SelectListItem> GetProductosCredito(int? CompanyId, bool? Active, int? CurrentItem = 0)
        {


            var Templates = _CreProductoRepository.FindBy(a => (CompanyId == null || a.CompanyId_FK == CompanyId) &&
                                                                   (Active == null || a.Activo == Active))
                                                           .ToList().OrderBy(a => a.Id);

            foreach (var item in Templates)
            {


                yield return new SelectListItem
                {
                    Text = item.NombreProducto
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = item.Id == CurrentItem
                };

            }
        }


        #endregion

        #region manifiesto
        public IEnumerable<SelectListItem> GetDiscounts(int CompanyId, bool? Active)
        {

            var Discounts = _DiscountsRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId && (Active == null || a.Active == Active));


            foreach (var item in Discounts)
                yield return new SelectListItem { Text = item.Name, Value = item.Id.ToString() };


        }
        public IEnumerable<SelectListItem> GetPlaceShipto()
        {
            yield return new SelectListItem { Text = Resource.BranchOffice, Value = PlaceShipto.BranchOffice.ToString() };
            yield return new SelectListItem { Text = Resource.Warehouse, Value = PlaceShipto.Warehouse.ToString() };
            yield return new SelectListItem { Text = "Cedis", Value = PlaceShipto.Cedis.ToString() };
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
        public IEnumerable<SelectListItem> GetLogisticStatus()
        {
            var HistoricalTypeMovement = _Logistic_Status.GetAll();

            foreach (var item in HistoricalTypeMovement)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} ", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetHistoricalTypeMovement()
        {
            var HistoricalTypeMovement = _HistoricalTypeMovementRepository.GetAll();

            foreach (var item in HistoricalTypeMovement)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    , Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetStatusPPInvoice()
        {
            var PPInvoiceStatus = _PPInvoiceStatusRepository.GetAll().Where(w => w.Id < 100).AsNoTracking().ToList();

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
        public IEnumerable<SelectListItem> GetStatusPPInvoiceAdvance()
        {
            var PPInvoiceStatus = _PPInvoiceStatusRepository.GetAll().Where(w => w.Id >= 100);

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
        public IEnumerable<SelectListItem> GetTypeTaxesinArticle()
        {
            var SaleStatus = _ItemTypeTaxesRepository.GetAll().Where(a => a.Active);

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

        public IEnumerable<SelectListItem> GetCostCenter(int CompanyId, bool? Active)
        {

            var CostCenterData = _CostCenterRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
              (Active == null || a.Active == Active)
          );



            foreach (var item in CostCenterData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCostCenterUser(int CompanyId, bool? Active)
        {

            var CostCenterData = _User.FindBy(a => (Active == null || a.Locked != Active) && a.NoEmployee!=null).OrderBy(o=> o.NoEmployee);

            foreach (var item in CostCenterData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} {2}", item.NoEmployee, item.Name, item.LastName)
                    ,
                    Value = item.Id.ToString()
                };
            }
        } 
        public IEnumerable<SelectListItem> GetFoliosStatus()
        {
            var FolioStatus = _FoliosStatusRepository.GetAll();

            foreach (var item in FolioStatus)
            {
                yield return new SelectListItem
                {
                    Text = item.Name
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetAppoimentStatus(int? Id)
        {
            var AppoimentStatus = _AppoimentStatusRepository.GetAll();

            var filteredItems = Id.HasValue
                ? (Id == 1
                    ? AppoimentStatus.Where(A => A.Id >= 1 && A.Id <= 2)
                    : (Id == 2
                        ? AppoimentStatus.Where(A => A.Id >= 2 && A.Id <= 3)
                        : AppoimentStatus))
                : AppoimentStatus;

            return filteredItems.Select(item => new SelectListItem
            {
                Text = item.Name,
                Value = item.Id.ToString()
            });
        }
        public IEnumerable<SelectListItem> GetTicketByTechnical(int? CityId, int? StatusId, int? UserId)
        {

            var FolioStatus = _FoliosRepository.FindBy(a => (a.SubEstatusId_Fk == 10 || a.SubEstatusId_Fk == 11 || a.SubEstatusId_Fk == 15) &&
          (CityId == null || a.Contract_Series.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CityId_FK == CityId) &&
          a.AssignedTechnicians.Any(x => UserId == null || (x.Technical.User.Id == UserId && x.StatusId_Fk == 2))
              );


            foreach (var item in FolioStatus)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixHelpDesk, item.Folio)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetTransit(bool? Active)
        {
            var Transit = _TransitRepository.FindBy(a =>
             (Active == null || a.Active == Active)
         );



            foreach (var item in Transit)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetGroupDays()
        {
            var groupDays = _GroupDaysRepository.GetAll();

            foreach (var item in groupDays)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} ", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetTypeSales(int CompanyId)
        {
            var CompanyData = _Company.GetSingle(a => a.Id == CompanyId);

            var systemAlteration = CompanyData.CompanySystemAlteration;

            if (systemAlteration.SaleProject)
                yield return new SelectListItem { Text = Resource.Project, Value = ((int)EnumTypeSales.Proyecto).ToString(), Selected = true };

            if (systemAlteration.ExitNote)
                yield return new SelectListItem { Text = Resource.ExitNote, Value = ((int)EnumTypeSales.NotaSalida).ToString(), Selected = true };

            if (systemAlteration.Company.CompanySystemAlteration.Branch)
                yield return new SelectListItem { Text = "POS", Value = (-5).ToString(), Selected = true };

            if (systemAlteration.IsManifiesto)
                yield return new SelectListItem { Text = "Manifiesto", Value = ((int)EnumTypeSales.ManifiestoSalida).ToString(), Selected = true };


            yield return new SelectListItem { Text = Resource.SaleOrder, Value = ((int)EnumTypeSales.PedidoArticulo).ToString(), Selected = (!systemAlteration.ExitNote && !systemAlteration.SaleProject && !systemAlteration.IsManifiesto) };



        }
        public IEnumerable<SelectListItem> GetLanguages()
        {
            yield return new SelectListItem { Text = string.Format("{0} MX", Resource.Spanish), Value = ((int)Languages.esp_mx).ToString()};
            yield return new SelectListItem { Text = string.Format("{0} US", Resource.English), Value = ((int)Languages.en_us).ToString() };
        }
       
        public IEnumerable<SelectListItem> GetSAT_TypeRelation(bool? Active, List<string> GetOnly)
        {
            if (GetOnly == null)
                GetOnly = new List<string>();

            var TypeRelationData = _SAT_TypeRelationRepository.FindBy(a =>(Active == null || a.Active == Active) &&
                                                                        (GetOnly.Count==0 || GetOnly.Contains(a.Code))
                                                                        )
                                                            .AsNoTracking()
                                                            .ToList();

            foreach (var item in TypeRelationData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name),
                    Value = item.Id.ToString()
                };
            }
        }
        #region CartaPorte
        public IEnumerable<SelectListItem> GetPermissionType(bool? Active)
        {
            var PermissionType = _SAT_CPorte_TipoPermisoRepository.FindBy(a => a.Active == (Active == null || a.Active == Active));


            foreach (var item in PermissionType)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetVehicleConfiguration(bool? Active)
        {
            var VehicleConfiguration = _SAT_CPorte_ConfiguracionVehicularRepository.FindBy(a => a.Active == (Active == null || a.Active == Active));


            foreach (var item in VehicleConfiguration)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }


        public IEnumerable<SelectListItem> GetTypesFigure(bool? Active)
        {
            var TiposFigura = _SAT_CPorte_TiposFiguraRepository.FindBy(a => a.Active == (Active == null || a.Active == Active));


            foreach (var item in TiposFigura)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeTrailer(bool? Active)
        {
            var SubTipoRemolques = _SAT_CPorte_SubTipoRemolqueRepository.FindBy(a => a.Active == (Active == null || a.Active == Active));


            foreach (var item in SubTipoRemolques)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                };
            }

        }
        public IEnumerable<SelectListItem> GetCveTransporte(bool? Active)
        {
            var SubTipoRemolques = _SAT_CPorte_CveTransporteRepository.FindBy(a => a.Active == (Active == null || a.Active == Active));


            foreach (var item in SubTipoRemolques)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                    , Selected = string.Equals(item.Code, "01")
                };
            }

        }

        public IEnumerable<SelectListItem> GetPackagingType(bool? Active)
        {
            var PackagingTypes = _SAT_CPorte_TipoEmbalajeRepository.FindBy(a => a.Active == (Active == null || a.Active == Active));


            foreach (var item in PackagingTypes)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                    ,

                };
            }
        }


        public IEnumerable<SelectListItem> GetHazardousWaste(bool? Active)
        {
            var PackagingTypes = _SAT_CPorte_MaterialPeligrosoRepository.FindBy(a => a.Active == (Active == null || a.Active == Active));


            foreach (var item in PackagingTypes)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                    ,

                };
            }
        }

        public IEnumerable<SelectListItem> GetCporteRegimenAduanero(bool? Active, bool? Import, bool? Export)
        {



            var PackagingTypes = _SAT_CPorte_regimenAduaneroRepository.FindBy(a => a.Active == (Active == null || a.Active == Active) &&
           (Import == null || a.Import == Import) &&
           (Export == null || a.Export == Export));


            foreach (var item in PackagingTypes)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                    ,

                };
            }
        }
        public IEnumerable<SelectListItem> GetCPorteDocAduaneros(bool? Active)
        {



            var PackagingTypes = _SAT_CPorte_DocAduanerosRepository.FindBy(a => a.Active == (Active == null || a.Active == Active));


            foreach (var item in PackagingTypes)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                    ,

                };
            }
        }

        public IEnumerable<SelectListItem> GetCPorte_TipoMateria(bool? Active)
        {


            var PackagingTypes = _SAT_CPorte_TipoMateriaRepository.FindBy(a => a.Active == (Active == null || a.Active == Active));


            foreach (var item in PackagingTypes)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Description)
                    ,
                    Value = item.Id.ToString()
                    ,

                };
            }
        }
        #endregion


        public IEnumerable<SelectListItem> GetRetailTypeSale(int CompanyId, bool? Active, bool IsRol_Pos_Retiro, bool IsRol_Pos_Admin_Retiro, bool? SalesWithInSoriana = null, List<int> SpecificTypeSales=null)
        {
            if (SpecificTypeSales == null)
                SpecificTypeSales = new List<int>();

            var RetailTypeSale = _RetailTypeSaleRepository.FindBy(a =>
            a.Cat_CompanyId_FK == CompanyId &&
            (SpecificTypeSales.Count == 0 || SpecificTypeSales.Contains(a.Id)) &&
            (Active == null || a.Active == Active) &&
            a.ShowPOS &&
            (SalesWithInSoriana == null || a.IsTheSaleInSoriana == SalesWithInSoriana.Value) 
            ).AsNoTracking().ToList();


            if (IsRol_Pos_Admin_Retiro && !IsRol_Pos_Retiro)
            {
                // Solo Admin_Retiro solo los que tienen Withdrawal = true
                RetailTypeSale = RetailTypeSale.Where(x => x.Withdrawal).ToList();
            }
            else if (!IsRol_Pos_Admin_Retiro && !IsRol_Pos_Retiro)
            {
                // Ningún rol excluir los que tienen Withdrawal = true
                RetailTypeSale = RetailTypeSale.Where(x => !x.Withdrawal).ToList();
            }
            

            var orderedList = RetailTypeSale.OrderBy(a => a.Order).ToList();

            bool firstItem = true;
            foreach (var item in orderedList)
            {
                yield return new SelectListItem
                {
                    Text = item.Name,
                    Value = item.Id.ToString(),
                    Selected = firstItem
                };

                firstItem = false;
            }
        }

        public IEnumerable<SelectListItem> GetRetailTypeSale2(int CompanyId, bool? Active, bool IsRol_Pos_Retiro, bool IsRol_Pos_Admin_Retiro, bool? SalesWithInSoriana = null, List<int> SpecificTypeSales = null)
        {
            if (SpecificTypeSales == null)
                SpecificTypeSales = new List<int>();

            var RetailTypeSale = _RetailTypeSaleRepository.FindBy(a =>
            a.Cat_CompanyId_FK == CompanyId &&
            (SpecificTypeSales.Count == 0 || SpecificTypeSales.Contains(a.Id)) &&
            (Active == null || a.Active == Active) &&
            a.ShowPOS &&
            (SalesWithInSoriana == null || a.IsTheSaleInSoriana == SalesWithInSoriana.Value)
            ).AsNoTracking().ToList();


            if (IsRol_Pos_Admin_Retiro && !IsRol_Pos_Retiro)
            {
                // Solo Admin_Retiro solo los que tienen Withdrawal = true
                RetailTypeSale = RetailTypeSale.Where(x => x.Withdrawal).ToList();
            }
            else if (!IsRol_Pos_Admin_Retiro && !IsRol_Pos_Retiro)
            {
                // Ningún rol excluir los que tienen Withdrawal = true
                RetailTypeSale = RetailTypeSale.Where(x => !x.Withdrawal).ToList();
            }


            var orderedList = RetailTypeSale.OrderBy(a => a.Order).ToList();

            bool firstItem = true;
            foreach (var item in orderedList)
            {
                yield return new SelectListItem
                {
                    Text = item.Name,
                    Value = item.Id.ToString(),
                    Selected = firstItem
                };

                firstItem = false;
            }
        }

        public IEnumerable<SelectListItem> GetRetailTypeSale(int CompanyId, bool? Active, string SPecificCodes, bool SelectFirtsItem=true)
        {

            var RetailTypeSale = _RetailTypeSaleRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                   (Active == null || a.Active == Active) &&
                                                                   a.ShowPOS &&
                                                                   ( string.IsNullOrEmpty(SPecificCodes) || a.Code == SPecificCodes)
                                                                   )
                                                        .OrderBy(a => a.Order)
                                                        .Select(a => new { a.Name, a.Id })
                                                        .ToList();

            
            foreach (var item in RetailTypeSale)
            {


                yield return new SelectListItem
                {
                    Text = item.Name
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = SelectFirtsItem
                };
                    SelectFirtsItem = false;
            }
        }

        public IEnumerable<SelectListItem> GetRetailTypeSaleSkipCodes(int CompanyId, bool? Active, List<string> SkipCodes)
        {
            if (SkipCodes == null)
                SkipCodes = new List<string>();

            var RetailTypeSale = _RetailTypeSaleRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                   (Active == null || a.Active == Active) &&
                                                                   a.ShowPOS && 
                                                                   (SkipCodes.Count==0 || !SkipCodes.Contains(a.Code))
                                                                   )
                                                        .OrderBy(a => a.Order)
                                                           .ToList();

            bool firtsItem = true;
            foreach (var item in RetailTypeSale)
            {


                yield return new SelectListItem
                {
                    Text = item.Name
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = firtsItem
                };

                if (firtsItem)
                    firtsItem = false;
            }
        }


        public IEnumerable<SelectListItem> GetRetailTypeSaleCodes(int CompanyId, bool? Active, List<string> SkipCodes)
        {
            if (SkipCodes == null)
                SkipCodes = new List<string>();

            var RetailTypeSale = _RetailTypeSaleRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                   (Active == null || a.Active == Active) &&
                                                                   a.ShowPOS &&
                                                                   (SkipCodes.Count == 0 ||  SkipCodes.Contains(a.Code))
                                                                   )
                                                        .OrderBy(a => a.Order)
                                                           .ToList();

            bool firtsItem = true;
            foreach (var item in RetailTypeSale)
            {


                yield return new SelectListItem
                {
                    Text = item.Name
                    ,
                    Value = item.Id.ToString()
                    ,
                    Selected = firtsItem
                };

                if (firtsItem)
                    firtsItem = false;
            }
        }
        public IEnumerable<SelectListItem> GetRetailPaymentMethod(int CompanyId, bool? Active, bool WithOutCode = true)
        {

            var RetailTypeSale = _RetailPaymentMethodRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                   (Active == null || a.Active == Active))
                                                                .AsNoTracking()
                                                                .ToList();



            //bool firtsItem = true;
            foreach (var item in RetailTypeSale)
            {



                yield return new SelectListItem
                {
                    Text = WithOutCode ? item.Name : string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Disabled = (item.Code == "CREDITO")
                    //Selected = firtsItem
                };

                //if (firtsItem)
                //    firtsItem = false;
            }
        }

        public IEnumerable<SelectListItem> GetRetailPaymentMethodBC(int CompanyId, bool? Active, bool WithOutCode = true)
        {

            var RetailTypeSale = _RetailPaymentMethodRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                   (Active == null || a.Active == Active)
                                                                   && (a.Code == "EFVO" || a.Code == "TD" || a.Code == "TC" || a.Code == "DOLARES" || a.Code == "TB"
                                                                   || a.Code == "TRANS" || a.Code == "CLUB_PAGO"))
                                                                   .AsNoTracking()
                                                                .ToList();



            //bool firtsItem = true;
            foreach (var item in RetailTypeSale)
            {



                yield return new SelectListItem
                {
                    Text = WithOutCode ? item.Name : string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                    ,
                    Disabled = (item.Code == "CREDITO")
                    //Selected = firtsItem
                };

                //if (firtsItem)
                //    firtsItem = false;
            }
        }
        public IEnumerable<SelectListItem> GetRetailTypeFiles(int CompanyId, bool? Active)
        {

            var RetailTypeSale = _RetailTypeFilesRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                                   (Active == null || a.Active == Active))
                                                                  .AsNoTracking()
                                                                .ToList();



            //bool firtsItem = true;
            foreach (var item in RetailTypeSale)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()

                };
            }
        }


        public IEnumerable<SelectListItem> GetCreArticle(bool Active)
        {
            foreach (var item in _CreArticuloRepository.FindBy(a => a.Activo == Active))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Codigo, item.Modelo)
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
                && !a.INC_PO
               && (Active == null || a.Active == Active)
               && (Used == null || a.Used == Used)
               && (Months == null || a.Modified_Date >= DbFunctions.AddMonths(DateSelect, -Months.Value))
           ).AsNoTracking().ToList();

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
                else {
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0}", item.Folio)
                        ,
                        Value = item.Id.ToString()
                    };
                }

            }
        }

        public IEnumerable<SelectListItem> Get_PO_INC(int CompanyId, bool? Active, bool? Used, int? Months = null)
        {
            DateTime DateSelect = DateTime.Now;
            //if (Months != null)
            //   DateSelect= DateSelect.AddMonths(-Months.Value);

            var purchaseOrdersExterneal = _PurchaseOrderExternalRepository.FindBy(a =>
                a.Cat_CompanyId_FK == CompanyId
                && a.INC_PO
               && (Active == null || a.Active == Active)
               && (Used == null || a.Used == Used)

               && (Months == null || a.Modified_Date >= DbFunctions.AddMonths(DateSelect, -Months.Value))
           ).AsNoTracking().ToList();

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
                                Text = string.Format("{0}{1}", PO.Company.CompanyStartFolio.PrefixINCPO, PO.Folio)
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
                        Text = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixINCPO, item.Folio)
                        ,
                        Value = item.Id.ToString()
                    };
                }

            }
        }

        public IEnumerable<SelectListItem> GetPOLogistic(int CompanyId, bool in_use)
        {
            DateTime DateSelect = DateTime.Now;

            if (!in_use)
            {
                var purchaseOrdersExterneal = _PurchaseOrderRepository.FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                   && a.Sys_PurchaseStatusId_FK == 24
                   && a.Received != true
                   && ((a.ArticleService == true) || (a.ArticleService == false && (a.Cat_TypeInvoiceId_FK == 3 || a.Cat_TypeInvoiceId_FK == 10)))
                   && (a.Logistic.Count == 0 || a.Logistic.Any(a2 => a2.Sys_StatusId_FK == 5)));

                foreach (var item in purchaseOrdersExterneal)
                {
                    string AA = item.Provider_CB == null ? "" : item.Provider_CB.Name;
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Folio, AA)
                                ,
                        Value = item.Id.ToString()
                    };

                }
            }
            else
            {
                var purchaseOrdersExterneal = _PurchaseOrderRepository.FindBy(a =>
                    a.Cat_CompanyId_FK == CompanyId
                   && a.Sys_PurchaseStatusId_FK == 24
                   && ((a.ArticleService == true) || (a.ArticleService == false && (a.Cat_TypeInvoiceId_FK == 3 || a.Cat_TypeInvoiceId_FK == 10)))
                   && a.Logistic.Count == 1);

                foreach (var item in purchaseOrdersExterneal)
                {
                    string AA = item.Provider_CB == null ? "" : item.Provider_CB.Name;
                    yield return new SelectListItem
                    {
                        Text = string.Format("{0} | {1}", item.Folio, AA)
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
            Deregister.Add(14);
            //Deregister.Add(4);
            //Deregister.Add(5);
            //Deregister.Add(6);
            //Deregister.Add(7);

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

        
        public IEnumerable<SelectListItem> GetTypeDeregister()
        {
            foreach (var item in _TypeOfAssetDisposalRepository.GetAll().Where(w =>
             w.Active))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetCargoShip(int CompanyId, bool? Active, bool? Type)
        {
            foreach (var item in _CargoShipRepository.GetAll().Where(w => w.Cat_CompanyId_FK == CompanyId &&
                                                w.Active == Active && w.TypeTransport == Type))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeFile(int CompanyId, bool? Active)
        {
            foreach (var item in _TypeFileRepository.GetAll().Where(w =>
            w.Cat_CompanyId_FK == CompanyId &&
            w.Active == Active))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeLogistic()
        {
            foreach (var item in _TypeLogisticRepository.GetAll())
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

        #region Service
        public IEnumerable<SelectListItem> GetWarehouseItemForLot(int WarehouseId)
        {
            var WarehouseItem = _WarehouseItemsForLotRepository
                .FindBy(a =>
                    a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId
                     &&
                     (
                            (a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                            || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                            || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                        )
                        &&

                        a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                //&& a.Warehouse_Lot.WarehouseItem.Article.Serialized == true)
                );
            foreach (var item in WarehouseItem.OrderBy(x => x.NoSerie))
            {
                //var LotItemParent = GetLotItemParent(item);
                //var noSerie = LotItemParent.ReceptionItem.Any() ? LotItemParent.ReceptionItem.FirstOrDefault().NoSerialized : LotItemParent.NoSerie;

                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2}", item.NoSerie, item.Warehouse_Lot.WarehouseItem.Article.Code, item.Warehouse_Lot.WarehouseItem.Article.Name),
                    Value = item.Id.ToString()
                };
            }

        }

        public IEnumerable<SelectListItem> GetTechnicalForOffice(int? OfficeId, int CompanyId)
        {
            var Technical = _TechnicalRepository.FindBy(a => (
               OfficeId == null || a.ServieOfficeId_FK == OfficeId) && (a.CompanyId_FK == CompanyId)
            );

            foreach (var item in Technical)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} {1}", item.User.Name, item.User.LastName),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetServicesOffice(int CompanyId, bool? Active, bool? IsBreathalyser)
        {
            //var serviceOffice = _ServiceOfficeRepository.GetAll();
            var serviceOffice = _ServiceOfficeRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
              (Active == null || a.Active == Active) && (IsBreathalyser == null || a.ItsABreathalyzererty == IsBreathalyser));

            foreach (var item in serviceOffice)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetFolio(int? Id, int? user)
        {

            //var technicians = _AssignedTechniciansRepository
            //.FindBy(x => x.FolioId_Fk == Id)
            //.Select(at => at.Technical) // Select the Technical instances
            //.ToList(); // Convert to a list


            var folio = _FoliosRepository.GetSingle(a => a.Id == Id);
            // var tecnicos = _AssignedTechniciansRepository.FindBy(x => x.FolioId_Fk == Id).Select()
            //var technicalAssigned = _AssignedTechniciansRepository.FindBy(x => x.FolioId_Fk==Id && x.TechnicalId_Fk=technicians.Any(c=>c.UserId_Fk) );
            //&& x.Technical.UserId_Fk == user

            //var Items = _FoliosRepository.GetAll();


            var technicians = _AssignedTechniciansRepository
            .FindBy(x => x.FolioId_Fk == Id)
            .Select(at => at.Technical)
            .ToList();

            var userIdsOfTechnicians = technicians.Select(t => t.UserId_Fk).ToList();

            var technicalAssigned = _AssignedTechniciansRepository
                .FindBy(x =>
                //x.FolioId_Fk == Id && 
                userIdsOfTechnicians.Contains(x.Technical.UserId_Fk))
                .ToList();

            foreach (var item in technicalAssigned)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0:D6} | {1} | {2}", item.Folios.Id, item.Folios.Contract_Series.Contract.Customer.Name, item.Folios.Contract_Series.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.FullAddres)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        //public IEnumerable<SelectListItem> GetSerial(int? CompanyId)
        //{
        //    var Serial = _ContractbySerialRepository.FindBy(a =>
        //        (CompanyId == null || a.Companyd_FK == CompanyId)
        //    ).Select(a => new { a.Contract_Series, a.Contract_Series. }).Distinct();

        //    var distinctSerials = Serial.GroupBy(a => a.NoSerie).Select(g => g.FirstOrDefault());

        //    foreach (var item in distinctSerials)
        //    {
        //        yield return new SelectListItem
        //        {
        //            Text = string.Format("{0}", item.NoSerie),
        //            Value = item.WarehouseLotItemId_FK.ToString()
        //        };
        //    }
        //}

        public IEnumerable<SelectListItem> GetAppoimentStatus()
        {
            foreach (var item in _AppoimentStatusRepository.GetAll().OrderBy(a => a.Name))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }


        public IEnumerable<SelectListItem> GetOrderSale(int CompanyId, int? CustomerId, int? StatusId)
        {
            var SO = _SaleRepository.FindBy(a => (
               CustomerId == null || a.Cat_CustomerId_FK == CustomerId) && (StatusId == null || a.SA_StatusId_FK == StatusId) && (a.Cat_CompanyId_FK == CompanyId)
            );

            foreach (var item in SO)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} {1}", item.Company.CompanyStartFolio.PrefixSale, item.Folio),
                    Value = item.Id.ToString()
                };
            }
        }


        #endregion


        #region ANP

        public IEnumerable<SelectListItem> GetSamples()
        {
            foreach (var item in _SampleApplicationRepository.FindBy(x => (x.TypeRequestId_FK == 1 || x.TypeRequestId_FK == 2) && x.StatusId_FK == 10))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2} | {3}", item.Folio, item.FolioRelease, item.RequestQuotation.Id, item.RequestQuotation.ProductName)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetTypeDocumentApproval(int CompanyId, bool? Active)
        {
            //var serviceOffice = _ServiceOfficeRepository.GetAll();
            var serviceOffice = _TypeDocumentApprovalRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
              (Active == null || a.Active == Active));

            foreach (var item in serviceOffice)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1}", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }


        public IEnumerable<SelectListItem> GetStatusANP()
        {
            foreach (var item in _ANPStatusRepository.GetAll())
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }



        public IEnumerable<SelectListItem> GetDepartamentReturnANP(int Status)
        {
            //4=calidad, 6=Ingenieria, 8=Production, 10 proceso
            switch (Status)
            {
                case 4:
                    yield return new SelectListItem { Text = Resource.Planning, Value = "2" };
                    break;
                case 6:
                    yield return new SelectListItem { Text = Resource.Planning, Value = "2" };
                    yield return new SelectListItem { Text = Resource.Quality, Value = "4" };
                    break;
                case 8:
                    yield return new SelectListItem { Text = Resource.Planning, Value = "2" };
                    yield return new SelectListItem { Text = Resource.Quality, Value = "4" };
                    yield return new SelectListItem { Text = Resource.Engineering, Value = "6" };
                    break;
                case 10:
                    yield return new SelectListItem { Text = Resource.Planning, Value = "2" };
                    yield return new SelectListItem { Text = Resource.Quality, Value = "4" };
                    yield return new SelectListItem { Text = Resource.Engineering, Value = "6" };
                    yield return new SelectListItem { Text = Resource.Production, Value = "8" };
                    break;

            }
        }

        public IEnumerable<SelectListItem> GetTypeMassTransfer(bool? Active)
        {
            foreach (var item in _TypeMassTransferRepository.GetAll().Where(w => w.Active == Active))
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetSellersByBranch(int? CompanyId, bool? Active, int? BranchId)
        {

            //unicamente vendedores pos
            var BranchData = _User.FindBy(a => (BranchId == null || a.WHS_WarehouseId_FK == BranchId) &&
                                                                    !a.Locked && a.UserRole.Any(x => x.Role.Name == "POS_Vendedor")
                                                                    );


            foreach (var item in BranchData)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}", item.FullName),
                    Value = item.Id.ToString()
                };
            }
        }

        public IEnumerable<SelectListItem> GetFiscalAddress(int CompanyId, bool? Active)
        {

            
            var Data = _FiscalAddressRepository.FindBy(a => a.Cat_CompanyId_FK== CompanyId && a.Active== Active);


            foreach (var item in Data)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0}-{1}", item.RFC,item.LegalName),
                    Value = item.Id.ToString()
                };
            }
        }



        

        #endregion

        #region Vales 
        public IEnumerable<SelectListItem> GetValeApplyTo()
        {
            yield return new SelectListItem
            {
                Text = Resource.PurchaseOrder,
                Value = ValeApplyTo.PurchaseOrder.ToString()
            };

            yield return new SelectListItem
            {
                Text = Resource.SaleOrder,
                Value = ValeApplyTo.SaleOrder.ToString()
            };

            yield return new SelectListItem
            {
                Text = Resource.None,
                Value = ValeApplyTo.None.ToString()
            };
        }

        public IEnumerable<SelectListItem> GetVales(int CompanyId, StatusVale Status, ValeApplyTo ApplyTo)
        {



            var LstVales = _Vales.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                      a.ApplyTo == ApplyTo &&
                                                      a.Status == Status
                                                      )

                                          .AsNoTracking()
                                          .ToList();






            bool selected = LstVales.Count() == 1;

            foreach (var item in LstVales)
            {
                string ProviderCustomer = "", CodeOp="";

                

                    switch(item.ApplyTo)
                    {
                        case ValeApplyTo.PurchaseOrder:
                        ProviderCustomer = string.Format("{0}-{1}", item.PurchaseOrder.Provider.Code, item.PurchaseOrder.Provider.Name);
                        CodeOp = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixPurchaseOrder, item.PurchaseOrder.Folio);
                        break;
                    case ValeApplyTo.SaleOrder:
                        ProviderCustomer = string.Format("{0}-{1}", item.PickingList.Sale.Customer.Code, item.PickingList.Sale.Customer.Name);
                        CodeOp = string.Format("{0}{1}", item.Company.CompanyStartFolio.PrefixPickingList, item.PickingList.Folio);
                        break;
                        
                    }

                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1:C2} | {2} | {3}", 
                                         item.Folio.ToString("D4"),
                                         item.Ammount,
                                         CodeOp,
                                         ProviderCustomer
                                         )
                    ,
                    Value = item.Id.ToString(),
                    Selected = selected
                };
            }
        }
        public IEnumerable<SelectListItem> GetVales(int CompanyId, StatusVale Status, int? ProviderOrCustomerId, ValeApplyTo ApplyTo)
        {

            List<Vales> LstVales = new List<Vales>();

            switch(ApplyTo)
            {
                case ValeApplyTo.PurchaseOrder:
                    LstVales = _Vales.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                    a.ApplyTo == ValeApplyTo.PurchaseOrder &&
                                                    a.Status == Status &&
                                                    (ProviderOrCustomerId == null || a.PurchaseOrder.Cat_ProviderId_FK == ProviderOrCustomerId))
                                        .AsNoTracking()
                                        .ToList();
                        break;
                case ValeApplyTo.SaleOrder:
                    LstVales = _Vales.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                  a.ApplyTo==ValeApplyTo.SaleOrder &&
                                                  a.Status == Status &&
                                                   (ProviderOrCustomerId == null || a.PickingList.Sale.Cat_CustomerId_FK == ProviderOrCustomerId))
                                        .AsNoTracking()
                                        .ToList();
                    break;
                case ValeApplyTo.None:
                    LstVales = _Vales.FindBy(a => a.Cat_CompanyId_FK == CompanyId &&
                                                  a.ApplyTo == ValeApplyTo.None &&
                                                  a.Status == Status )
                                        .AsNoTracking()
                                        .ToList();
                    break;

            }






            bool selected = LstVales.Count() == 1;

            foreach (var item in LstVales)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} | {1} | {2:C2} ", item.Folio.ToString("D4"),
                    item.PurchaseOrder!=null?( item.Company.CompanyStartFolio.PrefixPurchaseOrder+item.PurchaseOrder.Folio):"" +
                    item.PickingList != null ? (item.Company.CompanyStartFolio.PrefixPickingList + item.PickingList.Folio) : "", item.Ammount)
                    ,
                    Value = item.Id.ToString(),
                    Selected=selected
                };
            }
        }
        #endregion
        #region Trav_Expense 
        public IEnumerable<SelectListItem> GetTravCard(int companyId, bool? Active)
        {
            var Card = _Trav_Card.GetAll().Where(w=> w.Cat_CompanyId_FK == companyId && (Active == null || w.Active== Active));

            foreach (var item in Card)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} - {1} ", item.NoAccount,item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        public IEnumerable<SelectListItem> GetTravExpenses(int companyId, bool? Active, ITNS.ERP.Model.System.enums.TravelExP.TypeDep Dep)
        {
            var Card = _Trav_TypeExpense.GetAll().Where(w => w.Cat_CompanyId_FK == companyId 
            && (Active == null || w.Active == Active)
            && w.TypeDep == Dep
            );

            foreach (var item in Card)
            {
                yield return new SelectListItem
                {
                    Text = string.Format("{0} - {1} ", item.Code, item.Name)
                    ,
                    Value = item.Id.ToString()
                };
            }
        }
        #endregion
    }

    #endregion
}