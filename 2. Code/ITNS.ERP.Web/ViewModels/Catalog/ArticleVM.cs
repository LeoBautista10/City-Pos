using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Validations.Catalog;
using ITNS.ERP.Web.ViewModels.Production.ProductionData;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using static ITNS.ERP.Web.Helpers.Utilities;

namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class ArticleVM : IValidatableObject
    {
        public int? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameUS { get; set; }
        public string Description { get; set; }
        public string DescriptionUS { get; set; }
        public decimal? AverageCost { get; set; }
        public decimal? OCCost { get; set; }
        public bool Active { get; set; }

        public bool? Lot { get; set; }
        public bool? Serialized { get; set; }
        public bool? Expire { get; set; }
        public bool? Inventory { get; set; }
        public bool? IsAsset { get; set; }
        public bool Gift { get; set; }
        public bool LotProvider { get; set; }
        public bool Packaging { get; set; }


        public string SAT_ProdServ_Key { get; set; }
        public string SAT_ProdServ_KeyDescription { get; set; }


        public int? UnitOfMeasureId { get; set; }
        public string UnitOfMeasure { get; set; }
        public int? TypeId { get; set; }
        public string Type { get; set; }
        public int? ClassId { get; set; }
        public string Class { get; set; }
        public int? GroupId { get; set; }
        public string Group { get; set; }
        public int? SubgroupId { get; set; }
        public int? ThirdgroupId { get; set; }
        public int? AccountId { get; set; }
        public string Subgroup { get; set; }
        public string Group3 { get; set; }
        public int? TypeProduct { get; set; }
        public string TypeProducts { get; set; }
        public IEnumerable<int> WarehouseIds { get; set; }
        public IEnumerable<int> ProductSpecificationIds { get; set; }
        public IEnumerable<int> ValueTaxesIds { get; set; }
        public List<ArticleAgreementVM> AgreementItem { get; set; }
        public List<ArticlePriceVM> PriceItem { get; set; }
        public int? Index { get; set; }//Used in CI Article

        //ComercioExterior
        public string TariffFraction { get; set; }
        public string Brand { get; set; }
        public int? SAT_CustomsUnitOfMeasureId { get; set; }
        public decimal? StandardMeasurement { get; set; }
        public int? NumberDays { get; set; }
        public int? BrandId { get; set; }
        public List<ArticleImageVM> Lst_ArticleImage { get; set; }
        public string PathFiles { get; set; }

        public bool SafetyStock { get; set; }
        public decimal? SafetyStock_Value { get; set; }
        public string JsonExtraField { get; set; }
        public bool Sys_ManageSellercenter { get; set; }
        public List<ComponentArticleVM> Article { get; set; }
        public List<ExtraFieldVM> ExtraField { get; set; }
        public List<ArticleSellerCenterVM> ItemSellerCenter { get; set; }
        public int? Sys_TypeTaxeId { get; set; }
        public string UPC { get; set; }//Codigo de barras

        public int HazardousMaterial { get; set; }//0,1,2=0 false, 1=true, 2=no definido
        public int? Sys_SAT_CPorte_HazardousMaterialId { get; set; }
        public int? Sys_SAT_CPorte_PackagingTypeId { get; set; }

        public int? ArtForBox { get; set; }
        public decimal? Volume { get; set; }
        public decimal? Weight { get; set; }
        public string ConditionWarehouse { get; set; }
        public int? Classification_1 { get; set; }
        public int? Classification_2 { get; set; }
        public int? Classification_3 { get; set; }
        public int? Classification_4 { get; set; }
        public int? Classification_5 { get; set; }
        public int? TypeCount { get; set; }
        public string CreateDate { get; set; }

        public int? Classification_6 { get; set; }
        public int? Classification_7 { get; set; }
        public int? Classification_8 { get; set; }
        public int? Classification_9 { get; set; }
        public int? Classification_10 { get; set; }
        public int? Classification_11 { get; set; }
        public int? Classification_12{ get; set; }
        public int? Classification_13 { get; set; }
        public int? Classification_14 { get; set; }
        public int? Classification_15 { get; set; }

        public bool CodeAutogenerate { get; set; }
        public int? Cat_CreArticuloId { get; set; }
        public int? ExpirationDays { get; set; }
        public LabelInfoVM LabelInfo { get;set;}
        public List<ArticleFileVM> Lst_ArticleFile { get; set; }

        public string Cl1 { get; set; }
        public string Cl2 { get; set; }
        public string Cl3 { get; set; }
        public string Cl4 { get; set; }
        public string Cl5 { get; set; }
        public string Cl6 { get; set; }
        public string Cl7 { get; set; }
        public string Cl8 { get; set; }
        public string Cl9 { get; set; }
        public string Cl10 { get; set; }
        public string Cl11 { get; set; }
        public string Cl12 { get; set; }
        public ITNS.ERP.Model.System.enums.Catalogs.StandarLabels? StandarLabelsREQ { get; set; }
        public List<int> ProviderBarCodesId { get; set; }
        public ArticleVM(Article a)
        {
            LabelInfo = new LabelInfoVM();
            this.CreateDate = a.Created_Date.ToShortDateString();
            if (a.Label_Info.Count != 0)
            {
                LabelInfo = new LabelInfoVM(a.Label_Info.FirstOrDefault())
                {
                    labelIcon = a.Label_ArtIcon.Select(s => s.Cat_Label_IconId_FK).ToList()
                };

            }

            this.Sys_TypeTaxeId = a.Sys_TypeTaxeId_FK;
            this.Id = a.Id;
            this.Code = a.Code;
            this.Name = a.Name;
            this.NameUS = a.NameUS;
            this.Description = a.Description;
            this.DescriptionUS = a.DescriptionUS;
            this.AverageCost = a.AverageCost;
            this.OCCost = a.OCCost;
            this.Active = a.Active;

            this.Lot = a.Lot;
            this.Expire = a.Expire;
            this.Serialized = a.Serialized;
            this.Inventory = a.Inventory;
            this.IsAsset = a.IsAsset;
            this.Gift = a.Gift;
            this.LotProvider = a.LotProvider;
            this.Packaging = a.Packaging;

            this.SAT_ProdServ_Key = a.SAT_ProdServ_Key;
            this.SAT_ProdServ_KeyDescription = a.SAT_ProdServ_KeyDescription;

            this.UnitOfMeasureId = a.Cat_UnitOfMeasureId_FK;
            this.UnitOfMeasure = string.Format("{0} | {1}", a.UnitOfMeasure.Code, a.UnitOfMeasure.Name);
            this.TypeId = a.Cat_TypeId_FK;
            this.Type = string.Format("{0} | {1}", a.Type.Code, a.Type.Name);
            this.ClassId = a.Cat_ClassId_FK;
            this.Class = string.Format("{0} | {1}", a.Class.Code, a.Class.Name);
            this.GroupId = a.SubGroup.Cat_GroupId_FK;
            this.Group = string.Format("{0} | {1}", a.SubGroup.Group.Code, a.SubGroup.Group.Name);
            this.AccountId = a.Cat_AccountId_FK;
            this.SubgroupId = a.Cat_SubgroupId_FK;
            this.Subgroup = string.Format("{0} | {1}", a.SubGroup.Code, a.SubGroup.Name);

            this.ThirdgroupId = a.Cat_ThirdGroupId_FK;

            this.TariffFraction = a.TariffFraction;
            //this.Brand = a.Brand;
            this.SAT_CustomsUnitOfMeasureId = a.SAT_CustomsUnitOfMeasureId_FK;
            this.StandardMeasurement = a.StandardMeasurement;

            if (a.ArticleTypeProduct != null && a.ArticleTypeProduct.Count>0) 
            {
                if (a.ArticleTypeProduct.Count == 1)
                    this.TypeProduct = a.ArticleTypeProduct.FirstOrDefault().Sys_TypeProductId_FK;
                else
                {
                    int TypeProductId = a.ArticleTypeProduct.FirstOrDefault(b => b.Sys_TypeProductId_FK != 2).Sys_TypeProductId_FK;

                    switch (TypeProductId)
                    {
                        case 1:
                            this.TypeProduct = -5;
                            break;
                        case 5:
                            this.TypeProduct = -6;
                            break;
                    }
                }

                foreach (var item in a.ArticleTypeProduct)
                    switch (item.Sys_TypeProductId_FK)
                    {
                        case 1:
                            this.TypeProducts += string.Format("{0}, ", Resource.RawMaterial);
                            break;
                        case 2:
                            this.TypeProducts += string.Format("{0}, ", Resource.FinishedProduct);
                            break;
                        case 3:
                            this.TypeProducts += string.Format("{0}, ", Resource.Miscellaneous);
                            break;
                        case 4:
                            this.TypeProducts += string.Format("{0}, ", Resource.Service);
                            break;
                        case 5:
                            this.TypeProducts += string.Format("{0}, ", Resource.Indirect);
                            break;
                    }
            }
            //ICollection<int> TypeProductIds = new List<int>();
            //if (a.ArticleTypeProduct != null)
            //    foreach (var item in a.ArticleTypeProduct)
            //        TypeProductIds.Add(item.Sys_TypeProductId_FK);
            //this.TypeProductIds = TypeProductIds;

            ICollection<int> WarehouseIds = new List<int>();
            if (a.WarehouseItem != null)
                foreach (var item in a.WarehouseItem.Where(b => b.Active))
                    WarehouseIds.Add(item.WHS_WarehouseId_FK);
            this.WarehouseIds = WarehouseIds;


            List<ComponentArticleVM> ComponentArticleVM = new List<ComponentArticleVM>();
            if (a.ParentArticleComponent != null)
            {
                foreach (var item in a.ParentArticleComponent)
                    ComponentArticleVM.Add(new ComponentArticleVM(item));
                if(a.ParentArticleComponent.Count() !=0)
                this.AverageCost = ComponentArticleVM.Sum(s => s.Cost * s.Quantity);
            }
            this.Article = ComponentArticleVM;

            ICollection<int> TaxesIds = new List<int>();
            if (a.ArticleTaxes != null)
                foreach (var item in a.ArticleTaxes)
                    TaxesIds.Add(item.Cat_ValueTaxesId_FK);
            this.ValueTaxesIds = TaxesIds;

            ICollection<int> ProductSpecificationIds = new List<int>();
            if (a.ArticleProductSpecification != null)
                foreach (var item in a.ArticleProductSpecification)
                    ProductSpecificationIds.Add(item.Cat_ProductSpecificationId_FK);
            this.ProductSpecificationIds = ProductSpecificationIds;

            //if (a.ArticleTypeProduct != null)
            //    foreach (var item in a.ArticleTypeProduct)
            //        this.StringTypeProduct += string.Format("{0},", item.TypeProduct.Name);

            List<ArticleAgreementVM> AgreementItem = new List<ArticleAgreementVM>();
            if (a.ArticleProviderAgreement != null)
                foreach (var item in a.ArticleProviderAgreement)
                    AgreementItem.Add(new ArticleAgreementVM(item));
            this.AgreementItem = AgreementItem;

            List<ArticlePriceVM> PriceItem = new List<ArticlePriceVM>();
            if (a.ArticlePrice == null || a.ArticlePrice.Count == 0)
            {
                int n = 0;
                while (n < 6)
                {
                    PriceItem.Add(new ArticlePriceVM(n));
                    n++;
                }
            }
            else
            {
                foreach (var item in a.ArticlePrice)
                    PriceItem.Add(new ArticlePriceVM(item));
            }
            this.PriceItem = PriceItem;
            this.NumberDays = a.NumberDays;
            this.BrandId = a.Cat_BrandId_FK;
            this.Brand = (a.Cat_Brand != null ? a.Cat_Brand.Name:"");
            

            if (a.ArticleImage != null)
            {
                List<ArticleImageVM> ArticleImages = new List<ArticleImageVM>();
                foreach (ArticleImage itemImage in a.ArticleImage)
                    ArticleImages.Add(new ArticleImageVM( itemImage));
                this.Lst_ArticleImage = ArticleImages;
            }

            if (a.ArticleFile != null)
            {
                List<ArticleFileVM> ArticleFile = new List<ArticleFileVM>();
                foreach (ArticleFile itemFile in a.ArticleFile)
                    ArticleFile.Add(new ArticleFileVM(itemFile));
                this.Lst_ArticleFile = ArticleFile;
            }

            this.SafetyStock = a.SafetyStock;
            this.SafetyStock_Value = a.SafetyStock_Value;

            this.ExtraField = new List<ExtraFieldVM>();
            foreach (var EF in a.ArticleExtraField)
                this.ExtraField.Add(new ExtraFieldVM(EF));

            if (a.ArticleSellerCenter != null)
            {
                List<ArticleSellerCenterVM>Lst_ItemSellerCenterVM = new List<ArticleSellerCenterVM>();
                foreach (Model.ArticleSellerCenter item in a.ArticleSellerCenter)
                    Lst_ItemSellerCenterVM.Add(new ArticleSellerCenterVM(item));

                this.ItemSellerCenter = Lst_ItemSellerCenterVM;
            }
            this.UPC = a.UPC;
            this.Sys_ManageSellercenter = a.Company.CompanySystemAlteration.SellerCenter;

            this.HazardousMaterial = a.HazardousMaterial == null ? 2 : (a.HazardousMaterial==true?1:0);
            this.Sys_SAT_CPorte_HazardousMaterialId = a.Sys_SAT_CPorte_HazardousMaterialId_FK;
            this.Sys_SAT_CPorte_PackagingTypeId = a.Sys_SAT_CPorte_PackagingTypeId_FK;

            this.ArtForBox = a.ArtForBox;
            this.Volume = a.Volume;
            this.Weight = a.Weight;
            this.ConditionWarehouse = a.ConditionWarehouse; 
            this.Classification_1 = a.Cat_Classification_1Id_FK;
            this.Classification_2 = a.Cat_Classification_2Id_FK;
            this.Classification_3 = a.Cat_Classification_3Id_FK;
            this.Classification_4 = a.Cat_Classification_4Id_FK;
            this.Classification_5 = a.Cat_Classification_5Id_FK;
            this.TypeCount = a.Sys_TypeCount_Id_FK;

            this.Classification_6 = a.Cat_Classification_6Id_FK;
            this.Classification_7 = a.Cat_Classification_7Id_FK;
            this.Classification_8 = a.Cat_Classification_8Id_FK;
            this.Classification_9 = a.Cat_Classification_9Id_FK;
            this.Classification_10 = a.Cat_Classification_10Id_FK;
            this.Classification_11 = a.Cat_Classification_11Id_FK;
            this.Classification_12 = a.Cat_Classification_12Id_FK;
            this.Classification_13 = a.Cat_Classification_13Id_FK;
            this.Classification_14 = a.Cat_Classification_14Id_FK;
            this.Classification_15 = a.Cat_Classification_15Id_FK;

            this.Group3 = a.ThirdGroup?.Name;
            this.Cat_CreArticuloId = a.Cat_CreArticuloId_Fk;
            this.ExpirationDays = a.ExpirationDays;



            this.Cl1 = a.Classification_1?.Name;
            this.Cl2 = a.Classification_2?.Name;
            this.Cl3 = a.Classification_3?.Name;
            this.Cl4 = a.Classification_4?.Name;
            this.Cl5 = a.Classification_5?.Name;
            this.Cl6 = a.Classification_6?.Name;
            this.Cl7 = a.Classification_7?.Name;
            this.Cl8 = a.Classification_8?.Name;
            this.Cl9 = a.Classification_9?.Name;
            this.Cl10 = a.Classification_10?.Name;
            this.Cl11 = a.Classification_11?.Name;
            this.Cl12 = a.Classification_12?.Name;

            this.StandarLabelsREQ = a.StandarLabels;
            this.ProviderBarCodesId = a.ItemBarcodes?.Select(b => b.Cat_BarcodeFromProviderId).ToList();
        }

        public ArticleVM(Model.Article a, bool FromIndex)
        {
            this.CreateDate = a.Created_Date.ToShortDateString();
            this.Id = a.Id;
            this.Code = a.Code;
            this.Name = a.Name;
            this.NameUS = a.NameUS;
            this.AverageCost = a.AverageCost;
            this.OCCost = a.OCCost;
            this.Active = a.Active;
            this.Description = a.Description;
            this.DescriptionUS = a.DescriptionUS;
            this.Brand = a.Cat_Brand?.Name;

            this.SAT_ProdServ_Key = a.SAT_ProdServ_Key;
            this.SAT_ProdServ_KeyDescription = a.SAT_ProdServ_KeyDescription;

            this.UnitOfMeasureId = a.Cat_UnitOfMeasureId_FK;
            this.UnitOfMeasure = string.Format("{0} | {1}", a.UnitOfMeasure.Code, a.UnitOfMeasure.Name);
            this.TypeId = a.Cat_TypeId_FK;
            this.Type = string.Format("{0} | {1}", a.Type.Code, a.Type.Name);
            this.ClassId = a.Cat_ClassId_FK;
            this.Class = string.Format("{0} | {1}", a.Class.Code, a.Class.Name);
            this.GroupId = a.SubGroup.Cat_GroupId_FK;
            this.Group = string.Format("{0} | {1}", a.SubGroup.Group.Code, a.SubGroup.Group.Name);
            this.AccountId = a.Cat_AccountId_FK;
            this.SubgroupId = a.Cat_SubgroupId_FK;
            this.Subgroup = string.Format("{0} | {1}", a.SubGroup.Code, a.SubGroup.Name);

            this.ThirdgroupId = a.Cat_ThirdGroupId_FK;
            this.Group3 = a.ThirdGroup?.Name;
            this.TariffFraction = a.TariffFraction;

            foreach (var item in a.ArticleTypeProduct)
                switch (item.Sys_TypeProductId_FK)
                {
                    case 1:
                        this.TypeProducts += string.Format("{0}, ", Resource.RawMaterial);
                        break;
                    case 2:
                        this.TypeProducts += string.Format("{0}, ", Resource.FinishedProduct);
                        break;
                    case 3:
                        this.TypeProducts += string.Format("{0}, ", Resource.Miscellaneous);
                        break;
                    case 4:
                        this.TypeProducts += string.Format("{0}, ", Resource.Service);
                        break;
                    case 5:
                        this.TypeProducts += string.Format("{0}, ", Resource.Indirect);
                        break;
                }


            this.Cl1 = a.Classification_1?.Name;
            this.Cl2 = a.Classification_2?.Name;
            this.Cl3 = a.Classification_3?.Name;
            this.Cl4 = a.Classification_4?.Name;
            this.Cl5 = a.Classification_5?.Name;
            this.Cl6 = a.Classification_6?.Name;
            this.Cl7 = a.Classification_7?.Name;
            this.Cl8 = a.Classification_8?.Name;
            this.Cl9 = a.Classification_9?.Name;
            this.Cl10 = a.Classification_10?.Name;
            this.Cl11 = a.Classification_11?.Name;
            this.Cl12 = a.Classification_12?.Name;

            this.StandarLabelsREQ = a.StandarLabels;

        }
        public ArticleVM()
        {
            this.Inventory = true;
            this.Serialized = false;
            this.Expire = false;
            this.Active = true;
            this.Gift = false;
            this.LotProvider = false;
            this.Packaging = false;
            List<ArticlePriceVM> PriceItem = new List<ArticlePriceVM>();
            int n = 0;
            while (n < 6)
            {
                PriceItem.Add(new ArticlePriceVM(n));
                n++;
            }
            this.PriceItem = PriceItem;
            this.Article = new List<ComponentArticleVM>();
            this.HazardousMaterial = 2;//No 
            this.IsAsset = false;
            

        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validator = new ArticleVMValidator();
            var result = validator.Validate(this);
            return result.Errors.Select(item => new ValidationResult(item.ErrorMessage, new[] { item.PropertyName }));
        }

        public IDictionary<string, string> GetDataName()
        {
            IDictionary<string, string> Dic = new Dictionary<string, string>()
            {
                [MemberInfoGetting.GetMemberName(() => this.Code)] = Resource.Code,
                [MemberInfoGetting.GetMemberName(() => this.Name)] = Resource.Name,
                [MemberInfoGetting.GetMemberName(() => this.NameUS)] = Resource.NameUs,
                [MemberInfoGetting.GetMemberName(() => this.AverageCost)] = Resource.AverageCost,
                [MemberInfoGetting.GetMemberName(() => this.OCCost)] = Resource.PurchaseOrder + " " + Resource.Cost,
                [MemberInfoGetting.GetMemberName(() => this.Active)] = Resource.Active,
                [MemberInfoGetting.GetMemberName(() => this.Description)] = Resource.Description,
                [MemberInfoGetting.GetMemberName(() => this.DescriptionUS)] = Resource.DescriptionUS,
                [MemberInfoGetting.GetMemberName(() => this.SAT_ProdServ_Key)] = "SAT",
                [MemberInfoGetting.GetMemberName(() => this.SAT_ProdServ_KeyDescription)] = "SAT" + " " + Resource.Description,
                [MemberInfoGetting.GetMemberName(() => this.Inventory)] = Resource.Inventory,
                [MemberInfoGetting.GetMemberName(() => this.Lot)] = Resource.Lot,
                [MemberInfoGetting.GetMemberName(() => this.Serialized)] = Resource.Serialize,
                [MemberInfoGetting.GetMemberName(() => this.Expire)] = Resource.Expire,
                [MemberInfoGetting.GetMemberName(() => this.UnitOfMeasureId)] = Resource.UnitOfMeasure,
                [MemberInfoGetting.GetMemberName(() => this.TypeId)] = Resource.Type,
                [MemberInfoGetting.GetMemberName(() => this.ClassId)] = Resource.Class,
                [MemberInfoGetting.GetMemberName(() => this.GroupId)] = Resource.Group,
                [MemberInfoGetting.GetMemberName(() => this.SubgroupId)] = Resource.Subgroup,
                [MemberInfoGetting.GetMemberName(() => this.ThirdgroupId)] = "Grupo Nivel 3",
                [MemberInfoGetting.GetMemberName(() => this.TypeProduct)] = Resource.TypeProduct,
                [MemberInfoGetting.GetMemberName(() => this.ProductSpecificationIds)] = "Especificacion de Producto",
                [MemberInfoGetting.GetMemberName(() => this.WarehouseIds)] = Resource.Warehouse,
                [MemberInfoGetting.GetMemberName(() => this.TariffFraction)] = Resource.TariffFraction,
                [MemberInfoGetting.GetMemberName(() => this.SAT_CustomsUnitOfMeasureId)] = Resource.UnitOfMeasure + " Aduana",
                //[MemberInfoGetting.GetMemberName(() => this.e)] = Resource.Warehouse,
                [MemberInfoGetting.GetMemberName(() => this.BrandId)] = Resource.Brand,
                [MemberInfoGetting.GetMemberName(() => this.IsAsset)] = Resource.Asset,
                [MemberInfoGetting.GetMemberName(() => this.AccountId)] = Resource.AccountingAccount,
                [MemberInfoGetting.GetMemberName(() => this.UPC)] = Resource.UPC,
                [MemberInfoGetting.GetMemberName(() => this.Gift)] = Resource.Gift,
                //[MemberInfoGetting.GetMemberName(() => this.m)] = Resource.Model,
                //[MemberInfoGetting.GetMemberName(() => this.)] = Resource.Gift,
                [MemberInfoGetting.GetMemberName(() => this.HazardousMaterial)] = Resource.HazardousMaterial,
                [MemberInfoGetting.GetMemberName(() => this.Sys_SAT_CPorte_HazardousMaterialId)] = string.Format("{0} {1}", Resource.Key, Resource.HazardousMaterial),
                [MemberInfoGetting.GetMemberName(() => this.Sys_SAT_CPorte_PackagingTypeId)] = string.Format("{0} {1}", Resource.Key, Resource.PackagingID),

            };

            return Dic;
        }
    }
}