using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using System;
using System.Globalization;
using System.Linq;

namespace ITNS.ERP.Data.Extensions
{
    public static class PlanningMachineExtensions
    {
        public static IQueryable<PlanningMachine> GetPlanned(this IEntityBaseRepository<PlanningMachine> _PlanningMachineRepository, DateTime Date)
        {
            int WeekNumber = CultureInfo.CurrentUICulture.Calendar.GetWeekOfYear(Date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            if (WeekNumber == 53)
                WeekNumber = 1;
            int Year = Date.Year;

            return _PlanningMachineRepository
                .FindBy(a =>
                    a.Scheduled == null
                    && a.PlanningWeek.Week == WeekNumber
                    && a.PlanningWeek.Year == Year
                    );
        }

        public static IQueryable<PlanningMachine> GetScheduled(this IEntityBaseRepository<PlanningMachine> _PlanningMachineRepository, DateTime Date)
        {
            int WeekNumber = CultureInfo.CurrentUICulture.Calendar.GetWeekOfYear(Date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            if (WeekNumber == 53)
                WeekNumber = 1;
            int Year = Date.Year;
            //var CurrentCulture = CultureInfo.CurrentCulture;
            //var WeekNumber = CurrentCulture.Calendar.GetWeekOfYear(Date
            //    ,CurrentCulture.DateTimeFormat.CalendarWeekRule
            //    ,CurrentCulture.DateTimeFormat.FirstFourDayWeekOfWeek) - 1;

            //int monday = DayOfWeek.Monday - Date.DayOfWeek;
            //DateTime Monday = Date.AddDays(monday);
            //DateTime Sunday = Monday.AddDays(6);

            return _PlanningMachineRepository
                .FindBy(a =>
                    a.Scheduled == true
                    && a.PlanningWeek.Week == WeekNumber
                    && a.PlanningWeek.Year == Year
                    );
        }

        public static bool ExistsDailyEntry(this IEntityBaseRepository<PlanningMachine> _PlanningMachineRepository, int HeadId)
        {
            bool Exists = false;

            var Result = _PlanningMachineRepository.FindBy(a => a.Pln_PlanningHeadId_FK == HeadId);
            if (Result != null)
            {
                if (Result.Any(a => a.PlanningMachineRecord.Any()))
                    Exists = true;

                if (Result.Any(a => a.PlanningHead.DocumentWarehouse.Any(b => b.Sys_DocumentWarehouseStatusId_FK == 2)))
                    Exists = true;
            }

            return Exists;
        }
    }
}
