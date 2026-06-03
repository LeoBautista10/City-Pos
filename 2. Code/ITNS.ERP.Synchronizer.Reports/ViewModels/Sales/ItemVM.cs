using ITNS.ERP.Localization;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Synchronizer.Reports.ViewModels.Sales
{
   public class ItemVM
    {
          public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string NameUS { get; set; }
        public string Description { get; set; }
        public string DescriptionUS { get; set; }
        public decimal? AverageCost { get; set; }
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
        public int? AccountId { get; set; }
        public string Subgroup { get; set; }
        public int? TypeProduct { get; set; }
        public string TypeProducts { get; set; }

        public int? Sys_TypeTaxeId { get; set; }
        public string UPC { get; set; }//Codigo de barras

        public int? ArtForBox { get; set; }
        public string TariffFraction { get; set; }
        public string Brand { get; set; }
        public int? SAT_CustomsUnitOfMeasureId { get; set; }
        public decimal? StandardMeasurement { get; set; }
        public int? NumberDays { get; set; }
        public int? BrandId { get; set; }

        public ItemVM(Article a)
        {
            this.Sys_TypeTaxeId = a.Sys_TypeTaxeId_FK;
            this.Id = a.Id;
            this.Code = a.Code;
            this.Name = a.Name;
            this.NameUS = a.NameUS;
            this.Description = a.Description;
            this.DescriptionUS = a.DescriptionUS;
            this.AverageCost = a.AverageCost;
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

            this.TariffFraction = a.TariffFraction;
            //this.Brand = a.Brand;
            this.SAT_CustomsUnitOfMeasureId = a.SAT_CustomsUnitOfMeasureId_FK;
            this.StandardMeasurement = a.StandardMeasurement;

            if (a.ArticleTypeProduct != null)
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
        }

        public ItemVM()
        {

        }


    }
}
