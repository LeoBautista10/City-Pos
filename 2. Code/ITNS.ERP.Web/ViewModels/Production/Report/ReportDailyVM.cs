using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Production.Report
{
    public class ReportDailyVM
    {
        public int Id { get; set; }
        public string Machine { get; set; }
        public string Name { get; set; }
        public decimal Day1 { get; set; }
        public decimal Day2 { get; set; }
        public decimal Day3 { get; set; }
        public decimal Day4 { get; set; }
        public decimal Day5 { get; set; }
        public decimal Day6 { get; set; }
        public decimal Day7 { get; set; }
        public decimal TotalMachine { get; set; }

    }

    public class ReportDailyHelper
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Day { get; set; }
        public decimal Hours { get; set; }


        public ReportDailyHelper(PlanningMachineRecord pmr)
        {
            this.Id = pmr.PlanningMachine.Cat_MachineId_FK;
            this.Name = string.Format("{0} - {1}", pmr.PlanningMachine.Machine.Code, pmr.PlanningMachine.Machine.Name);
            this.Day = pmr.Day;
            this.Hours = pmr.Hours;
        }

        public ReportDailyHelper(PlanningMachineRecordExtras pmre)
        {
            this.Id = pmre.Cat_MachineId_FK;
            this.Name = string.Format("{0} - {1}", pmre.Machine.Code, pmre.Machine.Name);
            this.Day = pmre.Day;
            this.Hours = pmre.Hours;
        }

        public ReportDailyHelper() { }
    }
}