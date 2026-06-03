using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class InventoryExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<Inventory> _InventoryRepository, int? WarehouseId)
        {
            return _InventoryRepository.FindBy(a => a.WHS_WarehouseId_FK == WarehouseId).Select(a => a.Folio).DefaultIfEmpty(0).Max() + 1;
        }


        public static int NextFolioAudit(this IEntityBaseRepository<Inventory> _InventoryRepository, int? WarehouseId, int inventorytype)
        {
           
            var inventories = _InventoryRepository.FindBy(a => a.Sys_TypeInventoryId_FK == inventorytype );

            if (inventories == null || !inventories.Any())
            {
                return _InventoryRepository.FindBy(a => a.Sys_TypeInventoryId_FK == inventorytype)
                                            .Select(a => a.Folio)
                                            .DefaultIfEmpty(0)
                                            .Max() + 1;
            }

          
            return inventories.Select(a => a.Folio)
                              .DefaultIfEmpty(0)
                              .Max() + 1;
        }







        public static bool CountingInventory(this IEntityBaseRepository<Inventory> _InventoryRepository, int? WarehouseId)
        {
            return _InventoryRepository.FindBy(a => a.WHS_WarehouseId_FK == WarehouseId && a.Sys_InventoryStatusId_FK < 5).Any();
        }
        public static bool CountingInventoryAudit(this IEntityBaseRepository<Inventory> _InventoryRepository, int? WarehouseId, int? TypeInventory)
        {
           
            bool hasOpenPreInventory = _InventoryRepository.GetAll().Any(a => a.WHS_WarehouseId_FK == WarehouseId && a.Sys_TypeInventoryId_FK == 5&& a.Sys_InventoryStatusId_FK < 5);

            
            bool hasAuditInventory = _InventoryRepository.GetAll().Any(a => a.WHS_WarehouseId_FK == WarehouseId && a.Sys_TypeInventoryId_FK == 4 && a.Sys_InventoryStatusId_FK < 5);

            
            if (TypeInventory == 5 && !hasOpenPreInventory)
            {
                return false; 
            }

            
            if (TypeInventory == 4 && !hasAuditInventory)
            {
                return false; 
            }

            return true;
        }



        public static IQueryable<Inventory> GetInventories(
            this IEntityBaseRepository<Inventory> _InventoryRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int? WarehouseId
            ,int? Status
            ,int? Zone
            ,int? Division
            ,int? State
            ,int? City
            ,int? Plaza
            , int? TypeInventory
            )
        {
            return _InventoryRepository
                .FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                    && (Status == null || a.Sys_InventoryStatusId_FK == Status)
                    && (Zone == null || a.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || a.Warehouse.Cat_DivisionId_FK == Division)
                    && (State == null || a.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || a.Warehouse.Cat_CityId_FK == City)
                    && (Plaza == null || a.Warehouse.Cat_PlazaId_FK == Plaza)
                    &&(TypeInventory==null || a.Sys_TypeInventoryId_FK==TypeInventory )
                );
        }

        public static IEnumerable<Inventory> GetInventories(
    this IEntityBaseRepository<Inventory> _InventoryRepository
    , DateTime DateStart
    , DateTime DateEnd
    , int? WarehouseId
    , List<int> Status
    , int? Zone
    , int? Division
    , int? State
    , int? City
    , int? Plaza
    , int? TypeInventory
    , int? Id
    )
        {

            if (Id != null)
               return _InventoryRepository.FindBy(a => a.Id == Id).AsNoTracking();
            

            if (Status == null)
                Status = new List<int>();

            return _InventoryRepository
                .FindBy(a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                    && (Status.Count == 0 || Status.Contains(a.Sys_InventoryStatusId_FK))
                    && (Zone == null || a.Warehouse.Cat_ZoneId_FK == Zone)
                    && (Division == null || a.Warehouse.Cat_DivisionId_FK == Division)
                    && (State == null || a.Warehouse.City.Cat_StateId_FK == State)
                    && (City == null || a.Warehouse.Cat_CityId_FK == City)
                    && (Plaza == null || a.Warehouse.Cat_PlazaId_FK == Plaza)
                    && (TypeInventory == null || a.Sys_TypeInventoryId_FK == TypeInventory)
                ).AsNoTracking();
        }
    }
}

