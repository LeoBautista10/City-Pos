using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Data.Entity;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class PlanningMachineRecordExtensions
    {
        public static IQueryable<PlanningMachineRecord> GetDefectives(
            this IEntityBaseRepository<PlanningMachineRecord> _PlanningMachineRecordRepository
            ,DateTime? DateStart
            ,DateTime? DateEnd
            ,int CompanyId
            ,int? MachineId
            ,int? Year
            ,int? Week
            )
        {
            return _PlanningMachineRecordRepository
                .FindBy(a => (DateStart == null || a.Created_Date >= DateStart)
                    && (DateEnd == null || a.Created_Date < DbFunctions.AddDays(DateEnd, 1))
                    && a.PlanningMachine.PlanningHead.Cat_CompanyId_FK == CompanyId
                    && (MachineId == null || a.PlanningMachine.Cat_MachineId_FK == MachineId)
                    && (Year == null || a.PlanningMachine.PlanningWeek.Year == Year)
                    && (Week == null || a.PlanningMachine.PlanningWeek.Week == Week)
                    && a.Defective > 0
                )
                .OrderByDescending(a => a.PlanningMachine.PlanningWeek.Year).ThenBy(a => a.PlanningMachine.PlanningWeek.Week);
        }
    }
}
