using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class Warehouse_Reserved_HistoricalExtensions
    {
        public static IQueryable<Warehouse_Reserved_Historical> GetWarehouse_Reserved_Historicals(
            this IEntityBaseRepository<Warehouse_Reserved_Historical> _Warehouse_Reserved_HistoricalRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? WarehouseId
            ,int? ArticleId
            ,int? HistoricalTypeMovementId
            ,int? Folio
            ,int? users
            )
        {
            return _Warehouse_Reserved_HistoricalRepository
                .FindBy(a =>
                    a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId == null || a.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                    && (ArticleId == null || a.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                    && (HistoricalTypeMovementId == null || a.Sys_HistoricalTypeMovementId_FK == HistoricalTypeMovementId)
                    && (Folio == null || a.Warehouse_Reserved.Warehouse_LotItem.Folio == Folio)
                    && (users == null || a.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                )
                .OrderBy(a => a.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK)
                .ThenBy(a => a.Warehouse_Reserved.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK)
                .ThenBy(a => a.Created_Date);
        }
    }
}
