using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class Warehouse_LotItemExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository)
        {
            return  _Warehouse_LotItemRepository.GetAll().Select(a => a.Folio).DefaultIfEmpty(0).Max() + 1;
        }

        public static int NextFolioChildren(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository)
        {
            return _Warehouse_LotItemRepository.FindBy(a => a.Folio <= 0).Select(a => a.Folio).DefaultIfEmpty(0).Min() - 1;
        }

        public static int NextFolioProject(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository)
        {
            var Folio = _Warehouse_LotItemRepository.GetAll().Select(a => a.Folio).DefaultIfEmpty(0).Min();
            if (Folio == 0)
                return -1;
            else
            {
                if (Folio >= 0)
                    return -1;
                else
                    return Folio - 1;
            }
        }

        public static IQueryable<Warehouse_LotItem> GetArticleByWarehouseArticle(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository
            ,int WarehouseId
            ,int ArticleId
            ,bool? WithExistence
            )
        {
            if (WithExistence == true)
            {
                return _Warehouse_LotItemRepository
                .FindBy(a =>
                    a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId
                    && a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId
                    && (
                        a.CurrentQuantity > 0
                        || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                    )
                );
            }
            else
            {
                return _Warehouse_LotItemRepository
                .FindBy(a =>
                    a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId
                    && a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId
                    && a.CurrentQuantity <= 0
                );
            }
            
            
        }

        public static IQueryable<Warehouse_LotItem> GetWarehouse_LotItems(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository
            ,int CompanyId
            ,int? WarehouseId
            ,int? TypeWarehouseId
            ,int? ArticleId
            ,int? TypeProductId
            ,int? Lot
            ,int? Folio
            ,bool? Temporary
            ,bool? IntegratedCost
            ,bool? WithExistence
            ,int? ProviderId
            )
        {
            ICollection<int> Folios = new List<int>();
            if (Folio != null)
            {
                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrens(LotItemParent.Folio, WarehouseId);
                Folios = Childrens.Select(a => a.Folio).ToList();
            }

            if (WithExistence == true)
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                        && (WarehouseId == null || a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (TypeWarehouseId == null || a.Warehouse_Lot.WarehouseItem.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && (Temporary == null || a.Warehouse_Lot.TemporaryImport == Temporary)
                        && (IntegratedCost == null || a.Warehouse_Lot.IntegratedCost == IntegratedCost)
                        && (
                            (a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                            || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                            || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                        )
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                        && (ProviderId == null || a.Warehouse_Lot.WarehouseItem.Article.PurchaseOrderItem.Any(b => b.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                    ).OrderBy(o => o.Warehouse_Lot.Lot);
            }
            else
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                        && (WarehouseId == null || a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (TypeWarehouseId == null || a.Warehouse_Lot.WarehouseItem.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && (Temporary == null || a.Warehouse_Lot.TemporaryImport == Temporary)
                        && (IntegratedCost == null || a.Warehouse_Lot.IntegratedCost == IntegratedCost)
                        && a.CurrentQuantity <= 0
                        && a.Finished==true
                        &&( a.Warehouse_Reserved ==null || a.Warehouse_Reserved.Quantity<=0 )
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                        && (ProviderId == null || a.Warehouse_Lot.WarehouseItem.Article.PurchaseOrderItem.Any(b => b.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                    );
            }
            
        }


        public static IQueryable<Warehouse_LotItem> GetWarehouse_LotItems(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository
            , int CompanyId
            , ICollection<int> WarehouseId
            , int? TypeWarehouseId
            , int? ArticleId
            , int? TypeProductId
            , int? Lot
            , int? Folio
            , bool? Temporary
            , bool? IntegratedCost
            , bool? WithExistence
            , int? ProviderId
            , int? Brand
            , int? Group
            , int? SubGroup
            , int? Clase
            , int? Cl1
            , int? Cl2
            , int? Cl3
            , int? Cl4
            , int? Cl5
            , int? users
            , int? Expiration
            , int? Group3Id
            , DateTime? DateStartExpiration
            , DateTime? DateEndExpiration
            , string NoSerie = ""
            , string  Search = ""
            , List<int> GroupId = null
            , List<int> ArticleList = null
            )
        {
            WarehouseId = WarehouseId ?? new List<int>();
            GroupId = GroupId ?? new List<int>();
            ArticleList = ArticleList ?? new List<int>();

            ICollection<int> Folios = new List<int>();
            if (Folio != null)
            {
                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrensMultiWarehouse(LotItemParent.Folio, WarehouseId);
                Folios = Childrens.Select(a => a.Folio).ToList();
            }

            if (WithExistence == true)
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId 
                        && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) //a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (TypeWarehouseId == null || a.Warehouse_Lot.WarehouseItem.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (Brand == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK == Brand)
                        && (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group)
                        ///&& (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group && (users == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users)))
                        && (users==null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                        && (SubGroup == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup)
                        && (Group3Id == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                        && (Clase == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ClassId_FK == Clase)
                        && (Cl1 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_1Id_FK == Cl1)
                        && (Cl2 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_2Id_FK == Cl2)
                        && (Cl3 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_3Id_FK == Cl3)
                        && (Cl4 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_4Id_FK == Cl4)
                        && (Cl5 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_5Id_FK == Cl5)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && (Temporary == null || a.Warehouse_Lot.TemporaryImport == Temporary)
                        && ((Expiration == null || Expiration == 1) ||(Expiration == 2 && a.Warehouse_Lot.Warehouse_LotItem.Any(li=> li.ExpireDate>= DateStartExpiration && li.ExpireDate<=DateEndExpiration)))
                        && (IntegratedCost == null || a.Warehouse_Lot.IntegratedCost == IntegratedCost)
                        && (NoSerie  == "" || NoSerie.ToUpper().Contains(a.NoSerie.ToUpper()) )
                        && (Search == "" 
                        || a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper())
                        || a.NoSerie.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())
                        )
                        && (GroupId.Count() == 0 || GroupId.Contains(a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK))
                        && (ArticleList.Count() == 0 || ArticleList.Contains(a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK))
                        && (
                            (a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                            || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                            || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                        )
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                        && (ProviderId == null || a.Warehouse_Lot.WarehouseItem.Article.PurchaseOrderItem.Any(b => b.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                    ).Include(i=> i.Warehouse_Lot.WarehouseItem.Warehouse).OrderBy(o => o.Warehouse_Lot.Lot);
            }
            else
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                        && (WarehouseId.Count() ==0  || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) // a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (TypeWarehouseId == null || a.Warehouse_Lot.WarehouseItem.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (Brand == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK == Brand)
                        && (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && (Temporary == null || a.Warehouse_Lot.TemporaryImport == Temporary)
                        && (IntegratedCost == null || a.Warehouse_Lot.IntegratedCost == IntegratedCost)
                        && a.CurrentQuantity <= 0
                        && (a.Finished == true  || a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity <= 0)
                        && (users == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                        && (SubGroup == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup)
                        && (Group3Id == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                        && (Clase == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ClassId_FK == Clase)
                        && (Cl1 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_1Id_FK == Cl1)
                        && (Cl2 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_2Id_FK == Cl2)
                        && (Cl3 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_3Id_FK == Cl3)
                        && (Cl4 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_4Id_FK == Cl4)
                        && (Cl5 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_5Id_FK == Cl5)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (a.Warehouse_Reserved == null || a.Warehouse_Reserved.Quantity <= 0)
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                        && ((Expiration == null || Expiration == 1) || (Expiration == 2 && a.Warehouse_Lot.Warehouse_LotItem.Any(li => li.ExpireDate >= DateStartExpiration && li.ExpireDate <= DateEndExpiration)))
                        && (NoSerie == "" || NoSerie.ToUpper().Contains(a.NoSerie.ToUpper()))
                        && (Search == ""
                        || a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper())
                        || a.NoSerie.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())
                        ) 
                        && (GroupId.Count() == 0 || GroupId.Contains(a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK))
                        && (ProviderId == null || a.Warehouse_Lot.WarehouseItem.Article.PurchaseOrderItem.Any(b => b.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                     ).Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse).OrderBy(o => o.Warehouse_Lot.Lot);
            }

        }



        public static IQueryable<Warehouse_LotItem> GetWarehouse_LotItemsSearch(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository
            , int CompanyId
            , ICollection<int> WarehouseId  
            , string NoSerie = ""
            , string Search = ""
            , List<int> GroupId = null
            , List<int> ArticleList = null
            , int Take = 200
            )
        {
            WarehouseId = WarehouseId ?? new List<int>();
            GroupId = GroupId ?? new List<int>();
            ArticleList = ArticleList ?? new List<int>();

            ICollection<int> Folios = new List<int>();
             
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                        && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) //a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (NoSerie == "" || NoSerie.ToUpper().Contains(a.NoSerie.ToUpper()))
                        && (Search == ""
                        || a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper())
                        || a.NoSerie.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())
                        )
                        && (GroupId.Count() == 0 || GroupId.Contains(a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK))
                        && (ArticleList.Count() == 0 || ArticleList.Contains(a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK))
                        && (
                            (a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                            || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                            || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                        )
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6) 
                    ).Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse).Take(Take).OrderBy(o => o.Warehouse_Lot.Lot);
           
        }


        public static IQueryable<Warehouse_LotItem> GetWarehouse_LotItemsReportInventory(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository
            , int CompanyId
            , ICollection<int> WarehouseId
            , string NoSerie = ""
            , string Search = ""
            , List<int> GroupId = null
            , List<int> ArticleList = null 
            )
        {
            WarehouseId = WarehouseId ?? new List<int>();
            GroupId = GroupId ?? new List<int>();
            ArticleList = ArticleList ?? new List<int>();

            ICollection<int> Folios = new List<int>();

            return _Warehouse_LotItemRepository
                .FindBy(a =>
                    a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) //a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                    && (NoSerie == "" || NoSerie.ToUpper().Contains(a.NoSerie.ToUpper()))
                    && (Search == ""
                    || a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper())
                    || a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper())
                    || a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper())
                    || a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper())
                    || a.NoSerie.ToUpper().Contains(Search.ToUpper())
                    || a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())
                    )
                    && (GroupId.Count() == 0 || GroupId.Contains(a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK))
                    && (ArticleList.Count() == 0 || ArticleList.Contains(a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK))
                    && (
                        (a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                        || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                        || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                    )
                    && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                ).Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse).OrderBy(o => o.Warehouse_Lot.Lot);

        }
        
   public static IQueryable<Warehouse_LotItem> GetWarehouse_LotItemsRe(
    this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository,
    bool isAdmin,
    int CompanyId,
    ICollection<int> WarehouseId,
    int? ArticleId,
    int? TypeProductId,
    int? Lot,
    int? Folio,
    bool? WithExistence,
    int? Brand,
    int? Cl1,
    int? Cl2,
    int? Group,
    int? SubGroup,
    int? users,
    int? Group3Id,
    int? PlazaId,
    int offset,
    int limit,
    string NoSerie = "",
    string Search = "")
        {
            WarehouseId = WarehouseId ?? new List<int>();
            ICollection<int> Folios = new List<int>();

            if (Folio != null)
            {
                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrensMultiWarehouse(LotItemParent.Folio, WarehouseId);
                Folios = Childrens.Select(a => a.Folio).ToList();
            }

      
            var query = _Warehouse_LotItemRepository.FindBy(a =>
                a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId &&
                (WarehouseId.Count == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) &&
                (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId) &&
                (Brand == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK == Brand) &&
                (Cl1 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_1Id_FK == Cl1) &&
                (Cl2 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_2Id_FK == Cl2) &&
                (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group) &&
                (SubGroup == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup) &&
                (Group3Id == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id) &&
                (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId)) &&
                (Lot == null || a.Warehouse_Lot.Lot == Lot) &&
                (Folio == null || Folios.Contains(a.Folio)) &&
                (NoSerie == "" || a.NoSerie.ToUpper().Contains(NoSerie.ToUpper())) &&
                (Search == "" ||
                    a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper()) ||
                    a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper()) ||
                    a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper()) ||
                    a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper()) ||
                    a.NoSerie.ToUpper().Contains(Search.ToUpper()) ||
                    a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())) &&
                a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
            );

            
            if (!isAdmin)
            {
                query = query.Where(a =>
                    (PlazaId == null || a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_PlazaId_FK == PlazaId));
            }

           
            if (users != null)
            {
                query = query.Where(a =>
                    a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users));
            }

           
            if (WithExistence == true)
            {
                query = query.Where(a =>
                    (a.CurrentQuantity > 0 && a.Warehouse_Reserved == null) ||
                    (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null) ||
                    (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                );
            }
            else
            {
                query = query.Where(a =>
                    a.CurrentQuantity <= 0 &&
                    a.Finished == true &&
                    (a.Warehouse_Reserved == null || a.Warehouse_Reserved.Quantity <= 0)
                );
            }

            return query
                .Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse)
                .OrderBy(o => o.Warehouse_Lot.Lot)
                .Skip(offset)
                .Take(limit);
        }



        public static IQueryable<Warehouse_LotItem> GetWarehouse_SlowMovement(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository
            , int CompanyId
            , int? WarehouseId
            , int? ArticleId
            , int? TypeProductId
            , int? Lot
            , int? Folio
            , bool? WithExistence
            , int? ProviderId
            )
        {
            ICollection<int> Folios = new List<int>();
            if (Folio != null)
            {
                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrens(LotItemParent.Folio, WarehouseId);
                Folios = Childrens.Select(a => a.Folio).ToList();
            }

            if (WithExistence == true)
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                        && (WarehouseId == null || a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && (
                            a.CurrentQuantity > 0
                            || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                        )
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                        && (ProviderId == null || a.Warehouse_Lot.WarehouseItem.Article.PurchaseOrderItem.Any(b => b.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                    );
            }
            else
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                        && (WarehouseId == null || a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && a.CurrentQuantity <= 0
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                        && (ProviderId == null || a.Warehouse_Lot.WarehouseItem.Article.PurchaseOrderItem.Any(b => b.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                    );
            }

        }

        public static List<Warehouse_LotItem> GetLotItemChildrens(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository, int Folio, int? WarehouseId)
        {
            List<Warehouse_LotItem> Result = new List<Warehouse_LotItem>();

            var LotItem = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
            if (LotItem.Warehouse_LotItem_Children != null && LotItem.Warehouse_LotItem_Children.Any())
            {
                foreach (var item in LotItem.Warehouse_LotItem_Children)
                {
                    if (item.Warehouse_LotItem_Children != null && item.Warehouse_LotItem_Children.Any())
                    {
                        Result.Add(item);
                        var _LotItems = GetChildrens(item.Warehouse_LotItem_Children);
                        Result.AddRange(_LotItems);
                    }
                    else
                        Result.Add(item);
                }
            }
            else
                Result.Add(LotItem);

            return Result.Where(a => (WarehouseId == null || a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)).ToList();
        }

        public static List<Warehouse_LotItem> GetLotItemChildrensMultiWarehouse(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository, int Folio,IEnumerable<int> WarehouseId)
        {
            List<Warehouse_LotItem> Result = new List<Warehouse_LotItem>();

            var LotItem = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
            if (LotItem.Warehouse_LotItem_Children != null && LotItem.Warehouse_LotItem_Children.Any())
            {
                foreach (var item in LotItem.Warehouse_LotItem_Children)
                {
                    if (item.Warehouse_LotItem_Children != null && item.Warehouse_LotItem_Children.Any())
                    {
                        Result.Add(item);
                        var _LotItems = GetChildrens(item.Warehouse_LotItem_Children);
                        Result.AddRange(_LotItems);
                    }
                    else
                        Result.Add(item);
                }
            }
            else
                Result.Add(LotItem);

            return Result.Where(a => (WarehouseId == null || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK))).ToList(); //a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)).ToList();
        }

        private static List<Warehouse_LotItem> GetChildrens(ICollection<Warehouse_LotItem> LotItems)
        {
            List<Warehouse_LotItem> Result = new List<Warehouse_LotItem>();
            foreach (var item in LotItems)
            {
                if (item.Warehouse_LotItem_Children != null && item.Warehouse_LotItem_Children.Any())
                {
                    Result.Add(item);
                    var _LotItems = GetChildrens(item.Warehouse_LotItem_Children);
                    Result.AddRange(_LotItems);
                }
                else
                    Result.Add(item);
            }

            return Result;
        }

 

        public static IQueryable<Warehouse_LotItem> GetLot(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository
            , int CompanyId
            , int? WarehouseId
            , int? ProviderId
            , int? TypeWarehouseId
            , int? ArticleId
            , int? TypeProductId
            , int? Lot
            , int? Folio
            , bool? Temporary
            , bool? IntegratedCost
            , bool? WithExistence
            )
        {
            ICollection<int> Folios = new List<int>();
            if (Folio != null)
            {
                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrens(LotItemParent.Folio, WarehouseId);
                Folios = Childrens.Select(a => a.Folio).ToList();
            }

            if (WithExistence == true)
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                        && (WarehouseId == null || a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (ProviderId == null || a.Warehouse_Lot.Warehouse_LotItem.FirstOrDefault().ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Cat_ProviderId_FK == ProviderId)
                        && (TypeWarehouseId == null || a.Warehouse_Lot.WarehouseItem.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && (Temporary == null || a.Warehouse_Lot.TemporaryImport == Temporary)
                        && (IntegratedCost == null || a.Warehouse_Lot.IntegratedCost == IntegratedCost)
                        && (
                            a.CurrentQuantity > 0
                            || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                        )
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                    );
            }
            else
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                        && (WarehouseId == null || a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (ProviderId == null || a.Warehouse_Lot.Warehouse_LotItem.FirstOrDefault().ReceptionItem.FirstOrDefault().PurchaseOrderItem.PurchaseOrder.Cat_ProviderId_FK == ProviderId)
                        && (TypeWarehouseId == null || a.Warehouse_Lot.WarehouseItem.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && (Temporary == null || a.Warehouse_Lot.TemporaryImport == Temporary)
                        && (IntegratedCost == null || a.Warehouse_Lot.IntegratedCost == IntegratedCost)
                        && a.CurrentQuantity <= 0
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                    );
            }

        }

        public static bool  ExistSerieInSpecificWarehouse(this IEntityBaseRepository<Warehouse_LotItem> _LotItemRepository,string NoSerie, int ItemId, int WarehouseId)
        {
           return _LotItemRepository.FindBy(a => a.NoSerie.Contains(NoSerie) &&
                                         a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ItemId &&
                                         a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId).Any();

        }

        public static Warehouse_LotItem GetLotItemBySerieNoTracking(this IEntityBaseRepository<Warehouse_LotItem> _LotItemRepository, string NoSerie, int ItemId, int WarehouseId, bool Finished)
        {
           return _LotItemRepository.FindBy(a => a.NoSerie.Contains(NoSerie) &&
                                         a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ItemId &&
                                         a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId &&
                                         a.Finished == Finished &&
                                         (Finished == true || a.CurrentQuantity > 0)).AsNoTracking().FirstOrDefault();
      


        }

        public static List<Warehouse_LotItem> GetLotItemBySerieNoTrackingALL(this IEntityBaseRepository<Warehouse_LotItem> _LotItemRepository, int ItemId, int WarehouseId, bool Finished)
        {
            return _LotItemRepository.FindBy(a =>
                                          a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ItemId &&
                                          a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId &&
                                          a.Finished == Finished &&
                                          (Finished == true || a.CurrentQuantity > 0)).AsNoTracking().ToList();

         
        }
        public static List<Warehouse_LotItem> GetLotItemBySerieNoTrackingEditALL(this IEntityBaseRepository<Warehouse_LotItem> _LotItemRepository, int ItemId, int WarehouseId, bool Finished)
        {
            return _LotItemRepository.FindBy(a =>
                a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ItemId &&
                a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId &&
                a.Finished == Finished &&
                (Finished == true || a.CurrentQuantity > 0) 
                 ).AsNoTracking().ToList();
        }

        public static Warehouse_LotItem GetLotItemBySerie(this IEntityBaseRepository<Warehouse_LotItem> _LotItemRepository, string NoSerie, int ItemId, int WarehouseId, bool Finished)
        {
            return _LotItemRepository.GetSingle(a => a.NoSerie.Contains(NoSerie) &&
                                          a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ItemId &&
                                          a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId &&
                                          a.Finished == Finished &&
                                          (Finished == true || a.CurrentQuantity > 0)
                                           );


        }






        public static IQueryable<Warehouse_LotItem> GetWarehouse_LotItemsV2(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository
     , int CompanyId
     , ICollection<int> WarehouseId
     , int? TypeWarehouseId
     , int? ArticleId
     , int? TypeProductId
     , int? Lot
     , int? Folio
     , bool? Temporary
     , bool? IntegratedCost
     , bool? WithExistence
     , int? ProviderId
     , int? Brand
     , int? Group
     , int? SubGroup
     , int? Clase
     , int? Cl1
     , int? Cl2
     , int? Cl3
     , int? Cl4
     , int? Cl5
     , int? users
     , int? Expiration
     , int? Group3Id
     , DateTime? DateStartExpiration
     , DateTime? DateEndExpiration
     , string NoSerie = ""
     , string Search = ""
     , List<int> GroupId = null
     , List<int> ArticleList = null
     )
        {
            WarehouseId = WarehouseId ?? new List<int>();
            GroupId = GroupId ?? new List<int>();
            ArticleList = ArticleList ?? new List<int>();

            ICollection<int> Folios = new List<int>();
            if (Folio != null)
            {
                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrensMultiWarehouse(LotItemParent.Folio, WarehouseId);
                Folios = Childrens.Select(a => a.Folio).ToList();
            }

            if (WithExistence == true)
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                        && (a.Finished == true && a.Warehouse_Reserved != null || a.Finished == false)
                        && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) //a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (TypeWarehouseId == null || a.Warehouse_Lot.WarehouseItem.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (Brand == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK == Brand)
                        && (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group)
                        ///&& (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group && (users == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users)))
                        && (users == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                        && (SubGroup == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup)
                        && (Group3Id == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                        && (Clase == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ClassId_FK == Clase)
                        && (Cl1 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_1Id_FK == Cl1)
                        && (Cl2 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_2Id_FK == Cl2)
                        && (Cl3 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_3Id_FK == Cl3)
                        && (Cl4 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_4Id_FK == Cl4)
                        && (Cl5 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_5Id_FK == Cl5)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && (Temporary == null || a.Warehouse_Lot.TemporaryImport == Temporary)
                        && ((Expiration == null || Expiration == 1) || (Expiration == 2 && a.Warehouse_Lot.Warehouse_LotItem.Any(li => li.ExpireDate >= DateStartExpiration && li.ExpireDate <= DateEndExpiration)))
                        && (IntegratedCost == null || a.Warehouse_Lot.IntegratedCost == IntegratedCost)
                        && (NoSerie == "" || NoSerie.ToUpper().Contains(a.NoSerie.ToUpper()))
                        && (Search == ""
                        || a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper())
                        || a.NoSerie.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())
                        )
                        && (GroupId.Count() == 0 || GroupId.Contains(a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK))
                        && (ArticleList.Count() == 0 || ArticleList.Contains(a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK))
                        && (
                            (a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                            || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                            || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                        )
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                        && (ProviderId == null || a.Warehouse_Lot.WarehouseItem.Article.PurchaseOrderItem.Any(b => b.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                    ).Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse).OrderBy(o => o.Warehouse_Lot.Lot);
            }
            else
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                        && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) // a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (TypeWarehouseId == null || a.Warehouse_Lot.WarehouseItem.Warehouse.Sys_TypeWarehouseId_FK == TypeWarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (Brand == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK == Brand)
                        && (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && (Temporary == null || a.Warehouse_Lot.TemporaryImport == Temporary)
                        && (IntegratedCost == null || a.Warehouse_Lot.IntegratedCost == IntegratedCost)
                        && a.CurrentQuantity <= 0
                        && a.Finished == true
                        && (users == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                        && (SubGroup == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup)
                        && (Group3Id == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                        && (Clase == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ClassId_FK == Clase)
                        && (Cl1 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_1Id_FK == Cl1)
                        && (Cl2 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_2Id_FK == Cl2)
                        && (Cl3 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_3Id_FK == Cl3)
                        && (Cl4 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_4Id_FK == Cl4)
                        && (Cl5 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_5Id_FK == Cl5)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (a.Warehouse_Reserved == null || a.Warehouse_Reserved.Quantity <= 0)
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                        && ((Expiration == null || Expiration == 1) || (Expiration == 2 && a.Warehouse_Lot.Warehouse_LotItem.Any(li => li.ExpireDate >= DateStartExpiration && li.ExpireDate <= DateEndExpiration)))
                        && (NoSerie == "" || NoSerie.ToUpper().Contains(a.NoSerie.ToUpper()))
                        && (Search == ""
                        || a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper())
                        || a.NoSerie.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())
                        )
                        && (GroupId.Count() == 0 || GroupId.Contains(a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK))
                        && (ProviderId == null || a.Warehouse_Lot.WarehouseItem.Article.PurchaseOrderItem.Any(b => b.PurchaseOrder.Cat_ProviderId_FK == ProviderId))
                     ).Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse).OrderBy(o => o.Warehouse_Lot.Lot);
            }

        }

        // se crea para inventario detalle antiguedad para no afectar lo que ya se tiene anterirmente se tomaba de orginal pero pidieron agregar fechas


        public static IQueryable<Warehouse_LotItem> GetWarehouse_LotItemsRe2(this IEntityBaseRepository<Warehouse_LotItem> _Warehouse_LotItemRepository
           , DateTime DateStart
           , DateTime DateEnd
           , int CompanyId
           , ICollection<int> WarehouseId
           , int? ArticleId
           , int? TypeProductId
           , int? Lot
           , int? Folio
           , bool? WithExistence
           , int? Brand
           , int? Cl1
           , int? Cl2
           , int? Group
           , int? SubGroup
           , int? users
           , int? Group3Id
           , int offset
           , int limit
           , string NoSerie = ""
           , string Search = "")
        {
            WarehouseId = WarehouseId ?? new List<int>();
            ICollection<int> Folios = new List<int>();
            if (Folio != null)
            {
                var LotItemParent = _Warehouse_LotItemRepository.FindBy(a => a.Folio == Folio).FirstOrDefault();
                var Childrens = _Warehouse_LotItemRepository.GetLotItemChildrensMultiWarehouse(LotItemParent.Folio, WarehouseId);
                Folios = Childrens.Select(a => a.Folio).ToList();
            }

            if (WithExistence == true)
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId &&
                        a.Created_Date >= DateStart &&
                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK))
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (Brand == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK == Brand)
                        && (Cl1 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_1Id_FK == Cl1)
                        && (Cl2 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_2Id_FK == Cl2)
                        && (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group)
                        && (users == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                        && (SubGroup == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup)
                        && (Group3Id == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && (NoSerie == "" || a.NoSerie.ToUpper().Contains(NoSerie.ToUpper()))
                        && (Search == ""
                        || a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper())
                        || a.NoSerie.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())
                        )
                        && (
                            (a.CurrentQuantity > 0 && a.Warehouse_Reserved == null)
                            || (a.CurrentQuantity > 0 && a.Warehouse_Reserved != null)
                            || (a.Warehouse_Reserved != null && a.Warehouse_Reserved.Quantity > 0)
                        )
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                    ).Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse).OrderBy(o => o.Warehouse_Lot.Lot).Skip(offset).Take(limit);
            }
            else
            {
                return _Warehouse_LotItemRepository
                    .FindBy(a =>
                        a.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId &&
                        a.Created_Date >= DateStart &&
                                            a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && (WarehouseId.Count() == 0 || WarehouseId.Contains(a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)) // a.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                        && (ArticleId == null || a.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                        && (Brand == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_BrandId_FK == Brand)
                        && (Cl1 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_1Id_FK == Cl1)
                        && (Cl2 == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_Classification_2Id_FK == Cl2)
                        && (Group == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Cat_GroupId_FK == Group)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (Lot == null || a.Warehouse_Lot.Lot == Lot)
                        && (Folio == null || Folios.Contains(a.Folio))
                        && a.CurrentQuantity <= 0
                        && a.Finished == true
                        && (users == null || a.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                        && (SubGroup == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_SubgroupId_FK == SubGroup)
                        && (Group3Id == null || a.Warehouse_Lot.WarehouseItem.Article.Cat_ThirdGroupId_FK == Group3Id)
                        && (TypeProductId == null || a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK == TypeProductId))
                        && (a.Warehouse_Reserved == null || a.Warehouse_Reserved.Quantity <= 0)
                        && a.Warehouse_Lot.WarehouseItem.Article.ArticleTypeProduct.Any(b => b.Sys_TypeProductId_FK != 6)
                        && (NoSerie == "" || a.NoSerie.ToUpper().Contains(NoSerie.ToUpper()))
                        && (Search == ""
                        || a.Warehouse_Lot.WarehouseItem.Article.Code.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Name.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Description.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.Cat_Brand.Name.ToUpper().Contains(Search.ToUpper())
                        || a.NoSerie.ToUpper().Contains(Search.ToUpper())
                        || a.Warehouse_Lot.WarehouseItem.Article.UPC.ToUpper().Contains(Search.ToUpper())
                        )
                     ).Include(i => i.Warehouse_Lot.WarehouseItem.Warehouse).OrderBy(o => o.Warehouse_Lot.Lot).Skip(offset).Take(limit);
            }

        }


       


    }


   

}
