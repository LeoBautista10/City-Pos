namespace ITNS.ERP.Model
{
    public class PlanningMachineRecordExtras : CommonTableTrackingWithId
    {
        public PlanningMachineRecordExtras()
        {
        }

        public int Cat_MachineId_FK { get; set; }
        public int Cat_ReasonId_FK { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public int Day { get; set; }
        public decimal Hours { get; set; }
        public string Observations { get; set; }


        public virtual Machine Machine { get; set; }
        public virtual Reason Reason { get; set; }
    }
}
