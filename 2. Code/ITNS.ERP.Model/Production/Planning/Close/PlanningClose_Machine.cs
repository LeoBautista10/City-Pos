namespace ITNS.ERP.Model
{
    public class PlanningClose_Machine : CommonTableTrackingWithId
    {
        public PlanningClose_Machine()
        {   
        }

        public int Pln_PlanninCloseId_FK { get; set; }
        public int Cat_MachineId_FK { get; set; }
        public decimal Quantity { get; set; }
        public decimal Defective { get; set; }
        public decimal Hours { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public int Day { get; set; }
        public decimal MachineHourCost { get; set; }
        public decimal MachineCost { get; set; }
        public decimal ManHourCost { get; set; }
        public decimal ManCost { get; set; }


        public virtual PlanningClose PlanningClose { get; set; }
        public virtual Machine Machine { get; set; }
    }
}
