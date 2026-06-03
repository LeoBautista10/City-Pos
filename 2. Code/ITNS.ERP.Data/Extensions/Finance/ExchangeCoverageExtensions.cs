using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Finance
{
    public static class ExchangeCoverageExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<ExchangeCoverage> _ExchangeCoverageRepository, int CompanyId)
        {
            var CurrentFolio = _ExchangeCoverageRepository.GetAll().Where(a => a.CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return 1;
            else
                return CurrentFolio + 1;
        }

        public static IEnumerable<ExchangeCoverage> GetExchangeCoverage(
         this IEntityBaseRepository<ExchangeCoverage> _ExchangeCoverageRepository
         , DateTime DateStart
         , DateTime DateEnd
         , int? CompanyId
         , int Active
         , int? POId
         )
        {
            bool? Active1 = null;

            switch (Active)
            {
                case 1: Active1 = true; break;
                case 2: Active1 = false; break;
                case 3: Active1 = null; break;
            }

            var Result = _ExchangeCoverageRepository.FindBy(
                                                    a => a.Created_Date >= DateStart
                                                        && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) 
                                                        && (CompanyId == null || a.CompanyId_FK == CompanyId)
                                                        &&(Active1==null || a.Active==Active1)  
                                                        && (POId==null || a.PurchaseOrderExternal.Any(b=>b.Id==POId.Value) )
                                                        )
                                                        .Include(a=>a.Currency)
                                                        .OrderByDescending(a => a.Created_Date);

            return Result;
        }

    }
}
