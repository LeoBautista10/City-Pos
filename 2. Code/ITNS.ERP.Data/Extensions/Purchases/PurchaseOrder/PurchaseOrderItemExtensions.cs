using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class PurchaseOrderItemExtensions
    {
        public static IQueryable<PurchaseOrderItem> GetPurchaseOrderItems(
            this IEntityBaseRepository<PurchaseOrderItem> _PurchaseOrderItemRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? ProviderId
            ,int? CurrencyId
            ,int? ArticleId
            ,int? StatusId
            ,int? OCId
            ,int? Buyer
            , int? BuyerInitials
            , int? Cl1
            , int? Cl2
            , int? Cl3
            , int? Cl4
            , int? Cl5
            ,int? users
            ,int? GroupId
            ,int? SubgroupId
            ,int? ClassId 
            )
        {
            return _PurchaseOrderItemRepository
                .FindBy(a =>
                    a.PurchaseOrder.Created_Date >= DateStart
                    && a.PurchaseOrder.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.PurchaseOrder.Cat_CompanyId_FK == CompanyId
                    && (ProviderId == null || a.PurchaseOrder.Cat_ProviderId_FK == ProviderId)
                    && (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId)
                    && (SubgroupId == null || a.Article.Cat_SubgroupId_FK == SubgroupId)
                    && (ClassId == null || a.Article.Cat_ClassId_FK == ClassId)
                    && (CurrencyId == null || a.PurchaseOrder.Quotation.Cat_CurrencyId_FK == CurrencyId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (StatusId == null || a.PurchaseOrder.Sys_PurchaseStatusId_FK == StatusId)
                    && (OCId == null || a.PO_PurchaseOrderId_FK == OCId)///(OC == null || a.PurchaseOrder.Folio == OC)
                    && (Buyer == null || a.PurchaseOrder.User.Id == Buyer)
                    && (BuyerInitials == null || a.Cat_BuyerId_FK == BuyerInitials)
                    && (Cl1 == null || a.Article.Cat_Classification_1Id_FK==Cl1)
                    && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                    && (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3)
                    && (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4)
                    && (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5)
                    && (users == null || a.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users)
                 
                    )
                )
                .OrderByDescending(a => a.PurchaseOrder.Folio);
        }


        public static IQueryable<PurchaseOrderItem> GetPurchaseOrderItemsQuotesPrices(
            this IEntityBaseRepository<PurchaseOrderItem> _PurchaseOrderItemRepository 
            , int CompanyId
            , int? ProviderId
            , int? CurrencyId
            , int? ArticleId
            , int? StatusId
            , int? OCId
            , int? Buyer
            , int? BuyerInitials
            , int? Cl1
            , int? Cl2
            , int? Cl3
            , int? Cl4
            , int? Cl5
            , int? users
            , int? GroupId
            , int? SubgroupId
            , int? ClassId
            , List<int> ResultCMP
            , List<int> ArtcileIds
            )
        {
            var resultDAta= _PurchaseOrderItemRepository
                .FindBy(a => 
                     a.PurchaseOrder.Cat_CompanyId_FK == CompanyId
                     && a.PurchaseOrder.ArticleService== true
                     && a.PurchaseOrder.Sys_PurchaseStatusId_FK !=26
                     && a.PurchaseOrder.City != null
                    && (ProviderId == null || a.PurchaseOrder.Cat_ProviderId_FK == ProviderId)
                    && (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId)
                    && (SubgroupId == null || a.Article.Cat_SubgroupId_FK == SubgroupId)
                    && (ClassId == null || a.Article.Cat_ClassId_FK == ClassId)
                    && (CurrencyId == null || a.PurchaseOrder.Quotation.Cat_CurrencyId_FK == CurrencyId)
                    && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
                    && (StatusId == null || a.PurchaseOrder.Sys_PurchaseStatusId_FK == StatusId)
                    && (OCId == null || a.PO_PurchaseOrderId_FK == OCId)///(OC == null || a.PurchaseOrder.Folio == OC)
                    && (Buyer == null || a.PurchaseOrder.User.Id == Buyer)
                    && (BuyerInitials == null || a.Cat_BuyerId_FK == BuyerInitials)
                    && (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1)
                    && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
                    && (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3)
                    && (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4)
                    && (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5)
                    && (users == null || a.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                    &&(a.PurchaseOrder.Received== null || a.PurchaseOrder.Received==false  
                     || (ResultCMP.Contains(a.PO_PurchaseOrderId_FK) /*&& ArtcileIds.Contains(a.Cat_ArticleId_FK.Value)*/)
                    ) 
                )
                .OrderByDescending(a => a.PurchaseOrder.Folio);
            return resultDAta;
        }




        public static IQueryable<PurchaseOrderItem> GetPurchaseOrderItemsDetail(
           this IEntityBaseRepository<PurchaseOrderItem> _PurchaseOrderItemRepository
           , DateTime DateStart
           , DateTime DateEnd
           , int CompanyId
           , int? ProviderId
           , int? CurrencyId
           , int? ArticleId
           , int? StatusId
           , int? OCId
           , int? Buyer
           , int? BuyerInitials
           , int? Cl1
           , int? Cl2
           , int? Cl3
           , int? Cl4
           , int? Cl5
           , int? users
           , int? GroupId
           , int? SubgroupId
           , int? ClassId
           , int? Group3Id
           , int? BrandId
           )
        {
            return _PurchaseOrderItemRepository
    .FindBy(a =>
        a.PurchaseOrder.Created_Date >= DateStart
        && a.PurchaseOrder.Created_Date < DbFunctions.AddDays(DateEnd, 1)
        && a.PurchaseOrder.Cat_CompanyId_FK == CompanyId
        && (ProviderId == null || a.PurchaseOrder.Cat_ProviderId_FK == ProviderId)
        && (GroupId == null || a.Article.SubGroup.Cat_GroupId_FK == GroupId)
        && (SubgroupId == null || a.Article.Cat_SubgroupId_FK == SubgroupId)
        && (Group3Id == null || a.Article.Cat_ThirdGroupId_FK == Group3Id)
        && (ClassId == null || a.Article.Cat_ClassId_FK == ClassId)
        && (CurrencyId == null || a.PurchaseOrder.Quotation.Cat_CurrencyId_FK == CurrencyId)
        && (ArticleId == null || a.Cat_ArticleId_FK == ArticleId)
        && (StatusId == null || a.PurchaseOrder.Sys_PurchaseStatusId_FK == StatusId)
        && (OCId == null || a.PO_PurchaseOrderId_FK == OCId)
        && (Buyer == null || a.PurchaseOrder.User.Id == Buyer)
        && (BuyerInitials == null || a.Cat_BuyerId_FK == BuyerInitials)
        && (Cl1 == null || a.Article.Cat_Classification_1Id_FK == Cl1)
        && (Cl2 == null || a.Article.Cat_Classification_2Id_FK == Cl2)
        && (Cl3 == null || a.Article.Cat_Classification_3Id_FK == Cl3)
        && (Cl4 == null || a.Article.Cat_Classification_4Id_FK == Cl4)
        && (Cl5 == null || a.Article.Cat_Classification_5Id_FK == Cl5)
        && (BrandId==null || a.Article.Cat_BrandId_FK== BrandId)
        && (users == null || a.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
     
    )
    .OrderByDescending(a => a.PurchaseOrder.Folio);

        }

    }
}
