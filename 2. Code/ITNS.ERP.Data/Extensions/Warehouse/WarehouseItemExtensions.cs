using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class WarehouseItemExtensions
    {
        public static IQueryable<WarehouseItem> GetWarehouses(
            this IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository
            , int CompanyId
            , int? WarehouseId
            , int? TypeWarehouseId
            , int? ArticleId
            , int? TypeProductId
            , bool WithExistence
             , int? GroupId
            , int? SubGroupId
              , int? Cl1
           , int? Cl2
           , int? Cl3
           , int? Cl4
           , int? Cl5
           , int? Group3Id
            )
        {
            if (WithExistence)
            {
                return _WarehouseItemRepository
                .FindBy(a =>
                    a.Warehouse.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                    && (TypeWarehouseId == null || a.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (TypeProductId == null || a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                    && (a.Quantity > 0 || a.Warehouse_Lot.Any(b => b.Warehouse_LotItem.Any(c => c.Warehouse_Reserved != null && c.Warehouse_Reserved.Quantity > 0)))
                    && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                    && (SubGroupId == null || a.Article.Cat_SubgroupId_FK == SubGroupId)
                    && (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId)
                    && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1)
                    && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                    && (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3)
                    && (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4)
                    && (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5)
                )
                .OrderBy(a => a.WHS_WarehouseId_FK);
            }
            else
            {
                return _WarehouseItemRepository
                .FindBy(a =>
                    a.Warehouse.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                    && (TypeWarehouseId == null || a.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (TypeProductId == null || a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                    && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                    && (SubGroupId == null || a.Article.Cat_SubgroupId_FK == SubGroupId)
                    && (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId)
                    && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1)
                    && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                    && (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3)
                    && (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4)
                    && (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5)
                )
                .OrderBy(a => a.WHS_WarehouseId_FK);
            }
        }

        public static IQueryable<WarehouseItem> GetWarehouses(
           this IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository
           , int CompanyId
           , int? WarehouseId
           , int? TypeWarehouseId
           , int? ArticleId
           , int? TypeProductId
            , int? GroupId
            , int? SubGroupId
           , bool WithExistence
           , int? Cl1
           , int? Cl2
           , int? Cl3
           , int? Cl4
           , int? Cl5
           , int? Group3Id
           )
        {
            if (WithExistence)
            {
                return _WarehouseItemRepository
                .FindBy(a =>
                    a.Warehouse.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                    && (TypeWarehouseId == null || a.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (TypeProductId == null || a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                    && (a.Quantity > 0 || a.Warehouse_Lot.Any(b => b.Warehouse_LotItem.Any(c => c.Warehouse_Reserved != null && c.Warehouse_Reserved.Quantity > 0)))
                    && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                    && (SubGroupId == null || a.Article.Cat_SubgroupId_FK == SubGroupId)
                    && (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId)
                    && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
                    && (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1)
                    && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                    && (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3)
                    && (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4)
                    && (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5)
                )
                .OrderBy(a => a.WHS_WarehouseId_FK);
            }
            else
            {
                return _WarehouseItemRepository
                .FindBy(a =>
                    a.Warehouse.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                    && (TypeWarehouseId == null || a.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (TypeProductId == null || a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                    && a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                    && (SubGroupId == null || a.Article.Cat_SubgroupId_FK == SubGroupId)
                    && (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId)
                )
                .OrderBy(a => a.WHS_WarehouseId_FK);
            }
        }

        public static IQueryable<WarehouseItem> GetWarehousesPagination(
           this IEntityBaseRepository<WarehouseItem> _WarehouseItemRepository,
           IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository,
           int CompanyId,
           ICollection<int> WarehouseId,
           int? TypeWarehouseId,
           int? ArticleId,
           int? TypeProductId,
           int? GroupId,
           int? SubGroupId,
           bool WithExistence,
           int? Cl1,
           int? Cl2,
           int? Cl3,
           int? Cl4,
           int? Cl5,
           int? Group3Id,
           int offset,
           int limit,
           int? BrandId
       )
        {
           
            WarehouseId = WarehouseId ?? new List<int>();

            IQueryable<int> reservedItemIds = Enumerable.Empty<int>().AsQueryable();

            if (WithExistence)
            {
                reservedItemIds = _Warehouse_ReservedRepository
                    .FindBy(r => r.Quantity > 0)
                    .Where(r => r.Warehouse_LotItem != null && r.Warehouse_LotItem.Warehouse_Lot != null)
                    .Select(r => r.Warehouse_LotItem.Warehouse_Lot.WHS_WarehouseItemId_FK)
                    .Distinct();
            }

            var query = _WarehouseItemRepository
                .FindBy(a =>
                    a.Warehouse.Cat_CompanyId_FK == CompanyId &&
                    (WarehouseId.Count == 0 || WarehouseId.Contains(a.WHS_WarehouseId_FK)) &&
                    (TypeWarehouseId == null || a.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId) &&
                    (ArticleId == null || a.Cat_ArticleId_FK == ArticleId) &&
                    (TypeProductId == null || a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId)) &&
                    a.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6) &&
                    (SubGroupId == null || a.Article.Cat_SubgroupId_FK == SubGroupId) &&
                    (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId) &&
                    (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id) &&
                    (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1) &&
                    (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2) &&
                    (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3) &&
                    (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4) &&
                    (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5) &&
                    (BrandId == null || a.Article.Cat_BrandId_FK == BrandId)
                );

            if (WithExistence)
            {
                query = query.Where(a => a.Quantity > 0 || reservedItemIds.Contains(a.Id));
            }

            return query
                .OrderBy(a => a.WHS_WarehouseId_FK)
                .Skip(offset)
                .Take(limit);



        }
    }
}