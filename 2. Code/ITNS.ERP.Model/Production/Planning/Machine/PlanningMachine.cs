using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class PlanningMachine : CommonTableTrackingWithId
    {
        public PlanningMachine()
        {
            this.PlanningMachineRecord = new HashSet<PlanningMachineRecord>();
        }

        public int Pln_PlanningHeadId_FK { get; set; }
        public int Pln_PlanningWeekId_FK { get; set; }
        public int Cat_MachineId_FK { get; set; }

        public DateTime DateFinish { get; set; }
        public decimal Hours { get; set; }
        public int QtyPize { get; set; }

        public bool? Scheduled { get; set; }
        public bool? Suaje { get; set; }
        public bool? Drawing { get; set; }
        public bool? Printed { get; set; }
        public bool? FinishedProduct { get; set; }
        public bool? Close { get; set; }

        public virtual Machine Machine { get; set; }
        public virtual PlanningHead PlanningHead { get; set; }
        public virtual PlanningWeek PlanningWeek { get; set; }
        public virtual ICollection<PlanningMachineRecord> PlanningMachineRecord { get; set; }
    }
}
