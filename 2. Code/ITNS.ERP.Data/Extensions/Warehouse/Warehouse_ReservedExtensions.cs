using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class Warehouse_ReservedExtensions
    {
        public static IQueryable<Warehouse_Reserved> GetWarehouse_Reserveds(
            this IEntityBaseRepository<Warehouse_Reserved> _Warehouse_ReservedRepository
            ,int CompanyId
            ,int? WarehouseId
            ,int? ArticleId
            ,int? Folio
            ,int? users
            )
        {
            return _Warehouse_ReservedRepository
                .FindBy(a =>
                    a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                    && (ArticleId == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                    && (Folio == null || a.Warehouse_LotItem.Folio == Folio)
                    && (users == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                    && a.Quantity > 0
                )
                .OrderBy(a => a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK);
        }
    }
}
