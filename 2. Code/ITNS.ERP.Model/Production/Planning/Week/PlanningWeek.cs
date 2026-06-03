using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PlanningWeek : CommonTableTrackingWithId
    {
        public PlanningWeek()
        {
            this.PlanningWeekLog = new HashSet<PlanningWeekLog>();
            this.PlanningMachine = new HashSet<PlanningMachine>();
        }

        public int Cat_MachineId_FK { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public int HourDefault { get; set; }
        public int HourActual { get; set; }
        public decimal HourPlanning { get; set; }


        public virtual Machine Machine { get; set; }
        public virtual ICollection<PlanningMachine> PlanningMachine { get; set; }
        public virtual ICollection<PlanningWeekLog> PlanningWeekLog { get; set; }
    }
}
