using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class ANP_Planning_Machines : CommonTableTracking
    {
        public ANP_Planning_Machines()
        {

        }
        public int ANP_PlanningId_FK { get; set; }
        public int MachineId_FK { get; set; }
        public string Location { get; set; }
        public int Order { get; set; }

        public virtual ANP_Planning ANP_Planning { get; set; }
        public virtual Machine Machine { get; set; }
    }
}
