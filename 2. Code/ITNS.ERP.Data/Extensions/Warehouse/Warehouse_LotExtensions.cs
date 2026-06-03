using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class Warehouse_LotExtensions
    {
        public static int NextLot(this IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotItemRepository, int CompanyId)
        {
            return _Warehouse_LotItemRepository.FindBy(a => a.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId).Select(a => a.Lot).DefaultIfEmpty(0).Max() + 1;
        }

        public static IQueryable<Warehouse_Lot> GetAvalaibleLotsByItem(
            this IEntityBaseRepository<Warehouse_Lot> _Warehouse_LotItemRepository
            , int WarehouseId
            , int ArticleId
            )
        {
            var data = _Warehouse_LotItemRepository.FindBy(a =>
                          a.WarehouseItem.Cat_ArticleId_FK == ArticleId
                          && a.WarehouseItem.WHS_WarehouseId_FK == WarehouseId
                          && a.Warehouse_LotItem.Any(b => b.CurrentQuantity > 0 && b.Consolidated != true && !b.Finished)
                          && a.IntegratedCost == true
                     )
                     .OrderBy(a => a.Lot);

            return data;
        }
    }
}
