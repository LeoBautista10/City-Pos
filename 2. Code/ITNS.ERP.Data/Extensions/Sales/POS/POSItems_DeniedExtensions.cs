using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions
{
    public static class POSItems_DeniedExtensions
    {
        public static IEnumerable<POSItems_Denied> GetItems_Denied(
     this IEntityBaseRepository<POSItems_Denied> _POSItems_DeniedRepository
     , DateTime DateStart
     , DateTime DateEnd
     , int? CustomerId
     , int CompanyId
     , int? WarehouseId
     , int? PlazaId
     , int? ZoneId
     )
        {
            


            return _POSItems_DeniedRepository
                .FindBy(
                    a => a.Created_Date >= DateStart
                    && a.Created_Date < DbFunctions.AddDays(DateEnd, 1)
                    && (CustomerId == null || a.Cat_CustomerId_FK == CustomerId)
                    && (WarehouseId == null || a.Cat_WarehouseId_FK == WarehouseId)
                    && (PlazaId==null || a.Warehouse.Cat_PlazaId_FK==PlazaId)
                    && (ZoneId==null || a.Warehouse.Cat_ZoneId_FK==ZoneId)
                    && a.Cat_CompanyId_FK == CompanyId
                ).OrderByDescending(a => a.Created_Date);
        }
    }
}
