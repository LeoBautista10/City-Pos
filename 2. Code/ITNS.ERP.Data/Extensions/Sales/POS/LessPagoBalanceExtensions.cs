using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Sales.POS;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Sales.POS
{
    public static class LessPagoBalanceExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<Model.SA_POSLessPagoBalance> _SA_POSLessPagoBalanceRepository, int CompanyId)
        {
            return (_SA_POSLessPagoBalanceRepository.GetAll().Where(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 999)+1;

            
        }
        public static IEnumerable<SA_POSLessPagoBalance> GetLessPagoBalances(
            this IEntityBaseRepository<Model.SA_POSLessPagoBalance> _SA_POSLessPagoBalanceRepository, 
            int CompanyId,
             DateTime DateStart,
             DateTime DateEnd,
            List<PayJoyBalanceStatus> Status)
        {

            if (Status == null)
                Status = new List<PayJoyBalanceStatus>();

            return _SA_POSLessPagoBalanceRepository.FindBy(a => a.Created_Date >= DateStart && 
                                                                a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &
                                                                a.Cat_CompanyId_FK == CompanyId &&
                                                                (Status.Count == 0 || Status.Contains(a.Status)))
                                                    .Include(a=>a.SA_POSLessPagoBalanceItems)
                                                    .Include(a=>a.CFDI_Invoice)
                                                    .OrderByDescending(a => a.Folio)
                                                    .ToList();



        }
    }
}
