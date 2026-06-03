using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics.SymbolStore;
using ITNS.ERP.Model; 

namespace ITNS.ERP.Model
{
    public class Article : CommonTableTrackingWithId
    {
        public Article()
        {
            this.ArticlePrice = new HashSet<ArticlePrice>();
            this.WarehouseItem = new HashSet<WarehouseItem>();
            this.RequisitionItem = new HashSet<RequisitionItem>();
            this.SaleItem = new HashSet<SaleItem>();
            this.ArticleProviderAgreement = new HashSet<ArticleProviderAgreement>();
            this.ArticleProductSpecification = new HashSet<ArticleProductSpecification>();
            this.PurchaseOrderItem = new HashSet<PurchaseOrderItem>();
            this.ProductionDataArticle = new HashSet<ProductionDataArticle>();
            this.ProductionData_HistoryArticle = new HashSet<ProductionData_HistoryArticle>();
            this.ProductionData = new HashSet<ProductionData>();
            this.PlanningMaterial = new HashSet<PlanningMaterial>();
            this.DocumentWarehouseItem = new HashSet<DocumentWarehouseItem>();
            this.CFDI_InvoiceItem = new HashSet<CFDI_InvoiceItem>();
            this.PPInvoice_ReturnItem = new HashSet<PPInvoice_ReturnItem>();
            this.RQ_PurchasesItems = new HashSet<RequestQuotationPurchasesItems>();
            this.Consolidated = new HashSet<Consolidated>();
            this.SampleApplicationMaterial = new HashSet<SampleApplicationMaterial>();
            this.SummaryClosedContracts = new HashSet<SummaryClosedContracts>();
            this.Assets = new HashSet<Assets>();
            this.ArticleImage = new HashSet<ArticleImage>();
            this.TransformationMaterialItem = new HashSet<TransformationMaterialItem>();
            this.Sale_ProjectGroupItem = new HashSet<Sale_ProjectConceptItem>();
            this.ArticleExtraField = new HashSet<ArticleExtraField>();
            this.WarehousePOItem_Historical = new HashSet<WarehousePOItem_Historical>();
            this.ArticleTaxes = new HashSet<ArticleTaxes>();
            this.PPInvoiceWAR = new HashSet<PPInvoiceWAR>();
            this.ParentArticleComponent = new HashSet<ArticleComponent>();
            this.SoonArticleComponent = new HashSet<ArticleComponent>();
            this.PickingListItem = new HashSet<PickingListItem>();
            this.ArticleSellerCenter = new HashSet<ArticleSellerCenter>();
            this.ArticleSellerCenter_Gift = new HashSet<ArticleSellerCenter>();
            this.ProviderItems = new HashSet<ProviderItems>();
            this.Label_Info = new HashSet<Label_Info>();
            this.Label_ArtIcon = new HashSet<Label_ArtIcon>();
            this.Kpi_ExpenseArt = new HashSet<Kpi_ExpenseArt>();
            this.ANP_Materials = new HashSet<ANP_Materials>();
            this.RetailTypeSaleSpecificItems = new HashSet<RetailTypeSaleSpecificItems>();
            this.SA_POSItems = new HashSet<SA_POSItems>();
            this.POSItems_Denied = new HashSet<POSItems_Denied>();
            this.PriceListItems = new HashSet<PriceListItems>();
            this.MassTransferItemSol = new HashSet<MassTransferItemSol>();
            this.Group_SpecialOfferItems = new HashSet<Group_SpecialOfferItems>();
            this.RetailTypeSale = new HashSet<RetailTypeSale>();
            this.ReceptionItemManifiesto = new HashSet<ReceptionItemManifiesto>();
            this.SA_POSPayJoyBalanceItems = new HashSet<SA_POSPayJoyBalanceItems>();
            this.PickingListItemManifiesto = new HashSet<PickingListItemManifiesto>();
            this.ConvertProductClearanceOrigin = new HashSet<ConvertProductClearance>();
            this.ConvertProductClearanceDestination = new HashSet<ConvertProductClearance>();
            this.PriceList_Log = new HashSet<PriceList_Log>();
            this.RetailTypeSale_Fee = new HashSet<RetailTypeSale>();
            this.Retail_Article_PayjoyModel = new HashSet<Retail_Article_PayjoyModel>();
            this.ArticleFile = new HashSet<ArticleFile>();
            this.UnitOfMeasureConversionByItem = new HashSet<UnitOfMeasureConversionByItem>();
            this.DetalleVentaFacturacion = new HashSet<CreFacturacionDetalleVenta>();
            this.ItemBarcodes = new HashSet<ItemBarcodes>();
            this.SA_POSLessPagoBalanceItems = new HashSet<SA_POSLessPagoBalanceItems>();
        }

        public int Cat_CompanyId_FK { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameUS { get; set; }
        public string Description { get; set; }
        public string DescriptionUS { get; set; }
        public decimal AverageCost { get; set; }
        public decimal OCCost { get; set; }
        public bool Active { get; set; }
         
        public bool Lot { get; set; }
        public bool Serialized { get; set; }
        public bool Expire { get; set; }
        public bool Inventory { get; set; }
        public bool IsAsset { get; set; }
        public bool Gift { get; set; }
        public bool LotProvider { get; set; }
        public bool Packaging { get; set; }

        public int Cat_UnitOfMeasureId_FK { get; set; }
        public int Cat_TypeId_FK { get; set; }
        public int Cat_ClassId_FK { get; set; }
        public int Cat_SubgroupId_FK { get; set; }
        public int? Cat_ThirdGroupId_FK { get; set; }

        public int? Cat_AccountId_FK { get; set; }

        public string SAT_ProdServ_Key { get; set; }
        public string SAT_ProdServ_KeyDescription { get; set; }

        public bool SafetyStock { get; set; }
        public decimal? SafetyStock_Value { get; set; }

        //ComercioExterior
        public string TariffFraction { get; set; }
        public string Brand { get; set; }
        public int? SAT_CustomsUnitOfMeasureId_FK { get; set; }
        public decimal? StandardMeasurement { get; set; }
        public int? NumberDays { get; set; }
        public int? Cat_BrandId_FK { get; set; }
        public int? Sys_TypeTaxeId_FK { get; set; }
        public string UPC { get; set; }

        public bool? HazardousMaterial { get; set; }
        public int? Sys_SAT_CPorte_HazardousMaterialId_FK { get; set; }
        public int? Sys_SAT_CPorte_PackagingTypeId_FK { get; set; }

        public int? ArtForBox { get; set; }
        public decimal? Volume { get; set; }
        public decimal? Weight { get; set; }
        public string ConditionWarehouse { get; set; }

        public int? Cat_Classification_1Id_FK { get; set; }
        public int? Cat_Classification_2Id_FK { get; set; }
        public int? Cat_Classification_3Id_FK { get; set; }
        public int? Cat_Classification_4Id_FK { get; set; }
        public int? Cat_Classification_5Id_FK { get; set; }
        public int? Cat_Classification_6Id_FK { get; set; }
        public int? Cat_Classification_7Id_FK { get; set; }
        public int? Cat_Classification_8Id_FK { get; set; }
        public int? Cat_Classification_9Id_FK { get; set; }
        public int? Cat_Classification_10Id_FK { get; set; }
        public int? Cat_Classification_11Id_FK { get; set; }
        public int? Cat_Classification_12Id_FK { get; set; }
        public int? Cat_Classification_13Id_FK { get; set; }
        public int? Cat_Classification_14Id_FK { get; set; }
        public int? Cat_Classification_15Id_FK { get; set; }
        public int? Sys_TypeCount_Id_FK { get; set; }

        public string GetFullName_POS { get { return string.Format("{0}-{1}-{2}-{3}-{4}", this.Code,this.Name, this.Classification_2?.Name, this.Description,this.Cat_Brand?.Name); } }


        public string GetFullName_POSAnalisis { get { return string.Format("{0}-{1}-{2}-{3}", this.Name,  this.Classification_2?.Name, this.Description, this.Cat_Brand?.Name); } }
        public int? Cat_CreArticuloId_Fk { get; set; }
        public int? ExpirationDays { get; set; }
        public ITNS.ERP.Model.System.enums.Catalogs.StandarLabels? StandarLabels { get; set; }
        public virtual Company Company { get; set; }
        public virtual UnitOfMeasure UnitOfMeasure { get; set; }
        public virtual Type Type { get; set; }
        public virtual Class Class { get; set; }
        public virtual SubGroup SubGroup { get; set; }
        public virtual ThirdGroup ThirdGroup { get; set; }
        public virtual Account Account { get; set; }

        public virtual Classification_1 Classification_1 { get; set; }
        public virtual Classification_2 Classification_2 { get; set; }
        public virtual Classification_3 Classification_3 { get; set; }
        public virtual Classification_4 Classification_4 { get; set; }
        public virtual Classification_5 Classification_5 { get; set; }
        public virtual Classification_6 Classification_6 { get; set; }
        public virtual Classification_7 Classification_7 { get; set; }
        public virtual Classification_8 Classification_8 { get; set; }
        public virtual Classification_9 Classification_9 { get; set; }
        public virtual Classification_10 Classification_10 { get; set; }
        public virtual Classification_11 Classification_11 { get; set; }
        public virtual Classification_12 Classification_12 { get; set; }
        public virtual Classification_13 Classification_13 { get; set; }
        public virtual Classification_14 Classification_14 { get; set; }
        public virtual Classification_15 Classification_15 { get; set; }
        public virtual TypeCount TypeCount { get; set; }
        public virtual SAT_CPorte_MaterialPeligroso SAT_CPorte_MaterialPeligroso { get; set; }
        public virtual SAT_CPorte_TipoEmbalaje SAT_CPorte_TipoEmbalaje { get; set; }
        public virtual CreArticulo CreArticulo { get; set; }

        public virtual ICollection<ArticlePrice> ArticlePrice { get; set; }
        public virtual ICollection<ArticleProviderAgreement> ArticleProviderAgreement { get; set; }
        public virtual ICollection<WarehouseItem> WarehouseItem { get; set; }
        public virtual ICollection<ArticleTypeProduct> ArticleTypeProduct { get; set; }
        public virtual ICollection<ArticleProductSpecification> ArticleProductSpecification { get; set; }
        public virtual ICollection<RequisitionItem> RequisitionItem { get; set; }
        public virtual ICollection<SaleItem> SaleItem { get; set; }
        public virtual ICollection<PurchaseOrderItem> PurchaseOrderItem { get; set; }
        public virtual ICollection<ProductionDataArticle> ProductionDataArticle { get; set; }
        public virtual ICollection<ProductionData_HistoryArticle> ProductionData_HistoryArticle { get; set; }
        public virtual ICollection<ProductionData> ProductionData { get; set; }
        public virtual ICollection<PlanningMaterial> PlanningMaterial { get; set; }
        public virtual ICollection<DocumentWarehouseItem> DocumentWarehouseItem { get; set; }
        public virtual ICollection<CFDI_InvoiceItem> CFDI_InvoiceItem { get; set; }
        public virtual ICollection<PPInvoice_ReturnItem> PPInvoice_ReturnItem { get; set; }
        public virtual ICollection<RequestQuotationPurchasesItems> RQ_PurchasesItems { get; set; }
        public virtual ICollection<Consolidated> Consolidated { get; set; }
        public virtual ICollection<SampleApplicationMaterial> SampleApplicationMaterial { get; set; }
        public virtual SAT_CustomsUnitMeasurement SAT_CustomsUnitMeasurement { get; set; }
        public virtual ICollection<SummaryClosedContracts> SummaryClosedContracts { get; set; }
        public virtual ICollection<Assets> Assets { get; set; }
        public virtual Brand Cat_Brand { get; set; }
        public virtual ICollection<ArticleImage> ArticleImage { get; set; }
        public virtual ICollection<TransformationMaterialItem> TransformationMaterialItem { get; set; }
        public virtual ICollection<Sale_ProjectConceptItem> Sale_ProjectGroupItem { get; set; }
        public virtual ICollection<ArticleExtraField> ArticleExtraField { get; set; }
        public virtual ICollection<WarehousePOItem_Historical> WarehousePOItem_Historical { get; set; }
        public virtual ICollection<ArticleTaxes> ArticleTaxes { get; set; }
        public virtual ItemTypeTaxes ItemTypeTaxes { get; set; } 
        public virtual ICollection<PPInvoiceWAR> PPInvoiceWAR { get; set; }
        public virtual ICollection<ArticleComponent> ParentArticleComponent { get; set; }
        public virtual ICollection<ArticleComponent> SoonArticleComponent { get; set; }
        public virtual ICollection<PickingListItem> PickingListItem { get; set; }
        public virtual ICollection<ArticleSellerCenter> ArticleSellerCenter { get; set; }
        public virtual ICollection<ArticleSellerCenter> ArticleSellerCenter_Gift { get; set; }
        public virtual ICollection<ProviderItems> ProviderItems { get; set; }
        public virtual ICollection<Label_Info> Label_Info { get; set; }
        public virtual ICollection<Label_ArtIcon> Label_ArtIcon { get; set; }
        public virtual ICollection<Kpi_ExpenseArt> Kpi_ExpenseArt { get; set; }
        public virtual ICollection<ANP_Materials> ANP_Materials { get; set; }
       public virtual ICollection<RetailTypeSaleSpecificItems> RetailTypeSaleSpecificItems { get; set; }
        public virtual ICollection<SA_POSItems> SA_POSItems { get; set; }
        public virtual ICollection<POSItems_Denied> POSItems_Denied { get; set; }
        public virtual ICollection<PriceListItems> PriceListItems { get; set; }
        public virtual ICollection<MassTransferItemSol> MassTransferItemSol { get; set; }
        public virtual ICollection<Group_SpecialOfferItems> Group_SpecialOfferItems { get; set; }
        public virtual ICollection<RetailTypeSale> RetailTypeSale { get; set; }
        public virtual ICollection<ReceptionItemManifiesto> ReceptionItemManifiesto { get; set; }
        public virtual ICollection<SA_POSPayJoyBalanceItems> SA_POSPayJoyBalanceItems { get; set; }
        public virtual ICollection<PickingListItemManifiesto> PickingListItemManifiesto { get; set; }
        public virtual ICollection<ConvertProductClearance> ConvertProductClearanceOrigin { get; set; }
        public virtual ICollection<ConvertProductClearance> ConvertProductClearanceDestination { get; set; }
        public virtual ICollection<PriceList_Log> PriceList_Log { get; set; }
        public virtual ICollection<Retail_Article_PayjoyModel> Retail_Article_PayjoyModel { get; set; }
        public virtual ICollection<RetailTypeSale> RetailTypeSale_Fee { get; set; }
        public virtual ICollection<ArticleFile> ArticleFile { get; set; }
        public virtual ICollection<UnitOfMeasureConversionByItem> UnitOfMeasureConversionByItem { get; set; }

        public virtual ICollection<CreFacturacionDetalleVenta> DetalleVentaFacturacion { get; set; }
        public virtual ICollection<ItemBarcodes> ItemBarcodes { get; set; }
        public ICollection<SA_POSLessPagoBalanceItems> SA_POSLessPagoBalanceItems { get; set; }
    }
}
