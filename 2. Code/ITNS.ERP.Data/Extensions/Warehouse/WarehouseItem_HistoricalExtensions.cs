using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class WarehouseItem_HistoricalExtensions
    {
        public static IQueryable<WarehouseItem_Historical> GetWarehouseItem_Historicals(
            this IEntityBaseRepository<WarehouseItem_Historical> _WarehouseItem_HistoricalRepository
            ,int CompanyId
            ,DateTime Date
            ,int? WarehouseId
            ,int? ArticleId
            ,int? users
            )
        {
            return _WarehouseItem_HistoricalRepository
                .FindBy(a =>
                    a.Year == Date.Year
                    && a.Month == Date.Month
                    && a.Day == Date.Day
                    && (WarehouseId == null || a.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                    && a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                    && (ArticleId == null || a.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                    && (users == null || a.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                )
                .OrderBy(a => a.WarehouseItem.WHS_WarehouseId_FK).ThenBy(a => a.WarehouseItem.Cat_ArticleId_FK);
        }
    }
}
