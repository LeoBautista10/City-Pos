using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions.Finance
{
    public static class PerDiemFormatExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<TravelExpenses> _PerDiemFormatRepository,
        IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _PerDiemFormatRepository.GetAll().Where(a => a.CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).HelpDesk.Value;
            else
                return CurrentFolio + 1;
        }

        public static List<TravelExpenses> GetTravelExpenses(
      this IEntityBaseRepository<Model.TravelExpenses> _PerDiemFormatRepository,
      DateTime DateStart,
      DateTime DateEnd,
      int companyId,
      int? UserCreatedId,
      int? Folio,
     List<TravelExpensesStatus> Status
      )
        {
            if (Folio != null)
                return _PerDiemFormatRepository.FindBy(a => a.Folio == Folio).ToList();

            return _PerDiemFormatRepository.FindBy(a =>
                                                       a.Created_Date >= DateStart &&
                                                       a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                       a.CompanyId_FK == companyId &&
                                                       (UserCreatedId == null || a.Created_User == UserCreatedId) &&
                                                       (Status.Count==0 ||Status.Contains( a.Status ))
                                                       ).ToList();

        }

    }
}
