using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class DocumentWarehouseExtensions
    {
        public static int NextFolio(
            this IEntityBaseRepository<DocumentWarehouse> _DocumentWarehouseRepository
            , IEntityBaseRepository<Company> _CompanyRepository
            , int CompanyId
            )
        {
            int Folio = _DocumentWarehouseRepository.FindBy(a => a.Cat_CompanyId_FK == CompanyId).Select(a => a.Folio).DefaultIfEmpty(0).Max();
            if (Folio != 0)
                return Folio + 1;
            else
                return _CompanyRepository.GetSingle(a => a.Id == CompanyId).CompanyStartFolio.DocumentWarehouse;
        }

        public static IQueryable<DocumentWarehouse> GetDocumentWarehouses(
            this IEntityBaseRepository<DocumentWarehouse> _DocumentWarehouseRepository
            ,DateTime DateStart
            ,DateTime DateEnd
            ,int CompanyId
            ,int? LocationId
            ,int? DepartmentId
            ,int? WarehouseId
            ,int? StatusId
            )
        {
            return _DocumentWarehouseRepository
                    .FindBy(a => a.Created_Date >= DateStart
                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                        && a.Cat_CompanyId_FK == CompanyId
                        && (LocationId == null || a.Cat_LocationId_FK == LocationId)
                        && (DepartmentId == null || a.Cat_DepartmentId_FK == DepartmentId)
                        && (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                        && (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                        && (StatusId == null || a.Sys_DocumentWarehouseStatusId_FK == StatusId)
                    )
                    .OrderByDescending(a => a.Folio);
        }
    }
}
