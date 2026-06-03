using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class PlanningHeadExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<PlanningHead> _PlanningHeadRequestRepository,
                IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _PlanningHeadRequestRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).Sale;
            else
                return CurrentFolio + 1;
        }
    }
}
