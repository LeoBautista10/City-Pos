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
   public static class PettyCashExpenseReportExtensions
    {
        public static int NextFolio(this IEntityBaseRepository<PettyCashRequest_ExpenseReport> _PettyCashRequest_ExpenseReportRepository,
            IEntityBaseRepository<CompanyStartFolio> _CompanyStartFolioRepository, int CompanyId)
        {
            var CurrentFolio = _PettyCashRequest_ExpenseReportRepository.FindBy(a => a.CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;


            if (CurrentFolio == 0)
                return _CompanyStartFolioRepository.GetSingle(a => a.Cat_CompanyId_FK == CompanyId).PettyCashRequests;
            else
                return CurrentFolio + 1;
        }

        public static List<PettyCashRequest_ExpenseReport> GetPettyCashExpenseReports(
          this IEntityBaseRepository<Model.PettyCashRequest_ExpenseReport> _PettyCashExpenseReportRepository,
          DateTime DateStart,
          DateTime DateEnd,
          int companyId,
          PettyCashRequestExpense_Status? Status,
          int? PettyCashId,
          int? UserCreatedId,
          int? Folio
          )
        {
            if (Folio != null)
                return _PettyCashExpenseReportRepository.FindBy(a => a.Folio == Folio).ToList();

            return _PettyCashExpenseReportRepository.FindBy(a =>
                                                       a.Created_Date >= DateStart &&
                                                       a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                       a.CompanyId_FK == companyId &&
                                                       (PettyCashId == null || a.PettyCashRequests.PettyCashId_FK == PettyCashId.Value) &&
                                                       (UserCreatedId == null || a.Created_User == UserCreatedId) &&
                                                       (Status == null || a.Status == Status)
                                                       ).ToList();

        }

        public static List<PettyCashRequest_ExpenseReport> GetPettyCashExpenseReportsManager(
       this IEntityBaseRepository<Model.PettyCashRequest_ExpenseReport> _PettyCashExpenseReportRepository,
       DateTime DateStart,
       DateTime DateEnd,
       int companyId,
       PettyCashRequestExpense_Status? Status,
       List<int> PettyCashId,
    
       int? Folio
       )
        {
            if (Folio != null)
                return _PettyCashExpenseReportRepository.FindBy(a => a.Folio == Folio).ToList();

            return _PettyCashExpenseReportRepository.FindBy(a =>
                                                       a.Created_Date >= DateStart &&
                                                       a.Created_Date < DbFunctions.AddDays(DateEnd, 1) &&
                                                       a.CompanyId_FK == companyId &&
                                                       (PettyCashId.Count==0 || PettyCashId.Contains( a.PettyCashRequests.PettyCashId_FK)) &&
                                                  
                                                       (Status == null || a.Status == Status)
                                                       ).ToList();

        }
    }
}
