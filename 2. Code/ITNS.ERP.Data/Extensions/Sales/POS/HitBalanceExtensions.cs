using ITNS.ERP.Data.Repositories;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Sales.POS
{
    public static class HitBalanceExtensions
    {

        public static int NextFolio(this IEntityBaseRepository<Model.SA_POSHitBalance> _SA_POSHitBalanceRepository, int CompanyId)
        {
            return (_SA_POSHitBalanceRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 999) + 1;
        }
        public static IEnumerable<Model.SA_POSHitBalance> GetHitBalances(
           this IEntityBaseRepository<Model.SA_POSHitBalance> _SA_POSHitBalanceRepository,
           int CompanyId,
            DateTime DateStart,
            DateTime DateEnd)
        {
            return _SA_POSHitBalanceRepository.FindBy(
                 a => a.Created_Date >= DateStart
                                                && a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &
                                                a.Cat_CompanyId_FK == CompanyId 
                                            ).OrderByDescending(a => a.Folio)
                                              .ToList();
        }

    }
}
