namespace ITNS.ERP.Model
{
    public class PlanningMachineRecord : CommonTableTrackingWithId
    {
        public PlanningMachineRecord()
        {
        }

        public int Pln_PlanningMachineId_FK { get; set; }
        public int Day { get; set; }
        public int Quantity { get; set; }
        public int Defective { get; set; }
        public decimal Hours { get; set; }
        public int? LastQuantity { get; set; }
        public int LastDefective { get; set; }
        public decimal? LastHours { get; set; }
        public string Observations { get; set; }


        public virtual PlanningMachine PlanningMachine { get; set; }
    }
}
