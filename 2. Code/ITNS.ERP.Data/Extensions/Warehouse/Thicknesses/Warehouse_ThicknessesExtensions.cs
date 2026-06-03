using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class Warehouse_ThicknessesExtensions
    {
        public static IQueryable<Warehouse_Thicknesses> GetWarehouse_Thicknesses(
            this IEntityBaseRepository<Warehouse_Thicknesses> _Warehouse_ThicknessesRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? WarehouseId
            ,int? ArticleId
            ,int? LotItemFolio
            ,int? DcWFolio
            )
        {
            return _Warehouse_ThicknessesRepository
                .FindBy(a =>
                    a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK == WarehouseId)
                    && (ArticleId == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                    && (LotItemFolio == null || a.Warehouse_LotItem.Folio == LotItemFolio)
                    && (DcWFolio == null || a.DocumentWarehouse.Folio == DcWFolio)
                );
        }
    }
}
