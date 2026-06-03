using ITNS.ERP.Model;

namespace ITNS.ERP.Web.ViewModels.Production.Record
{
    public class DailyEntryExtrasVM
    {
        public int Id { get; set; }
        public int MachineId { get; set; }
        public string Machine { get; set; }
        public int ReasonId { get; set; }
        public string Reason { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public int Day { get; set; }
        public decimal Hours { get; set; }
        public string Observations { get; set; }


        public DailyEntryExtrasVM(PlanningMachineRecordExtras pmre)
        {
            this.Id = pmre.Id;
            this.MachineId = pmre.Cat_MachineId_FK;
            this.Machine = string.Format("{0} | {1}", pmre.Machine.Code, pmre.Machine.Name);
            this.ReasonId = pmre.Cat_ReasonId_FK;
            this.Reason = string.Format("{0} | {1}", pmre.Reason.Code, pmre.Reason.Name);
            this.Year = pmre.Year;
            this.Week = pmre.Week;
            this.Day = pmre.Day;
            this.Hours = pmre.Hours;
            this.Observations = pmre.Observations;
        }

        public DailyEntryExtrasVM() { }
    }
}