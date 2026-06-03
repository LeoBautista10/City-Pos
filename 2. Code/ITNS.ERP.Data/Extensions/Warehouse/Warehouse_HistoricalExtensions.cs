using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class Warehouse_HistoricalExtensions
    {
        public static IQueryable<Warehouse_Historical> GetWarehouse_Historicals(
            this IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            , List<int> WarehouseId
            , int? ArticleId
            ,int? HistoricalTypeMovementId
            ,int? Folio
            ,bool? Temporary
            ,int? users
            ,string NoSerie = ""
            )
        {
            return _Warehouse_HistoricalRepository
                .FindBy(a =>
                    a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    // && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId.Count == 0  || WarehouseId.Contains(a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK))
                    && (ArticleId == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                    && (HistoricalTypeMovementId == null || a.Sys_HistoricalTypeMovementId_FK == HistoricalTypeMovementId)
                    && (Folio == null || a.Warehouse_LotItem.Folio == Folio)
                    && (NoSerie == "" || a.Warehouse_LotItem.NoSerie.ToUpper().Contains(NoSerie.ToUpper()))
                    && (Temporary == null || a.Warehouse_LotItem.Warehouse_Lot.TemporaryImport == Temporary)
                    && (users == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                ).Include(i => i.WarehouseItem.Warehouse).OrderBy(a => a.Id);
             
        }

        public static IQueryable<Warehouse_Historical> GetWarehouse_Historicals(
                this IEntityBaseRepository<Warehouse_Historical> _Warehouse_HistoricalRepository
                , DateTime DateStart
                , DateTime DateEnd
                , int CompanyId
                , List<int> WarehouseId
                , int? ArticleId
                , List<int> HistoricalTypeMovementId
                , int? Folio
                , bool? Temporary
                , int? users
            , string NoSerie = ""
                )
        {
            return _Warehouse_HistoricalRepository
                .FindBy(a =>
                    a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Warehouse.Cat_CompanyId_FK == CompanyId
                    && (WarehouseId.Count == 0  || WarehouseId.Contains( a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.WHS_WarehouseId_FK))
                    && (ArticleId == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Cat_ArticleId_FK == ArticleId)
                    && (HistoricalTypeMovementId.Count == 0 || HistoricalTypeMovementId.Contains(a.Sys_HistoricalTypeMovementId_FK))
                    && (Folio == null || a.Warehouse_LotItem.Folio == Folio)
                    && (NoSerie == "" || a.Warehouse_LotItem.NoSerie.ToUpper().Contains(NoSerie.ToUpper()))
                    && (Temporary == null || a.Warehouse_LotItem.Warehouse_Lot.TemporaryImport == Temporary)
                    && (users == null || a.Warehouse_LotItem.Warehouse_Lot.WarehouseItem.Article.SubGroup.Group.UserGroup.Any(b => b.Admin_UserId_FK == users))
                ).Include(i=> i.WarehouseItem.Warehouse).OrderBy(a => a.Id);
        }
    }
}
