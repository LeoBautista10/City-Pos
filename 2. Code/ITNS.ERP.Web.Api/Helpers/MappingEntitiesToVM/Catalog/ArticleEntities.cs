using ITNS.ERP.Model;
using ITNS.ERP.Web.Api.ViewModels.Catalogs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITNS.ERP.Web.Api.Helpers.MappingEntitiesToVM.Catalog
{
    public static class ArticleEntities
    {
        public static void UpdateArticle(this Article a, ArticleVM vm, int CompanyId, int UserId, bool New)
        {
            a.Cat_CompanyId_FK = CompanyId;
            a.Code = vm.Code;
            a.Name = vm.Name;
            a.NameUS = vm.NameUS;
            a.Description = vm.Description;
            a.DescriptionUS = vm.DescriptionUS;
            a.SAT_ProdServ_Key = vm.SAT_ProdServ_Key;
            a.SAT_ProdServ_KeyDescription = vm.SAT_ProdServ_KeyDescription;
            a.Active = vm.Active;
            a.NumberDays = vm.NumberDays;
            a.Inventory = vm.Inventory.Value;
            a.TariffFraction = vm.TariffFraction;
            //a.Brand = vm.Brand;
            a.Cat_BrandId_FK = vm.BrandId;
            a.SAT_CustomsUnitOfMeasureId_FK = vm.SAT_CustomsUnitOfMeasureId;
            a.StandardMeasurement = vm.StandardMeasurement;

            if (!vm.Inventory.Value || vm.TypeProduct == 4)
            {
                a.Lot = false;
                a.Serialized = false;
                a.Expire = false;
                a.IsAsset = false;
                a.Inventory = false;
            }
            else
            {
                a.Lot = vm.Lot.Value;
                a.Serialized = vm.Serialized.Value;
                a.IsAsset = vm.IsAsset.Value;

                if (!a.Lot && !a.Serialized)
                    a.Expire = false;
                else
                    a.Expire = (vm.Expire == null ? false:vm.Expire.Value);
            }

            a.Cat_UnitOfMeasureId_FK = vm.UnitOfMeasureId.Value;
            a.Cat_TypeId_FK = vm.TypeId.Value;
            a.Cat_ClassId_FK = vm.ClassId.Value;
            a.Cat_SubgroupId_FK = vm.SubgroupId.Value;

            #region TypeProduct
            ICollection<ArticleTypeProduct> NewTypeProducs = new List<ArticleTypeProduct>();
            switch (vm.TypeProduct)
            {
                case -5:
                case -6:
                    NewTypeProducs.Add(new ArticleTypeProduct()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,
                        Sys_TypeProductId_FK = 2
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });

                    int TypeProductId = 1;
                    if (vm.TypeProduct == -6)
                        TypeProductId = 5;

                    NewTypeProducs.Add(new ArticleTypeProduct()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,
                        Sys_TypeProductId_FK = TypeProductId
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });

                    break;
                default:
                    NewTypeProducs.Add(new ArticleTypeProduct()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,
                        Sys_TypeProductId_FK = vm.TypeProduct.Value
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });
                    break;
            }
            a.ArticleTypeProduct = NewTypeProducs;
            #endregion

            #region Agreements
            //if (vm.AgreementItem != null)
            //{
            //    ICollection<ArticleProviderAgreement> NewAgreements = new List<ArticleProviderAgreement>();
            //    foreach (var item in vm.AgreementItem)
            //    {
            //        ArticleProviderAgreement NewAgreement = new ArticleProviderAgreement()
            //        {
            //            Cat_ArticleId_FK = a.Id
            //            ,
            //            Cat_ProviderId_FK = item.ProviderId.Value
            //            ,
            //            Cat_CurrencyId_FK = item.CurrencyId.Value
            //            ,
            //            Cost = item.Cost.Value
            //            ,
            //            Expire = item.Expire
            //            ,
            //            Active = item.Active
            //            ,
            //            Created_User = UserId
            //            ,
            //            Created_Date = DateTime.Now
            //        };

            //        if (item.Expire)
            //        {
            //            NewAgreement.StartDate = item.StartDate.Value;
            //            NewAgreement.EndDate = item.EndDate.Value;
            //        }

            //        NewAgreements.Add(NewAgreement);
            //    }

            //    a.ArticleProviderAgreement = NewAgreements;
            //}
            #endregion

            #region Prices

            //if (vm.PriceItem != null)
            //{
            //    ICollection<ArticlePrice> Prices = new List<ArticlePrice>();
            //    foreach (var item in vm.PriceItem)
            //    {
            //        if (item.Id != -1)
            //        {
            //            var Price = a.ArticlePrice.FirstOrDefault(b => b.Id == item.Id);
            //            if (Price != null)
            //            {
            //                Price.Name = !item.Active ? null : item.Name;
            //                Price.Cat_CurrencyId_FK = !item.Active ? null : item.CurrencyId;
            //                Price.Price = !item.Active ? null : item.Price;
            //                Price.Active = item.Active;
            //                Price.Modified_User = UserId;
            //                Price.Modified_Date = DateTime.Now;
            //            }
            //        }
            //        else
            //        {
            //            Prices.Add(new ArticlePrice()
            //            {
            //                Index = item.Index
            //                ,
            //                Name = !item.Active ? null : item.Name
            //                ,
            //                Cat_CurrencyId_FK = !item.Active ? null : item.CurrencyId
            //                ,
            //                Price = !item.Active ? null : item.Price
            //                ,
            //                Active = item.Active
            //                ,
            //                Created_User = UserId
            //                ,
            //                Created_Date = DateTime.Now
            //            });
            //        }

            //        if (a.ArticlePrice == null || a.ArticlePrice.Count == 0)
            //            a.ArticlePrice = Prices;
            //    }
            //}

            #endregion

            #region ProductSpecification
            if (vm.ProductSpecificationIds != null)
            {
                ICollection<ArticleProductSpecification> NewProductSpecifications = new List<ArticleProductSpecification>();
                foreach (var item in vm.ProductSpecificationIds)
                    NewProductSpecifications.Add(new ArticleProductSpecification()
                    {
                        Cat_ArticleId_FK = a.Id
                        ,
                        Cat_ProductSpecificationId_FK = item
                        ,
                        Created_User = UserId
                        ,
                        Created_Date = DateTime.Now
                    });
                a.ArticleProductSpecification = NewProductSpecifications;
            }
            #endregion

            if (New)
            {
                a.AverageCost = vm.AverageCost.Value;

                #region WarehouseItem
                if (vm.WarehouseIds != null)
                {
                    ICollection<WarehouseItem> WarehouseItem = new List<WarehouseItem>();
                    foreach (var item in vm.WarehouseIds)
                    {
                        WarehouseItem.Add(new WarehouseItem()
                        {
                            WHS_WarehouseId_FK = item
                            ,
                            Cat_ArticleId_FK = a.Id
                            ,
                            Quantity = 0
                            ,
                            Active = true
                            ,
                            Created_User = UserId
                            ,
                            Created_Date = DateTime.Now
                        });
                    }
                    a.WarehouseItem = WarehouseItem;
                }
                #endregion

                a.Created_User = UserId;
                a.Created_Date = DateTime.Now;
            }
            else
            {
                a.Modified_User = UserId;
                a.Modified_Date = DateTime.Now;
            }
        }

    }
}