using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class ConsolidatedExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<Consolidated> _ConsolidatedRepository)
        {
            return _ConsolidatedRepository.GetAll().Select(a => a.Folio).DefaultIfEmpty(-999).Min() - 1;
        }

        public static IQueryable<Consolidated> GetConsolidateds(
            this IEntityBaseRepository<Consolidated> _ConsolidatedRepository
            ,int CompanyId
            ,int? Folio
            ,int? WarehouseId
            ,bool Active
            )
        {
            return _ConsolidatedRepository
                .FindBy(a => 
                    a.Cat_CompanyId_FK == CompanyId
                    && a.Active == Active
                    && (Folio == null || a.Folio == Folio)
                    && (WarehouseId == null || a.WHS_WarehouseId_FK == WarehouseId)
                )
                .OrderByDescending(a => a.Folio);
        }
    }
}
