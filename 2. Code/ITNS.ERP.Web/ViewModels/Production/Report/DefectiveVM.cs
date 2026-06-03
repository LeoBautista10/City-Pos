using ITNS.ERP.Model;
using System;

namespace ITNS.ERP.Web.ViewModels.Production.Report
{
    public class DefectiveVM
    {
        public string MachineCode { get; set; }
        public string MachineName { get; set; }
        public string Planning { get; set; }
        public int Quantity { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public int Day { get; set; }
        public DateTime Date { get; set; }


        public DefectiveVM(PlanningMachineRecord pmr)
        {
            this.MachineCode = pmr.PlanningMachine.Machine.Code;
            this.MachineName = pmr.PlanningMachine.Machine.Name;
            this.Planning = string.Format("{0}{1}"
                ,pmr.PlanningMachine.PlanningHead.Company.CompanyStartFolio.PrefixPlanning
                ,pmr.PlanningMachine.PlanningHead.Folio
                );
            this.Quantity = pmr.Defective;
            this.Year = pmr.PlanningMachine.PlanningWeek.Year;
            this.Week = pmr.PlanningMachine.PlanningWeek.Week;
            this.Day = pmr.Day;
            this.Date = pmr.Modified_Date == null ? pmr.Created_Date : pmr.Modified_Date.Value;
        }

        public DefectiveVM() { }
    }
}