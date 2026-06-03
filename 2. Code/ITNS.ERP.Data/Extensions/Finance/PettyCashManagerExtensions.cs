using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Model.System.enums.Finance;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Data.Extensions.Finance
{
   public static class PettyCashManagerExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<PettyCash_MgrExpenseReport> _PettyCashRequestsRepository,
            IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _PettyCashRequestsRepository.FindBy(a => a.CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;


            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).PettyCashRequests;
            else
                return CurrentFolio + 1;
        }


        public static List<PettyCash_MgrExpenseReport> GetMgrExpenseReport(
            this IEntityBaseRepository<PettyCash_MgrExpenseReport> _PettyCashRequestsrepository,
            DateTime DateStart,
            DateTime DateEnd,
            int companyId,
            int? PettyCashId,
            int? Folio,
            PettyCashRequestExpense_Status? Status,
            int? UserCreatedId
            )
        {
            if (Folio != null)
                return _PettyCashRequestsrepository.FindBy(a => a.Folio == Folio).ToList();

            return _PettyCashRequestsrepository.FindBy(a =>
                                                       a.Created_Date >= DateStart &&
                                                       a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                       a.CompanyId_FK == companyId &&
                                                       (PettyCashId == null || a.PettyCashId_FK == PettyCashId.Value) &&
                                                       (Folio == null || a.Folio == Folio.Value) &&
                                                       (Status == null || a.Status == Status) &&
                                                       
                                                       (UserCreatedId == null || a.Created_User == UserCreatedId)
                                                       ).ToList();
        }

    }
}
