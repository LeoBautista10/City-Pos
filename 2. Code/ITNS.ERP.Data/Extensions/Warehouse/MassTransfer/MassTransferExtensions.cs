using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class MassTransferExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<MassTransfer> _MassTransferRepository
            , IEntityBaseRepository<Company> _CompanyRepository
            , int CompanyId
            )
        {
            int Folio = _MassTransferRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max();
            if (Folio != 0)
                return Folio + 1;
            else
                return _CompanyRepository.GetSingle(a => a.Id == CompanyId).CompanyStartFolio.MassTransfer;
        }

        public static IQueryable<MassTransfer> GetMassTransfers(
            this IEntityBaseRepository<MassTransfer> _MassTransferRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? Folio
            ,int? StatusId
            ,int? Warehouse_Start
            ,int? Warehouse_End
            , int? Type

            )
        {
            return _MassTransferRepository
                    .FindBy(a => a.Created_Date >= DateStart
                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.Cat_CompanyId_FK == CompanyId
                        && (StatusId == null || a.Sys_MassTransferStatusId_FK == StatusId)
                        && (Type == null || a.Sys_TypeMassTransferId_FK == Type)
                        && (Folio == null || a.Folio == Folio)
                        && (Warehouse_Start == null || a.WHS_Start_WarehouseId_FK == Warehouse_Start)
                        && (Warehouse_End == null || a.WHS_End_WarehouseId_FK == Warehouse_End)
                    )
                    .OrderByDescending(a => a.Folio);
        }

        public static IQueryable<MassTransfer> GetMassTransfers(
           this IEntityBaseRepository<MassTransfer> _MassTransferRepository
           , DateTime DateStart
           , DateTime DateEnd
           , int CompanyId
           , int? Folio
           , List<int> StatusId
           , int? Warehouse_Start
           , int? Warehouse_End
           , int? Type
           , List<int> AuthorizedWarehousesToView
           )
        {

            if (StatusId == null)
                StatusId = new List<int>();

            //if(Warehouse_Start!=null && Warehouse_End != null)
            //{

            //    return _MassTransferRepository
            //            .FindBy(a => a.Created_Date >= DateStart
            //                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
            //                && a.Cat_CompanyId_FK == CompanyId
            //                && (StatusId.Count == 0 ||   StatusId.Contains(a.Sys_MassTransferStatusId_FK))
            //                && (Type == null || a.Sys_TypeMassTransferId_FK == Type)
            //                && (Folio == null || a.Folio == Folio)
            //               && (AuthorizedWarehousesToView.Contains(a.WHS_Start_WarehouseId_FK) || AuthorizedWarehousesToView.Contains(a.WHS_End_WarehouseId_FK))
                           
            //            )
            //            .OrderByDescending(a => a.Folio);
            //}
            //else
            //{
                return _MassTransferRepository
                    .FindBy(a => a.Created_Date >= DateStart
                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.Cat_CompanyId_FK == CompanyId
                        && (StatusId.Count == 0 || StatusId.Contains(a.Sys_MassTransferStatusId_FK))
                        && (Type == null || a.Sys_TypeMassTransferId_FK == Type)
                        && (Folio == null || a.Folio == Folio)
                        && (Warehouse_Start == null || a.WHS_Start_WarehouseId_FK == Warehouse_Start)
                        && (Warehouse_End == null || a.WHS_End_WarehouseId_FK == Warehouse_End)
                        && (AuthorizedWarehousesToView.Contains(a.WHS_Start_WarehouseId_FK) || AuthorizedWarehousesToView.Contains(a.WHS_End_WarehouseId_FK))
                    )
                    .OrderByDescending(a => a.Folio);
           // }
            
        }


    }
}
