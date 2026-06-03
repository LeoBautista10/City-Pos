using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class ReceptionItemExtensions
    {
        public static IQueryable<ReceptionItem> GetReceptionItems(
            this IEntityBaseRepository<ReceptionItem> _ReceptionItemRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? ProviderId
            ,int? ArticleId
            ,int? users
            )
        {
            return _ReceptionItemRepository
                .FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Reception.Cat_CompanyId_FK == CompanyId
                    && (ProviderId == null || a.Reception.PurchaseOrder.Cat_ProviderId_FK == ProviderId)
                    && (ArticleId == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                    && (users == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                )
                .OrderByDescending(a => a.Reception.Folio);
        }

        public static IQueryable<ReceptionItem> GetReceptionItems2(
           this IEntityBaseRepository<ReceptionItem> _ReceptionItemRepository
           , DateTime DateStart
           , DateTime DateEnd
           , int CompanyId
           , int? ProviderId
           , int? ArticleId
            , int? PurchaseOrderId
           )
        {
            return _ReceptionItemRepository
                .FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Reception.Cat_CompanyId_FK == CompanyId
                    && (ProviderId == null || a.Reception.PurchaseOrder.Cat_ProviderId_FK == ProviderId)
                    && (ArticleId == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                    &&(PurchaseOrderId==null || a.PurchaseOrderItem.PO_PurchaseOrderId_FK==PurchaseOrderId)
                    && a.Hidden

                )
                .OrderByDescending(a => a.Reception.Folio);
        }
    }
}
